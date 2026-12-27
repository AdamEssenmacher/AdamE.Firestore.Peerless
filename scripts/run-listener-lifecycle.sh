#!/usr/bin/env bash
# The listeners are registered as an app registers them, so they get changes-only frames; the run file's
# "queryFrames: lifecycle:" line says which frames they got and how many. PEERLESS_FULL_QUERY_FRAMES=1 sets the app's
# AdamE.Firestore.Peerless.FullQueryFrames switch instead, for the same check over full frames.
set -euo pipefail
usage="usage: run-listener-lifecycle.sh android|ios|iphone|ipad <adb-serial-or-udid>"
[ "$#" = 2 ] || { echo "$usage" >&2; exit 2; }
root="$(cd "$(dirname "$0")/.." && pwd)"
export RUN_LABEL=lifecycle PEERLESS_LIFECYCLE=1
full=()
if [ "${PEERLESS_FULL_QUERY_FRAMES:-0}" = 1 ]; then
  case "$1" in android) full=(--ez fullQueryFrames true) ;; *) full=(-fullQueryFrames YES) ;; esac
fi
case "$1" in
  android)
    exec "$root/scripts/run-android-benchmark.sh" "$2" peerless-direct \
      --ez lifecycle true --es sizes 10 --ei updates 1 --ei singleUpdates 1 ${full[@]+"${full[@]}"} ;;
  ios|iphone|ipad)
    runner=run-ios-benchmark.sh
    if [ "$1" != ios ]; then
      runner=run-ios-device-benchmark.sh
      export PEERLESS_APPLE_PLATFORM="$1"
    fi
    command=("$root/scripts/$runner" "$2" peerless)
    if [ "${PEERLESS_REQUIRE_SUSPENSION:-0}" = 1 ]; then
      command=(python3 -I "$root/scripts/listener_probe.py" "$1" "$2" "${command[@]}")
    fi
    exec "${command[@]}" \
      -lifecycle YES -sizes 10 -updates 1 -singleUpdates 1 ${full[@]+"${full[@]}"} ;;
  *) echo "$usage" >&2; exit 2 ;;
esac
