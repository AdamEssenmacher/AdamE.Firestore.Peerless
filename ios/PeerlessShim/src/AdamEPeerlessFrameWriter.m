#import "AdamEPeerlessFrameWriter.h"

#import <time.h>

#import <FirebaseCore/FIRTimestamp.h>
#import <FirebaseFirestoreInternal/FIRDocumentChange.h>
#import <FirebaseFirestoreInternal/FIRDocumentReference.h>
#import <FirebaseFirestoreInternal/FIRDocumentSnapshot.h>
#import <FirebaseFirestoreInternal/FIRGeoPoint.h>
#import <FirebaseFirestoreInternal/FIRQuerySnapshot.h>
#import <FirebaseFirestoreInternal/FIRSnapshotMetadata.h>

enum {
    PLSTagNull = 0,
    PLSTagFalse = 1,
    PLSTagTrue = 2,
    PLSTagInteger = 3,
    PLSTagDouble = 4,
    PLSTagString = 5,
    PLSTagBytes = 6,
    PLSTagTimestamp = 7,
    PLSTagGeoPoint = 8,
    PLSTagReference = 9,
    PLSTagArray = 10,
    PLSTagMap = 11,
    PLSTagUnsupported = 12,
};

// A change's type on the wire. The values are also FIRDocumentChangeType's, but the type written comes from which
// indexes a change has, never from its own type.
enum {
    PLSChangeAdded = 0,
    PLSChangeModified = 1,
    PLSChangeRemoved = 2,
};

// Classes resolved once. They come from the app's own FirebaseFirestoreInternal and FirebaseCore frameworks.
static Class PLSStringClass, PLSNumberClass, PLSDictionaryClass, PLSArrayClass, PLSNullClass, PLSDataClass;
static Class PLSTimestampClass, PLSReferenceClass, PLSGeoPointClass;

// Buffers above this size are shrunk once frames have been much smaller for a while, so one huge snapshot doesn't pin
// its memory for the rest of the listener's life. The Android shim's Encoder has the same policy, judged by final
// length; here it is judged by the room a frame needed while encoding (see -shrinkIfIdle).
static const size_t PLSShrinkAbove = 1024 * 1024;
static const int PLSShrinkAfterFrames = 8;

@implementation AdamEPeerlessFrameWriter {
    uint8_t *_buffer;
    size_t _capacity;
    size_t _length;
    ptrdiff_t _sectionStart;
    unichar *_scratch;      // UTF-16 scratch for strings CFStringGetBytes can't convert (lone surrogates)
    size_t _scratchCapacity;
    uint64_t _dataNanos;
    BOOL _timesData;
    size_t _frameNeed;         // the most room this frame has needed while encoding: length plus what PLSEnsure asked
    int _smallFrames;          // frames in a row that needed under a quarter of a buffer above PLSShrinkAbove
    size_t _largestRecentNeed; // the most any of them needed
}

+ (void)initialize {
    if (self != [AdamEPeerlessFrameWriter class])
        return;
    PLSStringClass = [NSString class];
    PLSNumberClass = [NSNumber class];
    PLSDictionaryClass = [NSDictionary class];
    PLSArrayClass = [NSArray class];
    PLSNullClass = [NSNull class];
    PLSDataClass = [NSData class];
    PLSTimestampClass = [FIRTimestamp class];
    PLSReferenceClass = [FIRDocumentReference class];
    PLSGeoPointClass = [FIRGeoPoint class];
}

- (instancetype)init {
    return [self initWithCapacity:16 * 1024];
}

- (instancetype)initWithCapacity:(size_t)capacity {
    if ((self = [super init])) {
        _capacity = capacity < 64 ? 64 : capacity;
        _buffer = malloc(_capacity);
        if (_buffer == NULL)
            return nil;
        _sectionStart = -1;
    }
    return self;
}

- (void)dealloc {
    free(_buffer);
    free(_scratch);
}

- (const uint8_t *)bytes {
    return _buffer;
}

- (size_t)length {
    return _length;
}

- (size_t)capacity {
    return _capacity;
}

// A fresh buffer rather than realloc, which would copy content that is dropped anyway. If it can't be had, the old
// buffer stays: shrinking only saves memory, so it never raises.
- (void)shrinkToCapacity:(size_t)capacity {
    size_t target = capacity < 64 ? 64 : capacity;
    uint8_t *smaller = target < _capacity ? malloc(target) : NULL;
    if (smaller != NULL) {
        free(_buffer);
        _buffer = smaller;
        _capacity = target;
        // The scratch only grows too, to the longest string with a lone surrogate; it is regrown on demand. Freed only
        // alongside a real shrink, so a call that keeps the buffer keeps it too.
        if (_scratchCapacity * sizeof(unichar) > target) {
            free(_scratch);
            _scratch = NULL;
            _scratchCapacity = 0;
        }
    }
    [self reset];
}

// The next power of two, at least 64 KB (as Android's capacityFor); the frame's own size if doubling would overflow.
static size_t PLSCapacityFor(size_t length) {
    size_t capacity = 64 * 1024;
    while (capacity < length && capacity <= SIZE_MAX / 2)
        capacity *= 2;
    return capacity < length ? length : capacity;
}

// After PLSShrinkAfterFrames frames in a row that each needed under a quarter of a buffer above PLSShrinkAbove, the
// buffer is cut to fit the most any of them needed. Need, not final length: a string reserves 3 bytes a character
// before converting, so a frame of one long ASCII string needs ~3x its length. Judged by length, such frames would
// shrink the buffer after 8 of them and regrow it on the next, forever. Capacity rather than any one frame decides
// what "small" means, because growth doubles, so even a single frame can leave the buffer well above its need.
- (void)shrinkIfIdle {
    size_t need = _frameNeed > _length ? _frameNeed : _length;
    if (_capacity <= PLSShrinkAbove || need >= _capacity / 4) {
        _smallFrames = 0;
        _largestRecentNeed = 0;
        return;
    }
    if (need > _largestRecentNeed)
        _largestRecentNeed = need;
    if (++_smallFrames < PLSShrinkAfterFrames)
        return;
    [self shrinkToCapacity:PLSCapacityFor(_largestRecentNeed)];
    _smallFrames = 0;
    _largestRecentNeed = 0;
}

- (int)smallFrames {
    return _smallFrames;
}

- (uint64_t)dataNanos {
    return _dataNanos;
}

- (BOOL)timesData {
    return _timesData;
}

- (void)setTimesData:(BOOL)timesData {
    _timesData = timesData;
}

// Records the frame's need on every call, growth or not, so -shrinkIfIdle never cuts below what a frame like it needs.
static inline void PLSEnsure(AdamEPeerlessFrameWriter *self, size_t extra) {
    size_t need = self->_length + extra;
    if (need > self->_frameNeed)
        self->_frameNeed = need;
    if (need <= self->_capacity)
        return;
    size_t capacity = self->_capacity;
    while (capacity < need)
        capacity *= 2;
    uint8_t *grown = realloc(self->_buffer, capacity);
    if (grown == NULL)
        [NSException raise:NSMallocException format:@"Peerless could not grow its frame buffer to %zu bytes.", capacity];
    self->_buffer = grown;
    self->_capacity = capacity;
}

static inline void PLSByte(AdamEPeerlessFrameWriter *self, uint8_t value) {
    PLSEnsure(self, 1);
    self->_buffer[self->_length++] = value;
}

static inline void PLSVarint(AdamEPeerlessFrameWriter *self, uint32_t value) {
    PLSEnsure(self, 5);
    while (value >= 0x80) {
        self->_buffer[self->_length++] = (uint8_t)(value | 0x80);
        value >>= 7;
    }
    self->_buffer[self->_length++] = (uint8_t)value;
}

static inline size_t PLSVarintSize(uint32_t value) {
    size_t size = 1;
    while (value >= 0x80) {
        value >>= 7;
        size++;
    }
    return size;
}

// Little-endian, as the format requires; arm64 and x86_64 both are.
static inline void PLSInt32(AdamEPeerlessFrameWriter *self, int32_t value) {
    PLSEnsure(self, 4);
    uint32_t bits = CFSwapInt32HostToLittle((uint32_t)value);
    memcpy(self->_buffer + self->_length, &bits, 4);
    self->_length += 4;
}

static inline void PLSInt64(AdamEPeerlessFrameWriter *self, int64_t value) {
    PLSEnsure(self, 8);
    uint64_t bits = CFSwapInt64HostToLittle((uint64_t)value);
    memcpy(self->_buffer + self->_length, &bits, 8);
    self->_length += 8;
}

static inline void PLSDouble(AdamEPeerlessFrameWriter *self, double value) {
    uint64_t bits;
    memcpy(&bits, &value, 8); // the bits as they are: -0.0, NaN payloads and infinities survive
    PLSInt64(self, (int64_t)bits);
}

// UTF-16 → UTF-8 by hand, for strings holding a lone surrogate: it becomes U+FFFD, as in .NET and the Java encoder.
// Returns whether it replaced a lone surrogate, so the frame no longer carries the string exactly.
static BOOL PLSStringSlow(AdamEPeerlessFrameWriter *self, CFStringRef value, CFIndex chars) {
    if (self->_scratchCapacity < (size_t)chars) {
        unichar *grown = realloc(self->_scratch, (size_t)chars * sizeof(unichar));
        if (grown == NULL)
            [NSException raise:NSMallocException format:@"Peerless could not convert a string of %ld characters.", (long)chars];
        self->_scratch = grown;
        self->_scratchCapacity = (size_t)chars;
    }
    unichar *units = self->_scratch;
    CFStringGetCharacters(value, CFRangeMake(0, chars), units);

    size_t bytes = 0;
    for (CFIndex index = 0; index < chars; index++) {
        unichar c = units[index];
        if (c < 0x80) {
            bytes += 1;
        } else if (c < 0x800) {
            bytes += 2;
        } else if (CFStringIsSurrogateHighCharacter(c) && index + 1 < chars && CFStringIsSurrogateLowCharacter(units[index + 1])) {
            bytes += 4;
            index++;
        } else {
            bytes += 3; // BMP character, or a lone surrogate written as U+FFFD
        }
    }

    PLSVarint(self, (uint32_t)bytes);
    PLSEnsure(self, bytes);
    BOOL replaced = NO;
    uint8_t *out = self->_buffer + self->_length;
    for (CFIndex index = 0; index < chars; index++) {
        uint32_t c = units[index];
        if (c < 0x80) {
            *out++ = (uint8_t)c;
        } else if (c < 0x800) {
            *out++ = (uint8_t)(0xC0 | (c >> 6));
            *out++ = (uint8_t)(0x80 | (c & 0x3F));
        } else if (c >= 0xD800 && c <= 0xDFFF) {
            if (CFStringIsSurrogateHighCharacter((unichar)c) && index + 1 < chars && CFStringIsSurrogateLowCharacter(units[index + 1])) {
                uint32_t code = CFStringGetLongCharacterForSurrogatePair((unichar)c, units[++index]);
                *out++ = (uint8_t)(0xF0 | (code >> 18));
                *out++ = (uint8_t)(0x80 | ((code >> 12) & 0x3F));
                *out++ = (uint8_t)(0x80 | ((code >> 6) & 0x3F));
                *out++ = (uint8_t)(0x80 | (code & 0x3F));
            } else {
                *out++ = 0xEF; // U+FFFD
                *out++ = 0xBF;
                *out++ = 0xBD;
                replaced = YES;
            }
        } else {
            *out++ = (uint8_t)(0xE0 | (c >> 12));
            *out++ = (uint8_t)(0x80 | ((c >> 6) & 0x3F));
            *out++ = (uint8_t)(0x80 | (c & 0x3F));
        }
    }
    self->_length = (size_t)(out - self->_buffer);
    return replaced;
}

// CoreFoundation writes a lone surrogate as a 3-byte ED A0..BF sequence (CESU-style), which isn't UTF-8. Those are
// the only bytes it produces that well-formed UTF-8 never contains, so finding ED followed by A0..BF is enough.
static inline BOOL PLSIsWellFormed(const uint8_t *bytes, size_t length) {
    const uint8_t *end = bytes + length;
    for (const uint8_t *cursor = memchr(bytes, 0xED, length); cursor != NULL && cursor + 1 < end;
         cursor = memchr(cursor + 1, 0xED, (size_t)(end - cursor - 1))) {
        if (cursor[1] >= 0xA0)
            return NO;
    }
    return YES;
}

// Converts straight into the frame buffer, 5 bytes past the cursor (room for the longest varint), then slides the
// bytes back once their length is known. CFStringGetBytes stops at a character it can't convert (lossByte 0), and
// then the slow path redoes the string.
// Returns whether a lone surrogate was replaced (only the slow path can do that).
static BOOL PLSString(AdamEPeerlessFrameWriter *self, CFStringRef value) {
    CFIndex chars = CFStringGetLength(value);
    if (chars == 0) {
        PLSByte(self, 0);
        return NO;
    }
    size_t maxBytes = (size_t)chars * 3; // every UTF-16 unit takes at most 3 bytes; a surrogate pair 4 for 2 units
    PLSEnsure(self, 5 + maxBytes);
    uint8_t *start = self->_buffer + self->_length;
    CFIndex used = 0;
    CFIndex converted = CFStringGetBytes(value, CFRangeMake(0, chars), kCFStringEncodingUTF8, 0, false, start + 5,
                                         (CFIndex)maxBytes, &used);
    if (converted != chars || !PLSIsWellFormed(start + 5, (size_t)used))
        return PLSStringSlow(self, value, chars);
    size_t prefix = PLSVarintSize((uint32_t)used);
    if (prefix != 5)
        memmove(start + prefix, start + 5, (size_t)used);
    uint32_t remaining = (uint32_t)used;
    uint8_t *cursor = start;
    while (remaining >= 0x80) {
        *cursor++ = (uint8_t)(remaining | 0x80);
        remaining >>= 7;
    }
    *cursor = (uint8_t)remaining;
    self->_length += prefix + (size_t)used;
    return NO;
}

// The key as the frame carries it: each lone surrogate as U+FFFD.
static NSString *PLSWithLoneSurrogatesReplaced(NSString *value) {
    NSUInteger length = value.length;
    NSMutableString *text = [NSMutableString stringWithCapacity:length];
    for (NSUInteger index = 0; index < length; index++) {
        unichar c = [value characterAtIndex:index];
        if (CFStringIsSurrogateHighCharacter(c) && index + 1 < length
            && CFStringIsSurrogateLowCharacter([value characterAtIndex:index + 1])) {
            unichar pair[2] = {c, [value characterAtIndex:++index]};
            [text appendString:[NSString stringWithCharacters:pair length:2]];
        } else {
            unichar written = (c >= 0xD800 && c <= 0xDFFF) ? 0xFFFD : c;
            [text appendString:[NSString stringWithCharacters:&written length:1]];
        }
    }
    return text;
}

// As in the Android encoder and the spec: two keys that differ only in lone surrogates would be written identically,
// which decoders reject, so the snapshot fails instead (the listener reports it as code -1, a PeerlessFormatException
// in .NET). Only maps where some key held a lone surrogate are checked.
static void PLSRejectCollidingKeys(const void **keys, CFIndex count) {
    NSMutableSet<NSString *> *written = [NSMutableSet setWithCapacity:(NSUInteger)count];
    for (CFIndex index = 0; index < count; index++) {
        id key = (__bridge id)keys[index];
        NSString *asWritten = PLSWithLoneSurrogatesReplaced([key isKindOfClass:PLSStringClass] ? key : [key description]);
        if ([written containsObject:asWritten])
            [NSException raise:NSInvalidArgumentException
                        format:@"Two keys in one map differ only in lone UTF-16 surrogates, which UTF-8 can't carry; "
                               @"both would be written as \"%@\".", asWritten];
        [written addObject:asWritten];
    }
}

static void PLSValue(AdamEPeerlessFrameWriter *self, id value, int depth);

// Depth as the format counts it (docs/wire-format.md): a document's field values are at depth 1, and the items of an
// array or map value at depth d are at depth d + 1. An array or map value at depth 100 or more is refused, as the
// decoder refuses it; scalars may sit at any depth. `depth` here is the depth of the map's values.
static void PLSMapBody(AdamEPeerlessFrameWriter *self, NSDictionary *map, int depth) {
    CFIndex count = CFDictionaryGetCount((__bridge CFDictionaryRef)map);
    PLSVarint(self, (uint32_t)count);
    if (count == 0)
        return;
    // Keys and values in one call, into the stack for ordinary maps.
    const void *stackKeys[32];
    const void *stackValues[32];
    const void **keys = count <= 32 ? stackKeys : malloc(sizeof(void *) * (size_t)count);
    const void **values = count <= 32 ? stackValues : malloc(sizeof(void *) * (size_t)count);
    if (keys == NULL || values == NULL) {
        if (keys != stackKeys)
            free(keys); // whichever allocation succeeded (free(NULL) does nothing)
        if (values != stackValues)
            free(values);
        [NSException raise:NSMallocException format:@"Peerless could not read a map of %ld entries.", (long)count];
    }
    @try {
        CFDictionaryGetKeysAndValues((__bridge CFDictionaryRef)map, keys, values);
        BOOL lossy = NO;
        for (CFIndex index = 0; index < count; index++) {
            id key = (__bridge id)keys[index];
            lossy |= PLSString(self, (__bridge CFStringRef)([key isKindOfClass:PLSStringClass] ? key : [key description]));
            PLSValue(self, (__bridge id)values[index], depth);
        }
        if (lossy)
            PLSRejectCollidingKeys(keys, count);
    } @finally { // a nested value may throw (too deep, out of memory); the arrays mustn't leak
        if (keys != stackKeys)
            free(keys);
        if (values != stackValues)
            free(values);
    }
}

static void PLSUnsupported(AdamEPeerlessFrameWriter *self, NSString *typeName) {
    PLSByte(self, PLSTagUnsupported);
    PLSString(self, (__bridge CFStringRef)typeName);
}

// Ordered by how often each kind appears in typical documents.
static void PLSRefuseDeep(int depth) {
    if (depth >= 100)
        [NSException raise:NSInvalidArgumentException
                    format:@"Peerless refuses an array or map nested at depth %d (the format's limit is 99).", depth];
}

static void PLSValue(AdamEPeerlessFrameWriter *self, id value, int depth) {
    if (value == nil) {
        PLSByte(self, PLSTagNull);
    } else if ([value isKindOfClass:PLSStringClass]) {
        PLSByte(self, PLSTagString);
        PLSString(self, (__bridge CFStringRef)value);
    } else if ([value isKindOfClass:PLSNumberClass]) {
        // A boolean is the CFBoolean singleton. Otherwise the Objective-C type says integer or double; Firestore
        // reports integers as long long ('q') and doubles as 'd', and neither is ever converted into the other.
        if (CFGetTypeID((__bridge CFTypeRef)value) == CFBooleanGetTypeID()) {
            PLSByte(self, [value boolValue] ? PLSTagTrue : PLSTagFalse);
            return;
        }
        const char *type = [value objCType];
        switch (type[0]) {
            case 'd':
            case 'f':
                PLSByte(self, PLSTagDouble);
                PLSDouble(self, [value doubleValue]);
                break;
            case 'q': case 'l': case 'i': case 's': case 'c':
            case 'L': case 'I': case 'S': case 'C':
                // 'L' is 32 bits even on 64-bit iOS (an unsigned long encodes as 'Q' there), so these always fit.
                PLSByte(self, PLSTagInteger);
                PLSInt64(self, [value longLongValue]);
                break;
            case 'Q':
                // 64 bits unsigned: above INT64_MAX, longLongValue would wrap to a negative number, so it is
                // unsupported rather than a wrong integer.
                if ([value unsignedLongLongValue] <= (unsigned long long)INT64_MAX) {
                    PLSByte(self, PLSTagInteger);
                    PLSInt64(self, [value longLongValue]);
                } else {
                    PLSUnsupported(self, [NSString stringWithFormat:@"NSNumber(%s)", type]);
                }
                break;
            default:
                PLSUnsupported(self, [NSString stringWithFormat:@"NSNumber(%s)", type]);
                break;
        }
    } else if ([value isKindOfClass:PLSDictionaryClass]) {
        PLSRefuseDeep(depth);
        PLSByte(self, PLSTagMap);
        PLSMapBody(self, value, depth + 1);
    } else if ([value isKindOfClass:PLSArrayClass]) {
        PLSRefuseDeep(depth);
        NSArray *array = value;
        NSUInteger count = array.count;
        PLSByte(self, PLSTagArray);
        PLSVarint(self, (uint32_t)count);
        for (id item in array)
            PLSValue(self, item, depth + 1);
    } else if ([value isKindOfClass:PLSTimestampClass]) {
        FIRTimestamp *timestamp = value;
        PLSByte(self, PLSTagTimestamp);
        PLSInt64(self, timestamp.seconds);
        PLSInt32(self, timestamp.nanoseconds);
    } else if ([value isKindOfClass:PLSReferenceClass]) {
        PLSByte(self, PLSTagReference);
        PLSString(self, (__bridge CFStringRef)((FIRDocumentReference *)value).path);
    } else if ([value isKindOfClass:PLSNullClass]) {
        PLSByte(self, PLSTagNull);
    } else if ([value isKindOfClass:PLSGeoPointClass]) {
        FIRGeoPoint *point = value;
        PLSByte(self, PLSTagGeoPoint);
        PLSDouble(self, point.latitude);
        PLSDouble(self, point.longitude);
    } else if ([value isKindOfClass:PLSDataClass]) {
        NSData *data = value;
        NSUInteger count = data.length;
        PLSByte(self, PLSTagBytes);
        PLSVarint(self, (uint32_t)count);
        PLSEnsure(self, count);
        if (count > 0)
            memcpy(self->_buffer + self->_length, data.bytes, count);
        self->_length += count;
    } else {
        PLSUnsupported(self, NSStringFromClass([value class]));
    }
}

static void PLSDocument(AdamEPeerlessFrameWriter *self, NSString *path, BOOL exists, BOOL fromCache, BOOL hasPendingWrites,
                        NSDictionary *data) {
    PLSString(self, (__bridge CFStringRef)path);
    PLSByte(self, (uint8_t)((exists ? 0x01 : 0) | (fromCache ? 0x02 : 0) | (hasPendingWrites ? 0x04 : 0)));
    if (!exists)
        return;
    if (data == nil) {
        PLSVarint(self, 0);
        return;
    }
    PLSMapBody(self, data, 1);
}

// `data` uses the SDK's default server timestamp behavior (none: unresolved server timestamps read as null), the
// same as an ordinary app reading snapshot.data.
static void PLSSnapshotDocument(AdamEPeerlessFrameWriter *self, FIRDocumentSnapshot *document) {
    FIRSnapshotMetadata *metadata = document.metadata;
    BOOL exists = document.exists;
    NSDictionary *data = nil;
    if (exists && self->_timesData) {
        uint64_t start = clock_gettime_nsec_np(CLOCK_UPTIME_RAW);
        data = document.data;
        self->_dataNanos += clock_gettime_nsec_np(CLOCK_UPTIME_RAW) - start;
    } else if (exists) {
        data = document.data;
    }
    PLSDocument(self, document.reference.path, exists, metadata.isFromCache, metadata.hasPendingWrites, data);
}

// The metadata section and the documents section of a whole query snapshot, which a full frame has in either
// version. Returns the number of documents written.
static NSUInteger PLSQuerySections(AdamEPeerlessFrameWriter *self, FIRQuerySnapshot *snapshot) {
    FIRSnapshotMetadata *metadata = snapshot.metadata;
    [self writeMetadataSectionFromCache:metadata.isFromCache hasPendingWrites:metadata.hasPendingWrites];
    NSArray<FIRQueryDocumentSnapshot *> *documents = snapshot.documents;
    NSUInteger count = documents.count;
    [self beginSection:AdamEPeerlessSectionDocuments];
    PLSVarint(self, (uint32_t)count);
    for (FIRQueryDocumentSnapshot *document in documents) {
        @autoreleasepool {
            PLSSnapshotDocument(self, document);
        }
    }
    [self endSection];
    return count;
}

- (void)writeQuerySnapshot:(FIRQuerySnapshot *)snapshot {
    [self reset];
    [self writeHeader:AdamEPeerlessFrameKindQuery];
    PLSQuerySections(self, snapshot);
}

- (NSUInteger)writeQuerySnapshot:(FIRQuerySnapshot *)snapshot sequence:(uint32_t)sequence {
    [self reset];
    [self writeHeader:AdamEPeerlessFrameKindQuery minor:AdamEPeerlessMinorChanges];
    NSUInteger count = PLSQuerySections(self, snapshot);
    [self writeSequenceSection:sequence];
    return count;
}

- (void)writeQueryChanges:(NSArray<FIRDocumentChange *> *)changes
                documents:(NSArray<FIRQueryDocumentSnapshot *> *)documents
                fromCache:(BOOL)fromCache
         hasPendingWrites:(BOOL)hasPendingWrites
                notRaised:(BOOL)notRaised
                 sequence:(uint32_t)sequence
                baseCount:(uint32_t)baseCount
                 newCount:(uint32_t)newCount {
    // The listener only asks for a frame a decoder accepts, so none of this happens there. It is checked before the
    // reset so that a frame a decoder would refuse never replaces a good one in the buffer.
    NSUInteger changeCount = changes.count;
    if (changeCount > (NSUInteger)INT32_MAX)
        [NSException raise:NSInternalInconsistencyException
                    format:@"A changes-only frame's counts end at 2^31 - 1: it has %lu changes.",
                           (unsigned long)changeCount];
    NSUInteger carried = 0;
    // What a decoder caps is the changes that make it shift its list. One that replaces a document where it is costs
    // it one slot, so any number of those may be sent.
    NSUInteger structural = 0;
    for (FIRDocumentChange *change in changes) {
        // What -writeChangeFromIndex:toIndex: refuses, found here while the previous frame is still in the buffer.
        NSUInteger oldIndex = change.oldIndex, newIndex = change.newIndex;
        BOOL hasOld = oldIndex != NSNotFound, hasNew = newIndex != NSNotFound;
        if (!hasOld && !hasNew)
            [NSException raise:NSInternalInconsistencyException
                        format:@"A change in a changes-only frame needs an old index, a new index or both."];
        if ((hasOld && oldIndex >= (NSUInteger)INT32_MAX) || (hasNew && newIndex >= (NSUInteger)INT32_MAX))
            [NSException raise:NSInternalInconsistencyException
                        format:@"A change's index in a changes-only frame must be under 2^31 - 1 (old index %lu, new "
                               @"index %lu).", (unsigned long)oldIndex, (unsigned long)newIndex];
        if (hasNew)
            carried++;
        if (oldIndex != newIndex)
            structural++;
    }
    if (structural > AdamEPeerlessMaxStructuralChanges)
        [NSException raise:NSInternalInconsistencyException
                    format:@"A changes-only frame removes, adds or moves at most %lu documents, not %lu.",
                           (unsigned long)AdamEPeerlessMaxStructuralChanges, (unsigned long)structural];
    if (carried != documents.count)
        [NSException raise:NSInternalInconsistencyException
                    format:@"A changes-only frame carries one document for each change with a new index: %lu, not %lu.",
                           (unsigned long)carried, (unsigned long)documents.count];
    if (baseCount > (uint32_t)INT32_MAX || newCount > (uint32_t)INT32_MAX)
        [NSException raise:NSInternalInconsistencyException
                    format:@"A changes-only frame's counts end at 2^31 - 1: the base has %u documents and the result "
                           @"%u.", baseCount, newCount];

    [self reset];
    [self writeHeader:AdamEPeerlessFrameKindQueryChanges minor:AdamEPeerlessMinorChanges];
    [self writeMetadataSectionFromCache:fromCache hasPendingWrites:hasPendingWrites];
    [self beginSection:AdamEPeerlessSectionDocuments];
    PLSVarint(self, (uint32_t)carried);
    for (FIRQueryDocumentSnapshot *document in documents) {
        @autoreleasepool {
            // As a full frame writes it: the same path and values, and its own flags, pending writes included.
            PLSSnapshotDocument(self, document);
        }
    }
    [self endSection];
    [self beginSection:AdamEPeerlessSectionChanges];
    [self writeChangesPrefixWithSequence:sequence flags:notRaised ? AdamEPeerlessChangesFlagNotRaised : 0
                               baseCount:baseCount newCount:newCount changeCount:(uint32_t)changeCount];
    for (FIRDocumentChange *change in changes)
        [self writeChangeFromIndex:change.oldIndex toIndex:change.newIndex];
    [self endSection];
}

- (void)writeDocumentSnapshot:(FIRDocumentSnapshot *)snapshot {
    [self reset];
    [self writeHeader:AdamEPeerlessFrameKindDocument];
    FIRSnapshotMetadata *metadata = snapshot.metadata;
    [self writeMetadataSectionFromCache:metadata.isFromCache hasPendingWrites:metadata.hasPendingWrites];
    [self beginSection:AdamEPeerlessSectionDocuments];
    PLSVarint(self, 1);
    PLSSnapshotDocument(self, snapshot);
    [self endSection];
}

- (void)reset {
    _length = 0;
    _frameNeed = 0;
    _sectionStart = -1;
    _dataNanos = 0;
}

- (void)writeHeader:(AdamEPeerlessFrameKind)kind {
    [self writeHeader:kind minor:0];
}

- (void)writeHeader:(AdamEPeerlessFrameKind)kind minor:(uint8_t)minor {
    PLSEnsure(self, 8);
    const uint8_t header[8] = {'P', 'L', 'S', 'F', 1, minor, kind, 0};
    memcpy(_buffer + _length, header, 8);
    _length += 8;
}

- (void)writeMetadataSectionFromCache:(BOOL)fromCache hasPendingWrites:(BOOL)hasPendingWrites {
    [self beginSection:AdamEPeerlessSectionMetadata];
    PLSByte(self, (uint8_t)((fromCache ? 0x01 : 0) | (hasPendingWrites ? 0x02 : 0)));
    [self endSection];
}

- (void)writeSequenceSection:(uint32_t)sequence {
    [self beginSection:AdamEPeerlessSectionChanges];
    PLSInt32(self, (int32_t)sequence);
    [self endSection];
}

- (void)writeChangesPrefixWithSequence:(uint32_t)sequence flags:(uint8_t)flags baseCount:(uint32_t)baseCount
                              newCount:(uint32_t)newCount changeCount:(uint32_t)changeCount {
    // The largest varint a decoder reads is 2^31 - 1. (The Android writer refuses the same counts, which are negative
    // there.) Checked here and not in PLSVarint, which every value's length and count goes through.
    if (baseCount > (uint32_t)INT32_MAX || newCount > (uint32_t)INT32_MAX || changeCount > (uint32_t)INT32_MAX)
        [NSException raise:NSRangeException
                    format:@"A changes prefix's counts end at 2^31 - 1 (base %u, result %u, changes %u).",
                           baseCount, newCount, changeCount];
    PLSInt32(self, (int32_t)sequence);
    PLSByte(self, flags);
    PLSVarint(self, baseCount);
    PLSVarint(self, newCount);
    PLSVarint(self, changeCount);
}

- (void)writeChangeFromIndex:(NSUInteger)oldIndex toIndex:(NSUInteger)newIndex {
    BOOL hasOld = oldIndex != NSNotFound, hasNew = newIndex != NSNotFound;
    if (!hasOld && !hasNew)
        [NSException raise:NSInvalidArgumentException format:@"A change needs an old index, a new index or both."];
    // The frame stores index + 1, and the largest varint a decoder reads is 2^31 - 1.
    if ((hasOld && oldIndex >= (NSUInteger)INT32_MAX) || (hasNew && newIndex >= (NSUInteger)INT32_MAX))
        [NSException raise:NSRangeException
                    format:@"A change's index must be under 2^31 - 1 (old index %lu, new index %lu).",
                           (unsigned long)oldIndex, (unsigned long)newIndex];
    PLSByte(self, !hasOld ? PLSChangeAdded : !hasNew ? PLSChangeRemoved : PLSChangeModified);
    PLSVarint(self, hasOld ? (uint32_t)oldIndex + 1 : 0);
    PLSVarint(self, hasNew ? (uint32_t)newIndex + 1 : 0);
}

- (void)beginSection:(AdamEPeerlessSection)section {
    if (_sectionStart >= 0)
        [NSException raise:NSInternalInconsistencyException format:@"Sections do not nest."];
    PLSByte(self, section);
    PLSEnsure(self, 4);
    _sectionStart = (ptrdiff_t)_length;
    _length += 4;
}

- (void)endSection {
    if (_sectionStart < 0)
        [NSException raise:NSInternalInconsistencyException format:@"No section is open."];
    uint32_t size = CFSwapInt32HostToLittle((uint32_t)(_length - (size_t)_sectionStart - 4));
    memcpy(_buffer + _sectionStart, &size, 4);
    _sectionStart = -1;
}

- (void)writeDocumentPath:(NSString *)path exists:(BOOL)exists fromCache:(BOOL)fromCache
         hasPendingWrites:(BOOL)hasPendingWrites data:(NSDictionary<NSString *, id> *)data {
    PLSDocument(self, path, exists, fromCache, hasPendingWrites, data);
}

- (void)writeValue:(id)value {
    PLSValue(self, value, 1);
}

- (void)writeMapBody:(NSDictionary<NSString *, id> *)map {
    PLSMapBody(self, map, 1);
}

- (void)writeReferencePath:(NSString *)path {
    PLSByte(self, PLSTagReference);
    PLSString(self, (__bridge CFStringRef)path);
}

- (void)writeUnsupported:(NSString *)typeName {
    PLSUnsupported(self, typeName);
}

- (void)writeString:(NSString *)value {
    PLSString(self, (__bridge CFStringRef)value);
}

- (void)writeVarint:(uint32_t)value {
    PLSVarint(self, value);
}

- (void)writeByte:(uint8_t)value {
    PLSByte(self, value);
}

@end
