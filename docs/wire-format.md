# Peerless wire format, versions 1.0 and 1.1

A native shim (Android: Java, iOS: Objective-C/Swift) encodes each Firestore snapshot into one **frame**: a single
contiguous byte buffer. It hands the frame to .NET in one call, and the .NET decoder
(`AdamE.Firestore.Peerless.SnapshotDecoder`) turns it into plain .NET values. The format exists so that no Firestore
value ever needs a managed peer object.

Design goals, in order:

1. **Exact.** Every Firestore value kind survives with its kind intact. Integers and doubles stay distinct. A value the
   encoder doesn't understand is written as an explicit *unsupported* value carrying its native type name. It is never
   dropped or coerced.
2. **Cheap to write on the native side** (no second pass over the data, no intermediate objects), and cheap to read in
   .NET (forward-only, span-based).
3. **Versioned and extensible** without breaking existing decoders.

Golden frames that every encoder must reproduce byte for byte live in [`fixtures/wire`](../fixtures/wire).

Version 1.0 is what every encoder writes by default, on every platform. Version 1.1 adds
[changes-only frames](#version-11-changes-only-frames), a **prototype on Android and iOS that is off by default** and
has no public API. Everything up to that section describes both versions.

## Primitives

| name | encoding |
|---|---|
| `u8` | one byte |
| `u32` | 4 bytes, unsigned, little-endian |
| `i32` | 4 bytes, two's complement, little-endian |
| `i64` | 8 bytes, two's complement, little-endian |
| `f64` | 8 bytes, IEEE 754 binary64, little-endian. The bits are kept as-is: `-0.0`, NaN payloads and infinities round-trip. Java encoders must use `Double.doubleToRawLongBits` (not `doubleToLongBits`, which collapses NaN payloads); Objective-C copies the `double`'s bytes. |
| `varint` | unsigned LEB128 (7 bits per byte, low group first, high bit = more), at most 5 bytes, value ≤ 2³¹−1. Encoders must use the shortest form, and decoders **reject** anything else: a fifth byte above `0x07` (more than 5 bytes, or a value above 2³¹−1), and a final byte of `0x00` after the first byte (a padded, non-shortest form). |
| `string` | `varint` byte length, then that many bytes of well-formed UTF-8 (RFC 3629). Decoders **reject** ill-formed UTF-8, including overlong forms such as modified UTF-8's `C0 80` for NUL, and encoded surrogates (CESU-8). A NUL character is written as the single byte `00`. A lone UTF-16 surrogate in a source string is written as U+FFFD (`EF BF BD`) on every encoder: .NET's `Encoding.UTF8` does that; Java's `String.getBytes(UTF_8)` writes `?` instead, so the Android encoder does its own UTF-8; CoreFoundation's conversion writes CESU-style `ED A0..BF xx`, so the iOS encoder detects that and re-encodes the string itself. |

## Frame

```
frame   = header section*
header  = magic:u8[4] major:u8 minor:u8 kind:u8 reserved:u8
section = id:u8 length:u32 payload:u8[length]
```

- `magic` is `50 4C 53 46` (ASCII `PLSF`).
- `major` is `1`. A decoder rejects any other major version. A major bump means existing decoders can't read the frame.
- `minor` is `0`, or `1` from an encoder in [changes mode](#version-11-changes-only-frames). Minor versions only add
  things that 1.0 decoders can safely skip: **new sections**. A minor version can't add fields to the end of an
  existing section (or a document, or a value), because decoders require each section's content to fill its declared
  length exactly. Decoders accept any minor within their major.
- `reserved` is `0` in 1.0. Decoders ignore it.
- `kind`:

| kind | meaning | sections |
|---:|---|---|
| 1 | query snapshot | metadata (required), documents (required) |
| 2 | document snapshot | metadata (required), documents (required, exactly one document) |
| 3 | query changes (1.1) | metadata, documents and changes, all required; see [Version 1.1: changes-only frames](#version-11-changes-only-frames) |

  A decoder rejects any kind it doesn't know, so, like a new value tag, a new kind normally needs a **major** version
  bump. Kind 3 ships inside major 1 only because an encoder never sends it unless the listener asked for changes
  mode, and such a listener decodes with the one entry that reads it. Every other decoder entry, including all the
  public ones, still rejects kind 3.

Sections follow the header until the end of the frame. The frame's length is known from the buffer it arrives in; there
is no trailing marker. Each section ID, known or not, appears at most once, and decoders reject a repeat. A decoder skips any section ID it doesn't know (that's
what the `u32` length is for), and rejects a frame that is missing a required section or repeats one. Sections may
come in any order, and encoders write them in ascending ID order.

### Section 1: metadata

```
metadata = flags:u8
```

Flag bits: `0x01` = `isFromCache`, `0x02` = `hasPendingWrites`. Other bits are `0` in 1.0, and decoders ignore them.

### Section 2: documents

```
documents = count:varint document*count
document  = path:string flags:u8 fields
fields    = (if flags & 0x01) map-body
```

- `path` is the document's full path, for example `rooms/abc/messages/1`. A path that is empty, has an empty segment
  (a leading, trailing or doubled `/`, including `/` alone) or has an odd number of segments (a collection path such
  as `rooms`) is rejected.
- Flag bits: `0x01` = `exists`, `0x02` = `isFromCache`, `0x04` = `hasPendingWrites` (the document's own metadata).
  Other bits are `0` in 1.0, and decoders ignore them.
- A document that doesn't exist has no `fields` at all. Only a document snapshot frame (kind 2) can carry one.
- Documents appear in the snapshot's order, which for a query is the query's order.

## Values

```
value = tag:u8 body
```

| tag | kind | body |
|---:|---|---|
| 0 | null | none |
| 1 | boolean `false` | none |
| 2 | boolean `true` | none |
| 3 | integer | `i64` |
| 4 | double | `f64` |
| 5 | string | `string` |
| 6 | bytes | `varint` length, raw bytes |
| 7 | timestamp | `seconds:i64 nanoseconds:i32`, within Firestore's range: 0 ≤ nanoseconds ≤ 999,999,999 and −62,135,596,800 ≤ seconds ≤ 253,402,300,799 (0001-01-01T00:00:00Z to 9999-12-31T23:59:59.999999999Z). Decoders reject anything outside it. |
| 8 | geo point | `latitude:f64 longitude:f64`, with −90 ≤ latitude ≤ 90 and −180 ≤ longitude ≤ 180 (never NaN), as Firestore requires. Decoders reject anything else. |
| 9 | reference | `path:string`, the referenced document's full path within its database, under the same rule as a document's path (non-empty, no empty segment, an even number of segments; decoders reject anything else). The database ID is not carried (the SDKs' `DocumentReference.path` doesn't include it), so a reference into another database of the same project reads as a path in the listener's own database. Carrying it would need a new tag, a major version. |
| 10 | array | `count:varint value*count` |
| 11 | map | `map-body` |
| 12 | unsupported | `typeName:string`, the native type the encoder didn't understand |

```
map-body = count:varint (key:string value)*count
```

- Map keys are unique within a map, and decoders **reject** a map with a repeated key, including a document's
  fields. Encoders read keys from a native map, so they start out unique, with one exception: a lone UTF-16 surrogate
  is written as U+FFFD, so two keys that differ only in lone surrogates would be written identically. An encoder must
  detect that (it can only happen in a map where some key held a lone surrogate) and **fail that snapshot** rather
  than write the duplicate. Both shims report it as an encoding failure (`onError` with a
  `PeerlessFormatException`; on iOS, the shim's error code −1). Key order is the encoder's iteration
  order and carries no meaning; decoders must not depend on it.
- A decoder rejects an unknown tag. Because a value carries no length, an unknown tag can't be skipped, so a new value
  kind needs a **major** version bump.
- Nesting is limited (Firestore's own limit is 20 levels), so a hostile frame can't overflow a decoder's stack. A
  document's field values are at depth 1; the items of an array or map value at depth *d* are at depth *d* + 1. An
  array or map value **at depth 100 or more is rejected**, so at most 99 containers can nest inside a document's
  fields. (The document's own fields map isn't counted.) Encoders count depth the same way and **fail the snapshot**
  rather than write a deeper container; both shims report it as an encoding failure, as for colliding keys.
- A count (array items, map entries, documents, bytes) can't exceed the bytes left in its section. An array item takes
  at least one byte (its tag), a map entry at least two (a key length and a tag), and a document at least two (a path
  length and its flags). So in a frame that can decode, the minimum size of everything the open containers still
  declare always fits in the bytes left in the section. Decoders **reject a frame as soon as its declared counts stop fitting**,
  before allocating for them; a frame that nests counts claiming the same bytes over and over is caught at the second
  level. The .NET decoder then allocates each container at its declared size. Its memory per frame byte is at most
  about **48 bytes**, whether the frame decodes or is rejected:
  - The densest shape that decodes, a chain of one-entry maps at 3 bytes each, measures 43 on CoreCLR. Mono's 8-byte
    larger array headers add about 5. The tests run on CoreCLR only.
  - A rejected frame keeps what its valid prefix cost (a prefix of one-entry maps followed by a bad count measures
    41). The containers allocated before an inner count fails cost at most one array slot per byte they claim: 32
    for nested arrays, 20 for nested maps.
  - The documents array is allocated exactly as declared, at most 4 bytes per frame byte.
  - On top of that, a thread's first decode allocates about 5 KB of working memory (field-name cache and
    duplicate-key tables), reused by its later decodes. A map with thousands of keys grows the duplicate-key tables;
    the thread keeps them up to 16K entries each (about 128 KB) and drops anything larger.

### What encoders write

- **Server timestamps** that the backend hasn't resolved yet are written exactly as the platform SDK reports them with
  its default `ServerTimestampBehavior` (`NONE`, which means null). Peerless doesn't add its own estimate.
- **Integers** are whatever the SDK reports as a 64-bit integer (`Long` on Android, an integer `NSNumber` on iOS), and
  **doubles** are what it reports as a double. Neither is ever converted into the other. An unsigned `NSNumber` above
  the `i64` range (which Firestore doesn't produce) is written as unsupported rather than wrapped.
- Anything else, for example `VectorValue` or a future SDK type, is written as **unsupported** with the platform's
  class name (on Android, `getClass().getName()`).

## Version 1.1: changes-only frames

**An internal prototype: Android and iOS, off by default, with no public API.** The macOS library never asks for
it (it listens through the entry point that writes version 1.0), and neither the Android nor the iOS encoder writes
anything described here unless a listener is registered in changes mode (internal to the library). In every other
case frames are exactly version 1.0.

A query listener in changes mode doesn't resend every document when a large result changes by one. Its encoder sends
either a full query frame (kind 1) or, when the previous frame is a usable base, a changes-only frame (kind 3) that
carries just the added and modified documents and where every change goes. The decoder keeps the previous result
and rebuilds the complete new one, so the app still receives a complete snapshot each time.

**Which kind the encoder sends** is its own choice and no part of the format: a full frame is always valid. An
encoder sends a full frame when

- the listener has no previous frame, or its last callback sent none (an error, or a snapshot that failed to encode);
- on iOS only: the callback didn't run on the main thread, or the frame before it was sent off the main thread.
  Callbacks run on the Firestore instance's callback queue, which is the main queue unless the app chose another.
  On a concurrent queue Firestore's snapshots can be handled out of order, and a change list applied to the wrong
  base gives a result that stays wrong, where a full frame would only be stale until the next one. The shim can't
  tell a serial queue from a concurrent one, so a listener whose callbacks run off the main thread sends full
  frames, serial queue or not (still version 1.1, each with its sequence); a queue that targets the main queue runs
  them on the main thread and counts as the main queue. Android always delivers on the main thread;
- the previous result was empty, or this snapshot or the previous one has pending writes;
- the SDK can't build the snapshot's change list, the list has more than 1,024 changes, or it contradicts the
  snapshot in a way that would make a decoder reject the frame (on iOS also when a change's type isn't the one its
  indexes mean, which no SDK version read so far produces);
- it is backing off. Asking the SDK for the change list was measured (on Android) to cost about as much per change
  as encoding and decoding the document; the iOS encoder uses the same rule. So after a *large* list the encoder
  sends the next snapshots that could have been changes-only frames in full without asking: 1 after the first large
  list, then 2, 4, 8 and 16 after each further one, and 16 from then on. The first list that isn't large ends it. A
  list is large when its changes plus the documents it carries outnumber the new result: for documents changed in
  place, when more than half of the result changed.

Every other snapshot is a changes-only frame, however much of the result it carries, the snapshot whose list was
large included. For documents changed in place, sending the changes once the list has been built was measured (on
Android) to cost about the same as sending everything, even for the whole of a 1,000-document result, so nothing is
gained by falling back. Documents that move, are added or are removed were not measured, and applying them is work
for the decoder that a full frame doesn't ask of it.

A document the SDK doesn't report as changed isn't resent, so what counts as a change is the SDK's own comparison
of the document's data, and that comparison leaves some differences out. It matters in one case, on both platforms:

- **Which listener.** One registered without metadata changes, after a local write whose only difference is one
  the SDK doesn't compare. To the SDK the write changes the document's pending state and not its data. That
  listener is told of neither the write nor its acknowledgement, so no snapshot with pending writes comes between
  two frames, and the next snapshot's change list doesn't mention the document.
- **What the result is.** .NET keeps the value it had, where the SDK's own snapshot and a full frame have the new
  one. It stays that way until that document changes in a way the SDK reports or a full frame is sent.
- **Who is not affected.** A listener registered with metadata changes: the write raises a snapshot with pending
  writes, which is sent in full. And a write from elsewhere: the SDK keeps its old document then, so a full frame
  would bring the same value.

What the SDK doesn't compare differs by platform. The Android SDK the shim builds against (firebase-firestore
26.0.2) takes two numbers as equal only when they have the same type and, for doubles, the same bits with every NaN
counted as one, so there it is only a NaN's payload. The iOS SDK (read at 12.18.0) compares a document's numbers by
value: an integer equals a double of the same value, `0.0` equals `-0.0`, and every NaN equals every other, in any
field, nested map, array or geo point. So on iOS .NET can also keep a number's old integer or double type, or a
zero's old sign. (13.0.0 compares its 32-bit integer and decimal128 values by value with other numbers as well.)

What the back-off costs follows from the encoder not looking at a snapshot it sends that way:

- A snapshot sent in full while backing off is sent in full whatever it holds, a change of one document too, and
  ends nothing. Only a list the encoder asks for can end the back-off, and nothing runs out with time. So after the
  last large list up to 16 more snapshots are full frames, however little they change and however much later they
  come; after one large list on its own, one snapshot is.
- A list of more than 1,024 changes is sent as a full frame after the list has been paid for. It is large or not
  by the same count as any other, so over a result of many thousands of documents it starts no back-off.
- Over a result of one document every change is large (and so is a `limit(1)` query replacing its document), so
  such a listener sends mostly full frames. They cost nothing at that size, but the count is the listener's and
  stays if the result then grows.

Both kinds have header minor `1` (`PLSF 01 01 kk 00`) and a third section:

```
frame(kind 1, changes mode) = header metadata(1) documents(2) sequence(3)
sequence section            = sequence:u32                                ; exactly 4 bytes

frame(kind 3) = header metadata(1) documents(2) changes(3)                ; all required, once, in any order
changes = sequence:u32 baseCount:varint newCount:varint changeCount:varint change*changeCount
change  = type:u8 oldIndex:varint newIndex:varint                         ; indexes stored +1, 0 = none
```

- `sequence` is how many frames this listener's encoder sent before this one, modulo 2³². Every frame of a listener
  in changes mode carries it, full frames included.
- **Section 1 of kind 3** is the usual metadata. Its `hasPendingWrites` bit must be `0`: an encoder sends a full frame
  whenever this snapshot, or the one before it, has pending writes.
- **Section 2 of kind 3** has the usual grammar and rules of a query's documents, but holds only the added and
  modified documents, in the order the changes use them: the n-th change that isn't a removal takes the n-th
  document. Each one's flags are exactly: `exists` set, `isFromCache` equal to section 1's, `hasPendingWrites` clear.
- `baseCount` and `newCount` are the sizes of the previous result and of the new one.
- `type` is `0` added, `1` modified, `2` removed. An added document has no old index, a removed one no new index, and
  a modified one has both.
- **Applying.** Start from the previous result. For each change, in order: remove the document at `oldIndex` if
  there is one, then insert the next section-2 document at `newIndex` if there is one. These are the sequential
  indexes both platform SDKs report for document changes. Both list removals first, then additions, then
  modifications, so the list being worked on is never longer than the larger of `baseCount` and `newCount`.
- **Metadata.** Every document of the result has the metadata (`isFromCache` as in section 1, no pending writes). A
  document that section 2 doesn't carry keeps the path and fields it had in the previous result and takes that
  metadata.

### Only a decoder that keeps the previous result reads these

Kind 3 means nothing without the result it applies to, so it is read only by a stateful decoder that belongs to one
listener (in .NET, the internal `QueryFrameState`). That decoder also reads section 3 of a kind 1 frame.

A stateless decoder (in .NET, the public `SnapshotDecoder.Decode`, `DecodeQuery` and `DecodeDocument`) is unchanged
from 1.0: it rejects kind 3 as an unknown kind, and skips section 3 of a kind 1 frame like any section it doesn't
know. A full frame from an encoder in changes mode therefore decodes anywhere.

The stateful decoder accepts query frames only, and holds two things between frames: the last result and the
sequence number it expects next (one more than the last frame it applied; `0` at first). It **rejects**, without
changing what it holds:

1. A kind 2 frame, and any kind other than 1 and 3.
2. A frame of either kind that lacks section 1, 2 or 3. (The frame rules above still apply: each section once,
   unknown sections skipped, content filling its length exactly. So a sequence section that isn't 4 bytes is
   rejected.)
3. A kind 1 frame older than the one expected, that is, when `sequence` minus the expected number, taken as a signed
   32-bit difference, is negative. A full frame *ahead* of the expected one is accepted: it needs nothing from the
   frames before it, so it brings a listener that lost a frame back in step.
4. A kind 3 frame before any kind 1 frame has been applied.
5. A kind 3 frame whose section 1 has `hasPendingWrites` set.
6. A kind 3 frame with a section-2 document whose own metadata isn't (`isFromCache` as in section 1, no pending
   writes), or that doesn't exist.
7. A kind 3 frame whose `sequence` isn't exactly the expected number: a frame was lost, or this one is a replay.
8. A `baseCount` that isn't the size of the last result.
9. A `newCount` above the size of the last result plus the number of documents in section 2.
10. A `changeCount` above 1,024, or above a third of the bytes left in the section (a change takes at least three).
    An encoder with more changes than that sends a full frame.
11. A `type` above 2; an added change with an old index, or any other type without one; a removed change with a new
    index, or any other type without one.
12. An `oldIndex` at or past the end of the list as it stands; a `newIndex` past its end after the removal; an
    insertion into a list already as long as the larger of `baseCount` and `newCount`; a change that needs a
    section-2 document when none is left.
13. A modified change whose section-2 document's path differs (compared byte for byte) from the path of the document
    at `oldIndex`.
14. After the last change: bytes left in section 3, a section-2 document no change used, or a list whose length
    isn't `newCount`.
15. A varint that breaks the shape rules above. `baseCount`, `newCount` and the indexes are bounded by the list
    rather than by the bytes left in the section, so they aren't subject to the count rule under
    [Values](#values); `changeCount` is.

Because every result of a kind 3 frame carries one metadata throughout, and an encoder sends a kind 3 frame only
when neither snapshot has pending writes, a kind 3 frame never needs to say that an unchanged document's own
metadata changed.

Two things a decoder does **not** check: that paths are unique in a result (nor does it for a full frame), and that
the frame's bytes weren't corrupted in a way that still parses (there is no checksum, as in 1.0).

### Memory

A kind 1 frame costs what it does in 1.0. A kind 3 frame costs, on top of the 48 bytes per frame byte above:

- one array slot (8 bytes) for each document of the larger of the previous and the new result, allocated only after
  rules 4 to 10 have passed, so `newCount` is already known to be at most the previous result plus the documents the
  frame really carries, and nothing is allocated per declared change;
- the same again for `newCount` when the result shrinks (the result gets an array of its exact size);
- about 40 bytes for each document kept from the previous result whose metadata has to change, and only once the
  whole frame has been accepted. Two kind 3 frames in a row with the same `isFromCache` cost none.

A rejected kind 3 frame costs no more than that. Its message may quote one path that the frame didn't bring, the
previous result's document that a modified change should have matched (rule 13), and quotes at most its first 256
characters, so a small frame can't make the decoder allocate in proportion to a long path it already holds.

Applying the changes moves array slots: up to two moves of the whole list per change, which is why `changeCount`
is capped. The decoder also keeps the last result alive until the listener stops, and never writes to the array a
previous snapshot was given.

### What is not implemented

Changes-only frames on macOS, a public list of changes, and a public switch to turn the mode on. The golden frame
[`query-changes.bin`](../fixtures/wire/README.md) pins the kind 3 layout.
