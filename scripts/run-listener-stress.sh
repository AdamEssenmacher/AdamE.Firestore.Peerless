#!/usr/bin/env bash
# Reuse the benchmark runners' emulator safeguards, target selection, timeout and artifact retention.
# The listeners are registered as an app registers them, so they get changes-only frames; the run file's
# "queryFrames: stress:" line says which frames they got and how many. PEERLESS_FULL_QUERY_FRAMES=1 sets the app's
# AdamE.Firestore.Peerless.FullQueryFrames switch instead, for the same run over full frames.
set -euo pipefail
usage="usage: run-listener-stress.sh android|ios|iphone|ipad <adb-serial-or-udid> [short|full] [seed]"
platform="${1:?$usage}"
target="${2:?$usage}"
case "${3:-short}" in
  short) cycles=12 ;;
  full) cycles=1000 ;;
  *) echo "$usage" >&2; exit 2 ;;
esac
seed="${4:-7501}"
if [[ ! "$seed" =~ ^(0|[1-9][0-9]{0,8})$ ]] || [ "$#" -gt 4 ]; then
  echo "$usage (seed must be a decimal integer from 0 through 999999999)" >&2
  exit 2
fi
root="$(cd "$(dirname "$0")/.." && pwd)"
export RUN_LABEL="stress-$cycles-$seed"
export PEERLESS_EXPECT_STRESS="seed=$seed cycles=$cycles"
case "$platform" in
  android)
    full=()
    if [ "${PEERLESS_FULL_QUERY_FRAMES:-0}" = 1 ]; then full=(--ez fullQueryFrames true); fi
    exec "$root/scripts/run-android-benchmark.sh" "$target" peerless-direct \
      --ei stressCycles "$cycles" --ei stressSeed "$seed" --es sizes 10 --ei updates 1 --ei singleUpdates 1 \
      ${full[@]+"${full[@]}"} ;;
  ios|iphone|ipad)
    runner=run-ios-benchmark.sh
    if [ "$platform" != ios ]; then
      runner=run-ios-device-benchmark.sh
      export PEERLESS_APPLE_PLATFORM="$platform"
    fi
    full=()
    if [ "${PEERLESS_FULL_QUERY_FRAMES:-0}" = 1 ]; then full=(-fullQueryFrames YES); fi
    exec "$root/scripts/$runner" "$target" peerless \
      -stressCycles "$cycles" -stressSeed "$seed" -sizes 10 -updates 1 -singleUpdates 1 \
      ${full[@]+"${full[@]}"} ;;
  *) echo "$usage" >&2; exit 2 ;;
esac
