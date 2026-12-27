// Test-only entry points into the shim's listener (not shipped in the xcframework's headers). They drive the same
// lock, stop, error and release code as a Firestore listener, with the test playing Firestore: it supplies a stand-in
// registration and calls the listener's callback block itself, from whatever thread or queue it likes.
#import <Foundation/Foundation.h>

#import "AdamEPeerlessFrameWriter.h"
#import "PeerlessShim.h"

@protocol FIRListenerRegistration;

NS_ASSUME_NONNULL_BEGIN

/// What Firestore would call: the snapshot (nil on error), the error, and how to encode the snapshot.
typedef void (^AdamEPeerlessTestingCallback)(id _Nullable snapshot, NSError *_Nullable error,
                                             void (^encode)(AdamEPeerlessFrameWriter *writer));

/// Creates a listener as adame_peerless_listen_query does, attached to `registration`, except that the caller chooses
/// `timed` (the listen functions' `timed` argument): YES delivers adame_peerless_frame_timing with each frame, NO
/// delivers NULL timing. `*callback` receives the block to call in place of Firestore; it holds the listener weakly,
/// as Firestore's block does.
void *adame_peerless_testing_listen(void *context, adame_peerless_frame_callback on_frame,
                                    adame_peerless_error_callback on_error, id<FIRListenerRegistration> registration,
                                    BOOL timed, AdamEPeerlessTestingCallback _Nullable *_Nonnull callback);

/// Makes the next listener created (by any listen function) start without a frame writer, as when its buffer can't be
/// allocated.
void adame_peerless_testing_fail_next_writer_allocation(void);

/// What a listener in changes mode knows (all zero for any other listener), and its writer's buffer size. About the
/// frame it last delivered: whether the next snapshot may build on it and how many documents its result had. About
/// the snapshot it last saw, sent or not: that there was one, its two metadata flags, and, if it had pending writes,
/// how many entries the change list built for it had (0 if none was built, or if it had no pending writes). Then how
/// many frames were delivered, and the back-off (snapshots still to be sent in full without asking what changed, and
/// how many the last large change list asked for).
typedef struct {
    BOOL baseValid;
    uint32_t baseCount;
    BOOL seenFirst;
    BOOL prevPending;
    BOOL prevFromCache;
    NSUInteger prevPendingEntries;
    uint32_t sent;
    int quiet;
    int backoff;
    size_t writerCapacity;
} AdamEPeerlessTestingState;

/// `listener` is what a listen function returned, not yet removed. Reads without locking when called on the thread
/// that is inside this listener's callback (from on_frame or on_error), and under the listener's lock otherwise.
AdamEPeerlessTestingState adame_peerless_testing_state(void *listener);

/// The listener's rules that are static in the shim. Whether the sizes of the base and of the new result alone say
/// the snapshot is sent in full; whether a change list of `changes` entries, of which `structural` are not
/// replacements in place, that carries `carried` documents is large for a result of `size`; the longest change list
/// that is sent for a snapshot the app isn't shown, over a result of `size`; and how long the back-off is after one
/// more large list.
BOOL adame_peerless_testing_sizes_say_full(uint32_t baseCount, NSInteger size);
BOOL adame_peerless_testing_changes_large(NSUInteger changes, NSUInteger carried, NSUInteger structural,
                                          NSUInteger size);
NSUInteger adame_peerless_testing_max_not_raised_changes(NSUInteger size);
int adame_peerless_testing_next_backoff(int backoff);

NS_ASSUME_NONNULL_END
