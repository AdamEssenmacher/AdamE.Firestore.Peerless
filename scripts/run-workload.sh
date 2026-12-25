#!/usr/bin/env bash
# Reuse the existing NativeAOT launchers, emulator safeguards and failure retention.
set -euo pipefail
usage="usage: run-workload.sh <platform> <serial-or-udid> <workload> [peerless|peered|both] (see docs/mobile-workloads.md)"
[[ $# == 3 || $# == 4 ]] && [[ -n "$2" ]] || { echo "$usage" >&2; exit 2; }
platform="$1"
target="$2"
export PEERLESS_WORKLOAD="$3"
case "$PEERLESS_WORKLOAD" in smoke|matrix|soak|repeat|backlog|backlog-reverse) ;; *) echo "$usage" >&2; exit 2 ;; esac
case "$platform" in
  android) runner=run-android-benchmark.sh; direct=peerless-direct; args=(--es workload "$3") ;;
  ios) runner=run-ios-benchmark.sh; direct=peerless; args=(-workload "$3") ;;
  iphone|ipad) export PEERLESS_APPLE_PLATFORM="$platform"; runner=run-ios-device-benchmark.sh; direct=peerless; args=(-workload "$3") ;;
  *) echo "$usage" >&2; exit 2 ;;
esac
case "${4:-peerless}" in
  peerless) modes=("$direct") ;;
  peered) modes=(peered) ;;
  both) modes=("$direct" peered) ;;
  *) echo "$usage" >&2; exit 2 ;;
esac
root="$(cd "$(dirname "$0")/.." && pwd)"
export RUN_LABEL="workload-$PEERLESS_WORKLOAD"
export RESULTS_DIR="${RESULTS_DIR:-$root/results/workloads/$platform}"
for mode in "${modes[@]}"; do
  "$root/scripts/$runner" "$target" "$mode" "${args[@]}"
done
