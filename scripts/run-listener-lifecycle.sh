#!/usr/bin/env bash
set -euo pipefail
usage="usage: run-listener-lifecycle.sh android|ios|iphone <adb-serial-or-udid>"
[ "$#" = 2 ] || { echo "$usage" >&2; exit 2; }
root="$(cd "$(dirname "$0")/.." && pwd)"
export RUN_LABEL=lifecycle PEERLESS_LIFECYCLE=1
case "$1" in
  android)
    exec "$root/scripts/run-android-benchmark.sh" "$2" peerless-direct \
      --ez lifecycle true --es sizes 10 --ei updates 1 --ei singleUpdates 1 ;;
  ios|iphone)
    runner=run-ios-benchmark.sh
    if [ "$1" = iphone ]; then runner=run-ios-device-benchmark.sh; fi
    exec "$root/scripts/$runner" "$2" peerless \
      -lifecycle YES -sizes 10 -updates 1 -singleUpdates 1 ;;
  *) echo "$usage" >&2; exit 2 ;;
esac
