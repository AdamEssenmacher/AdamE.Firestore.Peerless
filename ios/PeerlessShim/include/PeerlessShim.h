// Peerless iOS shim: listens to Firestore through the app's own FirebaseFirestore, encodes each snapshot into one
// wire format frame (docs/wire-format.md) on Firestore's callback queue, and hands it to .NET in one call. A document
// listener, and a query listener of full frames, sends version 1.0. A query listener in changes mode
// (adame_peerless_listen_query_frames), which is what .NET uses for a query whose callbacks run on the main queue,
// sends version 1.1: a snapshot may then go as only its changes since the listener's previous frame.
//
// A plain C API, so .NET reaches it through [DllImport("__Internal")] and function pointers: no registrar types and no
// managed peer per snapshot. Every symbol is prefixed adame_peerless_ (Objective-C classes: AdamEPeerless).
//
// Contract (the same as the Android shim's .NET listener):
// - Callbacks for one listener never overlap: each runs under the listener's lock, even on a concurrent callback
//   queue (GCD can't tell a concurrent queue from a serial one, so the shim doesn't try to reject one). On a
//   concurrent queue they can still arrive out of order: Firestore queues each snapshot as its own block. That is
//   why a listener in changes mode (adame_peerless_listen_query_frames) sends a changes-only frame only from a
//   callback on the main thread, and never builds one on a frame it sent off the main thread.
// - A snapshot from Firestore is one on_frame call, except for a listener in changes mode, which is handed snapshots
//   the app didn't ask for (see adame_peerless_listen_query_frames) and sends nothing for some of them: no on_frame,
//   and nothing else either.
// - The first error is the last callback: the listener mutes itself (no callback starts after it), calls on_error, and
//   removes its Firestore registration once on_error has returned and the listener's lock is released.
// - After adame_peerless_listener_remove returns, no callback starts, and one that was running on another thread has
//   finished (remove waits for it). Called from inside a callback, on the callback's thread, remove returns at once
//   and the running callback is the last.
// - Listening waits for a first callback already in flight: the listen call takes the listener's lock to store the
//   registration, so if Firestore starts delivering on another thread before it returns, it waits for that callback
//   (the same reason Dispose waits). On the main queue, listening from the main thread, this can't happen.
// - `release` runs exactly once, when no callback can still use the context: inside remove, or, when remove is called
//   from inside a callback, right after that callback returns.
// - Firestore's own registration is never removed while the listener's lock is held. Firestore holds its listener
//   mutex while it calls the callback, which waits for our lock, so removing under our lock deadlocks (found by the
//   benchmark's dispose race and reproduced in tests/ListenerTests.m).
#ifndef ADAME_PEERLESS_SHIM_H
#define ADAME_PEERLESS_SHIM_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

/// Measurement of the frame being delivered. Clock: adame_peerless_now_nanos.
typedef struct adame_peerless_frame_timing {
    uint64_t start_nanos;       // when the callback took the listener's lock (any wait for it isn't counted)
    uint64_t start_cpu_nanos;   // the callback thread's CPU time then
    uint64_t encode_nanos;      // wall time spent encoding
    uint64_t encode_cpu_nanos;  // thread CPU time spent encoding
    uint64_t data_nanos;        // of encode_nanos, the time inside Firestore's -[FIRDocumentSnapshot data]
} adame_peerless_frame_timing;

/// One encoded snapshot. `data` and `timing` are valid only during the call. `timing` is NULL for untimed listeners.
typedef void (*adame_peerless_frame_callback)(void *context, const uint8_t *data, size_t length,
                                              const adame_peerless_frame_timing *timing);

/// The listener failed and has stopped. `code` is Firestore's FIRFirestoreErrorCode (gRPC numbering) when the error is
/// in FIRFirestoreErrorDomain, 2 (unknown) for any other NSError, and -1 when the shim itself could not encode a
/// snapshot. `message` is UTF-8, valid only during the call. `native` is the Objective-C object behind the failure,
/// borrowed for the call (retain it to keep it): Firestore's NSError, the NSException the encoder raised, or NULL when
/// there is none (Firestore sent neither a snapshot nor an error, or a frame went over 2 GB).
typedef void (*adame_peerless_error_callback)(void *context, int32_t code, const char *message, void *native);

/// Releases the context once nothing can use it again (see the contract above).
typedef void (*adame_peerless_release_callback)(void *context);

/// The shim's code for "could not encode a snapshot" (a value it refuses, a frame over 2 GB, or memory it couldn't
/// allocate).
#define ADAME_PEERLESS_ENCODE_FAILED (-1)

/// Listens to a FIRQuery (passed as its Objective-C object pointer). Returns the listener, or NULL if `query` isn't
/// a FIRQuery. Callbacks run on the Firestore instance's callback queue (the main queue unless the app chose
/// another). Pass nonzero `include_metadata_changes` to receive metadata-only changes. With `timed` nonzero the
/// listener measures each frame (a few clock reads, plus two per document) and passes the adame_peerless_frame_timing
/// as on_frame's `timing` argument; production listeners pass 0, take no clock reads, and receive `timing` == NULL.
/// If Firestore refuses the query (it raises for, e.g., limit(toLast:) without an orderBy, or a terminated instance),
/// returns NULL and writes the reason, UTF-8 and NUL-terminated, into `error` (up to `error_capacity` bytes). If
/// Firestore raised, `*exception` receives that NSException, retained: the caller owns it and must release it. Otherwise
/// `*exception` is set to NULL. `exception` itself may be NULL. Nothing is left registered and the context is not
/// referenced.
void *adame_peerless_listen_query(void *query, void *context, adame_peerless_frame_callback on_frame,
                                  adame_peerless_error_callback on_error, int timed, int include_metadata_changes,
                                  char *error, size_t error_capacity,
                                  void **exception);

/// What a query listener sends: the values of adame_peerless_listen_query_frames's `frames`. The numbers are the
/// Android shim's FRAMES_FULL, FRAMES_CHANGES and FRAMES_CHANGES_ALWAYS.
#define ADAME_PEERLESS_FRAMES_FULL 0            // version 1.0 frames, as adame_peerless_listen_query
#define ADAME_PEERLESS_FRAMES_CHANGES 1         // version 1.1: changes-only frames, with the back-off (what ships)
#define ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS 2  // version 1.1: as CHANGES but never backing off; snapshots the sizes
                                                // alone send in full still are (tests)

/// As adame_peerless_listen_query, with `frames` choosing what the listener sends (docs/wire-format.md, version
/// 1.1). With ADAME_PEERLESS_FRAMES_FULL it is adame_peerless_listen_query: the listener is registered with exactly
/// the `include_metadata_changes` it is passed and writes version 1.0. An unknown value registers nothing: NULL, with
/// the reason in `error` and `*exception` NULL.
///
/// In the two changes modes every frame is version 1.1 and carries a sequence, and a snapshot may be sent as only its
/// changes since the listener's previous frame. The receiver must decode each frame, in the order on_frame delivers
/// them, against one state per listener. A changes-only frame is sent only from a callback that runs on the main
/// thread, and only when the frame before it was sent there too: any other callback that sends a frame sends the
/// whole result, because on a concurrent queue Firestore's snapshots may arrive out of order and the shim can't tell a
/// serial queue from one (see the contract above).
///
/// In the two changes modes the listener is registered with Firestore WITH metadata changes, whatever
/// `include_metadata_changes` says. Only then is the shim handed every document Firestore replaces: a listener
/// registered without is never told of a document whose pending state alone changed, though its data may differ in
/// ways Firestore's comparison leaves out (an integer and a double of the same value, on iOS).
/// `include_metadata_changes` is still what the app asked for, and decides which snapshots the app is shown. With it
/// nonzero that is every one. With 0 it is the snapshots Firestore itself would have raised to a listener registered
/// without metadata changes: the first, and after it each one whose change list without metadata changes isn't
/// empty. "The first" is the first callback to run, so this is exact on a queue that delivers in order (the main queue,
/// or any serial queue); on a concurrent queue a later snapshot can overtake Firestore's initial one and be taken for
/// the first. For a snapshot the app isn't shown the shim either sends nothing (no on_frame call at all, and no
/// sequence number used), or sends a changes-only frame whose flags say "not raised", which the receiver must apply to
/// the result it keeps without calling the app. A full frame is always one the app is shown.
///
/// Two things follow for the app: Firestore's snapshots-in-sync event also fires for the metadata-only updates of
/// such a query, and each of those updates costs one callback on Firestore's callback queue.
void *adame_peerless_listen_query_frames(void *query, void *context, adame_peerless_frame_callback on_frame,
                                         adame_peerless_error_callback on_error, int timed,
                                         int include_metadata_changes, int frames,
                                         char *error, size_t error_capacity,
                                         void **exception);

/// Listens to a FIRDocumentReference. Same contract as adame_peerless_listen_query.
void *adame_peerless_listen_document(void *document, void *context, adame_peerless_frame_callback on_frame,
                                     adame_peerless_error_callback on_error, int timed, int include_metadata_changes,
                                     char *error, size_t error_capacity,
                                     void **exception);

/// Stops the listener (see the contract above) and invalidates the listener pointer. Safe from any thread, and more
/// than once per listener is a caller error.
void adame_peerless_listener_remove(void *listener, adame_peerless_release_callback release);

/// The version of this C API: the declarations above and their contract (the signatures, the layout of
/// adame_peerless_frame_timing, and what the arguments mean: error codes, which objects are borrowed or retained, when
/// `timing` is NULL, when `release` runs), plus what the version getters below return. Bump it with any change to
/// them, and Native.AbiVersion in src/AdamE.Firestore.Peerless.iOS/Native.cs with it (scripts/test-ios-shim.sh checks
/// the two agree). .NET checks it before the first listen, so a stale or prebuilt xcframework fails with a clear error
/// instead of calling a callback with the wrong arguments or misreading a version.
///
/// 5: adame_peerless_listen_query_frames in a changes mode registers with metadata changes whatever
/// `include_metadata_changes` says, which now only says what the app asked for; a snapshot may produce no on_frame
/// call; and a changes-only frame has a flags byte, the snapshot's own pending writes and each carried document's
/// (wire format 1.1 as revised, which the .NET decoder of version 4 refuses).
#define ADAME_PEERLESS_ABI_VERSION 5

/// ADAME_PEERLESS_ABI_VERSION as this shim was compiled.
int32_t adame_peerless_abi_version(void);

/// The Firebase iOS SDK version the shim was compiled against (for example "13.3.0.1").
const char *adame_peerless_compiled_firebase_version(void);

/// The version of the FirebaseFirestoreInternal framework the app actually loaded, from its bundle's
/// CFBundleShortVersionString (Firestore has no public version API), or "" if that bundle has none. "static" when
/// Firestore is statically linked into the app or into another framework (the bundle holding it has no
/// CFBundleExecutable, or one other than FirebaseFirestoreInternal), since that bundle carries its own binary's
/// version, not Firestore's. An ABI break (a symbol the shim uses gone) fails earlier, when dyld loads the app, before
/// any version check can run.
const char *adame_peerless_runtime_firestore_version(void);

/// The shim's monotonic clock (CLOCK_UPTIME_RAW), in nanoseconds.
uint64_t adame_peerless_now_nanos(void);

/// The calling thread's CPU time, in nanoseconds.
uint64_t adame_peerless_thread_cpu_nanos(void);

#ifdef __cplusplus
}
#endif

#endif
