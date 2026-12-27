#import "PeerlessMacNative.h"
#import "PeerlessShim.h"
#import <FirebaseCore/FIRTimestamp.h>
#import <FirebaseFirestoreInternal/FirebaseFirestore.h>
#import <xlocale.h>

#define MacExport __attribute__((used, visibility("default")))

// A failed listener or batch. `code` is the shim's (PeerlessShim.h), or 0 for an accepted batch. `type`, `domain` and
// `nativeCode` describe the NSError behind the failure, and are NULL, NULL and 0 when there is none. The strings are
// UTF-8, valid only during the call.
typedef void (*MacErrorCallback)(void *context, int32_t code, const char *message,
    const char *type, const char *domain, int64_t nativeCode);

// Bump this with any change to the exported functions or their callbacks, and AbiVersion in PeerlessFirestore.cs with
// it. The host image is built separately from the managed assembly, so either can be older than the other.
MacExport int32_t adame_peerless_mac_abi_version(void) {
    return 2;
}

static void Invalid(NSString *reason) {
    [NSException raise:NSInvalidArgumentException format:@"%@", reason];
}

static id Parse(const char *json) {
    NSError *error = nil;
    id value = [NSJSONSerialization JSONObjectWithData:[NSData dataWithBytes:json length:strlen(json)]
                                               options:0 error:&error];
    if (!value) Invalid(error.localizedDescription);
    return value;
}

static id Convert(id value, FIRFirestore *store) {
    if ([value isKindOfClass:NSArray.class]) {
        NSMutableArray *items = [NSMutableArray array];
        for (id item in value) [items addObject:Convert(item, store)];
        return items;
    }
    if (![value isKindOfClass:NSDictionary.class]) return value;

    NSDictionary *tag = value;
    if (tag[@"reference"]) return [store documentWithPath:tag[@"reference"]];
    if (tag[@"timestamp"]) {
        NSArray<NSNumber *> *parts = tag[@"timestamp"];
        return [[FIRTimestamp alloc] initWithSeconds:parts[0].longLongValue nanoseconds:parts[1].intValue];
    }
    // .NET writes the number with a dot whatever the culture. In the C locale (the NULL), not the process's own: where
    // that has a decimal comma, strtod stops at the dot and returns the whole part.
    if (tag[@"double"]) return @(strtod_l([tag[@"double"] UTF8String], NULL, NULL));
    if (tag[@"increment"]) return [FIRFieldValue fieldValueForIntegerIncrement:[tag[@"increment"] longLongValue]];
    if (tag[@"serverTimestamp"]) return [FIRFieldValue fieldValueForServerTimestamp];
    Invalid(@"Unknown Firestore value tag.");
    return nil;
}

static void WriteError(char *error, size_t capacity, NSString *text) {
    if (capacity) snprintf(error, capacity, "%s", text.UTF8String ?: "Unknown Firestore error.");
}

// The exported functions run on the caller's thread, which may have no autorelease pool or drain it much later. Each
// one drains its own, so a long loop of calls doesn't keep every request's Foundation objects.
MacExport int32_t adame_peerless_mac_use_emulator(const char *host, int32_t port, char *error, size_t capacity) {
    @autoreleasepool {
        @try {
            FIRFirestore *store = [FIRFirestore firestore];
            [store useEmulatorWithHost:@(host) port:port];
            FIRFirestoreSettings *settings = store.settings;
            settings.sslEnabled = NO;
            store.settings = settings;
            return 1;
        } @catch (NSException *failure) {
            WriteError(error, capacity, failure.reason);
            return 0;
        }
    }
}

static void ReportError(void *context, MacErrorCallback callback, int32_t code, const char *message, id native) {
    NSError *error = [native isKindOfClass:NSError.class] ? native : nil;
    callback(context, code, message, error ? "NSError" : NULL, error.domain.UTF8String, error.code);
}

// The shim's context for one listener. The shim passes errors as objects, which .NET has no peers for here, so its
// callbacks come through this file first.
typedef struct {
    void *context;
    adame_peerless_frame_callback onFrame;
    MacErrorCallback onError;
    adame_peerless_release_callback release;
} MacListener;

static void OnFrame(void *context, const uint8_t *data, size_t length, const adame_peerless_frame_timing *timing) {
    MacListener *listener = context;
    listener->onFrame(listener->context, data, length, timing);
}

static void OnError(void *context, int32_t code, const char *message, void *native) {
    MacListener *listener = context;
    ReportError(listener->context, listener->onError, code, message, (__bridge id)native);
}

static void OnRelease(void *context) {
    MacListener *listener = context;
    listener->release(listener->context);
    free(listener);
}

static FIRFieldPath *FieldPath(NSString *name) {
    return [[FIRFieldPath alloc] initWithFields:[name componentsSeparatedByString:@"."]];
}

MacExport void adame_peerless_mac_post(void *context, void (*callback)(void *)) {
    @autoreleasepool {
        dispatch_queue_t queue = [FIRFirestore firestore].settings.dispatchQueue;
        dispatch_queue_t main = dispatch_get_main_queue();
        dispatch_block_t deliver = ^{ callback(context); };
        if (queue == main) dispatch_async(main, deliver);
        else dispatch_async(main, ^{ dispatch_async(queue, deliver); });
    }
}

// Returns the listener, retained for adame_peerless_mac_remove. `release` runs once, when no callback can still use the
// context. If this returns NULL the context isn't referenced and `release` doesn't run.
MacExport void *adame_peerless_mac_listen(const char *path, const char *json, void *context,
    adame_peerless_frame_callback onFrame, MacErrorCallback onError, adame_peerless_release_callback release,
    int32_t includeMetadata, char *error, size_t capacity) {
    @autoreleasepool {
        MacListener *listener = malloc(sizeof *listener);
        if (!listener) {
            WriteError(error, capacity, @"Out of memory.");
            return NULL;
        }
        *listener = (MacListener){context, onFrame, onError, release};
        void *created = NULL;
        @try {
            FIRFirestore *store = [FIRFirestore firestore];
            if (!json) {
                created = adame_peerless_listen_document((__bridge void *)[store documentWithPath:@(path)],
                    listener, OnFrame, OnError, 0, includeMetadata, error, capacity, NULL);
            } else {
                NSDictionary *spec = Parse(json);
                FIRQuery *query = [store collectionWithPath:@(path)];
                for (NSArray *filter in spec[@"filters"]) {
                    FIRFieldPath *field = FieldPath(filter[0]);
                    query = [query queryWhereFieldPath:field isEqualTo:Convert(filter[1], store)];
                }
                if (spec[@"order"]) {
                    FIRFieldPath *field = FieldPath(spec[@"order"]);
                    query = [query queryOrderedByFieldPath:field descending:[spec[@"descending"] boolValue]];
                }
                if (spec[@"limit"]) query = [query queryLimitedTo:[spec[@"limit"] integerValue]];
                created = adame_peerless_listen_query((__bridge void *)query, listener, OnFrame, OnError,
                    0, includeMetadata, error, capacity, NULL);
            }
        } @catch (NSException *failure) {
            WriteError(error, capacity, failure.reason);
        }
        if (!created) free(listener);
        return created;
    }
}

MacExport void adame_peerless_mac_remove(void *listener) {
    @autoreleasepool {
        adame_peerless_listener_remove(listener, OnRelease);
    }
}

MacExport int32_t adame_peerless_mac_commit(const char *json, void *context, MacErrorCallback callback,
    char *error, size_t capacity) {
    @autoreleasepool {
        @try {
            FIRFirestore *store = [FIRFirestore firestore];
            FIRWriteBatch *batch = [store batch];
            for (NSDictionary *write in Parse(json)) {
                FIRDocumentReference *document = [store documentWithPath:write[@"path"]];
                NSString *kind = write[@"kind"];
                if ([kind isEqualToString:@"delete"]) {
                    [batch deleteDocument:document];
                    continue;
                }

                NSMutableDictionary *fields = [NSMutableDictionary dictionary];
                NSDictionary *values = write[@"fields"];
                for (NSString *name in values) fields[name] = Convert(values[name], store);
                if ([kind isEqualToString:@"set"]) [batch setData:fields forDocument:document];
                else if ([kind isEqualToString:@"merge"]) [batch setData:fields forDocument:document merge:YES];
                else if ([kind isEqualToString:@"update"]) [batch updateData:fields forDocument:document];
                else Invalid(@"Unknown Firestore write kind.");
            }
            [batch commitWithCompletion:^(NSError *failure) {
                int32_t code = !failure ? 0 : [failure.domain isEqualToString:FIRFirestoreErrorDomain]
                    ? (int32_t)failure.code : (int32_t)FIRFirestoreErrorCodeUnknown;
                ReportError(context, callback, code, failure.localizedDescription.UTF8String, failure);
            }];
            return 1;
        } @catch (NSException *failure) {
            WriteError(error, capacity, failure.reason);
            return 0;
        }
    }
}
