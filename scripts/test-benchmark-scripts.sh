#!/usr/bin/env bash
# Tests the benchmark runner scripts' device-free parts: the shared checks (scripts/lib/benchmark-checks.sh), the
# logcat buffer-size helpers (scripts/lib/logcat-buffers.sh), and run-android-benchmark.sh end to end against a fake
# adb (with dotnet, curl and the APK lookup stubbed), to see which logcat buffers it enlarges and that it puts each one
# back. Needs only bash and python3; runs in about a second.
#
# Usage: scripts/test-benchmark-scripts.sh
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
# shellcheck source-path=SCRIPTDIR source=lib/benchmark-checks.sh
source "$root/scripts/lib/benchmark-checks.sh"
# shellcheck source-path=SCRIPTDIR source=lib/logcat-buffers.sh
source "$root/scripts/lib/logcat-buffers.sh"

work="$(mktemp -d)"
# shellcheck disable=SC2016 # expanded when the trap runs
trap 'rm -rf "$work"' EXIT
failures=0
fail() { echo "FAIL: $*" >&2; failures=$((failures + 1)); }
expect() { # expect <description> <expected> <actual>
  if [ "$2" != "$3" ]; then fail "$1: expected '$2', got '$3'"; fi
}
contains() { # contains <description> <needle> <haystack>
  case "$3" in *"$2"*) ;; *) fail "$1: '$2' not in: $3" ;; esac
}
lacks() { # lacks <description> <needle> <haystack>
  case "$3" in *"$2"*) fail "$1: '$2' unexpectedly in: $3" ;; esac
}

# --- logcat-buffers.sh ---------------------------------------------------------------------------------------------
expect "bytes 256K" 262144 "$(log_size_bytes 256K)"
expect "bytes 16m" 16777216 "$(log_size_bytes 16m)"
expect "bytes 1G" 1073741824 "$(log_size_bytes 1G)"
expect "bytes plain" 65536 "$(log_size_bytes 65536)"
expect "bytes 256 KiB" 262144 "$(log_size_bytes "256 KiB")"
expect "bytes 256Kb" 262144 "$(log_size_bytes 256Kb)"
expect "bytes leading zero" 8388608 "$(log_size_bytes 08M)"
expect "bytes junk" "fail" "$(log_size_bytes 12X || echo fail)"
expect "bytes empty" "fail" "$(log_size_bytes "" || echo fail)"

expect "printed, Android 12+" 256K "$(echo 'main: ring buffer is 256 KiB (210 KiB consumed, 210 KiB readable), max entry is 5120 B, max payload is 4068 B' | log_printed_size)"
expect "printed, Android 9" 16M "$(echo 'main: ring buffer is 16Mb (229Kb consumed), max entry is 5120b, max payload is 4076b' | log_printed_size)"
expect "printed, bytes" 900 "$(echo 'crash: ring buffer is 900 B (0 B consumed, 0 B readable), max entry is 5120 B' | log_printed_size)"
expect "printed, none" "" "$(echo 'logcat: unknown buffer' | log_printed_size)"

props='[persist.logd.size.main]: [1536K]
[ro.logd.size]: [4M]
[ro.boot.qemu]: [1]'
expect "exact: KiB as printed" 262144 "$(log_exact_size 256K "" main)"
expect "exact: bytes as printed" 900 "$(log_exact_size 900 "" main)"
expect "exact: MiB without a property is unknown" "unknown" "$(log_exact_size 1M "" main || echo unknown)"
expect "exact: MiB confirmed by the buffer's property" 1572864 "$(log_exact_size 1M "$props" main)"
expect "exact: MiB confirmed by the global property" 4194304 "$(log_exact_size 4M "$props" system)"
invalid=$'[persist.logd.size.main]: [32K]\n[ro.logd.size]: [1536K]'
expect "exact: an out-of-range property is skipped, as logd does" 1572864 "$(log_exact_size 1M "$invalid" main)"
unparsable=$'[persist.logd.size.main]: [lots]\n[ro.logd.size.main]: [1536K]'
expect "exact: an unparsable property is skipped" 1572864 "$(log_exact_size 1M "$unparsable" main)"
expect "exact: property out of range is not used" "unknown" "$(log_exact_size 2M "$props" main || echo unknown)"
expect "exact: KiB with an out-of-range property is as printed" 262144 "$(log_exact_size 256K "$props" main)"
expect "exact: unreadable" "unknown" "$(log_exact_size "" "$props" main || echo unknown)"
# The first valid property wins, as in logd: persist.logd.size.main (1536K) hides ro.logd.size (4M) for main.
expect "exact: only the first valid property counts" "unknown" "$(log_exact_size 4M "$props" main || echo unknown)"

expect "arg 256K" 256K "$(log_size_arg 262144)"
expect "arg 16M" 16M "$(log_size_arg 16777216)"
expect "arg 1536K" 1536K "$(log_size_arg 1572864)"
expect "arg bytes" 900 "$(log_size_arg 900)"

# --- benchmark-checks.sh -------------------------------------------------------------------------------------------
run_file() { printf '%s\n' "$@" > "$work/run.txt"; echo "$work/run.txt"; }
check() { # check <expected stderr, or "ok"> <check_run_file args...>
  local expected="$1" out status
  shift
  out="$( (check_run_file "$@") 2>&1)" && status=0 || status=$?
  if [ "$expected" = "ok" ]; then expect "check_run_file $*" "0:" "$status:$out"
  else expect "check_run_file $*" "1:$expected" "$status:$out"; fi
}
good_android="$(run_file "outcome: completed" "nativeAot: True" "verify: identical (12 snapshots)")"
check ok "$good_android" identical "launched with --ez verify false?"
check "run failed: failure: boom" "$(run_file "outcome: failed" "failure: boom" "nativeAot: True")" identical "x"
check "not a NativeAOT run" "$(run_file "outcome: completed" "nativeAot: False" "verify: identical")" identical "x"
check "run has no passing verify check (launched with --ez verify false? set ALLOW_NO_VERIFY=1 to accept)" \
  "$(run_file "outcome: completed" "nativeAot: True" "verify: skipped")" identical "launched with --ez verify false?"
ALLOW_NO_VERIFY=1 check ok "$(run_file "outcome: completed" "nativeAot: True" "verify: skipped")" identical "x"
good_ios="$(run_file "outcome: completed" "nativeAot: True" "emulator: 127.0.0.1:8181" "verify: read back as written")"
check ok "$good_ios" "read back as written" "launched with -verify NO?" 127.0.0.1:8181
check "run used a different emulator than 127.0.0.1:8181: emulator: 127.0.0.1:9000" \
  "$(run_file "outcome: completed" "nativeAot: True" "emulator: 127.0.0.1:9000" "verify: read back as written")" \
  "read back as written" "launched with -verify NO?" 127.0.0.1:8181
check "run has no passing verify check (launched with -verify NO? set ALLOW_NO_VERIFY=1 to accept)" \
  "$(run_file "outcome: completed" "nativeAot: True" "emulator: 127.0.0.1:8181")" \
  "read back as written" "launched with -verify NO?" 127.0.0.1:8181

for base in 1800 3600; do
  expect "ordinary timeout" "$base" "$(PEERLESS_EXPECT_STRESS="" benchmark_timeout_seconds "$base")"
  expect "short timeout" "$((base + 420))" "$(PEERLESS_EXPECT_STRESS="seed=7501 cycles=12" benchmark_timeout_seconds "$base")"
  expect "full timeout" "$((base + 30330))" "$(PEERLESS_EXPECT_STRESS="seed=7501 cycles=1000" benchmark_timeout_seconds "$base")"
done

PEERLESS_EXPECT_STRESS="seed=7501 cycles=12" check "missing successful stress run with seed=7501 cycles=12" \
  "$(run_file "outcome: completed" "nativeAot: True" "verify: identical" "stress: passed seed=7501 cycles=120 registered=240")" identical x
PEERLESS_EXPECT_STRESS="seed=7501 cycles=12" check ok \
  "$(run_file "outcome: completed" "nativeAot: True" "verify: identical" "stress: passed seed=7501 cycles=12 registered=24")" identical x

for ids in "" "launchId: stale" "launchId: current\nlaunchId: stale"; do
  check "run has a missing, duplicate or mismatched launchId (expected current)" \
    "$(run_file "outcome: completed" "nativeAot: True" "verify: identical" "$(printf '%b' "$ids")")" identical "x" "" current
done

out="$( (check_firestore_emulator 127.0.0.1 8080) 2>&1)" && status=0 || status=$?
expect "port 8080 refused" "1:Port 8080 belongs to another Firebase emulator setup on this machine (the CI runner's); use 8181." "$status:$out"

# --- run-android-benchmark.sh against a fake adb ------------------------------------------------------------------
bin="$work/bin"
mkdir -p "$bin"
# The run files the fake device "pulls": a committed Android run, so the summarizer at the end has real input.
sample_run="$root/results/android/20261103-143804-peerless-direct-r1"
cat > "$bin/adb" <<'EOF'
#!/usr/bin/env bash
# A fake adb for scripts/test-benchmark-scripts.sh: logcat buffer sizes (in bytes) and settings live in $FAKE_STATE.
set -euo pipefail
state="$FAKE_STATE"
echo "$*" >> "$state/calls"
if [ "${1:-}" = "-s" ]; then shift 2; fi
cmd="$1"; shift
case "$cmd" in
  install) ;;
  # The run file records the emulator the app was launched with, as the real app's does.
  pull)
    if [ "${1##*/}" = "${FAKE_FAILED_PULL:-}" ]; then
      echo partial > "$2"
      exit 1
    fi
    if [[ "$1" == *-run.txt ]] && [ -f "$state/host" ]; then
      if [ -f "$state/polled" ]; then cp "$state/polled" "$2"; exit 0; fi
      sed "s/^emulator: .*/emulator: $(cat "$state/host")/" "$FAKE_RUN/${1##*/}" > "$2"
      echo "launchId: ${FAKE_LAUNCH_ID:-$(cat "$state/launchId")}" >> "$2"
    else
      cp "$FAKE_RUN/${1##*/}" "$2"
    fi ;;
  reverse)
    case "$1" in
      --list)
        if [ "${FAKE_PORT:-}" = occupied ]; then echo "host tcp:8181 tcp:9001" > "$state/reverse"; fi
        cat "$state/reverse" 2>/dev/null || true ;;
      --no-rebind)
        if [ "${FAKE_PORT:-}" = race ]; then echo "host tcp:8181 tcp:9001" > "$state/reverse"; fi
        if [ -s "$state/reverse" ]; then exit 1; fi
        echo "host $2 $3" > "$state/reverse" ;;
      --remove) : > "$state/reverse" ;;
      *) echo "host $1 $2" >> "$state/reverse" ;;
    esac ;;
  logcat)
    buffer=""; get=0; set_to=""; dump=0; tag=""
    while [ $# -gt 0 ]; do
      case "$1" in
        -g) get=1 ;; -b) buffer="$2"; shift ;; -G) set_to="$2"; shift ;; -d) dump=1 ;; -s) tag="$2"; shift ;; -c) ;;
      esac
      shift
    done
    if [ "$get" = "1" ]; then
      [ -f "$state/size.$buffer" ] || { echo "logcat: unknown buffer $buffer" >&2; exit 1; }
      # As logcat's format_of_size: divided down by 1024 while it can be, the remainder dropped.
      value="$(cat "$state/size.$buffer")"; i=0
      while [ "$value" -ge 1024 ] && [ "$i" -lt 3 ]; do value=$((value / 1024)); i=$((i + 1)); done
      if [ "${FAKE_LEGACY:-0}" = "1" ]; then
        unit=("b" "Kb" "Mb" "Gb"); echo "$buffer: ring buffer is $value${unit[$i]} (1Kb consumed), max entry is 5120b, max payload is 4076b"
      else
        unit=("" "Ki" "Mi" "Gi"); echo "$buffer: ring buffer is $value ${unit[$i]}B (1 KiB consumed, 1 KiB readable), max entry is 5120 B, max payload is 4068 B"
      fi
    elif [ -n "$set_to" ]; then
      case "$set_to" in
        *[Kk]) bytes=$((${set_to%?} * 1024)) ;; *[Mm]) bytes=$((${set_to%?} * 1048576)) ;; *) bytes="$set_to" ;;
      esac
      echo "$bytes" > "$state/size.$buffer"
    elif [ "$dump" = "1" ] && [ "${FAKE_START_FAILURE:-0}" = 1 ]; then
      if [ -z "$tag" ]; then echo "E ActivityTaskManager: launch rejected"; fi
    elif [ "$dump" = "1" ] && [ "$tag" = "PeerlessBench" ]; then
      echo "11-06 12:00:00.000  1234  1234 I PeerlessBench: PEERLESS_DONE completed"
    elif [ "$dump" = "1" ]; then
      echo "11-06 12:00:00.000  1234  1234 I PeerlessBench: a log line"
    fi ;;
  shell)
    case "$*" in
      "am force-stop "*)
        if [ "${FAKE_RELAUNCH:-0}" = 1 ] && [ -f "$state/stopped" ]; then
          # The old task wrote a startup failure before this second stop.
          printf 'failure: startup: stale intent\noutcome: failed\n' > "$state/polled"
        fi
        touch "$state/stopped" ;;
      "rm -f "*-run.txt*) rm -f "$state/polled" ;;
      "tail -n 3 "*-run.txt)
        if [ "${FAKE_RELAUNCH:-0}" = 1 ] && [ -f "$state/polled" ]; then cat "$state/polled"; exit 0; fi
        if [ "${FAKE_NO_OUTCOME:-0}" = 1 ]; then exit 1; fi
        if [ "${FAKE_DELAYED_REASON:-0}" = 1 ]; then
          if [ -f "$state/polled" ]; then
            echo "failure: delayed diagnostic" >> "$state/polled"
          else
            echo "outcome: failed" > "$state/polled"
          fi
          cat "$state/polled"
          exit 0
        fi
        echo "outcome: completed" ;;
      getprop) cat "$state/props" 2>/dev/null || true ;;
      "getprop ro.boot.qemu"|"getprop ro.kernel.qemu") echo "${FAKE_QEMU:-}" ;;
      "settings get global hidden_api_policy") cat "$state/policy" ;;
      "settings put global hidden_api_policy "*) echo "${!#}" > "$state/policy" ;;
      "settings delete global hidden_api_policy") echo null > "$state/policy" ;;
      "cmd package resolve-activity"*) echo "com.adame.firestore.peerless.benchmarks/.MainActivity" ;;
      "am start"*)
        if [ "${FAKE_START_FAILURE:-0}" = 1 ]; then echo "start failed" >&2; exit 1; fi
        if [ -n "${FAKE_START_MESSAGE:-}" ]; then echo "$FAKE_START_MESSAGE"; exit 0; fi
        # Remembers --es host and --ei port, for the run file pull hands back.
        args=("$@"); host="" port=""
        for ((i = 0; i < ${#args[@]}; i++)); do
          [ "${args[$i]}" = "launchId" ] && echo "${args[$((i + 1))]}" > "$state/launchId"
          [ "${args[$i]}" = "host" ] && host="${args[$((i + 1))]}"
          [ "${args[$i]}" = "port" ] && port="${args[$((i + 1))]}"
        done
        echo "$host:$port" > "$state/host" ;;
      pidof*) [ -f "$state/polled" ] && ! grep -q "^failure:" "$state/polled" ;;
      *) ;;
    esac ;;
  *) echo "fake adb: unexpected $cmd" >&2; exit 1 ;;
esac
EOF
printf '#!/bin/sh\n# fake dotnet\nexit 0\n' > "$bin/dotnet"
# shellcheck disable=SC2016 # $1 is the fake's own argument
printf '#!/bin/sh\n# fake ls: the APK path\necho "$1"\n' > "$bin/ls"
printf '#!/bin/sh\n# fake curl: the emulator hub reports Firestore on 8181; anything else succeeds\nif [ -n "${FAKE_STATE:-}" ]; then echo "curl $*" >> "$FAKE_STATE/calls"; fi\ncase "$*" in *"/emulators"*) echo '"'"'{"firestore":{"port":8181}}'"'"' ;; esac\n' > "$bin/curl"
printf '#!/bin/sh\nexit 0\n' > "$bin/sleep"
chmod +x "$bin"/*

# scenario <name> <serial> <main bytes> <system bytes> <crash bytes> <getprop lines> [env assignments...]
# Runs the script and leaves its stderr in $err, host.txt in $host, the adb calls in $calls and the state in $state.
scenario() {
  local name="$1" serial="$2"
  state="$work/$name"; mkdir -p "$state/results"
  echo "$3" > "$state/size.main"; echo "$4" > "$state/size.system"; echo "$5" > "$state/size.crash"
  printf '%s\n' "$6" > "$state/props"
  echo 0 > "$state/policy"
  shift 6
  local status=0
  local -a launch=("$root/scripts/run-android-benchmark.sh" "$serial" peerless-direct)
  if [[ "$name" == workload* ]]; then launch+=(--es workload smoke); fi
  if [[ "$name" == listener-stress* ]]; then launch+=(--ei stressCycles 12); fi
  if [ "$name" = listener-lifecycle ]; then launch+=(--ez lifecycle true); fi
  if [[ "$name" == listener-memory-* ]]; then launch+=(--es memoryStudy "${name#listener-memory-}"); fi
  if [ "$name" = extras ]; then launch+=(--es sizes 10 --es label "two words"); fi
  env PATH="$bin:$PATH" FAKE_STATE="$state" FAKE_RUN="$sample_run" RESULTS_DIR="$state/results" "$@" \
    "${launch[@]}" > "$state/stdout" 2> "$state/stderr" || status=$?
  expect "$name: exit status" "${expected_status:-0}" "$status"
  err="$(cat "$state/stderr")"; calls="$(cat "$state/calls")"
  host="$(cat "$state"/results/*/host.txt 2>/dev/null || true)"
  if [ "${expected_status:-0}" = 0 ]; then
    [ -f "$(echo "$state"/results/*/summary.md)" ] || fail "$name: no summary.md"
  else
    [ ! -f "$(echo "$state"/results/*/summary.md)" ] || fail "$name: summarized rejected run"
    if [[ "$name" != workload* && "$name" != listener-* ]]; then
      [ -s "$(echo "$state"/results/*/logcat.txt)" ] || fail "$name: missing failure log"
    fi
  fi
  expect "$name: hidden_api_policy restored" 0 "$(cat "$state/policy")"
}
size() { cat "$state/size.$1"; }

# An emulator: main is small (enlarged, then restored), system is already 64M (left alone), crash is 1.5 MiB with no
# property to say so (enlarged and left enlarged: its exact size is unknown).
scenario emulator emulator-5650 262144 67108864 1572864 ""
expect "emulator: main restored" 262144 "$(size main)"
expect "emulator: system untouched" 67108864 "$(size system)"
expect "emulator: crash left enlarged" 16777216 "$(size crash)"
contains "emulator: main enlarged" "logcat -b main -G 16M" "$calls"
contains "emulator: main restored" "logcat -b main -G 256K" "$calls"
lacks "emulator: system not resized" "-b system -G" "$calls"
contains "emulator: crash warning" "crash buffer as 1M, rounded down, and its exact size is unknown; if it is enlarged, it won't be restored afterwards." "$err"
lacks "emulator: logcat complete" "logcat may be incomplete" "$host"

contains "emulator: launch identity" "launchId: $(cat "$state/launchId")" "$host"
expect "no extras" "extras:" "$(cat "$state"/results/*/launch.txt)"
scenario extras emulator-5650 262144 262144 262144 ""
expect "escaped extras on one line" 'extras: --es sizes 10 --es label two\ words' "$(cat "$state"/results/*/launch.txt)"
for suffix in samples.csv settled.csv run.txt; do
  expected_status=1 scenario "partial-$suffix" emulator-5650 262144 262144 262144 "" FAKE_FAILED_PULL="peerless-direct-$suffix"
  contains "failed transfer recorded" "failed to pull: peerless-direct-$suffix" "$host"
  for file in samples.csv settled.csv run.txt; do
    [ -s "$(echo "$state"/results/*/pending/peerless-direct-"$file")" ] || fail "missing pending $file after failed $suffix"
  done
  if compgen -G "$state/results/*/peerless-direct-*" >/dev/null; then fail "published partial run after failed $suffix"; fi
done
expected_status=1 scenario stale emulator-5650 262144 262144 262144 "" FAKE_LAUNCH_ID=old ALLOW_NO_VERIFY=1
contains "stale intent rejected" "mismatched launchId" "$err"
contains "stale file retained" "launchId: old" "$(cat "$state"/results/*/pending/peerless-direct-run.txt)"
if compgen -G "$state/results/*/*-samples.csv" >/dev/null; then fail "stale run visible to compare-android"; fi
expected_status=1 scenario launch-failed emulator-5650 262144 262144 262144 "" FAKE_START_FAILURE=1
contains "start failure retained" "start failed" "$(cat "$state"/results/*/launch.txt)"
contains "system startup error retained" "ActivityTaskManager: launch rejected" "$(cat "$state"/results/*/logcat.txt)"
contains "start failure outcome" "outcome: launch-failed" "$host"

for kind in error warning; do
  message="Error: unable to resolve Intent"
  if [ "$kind" = warning ]; then message="Warning: Activity not started, task brought to front"; fi
  expected_status=1 scenario "$kind" emulator-5650 262144 262144 262144 "" FAKE_START_MESSAGE="$message"
  contains "zero-exit $kind outcome" "outcome: launch-failed" "$host"
  contains "zero-exit $kind evidence" "$message" "$(cat "$state"/results/*/launch.txt)"
  lacks "zero-exit $kind skips wait" "logcat -d -s PeerlessBench" "$calls"
done
project=/tmp/project
benchmark_build_options android android-arm64 --ez traceRace true
expect "android tracing" "-p:PeerlessDiagnostics=true" "${benchmark_args[0]}"
contains "isolated android build" "/obj/diagnostic/" "$benchmark_bin"
benchmark_build_options android android-arm64 --ez traceRace false --es label traceRace
expect "android ordinary" "-p:PeerlessDiagnostics=false" "${benchmark_args[0]}"
benchmark_build_options ios iossimulator-arm64 -traceRace YES
contains "isolated simulator build" "/obj/diagnostic/" "$benchmark_bin"
benchmark_build_options ios ios-arm64 -traceRace NO
expect "ios ordinary" "$project/bin/Release/net11.0-ios/ios-arm64" "$benchmark_bin"
expect "source reference forced" "-p:BenchmarkPeerlessVersion=" "${benchmark_args[1]}"
expect "source build shares no artifacts path" 2 "${#benchmark_args[@]}"

# A package candidate never shares intermediates with the source build or with an earlier package.
BUILD_ARGS="-m:1 -p:RestoreConfigFile=/tmp/nuget.config;benchmarkpeerlessversion=0.1.0-preview.12" \
  benchmark_build_options ios ios-arm64 -traceRace NO
expect "package version" "-p:BenchmarkPeerlessVersion=0.1.0-preview.12" "${benchmark_args[1]}"
expect "package artifacts" "--artifacts-path $project/obj/package" "${benchmark_args[2]} ${benchmark_args[3]}"
expect "package app" "$project/obj/package/bin/project/release_ios-arm64" "$benchmark_bin"
BUILD_ARGS=-p:BenchmarkPeerlessVersion=1.2.3 benchmark_isolation=memory-trace benchmark_build_options android android-arm64
expect "package trace app" "$project/obj/memory-trace-package/bin/project/release_android-arm64" "$benchmark_bin"
benchmark_isolation=memory-trace benchmark_build_options android android-arm64
expect "source trace app" "$project/obj/memory-trace/bin/project/release_android-arm64" "$benchmark_bin"
BUILD_ARGS=-p:BenchmarkPeerlessVersion= benchmark_build_options android android-arm64
expect "empty version is the source build" "$project/bin/Release/net11.0-android/android-arm64" "$benchmark_bin"

project="$work/project"
mkdir -p "$project/obj/package/obj" "$project/obj/diagnostic" "$project/bin"
touch "$project/obj/package/obj/stale" "$project/obj/diagnostic/kept" "$project/bin/kept"
: > "$work/dotnet-args"
dotnet() { printf '%s\n' "$@" > "$work/dotnet-args"; }
BUILD_ARGS="-p:BenchmarkPeerlessVersion=1.2.3 -m:1" benchmark_build_options ios ios-arm64
BUILD_ARGS="-p:BenchmarkPeerlessVersion=1.2.3 -m:1" benchmark_build -p:RuntimeIdentifier=ios-arm64
if [ -e "$project/obj/package" ]; then fail "package intermediates survived into the next package build"; fi
expect "package build arguments" "build $project -c Release -p:RuntimeIdentifier=ios-arm64 -p:BenchmarkPeerlessVersion=1.2.3 -m:1 -p:PeerlessDiagnostics=false -p:BenchmarkPeerlessVersion=1.2.3 --artifacts-path $project/obj/package" \
  "$(tr '\n' ' ' < "$work/dotnet-args" | sed 's/ $//')"
mkdir -p "$project/obj/package"
benchmark_build_options ios ios-arm64 -traceRace YES
benchmark_build
if [ ! -e "$project/obj/diagnostic/kept" ] || [ ! -e "$project/bin/kept" ] || [ ! -d "$project/obj/package" ]; then
  fail "a source build removed build output"
fi

# Cleanup never leaves the two package directories the runners own.
mkdir -p "$project/saved-package" "$project/obj/memory-trace-package" "$work/outside-package"
touch "$project/saved-package/kept" "$work/outside-package/kept"
for isolation in ../saved ../../outside memory-trace/../../saved "" memory-trace; do
  for target in "ios ios-arm64" "ios iossimulator-arm64" "android android-arm64"; do
    # shellcheck disable=SC2086 # platform and RID are separate arguments
    (benchmark_isolation="$isolation" BUILD_ARGS=-p:BenchmarkPeerlessVersion=1.2.3 benchmark_build_options $target &&
      BUILD_ARGS=-p:BenchmarkPeerlessVersion=1.2.3 benchmark_build) >/dev/null 2>&1 || true
  done
done
if [ ! -e "$project/saved-package/kept" ] || [ ! -e "$work/outside-package/kept" ]; then
  fail "package cleanup left the runner-owned directories"
fi
if [ -e "$project/obj/memory-trace-package" ]; then fail "Android package trace directory was not emptied"; fi
benchmark_package=1.2.3
for unexpected in "$project/saved-package" "$project/obj/../saved-package" "$project/obj/package/../../saved-package" "$project/obj" ""; do
  result=0
  (benchmark_artifacts="$unexpected" benchmark_build) >/dev/null 2>&1 || result=$?
  expect "cleanup refuses '$unexpected'" 2 "$result"
done
if [ ! -e "$project/saved-package/kept" ] || [ ! -d "$project/obj" ]; then fail "refused cleanup still deleted"; fi
unset -f dotnet
project=/tmp/project

# The same on Android 9's "256Kb" format, with main already 16M (nothing to do, and not reported incomplete).
scenario legacy emulator-5650 16777216 262144 65536 "" FAKE_LEGACY=1
expect "legacy: main untouched" 16777216 "$(size main)"
expect "legacy: system restored" 262144 "$(size system)"
expect "legacy: crash restored" 65536 "$(size crash)"
lacks "legacy: main not resized" "-b main -G" "$calls"
contains "legacy: crash restored to 64K" "logcat -b crash -G 64K" "$calls"
lacks "legacy: logcat complete" "logcat may be incomplete" "$host"

# A device: main is 1.5 MiB and its property says so (restored exactly), system is 2 MiB with no property (left alone:
# it couldn't be put back), crash is 512 KiB (restored).
scenario device SERIAL1 1572864 2097152 524288 "[persist.logd.size.main]: [1536K]" ALLOW_DEVICE=1 FAKE_QEMU=0
expect "device: main restored exactly" 1572864 "$(size main)"
expect "device: system untouched" 2097152 "$(size system)"
expect "device: crash restored" 524288 "$(size crash)"
contains "device: main restored to 1536K" "logcat -b main -G 1536K" "$calls"
lacks "device: system not resized" "-b system -G" "$calls"
contains "device: system warning" "system buffer as 2M, rounded down, and its exact size is unknown; it won't be enlarged, so its entries may be cut off." "$err"
contains "device: port reversed" "reverse --no-rebind tcp:8181 tcp:8181" "$calls"
# Each run gets a fresh process (an app left running would ignore the launch), launched at the reversed address.
contains "device: app stopped before launch" "shell am force-stop com.adame.firestore.peerless.benchmarks" "$calls"
contains "device: launched at the reversed address" "--es host 127.0.0.1 --ei port 8181" "$calls"
contains "device: launch clears the task" "am start -W --activity-clear-task" "$calls"
contains "device: port forward removed" "reverse --remove tcp:8181" "$calls"
lacks "device: logcat complete" "logcat may be incomplete" "$host"

# A baseline completion is insufficient for a memory launch. Keep rejected measurements pending.
for profile in trace hour short-reverse short-deferred hour-reverse hour-deferred; do
  expected_status=1 scenario "listener-memory-$profile" SERIAL3 262144 262144 262144 "" ALLOW_DEVICE=1 FAKE_QEMU=0
  contains "memory study verification" "inconsistent memoryStudy" "$err"
  contains "memory file polling" "shell tail -n 3" "$calls"
  contains "memory releases port" "reverse --remove tcp:8181" "$calls"
  lacks "memory settings" "settings " "$calls"
  lacks "memory logcat" "logcat" "$calls"
  [ -s "$(echo "$state"/results/*/pending/peerless-direct-run.txt)" ] || fail "memory: missing pending run"
  if [ "$profile" = trace ]; then
    contains "trace build isolated" "/obj/memory-trace/" "$calls"
  else
    lacks "hour build unprofiled" "/obj/memory-trace/" "$calls"
  fi
done

# Listener qualification must leave global settings and log buffers alone even on launch failure.
expected_status=1 scenario listener-lifecycle SERIAL3 262144 262144 262144 "" ALLOW_DEVICE=1 FAKE_QEMU=0 PEERLESS_LIFECYCLE=1 FAKE_START_FAILURE=1
contains "lifecycle startup rejected" "outcome: launch-failed" "$host"
lacks "lifecycle settings" "settings " "$calls"
lacks "lifecycle logcat" "logcat" "$calls"
contains "lifecycle releases port" "reverse --remove tcp:8181" "$calls"

expected_status=1 scenario listener-stress SERIAL3 262144 262144 262144 "" ALLOW_DEVICE=1 FAKE_QEMU=0 PEERLESS_EXPECT_STRESS="seed=7501 cycles=12"
contains "stress polls app file" "shell tail -n 3 " "$calls"
contains "stress evidence required" "missing successful stress run" "$err"
lacks "stress settings" "settings " "$calls"
lacks "stress logcat" "logcat" "$calls"

# A failed file writer terminates the app. Even a long stress run must stop at the first missing PID.
expected_status=1 scenario listener-stress-crash SERIAL3 262144 262144 262144 "" ALLOW_DEVICE=1 FAKE_QEMU=0 PEERLESS_EXPECT_STRESS="seed=7501 cycles=12" FAKE_NO_OUTCOME=1
contains "stress detects missing writer" "outcome: process-died" "$host"
expect "stress crash stops at first poll" 1 "$(grep -c 'shell tail -n 3' <<<"$calls")"
lacks "stress crash avoids logcat" "logcat" "$calls"
contains "stress crash releases port" "reverse --remove tcp:8181" "$calls"

# Replaying a stale failed intent during setup must not end the new launch. The current
# fixture completes and subsequently fails verification because it lacks stress evidence.
expected_status=1 scenario listener-stress-relaunch SERIAL3 262144 262144 262144 "" ALLOW_DEVICE=1 FAKE_QEMU=0 PEERLESS_EXPECT_STRESS="seed=7501 cycles=12" FAKE_RELAUNCH=1
contains "current launch completed" "outcome: done" "$host"
contains "current stress result validated" "missing successful stress run" "$err"
lacks "stale failure removed" "stale intent" "$err"

# A workload polls app-owned files without touching logcat or global settings.
# The baseline fixture deliberately lacks workloadPassed and must be rejected.
expected_status=1 scenario workload SERIAL3 262144 262144 262144 "" ALLOW_DEVICE=1 FAKE_QEMU=0 PEERLESS_WORKLOAD=smoke
contains "workload app file" "shell tail -n 3 " "$calls"
contains "workload validation" "Missing workload completion for smoke" "$err"
contains "workload releases port" "reverse --remove tcp:8181" "$calls"
lacks "workload global settings" "settings " "$calls"
lacks "workload logcat" "logcat" "$calls"

# A workload with an unwritable run file exits the process. The wait must not require an outcome or logcat.
expected_status=1 scenario workload-crash SERIAL4 262144 262144 262144 "" ALLOW_DEVICE=1 FAKE_QEMU=0 PEERLESS_WORKLOAD=smoke FAKE_NO_OUTCOME=1
contains "workload crash detected" "outcome: process-died" "$host"
contains "workload crash releases port" "reverse --remove tcp:8181" "$calls"
lacks "workload crash avoids logcat" "logcat" "$calls"

# Neither an occupied port nor a competing reservation can be allowed to interrupt the first run.
for conflict in occupied race; do
  expected_status=1 scenario "workload-$conflict" SERIAL5 262144 262144 262144 "" ALLOW_DEVICE=1 FAKE_QEMU=0 PEERLESS_WORKLOAD=smoke FAKE_PORT="$conflict"
  expect "$conflict preserves owner" "host tcp:8181 tcp:9001" "$(cat "$state/reverse")"
  for mutation in "install -r" "am force-stop" "rm -f" "-X DELETE" "reverse --remove"; do
    lacks "$conflict prevents $mutation" "$mutation" "$calls"
  done
  if [ "$conflict" = occupied ]; then
    contains "occupied conflict" "unused reverse port" "$err"
    lacks "occupied skips reservation" "reverse --no-rebind" "$calls"
  else
    contains "race rejected" "Could not reserve reverse port" "$err"
    contains "race uses no-rebind" "reverse --no-rebind tcp:8181 tcp:8181" "$calls"
  fi
done

expected_status=1 scenario workload-delayed SERIAL6 262144 262144 262144 "" ALLOW_DEVICE=1 FAKE_QEMU=0 PEERLESS_WORKLOAD=smoke FAKE_DELAYED_REASON=1
contains "normal launch clears emulator" "-X DELETE" "$calls"
expect "wait for delayed diagnostic" 2 "$(grep -c 'shell tail -n 3' <<<"$calls")"
contains "diagnostic retained" "failure: delayed diagnostic" "$err"
contains "failed run releases port" "reverse --remove tcp:8181" "$calls"

# A device whose main buffer is 1.5 MiB with nothing to confirm it: main stays as it is, and the run says so.
scenario device-unknown SERIAL2 1572864 262144 262144 "" ALLOW_DEVICE=1 FAKE_QEMU=0
expect "device-unknown: main untouched" 1572864 "$(size main)"
lacks "device-unknown: main not resized" "-b main -G" "$calls"
contains "device-unknown: main warning" "its entries, including the long ART dumps, may be cut off." "$err"
contains "device-unknown: logcat incomplete" "logcat may be incomplete (the main buffer was not enlarged)" "$host"

# Reject ambiguous build selection and failure requests that would silently skip the injected check.
reject_options() {
  local reason="$1" result=0 msg
  shift
  msg="$(benchmark_build_options "$@" 2>&1)" || result=$?
  expect "invalid benchmark options: $*" 2 "$result"
  contains "rejection reason: $*" "$reason" "$msg"
}
BUILD_ARGS=-p:PeerlessDiagnostics=true reject_options "runner controls PeerlessDiagnostics" android android-arm64
BUILD_ARGS=/property:peerlessdiagnostics=false reject_options "runner controls PeerlessDiagnostics" ios ios-arm64 -traceRace YES
BUILD_ARGS=-p:BenchmarkPeerlessVersion=0.1.0-preview.12 reject_options "traceRace needs the source build" android android-arm64 --ez traceRace true
BUILD_ARGS=/p:benchmarkpeerlessversion=0.1.0-preview.12 reject_options "traceRace needs the source build" ios ios-arm64 -traceRace YES -failRace YES
BUILD_ARGS="-p:BenchmarkPeerlessVersion=1.0.0 -p:BenchmarkPeerlessVersion=2.0.0" reject_options "BenchmarkPeerlessVersion once" android android-arm64
BUILD_ARGS="-p:BenchmarkPeerlessVersion= -p:BenchmarkPeerlessVersion=2.0.0" reject_options "BenchmarkPeerlessVersion once" android android-arm64
BUILD_ARGS=-p:BenchmarkPeerlessVersion=../../bin reject_options "one exact package version" ios ios-arm64
BUILD_ARGS='-p:BenchmarkPeerlessVersion="1.0.0"' reject_options "one exact package version" ios ios-arm64
benchmarkpeerlessversion=1.0.0 reject_options "not the environment" android android-arm64
benchmark_isolation=../saved reject_options "Unsupported benchmark_isolation" ios ios-arm64
benchmark_isolation=../saved reject_options "Unsupported benchmark_isolation" android android-arm64
benchmark_isolation=memory-trace reject_options "Unsupported benchmark_isolation" ios iossimulator-arm64
reject_options "failRace requires traceRace" android android-arm64 --ez failRace true
reject_options "failRace requires traceRace" ios ios-arm64 -failRace YES
reject_options "failRace requires traceRace" ios ios-arm64 -failRace YES -traceRace YES -verify NO
benchmark_build_options android android-arm64 --ez traceRace t
expect "Android short true" "-p:PeerlessDiagnostics=true" "${benchmark_args[0]}"
benchmark_build_options ios ios-arm64 -traceRace ' YES '
expect "iOS trimmed true" "-p:PeerlessDiagnostics=true" "${benchmark_args[0]}"
reject_options "Unsupported boolean" android android-arm64 --ez traceRace 2
reject_options "Unsupported boolean" ios ios-arm64 -traceRace t
benchmark_build_options ios ios-arm64 -traceRace YES -failRace YES
expect "explicit injection" "-p:PeerlessDiagnostics=true" "${benchmark_args[0]}"

# Both iOS launch tools fail silently. Their callers must already have recorded the target.
cat > "$bin/xcrun" <<'EOF'
#!/usr/bin/env bash
if [ -n "${FAKE_STATE:-}" ]; then echo "xcrun $*" >> "$FAKE_STATE/calls"; fi
case "$*" in
  "simctl get_app_container "*) echo "$FAKE_CONTAINER" ;;
  "simctl getenv "*SIMULATOR_MODEL_IDENTIFIER)
    case "$FAULT" in
      lookup) echo iPhone18,3; exit 1 ;;
      unknown) echo Unknown ;;
      blank) exit 0 ;;
      *) echo iPhone18,3 ;;
    esac ;;
  "simctl getenv "*SIMULATOR_RUNTIME_VERSION) echo 27.2 ;;
  "devicectl device info details "*) printf '%s\n' 'Name: private-name' 'UDID: private-id' 'Marketing Name: iPhone 17' "Product Type: ${FAKE_PRODUCT:-iPhone18,3}" 'OS Version: 27.2' ;;
  "devicectl device info files "*)
    if [ "$FAULT" = list ]; then exit 1; fi
    if [ "$FAULT" = empty ]; then echo peerless/peerless-console.txt; fi ;;
  "devicectl device copy to "*) exit 1 ;;
  "devicectl device copy from "*)
    case "${!#}" in
      *console.txt) echo "PEERLESS_DONE completed" > "${!#}" ;;
      *.csv) echo sample > "${!#}" ;;
      *) exit 1 ;;
    esac ;;
  "simctl launch "*|"devicectl device process launch "*)
    if [ "$FAULT" != missing ]; then exit 1; fi
    files="$FAKE_CONTAINER/Library/Caches/peerless"
    mkdir -p "$files"
    echo "PEERLESS_DONE completed" > "$files/peerless-console.txt"
    touch "$files/peerless-samples.csv" "$files/peerless-settled.csv" ;;
  "simctl bootstatus "*|"simctl terminate "*|"simctl install "*|"devicectl device install "*) ;;
  *) exit 2 ;;
esac
EOF
chmod +x "$bin/xcrun"
ios_failure() {
  local target="$1" fault="$2" runner status
  runner=run-ios-benchmark.sh
  if [ "$target" = device ]; then runner=run-ios-device-benchmark.sh; fi
  state="$work/ios-$target-$fault"
  status=0
  env PATH="$bin:$PATH" FAULT="$fault" FAKE_CONTAINER="$state/container" RESULTS_DIR="$state/results" \
    LAN_HOST=127.0.0.1 CODESIGN_KEY=fake CODESIGN_PROVISION=fake \
    "$root/scripts/$runner" private-id peerless > "$work/$target.log" 2>&1 || status=$?
  expect "$target rejected launch" 1 "$status"
  host="$(cat "$state"/results/*/host.txt)"
  log="$(cat "$work/$target.log")"
}
for target in simulator device; do
  ios_failure "$target" launch
  contains "$target launch failure" "outcome: launch-failed" "$host"
  contains "$target model" "iPhone18,3" "$host"
  contains "$target OS" "iOS 27.2" "$host"
  expect "$target unique endpoint" 1 "$(grep -c '^emulator:' <<<"$host")"
  lacks "$target private identifiers" "private-" "$host"
  ios_failure "$target" missing
  contains "$target missing result" "missing: peerless-run.txt" "$log"
  lacks "$target no empty verdict" "run failed:" "$log"
  lacks "$target no grep error" "grep:" "$log"
done
for fault in list empty; do
  ios_failure device "$fault"
  contains "device $fault failure" "outcome: cleanup-failed" "$host"
  contains "device $fault reason" "Could not $fault" "$log"
done

# A failed lookup (even with plausible stdout) must never bypass the tablet idiom check.
for fault in lookup unknown blank; do
  state="$work/simulator-$fault"
  mkdir "$state"
  status=0
  env PATH="$bin:$PATH" FAKE_STATE="$state" FAULT="$fault" FAKE_CONTAINER="$state/container" \
    RESULTS_DIR="$state/results" "$root/scripts/run-ios-benchmark.sh" private-id peerless \
    > "$state/log" 2>&1 || status=$?
  expect "$fault model rejected" 1 "$status"
  contains "$fault model diagnostic" "Could not determine simulator family" "$(cat "$state/log")"
  lacks "$fault avoids install" "simctl install" "$(cat "$state/calls")"
  lacks "$fault avoids database reset" "-X DELETE" "$(cat "$state/calls")"
  [ ! -d "$state/results" ] || fail "$fault model generated benchmark results"
done

# Selecting a tablet must not install or clear data on a phone (or the reverse).
for family in ipad iphone; do
  state="$work/wrong-$family"
  mkdir "$state"
  product=iPhone18,3
  if [ "$family" = iphone ]; then product=iPad16,1; fi
  for script in run-listener-lifecycle.sh run-listener-stress.sh run-workload.sh; do
    args=("$family" private-id)
    if [ "$script" = run-workload.sh ]; then args+=(smoke); fi
    : > "$state/calls"
    status=0
    env PATH="$bin:$PATH" FAKE_STATE="$state" FAKE_PRODUCT="$product" RESULTS_DIR="$state/results" \
      PEERLESS_REQUIRE_SUSPENSION=0 LAN_HOST=127.0.0.1 CODESIGN_KEY=fake CODESIGN_PROVISION=fake \
      "$root/scripts/$script" "${args[@]}" > "$state/log" 2>&1 || status=$?
    expect "$script mismatched $family status" 1 "$status"
    contains "$script mismatched $family" "selected Apple family ($family)" "$(cat "$state/log")"
    lacks "$script avoids install" "device install" "$(cat "$state/calls")"
    lacks "$script avoids database reset" "-X DELETE" "$(cat "$state/calls")"
  done
done

# --- the Python summarizers and comparisons still run (and find scripts/settle_points.py under python3 -I) ---------
mkdir -p "$work/py/android" "$work/py/ios"
cp -R "$sample_run" "$root/results/android/20261103-143548-peered-r1" "$work/py/android/"
cp -R "$root/results/ios/20261103-155704-peerless-r1" "$root/results/ios/20261103-155839-peered-r2" "$work/py/ios/"
for script in summarize-ios-benchmark.py:"$work/py/ios/20261103-155704-peerless-r1" \
              compare-android.py:"$work/py/android/COMPARISON.md $work/py/android/20261103-143804-peerless-direct-r1 $work/py/android/20261103-143548-peered-r1" \
              compare-ios.py:"$work/py/ios/COMPARISON.md $work/py/ios/20261103-155704-peerless-r1 $work/py/ios/20261103-155839-peered-r2"; do
  # shellcheck disable=SC2086 # the arguments are space-separated paths without spaces
  python3 -I "$root/scripts/${script%%:*}" ${script#*:} > /dev/null || fail "${script%%:*} failed"
done
pending="$work/py/ios/rejected-peerless-r2"
mkdir -p "$pending/pending"
cp "$work/py/ios/20261103-155704-peerless-r1/peerless-samples.csv" "$pending/pending/"
python3 -I "$root/scripts/compare-ios.py" "$work/mixed.md" "$work/py/ios/"*-peerless-r* > /dev/null
contains "count accepted runs only" "from 1 runs." "$(cat "$work/mixed.md")"
lacks "omit pending run" "rejected-peerless-r2" "$(cat "$work/mixed.md")"
status=0
error="$(python3 -I "$root/scripts/compare-ios.py" "$work/empty.md" "$pending" 2>&1)" || status=$?
expect "all pending status" 1 "$status"
expect "all pending error" "No run folders (with a *-samples.csv) given." "$error"
[ ! -e "$work/empty.md" ] || fail "all pending produced a report"
[ ! -d "$root/scripts/__pycache__" ] || fail "a script left scripts/__pycache__ behind"

if [ "$failures" -gt 0 ]; then echo "$failures check(s) failed" >&2; exit 1; fi
echo "All benchmark script checks passed."
