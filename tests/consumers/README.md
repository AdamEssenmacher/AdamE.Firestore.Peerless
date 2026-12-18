# Package-only NativeAOT checks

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

The build packs core and the selected platform from the working tree and validates the
actual binaries with the same checks as the package dependency suite. It copies the
consumer sources out of the repository and uses fresh NuGet package and HTTP caches.
Each project references only the platform package. Peerless packages are mapped to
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
down at the end. It exercises both listener overloads, waits for server metadata
and a changed field after query disposal, and verifies permission denial on a
separate document. Each launch must return its own pass token. No cloud project,
physical device or Firebase CLI is required.
