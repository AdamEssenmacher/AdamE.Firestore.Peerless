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
/// about the frame it last delivered, which is what a changes-only frame builds on. It is the Android shim's
/// PeerlessListeners.Encoder, field for field, and like everything else it is read and written only under `_lock`.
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

    // Changes mode only. With ADAME_PEERLESS_FRAMES_FULL all of it stays zero: only the two base flags are stored, as
    // NO, at the start of each callback.
    int _frames; // one of ADAME_PEERLESS_FRAMES_, fixed when the listener is created
    // About the last frame delivered: whether the next snapshot may be encoded against it, how many documents its
    // result had, and whether its snapshot had pending writes.
    BOOL _baseValid;
    uint32_t _baseCount;
    BOOL _basePending;
    // Frames delivered so far, which is the next frame's sequence. Wraps; the decoder compares modulo 2^32.
    uint32_t _sent;
    // ADAME_PEERLESS_FRAMES_CHANGES only. Firestore's change list costs about as much per change (measured on
    // Android) as encoding and decoding the document, so when most of a result keeps changing, asking for it is the
    // cost to avoid, and that has to be decided before its size is known. `_quiet` is how many snapshots that could
    // have been changes-only frames are still to be sent in full without asking; `_backoff` is how many the last large
    // list asked for, doubled by the next large list and forgotten at the first one that isn't. A snapshot sent that
    // way isn't looked at, so one that changed little is sent in full all the same and ends nothing: only a list that
    // was asked for can.
    int _quiet;
    int _backoff;
    // This callback's: whether the last frame delivered can be built on (taken at the start of every callback, which
    // clears `_baseValid`), and what the frame now in the writer makes of the fields above once it is delivered. A
    // snapshot that isn't delivered leaves them as they were.
    BOOL _usable;
    uint32_t _encodedCount;
    BOOL _encodedPending;
    BOOL _encodedChanges; // the frame in the writer is a changes-only frame
    BOOL _encodedOrdered; // it was encoded on the main thread, so the next frame may build on it
    int _encodedQuiet;
    int _encodedBackoff;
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

// One Firestore callback. `encode` writes the snapshot into the writer.
static void AdamEPeerlessHandle(AdamEPeerlessListener *listener, id snapshot, NSError *error,
                                void (^encode)(AdamEPeerlessFrameWriter *writer)) {
    PLSTrace(listener, "entry");
    pthread_mutex_lock(&listener->_lock);
    if (listener->_stopped) {
        pthread_mutex_unlock(&listener->_lock);
        return;
    }
    // Taken, not read: any way out of this callback that doesn't deliver a frame leaves the next snapshot without a
    // base, so it is encoded in full. (Always NO for a listener that isn't in changes mode.)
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
        @try {
            // Raised like the writer's own allocation failures, so it fails the listener the same way rather than
            // reaching .NET as an empty (malformed) frame.
            if (listener->_writer == nil)
                [NSException raise:NSMallocException format:@"Peerless could not allocate its frame buffer."];
            PLSTrace(listener, "encoding");
            encode(listener->_writer);
            if (listener->_writer.length > INT32_MAX)
                failure = [NSString stringWithFormat:@"The frame is %zu bytes, over the 2 GB limit.", listener->_writer.length];
        } @catch (NSException *exception) {
            failure = exception.reason ?: exception.name;
            raised = exception;
        }

        if (failure != nil) {
            PLSTrace(listener, "encode-error");
            removeAfterUnlock = AdamEPeerlessStopLocked(listener);
            listener->_onError(listener->_context, ADAME_PEERLESS_ENCODE_FAILED, failure.UTF8String, (__bridge void *)raised);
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
                listener->_basePending = listener->_encodedPending;
                // Only a frame sent on the main thread is a base: see AdamEPeerlessEncodeQuery.
                listener->_baseValid = listener->_encodedOrdered;
                listener->_quiet = listener->_encodedQuiet;
                listener->_backoff = listener->_encodedBackoff;
            }
            listener->_onFrame(listener->_context, listener->_writer.bytes, listener->_writer.length, timingArg);
            // Only now: .NET reads the bytes during the call, and a shrink frees them. A changes-only frame is usually
            // far smaller than its result's full frame, so its size says nothing about whether the buffer a full frame
            // needs has gone idle: it neither counts toward a shrink nor restarts the count.
            if (!changes)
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
static const int AdamEPeerlessMaxBackoff = 16;

// Whether a change list was costly enough to stop asking for a while: its entries and the documents it carries
// together outnumber the result, which for documents changed in place is more than half of it. A list of removals
// that leaves a small result counts too, because building the list was the cost. A list too long to send is judged
// the same way: over a result many times its length, the full frames a back-off sends would cost far more than the
// lists it saves.
static BOOL AdamEPeerlessChangesLarge(NSUInteger changes, NSUInteger carried, NSUInteger size) {
    return (uint64_t)changes + (uint64_t)carried > (uint64_t)size;
}

// How many snapshots to send in full without asking after one more large list: 1, 2, 4, 8, 16, 16, ...
static int AdamEPeerlessNextBackoff(int backoff) {
    return backoff == 0 ? 1 : MIN(2 * backoff, AdamEPeerlessMaxBackoff);
}

// Under the lock, from the query listener's callback. Leaves the snapshot's frame in the writer: its changes since
// the last frame delivered when that is safe, the whole result otherwise, and the whole result without looking for a
// while after most of one changed. It is the Android shim's Encoder.encodeQuery, line for line, with three rules of
// its own (the main thread, an index a frame can't hold, and a change whose type isn't the one its indexes mean).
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
    listener->_encodedOrdered = ordered;
    listener->_encodedQuiet = listener->_quiet;
    listener->_encodedBackoff = listener->_backoff;
    @try {
        // An empty base is sent in full: Firestore would list every document as added, in time linear in the result.
        // Pending writes on either side are sent in full too. A changes-only frame gives every document its
        // snapshot's one metadata, with nothing pending. And the change list leaves out a document whose pending state
        // is all that changed, though Firestore has replaced it with one whose data may differ in ways it doesn't
        // compare. With nothing pending before or after, a document the list doesn't mention is the one .NET already
        // holds, with one exception that this test doesn't close.
        //
        // The iOS SDK (read at 12.18.0) compares a document's numbers by value: an integer equals a double of the same
        // value, 0.0 equals -0.0 and every NaN equals every other, in any field, nested map, array or geo point. A
        // local write whose only difference is such a representation is no change of data to it, only of the
        // document's pending state.
        // A listener registered with metadata changes gets a snapshot with pending writes for it, which is sent in
        // full. A listener registered without gets no snapshot at all, for the write or for its acknowledgement, so
        // nothing was pending at the frame before or at the next one, and the list for the next one doesn't mention
        // the document. .NET then keeps the value it had, integer or double type included, until the document changes
        // in a way Firestore reports or a full frame is sent. (docs/wire-format.md says the same.)
        //
        // (The size test only keeps the casts below honest: a result is never that large.)
        if (listener->_usable && ordered && listener->_baseCount > 0 && !listener->_basePending && !pending
            && size >= 0 && size <= INT32_MAX) {
            NSArray<FIRDocumentChange *> *changes = nil;
            if (listener->_quiet > 0) {
                // Sent in full without asking for the list, which is the point: see _quiet.
                listener->_encodedQuiet = listener->_quiet - 1;
            } else {
                // Without metadata changes, whichever way the listener was registered: asking for them raises on a
                // listener registered without, and where a changes-only frame is allowed (nothing pending before or
                // after) the two lists are the same.
                @try {
                    changes = snapshot.documentChanges;
                } @catch (NSException *exception) {
                    // Firestore asserts its own invariants while building the list; the full frame doesn't need it.
                    changes = nil;
                }
            }
            if (changes != nil) {
                NSUInteger count = changes.count;
                // A list longer than a decoder accepts can't be a changes-only frame. It is still read, so that its
                // removals are counted for the back-off.
                BOOL fits = count <= AdamEPeerlessMaxChanges;
                uint32_t added = 0;
                uint32_t removed = 0;
                BOOL consistent = YES;
                // Read to its end even once it is known to contradict the snapshot, so every removal is counted.
                for (FIRDocumentChange *change in changes) {
                    NSUInteger oldIndex = change.oldIndex;
                    NSUInteger newIndex = change.newIndex;
                    BOOL hasOld = oldIndex != NSNotFound;
                    BOOL hasNew = newIndex != NSNotFound;
                    // A change's own type has to be the one its indexes mean, which is what the frame says.
                    FIRDocumentChangeType type = change.type;
                    if (!hasOld && !hasNew) {
                        consistent = NO;
                    } else if (!hasOld) {
                        added++;
                        if (type != FIRDocumentChangeTypeAdded)
                            consistent = NO;
                    } else if (!hasNew) {
                        removed++;
                        if (type != FIRDocumentChangeTypeRemoved)
                            consistent = NO;
                    } else if (type != FIRDocumentChangeTypeModified) {
                        consistent = NO;
                    }
                    // The frame stores index + 1, and the largest varint a decoder reads is 2^31 - 1.
                    if ((hasOld && oldIndex >= (NSUInteger)INT32_MAX) || (hasNew && newIndex >= (NSUInteger)INT32_MAX))
                        consistent = NO;
                    // The decoder gives every document of the result the snapshot's own metadata, and refuses a
                    // carried document that says otherwise. Read from SDK 12.18 and 13.0 this can't fail, but an app
                    // may run another version, and falling back here beats failing the listener there. Once the frame
                    // is lost the document isn't read at all: nothing else needs it, and reading it allocates.
                    if (hasNew && fits && consistent) {
                        FIRQueryDocumentSnapshot *document = change.document;
                        FIRSnapshotMetadata *own = document.metadata;
                        if (own.hasPendingWrites || own.isFromCache != fromCache)
                            consistent = NO;
                        else
                            [listener->_carried addObject:document];
                    }
                }
                NSUInteger carried = count - removed;
                if (listener->_frames == ADAME_PEERLESS_FRAMES_CHANGES) {
                    listener->_encodedBackoff = AdamEPeerlessChangesLarge(count, carried, (NSUInteger)size)
                        ? AdamEPeerlessNextBackoff(listener->_backoff) : 0;
                    listener->_encodedQuiet = listener->_encodedBackoff;
                }
                // The list is paid for by now. For documents changed in place, a changes-only frame made from it was
                // measured on Android to cost about what the full frame does even when it carries the whole result, so
                // nothing is gained by falling back. (Not measured: documents that move, are added or removed.)
                if (fits && consistent && (int64_t)listener->_baseCount + added - removed == (int64_t)size) {
                    [writer writeQueryChanges:changes documents:listener->_carried fromCache:fromCache
                                     sequence:listener->_sent baseCount:listener->_baseCount newCount:(uint32_t)size];
                    listener->_encodedCount = (uint32_t)size;
                    listener->_encodedPending = NO;
                    listener->_encodedChanges = YES;
                    return;
                }
            }
        }
        // The base's count is the number of documents the frame holds, so it is the writer's and not `size`.
        NSUInteger written = [writer writeQuerySnapshot:snapshot sequence:listener->_sent];
        listener->_encodedCount = (uint32_t)written;
        listener->_encodedPending = pending;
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
    __weak AdamEPeerlessListener *weak = listener;
    id<FIRListenerRegistration> registration = nil;
    @try {
        registration = [(FIRQuery *)object addSnapshotListenerWithIncludeMetadataChanges:includeMetadataChanges != 0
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
        .basePending = listener->_basePending,
        .sent = listener->_sent,
        .quiet = listener->_quiet,
        .backoff = listener->_backoff,
        .writerCapacity = listener->_writer.capacity,
    };
    if (!inside)
        pthread_mutex_unlock(&listener->_lock);
    return state;
}

BOOL adame_peerless_testing_changes_large(NSUInteger changes, NSUInteger carried, NSUInteger size) {
    return AdamEPeerlessChangesLarge(changes, carried, size);
}

int adame_peerless_testing_next_backoff(int backoff) {
    return AdamEPeerlessNextBackoff(backoff);
}
#endif
