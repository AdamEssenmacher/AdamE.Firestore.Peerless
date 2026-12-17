#!/usr/bin/env bash
# Argument regression checks. Never connect to a real device.
set -euo pipefail
runner="$(dirname "$0")/test-android-managed.sh"
adb() { return 42; }
export -f adb

check() {
  local expected=$1 status=0
  shift
  bash "$runner" "$@" >/dev/null 2>&1 || status=$?
  if [[ $status != "$expected" ]]; then
    echo "Expected exit $expected, got $status for arguments: $*" >&2
    exit 1
  fi
}

check 2 emulator-5554 --compat
check 2 emulator-5554 extra
check 2 --unknown
check 2 ""
check 2 --compat
check 2 --compat physical-device
check 2 --compat emulator-5554 extra
# Valid invocations reach the stubbed adb.
check 42
check 42 physical-device
check 42 --compat emulator-5554
