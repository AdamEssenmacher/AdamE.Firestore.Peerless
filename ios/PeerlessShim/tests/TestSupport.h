// What the shim's test files share: how a result is recorded, the fixture comparison, and the stand-ins the tests pass
// to the shim in place of Firestore's own objects. GoldenFixtureTests.m holds main and the pass and failure counts.
#import <Foundation/Foundation.h>

#import <FirebaseFirestoreInternal/FIRDocumentChange.h>
#import <FirebaseFirestoreInternal/FIRListenerRegistration.h>

NS_ASSUME_NONNULL_BEGIN

/// Counts a pass or a failure and prints it; `detail` is printed only for a failure. Defined in GoldenFixtureTests.m.
void ListenerTestsRecord(BOOL ok, NSString *name, NSString *detail);

/// Compares `actual` with fixtures/wire/<name>.bin in `directory`, byte for byte, and records the result under the
/// fixture's name. A fixture that can't be read is a failure. Defined in GoldenFixtureTests.m.
void ExpectFixtureBytes(NSString *directory, NSString *name, NSData *actual);

void RunListenerTests(void);
/// `fixtures` is the fixtures/wire directory.
void RunChangesTests(NSString *fixtures);

/// A stand-in for the registration Firestore returns from a listen call. It counts the calls to -remove.
@interface AdamEPeerlessFakeRegistration : NSObject <FIRListenerRegistration>
@property(atomic) int removes;
@property(atomic, copy, nullable) void (^onRemove)(void);
@end

// Stand-ins for a query snapshot, its change lists and the query it came from, with only what the shim reads. A
// snapshot is the one a listener registered with metadata changes is handed, which is how a listener in changes mode
// registers: it has both of Firestore's change lists, and each document has its own pending writes. The
// writer and the listener are typed for FIR classes but only send these messages, so the stand-ins can carry data that
// makes them throw, and lists Firestore would never build. Pass one with an (id) cast. Some count how often the shim
// asked them for something that costs Firestore an allocation.
@interface PeerlessFakeMetadata : NSObject
@property(nonatomic) BOOL isFromCache;
@property(nonatomic) BOOL hasPendingWrites;
@end

@interface PeerlessFakeReference : NSObject
@property(nonatomic, copy) NSString *path;
@end

@interface PeerlessFakeDocument : NSObject
@property(nonatomic) PeerlessFakeMetadata *metadata;
@property(nonatomic) PeerlessFakeReference *reference;
@property(nonatomic) BOOL exists;
@property(nonatomic, nullable) NSDictionary *data;
+ (instancetype)documentWithPath:(NSString *)path exists:(BOOL)exists fromCache:(BOOL)fromCache
                hasPendingWrites:(BOOL)hasPendingWrites data:(nullable NSDictionary *)data;
@end

@class PeerlessFakeChange;

@interface PeerlessFakeQuerySnapshot : NSObject
@property(nonatomic) PeerlessFakeMetadata *metadata;
/// What the shim reads. Each read is counted in documentsReads; a test reads `held` instead.
@property(nonatomic) NSArray *documents;
/// The documents, without counting a read.
@property(nonatomic, readonly) NSArray<PeerlessFakeDocument *> *held;
@property(nonatomic, readonly) NSUInteger documentsReads;
/// The number of documents, unless a test sets it apart from them. Reading it is not a read of `documents`.
@property(nonatomic) NSInteger count;
/// The change list with metadata changes, which is what a listener in changes mode builds its frame from: every
/// document the view replaced, one whose pending state alone changed included. Nil unless a test (or the fake view)
/// sets it.
@property(nonatomic, nullable) NSArray<PeerlessFakeChange *> *changes;
/// The change list without metadata changes, which is what says whether Firestore would have raised the snapshot to
/// a listener registered without them. Unless a test (or the fake view) sets it, it is `changes`: a snapshot in which
/// no document's pending state alone changed has one list.
@property(nonatomic, nullable) NSArray<PeerlessFakeChange *> *changesWithoutMetadata;
/// Raised in place of either list, as Firestore raises when one of its assertions fails.
@property(nonatomic, nullable) NSException *changesFailure;
/// Raised in place of the list without metadata changes only.
@property(nonatomic, nullable) NSException *changesWithoutMetadataFailure;
/// What the shim reads: one of the two lists, or a failure raised. A call that asks for metadata changes is counted in
/// documentChangesReads, one that doesn't in changesWithoutMetadataReads.
- (nullable NSArray<PeerlessFakeChange *> *)documentChangesWithIncludeMetadataChanges:(BOOL)includeMetadataChanges;
/// As Firestore's: the list without metadata changes.
- (nullable NSArray<PeerlessFakeChange *> *)documentChanges;
@property(nonatomic, readonly) NSUInteger documentChangesReads;
@property(nonatomic, readonly) NSUInteger changesWithoutMetadataReads;
+ (instancetype)snapshotFromCache:(BOOL)fromCache hasPendingWrites:(BOOL)hasPendingWrites
                        documents:(NSArray<PeerlessFakeDocument *> *)documents;
@end

/// A stand-in for FIRDocumentChange. As there, NSNotFound is no index.
@interface PeerlessFakeChange : NSObject
@property(nonatomic) FIRDocumentChangeType type;
@property(nonatomic) NSUInteger oldIndex;
@property(nonatomic) NSUInteger newIndex;
/// What the shim reads. Each read is counted in documentReads (FIRDocumentChange makes a new object on every read); a
/// test reads `held` instead.
@property(nonatomic, nullable) PeerlessFakeDocument *document;
@property(nonatomic, readonly, nullable) PeerlessFakeDocument *held;
@property(nonatomic, readonly) NSUInteger documentReads;
/// A change whose type is the one its indexes mean: added without an old index, removed without a new one, modified
/// with both.
+ (instancetype)changeFromIndex:(NSUInteger)oldIndex toIndex:(NSUInteger)newIndex
                       document:(nullable PeerlessFakeDocument *)document;
@end

/// A stand-in for the FIRQuery (or, from +documentReference, the FIRDocumentReference) a listen function is given. It
/// registers nothing: it keeps the block the shim hands it, for the test to call as Firestore would, with stand-in
/// snapshots, from whatever thread it likes.
@interface PeerlessFakeQuery : NSObject
/// A stand-in that says it is a FIRDocumentReference, for adame_peerless_listen_document.
+ (instancetype)documentReference;
/// How often the shim asked it to listen.
@property(nonatomic, readonly) int listens;
/// The flag of the last listen call.
@property(nonatomic, readonly) BOOL includedMetadataChanges;
/// The shim's callback, once it has listened.
@property(nonatomic, readonly, copy, nullable) void (^listener)(id _Nullable snapshot, NSError *_Nullable error);
/// What the listen call returned to the shim.
@property(nonatomic, readonly, nullable) AdamEPeerlessFakeRegistration *registration;
@end

NS_ASSUME_NONNULL_END
