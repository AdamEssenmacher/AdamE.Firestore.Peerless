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
// the binding. The snapshots are the ones a listener registered with metadata changes is handed, which is how a
// listener in changes mode registers whatever the app asked for: every snapshot of the view, each with both of its
// change lists. Every frame is taken apart and applied, by the rule in docs/wire-format.md, to the result the frames
// before it left, and must give the snapshot's own result; and whether the app is shown a snapshot is held against
// Firestore's own rule, read from the stand-in snapshot, at every callback of every test.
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

static void AChangesPrefixIsTheSequenceTheFlagsThenThreeCounts(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    Check(wrong, @"(0xFFFFFFFF, raised, 128, 0, 1000)", @"FF FF FF FF 00 80 01 00 E8 07",
          Written(^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0xFFFFFFFF flags:0 baseCount:128 newCount:0 changeCount:1000];
    }));
    // The flags are one byte after the sequence, and "not raised" is its lowest bit.
    Check(wrong, @"(2, not raised, 2, 2, 1)", @"02 00 00 00 01 02 02 01", Written(^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:2 flags:AdamEPeerlessChangesFlagNotRaised baseCount:2 newCount:2
                                   changeCount:1];
    }));
    // INT32_MAX is the largest count a decoder reads, as a five-byte varint ending in 07.
    Check(wrong, @"(0, raised, INT32_MAX, INT32_MAX, INT32_MAX)",
          @"00 00 00 00 00 FF FF FF FF 07 FF FF FF FF 07 FF FF FF FF 07", Written(^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0 flags:0 baseCount:INT32_MAX newCount:INT32_MAX changeCount:INT32_MAX];
    }));
    Record(@"a changes prefix is the sequence, the flags, then three counts", wrong);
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
        [writer writeChangesPrefixWithSequence:0 flags:0 baseCount:tooLarge newCount:0 changeCount:0];
    });
    CheckRefused(wrong, @"a result of 2^31", NSRangeException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0 flags:0 baseCount:0 newCount:tooLarge changeCount:0];
    });
    CheckRefused(wrong, @"2^31 changes", NSRangeException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0 flags:0 baseCount:0 newCount:0 changeCount:tooLarge];
    });
    CheckRefused(wrong, @"a base of UINT32_MAX", NSRangeException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeChangesPrefixWithSequence:0 flags:0 baseCount:UINT32_MAX newCount:0 changeCount:0];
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

// A stand-in document at items/<identifier> whose one field is `n`.
static PeerlessFakeDocument *Item(NSString *identifier, id n, BOOL fromCache, BOOL pending) {
    return [PeerlessFakeDocument documentWithPath:[@"items/" stringByAppendingString:identifier] exists:YES
                                        fromCache:fromCache hasPendingWrites:pending data:@{@"n": n}];
}

// `actual` against fixtures/wire/<name>, read here so that the failure shows both.
static void CheckFixture(NSMutableArray<NSString *> *wrong, NSString *fixtures, NSString *name, NSData *actual) {
    NSData *fixture = [NSData dataWithContentsOfFile:[fixtures stringByAppendingPathComponent:name]];
    if (fixture == nil)
        [wrong addObject:[NSString stringWithFormat:@"%@ not found in %@", name, fixtures]];
    else
        Check(wrong, name, SpacedHex(fixture), SpacedHex(actual));
}

// The changes-only frame as the listener will ask for it, from stand-ins for the SDK's change list and documents. The
// first two frames are fixtures/wire/query-changes.bin and query-changes-not-raised.bin (README.md there). Their
// bytes are written out here as well as read from the files, as in GoldenFixtureTest.kt.
static void WriteQueryChangesWritesTheWholeFrame(NSString *fixtures) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    [writer writeHeader:AdamEPeerlessFrameKindDocument]; // what an earlier frame left, which the method must drop

    // items/b removed at old index 1, items/c {n: 1} added at new index 0. The snapshot has pending writes, which
    // are those of a document the frame doesn't carry; the carried one has none, and says so itself.
    PeerlessFakeDocument *added = Item(@"c", @1LL, NO, NO);
    NSArray *changes = @[Removed(1), [PeerlessFakeChange changeFromIndex:NSNotFound toIndex:0 document:added]];
    [writer writeQueryChanges:(id)changes documents:(id)@[added] fromCache:NO hasPendingWrites:YES notRaised:NO
                     sequence:1 baseCount:2 newCount:2];
    NSString *expected = [@[
        @"50 4C 53 46 01 01 03 00",
        @"01 01 00 00 00 02",
        @"02 16 00 00 00 01 07 69 74 65 6D 73 2F 63 01 01 01 6E 03 01 00 00 00 00 00 00 00",
        @"03 0E 00 00 00 01 00 00 00 00 02 02 02 02 02 00 00 00 01",
    ] componentsJoinedByString:@" "];
    Check(wrong, @"the fixture's frame", expected, SpacedHex(Content(writer)));
    CheckFixture(wrong, fixtures, @"query-changes.bin", Content(writer));

    // The next frame of the same listener: the app wrote the double 1.0 over items/c's integer 1. Firestore calls
    // the two equal, so a listener registered without metadata changes isn't shown the snapshot, but the document
    // was replaced where it is, and the frame carries it, pending, with the flag that says to show nobody.
    PeerlessFakeDocument *written = Item(@"c", @1.0, NO, YES);
    changes = @[[PeerlessFakeChange changeFromIndex:0 toIndex:0 document:written]];
    [writer writeQueryChanges:(id)changes documents:(id)@[written] fromCache:NO hasPendingWrites:YES notRaised:YES
                     sequence:2 baseCount:2 newCount:2];
    expected = [@[
        @"50 4C 53 46 01 01 03 00",
        @"01 01 00 00 00 02",
        @"02 16 00 00 00 01 07 69 74 65 6D 73 2F 63 05 01 01 6E 04 00 00 00 00 00 00 F0 3F",
        @"03 0B 00 00 00 02 00 00 00 01 02 02 01 01 01 01",
    ] componentsJoinedByString:@" "];
    Check(wrong, @"the not-raised fixture's frame", expected, SpacedHex(Content(writer)));
    CheckFixture(wrong, fixtures, @"query-changes-not-raised.bin", Content(writer));

    // A document modified and moved, from 2 to 0, in a result from cache with nothing pending. The frame's own flags
    // are the snapshot's; the document's flags are its own.
    PeerlessFakeDocument *moved = Item(@"d", @2LL, YES, NO);
    changes = @[[PeerlessFakeChange changeFromIndex:2 toIndex:0 document:moved]];
    [writer writeQueryChanges:(id)changes documents:(id)@[moved] fromCache:YES hasPendingWrites:NO notRaised:NO
                     sequence:0x80000001 baseCount:3 newCount:3];
    expected = [@[
        @"50 4C 53 46 01 01 03 00",
        @"01 01 00 00 00 01",
        @"02 16 00 00 00 01 07 69 74 65 6D 73 2F 64 03 01 01 6E 03 02 00 00 00 00 00 00 00",
        @"03 0B 00 00 00 01 00 00 80 00 03 03 01 01 03 01",
    ] componentsJoinedByString:@" "];
    Check(wrong, @"a document modified and moved", expected, SpacedHex(Content(writer)));

    // No changes at all, which is how a sync state change alone is sent to an app that asked for metadata changes:
    // both sections are there, and empty.
    [writer writeQueryChanges:(id)@[] documents:(id)@[] fromCache:NO hasPendingWrites:NO notRaised:NO sequence:7
                    baseCount:3 newCount:3];
    expected = [@[
        @"50 4C 53 46 01 01 03 00",
        @"01 01 00 00 00 00",
        @"02 01 00 00 00 00",
        @"03 08 00 00 00 07 00 00 00 00 03 03 00",
    ] componentsJoinedByString:@" "];
    Check(wrong, @"an empty change list", expected, SpacedHex(Content(writer)));
    Record(@"-writeQueryChanges: writes the whole changes-only frame, the two fixtures among them", wrong);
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
        [writer writeQueryChanges:(id)added documents:(id)@[] fromCache:NO hasPendingWrites:NO notRaised:NO sequence:1 baseCount:0 newCount:1];
    });
    CheckRefused(wrong, @"a document for a removal", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)@[Removed(0)] documents:(id)@[document] fromCache:NO hasPendingWrites:NO notRaised:NO sequence:1 baseCount:1 newCount:0];
    });
    CheckRefused(wrong, @"a base past INT32_MAX", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)@[] documents:(id)@[] fromCache:NO hasPendingWrites:NO notRaised:NO sequence:1 baseCount:0x80000000 newCount:1];
    });
    CheckRefused(wrong, @"a result past INT32_MAX", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)@[] documents:(id)@[] fromCache:NO hasPendingWrites:NO notRaised:NO sequence:1 baseCount:1 newCount:0x80000000];
    });
    // What the one-change block refuses, behind a change the frame could hold: found before the reset too, and
    // raised as this method's own exception.
    NSArray *neither = @[Removed(0), [PeerlessFakeChange changeFromIndex:NSNotFound toIndex:NSNotFound document:nil]];
    CheckRefused(wrong, @"a change with neither index", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)neither documents:(id)@[] fromCache:NO hasPendingWrites:NO notRaised:NO sequence:1 baseCount:1 newCount:0];
    });
    NSArray *oldTooLarge = @[Removed(0), Removed((NSUInteger)INT32_MAX)];
    CheckRefused(wrong, @"an old index of INT32_MAX", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)oldTooLarge documents:(id)@[] fromCache:NO hasPendingWrites:NO notRaised:NO sequence:1 baseCount:2 newCount:0];
    });
    NSArray *newTooLarge = @[Removed(0), [PeerlessFakeChange changeFromIndex:NSNotFound toIndex:(NSUInteger)INT32_MAX
                                                                     document:document]];
    CheckRefused(wrong, @"a new index of INT32_MAX", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *writer) {
        [writer writeQueryChanges:(id)newTooLarge documents:(id)@[document] fromCache:NO hasPendingWrites:NO notRaised:NO sequence:1 baseCount:1 newCount:1];
    });
    // The last index a frame holds is still written.
    NSArray *lastIndex = @[Removed((NSUInteger)INT32_MAX - 1)];
    AdamEPeerlessFrameWriter *holding = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    NSString *lastRaised = Raised(^{
        [holding writeQueryChanges:(id)lastIndex documents:(id)@[] fromCache:NO hasPendingWrites:NO notRaised:NO sequence:1 baseCount:INT32_MAX
                          newCount:INT32_MAX - 1];
    });
    if (lastRaised != nil)
        [wrong addObject:[NSString stringWithFormat:@"an old index of INT32_MAX - 1: raised %@", lastRaised]];
    else
        Check(wrong, @"an old index of INT32_MAX - 1, the changes section",
              @"03 17 00 00 00 01 00 00 00 00 FF FF FF FF 07 FE FF FF FF 07 01 02 FF FF FF FF 07 00",
              SpacedHex([Content(holding) subdataWithRange:NSMakeRange(20, 28)]));

    // Removals of the first document, again and again: 1,024 of them are the most a frame holds.
    NSMutableArray *removals = [NSMutableArray array];
    for (NSUInteger index = 0; index < AdamEPeerlessMaxStructuralChanges; index++)
        [removals addObject:Removed(0)];
    AdamEPeerlessFrameWriter *writer = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    NSString *raised = Raised(^{
        [writer writeQueryChanges:(id)removals documents:(id)@[] fromCache:NO hasPendingWrites:NO notRaised:NO sequence:1
                        baseCount:(uint32_t)AdamEPeerlessMaxStructuralChanges newCount:0];
    });
    // Header 8, metadata 6, no documents 6, then the changes section: 5, a prefix of 4 + 1 + 2 + 1 + 2, and 3 a removal.
    const size_t expectedLength = 8 + 6 + 6 + 5 + 10 + 3 * AdamEPeerlessMaxStructuralChanges;
    if (raised != nil || writer.length != expectedLength)
        [wrong addObject:[NSString stringWithFormat:@"1,024 removals: raised %@, length %zu, expected %zu",
                                                    raised ?: @"nothing", writer.length, expectedLength]];
    else
        Check(wrong, @"1,024 removals, the changes section's start",
              @"03 0A 0C 00 00 01 00 00 00 00 80 08 00 80 08 02 01 00",
              SpacedHex([Content(writer) subdataWithRange:NSMakeRange(20, 18)]));
    [removals addObject:Removed(0)];
    CheckRefused(wrong, @"1,025 removals", NSInternalInconsistencyException, ^(AdamEPeerlessFrameWriter *refusing) {
        [refusing writeQueryChanges:(id)removals documents:(id)@[] fromCache:NO hasPendingWrites:NO notRaised:NO
                           sequence:1 baseCount:(uint32_t)AdamEPeerlessMaxStructuralChanges + 1 newCount:0];
    });

    // What a decoder limits is the changes that make it shift its list: a removal, an addition, and a modification
    // that moves its document. 1,024 of those are held with any number of documents replaced where they are.
    NSMutableArray *mixed = [NSMutableArray array];
    NSMutableArray *carried = [NSMutableArray array];
    void (^add)(NSUInteger, NSUInteger) = ^(NSUInteger oldIndex, NSUInteger newIndex) {
        PeerlessFakeDocument *held = newIndex == NSNotFound ? nil : document;
        [mixed addObject:[PeerlessFakeChange changeFromIndex:oldIndex toIndex:newIndex document:held]];
        if (held != nil)
            [carried addObject:held];
    };
    const NSUInteger third = 341; // 341 removals, 341 additions and 342 moves are 1,024
    for (NSUInteger index = 0; index < third; index++)
        add(0, NSNotFound);
    for (NSUInteger index = 0; index < third; index++)
        add(NSNotFound, 0);
    for (NSUInteger index = 0; index < AdamEPeerlessMaxStructuralChanges - 2 * third; index++)
        add(1, 0);
    for (NSUInteger index = 0; index < 2000; index++)
        add(index, index);
    const uint32_t size = 2000;
    AdamEPeerlessFrameWriter *holdingMixed = [[AdamEPeerlessFrameWriter alloc] initWithCapacity:64];
    raised = Raised(^{
        [holdingMixed writeQueryChanges:(id)mixed documents:(id)carried fromCache:NO hasPendingWrites:NO notRaised:NO
                               sequence:1 baseCount:size newCount:size];
    });
    // After the header, the metadata and the documents (a two-byte count and 21 bytes each) comes the prefix, whose
    // change count is all 3,024 of them, the varint D0 17.
    const NSUInteger prefix = 8 + 6 + 5 + 2 + 21 * carried.count + 5;
    if (raised != nil || holdingMixed.length < prefix + 11)
        [wrong addObject:[NSString stringWithFormat:@"1,024 structural changes and 2,000 in place: raised %@, length %zu",
                                                    raised ?: @"nothing", holdingMixed.length]];
    else
        Check(wrong, @"1,024 structural changes and 2,000 in place, the prefix", @"01 00 00 00 00 D0 0F D0 0F D0 17",
              SpacedHex([Content(holdingMixed) subdataWithRange:NSMakeRange(prefix, 11)]));
    // One more move is one too many, though the frame would hold fewer changes than the one above if the 2,000 went.
    add(1, 0);
    CheckRefused(wrong, @"1,025 structural changes of three kinds", NSInternalInconsistencyException,
                 ^(AdamEPeerlessFrameWriter *refusing) {
        [refusing writeQueryChanges:(id)mixed documents:(id)carried fromCache:NO hasPendingWrites:NO notRaised:NO
                           sequence:1 baseCount:size newCount:size];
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

// A document whose `n` is a double. Firestore on iOS calls it equal to the integer of the same value, and so does
// this file's view, since NSNumber does.
static PLSDoc *DocReal(NSString *identifier, long long rank, double n) {
    return DocWith(identifier, rank, @{@"n": @(n)});
}

static PLSDoc *PendingReal(NSString *identifier, long long rank, double n) {
    PLSDoc *document = DocReal(identifier, rank, n);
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
// and removed where that version sorts. Each change's indexes are found by replaying the list over the old result:
// take the document out at its old index, then put it in and see where it lands.
//
// A document whose data is equal to the one the view has is the same document to the SDK, whatever version the
// server gave it, and the view keeps the object it has. Unless its pending state changed: then the view replaces it
// by the new one, whose data may differ in what the comparison leaves out, and that is a change only in the list
// with metadata changes, where it is a modification that leaves the document where it is. The list without metadata
// changes is the same list without those. A snapshot is made for every call, as the SDK makes one for a listener
// registered with metadata changes whenever a document or the sync state changed; a test doesn't feed it anything
// else.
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
    NSSet<NSString *> *wasMutated = [_mutated copy];
    NSMutableSet<NSString *> *flipped = [NSMutableSet set]; // replaced for their pending state alone
    for (PLSDoc *document in documents) {
        if (document.gone) {
            [after removeObjectForKey:document.identifier];
            [_mutated removeObject:document.identifier];
            continue;
        }
        PLSDoc *old = before[document.identifier];
        BOOL same = old != nil && old.rank == document.rank && [old.data isEqual:document.data];
        BOOL flips = same && [wasMutated containsObject:document.identifier] != document.pending;
        after[document.identifier] = same && !flips ? old : document;
        if (flips)
            [flipped addObject:document.identifier];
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
    // The two lists share no object, as the SDK builds each of them anew.
    NSMutableArray<PeerlessFakeChange *> *changes = [NSMutableArray array];
    NSMutableArray<PeerlessFakeChange *> *withoutMetadata = [NSMutableArray array];
    void (^list)(NSUInteger, NSUInteger, PLSDoc *, BOOL) = ^(NSUInteger from, NSUInteger to, PLSDoc *carried,
                                                             BOOL metadataOnly) {
        [changes addObject:[PeerlessFakeChange changeFromIndex:from toIndex:to document:[self document:carried]]];
        if (!metadataOnly)
            [withoutMetadata addObject:[PeerlessFakeChange changeFromIndex:from toIndex:to
                                                                  document:[self document:carried]]];
    };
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
        list(index, NSNotFound, removal[1], NO);
    }
    for (PLSDoc *document in result) {
        if (before[document.identifier] == nil)
            list(NSNotFound, put(document), document, NO);
    }
    for (PLSDoc *document in result) {
        PLSDoc *old = before[document.identifier];
        if (old == nil || old == document)
            continue;
        NSUInteger index = [working indexOfObjectIdenticalTo:old];
        [working removeObjectAtIndex:index];
        list(index, put(document), document, [flipped containsObject:document.identifier]);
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
    snapshot.changesWithoutMetadata = withoutMetadata;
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

// One document as a decoder would hold it after a frame: its path, its field `n` (and whether that is a double, which
// these tests only make of whole numbers) and its flags (0x01 exists, 0x02 from cache, 0x04 pending).
@interface PLSHeld : NSObject
@property(nonatomic, copy) NSString *path;
@property(nonatomic) long long n;
@property(nonatomic) BOOL real;
@property(nonatomic) uint8_t flags;
@end

@implementation PLSHeld
@end

static NSString *DescribedOne(NSString *path, long long n, BOOL real, uint8_t flags) {
    return [NSString stringWithFormat:@"%@=%lld%@%@%@%@", path, n, real ? @".0" : @"", flags & 0x01 ? @"" : @"(missing)",
                                      flags & 0x02 ? @"c" : @"", flags & 0x04 ? @"p" : @""];
}

// A result as "items/a=1 items/b=2.0c": each document's path and `n` (with .0 if it is a double), then c if it is from
// cache and p if it is pending.
static NSString *Described(NSArray<PLSHeld *> *documents) {
    NSMutableArray<NSString *> *parts = [NSMutableArray arrayWithCapacity:documents.count];
    for (PLSHeld *document in documents)
        [parts addObject:DescribedOne(document.path, document.n, document.real, document.flags)];
    return [parts componentsJoinedByString:@" "];
}

static uint8_t FlagsOf(PeerlessFakeDocument *document) {
    return (document.exists ? 0x01 : 0) | (document.metadata.isFromCache ? 0x02 : 0)
        | (document.metadata.hasPendingWrites ? 0x04 : 0);
}

// The same for the stand-in documents a snapshot or a change list holds.
static NSString *DescribedDocuments(NSArray<PeerlessFakeDocument *> *documents) {
    NSMutableArray<NSString *> *parts = [NSMutableArray arrayWithCapacity:documents.count];
    for (PeerlessFakeDocument *document in documents) {
        NSNumber *n = document.data[@"n"];
        BOOL real = [n isKindOfClass:[NSNumber class]] && strcmp(n.objCType, @encode(double)) == 0;
        [parts addObject:DescribedOne(document.reference.path, n.longLongValue, real, FlagsOf(document))];
    }
    return [parts componentsJoinedByString:@" "];
}

static NSString *Paths(NSArray<PLSHeld *> *documents) {
    return [[documents valueForKey:@"path"] componentsJoinedByString:@" "];
}

// The documents of a section 2 whose documents each have the one field `n`, an integer or a double. Nil for anything
// else.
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
            if (ReadVarint(&reader) != 1 || ![ReadString(&reader) isEqualToString:@"n"])
                return nil;
            uint8_t tag = ReadByte(&reader); // 3 an integer, 4 a double: eight bytes either way
            if (tag != 3 && tag != 4)
                return nil;
            uint64_t n = ReadInt(&reader);
            n |= (uint64_t)ReadInt(&reader) << 32;
            double value;
            memcpy(&value, &n, sizeof value);
            document.real = tag == 4;
            document.n = tag == 4 ? (long long)value : (long long)n;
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
    return [NSString stringWithFormat:@"base valid %d, of %u documents; seen %d, pending %d, from cache %d; sent %u; "
                                      @"back-off %d/%d", state.baseValid, state.baseCount, state.seenFirst,
                                      state.prevPending, state.prevFromCache, state.sent, state.quiet, state.backoff];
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
/// One letter for each callback that didn't end in an error: F a full frame, C a changes-only frame, N a changes-only
/// frame that says the app isn't shown its snapshot, and - for a callback that sent nothing.
@property(nonatomic, readonly) NSMutableString *kinds;
/// One character for each callback, for what the shim asked the snapshot: 0 for neither change list, 1 for the list
/// with metadata changes (the one a frame is built from), w for the one without (which only says whether the app is
/// shown the snapshot), b for both.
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
/// The same result with each document's `n` and flags, as "items/a=1 items/b=2.0p".
@property(nonatomic, readonly) NSString *result;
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
    BOOL _metadata; // the app asked for metadata changes
    BOOL _timed;
    BOOL _ended; // the listener reported an error or was removed: it sends nothing more
    NSMutableArray<PLSHeld *> *_held;
}

// `entry` 0 listens through adame_peerless_listen_query_frames, and 1 through adame_peerless_listen_query, which has
// no `frames` and always sends full frames. `metadata` is what the app asked for.
- (instancetype)initWithFrames:(int)frames metadata:(BOOL)metadata limit:(NSUInteger)limit timed:(BOOL)timed
                         entry:(int)entry wrong:(NSMutableArray<NSString *> *)wrong {
    if ((self = [super init])) {
        _wrong = wrong;
        _mode = frames;
        _metadata = metadata;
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
                                          TestListenerError, timed, metadata, error, sizeof error, &exception)
            : adame_peerless_listen_query_frames((__bridge void *)_query, (__bridge void *)self, TestListenerFrame,
                                                 TestListenerError, timed, metadata, frames, error, sizeof error,
                                                 &exception);
        if (_handle == NULL || exception != NULL || _query.listens != 1 || _query.listener == nil)
            [wrong addObject:[NSString stringWithFormat:@"listening failed: %s", error]];
        // A listener of full frames is registered as the app asked; one in changes mode always with metadata changes.
        BOOL registered = frames == ADAME_PEERLESS_FRAMES_FULL ? metadata : YES;
        if (_query.includedMetadataChanges != registered)
            [wrong addObject:[NSString stringWithFormat:@"registered %@ metadata changes, in frames mode %d for an app "
                              @"that asked %@", _query.includedMetadataChanges ? @"with" : @"without", frames,
                              metadata ? @"for them" : @"for none"]];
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

- (NSString *)result {
    return Described(_held);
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

// Whether the callback sent a frame. One that didn't either reported one error, or came after the listener had ended,
// or was handed a snapshot the app isn't shown and sent nothing for it, which is noted in `kinds`.
- (BOOL)deliver:(PeerlessFakeQuerySnapshot *)snapshot {
    NSUInteger framesBefore = _frames.count, errorsBefore = _errors.count;
    [self call:snapshot error:nil];
    NSUInteger with = snapshot.documentChangesReads, without = snapshot.changesWithoutMetadataReads;
    [_asked appendString:with > 0 ? (without > 0 ? @"b" : @"1") : (without > 0 ? @"w" : @"0")];
    // Each list costs Firestore the whole list again, and the snapshot keeps only the last one it built.
    if (with > 1 || without > 1)
        [_wrong addObject:[NSString stringWithFormat:@"callback %lu asked for its change list with metadata changes %lu "
                           @"times and for the one without %lu times", (unsigned long)_asked.length - 1,
                           (unsigned long)with, (unsigned long)without]];
    self.lastSnapshot = snapshot;
    if (_frames.count == framesBefore) {
        if (_errors.count == errorsBefore + 1 && !_ended) {
            _ended = YES;
        } else if (_errors.count != errorsBefore) {
            [_wrong addObject:[NSString stringWithFormat:@"callback %lu sent no frame and reported %lu errors",
                               (unsigned long)_asked.length - 1, (unsigned long)(_errors.count - errorsBefore)]];
        } else if (!_ended) {
            [_kinds appendString:@"-"];
            _lastChanges = @"";
            _lastCarried = @"";
            _lastChangeCount = 0;
            _lastCarriedCount = 0;
            // Only a listener in changes mode is handed snapshots the app didn't ask for.
            if (_mode == ADAME_PEERLESS_FRAMES_FULL)
                [_wrong addObject:[NSString stringWithFormat:@"callback %lu of a listener of full frames sent nothing",
                                                             (unsigned long)_asked.length - 1]];
        }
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
    NSData *bytes = _frames.lastObject;
    PLSTestFrame *frame = [PLSTestFrame frameWithBytes:bytes];
    NSData *changes = frame.sections[@3];
    BOOL notRaised = changes.length > 4 && (((const uint8_t *)changes.bytes)[4] & AdamEPeerlessChangesFlagNotRaised) != 0;
    [_kinds appendString:frame.kind == AdamEPeerlessFrameKindQuery ? @"F"
                       : frame.kind != AdamEPeerlessFrameKindQueryChanges ? @"?" : notRaised ? @"N" : @"C"];
}

// Firestore's own rule for which snapshots the app is shown, read from the stand-in: a listener that asked for
// metadata changes is shown every one, and any other its first, and after it each snapshot whose change list without
// metadata changes isn't empty. (A list Firestore can't build shows the snapshot.) Read without counting a call.
- (BOOL)shows:(PeerlessFakeQuerySnapshot *)snapshot first:(BOOL)first {
    if (_metadata || first || _mode == ADAME_PEERLESS_FRAMES_FULL)
        return YES;
    if (snapshot.changesFailure != nil || snapshot.changesWithoutMetadataFailure != nil)
        return YES;
    return (snapshot.changesWithoutMetadata ?: snapshot.changes).count > 0;
}

- (void)send:(PeerlessFakeQuerySnapshot *)snapshot {
    BOOL first = _asked.length == 0;
    NSUInteger kindsBefore = _kinds.length;
    if ([self deliver:snapshot])
        [self check:_frames.lastObject of:snapshot];
    if (_kinds.length != kindsBefore + 1)
        return; // an error, or a listener that had ended
    // A snapshot made by hand with neither list says nothing about what Firestore would have done with it.
    if (snapshot.changes == nil && snapshot.changesWithoutMetadata == nil && snapshot.changesFailure == nil)
        return;
    unichar kind = [_kinds characterAtIndex:kindsBefore];
    BOOL shown = kind == 'F' || kind == 'C', shows = [self shows:snapshot first:first];
    if (shown != shows)
        [_wrong addObject:[NSString stringWithFormat:@"callback %lu: the app is %@ a snapshot Firestore would %@ (%C)",
                           (unsigned long)_asked.length - 1, shown ? @"shown" : @"not shown",
                           shows ? @"have raised to it" : @"not have raised to it", kind]];
}

// The frame a callback sent, against its snapshot and the result the frames before it left.
- (void)check:(NSData *)bytes of:(PeerlessFakeQuerySnapshot *)snapshot {
    NSUInteger sequence = _frames.count - 1; // a frame's sequence is the number of frames before it
    NSString *where = [NSString stringWithFormat:@"frame %lu", (unsigned long)sequence];
    NSString *(^row)(NSString *) = ^(NSString *what) {
        return [NSString stringWithFormat:@"%@, %@", where, what];
    };
    BOOL fromCache = snapshot.metadata.isFromCache, pending = snapshot.metadata.hasPendingWrites;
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

    if (frame.kind != AdamEPeerlessFrameKindQueryChanges || _mode == ADAME_PEERLESS_FRAMES_FULL) {
        [_kinds appendString:frame.kind == AdamEPeerlessFrameKindQueryChanges ? @"C" : @"?"];
        [_wrong addObject:row([NSString stringWithFormat:@"kind %d", frame.kind])];
        return;
    }
    // Section 3: where the frame stands, whether the app is shown it, and the changes.
    PLSReader reader = ReaderOf(frame.sections[@3] ?: [NSData data]);
    uint32_t frameSequence = ReadInt(&reader);
    uint8_t flags = ReadByte(&reader);
    BOOL notRaised = (flags & AdamEPeerlessChangesFlagNotRaised) != 0;
    [_kinds appendString:notRaised ? @"N" : @"C"];
    CheckInt(_wrong, row(@"minor version"), AdamEPeerlessMinorChanges, frame.minor);
    Check(_wrong, row(@"sections"), @"1 2 3", frame.sectionIds);
    // The snapshot's own metadata, pending writes included.
    const uint8_t metadata = (fromCache ? 0x01 : 0x00) | (pending ? 0x02 : 0x00);
    CheckBytes(_wrong, row(@"metadata"), [NSData dataWithBytes:&metadata length:1], frame.sections[@1] ?: [NSData data]);
    CheckInt(_wrong, row(@"sequence"), (long long)sequence, frameSequence);
    CheckTrue(_wrong, row([NSString stringWithFormat:@"flags %d, of which a decoder knows only bit 0", flags]),
              (flags & ~AdamEPeerlessChangesFlagNotRaised) == 0);
    NSUInteger baseCount = ReadVarint(&reader), newCount = ReadVarint(&reader), changeCount = ReadVarint(&reader);
    CheckInt(_wrong, row(@"base count"), (long long)_held.count, (long long)baseCount);
    CheckInt(_wrong, row(@"new count"), (long long)snapshot.held.count, (long long)newCount);
    // A frame the app isn't shown is worth sending only for a list that isn't long for its result, and has something
    // to say.
    if (notRaised)
        CheckTrue(_wrong, row([NSString stringWithFormat:@"a frame the app isn't shown with %lu changes",
                                                         (unsigned long)changeCount]),
                  changeCount >= 1 && changeCount <= MAX((NSUInteger)32, newCount / 4));
    NSMutableArray<NSString *> *listed = [NSMutableArray array];
    NSMutableArray<NSArray<NSNumber *> *> *changes = [NSMutableArray array];
    NSUInteger structural = 0;
    for (NSUInteger index = 0; index < changeCount && !reader.failed; index++) {
        uint8_t type = ReadByte(&reader);
        uint32_t from = ReadVarint(&reader), to = ReadVarint(&reader);
        NSUInteger oldIndex = from == 0 ? NSNotFound : from - 1, newIndex = to == 0 ? NSNotFound : to - 1;
        if (oldIndex != newIndex)
            structural++;
        [listed addObject:DescribedChange(type, oldIndex, newIndex)];
        [changes addObject:@[@(type), @(oldIndex), @(newIndex)]];
    }
    if (reader.failed || reader.position != reader.length) {
        [_wrong addObject:row(@"a changes section that isn't exactly its changes")];
        return;
    }
    CheckTrue(_wrong, row(@"more structural changes than a decoder accepts"),
              structural <= AdamEPeerlessMaxStructuralChanges);

    // The frame's changes are the snapshot's with metadata changes, and the documents it carries are those changes'
    // documents, in order, each with its own flags: its own pending writes, and the snapshot's isFromCache.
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
    const uint8_t cacheFlag = fromCache ? 0x02 : 0;
    for (PLSHeld *document in carried)
        CheckTrue(_wrong, row([NSString stringWithFormat:@"%@ carried with flags %d", document.path, document.flags]),
                  (document.flags & 0x03) == (0x01 | cacheFlag) && (pending || !(document.flags & 0x04)));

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
    // The frame's isFromCache stands for every document of the result, the ones it didn't carry included. Those
    // keep the pending writes they had: a document whose pending state changed is one the frame has to carry. And
    // the frame says the snapshot has pending writes exactly when a document of the result does, or a decoder
    // refuses it.
    BOOL anyPending = NO;
    for (PLSHeld *document in work) {
        document.flags = (uint8_t)((document.flags & ~0x02) | cacheFlag);
        anyPending = anyPending || (document.flags & 0x04) != 0;
    }
    CheckTrue(_wrong, row(@"pending writes in the metadata but in no document, or the other way round"),
              anyPending == pending);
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

// For an app that asked for no metadata changes, which is what most apps do and where the shim has the most to decide.
static PLSTestListener *ListenWith(int frames, NSUInteger limit, BOOL timed, NSMutableArray<NSString *> *wrong) {
    return [[PLSTestListener alloc] initWithFrames:frames metadata:NO limit:limit timed:timed entry:0 wrong:wrong];
}

static PLSTestListener *Listen(int frames, NSMutableArray<NSString *> *wrong) {
    return ListenWith(frames, 0, NO, wrong);
}

// For an app that asked for metadata changes, and so is shown every snapshot.
static PLSTestListener *ListenWithMetadata(int frames, NSMutableArray<NSString *> *wrong) {
    return [[PLSTestListener alloc] initWithFrames:frames metadata:YES limit:0 timed:NO entry:0 wrong:wrong];
}

// Through adame_peerless_listen_query, the entry point every released binding calls and the macOS library still does.
static PLSTestListener *ListenThroughTheOldEntryPoint(BOOL metadata, NSMutableArray<NSString *> *wrong) {
    return [[PLSTestListener alloc] initWithFrames:ADAME_PEERLESS_FRAMES_FULL metadata:metadata limit:0 timed:NO entry:1
                                             wrong:wrong];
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

static void AResultEmptiedByRemovalsIsSentInFullAndSoIsWhatFollowsIt(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:@[Doc(@"a", 1), Doc(@"b", 2)]];
    // An emptied result is a full frame with nothing in it, so the list of its removals isn't asked for, in any mode.
    [listener server:@[Gone(@"a"), Gone(@"b")]];
    Check(wrong, @"kinds", @"FF", listener.kinds);
    Check(wrong, @"paths", @"", listener.paths);
    // Against an empty base the SDK lists every document as added; that is sent as the full frame it amounts to, in
    // every mode, and without asking for the list.
    [listener server:@[Doc(@"c", 3)]];
    Check(wrong, @"kinds after the empty result", @"FFF", listener.kinds);
    Check(wrong, @"asked", @"000", listener.asked);
    // Which is a base like any other.
    [listener server:@[DocN(@"c", 3, 1)]];
    Check(wrong, @"kinds after the next change", @"FFFC", listener.kinds);
    Check(wrong, @"asked, to the end", @"0001", listener.asked);
    Record(@"a result emptied by removals is sent in full without asking, and so is what follows it", wrong);
}

// A local write and the server's acknowledgement of it are changes-only frames like any other. The frame of the write
// says its snapshot has pending writes and carries the document with its own; the acknowledgement changes only that
// document's pending state, which a listener registered without metadata changes isn't raised for, so the app isn't
// shown it. But the document was replaced, and the frame carries it for .NET to put in the result it keeps.
static void ALocalWriteAndItsAcknowledgementAreChangesOnlyFrames(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    [listener server:@[DocN(@"a", 1, 1)]];
    [listener local:@[Pending(@"c", 3, 7)]];
    CheckTrue(wrong, @"the local write's snapshot has pending writes", listener.lastSnapshot.metadata.hasPendingWrites);
    Check(wrong, @"kinds after the local write", @"FCC", listener.kinds);
    Check(wrong, @"the result after the local write", @"items/a=1 items/b=0 items/c=7p", listener.result);
    [listener server:@[DocN(@"c", 3, 7)]];
    CheckTrue(wrong, @"the acknowledgement has no pending writes", !listener.lastSnapshot.metadata.hasPendingWrites);
    CheckInt(wrong, @"the acknowledgement's list without metadata changes", 0,
             (long long)listener.lastSnapshot.changesWithoutMetadata.count);
    Check(wrong, @"kinds after the acknowledgement", @"FCCN", listener.kinds);
    Check(wrong, @"the acknowledgement's changes", @"M2>2", listener.lastChanges);
    Check(wrong, @"the result after the acknowledgement", @"items/a=1 items/b=0 items/c=7", listener.result);
    CheckInt(wrong, @"reads of the documents for a frame the app isn't shown", 0,
             (long long)listener.lastSnapshot.documentsReads);
    [listener server:@[DocN(@"b", 2, 1)]];
    Check(wrong, @"kinds", @"FCCNC", listener.kinds);
    // The write and its acknowledgement are each asked about twice: for what was replaced, and for whether the app
    // is shown it, which with a write pending on either side only Firestore's own comparison can say.
    Check(wrong, @"asked", @"01bb1", listener.asked);
    Record(@"a local write and its acknowledgement are changes-only frames", wrong);
}

// The snapshot has pending writes, yet the SDK's change list without metadata changes is empty: it leaves out a
// document whose data is the same and only its pending state changed. The app isn't shown such a snapshot, but the
// view replaced the document, so the frame goes to .NET with the flag that says to call nobody. Here the view plays
// the SDK; what the SDK really raises is a device case.
static void ALocalWriteThatChangesNoDataIsSentAndNotShown(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    void (^script)(PLSTestListener *) = ^(PLSTestListener *listener) {
        [listener server:ABC()];
        [listener local:@[Pending(@"c", 3, 0)]];
        CheckTrue(wrong, @"the local write's snapshot has pending writes", listener.lastSnapshot.metadata.hasPendingWrites);
        CheckInt(wrong, @"the local write's list without metadata changes", 0,
                 (long long)listener.lastSnapshot.changesWithoutMetadata.count);
        CheckInt(wrong, @"the local write's list with them", 1, (long long)listener.lastSnapshot.changes.count);
        Check(wrong, @"what the local write's frame carries", @"items/c", listener.lastCarried);
        Check(wrong, @"the result after the local write", @"items/a=0 items/b=0 items/c=0p", listener.result);
        // And its acknowledgement: the same document, replaced again.
        [listener server:@[Doc(@"c", 3)]];
        CheckTrue(wrong, @"the acknowledgement has no pending writes", !listener.lastSnapshot.metadata.hasPendingWrites);
        CheckInt(wrong, @"the acknowledgement's list without metadata changes", 0,
                 (long long)listener.lastSnapshot.changesWithoutMetadata.count);
        Check(wrong, @"the result after the acknowledgement", @"items/a=0 items/b=0 items/c=0", listener.result);
        [listener server:@[DocN(@"a", 1, 1)]];
    };
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    script(listener);
    Check(wrong, @"kinds", @"FNNC", listener.kinds);
    Check(wrong, @"asked", @"0bb1", listener.asked);
    // An app that asked for metadata changes is shown all four, and nothing has to be asked twice.
    PLSTestListener *shown = ListenWithMetadata(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    script(shown);
    Check(wrong, @"kinds, for an app that asked for metadata changes", @"FCCC", shown.kinds);
    Check(wrong, @"asked, for an app that asked for metadata changes", @"0111", shown.asked);
    Record(@"a local write that changes no data is sent to .NET and not shown to the app", wrong);
}

// The result moves from cache to server without any document changing. An app that asked for metadata changes is
// shown that: no changes, no documents, and the decoder gives every document the frame's metadata. An app that
// didn't is not, and nothing is sent: no document was replaced, so the base stands, and the next frame's metadata
// says where the result comes from.
static void ASyncStateChangeAloneIsAnEmptyChangesFrameOrNothing(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *shown = ListenWithMetadata(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [shown cache:@[Doc(@"a", 1), Doc(@"b", 2)]];
    CheckTrue(wrong, @"the first snapshot is from cache", shown.lastSnapshot.metadata.isFromCache);
    [shown server:@[]];
    CheckTrue(wrong, @"the second is not", !shown.lastSnapshot.metadata.isFromCache);
    Check(wrong, @"kinds", @"FC", shown.kinds);
    Check(wrong, @"changes", @"", shown.lastChanges);
    Check(wrong, @"carried", @"", shown.lastCarried);
    Check(wrong, @"the result", @"items/a=0 items/b=0", shown.result);

    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener cache:@[Doc(@"a", 1), Doc(@"b", 2)]];
    [listener server:@[]];
    Check(wrong, @"kinds, for an app that asked for none", @"F-", listener.kinds);
    Check(wrong, @"asked", @"01", listener.asked);
    CheckInt(wrong, @"frames", 1, (long long)listener.frames.count);
    CheckInt(wrong, @"sent", 1, listener.state.sent);
    CheckTrue(wrong, @"the base stands", listener.state.baseValid);
    CheckInt(wrong, @"reads of the documents for a snapshot that isn't sent", 0,
             (long long)listener.lastSnapshot.documentsReads);
    // The next change is built on that base, and its frame brings the sync state the app wasn't told of.
    [listener server:@[DocN(@"b", 2, 1)]];
    Check(wrong, @"kinds after the next change", @"F-C", listener.kinds);
    Check(wrong, @"its changes", @"M1>1", listener.lastChanges);
    Check(wrong, @"the result after it", @"items/a=0 items/b=1", listener.result);
    // What follows every callback followed the one that sent nothing too: the listener can be removed from here.
    [listener cache:@[]];
    Check(wrong, @"kinds at the end", @"F-C-", listener.kinds);
    [listener remove];
    CheckInt(wrong, @"removals of Firestore's registration", 1, listener.query.registration.removes);
    Record(@"a sync state change alone is an empty changes-only frame, or nothing", wrong);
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
// for, then not for 2, then not for 4, where it stays. Every snapshot here could have been a changes-only frame, and
// the ones whose list was asked for are.
static void AStreamOfLargeSnapshotsAsksForTheListLessAndLess(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    NSMutableString *expected = [NSMutableString stringWithString:@"0"]; // the first has no base: nothing to ask about
    NSMutableArray<NSString *> *states = [NSMutableArray arrayWithObject:@"0/0"];
    const int quiets[] = {1, 2, 4, 4, 4, 4, 4};
    for (size_t step = 0; step < sizeof quiets / sizeof quiets[0]; step++) {
        int quiet = quiets[step];
        [expected appendString:@"1"];
        [states addObject:[NSString stringWithFormat:@"%d/%d", quiet, quiet]];
        for (int left = quiet - 1; left >= 0; left--) {
            [expected appendString:@"0"];
            [states addObject:[NSString stringWithFormat:@"%d/%d", left, quiet]];
        }
    }
    CheckInt(wrong, @"snapshots", 1 + 7 + 23, (long long)expected.length);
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

    // The next large list starts again from one, not from four.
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

// A list with nothing in it is a list that isn't large. For an app that asked for metadata changes, the result moving
// from cache to server without a document changing ends the back-off like any small change the listener asks about.
// An app that didn't isn't shown it: nothing is sent, and a callback that sends nothing leaves the back-off as it was.
static void AnEmptyChangeListEndsTheBackOff(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    void (^script)(PLSTestListener *) = ^(PLSTestListener *listener) {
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
    };
    PLSTestListener *listener = ListenWithMetadata(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    script(listener);
    Check(wrong, @"its frame", @"C", Last(listener.kinds, 1));
    Check(wrong, @"its changes", @"", listener.lastChanges);
    Check(wrong, @"back-off after it", @"0/0", listener.backOff);
    // The next large list starts again from one, not from four.
    [listener server:@[DocN(@"a", 1, 6), DocN(@"b", 2, 6), DocN(@"c", 3, 6)]];
    Check(wrong, @"the next large list's frame", @"C", Last(listener.kinds, 1));
    Check(wrong, @"back-off after it", @"1/1", listener.backOff);

    PLSTestListener *silent = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    script(silent);
    Check(wrong, @"for an app that asked for none: nothing is sent", @"-", Last(silent.kinds, 1));
    Check(wrong, @"for an app that asked for none: back-off after it", @"0/2", silent.backOff);
    // So the next large list doubles what the last one asked for.
    [silent server:@[DocN(@"a", 1, 6), DocN(@"b", 2, 6), DocN(@"c", 3, 6)]];
    Check(wrong, @"for an app that asked for none: the next large list's frame", @"C", Last(silent.kinds, 1));
    Check(wrong, @"for an app that asked for none: back-off after it", @"4/4", silent.backOff);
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
              @"base valid 1, of 4 documents; seen 1, pending 0, from cache 0; sent 2; back-off 1/1", inside);

        // The quiet one: used up before its frame is handed over.
        listener.duringNextFrame = read;
        [listener server:All(2)];
        Check(wrong, row(@"the quiet snapshot's frame"), @"F", Last(listener.kinds, 1));
        Check(wrong, row(@"while a quiet snapshot's frame is handed over"),
              @"base valid 1, of 4 documents; seen 1, pending 0, from cache 0; sent 3; back-off 0/1", inside);

        // And a small list that ends the back-off has ended it by then.
        [listener server:All(3)];
        [listener server:All(4)];
        [listener server:All(5)];
        Check(wrong, row(@"back-off before the small list"), @"0/2", listener.backOff);
        listener.duringNextFrame = read;
        [listener server:@[DocN(@"a", 1, 10)]];
        Check(wrong, row(@"the small list's frame"), @"C", Last(listener.kinds, 1));
        Check(wrong, row(@"while a small list's frame is handed over"),
              @"base valid 1, of 4 documents; seen 1, pending 0, from cache 0; sent 7; back-off 0/0", inside);
        // Nothing was written after on_frame returned.
        Check(wrong, row(@"after it returned"), inside, StateText(listener.state));
    }
    Record(@"the back-off stands before the frame is handed to on_frame", wrong);
}

// Three of four changed in place is large (one more than half), and so is a list that carries less than it lists.
static void LargeIsMoreThanHalfChangedInPlaceOrAListLongerThanWhatItLeaves(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *half = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [half server:Docs(8, 0)];
    [half server:Docs(4, 1)];
    Check(wrong, @"four of eight in place", @"0/0", half.backOff);
    [half server:Docs(5, 2)];
    Check(wrong, @"five of eight in place", @"1/1", half.backOff);
    Check(wrong, @"kinds, in place", @"FCC", half.kinds);

    // Removals carry no documents, but the SDK still built the list. Half of a result removed is as many entries as
    // the result keeps, which is not large. More than half is never asked about: the sizes alone say it is sent in
    // full, and that leaves the back-off alone.
    PLSTestListener *removed = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [removed server:Docs(8, 0)];
    [removed server:@[Gone(@"d0"), Gone(@"d1"), Gone(@"d2"), Gone(@"d3")]];
    Check(wrong, @"kinds, four removals", @"FC", removed.kinds);
    Check(wrong, @"four removals from a result that keeps four", @"0/0", removed.backOff);
    [removed server:@[Gone(@"d4"), Gone(@"d5"), Gone(@"d6")]];
    Check(wrong, @"kinds, three more removals", @"FCF", removed.kinds);
    Check(wrong, @"asked, three more removals", @"010", removed.asked);
    Check(wrong, @"what the removals leave", @"items/d7", removed.paths);
    Check(wrong, @"three removals from a result that keeps one", @"0/0", removed.backOff);

    // Removals beside documents changed in place: five entries carrying two, for a result of five.
    PLSTestListener *mixed = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [mixed server:Docs(8, 0)];
    [mixed server:@[Gone(@"d0"), Gone(@"d1"), Gone(@"d2"), DocN(@"d3", 3, 1), DocN(@"d4", 4, 1)]];
    Check(wrong, @"kinds, removals and changes in place", @"FC", mixed.kinds);
    Check(wrong, @"the removals and changes in place", @"R0>- R0>- R0>- M0>0 M1>1", mixed.lastChanges);
    Check(wrong, @"what they carry", @"items/d3 items/d4", mixed.lastCarried);
    Check(wrong, @"five entries carrying two of five", @"1/1", mixed.backOff);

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

// A decoder accepts any number of documents replaced where they are, each of which costs it one slot of its list. So
// 1,025 of them are one changes-only frame as 1,024 are, and whether the list was large is the usual matter of the
// result it is a part of.
static void MoreThanAThousandDocumentsChangedInPlaceAreOneChangesOnlyFrame(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const NSUInteger over = AdamEPeerlessMaxStructuralChanges + 1;
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:Docs(2 * over, 0)];
    [listener server:Docs(over - 1, 1)];
    Check(wrong, @"kinds after 1,024 changes", @"FC", listener.kinds);
    Check(wrong, @"back-off after 1,024 changes", @"0/0", listener.backOff);
    CheckInt(wrong, @"documents read from a list of 1,024", (long long)over - 1, (long long)DocumentReads(listener.lastSnapshot));
    // Exactly half of the result, in place: not large.
    [listener server:Docs(over, 2)];
    Check(wrong, @"kinds after 1,025 changes", @"FCC", listener.kinds);
    CheckInt(wrong, @"changes sent", (long long)over, (long long)listener.lastChangeCount);
    CheckInt(wrong, @"documents carried", (long long)over, (long long)listener.lastCarriedCount);
    Check(wrong, @"back-off after 1,025 changes", @"0/0", listener.backOff);
    CheckInt(wrong, @"documents read from a list of 1,025", (long long)over, (long long)DocumentReads(listener.lastSnapshot));
    [listener server:@[DocN(@"d0", 0, 3)]];
    Check(wrong, @"kinds after one change", @"FCCC", listener.kinds);
    Check(wrong, @"asked", @"0111", listener.asked);
    // One more than half: large, and a changes-only frame all the same.
    [listener server:Docs(over + 1, 4)];
    Check(wrong, @"kinds after 1,026 changes", @"FCCCC", listener.kinds);
    Check(wrong, @"back-off after 1,026 changes", @"1/1", listener.backOff);
    [listener server:@[DocN(@"d0", 0, 5)]];
    Check(wrong, @"kinds after the quiet snapshot", @"FCCCCF", listener.kinds);
    Check(wrong, @"asked, to the end", @"011110", listener.asked);

    // The same where nothing backs off.
    PLSTestListener *always = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [always server:Docs(over + 200, 0)];
    [always server:Docs(over, 1)];
    Check(wrong, @"changes-always: kinds", @"FC", always.kinds);
    CheckInt(wrong, @"changes-always: changes sent", (long long)over, (long long)always.lastChangeCount);
    Record(@"more than a thousand documents changed in place are one changes-only frame", wrong);
}

// What a decoder limits is the changes that make it shift its list: removals, additions and moves. 1,024 of them are
// sent. A list with one more is paid for and then sent in full, and it is large when those changes are more than a
// quarter of the result. Results more than 1,024 documents apart need more than that many, so such a snapshot is
// sent in full without asking.
static void MoreStructuralChangesThanADecoderAcceptsAreSentInFull(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const NSUInteger max = AdamEPeerlessMaxStructuralChanges;
    // `out` documents taken from the front of a result and `in` put at its back.
    NSArray<PLSDoc *> * (^trade)(NSUInteger *, NSUInteger *, NSUInteger, NSUInteger) =
        ^(NSUInteger *first, NSUInteger *next, NSUInteger outCount, NSUInteger inCount) {
        NSMutableArray<PLSDoc *> *documents = [NSMutableArray arrayWithCapacity:outCount + inCount];
        for (NSUInteger index = 0; index < outCount; index++)
            [documents addObject:Gone([NSString stringWithFormat:@"d%lu", (unsigned long)(*first)++])];
        [documents addObjectsFromArray:DocsFrom(*next, inCount, 0)];
        *next += inCount;
        return documents;
    };
    __block NSUInteger first = 0, next = 5000;
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:Docs(5000, 0)];
    // 512 out and 512 in: 1,024 structural changes.
    [listener server:trade(&first, &next, 512, 512)];
    Check(wrong, @"kinds after 1,024 structural changes", @"FC", listener.kinds);
    CheckInt(wrong, @"changes sent", (long long)max, (long long)listener.lastChangeCount);
    Check(wrong, @"back-off after them", @"0/0", listener.backOff);
    // 513 out and 512 in: one more. Of 4,999 documents that is less than a quarter.
    [listener server:trade(&first, &next, 513, 512)];
    Check(wrong, @"kinds after 1,025 structural changes", @"FCF", listener.kinds);
    Check(wrong, @"asked", @"011", listener.asked);
    Check(wrong, @"back-off after 1,025 of 4,999", @"0/0", listener.backOff);
    // iOS only: reading a change's document allocates, and a list that can't be sent needs none of them.
    CheckInt(wrong, @"documents read from a list that can't be sent", 0, (long long)DocumentReads(listener.lastSnapshot));
    // 700 out and 700 in: 1,400 are more than a quarter of 4,999.
    [listener server:trade(&first, &next, 700, 700)];
    Check(wrong, @"kinds after 1,400 structural changes", @"FCFF", listener.kinds);
    Check(wrong, @"back-off after 1,400 of 4,999", @"1/1", listener.backOff);
    [listener server:@[DocN([NSString stringWithFormat:@"d%lu", (unsigned long)first], (long long)first, 1)]];
    Check(wrong, @"kinds after the quiet snapshot", @"FCFFF", listener.kinds);
    Check(wrong, @"back-off after the quiet snapshot", @"0/1", listener.backOff);
    // 1,025 more documents than before: never asked about, and so no matter to the back-off.
    [listener server:trade(&first, &next, 0, max + 1)];
    Check(wrong, @"kinds after growing by 1,025", @"FCFFFF", listener.kinds);
    Check(wrong, @"back-off after growing by 1,025", @"0/1", listener.backOff);
    // 1,024 more is asked about, and sent.
    [listener server:trade(&first, &next, 0, max)];
    Check(wrong, @"kinds after growing by 1,024", @"FCFFFFC", listener.kinds);
    Check(wrong, @"asked, to the end", @"0111001", listener.asked);

    // The limit is the decoder's, not the back-off's.
    __block NSUInteger firstAlways = 0, nextAlways = 3000;
    PLSTestListener *always = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [always server:Docs(3000, 0)];
    [always server:trade(&firstAlways, &nextAlways, 513, 512)];
    [always server:trade(&firstAlways, &nextAlways, 512, 512)];
    Check(wrong, @"changes-always: kinds", @"FFC", always.kinds);
    Check(wrong, @"changes-always: asked", @"011", always.asked);
    Record(@"more structural changes than a decoder accepts are sent in full", wrong);
}

// Snapshots that could not have been changes-only frames anyway (a callback off the main thread, a base that was sent
// off it) are sent in full as ever. They neither use up a quiet snapshot nor change how long the next back-off is. All
// that is asked about them is whether the app is shown them.
static void SnapshotsThatCouldNotBeChangesFramesLeaveTheBackOffAlone(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    [listener server:All(1)]; // asked
    [listener server:All(2)];
    [listener server:All(3)]; // asked
    Check(wrong, @"back-off after two large lists", @"2/2", listener.backOff);

    // A callback off the main thread, and the one after it, whose base can't be used.
    listener.offMain = YES;
    [listener server:All(4)];
    listener.offMain = NO;
    Check(wrong, @"back-off after a callback off the main thread", @"2/2", listener.backOff);
    [listener server:All(5)];
    Check(wrong, @"back-off after a snapshot without a base", @"2/2", listener.backOff);
    Check(wrong, @"the two frames", @"FF", Last(listener.kinds, 2));
    Check(wrong, @"asked for the two", @"ww", Last(listener.asked, 2));

    // The two quiet snapshots are still to come, and only then is the list asked for again.
    [listener server:All(6)];
    Check(wrong, @"back-off after the first quiet snapshot", @"1/2", listener.backOff);
    [listener server:All(7)];
    Check(wrong, @"back-off after the second", @"0/2", listener.backOff);
    Check(wrong, @"asked for the two quiet ones", @"00", Last(listener.asked, 2));

    // With no quiet snapshots left, the same two still leave the back-off's length as it was...
    listener.offMain = YES;
    [listener server:All(8)];
    listener.offMain = NO;
    [listener server:All(9)];
    Check(wrong, @"back-off after the same two again", @"0/2", listener.backOff);
    Check(wrong, @"asked for them", @"ww", Last(listener.asked, 2));
    // ...so the next large list doubles it.
    [listener server:All(10)];
    Check(wrong, @"back-off after the next large list", @"4/4", listener.backOff);
    Check(wrong, @"asked for it", @"1", Last(listener.asked, 1));
    Check(wrong, @"its frame", @"C", Last(listener.kinds, 1));
    Record(@"snapshots that could not be changes-only frames leave the back-off alone", wrong);
}

// While it is backing off the listener builds no list to send, so a write is asked only whether the app is shown it.
// The write itself is, and is a quiet snapshot like any other. Its acknowledgement isn't, and nothing is sent, which
// uses up no quiet snapshot; but the document was replaced, so the base is given up and the next snapshot the app is
// shown is sent in full. It was the back-off that lost the base (asked for, the acknowledgement's list would have
// been sent), so that full frame is one of the back-off's quiet snapshots.
static void AnAcknowledgementWhileBackingOffSendsNothingAndGivesUpTheBase(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    [listener server:All(1)]; // asked
    [listener server:All(2)];
    [listener server:All(3)]; // asked
    Check(wrong, @"back-off after two large lists", @"2/2", listener.backOff);

    [listener local:@[Pending(@"c", 3, 100)]];
    Check(wrong, @"the write's frame", @"F", Last(listener.kinds, 1));
    Check(wrong, @"back-off after the write", @"1/2", listener.backOff);
    [listener server:@[DocN(@"c", 3, 100)]];
    Check(wrong, @"nothing is sent for the acknowledgement", @"-", Last(listener.kinds, 1));
    Check(wrong, @"back-off after the acknowledgement", @"1/2", listener.backOff);
    CheckTrue(wrong, @"the base is given up", !listener.state.baseValid);
    CheckInt(wrong, @"sent", 5, listener.state.sent);
    Check(wrong, @"asked for the two", @"ww", Last(listener.asked, 2));

    [listener server:@[DocN(@"a", 1, 50)]];
    Check(wrong, @"the frame without a base", @"F", Last(listener.kinds, 1));
    Check(wrong, @"back-off after it, the last quiet snapshot", @"0/2", listener.backOff);
    Check(wrong, @"the result after it", @"items/a=50 items/b=3 items/c=100 items/d=3", listener.result);
    [listener server:@[DocN(@"a", 1, 51)]];
    Check(wrong, @"the frame after it", @"C", Last(listener.kinds, 1));
    Check(wrong, @"back-off after a list that isn't large", @"0/0", listener.backOff);
    [listener server:@[DocN(@"a", 1, 52)]];
    Check(wrong, @"the frame after that", @"C", Last(listener.kinds, 1));
    Check(wrong, @"asked for the three", @"011", Last(listener.asked, 3));
    Check(wrong, @"back-off at the end", @"0/0", listener.backOff);

    // iOS only. A snapshot off the main thread could not have been built on a base anyway, so it uses up nothing,
    // and neither does the one after it, whose base was sent off the main thread: that is no longer the back-off's
    // doing.
    PLSTestListener *offMain = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [offMain server:ABCD()];
    [offMain server:All(1)]; // asked
    [offMain server:All(2)];
    [offMain server:All(3)]; // asked
    [offMain local:@[Pending(@"c", 3, 100)]];
    [offMain server:@[DocN(@"c", 3, 100)]];
    Check(wrong, @"off the main thread: kinds after the write and its acknowledgement", @"FCFCF-", offMain.kinds);
    Check(wrong, @"off the main thread: back-off after them", @"1/2", offMain.backOff);
    offMain.offMain = YES;
    [offMain server:@[DocN(@"a", 1, 50)]];
    offMain.offMain = NO;
    Check(wrong, @"off the main thread: back-off after the frame sent there", @"1/2", offMain.backOff);
    [offMain server:@[DocN(@"a", 1, 51)]];
    Check(wrong, @"off the main thread: back-off after the frame that follows it", @"1/2", offMain.backOff);
    [offMain server:@[DocN(@"a", 1, 52)]];
    Check(wrong, @"off the main thread: back-off after the last quiet snapshot", @"0/2", offMain.backOff);
    [offMain server:@[DocN(@"a", 1, 53)]];
    Check(wrong, @"off the main thread: kinds", @"FCFCF-FFFC", offMain.kinds);
    Check(wrong, @"off the main thread: asked", @"0101wwww01", offMain.asked);
    Check(wrong, @"off the main thread: back-off at the end", @"0/0", offMain.backOff);

    // The sync state alone, while backing off: nothing is sent either, but no document was replaced, so the base
    // stands.
    PLSTestListener *synced = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [synced server:ABCD()];
    [synced server:All(1)]; // asked
    Check(wrong, @"sync state: back-off after a large list", @"1/1", synced.backOff);
    [synced cache:@[]];
    Check(wrong, @"sync state: kinds", @"FC-", synced.kinds);
    Check(wrong, @"sync state: asked", @"01w", synced.asked);
    Check(wrong, @"sync state: back-off", @"1/1", synced.backOff);
    CheckTrue(wrong, @"sync state: the base stands", synced.state.baseValid);
    [synced cache:@[DocN(@"a", 1, 2)]];
    [synced cache:@[DocN(@"a", 1, 3)]];
    Check(wrong, @"sync state: kinds at the end", @"FC-FC", synced.kinds);
    Record(@"an acknowledgement while backing off sends nothing and gives up the base", wrong);
}

// The app's own writes and nothing else, after one of them changed most of the result: write, acknowledgement, write,
// acknowledgement. While backing off each acknowledgement loses the base, so the write after it is a full frame. Those
// full frames have to use the back-off up: if they didn't, it would never end, and every write the app made from then
// on would cost the whole result.
static void ABackOffEndsUnderTheAppsOwnWritesAlone(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSArray<PLSDoc *> * (^written)(NSUInteger, BOOL) = ^(NSUInteger count, BOOL pending) {
        NSArray<PLSDoc *> *documents = Docs(count, 1);
        for (PLSDoc *document in documents)
            document.pending = pending;
        return documents;
    };
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:Docs(8, 0)];
    // One batch that changes five of the eight documents: a large list.
    [listener local:written(5, YES)];
    Check(wrong, @"kinds after a large batch", @"FC", listener.kinds);
    Check(wrong, @"back-off after it", @"1/1", listener.backOff);
    [listener server:written(5, NO)];
    Check(wrong, @"kinds after its acknowledgement", @"FC-", listener.kinds);
    Check(wrong, @"back-off after its acknowledgement", @"1/1", listener.backOff);
    CheckTrue(wrong, @"the base is given up", !listener.state.baseValid);
    // The next write has no base to be built on, and is the back-off's one quiet snapshot.
    [listener local:@[Pending(@"d7", 7, 2)]];
    Check(wrong, @"kinds after the next write", @"FC-F", listener.kinds);
    Check(wrong, @"back-off after the next write", @"0/1", listener.backOff);
    // So its acknowledgement is asked about and sent, which keeps the base...
    [listener server:@[DocN(@"d7", 7, 2)]];
    Check(wrong, @"kinds after that write's acknowledgement", @"FC-FN", listener.kinds);
    // ...and from here on a write costs its one document, and so does its acknowledgement.
    [listener local:@[Pending(@"d7", 7, 3)]];
    Check(wrong, @"what the third write's frame carries", @"items/d7", listener.lastCarried);
    Check(wrong, @"back-off after the third write", @"0/0", listener.backOff);
    [listener server:@[DocN(@"d7", 7, 3)]];
    Check(wrong, @"kinds", @"FC-FNCN", listener.kinds);
    Check(wrong, @"asked", @"0bwwbbb", listener.asked);
    Check(wrong, @"the result", @"items/d0=1 items/d1=1 items/d2=1 items/d3=1 items/d4=1 items/d5=0 items/d6=0 items/d7=3",
          listener.result);

    // A longer back-off is used up one write at a time: the write itself while there is a base, and the write after
    // an acknowledgement that lost it.
    PLSTestListener *longer = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [longer server:ABCD()];
    [longer server:All(1)]; // asked
    [longer server:All(2)];
    [longer server:All(3)]; // asked
    Check(wrong, @"longer: back-off after two large lists", @"2/2", longer.backOff);
    for (long long n = 10; n < 13; n++) {
        [longer local:@[Pending(@"a", 1, n)]];
        [longer server:@[DocN(@"a", 1, n)]];
    }
    Check(wrong, @"longer: kinds of three writes and their acknowledgements", @"F-FNCN", Last(longer.kinds, 6));
    Check(wrong, @"longer: asked for them", @"wwwbbb", Last(longer.asked, 6));
    Check(wrong, @"longer: back-off at the end", @"0/0", longer.backOff);
    Record(@"a back-off ends under the app's own writes alone", wrong);
}

// Only a base the back-off lost makes the full frame after it a quiet snapshot. A base given up for another reason
// would have been given up had the list been asked for too, so the frame after it leaves the back-off as it was.
static void ABaseGivenUpForAnotherReasonUsesUpNoQuietSnapshot(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    // Not backing off: 33 writes of the values their documents have, which is more than is sent for a snapshot the
    // app isn't shown.
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:Docs(100, 0)];
    NSArray<PLSDoc *> *writes = Docs(33, 0);
    for (PLSDoc *document in writes)
        document.pending = YES;
    [listener local:writes];
    Check(wrong, @"kinds after 33 writes", @"F-", listener.kinds);
    CheckTrue(wrong, @"the base is given up", !listener.state.baseValid);
    [listener server:@[DocN(@"d99", 99, 1)]];
    Check(wrong, @"kinds after the next change", @"F-F", listener.kinds);
    Check(wrong, @"back-off after it", @"0/0", listener.backOff);

    // iOS only. Backing off, but the base is lost to a callback off the main thread, where there is none to build on
    // and so none to back off from: here the sync state alone, which on the main thread would have left the base.
    PLSTestListener *offMain = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [offMain server:ABCD()];
    [offMain server:All(1)]; // asked
    Check(wrong, @"off the main thread: back-off after a large list", @"1/1", offMain.backOff);
    offMain.offMain = YES;
    [offMain cache:@[]];
    offMain.offMain = NO;
    Check(wrong, @"off the main thread: kinds after the sync state alone", @"FC-", offMain.kinds);
    CheckTrue(wrong, @"off the main thread: the base is given up", !offMain.state.baseValid);
    [offMain cache:@[DocN(@"a", 1, 2)]];
    Check(wrong, @"off the main thread: back-off after the frame without a base", @"1/1", offMain.backOff);
    [offMain cache:@[DocN(@"a", 1, 3)]];
    Check(wrong, @"off the main thread: back-off after the quiet snapshot", @"0/1", offMain.backOff);
    [offMain cache:@[DocN(@"a", 1, 4)]];
    Check(wrong, @"off the main thread: kinds", @"FC-FFC", offMain.kinds);
    Check(wrong, @"off the main thread: asked", @"01ww01", offMain.asked);

    // And a callback that sends nothing while backing off but leaves the base, as for the sync state alone, has lost
    // nothing: a full frame the sizes then ask for leaves the back-off alone as it always does.
    PLSTestListener *kept = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [kept server:ABCD()];
    [kept server:All(1)]; // asked
    [kept cache:@[]];
    Check(wrong, @"a base that was kept: kinds after the sync state alone", @"FC-", kept.kinds);
    CheckTrue(wrong, @"a base that was kept: the base stands", kept.state.baseValid);
    [kept cache:@[Gone(@"a"), Gone(@"b"), Gone(@"c")]];
    Check(wrong, @"a base that was kept: kinds after three of four are removed", @"FC-F", kept.kinds);
    Check(wrong, @"a base that was kept: asked", @"01w0", kept.asked);
    Check(wrong, @"a base that was kept: back-off", @"1/1", kept.backOff);
    Record(@"a base given up for another reason uses up no quiet snapshot", wrong);
}

// A frame the app isn't shown is the acknowledgement of a write, and says little about what the query's changes cost:
// like a callback that sends nothing it neither ends a back-off nor lengthens it.
static void AFrameTheAppIsNotShownLeavesTheBackOffAlone(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    for (int round = 1; round <= 5; round++)
        [listener server:All(round)];
    Check(wrong, @"back-off after two large lists and their quiet snapshots", @"0/2", listener.backOff);
    // A write of the value its document has, and its acknowledgement: asked about, since no quiet snapshot is left.
    [listener local:@[Pending(@"a", 1, 5)]];
    [listener server:@[DocN(@"a", 1, 5)]];
    Check(wrong, @"their frames", @"NN", Last(listener.kinds, 2));
    Check(wrong, @"asked for them", @"bb", Last(listener.asked, 2));
    Check(wrong, @"back-off after them", @"0/2", listener.backOff);
    [listener cache:@[]];
    Check(wrong, @"nothing sent for the sync state", @"-", Last(listener.kinds, 1));
    Check(wrong, @"back-off after it", @"0/2", listener.backOff);
    // The next large list doubles what the last one asked for.
    [listener cache:All(6)];
    Check(wrong, @"the next large list's frame", @"C", Last(listener.kinds, 1));
    Check(wrong, @"back-off after it", @"4/4", listener.backOff);
    Record(@"a frame the app is not shown leaves the back-off alone", wrong);
}

// An emptied result is sent in full on the strength of its size, which leaves the back-off alone. What grows out of
// the empty result is a small result more than doubling: the back-off the old result earned is forgotten.
static void AnEmptiedResultLeavesTheBackOffAloneAndWhatGrowsFromItForgetsIt(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:ABCD()];
    [listener server:All(1)];
    Check(wrong, @"kinds after a large list", @"FC", listener.kinds);
    Check(wrong, @"back-off after a large list", @"1/1", listener.backOff);
    [listener server:@[Gone(@"a"), Gone(@"b"), Gone(@"c"), Gone(@"d")]];
    Check(wrong, @"kinds after the removals", @"FCF", listener.kinds);
    Check(wrong, @"back-off after the removals", @"1/1", listener.backOff);
    // Against the empty base the SDK would list every document as added, so it isn't asked.
    [listener server:@[Doc(@"c", 3), Doc(@"d", 4), Doc(@"e", 5)]];
    Check(wrong, @"kinds after the empty base", @"FCFF", listener.kinds);
    Check(wrong, @"back-off after the empty base", @"0/0", listener.backOff);
    [listener server:@[DocN(@"c", 3, 1)]];
    Check(wrong, @"kinds", @"FCFFC", listener.kinds);
    Check(wrong, @"back-off", @"0/0", listener.backOff);
    Check(wrong, @"asked", @"01001", listener.asked);
    Record(@"an emptied result leaves the back-off alone, and what grows from it forgets it", wrong);
}

// What the sizes of the base and of the new result say on their own, before Firestore is asked for anything.
static void TheSizesAloneCanSayASnapshotIsSentInFull(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const uint32_t top = (uint32_t)INT32_MAX;
    const struct {
        uint32_t base;
        NSInteger size;
        BOOL full;
    } rows[] = {
        // An empty base, and an emptied result.
        {0, 0, YES}, {0, 1, YES}, {0, 1000, YES}, {1, 0, YES}, {1000, 0, YES},
        {1, 1, NO}, {1000, 1000, NO},
        // Less than half of the base: exactly half is not.
        {8, 4, NO}, {8, 3, YES}, {9, 5, NO}, {9, 4, YES}, {3, 2, NO}, {3, 1, YES}, {2, 1, NO},
        // More than twice the base: exactly twice is not.
        {4, 8, NO}, {4, 9, YES}, {1, 2, NO}, {1, 3, YES},
        // More than 1,024 apart, which is more structural changes than a frame holds.
        {5000, 6024, NO}, {5000, 6025, YES}, {5000, 3976, NO}, {5000, 3975, YES},
        {1024, 2048, NO}, {1025, 2050, YES}, {2048, 1024, NO}, {2050, 1025, YES},
        // Sizes near the top of an int don't overflow into the wrong answer.
        {top, top, NO}, {top, top - 1024, NO}, {top, top - 1025, YES}, {top - 1024, top, NO}, {1, top, YES}, {top, 1, YES},
    };
    for (size_t index = 0; index < sizeof rows / sizeof rows[0]; index++) {
        BOOL full = adame_peerless_testing_sizes_say_full(rows[index].base, rows[index].size);
        if (full != rows[index].full)
            [wrong addObject:[NSString stringWithFormat:@"a base of %u and a result of %ld: expected %d, actual %d",
                              rows[index].base, (long)rows[index].size, rows[index].full, full]];
    }
    Record(@"the sizes alone can say a snapshot is sent in full", wrong);
}

// A full frame the sizes ask for is sent without asking for a list, uses up no quiet snapshot and leaves the next
// back-off as long as it was. Unless it is a small result that more than doubled: over a few documents almost every
// change is large, and what that earned says nothing about the result it grew into.
static void AFullFrameTheSizesAskForLeavesTheBackOffAloneUnlessASmallResultGrew(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSArray<PLSDoc *> * (^gone)(NSUInteger, NSUInteger) = ^(NSUInteger from, NSUInteger count) {
        NSMutableArray<PLSDoc *> *documents = [NSMutableArray arrayWithCapacity:count];
        for (NSUInteger index = from; index < from + count; index++)
            [documents addObject:Gone([NSString stringWithFormat:@"d%lu", (unsigned long)index])];
        return documents;
    };
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:Docs(100, 0)];
    [listener server:Docs(100, 1)]; // asked
    [listener server:Docs(100, 2)];
    [listener server:Docs(100, 3)]; // asked
    Check(wrong, @"back-off after two large lists", @"2/2", listener.backOff);
    void (^expect)(NSString *, NSUInteger, NSString *) = ^(NSString *what, NSUInteger count, NSString *backOff) {
        Check(wrong, [what stringByAppendingString:@": its frame"], @"F", Last(listener.kinds, 1));
        Check(wrong, [what stringByAppendingString:@": asked"], @"0", Last(listener.asked, 1));
        CheckInt(wrong, [what stringByAppendingString:@": documents"], (long long)count, listener.state.baseCount);
        Check(wrong, [what stringByAppendingString:@": back-off"], backOff, listener.backOff);
    };
    [listener server:gone(49, 51)];
    expect(@"100 to 49, less than half", 49, @"2/2");
    [listener server:DocsFrom(100, 50, 0)];
    expect(@"49 to 99, more than twice a result that isn't small", 99, @"2/2");
    [listener server:[gone(0, 49) arrayByAddingObjectsFromArray:gone(100, 20)]];
    expect(@"99 to 30, less than half", 30, @"2/2");
    [listener server:DocsFrom(200, 31, 0)];
    expect(@"30 to 61, more than twice a small result", 61, @"0/0");
    [listener server:@[DocN(@"d200", 200, 1)]];
    Check(wrong, @"the frame after it", @"C", Last(listener.kinds, 1));
    Check(wrong, @"asked after it", @"1", Last(listener.asked, 1));

    // A small result is one of 32 documents or fewer: the back-off a result of 32 earned is forgotten when it more
    // than doubles, and the one a result of 33 earned is not.
    for (NSUInteger base = 32; base <= 33; base++) {
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"a base of %lu: %@", (unsigned long)base, what];
        };
        PLSTestListener *small = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
        [small server:Docs(base, 0)];
        [small server:Docs(base, 1)]; // asked
        [small server:Docs(base, 2)];
        [small server:Docs(base, 3)]; // asked
        Check(wrong, row(@"back-off after two large lists"), @"2/2", small.backOff);
        CheckInt(wrong, row(@"documents"), (long long)base, small.state.baseCount);
        // One document more than twice as many.
        [small server:DocsFrom(100, base + 1, 0)];
        Check(wrong, row(@"the frame of more than twice as many"), @"F", Last(small.kinds, 1));
        Check(wrong, row(@"asked for it"), @"0", Last(small.asked, 1));
        CheckInt(wrong, row(@"documents after it"), 2 * (long long)base + 1, small.state.baseCount);
        Check(wrong, row(@"back-off after it"), base == 32 ? @"0/0" : @"2/2", small.backOff);
    }

    // Exactly half and exactly twice are asked about like any other.
    PLSTestListener *edge = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [edge server:Docs(40, 0)];
    [edge server:gone(0, 20)];
    [edge server:DocsFrom(100, 20, 0)];
    Check(wrong, @"half and twice: kinds", @"FCC", edge.kinds);
    Check(wrong, @"half and twice: asked", @"011", edge.asked);
    Record(@"a full frame the sizes ask for leaves the back-off alone, unless a small result grew", wrong);
}

// Android's aCallbackThatSendsNoFrameLeavesTheBackOffAlone. There the callbacks that leave the back-off alone are the
// ones that send nothing (an SDK error, a snapshot the writer refuses, a buffer that can't be allocated) and the
// listener goes on. On iOS each of those ends the listener, so nothing follows them. The callback that can't send a
// changes-only frame for a reason outside its snapshot is one off the main thread: it sends its snapshot in full,
// whether or not it was a quiet one, and the back-off is as it was. For an app that asked for metadata changes nothing
// is asked of such a snapshot; for one that didn't, only whether it is shown it.
static void ACallbackOffTheMainThreadLeavesTheBackOffAlone(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    for (int metadata = 0; metadata <= 1; metadata++) {
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"metadata changes %d: %@", metadata, what];
        };
        // What is asked of a snapshot that can't be a changes-only frame and isn't known to follow the one before.
        NSString *unordered = metadata ? @"0" : @"w";
        PLSTestListener *listener = metadata ? ListenWithMetadata(ADAME_PEERLESS_FRAMES_CHANGES, wrong)
                                             : Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
        void (^offMain)(long long) = ^(long long n) {
            listener.offMain = YES;
            [listener server:All(n)];
            listener.offMain = NO;
            CheckTrue(wrong, row([NSString stringWithFormat:@"snapshot %lld was delivered off the main thread", n]),
                      !listener.lastFrameOnMain);
        };
        [listener server:ABCD()];
        [listener server:All(1)]; // asked
        [listener server:All(2)];
        [listener server:All(3)]; // asked
        Check(wrong, row(@"back-off after two large lists"), @"2/2", listener.backOff);

        // A quiet snapshot off the main thread uses up nothing.
        offMain(4);
        Check(wrong, row(@"back-off after a quiet snapshot off the main thread"), @"2/2", listener.backOff);
        [listener server:All(5)]; // no base
        Check(wrong, row(@"back-off after the snapshot that follows it"), @"2/2", listener.backOff);
        [listener server:All(6)];
        Check(wrong, row(@"back-off after a quiet snapshot on the main thread"), @"1/2", listener.backOff);
        offMain(7);
        Check(wrong, row(@"back-off after another off it"), @"1/2", listener.backOff);
        [listener server:All(8)]; // no base
        Check(wrong, row(@"back-off after the snapshot that follows that"), @"1/2", listener.backOff);
        [listener server:All(9)];
        Check(wrong, row(@"back-off after the last quiet snapshot"), @"0/2", listener.backOff);
        Check(wrong, row(@"frames of the six"), @"FFFFFF", Last(listener.kinds, 6));
        Check(wrong, row(@"asked for the six"), [NSString stringWithFormat:@"%@%@0%@%@0", unordered, unordered, unordered,
                                                                          unordered], Last(listener.asked, 6));

        // With no quiet snapshots left, a large change off the main thread is not asked for its list, so it starts
        // nothing.
        offMain(10);
        Check(wrong, row(@"back-off after a large change off the main thread"), @"0/2", listener.backOff);
        Check(wrong, row(@"asked off the main thread"), unordered, Last(listener.asked, 1));
        [listener server:All(11)]; // no base
        Check(wrong, row(@"back-off after the snapshot that follows it"), @"0/2", listener.backOff);
        [listener server:All(12)];
        Check(wrong, row(@"asked on the main thread, with a base"), @"1", Last(listener.asked, 1));
        Check(wrong, row(@"its frame"), @"C", Last(listener.kinds, 1));
        Check(wrong, row(@"back-off after it"), @"4/4", listener.backOff);
        CheckInt(wrong, row(@"frames"), 13, (long long)listener.frames.count);
    }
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
    Check(wrong, @"750 of 1,000", @"CFCFFCFFFFCFFFFCFFFF", run(750));
    Check(wrong, @"back-off after 750 of 1,000", @"0/4", listener.backOff);
    Check(wrong, @"1,000 of 1,000", @"CFFFFCFFFFCFFFFCFFFF", run(1000));
    Check(wrong, @"back-off after 1,000 of 1,000", @"0/4", listener.backOff);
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
    // Neither the snapshot off the main thread nor the one after it is asked for the list a frame is built from: only
    // for the one that says whether the app is shown it, since neither is known to follow the snapshot before it.
    Check(wrong, @"asked", @"0ww1", listener.asked);
    CheckInt(wrong, @"frames, each with the next sequence", 4, listener.state.sent);
    Record(@"a frame sent off the main thread is no base", wrong);
}

// Firestore reporting an error in place of a snapshot, and a snapshot the writer refuses. On Android .NET stops the
// listener when it hears of either; here the shim has stopped it already. Either way nothing may be built on a frame
// from before: the callback took the base and delivered nothing, so nothing was counted and nothing follows.
static void AnErrorOrASnapshotThatFailsToEncodeLeavesNoBaseAndEndsTheListener(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSString *before = @"base valid 1, of 3 documents; seen 1, pending 0, from cache 0; sent 2; back-off 0/0";
    NSString *after = @"base valid 0, of 3 documents; seen 1, pending 0, from cache 0; sent 2; back-off 0/0";

    PLSTestListener *denied = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [denied server:ABC()];
    [denied server:@[DocN(@"a", 1, 1)]];
    Check(wrong, @"before the error", before, StateText(denied.state));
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

    // And in full: the snapshot's change list can't be built.
    PLSTestListener *full = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [full server:ABC()];
    [full server:@[DocN(@"a", 1, 1)]];
    full.expectErrors = YES;
    [full server:@[TooDeep(@"c", 3)] editing:^(PeerlessFakeQuerySnapshot *snapshot) {
        snapshot.changesFailure = Unreadable();
    }];
    Check(wrong, @"a full frame that fails to encode: asked", @"011", full.asked);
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

// Read from SDK 12.0 to 13.3 none of these can happen, so the lists are put in place of the view's own. An app may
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
    // A carried document that doesn't exist, which a query's result never holds and a decoder refuses.
    Check(wrong, @"a carried document that doesn't exist", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(1, 1, [PeerlessFakeDocument documentWithPath:@"items/b" exists:NO fromCache:NO
                                                    hasPendingWrites:NO data:nil])];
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

    // One below it is the last index a frame can hold, and is far past the end of a list of three.
    Check(wrong, @"an old index of INT32_MAX - 1", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(tooLarge - 1, 1, changed(NO, NO))];
    }));

    // The decoder's own rules for the indexes, as the list goes from three documents to three: a document is taken
    // from an index the list has, put at one it has once that document is out, and the list never outgrows the
    // larger of the two results on its way.
    Check(wrong, @"an old index past the end of the list", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(3, 1, changed(NO, NO))];
    }));
    Check(wrong, @"a new index past the end once its document is out", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(1, 3, changed(NO, NO))];
    }));
    Check(wrong, @"an addition before the removal that makes room for it", @"FF", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(NSNotFound, 0, Stray(@"x")), change(0, NSNotFound, Stray(@"x")), own[0]];
    }));
    // A removal's document is never read, so nothing about it can contradict the snapshot.
    Check(wrong, @"a removal and an addition around the change", @"FC", kindsWith(^(NSArray<PeerlessFakeChange *> *own) {
        return @[change(1, NSNotFound, [PeerlessFakeDocument documentWithPath:@"items/b" exists:YES fromCache:YES
                                                             hasPendingWrites:YES data:@{@"n": @0LL}]),
                 change(NSNotFound, 1, changed(NO, NO))];
    }));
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
// calls and the macOS library still does: registered with Firestore exactly as the app asked, the same bytes, and they
// are version 1.0's.
static void FullFramesModeIsTodaysBytesWhateverHappens(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSMutableArray<PLSTestListener *> *listeners = [NSMutableArray array];
    NSMutableArray<NSString *> *names = [NSMutableArray array];
    for (int metadata = 0; metadata <= 1; metadata++) {
        [listeners addObject:[[PLSTestListener alloc] initWithFrames:ADAME_PEERLESS_FRAMES_FULL metadata:metadata != 0
                                                               limit:0 timed:NO entry:0 wrong:wrong]];
        [names addObject:[NSString stringWithFormat:@"frames = full, metadata changes %d", metadata]];
        [listeners addObject:ListenThroughTheOldEntryPoint(metadata != 0, wrong)];
        [names addObject:[NSString stringWithFormat:@"the old entry point, metadata changes %d", metadata]];
    }
    for (NSUInteger index = 0; index < listeners.count; index++) {
        PLSTestListener *listener = listeners[index];
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"%@: %@", names[index], what];
        };
        CheckTrue(wrong, row(@"registered with Firestore as the app asked"),
                  listener.query.includedMetadataChanges == (index >= 2));
        RunFullFramesScript(listener);
        CheckInt(wrong, row(@"frames"), 8, (long long)listener.frames.count);
        Check(wrong, row(@"state"), @"base valid 0, of 0 documents; seen 0, pending 0, from cache 0; sent 0; back-off 0/0",
              StateText(listener.state));
        Check(wrong, row(@"asked"), @"00000000", listener.asked);
        Check(wrong, row(@"paths"), @"items/b items/c", listener.paths);
        for (NSData *frame in listener.frames) {
            Check(wrong, row(@"header"), @"50 4C 53 46 01 00 01 00",
                  SpacedHex([frame subdataWithRange:NSMakeRange(0, MIN(frame.length, 8))]));
            Check(wrong, row(@"sections"), @"1 2", [PLSTestFrame frameWithBytes:frame].sectionIds ?: @"not a frame");
        }
        CheckTrue(wrong, row(@"the same bytes as the first"), [listener.frames isEqualToArray:listeners[0].frames]);
    }
    Record(@"full frames mode is today's bytes whatever happens", wrong);
}

// ---- EncoderTest.kt's tests of changes mode. Not ported, each for the reason given:
// - aSnapshotCanOnlyBuildOnAFrameThatWasSent: here a callback of a live listener sends a frame, sends nothing for a
//   snapshot the app isn't shown, or ends the listener. What it checks is in AFrameSentOffTheMainThreadIsNoBase, in
//   AnAcknowledgementIsSentOnlyWhenItIsShort and in AnErrorOrASnapshotThatFailsToEncodeLeavesNoBaseAndEndsTheListener.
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
    Check(wrong, @"kinds", @"FCCC", listener.kinds);
    CheckInt(wrong, @"sent after four", 4, listener.state.sent);
    // A frame the app isn't shown is a frame like any other to .NET's decoder, and has its place in the sequence.
    [listener server:@[DocN(@"c", 3, 1)]];
    Check(wrong, @"kinds after the acknowledgement", @"FCCCN", listener.kinds);
    CheckInt(wrong, @"sent after a frame the app isn't shown", 5, listener.state.sent);
    // A callback that sends nothing takes no sequence number: the frame after it has the next one, which every
    // frame here is checked for as it arrives.
    [listener cache:@[]];
    [listener server:@[]];
    Check(wrong, @"kinds after two callbacks that send nothing", @"FCCCN--", listener.kinds);
    CheckInt(wrong, @"sent after two callbacks that send nothing", 5, listener.state.sent);
    CheckInt(wrong, @"frames after them", 5, (long long)listener.frames.count);
    [listener server:@[DocN(@"a", 1, 5)]];
    Check(wrong, @"kinds after the next change", @"FCCCN--C", listener.kinds);
    CheckInt(wrong, @"sent after the next change", 6, listener.state.sent);

    // A snapshot that isn't delivered has no sequence, and neither has anything after the listener ended.
    listener.expectErrors = YES;
    [listener sendError:[NSError errorWithDomain:FIRFirestoreErrorDomain code:FIRFirestoreErrorCodeUnavailable userInfo:nil]];
    CheckInt(wrong, @"sent after an error", 6, listener.state.sent);
    [listener server:@[DocN(@"a", 1, 2)]];
    CheckInt(wrong, @"sent after a snapshot that followed the error", 6, listener.state.sent);
    [listener remove];
    [listener server:@[DocN(@"a", 1, 3)]];
    CheckInt(wrong, @"frames after removal", 6, (long long)listener.frames.count);
    CheckInt(wrong, @"errors", 1, (long long)listener.errors.count);
    Record(@"every delivered frame is counted, and only those", wrong);
}

// Android's theBaseIsTheFrameLastSentNotTheOneLastEncoded. There a frame can be encoded and then not sent. Here a frame
// is encoded and delivered under one lock, so the test is that what the listener holds is each delivered frame's own
// count, beside the metadata of the snapshot it last saw, and that a snapshot which fails to encode leaves the count
// and the sequence as they were.
static void TheStateIsThatOfTheFrameLastDelivered(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener local:@[Pending(@"a", 1, 0), Doc(@"b", 2), Doc(@"c", 3), Doc(@"d", 4), Doc(@"e", 5)]];
    Check(wrong, @"after a pending result of five, from cache",
          @"base valid 1, of 5 documents; seen 1, pending 1, from cache 1; sent 1; back-off 0/0", StateText(listener.state));
    [listener server:@[Doc(@"a", 1), Doc(@"f", 6), Doc(@"g", 7)]];
    Check(wrong, @"after a result of seven",
          @"base valid 1, of 7 documents; seen 1, pending 0, from cache 0; sent 2; back-off 0/0", StateText(listener.state));
    [listener server:@[Gone(@"g")]];
    Check(wrong, @"after a changes-only frame that leaves six",
          @"base valid 1, of 6 documents; seen 1, pending 0, from cache 0; sent 3; back-off 0/0", StateText(listener.state));
    Check(wrong, @"kinds", @"FCC", listener.kinds);

    // By hand from here on, since the view has no pending result without documents.
    [listener send:[PeerlessFakeQuerySnapshot snapshotFromCache:NO hasPendingWrites:YES documents:@[]]];
    Check(wrong, @"after an empty pending result",
          @"base valid 1, of 0 documents; seen 1, pending 1, from cache 0; sent 4; back-off 0/0", StateText(listener.state));

    // iOS only. The count kept is the number of documents the frame holds, whatever the snapshot's count says, so the
    // base is what .NET has: the next snapshot is built on four documents, and is a changes-only frame.
    NSArray<PeerlessFakeDocument *> * (^four)(long long) = ^(long long n) {
        return @[Stray(@"a"), [PeerlessFakeDocument documentWithPath:@"items/b" exists:YES fromCache:NO hasPendingWrites:NO
                                                                data:@{@"n": @(n)}], Stray(@"c"), Stray(@"d")];
    };
    PeerlessFakeQuerySnapshot *miscounted = [PeerlessFakeQuerySnapshot snapshotFromCache:NO hasPendingWrites:NO documents:four(0)];
    miscounted.count = 9;
    [listener send:miscounted];
    Check(wrong, @"after a result of four that says it has nine",
          @"base valid 1, of 4 documents; seen 1, pending 0, from cache 0; sent 5; back-off 0/0", StateText(listener.state));
    PeerlessFakeQuerySnapshot *changed = [PeerlessFakeQuerySnapshot snapshotFromCache:NO hasPendingWrites:NO documents:four(1)];
    changed.changes = @[[PeerlessFakeChange changeFromIndex:1 toIndex:1 document:four(1)[1]]];
    [listener send:changed];
    Check(wrong, @"kinds after it", @"FCCFFC", listener.kinds);
    Check(wrong, @"after the changes-only frame built on it",
          @"base valid 1, of 4 documents; seen 1, pending 0, from cache 0; sent 6; back-off 0/0", StateText(listener.state));

    // Encoded as far as it goes, and never delivered: .NET still holds the four-document result. The snapshot was
    // seen, which is all that is kept of it.
    listener.expectErrors = YES;
    NSMutableArray<PeerlessFakeDocument *> *nine = [NSMutableArray array];
    for (int index = 0; index < 8; index++)
        [nine addObject:Stray([NSString stringWithFormat:@"s%d", index])];
    [nine addObject:[PeerlessFakeDocument documentWithPath:@"items/t" exists:YES fromCache:NO hasPendingWrites:YES
                                                      data:TooDeep(@"t", 0).data]];
    [listener send:[PeerlessFakeQuerySnapshot snapshotFromCache:NO hasPendingWrites:YES documents:nine]];
    Check(wrong, @"the error's code", @"-1", [listener.errors componentsJoinedByString:@" "]);
    Check(wrong, @"after a pending result of nine that failed to encode",
          @"base valid 0, of 4 documents; seen 1, pending 1, from cache 0; sent 6; back-off 0/0", StateText(listener.state));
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
    NSString *nothing = @"base valid 0, of 0 documents; seen 0, pending 0, from cache 0; sent 0; back-off 0/0";
    PLSTestListener *asked = Listen(ADAME_PEERLESS_FRAMES_FULL, wrong);
    [asked server:ABC()];
    [asked server:@[DocN(@"b", 2, 1)]];
    Check(wrong, @"frames = full", nothing, StateText(asked.state));
    // The entry point without `frames` is full frames too.
    PLSTestListener *old = ListenThroughTheOldEntryPoint(NO, wrong);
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
// outnumber the result: for documents changed in place, when more than half of the result changed. One with more
// structural changes than a frame holds was paid for and then sent in full, so it is large as well when those changes
// are more than a quarter of the result.
static void AChangeListIsLargeWhenItsEntriesAndCarriedDocumentsOutnumberTheResult(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const NSUInteger max = AdamEPeerlessMaxStructuralChanges, top = (NSUInteger)INT32_MAX;
    const struct {
        NSUInteger changes, carried, structural, size;
        BOOL large;
    } rows[] = {
        {0, 0, 0, 0, NO}, // nothing changed but where the result came from
        {0, 0, 0, 1000, NO},
        {1, 1, 0, 1000, NO},
        // Changed in place: exactly half is not large, one more is.
        {500, 500, 0, 1000, NO},
        {501, 501, 0, 1000, YES},
        {500, 500, 0, 999, YES},
        {1, 1, 0, 2, NO},
        {1, 1, 0, 1, YES},
        {2, 2, 0, 4, NO},
        {3, 3, 0, 4, YES},
        {750, 750, 0, 1000, YES},
        {1000, 1000, 0, 1000, YES},
        // Removals carry nothing, but the list itself was the cost: as many as the result keeps is not large.
        {3, 0, 3, 5, NO},
        {5, 0, 5, 5, NO},
        {6, 0, 6, 5, YES},
        {7, 0, 7, 1, YES},
        {1, 0, 1, 1, NO},
        {1, 0, 1, 0, YES}, // a result emptied by removals (which the listener never asks about)
        {2, 0, 2, 0, YES},
        // A full limit query lists two changes (one out, one in) for every document it carries.
        {2, 1, 2, 4, NO},
        {2, 1, 2, 3, NO},
        {2, 1, 2, 2, YES},
        {4, 2, 4, 6, NO},
        {4, 2, 4, 5, YES},
        // More documents changed in place than a frame holds structural changes is judged like any other list.
        {max + 1, max + 1, 0, top, NO},
        {max + 1, max + 1, 0, 2 * max + 2, NO},
        {max + 1, max + 1, 0, 2 * max + 1, YES},
        {max, max, 0, 2 * max, NO},
        {max, max, 0, 2 * max - 1, YES},
        // And so is one with as many structural changes as a frame holds.
        {max, 0, max, top, NO},
        {max, 0, max, max, NO},
        {max, 0, max, max - 1, YES},
        {max, 512, max, 4 * max - 1, NO},
        // One more structural change, and the list is large from a quarter of the result.
        {max + 1, 0, max + 1, top, NO},
        {max + 1, 0, max + 1, 4 * (max + 1), NO},
        {max + 1, 0, max + 1, 4 * (max + 1) - 1, YES},
        {max + 1, 512, max + 1, 4 * (max + 1), NO},
        {max + 1, 512, max + 1, 4 * (max + 1) - 1, YES},
        {max + 1, 0, max + 1, max + 1, YES},
        // What makes any list large makes that one large too.
        {4025, 4025, max + 1, 4 * (max + 1), YES},
        // Counts near the top of an int don't overflow into the wrong answer.
        {max, top, 0, top, YES},
        {1, top, 0, top, YES},
        {1, top - 1, 0, top, NO},
        {top, top, 0, top, YES},
        {top, 0, top, top, YES},
        // iOS only: the counts are NSUIntegers, and the top of a 32-bit one is no boundary either.
        {(NSUInteger)UINT32_MAX, 1, 0, (NSUInteger)UINT32_MAX, YES},
        {(NSUInteger)UINT32_MAX, 0, 0, (NSUInteger)UINT32_MAX, NO},
        {(NSUInteger)UINT32_MAX, (NSUInteger)UINT32_MAX, 0, (NSUInteger)UINT32_MAX, YES},
        {(NSUInteger)UINT32_MAX, 0, (NSUInteger)UINT32_MAX, (NSUInteger)UINT32_MAX, YES},
    };
    for (size_t index = 0; index < sizeof rows / sizeof rows[0]; index++) {
        BOOL large = adame_peerless_testing_changes_large(rows[index].changes, rows[index].carried,
                                                          rows[index].structural, rows[index].size);
        if (large != rows[index].large)
            [wrong addObject:[NSString stringWithFormat:@"%lu changes, %lu of them structural, carrying %lu of %lu: "
                              @"expected %d, actual %d", (unsigned long)rows[index].changes,
                              (unsigned long)rows[index].structural, (unsigned long)rows[index].carried,
                              (unsigned long)rows[index].size, rows[index].large, large]];
    }
    Record(@"a change list is large when its entries and carried documents outnumber the result", wrong);
}

// The longest change list sent for a snapshot the app isn't shown: a quarter of the result, and never less than 32.
static void TheLongestListSentForASnapshotNotShownIsAQuarterOfTheResultAndAtLeast32(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const struct { NSUInteger size, longest; } rows[] = {
        {0, 32}, {1, 32}, {32, 32}, {100, 32}, {128, 32}, {131, 32}, // a quarter is 32 or less
        {132, 33}, {135, 33}, {136, 34}, // and here more: rounded down
        {200, 50}, {1000, 250}, {4096, 1024}, {100000, 25000},
    };
    for (size_t index = 0; index < sizeof rows / sizeof rows[0]; index++)
        CheckInt(wrong, [NSString stringWithFormat:@"over a result of %lu", (unsigned long)rows[index].size],
                 (long long)rows[index].longest,
                 (long long)adame_peerless_testing_max_not_raised_changes(rows[index].size));
    Record(@"the longest list sent for a snapshot not shown is a quarter of the result, and at least 32", wrong);
}

// After one more large list: 1, 2, 4, and 4 from then on.
static void TheBackOffDoublesFromOneAndStopsAtFour(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSMutableArray<NSString *> *steps = [NSMutableArray array];
    int backoff = 0;
    for (int step = 0; step < 8; step++) {
        backoff = adame_peerless_testing_next_backoff(backoff);
        [steps addObject:[NSString stringWithFormat:@"%d", backoff]];
    }
    Check(wrong, @"steps", @"1 2 4 4 4 4 4 4", [steps componentsJoinedByString:@" "]);
    // Whatever it is given, it never answers more than the cap, and never less than one.
    for (int given = 0; given <= 32; given++) {
        int next = adame_peerless_testing_next_backoff(given);
        CheckTrue(wrong, [NSString stringWithFormat:@"after %d: %d", given, next], next >= 1 && next <= 4);
    }
    CheckInt(wrong, @"after 3", 4, adame_peerless_testing_next_backoff(3));
    CheckInt(wrong, @"after 9", 4, adame_peerless_testing_next_backoff(9));
    Record(@"the back-off doubles from one and stops at four", wrong);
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

// A snapshot that changes nothing but where the result came from, for an app that didn't ask to hear of that: nothing
// is sent for it.
static void SendNothing(PLSTestListener *listener) {
    PeerlessFakeQuerySnapshot *snapshot =
        [PeerlessFakeQuerySnapshot snapshotFromCache:!listener.state.prevFromCache hasPendingWrites:NO
                                           documents:@[Stray(@"a"), Stray(@"b"), Stray(@"c")]];
    snapshot.changes = @[];
    [listener sendUnchecked:snapshot];
}

// A small changes-only frame: the first document changed in place.
static void SendSmallChanges(PLSTestListener *listener) {
    PeerlessFakeQuerySnapshot *snapshot = Three(@{@"n": @((long long)listener.frames.count)}, NO);
    snapshot.changes = @[[PeerlessFakeChange changeFromIndex:0 toIndex:0 document:snapshot.held[0]]];
    [listener sendUnchecked:snapshot];
}

static const size_t PLSSmallestBuffer = 64 * 1024;

// A changes-only frame whose one document, changed in place, holds `megabytes` MB.
static void SendLargeChanges(PLSTestListener *listener, NSUInteger megabytes) {
    PeerlessFakeQuerySnapshot *snapshot = Three(@{@"b": [NSMutableData dataWithLength:megabytes * 1024 * 1024]}, NO);
    snapshot.changes = @[[PeerlessFakeChange changeFromIndex:0 toIndex:0 document:snapshot.held[0]]];
    [listener sendUnchecked:snapshot];
}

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
        SendSmallFull(listener);
    CheckInt(wrong, @"the buffer after seven small full frames", (long long)large, (long long)listener.state.writerCapacity);
    SendSmallFull(listener);
    CheckInt(wrong, @"the buffer after the eighth", (long long)PLSSmallestBuffer, (long long)listener.state.writerCapacity);
    SendSmallFull(listener);
    SendSmallChanges(listener);
    SendSmallFull(listener);
    Check(wrong, @"kinds", [Repeated(@"F", 10) stringByAppendingString:@"CF"], listener.kinds);
    CheckInt(wrong, @"the buffer at the end", (long long)PLSSmallestBuffer, (long long)listener.state.writerCapacity);
    Record(@"small full frames still shrink the buffer in changes mode", wrong);
}

// A small full frame says that the result is small now. The changes-only frames after it go on with the run it started,
// in any mixture with more small full frames: eight small frames in a row, the first of them a full one.
static void ChangesFramesContinueARunThatASmallFullFrameStarted(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    SendLargeFull(listener);
    size_t large = listener.state.writerCapacity;
    for (int frame = 0; frame < 20; frame++)
        SendSmallChanges(listener); // before a small full frame they count for nothing
    for (int frame = 0; frame < 4; frame++)
        SendSmallFull(listener);
    for (int frame = 0; frame < 3; frame++)
        SendSmallChanges(listener);
    CheckInt(wrong, @"the buffer after four small full frames and three changes-only frames", (long long)large,
             (long long)listener.state.writerCapacity);
    SendSmallChanges(listener);
    CheckInt(wrong, @"the buffer after the eighth small frame", (long long)PLSSmallestBuffer,
             (long long)listener.state.writerCapacity);
    Check(wrong, @"kinds", [NSString stringWithFormat:@"F%@FFFFCCCC", Repeated(@"C", 20)], listener.kinds);
    Record(@"changes-only frames continue a run that a small full frame started", wrong);
}

// A large result, then one of a few documents that is updated one document at a time from then on. The one full frame
// is all a listener of changes-only frames sends for the small result, and the buffer is given back all the same.
static void AResultThatShrankAndIsThenUpdatedDocumentByDocumentGivesItsBufferBack(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    SendLargeFull(listener);
    size_t large = listener.state.writerCapacity;
    CheckTrue(wrong, @"the buffer grew for the large result", large >= 3 * 1024 * 1024);
    SendSmallFull(listener);
    for (int update = 1; update <= 8; update++) {
        SendSmallChanges(listener);
        CheckInt(wrong, [NSString stringWithFormat:@"the buffer after %d updates", update],
                 (long long)(update < 7 ? large : PLSSmallestBuffer), (long long)listener.state.writerCapacity);
    }
    Check(wrong, @"kinds", @"FFCCCCCCCC", listener.kinds);

    // A changes-only frame that needs a quarter of the buffer or more shows that the buffer is in use, as a full frame
    // of that size does: it ends the run, and no changes-only frame starts another.
    PLSTestListener *used = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    SendLargeFull(used);
    SendSmallFull(used);
    for (int update = 0; update < 5; update++)
        SendSmallChanges(used);
    SendLargeChanges(used, 2);
    for (int update = 0; update < 20; update++)
        SendSmallChanges(used);
    CheckInt(wrong, @"the buffer after a large changes-only frame and 20 small ones", (long long)large,
             (long long)used.state.writerCapacity);
    SendSmallFull(used);
    for (int update = 0; update < 7; update++)
        SendSmallChanges(used);
    CheckInt(wrong, @"the buffer after a small full frame and seven updates", (long long)PLSSmallestBuffer,
             (long long)used.state.writerCapacity);
    Check(wrong, @"kinds with a large changes-only frame", [NSString stringWithFormat:@"FF%@F%@", Repeated(@"C", 26),
                                                            Repeated(@"C", 7)], used.kinds);
    Record(@"a result that shrank and is then updated document by document gives its buffer back", wrong);
}

// A callback that sends nothing wrote nothing, so there is no frame to measure the buffer by: it neither adds to a run
// of small full frames nor ends it, and it leaves the buffer as it is.
static void ACallbackThatSendsNothingNeitherCountsNorRestartsTheCount(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    SendLargeFull(listener);
    size_t large = listener.state.writerCapacity;
    for (int frame = 0; frame < 4; frame++)
        SendSmallFull(listener);
    for (int callback = 0; callback < 20; callback++)
        SendNothing(listener);
    for (int frame = 0; frame < 3; frame++)
        SendSmallFull(listener);
    CheckInt(wrong, @"the buffer after seven small full frames with 20 callbacks that sent nothing among them",
             (long long)large, (long long)listener.state.writerCapacity);
    SendNothing(listener);
    CheckInt(wrong, @"the buffer after one more callback that sent nothing", (long long)large,
             (long long)listener.state.writerCapacity);
    SendSmallFull(listener); // the eighth small full frame
    CheckInt(wrong, @"the buffer after the eighth small full frame", (long long)PLSSmallestBuffer,
             (long long)listener.state.writerCapacity);
    Check(wrong, @"kinds", [NSString stringWithFormat:@"FFFFF%@FFF-F", Repeated(@"-", 20)], listener.kinds);
    CheckInt(wrong, @"frames", 9, (long long)listener.frames.count);
    CheckInt(wrong, @"sent", 9, listener.state.sent);
    Record(@"a callback that sends nothing neither counts nor restarts the count", wrong);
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
    CheckInt(wrong, @"reads of its other change list", 0, (long long)listener.lastSnapshot.changesWithoutMetadataReads);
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
        CheckInt(wrong, @"adame_peerless_listen_query: reads of either change list", 0,
                 (long long)(first.documentChangesReads + second.documentChangesReads + first.changesWithoutMetadataReads
                             + second.changesWithoutMetadataReads));
        // Registered with Firestore exactly as the app asked: without metadata changes here, and with them below.
        CheckTrue(wrong, @"adame_peerless_listen_query: registered without metadata changes", !query.includedMetadataChanges);
    }
    PeerlessFakeQuery *asking = [PeerlessFakeQuery new];
    listener = adame_peerless_listen_query((__bridge void *)asking, (__bridge void *)queryFrames, CollectFrame, CollectError,
                                           0, 1, NULL, 0, NULL);
    CheckTrue(wrong, @"adame_peerless_listen_query: registered with metadata changes when the app asked for them",
              listener != NULL && asking.includedMetadataChanges);
    if (listener != NULL)
        adame_peerless_listener_remove(listener, NULL);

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

// ---- Which snapshots the app is shown. The listener is registered with metadata changes whatever the app asked for,
// so it hears every snapshot of the view, and the shim decides by Firestore's own rule which of them an app that
// asked for none would have been raised for. ----

// An app that asked for metadata changes is shown every snapshot, as Firestore would show it: nothing is asked of the
// list without them, no frame says "not raised", and no callback sends nothing.
static void AnAppThatAskedForMetadataChangesIsShownEverySnapshot(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const int modes[] = {ADAME_PEERLESS_FRAMES_CHANGES, ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS};
    for (size_t index = 0; index < sizeof modes / sizeof modes[0]; index++) {
        const int mode = modes[index];
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"frames %d: %@", mode, what];
        };
        PLSTestListener *listener = ListenWithMetadata(mode, wrong);
        [listener cache:ABC()];
        [listener server:@[]];                   // the sync state alone
        [listener local:@[Pending(@"c", 3, 0)]]; // a write that changes no data
        [listener server:@[Doc(@"c", 3)]];       // its acknowledgement
        [listener local:@[Pending(@"a", 1, 5)]]; // a write that changes data
        [listener server:@[DocN(@"a", 1, 5)]];   // its acknowledgement
        Check(wrong, row(@"kinds"), @"FCCCCC", listener.kinds);
        Check(wrong, row(@"asked"), @"011111", listener.asked);
        CheckInt(wrong, row(@"frames"), 6, (long long)listener.frames.count);
        Check(wrong, row(@"the result"), @"items/a=5 items/b=0 items/c=0", listener.result);
    }
    Record(@"an app that asked for metadata changes is shown every snapshot", wrong);
}

// Each way the shim finds out whether an app that asked for no metadata changes is shown a snapshot, in one listener's
// life. What it decides is held against Firestore's own list at every step by the test listener.
static void WhichSnapshotsTheAppIsShownIsFirestoresOwnRule(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    // The first snapshot is shown whatever it holds: here a result from cache with a write pending.
    [listener cache:@[Pending(@"a", 1, 0), Doc(@"b", 2), Doc(@"c", 3)]];
    // A document added while that write is pending. A list with an addition in it is never one of pending state
    // alone, so Firestore's other list isn't asked for.
    [listener cache:@[Doc(@"d", 4)]];
    Check(wrong, @"kinds after an addition around a pending write", @"FC", listener.kinds);
    // The write is acknowledged as the result becomes current: only the document's pending state changed, which only
    // Firestore's other list can say. Not shown, and sent for .NET to keep.
    [listener server:@[Doc(@"a", 1)]];
    Check(wrong, @"kinds after an acknowledgement", @"FCN", listener.kinds);
    // Nothing pending before or after, and the same sync state: the snapshot exists because a document changed.
    [listener server:@[DocN(@"b", 2, 1)]];
    Check(wrong, @"kinds after a change with nothing pending", @"FCNC", listener.kinds);
    // The result goes back to the cache and a document changes with it: with nothing pending on either side that
    // change is a real one.
    [listener cache:@[DocN(@"c", 3, 1)]];
    Check(wrong, @"kinds after a change with the sync state", @"FCNCC", listener.kinds);
    // Back to the server with no document changed: not shown, and nothing to send.
    [listener server:@[]];
    Check(wrong, @"kinds after the sync state alone", @"FCNCC-", listener.kinds);
    // A write that changes its document's data, where it is: with a write pending only Firestore's other list says
    // that it is shown.
    [listener local:@[Pending(@"b", 2, 9)]];
    Check(wrong, @"kinds after a write that changes data", @"FCNCC-C", listener.kinds);
    // A second write, of the value its document has, while the first is pending: not shown.
    [listener local:@[Pending(@"c", 3, 1)]];
    Check(wrong, @"kinds after a write that changes none", @"FCNCC-CN", listener.kinds);
    // The first is acknowledged with other data than was written, as a server timestamp is: shown, in a snapshot that
    // still has the second pending.
    [listener server:@[DocN(@"b", 2, 10)]];
    CheckTrue(wrong, @"still pending", listener.lastSnapshot.metadata.hasPendingWrites);
    Check(wrong, @"kinds after an acknowledgement that changes data", @"FCNCC-CNC", listener.kinds);
    [listener server:@[DocN(@"c", 3, 1)]];
    Check(wrong, @"kinds", @"FCNCC-CNCN", listener.kinds);
    Check(wrong, @"asked", @"01b111bbbb", listener.asked);
    Check(wrong, @"the result", @"items/a=0 items/b=10 items/c=1 items/d=0", listener.result);
    CheckInt(wrong, @"frames", 9, (long long)listener.frames.count);
    Record(@"which snapshots the app is shown is Firestore's own rule", wrong);
}

// The first snapshot is shown whatever it holds, and so one that holds nothing: a query without results still tells
// the app so. No list says that, since the first snapshot's lists are as empty as its result. What follows it on an
// empty result is the sync state alone, which the app isn't shown, and then whatever is added, in full.
static void AnEmptyFirstSnapshotIsShown(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const int modes[] = {ADAME_PEERLESS_FRAMES_CHANGES, ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS};
    for (size_t index = 0; index < sizeof modes / sizeof modes[0]; index++) {
        const int mode = modes[index];
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"frames %d: %@", mode, what];
        };
        PLSTestListener *listener = Listen(mode, wrong);
        [listener cache:@[]];
        Check(wrong, row(@"kinds after an empty first snapshot"), @"F", listener.kinds);
        CheckInt(wrong, row(@"frames"), 1, (long long)listener.frames.count);
        CheckInt(wrong, row(@"sent"), 1, listener.state.sent);
        CheckTrue(wrong, row(@"the empty result is a base"), listener.state.baseValid);
        CheckInt(wrong, row(@"documents"), 0, listener.state.baseCount);
        Check(wrong, row(@"asked"), @"0", listener.asked);
        [listener server:@[]];
        Check(wrong, row(@"kinds after the sync state alone"), @"F-", listener.kinds);
        Check(wrong, row(@"asked for it"), @"0w", listener.asked);
        CheckTrue(wrong, row(@"the base stands"), listener.state.baseValid);
        [listener server:@[Doc(@"a", 1)]];
        Check(wrong, row(@"kinds"), @"F-F", listener.kinds);
        Check(wrong, row(@"asked, to the end"), @"0w0", listener.asked);
        Check(wrong, row(@"the result"), @"items/a=0", listener.result);
    }
    Record(@"an empty first snapshot is shown", wrong);
}

// Why the listener hears metadata changes at all. Firestore on iOS calls the integer 1 and the double 1.0 equal, so a
// write of one over the other changes, to it, only the document's pending state, and a listener registered without
// metadata changes would never be handed the document that now holds the double. .NET would go on showing the
// integer, in this snapshot and in every later one built on it.
static void AValueFirestoreCallsEqualStillReachesDotNet(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:@[DocN(@"a", 1, 1), Doc(@"b", 2)]];
    Check(wrong, @"the result at first", @"items/a=1 items/b=0", listener.result);
    [listener local:@[PendingReal(@"a", 1, 1.0)]];
    CheckInt(wrong, @"the write's list without metadata changes", 0,
             (long long)listener.lastSnapshot.changesWithoutMetadata.count);
    Check(wrong, @"kinds after the write", @"FN", listener.kinds);
    Check(wrong, @"the write's changes", @"M0>0", listener.lastChanges);
    Check(wrong, @"the result after the write", @"items/a=1.0p items/b=0", listener.result);
    [listener server:@[DocReal(@"a", 1, 1.0)]];
    Check(wrong, @"kinds after the acknowledgement", @"FNN", listener.kinds);
    Check(wrong, @"the result after the acknowledgement", @"items/a=1.0 items/b=0", listener.result);
    // The next snapshot the app is shown is built on a result that has the double.
    [listener server:@[DocN(@"b", 2, 3)]];
    Check(wrong, @"kinds", @"FNNC", listener.kinds);
    Check(wrong, @"what the last frame carries", @"items/b", listener.lastCarried);
    Check(wrong, @"the result the app is shown", @"items/a=1.0 items/b=3", listener.result);
    Record(@"a value Firestore calls equal still reaches .NET", wrong);
}

// Each document a frame carries has its own pending writes, the frame has its snapshot's, and a document the frame
// doesn't carry keeps the ones it had.
static void EachCarriedDocumentHasItsOwnPendingWrites(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    // Two writes at once, one of which changes its document's data.
    [listener local:@[Pending(@"a", 1, 1), Pending(@"b", 2, 0)]];
    Check(wrong, @"the result after two writes", @"items/a=1p items/b=0p items/c=0", listener.result);
    // The server changes the third document while both are pending: the snapshot has pending writes, and the one
    // document its frame carries has none.
    [listener server:@[DocN(@"c", 3, 1)]];
    CheckTrue(wrong, @"the server's change is in a snapshot with pending writes", listener.lastSnapshot.metadata.hasPendingWrites);
    Check(wrong, @"what its frame carries", @"items/c", listener.lastCarried);
    Check(wrong, @"the result after the server's change", @"items/a=1p items/b=0p items/c=1", listener.result);
    // One write acknowledged: its document is carried without pending writes in a snapshot that still has them.
    [listener server:@[DocN(@"a", 1, 1)]];
    CheckTrue(wrong, @"the first acknowledgement is in a snapshot with pending writes", listener.lastSnapshot.metadata.hasPendingWrites);
    Check(wrong, @"the result after the first acknowledgement", @"items/a=1 items/b=0p items/c=1", listener.result);
    [listener server:@[Doc(@"b", 2)]];
    CheckTrue(wrong, @"the second leaves nothing pending", !listener.lastSnapshot.metadata.hasPendingWrites);
    Check(wrong, @"the result after the second", @"items/a=1 items/b=0 items/c=1", listener.result);
    Check(wrong, @"kinds", @"FCCNN", listener.kinds);
    Record(@"each carried document has its own pending writes", wrong);
}

// A frame the app isn't shown is pure overhead to it, worth sending only because it keeps the base: for a list of up to
// a quarter of the result, and always for one of up to 32, which is the longest over the 100 documents here. A longer
// one is not sent: no document of the list is read, the base is given up, and the next snapshot the app is shown is a
// full frame.
static void AnAcknowledgementIsSentOnlyWhenItIsShort(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    NSArray<PLSDoc *> * (^written)(NSUInteger, BOOL) = ^(NSUInteger count, BOOL pending) {
        NSArray<PLSDoc *> *documents = Docs(count, 0);
        for (PLSDoc *document in documents)
            document.pending = pending;
        return documents;
    };
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:Docs(100, 0)];
    // 32 writes of the values their documents have, and their acknowledgement.
    [listener local:written(32, YES)];
    Check(wrong, @"kinds after 32 writes", @"FN", listener.kinds);
    CheckInt(wrong, @"changes sent for 32 writes", 32, (long long)listener.lastChangeCount);
    [listener server:written(32, NO)];
    Check(wrong, @"kinds after their acknowledgement", @"FNN", listener.kinds);
    // 33.
    [listener local:written(33, YES)];
    Check(wrong, @"kinds after 33 writes", @"FNN-", listener.kinds);
    CheckTrue(wrong, @"the base is given up", !listener.state.baseValid);
    CheckInt(wrong, @"documents read from a list that isn't sent", 0, (long long)DocumentReads(listener.lastSnapshot));
    CheckInt(wrong, @"reads of the documents for it", 0, (long long)listener.lastSnapshot.documentsReads);
    // Their acknowledgement has no base to be sent on, and isn't shown either.
    [listener server:written(33, NO)];
    Check(wrong, @"kinds after their acknowledgement", @"FNN--", listener.kinds);
    CheckInt(wrong, @"sent", 3, listener.state.sent);
    // Then the sync state alone, which replaces no document. A callback that sends nothing for such a snapshot leaves
    // the base as valid as it was, and here it wasn't: .NET's result is still the one from before the 33 writes.
    [listener cache:@[]];
    Check(wrong, @"kinds after the sync state alone, with no base", @"FNN---", listener.kinds);
    CheckTrue(wrong, @"a callback that sends nothing makes no base", !listener.state.baseValid);
    CheckInt(wrong, @"sent after it", 3, listener.state.sent);
    [listener cache:@[DocN(@"d99", 99, 1)]];
    [listener cache:@[DocN(@"d98", 98, 1)]];
    Check(wrong, @"kinds", @"FNN---FC", listener.kinds);
    Check(wrong, @"asked", @"0bbbww01", listener.asked);
    Record(@"an acknowledgement is sent only when it is short", wrong);
}

// The same batch of a result written and acknowledged, again and again, by an app that didn't ask for metadata changes.
// What each callback asks Firestore for is as much a part of this as what it sends: a list of most of a result costs
// about what its full frame does.
//
// Up to a quarter of the result (or 32), a write and its acknowledgement are two changes-only frames, for which each
// snapshot is asked for both lists. Beyond that, the first write is a changes-only frame too. Its acknowledgement is
// asked only whether the app is shown it, not for the list that would be too long to send, and nothing is sent. From
// then on each write is a full frame, asked only whether the app is shown it: there is no base to build on.
static void EachRoundOfAWriteAndItsAcknowledgementAsksForNoListItWillNotSend(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    const struct { NSUInteger size, written; BOOL kept; const char *what; } rows[] = {
        {100, 1, YES, "one of 100"},
        {100, 32, YES, "32 of 100"},
        {100, 33, NO, "33 of 100"},
        {100, 100, NO, "all of 100"},
        {200, 1, YES, "one of 200"},
        {200, 32, YES, "32 of 200"},
        {200, 33, YES, "33 of 200"},
        {200, 50, YES, "a quarter of 200"},
        {200, 51, NO, "just over a quarter of 200"},
        {200, 100, NO, "half of 200"},
        {200, 200, NO, "all of 200"},
        {1000, 250, YES, "a quarter of 1,000"},
        {1000, 251, NO, "just over a quarter of 1,000"},
    };
    const int modes[] = {ADAME_PEERLESS_FRAMES_CHANGES, ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS};
    const int rounds = 4;
    for (size_t index = 0; index < sizeof rows / sizeof rows[0] * 2; index++) {
        const NSUInteger size = rows[index / 2].size, written = rows[index / 2].written;
        const BOOL kept = rows[index / 2].kept;
        const char *batch = rows[index / 2].what;
        const int mode = modes[index % 2];
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"%s, frames %d: %@", batch, mode, what];
        };
        // Changing all of a result is a large list, after which the next snapshot that could be built on a base is to
        // be sent in full. The first acknowledgement is that one. It sends nothing and loses the base, so the second
        // write is the full frame that uses the back-off up, and no list is long enough to start another: from there
        // on none is asked for but the one that says whether the app is shown the snapshot.
        const BOOL large = 2 * written > size && mode == ADAME_PEERLESS_FRAMES_CHANGES;
        PLSTestListener *listener = Listen(mode, wrong);
        [listener server:Docs(size, 0)];
        for (int round = 1; round <= rounds; round++) {
            NSArray<PLSDoc *> *writes = Docs(written, round);
            for (PLSDoc *document in writes)
                document.pending = YES;
            [listener local:writes];
            NSString *write = [NSString stringWithFormat:@"write %d: ", round];
            CheckInt(wrong, row([write stringByAppendingString:@"the entries remembered"]), (long long)written,
                     (long long)listener.state.prevPendingEntries);
            Check(wrong, row([write stringByAppendingString:@"back-off"]), !large ? @"0/0" : round == 1 ? @"1/1" : @"0/1",
                  listener.backOff);
            CheckTrue(wrong, row([write stringByAppendingString:@"it is a base"]), listener.state.baseValid);
            [listener server:Docs(written, round)];
            NSString *acknowledgement = [NSString stringWithFormat:@"acknowledgement %d: ", round];
            CheckInt(wrong, row([acknowledgement stringByAppendingString:@"the entries remembered"]), 0,
                     (long long)listener.state.prevPendingEntries);
            Check(wrong, row([acknowledgement stringByAppendingString:@"back-off"]),
                  !large ? @"0/0" : round == 1 ? @"1/1" : @"0/1", listener.backOff);
            CheckInt(wrong, row([acknowledgement stringByAppendingString:@"whether it leaves a base"]), kept,
                     listener.state.baseValid);
            CheckInt(wrong, row([acknowledgement stringByAppendingString:@"documents read from its list"]),
                     kept ? (long long)written : 0, (long long)DocumentReads(listener.lastSnapshot));
        }
        Check(wrong, row(@"kinds"), kept ? @"FCNCNCNCN" : @"FC-F-F-F-", listener.kinds);
        Check(wrong, row(@"asked"), kept ? @"0bbbbbbbb" : @"0bwwwwwww", listener.asked);
        // The next two changes of one document. The first has a base if the acknowledgements were sent.
        [listener server:@[DocN(@"d0", 0, 100)]];
        [listener server:@[DocN(@"d0", 0, 101)]];
        Check(wrong, row(@"kinds after two changes of one document"), kept ? @"CC" : @"FC", Last(listener.kinds, 2));
        Check(wrong, row(@"asked for them"), kept ? @"11" : @"01", Last(listener.asked, 2));
        Check(wrong, row(@"back-off at the end"), @"0/0", listener.backOff);
    }

    // An app that asked for metadata changes is shown every acknowledgement, so there is nothing to find out first.
    for (size_t index = 0; index < 2; index++) {
        PLSTestListener *listener = ListenWithMetadata(modes[index], wrong);
        [listener server:Docs(200, 0)];
        for (int round = 1; round <= rounds; round++) {
            NSArray<PLSDoc *> *writes = Docs(100, round);
            for (PLSDoc *document in writes)
                document.pending = YES;
            [listener local:writes];
            [listener server:Docs(100, round)];
        }
        NSString *what = [NSString stringWithFormat:@"half of 200 with metadata changes, frames %d", modes[index]];
        Check(wrong, [what stringByAppendingString:@": kinds"], @"FCCCCCCCC", listener.kinds);
        Check(wrong, [what stringByAppendingString:@": asked"], @"011111111", listener.asked);
    }
    Record(@"each round of a write and its acknowledgement asks for no list it will not send", wrong);
}

// What is remembered of a long change list holds for the one snapshot that follows it, and decides only which list that
// snapshot is asked for first. Whatever the answer, the app is shown what Firestore would have shown it (which the
// test listener checks of every callback).
static void ALongListOfAPendingSnapshotDecidesOnlyWhatTheNextIsAskedFirst(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    // `count` documents of a result, from the `from`th on, with a write of `n` pending.
    NSArray<PLSDoc *> * (^writes)(NSUInteger, NSUInteger, long long) = ^(NSUInteger from, NSUInteger count, long long n) {
        NSArray<PLSDoc *> *documents = DocsFrom(from, count, n);
        for (PLSDoc *document in documents)
            document.pending = YES;
        return documents;
    };
    const int modes[] = {ADAME_PEERLESS_FRAMES_CHANGES, ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS};
    for (size_t index = 0; index < 2; index++) {
        const int mode = modes[index];
        NSString *(^row)(NSString *) = ^(NSString *what) {
            return [NSString stringWithFormat:@"frames %d, %@", mode, what];
        };
        void (^check)(NSString *, PLSTestListener *, NSString *, NSString *, long long) =
            ^(NSString *what, PLSTestListener *listener, NSString *kinds, NSString *asked, long long entries) {
            Check(wrong, row([what stringByAppendingString:@": kinds"]), kinds, listener.kinds);
            Check(wrong, row([what stringByAppendingString:@": asked"]), asked, listener.asked);
            CheckInt(wrong, row([what stringByAppendingString:@": the entries remembered"]), entries,
                     (long long)listener.state.prevPendingEntries);
        };
        // Every script starts from a result of 200 and a batch of 90 of them: a list too long for its acknowledgement
        // to be sent, and not a large one, which would make the listener back off.
        PLSTestListener *(^afterABatch)(void) = ^{
            PLSTestListener *listener = Listen(mode, wrong);
            [listener server:Docs(200, 0)];
            [listener local:writes(0, 90, 1)];
            check(@"after a batch of 90", listener, @"FC", @"0b", 90);
            return listener;
        };

        // The acknowledgement comes with a change of the server's: shown, so it is asked for the other list as well,
        // and neither of them twice.
        PLSTestListener *listener = afterABatch();
        [listener server:[Docs(90, 1) arrayByAddingObject:DocN(@"d150", 150, 7)]];
        check(@"an acknowledgement with a change in it", listener, @"FCC", @"0bb", 0);
        CheckInt(wrong, row(@"an acknowledgement with a change in it: changes"), 91, (long long)listener.lastChangeCount);

        // The list that says whether the app is shown it can't be built: shown.
        listener = afterABatch();
        PeerlessFakeQuerySnapshot *acknowledged = [listener.view apply:Docs(90, 1) from:PLSSourceServer];
        acknowledged.changesWithoutMetadataFailure = Unreadable();
        [listener send:acknowledged];
        check(@"an acknowledgement whose list can't be built", listener, @"FCC", @"0bb", 0);
        // Nor can the other one: shown, and in full.
        listener = afterABatch();
        acknowledged = [listener.view apply:Docs(90, 1) from:PLSSourceServer];
        acknowledged.changesFailure = Unreadable();
        [listener send:acknowledged];
        check(@"an acknowledgement with neither list to be had", listener, @"FCF", @"0bb", 0);

        // The acknowledgement comes with a document that is new to the result. Another size says that the app is shown
        // it, so only the list a frame is built from is asked for.
        listener = afterABatch();
        [listener server:[Docs(90, 1) arrayByAddingObject:DocN(@"d200", 200, 7)]];
        check(@"an acknowledgement with a new document in it", listener, @"FCC", @"0b1", 0);

        // One more write before the acknowledgement: shown, and its own short list is what is remembered then. So the
        // acknowledgement of all 91 is asked for its list, which turns out too long to send.
        listener = afterABatch();
        [listener local:writes(150, 1, 2)];
        check(@"a second write", listener, @"FCC", @"0bb", 1);
        Check(wrong, row(@"a second write: what its frame carries"), @"items/d150", listener.lastCarried);
        [listener server:[Docs(90, 1) arrayByAddingObject:DocN(@"d150", 150, 2)]];
        check(@"the acknowledgement of both", listener, @"FCC-", @"0bbb", 0);
        CheckTrue(wrong, row(@"the acknowledgement of both: no base"), !listener.state.baseValid);
        CheckInt(wrong, row(@"the acknowledgement of both: documents read from its list"), 0,
                 (long long)DocumentReads(listener.lastSnapshot));

        // Acknowledged in two halves. The first is asked only whether the app is shown it, and finds nothing, so
        // nothing is remembered of it. The second has no base to be built on.
        listener = afterABatch();
        [listener server:Docs(45, 1)];
        check(@"half of the acknowledgement", listener, @"FC-", @"0bw", 0);
        CheckTrue(wrong, row(@"half of the acknowledgement: it has writes pending"), listener.state.prevPending);
        [listener server:DocsFrom(45, 45, 1)];
        check(@"the other half", listener, @"FC--", @"0bww", 0);

        // A snapshot in between that has nothing pending, the acknowledgement itself: what follows it is asked for as
        // after any other.
        listener = afterABatch();
        [listener server:Docs(90, 1)];
        check(@"the acknowledgement", listener, @"FC-", @"0bw", 0);
        [listener server:@[DocN(@"d0", 0, 2)]];
        [listener local:writes(0, 1, 3)];
        [listener server:@[DocN(@"d0", 0, 3)]];
        check(@"a small write after it", listener, @"FC-FCN", @"0bw0bb", 0);

        // Writes that more than double the result: sent in full on the strength of its sizes, with neither list asked
        // for, so nothing is remembered. The acknowledgement is asked for its list, which is too long to send.
        listener = Listen(mode, wrong);
        [listener server:Docs(40, 0)];
        [listener local:writes(40, 60, 1)];
        check(@"writes that more than double the result", listener, @"FF", @"00", 0);
        [listener server:DocsFrom(40, 60, 1)];
        check(@"their acknowledgement", listener, @"FF-", @"00b", 0);

        // A write with no base to be built on, here because the snapshot before it came off the main thread, is asked
        // only whether the app is shown it. That list's length does as well.
        listener = Listen(mode, wrong);
        [listener server:Docs(200, 0)];
        listener.offMain = YES;
        [listener server:@[DocN(@"d199", 199, 1)]];
        listener.offMain = NO;
        [listener local:writes(0, 90, 1)];
        check(@"a write without a base", listener, @"FFF", @"0ww", 90);
        [listener server:Docs(90, 1)];
        check(@"its acknowledgement", listener, @"FFF-", @"0www", 0);

        // Off the main thread nothing is built on the snapshot before, so nothing that is remembered of it is used: the
        // acknowledgement there is asked only whether the app is shown it, as every snapshot there is.
        listener = afterABatch();
        listener.offMain = YES;
        [listener server:Docs(90, 1)];
        listener.offMain = NO;
        check(@"an acknowledgement off the main thread", listener, @"FC-", @"0bw", 0);
        // And a write there leaves its acknowledgement no base, on the main thread or off it.
        listener.offMain = YES;
        [listener local:writes(0, 90, 2)];
        listener.offMain = NO;
        check(@"a write off the main thread", listener, @"FC-F", @"0bww", 90);
        [listener server:Docs(90, 2)];
        check(@"its acknowledgement on it", listener, @"FC-F-", @"0bwww", 0);
        [listener server:@[DocN(@"d199", 199, 3)]];
        [listener server:@[DocN(@"d199", 199, 4)]];
        check(@"two changes after it", listener, @"FC-F-FC", @"0bwww01", 0);
    }

    // While backing off nothing is asked about but whether the app is shown the snapshot, and that list's length is
    // remembered. The last quiet snapshot is a write of 40 of the 100: with none left, its acknowledgement could be
    // asked for its list again, and isn't. The base it gives up wasn't lost to the back-off, so the full frame after
    // it uses up no quiet snapshot.
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES, wrong);
    [listener server:Docs(100, 0)];
    [listener server:Docs(100, 1)];
    Check(wrong, @"backing off: back-off after a large list", @"1/1", listener.backOff);
    [listener local:writes(0, 40, 2)];
    Check(wrong, @"backing off: back-off after the write", @"0/1", listener.backOff);
    CheckInt(wrong, @"backing off: the entries remembered", 40, (long long)listener.state.prevPendingEntries);
    [listener server:Docs(40, 2)];
    Check(wrong, @"backing off: back-off after its acknowledgement", @"0/1", listener.backOff);
    [listener server:@[DocN(@"d99", 99, 3)]];
    Check(wrong, @"backing off: back-off after the frame without a base", @"0/1", listener.backOff);
    Check(wrong, @"backing off: kinds", @"FCF-F", listener.kinds);
    Check(wrong, @"backing off: asked", @"01ww0", listener.asked);
    // Then a large list, which doubles the back-off as if none of this had been.
    [listener server:Docs(100, 4)];
    Check(wrong, @"backing off: back-off after the next large list", @"2/2", listener.backOff);
    Record(@"a long list of a pending snapshot decides only what the next is asked first", wrong);
}

// A list that contradicts its snapshot, for a snapshot of which it is still open whether the app is shown it: one
// with a write pending in it or in the snapshot before. Such a list is believed in nothing, so Firestore's own list
// without metadata changes decides. Shown, the snapshot goes in full. Not shown, nothing is sent and the base is given
// up: a frame that says "not raised" is as much a frame a decoder would refuse as any other. The same goes for a list
// that adds up but carries a document that contradicts the snapshot, which is found only once the list is to be sent.
static void AListThatContradictsASnapshotTheAppMayNotBeShownIsNeverSentAsChanges(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    // c as a change carries it, with what the view would never give it.
    PeerlessFakeDocument * (^carried)(BOOL, BOOL, BOOL) = ^(BOOL exists, BOOL fromCache, BOOL pending) {
        return [PeerlessFakeDocument documentWithPath:@"items/c" exists:exists fromCache:fromCache
                                     hasPendingWrites:pending data:exists ? @{@"n": @0LL} : nil];
    };
    // What is true of every snapshot here that is neither shown nor sent.
    void (^nothingSent)(NSString *, PLSTestListener *, NSString *, NSUInteger) =
        ^(NSString *what, PLSTestListener *listener, NSString *kinds, NSUInteger documentReads) {
        NSString *(^row)(NSString *) = ^(NSString *check) {
            return [NSString stringWithFormat:@"%@: %@", what, check];
        };
        Check(wrong, row(@"kinds"), kinds, listener.kinds);
        Check(wrong, row(@"asked"), @"b", Last(listener.asked, 1));
        CheckInt(wrong, row(@"errors"), 0, (long long)listener.errors.count);
        CheckTrue(wrong, row(@"the base is given up"), !listener.state.baseValid);
        CheckInt(wrong, row(@"sent"), (long long)kinds.length - 1, listener.state.sent);
        CheckInt(wrong, row(@"documents read from the list"), (long long)documentReads,
                 (long long)DocumentReads(listener.lastSnapshot));
        CheckInt(wrong, row(@"reads of the documents"), 0, (long long)listener.lastSnapshot.documentsReads);
        // The next snapshot the app is shown has no base, and is as good a base as any.
        [listener server:@[DocN(@"a", 1, 1)]];
        [listener server:@[DocN(@"a", 1, 2)]];
        Check(wrong, row(@"kinds after two more snapshots"), [kinds stringByAppendingString:@"FC"], listener.kinds);
    };

    // A write of the value its document has, which the app isn't shown, with an index past the end of the list.
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    PeerlessFakeQuerySnapshot *write = [listener.view apply:@[Pending(@"c", 3, 0)] from:PLSSourceLocal];
    write.changes = @[[PeerlessFakeChange changeFromIndex:3 toIndex:3 document:(PeerlessFakeDocument *)write.changes[0].held]];
    [listener send:write];
    nothingSent(@"a write that isn't shown, with an index past the end", listener, @"F-", 0);

    // The same list for a write that changes its document's data, which the app is shown.
    listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    write = [listener.view apply:@[Pending(@"c", 3, 7)] from:PLSSourceLocal];
    write.changes = @[[PeerlessFakeChange changeFromIndex:3 toIndex:3 document:(PeerlessFakeDocument *)write.changes[0].held]];
    [listener send:write];
    Check(wrong, @"a write that is shown, with an index past the end: kinds", @"FF", listener.kinds);
    Check(wrong, @"a write that is shown, with an index past the end: asked", @"0b", listener.asked);
    CheckInt(wrong, @"a write that is shown, with an index past the end: errors", 0, (long long)listener.errors.count);
    CheckInt(wrong, @"a write that is shown, with an index past the end: documents read from the list", 0,
             (long long)DocumentReads(write));
    [listener server:@[DocN(@"a", 1, 1)]];
    Check(wrong, @"a write that is shown, with an index past the end: kinds after the next snapshot", @"FFC",
          listener.kinds);

    // A write that isn't shown, whose list adds up and carries a document from the cache in a snapshot that isn't.
    listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    write = [listener.view apply:@[Pending(@"c", 3, 0)] from:PLSSourceLocal];
    write.changes = @[[PeerlessFakeChange changeFromIndex:2 toIndex:2 document:carried(YES, YES, YES)]];
    [listener send:write];
    nothingSent(@"a write that isn't shown, carrying a document from the cache", listener, @"F-", 1);

    // The acknowledgement of such a write, whose frame the write's was a base for, carrying a document that is
    // pending in a snapshot that has nothing pending, one from the cache, and one that doesn't exist.
    NSArray<NSArray *> *documents = @[
        @[@"pending", carried(YES, NO, YES)],
        @[@"from the cache", carried(YES, YES, NO)],
        @[@"that doesn't exist", carried(NO, NO, NO)],
    ];
    for (NSArray *row in documents) {
        listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
        [listener server:ABC()];
        [listener local:@[Pending(@"c", 3, 0)]];
        PeerlessFakeQuerySnapshot *acknowledged = [listener.view apply:@[Doc(@"c", 3)] from:PLSSourceServer];
        CheckInt(wrong, @"the acknowledgement's list without metadata changes", 0,
                 (long long)acknowledged.changesWithoutMetadata.count);
        acknowledged.changes = @[[PeerlessFakeChange changeFromIndex:2 toIndex:2 document:row[1]]];
        [listener send:acknowledged];
        nothingSent([NSString stringWithFormat:@"an acknowledgement carrying a document %@", row[0]], listener, @"FN-", 1);
    }
    Record(@"a list that contradicts a snapshot the app may not be shown is never sent as changes", wrong);
}

// The list that says whether the app is shown a snapshot can fail to build like the other. Then the app is shown the
// snapshot: its content is right either way, and a snapshot too many is better than a change the app never hears of.
static void AListFirestoreCannotBuildShowsTheSnapshot(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    // A write that changes no data, which the app would not be shown. The list a frame is built from can be read.
    PeerlessFakeQuerySnapshot *write = [listener.view apply:@[Pending(@"c", 3, 0)] from:PLSSourceLocal];
    write.changesWithoutMetadataFailure = Unreadable();
    [listener send:write];
    Check(wrong, @"kinds after the write", @"FC", listener.kinds);
    Check(wrong, @"what its frame carries", @"items/c", listener.lastCarried);
    // Its acknowledgement, with neither list to be had: shown, and in full.
    PeerlessFakeQuerySnapshot *acknowledged = [listener.view apply:@[Doc(@"c", 3)] from:PLSSourceServer];
    acknowledged.changesFailure = Unreadable();
    [listener send:acknowledged];
    Check(wrong, @"kinds", @"FCF", listener.kinds);
    Check(wrong, @"asked", @"0bb", listener.asked);
    CheckInt(wrong, @"errors", 0, (long long)listener.errors.count);
    Record(@"a list Firestore cannot build shows the snapshot", wrong);
}

// iOS only. Off the main thread nothing says a snapshot is the one that follows the one before it, so what is
// remembered of that one decides nothing: the snapshot is asked whether the app is shown it, and when it isn't,
// nothing is sent and no base is left, even where on the main thread the base would have stood.
static void ACallbackOffTheMainThreadThatIsNotShownSendsNothingAndLeavesNoBase(void) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:ABC()];
    CheckTrue(wrong, @"a frame sent on the main thread is a base", listener.state.baseValid);
    // The sync state alone.
    listener.offMain = YES;
    [listener cache:@[]];
    listener.offMain = NO;
    Check(wrong, @"kinds after the sync state changed off the main thread", @"F-", listener.kinds);
    CheckTrue(wrong, @"no base after it", !listener.state.baseValid);
    CheckInt(wrong, @"sent after it", 1, listener.state.sent);
    // The next snapshot is on the main thread, but the one before it wasn't.
    [listener cache:@[DocN(@"a", 1, 1)]];
    [listener cache:@[DocN(@"a", 1, 2)]];
    Check(wrong, @"kinds after two changes on it", @"F-FC", listener.kinds);
    // A write that changes no data, off the main thread, and its acknowledgement on it.
    listener.offMain = YES;
    [listener local:@[Pending(@"b", 2, 0)]];
    listener.offMain = NO;
    CheckTrue(wrong, @"no base after the write", !listener.state.baseValid);
    [listener server:@[Doc(@"b", 2)]];
    Check(wrong, @"kinds after the write and its acknowledgement", @"F-FC--", listener.kinds);
    [listener server:@[DocN(@"c", 3, 1)]];
    Check(wrong, @"kinds", @"F-FC--F", listener.kinds);
    Check(wrong, @"asked", @"0ww1ww0", listener.asked);
    Check(wrong, @"the result", @"items/a=2 items/b=0 items/c=1", listener.result);
    CheckInt(wrong, @"sent", 4, listener.state.sent);
    Record(@"a callback off the main thread that is not shown sends nothing and leaves no base", wrong);
}

// fixtures/wire/query-changes.bin and query-changes-not-raised.bin once more, this time as a listener sends them: the
// changes-only frame's layout, and the sequence, flags and counts the listener gives it. A base of items/a, which has
// a write pending, and items/b. Then items/b is removed (old index 1) and items/c {n: 1} is added in front (new index
// 0): a snapshot the app is shown, with pending writes that are not the carried document's. Then the app writes the
// double 1.0 over items/c's integer 1, which Firestore calls equal: a snapshot the app isn't shown, whose frame
// carries the document as it now is.
static void QueryChangesThroughTheEncoder(NSString *fixtures) {
    NSMutableArray<NSString *> *wrong = [NSMutableArray array];
    PLSTestListener *listener = Listen(ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS, wrong);
    [listener server:@[Pending(@"a", 1, 0), Doc(@"b", 2)]];
    [listener server:@[Gone(@"b"), DocN(@"c", 0, 1)]];
    Check(wrong, @"kinds", @"FC", listener.kinds);
    Check(wrong, @"changes", @"R1>- A->0", listener.lastChanges);
    Check(wrong, @"the result", @"items/c=1 items/a=0p", listener.result);
    [listener local:@[PendingReal(@"c", 0, 1.0)]];
    Check(wrong, @"kinds after the write", @"FCN", listener.kinds);
    Check(wrong, @"changes after the write", @"M0>0", listener.lastChanges);
    Check(wrong, @"the result after the write", @"items/c=1.0p items/a=0p", listener.result);
    Record(@"a listener sends a full frame, then query-changes, then query-changes-not-raised", wrong);
    if (listener.frames.count == 3) {
        ExpectFixtureBytes(fixtures, @"query-changes", listener.frames[1]);
        ExpectFixtureBytes(fixtures, @"query-changes-not-raised", listener.frames[2]);
    }
}

void RunChangesTests(NSString *fixtures) {
    TheHeaderCarriesTheMinorVersionItIsGiven();
    ASequenceIsFourBytesWhateverItsValue();
    AChangesPrefixIsTheSequenceTheFlagsThenThreeCounts();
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
    AResultEmptiedByRemovalsIsSentInFullAndSoIsWhatFollowsIt();
    ALocalWriteAndItsAcknowledgementAreChangesOnlyFrames();
    ALocalWriteThatChangesNoDataIsSentAndNotShown();
    ASyncStateChangeAloneIsAnEmptyChangesFrameOrNothing();
    ALargeListIsStillSentAsChanges();
    AStreamOfLargeSnapshotsAsksForTheListLessAndLess();
    AQuietSnapshotIsSentWithoutItsChangeListBeingRead();
    ASmallListEndsTheBackOff();
    AnEmptyChangeListEndsTheBackOff();
    ATimedListenerBacksOffTheSame();
    TheBackOffStandsBeforeTheFrameIsHandedToTheSink();
    LargeIsMoreThanHalfChangedInPlaceOrAListLongerThanWhatItLeaves();
    MoreThanAThousandDocumentsChangedInPlaceAreOneChangesOnlyFrame();
    MoreStructuralChangesThanADecoderAcceptsAreSentInFull();
    SnapshotsThatCouldNotBeChangesFramesLeaveTheBackOffAlone();
    AnAcknowledgementWhileBackingOffSendsNothingAndGivesUpTheBase();
    ABackOffEndsUnderTheAppsOwnWritesAlone();
    ABaseGivenUpForAnotherReasonUsesUpNoQuietSnapshot();
    AFrameTheAppIsNotShownLeavesTheBackOffAlone();
    AnEmptiedResultLeavesTheBackOffAloneAndWhatGrowsFromItForgetsIt();
    TheSizesAloneCanSayASnapshotIsSentInFull();
    AFullFrameTheSizesAskForLeavesTheBackOffAloneUnlessASmallResultGrew();
    ACallbackOffTheMainThreadLeavesTheBackOffAlone();
    AChangeListTheSdkFailsToBuildLeavesTheBackOffAlone();
    AChangeListThatContradictsItsSnapshotIsStillMeasuredWhole();
    ChangesAlwaysNeverGoesQuiet();
    AQuarterThenThreeQuartersThenAllOfAThousand();
    AChangesFrameThatResizesTheResultIsBuiltOnByTheNext();
    AFrameSentOffTheMainThreadIsNoBase();
    AnErrorOrASnapshotThatFailsToEncodeLeavesNoBaseAndEndsTheListener();
    AChangeListTheSdkFailsToBuildIsSentInFull();
    AChangeListThatContradictsItsSnapshotIsSentInFull();
    FullFramesModeIsTodaysBytesWhateverHappens();

    EveryDeliveredFrameIsCountedAndOnlyThose();
    TheStateIsThatOfTheFrameLastDelivered();
    AFullFramesEncoderKeepsNoBaseAndNoCount();
    AChangeListIsLargeWhenItsEntriesAndCarriedDocumentsOutnumberTheResult();
    TheLongestListSentForASnapshotNotShownIsAQuarterOfTheResultAndAtLeast32();
    TheBackOffDoublesFromOneAndStopsAtFour();
    SmallChangesFramesDoNotShrinkTheBuffers();
    SmallFullFramesStillShrinkTheBuffersInChangesMode();
    ChangesFramesContinueARunThatASmallFullFrameStarted();
    AResultThatShrankAndIsThenUpdatedDocumentByDocumentGivesItsBufferBack();
    ACallbackThatSendsNothingNeitherCountsNorRestartsTheCount();
    AnUnknownFramesValueIsRefusedBeforeAnythingIsRegistered();

    TheChangesPathNeverAsksForTheDocumentsArray();
    ACarriedDocumentIsReadOnce();
    CarriedDocumentsAreReleasedAfterTheCallback();
    ExistingEntryPointsStillWriteVersionOne();

    AnAppThatAskedForMetadataChangesIsShownEverySnapshot();
    AnEmptyFirstSnapshotIsShown();
    WhichSnapshotsTheAppIsShownIsFirestoresOwnRule();
    AValueFirestoreCallsEqualStillReachesDotNet();
    EachCarriedDocumentHasItsOwnPendingWrites();
    AnAcknowledgementIsSentOnlyWhenItIsShort();
    EachRoundOfAWriteAndItsAcknowledgementAsksForNoListItWillNotSend();
    ALongListOfAPendingSnapshotDecidesOnlyWhatTheNextIsAskedFirst();
    AListThatContradictsASnapshotTheAppMayNotBeShownIsNeverSentAsChanges();
    AListFirestoreCannotBuildShowsTheSnapshot();
    ACallbackOffTheMainThreadThatIsNotShownSendsNothingAndLeavesNoBase();
    QueryChangesThroughTheEncoder(fixtures);
}
