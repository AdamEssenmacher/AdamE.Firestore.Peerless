#!/usr/bin/env bash
# Builds the Android benchmark under NativeAOT, runs one mode of it on an Android emulator against the Firestore
# emulator, and copies the files it writes into results/android/<timestamp>-<launch-id>-<mode>/ (raw logs stay local).
#
# Start the Firestore emulator first, from the repo root (alternate ports; see firebase.json):
#   firebase emulators:start --only firestore --project demo-peerless
#
# Usage: scripts/run-android-benchmark.sh [adb-serial]
#        [peered|peered-changes|peerless-direct|peerless-bytes|peerless-changes]
#        [extra `am start` args, e.g. --es sizes 10,100 --ei updates 5 --es pattern local,churn]
#   peered-changes is the ordinary binding converting only DocumentChanges.
#   peerless-changes is Peerless as it ships: its query listeners get the frames the public overloads choose, which
#   are changes-only frames (a query snapshot is sent as only its changed documents), and the run fails at once if
#   they are not. peerless-direct and peerless-bytes ask for full frames by name. Every run file says which frames
#   each query listener really used and how many frames of each kind it got, in a "queryFrames:" line per listener
#   (one line for all the listeners of a lifecycle, stress or workload run, which get what an app gets in every
#   Peerless mode); compare-android.py refuses a run whose listeners used other frames than its mode says. After a
#   snapshot whose change list was large (for documents changed in place: more than half of its result changed), the
#   shim sends the next few in full without asking Firestore what changed, whatever they hold: one, then 2 and
#   at most 4 each time it happens again. The first snapshot it does ask about whose list is not large ends that. Its
#   run file has a "frames:" line per query size, and the run fails unless every one-document update arrived as a
#   changes-only frame. A size of 1 makes the shim back off there by its own rule, and so fails the run: its one
#   document is the whole result, so the first update makes the shim send the second in full.
#   Add --ei bulkUpdates N (peered-changes, peerless-direct and peerless-changes only) for one more phase after the
#   usual ones: a 1,000-document query where one commit changes 250 documents, N times over, then 750, then all
#   1,000. Its samples have phase "bulk" and kind "update-250", "update-750" or "update-1000", and its run file has a
#   "bulk:" line per callback saying how the commit arrived. It settles after every quarter of a case's N commits,
#   as the usual phases do, so compare runs with the same N (compare-android.py refuses a mix). In peerless-changes
#   the app follows the rule above through the three cases, on the one listener they share, and the run fails when
#   a commit the rule sends as a changes-only frame arrives in full, or the other way round: every 250 commit is a
#   changes-only frame, and the 750 and 1,000 commits are both kinds (with N 20: 5 and 4 changes-only frames, the
#   rest full; the 1,000 case has fewer only because it starts where the 750 case left the back-off). The "bulk:"
#   line of a callback that failed the run ends "; failed the check", and compare-android.py does not read it.
#   compare-android.py gives each bulk case's mean cost in a section of its own. Without the extra a run does
#   exactly what it did before.
#   Add --es pattern <names> (peered-changes, peerless-direct and peerless-changes only) for the pattern phases, which
#   come after the usual ones and the bulk phase. The names, separated by commas:
#     local             the app's own writes: one batch sets a field on 1, then 50, 250 and 750 of 1,000 documents
#     local-metadata    the same, with the listener asking for metadata changes
#     churn             18 commits that each change every document, then 24 single-document updates, twice over
#     network           the network disabled and enabled again, then one update, 5 times over
#     network-metadata  the same, with the listener asking for metadata changes
#     limit             1, then 50 new documents in one commit that enter "the first 1,000 by name" and push as
#                       many out
#   --ei patternSize N sets the size of the result (default 1000), --es patternChanged 1,50 the cases of
#   local, local-metadata and limit, --ei patternRounds N how often each case runs (default 10; 5 for network,
#   2 for churn), --ei patternChurn N and --ei patternTrickle N the churn's commits and updates (default 18
#   and 24). Their samples have the pattern as phase and the step as kind ("write-50", "ack-50", "churn",
#   "trickle", "offline", "online", "update", "enter-1"; "not-raised" for a frame the app was not
#   shown). The run file has an "event:" line per snapshot of the query, saying what it held and how it reached
#   the listener, and a "step:" line per step with the CPU time the callback thread used over it, without and apart
#   from what the benchmark itself did there (counting values, keeping samples). In
#   peerless-changes the app follows the shim's rule snapshot by snapshot and fails the run when a frame is not
#   the kind the rule sends. compare-android.py checks the lines against its own statement of the rule, refuses
#   to pool runs whose "patterns:" lines differ, and prints the patterns' sections. For the single-document update
#   at other result sizes, give the usual phases those sizes (--es sizes 1000,5000,10000): their samples have the allocated
#   bytes and the collections of each update as well.
#   Add --ez fullQueryFrames true to set the app's AdamE.Firestore.Peerless.FullQueryFrames switch, as an app
#   that wants full frames does: the lifecycle, stress and workload listeners then get full frames (the run file's
#   "queryFrames:" line says so), and a peerless-changes run fails, since it could not measure what its name says.
#   Add --ez traceRace true for per-listener disposal diagnostics in logcat.txt (can perturb race timing).
#   ALLOW_DEVICE=1  run against a physical device too: the app then reaches the Firestore emulator through
#                   `adb reverse` at 127.0.0.1 instead of 10.0.2.2. The script changes a global setting (restored on
#                   exit, with the port forward) and clears logcat except during workload and listener qualification runs; without it, non-emulator serials are refused
#   FIREBASE_HUB_PORT  the emulator hub's port (default 4501), used to check FIRESTORE_PORT is really Firestore's
#   FIRESTORE_PORT  the Firestore emulator's host port (default 8181, as in firebase.json); the app reaches it at
#                   10.0.2.2:<port> from an emulator, or at 127.0.0.1:<port> through `adb reverse` from a device
#
# Exits nonzero unless the run completed under NativeAOT with every self-check passing (the app records a failed
# check as outcome: failed), and on a timeout, a dead process, a run whose verify check was skipped (unless
# ALLOW_NO_VERIFY=1), or a summarizer error.
#
# The emulator AVD (one-time setup; any arm64 API 36 Google APIs image works):
#   sdkmanager "system-images;android-36;google_apis;arm64-v8a"
#   avdmanager create avd -n Peerless_Bench_API36 -k "system-images;android-36;google_apis;arm64-v8a" -d pixel_7
#   emulator -avd Peerless_Bench_API36 -port 5650 -no-window -no-snapshot -no-boot-anim -no-audio   # adb: emulator-5650
set -euo pipefail

serial="${1:-emulator-5650}"
root="$(cd "$(dirname "$0")/.." && pwd)"
# Re-enter this script once with the same PID and an open device lock. Every mode
# shares the same installed package and result files, regardless of Firestore port.
if [ "${PEERLESS_ANDROID_LOCK_OWNER:-}" != "$$" ]; then
  exec python3 -I "$root/scripts/lib/android-benchmark-lock.py" "$serial" "$0" "$@"
fi
unset PEERLESS_ANDROID_LOCK_OWNER
mode="${2:-peered}"
case "$mode" in
  peered|peered-changes|peerless-direct|peerless-bytes|peerless-changes) ;;
  *) echo "Unknown mode '$mode': the second argument is peered, peered-changes, peerless-direct, peerless-bytes or peerless-changes (extra am start args follow it)." >&2; exit 1 ;;
esac
shift 2 || shift $# || true
# shellcheck source-path=SCRIPTDIR source=lib/benchmark-checks.sh
source "$root/scripts/lib/benchmark-checks.sh"
check_workload_launch android "$@"
memory=""
for arg in "$@"; do
  if [ "$arg" = memoryStudy ]; then
    if [[ $# != 3 || "$1" != --es || "$2" != memoryStudy || "$mode" != peerless-direct ||
          -n "${PEERLESS_EXPECT_STRESS:-}" || "${PEERLESS_LIFECYCLE:-0}" != 0 ]]; then
      echo "Use peerless-direct --es memoryStudy smoke|trace|hour|extended|short-reverse|short-deferred|hour-reverse|hour-deferred alone." >&2
      exit 2
    fi
    case "$3" in
      smoke|trace|hour|extended|short-reverse|short-deferred|hour-reverse|hour-deferred) memory="$3" ;;
      *) echo "Unknown memoryStudy profile." >&2; exit 2 ;;
    esac
  fi
done
port="${FIRESTORE_PORT:-8181}"
project="$root/benchmarks/AdamE.Firestore.Peerless.Benchmarks.Android"
package="com.adame.firestore.peerless.benchmarks"
files="/sdcard/Android/data/$package/files"
launch_id="$(python3 -c 'import uuid; print(uuid.uuid4().hex)')"
if [ -n "$memory" ]; then
  umask 077
  RESULTS_DIR="${RESULTS_DIR:-$HOME/.peerless/qualification/android-memory}"
fi
out="${RESULTS_DIR:-$root/results/android}/$(date +%Y%m%d-%H%M%S)-$launch_id-$mode${RUN_LABEL:+-$RUN_LABEL}"
# shellcheck source-path=SCRIPTDIR source=lib/logcat-buffers.sh
source "$root/scripts/lib/logcat-buffers.sh"

# This script changes a global setting and clears logcat, so it only runs against an emulator unless told otherwise.
# It exits non-zero unless the run completed and its summary was written.
is_emulator() {
  [[ "$serial" == emulator-* ]] && return 0
  [ "$(adb -s "$serial" shell getprop ro.boot.qemu 2>/dev/null | tr -d '\r')" = "1" ] && return 0
  [ "$(adb -s "$serial" shell getprop ro.kernel.qemu 2>/dev/null | tr -d '\r')" = "1" ]
}
on_emulator=0
if is_emulator; then
  on_emulator=1
  app_host="10.0.2.2" # the emulator's alias for the host's loopback
else
  if [ "${ALLOW_DEVICE:-0}" != "1" ]; then
    echo "$serial is not an emulator. Baseline runs set hidden_api_policy and clear logcat; set ALLOW_DEVICE=1 to run it on a device anyway." >&2
    exit 1
  fi
  app_host="127.0.0.1" # a device reaches the host's Firestore emulator through `adb reverse` (set up below)
fi

# Everything this script changes on the device is undone when it exits, however it exits: the hidden-API setting,
# the logcat buffer size and a port forward it added. (Clearing logcat, done below, can't be undone.)
# Workload and listener qualification use launch-bound app files and leave global logs and settings alone.
app_files_only=""
if [ -n "$memory" ] || [ -n "${PEERLESS_WORKLOAD:-}" ] || [ "${PEERLESS_LIFECYCLE:-0}" = 1 ] || [ -n "${PEERLESS_EXPECT_STRESS:-}" ]; then
  app_files_only=1
fi
if [ -z "$app_files_only" ]; then
  previous_policy="$(adb -s "$serial" shell settings get global hidden_api_policy | tr -d '\r')"
fi
# The main, system and crash buffers (the ones logcat.txt's entries come from; `logcat -d` may also read the kernel
# buffer, which is left alone) are each checked, enlarged to 16M and restored on their own, since their sizes can
# differ (scripts/lib/logcat-buffers.sh reads the sizes). A buffer already 16M or bigger is left as it is. A smaller one
# is restored to its exact previous size, which `logcat -g` doesn't always show (it rounds down to whole MiB), so the
# logd size properties are consulted too. A buffer whose exact size can't be known is still enlarged on an emulator,
# and left enlarged afterwards (16 MB of logd memory on an AVD is harmless), but left alone on a device, where it
# couldn't be put back. Whenever main (which holds the ART dumps and the monodroid-gc lines) ends up smaller than 16M,
# host.txt notes that the run's logcat may be incomplete, and summary.md repeats it.
log_buffers=(main system crash)
log_restore=() # the size to restore each buffer to ("" if it can't be restored), for the buffers it enlarges
log_enlarge=() # whether to enlarge each buffer: decided once here, used by the warning and the resize below
log_big=()     # whether the buffer is already at least 16M
log_resized=()
if [ -z "$app_files_only" ]; then
  log_props="$(adb -s "$serial" shell getprop 2>/dev/null | tr -d '\r' || true)"
fi
for buffer in "${log_buffers[@]}"; do
  if [ -n "$app_files_only" ]; then break; fi
  printed="$(adb -s "$serial" logcat -g -b "$buffer" 2>/dev/null | log_printed_size || true)"
  exact="$(log_exact_size "$printed" "$log_props" "$buffer" || true)"
  printed_bytes="$(log_size_bytes "$printed" || true)"
  big=0; enlarge=0
  if [ -n "$printed_bytes" ] && [ "$printed_bytes" -ge "$LOG_TARGET_BYTES" ]; then big=1
  elif [ -n "$exact" ] || [ "$on_emulator" = "1" ]; then enlarge=1; fi
  log_big+=("$big")
  log_enlarge+=("$enlarge")
  log_restore+=("${exact:+$(log_size_arg "$exact")}")
  log_resized+=(0)
  if [ "$big" = "0" ] && [ -z "$exact" ]; then
    if [ -z "$printed" ]; then why="Could not read $serial's $buffer logcat buffer size"
    else why="logcat shows $serial's $buffer buffer as $printed, rounded down, and its exact size is unknown"; fi
    if [ "$enlarge" = "1" ]; then
      echo "$why; if it is enlarged, it won't be restored afterwards." >&2
    else
      if [ "$buffer" = "main" ]; then what="its entries, including the long ART dumps,"; else what="its entries"; fi
      echo "$why; it won't be enlarged, so $what may be cut off." >&2
    fi
  fi
done
reversed=0
cleanup() {
  if [ "$reversed" = "1" ]; then
    adb -s "$serial" reverse --remove "tcp:$port" >/dev/null 2>&1 || true
  fi
  if [ -n "$app_files_only" ]; then return; fi
  if [ "$previous_policy" = "null" ] || [ -z "$previous_policy" ]; then
    adb -s "$serial" shell settings delete global hidden_api_policy >/dev/null 2>&1 || true
  else
    adb -s "$serial" shell settings put global hidden_api_policy "$previous_policy" >/dev/null 2>&1 || true
  fi
  for i in "${!log_buffers[@]}"; do
    if [ "${log_resized[$i]}" = "1" ] && [ -n "${log_restore[$i]}" ]; then
      adb -s "$serial" logcat -b "${log_buffers[$i]}" -G "${log_restore[$i]}" >/dev/null 2>&1 \
        || echo "Could not restore $serial's ${log_buffers[$i]} logcat buffer to ${log_restore[$i]}; it is still 16M." >&2
    fi
  done
}
trap cleanup EXIT

# The run clears the emulator's database, so make sure it's ours (scripts/lib/benchmark-checks.sh, shared with iOS).
check_firestore_emulator 127.0.0.1 "$port"

# A second workload must not stop the running app, delete results or reset its database.
# Baselines can reuse an existing mapping. Never replace a mapping won by a concurrent launcher.
if [ "$app_host" = "127.0.0.1" ]; then
  forwards="$(adb -s "$serial" reverse --list)"
  if awk -v device="tcp:$port" '$2 == device { found = 1 } END { exit !found }' <<<"$forwards"; then
    if [ -n "${PEERLESS_WORKLOAD:-}$memory" ]; then
      echo "Workloads require an unused reverse port. Check the existing mapping before retrying." >&2
      exit 1
    fi
  elif adb -s "$serial" reverse --no-rebind "tcp:$port" "tcp:$port" >/dev/null; then
    reversed=1
  else
    echo "Could not reserve reverse port $port. Check adb and the existing mapping before retrying." >&2
    exit 1
  fi
fi

# Extra build properties, if any: BUILD_ARGS="-p:Name=Value"
# A trace operator can supply a temporary profileable manifest in BUILD_ARGS.
# Never reuse those intermediates or the resulting APK for a normal launch.
benchmark_isolation=""
if [ "$memory" = trace ]; then benchmark_isolation="memory-trace"; fi
benchmark_build_options android android-arm64 "$@"
# shellcheck disable=SC2119 # no extra build arguments
benchmark_build
apk="$(ls "$benchmark_bin"/*-Signed.apk)"

# Stopped before the update as well: Android 17 relaunches an app that is updated while it is in front. That launch can
# replace the one below, or be replaced by it and stop late, which the app takes for going to the background.
adb -s "$serial" shell am force-stop "$package"
adb -s "$serial" install -r "$apk"
adb -s "$serial" shell am force-stop "$package"
# Start each run from an empty emulator database.
curl -fsS -X DELETE "http://127.0.0.1:$port/emulator/v1/projects/demo-peerless/databases/(default)/documents" >/dev/null \
  || { echo "Could not clear the Firestore emulator database on port $port." >&2; exit 1; }
# The app reads ART's JNI reference tables through a hidden API (dalvik.system.VMDebug). API 36 Google APIs images
# allow it already; this keeps it working on stricter images. It changes the emulator's (or device's) settings, not
# the host's, and is restored on exit.
if [ -z "$app_files_only" ]; then
  adb -s "$serial" shell settings put global hidden_api_policy 1
  [ "$(adb -s "$serial" shell settings get global hidden_api_policy | tr -d '\r')" = "1" ] \
    || { echo "Could not set hidden_api_policy on $serial; ART reference-table dumps will be missing." >&2; }
fi
# ART's reference-table dumps are long: a bigger ring buffer keeps them from being overwritten before they're pulled.
for i in "${!log_buffers[@]}"; do
  if [ -n "$app_files_only" ]; then break; fi
  if [ "${log_enlarge[$i]}" != "1" ]; then continue; fi
  if adb -s "$serial" logcat -b "${log_buffers[$i]}" -G 16M; then
    log_resized[$i]=1
  else
    echo "Could not enlarge the ${log_buffers[$i]} logcat buffer; its entries may be cut off." >&2
  fi
done
# Only main is tracked: it holds the ART dumps and monodroid-gc lines, so their counts from logcat.txt may be too low.
# log_buffers[0] is main; it is under 16M both when it was skipped above and when its -G failed.
main_not_enlarged=0
if [ -z "$app_files_only" ] && [ "${log_resized[0]}" != "1" ] && [ "${log_big[0]}" != "1" ]; then main_not_enlarged=1; fi
# A fresh process for every run: the app starts one run per process (MainActivity's static task), and `install -r` of an
# unchanged APK doesn't always stop it, so a process left from an earlier run would ignore this launch, or read an
# older intent, and its late lines would end this run's wait.
adb -s "$serial" shell am force-stop "$package"
for ((i = 0; i < 20; i++)); do adb -s "$serial" shell pidof "$package" >/dev/null || break; sleep 0.5; done
if [ -z "$app_files_only" ]; then adb -s "$serial" logcat -c; fi
activity="$(adb -s "$serial" shell cmd package resolve-activity --brief "$package" | tail -1 | tr -d '\r')"
load_before="$(uptime)"
# --activity-clear-task: Android may relaunch the app by itself right after the force-stop above (SystemUI did, on a
# Pixel with Android 17). A plain launch would then only bring that task to the front, without creating an activity
# or delivering this intent, so the run would never see these extras. Clearing the task makes the launch create a
# fresh activity from this intent.
# compare-android.py discovers runs by their top-level *-samples.csv. Keep rejected artifacts
# nested so a later results/android/*/ comparison cannot silently publish a stale launch.
mkdir -p "$out/pending"
echo "results: $out"
{
  echo "launchId: $launch_id"
  echo "commit: $(git -C "$root" rev-parse HEAD 2>/dev/null || echo unknown)"
  echo "mode: $mode"
  echo "emulator: $app_host:$port"
} > "$out/host.txt"
{
  printf 'extras:'
  if [ "$#" -gt 0 ]; then printf ' %q' "$@"; fi
  printf '\n'
} > "$out/launch.txt"
# Clear only after the final force-stop and PID wait. A self-relaunch during setup can
# recreate an old startup failure, which has no launch ID to distinguish it from this run.
adb -s "$serial" shell rm -f "$files/$mode-samples.csv" "$files/$mode-settled.csv" "$files/$mode-run.txt"
# Keep evidence even when am start itself fails. Never summarize a rejected launch.
launch() {
  if ! adb -s "$serial" shell am start -W --activity-clear-task -n "$activity" --es mode "$mode" --es host "$app_host" \
    --ei port "$port" --es launchId "$launch_id" "$@" >> "$out/launch.txt" 2>&1 \
    || grep -Eq '^(Error(:| type )|Warning: Activity not started)' "$out/launch.txt"; then
    cat "$out/launch.txt" >&2
    echo "outcome: launch-failed" >> "$out/host.txt"
    if [ -z "$app_files_only" ]; then adb -s "$serial" logcat -d > "$out/logcat.txt" || true; fi
    exit 1
  fi
}
launch "$@"
# Android's own relaunch (see above) can also come right after this launch and clear the task in its turn. The app then
# waits for a launch, and this script for the app, until the timeout. An app that got its launch writes its run file
# first of all, so one that is alive and has none is launched again. One that was only slow ignores the second launch.
for ((i = 0; i < 20; i++)); do
  if adb -s "$serial" shell test -s "$files/$mode-run.txt" || ! adb -s "$serial" shell pidof "$package" >/dev/null; then
    break
  fi
  sleep 1
done
if [ "$i" = 20 ]; then
  echo "The app never got its launch. Launching it again." | tee -a "$out/launch.txt"
  launch "$@"
fi
cat "$out/launch.txt"

echo "Waiting for the run to finish…"
timeout_seconds="$(benchmark_timeout_seconds 1800)"
case "$memory" in
  hour|hour-reverse|hour-deferred) timeout_seconds=5400 ;;
  extended) timeout_seconds=14400 ;;
esac
deadline=$((SECONDS + timeout_seconds))
outcome="timeout"
if [ "${PEERLESS_LIFECYCLE:-0}" = 1 ]; then
  # Keep collecting pending files on driver failure, just as for an app failure.
  if ! python3 -I "$root/scripts/listener_lifecycle.py" android "$serial" "$launch_id" "$port" \
    "$files/$mode-run.txt" "$out" "127.0.0.1" 2>&1 | tee "$out/lifecycle-host.txt"; then
    outcome="lifecycle-failed"
    deadline=$SECONDS
  fi
fi
while ((SECONDS < deadline)); do
  if [ -n "$app_files_only" ]; then
    # The run file is removed before launch and checked against launch_id after pulling.
    result="$(adb -s "$serial" shell tail -n 3 "$files/$mode-run.txt" 2>/dev/null | tr -d '\r' || true)"
    if grep -qx 'outcome: completed' <<<"$result"; then outcome="done"; break; fi
    # Also tolerate older writers that flush the failed marker before the exception.
    if grep -qx 'outcome: failed' <<<"$result" && grep -q '^failure: ' <<<"$result"; then
      outcome="failed"
      break
    fi
  else
    done_line="$(adb -s "$serial" logcat -d -s PeerlessBench | grep -m1 -o "PEERLESS_DONE [a-z]*" || true)"
    if [ "$done_line" = "PEERLESS_DONE completed" ]; then outcome="done"; break; fi
    if [ -n "$done_line" ]; then outcome="failed (${done_line#PEERLESS_DONE })"; break; fi
  fi
  if ! adb -s "$serial" shell pidof "$package" >/dev/null; then outcome="process-died"; break; fi
  sleep 5
done

pull_failed=0
for name in "$mode-samples.csv" "$mode-settled.csv" "$mode-run.txt"; do
  if ! adb -s "$serial" pull "$files/$name" "$out/pending/$name" >/dev/null 2>&1; then
    echo "failed to pull: $name" | tee -a "$out/host.txt" >&2
    pull_failed=1
  fi
done
if [ -z "$app_files_only" ]; then adb -s "$serial" logcat -d > "$out/logcat.txt"; fi
{
  echo "outcome: $outcome"; echo "build args: ${BUILD_ARGS:-none}"; echo "host load before: $load_before"; echo "host load after: $(uptime)"
  if [ "$main_not_enlarged" = "1" ]; then echo "logcat may be incomplete (the main buffer was not enlarged)"; fi
} | tee -a "$out/host.txt"

# The run only counts if it finished, as NativeAOT, with its own checks (verify, dispose race) passed.
report_backlog_failure "$root" "$out" "$mode"
if [[ "$outcome" != "done" ]]; then
  echo "run did not finish: $outcome" >&2
  # A failed run (a self-check, or a startup failure) names its reason in the run file.
  failure="$(grep '^failure:' "$out/pending/$mode-run.txt" 2>/dev/null | cut -c1-400 || true)"
  [ -z "$failure" ] || echo "run failed: $failure" >&2
  exit 1
fi
if [ "$pull_failed" = 1 ]; then exit 1; fi
# Completed, NativeAOT, verify passed (unless ALLOW_NO_VERIFY=1): scripts/lib/benchmark-checks.sh, shared with iOS.
# Against the emulator address this launch passed, too: a run that read another intent used another host.
check_run_file "$out/pending/$mode-run.txt" "identical" "launched with --ez verify false?" "$app_host:$port" "$launch_id"
if [ -n "$memory" ]; then
  python3 -I "$root/scripts/android_memory.py" "$out" "$memory"
fi
mv "$out/pending/"* "$out/"
rmdir "$out/pending"
# Only a finished, passing run is summarized; a summarizer error still fails the script.
if [ -n "$memory" ]; then
  echo "Validated Android memory study ($memory)."
elif [ -n "${PEERLESS_WORKLOAD:-}" ]; then
  python3 -I "$root/scripts/summarize-workload.py" "$out" "$PEERLESS_WORKLOAD" "$mode"
else
  python3 -I "$root/scripts/summarize-benchmark.py" "$out" >/dev/null
fi
