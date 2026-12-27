#!/usr/bin/env bash
# Runs the managed iOS tests (tests/AdamE.Firestore.Peerless.Tests.iOS) on an iOS Simulator: builds the test app
# (Release; the library's BuildPeerlessShim target builds the shim xcframework on a fresh checkout), installs it,
# launches it with its console attached, and waits for its 'MANAGED_TESTS passed=N failed=M' line. Exit code 0 means
# every test passed (and at least one ran).
#
# Usage: scripts/test-ios-managed.sh [--compat] <simulator-udid>
# --compat runs metadata, query and offline parity against demo-peerless on 127.0.0.1:8181.
# scripts/test-compatibility.py ios <simulator-udid> manages the Firestore emulator.
# It runs them three times, naming the pass in PEERLESS_COMPAT_FRAMES, which decides what the public query overloads
# ask the shim for:
#   default         nothing is set: what an app gets, which is changes-only frames (with the back-off) on an instance
#                   whose callback queue is the main queue. Also the pass when the variable is unset or empty.
#   full            the app has set the AdamE.Firestore.Peerless.FullQueryFrames switch: full frames only, and the pass
#                   fails if one changes-only frame was decoded.
#   changes-always  the library's test override: a changes-only frame wherever the shim would consider one.
# Every pass also runs the cases about changes-only frames, each beside an ordinary binding listener. The receiver
# tests (without --compat) run once, with nothing set, and ask for each mode themselves. Two of the cases are seeded
# random runs; SIMCTL_CHILD_PEERLESS_SEED=<number> in the environment chooses another of each.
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
frames=default
if [[ "$compat" == 1 ]]; then
  # Five cases allow 290 seconds, plus startup and logging. Every pass adds a check that it was applied and a count
  # check (10 seconds each), and the cases about changes-only frames: twenty of 90 seconds each and the two random runs
  # of 240.
  timeout_seconds=2630
  fixture="${PEERLESS_COMPAT_FIXTURE:-}"
  if [[ ! "$fixture" =~ ^[0-9a-f]{32}$ ]]; then
    echo "Use scripts/test-compatibility.py to provision the emulator and its isolated access rules." >&2
    exit 2
  fi
  frames="${PEERLESS_COMPAT_FRAMES:-default}"
  if [[ "$frames" != default && "$frames" != full && "$frames" != changes-always ]]; then
    echo "PEERLESS_COMPAT_FRAMES must be default, full or changes-always." >&2
    exit 2
  fi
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
# True once simctl lists the simulator as anything but booted. The state can lag behind the launcher's end by a moment,
# so it is asked again; a call that fails says nothing about the simulator and doesn't count as down.
simulator_down() {
  local attempt devices
  for attempt in 1 2 3; do
    if devices="$(xcrun simctl list devices)" && [[ "$devices" != *"($udid) (Booted)"* ]]; then return 0; fi
    sleep 1
  done
  return 1
}
launch_tests() {
local restart="$1" dropped
# --console-pty keeps the app's stdout attached until it exits; the app exits by itself once the summary is printed.
# Polls until the summary appears, the launcher exits (the app ended, perhaps crashing), or the timeout. A launch that
# CoreSimulatorService dropped (see simctl above) is tried once more, and so is one whose simulator shut down before the
# app wrote its first line (PEERLESS_IDIOM). simctl reports that like an app that ended: exit code 0 and only the app's
# process id. An app that ends by itself leaves the simulator booted, so a crash at launch is never tried again.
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
  [[ -z "$result" && "$launch" == 1 ]] || break
  if grep -q 'NSMachErrorDomain' "$log"; then
    dropped="The launch failed in CoreSimulator"
  elif ! grep -a 'PEERLESS_IDIOM' "$log" >/dev/null && simulator_down; then
    dropped="The simulator shut down during the launch"
  else
    break
  fi
  tr -d '\r' <"$log"
  echo "$dropped; trying once more." >&2
  sleep 10
  xcrun simctl bootstatus "$udid" -b >/dev/null 2>&1 || true
done
tr -d '\r' <"$log"

if [[ -z "$result" ]]; then
  echo "No MANAGED_TESTS line within ${timeout_seconds}s (the app crashed, hung or failed to launch)." >&2
  # UIKit and the runtime report launch failures (such as a missing scene life cycle) only to the unified log. The
  # query's own error is shown too: it names a simulator that is no longer booted.
  echo "The app's errors and faults from the simulator's log:" >&2
  xcrun simctl spawn "$udid" log show --last 5m --style compact \
    --predicate 'process == "AdamE.Firestore.Peerless.Tests.iOS" AND (messageType == error OR messageType == fault)' \
    2>&1 | tail -n 20 >&2 || true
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
  # The first case of each launch: the switch, the test override and what a public listener gets are the pass's.
  required+=("pass-$frames")
  # The count check that ends each launch. Without changes-frames-used a pass could be green without one changes-only
  # frame decoded, or without one snapshot the app isn't shown; without full-frames-only the full pass could be green
  # while the switch did nothing.
  if [[ "$frames" == full ]]; then required+=(full-frames-only); else required+=(changes-frames-used); fi
  if [[ "$restart" != 1 ]]; then
    required+=(changes-exclude-retention changes-ordered-limit changes-ordered-limit-metadata changes-write-then-outside)
    required+=(changes-local-write changes-local-write-metadata changes-equal-writes changes-equal-writes-metadata)
    required+=(changes-server-timestamp changes-server-timestamp-metadata)
    required+=(changes-batch-write changes-batch-write-metadata)
    required+=(changes-network-pending changes-network-pending-metadata changes-limit-deletes changes-limit-deletes-metadata)
    required+=(changes-queue-main-target changes-queue-serial changes-queue-concurrent changes-queue-public)
    required+=(changes-mixed-writes changes-random)
  fi
  # The app says which pass it ran, so a value that never reached it can't pass for the pass that was asked for.
  if ! tr -d '\r' <"$log" | grep -aE "(^|[[:space:]])PEERLESS_FRAMES_PASS $frames$" >/dev/null; then
    echo "The app did not run the $frames pass." >&2
    exit 1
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
