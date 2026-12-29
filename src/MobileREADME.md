# Peerless for Firestore

Listen to Firestore queries and documents from .NET 11 on Android and iOS.
Keep your Firebase configuration, authentication, query builders and writes.
Peerless converts each snapshot into plain .NET values in one native-to-managed
delivery. You can keep the decoded objects after the callback returns.

## Install the mobile preview

Choose the package for your app target. Each platform package includes its native
shim and depends on both the matching core package and the ordinary Firebase binding.
The core package alone provides the value model and decoder for shared code.

| App target | Package | Minimum OS | Firebase binding |
| --- | --- | --- | --- |
| net11.0-android | AdamE.Firestore.Peerless.Android | API 24 | AdamE.Firebase.Android.Firestore 127.3.0-preview.1 or newer 127.x |
| net11.0-ios | AdamE.Firestore.Peerless.iOS | iOS 15 | AdamE.Firebase.iOS.CloudFirestore 13.3.0.1 or newer 13.x |

On iOS, remove or update any direct CloudFirestore 12.x reference. Otherwise restore
normally fails with `NU1605`. If restore allows 12.x, the build fails with `PEERLESS003`.
If you also use Auth or other `AdamE.Firebase.iOS.*` bindings, choose versions that
require the same exact `AdamE.Firebase.iOS.Core` revision to avoid `NU1107`.

Use the .NET 11 Android or iOS workload. NativeAOT is optional. The tested Release
consumers use it.
The tested toolchain includes Android SDK 37, JDK 21 and NDK r28, or Xcode 27.2
on macOS. See the [dependency matrix](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/tree/main/tests/consumers#mobile-dependency-matrix).

In a single-target project, run the matching command from its directory with a
feed containing the preview enabled. For a local feed keep NuGet.org enabled
for the ordinary bindings. For a multitarget app use conditional PackageReference
items per target framework. Pin all Peerless packages to the same exact version.

```sh
# Android
dotnet package add AdamE.Firestore.Peerless.Android --prerelease

# iOS
dotnet package add AdamE.Firestore.Peerless.iOS --prerelease
```

`--prerelease` picks the highest version in any enabled feed. To install a local
build, replace it with `--version` and the version that `scripts/pack-local.sh`
printed. That script is in the repository. See
[build a local feed](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/blob/main/README.md#build-a-local-feed).

Initialize Firebase once using your app's normal binding setup. Pass its configured
Firestore instance to the helpers below. If your app already initializes Firebase,
reuse that instance. The [runnable consumers](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/tree/main/tests/consumers)
show setup for both platforms with a disposable emulator and no cloud credentials.

### In a .NET MAUI app

Reference each package only for its own platform. Add this to the app project with
the preview version you chose. Peerless has no Mac Catalyst or Windows package.

```xml
<ItemGroup Condition="$([MSBuild]::GetTargetPlatformIdentifier('$(TargetFramework)')) == 'android'">
  <PackageReference Include="AdamE.Firestore.Peerless.Android" Version="PEERLESS_VERSION" />
  <PackageReference Include="Xamarin.AndroidX.Fragment.Ktx" Version="1.9.1" />
</ItemGroup>
<ItemGroup Condition="$([MSBuild]::GetTargetPlatformIdentifier('$(TargetFramework)')) == 'ios'">
  <PackageReference Include="AdamE.Firestore.Peerless.iOS" Version="PEERLESS_VERSION" />
</ItemGroup>
```

The `Xamarin.AndroidX.Fragment.Ktx` reference resolves a conflict between MAUI 11 and
the Firebase bindings, with or without Peerless. The bindings bring in AndroidX Fragment
1.9 while MAUI keeps Fragment.Ktx 1.8, and both contain the same classes. Without the
reference, restore reports NU1608 and the Android build stops with
`JAVA0000: Type androidx.fragment.app.FragmentKt is defined multiple times`.

Fragment.Ktx must match the Fragment version your other packages need. Version 1.9.1
works with Firestore binding 127.3.0-preview.1. If restore later fails with NU1107
for `Xamarin.AndroidX.Fragment`, raise Fragment.Ktx to the highest Fragment version named
in that error.

### If another package uses Microsoft's Firestore binding

On Android, Peerless uses `AdamE.Firebase.Android.Firestore`, an unofficial fork of Microsoft's
`Xamarin.Firebase.Firestore` with a newer Firestore. Both contain an assembly with the same name and
the same Java classes, so an app can have only one. If both are there, the build stops with
PEERLESS004. Replace your own reference to `Xamarin.Firebase.Firestore`. The namespaces stay
the same, and most code compiles as before. `DocumentReference` is now sealed, so a test double that
derives from it no longer compiles.

If another package brings it in, keep Microsoft's copies out of the app, using the versions the
error names:

```xml
<PackageReference Include="Xamarin.Firebase.Firestore" Version="126.0.2.5" ExcludeAssets="all" />
<PackageReference Include="Xamarin.Firebase.ProtoliteWellKnownTypes" Version="118.0.1.7" ExcludeAssets="all" />
```

The other package then runs on Firestore 27, which it was not built for. Test the parts of the app
that use it.

If the error names only `Xamarin.Firebase.ProtoliteWellKnownTypes`, another Firebase package such as
Performance Monitoring or In-App Messaging brings it in. Use its fork instead:
`AdamE.Firebase.Android.Perf` or `AdamE.Firebase.Android.InAppMessaging`.

If the app also targets Mac Catalyst or Windows, wrap the sample below and any other
code that uses Peerless in `#if ANDROID || IOS`.

## Listen to a collection and one document

Save this as `ItemListeners.cs` in the mobile app. Both methods request metadata
updates so a cached result can later be confirmed without a field changing.

```csharp
using System;
using AdamE.Firestore.Peerless;
#if ANDROID
using AdamE.Firestore.Peerless.Android;
using Database = Firebase.Firestore.FirebaseFirestore;
#elif IOS
using AdamE.Firestore.Peerless.iOS;
using Database = Firebase.CloudFirestore.Firestore;
#endif

public static class ItemListeners
{
    public static IDisposable WatchItems(Database db,
        Action<FirestoreQuerySnapshot> next, Action<Exception> error)
    {
#if ANDROID
        var query = db.Collection("items");
#else
        var query = db.GetCollection("items");
#endif
        return PeerlessListener.Listen(query, next, error, includeMetadataChanges: true);
    }

    public static IDisposable WatchOne(Database db,
        Action<FirestoreDocumentSnapshot> next, Action<Exception> error)
    {
#if ANDROID
        var document = db.Collection("items").Document("one");
#else
        var document = db.GetDocument("items/one");
#endif
        return PeerlessListener.Listen(document, next, error, includeMetadataChanges: true);
    }
}
```

In an async method, pass a configured Firestore instance named `db` and a
`Task` named `screenClosed` that completes on navigation away. The `using`
declarations dispose both listeners when the method exits. Replace the sample
paths and the `marker` field with your schema.

```csharp
void Report(Exception error) => Console.WriteLine(error.Message);

using var items = ItemListeners.WatchItems(db, snapshot =>
{
    Console.WriteLine($"{snapshot.Documents.Count} items, cached: {snapshot.Metadata.IsFromCache}");
}, Report);

using var one = ItemListeners.WatchOne(db, snapshot =>
{
    var doc = snapshot.Document;
    if (!doc.Exists)
        Console.WriteLine("Document missing");
    else if (doc.Fields.TryGetValue("marker", out var field) && field.TryGetString(out var marker))
        Console.WriteLine(marker);
}, Report);

await screenClosed;
```

## How query updates arrive

Every query callback gets the complete result. After the first snapshot Peerless
usually encodes and decodes only the documents that changed, and builds the new
result from the previous one. A document that did not change is then usually the
same `FirestoreDocument` object as before. A snapshot you already have is never
modified.

| Listener | What each callback encodes and decodes |
| --- | --- |
| Query on Android, or on iOS with the main queue as Firestore's callback queue (the default) | The first snapshot in full, then usually only the changed documents |
| Query on an iOS instance with any other callback queue, even one that targets the main queue | The entire result |
| Document | The full document |

Some later snapshots are still sent in full because that is cheaper or safer. For
example, this happens when a result's size changes a lot, after a large batch of your
own writes, and for one to four updates after most of a result changed, however
small those updates are.

A query listener that sends only changes also differs in these ways:

- **Memory.** It keeps the documents of its last result until you dispose it or it
  fails, even if your app no longer holds that snapshot. Each update also allocates
  at least 8 bytes for every document of the result, changed or not.
- **Metadata changes.** Peerless registers it with metadata changes whatever you
  pass. Your callback still runs only for the snapshots you asked for. However,
  Firestore's snapshots-in-sync event also fires for the query's metadata-only
  updates, and each of those costs one native callback on the main thread, and often
  the encoding and decoding of the documents your write changed.
- **Large batches of your own writes.** If your app repeatedly writes a large part of a
  result in one batch and listens without metadata changes, each write can cost more
  than it would in full: with 1,000 documents 1.3 times as much on a Pixel 9 Pro XL when
  250 were written, and 1.6 times on it and 1.5 times on an iPhone SE when 750 were. The
  [wire format](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/blob/main/docs/wire-format.md#where-changes-only-frames-cost-more-than-full-frames)
  lists the smaller cases, such as repeated changes to most of a result.

To send every snapshot in full, set this switch before you register listeners. Each
query listener registered afterwards encodes and decodes the entire result on every
callback, keeps nothing, and is registered with exactly the metadata option you pass.

```csharp
AppContext.SetSwitch("AdamE.Firestore.Peerless.FullQueryFrames", true);
```

## Migrate an existing listener

1. Keep the original query or document reference. Replace `AddSnapshotListener`
   with `PeerlessListener.Listen` and supply snapshot and error callbacks.
   Replace native registration removal with `Dispose()` on the returned handle.
   Stop the old listener before subscribing again.
2. Iterate `Documents` in query order or read the single `Document`. A missing
   document has `Exists == false`. Check the Boolean from `TryGetValue` to
   distinguish an absent field from a present `IsNull` value. Use typed accessors
   for integers and doubles separately. For `FirestoreValueKind.Unsupported`,
   inspect `UnsupportedTypeName` and fall back to the original binding if needed.
3. Use `Metadata.HasPendingWrites` for unacknowledged local changes and
   `Metadata.IsFromCache` for cached results. Omit the fourth argument to skip
   metadata-only updates. Offline listeners can reconnect without re-registration.
4. Dispose before account changes or navigation. Android invokes callbacks on the
   main thread. iOS uses Firestore's configured queue, normally the main queue.
   A callback may run before you store the handle when registering from another
   thread. Disposal waits for callbacks on other threads. Avoid holding locks
   they need. Self-disposal makes the current callback the last one.

### What Peerless does not support

Keep the ordinary listener where you depend on one of these.

| Ordinary listener option | With Peerless |
| --- | --- |
| `DocumentChanges` | Each callback has the full result. To find changes, match documents by `Path`. A document that is the same object as before (`ReferenceEquals`) did not change. For any other, call `previous.Fields.Equals(current.Fields)`, and compare `Metadata` as well if you ask for metadata-only updates. A different object is not proof of a change: a snapshot sent in full, or one whose `IsFromCache` changed, has new document objects, and `==` and `!=` on `Fields` compare references. `Equals` does not detect a change inside a vector or other unsupported value. |
| `ListenSource` (cache only) | Always uses the default source, which also listens to the server. |
| `ServerTimestampBehavior` | An unresolved server timestamp is null, the SDK default. Use `TryGetTimestamp`, because `AsTimestamp` throws. |
| Android executor | Conversion and callbacks run on the main thread. |
| Android activity scope | Dispose the handle yourself when the screen closes. |
| Vector values, BSON types, and bytes with a BSON subtype | `Kind` is `Unsupported` and the value itself is not available. |

### Handle errors

A refused registration can throw `InvalidOperationException` immediately.
A terminal callback error stops the listener. For `FirestoreListenException`,
inspect `Code` and correct the cause, such as permissions, before subscribing
again. For `PeerlessFormatException`, record the offset and package versions.
If its message says that a changes-only frame could not be applied, subscribe again
to recover. The message names the switch that sends every snapshot in full.
If its inner exception is an out-of-memory error, make the query smaller before
subscribing again.
Handle exceptions inside callbacks because an escaping exception can terminate
the app. See the [mobile API contract](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/blob/main/docs/mobile-api.md).

## Troubleshoot a Release build

- **Restore conflicts.** Check direct references and central version pins.
  NU1608 can signal a conflicting override. PEERLESS001 and PEERLESS003 indicate
  Android and iOS binding major mismatches. PEERLESS002 indicates mixed core
  and platform versions. Align versions and restore again.
- **Android JNI or Java errors.** Confirm the Android shim AAR and binding
  dependencies are present. Keep Xamarin.Grpc.Core 1.82.0.2 for the tested
  NativeAOT graph. An older binding can generate a broken ServerListener stub.
  If a class such as `FragmentKt` is defined multiple times, see
  [.NET MAUI](#in-a-net-maui-app).
- **iOS linker errors.** Check that the iOS package includes its resources archive
  and that the Firebase binding supplies the linked frameworks. Remove duplicate
  manually embedded shims. Clean stale build products after changing versions.
- **Only trimmed builds fail.** Restore normal package assets, including
  buildTransitive, and compare the Release publish with the runnable consumers.
  Check linker warnings and any custom trimming rules before changing preservation
  settings. Verify the actual device architecture.
- **Slow updates.** A query listener decodes its first snapshot in full and after that
  usually only the documents that changed. It decodes the entire result again in some
  cases, for example after most of it changed, and always on an iOS instance with a
  custom callback queue or when the `AdamE.Firestore.Peerless.FullQueryFrames`
  AppContext switch is set. See [how query updates arrive](#how-query-updates-arrive).
  A document listener always decodes the full document. Decoding happens on the
  callback thread before your code runs, which on Android is the main thread. Moving
  your own work to another thread does not reduce it.
  First loads, large changes and memory still grow with the result, so bound queries,
  starting with about ten documents, and use document listeners for detail views.
  Single-document updates have been measured on results of up to 10,000 documents.
  Then move any expensive processing of your own off the callback thread.
  Measure real update frequency and allocation on your devices using the
  [workload guide](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/blob/main/docs/mobile-workloads.md).
- **Out of memory on Android.** While its buffers grow, encoding a result can
  briefly need around five times its encoded size in the app's Java heap. That is
  a rough estimate, and results of tens of megabytes can fail. A failure caught
  during encoding reaches `onError` as a `PeerlessFormatException` and the listener
  stops. Listening again to the same result can fail the same way. Limit the query,
  or split large strings and blobs into documents you load separately.
