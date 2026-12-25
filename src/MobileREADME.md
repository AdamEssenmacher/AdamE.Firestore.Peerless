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
| net11.0-android | AdamE.Firestore.Peerless.Android | API 24 | Xamarin.Firebase.Firestore 126.0.2.4 or newer 126.x |
| net11.0-ios | AdamE.Firestore.Peerless.iOS | iOS 15 | AdamE.Firebase.iOS.CloudFirestore 12.18.0 or newer 12.x |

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
works with Firestore bindings 126.0.2.4 and 126.0.2.5. If restore later fails with NU1107
for `Xamarin.AndroidX.Fragment`, raise Fragment.Ktx to the highest Fragment version named
in that error.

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
| `DocumentChanges` | Each callback has the full result. To find changes, match documents by `Path` and call `previous.Fields.Equals(current.Fields)`. Do not use `==` or `!=` on `Fields`. They compare references, so every document looks changed. Compare `Metadata` as well if you ask for metadata-only updates. A change inside a vector or other unsupported value is not detected. |
| `ListenSource` (cache only) | Always uses the default source, which also listens to the server. |
| `ServerTimestampBehavior` | An unresolved server timestamp is null, the SDK default. Use `TryGetTimestamp`, because `AsTimestamp` throws. |
| Android executor | Conversion and callbacks run on the main thread. |
| Android activity scope | Dispose the handle yourself when the screen closes. |
| Vector values | `Kind` is `Unsupported` and the numbers are not available. |

### Handle errors

A refused registration can throw `InvalidOperationException` immediately.
A terminal callback error stops the listener. For `FirestoreListenException`,
inspect `Code` and correct the cause, such as permissions, before subscribing
again. For `PeerlessFormatException`, record the offset and package versions.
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
- **Slow updates.** Each delivery decodes the entire result, including metadata-only
  events and changes to a single document. This happens on the callback thread
  before your code runs, which on Android is the main thread. Moving your own work
  to another thread does not reduce it. Bound queries, starting with about ten
  documents, and use document listeners for detail views. Then move any expensive
  processing of your own off the callback thread.
  Measure real update frequency and allocation on your devices using the
  [workload guide](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/blob/main/docs/mobile-workloads.md).
- **Out of memory on Android.** While its buffers grow, encoding a result can
  briefly need around five times its encoded size in the app's Java heap. That is
  a rough estimate, and results of tens of megabytes can fail. A failure caught
  during encoding reaches `onError` as a `PeerlessFormatException` and the listener
  stops. Listening again to the same result can fail the same way. Limit the query,
  or split large strings and blobs into documents you load separately.
