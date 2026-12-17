#import "PeerlessShim.h"
#import "AdamEPeerlessFrameWriter.h"
#ifdef ADAME_PEERLESS_TESTING
#import "AdamEPeerlessTesting.h"
#endif

#import <pthread.h>
#import <stdatomic.h>
#import <time.h>

#import <FirebaseFirestoreInternal/FIRDocumentReference.h>
#import <FirebaseFirestoreInternal/FIRDocumentSnapshot.h>
#import <FirebaseFirestoreInternal/FIRFirestore.h>
#import <FirebaseFirestoreInternal/FIRFirestoreErrors.h>
#import <FirebaseFirestoreInternal/FIRListenerRegistration.h>
#import <FirebaseFirestoreInternal/FIRQuery.h>
#import <FirebaseFirestoreInternal/FIRQuerySnapshot.h>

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
static AdamEPeerlessListener *AdamEPeerlessNewListener(void *context, adame_peerless_frame_callback onFrame,
                                                       adame_peerless_error_callback onError, BOOL timed) {
    AdamEPeerlessListener *listener = [AdamEPeerlessListener new];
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
            listener->_onFrame(listener->_context, listener->_writer.bytes, listener->_writer.length, timingArg);
            // Only now: .NET reads the bytes during the call, and a shrink frees them.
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

void *adame_peerless_listen_query(void *query, void *context, adame_peerless_frame_callback onFrame,
                                  adame_peerless_error_callback onError, int timed, int includeMetadataChanges,
                                  char *error, size_t errorCapacity,
                                  void **raised) {
    if (raised != NULL)
        *raised = NULL;
    id object = (__bridge id)query;
    if (object == nil || onFrame == NULL || onError == NULL || ![object isKindOfClass:[FIRQuery class]]) {
        AdamEPeerlessSetError(error, errorCapacity, @"Not a FIRQuery, or a callback is missing.");
        return NULL;
    }
    AdamEPeerlessListener *listener = AdamEPeerlessNewListener(context, onFrame, onError, timed != 0);
    __weak AdamEPeerlessListener *weak = listener;
    id<FIRListenerRegistration> registration = nil;
    @try {
        registration = [(FIRQuery *)object addSnapshotListenerWithIncludeMetadataChanges:includeMetadataChanges != 0
            listener:^(FIRQuerySnapshot *snapshot, NSError *error) {
            AdamEPeerlessListener *strong = weak; // keeps the listener alive while this callback runs
            if (strong != nil)
                AdamEPeerlessHandle(strong, snapshot, error, ^(AdamEPeerlessFrameWriter *writer) {
                    [writer writeQuerySnapshot:snapshot];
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
    AdamEPeerlessListener *listener = AdamEPeerlessNewListener(context, onFrame, onError, timed != 0);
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
    AdamEPeerlessListener *listener = AdamEPeerlessNewListener(context, onFrame, onError, timed);
    __weak AdamEPeerlessListener *weak = listener;
    *callback = ^(id snapshot, NSError *error, void (^encode)(AdamEPeerlessFrameWriter *writer)) {
        AdamEPeerlessListener *strong = weak;
        if (strong != nil)
            AdamEPeerlessHandle(strong, snapshot, error, encode);
    };
    AdamEPeerlessAttach(listener, registration);
    return (__bridge_retained void *)listener;
}
#endif
