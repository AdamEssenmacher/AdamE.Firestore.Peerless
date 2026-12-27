#!/usr/bin/env bash
# Builds the iOS benchmark under NativeAOT for a physical iPhone or iPad, runs it there against the Firestore emulator on this
# Mac, and copies the files it writes into results/ios/<timestamp>-<launch-id>-<mode>/ (the app's console stays local, uncommitted).
# The simulator equivalent is scripts/run-ios-benchmark.sh.
#
# The device reaches the emulator over Wi-Fi, so both must be on the same network, and the emulator must listen there.
# Start it from the repo root with the LAN config (same ports as firebase.json, all interfaces):
#   firebase emulators:start --only firestore --project demo-peerless --config firebase.lan.json
# On the first run, iOS asks on the device whether the app may find devices on the local network: tap Allow. Keep the
# device unlocked while a run launches.
#
# Usage: scripts/run-ios-device-benchmark.sh <device-udid> [peered|peered-changes|peerless|peerless-changes]
#        [extra launch arguments, e.g. -sizes 10,100]
#   The modes are those of scripts/run-ios-benchmark.sh, whose header describes them: peerless-changes is Peerless
#   as it ships, whose query listeners get the frames the public overloads choose (changes-only frames, or the run
#   fails); its run file has a "frames:" line per query size, and the run fails unless every one-document update
#   arrived as a changes-only frame (so not with a size of 1: the shim backs off there by its own rule). Every run
#   file has a "queryFrames:" line per query listener saying which frames it really used.
#   Add -bulkUpdates N (peered-changes, peerless and peerless-changes only) for the bulk-change phase, as there:
#   one commit changes 250, then 750, then all of 1,000 documents, N times each, with a "bulk:" line per callback
#   in the run file. Compare runs with the same N.
#   Add -pattern <names> for the pattern phases (local, local-metadata, churn, network, network-metadata, limit), with
#   -patternSize, -patternChanged, -patternRounds, -patternChurn and -patternTrickle as there, and -fullQueryFrames YES
#   to set the app's full-frames switch.
#   CODESIGN_KEY        the signing identity (e.g. "Apple Development: Name (ID)"); required
#   CODESIGN_PROVISION  the provisioning profile's name; it must cover com.adame.firestore.peerless.benchmarks and the
#                       device (a team wildcard development profile does); required
#   LAN_HOST            the Mac's address the device uses (default: en0's IPv4 address)
#   FIRESTORE_PORT      the Firestore emulator's port (default 8181)
#   The runner supplies -host, -port, -runFiles and -mode.
#
# The app is installed over the previous one (keeping the local-network permission) and the previous run's files on
# the device are emptied before the launch. Exits nonzero unless
# the run completed under NativeAOT with every self-check passing, as scripts/run-ios-benchmark.sh does.
# Add -traceRace YES to retain per-listener disposal diagnostics. This changes race timing.
set -euo pipefail

usage="usage: run-ios-device-benchmark.sh <device-udid> [peered|peered-changes|peerless|peerless-changes] [launch args, e.g. -sizes 10,100]"
device="${1:?$usage}"
mode="${2:-peered}"
case "$mode" in
  peered|peered-changes|peerless|peerless-changes) ;;
  *) echo "$usage" >&2; echo "Unknown mode '$mode': the second argument is the mode (peered, peered-changes, peerless or peerless-changes)." >&2; exit 2 ;;
esac
shift 2 || shift $# || true
root="$(cd "$(dirname "$0")/.." && pwd)"
# shellcheck source-path=SCRIPTDIR source=lib/benchmark-checks.sh
source "$root/scripts/lib/benchmark-checks.sh"
check_workload_launch ios "$@"
for arg in "$@"; do
  case "$arg" in
    -launchId|-launchId=*|-host|-host=*|-port|-port=*|-runFiles|-runFiles=*|-mode|-mode=*)
      echo "The runner controls -launchId, -host, -port, -runFiles and -mode; give the mode as the second argument." >&2
      exit 2
      ;;
  esac
done
: "${CODESIGN_KEY:?set CODESIGN_KEY to the signing identity (security find-identity -v -p codesigning)}"
: "${CODESIGN_PROVISION:?set CODESIGN_PROVISION to a development profile covering the app and the device}"
host="${LAN_HOST:-$(ipconfig getifaddr en0 || true)}"
[[ -n "$host" ]] || { echo "No LAN address on en0; set LAN_HOST to the address the device can reach this Mac at." >&2; exit 1; }
port="${FIRESTORE_PORT:-8181}"
project="$root/benchmarks/AdamE.Firestore.Peerless.Benchmarks.iOS"
bundle="com.adame.firestore.peerless.benchmarks"
executable="AdamE.Firestore.Peerless.Benchmarks.iOS"
launch_id="$(python3 -c 'import uuid; print(uuid.uuid4().hex)')"
out="${RESULTS_DIR:-$root/results/ios}/$(date +%Y%m%d-%H%M%S)-$launch_id-$mode${RUN_LABEL:+-$RUN_LABEL}"

# The emulator must be ours and listening on the LAN address the device will use, not just on loopback.
check_firestore_emulator "$host" "$port"
curl -sf -o /dev/null "http://$host:$port/" \
  || { echo "The Firestore emulator isn't reachable at $host:$port; start it with --config firebase.lan.json." >&2; exit 1; }

# Check the requested hardware family before installation and database reset. Keep personal identifiers and the user-chosen name out of host.txt.
details="$(xcrun devicectl device info details --device "$device" 2>/dev/null || true)"
model="$(sed -n 's/.*Marketing Name: //p' <<<"$details" | sed -n '1p')"
product="$(sed -n 's/.*Product Type: //p' <<<"$details" | sed -n '1p')"
os="$(sed -n 's/.*OS Version: //p' <<<"$details" | sed -n '1p')"
platform="${PEERLESS_APPLE_PLATFORM:-}"
case "$platform:$product" in
  iphone:iPhone*|ipad:iPad*) ;;
  :iPad*) platform=ipad ;;
  :iPhone*) platform=iphone ;;
  *) echo "Device does not match the selected Apple family ($platform)." >&2; exit 1 ;;
esac

# Never inherit a build directory name from the environment.
benchmark_isolation=""
benchmark_build_options ios ios-arm64 "$@"
benchmark_build -p:RuntimeIdentifier=ios-arm64 -p:CodesignKey="$CODESIGN_KEY" -p:CodesignProvision="$CODESIGN_PROVISION"
app="$benchmark_bin/$executable.app"

# Installed over the existing app, not after an uninstall: an uninstall would also reset the device's local-network
# permission and ask again. The last run's files are emptied below instead.
xcrun devicectl device install app --device "$device" "$app" >/dev/null
curl -sf -X DELETE "http://$host:$port/emulator/v1/projects/demo-peerless/databases/(default)/documents" >/dev/null

mkdir -p "$out/pending"
record_ios_launch "$@"
echo "device: ${model:-unknown} (${product:-unknown}), iOS ${os:-unknown}" >> "$out/host.txt"
pulled="$(mktemp -d)"
trap 'rm -rf "$pulled"' EXIT
# Empties the result files the last run left on the device, so its PEERLESS_DONE line and results can't pass for this
# run's. Only files that exist: on a first run there are none. Any failure ends the script, since an old file left in
# place could be published as this run's.
cleanup_failed() {
  echo "outcome: cleanup-failed" >> "$out/host.txt"
  echo "$1" >&2
  exit 1
}
existing="$(xcrun devicectl device info files --device "$device" --domain-type appDataContainer \
  --domain-identifier "$bundle" --subdirectory Library/Caches)" \
  || cleanup_failed "Could not list the app's files on the device, so the last run's can't be ruled out."
: >"$pulled/empty"
for name in native-race.txt "$mode-console.txt" "$mode-run.txt" "$mode-samples.csv" "$mode-settled.csv"; do
  grep -qF "peerless/$name" <<<"$existing" || continue
  xcrun devicectl device copy to --device "$device" --domain-type appDataContainer --domain-identifier "$bundle" \
    --source "$pulled/empty" --destination "Library/Caches/peerless/$name" >/dev/null \
    || cleanup_failed "Could not empty the last run's $name on the device."
done
# Copies one of the app's result files from the device; fails quietly if it doesn't exist yet.
pull() {
  xcrun devicectl device copy from --device "$device" --domain-type appDataContainer --domain-identifier "$bundle" \
    --source "Library/Caches/peerless/$1" --destination "$pulled/$1" >/dev/null 2>&1
}
# The output is captured, not piped: under pipefail, grep -q closing the pipe early would read as "not running".
running() {
  local processes
  processes="$(xcrun devicectl device info processes --device "$device" 2>/dev/null)" || return 1
  grep -qF "/$executable.app/" <<<"$processes"
}

load_before="$(uptime)"
# "--" ends devicectl's own options, so the app's (-host and the rest) reach the app.
launch_ios xcrun devicectl device process launch --device "$device" --terminate-existing "$bundle" -- \
  -launchId "$launch_id" -runFiles "$mode" -mode "$mode" -host "$host" -port "$port" "$@"

echo "Waiting for the run to finish…"
timeout_seconds="$(benchmark_timeout_seconds 3600)"
deadline=$((SECONDS + timeout_seconds))
outcome="timeout"
if [ "${PEERLESS_LIFECYCLE:-0}" = 1 ]; then
  # Keep collecting pending files on driver failure, just as for an app failure.
  if ! python3 -I "$root/scripts/listener_lifecycle.py" "$platform" "$device" "$launch_id" "$port" \
    "Library/Caches/peerless/$mode-run.txt" "$out" "$host" 2>&1 | tee "$out/lifecycle-host.txt"; then
    outcome="lifecycle-failed"
    deadline=$SECONDS
  fi
fi
misses=0 # checks in a row that didn't see the app: one can be a failed devicectl query rather than a dead app
sleep 10
while ((SECONDS < deadline)); do
  # PEERLESS_DONE is the app's last line, logged after the run file is complete.
  if pull "$mode-console.txt" && grep -q "PEERLESS_DONE" "$pulled/$mode-console.txt"; then outcome="done"; break; fi
  if running; then misses=0; else misses=$((misses + 1)); fi
  if ((misses >= 3)); then
    sleep 5 # the app may have logged its last line just before exiting
    if pull "$mode-console.txt" && grep -q "PEERLESS_DONE" "$pulled/$mode-console.txt"; then outcome="done"; else outcome="process-died"; fi
    break
  fi
  sleep 15
done

failed=0
for name in "$mode-samples.csv" "$mode-settled.csv" "$mode-run.txt"; do
  pull "$name" && cp "$pulled/$name" "$out/pending/$name" || { echo "missing: $name"; failed=1; }
done
pull native-race.txt && cp "$pulled/native-race.txt" "$out/native-race.txt" || true
pull "$mode-console.txt" && cp "$pulled/$mode-console.txt" "$out/ios-console.txt" || echo "missing: console"
{ echo "outcome: $outcome";
  echo "build args: ${BUILD_ARGS:-none}"; echo "host load before: $load_before"; echo "host load after: $(uptime)"; } | tee -a "$out/host.txt"

report_backlog_failure "$root" "$out" "$mode"
[[ "$outcome" == "done" ]] || { echo "run did not finish: $outcome" >&2; exit 1; }
if [ "$failed" = 1 ]; then exit 1; fi
check_run_file "$out/pending/$mode-run.txt" "read back as written" "launched with -verify NO?" "$host:$port" "$launch_id"
if [[ "$product" == iPad* ]] && [[ "$(grep '^idiom:' "$out/pending/$mode-run.txt")" != "idiom: Pad" ]]; then
  echo "Expected native iPad presentation. Check the app's device families." >&2
  exit 1
fi
mv "$out/pending/"* "$out/"
rmdir "$out/pending"
if [ -n "${PEERLESS_WORKLOAD:-}" ]; then
  python3 -I "$root/scripts/summarize-workload.py" "$out" "$PEERLESS_WORKLOAD" "$mode"
else
  python3 -I "$root/scripts/summarize-ios-benchmark.py" "$out" >/dev/null
fi
