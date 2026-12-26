#!/usr/bin/env bash
# Runs the managed Android tests (tests/AdamE.Firestore.Peerless.Tests.Android) on an emulator or device: builds the
# test app (Release; the library's BuildPeerlessShim target builds the shim AAR on a fresh checkout), installs it,
# launches it with a run token, and waits for its 'MANAGED_TESTS passed=N failed=M' line in logcat. Exit code 0 means
# every test passed (and at least one ran).
#
# Receiver tests (no backend): scripts/test-android-managed.sh [adb-serial]
# Omit the serial only when exactly one device is attached.
#
# Firestore compatibility tests: python3 scripts/test-compatibility.py android emulator-5554
# The wrapper starts its own Firestore emulator on port 8181 and invokes this script with
# --compat before the Android emulator serial. The test reaches the host at 10.0.2.2:8181.
# It runs them three times and says which pass this is in PEERLESS_COMPAT_FRAMES, which the app is
# handed as its "frames" extra:
#   default         nothing is set, so query listeners are what an app gets: changes-only frames. The
#                   cases only those need run too.
#   full            the app sets the AdamE.Firestore.Peerless.FullQueryFrames switch, as an app would
#                   to have full frames only, and no changes-only frame may be decoded. The seeded run of
#                   mixed writes (changes-mixed-writes) runs too.
#   changes-always  the app sets the tests' override: a changes-only frame wherever the shim would
#                   consider one, with no back-off.
# The receiver tests run once, with nothing set, and ask for each kind of frames themselves.
#
# Both modes leave logcat intact and read only lines after the app's run token. The app is built for
# the device's ABI (arm64-v8a or x86_64, so an x86_64 CI emulator runs it natively).
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
project="$root/tests/AdamE.Firestore.Peerless.Tests.Android"
package="com.adame.firestore.peerless.tests"
tag="PeerlessTests"
timeout_seconds=120
boot_timeout_seconds=300

compat=false
if [[ "${1:-}" == --compat ]]; then
  shift
  if [[ $# != 1 || ! "$1" =~ ^emulator-[0-9]+$ ]]; then
    echo "Pass --compat emulator-<port> for a dedicated Android emulator." >&2
    exit 2
  fi
  compat=true
elif (( $# > 1 )) || [[ $# == 1 && ( -z "$1" || "$1" == -* ) ]]; then
  echo "Usage: $0 [adb-serial] | $0 --compat emulator-<port>" >&2
  exit 2
fi

fixture=unused
frames=default
if [[ "$compat" == true ]]; then
  # Five cases allow 290 seconds and the seeded run of mixed writes 180, plus the two checks of the pass itself,
  # startup and logging.
  timeout_seconds=510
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
  # Over changes-only frames the launch also runs the cases only those need: sixteen that allow 90 seconds each, with
  # two more count checks. A green launch takes a fraction of that.
  if [[ "$frames" != full ]]; then timeout_seconds=1990; fi
fi

if [[ $# -ge 1 ]]; then
  serial="$1"
else
  devices="$(adb devices | awk 'NR > 1 && $2 == "device" { print $1 }')"
  if [[ "$(grep -c . <<<"$devices")" -ne 1 ]]; then
    echo "Pass an adb serial: $(grep -c . <<<"$devices") devices are attached." >&2
    exit 1
  fi
  serial="$devices"
fi

# Share one deadline between device discovery and boot. adb wait-for-device would wait forever
# for a mistyped serial and keep the compatibility runner's Firestore emulator alive.
deadline=$((SECONDS + boot_timeout_seconds))
while true; do
  if [[ "$(adb -s "$serial" get-state 2>/dev/null)" == device ]] &&
     [[ "$(adb -s "$serial" shell getprop sys.boot_completed 2>/dev/null | tr -d '\r')" == 1 ]]; then
    break
  fi
  if ((SECONDS >= deadline)); then
    echo "Device $serial was not found or did not finish booting within ${boot_timeout_seconds}s." >&2
    exit 1
  fi
  sleep 1
done

abi="$(adb -s "$serial" shell getprop ro.product.cpu.abi | tr -d '\r')"
case "$abi" in
  arm64-v8a) rid=android-arm64 ;;
  x86_64) rid=android-x64 ;;
  *) echo "Unsupported ABI '$abi' on $serial (arm64-v8a or x86_64 only)." >&2; exit 1 ;;
esac

# The Android SDK (36.1) can recompress only some assemblies after a test file changes back to earlier content, and
# the app then aborts at startup ("Compressed assembly '<assembly_store>' is larger than when the application was
# built"). Dropping the compression cache first costs a few seconds and avoids that.
rm -rf "$project/obj/Release/net11.0-android/$rid/android/lz4"
# Quiet, but build errors still print.
dotnet build "$project" -c Release -nologo -v quiet -p:RuntimeIdentifier="$rid"
apk="$project/bin/Release/net11.0-android/$rid/$package-Signed.apk"

adb -s "$serial" install -r "$apk" >/dev/null
# A fresh process must recover the committed fixture before networking is enabled.
launch_tests() (
restart="$1"
adb -s "$serial" shell am force-stop "$package"
run="$(date +%s)-$$-$restart"
activity="$(adb -s "$serial" shell cmd package resolve-activity --brief "$package" | tail -1 | tr -d '\r')"

# One streaming reader, started before launch, so nothing is lost to the ring buffer rotating during a slow run and
# no repeated adb read can fail mid-poll. It starts at the device's time before launch (not the whole buffer), so it
# can't miss the app's first line even if it attaches late.
since="$(adb -s "$serial" shell date +'%m-%d\ %H:%M:%S.000' | tr -d '\r')"
log="$(mktemp)"
adb -s "$serial" logcat -v raw -s "$tag:I" -T "$since" >"$log" 2>/dev/null &
reader=$!
disown "$reader" # no "Terminated" notice when the trap stops it
trap 'kill "$reader" 2>/dev/null || true; rm -f "$log"' EXIT
adb -s "$serial" shell am start -n "$activity" --es run "$run" --ez compat "$compat" --es fixture "$fixture" --ez restart "$restart" --es frames "$frames" >/dev/null

# This run's lines of a log: everything the app logged under its tag after its own begin marker.
lines() { tr -d '\r' | awk -v begin="MANAGED_TESTS_BEGIN $run" '$0 == begin { on = 1; next } on'; }
summary() { grep -o 'MANAGED_TESTS passed=[0-9]* failed=[0-9]*' <<<"$1" | tail -n 1 || true; }
# The app's process ID, "gone" when the device says it has none, or nothing when adb could not ask the device.
process() { adb -s "$serial" shell "pidof $package || echo gone" 2>/dev/null | tr -d '\r' || true; }
# This run's lines so far. The reader ends with the connection it had, and then the device's own log has the rest, by
# way of "adb shell", because "adb logcat" waits forever for a device that is gone.
output_now() {
  local kept=""
  if ! kill -0 "$reader" 2>/dev/null; then
    kept="$(adb -s "$serial" shell "logcat -d -v raw -s '$tag:I' -T '$since'" 2>/dev/null | lines || true)"
  fi
  if [[ -n "$kept" ]]; then printf '%s\n' "$kept"; else lines <"$log"; fi
}
# Polls until the summary appears, the process dies (a crash), or the timeout. A connection that failed once is no
# sign of a crash, but a device adb has not reached 30 times in a row isn't coming back.
output=""
state=""
unreached=0
for ((waited = 0; waited < timeout_seconds; waited++)); do
  output="$(output_now)"
  [[ -n "$(summary "$output")" ]] && break
  if ((waited > 5)); then
    state="$(process)"
    if [[ "$state" == gone ]]; then
      sleep 1 # let the reader catch up with a summary logged just before exiting
      output="$(output_now)"
      break
    elif [[ -n "$state" ]]; then
      unreached=0
    elif ((++unreached == 30)); then
      break
    fi
  fi
  sleep 1
done
result="$(summary "$output")"

[[ -z "$output" ]] || printf '%s\n' "$output"
if [[ -z "$result" ]]; then
  if [[ "$state" == gone ]]; then
    echo "The app ended after about ${waited}s without its MANAGED_TESTS line." >&2
  elif [[ -n "$state" ]]; then
    echo "No MANAGED_TESTS line within ${timeout_seconds}s, and the app hasn't ended." >&2
  else
    echo "No MANAGED_TESTS line after about ${waited}s, and adb can't reach $serial to ask about the app." >&2
  fi
  # A CI emulator is gone by the time anyone reads this, so say here what Android knows: why the app's processes ended
  # (the force-stop before this launch is one of them), what a crash logged, on .NET's side too, and the last warnings
  # of the system.
  {
    echo "--- exit reasons"; adb -s "$serial" shell dumpsys activity exit-info "$package" | head -n 60
    echo "--- crash log"; adb -s "$serial" shell "logcat -d -b crash -v threadtime -T '$since'" | tail -n 200
    echo "--- .NET"; adb -s "$serial" shell "logcat -d -v threadtime -T '$since' -s DOTNET:V" | tail -n 100
    echo "--- warnings"; adb -s "$serial" shell "logcat -d -b main,system -v threadtime -T '$since' '*:W'" | tail -n 100
  } >&2 || true
  exit 1
fi
passed="$(sed 's/.*passed=\([0-9]*\).*/\1/' <<<"$result")"
failed="$(sed 's/.*failed=\([0-9]*\).*/\1/' <<<"$result")"
if [[ "$failed" != 0 || "$passed" -eq 0 ]]; then
  echo "Managed tests failed: $result" >&2
  exit 1
fi

if [[ "$compat" == true ]]; then
  # pass-$frames is the app saying which pass it was launched for, and that the public query overloads resolve to
  # what the pass means: a launch that lost its frames extra would otherwise run as the default pass and be green.
  required=("pass-$frames" metadata-mismatch-diagnostics metadata-reconnect batch-rejection-filter terminal-recovery snapshot-semantics)
  if [[ "$restart" == true ]]; then required=("pass-$frames" offline-restart); fi
  if [[ "$frames" == full ]]; then
    # Without full-frames-only the switch could be ignored and the pass still be green.
    required+=(full-frames-only)
    if [[ "$restart" != true ]]; then required+=(changes-mixed-writes); fi
  else
    # Without changes-frames-used the pass could be green without one changes-only frame decoded.
    required+=(changes-frames-used)
    if [[ "$restart" != true ]]; then
      required+=(changes-exclude-retention changes-ordered-limit changes-ordered-limit-metadata changes-write-then-outside
        changes-local-write changes-local-write-metadata changes-equal-data-write changes-equal-data-write-metadata
        changes-server-timestamp changes-server-timestamp-metadata changes-batch-write changes-batch-write-metadata
        changes-offline-pending changes-offline-pending-metadata changes-limit-deletes changes-limit-deletes-metadata
        changes-mixed-writes not-raised-frames-used)
    fi
  fi
  for expected in "${required[@]}"; do
    if ! grep -Fxq "PASS $expected" <<<"$output"; then
      echo "The requested $expected test did not run." >&2
      exit 1
    fi
  done
fi
)

launch_tests false
if [[ "$compat" == true ]]; then launch_tests true; fi
