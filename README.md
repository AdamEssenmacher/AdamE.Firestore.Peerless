# AdamE.Firestore.Peerless

Firestore snapshot listening for .NET on Android, iOS, and macOS, without a managed peer per value.

With the ordinary bindings (`AdamE.Firebase.Android.Firestore`, `AdamE.Firebase.iOS.CloudFirestore`), every document, map,
boxed number and list item that crosses into .NET becomes a peer object: a JNI global reference held until GC on
Android, and an `NSObject` peer plus an `objc_msgSend` per call on iOS. Peerless moves that walk into small native shims
(a Kotlin/Java AAR on Android, an Objective-C/Swift xcframework on iOS). Each shim owns the Firestore listener,
serializes each snapshot into one byte buffer (for a query listener after its first snapshot, usually only the
documents that changed) and makes one call into .NET, where a plain .NET core decodes it and, for a query, rebuilds
the complete result.

On Android and iOS, the scope is listening without peers. Apps keep building queries with the existing bindings, and Peerless does the listening
and decoding. Peerless works in apps published with full NativeAOT, but doesn't require it. Everything is measured
against the Firestore emulator, compared with an ordinary listener that converts every document in every snapshot
and with one that converts only `DocumentChanges`.

## Get started on Android or iOS

The [mobile installation and migration guide](src/MobileREADME.md) is included in each mobile NuGet
and in the shared core. It covers query and document listeners, metadata, disposal, error recovery,
and troubleshooting Release NativeAOT builds.

From a single-target .NET 11 project, run the command for its platform. It installs the latest preview published on
NuGet.org ([releases](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/releases)):

```bash
# Android
dotnet package add AdamE.Firestore.Peerless.Android --prerelease

# iOS
dotnet package add AdamE.Firestore.Peerless.iOS --prerelease
```

On iOS, 0.1.0-preview.1 needs Firebase 12, and 0.1.0-preview.2 and later need Firebase 13.

Each brings in the matching [core package](https://www.nuget.org/packages/AdamE.Firestore.Peerless) automatically. On
Android, your app can't also contain Microsoft's `Xamarin.Firebase.Firestore`:
[replace it first](src/MobileREADME.md#if-another-package-uses-microsofts-firestore-binding). The API may still change
between previews, so read the [known limitations](CHANGELOG.md#known-limitations) before you adopt it.

To try the same sample without a cloud project, run the
[standalone package consumers](tests/consumers/README.md) against the Firestore emulator.

## Get started on native macOS

Install [AdamE.Firestore.Peerless.macOS](https://www.nuget.org/packages/AdamE.Firestore.Peerless.macOS/0.1.0-preview.2)
in a `net11.0-macos` project targeting macOS 14 or later.

```bash
dotnet package add AdamE.Firestore.Peerless.macOS --version 0.1.0-preview.2
```

Follow the [macOS setup guide](src/AdamE.Firestore.Peerless.macOS/README.md) to build the native
host with the bundled Swift package and Firebase. This package does not support Mac Catalyst.

## Build a local feed

Build your own packages to try an unreleased change.

For macOS, put `--macos` before the feed directory. This command requires Xcode and the `macos` workload and builds
only the core and macOS packages.

```bash
scripts/pack-local.sh --macos ~/RiderProjects/peerless-feed
```

To put the macOS and mobile packages in one local feed under one version, run both pack modes from the
same clean commit and omit the version argument.

Packing the mobile packages needs macOS with Xcode, the `android` and `ios` workloads, Android SDK platform 37.0
(`platforms;android-37.0`, which the .NET 11 Android build compiles against), and what Gradle needs to build the Android
shim: the Android SDK with platform 36, the JDK the .NET Android build uses (17 or 21; Gradle 8.13 doesn't run on 24 or
later), and network access the first time (Gradle, its Android plugin and Firestore's library download then). All three
get one version, which defaults to `0.1.0-local.<commit time>.g<commit>`. A build of a later commit sorts higher, and
local builds sort below the public `0.1.0-preview.N` releases. The time has one-second resolution, so two commits made
in the same second (a scripted rebase can do that) sort by their hashes and the older build can come out on top. Pin
the exact version the script prints rather than relying on `--prerelease` to pick the newest. Older scripts named local
builds `0.1.0-preview.g<commit>`, which sorts above every public release, so delete those from your feed. The script
lists any it finds there:

```bash
scripts/pack-local.sh ~/RiderProjects/peerless-feed
```

To use the feed, add its absolute path to the app's `NuGet.Config` alongside NuGet.org. If the app has no configuration
yet, create this file next to the solution:

```xml
<configuration>
  <packageSources>
    <add key="peerless-local" value="/absolute/path/to/peerless-feed" />
  </packageSources>
</configuration>
```

Then set `PEERLESS_VERSION` to the version the script printed, and install the package for your platform:

```bash
dotnet package add AdamE.Firestore.Peerless.Android --version "$PEERLESS_VERSION"
```

Use a normal `dotnet pack` for a mobile project. Packing refreshes the shim before binding it, even
after switching commits. Mobile packages reject `--no-build` because it bypasses that check.
Use `GeneratePackageOnBuild=true` only with `dotnet build`, since it skips the build step of direct
`dotnet pack`. Ordinary builds keep the incremental shim build.

The Android, iOS and macOS packages require the exact same core version because they use internal core APIs.
The Android shim targets Firestore 27 and the package constrains `AdamE.Firebase.Android.Firestore` to
`[127.3.0-preview.1,128)`. That binding is an unofficial fork of Microsoft's `Xamarin.Firebase.Firestore`, which stays
at Firestore 26, and an app [can't contain both](src/MobileREADME.md#if-another-package-uses-microsofts-firestore-binding). A direct package reference in your app can override these constraints. NuGet normally
reports NU1608 as a warning. On Android and iOS, Peerless also checks the resolved packages during the
build and rejects a mismatched core, a mismatched Firebase binding major or both Android bindings before compilation. See the
[mobile dependency matrix](tests/consumers/README.md#mobile-dependency-matrix) for tested versions,
diagnostics and reproduction. To fail restore on NU1608, add the following to your app project.

```xml
<PropertyGroup>
  <WarningsAsErrors>$(WarningsAsErrors);NU1608</WarningsAsErrors>
</PropertyGroup>
```

This covers every package in the app. A .NET MAUI Android app also needs the
[Fragment.Ktx reference](src/MobileREADME.md#in-a-net-maui-app) to build at all, and without it the setting
stops restore on that AndroidX conflict.

| path | what |
|---|---|
| [Mobile API contract](docs/mobile-api.md) | Android and iOS listener behavior, data ownership and public API baselines |
| [docs/wire-format.md](docs/wire-format.md) | The frame format both shims write (versions 1.0 and 1.1) |
| `src/AdamE.Firestore.Peerless` | Plain .NET: the value model and `SnapshotDecoder` |
| `src/AdamE.Firestore.Peerless.Android` | `PeerlessListener.Listen(query, onSnapshot, onError)` on Android, binding the shim |
| `android/peerless-shim` | The Java shim (AAR), with Kotlin tests against the golden frames |
| `src/AdamE.Firestore.Peerless.iOS` | `PeerlessListener.Listen(query, onSnapshot, onError)` on iOS, over the shim's C API |
| `ios/PeerlessShim` | The Objective-C shim (static xcframework, linked against the binding's own Firestore), with tests against the golden frames |
| `tests/AdamE.Firestore.Peerless.Tests.Android` | Test app: managed tests against the real Android receiver |
| `tests/AdamE.Firestore.Peerless.Tests.iOS` | Test app (simulator): managed tests against the real iOS receiver |
| `fixtures/wire` | Golden frames every encoder must reproduce byte for byte |
| `benchmarks/Shared` | The platform-neutral half of both benchmark apps: seeded documents, phases, settle points |
| `benchmarks/AdamE.Firestore.Peerless.Benchmarks.Android` | NativeAOT benchmark app: peered vs Peerless |
| `benchmarks/AdamE.Firestore.Peerless.Benchmarks.iOS` | NativeAOT benchmark app (simulator): peered baseline |

`AdamE.Firestore.Peerless.NoApple.slnf` is the solution without its iOS projects, for machines without the `ios`
workload (for example Linux CI): `dotnet build AdamE.Firestore.Peerless.NoApple.slnf`.

CI uses hosted runners for all pull requests, pushes to main and manual runs.
Keep the repository free of self-hosted runners. A pull request can change its own workflow.
In **Settings → Actions → General**, require approval for all external contributors and
review workflow and build changes before approving a run. See the
[release checks](docs/release-operations.md#hosted-ci) before staging.

```bash
dotnet test --project tests/AdamE.Firestore.Peerless.Tests        # decoder, properties, golden frames
dotnet run -c Release --project benchmarks/AdamE.Firestore.Peerless.Benchmarks.Decoder   # decode time and allocation
(cd android && ./gradlew :peerless-shim:testDebugUnitTest)         # Java encoder against the same golden frames
scripts/test-ios-shim.sh <simulator-udid>                          # Objective-C encoder against the same golden frames
scripts/test-android-managed.sh [adb-serial]                       # managed tests against the real Android receiver
scripts/test-ios-managed.sh <simulator-udid>                       # managed tests against the real iOS receiver
```

Using it on Android (queries are built with the ordinary binding):

```csharp
IDisposable listening = PeerlessListener.Listen(
    firestore.Collection("rooms").WhereEqualTo("open", true),
    snapshot =>
    {
        foreach (FirestoreDocument document in snapshot.Documents)
            if (document.Fields.TryGetValue("name", out var field) && field.TryGetString(out var name))
                Console.WriteLine($"{document.Id}: {name}");
    },
    error => Console.WriteLine(error.Message));   // required: FirestoreListenException or PeerlessFormatException
```

Disposing stops the listener from any thread: once `Dispose()` returns, no callback is running or will start (unless
you call it from inside a callback, which then is the last one). Because `Dispose()` waits for a callback in flight,
don't block inside a callback on a thread that is disposing that listener, and don't call `Dispose()` while holding a
lock the callback also takes; either deadlocks. The first error stops the listener. If you call `Listen` off the main
thread, either callback may run before you store the returned handle.
Exceptions thrown from your callbacks are not caught, as with ordinary Firestore listeners.

### Native macOS

The macOS package reuses the Apple listener shim and the common binary snapshot decoder. It exposes document and
query listeners with cache and pending-write metadata, plus SDK-backed atomic batches for set, merge, update, and
delete. Batch completion reports server acceptance or rejection. The SDK handles local pending writes and retries.

The [macOS guide](src/AdamE.Firestore.Peerless.macOS/README.md), included in the NuGet, walks through the setup with a
complete example. In short:

Reference `AdamE.Firestore.Peerless.macOS`. Add the `PeerlessMacNative` Swift package product from the NuGet's
`swift/PeerlessMacNative` directory to the native host image that links Firebase Auth. The NuGet exposes that path
as the `PeerlessMacSwiftPackage` MSBuild property. Use the same Firebase Apple SDK version in the host and dependency
graph. Call `adame_peerless_mac_abi_version()` from the host's native initialization code to retain the adapter
when linking. Configure the default Firebase app before using `new PeerlessFirestore(pathToHostImage)`. Pass the
image's absolute executable path. For a local run, call `UseEmulator` before starting operations.

`scripts/test-macos-managed.sh` tests the library against the native adapter and the real Firebase SDK, offline.

### Errors

`onError` receives a `FirestoreListenException` when Firestore reports a failure, or a `PeerlessFormatException` when
a snapshot can't be encoded or decoded; either way the listener has stopped. If the exception's message says that a
changes-only frame could not be applied, listening again recovers. `FirestoreListenException` follows
Plugin.Firebase's `CrossPlatformFirebaseAuthException` model: the native error is the `InnerException`
(`FirebaseFirestoreException` on Android, an `NSErrorException` wrapping the `NSError` on iOS, none on macOS), and
`NativeExceptionTypeName`, `NativeErrorDomain` (iOS and macOS), `NativeErrorCode` and `NativeErrorMessage` describe it
without platform code. Unlike Auth's codes, Firestore's are numbered the same on every platform, so `Code` (a
`FirestoreListenErrorCode`) is exact and needs no classifier:

```csharp
static string Describe(Exception error) => error switch
{
    FirestoreListenException { Code: FirestoreListenErrorCode.PermissionDenied } => "You don't have access to these rooms.",
    FirestoreListenException { Code: FirestoreListenErrorCode.Unavailable } => "Offline; retry later.",
    FirestoreListenException listen => $"{listen.NativeErrorCode}: {listen.NativeErrorMessage}",
    _ => error.Message,
};

// ...
    error => Console.WriteLine(Describe(error)));
```

A temporary network interruption can leave a listener active. Keep its registration while the SDK reconnects.
Enable metadata changes to observe a cached snapshot becoming server-confirmed even when no fields change.

After `onError`, dispose the old handle. If access was denied, wait until the account or permissions change,
then call `Listen` again to obtain a new handle. The failed registration will stay silent after access returns.
Avoid retrying an unchanged denied request in a loop. Other registrations can continue independently.

When Firestore refuses to register a query, such as an Android last-N limit without ordering, `Listen` throws
`InvalidOperationException` synchronously with the native exception as its `InnerException`. Fix the query
before retrying. There is no handle to dispose or callback to wait for.

Run the error and recovery checks with `python3 scripts/test-compatibility.py android emulator-5554` or
`python3 scripts/test-compatibility.py ios <simulator-udid>`. Leave loopback port 8181 free. The wrapper
runs the suite three times: with the frames an app gets by default, with full frames only, and with changes-only
frames wherever the shim allows one. Each pass
starts an isolated demo emulator with temporary test rules for one random fixture. These rules model
access changes without authentication and are unsuitable for deployment.

## Benchmarks (Android)

The published Android results were measured with Firestore 26.0.2, through Microsoft's `Xamarin.Firebase.Firestore`.
Peerless has since moved to Firestore 27.3.

The benchmark app seeds collections of 10, 100, 500 and 1000 realistic documents (16 fields: strings, longs, doubles, a
bool, timestamps, a reference, arrays, and maps nested two deep). It listens to each collection and converts its
snapshots into .NET values, either through the ordinary peered binding or through Peerless. In the `peered`,
`peerless-direct` and `peerless-bytes` modes every snapshot is converted in full on both sides, including one caused by
a single-document update. `peered-changes` converts only `DocumentChanges`, and `peerless-changes` measures a query
listener as it ships, with changes-only frames. For each callback it records
wall time, main-thread CPU time, managed allocations, GC count and pause time, and JNI global references. It also
records settled reference counts after forced GCs. The Peerless modes also split the time between the Java side (encoding)
and the .NET side (decoding). Each run first checks that both paths produce identical values on a collection that uses
every value kind. Both apps seed and update documents through the emulator's REST API, with .NET's own HTTP stack, so
the writes create no Java or Objective-C objects and the process-wide counts hold only what listening costs.

Requirements: .NET SDK 11.0.100 with the `android` workload, Android NDK r28 (Android NativeAOT needs it to link), a
JDK, the Firebase CLI, and an arm64 Android emulator (`Peerless_Bench_API36`, adb serial `emulator-5650`; how to
create it is at the top of `scripts/run-android-benchmark.sh`).

```bash
firebase emulators:start --only firestore --project demo-peerless     # Firestore on 8181, hub 4501 (see firebase.json)
FIRESTORE_PORT=8181 scripts/run-android-benchmark.sh emulator-5650 peered   # or one of the other modes above
scripts/compare-android.py results/android/COMPARISON.md results/android/20261103-*-r[12]   # the published emulator runs
```

The published runs are on the `benchmark-runs` branch, and `scripts/fetch-benchmark-runs.sh` puts them under
`results/` (see [results/README.md](results/README.md)). The comparison pools every run it is given by mode, so never
mix phone and emulator runs. The phone tables come from:

```bash
scripts/compare-android.py results/android/COMPARISON-devices.md results/android/*-device-r*
scripts/compare-ios.py results/ios/COMPARISON-devices.md results/ios/*-device-r*
```

An app that already reads only `DocumentChanges` does less work than the `peered` baseline. The
[changes-only comparison](results/changes-only/FINDINGS.md) measured such a listener against Peerless with full
frames, which convert the whole result for every snapshot. When one document of 1,000 changed, the
`DocumentChanges` listener took 2.9 ms per callback on the Pixel and 1.7 ms on the iPhone, against 43.7 ms and
25.6 ms for full frames. Full frames were ahead for first loads, results of about ten documents and single-document
listeners.

Query listeners now do the same kind of work by default, on Android and on iOS when Firestore calls back on the main
queue. After the first snapshot the shim usually sends only the documents that changed, and .NET rebuilds the complete
result. Peerless still has no public list of changes. Full frames remain

- for document listeners, and for query listeners of an iOS instance with a custom callback queue;
- for a snapshot where they are cheaper or safer, for example after most of the result changed;
- for apps that set the `AdamE.Firestore.Peerless.FullQueryFrames` AppContext switch to `true`.

[Measured on both phones](results/changes-only/FINDINGS-default.md), Peerless took less time than the
`DocumentChanges` listener when one document changed at a time. The exception is the first few updates (four at most)
after most of a result changed, which are sent in full. Median ms on the callback thread:

| One document changed, of | Pixel: `DocumentChanges` | Pixel: Peerless | iPhone: `DocumentChanges` | iPhone: Peerless |
|---:|---:|---:|---:|---:|
| 10 | 2.92 | **0.66** | 4.93 | **0.48** |
| 1,000 | 3.09 | **0.72** | 1.71 | **0.12** |
| 5,000 | 4.93 | **1.20** | 2.28 | **0.14** |

At 10,000 documents an update took 1.41 ms on the Pixel and 0.15 ms on the iPhone.

What is not claimed: no result of more than 10,000 documents has been measured. Each update allocates at least 8 bytes
per document of the result, however little changed, so its allocation still grows with the result. And
[some patterns](docs/wire-format.md#where-changes-only-frames-cost-more-than-full-frames) cost more than with full
frames, above all repeated batch writes to a large part of a result by an app that listens without metadata changes: up
to 1.6 times as much in these measurements, and on the Pixel already when a quarter of the result was written.

Findings: [step 1, peered baseline](results/android-peered/FINDINGS.md) and
[peered vs Peerless](results/android/FINDINGS.md).

The project ID is `demo-peerless`, so the app can never reach a real Firebase project. The emulator ports are
deliberately not the defaults.

## Using it on iOS

Queries are built with the ordinary binding:

```csharp
IDisposable listening = PeerlessListener.Listen(
    firestore.GetCollection("rooms").WhereEqualsTo("open", NSNumber.FromBoolean(true)),
    snapshot =>
    {
        foreach (FirestoreDocument document in snapshot.Documents)
            if (document.Fields.TryGetValue("name", out var field) && field.TryGetString(out var name))
                Console.WriteLine($"{document.Id}: {name}");
    },
    error => Console.WriteLine(error.Message));
```

The shim is a static xcframework with no copy of Firestore in it: its Firestore symbols resolve, at the app's link,
against the `FirebaseFirestoreInternal` and `FirebaseCore` frameworks that `AdamE.Firebase.iOS.CloudFirestore` already
links in. `src/AdamE.Firestore.Peerless.iOS` builds it with `ios/build-shim.sh` (Xcode needed) and packages it into the
assembly's `.resources.zip`, as a binding NuGet does. It is compiled against Firebase iOS 13.3.0, and `Listen` refuses
a different Firebase major version at run time. The device (`ios-arm64`) slice has run the benchmark on one
iPhone ([findings](results/FINDINGS-devices.md)). Firestore uses the main queue by default on iOS. For custom
queues, see the [mobile API contract](docs/mobile-api.md).

## Benchmarks (iOS)

The iOS app seeds the same documents and runs the same phases and settle points (`benchmarks/Shared`). It listens
either through `AdamE.Firebase.iOS.CloudFirestore` (converting each snapshot into the same plain .NET values as
Android's peered mode) or through Peerless. The modes are `peered`, `peered-changes`, `peerless` (full frames) and
`peerless-changes`, and mean what they do on Android. For each callback it records wall time, main-queue CPU time, managed
allocations, GC count and pause time, and `NSObject` peers: every peer created, and the peer table. The Peerless modes
also split the time between the Objective-C side (encoding) and the .NET side (decoding). It also records the settled
peer table after forced GCs. Each run first checks that a collection covering every value kind reads back exactly as
written, that Peerless decodes it identically to the peered binding, and that removal holds its contract while frames
are arriving (disposed from a thread-pool thread, mid-callback, and from inside a callback). A failed check fails the
run, and the script exits nonzero.

Requirements: .NET SDK 11.0.100 with the `ios` workload (27.2), Xcode 27.2, the Firebase CLI, and an arm64 iOS
Simulator of your own (the script installs over and terminates the app on it).

```bash
firebase emulators:start --only firestore --project demo-peerless     # Firestore on 8181 (see firebase.json)
scripts/run-ios-benchmark.sh <simulator-udid> peered                   # or another mode; extra args: -sizes 10,100
scripts/compare-ios.py results/ios/COMPARISON.md results/ios/20261103-15[23]*-r[12]   # the published simulator runs
```

To compare your own runs, name their directories and write to a new file. Pooling runs made under different host loads,
or on a phone and a simulator, makes the medians meaningless.

Findings: [step 4, iOS peered baseline](results/ios/FINDINGS.md) and
[step 5, iOS peered vs Peerless](results/ios/COMPARISON-FINDINGS.md).

## License

MIT
