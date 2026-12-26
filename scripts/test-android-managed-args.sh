#!/usr/bin/env bash
# Argument regression checks. Never connect to a real device.
set -euo pipefail
runner="$(dirname "$0")/test-android-managed.sh"
adb() {
  case "$*" in
    "-s emulator-5556 get-state") return 1 ;;
    "-s emulator-5558 get-state") echo device ;;
    "-s emulator-5558 shell getprop sys.boot_completed") echo 0 ;;
    *" get-state") echo device ;;
    *" shell getprop sys.boot_completed") echo 1 ;;
    *) return 42 ;;
  esac
}
# Advance the child shell's clock without waiting five minutes per timeout.
sleep() { SECONDS=$((SECONDS + 301)); }
export -f sleep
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
unset PEERLESS_COMPAT_FIXTURE PEERLESS_COMPAT_FRAMES
check 2 --compat emulator-5554
export PEERLESS_COMPAT_FIXTURE=invalid
check 2 --compat emulator-5554
export PEERLESS_COMPAT_FIXTURE=0123456789abcdef0123456789abcdef
check 42 --compat emulator-5554
# The compatibility pass is chosen by name; anything else is refused before adb, the names it had before included.
for refused in change changes Default FULL changes_always "changes-always "; do
  export PEERLESS_COMPAT_FRAMES="$refused"
  check 2 --compat emulator-5554
done
# Receiver tests have no such pass and ignore it.
check 42 physical-device
# Unset or empty is the default pass.
export PEERLESS_COMPAT_FRAMES=
check 42 --compat emulator-5554
for accepted in default full changes-always; do
  export PEERLESS_COMPAT_FRAMES="$accepted"
  check 42 --compat emulator-5554
done

# An absent serial and a booting emulator must both hit the deadline before any build.
check 1 --compat emulator-5556
check 1 --compat emulator-5558
