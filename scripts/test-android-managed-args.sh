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

# What a run without a result says of the app. The device is one that launches it and then answers as each case says,
# and nothing is built.
dotnet() { :; }
adb() {
  shift 2
  case "$*" in
    get-state) echo device ;;
    "shell getprop sys.boot_completed") echo 1 ;;
    "shell getprop ro.product.cpu.abi") echo arm64-v8a ;;
    "shell date"*) echo "12-26 12:00:00.000" ;;
    "shell cmd package resolve-activity"*) echo "package/.MainActivity" ;;
    "shell am start"*) echo "$*" | sed 's/.*--es run \([^ ]*\) .*/\1/' > "$device/run" ;;
    "install "* | "shell am force-stop"* | "logcat -v raw -s "*) ;;
    "shell pidof"*)
      echo asked >> "$device/asked"
      [[ "$app" != unreachable ]] || return 1
      if [[ "$app" == flaky ]]; then (($(grep -c . "$device/asked") % 2 == 0)) || return 1; echo 4242; else echo "$app"; fi ;;
    "shell logcat -d -v raw -s "*)
      [[ "$app" != unreachable ]] || return 1
      [[ "$left" != summary ]] || printf 'MANAGED_TESTS_BEGIN %s\nPASS one\nMANAGED_TESTS passed=1 failed=0\n' "$(cat "$device/run")" ;;
    "shell logcat -d "*) [[ "$app" != unreachable ]] || return 1; echo "logged: $*" ;;
    "shell dumpsys activity exit-info"*) [[ "$app" != unreachable ]] || return 1; echo "reason=5 (APP CRASH(NATIVE))" ;;
    # These wait for the device, forever when it is gone.
    *) echo "unexpected adb $*" >&2; return 42 ;;
  esac
}
sleep() { :; }
export -f dotnet adb sleep
device="$(mktemp -d)"
trap 'rm -rf "$device"' EXIT
export device app left
ends() { # <the app's process as the device gives it> <what is left in its log> <status> <most times asked> <words>...
  local said status=0 words asked
  app="$1" left="$2"
  : > "$device/asked"
  said="$(bash "$runner" physical-device 2>&1)" || status=$?
  asked="$(grep -c . "$device/asked" || true)"
  if [[ $status != "$3" ]] || ((asked > $4)) || [[ "$2" != summary && "$asked" != "$4" ]]; then
    echo "App $1, log $2: expected exit $3 after asking $4 times, got $status after $asked: $said" >&2
    exit 1
  fi
  if [[ "$said" == *"unexpected adb"* ]]; then echo "App $1, log $2: $said" >&2; exit 1; fi
  shift 4
  for words in "$@"; do
    if [[ "$said" != *"$words"* ]]; then echo "App $app, log $left: '$words' not in: $said" >&2; exit 1; fi
  done
}
ends gone nothing 1 1 "The app ended after about 6s without its MANAGED_TESTS line." "APP CRASH(NATIVE)" "logged: shell logcat -d -b crash" "-s DOTNET:V"
ends 4242 nothing 1 114 "No MANAGED_TESTS line within 120s, and the app hasn't ended."
ends unreachable nothing 1 30 "No MANAGED_TESTS line after about 35s, and adb can't reach physical-device to ask about the app."
# adb failing now and then is not a device that is gone.
ends flaky nothing 1 114 "No MANAGED_TESTS line within 120s, and the app hasn't ended."
# A run whose log reader lost its connection still has its result in the device's log, and isn't waited out.
ends 4242 summary 0 100 "MANAGED_TESTS passed=1 failed=0"
