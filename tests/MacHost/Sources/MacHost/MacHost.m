#import "MacHost.h"
#import "PeerlessMacNative.h"
#import <FirebaseCore/FirebaseCore.h>
#import <FirebaseFirestoreInternal/FirebaseFirestore.h>
#import <objc/runtime.h>

#define HostExport __attribute__((used, visibility("default")))

static dispatch_queue_t callbacks;
static BOOL captureNext;
static FIRDocumentSnapshotBlock captured;
static NSError *nextRejection;

static NSError *Error(const char *domain, int64_t code, const char *message) {
    return [NSError errorWithDomain:@(domain) code:(NSInteger)code
                           userInfo:@{NSLocalizedDescriptionKey: @(message)}];
}

@interface HostRegistration : NSObject <FIRListenerRegistration>
@end
@implementation HostRegistration
- (void)remove {
}
@end

// Swapped with Firestore's own methods, so after the swap each of these names calls the original.
@implementation FIRDocumentReference (MacHost)
- (id<FIRListenerRegistration>)
    macHost_addSnapshotListenerWithIncludeMetadataChanges:(BOOL)include
                                                 listener:(FIRDocumentSnapshotBlock)listener {
    if (!captureNext) return [self macHost_addSnapshotListenerWithIncludeMetadataChanges:include listener:listener];
    captureNext = NO;
    captured = listener;
    return [HostRegistration new];
}
@end

@implementation FIRWriteBatch (MacHost)
- (void)macHost_commitWithCompletion:(void (^)(NSError *))completion {
    NSError *rejection = nextRejection;
    if (!rejection) {
        [self macHost_commitWithCompletion:completion];
        return;
    }
    nextRejection = nil;
    dispatch_async(callbacks, ^{ completion(rejection); });
}
@end

static void Swap(Class type, SEL original, SEL replacement) {
    method_exchangeImplementations(class_getInstanceMethod(type, original), class_getInstanceMethod(type, replacement));
}

HostExport void mac_host_configure(void) {
    @autoreleasepool {
        adame_peerless_mac_abi_version(); // keeps the adapter in this image
        callbacks = dispatch_queue_create("peerless.tests", DISPATCH_QUEUE_SERIAL);
        FIROptions *options = [[FIROptions alloc] initWithGoogleAppID:@"1:123456789012:ios:0123456789abcdef"
                                                          GCMSenderID:@"123456789012"];
        options.projectID = @"demo-peerless";
        options.APIKey = @"AIzaSyA00000000000000000000000000000000"; // made up: only its format is checked
        [FIRApp configureWithOptions:options];
        FIRFirestoreSettings *settings = [FIRFirestoreSettings new];
        settings.cacheSettings = [FIRMemoryCacheSettings new];
        settings.dispatchQueue = callbacks;
        [FIRFirestore firestore].settings = settings;
        [[FIRFirestore firestore] disableNetworkWithCompletion:nil];

        Swap(FIRDocumentReference.class, @selector(addSnapshotListenerWithIncludeMetadataChanges:listener:),
            @selector(macHost_addSnapshotListenerWithIncludeMetadataChanges:listener:));
        Swap(FIRWriteBatch.class, @selector(commitWithCompletion:), @selector(macHost_commitWithCompletion:));
    }
}

HostExport void mac_host_capture_next_listener(void) {
    captureNext = YES;
}

HostExport void mac_host_fail_captured_listener(const char *domain, int64_t code, const char *message) {
    dispatch_sync(callbacks, ^{ captured(nil, Error(domain, code, message)); });
}

HostExport void mac_host_reject_next_batch(const char *domain, int64_t code, const char *message) {
    nextRejection = Error(domain, code, message);
}

// The shim only sends these messages, so the stand-ins can carry data that a real Firestore document couldn't.
@interface HostMetadata : NSObject
@property(nonatomic) BOOL isFromCache;
@property(nonatomic) BOOL hasPendingWrites;
@end
@implementation HostMetadata
@end

@interface HostReference : NSObject
@property(nonatomic, copy) NSString *path;
@end
@implementation HostReference
@end

@interface HostSnapshot : NSObject
@property(nonatomic) HostMetadata *metadata;
@property(nonatomic) HostReference *reference;
@property(nonatomic) BOOL exists;
@property(nonatomic) NSDictionary *data;
@end
@implementation HostSnapshot
@end

HostExport int32_t mac_host_send_refused_snapshot(void) {
    __weak HostSnapshot *weak = nil;
    @autoreleasepool {
        // Two keys that differ only in a lone surrogate would become the same UTF-8 key.
        unichar high[] = {'k', 0xD800};
        unichar low[] = {'k', 0xDC00};
        HostSnapshot *snapshot = [HostSnapshot new];
        snapshot.metadata = [HostMetadata new];
        snapshot.reference = [HostReference new];
        snapshot.reference.path = @"items/a";
        snapshot.exists = YES;
        snapshot.data = @{[NSString stringWithCharacters:high length:2]: @1,
                          [NSString stringWithCharacters:low length:2]: @2};
        weak = snapshot;
        dispatch_sync(callbacks, ^{ @autoreleasepool { captured((id)snapshot, nil); } });
    }
    return weak == nil;
}
