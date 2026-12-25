#!/usr/bin/env bash
# Runs the macOS library against its native adapter and the real Firebase Apple SDK, offline. Builds a host image from
# this checkout's Swift package (Package.swift, as the NuGet carries it) and tests/MacHost, then the managed tests that
# load it. Needs macOS with Xcode, and network access the first time, to download the Firebase SDK. No .NET workload.
#
# Usage: scripts/test-macos-managed.sh
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
host="$root/tests/MacHost"
swift build --package-path "$host" -c release
products="$(swift build --package-path "$host" -c release --show-bin-path)"

# A stand-in for a host image built from the Swift package of an earlier version, which .NET must refuse.
old="$products/libOldMacHost.dylib"
xcrun clang -dynamiclib -x c - -o "$old" <<<'int adame_peerless_mac_abi_version(void) { return 1; }'

cd "$root"
PEERLESS_MAC_HOST="$products/libMacHost.dylib" PEERLESS_OLD_MAC_HOST="$old" \
  dotnet test --project tests/AdamE.Firestore.Peerless.Tests.macOS -c Release
