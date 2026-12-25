// Tests of changes mode (wire format 1.1), in two parts.
//
// The writer: its new building blocks, with the byte vectors of the Android writer's FrameWriterTest.kt, and the
// changes-only frame as a whole. The frame built from the blocks is in GoldenFixtureTests.m, with the other golden
// frames.
//
// The listener: which frame it chooses for a snapshot and what a changes-only frame holds, test for test what the
// Android shim's EncodeQueryTest.kt and EncoderTest.kt check there. Each test listens through
// adame_peerless_listen_query_frames itself, to a stand-in query, and then calls the listener's block with stand-in
// snapshots as Firestore would. A real FIRQuerySnapshot can't be built outside the SDK, so the change lists here are
// built by this file's own view, the way the SDK builds them; the SDK's real lists are tested on a device, against
// the binding. Every frame is taken apart and applied, by the rule in docs/wire-format.md, to the result the frames
// before it left, and must give the snapshot's own result.
#import <Foundation/Foundation.h>
#import <pthread.h>

#import <FirebaseFirestoreInternal/FIRFirestoreErrors.h>

#import "AdamEPeerlessFrameWriter.h"
#import "AdamEPeerlessTesting.h"
#import "TestSupport.h"

// Bytes as "50 4C 53 46", the form the expected vectors below are written in.
static NSString *SpacedHex(NSData *data) {
    const uint8_t *bytes = data.bytes;
    NSMutableArray<NSString *> *parts = [NSMutableArray arrayWithCapacity:data.length];
    for (NSUInteger index = 0; index < data.length; index++)
        [parts addObject:[NSString stringWithFormat:@"%02X", bytes[index]]];
    return [parts componentsJoinedByString:@" "];
}

static NSData *Content(AdamEPeerlessFrameWriter *writer) {
    return [NSData dataWithBytes:writer.bytes length:writer.length];
}

// What `write` leaves in a new writer.
static NSString *Written(void (^write)(AdamEPeerlessFrameWriter *writer)) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    write(writer);
    return SpacedHex(Content(writer));
}

// One row of a test: nothing if the bytes are the expected ones, else a line for the failure's detail.
static void Check(NSMutableArray<NSString *> *wrong, NSString *row, NSString *expected, NSString *actual) {
    if (![expected isEqualToString:actual])
        [wrong addObject:[NSString stringWithFormat:@"%@: expected %@, actual %@", row, expected, actual]];
}

static void Record(NSString *name, NSArray<NSString *> *wrong) {
    ListenerTestsRecord(wrong.count == 0, name, [wrong componentsJoinedByString:@"\n  "]);
}

// The name of what `write` raises, or nil if it raises nothing.
static NSString *Raised(void (^write)(void)) {
    @try {
        write();
        return nil;
    } @catch (NSException *exception) {
        return exception.name;
    }
}

static void TheHeaderCarriesTheMinorVersionItIsGiven(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSString *plain = @"50 4C 53 46 01 00 01 00";
    Check(wrong, @"no minor", plain, Written(^(AdamEPeerlessFrameWriter *writer) {
        [writer writeHeader:AdamEPeerlessFrameKindQuery];
    }));
    Check(wrong, @"minor 0", plain, Written(^(AdamEPeerlessFrameWriter *writer) {
        [writer writeHeader:AdamEPeerlessFrameKindQuery minor:0];
    }));
    Check(wrong, @"a changes-only frame", @"50 4C 53 46 01 01 03 00", Written(^(AdamEPeerlessFrameWriter *writer) {
        [writer writeHeader:AdamEPeerlessFrameKindQueryChanges minor:AdamEPeerlessMinorChanges];
    }));
    Record(@"the header carries the minor version it is given", wrong);
}

// A sequence past INT32_MAX is more than a varint holds: it is four fixed bytes.
static void ASequenceIsFourBytesWhateverItsValue(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSString *(^section)(uint32_t) = ^(uint32_t sequence) {
        return Written(^(AdamEPeerlessFrameWriter *writer) {
            [writer writeSequenceSection:sequence];
        });
    };
    Check(wrong, @"0", @"03 04 00 00 00 00 00 00 00", section(0));
    Check(wrong, @"0x12345678", @"03 04 00 00 00 78 56 34 12", section(0x12345678));
    Check(wrong, @"0x80000000", @"03 04 00 00 00 00 00 00 80", section(0x80000000));
    Check(wrong, @"0xFFFFFFFF", @"03 04 00 00 00 FF FF FF FF", section(0xFFFFFFFF));
    Record(@"a sequence is four bytes whatever its value", wrong);
}

static void AChangesPrefixIsTheSequenceThenThreeCounts(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    Check(wrong, @"(0xFFFFFFFF, 128, 0, 1000)", @"FF FF FF FF 80 01 00 E8 07", Written(^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0xFFFFFFFF baseCount:128 newCount:0 changeCount:1000];
    }));
    // INT32_MAX is the largest count a decoder reads, as a five-byte varint ending in 07.
    Check(wrong, @"(0, INT32_MAX, INT32_MAX, INT32_MAX)", @"00 00 00 00 FF FF FF FF 07 FF FF FF FF 07 FF FF FF FF 07",
          Written(^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0 baseCount:INT32_MAX newCount:INT32_MAX changeCount:INT32_MAX];
    }));
    Record(@"a changes prefix is the sequence then three counts", wrong);
}

static NSString *Change(NSUInteger oldIndex, NSUInteger newIndex) {
    return Written(^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangeFromIndex:oldIndex toIndex:newIndex];
    });
}

// Type 0 added, 1 modified, 2 removed; each index is stored plus one, with 0 for none.
static void AChangesTypeComesFromWhichIndexesItHas(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    Check(wrong, @"(none, 0)", @"00 00 01", Change(NSNotFound, 0));
    Check(wrong, @"(none, 127)", @"00 00 80 01", Change(NSNotFound, 127));
    Check(wrong, @"(0, none)", @"02 01 00", Change(0, NSNotFound));
    Check(wrong, @"(5, none)", @"02 06 00", Change(5, NSNotFound));
    Check(wrong, @"(0, 0)", @"01 01 01", Change(0, 0));
    Check(wrong, @"(3, 1)", @"01 04 02", Change(3, 1));
    Record(@"a change's type comes from which indexes it has", wrong);
}

// What a writer holding a header holds after `write` raised `expected`: still the header alone, or the row is wrong.
static void CheckRefused(NSMutableArray<NSString *> *wrong, NSString *row, NSString *expected,
                         void (^write)(AdamEPeerlessFrameWriter *writer)) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeHeader:AdamEPeerlessFrameKindQueryChanges minor:AdamEPeerlessMinorChanges];
    NSString *before = SpacedHex(Content(writer));
    NSString *raised = Raised(^{
        write(writer);
    });
    if (![expected isEqualToString:raised])
        [wrong addObject:[NSString stringWithFormat:@"%@: expected %@, raised %@", row, expected, raised ?: @"nothing"]];
    Check(wrong, [row stringByAppendingString:@", the writer's content"], before, SpacedHex(Content(writer)));
}

// One more would be a varint whose fifth byte a decoder refuses. Android's writer refuses the same counts, which are
// negative ints there.
static void AChangesPrefixCountTheDecoderCouldNotReadIsRefusedBeforeAnythingIsWritten(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const uint32_t tooLarge = (uint32_t)INT32_MAX + 1;
    CheckRefused(wrong, @"a base of 2^31", NSRangeException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0 baseCount:tooLarge newCount:0 changeCount:0];
    });
    CheckRefused(wrong, @"a result of 2^31", NSRangeException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0 baseCount:0 newCount:tooLarge changeCount:0];
    });
    CheckRefused(wrong, @"2^31 changes", NSRangeException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0 baseCount:0 newCount:0 changeCount:tooLarge];
    });
    CheckRefused(wrong, @"a base of UINT32_MAX", NSRangeException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0 baseCount:UINT32_MAX newCount:0 changeCount:0];
    });
    Record(@"a changes prefix count the decoder could not read is refused before anything is written", wrong);
}

static void AChangeWithNeitherIndexIsRefusedBeforeAnythingIsWritten(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    CheckRefused(wrong, @"(none, none)", NSInvalidArgumentException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangeFromIndex:NSNotFound toIndex:NSNotFound];
    });
    Record(@"a change with neither index is refused before anything is written", wrong);
}

// iOS only. The frame stores index + 1, and the largest varint a decoder reads is 2^31 - 1, so INT32_MAX - 1 is the
// last index a frame can hold. Android's writer refuses the same indexes (its index + 1 overflows an int).
static void AnIndexTheDecoderCouldNotReadIsRefusedBeforeAnythingIsWritten(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const NSUInteger last = (NSUInteger)INT32_MAX - 1, tooLarge = (NSUInteger)INT32_MAX;
    Check(wrong, @"(INT32_MAX - 1, none)", @"02 FF FF FF FF 07 00", Change(last, NSNotFound));
    Check(wrong, @"(none, INT32_MAX - 1)", @"00 00 FF FF FF FF 07", Change(NSNotFound, last));
    Check(wrong, @"(INT32_MAX - 1, INT32_MAX - 1)", @"01 FF FF FF FF 07 FF FF FF FF 07", Change(last, last));
    NSArray<NSArray<NSNumber *> *> *refused = @[
        @[@(tooLarge), @(NSNotFound)],
        @[@(NSNotFound), @(tooLarge)],
        @[@(tooLarge), @0],
        @[@0, @(tooLarge)],
        @[@(NSNotFound - 1), @0],
        @[@0, @(NSNotFound - 1)],
        @[@(NSUIntegerMax), @0], // -1 as an NSInteger, which is Android's "none" and not this platform's
        @[@((NSUInteger)UINT32_MAX), @0],
        @[@((NSUInteger)UINT32_MAX + 1), @0], // would be index 0 if it were cut to 32 bits
    ];
    for (NSArray<NSNumber *> *pair in refused) {
        NSUInteger oldIndex = pair[0].unsignedIntegerValue, newIndex = pair[1].unsignedIntegerValue;
        CheckRefused(wrong, [NSString stringWithFormat:@"(%lu, %lu)", (unsigned long)oldIndex, (unsigned long)newIndex],
                     NSRangeException, ^(AdamEPeerlessFrameWriter *writer) {
            [writer writeChangeFromIndex:oldIndex toIndex:newIndex];
        });
    }
    Record(@"an index the decoder could not read is refused before anything is written", wrong);
}

static PeerlessFakeChange *Removed(NSUInteger oldIndex) {
    return [PeerlessFakeChange changeFromIndex:oldIndex toIndex:NSNotFound document:nil];
}

// The changes-only frame as the listener will ask for it, from stand-ins for the SDK's change list and documents. The
// first frame is fixtures/wire/query-changes.bin (README.md there): items/b removed at old index 1, items/c {n: 1}
// added at new index 0. Its bytes are written out here as well as read from the file, as in GoldenFixtureTest.kt.
static void WriteQueryChangesWritesTheWholeFrame(NSString *fixtures) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeHeader:AdamEPeerlessFrameKindDocument]; // what an earlier frame left, which the method must drop

    PeerlessFakeDocument *added = [PeerlessFakeDocument documentWithPath:@"items/c" exists:YES fromCache:NO
                                                        hasPendingWrites:NO data:@{@"n": @1LL}];
    NSArray *changes = @[Removed(1), [PeerlessFakeChange changeFromIndex:NSNotFound toIndex:0 document:added]];
    [writer writeQueryChanges:(id)changes documents:(id)@[added] fromCache:NO sequence:1 baseCount:2 newCount:2];
    NSString *expected = [@[
        @"50 4C 53 46 01 01 03 00",
        @"01 01 00 00 00 00",
        @"02 16 00 00 00 01 07 69 74 65 6D 73 2F 63 01 01 01 6E 03 01 00 00 00 00 00 00 00",
        @"03 0D 00 00 00 01 00 00 00 02 02 02 02 02 00 00 00 01",
    ] componentsJoinedByString:@" "];
    Check(wrong, @"the fixture's frame", expected, SpacedHex(Content(writer)));
    NSData *fixture = [NSData dataWithContentsOfFile:[fixtures stringByAppendingPathComponent:@"query-changes.bin"]];
    if (fixture == nil)
        [wrong addObject:[NSString stringWithFormat:@"query-changes.bin not found in %@", fixtures]];
    else
        Check(wrong, @"query-changes.bin", SpacedHex(fixture), SpacedHex(Content(writer)));

    // A document modified and moved, from 2 to 0, in a result from cache. The frame's own flags say from cache and
    // never pending; the document's flags are its own.
    PeerlessFakeDocument *moved = [PeerlessFakeDocument documentWithPath:@"items/d" exists:YES fromCache:YES
                                                        hasPendingWrites:NO data:@{@"n": @2LL}];
    changes = @[[PeerlessFakeChange changeFromIndex:2 toIndex:0 document:moved]];
    [writer writeQueryChanges:(id)changes documents:(id)@[moved] fromCache:YES sequence:0x80000001 baseCount:3 newCount:3];
    expected = [@[
        @"50 4C 53 46 01 01 03 00",
        @"01 01 00 00 00 01",
        @"02 16 00 00 00 01 07 69 74 65 6D 73 2F 64 03 01 01 6E 03 02 00 00 00 00 00 00 00",
        @"03 0A 00 00 00 01 00 00 80 03 03 01 01 03 01",
    ] componentsJoinedByString:@" "];
    Check(wrong, @"a document modified and moved", expected, SpacedHex(Content(writer)));

    // No changes at all, which is how a sync state change alone is sent: both sections are there, and empty.
    [writer writeQueryChanges:(id)@[] documents:(id)@[] fromCache:NO sequence:7 baseCount:3 newCount:3];
    expected = [@[
        @"50 4C 53 46 01 01 03 00",
        @"01 01 00 00 00 00",
        @"02 01 00 00 00 00",
        @"03 07 00 00 00 07 00 00 00 03 03 00",
    ] componentsJoinedByString:@" "];
    Check(wrong, @"an empty change list", expected, SpacedHex(Content(writer)));
    Record(@"-writeQueryChanges: writes the whole changes-only frame, query-changes among them", wrong);
}

// The listener sends such a snapshot in full instead. The writer's own check is a backstop: it must not leave a frame
// a decoder would refuse where a valid one was.
static void WriteQueryChangesRefusesAFrameADecoderWould(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PeerlessFakeDocument *document = [PeerlessFakeDocument documentWithPath:@"items/c" exists:YES fromCache:NO
                                                           hasPendingWrites:NO data:@{@"n": @1LL}];
    NSArray *added = @[[PeerlessFakeChange changeFromIndex:NSNotFound toIndex:0 document:document]];
    CheckRefused(wrong, @"a change with a new index and no document for it", NSInternalInconsistencyException,
                 ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)added documents:(id)@[] fromCache:NO sequence:1 baseCount:0 newCount:1];
    });
    CheckRefused(wrong, @"a document for a removal", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)@[Removed(0)] documents:(id)@[document] fromCache:NO sequence:1 baseCount:1 newCount:0];
    });
    CheckRefused(wrong, @"a base past INT32_MAX", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)@[] documents:(id)@[] fromCache:NO sequence:1 baseCount:0x80000000 newCount:1];
    });
    CheckRefused(wrong, @"a result past INT32_MAX", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)@[] documents:(id)@[] fromCache:NO sequence:1 baseCount:1 newCount:0x80000000];
    });
    // What the one-change block refuses, behind a change the frame could hold: found before the reset too, and
    // raised as this method's own exception.
    NSArray *neither = @[Removed(0), [PeerlessFakeChange changeFromIndex:NSNotFound toIndex:NSNotFound document:nil]];
    CheckRefused(wrong, @"a change with neither index", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)neither documents:(id)@[] fromCache:NO sequence:1 baseCount:1 newCount:0];
    });
    NSArray *oldTooLarge = @[Removed(0), Removed((NSUInteger)INT32_MAX)];
    CheckRefused(wrong, @"an old index of INT32_MAX", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)oldTooLarge documents:(id)@[] fromCache:NO sequence:1 baseCount:2 newCount:0];
    });
    NSArray *newTooLarge = @[Removed(0), [PeerlessFakeChange changeFromIndex:NSNotFound toIndex:(NSUInteger)INT32_MAX
                                                                     document:document]];
    CheckRefused(wrong, @"a new index of INT32_MAX", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)newTooLarge documents:(id)@[document] fromCache:NO sequence:1 baseCount:1 newCount:1];
    });
    // The last index a frame holds is still written.
    NSArray *lastIndex = @[Removed((NSUInteger)INT32_MAX - 1)];
    AdamEPeerlessFrameWriter *holding = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    NSString *lastRaised = Raised(^{
        [holding writeQueryChanges:(id)lastIndex documents:(id)@[] fromCache:NO sequence:1 baseCount:INT32_MAX
                          newCount:INT32_MAX - 1];
    });
    if (lastRaised != nil)
        [wrong addObject:[NSString stringWithFormat:@"an old index of INT32_MAX - 1: raised %@", lastRaised]];
    else
        Check(wrong, @"an old index of INT32_MAX - 1, the changes section",
              @"03 16 00 00 00 01 00 00 00 FF FF FF FF 07 FE FF FF FF 07 01 02 FF FF FF FF 07 00",
              SpacedHex([Content(holding) subdataWithRange:NSMakeRange(20, 27)]));

    // Removals of the first document, again and again: 1,024 of them are the most a frame holds.
    NSMutableArray *removals = [NSMutableArray array];
    for (NSUInteger index = 0; index < AdamEPeerlessMaxChanges; index++)
        [removals addObject:Removed(0)];
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    NSString *raised = Raised(^{
        [writer writeQueryChanges:(id)removals documents:(id)@[] fromCache:NO sequence:1
                        baseCount:(uint32_t)AdamEPeerlessMaxChanges newCount:0];
    });
    // Header 8, metadata 6, no documents 6, then the changes section: 5, a prefix of 4 + 2 + 1 + 2, and 3 a removal.
    const size_t expectedLength = 8 + 6 + 6 + 5 + 9 + 3 * AdamEPeerlessMaxChanges;
    if (raised != nil || writer.length != expectedLength)
        [wrong addObject:[NSString stringWithFormat:@"1,024 changes: raised %@, length %zu, expected %zu",
                                                    raised ?: @"nothing", writer.length, expectedLength]];
    else
        Check(wrong, @"1,024 changes, the changes section's start", @"03 09 0C 00 00 01 00 00 00 80 08 00 80 08 02 01 00",
              SpacedHex([Content(writer) subdataWithRange:NSMakeRange(20, 17)]));
    [removals addObject:Removed(0)];
    CheckRefused(wrong, @"1,025 changes", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *refusing) {
        [refusing writeQueryChanges:(id)removals documents:(id)@[] fromCache:NO sequence:1
                          baseCount:(uint32_t)AdamEPeerlessMaxChanges + 1 newCount:0];
    });
    Record(@"-writeQueryChanges: refuses a frame a decoder would, and keeps what the writer held", wrong);
}


// ---- The listener. First what the tests are made of: documents, a view that turns them into snapshots, and a
// listener whose frames are checked as they arrive. ----

static void CheckInt(NSMutableArray<NSString *> *wrong, NSString *row, long long expected, long long actual) {
    if (expected != actual)
        [wrong addObject:[NSString stringWithFormat:@"%@: expected %lld, actual %lld", row, expected, actual]];
}

static void CheckTrue(NSMutableArray<NSString *> *wrong, NSString *row, BOOL condition) {
    if (!condition)
        [wrong addObject:row];
}

// A long text cut down to what a failure's detail can show.
static NSString *Brief(NSString *text) {
    return text.length <= 400 ? text : [[text substringToIndex:400] stringByAppendingFormat:@"... (%lu characters)",
                                                                                           (unsigned long)text.length];
}

// As Check, for texts that may be as long as a 1,000-document result.
static void CheckBrief(NSMutableArray<NSString *> *wrong, NSString *row, NSString *expected, NSString *actual) {
    if (![expected isEqualToString:actual])
        [wrong addObject:[NSString stringWithFormat:@"%@: expected %@, actual %@", row, Brief(expected), Brief(actual)]];
}

// As Check, for frames: where they first differ, not all of both.
static void CheckBytes(NSMutableArray<NSString *> *wrong, NSString *row, NSData *expected, NSData *actual) {
    if ([expected isEqualToData:actual])
        return;
    const uint8_t *want = expected.bytes, *got = actual.bytes;
    NSUInteger shared = MIN(expected.length, actual.length), at = 0;
    while (at < shared && want[at] == got[at])
        at++;
    NSUInteger from = at < 8 ? 0 : at - 8;
    [wrong addObject:[NSString stringWithFormat:@"%@: %lu bytes expected, %lu actual, different from byte %lu: expected "
                      @"...%@, actual ...%@", row, (unsigned long)expected.length, (unsigned long)actual.length,
                      (unsigned long)at,
                      SpacedHex([expected subdataWithRange:NSMakeRange(from, MIN(expected.length - from, 24))]),
                      SpacedHex([actual subdataWithRange:NSMakeRange(from, MIN(actual.length - from, 24))])]];
}

// One document as a test describes it and as the view keeps it. `rank` orders the result (then the identifier) and is
// no part of what is sent; the document's one field is `n`, unless a test gives it other data.
@interface PLSDoc : NSObject
@property(nonatomic, copy) NSString *identifier;
@property(nonatomic) long long rank;
@property(nonatomic, copy) NSDictionary *data;
@property(nonatomic) BOOL gone;    // deleted
@property(nonatomic) BOOL pending; // written on this device and not yet acknowledged
@end

@implementation PLSDoc
@end

static PLSDoc *DocWith(NSString *identifier, long long rank, NSDictionary *data) {
    PLSDoc *document = [PLSDoc new];
    document.identifier = identifier;
    document.rank = rank;
    document.data = data;
    return document;
}

static PLSDoc *DocN(NSString *identifier, long long rank, long long n) {
    return DocWith(identifier, rank, @{@"n": @(n)});
}

static PLSDoc *Doc(NSString *identifier, long long rank) {
    return DocN(identifier, rank, 0);
}

static PLSDoc *Gone(NSString *identifier) {
    PLSDoc *document = DocWith(identifier, 0, @{});
    document.gone = YES;
    return document;
}

static PLSDoc *Pending(NSString *identifier, long long rank, long long n) {
    PLSDoc *document = DocN(identifier, rank, n);
    document.pending = YES;
    return document;
}

// A document the writer refuses: its innermost array is nested one level deeper than the format allows.
static PLSDoc *TooDeep(NSString *identifier, long long rank) {
    id deep = @"leaf";
    for (int depth = 0; depth < 100; depth++)
        deep = @[deep];
    return DocWith(identifier, rank, @{@"deep": deep});
}

// d<from> to d<from + count - 1>, each ranked by its number, all with the same `n`.
static NSArray<PLSDoc *> *DocsFrom(NSUInteger from, NSUInteger count, long long n) {
    NSMutableArray<PLSDoc *> *documents = [NSMutableArray arrayWithCapacity:count];
    for (NSUInteger index = from; index < from + count; index++)
        [documents addObject:DocN([NSString stringWithFormat:@"d%lu", (unsigned long)index], (long long)index, n)];
    return documents;
}

static NSArray<PLSDoc *> *Docs(NSUInteger count, long long n) {
    return DocsFrom(0, count, n);
}

// The four documents most back-off tests listen to, all changed at once: a change list that is large.
static NSArray<PLSDoc *> *All(long long n) {
    return @[DocN(@"a", 1, n), DocN(@"b", 2, n), DocN(@"c", 3, n), DocN(@"d", 4, n)];
}

static NSString *Repeated(NSString *text, NSUInteger times) {
    return [@"" stringByPaddingToLength:text.length * times withString:text startingAtIndex:0];
}

static NSString *Last(NSString *text, NSUInteger count) {
    return text.length <= count ? text : [text substringFromIndex:text.length - count];
}

typedef NS_ENUM(int, PLSSource) {
    PLSSourceServer, // documents as the server reports them, on a target that is current
    PLSSourceCache,  // documents read from the cache before the server has answered
    PLSSourceLocal,  // a write made on this device: no word from the server
};

static const NSComparator PLSByRank = ^NSComparisonResult(PLSDoc *left, PLSDoc *right) {
    if (left.rank != right.rank)
        return left.rank < right.rank ? NSOrderedAscending : NSOrderedDescending;
    return [left.identifier compare:right.identifier];
};

// In place of the SDK's view of a query ordered by rank: it keeps the result, and for the documents a test feeds it
// makes the snapshot the SDK would raise, change list included. Read from the SDK's source (12.18.0: core/view.cc,
// core/view_snapshot.cc and api/query_snapshot.h), the list is the removals, then the additions, then the
// modifications, each kind in the query's order of the documents its changes carry. For additions and modifications
// that is the new result's order. A removal carries the document as the view last had it, so removals are in the old
// result's order, except for a document that a change of its own pushed out of a limit: it is carried as changed,
// and removed where that version sorts. A document whose data is equal is left out, also when only its pending state
// changed; and each change's indexes are found by replaying the list over the old result: take the document out at
// its old index, then put it in and see where it lands.
@interface PLSFakeView : NSObject
/// As limit(to:): the result keeps its first `limit` documents and forgets the rest. 0 is no limit.
@property(nonatomic) NSUInteger limit;
- (PeerlessFakeQuerySnapshot *)apply:(NSArray<PLSDoc *> *)documents from:(PLSSource)source;
@end

@implementation PLSFakeView {
    NSArray<PLSDoc *> *_result;
    NSMutableSet<NSString *> *_mutated; // the documents with a write pending
    BOOL _fromCache;
}

- (instancetype)init {
    if ((self = [super init])) {
        _result = @[];
        _mutated = [NSMutableSet set];
        _fromCache = YES;
    }
    return self;
}

- (PeerlessFakeDocument *)document:(PLSDoc *)document {
    return [PeerlessFakeDocument documentWithPath:[@"items/" stringByAppendingString:document.identifier] exists:YES
                                        fromCache:_fromCache hasPendingWrites:[_mutated containsObject:document.identifier]
                                             data:document.data];
}

- (PeerlessFakeQuerySnapshot *)apply:(NSArray<PLSDoc *> *)documents from:(PLSSource)source {
    NSMutableDictionary<NSString *, PLSDoc *> *before = [NSMutableDictionary dictionary];
    for (PLSDoc *document in _result)
        before[document.identifier] = document;
    NSMutableDictionary<NSString *, PLSDoc *> *after = [before mutableCopy];
    for (PLSDoc *document in documents) {
        if (document.gone) {
            [after removeObjectForKey:document.identifier];
            [_mutated removeObject:document.identifier];
            continue;
        }
        // Equal data is the same document to the SDK, whatever version the server gave it.
        PLSDoc *old = before[document.identifier];
        BOOL same = old != nil && old.rank == document.rank && [old.data isEqual:document.data];
        after[document.identifier] = same ? old : document;
        if (document.pending)
            [_mutated addObject:document.identifier];
        else
            [_mutated removeObject:document.identifier];
    }
    NSArray<PLSDoc *> *result = [after.allValues sortedArrayUsingComparator:PLSByRank];
    if (self.limit > 0 && result.count > self.limit)
        result = [result subarrayWithRange:NSMakeRange(0, self.limit)];
    NSMutableDictionary<NSString *, PLSDoc *> *kept = [NSMutableDictionary dictionary];
    for (PLSDoc *document in result)
        kept[document.identifier] = document;
    [_mutated intersectSet:[NSSet setWithArray:kept.allKeys]];
    if (source != PLSSourceLocal)
        _fromCache = source == PLSSourceCache;

    NSMutableArray<PLSDoc *> *working = [_result mutableCopy];
    NSMutableArray<PeerlessFakeChange *> *changes = [NSMutableArray array];
    NSUInteger (^put)(PLSDoc *) = ^(PLSDoc *document) {
        NSUInteger index = [working indexOfObject:document inSortedRange:NSMakeRange(0, working.count)
                                          options:NSBinarySearchingInsertionIndex usingComparator:PLSByRank];
        [working insertObject:document atIndex:index];
        return index;
    };
    // Each removal as the old document and the one its change carries: the changed version of a document that is
    // still there but past the limit, the old one otherwise.
    NSMutableArray<NSArray<PLSDoc *> *> *removals = [NSMutableArray array];
    for (PLSDoc *old in _result) {
        if (kept[old.identifier] == nil)
            [removals addObject:@[old, after[old.identifier] ?: old]];
    }
    [removals sortUsingComparator:^NSComparisonResult(NSArray<PLSDoc *> *left, NSArray<PLSDoc *> *right) {
        return PLSByRank(left[1], right[1]);
    }];
    for (NSArray<PLSDoc *> *removal in removals) {
        NSUInteger index = [working indexOfObjectIdenticalTo:removal[0]];
        [working removeObjectAtIndex:index];
        [changes addObject:[PeerlessFakeChange changeFromIndex:index toIndex:NSNotFound
                                                      document:[self document:removal[1]]]];
    }
    for (PLSDoc *document in result) {
        if (before[document.identifier] == nil)
            [changes addObject:[PeerlessFakeChange changeFromIndex:NSNotFound toIndex:put(document)
                                                          document:[self document:document]]];
    }
    for (PLSDoc *document in result) {
        PLSDoc *old = before[document.identifier];
        if (old == nil || old == document)
            continue;
        NSUInteger index = [working indexOfObjectIdenticalTo:old];
        [working removeObjectAtIndex:index];
        [changes addObject:[PeerlessFakeChange changeFromIndex:index toIndex:put(document)
                                                      document:[self document:document]]];
    }
    NSAssert([working isEqualToArray:result], @"the view's change list does not lead to its result");
    _result = result;

    // The snapshot's documents and its changes' documents are different objects, as they are in the SDK.
    NSMutableArray<PeerlessFakeDocument *> *snapshotDocuments = [NSMutableArray arrayWithCapacity:result.count];
    for (PLSDoc *document in result)
        [snapshotDocuments addObject:[self document:document]];
    PeerlessFakeQuerySnapshot *snapshot = [PeerlessFakeQuerySnapshot snapshotFromCache:_fromCache
                                                                      hasPendingWrites:_mutated.count > 0
                                                                             documents:snapshotDocuments];
    snapshot.changes = changes;
    return snapshot;
}

@end

// A forward-only reader of a frame's bytes. Reading past the end sets `failed` and gives zeros.
typedef struct {
    const uint8_t *bytes;
    NSUInteger length;
    NSUInteger position;
    BOOL failed;
} PLSReader;

static PLSReader ReaderOf(NSData *data) {
    return (PLSReader){.bytes = data.bytes, .length = data.length};
}

static uint8_t ReadByte(PLSReader *reader) {
    if (reader->position >= reader->length) {
        reader->failed = YES;
        return 0;
    }
    return reader->bytes[reader->position++];
}

static uint32_t ReadInt(PLSReader *reader) {
    uint32_t value = 0;
    for (int shift = 0; shift < 32; shift += 8)
        value |= (uint32_t)ReadByte(reader) << shift;
    return value;
}

static uint32_t ReadVarint(PLSReader *reader) {
    uint32_t value = 0;
    for (int shift = 0; shift < 35; shift += 7) {
        uint8_t next = ReadByte(reader);
        value |= (uint32_t)(next & 0x7F) << shift;
        if (next < 0x80)
            return value;
    }
    reader->failed = YES;
    return 0;
}

static NSString *ReadString(PLSReader *reader) {
    uint32_t length = ReadVarint(reader);
    if (reader->failed || length > reader->length - reader->position) {
        reader->failed = YES;
        return @"";
    }
    NSString *text = [[NSString alloc] initWithBytes:reader->bytes + reader->position length:length
                                            encoding:NSUTF8StringEncoding];
    reader->position += length;
    return text ?: @"";
}

// A frame taken apart: its header and its sections.
@interface PLSTestFrame : NSObject
@property(nonatomic) uint8_t minor;
@property(nonatomic) uint8_t kind;
/// The sections' identifiers in the frame's order, as "1 2 3".
@property(nonatomic, copy) NSString *sectionIds;
@property(nonatomic) NSDictionary<NSNumber *, NSData *> *sections;
/// Nil for bytes that aren't a frame: the magic, the major version, or sections that don't fill it exactly.
+ (nullable instancetype)frameWithBytes:(NSData *)bytes;
@end

@implementation PLSTestFrame
+ (instancetype)frameWithBytes:(NSData *)bytes {
    const uint8_t *raw = bytes.bytes;
    if (bytes.length < 8 || memcmp(raw, "PLSF", 4) != 0 || raw[4] != 1 || raw[7] != 0)
        return nil;
    PLSTestFrame *frame = [self new];
    frame.minor = raw[5];
    frame.kind = raw[6];
    NSMutableArray<NSString *> *ids = [NSMutableArray array];
    NSMutableDictionary<NSNumber *, NSData *> *sections = [NSMutableDictionary dictionary];
    NSUInteger position = 8;
    while (position < bytes.length) {
        if (bytes.length - position < 5)
            return nil;
        uint8_t section = raw[position];
        uint32_t length;
        memcpy(&length, raw + position + 1, 4); // little-endian, as every Apple platform is
        if (length > bytes.length - position - 5 || sections[@(section)] != nil)
            return nil;
        [ids addObject:[NSString stringWithFormat:@"%d", section]];
        sections[@(section)] = [bytes subdataWithRange:NSMakeRange(position + 5, length)];
        position += 5 + length;
    }
    frame.sectionIds = [ids componentsJoinedByString:@" "];
    frame.sections = sections;
    return frame;
}
@end

// One document as a decoder would hold it after a frame: its path, its field `n` and its flags (0x01 exists, 0x02 from
// cache, 0x04 pending).
@interface PLSHeld : NSObject
@property(nonatomic, copy) NSString *path;
@property(nonatomic) long long n;
@property(nonatomic) uint8_t flags;
@end

@implementation PLSHeld
@end

static NSString *DescribedOne(NSString *path, long long n, uint8_t flags) {
    return [NSString stringWithFormat:@"%@=%lld%@%@%@", path, n, flags & 0x01 ? @"" : @"(missing)",
                                      flags & 0x02 ? @"c" : @"", flags & 0x04 ? @"p" : @""];
}

// A result as "items/a=1 items/b=2c": each document's path and `n`, then c if it is from cache and p if it is pending.
static NSString *Described(NSArray<PLSHeld *> *documents) {
    NSMutableArray<NSString *> *parts = [NSMutableArray arrayWithCapacity:documents.count];
    for (PLSHeld *document in documents)
        [parts addObject:DescribedOne(document.path, document.n, document.flags)];
    return [parts componentsJoinedByString:@" "];
}

static uint8_t FlagsOf(PeerlessFakeDocument *document) {
    return (document.exists ? 0x01 : 0) | (document.metadata.isFromCache ? 0x02 : 0)
        | (document.metadata.hasPendingWrites ? 0x04 : 0);
}

// The same for the stand-in documents a snapshot or a change list holds.
static NSString *DescribedDocuments(NSArray<PeerlessFakeDocument *> *documents) {
    NSMutableArray<NSString *> *parts = [NSMutableArray arrayWithCapacity:documents.count];
    for (PeerlessFakeDocument *document in documents)
        [parts addObject:DescribedOne(document.reference.path, [document.data[@"n"] longLongValue], FlagsOf(document))];
    return [parts componentsJoinedByString:@" "];
}

static NSString *Paths(NSArray<PLSHeld *> *documents) {
    return [[documents valueForKey:@"path"] componentsJoinedByString:@" "];
}

// The documents of a section 2 whose documents each have the one field `n`, an integer. Nil for anything else.
static NSMutableArray<PLSHeld *> *ReadDocuments(NSData *section) {
    if (section == nil)
        return nil;
    PLSReader reader = ReaderOf(section);
    uint32_t count = ReadVarint(&reader);
    NSMutableArray<PLSHeld *> *documents = [NSMutableArray array];
    for (uint32_t index = 0; index < count && !reader.failed; index++) {
        PLSHeld *document = [PLSHeld new];
        document.path = ReadString(&reader);
        document.flags = ReadByte(&reader);
        if (document.flags & 0x01) {
            if (ReadVarint(&reader) != 1 || ![ReadString(&reader) isEqualToString:@"n"] || ReadByte(&reader) != 3)
                return nil;
            uint64_t n = ReadInt(&reader);
            n |= (uint64_t)ReadInt(&reader) << 32;
            document.n = (long long)n;
        }
        [documents addObject:document];
    }
    return reader.failed || reader.position != reader.length ? nil : documents;
}

// A change as "A->0" (added at 0), "M1>2" (modified, taken from 1 and put at 2) or "R2>-" (removed from 2). The letter
// is the type the frame gives, or the one a stand-in change's indexes mean.
static NSString *DescribedChange(uint8_t type, NSUInteger oldIndex, NSUInteger newIndex) {
    NSString *letter = type == 0 ? @"A" : type == 1 ? @"M" : type == 2 ? @"R" : @"?";
    NSString *from = oldIndex == NSNotFound ? @"-" : [NSString stringWithFormat:@"%lu", (unsigned long)oldIndex];
    NSString *to = newIndex == NSNotFound ? @"-" : [NSString stringWithFormat:@"%lu", (unsigned long)newIndex];
    return [NSString stringWithFormat:@"%@%@>%@", letter, from, to];
}

// A full query frame put together from the writer's building blocks, which the golden fixtures pin, so that what the
// listener makes of a whole snapshot is compared with something other than itself: the header, the snapshot's
// metadata, every document in order with its own flags and, in changes mode (`sequence` not negative), the sequence.
static NSData *FullFrame(PeerlessFakeQuerySnapshot *snapshot, long long sequence) {
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    if (sequence < 0)
        [writer writeHeader:AdamEPeerlessFrameKindQuery];
    else
        [writer writeHeader:AdamEPeerlessFrameKindQuery minor:AdamEPeerlessMinorChanges];
    [writer writeMetadataSectionFromCache:snapshot.metadata.isFromCache hasPendingWrites:snapshot.metadata.hasPendingWrites];
    [writer beginSection:AdamEPeerlessSectionDocuments];
    [writer writeVarint:(uint32_t)snapshot.held.count];
    for (PeerlessFakeDocument *document in snapshot.held)
        [writer writeDocumentPath:document.reference.path exists:document.exists fromCache:document.metadata.isFromCache
                 hasPendingWrites:document.metadata.hasPendingWrites data:document.data];
    [writer endSection];
    if (sequence >= 0)
        [writer writeSequenceSection:(uint32_t)sequence];
    return Content(writer);
}

static NSString *StateText(AdamEPeerlessTestingState state) {
    return [NSString stringWithFormat:@"base valid %d, of %u documents, pending %d; sent %u; back-off %d/%d",
                                      state.baseValid, state.baseCount, state.basePending, state.sent, state.quiet,
                                      state.backoff];
}

// One query listener in the shim: a stand-in query and this file's view on one side, and on the other the frames the
// shim delivered and the result a decoder that applied every one of them would hold. Whatever a frame gets wrong is
// added to the test's `wrong`.
@interface PLSTestListener : NSObject
@property(nonatomic, readonly) PeerlessFakeQuery *query;
@property(nonatomic, readonly) PLSFakeView *view;
/// What the listen function returned, until -remove.
@property(nonatomic, readonly, nullable) void *handle;
@property(nonatomic, readonly) NSMutableArray<NSData *> *frames;
/// One letter for each frame delivered: F a full frame, C a changes-only frame.
@property(nonatomic, readonly) NSMutableString *kinds;
/// One digit for each callback: 1 if the shim asked the snapshot for its change list, 0 if not.
@property(nonatomic, readonly) NSMutableString *asked;
/// The codes of the errors reported, which a test has to say it expects.
@property(nonatomic, readonly) NSMutableArray<NSNumber *> *errors;
@property(nonatomic) BOOL expectErrors;
/// Run once inside the next frame's on_frame, where .NET's callback for it would run.
@property(nonatomic, copy, nullable) void (^duringNextFrame)(void);
/// The last frame's changes, as "R1>- A->0 M2>2", and the paths of the documents it carried; both empty after a full
/// frame.
@property(nonatomic, readonly, copy) NSString *lastChanges;
@property(nonatomic, readonly, copy) NSString *lastCarried;
@property(nonatomic, readonly) NSUInteger lastChangeCount;
@property(nonatomic, readonly) NSUInteger lastCarriedCount;
/// The paths of the result as a decoder holds it now.
@property(nonatomic, readonly) NSString *paths;
/// The snapshot of the last callback. A test that checks what is released sets it to nil.
@property(nonatomic, nullable) PeerlessFakeQuerySnapshot *lastSnapshot;
/// Whether the last frame arrived on the main thread.
@property(nonatomic, readonly) BOOL lastFrameOnMain;
/// Call the listener from a thread that is not the main one, as Firestore does when the app gave it another queue.
@property(nonatomic) BOOL offMain;

- (void)server:(NSArray<PLSDoc *> *)documents;
- (void)cache:(NSArray<PLSDoc *> *)documents;
- (void)local:(NSArray<PLSDoc *> *)documents;
/// As -server:, with the test changing the snapshot before the listener is called with it.
- (void)server:(NSArray<PLSDoc *> *)documents editing:(void (^)(PeerlessFakeQuerySnapshot *snapshot))edit;
/// Calls the listener with a snapshot and checks the frame it sends.
- (void)send:(PeerlessFakeQuerySnapshot *)snapshot;
/// Calls the listener with a snapshot whose frame this file's reader can't check; only its kind is noted.
- (void)sendUnchecked:(PeerlessFakeQuerySnapshot *)snapshot;
/// Calls the listener with an error in place of a snapshot.
- (void)sendError:(NSError *)error;
- (AdamEPeerlessTestingState)state;
/// The listener's quiet snapshots still to come and how many the last large list asked for, as "1/2".
- (NSString *)backOff;
- (void)remove;
@end

static void TestListenerFrame(void *context, const uint8_t *data, size_t length,
                              const adame_peerless_frame_timing *timing);
static void TestListenerError(void *context, int32_t code, const char *message, void *native);

@implementation PLSTestListener {
    NSMutableArray<NSString *> *_wrong;
    int _mode;
    BOOL _timed;
    BOOL _ended; // the listener reported an error or was removed: it sends nothing more
    NSMutableArray<PLSHeld *> *_held;
}

// `entry` 0 listens through adame_peerless_listen_query_frames, and 1 through adame_peerless_listen_query, which has
// no `frames` and always sends full frames.
- (instancetype)initWithFrames:(int)frames limit:(NSUInteger)limit timed:(BOOL)timed entry:(int)entry
                         wrong:(NSMutableArray<NSString *> *)wrong {
    if ((self = [super init])) {
        _wrong = wrong;
        _mode = frames;
        _timed = timed;
        _query = [PeerlessFakeQuery new];
        _view = [PLSFakeView new];
        _view.limit = limit;
        _frames = [NSMutableArray array];
        _kinds = [NSMutableString string];
        _asked = [NSMutableString string];
        _errors = [NSMutableArray array];
        _held = [NSMutableArray array];
        _lastChanges = @"";
        _lastCarried = @"";
        char error[256] = "";
        void *exception = NULL;
        // The context is not retained: -dealloc removes the listener, after which the shim never uses it again.
        _handle = entry == 1
            ? adame_peerless_listen_query((__bridge void *)_query, (__bridge void *)self, TestListenerFrame,
                                          TestListenerError, timed, 0, error, sizeof error, &exception)
            : adame_peerless_listen_query_frames((__bridge void *)_query, (__bridge void *)self, TestListenerFrame,
                                                 TestListenerError, timed, 0, frames, error, sizeof error, &exception);
        if (_handle == NULL || exception != NULL || _query.listens != 1 || _query.listener == nil)
            [wrong addObject:[NSString stringWithFormat:@"listening failed: %s", error]];
    }
    return self;
}

- (void)dealloc {
    [self remove];
}

- (void)remove {
    if (_handle != NULL)
        adame_peerless_listener_remove(_handle, NULL);
    _handle = NULL;
    _ended = YES;
}

- (void)received:(NSData *)frame timed:(BOOL)timed {
    [_frames addObject:frame];
    _lastFrameOnMain = pthread_main_np() != 0;
    if (timed != _timed)
        [_wrong addObject:[NSString stringWithFormat:@"frame %lu came %@ its timing",
                                                     (unsigned long)_frames.count - 1, timed ? @"with" : @"without"]];
    void (^during)(void) = self.duringNextFrame;
    self.duringNextFrame = nil;
    if (during != nil)
        during();
}

- (void)failed:(int32_t)code message:(NSString *)message {
    [_errors addObject:@(code)];
    if (!self.expectErrors)
        [_wrong addObject:[NSString stringWithFormat:@"unexpected error %d: %@", code, message]];
}

- (AdamEPeerlessTestingState)state {
    return adame_peerless_testing_state(_handle);
}

- (NSString *)backOff {
    AdamEPeerlessTestingState state = self.state;
    return [NSString stringWithFormat:@"%d/%d", state.quiet, state.backoff];
}

- (NSString *)paths {
    return Paths(_held);
}

- (void)server:(NSArray<PLSDoc *> *)documents {
    [self send:[_view apply:documents from:PLSSourceServer]];
}

- (void)cache:(NSArray<PLSDoc *> *)documents {
    [self send:[_view apply:documents from:PLSSourceCache]];
}

- (void)local:(NSArray<PLSDoc *> *)documents {
    [self send:[_view apply:documents from:PLSSourceLocal]];
}

- (void)server:(NSArray<PLSDoc *> *)documents editing:(void (^)(PeerlessFakeQuerySnapshot *snapshot))edit {
    PeerlessFakeQuerySnapshot *snapshot = [_view apply:documents from:PLSSourceServer];
    edit(snapshot);
    [self send:snapshot];
}

// What Firestore does: the listener's block, with a snapshot or an error, on the main thread or off it. Off it the
// block is queued, as Firestore queues it, and waited for; dispatch_sync would run it on this thread.
- (void)call:(nullable PeerlessFakeQuerySnapshot *)snapshot error:(nullable NSError *)error {
    void (^listener)(id, NSError *) = _query.listener;
    if (listener == nil)
        return;
    if (!self.offMain) {
        listener(snapshot, error);
        return;
    }
    dispatch_semaphore_t done = dispatch_semaphore_create(0);
    dispatch_async(dispatch_get_global_queue(QOS_CLASS_DEFAULT, 0), ^{
        listener(snapshot, error);
        dispatch_semaphore_signal(done);
    });
    dispatch_semaphore_wait(done, DISPATCH_TIME_FOREVER);
}

- (void)sendError:(NSError *)error {
    NSUInteger framesBefore = _frames.count, errorsBefore = _errors.count;
    [self call:nil error:error];
    if (_frames.count != framesBefore || _errors.count != errorsBefore + (_ended ? 0 : 1))
        [_wrong addObject:@"an error in place of a snapshot is reported once, by a listener that is still live"];
    _ended = YES;
}

// Whether the callback sent a frame. One that didn't must have reported one error, unless the listener had ended.
- (BOOL)deliver:(PeerlessFakeQuerySnapshot *)snapshot {
    NSUInteger framesBefore = _frames.count, errorsBefore = _errors.count;
    [self call:snapshot error:nil];
    [_asked appendString:snapshot.documentChangesReads > 0 ? @"1" : @"0"];
    if (snapshot.documentChangesReads > 1)
        [_wrong addObject:[NSString stringWithFormat:@"callback %lu asked for its change list %lu times",
                           (unsigned long)_asked.length - 1, (unsigned long)snapshot.documentChangesReads]];
    self.lastSnapshot = snapshot;
    if (_frames.count == framesBefore) {
        if (_errors.count == errorsBefore + 1 && !_ended)
            _ended = YES;
        else if (!_ended || _errors.count != errorsBefore)
            [_wrong addObject:[NSString stringWithFormat:@"callback %lu sent no frame and reported %lu errors",
                               (unsigned long)_asked.length - 1, (unsigned long)(_errors.count - errorsBefore)]];
        return NO;
    }
    if (_frames.count != framesBefore + 1 || _errors.count != errorsBefore || _ended)
        [_wrong addObject:[NSString stringWithFormat:@"callback %lu sent %lu frames and reported %lu errors%@",
                           (unsigned long)_asked.length - 1, (unsigned long)(_frames.count - framesBefore),
                           (unsigned long)(_errors.count - errorsBefore), _ended ? @", after the listener ended" : @""]];
    return YES;
}

- (void)sendUnchecked:(PeerlessFakeQuerySnapshot *)snapshot {
    if (![self deliver:snapshot])
        return;
    PLSTestFrame *frame = [PLSTestFrame frameWithBytes:_frames.lastObject];
    [_kinds appendString:frame.kind == AdamEPeerlessFrameKindQuery ? @"F"
                       : frame.kind == AdamEPeerlessFrameKindQueryChanges ? @"C" : @"?"];
}

- (void)send:(PeerlessFakeQuerySnapshot *)snapshot {
    if ([self deliver:snapshot])
        [self check:_frames.lastObject of:snapshot];
}

// The frame a callback sent, against its snapshot and the result the frames before it left.
- (void)check:(NSData *)bytes of:(PeerlessFakeQuerySnapshot *)snapshot {
    NSUInteger sequence = _frames.count - 1; // a frame's sequence is the number of frames before it
    NSString *where = [NSString stringWithFormat:@"frame %lu", (unsigned long)sequence];
    NSString *(^row)(NSString *) = ^(NSString *what) {
        return [NSString stringWithFormat:@"%@, %@", where, what];
    };
    BOOL fromCache = snapshot.metadata.isFromCache;
    NSString *result = DescribedDocuments(snapshot.held);
    _lastChanges = @"";
    _lastCarried = @"";
    _lastChangeCount = 0;
    _lastCarriedCount = 0;
    PLSTestFrame *frame = [PLSTestFrame frameWithBytes:bytes];
    if (frame == nil) {
        [_kinds appendString:@"?"];
        [_wrong addObject:row([@"not a frame: " stringByAppendingString:Brief(SpacedHex(bytes))])];
        return;
    }

    if (frame.kind == AdamEPeerlessFrameKindQuery) {
        [_kinds appendString:@"F"];
        // Outside changes mode it is today's frame; in it, today's frame but for the minor version, then the sequence.
        BOOL plain = _mode == ADAME_PEERLESS_FRAMES_FULL;
        CheckBytes(_wrong, row(@"a full frame"), FullFrame(snapshot, plain ? -1 : (long long)sequence), bytes);
        NSMutableArray<PLSHeld *> *documents = ReadDocuments(frame.sections[@2]);
        if (documents == nil) {
            [_wrong addObject:row(@"documents this file's reader can't read")];
            return;
        }
        _held = documents;
        CheckBrief(_wrong, row(@"the result a decoder holds"), result, Described(_held));
        return;
    }

    [_kinds appendString:frame.kind == AdamEPeerlessFrameKindQueryChanges ? @"C" : @"?"];
    if (frame.kind != AdamEPeerlessFrameKindQueryChanges || _mode == ADAME_PEERLESS_FRAMES_FULL) {
        [_wrong addObject:row([NSString stringWithFormat:@"kind %d", frame.kind])];
        return;
    }
    CheckInt(_wrong, row(@"minor version"), AdamEPeerlessMinorChanges, frame.minor);
    Check(_wrong, row(@"sections"), @"1 2 3", frame.sectionIds);
    CheckTrue(_wrong, row(@"a changes-only frame over pending writes"), !snapshot.metadata.hasPendingWrites);
    const uint8_t metadata = fromCache ? 0x01 : 0x00;
    CheckBytes(_wrong, row(@"metadata"), [NSData dataWithBytes:&metadata length:1], frame.sections[@1] ?: [NSData data]);

    // Section 3: where the frame stands, and the changes.
    PLSReader reader = ReaderOf(frame.sections[@3] ?: [NSData data]);
    CheckInt(_wrong, row(@"sequence"), (long long)sequence, ReadInt(&reader));
    NSUInteger baseCount = ReadVarint(&reader), newCount = ReadVarint(&reader), changeCount = ReadVarint(&reader);
    CheckInt(_wrong, row(@"base count"), (long long)_held.count, (long long)baseCount);
    CheckInt(_wrong, row(@"new count"), (long long)snapshot.held.count, (long long)newCount);
    CheckTrue(_wrong, row(@"more changes than a decoder accepts"), changeCount <= AdamEPeerlessMaxChanges);
    NSMutableArray<NSString *> *listed = [NSMutableArray array];
    NSMutableArray<NSArray<NSNumber *> *> *changes = [NSMutableArray array];
    for (NSUInteger index = 0; index < changeCount && !reader.failed; index++) {
        uint8_t type = ReadByte(&reader);
        uint32_t from = ReadVarint(&reader), to = ReadVarint(&reader);
        NSUInteger oldIndex = from == 0 ? NSNotFound : from - 1, newIndex = to == 0 ? NSNotFound : to - 1;
        [listed addObject:DescribedChange(type, oldIndex, newIndex)];
        [changes addObject:@[@(type), @(oldIndex), @(newIndex)]];
    }
    if (reader.failed || reader.position != reader.length) {
        [_wrong addObject:row(@"a changes section that isn't exactly its changes")];
        return;
    }

    // The frame's changes are the snapshot's, and the documents it carries are those changes' documents, in order,
    // each with the frame's own metadata and nothing pending.
    NSMutableArray<NSString *> *expectedList = [NSMutableArray array];
    NSMutableArray<PeerlessFakeDocument *> *expectedCarried = [NSMutableArray array];
    for (PeerlessFakeChange *change in snapshot.changes) {
        uint8_t type = change.oldIndex == NSNotFound ? 0 : change.newIndex == NSNotFound ? 2 : 1;
        [expectedList addObject:DescribedChange(type, change.oldIndex, change.newIndex)];
        if (change.newIndex != NSNotFound && change.held != nil)
            [expectedCarried addObject:(PeerlessFakeDocument *)change.held];
    }
    _lastChanges = [listed componentsJoinedByString:@" "];
    _lastChangeCount = listed.count;
    CheckBrief(_wrong, row(@"changes"), [expectedList componentsJoinedByString:@" "], _lastChanges);
    NSMutableArray<PLSHeld *> *carried = ReadDocuments(frame.sections[@2]);
    if (carried == nil) {
        [_wrong addObject:row(@"documents this file's reader can't read")];
        return;
    }
    _lastCarried = Paths(carried);
    _lastCarriedCount = carried.count;
    CheckBrief(_wrong, row(@"carried documents"), DescribedDocuments(expectedCarried), Described(carried));
    const uint8_t carriedFlags = 0x01 | (fromCache ? 0x02 : 0);
    for (PLSHeld *document in carried)
        CheckTrue(_wrong, row([NSString stringWithFormat:@"%@ carried with flags %d", document.path, document.flags]),
                  document.flags == carriedFlags);

    // Applied as a decoder applies it: for each change, take the document out at its old index, then put the next
    // carried document in at its new index.
    NSMutableArray<PLSHeld *> *work = [_held mutableCopy];
    NSUInteger capacity = MAX(baseCount, newCount), next = 0;
    for (NSArray<NSNumber *> *change in changes) {
        uint8_t type = change[0].unsignedCharValue;
        NSUInteger oldIndex = change[1].unsignedIntegerValue, newIndex = change[2].unsignedIntegerValue;
        if ((type == 0) != (oldIndex == NSNotFound) || (type == 2) != (newIndex == NSNotFound) || type > 2) {
            [_wrong addObject:row(@"a change whose type isn't the one its indexes mean")];
            return;
        }
        PLSHeld *taken = nil;
        if (oldIndex != NSNotFound) {
            if (oldIndex >= work.count) {
                [_wrong addObject:row(@"an old index past the end of the list")];
                return;
            }
            taken = work[oldIndex];
            [work removeObjectAtIndex:oldIndex];
        }
        if (newIndex != NSNotFound) {
            if (newIndex > work.count || work.count >= capacity || next >= carried.count) {
                [_wrong addObject:row(@"a new index past the end of the list, a list that outgrew both results, or a "
                                      @"change without its document")];
                return;
            }
            PLSHeld *document = carried[next++];
            if (taken != nil && ![taken.path isEqualToString:document.path])
                [_wrong addObject:row([NSString stringWithFormat:@"a modified document whose path changed from %@ to %@",
                                                                 taken.path, document.path])];
            [work insertObject:document atIndex:newIndex];
        }
    }
    CheckInt(_wrong, row(@"carried documents the changes used"), (long long)carried.count, (long long)next);
    // The frame's one metadata stands for every document of the result, the ones it didn't carry included.
    for (PLSHeld *document in work)
        document.flags = carriedFlags;
    _held = work;
    CheckBrief(_wrong, row(@"the result a decoder holds"), result, Described(_held));
}

@end

static void TestListenerFrame(void *context, const uint8_t *data, size_t length,
                              const adame_peerless_frame_timing *timing) {
    [(__bridge PLSTestListener *)context received:[NSData dataWithBytes:data length:length] timed:timing != NULL];
}

static void TestListenerError(void *context, int32_t code, const char *message, void *native) {
    [(__bridge PLSTestListener *)context failed:code message:@(message)];
}

static PLSTestListener *ListenWith(int frames, NSUInteger limit, BOOL timed, NSMutableArray<NSString *> *wrong) {
    return [[PLSTestListener alloc] initWithFrames:frames limit:limit timed:timed entry:0 wrong:wrong];
}

static PLSTestListener *Listen(int frames, NSMutableArray<NSString *> *wrong) {
    return ListenWith(frames, 0, NO, wrong);
}

// Through adame_peerless_listen_query, the entry point every released binding calls.
static PLSTestListener *ListenThroughTheOldEntryPoint(NSMutableArray<NSString *> *wrong) {
    return [[PLSTestListener alloc] initWithFrames:ADAME_PEERLESS_FRAMES_FULL limit:0 timed:NO entry:1 wrong:wrong];
}

static NSArray<PLSDoc *> *ABC(void) {
    return @[Doc(@"a", 1), Doc(@"b", 2), Doc(@"c", 3)];
}

static NSArray<PLSDoc *> *ABCD(void) {
    return @[Doc(@"a", 1), Doc(@"b", 2), Doc(@"c", 3), Doc(@"d", 4)];
}

// ---- EncodeQueryTest.kt, test for test. ----

static void TheFirstSnapshotIsSentInFullWithSequenceZero(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    Check(wrong, @"kinds", @"F", listener.kinds);
    Check(wrong, @"paths", @"items/a items/b items/c", listener.paths);
    NSData *frame = listener.frames.firstObject;
    if (frame.length >= 17) {
        Check(wrong, @"header", @"50 4C 53 46 01 01 01 00", SpacedHex([frame subdataWithRange:NSMakeRange(0, 8)]));
        Check(wrong, @"the sequence section", @"03 04 00 00 00 00 00 00 00",
              SpacedHex([frame subdataWithRange:NSMakeRange(frame.length - 9, 9)]));
    }
    Record(@"the first snapshot is sent in full with sequence zero", wrong);
}

static void ADocumentChangedInPlaceIsSentAlone(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    [listener server:@[DocN(@"b", 2, 1)]];
    Check(wrong, @"kinds", @"FC", listener.kinds);
    Check(wrong, @"changes", @"M1>1", listener.lastChanges);
    Check(wrong, @"carried", @"items/b", listener.lastCarried);
    Record(@"a document changed in place is sent alone", wrong);
}

static void ADocumentThatMovesIsTakenOutAndPutBack(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    [listener server:@[Doc(@"a", 9)]];
    Check(wrong, @"kinds", @"FC", listener.kinds);
    Check(wrong, @"changes", @"M0>2", listener.lastChanges);
    Check(wrong, @"paths", @"items/b items/c items/a", listener.paths);
    Record(@"a document that moves is taken out and put back", wrong);
}

static void RemovalsAdditionsAndModificationsInOneSnapshot(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABCD()];
    [listener server:@[Gone(@"b"), Gone(@"d"), Doc(@"e", 0), Doc(@"f", 10), DocN(@"c", 3, 1), Doc(@"a", 5)]];
    Check(wrong, @"kinds", @"FC", listener.kinds);
    Check(wrong, @"paths", @"items/e items/c items/a items/f", listener.paths);
    // Removals, then additions, then modifications, which is what keeps the decoder's working list within the larger
    // of the two results.
    Check(wrong, @"changes", @"R1>- R2>- A->0 A->3 M2>2 M1>2", listener.lastChanges);
    CheckInt(wrong, @"carried", 4, (long long)listener.lastCarriedCount);
    Record(@"removals, additions and modifications in one snapshot", wrong);
}

static void AFullLimitQueryTradesItsLastDocumentForANewOne(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = ListenWith(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, 3, NO, wrong);
    [listener server:ABC()];
    [listener server:@[Doc(@"z", 0)]];
    Check(wrong, @"kinds", @"FC", listener.kinds);
    Check(wrong, @"changes", @"R2>- A->0", listener.lastChanges);
    Check(wrong, @"paths", @"items/z items/a items/b", listener.paths);
    Record(@"a full limit query trades its last document for a new one", wrong);
}

// The SDK orders removals by the documents they carry, and a document that a change of its own pushed out of a limit
// is carried as changed. So a list's removals need not be in the old result's order: here `a`, first in the old
// result, is removed after `c`, because its new rank sorts after c's. The list is sent as it is given.
static void ADocumentChangedOutOfALimitIsRemovedWhereItsNewVersionSorts(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = ListenWith(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, 3, NO, wrong);
    [listener server:@[Doc(@"a", 10), Doc(@"b", 20), Doc(@"c", 30)]];
    [listener server:@[DocN(@"a", 100, 7), Doc(@"d", 5), Doc(@"e", 6)]];
    Check(wrong, @"kinds", @"FC", listener.kinds);
    Check(wrong, @"changes", @"R2>- R0>- A->0 A->1", listener.lastChanges);
    Check(wrong, @"carried", @"items/d items/e", listener.lastCarried);
    Check(wrong, @"paths", @"items/d items/e items/b", listener.paths);
    // The removal of `a` carries the changed document, as the SDK's does. (The encoder never reads it.)
    NSArray<PeerlessFakeChange *> *changes = listener.lastSnapshot.changes;
    id carried = changes.count == 4 ? changes[1].held.data[@"n"] : nil;
    Check(wrong, @"the n of the document the removal of a carries", @"7", [carried description] ?: @"none");
    Record(@"a document changed out of a limit is removed where its new version sorts", wrong);
}

static void AResultEmptiedByRemovalsIsAChangesFrameAndWhatFollowsItIsFull(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:@[Doc(@"a", 1), Doc(@"b", 2)]];
    [listener server:@[Gone(@"a"), Gone(@"b")]];
    Check(wrong, @"kinds", @"FC", listener.kinds);
    Check(wrong, @"changes", @"R0>- R0>-", listener.lastChanges);
    Check(wrong, @"carried", @"", listener.lastCarried);
    Check(wrong, @"paths", @"", listener.paths);
    // Against an empty base the SDK lists every document as added; that is sent as the full frame it amounts to, in
    // every mode, and without asking for the list.
    [listener server:@[Doc(@"c", 3)]];
    Check(wrong, @"kinds after the empty result", @"FCF", listener.kinds);
    Check(wrong, @"asked", @"010", listener.asked);
    Record(@"a result emptied by removals is a changes-only frame, and what follows it is full", wrong);
}

// A local write makes two full frames: its own snapshot, and the next one, whose base had pending writes.
static void PendingWritesOnEitherSideAreSentInFull(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    [listener server:@[DocN(@"a", 1, 1)]];
    [listener local:@[Pending(@"c", 3, 7)]];
    CheckTrue(wrong, @"the local write's snapshot has pending writes", listener.lastSnapshot.metadata.hasPendingWrites);
    Check(wrong, @"kinds after the local write", @"FCF", listener.kinds);
    // The server's echo of the write changes only that document's pending state, which the SDK's change list leaves
    // out: sent as changes it would be an empty list over a base that says the document is pending.
    [listener server:@[DocN(@"c", 3, 7)]];
    CheckTrue(wrong, @"the echo has no pending writes", !listener.lastSnapshot.metadata.hasPendingWrites);
    Check(wrong, @"kinds after the echo", @"FCFF", listener.kinds);
    [listener server:@[DocN(@"b", 2, 1)]];
    Check(wrong, @"kinds", @"FCFFC", listener.kinds);
    Check(wrong, @"asked", @"01001", listener.asked);
    Record(@"pending writes on either side are sent in full", wrong);
}

// The snapshot has pending writes, yet the SDK's change list is empty: it leaves out a document whose data is the same
// and only its pending state changed. Sent as changes, the frame would say nothing is pending. Here the view plays
// the SDK; what the SDK really raises is a device case.
static void ALocalWriteThatChangesNoDataIsStillSentInFull(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    [listener local:@[Pending(@"c", 3, 0)]];
    CheckTrue(wrong, @"the local write's snapshot has pending writes", listener.lastSnapshot.metadata.hasPendingWrites);
    CheckInt(wrong, @"the local write's change list", 0, (long long)listener.lastSnapshot.changes.count);
    Check(wrong, @"kinds after the local write", @"FF", listener.kinds);
    // And its echo: nothing pending on this side, but the base said that document was.
    [listener server:@[Doc(@"c", 3)]];
    CheckTrue(wrong, @"the echo has no pending writes", !listener.lastSnapshot.metadata.hasPendingWrites);
    CheckInt(wrong, @"the echo's change list", 0, (long long)listener.lastSnapshot.changes.count);
    Check(wrong, @"kinds after the echo", @"FFF", listener.kinds);
    [listener server:@[DocN(@"a", 1, 1)]];
    Check(wrong, @"kinds", @"FFFC", listener.kinds);
    Record(@"a local write that changes no data is still sent in full", wrong);
}

// The result moves from cache to server without any document changing: no changes, no documents, and the decoder
// gives every document the frame's metadata.
static void ASyncStateChangeAloneIsAnEmptyChangesFrame(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener cache:@[Doc(@"a", 1), Doc(@"b", 2)]];
    CheckTrue(wrong, @"the first snapshot is from cache", listener.lastSnapshot.metadata.isFromCache);
    [listener server:@[]];
    CheckTrue(wrong, @"the second is not", !listener.lastSnapshot.metadata.isFromCache);
    Check(wrong, @"kinds", @"FC", listener.kinds);
    Check(wrong, @"changes", @"", listener.lastChanges);
    Check(wrong, @"carried", @"", listener.lastCarried);
    Record(@"a sync state change alone is an empty changes-only frame", wrong);
}

// Once the SDK has built the list, nothing is gained by sending a full frame in place of the changes made from it,
// however much of the result they carry: 750 of 1,000 and 1,000 of 1,000 are changes-only frames. What a large list
// changes is what happens to the snapshots after it.
static void ALargeListIsStillSentAsChanges(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:Docs(1000, 0)];
    [listener server:Docs(750, 1)];
    Check(wrong, @"kinds", @"FC", listener.kinds);
    CheckInt(wrong, @"changes", 750, (long long)listener.lastChangeCount);
    CheckInt(wrong, @"carried", 750, (long long)listener.lastCarriedCount);
    Check(wrong, @"back-off after 750 of 1,000", @"1/1", listener.backOff);

    [listener server:@[DocN(@"d0", 0, 2)]];
    Check(wrong, @"kinds after the quiet snapshot", @"FCF", listener.kinds);
    Check(wrong, @"back-off after the quiet snapshot", @"0/1", listener.backOff);

    [listener server:Docs(1000, 3)];
    Check(wrong, @"kinds after all 1,000", @"FCFC", listener.kinds);
    CheckInt(wrong, @"changes of all 1,000", 1000, (long long)listener.lastChangeCount);
    CheckInt(wrong, @"carried of all 1,000", 1000, (long long)listener.lastCarriedCount);
    Check(wrong, @"back-off after all 1,000", @"2/2", listener.backOff);
    Check(wrong, @"asked", @"0101", listener.asked);
    Record(@"a large list is still sent as changes", wrong);
}

// What a listener whose result keeps changing wholesale sends: the list is asked for, then not for 1 snapshot, asked
// for, then not for 2, and so on through 16, where it stays. Every snapshot here could have been a changes-only frame,
// and the ones whose list was asked for are.
static void AStreamOfLargeSnapshotsAsksForTheListLessAndLess(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    NSMutableString *expected = [NSMutableString stringWithString:@"0"]; // the first has no base: nothing to ask about
    NSMutableArray<NSString *> *states = [NSMutableArray arrayWithObject:@"0/0"];
    const int quiets[] = {1, 2, 4, 8, 16, 16, 16};
    for (size_t step = 0; step < sizeof quiets / sizeof quiets[0]; step++) {
        int quiet = quiets[step];
        [expected appendString:@"1"];
        [states addObject:[NSString stringWithFormat:@"%d/%d", quiet, quiet]];
        for (int left = quiet - 1; left >= 0; left--) {
            [expected appendString:@"0"];
            [states addObject:[NSString stringWithFormat:@"%d/%d", left, quiet]];
        }
    }
    CheckInt(wrong, @"snapshots", 1 + 7 + 63, (long long)expected.length);
    for (NSUInteger index = 1; index < expected.length; index++) {
        [listener server:All((long long)index)];
        Check(wrong, [NSString stringWithFormat:@"quiet and backoff after snapshot %lu", (unsigned long)index],
              states[index], listener.backOff);
    }
    Check(wrong, @"asked", expected, listener.asked);
    Check(wrong, @"kinds",
          [[expected stringByReplacingOccurrencesOfString:@"1" withString:@"C"] stringByReplacingOccurrencesOfString:@"0"
                                                                                                         withString:@"F"],
          listener.kinds);
    CheckInt(wrong, @"frames", (long long)expected.length, (long long)listener.frames.count);
    Record(@"a stream of large snapshots asks for the list less and less", wrong);
}

static NSException *Unreadable(void) {
    return [NSException exceptionWithName:NSInternalInconsistencyException
                                   reason:@"FIRESTORE INTERNAL ASSERTION FAILED: the view's changes can't be read"
                                 userInfo:nil];
}

// A quiet snapshot whose change list can't be built is sent like any other, and its changes are never asked for. Once
// the quiet snapshots are used up, the list is asked for again.
static void AQuietSnapshotIsSentWithoutItsChangeListBeingRead(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    [listener server:@[DocN(@"a", 1, 1), DocN(@"b", 2, 1), DocN(@"c", 3, 1)]];
    Check(wrong, @"back-off after three of four", @"1/1", listener.backOff);

    [listener server:@[DocN(@"a", 1, 2)] editing:^(PeerlessFakeQuerySnapshot *snapshot) {
        snapshot.changesFailure = Unreadable();
    }];
    CheckInt(wrong, @"reads of a quiet snapshot's changes", 0, (long long)listener.lastSnapshot.documentChangesReads);
    Check(wrong, @"kinds after the quiet snapshot", @"FCF", listener.kinds);
    Check(wrong, @"paths", @"items/a items/b items/c items/d", listener.paths);
    Check(wrong, @"back-off after the quiet snapshot", @"0/1", listener.backOff);

    [listener server:@[DocN(@"a", 1, 3)] editing:^(PeerlessFakeQuerySnapshot *snapshot) {
        snapshot.changesFailure = Unreadable();
    }];
    CheckInt(wrong, @"reads of the next snapshot's changes", 1, (long long)listener.lastSnapshot.documentChangesReads);
    Check(wrong, @"kinds", @"FCFF", listener.kinds);
    Record(@"a quiet snapshot is sent without its change list being read", wrong);
}

static void ASmallListEndsTheBackOff(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    [listener server:All(1)]; // asked
    [listener server:All(2)];
    [listener server:All(3)]; // asked
    [listener server:All(4)];
    [listener server:All(5)];
    [listener server:All(6)]; // asked
    Check(wrong, @"back-off after three large lists", @"4/4", listener.backOff);
    // A quiet snapshot isn't looked at, so one that changed little is sent in full all the same and ends nothing.
    for (int quiet = 0; quiet < 4; quiet++)
        [listener server:@[DocN(@"a", 1, 10 + quiet)]];
    Check(wrong, @"back-off after its four quiet snapshots", @"0/4", listener.backOff);
    Check(wrong, @"asked", @"01010010000", listener.asked);

    // Exactly half of the result changed in place: not large.
    [listener server:@[DocN(@"a", 1, 20), DocN(@"b", 2, 20)]];
    Check(wrong, @"back-off after half of the result", @"0/0", listener.backOff);
    Check(wrong, @"the frame of half of the result", @"C", Last(listener.kinds, 1));
    [listener server:@[DocN(@"c", 3, 20)]];
    Check(wrong, @"the frame after it", @"C", Last(listener.kinds, 1));
    Check(wrong, @"back-off after it", @"0/0", listener.backOff);

    // The next large list starts again from one, not from eight.
    [listener server:All(7)];
    Check(wrong, @"back-off after the next large list", @"1/1", listener.backOff);
    Check(wrong, @"its frame", @"C", Last(listener.kinds, 1));
    [listener server:All(8)];
    Check(wrong, @"the frame after it", @"F", Last(listener.kinds, 1));
    [listener server:All(9)];
    Check(wrong, @"back-off after one more large list", @"2/2", listener.backOff);
    Check(wrong, @"the last five asked", @"11101", Last(listener.asked, 5));
    Record(@"a small list ends the back-off", wrong);
}

// A list with nothing in it is a list that isn't large. The result moving from cache to server without a document
// changing ends the back-off like any small change the listener asks about.
static void AnEmptyChangeListEndsTheBackOff(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener cache:ABCD()];
    [listener cache:All(1)]; // asked
    [listener cache:All(2)];
    [listener cache:All(3)]; // asked
    [listener cache:All(4)];
    [listener cache:All(5)];
    Check(wrong, @"back-off after two large lists and their quiet snapshots", @"0/2", listener.backOff);
    CheckTrue(wrong, @"still from cache", listener.lastSnapshot.metadata.isFromCache);

    [listener server:@[]];
    CheckTrue(wrong, @"now from the server", !listener.lastSnapshot.metadata.isFromCache);
    Check(wrong, @"asked about the sync state change", @"1", Last(listener.asked, 1));
    Check(wrong, @"its frame", @"C", Last(listener.kinds, 1));
    Check(wrong, @"its changes", @"", listener.lastChanges);
    Check(wrong, @"back-off after it", @"0/0", listener.backOff);

    // The next large list starts again from one, not from four.
    [listener server:@[DocN(@"a", 1, 6), DocN(@"b", 2, 6), DocN(@"c", 3, 6)]];
    Check(wrong, @"the next large list's frame", @"C", Last(listener.kinds, 1));
    Check(wrong, @"back-off after it", @"1/1", listener.backOff);
    Record(@"an empty change list ends the back-off", wrong);
}

// A timed listener, which is what the benchmark registers, gets its timing with every frame. The back-off is the same
// there: started, used up, doubled and ended.
static void ATimedListenerBacksOffTheSame(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = ListenWith(ADAME_PEERLESS_FRAMES_CHANGES, 0, YES, wrong);
    [listener server:ABCD()];
    NSMutableArray<NSString *> *states = [NSMutableArray arrayWithObject:listener.backOff];
    for (int round = 1; round <= 6; round++) {
        [listener server:All(round)];
        [states addObject:listener.backOff];
    }
    [listener server:@[DocN(@"a", 1, 10)]]; // the last of the four quiet snapshots is still to come
    [states addObject:listener.backOff];
    Check(wrong, @"back-off after each snapshot", @"0/0 1/1 0/1 2/2 1/2 0/2 4/4 3/4", [states componentsJoinedByString:@" "]);
    Check(wrong, @"kinds", @"FCFCFFCF", listener.kinds);
    Check(wrong, @"asked", @"01010010", listener.asked);
    for (int more = 0; more < 3; more++)
        [listener server:All(20 + more)];
    Check(wrong, @"back-off after the quiet snapshots", @"0/4", listener.backOff);
    [listener server:@[DocN(@"a", 1, 30)]];
    Check(wrong, @"the small list's frame", @"C", Last(listener.kinds, 1));
    Check(wrong, @"back-off after the small list", @"0/0", listener.backOff);
    CheckInt(wrong, @"frames", 12, (long long)listener.frames.count);
    Record(@"a timed listener backs off the same", wrong);
}

// .NET applies a frame inside on_frame, and may remove the listener or read its state there. What the frame being
// handed over decided has to stand by then: it is committed before the call, and nothing is written after it.
static void TheBackOffStandsBeforeTheFrameIsHandedToTheSink(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    for (int timed = 0; timed <= 1; timed++) {
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"timed %d: %@", timed, what];
        };
        PLSTestListener *listener = ListenWith(ADAME_PEERLESS_FRAMES_CHANGES, 0, timed != 0, wrong);
        __weak PLSTestListener *weak = listener;
        __block NSString *inside = nil;
        void (^read)(void) = ^{
            inside = StateText(weak.state);
        };
        [listener server:ABCD()];

        // Asked, and large: by the time its frame is handed over it is the base, counted, and the back-off has begun.
        listener.duringNextFrame = read;
        [listener server:All(1)];
        Check(wrong, row(@"the large list's frame"), @"C", Last(listener.kinds, 1));
        Check(wrong, row(@"while a large list's frame is handed over"),
              @"base valid 1, of 4 documents, pending 0; sent 2; back-off 1/1", inside);

        // The quiet one: used up before its frame is handed over.
        listener.duringNextFrame = read;
        [listener server:All(2)];
        Check(wrong, row(@"the quiet snapshot's frame"), @"F", Last(listener.kinds, 1));
        Check(wrong, row(@"while a quiet snapshot's frame is handed over"),
              @"base valid 1, of 4 documents, pending 0; sent 3; back-off 0/1", inside);

        // And a small list that ends the back-off has ended it by then.
        [listener server:All(3)];
        [listener server:All(4)];
        [listener server:All(5)];
        Check(wrong, row(@"back-off before the small list"), @"0/2", listener.backOff);
        listener.duringNextFrame = read;
        [listener server:@[DocN(@"a", 1, 10)]];
        Check(wrong, row(@"the small list's frame"), @"C", Last(listener.kinds, 1));
        Check(wrong, row(@"while a small list's frame is handed over"),
              @"base valid 1, of 4 documents, pending 0; sent 7; back-off 0/0", inside);
        // Nothing was written after on_frame returned.
        Check(wrong, row(@"after it returned"), inside, StateText(listener.state));
    }
    Record(@"the back-off stands before the frame is handed to on_frame", wrong);
}

// Three of four changed in place is large (one more than half), and so is a list that carries nothing.
static void LargeIsMoreThanHalfChangedInPlaceOrAListLongerThanWhatItLeaves(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *half = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [half server:Docs(8, 0)];
    [half server:Docs(4, 1)];
    Check(wrong, @"four of eight in place", @"0/0", half.backOff);
    [half server:Docs(5, 2)];
    Check(wrong, @"five of eight in place", @"1/1", half.backOff);
    Check(wrong, @"kinds, in place", @"FCC", half.kinds);

    // Removals carry no documents, but the SDK still built the list: three entries for a result of one.
    PLSTestListener *removed = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [removed server:Docs(8, 0)];
    [removed server:@[Gone(@"d0"), Gone(@"d1"), Gone(@"d2"), Gone(@"d3")]];
    Check(wrong, @"kinds, four removals", @"FC", removed.kinds);
    Check(wrong, @"four removals from a result that keeps four", @"0/0", removed.backOff);
    [removed server:@[Gone(@"d4"), Gone(@"d5"), Gone(@"d6")]];
    Check(wrong, @"kinds, three more removals", @"FCC", removed.kinds);
    Check(wrong, @"the removals", @"R0>- R0>- R0>-", removed.lastChanges);
    Check(wrong, @"what the removals carry", @"", removed.lastCarried);
    Check(wrong, @"what the removals leave", @"items/d7", removed.paths);
    Check(wrong, @"three removals from a result that keeps one", @"1/1", removed.backOff);

    // A full limit query lists two changes (one out, one in) for every document it carries.
    PLSTestListener *limited = ListenWith(ADAME_PEERLESS_FRAMES_CHANGES, 4, NO, wrong);
    [limited server:ABCD()];
    [limited server:@[Doc(@"z", 0)]];
    Check(wrong, @"one out, one in", @"R3>- A->0", limited.lastChanges);
    Check(wrong, @"two entries carrying one of four", @"0/0", limited.backOff);
    [limited server:@[Doc(@"x", -2), Doc(@"y", -1)]];
    Check(wrong, @"kinds, limited", @"FCC", limited.kinds);
    Check(wrong, @"two out, two in", @"R2>- R2>- A->0 A->1", limited.lastChanges);
    Check(wrong, @"what they carry", @"items/x items/y", limited.lastCarried);
    Check(wrong, @"what they leave", @"items/x items/y items/z items/a", limited.paths);
    Check(wrong, @"four entries carrying two of four", @"1/1", limited.backOff);
    Record(@"large is more than half changed in place, or a list longer than what it leaves", wrong);
}

static NSUInteger DocumentReads(PeerlessFakeQuerySnapshot *snapshot) {
    NSUInteger reads = 0;
    for (PeerlessFakeChange *change in snapshot.changes)
        reads += change.documentReads;
    return reads;
}

// More changes than a decoder accepts can't be a changes-only frame, so the snapshot is sent in full. Whether the list
// was large is still a matter of the result it is a part of: over a result more than twice its length the next
// snapshot is asked about as usual, since a full frame there costs far more than the list.
static void AListTooLongToSendIsLargeOnlyByItsShareOfTheResult(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const NSUInteger tooLong = AdamEPeerlessMaxChanges + 1;
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:Docs(2 * tooLong, 0)];
    [listener server:Docs(AdamEPeerlessMaxChanges, 1)];
    Check(wrong, @"kinds after 1,024 changes", @"FC", listener.kinds);
    Check(wrong, @"back-off after 1,024 changes", @"0/0", listener.backOff);
    CheckInt(wrong, @"documents read from a list that is sent", (long long)AdamEPeerlessMaxChanges,
             (long long)DocumentReads(listener.lastSnapshot));
    // Exactly half of the result, in place: too long to send, not large.
    [listener server:Docs(tooLong, 2)];
    Check(wrong, @"kinds after 1,025 changes", @"FCF", listener.kinds);
    Check(wrong, @"back-off after 1,025 changes", @"0/0", listener.backOff);
    // iOS only: reading a change's document allocates, and a list that can't be sent needs none of them.
    CheckInt(wrong, @"documents read from a list too long to send", 0, (long long)DocumentReads(listener.lastSnapshot));
    [listener server:@[DocN(@"d0", 0, 3)]];
    Check(wrong, @"kinds after one change", @"FCFC", listener.kinds);
    Check(wrong, @"asked", @"0111", listener.asked);
    // One more than half: too long to send and large.
    [listener server:Docs(tooLong + 1, 4)];
    Check(wrong, @"kinds after 1,026 changes", @"FCFCF", listener.kinds);
    Check(wrong, @"back-off after 1,026 changes", @"1/1", listener.backOff);
    [listener server:@[DocN(@"d0", 0, 5)]];
    Check(wrong, @"kinds after the quiet snapshot", @"FCFCFF", listener.kinds);
    Check(wrong, @"asked, to the end", @"011110", listener.asked);
    Record(@"a list too long to send is large only by its share of the result", wrong);
}

// Snapshots that could not have been changes-only frames anyway (a write pending on either side, a callback off the
// main thread, a base that was sent off it, an empty base) are sent in full as ever. They neither use up a quiet
// snapshot nor change how long the next back-off is. On Android the base that can't be used is that of a callback
// which sent nothing; here every callback of a live listener sends a frame, and it is a frame sent off the main thread.
static void SnapshotsThatCouldNotBeChangesFramesLeaveTheBackOffAlone(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    [listener server:All(1)]; // asked
    [listener server:All(2)];
    [listener server:All(3)]; // asked
    Check(wrong, @"back-off after two large lists", @"2/2", listener.backOff);

    // A local write, and the server's echo of it, whose base had the write pending.
    [listener local:@[Pending(@"c", 3, 100)]];
    Check(wrong, @"back-off after a local write", @"2/2", listener.backOff);
    [listener server:@[DocN(@"c", 3, 100)]];
    Check(wrong, @"back-off after its echo", @"2/2", listener.backOff);
    // A callback off the main thread, and the one after it, whose base can't be used.
    listener.offMain = YES;
    [listener server:All(4)];
    listener.offMain = NO;
    Check(wrong, @"back-off after a callback off the main thread", @"2/2", listener.backOff);
    [listener server:All(5)];
    Check(wrong, @"back-off after a snapshot without a base", @"2/2", listener.backOff);
    Check(wrong, @"the four frames", @"FFFF", Last(listener.kinds, 4));
    Check(wrong, @"asked for the four", @"0000", Last(listener.asked, 4));

    // The two quiet snapshots are still to come, and only then is the list asked for again.
    [listener server:All(6)];
    Check(wrong, @"back-off after the first quiet snapshot", @"1/2", listener.backOff);
    [listener server:All(7)];
    Check(wrong, @"back-off after the second", @"0/2", listener.backOff);
    Check(wrong, @"asked for the two", @"00", Last(listener.asked, 2));

    // With no quiet snapshots left, the same four still leave the back-off's length as it was...
    [listener local:@[Pending(@"c", 3, 101)]];
    [listener server:@[DocN(@"c", 3, 101)]];
    listener.offMain = YES;
    [listener server:All(8)];
    listener.offMain = NO;
    [listener server:All(9)];
    Check(wrong, @"back-off after the same four again", @"0/2", listener.backOff);
    Check(wrong, @"asked for them", @"0000", Last(listener.asked, 4));
    // ...so the next large list doubles it.
    [listener server:All(10)];
    Check(wrong, @"back-off after the next large list", @"4/4", listener.backOff);
    Check(wrong, @"asked for it", @"1", Last(listener.asked, 1));
    Check(wrong, @"its frame", @"C", Last(listener.kinds, 1));
    Record(@"snapshots that could not be changes-only frames leave the back-off alone", wrong);
}

static void AnEmptyBaseLeavesTheBackOffAlone(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:@[Doc(@"a", 1), Doc(@"b", 2)]];
    // Two removals that leave nothing: a changes-only frame, and a large list.
    [listener server:@[Gone(@"a"), Gone(@"b")]];
    Check(wrong, @"kinds after the removals", @"FC", listener.kinds);
    Check(wrong, @"back-off after the removals", @"1/1", listener.backOff);
    // Against the empty base the SDK would list every document as added, so it isn't asked.
    [listener server:@[Doc(@"c", 3), Doc(@"d", 4), Doc(@"e", 5)]];
    Check(wrong, @"kinds after the empty base", @"FCF", listener.kinds);
    Check(wrong, @"back-off after the empty base", @"1/1", listener.backOff);
    // The quiet snapshot is the next one that could have been a changes-only frame.
    [listener server:@[DocN(@"c", 3, 1)]];
    Check(wrong, @"kinds after the quiet snapshot", @"FCFF", listener.kinds);
    Check(wrong, @"back-off after the quiet snapshot", @"0/1", listener.backOff);
    [listener server:@[DocN(@"d", 4, 1)]];
    Check(wrong, @"kinds", @"FCFFC", listener.kinds);
    Check(wrong, @"back-off", @"0/0", listener.backOff);
    Check(wrong, @"asked", @"01001", listener.asked);
    Record(@"an empty base leaves the back-off alone", wrong);
}

// Android's aCallbackThatSendsNoFrameLeavesTheBackOffAlone. There the callbacks that leave the back-off alone are the
// ones that send nothing (an SDK error, a snapshot the writer refuses, a buffer that can't be allocated) and the
// listener goes on. On iOS each of those ends the listener, so nothing follows them. The callback that can't send a
// changes-only frame for a reason outside its snapshot is one off the main thread: it sends its snapshot in full,
// whether or not it was a quiet one, and the back-off is as it was.
static void ACallbackOffTheMainThreadLeavesTheBackOffAlone(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    void (^offMain)(long long) = ^(long long n) {
        listener.offMain = YES;
        [listener server:All(n)];
        listener.offMain = NO;
        CheckTrue(wrong, [NSString stringWithFormat:@"snapshot %lld was delivered off the main thread", n],
                  !listener.lastFrameOnMain);
    };
    [listener server:ABCD()];
    [listener server:All(1)]; // asked
    [listener server:All(2)];
    [listener server:All(3)]; // asked
    Check(wrong, @"back-off after two large lists", @"2/2", listener.backOff);

    // A quiet snapshot off the main thread uses up nothing.
    offMain(4);
    Check(wrong, @"back-off after a quiet snapshot off the main thread", @"2/2", listener.backOff);
    [listener server:All(5)]; // no base
    Check(wrong, @"back-off after the snapshot that follows it", @"2/2", listener.backOff);
    [listener server:All(6)];
    Check(wrong, @"back-off after a quiet snapshot on the main thread", @"1/2", listener.backOff);
    offMain(7);
    Check(wrong, @"back-off after another off it", @"1/2", listener.backOff);
    [listener server:All(8)]; // no base
    Check(wrong, @"back-off after the snapshot that follows that", @"1/2", listener.backOff);
    [listener server:All(9)];
    Check(wrong, @"back-off after the last quiet snapshot", @"0/2", listener.backOff);
    Check(wrong, @"frames of the six", @"FFFFFF", Last(listener.kinds, 6));
    Check(wrong, @"asked for the six", @"000000", Last(listener.asked, 6));

    // With no quiet snapshots left, a large change off the main thread is not asked about, so it starts nothing.
    offMain(10);
    Check(wrong, @"back-off after a large change off the main thread", @"0/2", listener.backOff);
    Check(wrong, @"asked off the main thread", @"0", Last(listener.asked, 1));
    [listener server:All(11)]; // no base
    Check(wrong, @"back-off after the snapshot that follows it", @"0/2", listener.backOff);
    [listener server:All(12)];
    Check(wrong, @"asked on the main thread, with a base", @"1", Last(listener.asked, 1));
    Check(wrong, @"its frame", @"C", Last(listener.kinds, 1));
    Check(wrong, @"back-off after it", @"4/4", listener.backOff);
    CheckInt(wrong, @"frames", 13, (long long)listener.frames.count);
    Record(@"a callback off the main thread leaves the back-off alone", wrong);
}

// The SDK failing to build the list says nothing about how much changed: the snapshot is sent in full, and the
// back-off is neither started, lengthened nor ended by it.
static void AChangeListTheSdkFailsToBuildLeavesTheBackOffAlone(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    NSUInteger (^unreadable)(long long) = ^(long long n) {
        [listener server:All(n) editing:^(PeerlessFakeQuerySnapshot *snapshot) {
            snapshot.changesFailure = Unreadable();
        }];
        Check(wrong, [NSString stringWithFormat:@"the frame of unreadable list %lld", n], @"F", Last(listener.kinds, 1));
        return listener.lastSnapshot.documentChangesReads;
    };
    // Before any back-off.
    CheckInt(wrong, @"reads before any back-off", 1, (long long)unreadable(100));
    Check(wrong, @"back-off before any", @"0/0", listener.backOff);

    [listener server:All(1)]; // asked
    [listener server:All(2)];
    [listener server:All(3)]; // asked
    [listener server:All(4)];
    [listener server:All(5)];
    Check(wrong, @"back-off after two large lists and their quiet snapshots", @"0/2", listener.backOff);
    CheckInt(wrong, @"reads of the first unreadable list", 1, (long long)unreadable(6));
    Check(wrong, @"back-off after it", @"0/2", listener.backOff);
    CheckInt(wrong, @"reads of the second", 1, (long long)unreadable(7));
    Check(wrong, @"back-off after that", @"0/2", listener.backOff);
    // The next list that can be read is large, and doubles what the last one asked for.
    [listener server:All(8)];
    Check(wrong, @"the next readable list's frame", @"C", Last(listener.kinds, 1));
    Check(wrong, @"back-off after it", @"4/4", listener.backOff);
    Record(@"a change list the SDK fails to build leaves the back-off alone", wrong);
}

static PeerlessFakeDocument *Stray(NSString *identifier) {
    return [PeerlessFakeDocument documentWithPath:[@"items/" stringByAppendingString:identifier] exists:YES fromCache:NO
                                 hasPendingWrites:NO data:@{@"n": @0LL}];
}

// A change that comes from nowhere and goes nowhere.
static PeerlessFakeChange *Nowhere(void) {
    PeerlessFakeChange *change = [PeerlessFakeChange changeFromIndex:0 toIndex:0 document:Stray(@"x")];
    change.oldIndex = NSNotFound;
    change.newIndex = NSNotFound;
    return change;
}

// The list is counted to its end even when it contradicts its snapshot, so one bad entry doesn't make a short list of
// removals look like most of the result. Read from SDK 12.18 and 13.0 such a list can't happen.
static void AChangeListThatContradictsItsSnapshotIsStillMeasuredWhole(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSString *(^backOffWith)(NSUInteger) = ^(NSUInteger removals) {
        PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
        [listener server:Docs(8, 0)];
        [listener server:@[DocN(@"d0", 0, 1)] editing:^(PeerlessFakeQuerySnapshot *snapshot) {
            NSMutableArray<PeerlessFakeChange *> *changes = [NSMutableArray arrayWithObject:Nowhere()];
            for (NSUInteger index = 0; index < removals; index++)
                [changes addObject:[PeerlessFakeChange changeFromIndex:7 - index toIndex:NSNotFound document:Stray(@"d7")]];
            snapshot.changes = changes;
        }];
        Check(wrong, [NSString stringWithFormat:@"kinds with %lu removals", (unsigned long)removals], @"FF", listener.kinds);
        return listener.backOff;
    };
    // Six entries, five of them removals, over a result of eight: 6 + 1 is not more than 8.
    Check(wrong, @"back-off with five removals", @"0/0", backOffWith(5));
    // Eight entries carrying one: 8 + 1 is.
    Check(wrong, @"back-off with seven removals", @"1/1", backOffWith(7));
    Record(@"a change list that contradicts its snapshot is still measured whole", wrong);
}

// ChangesAlways asks on every snapshot that could be a changes-only frame, however long the result has been changing
// wholesale, and keeps no count.
static void ChangesAlwaysNeverGoesQuiet(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABCD()];
    for (int round = 1; round <= 40; round++) {
        [listener server:All(round)];
        Check(wrong, [NSString stringWithFormat:@"back-off after snapshot %d", round], @"0/0", listener.backOff);
    }
    Check(wrong, @"kinds", [@"F" stringByAppendingString:Repeated(@"C", 40)], listener.kinds);
    Check(wrong, @"asked", [@"0" stringByAppendingString:Repeated(@"1", 40)], listener.asked);
    Record(@"changes-always never goes quiet", wrong);
}

// One listener over 1,000 documents, as the benchmark's bulk phase drives it: 20 snapshots that change 250 in place,
// then 20 that change 750, then 20 that change them all. The back-off carries over from case to case.
static void AQuarterThenThreeQuartersThenAllOfAThousand(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:Docs(1000, 0)];
    __block long long round = 0;
    NSString *(^run)(NSUInteger) = ^(NSUInteger changed) {
        NSUInteger from = listener.kinds.length;
        for (int snapshot = 0; snapshot < 20; snapshot++)
            [listener server:Docs(changed, ++round)];
        NSString *kinds = [listener.kinds substringFromIndex:from];
        NSString *asked = [listener.asked substringFromIndex:from];
        Check(wrong, [NSString stringWithFormat:@"%lu changed: a changes-only frame for exactly the snapshots whose "
                      @"list was asked for", (unsigned long)changed],
              [[asked stringByReplacingOccurrencesOfString:@"1" withString:@"C"] stringByReplacingOccurrencesOfString:@"0"
                                                                                                          withString:@"F"],
              kinds);
        return kinds;
    };
    Check(wrong, @"250 of 1,000", @"CCCCCCCCCCCCCCCCCCCC", run(250));
    Check(wrong, @"back-off after 250 of 1,000", @"0/0", listener.backOff);
    Check(wrong, @"750 of 1,000", @"CFCFFCFFFFCFFFFFFFFC", run(750));
    Check(wrong, @"back-off after 750 of 1,000", @"16/16", listener.backOff);
    Check(wrong, @"1,000 of 1,000", @"FFFFFFFFFFFFFFFFCFFF", run(1000));
    Check(wrong, @"back-off after 1,000 of 1,000", @"13/16", listener.backOff);
    Record(@"a quarter, then three quarters, then all of a thousand", wrong);
}

// The listener's own count of the result has to follow a changes-only frame that shrinks or grows it. If it didn't,
// the next snapshot's counts would stop adding up and it would quietly be sent in full, every time.
static void AChangesFrameThatResizesTheResultIsBuiltOnByTheNext(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    [listener server:@[Gone(@"b")]];
    CheckInt(wrong, @"base count after a removal", 2, listener.state.baseCount);
    [listener server:@[DocN(@"a", 1, 1)]];
    Check(wrong, @"kinds after the removal", @"FCC", listener.kinds);

    [listener server:@[Doc(@"e", 5), Doc(@"f", 6)]];
    CheckInt(wrong, @"base count after two additions", 4, listener.state.baseCount);
    [listener server:@[DocN(@"f", 6, 1)]];
    Check(wrong, @"kinds", @"FCCCC", listener.kinds);
    Check(wrong, @"paths", @"items/a items/c items/e items/f", listener.paths);
    CheckInt(wrong, @"frames", 5, (long long)listener.frames.count);
    Record(@"a changes-only frame that resizes the result is built on by the next", wrong);
}

static void MoreChangesThanADecoderAcceptsAreSentInFull(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:Docs(AdamEPeerlessMaxChanges + 200, 0)];
    [listener server:Docs(AdamEPeerlessMaxChanges, 1)];
    Check(wrong, @"kinds after 1,024 changes", @"FC", listener.kinds);
    CheckInt(wrong, @"changes sent", (long long)AdamEPeerlessMaxChanges, (long long)listener.lastChangeCount);
    [listener server:Docs(AdamEPeerlessMaxChanges + 1, 2)];
    Check(wrong, @"kinds after 1,025 changes", @"FCF", listener.kinds);
    Record(@"more changes than a decoder accepts are sent in full", wrong);
}

// Android's aCallbackThatSentNothingMakesTheNextFrameFull. iOS only in what breaks the chain: a frame sent off the main
// thread may have been handled out of Firestore's order, so it is sent in full and the frame after it is too. The
// frame after that one, with both on the main thread, is a changes-only frame again.
static void AFrameSentOffTheMainThreadIsNoBase(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:@[Doc(@"a", 1), Doc(@"b", 2)]];
    CheckTrue(wrong, @"the first frame arrived on the main thread", listener.lastFrameOnMain);
    CheckTrue(wrong, @"a frame sent on the main thread is a base", listener.state.baseValid);

    listener.offMain = YES;
    [listener server:@[DocN(@"a", 1, 1)]];
    listener.offMain = NO;
    CheckTrue(wrong, @"the second frame arrived off the main thread", !listener.lastFrameOnMain);
    CheckTrue(wrong, @"the base is not valid after the frame sent off the main thread", !listener.state.baseValid);
    Check(wrong, @"kinds after the callback off the main thread", @"FF", listener.kinds);

    [listener server:@[DocN(@"b", 2, 1)]];
    Check(wrong, @"kinds after the next on it", @"FFF", listener.kinds);
    CheckTrue(wrong, @"that frame is a base again", listener.state.baseValid);
    [listener server:@[DocN(@"a", 1, 2)]];
    Check(wrong, @"kinds", @"FFFC", listener.kinds);
    // Neither the snapshot off the main thread nor the one after it is asked for its changes.
    Check(wrong, @"asked", @"0001", listener.asked);
    CheckInt(wrong, @"frames, each with the next sequence", 4, listener.state.sent);
    Record(@"a frame sent off the main thread is no base", wrong);
}

// Firestore reporting an error in place of a snapshot, and a snapshot the writer refuses. On Android .NET stops the
// listener when it hears of either; here the shim has stopped it already. Either way nothing may be built on a frame
// from before: the callback took the base and delivered nothing, so nothing was counted and nothing follows.
static void AnErrorOrASnapshotThatFailsToEncodeLeavesNoBaseAndEndsTheListener(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSString *after = @"base valid 0, of 3 documents, pending 0; sent 2; back-off 0/0";

    PLSTestListener *denied = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [denied server:ABC()];
    [denied server:@[DocN(@"a", 1, 1)]];
    Check(wrong, @"before the error", @"base valid 1, of 3 documents, pending 0; sent 2; back-off 0/0", StateText(denied.state));
    denied.expectErrors = YES;
    [denied sendError:[NSError errorWithDomain:FIRFirestoreErrorDomain code:FIRFirestoreErrorCodePermissionDenied userInfo:nil]];
    Check(wrong, @"the error's code", @"7", [denied.errors componentsJoinedByString:@" "]);
    Check(wrong, @"after the error", after, StateText(denied.state));
    [denied server:@[DocN(@"b", 2, 1)]];
    [denied server:@[DocN(@"c", 3, 1)]];
    Check(wrong, @"frames after the error", @"FC", denied.kinds);
    Check(wrong, @"after two more snapshots", after, StateText(denied.state));
    CheckInt(wrong, @"removals of Firestore's registration after the error", 1, denied.query.registration.removes);

    // As a changes-only frame, the snapshot holds a document that can't be written.
    PLSTestListener *changes = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [changes server:ABC()];
    [changes server:@[DocN(@"a", 1, 1)]];
    changes.expectErrors = YES;
    [changes server:@[TooDeep(@"c", 3)]];
    Check(wrong, @"a changes-only frame that fails to encode: asked", @"011", changes.asked);
    Check(wrong, @"a changes-only frame that fails to encode: the error's code", @"-1",
          [changes.errors componentsJoinedByString:@" "]);
    Check(wrong, @"a changes-only frame that fails to encode: after it", after, StateText(changes.state));
    [changes server:@[Doc(@"c", 3)]];
    Check(wrong, @"a changes-only frame that fails to encode: frames", @"FC", changes.kinds);
    Check(wrong, @"a changes-only frame that fails to encode: after one more snapshot", after, StateText(changes.state));

    // And in full: a local write makes the snapshot pending, so it isn't asked for its changes.
    PLSTestListener *full = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [full server:ABC()];
    [full server:@[DocN(@"a", 1, 1)]];
    full.expectErrors = YES;
    PLSDoc *written = TooDeep(@"c", 3);
    written.pending = YES;
    [full local:@[written]];
    Check(wrong, @"a full frame that fails to encode: asked", @"010", full.asked);
    Check(wrong, @"a full frame that fails to encode: the error's code", @"-1", [full.errors componentsJoinedByString:@" "]);
    Check(wrong, @"a full frame that fails to encode: after it", after, StateText(full.state));
    [full server:@[Doc(@"c", 3)]];
    Check(wrong, @"a full frame that fails to encode: frames", @"FC", full.kinds);
    Record(@"an error or a snapshot that fails to encode leaves no base and ends the listener", wrong);
}

// The SDK asserts its own invariants while it builds the list, and an assertion of its is an NSException. The
// snapshot's documents don't depend on it.
static void AChangeListTheSdkFailsToBuildIsSentInFull(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    // Not only its assertions: whatever is raised while building the list is no reason to lose the snapshot.
    NSArray<NSException *> *failures = @[
        Unreadable(),
        [NSException exceptionWithName:NSInvalidArgumentException reason:@"no change 0" userInfo:nil],
        [NSException exceptionWithName:@"SomethingOfTheSdksOwn" reason:nil userInfo:nil],
    ];
    for (NSException *failure in failures) {
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"%@: %@", failure.name, what];
        };
        PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
        [listener server:ABC()];
        [listener server:@[DocN(@"b", 2, 1)] editing:^(PeerlessFakeQuerySnapshot *snapshot) {
            snapshot.changesFailure = failure;
        }];
        Check(wrong, row(@"kinds"), @"FF", listener.kinds);
        Check(wrong, row(@"asked"), @"01", listener.asked);
        Check(wrong, row(@"paths"), @"items/a items/b items/c", listener.paths);
        // The full frame is as good a base as any.
        [listener server:@[DocN(@"a", 1, 1)]];
        Check(wrong, row(@"kinds after the next snapshot"), @"FFC", listener.kinds);
    }
    Record(@"a change list the SDK fails to build is sent in full", wrong);
}

// Read from SDK 12.18 and 13.0 none of these can happen, so the lists are put in place of the view's own. An app may
// run another version, and a frame built from such a list would be refused by the decoder, failing the listener.
static void AChangeListThatContradictsItsSnapshotIsSentInFull(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    // The view's snapshot has b changed in place, as M1>1. `changes` answers the list to send in its place, given the
    // view's own, or nil to leave it.
    NSString *(^kindsWith)(NSArray<PeerlessFakeChange *> * (^)(NSArray<PeerlessFakeChange *> *)) =
        ^(NSArray<PeerlessFakeChange *> * (^changes)(NSArray<PeerlessFakeChange *> *)) {
        PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
        [listener server:ABC()];
        [listener server:@[DocN(@"b", 2, 1)] editing:^(PeerlessFakeQuerySnapshot *snapshot) {
            snapshot.changes = changes(snapshot.changes) ?: snapshot.changes;
        }];
        CheckInt(wrong, @"errors", 0, (long long)listener.errors.count);
        return [listener.kinds copy];
    };
    PeerlessFakeDocument * (^changed)(BOOL, BOOL) = ^(BOOL fromCache, BOOL pending) {
        return [PeerlessFakeDocument documentWithPath:@"items/b" exists:YES fromCache:fromCache hasPendingWrites:pending
                                                 data:@{@"n": @1LL}];
    };
    PeerlessFakeChange * (^change)(NSUInteger, NSUInteger, PeerlessFakeDocument *) =
        ^(NSUInteger oldIndex, NSUInteger newIndex, PeerlessFakeDocument *document) {
        return [PeerlessFakeChange changeFromIndex:oldIndex toIndex:newIndex document:document];
    };
    PeerlessFakeChange * (^typed)(FIRDocumentChangeType, PeerlessFakeChange *) =
        ^(FIRDocumentChangeType type, PeerlessFakeChange *typedChange) {
        typedChange.type = type;
        return typedChange;
    };

    // Left alone, and with an equal list put in its place, the snapshot is a changes-only frame.
    Check(wrong, @"the view's own list", @"FC", kindsWith(^NSArray<PeerlessFakeChange *> *(NSArray<PeerlessFakeChange *> *own) {
        return nil;
    }));
    Check(wrong, @"an equal list", @"FC", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(1, 1, changed(NO, NO))];
    }));
    // A carried document that is pending, or from the cache, in a snapshot that is neither.
    Check(wrong, @"a carried document that is pending", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(1, 1, changed(NO, YES))];
    }));
    Check(wrong, @"a carried document from the cache", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(1, 1, changed(YES, NO))];
    }));
    // Changes that don't add up to the result's size: three documents, one more added, still three.
    Check(wrong, @"one more added", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return [own arrayByAddingObject:change(NSNotFound, 0, Stray(@"x"))];
    }));
    Check(wrong, @"one more removed", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return [own arrayByAddingObject:change(2, NSNotFound, Stray(@"c"))];
    }));
    // A change that comes from nowhere and goes nowhere: with a removal, as on Android, and in a list whose counts
    // add up without it.
    Check(wrong, @"a change with neither index, and a removal", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return [own arrayByAddingObjectsFromArray:@[Nowhere(), change(2, NSNotFound, Stray(@"c"))]];
    }));
    Check(wrong, @"a change with neither index", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return [own arrayByAddingObject:Nowhere()];
    }));

    // iOS only. A change has a type beside its indexes, and the frame's type comes from the indexes: one that says
    // otherwise is a list this code doesn't understand. Each of these lists adds up.
    Check(wrong, @"both indexes, typed added", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[typed(FIRDocumentChangeTypeAdded, change(1, 1, changed(NO, NO)))];
    }));
    Check(wrong, @"both indexes, typed removed", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[typed(FIRDocumentChangeTypeRemoved, change(1, 1, changed(NO, NO)))];
    }));
    Check(wrong, @"only a new index, typed modified", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(1, NSNotFound, Stray(@"b")), typed(FIRDocumentChangeTypeModified, change(NSNotFound, 1, changed(NO, NO)))];
    }));
    Check(wrong, @"only an old index, typed modified", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[typed(FIRDocumentChangeTypeModified, change(1, NSNotFound, Stray(@"b"))), change(NSNotFound, 1, changed(NO, NO))];
    }));
    // The same two changes with the types their indexes mean are a changes-only frame.
    Check(wrong, @"taken out and put back as two changes", @"FC", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(1, NSNotFound, Stray(@"b")), change(NSNotFound, 1, changed(NO, NO))];
    }));

    // iOS only. The frame stores index + 1 and the largest varint a decoder reads is 2^31 - 1, so an index of
    // INT32_MAX can't be sent. (An index is an NSUInteger here; on Android it is an int, and the writer overflows.)
    const NSUInteger tooLarge = (NSUInteger)INT32_MAX;
    Check(wrong, @"an old index of INT32_MAX", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(tooLarge, 1, changed(NO, NO))];
    }));
    Check(wrong, @"a new index of INT32_MAX", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(1, tooLarge, changed(NO, NO))];
    }));
    Check(wrong, @"an old index of NSUIntegerMax", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(NSUIntegerMax, 1, changed(NO, NO))];
    }));

    // One below it is the last index a frame can hold, and is not for this code to refuse: the frame is sent, with the
    // index as the largest varint there is. No decoder could apply it to three documents, so only its bytes are read.
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    PeerlessFakeQuerySnapshot *snapshot = [listener.view apply:@[DocN(@"b", 2, 1)] from:PLSSourceServer];
    snapshot.changes = @[change(tooLarge - 1, 1, changed(NO, NO))];
    [listener sendUnchecked:snapshot];
    Check(wrong, @"an old index of INT32_MAX - 1: kinds", @"FC", listener.kinds);
    PLSTestFrame *frame = [PLSTestFrame frameWithBytes:listener.frames.lastObject];
    Check(wrong, @"an old index of INT32_MAX - 1: the changes section",
          @"01 00 00 00 03 03 01 01 FF FF FF FF 07 02", SpacedHex(frame.sections[@3] ?: [NSData data]));
    Record(@"a change list that contradicts its snapshot is sent in full", wrong);
}

// What a script of snapshots that would be changes-only frames, pending writes and wholesale changes makes of a
// listener that sends full frames.
static void RunFullFramesScript(PLSTestListener *listener) {
    [listener server:ABC()];
    [listener server:@[DocN(@"b", 2, 1)]];
    [listener local:@[Pending(@"c", 3, 2)]];
    [listener server:@[Gone(@"a")]];
    // Most of the result at once, again and again: nothing is asked of the SDK and nothing is counted.
    for (int round = 0; round < 4; round++)
        [listener server:@[DocN(@"b", 2, 10 + round), DocN(@"c", 3, 10 + round)]];
}

// Through the new entry point with ADAME_PEERLESS_FRAMES_FULL, and through the old one, which every released binding
// calls: the same bytes, and they are version 1.0's.
static void FullFramesModeIsTodaysBytesWhateverHappens(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *asked = Listen(ADAME_PEERLESS_FRAMES_FULL, wrong);
    PLSTestListener *old = ListenThroughTheOldEntryPoint(wrong);
    NSArray<PLSTestListener *> *listeners = @[asked, old];
    for (NSUInteger index = 0; index < listeners.count; index++) {
        PLSTestListener *listener = listeners[index];
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"%@: %@", index == 0 ? @"frames = full" : @"the old entry point", what];
        };
        RunFullFramesScript(listener);
        CheckInt(wrong, row(@"frames"), 8, (long long)listener.frames.count);
        Check(wrong, row(@"state"), @"base valid 0, of 0 documents, pending 0; sent 0; back-off 0/0", StateText(listener.state));
        Check(wrong, row(@"asked"), @"00000000", listener.asked);
        Check(wrong, row(@"paths"), @"items/b items/c", listener.paths);
        for (NSData *frame in listener.frames) {
            Check(wrong, row(@"header"), @"50 4C 53 46 01 00 01 00",
                  SpacedHex([frame subdataWithRange:NSMakeRange(0, MIN(frame.length, 8))]));
            Check(wrong, row(@"sections"), @"1 2", [PLSTestFrame frameWithBytes:frame].sectionIds ?: @"not a frame");
        }
    }
    CheckTrue(wrong, @"both entry points send the same bytes", [asked.frames isEqualToArray:old.frames]);
    Record(@"full frames mode is today's bytes whatever happens", wrong);
}

// ---- EncoderTest.kt's tests of changes mode. Not ported, each for the reason given:
// - aSnapshotCanOnlyBuildOnAFrameThatWasSent: here a callback of a live listener always sends a frame, or ends the
//   listener. What it checks is in AFrameSentOffTheMainThreadIsNoBase and in
//   AnErrorOrASnapshotThatFailsToEncodeLeavesNoBaseAndEndsTheListener.
// - byteArrayDeliveryCountsItsFramesAndKeepsABaseToo, byteArrayDeliverySkipsTheShrinkForChangesFramesToo and
//   byteArrayDeliveryKeepsTheOuterFramesKindAcrossANestedDeliveryToo: the shim has one way to deliver a frame.
// - aSnapshotDeliveredFromInsideTheSinkBuildsOnTheFrameBeingDelivered and
//   aFullFrameDeliveredFromInsideAChangesFramesSinkIsCountedOnce: a snapshot of the same listener can reach the shim
//   from inside on_frame only if the app spins the main run loop there, and it then waits for ever on the listener's
//   lock, which is not recursive, before anything is encoded (as it does today with full frames). There is no state
//   to observe, and a test of it would be a test that hangs. What on_frame can see, the state committed before it is
//   called, is TheBackOffStandsBeforeTheFrameIsHandedToTheSink. ----

static void EveryDeliveredFrameIsCountedAndOnlyThose(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    CheckInt(wrong, @"sent before any frame", 0, listener.state.sent);
    [listener server:ABC()];
    CheckInt(wrong, @"sent after the first", 1, listener.state.sent);
    [listener server:@[DocN(@"a", 1, 1)]];
    [listener server:@[DocN(@"b", 2, 1)]];
    [listener local:@[Pending(@"c", 3, 1)]];
    Check(wrong, @"kinds", @"FCCF", listener.kinds);
    CheckInt(wrong, @"sent after four", 4, listener.state.sent);

    // A snapshot that isn't delivered has no sequence, and neither has anything after the listener ended.
    listener.expectErrors = YES;
    [listener sendError:[NSError errorWithDomain:FIRFirestoreErrorDomain code:FIRFirestoreErrorCodeUnavailable userInfo:nil]];
    CheckInt(wrong, @"sent after an error", 4, listener.state.sent);
    [listener server:@[DocN(@"a", 1, 2)]];
    CheckInt(wrong, @"sent after a snapshot that followed the error", 4, listener.state.sent);
    [listener remove];
    [listener server:@[DocN(@"a", 1, 3)]];
    CheckInt(wrong, @"frames after removal", 4, (long long)listener.frames.count);
    CheckInt(wrong, @"errors", 1, (long long)listener.errors.count);
    Record(@"every delivered frame is counted, and only those", wrong);
}

// Android's theBaseIsTheFrameLastSentNotTheOneLastEncoded. There a frame can be encoded and then not sent. Here a frame
// is encoded and delivered under one lock, so the test is that what the listener holds is each delivered frame's own
// count and pending flag, and that a snapshot which fails to encode changes none of it.
static void TheStateIsThatOfTheFrameLastDelivered(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener local:@[Pending(@"a", 1, 0), Doc(@"b", 2), Doc(@"c", 3), Doc(@"d", 4), Doc(@"e", 5)]];
    Check(wrong, @"after a pending result of five", @"base valid 1, of 5 documents, pending 1; sent 1; back-off 0/0",
          StateText(listener.state));
    [listener server:@[Doc(@"a", 1), Doc(@"f", 6), Doc(@"g", 7)]];
    Check(wrong, @"after a result of seven", @"base valid 1, of 7 documents, pending 0; sent 2; back-off 0/0",
          StateText(listener.state));
    [listener server:@[Gone(@"g")]];
    Check(wrong, @"after a changes-only frame that leaves six", @"base valid 1, of 6 documents, pending 0; sent 3; back-off 0/0",
          StateText(listener.state));
    Check(wrong, @"kinds", @"FFC", listener.kinds);

    // By hand from here on, since the view has no pending result without documents.
    [listener send:[PeerlessFakeQuerySnapshot snapshotFromCache:NO hasPendingWrites:YES documents:@[]]];
    Check(wrong, @"after an empty pending result", @"base valid 1, of 0 documents, pending 1; sent 4; back-off 0/0",
          StateText(listener.state));

    // iOS only. The count kept is the number of documents the frame holds, whatever the snapshot's count says, so the
    // base is what .NET has: the next snapshot is built on four documents, and is a changes-only frame.
    NSArray<PeerlessFakeDocument *> * (^four)(long long) = ^(long long n) {
        return @[Stray(@"a"), [PeerlessFakeDocument documentWithPath:@"items/b" exists:YES fromCache:NO hasPendingWrites:NO
                                                                data:@{@"n": @(n)}], Stray(@"c"), Stray(@"d")];
    };
    PeerlessFakeQuerySnapshot *miscounted = [PeerlessFakeQuerySnapshot snapshotFromCache:NO hasPendingWrites:NO documents:four(0)];
    miscounted.count = 9;
    [listener send:miscounted];
    Check(wrong, @"after a result of four that says it has nine", @"base valid 1, of 4 documents, pending 0; sent 5; back-off 0/0",
          StateText(listener.state));
    PeerlessFakeQuerySnapshot *changed = [PeerlessFakeQuerySnapshot snapshotFromCache:NO hasPendingWrites:NO documents:four(1)];
    changed.changes = @[[PeerlessFakeChange changeFromIndex:1 toIndex:1 document:four(1)[1]]];
    [listener send:changed];
    Check(wrong, @"kinds after it", @"FFCFFC", listener.kinds);
    NSString *last = @"base valid 1, of 4 documents, pending 0; sent 6; back-off 0/0";
    Check(wrong, @"after the changes-only frame built on it", last, StateText(listener.state));

    // Encoded as far as it goes, and never delivered: .NET still holds the four-document result.
    listener.expectErrors = YES;
    NSMutableArray<PeerlessFakeDocument *> *nine = [NSMutableArray array];
    for (int index = 0; index < 8; index++)
        [nine addObject:Stray([NSString stringWithFormat:@"s%d", index])];
    [nine addObject:[PeerlessFakeDocument documentWithPath:@"items/t" exists:YES fromCache:NO hasPendingWrites:YES
                                                      data:TooDeep(@"t", 0).data]];
    [listener send:[PeerlessFakeQuerySnapshot snapshotFromCache:NO hasPendingWrites:YES documents:nine]];
    Check(wrong, @"the error's code", @"-1", [listener.errors componentsJoinedByString:@" "]);
    Check(wrong, @"after a pending result of nine that failed to encode",
          [last stringByReplacingOccurrencesOfString:@"base valid 1" withString:@"base valid 0"], StateText(listener.state));
    Record(@"the state is that of the frame last delivered", wrong);
}

static void CollectFrame(void *context, const uint8_t *data, size_t length, const adame_peerless_frame_timing *timing) {
    [(__bridge NSMutableArray *)context addObject:[NSData dataWithBytes:data length:length]];
}

// An error is collected as its message, so a test that counts NSData frames fails on it.
static void CollectError(void *context, int32_t code, const char *message, void *native) {
    [(__bridge NSMutableArray *)context addObject:[NSString stringWithFormat:@"error %d: %s", code, message]];
}

static void AFullFramesEncoderKeepsNoBaseAndNoCount(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSString *nothing = @"base valid 0, of 0 documents, pending 0; sent 0; back-off 0/0";
    PLSTestListener *asked = Listen(ADAME_PEERLESS_FRAMES_FULL, wrong);
    [asked server:ABC()];
    [asked server:@[DocN(@"b", 2, 1)]];
    Check(wrong, @"frames = full", nothing, StateText(asked.state));
    // The entry point without `frames` is full frames too.
    PLSTestListener *old = ListenThroughTheOldEntryPoint(wrong);
    [old server:ABC()];
    [old server:@[DocN(@"b", 2, 1)]];
    Check(wrong, @"the old entry point", nothing, StateText(old.state));
    CheckInt(wrong, @"frames", 4, (long long)(asked.frames.count + old.frames.count));

    // And so is a document listener, which has no other mode.
    NSMutableArray *received = [NSMutableArray array];
    PeerlessFakeQuery *reference = [PeerlessFakeQuery documentReference];
    void *listener = adame_peerless_listen_document((__bridge void *)reference, (__bridge void *)received, CollectFrame,
                                                    CollectError, 0, 0, NULL, 0, NULL);
    if (listener == NULL || reference.listener == nil) {
        [wrong addObject:@"a document listener: listening failed"];
    } else {
        reference.listener(Stray(@"a"), nil);
        reference.listener(Stray(@"a"), nil);
        Check(wrong, @"a document listener", nothing, StateText(adame_peerless_testing_state(listener)));
        CheckInt(wrong, @"a document listener's frames", 2, (long long)received.count);
        adame_peerless_listener_remove(listener, NULL);
    }
    Record(@"a listener of full frames keeps no base and no count", wrong);
}

// A change list was costly enough to stop asking for a while when its entries and the documents it carries together
// outnumber the result: for documents changed in place, when more than half of the result changed.
static void AChangeListIsLargeWhenItsEntriesAndCarriedDocumentsOutnumberTheResult(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const NSUInteger max = AdamEPeerlessMaxChanges, top = (NSUInteger)INT32_MAX;
    const struct {
        NSUInteger changes, carried, size;
        BOOL large;
    } rows[] = {
        {0, 0, 0, NO}, // nothing changed but where the result came from
        {0, 0, 1000, NO},
        {1, 1, 1000, NO},
        // Changed in place: exactly half is not large, one more is.
        {500, 500, 1000, NO},
        {501, 501, 1000, YES},
        {500, 500, 999, YES},
        {1, 1, 2, NO},
        {1, 1, 1, YES},
        {2, 2, 4, NO},
        {3, 3, 4, YES},
        {750, 750, 1000, YES},
        {1000, 1000, 1000, YES},
        // Removals carry nothing, but the list itself was the cost: as many as the result keeps is not large.
        {3, 0, 5, NO},
        {5, 0, 5, NO},
        {6, 0, 5, YES},
        {7, 0, 1, YES},
        {1, 0, 1, NO},
        {1, 0, 0, YES}, // a result emptied by removals
        {2, 0, 0, YES},
        // A full limit query lists two changes (one out, one in) for every document it carries.
        {2, 1, 4, NO},
        {2, 1, 3, NO},
        {2, 1, 2, YES},
        {4, 2, 6, NO},
        {4, 2, 5, YES},
        // More entries than a decoder accepts is judged like any other list: by the result it is a part of.
        {max, 0, top, NO},
        {max, max, top, NO},
        {max + 1, 0, top, NO},
        {max + 1, max + 1, top, NO},
        {max + 1, max + 1, 2 * max + 2, NO},
        {max + 1, max + 1, 2 * max + 1, YES},
        {max + 1, 0, max + 1, NO},
        {max + 1, 0, max, YES},
        {max, max, 2 * max, NO},
        {max, max, 2 * max - 1, YES},
        // Counts near the top of an int don't overflow into the wrong answer.
        {max, top, top, YES},
        {1, top, top, YES},
        {1, top - 1, top, NO},
        {top, top, top, YES},
        // iOS only: the counts are NSUIntegers, and the top of a 32-bit one is no boundary either.
        {(NSUInteger)UINT32_MAX, 1, (NSUInteger)UINT32_MAX, YES},
        {(NSUInteger)UINT32_MAX, 0, (NSUInteger)UINT32_MAX, NO},
        {(NSUInteger)UINT32_MAX, (NSUInteger)UINT32_MAX, (NSUInteger)UINT32_MAX, YES},
    };
    for (size_t index = 0; index < sizeof rows / sizeof rows[0]; index++) {
        BOOL large = adame_peerless_testing_changes_large(rows[index].changes, rows[index].carried, rows[index].size);
        if (large != rows[index].large)
            [wrong addObject:[NSString stringWithFormat:@"%lu changes carrying %lu of %lu: expected %d, actual %d",
                              (unsigned long)rows[index].changes, (unsigned long)rows[index].carried,
                              (unsigned long)rows[index].size, rows[index].large, large]];
    }
    Record(@"a change list is large when its entries and carried documents outnumber the result", wrong);
}

// After one more large list: 1, 2, 4, 8, 16, and 16 from then on.
static void TheBackOffDoublesFromOneAndStopsAtSixteen(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSMutableArray<NSString *> *steps = [NSMutableArray array];
    int backoff = 0;
    for (int step = 0; step < 8; step++) {
        backoff = adame_peerless_testing_next_backoff(backoff);
        [steps addObject:[NSString stringWithFormat:@"%d", backoff]];
    }
    Check(wrong, @"steps", @"1 2 4 8 16 16 16 16", [steps componentsJoinedByString:@" "]);
    // Whatever it is given, it never answers more than the cap, and never less than one.
    for (int given = 0; given <= 32; given++) {
        int next = adame_peerless_testing_next_backoff(given);
        CheckTrue(wrong, [NSString stringWithFormat:@"after %d: %d", given, next], next >= 1 && next <= 16);
    }
    CheckInt(wrong, @"after 9", 16, adame_peerless_testing_next_backoff(9));
    Record(@"the back-off doubles from one and stops at sixteen", wrong);
}

// For the tests of the writer's buffer: a result of three documents, whose first holds `data`. Sent by hand, since
// the frames here are judged by their size and this file's reader reads only documents of one integer.
static PeerlessFakeQuerySnapshot *Three(NSDictionary *data, BOOL pending) {
    PeerlessFakeDocument *first = [PeerlessFakeDocument documentWithPath:@"items/a" exists:YES fromCache:NO
                                                        hasPendingWrites:pending data:data];
    return [PeerlessFakeQuerySnapshot snapshotFromCache:NO hasPendingWrites:pending documents:@[first, Stray(@"b"), Stray(@"c")]];
}

// A full frame of 3 MB or so. Its change list can't be built, so it is sent in full wherever it comes.
static void SendLargeFull(PLSTestListener *listener) {
    PeerlessFakeQuerySnapshot *snapshot = Three(@{@"b": [NSMutableData dataWithLength:3 * 1024 * 1024]}, NO);
    snapshot.changesFailure = Unreadable();
    [listener sendUnchecked:snapshot];
}

// A small full frame that the next snapshot can build on: nothing is pending, but its change list can't be built.
static void SendSmallFull(PLSTestListener *listener) {
    PeerlessFakeQuerySnapshot *snapshot = Three(@{@"n": @((long long)listener.frames.count)}, NO);
    snapshot.changesFailure = Unreadable();
    [listener sendUnchecked:snapshot];
}

// A small full frame because a write is pending. The snapshot after it is sent in full as well.
static void SendSmallPendingFull(PLSTestListener *listener) {
    [listener sendUnchecked:Three(@{@"n": @((long long)listener.frames.count)}, YES)];
}

// A small changes-only frame: the first document changed in place.
static void SendSmallChanges(PLSTestListener *listener) {
    PeerlessFakeQuerySnapshot *snapshot = Three(@{@"n": @((long long)listener.frames.count)}, NO);
    snapshot.changes = @[[PeerlessFakeChange changeFromIndex:0 toIndex:0 document:snapshot.held[0]]];
    [listener sendUnchecked:snapshot];
}

static const size_t PLSSmallestBuffer = 64 * 1024;

// A changes-only frame is usually much smaller than its result's full frame, so a run of small ones doesn't show that
// full frames have become small: the buffer stays sized for the full frame the listener may next need.
static void SmallChangesFramesDoNotShrinkTheBuffers(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    SendLargeFull(listener);
    size_t large = listener.state.writerCapacity;
    CheckTrue(wrong, @"the buffer grew for the large frame", large >= 3 * 1024 * 1024);
    for (int frame = 0; frame < 24; frame++)
        SendSmallChanges(listener);
    Check(wrong, @"kinds", [@"F" stringByAppendingString:Repeated(@"C", 24)], listener.kinds);
    CheckInt(wrong, @"the buffer after 24 small changes-only frames", (long long)large, (long long)listener.state.writerCapacity);
    SendLargeFull(listener); // still fits
    CheckInt(wrong, @"the buffer after another large frame", (long long)large, (long long)listener.state.writerCapacity);
    Check(wrong, @"back-off", @"0/0", listener.backOff);
    Record(@"small changes-only frames do not shrink the buffer", wrong);
}

static void SmallFullFramesStillShrinkTheBuffersInChangesMode(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    SendLargeFull(listener);
    size_t large = listener.state.writerCapacity;
    for (int frame = 0; frame < 7; frame++)
        SendSmallPendingFull(listener);
    CheckInt(wrong, @"the buffer after seven small full frames", (long long)large, (long long)listener.state.writerCapacity);
    SendSmallPendingFull(listener);
    CheckInt(wrong, @"the buffer after the eighth", (long long)PLSSmallestBuffer, (long long)listener.state.writerCapacity);
    SendSmallFull(listener); // in full, because the frame before it was pending
    SendSmallChanges(listener);
    SendSmallFull(listener);
    Check(wrong, @"kinds", [Repeated(@"F", 10) stringByAppendingString:@"CF"], listener.kinds);
    CheckInt(wrong, @"the buffer at the end", (long long)PLSSmallestBuffer, (long long)listener.state.writerCapacity);
    Record(@"small full frames still shrink the buffer in changes mode", wrong);
}

// Changes-only frames are left out of the count altogether: they neither add to a run of small full frames nor end it.
static void ChangesFramesBetweenSmallFullFramesNeitherCountNorRestartTheCount(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    SendLargeFull(listener);
    size_t large = listener.state.writerCapacity;
    for (int frame = 0; frame < 4; frame++)
        SendSmallFull(listener);
    for (int frame = 0; frame < 20; frame++)
        SendSmallChanges(listener);
    for (int frame = 0; frame < 3; frame++)
        SendSmallFull(listener);
    CheckInt(wrong, @"the buffer after seven small full frames with 20 changes-only frames among them", (long long)large,
             (long long)listener.state.writerCapacity);
    SendSmallChanges(listener);
    CheckInt(wrong, @"the buffer after one more changes-only frame", (long long)large, (long long)listener.state.writerCapacity);
    SendSmallFull(listener); // the eighth small full frame
    CheckInt(wrong, @"the buffer after the eighth small full frame", (long long)PLSSmallestBuffer,
             (long long)listener.state.writerCapacity);
    Check(wrong, @"kinds", [NSString stringWithFormat:@"FFFFF%@FFFCF", Repeated(@"C", 20)], listener.kinds);
    Record(@"changes-only frames between small full frames neither count nor restart the count", wrong);
}

static void AnUnknownFramesValueIsRefusedBeforeAnythingIsRegistered(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const int unknown[] = {-1, 3, 7, INT_MAX, INT_MIN};
    for (size_t index = 0; index < sizeof unknown / sizeof unknown[0]; index++) {
        const int frames = unknown[index];
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"frames %d: %@", frames, what];
        };
        PeerlessFakeQuery *query = [PeerlessFakeQuery new];
        NSMutableArray *received = [NSMutableArray array];
        char error[128] = "";
        void *exception = error; // anything but NULL
        void *listener = adame_peerless_listen_query_frames((__bridge void *)query, (__bridge void *)received, CollectFrame,
                                                            CollectError, 0, 0, frames, error, sizeof error, &exception);
        CheckTrue(wrong, row(@"no listener is returned"), listener == NULL);
        CheckTrue(wrong, row(@"no exception is handed over"), exception == NULL);
        Check(wrong, row(@"the reason"), [NSString stringWithFormat:@"Unknown frames %d.", frames], @(error));
        CheckInt(wrong, row(@"listen calls"), 0, query.listens);
        CheckInt(wrong, row(@"callbacks"), 0, (long long)received.count);
        if (listener != NULL)
            adame_peerless_listener_remove(listener, NULL);
    }
    const int known[] = {ADAME_PEERLESS_FRAMES_FULL, ADAME_PEERLESS_FRAMES_CHANGES, ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS};
    for (size_t index = 0; index < sizeof known / sizeof known[0]; index++) {
        PeerlessFakeQuery *query = [PeerlessFakeQuery new];
        NSMutableArray *received = [NSMutableArray array];
        void *listener = adame_peerless_listen_query_frames((__bridge void *)query, (__bridge void *)received, CollectFrame,
                                                            CollectError, 0, 0, known[index], NULL, 0, NULL);
        CheckTrue(wrong, [NSString stringWithFormat:@"frames %d listens", known[index]], listener != NULL && query.listens == 1);
        if (listener != NULL)
            adame_peerless_listener_remove(listener, NULL);
    }
    // The values .NET passes as ints, which are the Android shim's.
    CheckInt(wrong, @"ADAME_PEERLESS_FRAMES_FULL", 0, ADAME_PEERLESS_FRAMES_FULL);
    CheckInt(wrong, @"ADAME_PEERLESS_FRAMES_CHANGES", 1, ADAME_PEERLESS_FRAMES_CHANGES);
    CheckInt(wrong, @"ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS", 2, ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS);
    // What isn't a query is still refused as before, whatever `frames` is.
    char error[128] = "";
    void *listener = adame_peerless_listen_query_frames((__bridge void *)@"not a query", NULL, CollectFrame, CollectError, 0, 0,
                                                        7, error, sizeof error, NULL);
    CheckTrue(wrong, @"not a query: no listener is returned", listener == NULL);
    Check(wrong, @"not a query: the reason", @"Not a FIRQuery, or a callback is missing.", @(error));
    Record(@"an unknown frames value is refused before anything is registered", wrong);
}

// ---- iOS only. ----

// Asking a FIRQuerySnapshot for its documents makes an object for every document of the result, which is the cost a
// changes-only frame exists to avoid. A full frame asks once.
static void TheChangesPathNeverAsksForTheDocumentsArray(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    CheckInt(wrong, @"reads of the documents for a full frame", 1, (long long)listener.lastSnapshot.documentsReads);
    [listener server:@[DocN(@"b", 2, 1)]];
    CheckInt(wrong, @"reads of the documents for a changes-only frame", 0, (long long)listener.lastSnapshot.documentsReads);
    [listener server:@[Gone(@"a"), Doc(@"e", 0), DocN(@"c", 3, 1)]];
    CheckInt(wrong, @"reads of the documents for one that removes, adds and modifies", 0,
             (long long)listener.lastSnapshot.documentsReads);
    // That list was large (three entries carrying two, for a result of four), so the next snapshot is a quiet one: a
    // full frame, which asks for the documents and not for the changes.
    Check(wrong, @"back-off", @"1/1", listener.backOff);
    [listener server:All(2)];
    CheckInt(wrong, @"reads of the documents for a quiet snapshot", 1, (long long)listener.lastSnapshot.documentsReads);
    CheckInt(wrong, @"reads of the changes for a quiet snapshot", 0, (long long)listener.lastSnapshot.documentChangesReads);
    Check(wrong, @"kinds", @"FCCF", listener.kinds);
    Record(@"the changes path never asks for the documents array", wrong);
}

// -[FIRDocumentChange document] makes a new object on every call, so each carried document is asked for once, and a
// removal's never.
static void ACarriedDocumentIsReadOnce(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABCD()];
    [listener server:@[Gone(@"b"), Doc(@"e", 0), DocN(@"c", 3, 1), Doc(@"a", 9)]];
    Check(wrong, @"kinds", @"FC", listener.kinds);
    Check(wrong, @"changes", @"R1>- A->0 M2>2 M1>3", listener.lastChanges);
    NSMutableArray<NSString *> *reads = [NSMutableArray array];
    for (PeerlessFakeChange *change in listener.lastSnapshot.changes)
        [reads addObject:[NSString stringWithFormat:@"%lu", (unsigned long)change.documentReads]];
    Check(wrong, @"reads of each change's document", @"0 1 1 1", [reads componentsJoinedByString:@" "]);
    Record(@"a carried document is read once, and a removed one never", wrong);
}

// The listener keeps the carried documents for the length of the callback only, also when the writer raises on one of
// them: nothing holds a document once its snapshot is gone.
static void CarriedDocumentsAreReleasedAfterTheCallback(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    __weak PeerlessFakeDocument *sent = nil;
    @autoreleasepool {
        PeerlessFakeQuerySnapshot *snapshot = [listener.view apply:@[DocN(@"b", 2, 1)] from:PLSSourceServer];
        sent = snapshot.changes[0].held;
        [listener send:snapshot];
        listener.lastSnapshot = nil;
    }
    Check(wrong, @"kinds", @"FC", listener.kinds);
    CheckTrue(wrong, @"the document of a frame that was sent is released", sent == nil);

    // Two documents changed; the writer writes the first and raises on the second.
    __weak PeerlessFakeDocument *written = nil;
    __weak PeerlessFakeDocument *refused = nil;
    listener.expectErrors = YES;
    @autoreleasepool {
        PeerlessFakeQuerySnapshot *snapshot = [listener.view apply:@[DocN(@"a", 1, 1), TooDeep(@"c", 3)] from:PLSSourceServer];
        written = snapshot.changes[0].held;
        refused = snapshot.changes[1].held;
        CheckTrue(wrong, @"the documents are alive while their snapshot is", written != nil && refused != nil);
        [listener send:snapshot];
        listener.lastSnapshot = nil;
    }
    Check(wrong, @"the error's code", @"-1", [listener.errors componentsJoinedByString:@" "]);
    Check(wrong, @"asked", @"011", listener.asked);
    CheckTrue(wrong, @"the document written before the writer raised is released", written == nil);
    CheckTrue(wrong, @"the document the writer raised on is released", refused == nil);
    Record(@"carried documents are released after the callback, also when the writer raises", wrong);
}

// The entry points that existed before changes mode write what they wrote: version 1.0, two sections, whatever the
// snapshot's change list would allow.
static void ExistingEntryPointsStillWriteVersionOne(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    void (^check)(NSString *, NSArray *, NSString *) = ^(NSString *which, NSArray *received, NSString *header) {
        CheckInt(wrong, [which stringByAppendingString:@": frames"], 2, (long long)received.count);
        for (id frame in received) {
            if (![frame isKindOfClass:[NSData class]]) {
                [wrong addObject:[NSString stringWithFormat:@"%@: %@", which, frame]];
                continue;
            }
            NSData *bytes = frame;
            Check(wrong, [which stringByAppendingString:@": header"], header,
                  SpacedHex([bytes subdataWithRange:NSMakeRange(0, MIN(bytes.length, 8))]));
            Check(wrong, [which stringByAppendingString:@": sections"], @"1 2",
                  [PLSTestFrame frameWithBytes:bytes].sectionIds ?: @"not a frame");
        }
    };

    PeerlessFakeQuery *query = [PeerlessFakeQuery new];
    PLSFakeView *view = [PLSFakeView new];
    NSMutableArray *queryFrames = [NSMutableArray array];
    void *listener = adame_peerless_listen_query((__bridge void *)query, (__bridge void *)queryFrames, CollectFrame,
                                                 CollectError, 0, 0, NULL, 0, NULL);
    if (listener == NULL || query.listener == nil) {
        [wrong addObject:@"adame_peerless_listen_query: listening failed"];
    } else {
        PeerlessFakeQuerySnapshot *first = [view apply:ABC() from:PLSSourceServer];
        PeerlessFakeQuerySnapshot *second = [view apply:@[DocN(@"b", 2, 1)] from:PLSSourceServer];
        query.listener(first, nil);
        query.listener(second, nil); // a changes-only frame, for a listener in changes mode
        adame_peerless_listener_remove(listener, NULL);
        check(@"adame_peerless_listen_query", queryFrames, @"50 4C 53 46 01 00 01 00");
        if (queryFrames.count == 2 && [queryFrames[1] isKindOfClass:[NSData class]])
            CheckBytes(wrong, @"adame_peerless_listen_query: the second frame", FullFrame(second, -1), queryFrames[1]);
        CheckInt(wrong, @"adame_peerless_listen_query: reads of the change list", 0,
                 (long long)(first.documentChangesReads + second.documentChangesReads));
    }

    PeerlessFakeQuery *reference = [PeerlessFakeQuery documentReference];
    NSMutableArray *documentFrames = [NSMutableArray array];
    listener = adame_peerless_listen_document((__bridge void *)reference, (__bridge void *)documentFrames, CollectFrame,
                                              CollectError, 0, 0, NULL, 0, NULL);
    if (listener == NULL || reference.listener == nil) {
        [wrong addObject:@"adame_peerless_listen_document: listening failed"];
    } else {
        reference.listener(Stray(@"a"), nil);
        reference.listener(Stray(@"a"), nil);
        adame_peerless_listener_remove(listener, NULL);
        check(@"adame_peerless_listen_document", documentFrames, @"50 4C 53 46 01 00 02 00");
    }
    Record(@"the existing entry points still write version 1.0", wrong);
}

// fixtures/wire/query-changes.bin once more, this time as a listener sends it: the changes-only frame's layout, and
// the sequence and counts the listener gives it. A base of items/a and items/b; then items/b is removed (old index 1)
// and items/c {n: 1} is added in front (new index 0).
static void QueryChangesThroughTheEncoder(NSString *fixtures) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:@[Doc(@"a", 1), Doc(@"b", 2)]];
    [listener server:@[Gone(@"b"), DocN(@"c", 0, 1)]];
    Check(wrong, @"kinds", @"FC", listener.kinds);
    Check(wrong, @"changes", @"R1>- A->0", listener.lastChanges);
    Check(wrong, @"paths", @"items/c items/a", listener.paths);
    Record(@"a listener sends a full frame and then query-changes", wrong);
    if (listener.frames.count == 2)
        ExpectFixtureBytes(fixtures, @"query-changes", listener.frames[1]);
}

void RunChangesTests(NSString *fixtures) {
    TheHeaderCarriesTheMinorVersionItIsGiven();
    ASequenceIsFourBytesWhateverItsValue();
    AChangesPrefixIsTheSequenceThenThreeCounts();
    AChangesPrefixCountTheDecoderCouldNotReadIsRefusedBeforeAnythingIsWritten();
    AChangesTypeComesFromWhichIndexesItHas();
    AChangeWithNeitherIndexIsRefusedBeforeAnythingIsWritten();
    AnIndexTheDecoderCouldNotReadIsRefusedBeforeAnythingIsWritten();
    WriteQueryChangesWritesTheWholeFrame(fixtures);
    WriteQueryChangesRefusesAFrameADecoderWould();

    TheFirstSnapshotIsSentInFullWithSequenceZero();
    ADocumentChangedInPlaceIsSentAlone();
    ADocumentThatMovesIsTakenOutAndPutBack();
    RemovalsAdditionsAndModificationsInOneSnapshot();
    AFullLimitQueryTradesItsLastDocumentForANewOne();
    ADocumentChangedOutOfALimitIsRemovedWhereItsNewVersionSorts();
    AResultEmptiedByRemovalsIsAChangesFrameAndWhatFollowsItIsFull();
    PendingWritesOnEitherSideAreSentInFull();
    ALocalWriteThatChangesNoDataIsStillSentInFull();
    ASyncStateChangeAloneIsAnEmptyChangesFrame();
    ALargeListIsStillSentAsChanges();
    AStreamOfLargeSnapshotsAsksForTheListLessAndLess();
    AQuietSnapshotIsSentWithoutItsChangeListBeingRead();
    ASmallListEndsTheBackOff();
    AnEmptyChangeListEndsTheBackOff();
    ATimedListenerBacksOffTheSame();
    TheBackOffStandsBeforeTheFrameIsHandedToTheSink();
    LargeIsMoreThanHalfChangedInPlaceOrAListLongerThanWhatItLeaves();
    AListTooLongToSendIsLargeOnlyByItsShareOfTheResult();
    SnapshotsThatCouldNotBeChangesFramesLeaveTheBackOffAlone();
    AnEmptyBaseLeavesTheBackOffAlone();
    ACallbackOffTheMainThreadLeavesTheBackOffAlone();
    AChangeListTheSdkFailsToBuildLeavesTheBackOffAlone();
    AChangeListThatContradictsItsSnapshotIsStillMeasuredWhole();
    ChangesAlwaysNeverGoesQuiet();
    AQuarterThenThreeQuartersThenAllOfAThousand();
    AChangesFrameThatResizesTheResultIsBuiltOnByTheNext();
    MoreChangesThanADecoderAcceptsAreSentInFull();
    AFrameSentOffTheMainThreadIsNoBase();
    AnErrorOrASnapshotThatFailsToEncodeLeavesNoBaseAndEndsTheListener();
    AChangeListTheSdkFailsToBuildIsSentInFull();
    AChangeListThatContradictsItsSnapshotIsSentInFull();
    FullFramesModeIsTodaysBytesWhateverHappens();

    EveryDeliveredFrameIsCountedAndOnlyThose();
    TheStateIsThatOfTheFrameLastDelivered();
    AFullFramesEncoderKeepsNoBaseAndNoCount();
    AChangeListIsLargeWhenItsEntriesAndCarriedDocumentsOutnumberTheResult();
    TheBackOffDoublesFromOneAndStopsAtSixteen();
    SmallChangesFramesDoNotShrinkTheBuffers();
    SmallFullFramesStillShrinkTheBuffersInChangesMode();
    ChangesFramesBetweenSmallFullFramesNeitherCountNorRestartTheCount();
    AnUnknownFramesValueIsRefusedBeforeAnythingIsRegistered();

    TheChangesPathNeverAsksForTheDocumentsArray();
    ACarriedDocumentIsReadOnce();
    CarriedDocumentsAreReleasedAfterTheCallback();
    ExistingEntryPointsStillWriteVersionOne();
    QueryChangesThroughTheEncoder(fixtures);
}
