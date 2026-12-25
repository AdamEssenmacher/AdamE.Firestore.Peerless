#!/usr/bin/env bash
# Runs the managed iOS tests (tests/AdamE.Firestore.Peerless.Tests.iOS) on an iOS Simulator: builds the test app
# (Release; the library's BuildPeerlessShim target builds the shim xcframework on a fresh checkout), installs it,
# launches it with its console attached, and waits for its 'MANAGED_TESTS passed=N failed=M' line. Exit code 0 means
# every test passed (and at least one ran).
#
# Usage: scripts/test-ios-managed.sh [--compat] <simulator-udid>
# --compat runs metadata, query and offline parity against demo-peerless on 127.0.0.1:8181.
# scripts/test-compatibility.py ios <simulator-udid> manages the Firestore emulator.
# It runs them twice: as an app gets them, then with PEERLESS_COMPAT_FRAMES=changes, where query
# listeners receive changes-only frames (an internal prototype) and the cases only those need run too.
set -euo pipefail

compat=0
if [[ "${1:-}" == --compat ]]; then
  compat=1
  shift
fi
if [[ $# != 1 || -z "$1" || "$1" == -* ]]; then
  echo "Usage: $0 [--compat] <simulator-udid>" >&2
  exit 2
fi
udid="$1"
root="$(cd "$(dirname "$0")/.." && pwd)"
project="$root/tests/AdamE.Firestore.Peerless.Tests.iOS"
app="$project/bin/Release/net11.0-ios/iossimulator-arm64/AdamE.Firestore.Peerless.Tests.iOS.app"
bundle="com.adame.firestore.peerless.tests"
timeout_seconds=120

fixture=unused
frames=full
if [[ "$compat" == 1 ]]; then
  # Five cases allow 290 seconds, plus startup and logging.
  timeout_seconds=330
  fixture="${PEERLESS_COMPAT_FIXTURE:-}"
  if [[ ! "$fixture" =~ ^[0-9a-f]{32}$ ]]; then
    echo "Use scripts/test-compatibility.py to provision the emulator and its isolated access rules." >&2
    exit 2
  fi
  frames="${PEERLESS_COMPAT_FRAMES:-full}"
  if [[ "$frames" != full && "$frames" != changes ]]; then
    echo "PEERLESS_COMPAT_FRAMES must be full or changes." >&2
    exit 2
  fi
  # The changes pass adds a count check (10 seconds) and seven cases of 90 seconds each: the four the Android suite
  # has, and three about Firestore's callback queue.
  if [[ "$frames" == changes ]]; then timeout_seconds=970; fi
fi

# Nonincremental when the embedded Firestore framework is missing or of another Firebase version: an incremental build
# reuses the frameworks it extracted for the previous package version. A framework's short version has three parts, so
# a package's fourth (revision) part, as in 12.5.0.4, is left out.
version="$(sed -n 's/.*"AdamE.Firebase.iOS.CloudFirestore" Version="\([^"]*\)".*/\1/p' \
  "$root/Directory.Packages.props")"
embedded="$(plutil -extract CFBundleShortVersionString raw \
  "$app/Frameworks/FirebaseFirestoreInternal.framework/Info.plist" 2>/dev/null || true)"
incremental=()
[[ "$embedded" == "$(cut -d. -f1-3 <<<"$version")" ]] || incremental=(--no-incremental)
# Likewise when Info.plist changed: an incremental build keeps the bundle's old compiled copy.
[[ "$project/Info.plist" -nt "$app/Info.plist" ]] && incremental=(--no-incremental)

# Quiet on success; on failure the build log is printed, since dotnet writes its errors to stdout.
buildlog="$(mktemp -t peerless-managed-build)"
log="$(mktemp -t peerless-managed-tests)"
trap 'rm -f "$buildlog" "$log"' EXIT
if ! dotnet build "$project" -c Release ${incremental[@]+"${incremental[@]}"} >"$buildlog" 2>&1; then
  cat "$buildlog" >&2
  echo "Build failed." >&2
  exit 1
fi

# CoreSimulatorService can die under load on CI runners ("Mach error -308 - (ipc/mig) server died"), failing whatever
# simctl call was in flight. It restarts on the next call, so a failed call is retried once the simulator is booted
# again; each failure is named, so a persistent one still reads clearly.
simctl() {
  local attempt
  for attempt in 1 2 3; do
    xcrun simctl "$@" && return 0
    echo "simctl $1 failed (attempt $attempt of 3)." >&2
    ((attempt < 3)) || return 1
    sleep 10
    xcrun simctl bootstatus "$udid" -b >/dev/null 2>&1 || true
  done
}

simctl bootstatus "$udid" -b >/dev/null
if ! model="$(simctl getenv "$udid" SIMULATOR_MODEL_IDENTIFIER)" ||
    [[ ! "$model" =~ ^(iPhone|iPad)[0-9]+,[0-9]+$ ]]; then
  echo "Could not determine simulator family. Expected an iPhone or iPad model identifier." >&2
  exit 1
fi
xcrun simctl terminate "$udid" "$bundle" 2>/dev/null || true
simctl install "$udid" "$app"

summary() { grep -aoE 'MANAGED_TESTS passed=[0-9]+ failed=[0-9]+' "$log" | tail -n 1 || true; }
launch_tests() {
local restart="$1"
# --console-pty keeps the app's stdout attached until it exits; the app exits by itself once the summary is printed.
# Polls until the summary appears, the launcher exits (the app ended, perhaps crashing), or the timeout. A launch that
# CoreSimulatorService dropped (see simctl above) is tried once more.
for launch in 1 2; do
  : >"$log" # Never read the previous process summary while the new launcher starts.
  SIMCTL_CHILD_PEERLESS_FIXTURE="$fixture" SIMCTL_CHILD_PEERLESS_RESTART="$restart" \
    SIMCTL_CHILD_PEERLESS_COMPAT="$compat" SIMCTL_CHILD_PEERLESS_FRAMES="$frames" xcrun simctl launch --console-pty --terminate-running-process "$udid" "$bundle" >"$log" 2>&1 &
  launcher=$!
  for ((waited = 0; waited < timeout_seconds; waited++)); do
    [[ -n "$(summary)" ]] && break
    kill -0 "$launcher" 2>/dev/null || break
    sleep 1
  done
  result="$(summary)"
  xcrun simctl terminate "$udid" "$bundle" 2>/dev/null || true
  wait "$launcher" 2>/dev/null || true
  [[ -z "$result" && "$launch" == 1 ]] && grep -q 'NSMachErrorDomain' "$log" || break
  tr -d '\r' <"$log"
  echo "The launch failed in CoreSimulator; trying once more." >&2
  sleep 10
  xcrun simctl bootstatus "$udid" -b >/dev/null 2>&1 || true
done
tr -d '\r' <"$log"

if [[ -z "$result" ]]; then
  echo "No MANAGED_TESTS line within ${timeout_seconds}s (the app crashed, hung or failed to launch)." >&2
  # UIKit and the runtime report launch failures (such as a missing scene life cycle) only to the unified log.
  echo "The app's errors and faults from the simulator's log:" >&2
  xcrun simctl spawn "$udid" log show --last 5m --style compact \
    --predicate 'process == "AdamE.Firestore.Peerless.Tests.iOS" AND (messageType == error OR messageType == fault)' \
    2>/dev/null | tail -n 20 >&2 || true
  exit 1
fi
if [[ "$model" == iPad* ]] && ! tr -d '\r' < "$log" | grep -aE '(^|[[:space:]])PEERLESS_IDIOM Pad$' >/dev/null; then
  echo "Managed tests did not launch with native iPad presentation." >&2
  exit 1
fi
passed="$(sed -E 's/.*passed=([0-9]+).*/\1/' <<<"$result")"
failed="$(sed -E 's/.*failed=([0-9]+).*/\1/' <<<"$result")"
if [[ "$failed" != 0 || "$passed" -eq 0 ]]; then
  echo "Managed tests failed: $result" >&2
  exit 1
fi

if [[ "$compat" == 1 ]]; then
  required=(metadata-mismatch-diagnostics metadata-reconnect batch-rejection-filter terminal-recovery snapshot-semantics)
  if [[ "$restart" == 1 ]]; then required=(offline-restart); fi
  if [[ "$frames" == changes ]]; then
    # Without changes-frames-used the pass could be green without one changes-only frame decoded.
    required+=(changes-frames-used)
    if [[ "$restart" != 1 ]]; then
      required+=(changes-exclude-retention changes-ordered-limit changes-ordered-limit-metadata changes-write-then-outside)
      required+=(changes-queue-main-target changes-queue-serial changes-queue-concurrent)
    fi
  fi
  for expected in "${required[@]}"; do
    if ! tr -d '\r' <"$log" | grep -aE "(^|[[:space:]])PASS $expected$" >/dev/null; then
      echo "The requested $expected test did not run." >&2
      exit 1
    fi
  done
fi
}

launch_tests 0
if [[ "$compat" == 1 ]]; then launch_tests 1; fi
