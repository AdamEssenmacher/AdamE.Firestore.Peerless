# Peerless for Firestore on macOS

Listen to Firestore documents and queries, and write atomic batches, from a native macOS app on .NET 11.
Each snapshot arrives as plain .NET values that you can keep after the callback returns.

This package is for `net11.0-macos` apps on macOS 14 or later. It does not support Mac Catalyst.

## How it fits together

Peerless on macOS calls Firebase through a small native library called the **host image**. Keep the app's only
copy of Firebase in this library so that Peerless and other Firebase products share the same configured app.
You build the host image with Swift from three parts:

- the Firebase Apple SDK
- the Peerless native adapter, which this NuGet package contains as Swift source
- a few lines of your own that configure Firebase

Your .NET code then loads the host image and uses it through the `PeerlessFirestore` class.

You need Xcode 27 and the .NET `macos` workload. The first Swift build downloads the Firebase SDK.

## 1. Install the package

Run this in your app's project directory.

```sh
dotnet package add AdamE.Firestore.Peerless.macOS --prerelease
```

## 2. Create the host image

Create a `FirestoreHost` directory next to your project file, with these two files.

`FirestoreHost/Package.swift`:

```swift
// swift-tools-version:6.2
import PackageDescription

let package = Package(
    name: "FirestoreHost",
    platforms: [.macOS(.v14)],
    products: [.library(name: "FirestoreHost", type: .dynamic, targets: ["FirestoreHost"])],
    dependencies: [
        .package(path: Context.environment["PEERLESS_SWIFT_PACKAGE"]!),
        .package(url: "https://github.com/firebase/firebase-ios-sdk.git", exact: "13.3.0", traits: ["Firestore"]),
    ],
    targets: [
        .target(name: "FirestoreHost", dependencies: [
            .product(name: "PeerlessMacNative", package: "PeerlessMacNative"),
            .product(name: "FirebaseFirestore", package: "firebase-ios-sdk"),
        ]),
    ])
```

Keep the Firebase version at 13.3.0. The adapter is built for that version, and an app can contain only one copy of
Firebase. If your app uses other Firebase products, such as Auth, add them to this package too, so that they share
the same Firebase app and signed-in user.

`FirestoreHost/Sources/FirestoreHost/FirestoreHost.swift`:

```swift
import FirebaseCore
import PeerlessMacNative

@_cdecl("firestore_host_configure")
public func configure() {
    // Without this call the linker leaves the adapter out of the library.
    _ = adame_peerless_mac_abi_version()
    FirebaseApp.configure()
}
```

`FirebaseApp.configure()` reads `GoogleService-Info.plist` from your app. Download that file for your app from the
Firebase console and put it next to your project file.

## 3. Build the host image

The package tells MSBuild where its Swift source is, in the `PeerlessMacSwiftPackage` property. Pass that path to the
Swift build. Run this in your project directory.

```sh
dotnet restore
export PEERLESS_SWIFT_PACKAGE="$(dotnet msbuild -getProperty:PeerlessMacSwiftPackage)"
swift build --package-path FirestoreHost -c release
```

This creates `FirestoreHost/.build/release/libFirestoreHost.dylib`, for the kind of Mac you build on.

**Build the host image again each time you update this package.** The two must match. If they don't, creating
`PeerlessFirestore` fails and the message tells you to rebuild.

## 4. Add the host image to your app

Add this to your project file. It copies the library and the Firebase configuration into the app bundle.

```xml
<PropertyGroup>
  <RuntimeIdentifier>osx-arm64</RuntimeIdentifier>
</PropertyGroup>
<ItemGroup>
  <NativeReference Include="FirestoreHost/.build/release/libFirestoreHost.dylib" Kind="Dynamic" />
  <BundleResource Include="GoogleService-Info.plist" />
</ItemGroup>
```

The `RuntimeIdentifier` must match the Mac you built the host image on: `osx-arm64` for Apple silicon, `osx-x64` for
Intel. Without it, a Release build covers both kinds and stops with a `lipo` error, because the host image covers one.

## 5. Listen and write

Configure Firebase once, before you create `PeerlessFirestore`. Give it the full path of the host image, which the
build puts in the app bundle's `Contents/MonoBundle` folder. Don't build the path from `AppContext.BaseDirectory`: in a
NativeAOT app that is a different folder.

```csharp
using System.Runtime.InteropServices;
using AdamE.Firestore.Peerless;
using AdamE.Firestore.Peerless.macOS;
using Foundation;

static class Rooms
{
    [DllImport("libFirestoreHost.dylib")]
    static extern void firestore_host_configure();

    public static PeerlessFirestore Open()
    {
        firestore_host_configure();
        return new PeerlessFirestore(
            Path.Combine(NSBundle.MainBundle.BundlePath, "Contents/MonoBundle/libFirestoreHost.dylib"));
    }

    public static IDisposable Watch(PeerlessFirestore firestore) => firestore.ListenToDocument("rooms/lobby",
        snapshot =>
        {
            if (snapshot.Document.Fields.TryGetValue("state", out var state) && state.TryGetString(out var text))
                Console.WriteLine($"The lobby is {text}.");
        },
        error => Console.WriteLine($"The listener stopped: {error.Message}"));

    public static void OpenLobby(PeerlessFirestore firestore) => firestore.Commit(
        [new FirestoreWrite("rooms/lobby", FirestoreWriteKind.Merge,
            [KeyValuePair.Create("state", FirestoreValue.FromString("open"))])],
        error => Console.WriteLine(error is null ? "Saved." : $"Not saved: {error.Message}"));
}
```

Things to know:

- **Callbacks run on the main queue**, unless your host image configures another queue for Firestore. The main queue
  works only while the app's main run loop is running, as it is in any AppKit app.
- **Dispose a listener to stop it.** No callback runs after `Dispose()` returns.
- **The first error is the last callback.** Fix the cause, then listen again.
- **`Commit` reports back when the server answers.** While the app is offline the batch stays queued, but your
  listeners already show the change.
- **To use the Firestore emulator**, call `UseEmulator("127.0.0.1", 8080)` before you listen or write anything.

## When something fails

- **`DllNotFoundException`**: the host image is not at the path you passed. Check that it is in the app bundle's
  `Contents/MonoBundle` folder (step 4) and that your path points there (step 5).
- **`EntryPointNotFoundException`**: the library doesn't contain the adapter. Check the call to
  `adame_peerless_mac_abi_version()` in step 2.
- **`InvalidOperationException` that names an adapter version**: the host image is from another version of this
  package. Repeat step 3.
- **`FirestoreListenException`**: Firestore reported an error. `Code` is Firestore's code, such as `PermissionDenied`.
  For other errors, `NativeErrorDomain` and `NativeErrorCode` identify the original `NSError`.
- **NU1202 when you install**: the project doesn't target `net11.0-macos`.
