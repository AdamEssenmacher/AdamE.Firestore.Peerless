# Package consumer checks

## Native macOS

On a Mac with Xcode and the .NET `macos` workload, use the
[verified preview feed](../../docs/mobile-preview.md#rehearse-without-publishing).

```sh
scripts/test-macos-package.sh "$FEED" "$VERSION"
```

The script builds a `net11.0-macos` library in a fresh directory with an empty cache.
Only the candidate feed can supply Peerless. The script compares both restored archives
and the DLLs copied to the consumer output, then builds the test host from the package's
Swift sources. The offline Firebase suite loads that host and those DLLs from a console
test process. The build needs network access for SDK dependencies. The tests use local
writes with Firestore networking disabled.

### Listeners against the emulator

This check also needs Java 21. It runs a real app against the Firestore emulator.

```sh
# A version published on NuGet.org
python3 -B scripts/test-macos-listeners.py "$VERSION"

# A verified preview feed
python3 -B scripts/test-macos-listeners.py "$VERSION" --candidate "$FEED"
```

The script copies [macOSApp](macOSApp/Main.cs) out of the repository and sets it up as the
[macOS guide](../../src/AdamE.Firestore.Peerless.macOS/README.md) describes, with empty NuGet caches.
It builds the host image from the restored package and publishes a Release NativeAOT app for this Mac.
Without `--candidate` every package comes from NuGet.org.

The app checks a query and a document listener, disposal, and an accepted and a refused batch.
It compares the server's final documents, then listens again after a permission error. The script
starts its own emulator on loopback port 8383 and stops it at the end. It installs nothing. Use the
checkout that matches the version, because the app pins the Firebase version the package needs.

## Android and iOS NativeAOT checks

Run from the repository root with its .NET SDK and the selected platform workload.
Use JDK 21 and a dedicated booted emulator or simulator. Android needs SDK platforms 36
and 37, NDK r28 and adb. iOS needs Xcode 27.2 on Apple silicon. Use an empty output
directory for each invocation. The build restores third-party dependencies from NuGet.org.

```sh
# arm64 Android emulator (for an x86_64 emulator add --emulator x64 to the build)
python3 scripts/build-consumers.py Android /tmp/peerless-android
python3 scripts/test-consumers.py emulator-5554 /tmp/peerless-android

# iOS simulator
python3 scripts/build-consumers.py iOS /tmp/peerless-ios
python3 scripts/test-consumers.py <simulator-udid> /tmp/peerless-ios
```

Both apps compile [ItemListeners.cs](ItemListeners.cs) and call its query and document
helpers from [Smoke.cs](Smoke.cs). The builder verifies that the README inside each
NuGet contains that exact example before building the apps.

The build packs core and the selected platform from the working tree and validates the
actual binaries with the same checks as the package dependency suite. It copies the
consumer sources out of the repository and uses fresh NuGet package and HTTP caches.
The minimum run references only the platform package. The latest run adds a direct
reference to the pinned Firestore binding. Peerless packages are mapped to
the temporary feed and checked byte-for-byte after restore. Each build produces
Release NativeAOT artifacts and prints their SHA-256 hashes.

Android produces a test-signed arm64 APK plus an optional x64 APK. iOS produces a
simulator app and an unsigned arm64 device app, both archived with ditto. The iOS
SDK needs the simulator build workaround used by the benchmark. Device artifacts
are for later qualification and do not include distribution credentials. CI retains
the artifacts and corresponding NuGet packages for seven days.

The runner installs and then removes `com.adame.firestore.peerless.consumer` on
the selected test target. It starts its own Firestore emulator JVM on loopback port
8383, uses temporary rules for project `demo-peerless-consumer`, and shuts the JVM
down at the end. It exercises both listener overloads. The query listener sees one
of its two documents change, and the other must stay the same object, which only a
changes-only frame gives. After its disposal another write must reach the document
listener and not the query's. Permission denial is verified on a separate document.
The app seeds its documents with the emulator's owner token, which the rules do not
bind. Each launch must return its own pass token. No cloud project, physical device
or Firebase CLI is required.

## Mobile dependency matrix

The minimum row checks the graph that NuGet selects from the platform package alone.
The latest row pins the newest Firestore binding within the supported major
on NuGet.org. For Android that is the only 127.x as of December 28, 2026, and for iOS
the newest 13.x as of December 29, 2026. Both are also the minimum, so for now each
platform's two rows are the same. Update the pins in `scripts/build-consumers.py`
and this table together after qualifying a new release. Other transitive packages
follow NuGet resolution. The full resolved package list is retained per runtime
identifier in `*-packages.txt`.

| Platform | Graph | Firestore binding | Native Firestore SDK | Xamarin.Grpc.Core |
|---|---|---|---|---|
| Android | Minimum | AdamE.Firebase.Android.Firestore 127.3.0-preview.1 | 27.3.0 | 1.82.0.2 |
| Android | Latest | AdamE.Firebase.Android.Firestore 127.3.0-preview.1 | 27.3.0 | 1.82.0.2 |
| iOS | Minimum | AdamE.Firebase.iOS.CloudFirestore 13.3.0.1 | 13.3.0 | N/A |
| iOS | Latest | AdamE.Firebase.iOS.CloudFirestore 13.3.0.1 | 13.3.0 | N/A |

Both rows use .NET SDK 11.0.100 with workload set 11.0.100.1 and Release NativeAOT.

| Platform | Workload | Target and minimum OS | Native tools |
|---|---|---|---|
| Android | 37.2.31 | net11.0-android, API 37, minimum API 24 | SDK 36 for Gradle, JDK 21, NDK 28.2.13676358 |
| iOS | 27.2.11039 | net11.0-ios, SDK 27.2, minimum iOS 15 | Xcode 27.2 |

The Android package requires Xamarin.Grpc.Core 1.82.0.2 or newer, as its Firestore
binding does. Version 1.82.0.1's ServerListener binding generates a Java stub without
`transportCreated` under the .NET 11 NativeAOT typemap. The consumer checks the
selected gRPC version and builds the app with that transitive dependency.

Run the commands above once per graph, passing `--dependencies minimum` or
`--dependencies latest` to the build and supplying a fresh output directory
for each. CI builds and runs both graphs, including the emulator's x64 Android
APK. Device outputs are build evidence only. They need separate physical testing.

### Conflict checks

Run `python3 scripts/test-package-dependencies.py Android` and
`python3 scripts/test-package-dependencies.py iOS` to exercise isolated direct
overrides. These tests use synthetic future package versions, resolve their
compile assets and stop before loading them.

| Override | Normal restore | Build diagnostic | Fix |
|---|---|---|---|
| AdamE.Firebase.Android.Firestore 128.0.0 | NU1608 warning | PEERLESS001 | Remove the override or select a compatible 127.x binding. |
| Microsoft's Xamarin.Firebase.Firestore, or its ProtoliteWellKnownTypes, as well | Succeeds | PEERLESS004 | [Keep Microsoft's copies out of the app](../../src/MobileREADME.md#if-another-package-uses-microsofts-firestore-binding). |
| A newer core than the platform package | NU1608 warning | PEERLESS002 | Use the exact same Peerless version for all packages. |
| AdamE.Firebase.iOS.CloudFirestore 14.0.0 | Satisfies the lower bound | PEERLESS003 | Use a supported 13.x binding. |

If you treat NU1608 as an error, restore fails when you select Android Firestore
binding 128 or a newer Peerless core than the platform package. A duplicate
Microsoft binding still restores and triggers PEERLESS004 at build time.

The mobile packages supply a `buildTransitive` target that checks resolved compile
and runtime package versions even when NU1608 stays a warning. Keep these
assets enabled. This check covers NuGet packages and cannot detect manually
substituted native libraries. The Apple shim still checks the linked SDK at runtime.

### USB Android check

Use the version, full commit and manifest digest from the trusted run. Point
FEED at the four packages, four symbol archives and their manifest. Install the Android SDK
command-line tools and platform tools. With ANDROID_HOME set, run the build-only
check first. It needs no device.

```sh
export PATH="$ANDROID_HOME/platform-tools:$ANDROID_HOME/cmdline-tools/latest/bin:$PATH"
python3 -B scripts/qualify_android_consumer.py "$FEED" "$VERSION" "$COMMIT" "$DIGEST"
```

For the physical smoke test, connect only the dedicated unlocked arm64 phone
over USB and authorize debugging. Set SERIAL to its exact adb serial. Keep
TCP 8383 free on both ends. Leave other reverse mappings alone. Run in a
private workspace and use only synthetic data.

```sh
python3 -B scripts/qualify_android_consumer.py "$FEED" "$VERSION" "$COMMIT" "$DIGEST" \
  --target "$SERIAL" --confirm-test-device
```

Each invocation builds a signed Release NativeAOT APK with a fresh application
ID and checks the restored packages and APK ID. Only the USB build uses device
loopback through adb reverse. Ordinary emulator builds still use 10.0.2.2.
The runner rechecks the USB target before installing, refuses existing mappings
and only accepts a fresh result token from this run. It attempts to remove the
temporary app and mapping on exit. After an interruption or disconnect, inspect
the device and mappings manually. Keep raw logs private. Record the final JSON,
runtime and selected Firebase version with the candidate evidence. Add
`--dependencies latest` to test the newer pin. Confirm the run was staged before
using this evidence for release.

### Signed iPhone and iPad check

Use a Mac with local Apple development signing credentials and a wildcard profile
covering the dedicated device. Use a private working directory and keep build
logs private. Get the version, full commit and manifest digest from the trusted
release workflow. The feed must contain the four packages, four symbol archives and manifest.

```sh
export CODESIGN_KEY CODESIGN_PROVISION
python3 -B scripts/qualify_apple_consumer.py ipad "$FEED" "$VERSION" "$COMMIT" "$DIGEST"
```

This builds the Release NativeAOT consumer for ios-arm64, checks the package
hashes and verifies the universal app signature. It does not install anything.
For device testing connect the unlocked iPad over USB with Developer Mode enabled
and prepare it in Xcode. Set LAN_HOST to the Mac's private IPv4 address on a
trusted, isolated test network reachable by the iPad. Only use synthetic data.
The temporary Firestore emulator binds that address on TCP 8383. Anyone on the
network can make administrative requests while it runs.

```sh
export LAN_HOST
python3 -B scripts/qualify_apple_consumer.py ipad "$FEED" "$VERSION" "$COMMIT" "$DIGEST" \
  --target "$UDID" --confirm-test-device
```

Allow Local Network access when prompted on each fresh install. The first
idempotent write retries transport failures for up to 20 seconds within the
60-second smoke budget. HTTP errors and failures of later writes are not retried.
The runner uses a unique application
identifier and attempts to uninstall that app on exit. Check the device manually
after a hard interruption. Use `iphone` for a phone or `--dependencies latest` for
the newer binding. Preserve the final JSON summary alongside the release evidence.
Record whether the feed is a rehearsal or the intended candidate. A signed build
alone cannot demonstrate device execution. This smoke check does not cover a
real application's integration or sustained listener behavior.
