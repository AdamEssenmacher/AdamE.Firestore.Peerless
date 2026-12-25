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

## Reading and retaining data

Snapshots are ordinary managed objects. Keep them beyond the callback or listener
lifetime without copying native storage. `FirestoreSnapshot.Metadata` describes the
snapshot as a whole. Each `FirestoreDocument.Metadata` describes its own source and
writes. `FirestoreSnapshotMetadata.IsFromCache` indicates cached data. `HasPendingWrites`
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
the backing array through interop can corrupt equality and hash-based lookups.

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
  `onError`. On Android, encoding can briefly need around five times the result's
  encoded size in Java heap while its buffers grow. That is a rough estimate. An
  `OutOfMemoryError` caught during encoding arrives inside this exception. Use a
  smaller query, because listening again can fail the same way. An allocation
  failure after a frame is delivered is not caught and can end the process
  ([#156](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/156)).
- Handle application exceptions inside both callbacks. Exceptions escaping a native
  callback can terminate the process.

## Protocol and compatibility boundaries

`SnapshotDecoder.Decode` accepts either snapshot kind. `DecodeQuery` and
`DecodeDocument` reject the wrong kind. The decoder is thread-safe and borrows
the input only for the call. The [wire format](wire-format.md) is version 1.0.
Readers reject unknown major versions and accept later minor versions with skippable
sections. New value tags or frame kinds require a major change.

The native shims ship with their matching managed bindings. On iOS, the first
listen checks C ABI version 4 and Firebase compatibility. Update both the
[header](../ios/PeerlessShim/include/PeerlessShim.h) and
[managed imports](../src/AdamE.Firestore.Peerless.iOS/Native.cs) when the C contract
changes. A missing symbol may fail at link or load time before these checks run.
On Android the binding is generated from the packaged Java interface. The
[package checks](../scripts/package_assets.py) verify JNI signatures and Apple
symbols. Keep these checks and the shared golden frames current independently
of managed API review.

## Reviewing an API change

The full nullable-aware signature inventories are
[core](../src/AdamE.Firestore.Peerless/PublicAPI.Unshipped.txt),
[Android](../src/AdamE.Firestore.Peerless.Android/PublicAPI.Unshipped.txt) and
[iOS](../src/AdamE.Firestore.Peerless.iOS/PublicAPI.Unshipped.txt).
The Android SDK also emits a public `Resource` type. Its generated declarations
are tracked so a tooling change is visible. The first preview is still unshipped.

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
