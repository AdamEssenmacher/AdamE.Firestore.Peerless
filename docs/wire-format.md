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

Version 1.0 is what an encoder writes for every document listener, for every listener on macOS, and for a query
listener that uses full frames. Version 1.1 adds [changes-only frames](#version-11-changes-only-frames), which a
query listener uses by default on Android, and on iOS when Firestore calls back on the main queue. Everything up to
that section describes both versions.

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
  bump. Kind 3 ships inside major 1 only because an encoder sends it to no listener but one in changes mode, which
  the library registers together with the one decoder entry that reads it. Every other decoder entry, including all
  the public ones, still rejects kind 3.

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

A query listener doesn't resend every document when a large result changes by one. Its encoder sends either a full
query frame (kind 1) or, when the previous frame is a usable base, a changes-only frame (kind 3) that carries just
the added and modified documents and where every change goes. The decoder keeps the previous result and rebuilds
the complete new one, so the app still receives a complete snapshot each time.

**Which listeners.** A query listener on Android, and one on iOS whose Firestore instance calls back on the main
queue, is in *changes mode*: its encoder writes version 1.1 and its frames are read by a decoder that keeps the
listener's last result. Every other listener gets version 1.0 frames, exactly as before there was a 1.1:

- every document listener, and every listener on macOS;
- on iOS, a query listener of a Firestore instance that was given a callback queue of its own. A custom queue that
  targets the main queue counts as one, and loses changes-only frames;
- every query listener registered while the app has the AppContext switch
  `AdamE.Firestore.Peerless.FullQueryFrames` set to `true`. The switch is read each time a listener is registered,
  so it applies to the listeners registered after it was set.

**What a changes-mode encoder listens to.** It registers with the SDK *with* metadata changes, whatever the app
asked for, and builds its frames from the SDK's change list with metadata changes. In that list a document whose
pending state alone changed is a modification where the document is, carrying the document. So every document
object the SDK replaces reaches .NET, and a document that isn't in the list is the same one, with the same pending
state, as in the snapshot before.

That closes a gap a changes-only encoder would otherwise have. The SDK's comparison of a document's data leaves
some differences out (on iOS an integer equals a double of the same value, `0.0` equals `-0.0` and every NaN equals
every other; on Android a NaN's payload is ignored), and a local write whose only difference is one of those
changes, to the SDK, the document's pending state and nothing else. A listener registered without metadata changes
is never handed that document, so an encoder listening the way the app asked could not send it, and .NET would
keep the old value. Listening with metadata changes, the encoder is handed it and sends it. For the same reason
.NET never decides whether a document's data changed by comparing values: what the SDK calls equal and what a
decoded value calls equal differ in both directions.

Two things follow for an app, on a query that has such a listener: the SDK's snapshots-in-sync event also fires for
its metadata-only updates, and each of them costs one native callback on the main thread. And a write the app
makes reaches the encoder twice, as the write and as its acknowledgement, each time carrying the written documents.

**Which snapshots the app is shown** is decided by the encoder, which reproduces the SDK's rule for a listener
registered the way the app asked: with metadata changes, every snapshot; without, the listener's first snapshot,
and after it each snapshot whose change list *without* metadata changes isn't empty. The encoder knows the answer
without any list when the app asked for metadata changes, when it is the first snapshot, and when neither this
snapshot nor the one before has pending writes and `isFromCache` didn't change (a document changed, so it is
shown). Otherwise, when it is about to build a changes-only frame, the list with metadata changes that it asks for
anyway usually decides: a removal, an addition or a move means shown; an empty list means not shown; a list that
isn't empty, with no pending writes on either snapshot, means shown. Only modifications in place around pending
writes need the second list as well. When it isn't building a changes-only frame (no usable base, backing off, the
sizes alone say full frame, or on iOS off the main thread) it has no list in hand. If it has a base and the
result's size differs from the base's, a document was added or removed, so the snapshot is shown; otherwise it
asks for the second list alone, and the snapshot is shown exactly when that list isn't empty.

For a snapshot the app isn't shown, the encoder

- sends nothing, when no document was replaced since the snapshot before (only `isFromCache` changed, which the
  next frame's section 1 brings). The base is as usable as it was;
- sends a changes-only frame with the *not raised* flag, when documents were replaced and the list it has holds
  at most 32 changes (the acknowledgement of a write, typically). The decoder applies it and calls nobody;
- otherwise sends nothing and gives up the base, so the next snapshot the app is shown is a full frame.

A callback that sends nothing takes no sequence number and leaves the back-off below as it was. A full frame is
always one the app is shown.

**Which kind the encoder sends**, for a snapshot the app is shown, is its own choice and no part of the format: a
full frame is always valid. An encoder sends a full frame when

- the listener has no usable base: it has sent no frame yet, its last callback sent none because of an error or a
  snapshot that failed to encode, or it gave the base up as described above;
- on iOS only: the callback didn't run on the main thread, or the frame before it was sent off the main thread.
  Whether a listener is in changes mode is decided from the instance's settings when it is registered; this check,
  made for every frame, is what makes a changes-only frame safe. On a concurrent queue Firestore's snapshots can be
  handled out of order, and a change list applied to the wrong base gives a result that stays wrong, where a full
  frame would only be stale until the next one. Android always delivers on the main thread;
- the sizes alone say so, before the SDK is asked for anything: the previous result or the new one is empty, the
  new result is less than half or more than twice the size of the previous one, or the two sizes differ by more
  than 1,024;
- the SDK can't build the snapshot's change list (on Android that includes running out of memory doing it), the
  list has more than 1,024 structural changes (removals, additions and modifications that move their document), or
  it contradicts the snapshot in a way that would make a decoder reject the frame: an index outside the list as it
  stands, a list that outgrows the larger of the two results or doesn't end at the new result's size, a carried
  document whose `isFromCache` isn't the snapshot's, or one with pending writes in a snapshot that has none (on iOS
  also a change whose type isn't the one its indexes mean, which no SDK version read so far produces);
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

What the back-off costs follows from the encoder not looking at a snapshot it sends that way:

- A snapshot sent in full while backing off is sent in full whatever it holds, a change of one document too, and
  ends nothing. Only a list the encoder asks for in order to send it can end the back-off, and nothing runs out
  with time. So after the last large list up to 16 more snapshots are full frames, however little they change and
  however much later they come; after one large list on its own, one snapshot is. (While backing off, a snapshot
  the app may not be shown is still asked about, with the list without metadata changes, to decide that and
  nothing else. It neither ends the back-off nor extends it.)
- A list with more than 1,024 structural changes is sent as a full frame after the list has been paid for. It
  counts as large only when those changes are more than a quarter of the new result, so over a result of many
  thousands of documents it starts no back-off.
- A full frame sent because of the sizes alone costs no list, and leaves the back-off as it was.
- Over a result of one document every change is large (and so is a `limit(1)` query replacing its document), so
  such a listener sends mostly full frames. They cost nothing at that size. When a result of 32 documents or fewer
  then more than doubles, the back-off it earned is forgotten.

Both kinds have header minor `1` (`PLSF 01 01 kk 00`) and a third section:

```
frame(kind 1, changes mode) = header metadata(1) documents(2) sequence(3)
sequence section            = sequence:u32                                ; exactly 4 bytes

frame(kind 3) = header metadata(1) documents(2) changes(3)                ; all required, once, in any order
changes = sequence:u32 flags:u8 baseCount:varint newCount:varint changeCount:varint change*changeCount
change  = type:u8 oldIndex:varint newIndex:varint                         ; indexes stored +1, 0 = none
```

- `sequence` is how many frames this listener's encoder sent before this one, modulo 2³². Every frame of a listener
  in changes mode carries it, full frames included.
- `flags`: bit `0x01` is *not raised*: the snapshot is one the listener the frame was encoded for isn't shown. The
  decoder applies the frame to the result it keeps like any other, and calls nobody. Every other bit is `0`, and a
  decoder **rejects** a frame that has one set (unlike the flags of sections 1 and 2, these say what to do with
  the frame, so a bit a decoder doesn't know can't be skipped). Only a kind 3 frame can be not raised.
- **Section 1 of kind 3** is the usual metadata, with both of its bits.
- **Section 2 of kind 3** has the usual grammar and rules of a query's documents, but holds only the added and
  modified documents, in the order the changes use them: the n-th change that isn't a removal takes the n-th
  document. Each one's flags are: `exists` set, `isFromCache` equal to section 1's, and `hasPendingWrites` the
  document's own.
- `baseCount` and `newCount` are the sizes of the previous result and of the new one.
- `type` is `0` added, `1` modified, `2` removed. An added document has no old index, a removed one no new index, and
  a modified one has both. A modified document whose two indexes are equal is replaced where it is; every other
  change is *structural*.
- **Applying.** Start from the previous result. For each change, in order: remove the document at `oldIndex` if
  there is one, then insert the next section-2 document at `newIndex` if there is one. These are the sequential
  indexes both platform SDKs report for document changes. Both list removals first, then additions, then
  modifications, so the list being worked on is never longer than the larger of `baseCount` and `newCount`.
- **Metadata.** Every document of the result has section 1's `isFromCache`, and its own `hasPendingWrites`: a
  carried document the one its flags give, and a document that section 2 doesn't carry the one it had in the
  previous result, with the path and fields it had. Section 1's `hasPendingWrites` is set exactly when some
  document of the result has pending writes, which is what the flag means in both SDKs. In the .NET decoder a
  document that isn't carried and already has section 1's `isFromCache` is the very same object as in the
  previous snapshot.

### Only a decoder that keeps the previous result reads these

Kind 3 means nothing without the result it applies to, so it is read only by a stateful decoder that belongs to one
listener (in .NET, the internal `QueryFrameState`). That decoder also reads section 3 of a kind 1 frame.

A stateless decoder (in .NET, the public `SnapshotDecoder.Decode`, `DecodeQuery` and `DecodeDocument`) is unchanged
from 1.0: it rejects kind 3 as an unknown kind, and skips section 3 of a kind 1 frame like any section it doesn't
know. A full frame from an encoder in changes mode therefore decodes anywhere.

The stateful decoder accepts query frames only, and holds between frames the last result, whether shown or not,
and the sequence number it expects next (one more than the last frame it applied; `0` at first). It also keeps how
many documents of that result have pending writes: a kind 1 frame sets the count from its own documents, and a
kind 3 frame adjusts it for each document it removes, replaces or adds. It **rejects**, without changing anything
it holds:

1. A kind 2 frame, and any kind other than 1 and 3.
2. A frame of either kind that lacks section 1, 2 or 3. (The frame rules above still apply: each section once,
   unknown sections skipped, content filling its length exactly. So a sequence section that isn't 4 bytes is
   rejected.)
3. A kind 1 frame older than the one expected, that is, when `sequence` minus the expected number, taken as a signed
   32-bit difference, is negative. A full frame *ahead* of the expected one is accepted: it needs nothing from the
   frames before it, so it brings a listener that lost a frame back in step.
4. A kind 3 frame before any kind 1 frame has been applied.
5. A kind 3 frame whose `flags` have any bit other than `0x01` set.
6. A kind 3 frame with a section-2 document that doesn't exist, or whose `isFromCache` isn't section 1's.
7. A kind 3 frame whose `sequence` isn't exactly the expected number: a frame was lost, or this one is a replay.
8. A `baseCount` that isn't the size of the last result.
9. A `newCount` above the size of the last result plus the number of documents in section 2.
10. A `changeCount` above a third of the bytes left in the section (a change takes at least three); and a
    1,025th structural change, counted as the changes are applied. An encoder with more structural changes than
    1,024 sends a full frame. Modifications in place aren't counted: each costs one array slot, and each needs a
    document the frame really carries.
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
16. After the last change: a section 1 whose `hasPendingWrites` isn't "some document of the result has pending
    writes", by the count above. A kind 1 frame isn't held to this; it only sets the count.

**Rules 13 and 16 are checks only a stateful decoder can make.** They test that both sides hold the same result,
and an encoder keeps counts, not the result: it doesn't have the paths of the documents it sent, or which of them
had pending writes (a removed document always reads as not pending in the SDK's list). Everything else an encoder
either knows from its own counters (rules 2 to 4, 7 and 8) or checks on the list before it sends, and sends a full
frame in place of a frame a decoder would reject. A frame that breaks rule 13 or 16 can't be avoided that way, and
no snapshot of either SDK is known to produce one; if one arrives, the two sides no longer hold the same result,
and failing is the only safe answer.

A rejection **stops the listener**: the frame is not applied, the listener's error callback gets a
`PeerlessFormatException`, and no later frame is read. When the rejected frame is a changes-only frame the
message says so, says that listening again recovers (a new listener starts from a full frame), and names the
AppContext switch `AdamE.Firestore.Peerless.FullQueryFrames`, which makes query listeners use full frames only.

Because every document object the SDK replaces is carried (see "What a changes-mode encoder listens to" above), a
kind 3 frame never needs to say anything about a document it doesn't carry except the `isFromCache` all of them
share.

Two things a decoder does **not** check: that paths are unique in a result (nor does it for a full frame), and that
the frame's bytes weren't corrupted in a way that still parses (there is no checksum, as in 1.0).

### Memory

A kind 1 frame costs what it does in 1.0. A kind 3 frame costs, on top of the 48 bytes per frame byte above:

- one array slot (8 bytes) for each document of the larger of the previous and the new result, allocated only after
  rules 4 to 9 and the byte bound of rule 10 have passed, so `newCount` is already known to be at most the previous
  result plus the documents the frame really carries. Nothing is allocated per declared change;
- the same again for `newCount` when the result shrinks (the result gets an array of its exact size);
- about 40 bytes for each document kept from the previous result whose `isFromCache` has to change, and only once
  the whole frame has been accepted. Two kind 3 frames in a row with the same `isFromCache` cost none, and nor does
  a kind 3 frame after a kind 1 frame whose documents all had that `isFromCache`.

A rejected kind 3 frame costs no more than that. Its message may quote one path that the frame didn't bring, the
previous result's document that a modified change should have matched (rule 13), and quotes at most its first 256
characters, so a small frame can't make the decoder allocate in proportion to a long path it already holds.

Applying a structural change moves array slots, up to two moves of the whole list each, which is why their number
is capped. A modification in place writes one slot. The decoder also keeps the last result alive until the
listener stops, and never writes to the array a previous snapshot was given: a frame that isn't raised gets an
array of its own like any other.

### What is not implemented

Changes-only frames on macOS and for an iOS listener whose callbacks don't run on the main queue, and a public list
of a snapshot's changes. The golden frames [`query-changes.bin` and
`query-changes-not-raised.bin`](../fixtures/wire/README.md) pin the kind 3 layout.
