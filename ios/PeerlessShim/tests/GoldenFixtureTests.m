// The Objective-C encoder must reproduce the golden frames in fixtures/wire byte for byte. The inputs mirror
// fixtures/wire/README.md (and GoldenFixtures.cs), in the same key order. NSDictionary has no order, so every map with
// more than one key is written entry by entry with the writer's building blocks; single-key maps and arrays go through
// -writeValue:, as snapshot data does.
//
// ListenerTests.m adds the listener's lock, stop, error and release paths. TestSupport.h holds what the test files
// share.
//
// A plain executable rather than XCTest, so it runs headless on a simulator with `simctl spawn` and needs no Xcode
// project: scripts/test-ios-shim.sh. Usage: GoldenFixtureTests <fixtures/wire directory>. Exit code 0 = all passed.
#import <Foundation/Foundation.h>
#import <CommonCrypto/CommonDigest.h>

#import <FirebaseCore/FIRTimestamp.h>
#import <FirebaseFirestoreInternal/FIRFieldValue.h>
#import <FirebaseFirestoreInternal/FIRGeoPoint.h>

#import "AdamEPeerlessFrameWriter.h"
#import "TestSupport.h"

static int failures = 0;
static int passes = 0;

static NSString *Hex(const uint8_t *bytes, size_t length) {
    NSMutableString *text = [NSMutableString stringWithCapacity:length * 2];
    for (size_t index = 0; index < length; index++)
        [text appendFormat:@"%02X", bytes[index]];
    return text;
}

static NSData *Bytes(const uint8_t *bytes, size_t length) {
    return [NSData dataWithBytes:bytes length:length];
}

static void ExpectBytes(NSString *name, NSData *expected, NSData *actual) {
    NSString *want = Hex(expected.bytes, expected.length);
    NSString *got = Hex(actual.bytes, actual.length);
    if ([want isEqualToString:got]) {
        passes++;
        printf("PASS %s\n", name.UTF8String);
    } else {
        failures++;
        printf("FAIL %s\n  expected %s\n  actual   %s\n", name.UTF8String, want.UTF8String, got.UTF8String);
    }
}

static void Expect(NSString *name, NSData *expected, AdamEPeerlessFrameWriter *writer) {
    ExpectBytes(name, expected, Bytes(writer.bytes, writer.length));
}

// A fixture's bytes. One that can't be read is recorded as a failure of `test`, and nil is returned.
static NSData *Fixture(NSString *directory, NSString *name, NSString *test) {
    NSData *fixture = [NSData dataWithContentsOfFile:[directory stringByAppendingPathComponent:[name stringByAppendingString:@".bin"]]];
    if (fixture == nil) {
        failures++;
        printf("FAIL %s: fixture not found in %s\n", test.UTF8String, directory.UTF8String);
    }
    return fixture;
}

// Takes bytes rather than a writer, so that a frame which arrived in a callback can be compared too.
void ExpectFixtureBytes(NSString *directory, NSString *name, NSData *actual) {
    NSData *expected = Fixture(directory, name, name);
    if (expected != nil)
        ExpectBytes(name, expected, actual);
}

static void ExpectFixture(NSString *directory, NSString *name, AdamEPeerlessFrameWriter *writer) {
    ExpectFixtureBytes(directory, name, Bytes(writer.bytes, writer.length));
}

static void DocumentScalars(NSString *fixtures) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeHeader:AdamEPeerlessFrameKindDocument];
    [writer writeMetadataSectionFromCache:NO hasPendingWrites:NO];
    [writer beginSection:AdamEPeerlessSectionDocuments];
    [writer writeVarint:1];
    [writer writeString:@"fixtures/scalars"];
    [writer writeByte:0x01];

    double javaNaN;
    uint64_t javaNaNBits = 0x7FF8000000000000ULL; // the fixture pins Java's Double.NaN bits
    memcpy(&javaNaN, &javaNaNBits, 8);
    const uint8_t blob[] = {0x00, 0x01, 0x7F, 0x80, 0xFF};
    NSArray *fields = @[
        @[@"null", [NSNull null]],
        @[@"false", @NO],
        @[@"true", @YES],
        @[@"zero", @0LL],
        @[@"int-min", @(INT64_MIN)],
        @[@"int-max", @(INT64_MAX)],
        @[@"int-negative", @(-42LL)],
        @[@"double-whole", @3.0],
        @[@"double-fraction", @(-1.5)],
        @[@"double-negative-zero", @(-0.0)],
        @[@"double-nan", @(javaNaN)],
        @[@"double-infinity", @(INFINITY)],
        @[@"string-empty", @""],
        @[@"string-ascii", @"hello"],
        @[@"string-unicode", @"héllo wörld ✓ 😀"],
        @[@"bytes", Bytes(blob, sizeof blob)],
        @[@"bytes-empty", [NSData data]],
        @[@"timestamp", [FIRTimestamp timestampWithSeconds:1767225600 nanoseconds:123456789]],
        @[@"timestamp-pre-epoch", [FIRTimestamp timestampWithSeconds:-1 nanoseconds:999999999]],
        @[@"geopoint", [[FIRGeoPoint alloc] initWithLatitude:42.3314 longitude:-83.0458]],
        @[@"reference", @"users/user-001"],
        @[@"unsupported", @"com.google.firebase.firestore.VectorValue"],
    ];
    [writer writeVarint:(uint32_t)fields.count];
    for (NSArray *pair in fields) {
        NSString *key = pair[0];
        [writer writeString:key];
        // A FIRDocumentReference needs a Firestore instance, and the fixture pins Java's class name for the
        // unsupported value, so those two go through the building blocks -writeValue: uses for them.
        if ([key isEqualToString:@"reference"])
            [writer writeReferencePath:pair[1]];
        else if ([key isEqualToString:@"unsupported"])
            [writer writeUnsupported:pair[1]];
        else
            [writer writeValue:pair[1]];
    }
    [writer endSection];
    ExpectFixture(fixtures, @"document-scalars", writer);
}

static void DocumentMissing(NSString *fixtures) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeHeader:AdamEPeerlessFrameKindDocument];
    [writer writeMetadataSectionFromCache:YES hasPendingWrites:NO];
    [writer beginSection:AdamEPeerlessSectionDocuments];
    [writer writeVarint:1];
    [writer writeDocumentPath:@"fixtures/missing" exists:NO fromCache:YES hasPendingWrites:NO data:nil];
    [writer endSection];
    ExpectFixture(fixtures, @"document-missing", writer);
}

static void WriteQueryNested(AdamEPeerlessFrameWriter *writer) {
    [writer writeHeader:AdamEPeerlessFrameKindQuery];
    [writer writeMetadataSectionFromCache:NO hasPendingWrites:YES];
    [writer beginSection:AdamEPeerlessSectionDocuments];
    [writer writeVarint:2];

    // items/a: four fields in fixture order.
    [writer writeString:@"items/a"];
    [writer writeByte:0x01 | 0x04];
    [writer writeVarint:4];
    [writer writeString:@"tags"];
    [writer writeValue:@[@"x", @"y"]];
    [writer writeString:@"empty-array"];
    [writer writeValue:@[]];
    [writer writeString:@"empty-map"];
    [writer writeValue:@{}];
    [writer writeString:@"nested"];
    [writer writeByte:11]; // map: { level, deeper }, in that order
    [writer writeVarint:2];
    [writer writeString:@"level"];
    [writer writeValue:@1LL];
    [writer writeString:@"deeper"];
    [writer writeValue:@{@"list": @[@1LL, @2.5, @"three", [NSNull null], @YES, @{@"k": @"v"}, @[@[]]]}];

    // items/b: two fields in fixture order.
    [writer writeString:@"items/b"];
    [writer writeByte:0x01];
    [writer writeVarint:2];
    [writer writeString:@"count"];
    [writer writeValue:@128LL];
    [writer writeString:@"long-string"];
    [writer writeValue:[@"" stringByPaddingToLength:200 withString:@"a" startingAtIndex:0]];
    [writer endSection];
}

static void QueryNested(NSString *fixtures) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    WriteQueryNested(writer);
    ExpectFixture(fixtures, @"query-nested", writer);
}

// The base of query-changes.bin: query-nested followed by a sequence section holding 0 (fixtures/wire/README.md). As
// in the Android test it is built from the blocks, so its header still says minor 0; the header of a real frame with
// a sequence is checked by WriteQuerySnapshotWithItsSequence.
static void QueryNestedWithItsSequence(NSString *fixtures) {
    NSString *name = @"query-nested with its sequence";
    const uint8_t section[] = {0x03, 0x04, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00};
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    WriteQueryNested(writer);
    [writer writeSequenceSection:0];
    NSMutableData *expected = [Fixture(fixtures, @"query-nested", name) mutableCopy];
    if (expected == nil)
        return;
    [expected appendBytes:section length:sizeof section];
    Expect(name, expected, writer);
}

// Removes items/b from query-nested and adds items/c {n: 1} in front of items/a, in a snapshot that has pending writes
// because items/a, which the frame doesn't carry, has them (fixtures/wire/README.md).
static void QueryChanges(NSString *fixtures) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeHeader:AdamEPeerlessFrameKindQueryChanges minor:AdamEPeerlessMinorChanges];
    [writer writeMetadataSectionFromCache:NO hasPendingWrites:YES];
    [writer beginSection:AdamEPeerlessSectionDocuments];
    [writer writeVarint:1];
    [writer writeDocumentPath:@"items/c" exists:YES fromCache:NO hasPendingWrites:NO data:@{@"n": @1LL}];
    [writer endSection];
    [writer beginSection:AdamEPeerlessSectionChanges];
    [writer writeChangesPrefixWithSequence:1 flags:0 baseCount:2 newCount:2 changeCount:2];
    [writer writeChangeFromIndex:1 toIndex:NSNotFound];
    [writer writeChangeFromIndex:NSNotFound toIndex:0];
    [writer endSection];

    // Written out here as well as read from the file, which the .NET tests can regenerate: the two then can't move
    // together unnoticed.
    const uint8_t expected[] = {
        0x50, 0x4C, 0x53, 0x46, 0x01, 0x01, 0x03, 0x00,
        0x01, 0x01, 0x00, 0x00, 0x00, 0x02,
        0x02, 0x16, 0x00, 0x00, 0x00, 0x01, 0x07, 0x69, 0x74, 0x65, 0x6D, 0x73, 0x2F, 0x63, 0x01, 0x01, 0x01, 0x6E, 0x03,
        0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x03, 0x0E, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x02, 0x02, 0x02, 0x02, 0x02, 0x00, 0x00, 0x00, 0x01,
    };
    _Static_assert(sizeof expected == 60, "query-changes.bin is 60 bytes");
    Expect(@"query-changes, as written out in the test", Bytes(expected, sizeof expected), writer);
    ExpectFixture(fixtures, @"query-changes", writer);
}

// The frame after query-changes: the app wrote the double 1.0 over items/c's integer 1, which Firestore calls equal,
// so the snapshot is one a listener registered without metadata changes isn't shown. The document was replaced where
// it is, pending, and the frame's flags say "not raised" (fixtures/wire/README.md). The value must stay a double.
static void QueryChangesNotRaised(NSString *fixtures) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeHeader:AdamEPeerlessFrameKindQueryChanges minor:AdamEPeerlessMinorChanges];
    [writer writeMetadataSectionFromCache:NO hasPendingWrites:YES];
    [writer beginSection:AdamEPeerlessSectionDocuments];
    [writer writeVarint:1];
    [writer writeDocumentPath:@"items/c" exists:YES fromCache:NO hasPendingWrites:YES data:@{@"n": @1.0}];
    [writer endSection];
    [writer beginSection:AdamEPeerlessSectionChanges];
    [writer writeChangesPrefixWithSequence:2 flags:AdamEPeerlessChangesFlagNotRaised baseCount:2 newCount:2 changeCount:1];
    [writer writeChangeFromIndex:0 toIndex:0];
    [writer endSection];

    const uint8_t expected[] = {
        0x50, 0x4C, 0x53, 0x46, 0x01, 0x01, 0x03, 0x00,
        0x01, 0x01, 0x00, 0x00, 0x00, 0x02,
        0x02, 0x16, 0x00, 0x00, 0x00, 0x01, 0x07, 0x69, 0x74, 0x65, 0x6D, 0x73, 0x2F, 0x63, 0x05, 0x01, 0x01, 0x6E, 0x04,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xF0, 0x3F,
        0x03, 0x0B, 0x00, 0x00, 0x00, 0x02, 0x00, 0x00, 0x00, 0x01, 0x02, 0x02, 0x01, 0x01, 0x01, 0x01,
    };
    _Static_assert(sizeof expected == 57, "query-changes-not-raised.bin is 57 bytes");
    Expect(@"query-changes-not-raised, as written out in the test", Bytes(expected, sizeof expected), writer);
    ExpectFixture(fixtures, @"query-changes-not-raised", writer);
}

static void WriteQueryEmpty(AdamEPeerlessFrameWriter *writer) {
    [writer reset];
    [writer writeHeader:AdamEPeerlessFrameKindQuery];
    [writer writeMetadataSectionFromCache:YES hasPendingWrites:NO];
    [writer beginSection:AdamEPeerlessSectionDocuments];
    [writer writeVarint:0];
    [writer endSection];
}

static void QueryEmpty(NSString *fixtures) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    WriteQueryEmpty(writer);
    ExpectFixture(fixtures, @"query-empty", writer);
}

static void AReusedWriterProducesTheSameFrameAgain(NSString *fixtures) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    for (int round = 0; round < 3; round++) {
        WriteQueryEmpty(writer);
        ExpectFixture(fixtures, @"query-empty", writer);
    }
}

// Not fixtures: properties the format requires of every encoder.
static void StringEdgeCases(void) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    unichar lone[] = {'a', 0xD800, 'b', 0xDC00};
    [writer writeString:[NSString stringWithCharacters:lone length:4]];
    const uint8_t loneExpected[] = {8, 'a', 0xEF, 0xBF, 0xBD, 'b', 0xEF, 0xBF, 0xBD};
    Expect(@"lone surrogates become U+FFFD", Bytes(loneExpected, sizeof loneExpected), writer);

    [writer reset];
    unichar withNul[] = {'a', 0, 'b'};
    [writer writeString:[NSString stringWithCharacters:withNul length:3]];
    const uint8_t nulExpected[] = {3, 'a', 0, 'b'};
    Expect(@"embedded NUL survives", Bytes(nulExpected, sizeof nulExpected), writer);

    [writer reset];
    NSString *long300 = [@"" stringByPaddingToLength:300 withString:@"é" startingAtIndex:0]; // 600 bytes
    [writer writeString:long300];
    BOOL ok = writer.length == 602 && writer.bytes[0] == (0x80 | (600 & 0x7F)) && writer.bytes[1] == (600 >> 7);
    if (ok) {
        passes++;
        printf("PASS two-byte varint before a long non-ASCII string\n");
    } else {
        failures++;
        printf("FAIL two-byte varint before a long non-ASCII string (length %zu)\n", writer.length);
    }

    [writer reset];
    [writer writeValue:[FIRFieldValue vectorWithArray:@[@1.0]]];
    NSString *vector = [[NSString alloc] initWithBytes:writer.bytes + 2 length:writer.length - 2 encoding:NSUTF8StringEncoding];
    if (writer.bytes[0] == 12 && [vector hasSuffix:@"VectorValue"]) {
        passes++;
        printf("PASS a vector is unsupported, with its class name (%s)\n", vector.UTF8String);
    } else {
        failures++;
        printf("FAIL a vector is unsupported (tag %u, name %s)\n", writer.bytes[0], vector.UTF8String);
    }
}

// A number whose type is unsigned long long ('Q') whatever its value; a real NSNumber reports 'Q' only above
// INT64_MAX.
@interface PLSUnsignedNumber : NSNumber
- (instancetype)initWithUnsignedValue:(unsigned long long)value;
@end

@implementation PLSUnsignedNumber {
    unsigned long long _value;
}

- (instancetype)initWithUnsignedValue:(unsigned long long)value {
    self = [super init];
    if (self)
        _value = value;
    return self;
}

- (const char *)objCType {
    return @encode(unsigned long long);
}

- (void)getValue:(void *)value {
    memcpy(value, &_value, sizeof _value);
}

- (unsigned long long)unsignedLongLongValue {
    return _value;
}

- (long long)longLongValue {
    return (long long)_value;
}
@end

// An unsigned NSNumber past INT64_MAX would wrap to a negative integer, so it is unsupported instead. One that fits is
// still an integer.
static void UnsignedNumbersNeverWrap(void) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeValue:@(ULLONG_MAX)];
    const uint8_t maxExpected[] = {12, 11, 'N', 'S', 'N', 'u', 'm', 'b', 'e', 'r', '(', 'Q', ')'};
    Expect(@"UINT64_MAX is unsupported NSNumber(Q), not a wrapped integer",
           Bytes(maxExpected, sizeof maxExpected), writer);

    // NSNumber keeps an unsigned value that fits in int64 as signed ('q'), so a stand-in reports 'Q' for 42.
    [writer reset];
    NSNumber *fits = [[PLSUnsignedNumber alloc] initWithUnsignedValue:42];
    if (fits.objCType[0] != 'Q' || fits.objCType[1] != '\0') {
        failures++;
        printf("FAIL the unsigned stand-in reports Q (got %s)\n", fits.objCType);
    }
    [writer writeValue:fits];
    const uint8_t fitsExpected[] = {3, 42, 0, 0, 0, 0, 0, 0, 0};
    Expect(@"an unsigned long long that fits is an integer", Bytes(fitsExpected, sizeof fitsExpected), writer);
}

// The listener turns an exception from the writer into error code -1 (ADAME_PEERLESS_ENCODE_FAILED) rather than a
// truncated frame, so the writer must throw for a value it refuses.
static void RefusesNestingDeeperThan100(void) {
    id value = @"leaf";
    for (int depth = 0; depth < 101; depth++)
        value = @[value];
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    @try {
        [writer writeValue:value];
        failures++;
        printf("FAIL nesting deeper than 100 is refused (no exception)\n");
    } @catch (NSException *exception) {
        passes++;
        printf("PASS nesting deeper than 100 is refused (%s)\n", exception.reason.UTF8String);
    }
}

// The format counts a document's field values as depth 1 and refuses an array or map value at depth 100 or more; a
// scalar may sit at any depth. Entered the way a snapshot is: through a document's fields.
static BOOL DocumentWithNesting(int containers) {
    id value = @"leaf";
    for (int depth = 0; depth < containers; depth++)
        value = @[value];
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    @try {
        [writer writeDocumentPath:@"c/d" exists:YES fromCache:NO hasPendingWrites:NO data:@{@"field": value}];
        return YES;
    } @catch (NSException *exception) {
        return NO;
    }
}

static void DepthLimitAtDocumentDepth(void) {
    BOOL ninetyNine = DocumentWithNesting(99);  // innermost array at depth 99, its string at depth 100
    BOOL hundred = DocumentWithNesting(100);    // innermost array at depth 100
    if (ninetyNine && !hundred) {
        passes++;
        printf("PASS depth limit as the format counts it (99 containers in a document accepted, 100 refused)\n");
    } else {
        failures++;
        printf("FAIL depth limit: 99 containers %s, 100 containers %s\n", ninetyNine ? "accepted" : "refused",
               hundred ? "accepted" : "refused");
    }
}

// Lone surrogates become U+FFFD, so two keys differing only there would collide in the frame (decoders reject a
// repeated key). As on Android, the encoder fails the snapshot instead; a lossy key without a collision is fine.
static void CollidingLoneSurrogateKeysAreRefused(void) {
    unichar high[] = {'k', 0xD800};
    unichar low[] = {'k', 0xDC00};
    NSString *first = [NSString stringWithCharacters:high length:2];
    NSString *second = [NSString stringWithCharacters:low length:2];
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    BOOL refused = NO;
    @try {
        [writer writeValue:@{first: @1LL, second: @2LL}];
    } @catch (NSException *exception) {
        refused = [exception.reason containsString:@"lone UTF-16 surrogates"];
    }
    BOOL lossyAlone = YES;
    @try {
        [writer reset];
        [writer writeValue:@{first: @1LL, @"k": @2LL}]; // "k\uFFFD" and "k" stay distinct
    } @catch (NSException *exception) {
        lossyAlone = NO;
    }
    if (refused && lossyAlone) {
        passes++;
        printf("PASS keys colliding only in lone surrogates are refused; a lone lossy key is not\n");
    } else {
        failures++;
        printf("FAIL lone-surrogate key collision: refused=%d, lossy key alone accepted=%d\n", refused, lossyAlone);
    }
}

// A frame of a header and, if given, one bytes value: NSData is copied in exactly, so the frame's length is known.
static void WriteFrame(AdamEPeerlessFrameWriter *writer, NSData *payload) {
    [writer reset];
    [writer writeHeader:AdamEPeerlessFrameKindQuery];
    if (payload != nil)
        [writer writeValue:payload];
}

static void ShrinkingDropsTheContentAndKeepsWorking(void) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    WriteFrame(writer, [NSMutableData dataWithLength:3 * 1024 * 1024]);
    size_t grown = writer.capacity;
    [writer shrinkToCapacity:100 * 1024];
    size_t shrunk = writer.capacity, lengthAfter = writer.length;
    [writer shrinkToCapacity:1024 * 1024]; // larger than the buffer: kept
    size_t kept = writer.capacity;
    [writer shrinkToCapacity:1];
    size_t smallest = writer.capacity;
    WriteQueryEmpty(writer);
    NSData *frame = Bytes(writer.bytes, writer.length);
    AdamEPeerlessFrameWriter *fresh = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    WriteQueryEmpty(fresh);
    BOOL same = [frame isEqualToData:Bytes(fresh.bytes, fresh.length)];
    BOOL ok = grown >= 3 * 1024 * 1024 && shrunk == 100 * 1024 && lengthAfter == 0 && kept == 100 * 1024
        && smallest == 64 && same;
    ListenerTestsRecord(ok, @"shrinkToCapacity: replaces a larger buffer, drops the content, and the writer still encodes",
                        [NSString stringWithFormat:@"grown=%zu shrunk=%zu length=%zu kept=%zu smallest=%zu same=%d",
                                                   grown, shrunk, lengthAfter, kept, smallest, same]);
}

// The listener's policy: 8 frames in a row needing under a quarter of a buffer above 1 MB shrink it to fit the most
// they needed. A bytes value is copied in exactly, so these frames need what they end up as: 8 + 1 + varint + count.
static void AnIdleWriterGivesBackAnOversizedBuffer(void) {
    NSData *big = [NSMutableData dataWithLength:3 * 1024 * 1024];
    NSData *medium = [NSMutableData dataWithLength:600 * 1024];
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];

    // A big frame (4 MB buffer, used over a quarter), then small ones: the 8th shrinks it, to 64 KB.
    WriteFrame(writer, big);
    [writer shrinkIfIdle];
    size_t afterBig = writer.capacity;
    for (int frame = 0; frame < 7; frame++) {
        WriteFrame(writer, nil);
        [writer shrinkIfIdle];
    }
    size_t afterSeven = writer.capacity;
    WriteFrame(writer, nil);
    [writer shrinkIfIdle];
    size_t afterEight = writer.capacity;
    ListenerTestsRecord(afterBig == 4 * 1024 * 1024 && afterSeven == afterBig && afterEight == 64 * 1024,
                        @"a writer shrinks after 8 small frames in a row, not 7",
                        [NSString stringWithFormat:@"afterBig=%zu afterSeven=%zu afterEight=%zu", afterBig, afterSeven,
                                                   afterEight]);

    // A big frame in between starts the count again; the size fits the largest small frame (600 KB → 1 MB).
    WriteFrame(writer, big);
    [writer shrinkIfIdle];
    for (int frame = 0; frame < 7; frame++) {
        WriteFrame(writer, frame == 3 ? medium : nil);
        [writer shrinkIfIdle];
    }
    WriteFrame(writer, big);
    [writer shrinkIfIdle];
    for (int frame = 0; frame < 7; frame++) {
        WriteFrame(writer, frame == 3 ? medium : nil);
        [writer shrinkIfIdle];
    }
    size_t afterReset = writer.capacity;
    WriteFrame(writer, nil);
    [writer shrinkIfIdle];
    size_t fitted = writer.capacity;
    ListenerTestsRecord(afterReset == 4 * 1024 * 1024 && fitted == 1024 * 1024,
                        @"a large frame resets the count, and the shrink fits the largest small frame",
                        [NSString stringWithFormat:@"afterReset=%zu fitted=%zu", afterReset, fitted]);

    // A buffer of 1 MB or less is never shrunk.
    AdamEPeerlessFrameWriter *modest = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:1024 * 1024];
    for (int frame = 0; frame < 16; frame++) {
        WriteFrame(modest, nil);
        [modest shrinkIfIdle];
    }
    ListenerTestsRecord(modest.capacity == 1024 * 1024, @"a buffer of 1 MB or less is not shrunk",
                        [NSString stringWithFormat:@"capacity=%zu", modest.capacity]);
}

// A frame of a header and one string value. The string reserves 5 + 3 bytes a character before converting, so an
// ASCII string of n characters needs 8 (header) + 1 (tag) + 5 + 3n bytes while encoding but ends up about n long.
static void WriteStringFrame(AdamEPeerlessFrameWriter *writer, NSString *value) {
    [writer reset];
    [writer writeHeader:AdamEPeerlessFrameKindQuery];
    [writer writeValue:value];
}

// Judged by final length, these frames would shrink the buffer after 8 and regrow it on the 9th, forever.
static void FramesThatNeedMoreThanTheirLengthDoNotShrink(void) {
    // 500,000 chars: need 14 + 1,500,000 = 1,500,014, so from 64 bytes the buffer doubles to 2 MB (2,097,152); the
    // frame is 9 + 3 (varint) + 500,000 = 500,012 bytes, under a quarter (524,288). Its need is not.
    NSString *large = [@"" stringByPaddingToLength:500000 withString:@"a" startingAtIndex:0];
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    WriteStringFrame(writer, large);
    [writer shrinkIfIdle];
    size_t first = writer.capacity, lengthOfOne = writer.length;
    // Checked after every frame: a shrink on the 8th is undone by the 9th, so the end alone would hide it.
    BOOL steady = YES;
    for (int frame = 0; frame < 10; frame++) {
        WriteStringFrame(writer, large);
        [writer shrinkIfIdle];
        steady &= writer.capacity == first;
    }
    ListenerTestsRecord(first == 2 * 1024 * 1024 && lengthOfOne < first / 4 && steady,
                        @"frames whose strings need over a quarter of the buffer don't shrink it, however short",
                        [NSString stringWithFormat:@"first=%zu length=%zu steady=%d final=%zu", first, lengthOfOne,
                                                   steady, writer.capacity]);

    // The shrink fits the need too: after a 4 MB frame, 8 frames of a 200,000-char string (need 600,014; length
    // 200,012) cut the buffer to 1 MB, not 256 KB, and the next such frame doesn't grow it again.
    NSString *medium = [@"" stringByPaddingToLength:200000 withString:@"a" startingAtIndex:0];
    WriteFrame(writer, [NSMutableData dataWithLength:3 * 1024 * 1024]);
    [writer shrinkIfIdle];
    size_t afterBig = writer.capacity;
    for (int frame = 0; frame < 8; frame++) {
        WriteStringFrame(writer, medium);
        [writer shrinkIfIdle];
    }
    size_t fitted = writer.capacity;
    WriteStringFrame(writer, medium);
    size_t whileEncoding = writer.capacity;
    ListenerTestsRecord(afterBig == 4 * 1024 * 1024 && fitted == 1024 * 1024 && whileEncoding == fitted,
                        @"a shrink fits the most the small frames needed, not their length",
                        [NSString stringWithFormat:@"afterBig=%zu fitted=%zu whileEncoding=%zu", afterBig, fitted,
                                                   whileEncoding]);
}

// The golden frames above are built from the writer's building blocks, so they say nothing about -writeQuerySnapshot:
// itself, the method a query listener calls. These tests give it a stand-in snapshot (TestSupport.h) and compare the
// whole frame.
static void WriteQuerySnapshotEmpty(NSString *fixtures) {
    NSString *name = @"-writeQuerySnapshot: of an empty snapshot writes query-empty";
    PeerlessFakeQuerySnapshot *snapshot = [PeerlessFakeQuerySnapshot snapshotFromCache:YES hasPendingWrites:NO documents:@[]];
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeQuerySnapshot:(id)snapshot];
    NSData *expected = Fixture(fixtures, @"query-empty", name);
    if (expected != nil)
        Expect(name, expected, writer);
}

// A snapshot with pending writes, not from cache, of three documents whose flags all differ. Each document has at most
// one field, so NSDictionary's order can't matter. items/c does not exist, and holds data the writer must not write.
static PeerlessFakeQuerySnapshot *ThreeDocumentSnapshot(void) {
    return [PeerlessFakeQuerySnapshot snapshotFromCache:NO hasPendingWrites:YES documents:@[
        [PeerlessFakeDocument documentWithPath:@"items/a" exists:YES fromCache:NO hasPendingWrites:YES data:@{@"n": @1LL}],
        [PeerlessFakeDocument documentWithPath:@"items/b" exists:YES fromCache:YES hasPendingWrites:NO data:@{@"s": @"two"}],
        [PeerlessFakeDocument documentWithPath:@"items/c" exists:NO fromCache:NO hasPendingWrites:NO data:@{@"unread": @3LL}],
    ]];
}

// The frame -writeQuerySnapshot: must write for ThreeDocumentSnapshot, from the building blocks.
static NSData *ThreeDocumentFrame(void) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeHeader:AdamEPeerlessFrameKindQuery];
    [writer writeMetadataSectionFromCache:NO hasPendingWrites:YES];
    [writer beginSection:AdamEPeerlessSectionDocuments];
    [writer writeVarint:3];
    [writer writeString:@"items/a"];
    [writer writeByte:0x01 | 0x04];
    [writer writeVarint:1];
    [writer writeString:@"n"];
    [writer writeValue:@1LL];
    [writer writeString:@"items/b"];
    [writer writeByte:0x01 | 0x02];
    [writer writeVarint:1];
    [writer writeString:@"s"];
    [writer writeValue:@"two"];
    [writer writeString:@"items/c"];
    [writer writeByte:0x00];
    [writer endSection];
    return Bytes(writer.bytes, writer.length);
}

static void WriteQuerySnapshotMatchesTheBlocks(void) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeQuerySnapshot:(id)ThreeDocumentSnapshot()];
    Expect(@"-writeQuerySnapshot: writes what the building blocks write", ThreeDocumentFrame(), writer);
}

// A full frame of a listener in changes mode is the version 1.0 frame with minor 1 in its header (byte 5) and the
// sequence section after its two sections. It returns how many documents it wrote.
static void WriteQuerySnapshotWithItsSequence(void) {
    const uint32_t sequences[] = {0, 0x12345678};
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    for (size_t index = 0; index < sizeof sequences / sizeof sequences[0]; index++) {
        uint32_t sequence = sequences[index];
        NSUInteger written = [writer writeQuerySnapshot:(id)ThreeDocumentSnapshot() sequence:sequence];
        NSMutableData *expected = [ThreeDocumentFrame() mutableCopy];
        ((uint8_t *)expected.mutableBytes)[5] = 1;
        const uint8_t section[] = {0x03, 0x04, 0x00, 0x00, 0x00, (uint8_t)sequence, (uint8_t)(sequence >> 8),
                                   (uint8_t)(sequence >> 16), (uint8_t)(sequence >> 24)};
        [expected appendBytes:section length:sizeof section];
        Expect([NSString stringWithFormat:@"-writeQuerySnapshot:sequence: adds minor 1 and sequence 0x%X", sequence],
               expected, writer);
        ListenerTestsRecord(written == 3,
                            [NSString stringWithFormat:@"-writeQuerySnapshot:sequence: returns the 3 documents it wrote "
                                                       @"(sequence 0x%X)", sequence],
                            [NSString stringWithFormat:@"returned %lu", (unsigned long)written]);
    }
}

// When the writer throws mid-snapshot (here, keys colliding in lone surrogates), the strong references its methods
// hold (the snapshot, its metadata, its documents) must be released as the exception unwinds. ARC does that only with
// -fobjc-arc-exceptions; without it a real FIRQuerySnapshot (and the Firestore instance it keeps alive) would leak.
static void AThrowingSnapshotIsReleased(void) {
    __weak PeerlessFakeQuerySnapshot *weakSnapshot = nil;
    BOOL threw = NO;
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    @autoreleasepool {
        unichar high[] = {'k', 0xD800};
        unichar low[] = {'k', 0xDC00};
        PeerlessFakeDocument *document = [PeerlessFakeDocument new];
        document.metadata = [PeerlessFakeMetadata new];
        document.reference = [PeerlessFakeReference new];
        document.reference.path = @"items/a";
        document.exists = YES;
        document.data = @{[NSString stringWithCharacters:high length:2]: @1LL, [NSString stringWithCharacters:low length:2]: @2LL};
        PeerlessFakeQuerySnapshot *snapshot = [PeerlessFakeQuerySnapshot new];
        snapshot.metadata = [PeerlessFakeMetadata new];
        snapshot.documents = @[document];
        weakSnapshot = snapshot;
        @try {
            [writer writeQuerySnapshot:(id)snapshot];
        } @catch (NSException *exception) {
            threw = YES;
        }
    }
    BOOL released = weakSnapshot == nil;
    if (threw && released) {
        passes++;
        printf("PASS a snapshot the writer throws on is released (ARC exception cleanup)\n");
    } else {
        failures++;
        printf("FAIL a snapshot the writer throws on is released: threw=%d released=%d\n", threw, released);
    }
}

void ListenerTestsRecord(BOOL ok, NSString *name, NSString *detail) {
    if (ok) {
        passes++;
        printf("PASS %s\n", name.UTF8String);
    } else {
        failures++;
        printf("FAIL %s\n  %s\n", name.UTF8String, detail.UTF8String);
    }
}

static void LargeDocument(NSString *fixtures) {
    NSMutableDictionary *fields = [NSMutableDictionary dictionary];
    NSMutableArray<NSString *> *keys = [NSMutableArray array];
    for (int i = 0; i < 16381; i++) {
        NSString *key = [NSString stringWithFormat:@"k%d", i];
        [keys addObject:key];
        fields[key] = NSNull.null;
    }
    NSMutableArray *list = [NSMutableArray array];
    for (int i = 0; i < 8192; i++)
        [list addObjectsFromArray:@[@NO, @YES]];
    NSMutableData *blob = [NSMutableData dataWithLength:3360 * 256];
    uint8_t *bytes = blob.mutableBytes;
    for (NSUInteger i = 0; i < blob.length; i++)
        bytes[i] = (uint8_t)i;
    fields[@"list"] = list;
    fields[@"text"] = [@"" stringByPaddingToLength:8192 withString:@"😀" startingAtIndex:0];
    fields[@"blob"] = blob;
    [keys addObjectsFromArray:@[@"list", @"text", @"blob"]];

    // NSDictionary enumeration order is unspecified. Pin the fixture order for the digest,
    // then exercise the writer's actual large-dictionary path independently.
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeHeader:AdamEPeerlessFrameKindDocument];
    [writer writeMetadataSectionFromCache:NO hasPendingWrites:NO];
    [writer beginSection:AdamEPeerlessSectionDocuments];
    [writer writeVarint:1];
    [writer writeString:@"fixtures/large"];
    [writer writeByte:1];
    [writer writeVarint:(uint32_t)keys.count];
    for (NSString *key in keys) {
        [writer writeString:key];
        [writer writeValue:fields[key]];
    }
    [writer endSection];
    uint8_t digest[CC_SHA256_DIGEST_LENGTH];
    CC_SHA256(writer.bytes, (CC_LONG)writer.length, digest);
    NSString *actual = Hex(digest, sizeof digest).lowercaseString;
    NSString *path = [fixtures stringByAppendingPathComponent:@"document-large.sha256"];
    NSString *expected = [NSString stringWithContentsOfFile:path encoding:NSUTF8StringEncoding error:nil];
    ListenerTestsRecord([actual isEqualToString:[expected stringByTrimmingCharactersInSet:
                        NSCharacterSet.whitespaceAndNewlineCharacterSet]], @"document-large", actual);
    [writer reset];
    [writer writeMapBody:fields];
    NSData *nativeBody = Bytes(writer.bytes, writer.length);

    // Follow this dictionary's current key order, but look up each value independently
    // so swapping two entries in the writer's parallel value buffer cannot pass.
    NSMutableData *storage = [NSMutableData dataWithLength:fields.count * sizeof(const void *)];
    const void **nativeKeys = storage.mutableBytes;
    CFDictionaryGetKeysAndValues((__bridge CFDictionaryRef)fields, nativeKeys, NULL);
    [writer reset];
    [writer writeVarint:(uint32_t)fields.count];
    for (NSUInteger i = 0; i < fields.count; i++) {
        NSString *key = (__bridge NSString *)nativeKeys[i];
        [writer writeString:key];
        [writer writeValue:fields[key]];
    }
    ListenerTestsRecord([nativeBody isEqualToData:Bytes(writer.bytes, writer.length)],
                        @"large dictionary", @"map body differs from independent key lookups");
}

int main(int argc, const char *argv[]) {
    @autoreleasepool {
        if (argc < 2) {
            fprintf(stderr, "usage: GoldenFixtureTests <fixtures/wire directory>\n");
            return 2;
        }
        NSString *fixtures = [NSString stringWithUTF8String:argv[1]];
        DocumentScalars(fixtures);
        LargeDocument(fixtures);
        DocumentMissing(fixtures);
        QueryNested(fixtures);
        QueryNestedWithItsSequence(fixtures);
        QueryChanges(fixtures);
        QueryChangesNotRaised(fixtures);
        QueryEmpty(fixtures);
        AReusedWriterProducesTheSameFrameAgain(fixtures);
        WriteQuerySnapshotEmpty(fixtures);
        WriteQuerySnapshotMatchesTheBlocks();
        WriteQuerySnapshotWithItsSequence();
        StringEdgeCases();
        UnsignedNumbersNeverWrap();
        RefusesNestingDeeperThan100();
        DepthLimitAtDocumentDepth();
        CollidingLoneSurrogateKeysAreRefused();
        AThrowingSnapshotIsReleased();
        ShrinkingDropsTheContentAndKeepsWorking();
        AnIdleWriterGivesBackAnOversizedBuffer();
        FramesThatNeedMoreThanTheirLengthDoNotShrink();
        RunListenerTests();
        RunChangesTests(fixtures);
        printf("SHIM_TESTS passed=%d failed=%d\n", passes, failures);
        return failures == 0 ? 0 : 1;
    }
}
