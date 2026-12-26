// The stand-ins declared in TestSupport.h.
#import "TestSupport.h"

#import <FirebaseFirestoreInternal/FIRDocumentReference.h>
#import <FirebaseFirestoreInternal/FIRQuery.h>

@implementation AdamEPeerlessFakeRegistration
- (void)remove {
    self.removes += 1;
    if (self.onRemove != nil)
        self.onRemove();
}
@end

@implementation PeerlessFakeMetadata
@end

@implementation PeerlessFakeReference
@end

@implementation PeerlessFakeDocument
+ (instancetype)documentWithPath:(NSString *)path exists:(BOOL)exists fromCache:(BOOL)fromCache
                hasPendingWrites:(BOOL)hasPendingWrites data:(NSDictionary *)data {
    PeerlessFakeDocument *document = [self new];
    document.metadata = [PeerlessFakeMetadata new];
    document.metadata.isFromCache = fromCache;
    document.metadata.hasPendingWrites = hasPendingWrites;
    document.reference = [PeerlessFakeReference new];
    document.reference.path = path;
    document.exists = exists;
    document.data = data;
    return document;
}
@end

@implementation PeerlessFakeQuerySnapshot {
    BOOL _countSet;
}
@synthesize documents = _documents;
@synthesize count = _count;

- (NSArray *)documents {
    _documentsReads++;
    return _documents;
}

- (NSArray<PeerlessFakeDocument *> *)held {
    return _documents;
}

- (NSInteger)count {
    return _countSet ? _count : (NSInteger)_documents.count;
}

- (void)setCount:(NSInteger)count {
    _count = count;
    _countSet = YES;
}

- (NSArray<PeerlessFakeChange *> *)documentChangesWithIncludeMetadataChanges:(BOOL)includeMetadataChanges {
    if (includeMetadataChanges)
        _documentChangesReads++;
    else
        _changesWithoutMetadataReads++;
    if (self.changesFailure != nil)
        @throw self.changesFailure;
    if (includeMetadataChanges)
        return self.changes;
    if (self.changesWithoutMetadataFailure != nil)
        @throw self.changesWithoutMetadataFailure;
    return self.changesWithoutMetadata ?: self.changes;
}

- (NSArray<PeerlessFakeChange *> *)documentChanges {
    return [self documentChangesWithIncludeMetadataChanges:NO];
}

+ (instancetype)snapshotFromCache:(BOOL)fromCache hasPendingWrites:(BOOL)hasPendingWrites
                        documents:(NSArray<PeerlessFakeDocument *> *)documents {
    PeerlessFakeQuerySnapshot *snapshot = [self new];
    snapshot.metadata = [PeerlessFakeMetadata new];
    snapshot.metadata.isFromCache = fromCache;
    snapshot.metadata.hasPendingWrites = hasPendingWrites;
    snapshot.documents = documents;
    return snapshot;
}
@end

@implementation PeerlessFakeChange
@synthesize document = _document;

- (PeerlessFakeDocument *)document {
    _documentReads++;
    return _document;
}

- (PeerlessFakeDocument *)held {
    return _document;
}

+ (instancetype)changeFromIndex:(NSUInteger)oldIndex toIndex:(NSUInteger)newIndex
                       document:(PeerlessFakeDocument *)document {
    PeerlessFakeChange *change = [self new];
    change.type = oldIndex == NSNotFound ? FIRDocumentChangeTypeAdded
        : newIndex == NSNotFound ? FIRDocumentChangeTypeRemoved : FIRDocumentChangeTypeModified;
    change.oldIndex = oldIndex;
    change.newIndex = newIndex;
    change.document = document;
    return change;
}
@end

@implementation PeerlessFakeQuery {
    BOOL _document;
}

+ (instancetype)documentReference {
    PeerlessFakeQuery *reference = [self new];
    reference->_document = YES;
    return reference;
}

// The listen functions refuse anything that doesn't say it is the class they listen to.
- (BOOL)isKindOfClass:(Class)type {
    return type == (_document ? [FIRDocumentReference class] : [FIRQuery class]) || [super isKindOfClass:type];
}

- (id<FIRListenerRegistration>)addSnapshotListenerWithIncludeMetadataChanges:(BOOL)includeMetadataChanges
                                                                   listener:(void (^)(id, NSError *))listener {
    _listens++;
    _includedMetadataChanges = includeMetadataChanges;
    _listener = [listener copy];
    _registration = [AdamEPeerlessFakeRegistration new];
    return _registration;
}
@end
