// The wire format encoder, exposed for the shim's own tests. Not part of the API .NET uses.
//
// It writes version 1.0 frames, and the version 1.1 frames of a query listener in changes mode: each of those carries
// a sequence, and a snapshot may be sent as only its changes since the listener's previous frame. The bytes are the
// Android writer's (FrameWriter.java).
#import <Foundation/Foundation.h>

@class FIRQuerySnapshot;
@class FIRDocumentSnapshot;
@class FIRQueryDocumentSnapshot;
@class FIRDocumentChange;

NS_ASSUME_NONNULL_BEGIN

typedef NS_ENUM(uint8_t, AdamEPeerlessFrameKind) {
    AdamEPeerlessFrameKindQuery = 1,
    AdamEPeerlessFrameKindDocument = 2,
    /// A query snapshot as its changes since the listener's previous frame, for a decoder that holds that frame.
    AdamEPeerlessFrameKindQueryChanges = 3,
};

typedef NS_ENUM(uint8_t, AdamEPeerlessSection) {
    AdamEPeerlessSectionMetadata = 1,
    AdamEPeerlessSectionDocuments = 2,
    /// In a changes-only frame, the sequence and the change list; in a full frame of changes mode, the sequence alone.
    AdamEPeerlessSectionChanges = 3,
};

/// The header's minor version in every frame of a listener in changes mode, full frames included.
static const uint8_t AdamEPeerlessMinorChanges = 1;
/// A changes-only frame with more structural changes than this is refused by decoders (Wire.MaxStructuralChanges in
/// .NET); such a snapshot is sent in full instead. A change is structural unless it replaces a document where it is
/// (a modification whose two indexes are equal): a removal, an addition and a modification that moves its document
/// each make a decoder shift its list, which is what the limit bounds. Replacements in place are not limited.
static const NSUInteger AdamEPeerlessMaxStructuralChanges = 1024;
/// The one bit of a changes-only frame's flags that has a meaning: the snapshot is one the listener the frame was
/// encoded for isn't shown, so the decoder applies it to the result it keeps and calls nobody.
static const uint8_t AdamEPeerlessChangesFlagNotRaised = 0x01;

/// Encodes snapshots into frames. Reused per listener: -reset keeps the buffer (-shrinkIfIdle gives back an oversized
/// one). Not thread-safe.
@interface AdamEPeerlessFrameWriter : NSObject

- (instancetype)initWithCapacity:(size_t)capacity NS_DESIGNATED_INITIALIZER;

- (void)writeQuerySnapshot:(FIRQuerySnapshot *)snapshot;
- (void)writeDocumentSnapshot:(FIRDocumentSnapshot *)snapshot;

/// A full query frame of a listener in changes mode: header minor 1, the two sections of -writeQuerySnapshot:, then
/// the sequence section. `sequence` is how many frames the listener sent before this one. Returns the number of
/// documents written.
- (NSUInteger)writeQuerySnapshot:(FIRQuerySnapshot *)snapshot sequence:(uint32_t)sequence;

/// A changes-only frame (kind 3): only the added and modified documents, in the changes' order, then where each change
/// takes a document from and puts it. The decoder rebuilds the whole result from the previous one, so the caller must
/// know that frame was sent and held `baseCount` documents.
///
/// `changes` is the snapshot's change list with metadata changes (-documentChangesWithIncludeMetadataChanges:YES), in
/// which a document whose pending state alone changed is a modification where the document is. `documents` is the
/// documents of the changes that have a new index, in the changes' order; each is written with its own flags, so with
/// its own pending writes. `fromCache` and `hasPendingWrites` are the snapshot's metadata and `newCount` the size of
/// its result, all passed as values so that this never touches the snapshot. `notRaised` sets the flag that tells the
/// decoder to apply the frame without showing the snapshot to anyone.
///
/// Raises NSInternalInconsistencyException, before anything is written and with the previous frame still in place, for
/// a frame a decoder would refuse: more than AdamEPeerlessMaxStructuralChanges structural changes (any number may
/// replace a document where it is), a change with neither index or with an index of INT32_MAX or more, a `documents`
/// count that is not the number of changes with a new index, or a count above INT32_MAX.
- (void)writeQueryChanges:(NSArray<FIRDocumentChange *> *)changes
                documents:(NSArray<FIRQueryDocumentSnapshot *> *)documents
                fromCache:(BOOL)fromCache
         hasPendingWrites:(BOOL)hasPendingWrites
                notRaised:(BOOL)notRaised
                 sequence:(uint32_t)sequence
                baseCount:(uint32_t)baseCount
                 newCount:(uint32_t)newCount;

// Building blocks, so tests can build frames from plain values in a fixed key order.
- (void)reset;
/// A version 1.0 header: -writeHeader:minor: with minor 0.
- (void)writeHeader:(AdamEPeerlessFrameKind)kind;
- (void)writeHeader:(AdamEPeerlessFrameKind)kind minor:(uint8_t)minor;
- (void)writeMetadataSectionFromCache:(BOOL)fromCache hasPendingWrites:(BOOL)hasPendingWrites;
/// The section that ends a full frame of changes mode. The sequence is four fixed bytes because it wraps past
/// INT32_MAX, which a varint can't hold.
- (void)writeSequenceSection:(uint32_t)sequence;
/// The start of a changes section's content, written inside the section; `changeCount` changes follow. `flags` is
/// written as it is given: 0, or AdamEPeerlessChangesFlagNotRaised. A count above INT32_MAX, the largest varint a
/// decoder reads, raises NSRangeException before anything is written.
- (void)writeChangesPrefixWithSequence:(uint32_t)sequence flags:(uint8_t)flags baseCount:(uint32_t)baseCount
                              newCount:(uint32_t)newCount changeCount:(uint32_t)changeCount;
/// One change, with indexes as FIRDocumentChange gives them: NSNotFound means none. No old index is an added document
/// (type 0), no new index a removed one (type 2), and both a modified one (type 1), which may also have moved. The
/// frame stores each index plus one, with 0 for none.
///
/// Neither index raises NSInvalidArgumentException. An index of INT32_MAX or more raises NSRangeException: index + 1
/// would be past the largest varint a decoder reads, 2^31 - 1. Both are raised before anything is written.
- (void)writeChangeFromIndex:(NSUInteger)oldIndex toIndex:(NSUInteger)newIndex;
- (void)beginSection:(AdamEPeerlessSection)section;
- (void)endSection;
/// Writes a document entry: path, flags, and (if it exists) the map body of `data` (nil means no fields).
- (void)writeDocumentPath:(NSString *)path exists:(BOOL)exists fromCache:(BOOL)fromCache
         hasPendingWrites:(BOOL)hasPendingWrites data:(nullable NSDictionary<NSString *, id> *)data;
/// Any value FIRDocumentSnapshot.data can hold; anything unrecognised is written as unsupported with its class name.
- (void)writeValue:(nullable id)value;
- (void)writeMapBody:(NSDictionary<NSString *, id> *)map;
- (void)writeReferencePath:(NSString *)path;
- (void)writeUnsupported:(NSString *)typeName;
- (void)writeString:(NSString *)value;
- (void)writeVarint:(uint32_t)value;
- (void)writeByte:(uint8_t)value;

@property(nonatomic, readonly) const uint8_t *bytes NS_RETURNS_INNER_POINTER;
@property(nonatomic, readonly) size_t length;
/// The buffer's current size. It grows as frames need, and only -shrinkIfIdle or -shrinkToCapacity: makes it smaller.
@property(nonatomic, readonly) size_t capacity;

/// Drops the content, and replaces the buffer with one of `capacity` bytes (at least 64) when that is smaller, then
/// also frees a string scratch larger than that. Unlike Android's shrinkTo it resets even when nothing shrinks, so call
/// it only between frames. If the smaller buffer can't be allocated the old one (and the scratch) is kept; it never
/// raises.
- (void)shrinkToCapacity:(size_t)capacity;
/// Call once the current frame has been delivered and its bytes are no longer read. After 8 frames in a row that each
/// needed under a quarter of a buffer above 1 MB, shrinks the buffer to fit the most any of them needed (the next
/// power of two, at least 64 KB). A frame's need is the most room it asked for while encoding, which can exceed its
/// length: a string reserves 3 bytes a character before converting. Any frame that needed more, or a buffer of 1 MB
/// or less, starts the count again. The Android shim has the same policy but judges by final length, which is exact
/// there because its strings reserve only their real byte count.
- (void)shrinkIfIdle;
/// How many small frames in a row -shrinkIfIdle has counted since the last one it judged large, or since it last shrank
/// the buffer. The listener reads it to leave its changes-only frames out of a run they would otherwise start.
@property(nonatomic, readonly) int smallFrames;
/// Whether to time -[FIRDocumentSnapshot data] (two clock reads per document). Off unless a listener is timed.
@property(nonatomic) BOOL timesData;
/// Wall time the last snapshot spent inside Firestore's -[FIRDocumentSnapshot data] (building the NSDictionary), when
/// timesData is on; 0 otherwise.
@property(nonatomic, readonly) uint64_t dataNanos;

@end

NS_ASSUME_NONNULL_END
