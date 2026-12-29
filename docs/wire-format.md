# Peerless wire format, versions 1.0 and 1.1

A native shim (Android: Java, iOS: Objective-C/Swift) encodes a Firestore snapshot into one **frame**: a single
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
| 1 | query snapshot | metadata (required), documents (required); in changes mode also a sequence (1.1) |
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
  class name (on Android, `getClass().getName()`). That includes the BSON types added by Firestore 27 on Android and
  Firebase 13 on iOS, and a `Blob` (`FIRBlob`) with a nonzero BSON subtype, which the bytes tag can't carry.

## Version 1.1: changes-only frames

A query listener doesn't resend every document when one of a large result changes. Its encoder sends either a **full
frame** (kind 1), with every document, or a **changes-only frame** (kind 3), with just the added and modified
documents and where every change goes. The decoder keeps the previous result and rebuilds the complete new one, so the
app still receives a complete snapshot each time.

A changes-only frame builds on the result of the last frame sent, the **base**. The encoder keeps no documents of its
own. It knows the base's size, and whether the base is *usable*: whether the result .NET keeps still holds the
documents of the snapshot before.

### Which listeners use it

A query listener on Android, and one on iOS whose Firestore instance calls back on the main queue, is in **changes
mode**: its encoder writes version 1.1, and its frames are read by a decoder that keeps the listener's last result.
Every other listener gets version 1.0 frames:

- every document listener, and every listener on macOS;
- on iOS, a query listener of a Firestore instance that was given a callback queue of its own. A custom queue that
  targets the main queue counts as one, and loses changes-only frames;
- every query listener registered while the app has the AppContext switch
  `AdamE.Firestore.Peerless.FullQueryFrames` set to `true`. The switch is read each time a listener is registered,
  so it applies to the listeners registered after it was set.

### The frames of a listener in changes mode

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
- `flags`: bit `0x01` is *not raised*: the snapshot is one the app isn't shown. The decoder applies the frame to the
  result it keeps like any other, and calls nobody. Every other bit is `0`, and a decoder **rejects** a frame that
  has one set (unlike the flags of sections 1 and 2, these say what to do with the frame, so a bit a decoder doesn't
  know can't be skipped). A full frame has no such flag: it is always one the app is shown.
- **Section 1 of kind 3** is the usual metadata, with both of its bits.
- **Section 2 of kind 3** has the usual grammar and rules of a query's documents, but holds only the added and
  modified documents, in the order the changes use them: the n-th change that isn't a removal takes the n-th
  document. Each one's flags are: `exists` set, `isFromCache` equal to section 1's, and `hasPendingWrites` the
  document's own.
- `baseCount` and `newCount` are the sizes of the base and of the new result.
- `type` is `0` added, `1` modified, `2` removed. An added document has no old index, a removed one no new index, and
  a modified one has both. A modified document whose two indexes are equal is replaced where it is, or *in place*;
  every other change (a removal, an addition, a move) is *structural*.
- **Applying.** Start from the base. For each change, in order: remove the document at `oldIndex` if there is one,
  then insert the next section-2 document at `newIndex` if there is one. These are the sequential indexes both
  platform SDKs report for document changes. Both list removals first, then additions, then modifications, so the
  list being worked on is never longer than the larger of `baseCount` and `newCount`.
- **Metadata.** Every document of the new result has section 1's `isFromCache`, and its own `hasPendingWrites`: a
  carried document has the one its flags give, and any other keeps the one it had in the base, with its path and
  fields. Section 1's `hasPendingWrites` is set exactly when some document of the result has pending writes, which is
  what the flag means in both SDKs. In the .NET decoder a document that isn't carried and already has section 1's
  `isFromCache` is the very same object as in the previous snapshot.

### What the encoder listens to

In changes mode the encoder registers with the SDK *with* metadata changes, whatever the app asked for. For each
snapshot the SDK can then build two change lists:

- **with metadata changes**: every document object the SDK replaced since the snapshot before. A document whose
  pending state alone changed is in it, as a modification in place. A document that isn't in it is the same one, with
  the same pending state, as before. Changes-only frames are built from this list;
- **without metadata changes**: the same, less the documents whose pending state alone changed. The SDK passes over
  those before doing any work for them, so a list that comes out empty costs next to nothing.

A listener registered *without* metadata changes would not be enough. The SDK's comparison of a document's data leaves
some differences out: on iOS an integer equals a double of the same value, `0.0` equals `-0.0` and every NaN equals
every other; on Android a NaN's payload is ignored. When a local write changes nothing but one of those, the SDK sees
only the document's pending state change and never hands the document to such a listener, and .NET would keep the old
value. For the same reason .NET never decides whether a document's data changed by comparing values: what the SDK
calls equal and what a decoded value calls equal differ in both directions.

Two things follow for an app. The SDK's snapshots-in-sync event also fires for the metadata-only updates of a query
that has such a listener. And each of those updates costs one native callback on the main thread, also when the app
isn't shown it: a write the app makes reaches the encoder twice, as the write and as its acknowledgement.

### Which snapshots the app is shown

The encoder reproduces the SDK's own rule for a listener registered the way the app asked. With metadata changes, the
app is shown every snapshot. Without, it is shown the listener's first snapshot, and after it each one whose list
without metadata changes isn't empty. The encoder finds that out as cheaply as it can. The first of these that applies
decides:

1. The app asked for metadata changes, or this is the listener's first snapshot: shown.
2. Neither this snapshot nor the one before has pending writes, and `isFromCache` is as it was: shown. (The SDK makes
   a snapshot only when a document or `isFromCache` changed, so here a document did.)
3. The encoder has the list with metadata changes, because it means to send a changes-only frame made from it (see
   [Which kind the encoder sends](#which-kind-the-encoder-sends)). An empty list means not shown. A structural change
   means shown, and so does any change when neither snapshot has pending writes. That leaves documents replaced in
   place around pending writes, which may be a write or its acknowledgement: the encoder asks for the list without
   metadata changes too, and the snapshot is shown when that one isn't empty.
4. The encoder has no list with metadata changes: it had no reason to ask for one, or the list couldn't be built. A
   list that contradicts its snapshot is the same as none, since nothing it says is believed. When there is a usable
   base and the result's size differs from the base's, a document was added or removed: shown. Otherwise the encoder
   asks for the list without metadata changes, and the snapshot is shown when that list isn't empty.

Whenever the SDK can't build the list without metadata changes, the snapshot is shown: a snapshot too many is still a
correct one.

**After a write of many documents, step 3 asks in the other order.** The acknowledgement of such a write has a long
list with metadata changes, which would be built only to be thrown away (see the next section). So for every snapshot
with pending writes the encoder remembers how long its change list was: the one with metadata changes if it asked for
that, otherwise the one without, and 0 if it built neither. When the snapshot before had pending writes, its number
is more than a frame that isn't raised may list at the new result's size, and the result is as long as the base, the
encoder asks for the list without metadata changes first. If that is empty, the app isn't shown the snapshot, and the
encoder sends nothing and gives up the base without asking for the other list. If it isn't, the snapshot is shown, and
the encoder asks for the list with metadata changes and goes on as usual. (A result of another length has gained or
lost a document, which is always shown, so there is nothing to ask first.)

On iOS reading a document allocates, so the encoder reads the carried ones last. A carried document that contradicts
its snapshot is therefore found only after step 3 has decided, and that decision stands.

### What is sent for a snapshot the app isn't shown

- **Nothing, and the base stays as usable as it was**, when the encoder knows that no document was replaced: the list
  with metadata changes came out empty, or there is no such list and neither this snapshot nor the one before has
  pending writes. Only `isFromCache` changed, and the next frame's section 1 brings that.
- **A changes-only frame that isn't raised**, when the list with metadata changes agrees with its snapshot and holds
  at most 32 changes or a quarter of the new result's documents (rounded down), whichever is more. This is typically
  the acknowledgement of a write.
- **Nothing, and any base is given up**, in every other case. The list with metadata changes is longer than that or
  contradicts its snapshot. Or this snapshot or the one before has pending writes and there is no such list, because
  the encoder had no usable base, is backing off, asked for the list without metadata changes first, or couldn't get one. .NET's result is
  now behind, so the next snapshot the app is shown is a full frame.

An empty list *without* metadata changes never keeps the base by itself. It says that the app isn't shown the snapshot,
not that no document was replaced: it leaves out the documents whose pending state alone changed.

A frame that isn't raised is work the app never sees the result of, done to keep the base. The alternative is to give
the base up, and then the next write costs a full frame and a list without metadata changes. Estimated from
[the costs measured](../results/changes-only/FINDINGS-default.md#writes-by-the-app-itself) for batches of 50, 250 and
750 of 1,000 documents, keeping the base stops being the cheaper of the two when about a third of the result was written
on an iPhone SE, and a little under a quarter on a Pixel 9 Pro XL. That is why a longer list isn't sent. A listener of
full frames is cheaper than either from a smaller batch on: roughly 15% of the result on the Pixel and 30% on the iPhone.

A callback that sends nothing takes no sequence number. A frame that isn't raised takes one like any other.

### Which kind the encoder sends

This is about a snapshot the app is shown. The choice is the encoder's own and no part of the format: a full frame is
always valid. On iOS everything here is for callbacks on the main thread; for any other see
[Off the main thread](#off-the-main-thread-on-ios). The encoder sends a full frame without asking for the list with
metadata changes when

- there is no usable base: it has sent no frame yet, or it gave the base up as described above;
- the sizes alone say so: the base or the new result is empty, the new result is less than half or more than twice
  the size of the base, or the two sizes differ by more than 1,024;
- it is [backing off](#the-back-off).

Otherwise it asks for the list, and still sends a full frame when

- the SDK can't build the list (on Android that includes running out of memory doing it);
- the list has more than 1,024 structural changes;
- the list contradicts the snapshot in a way that would make a decoder reject the frame: a change with neither index,
  an index outside the list as it stands, a list that outgrows the larger of the two results or doesn't end at the
  new result's size, a carried document whose `isFromCache` isn't the snapshot's, or one with pending writes in a
  snapshot that has none (on iOS also a carried document that doesn't exist, which Android's type for a query's
  document can't be, and a change whose type isn't the one its indexes mean). No SDK version read so far produces
  any of these.

In every other case it sends a changes-only frame, however much of the result that carries. For documents changed in
place, sending the changes once the list has been built was measured (on Android) to cost about the same as sending
everything, even for the whole of a 1,000-document result, so nothing is gained by falling back. Of documents that are
added or removed, only up to 50 at a time entering a `limit` query of 1,000 were measured, where a changes-only frame
cost far less than a full one. Larger numbers were not, and applying them is work for the decoder that a full frame
doesn't ask of it.

### The back-off

Asking for the list with metadata changes is dear: when all of 1,000 documents changed, it added about four fifths of a
full frame's cost on a Pixel 9 Pro XL and about two fifths on an iPhone SE. Its length is only known once it has been
built. So after a *large* list the encoder sends
the next snapshots that could have been changes-only frames in full, without asking: 1 after the first large list, 2
after the next, and 4 after each one that follows. The first list that isn't large ends the back-off, and the next
large one starts at 1 again. iOS uses the same rule.

A list is large when its changes plus the documents it carries outnumber the new result; for documents changed in
place, that is when more than half of the result changed. A list with more than 1,024 structural changes is also large
when those are more than a quarter of the new result.

The maximum of 4 is the best of 2, 4, 8 and 16 by
[the costs measured](../results/changes-only/FINDINGS-default.md#many-documents-changing-at-once) on a Pixel 9 Pro XL and
an iPhone SE, over bursts of 1 to 60 changes of a whole result, each burst followed by 24 changes of one document.

What counts toward the back-off, and what doesn't:

- **Only a list with metadata changes, asked for a snapshot the app is shown, starts, lengthens or ends it.** The
  snapshot whose list was large is itself still sent as a changes-only frame, if nothing else forbids it.
- **A full frame sent while backing off uses up one**, whatever it holds: the encoder doesn't look, so a change of
  one document is sent in full too. Nothing runs out with time. After the last large list up to 4 more snapshots are
  full frames, however little they change and however much later they come; after one large list on its own, one is.
- **A full frame sent because of the sizes alone leaves it as it was**, and costs no list. There is one exception:
  when the frame is sent because a base of 32 documents or fewer, an empty one included, more than doubles, any
  back-off is forgotten. Over so few documents almost every change is large, which says nothing about the result it
  grew into.
- **A snapshot the app isn't shown leaves it as it was**, whether a frame is sent for it or not, and so does a list
  without metadata changes asked for to decide that.
- **When the back-off cost the base, the next full frame uses up one as well.** While backing off, the
  acknowledgement of a write that the app isn't shown gives up the base only because its list with metadata changes
  wasn't asked for. The full frame that the next shown snapshot then has to be counts as one sent while backing off.
  Otherwise a listener whose snapshots are the app's own writes and their acknowledgements would never stop backing
  off. A full frame sent because the base was given up for any other reason counts for nothing here.

The shims also have a mode for tests that never backs off. It changes nothing else: the full frames the sizes alone ask
for, and which snapshots the app is shown, are the same.

### Off the main thread, on iOS

On a concurrent queue Firestore's snapshots can be handled out of order, and a change list applied to the wrong base
gives a result that stays wrong, where a full frame would only be stale until the next one. The shim can't tell a
serial queue from a concurrent one, so a changes-only frame is sent only from the main thread, and only on a base that
was sent there too. Whether a listener is in changes mode is decided from the instance's settings when it is
registered; this check, made for every callback, is what makes a changes-only frame safe. For a callback off the main
thread

- a snapshot the app is shown is a full frame. It leaves the back-off as it was, and it is no base, so the frame
  after it is a full one too;
- a snapshot the app isn't shown sends nothing and leaves no base.

What the encoder remembers of the snapshot before (its pending writes, its `isFromCache` and how long its list was) is
used only when that snapshot and this one were both seen on the main thread. Otherwise, unless the app asked for
metadata changes or this is the listener's first snapshot, the list without metadata changes alone decides whether the
app is shown it.

Android always delivers on the main thread.

### Where changes-only frames cost more than full frames

- **Repeated batch writes to a large part of the result, by an app that didn't ask for metadata changes.** When each
  batch changes more documents than a frame that isn't raised may list, every acknowledgement gives up the base. Each
  write after the first is then a full frame plus a list without metadata changes of the documents written, because
  without a base only that list says whether the app is shown the write. A listener of full frames pays for the frame
  alone. With 750 of 1,000 documents written each time, that came to 1.6 times a full-frames listener's cost on a Pixel 9
  Pro XL and 1.5 times on an iPhone SE. Smaller batches can cost more too, through the acknowledgement's frame: with 250
  written it was 1.3 times on the Pixel, but less than a full-frames listener's cost on the iPhone. This is known and
  accepted.
- **Repeated changes to most of the result.** A list is paid for before it turns out to be large. The back-off brings
  that down to one snapshot in five while such changes go on. Eighteen changes of a whole result in a row cost 1.13 times
  what they cost a full-frames listener on the Pixel and 1.14 times on the iPhone.
- **Batch writes to a small result, by an app that didn't ask for metadata changes.** An acknowledgement of up to 32
  changes is sent whatever the size of the result. In a result of fewer than 128 documents that can be more than a
  quarter of it, and the write's two lists, the acknowledgement's one and the two frames can then cost more than one
  full frame. This is an estimate, not measured, and small in absolute terms at that size.
- **More than 1,024 structural changes.** The list is paid for and the snapshot is then sent in full. A list of
  structural changes alone that is only a little over 1,024 isn't large over a result of many thousands of documents,
  so a series of them pays for a list each time. Backing off would cost such a result more.
- **A result of one document**, such as a `limit(1)` query. Every change is large, so such a listener sends mostly
  full frames. They cost next to nothing at that size.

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
    1,025th structural change, counted as the changes are applied. Changes in place aren't counted: each costs one
    array slot, and each needs a document the frame really carries.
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

**Rules 13 and 16 are checks only a stateful decoder can make.** They test that both sides hold the same result, and
an encoder keeps counts, not the result: it doesn't have the paths of the documents it sent, or which of them had
pending writes (a removed document always reads as not pending in the SDK's list). Every other rule an encoder
satisfies by its own counters or checks on the list before it sends. No snapshot of either SDK is known to produce a
frame that breaks rule 13 or 16; if one arrives, the two sides no longer hold the same result, and failing is the only
safe answer.

A rejection **stops the listener**: the frame is not applied, the listener's error callback gets a
`PeerlessFormatException`, and no later frame is read. When the rejected frame is a changes-only frame the message
says so, says that listening again recovers (a new listener starts from a full frame), and names the AppContext switch
that makes query listeners use full frames only.

Two things a decoder does **not** check: that paths are unique in a result (nor does it for a full frame), and that
the frame's bytes weren't corrupted in a way that still parses (there is no checksum, as in 1.0).

### Memory

**Decoding.** A kind 1 frame costs what it does in 1.0. A kind 3 frame costs, on top of the 48 bytes per frame byte
above:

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
is capped. A change in place writes one slot.

**Keeping the result.** The decoder keeps the last result alive until the listener stops, whether or not the app still
holds that snapshot. It never writes to the array a previous snapshot was given: a frame that isn't raised gets an
array of its own like any other.

**The encoder's buffers** hold a whole frame and are reused for the next. Buffers over 1 MB are cut to fit after eight
frames in a row that each needed less than a quarter of them, the first of the eight a full frame. A small
changes-only frame can't start such a run, because it says nothing about the size of the full frame that may come
next. So a result that stays large keeps its buffers, and one that shrinks gives them back only once a small full
frame has been sent.

### What is not implemented

Changes-only frames on macOS and for an iOS listener whose callbacks don't run on the main queue, and a public list
of a snapshot's changes. The golden frames [`query-changes.bin` and
`query-changes-not-raised.bin`](../fixtures/wire/README.md) pin the kind 3 layout.
