# Golden wire frames

The .NET test encoder and the Android and iOS writers reconstruct the same [version 1.0](../../docs/wire-format.md)
frames. The decoder reads the checked-in binaries and the generated large frame. See
[GoldenFixtures.cs](../../tests/AdamE.Firestore.Peerless.Tests/GoldenFixtures.cs) for the small fixtures and
[FrameBoundaryTests.cs](../../tests/AdamE.Firestore.Peerless.Tests/FrameBoundaryTests.cs) for the large one.

One frame is [version 1.1](../../docs/wire-format.md#version-11-changes-only-frames): `query-changes.bin`, a
changes-only frame. Only the .NET test encoder and the Android writer reconstruct it (changes-only frames are an
Android-only prototype that is off by default), and only the stateful query decoder reads it. See
[QueryChangesTests.cs](../../tests/AdamE.Firestore.Peerless.Tests/QueryChangesTests.cs).

Map keys are written in insertion order, so native tests must insert them in the order listed here (on Android, use a
`LinkedHashMap`).

To regenerate after a deliberate format change, run `PEERLESS_REGENERATE_FIXTURES=1 dotnet test --project
tests/AdamE.Firestore.Peerless.Tests`, then update the native encoders until their tests pass again.

## `document-scalars.bin`

Document snapshot. Snapshot metadata: not from cache, no pending writes. Document `fixtures/scalars` exists, with
metadata not from cache and no pending writes. Fields, in order:

| key | value |
|---|---|
| `null` | null |
| `false` | false |
| `true` | true |
| `zero` | integer 0 |
| `int-min` | integer −2⁶³ |
| `int-max` | integer 2⁶³−1 |
| `int-negative` | integer −42 |
| `double-whole` | double 3.0 (must stay a double) |
| `double-fraction` | double −1.5 |
| `double-negative-zero` | double −0.0 |
| `double-nan` | double NaN with bits `0x7FF8000000000000` (Java's `Double.NaN`) |
| `double-infinity` | double +∞ |
| `string-empty` | `""` |
| `string-ascii` | `"hello"` |
| `string-unicode` | `"héllo wörld ✓ 😀"` |
| `bytes` | bytes `00 01 7F 80 FF` |
| `bytes-empty` | bytes, empty |
| `timestamp` | 1767225600 s, 123456789 ns |
| `timestamp-pre-epoch` | −1 s, 999999999 ns |
| `geopoint` | (42.3314, −83.0458) |
| `reference` | reference `users/user-001` |
| `unsupported` | unsupported, type name `com.google.firebase.firestore.VectorValue` |

## `document-missing.bin`

Document snapshot. Snapshot metadata: from cache, no pending writes. Document `fixtures/missing` does **not** exist,
with metadata from cache and no pending writes.

## `query-nested.bin`

Query snapshot. Snapshot metadata: not from cache, **has pending writes**. Two documents:

1. `items/a` exists, with metadata not from cache and **has pending writes**. Fields:
   - `tags`: `["x", "y"]`
   - `empty-array`: `[]`
   - `empty-map`: `{}`
   - `nested`: `{ "level": 1, "deeper": { "list": [1, 2.5, "three", null, true, { "k": "v" }, [[]]] } }`. Here `1` is
     an integer and `2.5` a double.
2. `items/b` exists, with metadata not from cache and no pending writes. Fields:
   - `count`: integer 128
   - `long-string`: 200 × `"a"` (its length needs a 2-byte varint)

## `query-empty.bin`

Query snapshot with no documents. Snapshot metadata: from cache, no pending writes.

## `query-changes.bin`

Changes-only frame (kind 3, header minor 1), 59 bytes. Its base is `query-nested.bin` decoded as frame 0 of a
listener in changes mode, which is `query-nested.bin` followed by a sequence section holding `0`, the 9 bytes
`03 04 00 00 00 00 00 00 00` (sections may come in any order, so appending one is valid).

- Snapshot metadata: not from cache, no pending writes.
- Carried documents: one, `items/c`, which exists, with metadata not from cache and no pending writes. Fields: `n`:
  integer 1.
- Changes section: `sequence` 1, `baseCount` 2, `newCount` 2, and two changes in this order:
  1. removed, old index 1 (`items/b`)
  2. added, new index 0 (`items/c`)

Applied to the base, it gives `items/c`, then `items/a`. `items/a` isn't in the frame: it keeps its fields, and its
metadata goes from has pending writes (in `query-nested.bin`) to no pending writes, like every document of a
changes-only frame's result.

## `document-large.sha256`

The C#, Java and Objective-C tests reconstruct this version 1.0 document and compare the SHA-256
of the complete frame. The digest keeps a 1,012,932-byte binary out of the repository. The document
exists at `fixtures/large`, with both metadata flags clear throughout. Its 16,384 fields in wire order are

- `k0` through `k16380` in numeric order, each null
- `list`, 8,192 repetitions of the pair false, true
- `text`, 4,096 copies of U+1F600, exactly 16,384 UTF-8 bytes
- `blob`, 3,360 repetitions of bytes 00 through FF in ascending order

The map count, array count and string length each sit on the first three-byte varint.
