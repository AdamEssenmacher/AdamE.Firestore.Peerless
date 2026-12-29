#!/usr/bin/env bash
# Runs the Objective-C encoder's golden-fixture tests, and the listener's lock/removal/release tests, headless on an iOS Simulator: builds a small test executable
# against the shim and the static frameworks the iOS benchmark app links (the same FirebaseFirestore an app ships),
# then runs it with `simctl spawn`. Exit code 0 means every test passed. Before that it checks that the shim's two
# C API version numbers agree, that the numbers for what a query listener sends do too, and what the shipped library
# exports.
#
# Usage: scripts/test-ios-shim.sh <simulator-udid>
set -euo pipefail

udid="${1:?usage: test-ios-shim.sh <simulator-udid>}"
root="$(cd "$(dirname "$0")/.." && pwd)"

# The shim's C API version and the .NET declarations' must be bumped together.
header_abi="$(sed -n 's/^#define ADAME_PEERLESS_ABI_VERSION \([0-9][0-9]*\)$/\1/p' "$root/ios/PeerlessShim/include/PeerlessShim.h")"
managed_abi="$(sed -n 's/.*public const int AbiVersion = \([0-9][0-9]*\);.*/\1/p' "$root/src/AdamE.Firestore.Peerless.iOS/Native.cs")"
if [[ -z "$header_abi" || "$header_abi" != "$managed_abi" ]]; then
  echo "C API version mismatch: PeerlessShim.h has '${header_abi}', Native.cs has '${managed_abi}'. Bump both together." >&2
  exit 1
fi
# So must the numbers for what a query listener sends, which each side writes out. A swapped or mistyped one still
# compiles and still gives right snapshots (in the wrong mode), so nothing else would notice. The space after the
# macro's name keeps ..._CHANGES from matching ..._CHANGES_ALWAYS.
for pair in FULL:FramesFull CHANGES:FramesChanges CHANGES_ALWAYS:FramesChangesAlways; do
  macro="ADAME_PEERLESS_FRAMES_${pair%%:*}"
  constant="${pair##*:}"
  header_frames="$(sed -n "s/^#define $macro  *\([0-9][0-9]*\)\( .*\)\{0,1\}$/\1/p" "$root/ios/PeerlessShim/include/PeerlessShim.h")"
  managed_frames="$(sed -n "s/.*public const int $constant = \([0-9][0-9]*\);.*/\1/p" "$root/src/AdamE.Firestore.Peerless.iOS/Native.cs")"
  if [[ -z "$header_frames" || "$header_frames" != "$managed_frames" ]]; then
    echo "Frames value mismatch: PeerlessShim.h has $macro '${header_frames}', Native.cs has $constant '${managed_frames}'." >&2
    exit 1
  fi
done
shim="$root/ios/PeerlessShim"
out="$root/ios/build"
unpacked="$root/benchmarks/AdamE.Firestore.Peerless.Benchmarks.iOS/obj/Release/net11.0-ios/iossimulator-arm64"

# The Firebase version build-shim.sh builds against (Directory.Packages.props), not whichever ios/build/firebase-*
# happens to sort first: an older extraction may still be there.
version="$(sed -n 's/.*"AdamE.Firebase.iOS.CloudFirestore" Version="\([^"]*\)".*/\1/p' "$root/Directory.Packages.props")"
headers="$out/firebase-$version"

# Building the app unpacks every framework the binding and its dependencies link into it. The binding leaves a marker
# with its version there, so the app is built only when that is missing or of another version.
if [[ ! -f "$unpacked/AdamE.Firebase.iOS.CloudFirestore.$version.unpacked" ]]; then
  dotnet build "$root/benchmarks/AdamE.Firestore.Peerless.Benchmarks.iOS" -c Release --no-incremental >/dev/null
fi
# Always, after the app build: the app build's shim target skips itself while the xcframework is up to date (so it may
# not have extracted the headers), and this checks that the shipped library still builds (-Wextra, the device slice,
# no ADAME_PEERLESS_TESTING), which the test's own compile below does not.
"$root/ios/build-shim.sh" >/dev/null
[[ -d "$headers/FirebaseFirestoreInternal.xcframework" ]] || { echo "No extracted Firebase $version in $out (build-shim.sh failed?)" >&2; exit 1; }

# The header promises that every symbol is prefixed adame_peerless_ (Objective-C classes: AdamEPeerless), and the
# library is linked into every app that uses the package. So the shipped library, in each slice and each of its
# architectures, may define no global symbol outside those prefixes, function or data (what the compiler makes for a
# block aside: its copy and destroy helpers and its descriptor), and none of the test hooks: a helper or a variable
# that should have been static would be the first, and a build that defines ADAME_PEERLESS_TESTING the second.
for lib in "$out"/lib/*/libPeerlessShim.a; do
  [[ -f "$lib" ]] || { echo "No shim library in $out/lib (build-shim.sh failed?)" >&2; exit 1; }
  exported="$(xcrun nm -arch all -gU "$lib")"
  # A symbol's line is its address, its type and its name; every other line names an object file or is empty. A
  # listing with no symbol line at all is one this can't read, not a library that exports nothing.
  stray="$(awk '$1 ~ /^[0-9a-f]+$/ && NF >= 3 {
      symbols++
      if ($3 !~ /^_adame_peerless_/ && $3 !~ /^___(copy|destroy)_helper_block_/ && $3 !~ /^___block_descriptor_/ &&
          $3 !~ /^_OBJC_(CLASS|METACLASS|IVAR)_\$_AdamEPeerless/)
        print $2, $3
    }
    END { if (!symbols) print "(no symbols read)" }' <<<"$exported")"
  [[ -z "$stray" ]] || { echo "$lib exports symbols outside the adame_peerless_ and AdamEPeerless prefixes: $stray" >&2; exit 1; }
  hooks="$(grep '_adame_peerless_testing_' <<<"$exported" || true)"
  [[ -z "$hooks" ]] || { echo "$lib exports test hooks: $hooks" >&2; exit 1; }
done
slice=ios-arm64_x86_64-simulator
sysroot="$(xcrun --sdk iphonesimulator --show-sdk-path)"
# Some of the frameworks are written in Swift.
swift_libraries="$(dirname "$(dirname "$(xcrun --find swiftc)")")/lib/swift/iphonesimulator"
exe="$out/tests/GoldenFixtureTests"
mkdir -p "$(dirname "$exe")"

# Firestore and everything it needs are static, so all of them are linked in. -ObjC loads their categories, as in an app.
frameworks=()
for framework in "$unpacked"/*.xcframework.zip/*.xcframework/"$slice"/*.framework; do
  [[ -d "$framework" ]] || { echo "No unpacked frameworks in $unpacked" >&2; exit 1; }
  frameworks+=(-F "$(dirname "$framework")" -framework "$(basename "$framework" .framework)")
done

# The shim's sources are compiled in with ADAME_PEERLESS_TESTING, which adds the listener test hooks the shipped
# library (build-shim.sh, linked into apps) leaves out.
xcrun --sdk iphonesimulator clang "$shim/tests/GoldenFixtureTests.m" "$shim/tests/ListenerTests.m" \
  "$shim/tests/ChangesTests.m" "$shim/tests/TestSupport.m" "$shim"/src/*.m \
  -DADAME_PEERLESS_TESTING -DADAME_PEERLESS_FIREBASE_VERSION="\"$version\"" \
  -o "$exe" -target arm64-apple-ios15.0-simulator -isysroot "$sysroot" -fobjc-arc -fobjc-arc-exceptions -fmodules -Wall -Werror \
  -I "$shim/include" -F "$headers/FirebaseFirestoreInternal.xcframework/$slice" -F "$headers/FirebaseCore.xcframework/$slice" \
  "${frameworks[@]}" -ObjC -lc++ -L "$swift_libraries" -framework Foundation -framework Security -framework UIKit \
  -framework SystemConfiguration -framework Network

xcrun simctl bootstatus "$udid" -b >/dev/null
xcrun simctl spawn "$udid" "$exe" "$root/fixtures/wire"
