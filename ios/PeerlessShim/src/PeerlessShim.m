#import "PeerlessShim.h"
#import "AdamEPeerlessFrameWriter.h"
#ifdef ADAME_PEERLESS_TESTING
#import "AdamEPeerlessTesting.h"
#endif

#import <pthread.h>
#import <stdatomic.h>
#import <time.h>

#import <FirebaseFirestoreInternal/FIRDocumentChange.h>
#import <FirebaseFirestoreInternal/FIRDocumentReference.h>
#import <FirebaseFirestoreInternal/FIRDocumentSnapshot.h>
#import <FirebaseFirestoreInternal/FIRFirestore.h>
#import <FirebaseFirestoreInternal/FIRFirestoreErrors.h>
#import <FirebaseFirestoreInternal/FIRListenerRegistration.h>
#import <FirebaseFirestoreInternal/FIRQuery.h>
#import <FirebaseFirestoreInternal/FIRQuerySnapshot.h>
#import <FirebaseFirestoreInternal/FIRSnapshotMetadata.h>

#ifndef ADAME_PEERLESS_FIREBASE_VERSION
#error "Build with -DADAME_PEERLESS_FIREBASE_VERSION=\"x.y.z\" (ios/build-shim.sh does)."
#endif

uint64_t adame_peerless_now_nanos(void) {
    return clock_gettime_nsec_np(CLOCK_UPTIME_RAW);
}

uint64_t adame_peerless_thread_cpu_nanos(void) {
    return clock_gettime_nsec_np(CLOCK_THREAD_CPUTIME_ID);
}

int32_t adame_peerless_abi_version(void) {
    return ADAME_PEERLESS_ABI_VERSION;
}

const char *adame_peerless_compiled_firebase_version(void) {
    return ADAME_PEERLESS_FIREBASE_VERSION;
}

/// Returned by adame_peerless_runtime_firestore_version when Firestore is linked into another binary. Keep in step with
/// FirebaseVersionCheck.StaticallyLinkedFirestore in src/AdamE.Firestore.Peerless/FirebaseVersionCheck.cs.
static const char PLSStaticallyLinkedFirestore[] = "static";

const char *adame_peerless_runtime_firestore_version(void) {
    static char version[32];
    static dispatch_once_t once;
    dispatch_once(&once, ^{
        // Statically linked into the app or another framework, Firestore's class lives in that binary and its bundle
        // carries that binary's version. Firestore's own framework is told apart by its executable name, which (unlike
        // the bundle identifier) doesn't vary by packager.
        NSBundle *bundle = [NSBundle bundleForClass:[FIRFirestore class]];
        if (![bundle.infoDictionary[@"CFBundleExecutable"] isEqual:@"FirebaseFirestoreInternal"]) {
            strlcpy(version, PLSStaticallyLinkedFirestore, sizeof version);
            return;
        }
        NSString *value = bundle.infoDictionary[@"CFBundleShortVersionString"];
        if ([value isKindOfClass:[NSString class]])
            strlcpy(version, value.UTF8String, sizeof version);
    });
    return version;
}

/// One listener: its writer (reused for every snapshot), the .NET callbacks and context, and the registration.
///
/// Everything a callback touches is guarded by `_lock`, held for the whole callback, so callbacks never overlap (even
/// on a concurrent queue, where they'd otherwise share the writer) and removal can wait for one in flight.
/// `_callbackThread` names the thread holding the lock for a callback, so removal from inside that callback is told
/// apart from removal on another thread (which must wait) without a recursive lock.
///
/// A query listener in changes mode (`_frames` other than ADAME_PEERLESS_FRAMES_FULL) also keeps here what it knows
/// about the frame it last delivered, which is what a changes-only frame builds on, and about the snapshot it last
/// saw, which is what decides whether the app is shown the next one. It is the Android shim's
/// PeerlessListeners.Encoder, field for field but for what the main-thread rule adds, and like everything else it is
/// read and written only under `_lock`.
@interface AdamEPeerlessListener : NSObject
@end

@implementation AdamEPeerlessListener {
@public
    pthread_mutex_t _lock;
    _Atomic(uintptr_t) _callbackThread;
    AdamEPeerlessFrameWriter *_writer;
    void *_context;
    adame_peerless_frame_callback _onFrame;
    adame_peerless_error_callback _onError;
    id<FIRListenerRegistration> _registration;
    BOOL _stopped;
    adame_peerless_release_callback _deferredRelease; // removal from inside a callback: released when it returns
    BOOL _releaseDeferred;
    id<FIRListenerRegistration> _deferredRegistration; // taken out by a removal from inside a callback
#if ADAME_PEERLESS_DIAGNOSTICS
    NSString *_race;
#endif
    BOOL _timed;

    // Changes mode only. With ADAME_PEERLESS_FRAMES_FULL all of it stays zero: only the two base flags and this
    // callback's two not-sent flags are stored, as NO, at the start of each callback.
    int _frames; // one of ADAME_PEERLESS_FRAMES_, fixed when the listener is created
    // What the app asked for. In changes mode the listener is registered with metadata changes whatever this says, so
    // this is what is left to say which snapshots the app is shown.
    BOOL _appMetadata;
    // About the result .NET holds, which is that of the last frame delivered: whether the next snapshot may be
    // encoded against it, and how many documents it has.
    BOOL _baseValid;
    uint32_t _baseCount;
    // Frames delivered so far, which is the next frame's sequence. Wraps; the decoder compares modulo 2^32.
    uint32_t _sent;
    // About the last snapshot a callback saw, whether or not anything was sent for it: that there was one, its two
    // metadata flags, and whether it was seen on the main thread. Only then is it sure to be the snapshot Firestore
    // raised just before the next one seen there (see AdamEPeerlessEncodeQuery).
    BOOL _seenFirst;
    BOOL _prevPending;
    BOOL _prevFromCache;
    BOOL _prevOrdered;
    // Also about that snapshot, when it had pending writes: how many entries the change list built for it had. That is
    // the list with metadata changes, or the one without them when that is all it was asked for, and 0 when it was
    // asked for neither. A long list means a large batch of writes, whose acknowledgement will have about as long a
    // one (see AdamEPeerlessEncodeQuery, which then asks first whether the app is shown the acknowledgement at all).
    NSUInteger _prevPendingEntries;
    // ADAME_PEERLESS_FRAMES_CHANGES only. Firestore's change list costs about as much per change (measured on
    // Android) as encoding and decoding the document, so when most of a result keeps changing, asking for it is the
    // cost to avoid, and that has to be decided before its size is known. `_quiet` is how many snapshots that could
    // have been changes-only frames are still to be sent in full without asking; `_backoff` is how many the last large
    // list asked for, doubled by the next large list and forgotten at the first one that isn't. A snapshot sent that
    // way isn't looked at, so one that changed little is sent in full all the same and ends nothing: only a list that
    // was asked for can.
    int _quiet;
    int _backoff;
    // A callback that sent nothing while backing off gave the base up, and no frame has been delivered since. Asked
    // for, its list would have been sent unless it was long, or have shown that there was nothing to send, so it is
    // put down to the back-off that the base was lost: the snapshot then sent in full for want of one is one of its
    // quiet snapshots. While backing off, the acknowledgement of a write is such a callback: if the full frame after
    // it used up nothing, an app that only writes would never get out of a back-off, and every write of its own would
    // cost the whole result. (As the Android shim's baseLostToBackOff.)
    BOOL _baseLostToBackOff;
    // This callback's: whether the last frame delivered can be built on (taken at the start of every callback, which
    // clears `_baseValid`), and what the frame now in the writer makes of the fields above once it is delivered. A
    // snapshot that isn't delivered leaves them as they were.
    BOOL _usable;
    uint32_t _encodedCount;
    BOOL _encodedChanges; // the frame in the writer is a changes-only frame
    BOOL _encodedOrdered; // it was encoded on the main thread, so the next frame may build on it
    int _encodedQuiet;
    int _encodedBackoff;
    // This callback's too: nothing is to be sent for its snapshot, which the app isn't shown, and whether the base is
    // then still the one it was (no document of the result was replaced) or can no longer be built on.
    BOOL _encodedNothing;
    BOOL _encodedKeepsBase;
    // The documents a changes-only frame carries, for the length of one callback: -[FIRDocumentChange document] makes
    // a new object every time it is called, so each is read once and kept here for the writer. Empty between callbacks.
    NSMutableArray<FIRQueryDocumentSnapshot *> *_carried;
}

- (instancetype)init {
    if ((self = [super init]))
        pthread_mutex_init(&_lock, NULL);
    return self;
}

- (void)dealloc {
    pthread_mutex_destroy(&_lock);
}

@end

#ifdef ADAME_PEERLESS_TESTING
static atomic_bool PLSTestingFailNextWriter;

void adame_peerless_testing_fail_next_writer_allocation(void) {
    atomic_store(&PLSTestingFailNextWriter, true);
}
#endif

// The writer is nil if its buffer couldn't be allocated; AdamEPeerlessHandle reports that as an encode failure.
// `frames` is one of ADAME_PEERLESS_FRAMES_, already checked.
static AdamEPeerlessListener *AdamEPeerlessNewListener(void *context, adame_peerless_frame_callback onFrame,
                                                       adame_peerless_error_callback onError, BOOL timed, int frames) {
    AdamEPeerlessListener *listener = [AdamEPeerlessListener new];
    listener->_frames = frames;
    if (frames != ADAME_PEERLESS_FRAMES_FULL)
        listener->_carried = [NSMutableArray array];
    listener->_writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64 * 1024];
#ifdef ADAME_PEERLESS_TESTING
    if (atomic_exchange(&PLSTestingFailNextWriter, false))
        listener->_writer = nil;
#endif
    listener->_writer.timesData = timed;
#if ADAME_PEERLESS_DIAGNOSTICS
    if (timed)
        listener->_race = [NSUserDefaults.standardUserDefaults volatileDomainForName:@"peerless.race"][@"identity"];
#endif
    listener->_timed = timed;
    listener->_context = context;
    listener->_onFrame = onFrame;
    listener->_onError = onError;
    atomic_init(&listener->_callbackThread, 0);
    return listener;
}

static void AdamEPeerlessSetError(char *error, size_t capacity, NSString *message) {
    if (error != NULL && capacity > 0)
        strlcpy(error, message.UTF8String ?: "", capacity);
}

static inline uintptr_t AdamEPeerlessThisThread(void) {
    return (uintptr_t)pthread_self();
}

// Under the lock. Mutes the listener and takes its Firestore registration out, for the caller to remove *after*
// unlocking: Firestore holds its own listener mutex while it calls the callback block, and that block waits for our
// lock, so calling -remove (which takes Firestore's mutex) while holding ours would deadlock against it.
static id<FIRListenerRegistration> AdamEPeerlessStopLocked(AdamEPeerlessListener *listener) {
    listener->_stopped = YES;
    id<FIRListenerRegistration> registration = listener->_registration;
    listener->_registration = nil;
    return registration;
}

// Stores the registration once addSnapshotListener: returns. A callback on another thread may already have failed and
// stopped the listener, in which case the registration is removed straight away.
static void AdamEPeerlessAttach(AdamEPeerlessListener *listener, id<FIRListenerRegistration> registration) {
    pthread_mutex_lock(&listener->_lock);
    BOOL stopped = listener->_stopped;
    if (!stopped)
        listener->_registration = registration;
    pthread_mutex_unlock(&listener->_lock);
    if (stopped)
        [registration remove];
}

#if ADAME_PEERLESS_DIAGNOSTICS
// Write before returning to managed code so a stalled encode or callback still leaves evidence.
static void PLSTrace(AdamEPeerlessListener *listener, const char *stage) {
    if (!listener->_race) return;
    NSString *directory = NSSearchPathForDirectoriesInDomains(NSCachesDirectory, NSUserDomainMask, YES).firstObject;
    NSString *path = [directory stringByAppendingPathComponent:@"peerless/native-race.txt"];
    if (!path) return;
    FILE *file = fopen(path.fileSystemRepresentation, "a");
    if (file) {
        fprintf(file, "%s ns=%llu native %s\n", listener->_race.UTF8String,
                (unsigned long long)adame_peerless_now_nanos(), stage);
        fclose(file);
    }
}
#else
#define PLSTrace(listener, stage) ((void)0)
#endif

// One Firestore callback. `encode` writes the snapshot into the writer, or sets `_encodedNothing` and writes nothing.
static void AdamEPeerlessHandle(AdamEPeerlessListener *listener, id snapshot, NSError *error,
                                void (^encode)(AdamEPeerlessFrameWriter *writer)) {
    PLSTrace(listener, "entry");
    pthread_mutex_lock(&listener->_lock);
    if (listener->_stopped) {
        pthread_mutex_unlock(&listener->_lock);
        return;
    }
    // Taken, not read: a way out of this callback that delivers no frame leaves the next snapshot without a base, so
    // it is encoded in full, unless the callback sent nothing for a snapshot that replaced no document, which gives
    // the base back below. (Always NO for a listener that isn't in changes mode.)
    listener->_usable = listener->_baseValid;
    listener->_baseValid = NO;
    id<FIRListenerRegistration> removeAfterUnlock = nil;
    // Timed only once the lock is held, so a wait for another callback or a removal isn't counted as encoding.
    uint64_t start = listener->_timed ? adame_peerless_now_nanos() : 0;
    uint64_t startCpu = listener->_timed ? adame_peerless_thread_cpu_nanos() : 0;
    atomic_store(&listener->_callbackThread, AdamEPeerlessThisThread());

    if (snapshot == nil) {
        PLSTrace(listener, "sdk-error");
        int32_t code = (int32_t)FIRFirestoreErrorCodeUnknown;
        NSString *message = @"Firestore sent neither a snapshot nor an error.";
        if (error != nil) {
            code = [error.domain isEqualToString:FIRFirestoreErrorDomain] ? (int32_t)error.code : (int32_t)FIRFirestoreErrorCodeUnknown;
            message = error.localizedDescription ?: @"Firestore reported an error without a description.";
        }
        removeAfterUnlock = AdamEPeerlessStopLocked(listener);
        listener->_onError(listener->_context, code, message.UTF8String, (__bridge void *)error);
    } else {
        NSString *failure = nil;
        NSException *raised = nil;
        listener->_encodedNothing = NO;
        listener->_encodedKeepsBase = NO;
        @try {
            // Raised like the writer's own allocation failures, so it fails the listener the same way rather than
            // reaching .NET as an empty (malformed) frame.
            if (listener->_writer == nil)
                [NSException raise:NSMallocException format:@"Peerless could not allocate its frame buffer."];
            PLSTrace(listener, "encoding");
            encode(listener->_writer);
            if (!listener->_encodedNothing && listener->_writer.length > INT32_MAX)
                failure = [NSString stringWithFormat:@"The frame is %zu bytes, over the 2 GB limit.", listener->_writer.length];
        } @catch (NSException *exception) {
            failure = exception.reason ?: exception.name;
            raised = exception;
        }

        if (failure != nil) {
            PLSTrace(listener, "encode-error");
            removeAfterUnlock = AdamEPeerlessStopLocked(listener);
            listener->_onError(listener->_context, ADAME_PEERLESS_ENCODE_FAILED, failure.UTF8String, (__bridge void *)raised);
        } else if (listener->_encodedNothing) {
            // A snapshot the app isn't shown, with nothing in it that .NET needs now (a query listener in changes
            // mode only: see AdamEPeerlessEncodeQuery). Nothing was written, so there is nothing to deliver, count,
            // time or measure the buffer by: no sequence is used, the back-off is as it was, and the writer still
            // holds the frame before. All that is decided here is the base, which the start of this callback took
            // away: it is given back, exactly as valid as it was, when .NET's result is still the snapshot's but for
            // what the next frame brings anyway. What follows is what follows every callback.
            PLSTrace(listener, "not-sent");
            if (listener->_encodedKeepsBase)
                listener->_baseValid = listener->_usable;
        } else {
            adame_peerless_frame_timing timing;
            const adame_peerless_frame_timing *timingArg = NULL; // untimed listeners get NULL
            if (listener->_timed) {
                timing = (adame_peerless_frame_timing){
                    .start_nanos = start,
                    .start_cpu_nanos = startCpu,
                    .encode_nanos = adame_peerless_now_nanos() - start,
                    .encode_cpu_nanos = adame_peerless_thread_cpu_nanos() - startCpu,
                    .data_nanos = listener->_writer.dataNanos,
                };
                timingArg = &timing;
            }
            PLSTrace(listener, "encoded");
            // The frame becomes the base before .NET sees it, and none of this is written again once on_frame has
            // returned: .NET applies the frame inside the call, and may remove the listener there. `changes` is read
            // before the call for the same reason.
            BOOL changes = NO;
            if (listener->_frames != ADAME_PEERLESS_FRAMES_FULL) {
                changes = listener->_encodedChanges;
                listener->_sent++;
                listener->_baseCount = listener->_encodedCount;
                // Only a frame sent on the main thread is a base: see AdamEPeerlessEncodeQuery.
                listener->_baseValid = listener->_encodedOrdered;
                listener->_baseLostToBackOff = NO;
                listener->_quiet = listener->_encodedQuiet;
                listener->_backoff = listener->_encodedBackoff;
            }
            listener->_onFrame(listener->_context, listener->_writer.bytes, listener->_writer.length, timingArg);
            // Only now: .NET reads the bytes during the call, and a shrink frees them. A changes-only frame is usually
            // far smaller than its result's full frame, so on its own it says nothing about whether the buffer a full
            // frame needs has gone idle, and it never starts a run of small frames. A small full frame does say so: the
            // result itself is small now. A run that one started goes on over the changes-only frames after it, so a
            // result that shrank gives its buffer back although full frames have become rare. (A changes-only frame
            // that itself needs a quarter of the buffer ends the run, as any frame does: the buffer is in use.)
            if (!changes || listener->_writer.smallFrames > 0)
                [listener->_writer shrinkIfIdle];
        }
    }

    atomic_store(&listener->_callbackThread, 0);
    // Removed from inside this callback: its registration (taken out by remove) goes with the error's, after unlocking.
    if (listener->_deferredRegistration != nil) {
        removeAfterUnlock = removeAfterUnlock ?: listener->_deferredRegistration;
        listener->_deferredRegistration = nil;
    }
    if (listener->_releaseDeferred) {
        listener->_releaseDeferred = NO;
        void *context = listener->_context;
        listener->_context = NULL;
        if (listener->_deferredRelease != NULL)
            listener->_deferredRelease(context);
    }
    pthread_mutex_unlock(&listener->_lock);
    [removeAfterUnlock remove];
}

// The most snapshots in a row sent in full without asking Firestore what changed.
static const int AdamEPeerlessMaxBackoff = 4;

// The longest change list sent for a snapshot the app isn't shown, over a result of `size` documents: a quarter of
// it, and never less than 32. Such a frame is pure overhead to the app, worth its cost only because it keeps the base.
// Keeping it over a write and its acknowledgement takes three change lists of the documents written and two frames
// that carry them. Giving it up at the acknowledgement takes one such list, to learn that the app is shown the next
// write, and a full frame. On a Pixel 9 Pro XL an entry of a list costs nearly what encoding and decoding a document
// does, so past about a quarter of the result keeping the base no longer pays. On an iPhone SE an entry costs about two
// fifths of that, and keeping the base pays up to about a third. Both shims use the quarter.
static const NSUInteger AdamEPeerlessAlwaysSentNotRaised = 32;

static NSUInteger AdamEPeerlessMaxNotRaisedChanges(NSUInteger size) {
    return MAX(AdamEPeerlessAlwaysSentNotRaised, size / 4);
}

// A result of this many documents or fewer is a small one: when it more than doubles, the back-off it earned is
// forgotten. Over a few documents almost every change is large, and that says nothing about the result it grew into.
static const uint32_t AdamEPeerlessSmallResult = 32;

// Whether a change list was costly enough to stop asking for a while: its entries and the documents it carries
// together outnumber the result, which for documents changed in place is more than half of it. A list of removals
// that leaves a small result counts too, because building the list was the cost.
//
// A list with more structural changes (removals, additions and moves) than a frame may hold is paid for and then sent
// in full, so it is large as well when those changes are more than a quarter of the result. Over a result many times
// that, the full frames a back-off sends would cost far more than the lists it saves.
static BOOL AdamEPeerlessChangesLarge(NSUInteger changes, NSUInteger carried, NSUInteger structural, NSUInteger size) {
    return (uint64_t)changes + (uint64_t)carried > (uint64_t)size
        || (structural > AdamEPeerlessMaxStructuralChanges && 4 * (uint64_t)structural > (uint64_t)size);
}

// Whether the sizes of the base and of the new result alone say the snapshot is sent in full, before Firestore is
// asked for anything. Against an empty base it would list every document as added, in time linear in the result. An
// emptied result is a full frame with nothing in it. A result less than half or more than twice the size of the base
// has a list of removals or additions that is certainly large (see AdamEPeerlessChangesLarge), so the full frame is
// the cheaper one. And sizes further apart than the structural changes a decoder accepts need at least that many, so
// the list could never be sent.
static BOOL AdamEPeerlessSizesSayFull(uint32_t baseCount, NSInteger size) {
    uint64_t base = baseCount, now = (uint64_t)size;
    return base == 0 || now == 0 || 2 * now < base || now > 2 * base
        || (now > base ? now - base : base - now) > AdamEPeerlessMaxStructuralChanges;
}

// How many snapshots to send in full without asking after one more large list: 1, 2, 4, 4, ...
static int AdamEPeerlessNextBackoff(int backoff) {
    return backoff == 0 ? 1 : MIN(2 * backoff, AdamEPeerlessMaxBackoff);
}

// Firestore's own rule for a listener registered without metadata changes, asked of a snapshot raised to one
// registered with them: after its first snapshot such a listener is raised exactly when the change list without
// metadata changes has something in it. Firestore leaves a change of pending state alone out of that list before it
// builds anything, so over a snapshot that holds only those this costs next to nothing; otherwise it costs the list.
// `*entries` is how many entries the list has.
//
// A list that can't be built answers yes, with no entries: the app is then shown a snapshot it may not have been due,
// which is a correct one, and not shown is the answer that could lose it something.
static BOOL AdamEPeerlessHasChangesWithoutMetadata(FIRQuerySnapshot *snapshot, NSUInteger *entries) {
    @try {
        *entries = [snapshot documentChangesWithIncludeMetadataChanges:NO].count;
        return *entries > 0;
    } @catch (NSException *exception) {
        *entries = 0;
        return YES;
    }
}

// Under the lock, from the query listener's callback. Leaves the snapshot's frame in the writer: its changes since
// the last frame delivered when that is safe, the whole result otherwise, and the whole result without looking for a
// while after most of one changed. Or leaves nothing, and says so in `_encodedNothing`, for a snapshot the app isn't
// shown and .NET doesn't need. It decides what the Android shim's Encoder.encodeQuery decides, with four rules of its
// own (the main thread, an index a frame can't hold, a change whose type isn't the one its indexes mean, and a carried
// document that doesn't exist) and one difference in order: the documents a frame carries are read last, and only for
// a frame that is otherwise sure to be sent, because here reading one allocates. So a carried document that contradicts
// its snapshot is found after it is decided whether the app is shown the snapshot, where Android finds it before.
//
// In changes mode the listener is registered with metadata changes, whatever the app asked for, so Firestore raises
// every snapshot of the query's view to it (read at SDK 12.0 to 13.3: core/query_listener.cc), and the change list
// with metadata changes names every document object the view replaced, one whose pending state alone changed
// included: applied to the documents of the snapshot before, it gives this snapshot's. A document that isn't in it is
// the same object, with the same pending state, as before. That is what a changes-only frame is built from, and why
// .NET never has to tell by comparing values whether a document changed: Firestore's comparison and a decoded
// value's differ in both directions.
static void AdamEPeerlessEncodeQuery(AdamEPeerlessListener *listener, AdamEPeerlessFrameWriter *writer,
                                     FIRQuerySnapshot *snapshot) {
    if (listener->_frames == ADAME_PEERLESS_FRAMES_FULL) {
        [writer writeQuerySnapshot:snapshot];
        return;
    }
    FIRSnapshotMetadata *metadata = snapshot.metadata;
    // The snapshot's own count, never its documents array: building that array makes an object for every document,
    // which is the cost a changes-only frame exists to avoid.
    NSInteger size = snapshot.count;
    BOOL pending = metadata.hasPendingWrites;
    BOOL fromCache = metadata.isFromCache;
    // A change list says how to get from the snapshot Firestore raised before this one to this one. On the main queue
    // callbacks run one at a time in the order Firestore queued them. On a concurrent queue two snapshots may be
    // handled in the wrong order, and a list applied to the wrong base gives a result that stays wrong (a full frame
    // would only be stale until the next one). The shim can't tell a serial queue from a concurrent one, so a
    // changes-only frame is sent only from the main thread, and only on top of a frame that was sent there too. The
    // Android shim has no such rule because it always delivers on the main looper.
    BOOL ordered = pthread_main_np() != 0;
    // The same goes for what is remembered of the snapshot before: it is that of the snapshot Firestore raised just
    // before this one only when both were seen on the main thread.
    //
    // `first` is the first callback to run. On a queue that delivers in order (the main queue, or any serial one) that
    // is Firestore's initial event. On a concurrent queue a later snapshot can overtake it and be taken for the first,
    // and then which snapshots the app is shown isn't exactly what Firestore would have raised to it, though each one
    // it is shown is a complete and correct result.
    BOOL first = !listener->_seenFirst;
    BOOL follows = !first && ordered && listener->_prevOrdered;
    BOOL prevPending = listener->_prevPending;
    BOOL prevFromCache = listener->_prevFromCache;
    NSUInteger prevPendingEntries = listener->_prevPendingEntries;
    // Kept for every snapshot seen, sent or not.
    listener->_seenFirst = YES;
    listener->_prevPending = pending;
    listener->_prevFromCache = fromCache;
    listener->_prevOrdered = ordered;
    listener->_prevPendingEntries = 0; // until a list has been built for this one

    listener->_encodedOrdered = ordered;
    listener->_encodedQuiet = listener->_quiet;
    listener->_encodedBackoff = listener->_backoff;

    // Whether the app is shown this snapshot. An app that asked for metadata changes is shown every one, and any app
    // the first. After that Firestore raises a snapshot to a listener registered without metadata changes exactly
    // when some change in it is more than a change of pending state. With nothing pending in this snapshot or in the
    // one before, no document's pending state changed; and with isFromCache as it was, the snapshot wasn't raised for
    // that, so it has a change, which then is a real one. Every other snapshot may be one the app isn't shown, and
    // that is found out below as cheaply as it can be.
    BOOL settled = follows && !pending && !prevPending;
    BOOL raise = listener->_appMetadata || first || (settled && fromCache == prevFromCache);
    BOOL decided = raise;

    // (The size test only keeps the casts below honest: a result is never that large.)
    BOOL based = listener->_usable && ordered && size >= 0 && size <= INT32_MAX;
    uint32_t baseCount = listener->_baseCount;
    @try {
        // Whether a changes-only frame may be considered at all, and whether Firestore is asked what changed. A full
        // frame the sizes alone ask for looks at no list, so it neither uses up a quiet snapshot nor changes how long
        // the next back-off is, with one exception: when a small result more than doubles, the back-off it earned is
        // forgotten, because over a few documents almost every change is large.
        BOOL possible = based && !AdamEPeerlessSizesSayFull(baseCount, size);
        if (based && baseCount <= AdamEPeerlessSmallResult && (uint64_t)size > 2 * (uint64_t)baseCount) {
            listener->_encodedQuiet = 0;
            listener->_encodedBackoff = 0;
        }
        BOOL backingOff = possible && listener->_quiet > 0;
        BOOL ask = possible && !backingOff;
        NSUInteger entriesWithout = 0; // of the list without metadata changes, once it has been asked for
        // The snapshot after a large batch of writes is most likely its acknowledgement, which the app isn't shown and
        // whose list is about as long as the write's: too long to be sent, so building it would only pay for what is
        // then thrown away. Whether the app is shown the snapshot is asked first instead, which over an
        // acknowledgement costs next to nothing. Not shown, there is nothing to build a frame for: nothing is sent and
        // the base is given up, as it is for any list too long to send. (Had this one been short after all, that costs
        // the base and nothing more.) Shown, the snapshot is asked about like any other. This is no back-off: it holds
        // in both changes modes, and leaves the back-off as it was. A result of another size than the base's has
        // gained or lost a document, which the app is always shown, so there is nothing to find out first.
        if (ask && !decided && follows && prevPending && (uint64_t)size == (uint64_t)baseCount
            && prevPendingEntries > AdamEPeerlessMaxNotRaisedChanges((NSUInteger)size)) {
            raise = AdamEPeerlessHasChangesWithoutMetadata(snapshot, &entriesWithout);
            decided = YES;
            ask = raise;
        }
        NSArray<FIRDocumentChange *> *changes = nil;
        if (ask) {
            // With metadata changes: the list a frame is built from has to name every document that was replaced.
            @try {
                changes = [snapshot documentChangesWithIncludeMetadataChanges:YES];
            } @catch (NSException *exception) {
                // Firestore asserts its own invariants while building the list; the full frame doesn't need it.
                changes = nil;
            }
        }

        NSUInteger count = changes.count;
        NSUInteger removed = 0;
        NSUInteger structural = 0;
        // Whether the list can be applied to the base as a decoder will apply it.
        BOOL consistent = changes != nil;
        if (changes != nil) {
            // The decoder's own rules for the indexes, applied to the list's length as it goes from the base's to the
            // snapshot's: the documents are taken out of and put into a list that starts as long as the base, may
            // never outgrow the larger of the two results and must end as long as the new one. A frame that breaks
            // one would be refused there, failing the listener, where falling back to the full frame here costs
            // nothing but the list. Read from SDK 12.0 to 13.3 none of them can break (it lists removals, then
            // additions, then modifications, with indexes into the list as it stands), but an app may run another
            // version.
            uint64_t length = baseCount;
            uint64_t capacity = MAX((uint64_t)baseCount, (uint64_t)size);
            // Read to its end even once it is known to contradict the snapshot, so that the back-off is decided
            // from all of it. No document is read here: -[FIRDocumentChange document] allocates, and whether any is
            // needed isn't known until the list has been read.
            for (FIRDocumentChange *change in changes) {
                NSUInteger oldIndex = change.oldIndex;
                NSUInteger newIndex = change.newIndex;
                BOOL hasOld = oldIndex != NSNotFound;
                BOOL hasNew = newIndex != NSNotFound;
                BOOL inPlace = hasOld && oldIndex == newIndex;
                if (hasOld && !hasNew)
                    removed++;
                // Everything but a document replaced where it is makes the decoder shift its list.
                if (!inPlace)
                    structural++;
                // A change's own type has to be the one its indexes mean, which is what the frame says. And the
                // frame stores index + 1, where the largest varint a decoder reads is 2^31 - 1.
                FIRDocumentChangeType type = change.type;
                if ((!hasOld && !hasNew)
                    || type != (!hasOld ? FIRDocumentChangeTypeAdded
                                : !hasNew ? FIRDocumentChangeTypeRemoved : FIRDocumentChangeTypeModified)
                    || (hasOld && oldIndex >= (NSUInteger)INT32_MAX) || (hasNew && newIndex >= (NSUInteger)INT32_MAX))
                    consistent = NO;
                if (!consistent)
                    continue;
                if (hasOld && oldIndex >= length) {
                    consistent = NO;
                } else if (!inPlace) {
                    if (hasOld)
                        length--;
                    if (hasNew) {
                        if (newIndex > length || length >= capacity)
                            consistent = NO;
                        else
                            length++;
                    }
                }
            }
            if (length != (uint64_t)size)
                consistent = NO;
        }

        if (!decided && consistent) {
            decided = YES;
            if (structural > 0) {
                // A removal, an addition or a move is never a change of pending state alone.
                raise = YES;
            } else if (count == 0) {
                // Nothing changed but where the result came from, which the app didn't ask to hear of. No document was
                // replaced, so .NET's result is still this snapshot's, and the next frame's metadata brings the
                // isFromCache this one would have: nothing is sent, and the base stands.
                listener->_encodedKeepsBase = YES;
            } else if (settled) {
                // Nothing was or is pending, so none of the list's changes is one of pending state.
                raise = YES;
            } else {
                // Documents replaced where they are, around pending writes: the write itself, which the app is
                // shown, or its acknowledgement, which it isn't unless the data changed too. Only Firestore's
                // comparison can tell those apart. (Asked second: the snapshot keeps one list, and this one takes
                // the place of the list in hand, which is ours by now.)
                raise = AdamEPeerlessHasChangesWithoutMetadata(snapshot, &entriesWithout);
            }
        }
        if (!decided) {
            // No list with metadata changes to tell by: there is no base, the snapshot is a quiet one or one the
            // sizes alone send in full, the callback is off the main thread, or the list couldn't be built or
            // contradicts its snapshot. The base, when there is one, holds the documents of the snapshot before, so
            // a result of another size has gained or lost a document, which the app is always shown; that spares
            // the list of a result sent in full precisely because it changed so much. For the rest Firestore's own
            // rule is asked, which costs nothing for the changes its list leaves out, and which neither ends a
            // back-off nor extends it.
            raise = (based && (uint64_t)size != (uint64_t)baseCount)
                || AdamEPeerlessHasChangesWithoutMetadata(snapshot, &entriesWithout);
            // Not shown, with nothing pending before or after: again only isFromCache changed, and the base stands.
            // (`settled` is never true off the main thread, where a snapshot that isn't shown leaves no base.)
            if (!raise && settled && changes == nil)
                listener->_encodedKeepsBase = YES;
        }

        // No list is asked for after this. See _prevPendingEntries.
        if (pending)
            listener->_prevPendingEntries = changes != nil ? count : entriesWithout;

        // A list read for a snapshot the app is shown is paid for by now, whatever becomes of it. One read for a
        // snapshot it isn't shown is the acknowledgement of a write and says little about what the query's changes
        // cost, so like a callback that sends nothing it leaves the back-off alone, sent or dropped.
        if (changes != nil && raise && listener->_frames == ADAME_PEERLESS_FRAMES_CHANGES) {
            listener->_encodedBackoff = AdamEPeerlessChangesLarge(count, count - removed, structural, (NSUInteger)size)
                ? AdamEPeerlessNextBackoff(listener->_backoff) : 0;
            listener->_encodedQuiet = listener->_encodedBackoff;
        }

        // A decoder accepts any number of documents replaced where they are, each of which costs it one array slot,
        // but only so many changes that shift its list. And for a snapshot the app isn't shown only a list that isn't
        // long for its result is worth sending: see AdamEPeerlessMaxNotRaisedChanges.
        BOOL sendable = consistent && structural <= AdamEPeerlessMaxStructuralChanges
            && (raise || (count > 0 && count <= AdamEPeerlessMaxNotRaisedChanges((NSUInteger)size)));
        if (sendable) {
            // The documents the frame carries, each read once.
            for (FIRDocumentChange *change in changes) {
                if (change.newIndex == NSNotFound)
                    continue;
                FIRQueryDocumentSnapshot *document = change.document;
                FIRSnapshotMetadata *own = document.metadata;
                // The decoder gives every document of the result the snapshot's isFromCache, and refuses a carried
                // document that says otherwise. And a snapshot has pending writes exactly when one of its documents
                // does, which the decoder holds the frame to: a pending document in a snapshot that has none is the
                // half of that rule that can be seen from here. It also refuses a carried document that doesn't
                // exist, which a query's result never holds. Read from SDK 12.0 to 13.3 none of these can fail, but
                // falling back here beats failing the listener there. Once the frame is lost no further document
                // is read: nothing else needs them.
                if (!document.exists || own.isFromCache != fromCache || (own.hasPendingWrites && !pending)) {
                    sendable = NO;
                    break;
                }
                [listener->_carried addObject:document];
            }
        }
        // For documents changed in place, a changes-only frame made from a list that is paid for was measured on
        // Android to cost about what the full frame does even when it carries the whole result, so nothing is
        // gained by falling back. (Not measured: moves, or more than 50 documents added or removed.)
        if (sendable) {
            [writer writeQueryChanges:changes documents:listener->_carried fromCache:fromCache hasPendingWrites:pending
                            notRaised:!raise sequence:listener->_sent baseCount:baseCount newCount:(uint32_t)size];
            listener->_encodedCount = (uint32_t)size;
            listener->_encodedChanges = YES;
            return;
        }
        if (!raise) {
            // Not shown, and not sent as its changes either. Unless it was found above that no document was replaced,
            // .NET's result is now behind the snapshot's (or may be, where no list with metadata changes was asked
            // for), so the base is gone and the next snapshot the app is shown is a full frame. If writes are or were
            // pending then, that also costs the list without metadata changes: with no base, only it says that the app
            // is shown the snapshot. So an app that keeps writing more of a result at once than is sent here, and
            // didn't ask for metadata changes, pays for each write a list more than a listener of full frames does.
            // When the list wasn't asked for because the listener is backing off, the full frame is to count as a
            // quiet one: see _baseLostToBackOff. (Set here and not when a frame is delivered, since none is.)
            listener->_encodedNothing = YES;
            if (backingOff && !listener->_encodedKeepsBase)
                listener->_baseLostToBackOff = YES;
            return;
        }
        // Sent in full without the list having been looked at, which is the point of backing off: see _quiet. So is
        // a snapshot that has no base because the back-off lost it (see _baseLostToBackOff), unless it could not have
        // been built on a base anyway, which off the main thread none can. (That flag is only ever set with _quiet
        // above zero, and nothing changes _quiet before the frame that clears it.)
        if (backingOff || (listener->_baseLostToBackOff && ordered))
            listener->_encodedQuiet = listener->_quiet - 1;
        // The base's count is the number of documents the frame holds, so it is the writer's and not `size`.
        NSUInteger written = [writer writeQuerySnapshot:snapshot sequence:listener->_sent];
        listener->_encodedCount = (uint32_t)written;
        listener->_encodedChanges = NO;
    } @finally {
        // No document outlives its callback, also when the writer raised.
        [listener->_carried removeAllObjects];
    }
}

static void *AdamEPeerlessListenQuery(void *query, void *context, adame_peerless_frame_callback onFrame,
                                      adame_peerless_error_callback onError, int timed, int includeMetadataChanges,
                                      int frames, char *error, size_t errorCapacity, void **raised) {
    if (raised != NULL)
        *raised = NULL;
    id object = (__bridge id)query;
    if (object == nil || onFrame == NULL || onError == NULL || ![object isKindOfClass:[FIRQuery class]]) {
        AdamEPeerlessSetError(error, errorCapacity, @"Not a FIRQuery, or a callback is missing.");
        return NULL;
    }
    if (frames != ADAME_PEERLESS_FRAMES_FULL && frames != ADAME_PEERLESS_FRAMES_CHANGES
        && frames != ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS) {
        AdamEPeerlessSetError(error, errorCapacity, [NSString stringWithFormat:@"Unknown frames %d.", frames]);
        return NULL;
    }
    // The listener is complete, frames mode included, before addSnapshotListener can deliver anything: Firestore may
    // run the first callback before the listen call returns.
    AdamEPeerlessListener *listener = AdamEPeerlessNewListener(context, onFrame, onError, timed != 0, frames);
    // A listener of full frames is registered exactly as the app asked, and Firestore decides what it is shown. One
    // in changes mode is registered with metadata changes whatever the app asked for, because only then is it handed
    // every document Firestore replaces (see AdamEPeerlessEncodeQuery); what the app asked for is kept, and decides
    // there which snapshots it is shown.
    BOOL appMetadata = includeMetadataChanges != 0;
    listener->_appMetadata = frames != ADAME_PEERLESS_FRAMES_FULL && appMetadata;
    BOOL registered = frames != ADAME_PEERLESS_FRAMES_FULL || appMetadata;
    __weak AdamEPeerlessListener *weak = listener;
    id<FIRListenerRegistration> registration = nil;
    @try {
        registration = [(FIRQuery *)object addSnapshotListenerWithIncludeMetadataChanges:registered
            listener:^(FIRQuerySnapshot *snapshot, NSError *error) {
            AdamEPeerlessListener *strong = weak; // keeps the listener alive while this callback runs
            if (strong != nil)
                AdamEPeerlessHandle(strong, snapshot, error, ^(AdamEPeerlessFrameWriter *writer) {
                    AdamEPeerlessEncodeQuery(strong, writer, snapshot);
                });
        }];
    } @catch (NSException *exception) {
        // Firestore raises here when it refuses the listen, for example on a terminated instance. (In 12.18,
        // limit(toLast:) without an orderBy is not checked at this point.) An exception must not unwind into the
        // .NET caller, so report it (and hand it over) and let the listener (never registered, never retained) go.
        AdamEPeerlessSetError(error, errorCapacity, exception.reason ?: exception.name);
        if (raised != NULL)
            *raised = (__bridge_retained void *)exception;
        return NULL;
    }
    AdamEPeerlessAttach(listener, registration);
    return (__bridge_retained void *)listener;
}

void *adame_peerless_listen_query(void *query, void *context, adame_peerless_frame_callback onFrame,
                                  adame_peerless_error_callback onError, int timed, int includeMetadataChanges,
                                  char *error, size_t errorCapacity,
                                  void **raised) {
    return AdamEPeerlessListenQuery(query, context, onFrame, onError, timed, includeMetadataChanges,
                                    ADAME_PEERLESS_FRAMES_FULL, error, errorCapacity, raised);
}

void *adame_peerless_listen_query_frames(void *query, void *context, adame_peerless_frame_callback onFrame,
                                         adame_peerless_error_callback onError, int timed,
                                         int includeMetadataChanges, int frames,
                                         char *error, size_t errorCapacity,
                                         void **raised) {
    return AdamEPeerlessListenQuery(query, context, onFrame, onError, timed, includeMetadataChanges, frames, error,
                                    errorCapacity, raised);
}

void *adame_peerless_listen_document(void *document, void *context, adame_peerless_frame_callback onFrame,
                                     adame_peerless_error_callback onError, int timed, int includeMetadataChanges,
                                     char *error, size_t errorCapacity,
                                     void **raised) {
    if (raised != NULL)
        *raised = NULL;
    id object = (__bridge id)document;
    if (object == nil || onFrame == NULL || onError == NULL || ![object isKindOfClass:[FIRDocumentReference class]]) {
        AdamEPeerlessSetError(error, errorCapacity, @"Not a FIRDocumentReference, or a callback is missing.");
        return NULL;
    }
    AdamEPeerlessListener *listener = AdamEPeerlessNewListener(context, onFrame, onError, timed != 0,
                                                               ADAME_PEERLESS_FRAMES_FULL);
    __weak AdamEPeerlessListener *weak = listener;
    id<FIRListenerRegistration> registration = nil;
    @try {
        registration = [(FIRDocumentReference *)object addSnapshotListenerWithIncludeMetadataChanges:includeMetadataChanges != 0
            listener:^(FIRDocumentSnapshot *snapshot, NSError *error) {
            AdamEPeerlessListener *strong = weak;
            if (strong != nil)
                AdamEPeerlessHandle(strong, snapshot, error, ^(AdamEPeerlessFrameWriter *writer) {
                    [writer writeDocumentSnapshot:snapshot];
                });
        }];
    } @catch (NSException *exception) {
        // As for a query: Firestore raises here when it refuses the listen, for example on a terminated instance.
        // Report it (and hand it over) rather than let it unwind into the .NET caller, and let the listener go.
        AdamEPeerlessSetError(error, errorCapacity, exception.reason ?: exception.name);
        if (raised != NULL)
            *raised = (__bridge_retained void *)exception;
        return NULL;
    }
    AdamEPeerlessAttach(listener, registration);
    return (__bridge_retained void *)listener;
}

void adame_peerless_listener_remove(void *pointer, adame_peerless_release_callback release) {
    if (pointer == NULL)
        return;
    AdamEPeerlessListener *listener = (__bridge_transfer AdamEPeerlessListener *)pointer;

    // From inside a callback, on its thread: this thread already holds the lock. Stop now; the callback releases the
    // context when it returns (and keeps the listener alive until then).
    if (atomic_load(&listener->_callbackThread) == AdamEPeerlessThisThread()) {
        if (!listener->_stopped)
            listener->_deferredRegistration = AdamEPeerlessStopLocked(listener);
        listener->_deferredRelease = release;
        listener->_releaseDeferred = YES;
        return;
    }

    // Anywhere else: taking the lock waits for a callback in flight; once it's held, none can start. Firestore's
    // registration is removed after unlocking (see AdamEPeerlessStopLocked), and a callback that was waiting for the
    // lock then finds the listener stopped and returns without touching the context, so releasing it is safe.
    pthread_mutex_lock(&listener->_lock);
    id<FIRListenerRegistration> registration = listener->_stopped ? nil : AdamEPeerlessStopLocked(listener);
    void *context = listener->_context;
    listener->_context = NULL;
    pthread_mutex_unlock(&listener->_lock);
    [registration remove];
    if (release != NULL)
        release(context);
}

// Test-only: compiled into scripts/test-ios-shim.sh's executable, never into the shipped library (build-shim.sh
// doesn't define ADAME_PEERLESS_TESTING).
#ifdef ADAME_PEERLESS_TESTING
void *adame_peerless_testing_listen(void *context, adame_peerless_frame_callback onFrame,
                                    adame_peerless_error_callback onError, id<FIRListenerRegistration> registration,
                                    BOOL timed, AdamEPeerlessTestingCallback *callback) {
    AdamEPeerlessListener *listener = AdamEPeerlessNewListener(context, onFrame, onError, timed,
                                                               ADAME_PEERLESS_FRAMES_FULL);
    __weak AdamEPeerlessListener *weak = listener;
    *callback = ^(id snapshot, NSError *error, void (^encode)(AdamEPeerlessFrameWriter *writer)) {
        AdamEPeerlessListener *strong = weak;
        if (strong != nil)
            AdamEPeerlessHandle(strong, snapshot, error, encode);
    };
    AdamEPeerlessAttach(listener, registration);
    return (__bridge_retained void *)listener;
}

AdamEPeerlessTestingState adame_peerless_testing_state(void *pointer) {
    AdamEPeerlessListener *listener = (__bridge AdamEPeerlessListener *)pointer;
    // From inside the listener's own callback this thread already holds the lock, as in
    // adame_peerless_listener_remove.
    BOOL inside = atomic_load(&listener->_callbackThread) == AdamEPeerlessThisThread();
    if (!inside)
        pthread_mutex_lock(&listener->_lock);
    AdamEPeerlessTestingState state = {
        .baseValid = listener->_baseValid,
        .baseCount = listener->_baseCount,
        .seenFirst = listener->_seenFirst,
        .prevPending = listener->_prevPending,
        .prevFromCache = listener->_prevFromCache,
        .prevPendingEntries = listener->_prevPendingEntries,
        .sent = listener->_sent,
        .quiet = listener->_quiet,
        .backoff = listener->_backoff,
        .writerCapacity = listener->_writer.capacity,
    };
    if (!inside)
        pthread_mutex_unlock(&listener->_lock);
    return state;
}

BOOL adame_peerless_testing_sizes_say_full(uint32_t baseCount, NSInteger size) {
    return AdamEPeerlessSizesSayFull(baseCount, size);
}

BOOL adame_peerless_testing_changes_large(NSUInteger changes, NSUInteger carried, NSUInteger structural,
                                          NSUInteger size) {
    return AdamEPeerlessChangesLarge(changes, carried, structural, size);
}

NSUInteger adame_peerless_testing_max_not_raised_changes(NSUInteger size) {
    return AdamEPeerlessMaxNotRaisedChanges(size);
}

int adame_peerless_testing_next_backoff(int backoff) {
    return AdamEPeerlessNextBackoff(backoff);
}
#endif
