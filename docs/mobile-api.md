# Mobile API contract for the first preview

Peerless listens to queries and documents created by the ordinary Firestore bindings.
Applications still use those bindings to configure Firebase, build queries and write data.
The [dependency matrix](../tests/consumers/README.md#mobile-dependency-matrix) records the
tested package combinations. Use the same version for the platform package and core.

## Registering and stopping a listener

Both [Android](../src/AdamE.Firestore.Peerless.Android/PeerlessListener.cs) and
[iOS](../src/AdamE.Firestore.Peerless.iOS/PeerlessListener.cs) expose four static
`PeerlessListener.Listen` overloads. All return an `IDisposable` and require both
`onSnapshot` and `onError`. Each input has a three-argument form and a four-argument
form with a final `bool includeMetadataChanges`.

| Input from the platform binding | Snapshot callback receives |
|---|---|
| `Query` | `FirestoreQuerySnapshot` with all matching documents in query order, including an empty result |
| `DocumentReference` | `FirestoreDocumentSnapshot` containing one `FirestoreDocument`, even after deletion |

The three-argument overload excludes metadata-only updates. Pass `true` for those
updates, for example to observe a cache-to-server confirmation with unchanged data.
Every delivered query snapshot includes the full result. The SDK can coalesce changes,
so use the snapshot as current state rather than counting callbacks as writes.

- Android runs callbacks on the main thread. iOS uses Firestore's configured
  `DispatchQueue`, which defaults to the main queue. Callbacks are serialized per
  listener. Independent listeners can run concurrently. There is no ordering guarantee
  across listeners or for asynchronous work started by a callback.
- Give iOS a serial `DispatchQueue`. On a concurrent queue Firestore can deliver one
  listener's snapshots out of order, so the last callback may carry an older result.
  With any queue but the main one, query listeners send every snapshot in full.
- A callback on another thread can run before the caller stores the returned handle.
  Register from the serial callback queue if a callback needs that handle. An early
  failure waits for registration and is then posted. Disposal can cancel pending
  delivery. Android cannot deliver a posted error after its main looper quits.
- Keep the handle and dispose it when leaving the screen or account. Dropping it
  does not stop native delivery or release captured objects. Repeated disposal is safe.
  Disposal from another thread waits for a running callback. After it returns no new
  callback starts. Self-disposal returns immediately and the current callback is the last.
- Both registration and disposal can wait on a callback. Avoid holding locks needed by
  that callback and avoid blocking it on a thread that is disposing its listener. On
  concurrent queues, defer cross-listener disposal to prevent two callbacks waiting
  on each other. These guarantees concern the synchronous callback, including only
  the part before an asynchronous callback first yields.

## How query snapshots are delivered

A query listener's first snapshot is encoded and decoded in full. After that the shim
usually sends only the documents that changed, in a
[changes-only frame](wire-format.md#version-11-changes-only-frames), and .NET builds the
complete result from the previous one. The app gets the same snapshots with the same
contents either way.

| Listener | Frames |
|---|---|
| Query on Android | Changes-only, and full ones where the shim finds them cheaper or safer |
| Query on iOS, when the instance's callback queue is the main queue | The same |
| Query on iOS with any other callback queue, including one that targets the main queue | Full |
| Query registered while the AppContext switch `AdamE.Firestore.Peerless.FullQueryFrames` is `true` | Full |
| Document | Always the full document |

The switch and the iOS queue are read each time a query listener is registered. Listeners
that already exist keep what they have. A listener of full frames is registered with
exactly the `includeMetadataChanges` the app passed and keeps nothing between callbacks.
A listener that uses changes-only frames has these side effects:

- It is registered with Firestore with metadata changes, whatever the app passed.
  `onSnapshot` is still called for exactly the snapshots Firestore raises to a listener
  registered the way the app asked. Firestore's snapshots-in-sync event also fires for
  metadata-only updates of that query.
- Each metadata-only update of the query, such as a write's acknowledgement or a change
  of `IsFromCache`, costs one native callback on the main thread, even when `onSnapshot`
  is not called for it. When the update replaced documents, but no more than 32 or a
  quarter of the result (whichever is more), .NET usually also decodes a frame that
  carries them.
- It keeps its last result alive. See [Reading and retaining data](#reading-and-retaining-data).
- One pattern costs clearly more than with full frames: an app that listens without
  metadata changes and repeatedly writes a large part of the result in one batch. When a
  batch has more than 32 documents and more than a quarter of the result, each write after
  the first sends the whole result, and the shim also asks Firestore what changed, to learn
  whether the app is shown the write. A somewhat smaller batch can cost more too, because its
  acknowledgement is sent as well. The
  [wire format](wire-format.md#where-changes-only-frames-cost-more-than-full-frames)
  explains this and the smaller cases.

## Reading and retaining data

Snapshots are ordinary managed objects. Keep them beyond the callback or listener
lifetime without copying native storage. A snapshot already delivered is never modified.
Consecutive snapshots of a query listener share the `FirestoreDocument` objects that did
not change, so the same object means the same document contents. A different object does
not prove a change. A snapshot sent in full has new objects for every document, and so does
one whose `IsFromCache` changed. Until it is disposed or fails, a query listener that uses
changes-only frames keeps the documents of its last result alive, whether or not the app
still holds that snapshot. Each of its updates allocates at least 8 bytes per document of the
result.

`FirestoreSnapshot.Metadata` describes the snapshot as a whole. Each
`FirestoreDocument.Metadata` describes its own source and writes.
`FirestoreSnapshotMetadata.IsFromCache` indicates cached data. `HasPendingWrites`
indicates local changes awaiting acknowledgment. A pending change can be accepted
or rolled back.

| Question | How to read the answer |
|---|---|
| Did this document exist? | Check `Exists`. Missing documents keep their `Path` and last-segment `Id` with empty `Fields`. An existing document can also have no fields. |
| Is a field absent? | `Fields.TryGetValue` returns false and the indexer throws `KeyNotFoundException`. A present Firestore null returns true with `IsNull` set. Check the Boolean result because a default `FirestoreValue` is also null. |
| How do I address nested fields? | `FirestoreMap.TryGetPath(string, ...)` splits on dots. Use the segment overload for literal dots. Keys use ordinal comparison. |
| How do I read a typed value? | Check `FirestoreValue.Kind` or use the matching `TryGet…` method. A wrong-kind `As…` call throws `InvalidOperationException`. Integers and doubles remain distinct. |
| What if the native encoder encounters a type it doesn't support? | `FirestoreValueKind.Unsupported` preserves the native type name in `UnsupportedTypeName`. Vectors and types from newer SDKs arrive this way. Unknown binary tags instead fail decoding. |
| How are special values represented? | `FirestoreGeoPoint` carries latitude and longitude. Document references carry a path within a database, without database identity. `FirestoreTimestamp` carries Unix seconds and nanoseconds. UTC conversion truncates below 100 ns. An unresolved server timestamp follows the SDK default of null until resolved. |

Query constructors copy the document sequence. `FirestoreArray` and `FirestoreMap`
copy input collections and expose read-only access, including their enumerators.
`FirestoreValue` equality is structural. Array order matters, map key order does not,
and double equality compares bits. `FirestoreArray` and `FirestoreMap` are classes
with no equality operators, so `==` on them compares references. Call `Equals`.
`FirestoreDocument` has reference equality only. `FromBytes` copies the input. `AsBytes` and
`TryGetBytes` share read-only memory with the value. Copy it before editing. Mutating
the backing array through interop can corrupt equality and hash-based lookups. It also
changes the same value in later snapshots, which share the documents that did not change.

## Failure and recovery

A native registration refusal throws `InvalidOperationException` from `Listen` with
the native cause when available. No registration remains. After successful
registration a terminal failure stops delivery and calls `onError` at most once.
A transient network interruption can instead leave the SDK listening from cache.

- Inspect `FirestoreListenException.Code` (`FirestoreListenErrorCode`) for SDK failures such
  as permission denial. Native details, including the underlying exception when
  available, remain accessible. Correct the cause and register a fresh listener.
- `PeerlessFormatException` signals an encoding or decoding problem. Its `Offset`
  locates a decoding failure in a frame. Other decoder exceptions can also reach
  `onError`. When a changes-only frame cannot be applied to the previous result, the
  message says so and names the `FullQueryFrames` switch. Listening again recovers,
  because a new listener starts from a full frame.
- On Android, encoding can briefly need around five times the result's
  encoded size in Java heap while its buffers grow. That is a rough estimate. An
  `OutOfMemoryError` caught during encoding arrives inside a `PeerlessFormatException`.
  Use a smaller query, because listening again can fail the same way. An allocation
  failure after a frame is delivered is not caught and can end the process
  ([#156](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/156)).
- Handle application exceptions inside both callbacks. Exceptions escaping a native
  callback can terminate the process.

## Protocol and compatibility boundaries

`SnapshotDecoder.Decode` accepts either snapshot kind. `DecodeQuery` and
`DecodeDocument` reject the wrong kind. The decoder is thread-safe and borrows
the input only for the call. The [wire format](wire-format.md) has versions 1.0 and 1.1.
Document listeners and query listeners of full frames write 1.0. Query listeners that use
changes-only frames write 1.1, which adds a sequence section and frame kind 3.
Readers reject unknown major versions and accept later minor versions with skippable
sections. New value tags require a major change. So does a new frame kind, except kind 3,
which only the listener's own decoder reads. `Decode`, `DecodeQuery` and `DecodeDocument`
reject it.

The native shims ship with their matching managed bindings. On iOS, the first
listen checks C ABI version 5 and Firebase compatibility. Update both the
[header](../ios/PeerlessShim/include/PeerlessShim.h) and
[managed imports](../src/AdamE.Firestore.Peerless.iOS/Native.cs) when the C contract
changes. A missing symbol may fail at link or load time before these checks run.
On Android the binding is generated from the packaged Java interface. The
[package checks](../scripts/package_assets.py) verify JNI signatures and Apple
symbols. Keep these checks and the shared golden frames current independently
of managed API review.

## Reviewing an API change

The full nullable-aware signature inventories are
[core](../src/AdamE.Firestore.Peerless/PublicAPI.Shipped.txt),
[Android](../src/AdamE.Firestore.Peerless.Android/PublicAPI.Shipped.txt) and
[iOS](../src/AdamE.Firestore.Peerless.iOS/PublicAPI.Shipped.txt).
The Android SDK also emits a public `Resource` type. Its generated declarations
are tracked so a tooling change is visible. These files hold the API of
0.1.0-preview.2, which is the same as in 0.1.0-preview.1. Changes since the last release go in the
`PublicAPI.Unshipped.txt` next to each one.

1. Build the affected project in Release. PublicApiAnalyzers reports additions
   (RS0016) and removals (RS0017). Changing an existing annotation, such as
   `FirestoreDocument.Path` from `string` to `string?`, can trigger both diagnostics
   because the new signature replaces the old one. RS0036 asks you to add
   missing nullability annotations to a baseline declaration.
   Each library treats warnings as errors. CI runs these checks during its
   existing builds and runs `python3 scripts/test-public-api.py` to prove a
   temporary rename fails with both addition and removal diagnostics.
2. Review the change for callers, including parameter names, nullability and
   behavior. Update the affected `PublicAPI.Unshipped.txt` using the declaration
   from the diagnostic. Keep the declarations sorted and rebuild. Explain any
   breaking change and migration in the PR and release notes.
3. At release move accepted declarations into `PublicAPI.Shipped.txt` under
   `#nullable enable`. Preserve published history. Record subsequent removals
   with the analyzer's `*REMOVED*` syntax in the unshipped file.

Signature checks cannot verify runtime behavior. Review the
[snapshot and offline scenarios](../tests/Compatibility/SnapshotScenario.cs),
[metadata transitions](../tests/Compatibility/MetadataScenario.cs),
[terminal errors](../tests/Compatibility/TerminalScenario.cs),
[listener lifetime tests](../tests/AdamE.Firestore.Peerless.Tests/ListenerGateTests.cs)
and [frame boundaries](../tests/AdamE.Firestore.Peerless.Tests/FrameBoundaryTests.cs)
when changing these guarantees.
