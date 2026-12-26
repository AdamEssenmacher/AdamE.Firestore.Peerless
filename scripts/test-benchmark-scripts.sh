#!/usr/bin/env bash
# Tests the benchmark runner scripts' device-free parts: the shared checks (scripts/lib/benchmark-checks.sh), the
# logcat buffer-size helpers (scripts/lib/logcat-buffers.sh), and run-android-benchmark.sh end to end against a fake
# adb (with dotnet, curl and the APK lookup stubbed), to see which logcat buffers it enlarges and that it puts each one
# back; then the summarizers and comparisons over committed and made-up runs. Needs only bash and python3.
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
      # A lost launch: the app runs but has no run file until it is launched a second time.
      "test -s "*-run.txt) [ "${FAKE_LOST_LAUNCH:-0}" = 0 ] || [ "$(grep -c "shell am start" "$state/calls")" -gt 1 ] ;;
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
      pidof*)
        if [ "${FAKE_LOST_LAUNCH:-0}" = 1 ] && [ -f "$state/launchId" ]; then exit 0; fi
        [ -f "$state/polled" ] && ! grep -q "^failure:" "$state/polled" ;;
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
  local -a launch=("$root/scripts/run-android-benchmark.sh" "$serial" "${scenario_mode:-peerless-direct}")
  if [[ "$name" == workload* ]]; then launch+=(--es workload smoke); fi
  if [[ "$name" == listener-stress* ]]; then launch+=(--ei stressCycles 12); fi
  if [ "$name" = listener-lifecycle ]; then launch+=(--ez lifecycle true); fi
  if [[ "$name" == listener-memory-* ]]; then launch+=(--es memoryStudy "${name#listener-memory-}"); fi
  if [ "$name" = extras ]; then launch+=(--es sizes 10 --es label "two words"); fi
  if [ "$name" = changes-frames ]; then launch+=(--ei bulkUpdates 2); fi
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
expect "launched once" 1 "$(grep -c "shell am start" <<<"$calls")"
# A launch that Android's own relaunch of the app replaced is made again, with the same extras and launch ID.
scenario lost-launch emulator-5650 262144 262144 262144 "" FAKE_LOST_LAUNCH=1
expect "lost launch: launched twice" 2 "$(grep -c "shell am start" <<<"$calls")"
expect "lost launch: the same launch" 1 "$(grep "shell am start" <<<"$calls" | sort -u | wc -l | tr -d ' ')"
contains "lost launch: recorded" "The app never got its launch." "$(cat "$state"/results/*/launch.txt)"
# peerless-changes is a mode like the others: launched under that name, its files pulled and summarized under it, and
# the opt-in bulk extra reaches the app as it was given.
mode_run() { # <run dir> <its mode> <copy to> <the copy's mode>
  local file
  cp -R "$1" "$3"
  [ "$2" != "$4" ] || return 0 # GNU mv refuses to rename a file to its own name
  for file in "$3/$2"-*; do mv "$file" "$3/$4-${file##*/"$2"-}"; done
}
mode_run "$sample_run" peerless-direct "$work/frames-run" peerless-changes
scenario_mode=peerless-changes scenario changes-frames emulator-5650 262144 262144 262144 "" FAKE_RUN="$work/frames-run"
contains "changes frames: launched in its mode" "--es mode peerless-changes" "$calls"
contains "changes frames: bulk extra passed on" "--ei bulkUpdates 2" "$calls"
[ -s "$(echo "$state"/results/*/peerless-changes-samples.csv)" ] || fail "changes frames: no samples published"
status=0
err="$(env PATH="$bin:$PATH" "$root/scripts/run-android-benchmark.sh" emulator-5650 peerless 2>&1 > /dev/null)" || status=$?
expect "unknown mode status" 1 "$status"
contains "unknown mode names every mode" "peered, peered-changes, peerless-direct, peerless-bytes or peerless-changes" "$err"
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
contains "device: app stopped before the update too" "shell am force-stop" "${calls%%install -r*}"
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

# peerless-changes is a mode of both iOS runners like the others: it gets as far as the launch under that name (the
# fake's launch fails, as above), and the opt-in bulk argument reaches the app as it was given. A mode a runner does
# not know is refused before anything is built or cleared, with a message that names every mode.
for target in simulator device; do
  runner=run-ios-benchmark.sh
  if [ "$target" = device ]; then runner=run-ios-device-benchmark.sh; fi
  state="$work/ios-$target-changes-frames"
  mkdir "$state"
  status=0
  env PATH="$bin:$PATH" FAULT=launch FAKE_STATE="$state" FAKE_CONTAINER="$state/container" RESULTS_DIR="$state/results" \
    LAN_HOST=127.0.0.1 CODESIGN_KEY=fake CODESIGN_PROVISION=fake \
    "$root/scripts/$runner" private-id peerless-changes -bulkUpdates 2 > "$state/log" 2>&1 || status=$?
  expect "$target changes frames: stopped at the failed launch" 1 "$status"
  host="$(cat "$state"/results/*-peerless-changes/host.txt 2>/dev/null || true)"
  calls="$(cat "$state/calls")"
  contains "$target changes frames: recorded in its mode" "mode: peerless-changes" "$host"
  contains "$target changes frames: reached the launch" "outcome: launch-failed" "$host"
  contains "$target changes frames: launched in its mode" "-runFiles peerless-changes -mode peerless-changes" "$calls"
  contains "$target changes frames: bulk argument passed on" " -bulkUpdates 2" "$calls"
  : > "$state/calls"
  status=0
  err="$(env PATH="$bin:$PATH" FAKE_STATE="$state" RESULTS_DIR="$state/unknown" \
    LAN_HOST=127.0.0.1 CODESIGN_KEY=fake CODESIGN_PROVISION=fake \
    "$root/scripts/$runner" private-id peerless-direct 2>&1 > /dev/null)" || status=$?
  expect "$target unknown mode status" 2 "$status"
  contains "$target unknown mode names every mode" "peered, peered-changes, peerless or peerless-changes" "$err"
  expect "$target unknown mode: nothing cleared or launched" "" "$(cat "$state/calls")"
  [ ! -d "$state/unknown" ] || fail "$target unknown mode generated benchmark results"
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
# A peered-changes run gets its own column, and its own ratio beside peered's.
changes_run() { mode_run "$1" peered "$2" peered-changes; } # <peered run dir> <copy to>
changes_run "$work/py/android/20261103-143548-peered-r1" "$work/py/android/changes-r1"
changes_run "$work/py/ios/20261103-155839-peered-r2" "$work/py/ios/changes-r1"
python3 -I "$root/scripts/compare-android.py" "$work/changes-android.md" "$work/py/android/"{20261103-143804-peerless-direct-r1,20261103-143548-peered-r1,changes-r1} > /dev/null ||
  fail "compare-android.py failed with peered-changes"
contains "android changes column" "| docs | kind | peered | peered-changes | peerless-direct | peered ÷ direct | peered-changes ÷ direct |" "$(cat "$work/changes-android.md")"
python3 -I "$root/scripts/compare-ios.py" "$work/changes-ios.md" "$work/py/ios/"{20261103-155704-peerless-r1,20261103-155839-peered-r2,changes-r1} > /dev/null ||
  fail "compare-ios.py failed with peered-changes"
contains "ios changes column" "| docs | kind | peered | peered-changes | peerless | peered ÷ peerless | peered-changes ÷ peerless |" "$(cat "$work/changes-ios.md")"
lacks "android: no bulk rows without the bulk phase" "(bulk)" "$(cat "$work/changes-android.md")"
lacks "android: no mean section without the bulk phase" "## Bulk changes" "$(cat "$work/changes-android.md")"
lacks "android: no changes-frames caption without the mode" "peerless-changes" "$(cat "$work/changes-android.md")"
lacks "ios: no bulk rows without the bulk phase" "(bulk)" "$(cat "$work/changes-ios.md")"
lacks "ios: no mean section without the bulk phase" "## Bulk changes" "$(cat "$work/changes-ios.md")"
lacks "ios: no changes-frames caption without the mode" "peerless-changes" "$(cat "$work/changes-ios.md")"
lacks "ios: where the time goes has no mode column without the mode" "| mode | docs |" "$(cat "$work/changes-ios.md")"
# A peerless-changes run gets its own column, beside peerless-direct's, and a ratio against the other changes mode.
mode_run "$work/py/android/20261103-143804-peerless-direct-r1" peerless-direct "$work/py/android/frames-r1" peerless-changes
frames_run="$work/py/android/frames-r1/peerless-changes-run.txt"
# The comparison these checks are of and the four modes' runs it is given. Android's here; the iOS part further down
# sets its own and uses the same helpers.
frames_compare=compare-android.py
frames_runs=("$work/py/android/"{20261103-143804-peerless-direct-r1,20261103-143548-peered-r1,changes-r1,frames-r1})
compare_frames() { # <output name> [more run dirs]: the four modes' runs compared; prints what the script wrote to stderr
  local to="$work/$1.md"
  shift
  { python3 -I "$root/scripts/$frames_compare" "$to" "${frames_runs[@]}" "$@" > /dev/null; } 2>&1
}
# Its run file has to show that its updates arrived as changes-only frames: a run under this mode's name whose rows
# measured full frames is refused, whether the line is missing or says so.
refused() { # <description> <words of the reason> <compare_frames arguments...>
  local description="$1" reason="$2" status=0 said
  shift 2
  said="$(compare_frames "$@")" || status=$?
  expect "$description: status" 1 "$status"
  contains "$description" "$reason" "$said"
}
refused "android frames: no frames line" "no 'frames: query 10:' line" frames-refused
frames_lines() { # <full frames among the 1000-document updates>: one line per query size, as the app writes them
  sed -i.bak '/^frames: /d' "$frames_run"
  awk -F, -v stray="$1" '$1 == "query" && $4 == "update" { n[$2]++ } END { for (size in n) {
    full = size == 1000 ? stray : 0
    printf "frames: query %s: full 1, changes 0 at the initial snapshot; %d update callbacks: full +%d, changes +%d\n", size, n[size], full, n[size] - full } }' \
    "${frames_run%-run.txt}-samples.csv" >> "$frames_run"
}
frames_lines 1
refused "android frames: an update arrived in full" "not every query 1000 update arrived as a changes-only frame" frames-refused
# The line's counts have to be the samples' as well as each other's: a line that counted no updates agrees with
# itself, and so does another run's.
frames_lines 0
frames_updates="$(awk -F, '$1 == "query" && $2 == 1000 && $4 == "update"' "${frames_run%-run.txt}-samples.csv" | wc -l | tr -d ' ')"
sed -i.bak -E '/^frames: query 1000:/s/; [0-9]+ update callbacks: full \+0, changes \+[0-9]+$/; 0 update callbacks: full +0, changes +0/' "$frames_run"
refused "android frames: a line that counted no updates" "counts 0 query 1000 update callbacks" frames-refused
contains "android frames: a line that counted no updates: the samples' count" "but its samples have $frames_updates, so the run file and the samples are not of the same callbacks" "$(compare_frames frames-refused || true)"
frames_lines 0
sed -i.bak -E "/^frames: query 1000:/s/; [0-9]+ update callbacks: full \\+0, changes \\+[0-9]+\$/; $((frames_updates + 1)) update callbacks: full +0, changes +$((frames_updates + 1))/" "$frames_run"
refused "android frames: a line that counted one update more" "counts $((frames_updates + 1)) query 1000 update callbacks" frames-refused
# One line a size: with two, nothing says which listener the samples are of.
frames_lines 0
frames_again="$(grep '^frames: query 1000:' "$frames_run")" # not straight into the file: GNU grep won't read its own output
echo "$frames_again" >> "$frames_run"
refused "android frames: two lines for one size" "2 'frames: query 1000:' lines in its run file" frames-refused
# A line that counts nothing shows nothing.
frames_lines 0
sed -i.bak -E '/^frames: query 1000:/s/; [0-9]+ update callbacks: .*$//' "$frames_run"
refused "android frames: a line without its counts" "not every query 1000 update arrived as a changes-only frame (frames: query 1000: full 1, changes 0 at the initial snapshot)" frames-refused
# A run of this mode that failed is refused even when its lines read well: the app writes an update's sample before
# it checks the result the callback rebuilt, so the failed callback is among the samples. One outcome line, too.
frames_lines 0
sed -i.bak 's/^outcome: completed$/outcome: failed/' "$frames_run"
refused "android frames: a failed run whose lines read well" "a peerless-changes run whose run file does not say 'outcome: completed' (outcome: failed)" frames-refused
sed -i.bak 's/^outcome: failed$/outcome: completed/' "$frames_run"
echo "outcome: failed" >> "$frames_run"
refused "android frames: two outcomes" "does not say 'outcome: completed' (outcome: completed, outcome: failed)" frames-refused
sed -i.bak '$d' "$frames_run"
expect "android frames: the run file's outcome is back" "outcome: completed" "$(grep '^outcome: ' "$frames_run")"
frames_lines 0
echo "verifyChanges: same as the full frames (4 snapshots, 3 compared)" >> "$frames_run"
compare_frames frames-android > /dev/null || fail "compare-android.py failed with peerless-changes"
frames="$(cat "$work/frames-android.md")"
contains "android frames column" "| docs | kind | peered | peered-changes | peerless-direct | peerless-changes | peered ÷ direct | peered-changes ÷ direct | peered-changes ÷ peerless-changes |" "$frames"
contains "android frames caption" "For peerless-changes, *Encode* also covers the SDK working out the snapshot's change list" "$frames"
contains "android frames: its own check is shown" "; changes-only frames: same as the full frames (4 snapshots, 3 compared) |" "$frames"
lacks "android frames: no bulk rows without the bulk phase" "(bulk)" "$frames"
lacks "android frames: no bulk cadence without the bulk phase" "In the bulk phase" "$frames"
lacks "android frames: no mean section without the bulk phase" "## Bulk changes" "$frames"
contains "android frames caption: the back-off" "After a snapshot whose change list was large (for documents changed in place: more than half of its result changed), the next few are sent in full without asking Firestore what changed, whatever they hold" "$frames"
contains "android frames caption: what ends the back-off" "The first snapshot it does ask about whose list is not large ends that." "$frames"
lacks "android frames caption: a snapshot sent in full ends nothing" "until a snapshot changes little" "$frames"
contains "android frames caption: frame KB" "*frame KB* shows which was sent." "$frames"
lacks "android frames caption: no bulk rows to except" "except in a bulk row" "$frames"
lacks "android frames caption: not the rule before it" "three quarters" "$frames"
# The opt-in bulk phase's samples are rows of their own, after the usual ones, the smaller change first, and a commit
# straight after a settle point apart from the rest of its case, as an ordinary update is. Here they are a query
# update's row under the bulk phase's names (the phase's initial snapshot among them), with the settle points the
# app takes: after every quarter of a case's commits. The commits of a case are given three figures over and over, so
# the means can be checked by hand (a case of 12 has the mean of the three, and its commits after a settle the first),
# and no column can stand in for another: the CPU time is the wall time over a number that differs between modes,
# and the allocation and the encode time are numbers of their own.
encode_column=25 # where a sample has the shim's encode time: java_encode_us here, native_encode_us in an iOS run
bytes_column=28 # and its frame's length: frame_bytes in both
bulk_asked=" 1 3 6 11 " # which commits of the 1,000 case the shim asks about, from cold: the rest arrive in full
bulk_rows() { # <run dir> <mode> <times each case was repeated> <each case's three wall times, in microseconds>
              # <wall over CPU> <their allocations, in KB> [<their encode times, in microseconds>]
  local csv="$1/$2-samples.csv"
  awk -F, -v OFS=, -v n="$3" -v walls="$4" -v over="$5" -v allocs="$6" -v encodes="${7:-}" \
    -v column="$encode_column" -v mode="$2" -v bytes="$bytes_column" -v asked="$bulk_asked" '$1 == "query" && $2 == 1000 && $4 == "update" && !done {
    done = 1; $1 = "bulk"; $3 = 0; $4 = "initial"; print
    split(walls, wall, " "); split(allocs, alloc, " "); timed = split(encodes, encode, " ")
    for (seq = 1; seq <= 2 * n; seq++) {
      commit = seq <= n ? seq : seq - n; which = (commit - 1) % 3 + (seq <= n ? 1 : 4)
      $3 = seq; $4 = seq <= n ? "update-250" : "update-1000"
      $9 = wall[which]; $10 = wall[which] / over; $11 = alloc[which] * 1024
      if (timed) $column = encode[which]
      if (mode == "peerless-changes") $bytes = seq <= n ? 183332 : index(asked, " " commit " ") ? 733577 : 729480
      else if (mode ~ /^peerless/) $bytes = 729471
      print } }' "$csv" > "$csv.bulk"
  cat "$csv.bulk" >> "$csv"; rm "$csv.bulk"
  awk -F, -v OFS=, -v n="$3" 'NR == 2 { $1 = "bulk"; $2 = 1000; $3 = "before-listen"; print; $3 = "after-initial"; print
    every = int(n / 4) > 1 ? int(n / 4) : 1
    for (seq = 1; seq <= 2 * n; seq++) if (((seq - 1) % n + 1) % every == 0 || seq % n == 0) { $3 = "after-update-" seq; print }
    $3 = "after-remove"; print }' "$1/$2-settled.csv" > "$1/$2-settled.csv.bulk"
  cat "$1/$2-settled.csv.bulk" >> "$1/$2-settled.csv"; rm "$1/$2-settled.csv.bulk"
  echo "bulkUpdates: $3 per case; one commit changes 250 then 1000 of 1000 documents" >> "$1/$2-run.txt"
  # What the app says of each callback. bulk_lines writes the ones of peerless-changes.
  local seq changed how
  case "$2" in peered-changes) how="CHANGED DocumentChanges" ;; peerless-direct | peerless) how="full frame; 729471 bytes" ;; *) return ;; esac
  for ((seq = 1; seq <= 2 * $3; seq++)); do
    changed=$((seq <= $3 ? 250 : 1000))
    echo "bulk: update-$changed $seq: $changed of 1000 documents changed in the callback; ${how/CHANGED/$changed}" >> "$1/$2-run.txt"
  done
}
without_bulk() { # <run dir> <mode>: takes the phase out again
  sed -i.bak '/^bulk,/d' "$1/$2-samples.csv"
  sed -i.bak '/^bulk,/d' "$1/$2-settled.csv"
  sed -i.bak '/^bulk/d' "$1/$2-run.txt"
}
expect "bulk rows: the columns they set" "wall_us,thread_cpu_us,alloc_bytes,java_encode_us,frame_bytes" \
  "$(head -1 "$work/py/android/frames-r1/peerless-changes-samples.csv" | cut -d, -f9,10,11,25,28)"
# A line per bulk callback, as the app writes them, with 12 commits a case: the first commit that changes everything is
# asked about and sent as a changes-only frame, and the shim then backs off, for longer each time it asks and the list
# is large again, so the case is both kinds of frame.
bulk_lines() { # [a sed script over the 24 lines, to spoil them]
  sed -i.bak '/^bulk: /d' "$frames_run"
  { for seq in {1..12}; do
      echo "bulk: update-250 $seq: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes"
    done
    for commit in {1..12}; do
      case "$bulk_asked" in
        *" $commit "*) echo "bulk: update-1000 $((12 + commit)): 1000 of 1000 documents changed in the callback; changes-only frame listing 1000 changes; 733577 bytes" ;;
        *) echo "bulk: update-1000 $((12 + commit)): 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes" ;;
      esac
    done
  } | sed "${1:-}" >> "$frames_run"
}
bulk_rows "$work/py/android/frames-r1" peerless-changes 12 "3000 4000 8000 10000 12000 38000" 2 "7 9 20 100 60 80" "1000 2000 3000 9000 4000 6000"
bulk_rows "$work/py/android/changes-r1" peered-changes 12 "1000 2000 6000 30000 40000 80000" 4 "10 20 30 400 500 600"
# Every bulk sample of this mode needs the line that says which kind of frame it measured, and every line its sample.
refused "android bulk: no bulk lines" "no 'bulk:' line for the bulk sample update-250 1" bulk-refused
bulk_lines 14d
refused "android bulk: a callback without its line" "no 'bulk:' line for the bulk sample update-1000 14" bulk-refused
bulk_lines '13s/update-1000 13/update-250 13/'
refused "android bulk: a line under another case's name" "no 'bulk:' line for the bulk sample update-1000 13" bulk-refused
bulk_lines '24p'
refused "android bulk: two lines for one callback" "two 'bulk:' lines for update-1000 24" bulk-refused
bulk_lines
echo "bulk: update-1000 25: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes" >> "$frames_run"
refused "android bulk: a line without its callback" "'bulk:' lines with no sample (update-1000 25)" bulk-refused
# A failed run's lines. The app fails a run in which a commit arrived as the other kind of frame than the shim's rule
# sends, or not as one frame at all, and such a run's rows must not be counted as the rule's: a full frame the rule
# did not send names no reason, and the line of any callback that failed its run says so at its end, a changes-only
# frame the rule did not send among them.
not_read="neither a changes-only frame nor a full frame sent while backing off"
bulk_lines '14s/full frame (backing off)/2 full and 0 changes-only frames/'
refused "android bulk: a line that names no kind of frame" "$not_read (bulk: update-1000 14:" bulk-refused
bulk_lines '14s/full frame (backing off)/full frame/'
refused "android bulk: a full frame the rule did not send" "$not_read (bulk: update-1000 14: 1000 of 1000 documents changed in the callback; full frame; 729480 bytes)" bulk-refused
bulk_lines '14s/full frame (backing off); 729480 bytes/full frame/'
refused "android bulk: a full frame the rule did not send, without its size" "$not_read (bulk: update-1000 14: 1000 of 1000 documents changed in the callback; full frame)" bulk-refused
bulk_lines '14s/full frame (backing off); 729480 bytes/changes-only frame listing 1000 changes; 734232 bytes; failed the check/'
refused "android bulk: a changes-only frame the rule did not send" "$not_read (bulk: update-1000 14: 1000 of 1000 documents changed in the callback; changes-only frame listing 1000 changes; 734232 bytes; failed the check)" bulk-refused
bulk_lines '16s/$/; failed the check/'
refused "android bulk: a full frame of a callback that failed its run" "$not_read (bulk: update-1000 16:" bulk-refused
bulk_lines '2s/; 183332 bytes$/; failed the check/'
refused "android bulk: a failed callback's line without its size" "$not_read (bulk: update-250 2:" bulk-refused
# Lines from before the back-off, when a full frame was a fallback after asking, and from the first runs with it,
# which said of a full frame what no run can see.
bulk_lines '14s/(backing off)/(fallback)/'
refused "android bulk: a line from before the back-off" "$not_read (bulk: update-1000 14:" bulk-refused
bulk_lines '14s/(backing off)/(not asked: backed off)/'
refused "android bulk: a line that says the shim did not ask" "$not_read (bulk: update-1000 14:" bulk-refused
# Every callback has to have arrived as the shims' rule sends it, by the comparison's own statement of the rule: a frame
# of the wrong kind under words that read well, a list too long for one frame where it isn't, and a list of another
# length than what changed.
bulk_lines '14s/full frame (backing off); 729480 bytes/changes-only frame listing 1000 changes; 733577 bytes/'
refused "android bulk: not the frame the rule sends while backing off" "the bulk callback update-1000 14 arrived as a changes-only frame listing 1000 changes, where the rule for changes-only frames gives 'full frame, backing off' for a snapshot in which 1000 of 1000 documents changed" bulk-refused
bulk_lines '15s/changes-only frame listing 1000 changes; 733577 bytes/full frame (backing off); 729480 bytes/'
refused "android bulk: not the frame the rule sends when it asks" "the bulk callback update-1000 15 arrived as a full frame (backing off), where the rule for changes-only frames gives 'changes-only frame'" bulk-refused
bulk_lines '13s/changes-only frame listing 1000 changes; 733577 bytes/full frame (too many changes to list); 729480 bytes/'
refused "android bulk: a list that is not too long" "the bulk callback update-1000 13 arrived as a full frame (too many changes to list), where" bulk-refused
bulk_lines '2s/listing 250 changes/listing 249 changes/'
refused "android bulk: a list of another length" "the bulk callback update-250 2 arrived as a changes-only frame listing 249 changes, where" bulk-refused
bulk_lines "s/733577/733578/"
refused "android bulk: samples of another frame" "the bulk 1000 sample update-1000 13 is of a frame of 733577 bytes, where its run file says 733578" bulk-refused
bulk_lines
compare_frames bulk-android > /dev/null || fail "compare-android.py failed with bulk rows"
bulk="$(cat "$work/bulk-android.md")"
contains "android bulk caption" "In the bulk rows one commit changed that many of the query's 1,000 documents at once" "$bulk"
contains "android bulk caption: modified in place" "say nothing about documents added, removed or moved" "$bulk"
contains "android bulk caption: a row of both kinds" "A peerless-changes bulk row can hold both kinds of frame, so its median (and its *frame KB*) is of whichever kind the callback in the middle was; the last section tells the kinds apart." "$bulk"
contains "android bulk caption: frame KB" "*frame KB* shows which was sent, except in a bulk row, which can hold both kinds." "$bulk"
contains "android bulk cadence" "In the bulk phase: after every 3 commits of a case and after its last." "$bulk"
expect "android bulk rows, smaller change first, after a settle apart" \
  "| 1000 (bulk) | initial |,| 1000 (bulk) | update-250 |,| 1000 (bulk) | update-250, after a settle |,| 1000 (bulk) | update-1000 |,| 1000 (bulk) | update-1000, after a settle |" \
  "$(awk '/^## Wall time/ { on = 1 } /^## Main-thread CPU/ { on = 0 } on && /\(bulk\)/' "$work/bulk-android.md" | cut -d'|' -f1-3 | sed 's/$/|/' | paste -sd, -)"
expect "android bulk rows come last" "| 1000 (bulk) | update-1000, after a settle |" \
  "$(awk '/^## Wall time/ { on = 1 } /^## Main-thread CPU/ { on = 0 } on && /^\| [0-9]/' "$work/bulk-android.md" | tail -1 | cut -d'|' -f1-3 | sed 's/$/|/')"
contains "android bulk rows where the time goes" "| peerless-changes | 1000 (bulk) | update-250, after a settle |" "$bulk"
# The rows above are medians, and a case that is both kinds of frame has no one median. The last section gives each
# case's mean over all its commits (5 ms for 3, 4 and 8: the median is 4, and 6 without the commit after the settle),
# a column group per mode that ran the phase with how many callbacks the mean is over, and says how this mode's
# commits arrived. peered-changes: 3 ms, a quarter of it CPU, 20 KB; then 50 ms and 500 KB. peerless-changes: 5 ms,
# half of it CPU, 12 KB; then 20 ms and 80 KB.
mean_section() { awk '/^## Bulk changes: mean cost per commit/ { on = 1 } on' "$1"; } # <comparison>
means="$(mean_section "$work/bulk-android.md")"
expect "android bulk means: the last section" "## Bulk changes: mean cost per commit" "$(grep '^## ' "$work/bulk-android.md" | tail -1)"
contains "android bulk means: why means" "a median is what the callback in the middle cost" "$means"
contains "android bulk means: one slow callback" "*callbacks* is how many that is, and one slow callback among so few moves a mean as it would not move a median." "$means"
contains "android bulk means: the back-off" "the next few are sent in full without asking Firestore what changed, whatever they hold: one at first, then twice as many each time it happens again, up to 16. The first snapshot it does ask about whose list is not large ends that." "$means"
contains "android bulk means: the cases share a listener" "The cases ran in the order of the rows on one listener, 12 commits each (\`bulkUpdates\`), and the back-off carries from one case into the next. So the peerless-changes rows are not like for like" "$means"
contains "android bulk means: where the shim asks" "From cold, the shim asks about commits 1, 3, 6, 11 and 20 of a run in which each changes more than half, and about every 17th after that; a case that follows such a run starts already backed off." "$means"
contains "android bulk means: heading" "| docs | kind | peered-changes callbacks | peered-changes wall ms | peered-changes CPU ms | peered-changes alloc KB | peerless-changes callbacks | peerless-changes wall ms | peerless-changes CPU ms | peerless-changes alloc KB |" "$means"
contains "android bulk means: 250" "| 1000 (bulk) | update-250 | 12 | 3.00 | 0.75 | 20 | 12 | 5.00 | 2.50 | 12 |" "$means"
contains "android bulk means: 1000" "| 1000 (bulk) | update-1000 | 12 | 50.00 | 12.50 | 500 | 12 | 20.00 | 10.00 | 80 |" "$means"
lacks "android bulk means: no ratio without peerless-direct's bulk rows" "÷ direct (wall)" "$means"
# Each kind of frame has a row, and its callbacks straight after a settle point are counted and given apart. The
# 250 case: changes-only frames of 3 ms (after the settle), 4 and 8 ms, which took 1, 2 and 3 ms to encode. The
# 1,000 case: changes-only frames of 10 ms (after a settle; 9 ms to encode), 38, 38 and 12 ms (6, 6 and 4 ms), and full
# ones of 10 ms after a settle and 12 and 38 ms otherwise: the median of each kind, not of the case.
contains "android bulk frames: what a full frame is" "A full frame here is one the shim's rule sends while it is backing off. That it was sent without asking Firestore what changed is the rule, not something a run sees" "$means"
contains "android bulk frames: after a settle apart" "*wall ms* and *encode ms* are medians over the callbacks that did not come straight after a settle point, and the last two columns are medians over the ones that did." "$means"
contains "android bulk frames: heading" "| docs | kind | frame | callbacks | of them after a settle | wall ms | encode ms | wall ms, after a settle | encode ms, after a settle |" "$means"
contains "android bulk frames: one kind" "| 1000 (bulk) | update-250 | changes-only | 12 | 4 | 6.00 | 2.50 | 3.00 | 1.00 |" "$means"
contains "android bulk frames: one kind, none of the other" "| 1000 (bulk) | update-250 | full | 0 | 0 | – | – | – | – |" "$means"
contains "android bulk frames: both kinds, asked" "| 1000 (bulk) | update-1000 | changes-only | 4 | 1 | 38.00 | 6.00 | 10.00 | 9.00 |" "$means"
contains "android bulk frames: both kinds, backing off" "| 1000 (bulk) | update-1000 | full | 8 | 3 | 12.00 | 4.00 | 10.00 | 9.00 |" "$means"
# With peerless-direct's bulk rows as well, its column group and the ratio of the two Peerless means: 5 over 10 ms,
# and 20 over 8. Of wall time: a quarter of peerless-direct's is CPU and half of peerless-changes's, so the ratio of
# CPU times would be 1 and 5.
cp -R "$work/py/android/20261103-143804-peerless-direct-r1" "$work/py/android/direct-bulk-r1"
bulk_rows "$work/py/android/direct-bulk-r1" peerless-direct 12 "9000 10000 11000 7000 8000 9000" 4 "30 30 60 11 12 13" "5000 5000 5000 5000 5000 5000"
compare_frames bulk-direct-android "$work/py/android/direct-bulk-r1" > /dev/null || fail "compare-android.py failed with peerless-direct bulk rows"
means="$(mean_section "$work/bulk-direct-android.md")"
contains "android bulk ratio: heading" "| peerless-direct alloc KB | peerless-changes callbacks | peerless-changes wall ms | peerless-changes CPU ms | peerless-changes alloc KB | peerless-changes ÷ direct (wall) |" "$means"
contains "android bulk ratio: 250" "| 1000 (bulk) | update-250 | 12 | 3.00 | 0.75 | 20 | 12 | 10.00 | 2.50 | 40 | 12 | 5.00 | 2.50 | 12 | 0.5× |" "$means"
contains "android bulk ratio: 1000" "| 1000 (bulk) | update-1000 | 12 | 50.00 | 12.50 | 500 | 12 | 8.00 | 2.00 | 12 | 12 | 20.00 | 10.00 | 80 | 2.5× |" "$means"
contains "android bulk ratio: caption" "The last column is the peerless-changes mean wall time over peerless-direct's." "$means"
# A second run of the mode is pooled with the first: the means and the counts are over the callbacks of both.
mode_run "$work/py/android/20261103-143804-peerless-direct-r1" peerless-direct "$work/py/android/frames-r2" peerless-changes
( frames_run="$work/py/android/frames-r2/peerless-changes-run.txt"
  frames_lines 0
  echo "verifyChanges: same as the full frames (4 snapshots, 3 compared)" >> "$frames_run"
  bulk_lines )
bulk_rows "$work/py/android/frames-r2" peerless-changes 12 "5000 6000 13000 20000 30000 40000" 2 "1 2 3 4 5 9" "1000 1000 1000 2000 2000 2000"
compare_frames bulk-pooled-android "$work/py/android/direct-bulk-r1" "$work/py/android/frames-r2" > /dev/null || fail "compare-android.py failed with two peerless-changes bulk runs"
means="$(mean_section "$work/bulk-pooled-android.md")"
contains "android bulk pooled: from both runs" "from 6 runs." "$(cat "$work/bulk-pooled-android.md")"
contains "android bulk pooled means: 250" "| 12 | 10.00 | 2.50 | 40 | 24 | 6.50 | 3.25 | 7 | 0.65× |" "$means"
contains "android bulk pooled means: 1000" "| 12 | 8.00 | 2.00 | 12 | 24 | 25.00 | 12.50 | 43 | 3.1× |" "$means"
contains "android bulk pooled frames: one kind" "| 1000 (bulk) | update-250 | changes-only | 24 | 8 | 7.00 | 1.50 | 4.00 | 1.00 |" "$means"
contains "android bulk pooled frames: asked" "| 1000 (bulk) | update-1000 | changes-only | 8 | 2 | 38.00 | 3.00 | 15.00 | 5.50 |" "$means"
contains "android bulk pooled frames: backing off" "| 1000 (bulk) | update-1000 | full | 16 | 6 | 30.00 | 3.00 | 15.00 | 5.50 |" "$means"
rm -rf "$work/py/android/frames-r2"
# Without a peerless-changes run the section has the means and nothing about frames.
python3 -I "$root/scripts/compare-android.py" "$work/bulk-plain-android.md" "$work/py/android/"{direct-bulk-r1,changes-r1} > /dev/null ||
  fail "compare-android.py failed with bulk rows and no peerless-changes"
means="$(mean_section "$work/bulk-plain-android.md")"
contains "android bulk means without changes frames" "| 1000 (bulk) | update-250 | 12 | 3.00 | 0.75 | 20 | 12 | 10.00 | 2.50 | 40 |" "$means"
lacks "android bulk means without changes frames: no back-off" "without asking" "$means"
lacks "android bulk means without changes frames: no frame kinds" "changes-only" "$means"
lacks "android bulk means without changes frames: no shared listener" "one listener" "$means"
rm -rf "$work/py/android/direct-bulk-r1"
# Nor does a file that ends inside a row's last figure pass, whatever its phase: the row has every column.
cp -R "$work/py/android/20261103-143548-peered-r1" "$work/py/android/cut-r1"
printf %s "$(cat "$work/py/android/cut-r1/peered-samples.csv")" > "$work/py/android/cut-r1/cut"
mv "$work/py/android/cut-r1/cut" "$work/py/android/cut-r1/peered-samples.csv"
refused "android: samples cut off inside the last figure" "peered-samples.csv has a row that is not whole" cut-refused "$work/py/android/cut-r1"
rm -rf "$work/py/android/cut-r1"
# Every phase has to have all its samples and settle points, a run without bulk rows too. A failed run's last phase may
# stop where the run did, as the phases before it can still be compared.
phases_checked() { # <android|ios> <a peered run folder>
  local platform="$1" base="$2" copy="$work/py/$1/phases" file
  phases_copy() { rm -rf "$copy"; cp -R "$base" "$copy"; grep -q '^singleUpdates: ' "$copy/peered-run.txt" || echo "singleUpdates: 50" >> "$copy/peered-run.txt"; }
  phases_refused() { # <description> <words of the reason> <samples.csv or settled.csv> <sed script>
    phases_copy
    file="$copy/peered-$3"
    sed -i.bak "$4" "$file"
    cmp -s "$file" "$file.bak" && fail "$platform phases: $1: nothing to spoil"
    refused "$platform phases: $1" "$2" phases-refused "$copy"
  }
  phases_refused "samples cut off between two rows" "its samples in document 1 are not the initial snapshot's and then one of each of 50 updates (50 samples, up to update 49)" samples.csv '$d'
  phases_refused "samples cut off before a phase" "its samples in document 1 are not the initial snapshot's and then one of each of 50 updates (0 samples, up to update -1)" samples.csv '/^document,/d'
  phases_refused "a sample gone" "its samples in query 500 are not the initial snapshot's and then one of each of 20 updates (20 samples, up to update 20)" samples.csv '/^query,500,7,/d'
  phases_refused "settle points cut off between two rows" "its settle points in document 1 are not the ones the app takes there in 50 updates (without after-update-48, after-remove)" settled.csv '/^document,1,after-update-48,/,$d'
  phases_refused "settle points cut off before a phase" "its settle points in document 1 are not the ones the app takes there in 50 updates (without before-listen, after-initial, after-update-12, …)" settled.csv '/^document,/d'
  # A run that failed at its 31st update of one document: it settled after 24, and not again.
  phases_copy
  sed -i.bak 's/^outcome: completed$/outcome: failed/' "$copy/peered-run.txt"
  sed -i.bak -E '/^document,1,(3[1-9]|4[0-9]|50),/d' "$copy/peered-samples.csv"
  sed -i.bak '/^document,1,after-update-36,/,$d' "$copy/peered-settled.csv"
  compare_frames phases "$copy" > /dev/null || fail "compare-$platform.py refused a failed run for the phase it stopped in"
  sed -i.bak '/^document,1,after-update-24,/d' "$copy/peered-settled.csv"
  refused "$platform phases: a failed run without a settle point it reached" "in document 1 are not the ones the app takes there in 30 updates (without after-update-24)" phases-refused "$copy"
  phases_copy
  sed -i.bak 's/^outcome: completed$/outcome: failed/' "$copy/peered-run.txt"
  sed -i.bak '/^query,500,after-remove,/d' "$copy/peered-settled.csv"
  refused "$platform phases: a failed run without a settle point of a phase it finished" "in query 500 are not the ones the app takes there in 20 updates (without after-remove)" phases-refused "$copy"
  rm -rf "$copy"
}
phases_checked android "$work/py/android/20261103-143548-peered-r1"
# Runs that repeated the bulk cases a different number of times settled at different points, so they aren't pooled.
# (Nine commits a case: the app settles after every second one, and after the last.)
cp -R "$work/py/android/changes-r1" "$work/py/android/changes-r2"
shorter_bulk() { # <a peered-changes run dir>: with 9 commits a case in place of its 12
  without_bulk "$1" peered-changes
  bulk_rows "$1" peered-changes 9 "1000 2000 6000 30000 40000 80000" 4 "10 20 30 400 500 600"
}
shorter_bulk "$work/py/android/changes-r2"
refused "android bulk: runs of different lengths" "repeated each case a different number of times (bulkUpdates: 12, 9)" bulk-refused "$work/py/android/changes-r2"
rm -rf "$work/py/android/changes-r2"
# With fewer than eight commits a case the app settles after every one.
cp -R "$work/py/android/changes-r1" "$work/py/android/changes-short"
without_bulk "$work/py/android/changes-short" peered-changes
bulk_rows "$work/py/android/changes-short" peered-changes 3 "1000 2000 6000 30000 40000 80000" 4 "10 20 30 400 500 600"
python3 -I "$root/scripts/compare-android.py" "$work/bulk-short-android.md" "$work/py/android/changes-short" > /dev/null || fail "compare-android.py failed with three commits a case"
contains "android bulk cadence: every commit" "In the bulk phase: after every commit." "$(cat "$work/bulk-short-android.md")"
rm -rf "$work/py/android/changes-short"
# In every mode the samples have to be of all the callbacks the run file has a line for, and those of every case as
# often as the run says it repeated it: a samples file cut short would pass for a run of fewer callbacks. And each has
# to be of a frame as long as its line says.
bulk_samples_refused() { # <android|ios> <run folder/mode>...
  local platform="$1" bulk_run bulk_mode
  shift
  for bulk_run in "$@"; do
    bulk_mode="${bulk_run#*/}"
    spoiled() { # <description> <words of the reason> <samples.csv, settled.csv or run.txt> <sed script> [more sed options]
      local copy="$work/py/$platform/spoiled"
      rm -rf "$copy"
      cp -R "$work/py/$platform/${bulk_run%/*}" "$copy"
      sed -i.bak "${@:4}" "$copy/$bulk_mode-$3"
      cmp -s "$copy/$bulk_mode-$3" "$copy/$bulk_mode-$3.bak" && fail "$platform bulk, $bulk_mode: $1: nothing to spoil"
      refused "$platform bulk, $bulk_mode: $1" "$2" bulk-refused "$copy"
      rm -rf "$copy"
    }
    spoiled "samples cut short" "has 24 'bulk:' lines and its samples have 22 bulk updates, which are not of the same callbacks (update-1000 23, update-1000 24)" samples.csv '/^bulk,1000,2[34],/d'
    spoiled "samples cut off before the first bulk one" "has 24 'bulk:' lines and its samples have 0 bulk updates, which are not of the same callbacks (update-250 1, " samples.csv '/^bulk,/d'
    spoiled "samples cut off inside a row" "$bulk_mode-samples.csv has a row that is not whole" samples.csv '$s/^\(bulk,1000,24,update-1000\),.*/\1/'
    spoiled "settle points cut off inside a row" "$bulk_mode-settled.csv has a row that is not whole" settled.csv '$s/,[^,]*$//'
    spoiled "settle points cut off between two rows" "its settle points in bulk 1000 are not the ones the app takes there in 24 updates (without after-update-18, after-update-21, after-update-24, …)" settled.csv '/^bulk,1000,after-update-18,/,$d'
    spoiled "the last settle point gone" "not the ones the app takes there in 24 updates (without after-remove)" settled.csv '$d'
    spoiled "a settle point gone" "not the ones the app takes there in 24 updates (without after-update-6)" settled.csv '/^bulk,1000,after-update-6,/d'
    spoiled "a settle point more" "not the ones the app takes there in 24 updates (also after-update-7)" settled.csv '/^bulk,1000,after-update-6,/{p;s/-6,/-7,/;}'
    spoiled "a settle point twice" "not the ones the app takes there in 24 updates (some twice, or in another order)" settled.csv '/^bulk,1000,after-update-6,/p'
    spoiled "no settle points at all" "are not the ones the app takes there" settled.csv '1!d'
    spoiled "a sample twice" "has 24 'bulk:' lines and its samples have 25 bulk updates, which are not of the same callbacks (update-1000 24)" samples.csv '/^bulk,1000,24,/p'
    spoiled "a sample under another case" "are not of the same callbacks (update-1000 13, update-250 13)" samples.csv '/^bulk,1000,13,/s/update-1000/update-250/'
    spoiled "a callback without its line" "has 23 'bulk:' lines and its samples have 24 bulk updates, which are not of the same callbacks (update-250 2)" run.txt '/^bulk: update-250 2:/d'
    spoiled "fewer than it says" "it repeated each bulk case 13 times (bulkUpdates: 13 per case; one commit changes 250 then 1000 of 1000 documents), but it has 12 of update-1000, 12 of update-250" run.txt 's/^bulkUpdates: 12 /bulkUpdates: 13 /'
    spoiled "a case that is missing" "but it has 12 of update-1000, 12 of update-250" run.txt 's/250 then 1000 of/250 then 750 then 1000 of/'
    spoiled "no count of its commits" "no 'bulkUpdates:' line" run.txt '/^bulkUpdates: /d'
    spoiled "lines out of order" "its 'bulk:' lines are not one run's callbacks in order" run.txt -e '/^bulk: update-250 1:/{h;d;}' -e '/^bulk: update-250 2:/{G;}'
    [ "$bulk_mode" = peered-changes ] ||
      spoiled "a sample of another frame" "the bulk 1000 sample update-1000 14 is of a frame of 729471 bytes, where its run file says 183332" run.txt '/^bulk: update-1000 14:/s/729471/183332/'
    [ "$bulk_mode" = peered-changes ] ||
      spoiled "a sample of a frame its line doesn't have" "the bulk 1000 sample update-1000 14 is of a frame of 729471 bytes, where its run file says none" run.txt '/^bulk: update-1000 14:/s/; 729471 bytes//'
  done
}
cp -R "$work/py/android/20261103-143804-peerless-direct-r1" "$work/py/android/direct-bulk-r1"
bulk_rows "$work/py/android/direct-bulk-r1" peerless-direct 12 "9000 10000 11000 7000 8000 9000" 4 "30 30 60 11 12 13" "5000 5000 5000 5000 5000 5000"
bulk_samples_refused android changes-r1/peered-changes direct-bulk-r1/peerless-direct
rm -rf "$work/py/android/direct-bulk-r1"
# The app writes a bulk callback's sample before it checks the callback, in every mode, so a run that failed there
# has the failed callback among its samples. A run with bulk rows that did not complete is refused whatever its mode:
# one that says it failed (its folder is the pending/ one the launcher leaves), and one cut short before it said.
cp -R "$work/py/android/changes-r1" "$work/py/android/changes-failed"
sed -i.bak 's/^outcome: completed$/outcome: failed/' "$work/py/android/changes-failed/peered-changes-run.txt"
echo "bulk: update-250 2: 124 of 1000 documents changed in the callback; 124 DocumentChanges; failed the check" >> "$work/py/android/changes-failed/peered-changes-run.txt"
refused "android bulk: a failed peered-changes run" "a run with bulk rows whose run file does not say 'outcome: completed' (outcome: failed)" bulk-refused "$work/py/android/changes-failed"
rm -rf "$work/py/android/changes-failed"
cp -R "$work/py/android/20261103-143804-peerless-direct-r1" "$work/py/android/direct-cut-short"
bulk_rows "$work/py/android/direct-cut-short" peerless-direct 12 "9000 10000 11000 7000 8000 9000" 4 "30 30 60 11 12 13" "5000 5000 5000 5000 5000 5000"
sed -i.bak '/^outcome: /d' "$work/py/android/direct-cut-short/peerless-direct-run.txt"
refused "android bulk: a peerless-direct run cut short" "a run with bulk rows whose run file does not say 'outcome: completed' (no outcome line)" bulk-refused "$work/py/android/direct-cut-short"
rm -rf "$work/py/android/direct-cut-short"
cp -R "$work/py/android/frames-r1" "$work/py/android/frames-failed"
sed -i.bak 's/^outcome: completed$/outcome: failed/' "$work/py/android/frames-failed/peerless-changes-run.txt"
refused "android bulk: a failed peerless-changes run whose lines read well" "a run with bulk rows whose run file does not say 'outcome: completed' (outcome: failed)" bulk-refused "$work/py/android/frames-failed"
rm -rf "$work/py/android/frames-failed"
# A run without the bulk phase is still listed with the outcome it had, as before.
cp -R "$work/py/android/20261103-143548-peered-r1" "$work/py/android/peered-failed"
sed -i.bak 's/^outcome: completed$/outcome: failed/' "$work/py/android/peered-failed/peered-run.txt"
compare_frames outcome-android "$work/py/android/peered-failed" > /dev/null || fail "compare-android.py refused a failed run without bulk rows"
contains "android: a failed run without bulk rows keeps its outcome in the table" "| peered-failed | peered | failed |" "$(cat "$work/outcome-android.md")"
rm -rf "$work/py/android/peered-failed"
python3 -I "$root/scripts/summarize-benchmark.py" "$work/py/android/frames-r1" > /dev/null || fail "summarize-benchmark.py failed with bulk rows"
contains "summary bulk rows" "| bulk | 1000 | update-250 | 12 |" "$(cat "$work/py/android/frames-r1/summary.md")"
# --- the same for iOS ----------------------------------------------------------------------------------------------
# compare-ios.py makes the checks compare-android.py makes, with the same code (scripts/frames_proof.py), so what
# follows is the Android part above again with iOS run folders: the same refusals in the same words, and the same
# tables with this platform's names (peerless for peerless-direct, KiB, native_encode_us for the encode time).
mode_run "$work/py/ios/20261103-155704-peerless-r1" peerless "$work/py/ios/frames-r1" peerless-changes
frames_run="$work/py/ios/frames-r1/peerless-changes-run.txt"
frames_compare=compare-ios.py
frames_runs=("$work/py/ios/"{20261103-155704-peerless-r1,20261103-155839-peered-r2,changes-r1,frames-r1})
encode_column=24
refused "ios frames: no frames line" "no 'frames: query 10:' line" frames-refused
frames_lines 1
refused "ios frames: an update arrived in full" "not every query 1000 update arrived as a changes-only frame" frames-refused
frames_lines 0
frames_updates="$(awk -F, '$1 == "query" && $2 == 1000 && $4 == "update"' "${frames_run%-run.txt}-samples.csv" | wc -l | tr -d ' ')"
sed -i.bak -E '/^frames: query 1000:/s/; [0-9]+ update callbacks: full \+0, changes \+[0-9]+$/; 0 update callbacks: full +0, changes +0/' "$frames_run"
refused "ios frames: a line that counted no updates" "counts 0 query 1000 update callbacks" frames-refused
contains "ios frames: a line that counted no updates: the samples' count" "but its samples have $frames_updates, so the run file and the samples are not of the same callbacks" "$(compare_frames frames-refused || true)"
frames_lines 0
sed -i.bak -E "/^frames: query 1000:/s/; [0-9]+ update callbacks: full \\+0, changes \\+[0-9]+\$/; $((frames_updates + 1)) update callbacks: full +0, changes +$((frames_updates + 1))/" "$frames_run"
refused "ios frames: a line that counted one update more" "counts $((frames_updates + 1)) query 1000 update callbacks" frames-refused
frames_lines 0
frames_again="$(grep '^frames: query 1000:' "$frames_run")" # not straight into the file: GNU grep won't read its own output
echo "$frames_again" >> "$frames_run"
refused "ios frames: two lines for one size" "2 'frames: query 1000:' lines in its run file" frames-refused
frames_lines 0
sed -i.bak -E '/^frames: query 1000:/s/; [0-9]+ update callbacks: .*$//' "$frames_run"
refused "ios frames: a line without its counts" "not every query 1000 update arrived as a changes-only frame (frames: query 1000: full 1, changes 0 at the initial snapshot)" frames-refused
frames_lines 0
sed -i.bak 's/^outcome: completed$/outcome: failed/' "$frames_run"
refused "ios frames: a failed run whose lines read well" "a peerless-changes run whose run file does not say 'outcome: completed' (outcome: failed)" frames-refused
sed -i.bak 's/^outcome: failed$/outcome: completed/' "$frames_run"
echo "outcome: failed" >> "$frames_run"
refused "ios frames: two outcomes" "does not say 'outcome: completed' (outcome: completed, outcome: failed)" frames-refused
sed -i.bak '$d' "$frames_run"
expect "ios frames: the run file's outcome is back" "outcome: completed" "$(grep '^outcome: ' "$frames_run")"
frames_lines 0
echo "verifyChanges: same as the full frames (4 snapshots, 3 compared)" >> "$frames_run"
compare_frames frames-ios > /dev/null || fail "compare-ios.py failed with peerless-changes"
frames="$(cat "$work/frames-ios.md")"
contains "ios frames column" "| docs | kind | peered | peered-changes | peerless | peerless-changes | peered ÷ peerless | peered-changes ÷ peerless | peered-changes ÷ peerless-changes |" "$frames"
contains "ios frames caption" "For peerless-changes, *Encode* also covers the SDK working out the snapshot's change list" "$frames"
contains "ios frames: its own check is shown" "| identical (11 documents, 465 values); changes-only frames: same as the full frames (4 snapshots, 3 compared) |" "$frames"
lacks "ios frames: no bulk rows without the bulk phase" "(bulk)" "$frames"
lacks "ios frames: no bulk cadence without the bulk phase" "In the bulk phase" "$frames"
lacks "ios frames: no mean section without the bulk phase" "## Bulk changes" "$frames"
contains "ios frames caption: the back-off" "After a snapshot whose change list was large (for documents changed in place: more than half of its result changed), the next few are sent in full without asking Firestore what changed, whatever they hold" "$frames"
contains "ios frames caption: what ends the back-off" "The first snapshot it does ask about whose list is not large ends that." "$frames"
contains "ios frames caption: its document rows" "Its document-listener rows do the same work as peerless." "$frames"
lacks "ios frames caption: a snapshot sent in full ends nothing" "until a snapshot changes little" "$frames"
contains "ios frames caption: frame KiB" "*frame KiB* shows which was sent." "$frames"
lacks "ios frames caption: no bulk rows to except" "except in a bulk row" "$frames"
lacks "ios frames caption: not the rule before it" "three quarters" "$frames"
# With two Peerless modes the rows of where the time goes say whose they are (a comparison without peerless-changes
# has no such column: the published ones, below, would not regenerate with it).
contains "ios frames: where the time goes names the mode" "| mode | docs | kind | frame KiB | encode ms | encode CPU ms | of which snapshot.data ms | ObjC→.NET ms | .NET ms | end-to-end ms |" "$frames"
contains "ios frames: where the time goes, peerless" "| peerless | 1000 | update |" "$frames"
contains "ios frames: where the time goes, peerless-changes" "| peerless-changes | 1000 | update |" "$frames"
# The bulk rows, built as for Android. The encode time is this platform's column.
expect "ios bulk rows: the columns they set" "wall_us,thread_cpu_us,alloc_bytes,native_encode_us,frame_bytes" \
  "$(head -1 "$work/py/ios/frames-r1/peerless-changes-samples.csv" | cut -d, -f9,10,11,24,28)"
bulk_rows "$work/py/ios/frames-r1" peerless-changes 12 "3000 4000 8000 10000 12000 38000" 2 "7 9 20 100 60 80" "1000 2000 3000 9000 4000 6000"
bulk_rows "$work/py/ios/changes-r1" peered-changes 12 "1000 2000 6000 30000 40000 80000" 4 "10 20 30 400 500 600"
refused "ios bulk: no bulk lines" "no 'bulk:' line for the bulk sample update-250 1" bulk-refused
bulk_lines 14d
refused "ios bulk: a callback without its line" "no 'bulk:' line for the bulk sample update-1000 14" bulk-refused
bulk_lines '13s/update-1000 13/update-250 13/'
refused "ios bulk: a line under another case's name" "no 'bulk:' line for the bulk sample update-1000 13" bulk-refused
bulk_lines '24p'
refused "ios bulk: two lines for one callback" "two 'bulk:' lines for update-1000 24" bulk-refused
bulk_lines
echo "bulk: update-1000 25: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes" >> "$frames_run"
refused "ios bulk: a line without its callback" "'bulk:' lines with no sample (update-1000 25)" bulk-refused
bulk_lines '14s/full frame (backing off)/2 full and 0 changes-only frames/'
refused "ios bulk: a line that names no kind of frame" "$not_read (bulk: update-1000 14:" bulk-refused
bulk_lines '14s/full frame (backing off)/full frame/'
refused "ios bulk: a full frame the rule did not send" "$not_read (bulk: update-1000 14: 1000 of 1000 documents changed in the callback; full frame; 729480 bytes)" bulk-refused
bulk_lines '14s/full frame (backing off); 729480 bytes/full frame/'
refused "ios bulk: a full frame the rule did not send, without its size" "$not_read (bulk: update-1000 14: 1000 of 1000 documents changed in the callback; full frame)" bulk-refused
bulk_lines '14s/full frame (backing off); 729480 bytes/changes-only frame listing 1000 changes; 734232 bytes; failed the check/'
refused "ios bulk: a changes-only frame the rule did not send" "$not_read (bulk: update-1000 14: 1000 of 1000 documents changed in the callback; changes-only frame listing 1000 changes; 734232 bytes; failed the check)" bulk-refused
bulk_lines '16s/$/; failed the check/'
refused "ios bulk: a full frame of a callback that failed its run" "$not_read (bulk: update-1000 16:" bulk-refused
bulk_lines '2s/; 183332 bytes$/; failed the check/'
refused "ios bulk: a failed callback's line without its size" "$not_read (bulk: update-250 2:" bulk-refused
bulk_lines '14s/(backing off)/(fallback)/'
refused "ios bulk: a line from before the back-off" "$not_read (bulk: update-1000 14:" bulk-refused
bulk_lines '14s/(backing off)/(not asked: backed off)/'
refused "ios bulk: a line that says the shim did not ask" "$not_read (bulk: update-1000 14:" bulk-refused
# Every callback has to have arrived as the shims' rule sends it, by the comparison's own statement of the rule: a frame
# of the wrong kind under words that read well, a list too long for one frame where it isn't, and a list of another
# length than what changed.
bulk_lines '14s/full frame (backing off); 729480 bytes/changes-only frame listing 1000 changes; 733577 bytes/'
refused "ios bulk: not the frame the rule sends while backing off" "the bulk callback update-1000 14 arrived as a changes-only frame listing 1000 changes, where the rule for changes-only frames gives 'full frame, backing off' for a snapshot in which 1000 of 1000 documents changed" bulk-refused
bulk_lines '15s/changes-only frame listing 1000 changes; 733577 bytes/full frame (backing off); 729480 bytes/'
refused "ios bulk: not the frame the rule sends when it asks" "the bulk callback update-1000 15 arrived as a full frame (backing off), where the rule for changes-only frames gives 'changes-only frame'" bulk-refused
bulk_lines '13s/changes-only frame listing 1000 changes; 733577 bytes/full frame (too many changes to list); 729480 bytes/'
refused "ios bulk: a list that is not too long" "the bulk callback update-1000 13 arrived as a full frame (too many changes to list), where" bulk-refused
bulk_lines '2s/listing 250 changes/listing 249 changes/'
refused "ios bulk: a list of another length" "the bulk callback update-250 2 arrived as a changes-only frame listing 249 changes, where" bulk-refused
bulk_lines "s/733577/733578/"
refused "ios bulk: samples of another frame" "the bulk 1000 sample update-1000 13 is of a frame of 733577 bytes, where its run file says 733578" bulk-refused
bulk_lines
compare_frames bulk-ios > /dev/null || fail "compare-ios.py failed with bulk rows"
bulk="$(cat "$work/bulk-ios.md")"
contains "ios bulk caption" "In the bulk rows one commit changed that many of the query's 1,000 documents at once" "$bulk"
contains "ios bulk caption: modified in place" "say nothing about documents added, removed or moved" "$bulk"
contains "ios bulk caption: a row of both kinds" "A peerless-changes bulk row can hold both kinds of frame, so its median (and its *frame KiB*) is of whichever kind the callback in the middle was; the last section tells the kinds apart." "$bulk"
contains "ios bulk caption: frame KiB" "*frame KiB* shows which was sent, except in a bulk row, which can hold both kinds." "$bulk"
contains "ios bulk cadence" "In the bulk phase a settle point comes after every 3 commits of a case and after its last." "$bulk"
expect "ios bulk rows, smaller change first, after a settle apart" \
  "| 1000 (bulk) | initial |,| 1000 (bulk) | update-250 |,| 1000 (bulk) | update-250, after a settle |,| 1000 (bulk) | update-1000 |,| 1000 (bulk) | update-1000, after a settle |" \
  "$(awk '/^## Wall time/ { on = 1 } /^## Main-queue CPU/ { on = 0 } on && /\(bulk\)/' "$work/bulk-ios.md" | cut -d'|' -f1-3 | sed 's/$/|/' | paste -sd, -)"
expect "ios bulk rows come last" "| 1000 (bulk) | update-1000, after a settle |" \
  "$(awk '/^## Wall time/ { on = 1 } /^## Main-queue CPU/ { on = 0 } on && /^\| [0-9]/' "$work/bulk-ios.md" | tail -1 | cut -d'|' -f1-3 | sed 's/$/|/')"
# The rows that were there without the phase keep their order: the initial snapshot, the updates, the updates after a
# settle point, a size at a time, the query phase before the single document's.
expect "ios rows before the bulk ones" \
  "| 10 | initial |,| 10 | update |,| 10 | update, after a settle |,| 100 | initial |,| 100 | update |,| 100 | update, after a settle |,| 500 | initial |,| 500 | update |,| 500 | update, after a settle |,| 1000 | initial |,| 1000 | update |,| 1000 | update, after a settle |,| 1 (doc) | initial |,| 1 (doc) | update |,| 1 (doc) | update, after a settle |" \
  "$(awk '/^## Wall time/ { on = 1 } /^## Main-queue CPU/ { on = 0 } on && /^\| [0-9]/ && !/\(bulk\)/' "$work/bulk-ios.md" | cut -d'|' -f1-3 | sed 's/$/|/' | paste -sd, -)"
contains "ios bulk rows where the time goes" "| peerless-changes | 1000 (bulk) | update-250, after a settle |" "$bulk"
# The settled-peers table stays the query and single-document phases'.
lacks "ios bulk: no bulk rows among the settled peers" "(bulk)" "$(awk '/^## Settled peers/ { on = 1 } /^## Peerless: where/ { on = 0 } on' "$work/bulk-ios.md")"
# The means and the kinds of frame, from the same figures as Android's (the encode times are native_encode_us here).
means="$(mean_section "$work/bulk-ios.md")"
expect "ios bulk means: the last section" "## Bulk changes: mean cost per commit" "$(grep '^## ' "$work/bulk-ios.md" | tail -1)"
contains "ios bulk means: why means" "a median is what the callback in the middle cost" "$means"
contains "ios bulk means: one slow callback" "*callbacks* is how many that is, and one slow callback among so few moves a mean as it would not move a median." "$means"
contains "ios bulk means: the back-off" "the next few are sent in full without asking Firestore what changed, whatever they hold: one at first, then twice as many each time it happens again, up to 16. The first snapshot it does ask about whose list is not large ends that." "$means"
contains "ios bulk means: the cases share a listener" "The cases ran in the order of the rows on one listener, 12 commits each (\`bulkUpdates\`), and the back-off carries from one case into the next. So the peerless-changes rows are not like for like" "$means"
contains "ios bulk means: where the shim asks" "From cold, the shim asks about commits 1, 3, 6, 11 and 20 of a run in which each changes more than half, and about every 17th after that; a case that follows such a run starts already backed off." "$means"
contains "ios bulk means: heading" "| docs | kind | peered-changes callbacks | peered-changes wall ms | peered-changes CPU ms | peered-changes alloc KiB | peerless-changes callbacks | peerless-changes wall ms | peerless-changes CPU ms | peerless-changes alloc KiB |" "$means"
contains "ios bulk means: 250" "| 1000 (bulk) | update-250 | 12 | 3.00 | 0.75 | 20 | 12 | 5.00 | 2.50 | 12 |" "$means"
contains "ios bulk means: 1000" "| 1000 (bulk) | update-1000 | 12 | 50.00 | 12.50 | 500 | 12 | 20.00 | 10.00 | 80 |" "$means"
lacks "ios bulk means: no ratio without peerless's bulk rows" "÷ peerless (wall)" "$means"
contains "ios bulk frames: what a full frame is" "A full frame here is one the shim's rule sends while it is backing off. That it was sent without asking Firestore what changed is the rule, not something a run sees" "$means"
contains "ios bulk frames: where asking shows" "*encode ms* (the Objective-C side, and the SDK's change list when the shim asks for it) is where asking shows." "$means"
contains "ios bulk frames: after a settle apart" "*wall ms* and *encode ms* are medians over the callbacks that did not come straight after a settle point, and the last two columns are medians over the ones that did." "$means"
contains "ios bulk frames: heading" "| docs | kind | frame | callbacks | of them after a settle | wall ms | encode ms | wall ms, after a settle | encode ms, after a settle |" "$means"
contains "ios bulk frames: one kind" "| 1000 (bulk) | update-250 | changes-only | 12 | 4 | 6.00 | 2.50 | 3.00 | 1.00 |" "$means"
contains "ios bulk frames: one kind, none of the other" "| 1000 (bulk) | update-250 | full | 0 | 0 | – | – | – | – |" "$means"
contains "ios bulk frames: both kinds, asked" "| 1000 (bulk) | update-1000 | changes-only | 4 | 1 | 38.00 | 6.00 | 10.00 | 9.00 |" "$means"
contains "ios bulk frames: both kinds, backing off" "| 1000 (bulk) | update-1000 | full | 8 | 3 | 12.00 | 4.00 | 10.00 | 9.00 |" "$means"
# With peerless's bulk rows as well, its column group and the ratio of the two Peerless means, as this comparison
# writes a ratio (two decimals under 1×): 5 over 10 ms, and 20 over 8.
cp -R "$work/py/ios/20261103-155704-peerless-r1" "$work/py/ios/peerless-bulk-r1"
bulk_rows "$work/py/ios/peerless-bulk-r1" peerless 12 "9000 10000 11000 7000 8000 9000" 4 "30 30 60 11 12 13" "5000 5000 5000 5000 5000 5000"
compare_frames bulk-peerless-ios "$work/py/ios/peerless-bulk-r1" > /dev/null || fail "compare-ios.py failed with peerless bulk rows"
means="$(mean_section "$work/bulk-peerless-ios.md")"
contains "ios bulk ratio: heading" "| peerless alloc KiB | peerless-changes callbacks | peerless-changes wall ms | peerless-changes CPU ms | peerless-changes alloc KiB | peerless-changes ÷ peerless (wall) |" "$means"
contains "ios bulk ratio: 250" "| 1000 (bulk) | update-250 | 12 | 3.00 | 0.75 | 20 | 12 | 10.00 | 2.50 | 40 | 12 | 5.00 | 2.50 | 12 | 0.50× |" "$means"
contains "ios bulk ratio: 1000" "| 1000 (bulk) | update-1000 | 12 | 50.00 | 12.50 | 500 | 12 | 8.00 | 2.00 | 12 | 12 | 20.00 | 10.00 | 80 | 2.5× |" "$means"
contains "ios bulk ratio: caption" "The last column is the peerless-changes mean wall time over peerless's." "$means"
# A second run of the mode is pooled with the first.
mode_run "$work/py/ios/20261103-155704-peerless-r1" peerless "$work/py/ios/frames-r2" peerless-changes
( frames_run="$work/py/ios/frames-r2/peerless-changes-run.txt"
  frames_lines 0
  echo "verifyChanges: same as the full frames (4 snapshots, 3 compared)" >> "$frames_run"
  bulk_lines )
bulk_rows "$work/py/ios/frames-r2" peerless-changes 12 "5000 6000 13000 20000 30000 40000" 2 "1 2 3 4 5 9" "1000 1000 1000 2000 2000 2000"
compare_frames bulk-pooled-ios "$work/py/ios/peerless-bulk-r1" "$work/py/ios/frames-r2" > /dev/null || fail "compare-ios.py failed with two peerless-changes bulk runs"
means="$(mean_section "$work/bulk-pooled-ios.md")"
contains "ios bulk pooled: from both runs" "from 6 runs." "$(cat "$work/bulk-pooled-ios.md")"
contains "ios bulk pooled means: 250" "| 12 | 10.00 | 2.50 | 40 | 24 | 6.50 | 3.25 | 7 | 0.65× |" "$means"
contains "ios bulk pooled means: 1000" "| 12 | 8.00 | 2.00 | 12 | 24 | 25.00 | 12.50 | 43 | 3.1× |" "$means"
contains "ios bulk pooled frames: one kind" "| 1000 (bulk) | update-250 | changes-only | 24 | 8 | 7.00 | 1.50 | 4.00 | 1.00 |" "$means"
contains "ios bulk pooled frames: asked" "| 1000 (bulk) | update-1000 | changes-only | 8 | 2 | 38.00 | 3.00 | 15.00 | 5.50 |" "$means"
contains "ios bulk pooled frames: backing off" "| 1000 (bulk) | update-1000 | full | 16 | 6 | 30.00 | 3.00 | 15.00 | 5.50 |" "$means"
rm -rf "$work/py/ios/frames-r2"
# Without a peerless-changes run the section has the means and nothing about frames, and where the time goes has no
# column for the mode.
python3 -I "$root/scripts/compare-ios.py" "$work/bulk-plain-ios.md" "$work/py/ios/"{peerless-bulk-r1,changes-r1} > /dev/null ||
  fail "compare-ios.py failed with bulk rows and no peerless-changes"
means="$(mean_section "$work/bulk-plain-ios.md")"
contains "ios bulk means without changes frames" "| 1000 (bulk) | update-250 | 12 | 3.00 | 0.75 | 20 | 12 | 10.00 | 2.50 | 40 |" "$means"
lacks "ios bulk means without changes frames: no back-off" "without asking" "$means"
lacks "ios bulk means without changes frames: no frame kinds" "changes-only" "$means"
lacks "ios bulk means without changes frames: no shared listener" "one listener" "$means"
# The section's own rows: the same case has a row in other tables, which begins the same way whatever this one does.
# The line break in the needle is what makes the row begin at the docs column.
goes="$(awk '/^## Peerless: where the time goes/ { on = 1; next } /^## / { on = 0 } on' "$work/bulk-plain-ios.md")"
contains "ios bulk without changes frames: where the time goes has the bulk row, from the docs column" $'\n| 1000 (bulk) | update-250, after a settle | ' "$goes"
lacks "ios bulk without changes frames: where the time goes has no mode column" "| peerless | 1000 (bulk)" "$goes"
lacks "ios bulk without changes frames: where the time goes has no mode heading" "| mode | docs |" "$(cat "$work/bulk-plain-ios.md")"
rm -rf "$work/py/ios/peerless-bulk-r1"
phases_checked ios "$work/py/ios/20261103-155839-peered-r2"
# Runs that repeated the bulk cases a different number of times aren't pooled.
cp -R "$work/py/ios/changes-r1" "$work/py/ios/changes-r2"
shorter_bulk "$work/py/ios/changes-r2"
refused "ios bulk: runs of different lengths" "repeated each case a different number of times (bulkUpdates: 12, 9)" bulk-refused "$work/py/ios/changes-r2"
rm -rf "$work/py/ios/changes-r2"
cp -R "$work/py/ios/20261103-155704-peerless-r1" "$work/py/ios/peerless-bulk-r1"
bulk_rows "$work/py/ios/peerless-bulk-r1" peerless 12 "9000 10000 11000 7000 8000 9000" 4 "30 30 60 11 12 13" "5000 5000 5000 5000 5000 5000"
bulk_samples_refused ios changes-r1/peered-changes peerless-bulk-r1/peerless
rm -rf "$work/py/ios/peerless-bulk-r1"
# Nor does a file that ends inside a row's last figure pass, whatever its phase: the row has every column.
cp -R "$work/py/ios/20261103-155839-peered-r2" "$work/py/ios/cut-r1"
printf %s "$(cat "$work/py/ios/cut-r1/peered-samples.csv")" > "$work/py/ios/cut-r1/cut"
mv "$work/py/ios/cut-r1/cut" "$work/py/ios/cut-r1/peered-samples.csv"
refused "ios: samples cut off inside the last figure" "peered-samples.csv has a row that is not whole" cut-refused "$work/py/ios/cut-r1"
rm -rf "$work/py/ios/cut-r1"
# A run with bulk rows that did not complete is refused whatever its mode: one that says it failed, and one cut short
# before it said.
cp -R "$work/py/ios/changes-r1" "$work/py/ios/changes-failed"
sed -i.bak 's/^outcome: completed$/outcome: failed/' "$work/py/ios/changes-failed/peered-changes-run.txt"
echo "bulk: update-250 2: 124 of 1000 documents changed in the callback; 124 DocumentChanges; failed the check" >> "$work/py/ios/changes-failed/peered-changes-run.txt"
refused "ios bulk: a failed peered-changes run" "a run with bulk rows whose run file does not say 'outcome: completed' (outcome: failed)" bulk-refused "$work/py/ios/changes-failed"
rm -rf "$work/py/ios/changes-failed"
cp -R "$work/py/ios/20261103-155704-peerless-r1" "$work/py/ios/peerless-cut-short"
bulk_rows "$work/py/ios/peerless-cut-short" peerless 12 "9000 10000 11000 7000 8000 9000" 4 "30 30 60 11 12 13" "5000 5000 5000 5000 5000 5000"
sed -i.bak '/^outcome: /d' "$work/py/ios/peerless-cut-short/peerless-run.txt"
refused "ios bulk: a peerless run cut short" "a run with bulk rows whose run file does not say 'outcome: completed' (no outcome line)" bulk-refused "$work/py/ios/peerless-cut-short"
rm -rf "$work/py/ios/peerless-cut-short"
cp -R "$work/py/ios/frames-r1" "$work/py/ios/frames-failed"
sed -i.bak 's/^outcome: completed$/outcome: failed/' "$work/py/ios/frames-failed/peerless-changes-run.txt"
refused "ios bulk: a failed peerless-changes run whose lines read well" "a run with bulk rows whose run file does not say 'outcome: completed' (outcome: failed)" bulk-refused "$work/py/ios/frames-failed"
rm -rf "$work/py/ios/frames-failed"
# A run without the bulk phase is still listed with the outcome it had, as before.
cp -R "$work/py/ios/20261103-155839-peered-r2" "$work/py/ios/peered-failed"
sed -i.bak 's/^outcome: completed$/outcome: failed/' "$work/py/ios/peered-failed/peered-run.txt"
compare_frames outcome-ios "$work/py/ios/peered-failed" > /dev/null || fail "compare-ios.py refused a failed run without bulk rows"
contains "ios: a failed run without bulk rows keeps its outcome in the table" "| peered-failed | peered | failed |" "$(cat "$work/outcome-ios.md")"
rm -rf "$work/py/ios/peered-failed"
# The summary of one run gives the bulk cases rows of their own and says what they are; a run without the phase has
# the caption it always had.
python3 -I "$root/scripts/summarize-ios-benchmark.py" "$work/py/ios/frames-r1" > /dev/null || fail "summarize-ios-benchmark.py failed with bulk rows"
contains "ios summary bulk rows" "| bulk | 1000 | update-250 | 12 |" "$(cat "$work/py/ios/frames-r1/summary.md")"
contains "ios summary bulk rows: where the time goes" "| bulk | 1000 | update-1000 | " "$(awk '/^## Where the time goes/ { on = 1 } on' "$work/py/ios/frames-r1/summary.md")"
contains "ios summary bulk caption" "*Bulk* rows are the opt-in phase" "$(cat "$work/py/ios/frames-r1/summary.md")"
contains "ios summary bulk caption: after a settle is not apart here" "point is counted with the rest of its case here" "$(cat "$work/py/ios/frames-r1/summary.md")"
lacks "ios summary: no bulk caption without the bulk phase" "*Bulk* rows" "$(cat "$work/py/ios/20261103-155704-peerless-r1/summary.md")"
# --- changes-only frames as they ship: the restated rule, 'queryFrames:' lines and the pattern phases ---------------
# The scripts' statement of the shims' rule gives the answers the apps' statement of it is held to
# (benchmarks/Shared/ChangesBackoff.vectors.txt; tests/ListenerStress runs the same file through the C# one).
expect "rule vectors" "335 snapshots, 0 wrong" "$(python3 -I - "$root" <<'PY'
import sys
from pathlib import Path
sys.dont_write_bytecode = True
sys.path.append(str(Path(sys.argv[1]) / "scripts"))
from frames_proof import rule_vectors
checked, wrong = rule_vectors((Path(sys.argv[1]) / "benchmarks/Shared/ChangesBackoff.vectors.txt").read_text())
print(f"{checked} snapshots, {len(wrong)} wrong", *wrong, sep="\n")
PY
)"
# A run file with 'queryFrames:' lines says which frames each query listener really used. Such a peerless-changes
# run is of Peerless as it ships, and its caption says so; the runs from before keep the caption they had.
says_frames() { # <run dir> <its mode> <frames its query listeners used>: adds the lines the app writes
  python3 -I - "$1" "$2" "$3" <<'PY'
import csv, sys
from pathlib import Path
run, mode, frames = Path(sys.argv[1]), sys.argv[2], sys.argv[3]
rows = list(csv.DictReader(open(run / f"{mode}-samples.csv")))
labels = sorted({f"{row['phase']}-{row['size']}" for row in rows if row["phase"] in ("query", "bulk")})
counts = "" if frames == "binding" else "; full 1, changes-only 20, not raised 0, skipped callbacks 0"
with open(run / f"{mode}-run.txt", "a") as run_file:
    run_file.writelines(f"queryFrames: {label}: {frames}{counts}\n" for label in labels)
PY
}
for platform in android ios; do
  direct=peerless; [ "$platform" = ios ] || direct=peerless-direct
  cp -R "$work/py/$platform/frames-r1" "$work/py/$platform/ships-r1"
  says_frames "$work/py/$platform/ships-r1" peerless-changes changes
  python3 -I "$root/scripts/compare-$platform.py" "$work/ships-$platform.md" "$work/py/$platform/ships-r1" > /dev/null ||
    fail "compare-$platform.py failed with a peerless-changes run that says which frames it used"
  contains "$platform ships: caption" "peerless-changes is Peerless as it ships: a query listener gets the frames the public overloads choose" "$(cat "$work/ships-$platform.md")"
  contains "$platform ships: the size rule" "over twice its size or more than 1,024 documents apart" "$(cat "$work/ships-$platform.md")"
  contains "$platform ships: the size rule: an empty result" "A snapshot whose result or whose base is empty, or that is under half the size" "$(cat "$work/ships-$platform.md")"
  contains "$platform ships: the size rule: a small result that grows" "except that a result of 32 documents or fewer that more than doubles forgets it." "$(cat "$work/ships-$platform.md")"
  # The back-off as the shims have it now, and as the builds the published comparisons are of had it.
  contains "$platform ships: the back-off" "then twice as many each time it happens again, up to 4. The first" "$(cat "$work/ships-$platform.md")"
  contains "$platform before it shipped: the back-off" "then twice as many each time it happens again, up to 16. The first" "$(cat "$work/frames-$platform.md")"
  lacks "$platform ships: no prototype" "prototype" "$(cat "$work/ships-$platform.md")"
  contains "$platform ships: where the shim asks" "From cold, the shim asks about commits 1, 3, 6, 11 and 16 of a run in which each changes more than half, and about every 5th after that; a case that follows such a run starts already backed off." "$(cat "$work/ships-$platform.md")"
  # A row whose callbacks arrived as both kinds of frame has no median over the two (12 and 38 ms here), which the
  # comparisons published before had and say so.
  contains "$platform ships: a row of both kinds" "Such a row gives each kind's median with how many callbacks it is of, and no figure over the two." "$(cat "$work/ships-$platform.md")"
  contains "$platform ships: a bulk row of both kinds" "| 1000 (bulk) | update-1000 | 38.00 (3 changes-only), 12.00 (5 full) |" "$(cat "$work/ships-$platform.md")"
  contains "$platform ships: where the time goes, both kinds" "| 1000 (bulk) | update-1000, 3 changes-only | " "$(cat "$work/ships-$platform.md")"
  contains "$platform ships: where the time goes, the other kind" "| 1000 (bulk) | update-1000, 5 full | " "$(cat "$work/ships-$platform.md")"
  contains "$platform ships: two rows where the time goes" "shows which was sent; a row that would hold both kinds is two rows here, each with how many callbacks it is of." "$(cat "$work/ships-$platform.md")"
  lacks "$platform ships: the old caveat" "whichever kind the callback in the middle was" "$(cat "$work/ships-$platform.md")"
  lacks "$platform before it shipped: no split rows" "update-1000, 5 full" "$(cat "$work/frames-$platform.md")"
  contains "$platform before it shipped: the caption it was published with" "(an internal prototype, off by default)" "$(cat "$work/frames-$platform.md")"
  contains "$platform bulk caption: where the means are" "The last section gives each bulk case's means instead of its medians." "$(cat "$work/ships-$platform.md")"
  # The summary of one run gives the two kinds of frame rows of their own as well: of the 1,000 case's 12 commits,
  # changes-only ones of 10, 38, 38 and 12 ms and 8 in full. A run from before keeps its one row of all, and its caption.
  summarize=summarize-ios-benchmark.py; [ "$platform" = ios ] || summarize=summarize-benchmark.py
  python3 -I "$root/scripts/$summarize" "$work/py/$platform/ships-r1" > /dev/null || fail "$summarize failed with a run that says which frames it used"
  python3 -I "$root/scripts/$summarize" "$work/py/$platform/frames-r1" > /dev/null || fail "$summarize failed with a run from before"
  summary="$(cat "$work/py/$platform/ships-r1/summary.md")"
  contains "$platform summary: both kinds of frame" "A bulk or pattern kind whose callbacks arrived as both kinds of frame has a row for each" "$summary"
  contains "$platform summary: a bulk case's changes-only frames" "| bulk | 1000 | update-1000, changes-only | 4 |" "$summary"
  contains "$platform summary: their wall time" "| 25.0 [10.0–38.0] |" "$(grep '^| bulk | 1000 | update-1000, changes-only |' <<< "$summary" | head -1)"
  contains "$platform summary: the case's full frames" "| bulk | 1000 | update-1000, full | 8 |" "$summary"
  contains "$platform summary: both kinds where the time goes" "| bulk | 1000 | update-1000, full | " "$(awk '/^## Where the time goes/ { on = 1 } on' <<< "$summary")"
  lacks "$platform summary: no row over both" "| bulk | 1000 | update-1000 |" "$summary"
  contains "$platform summary: a case of one kind is one row" "| bulk | 1000 | update-250 | 12 |" "$summary"
  summary="$(cat "$work/py/$platform/frames-r1/summary.md")"
  contains "$platform summary: a run from before, one row" "| bulk | 1000 | update-1000 | 12 |" "$summary"
  lacks "$platform summary: a run from before, no caption" "both kinds of frame" "$summary"
  # A failed run can be summarized, and the callback that failed it has a line that does not say what it was.
  cp -R "$work/py/$platform/ships-r1" "$work/py/$platform/ships-failed"
  sed -i.bak -e '/^bulk: update-1000 24:/s/$/; failed the check/' "$work/py/$platform/ships-failed/peerless-changes-run.txt"
  python3 -I "$root/scripts/$summarize" "$work/py/$platform/ships-failed" > /dev/null || fail "$summarize failed with a failed run"
  contains "$platform summary: a failed run" "| bulk | 1000 | update-1000, of a kind the run file does not say | 1 |" "$(cat "$work/py/$platform/ships-failed/summary.md")"
  rm -rf "$work/py/$platform/ships-failed"
  status=0
  said="$( { python3 -I "$root/scripts/compare-$platform.py" "$work/ships-mixed.md" "$work/py/$platform/"{ships-r1,frames-r1} > /dev/null; } 2>&1)" || status=$?
  expect "$platform ships: mixed with a run from before: status" 1 "$status"
  contains "$platform ships: mixed with a run from before" "Some of the peerless-changes runs have 'queryFrames:' lines in their run files and some have none" "$said"
  # A run whose listeners used other frames than its mode is named for is refused, in either direction.
  cp -R "$work/py/$platform/frames-r1" "$work/py/$platform/ships-full"
  says_frames "$work/py/$platform/ships-full" peerless-changes full
  status=0
  said="$( { python3 -I "$root/scripts/compare-$platform.py" "$work/ships-refused.md" "$work/py/$platform/ships-full" > /dev/null; } 2>&1)" || status=$?
  expect "$platform ships: full frames under the changes mode: status" 1 "$status"
  contains "$platform ships: full frames under the changes mode" "a peerless-changes run whose bulk-1000 listener used 'full' frames" "$said"
  mode_run "$work/py/$platform/frames-r1" peerless-changes "$work/py/$platform/ships-direct" "$direct"
  sed -i.bak -e '/^frames: /d' "$work/py/$platform/ships-direct/$direct-run.txt"
  says_frames "$work/py/$platform/ships-direct" "$direct" changes
  status=0
  said="$( { python3 -I "$root/scripts/compare-$platform.py" "$work/ships-refused.md" "$work/py/$platform/ships-direct" > /dev/null; } 2>&1)" || status=$?
  expect "$platform ships: changes-only frames under the full mode: status" 1 "$status"
  contains "$platform ships: changes-only frames under the full mode" "a $direct run whose bulk-1000 listener used 'changes' frames" "$said"
  # A listener whose rows are compared has to have its line once any listener has one.
  sed -i.bak -e '/^queryFrames: query-1000:/d' "$work/py/$platform/ships-full/peerless-changes-run.txt"
  sed -i.bak -e 's/^\(queryFrames: [a-z0-9-]*\): full;/\1: changes;/' "$work/py/$platform/ships-full/peerless-changes-run.txt"
  status=0
  said="$( { python3 -I "$root/scripts/compare-$platform.py" "$work/ships-refused.md" "$work/py/$platform/ships-full" > /dev/null; } 2>&1)" || status=$?
  expect "$platform ships: a listener without its line: status" 1 "$status"
  contains "$platform ships: a listener without its line" "no 'queryFrames:' line for query-1000, whose rows are compared" "$said"
done

# The pattern phases. Their run files here are the ones tests/ListenerStress has the apps' own code write
# (PatternRunFixtures.cs: it fails unless it writes these files again byte for byte), so the lines the comparisons
# read are the lines the apps write. Their figures are made up.
pattern_runs="$root/tests/ListenerStress/PatternRuns"
for platform in android ios; do
  direct=peerless; [ "$platform" = ios ] || direct=peerless-direct
  rm -rf "$work/patterns"
  mkdir "$work/patterns"
  cp -R "$pattern_runs/peered-changes" "$pattern_runs/peerless-changes" "$work/patterns/"
  mode_run "$pattern_runs/peerless-direct" peerless-direct "$work/patterns/$direct" "$direct"
  pattern_modes=(peered-changes "$direct" peerless-changes)
  compare_patterns() { # <folder of the three runs> [more run dirs]: prints what the script wrote to stderr
    local from="$1"
    shift
    { python3 -I "$root/scripts/compare-$platform.py" "$work/patterns-$platform.md" "${pattern_modes[@]/#/$from/}" "$@" > /dev/null; } 2>&1
  }
  compare_patterns "$work/patterns" > /dev/null || fail "compare-$platform.py failed with pattern runs"
  compared="$(cat "$work/patterns-$platform.md")"
  lacks "$platform patterns: no prototype" "prototype" "$compared"
  contains "$platform patterns: what the runs did" '`churn`: 2 rounds of 12 commits changing 200 of 200 documents, then 10 single-document updates' "$compared"
  # A frame the app was not shown has a row of its own, which only peerless-changes has; an acknowledgement whose
  # list is too long for one (more than a quarter of the result: 80 of 200, where 50 is not) has no row at all.
  contains "$platform patterns: a frame the app was not shown" "| 200 (local) | ack-1, not raised | – | – | 0.06 |" "$compared"
  contains "$platform patterns: a quarter of the result is still one" "| 200 (local) | ack-50, not raised | – | – | 2.02 |" "$compared"
  lacks "$platform patterns: nothing sent is no row" "| 200 (local) | ack-80" "$(awk '/^## Wall time/ { on = 1 } /^## Main/ { on = 0 } on' "$work/patterns-$platform.md")"
  contains "$platform patterns: the callback after a settle is apart" "| 200 (local) | write-50, after a settle | 1.54 | 6.04 | 2.04 |" "$compared"
  # The two scripts round a ratio differently, as they always have.
  ratios=' 0.01× | 0.88× |'; [ "$platform" = ios ] || ratios=' 0.012× | 0.88× |'
  contains "$platform patterns: steps in the order they ran" "$(printf '| 200 (local-metadata) | write-1, after a settle | 0.07 | 6.04 | 0.08 |%s\n| 200 (local-metadata) | ack-1 |' "$ratios")" "$compared"
  # A row over both kinds of frame has a figure for each, and never one over the two.
  contains "$platform patterns: a row of both kinds of frame" "| 200 (churn) | trickle | 0.07 | 6.04 | 0.08 (14 changes-only), 6.04 (6 full) |" "$compared"
  contains "$platform patterns: both kinds where the time goes" "| 200 (churn) | trickle, 14 changes-only | 0.7 |" "$compared"
  contains "$platform patterns: both kinds where the time goes, in full" "| 200 (churn) | trickle, 6 full | 136.8 |" "$compared"
  # A step's thread CPU is what the callback thread used without the harness's own part, which the line gives apart.
  contains "$platform patterns: what a step costs" "| 200 (network) | offline | 1 | 0 | – | 0.00 | 1 | 0 | – | 0.00 | 1 | 0 | – | 0.06 |" "$compared"
  contains "$platform patterns: what the thread CPU leaves out" "less the harness's own work on it, which the apps measure and take off" "$compared"
  contains "$platform patterns: what every mode's thread CPU holds" "the few turns of the thread the harness takes, to read its clock and to wait out a snapshot the app is not shown, which are as many in every mode." "$compared"
  contains "$platform patterns: a write and its acknowledgement are one step" "| 200 (local-metadata) | write-50 | 1 | 2 | 1.58 | 2.06 | 1 | 2 | 12.08 | 13.00 | 1 | 2 | 4.08 | 4.41 |" "$compared"
  contains "$platform patterns: steps of both kinds" "14 (changes-only), 6 (full) | 1 | 0.08 (changes-only), 6.04 (full) | 0.29 (changes-only), 6.50 (full) |" "$compared"
  contains "$platform patterns: how a snapshot arrived" "| 200 (local) | ack-80 | nothing sent | 2 | – | – | – |" "$compared"
  contains "$platform patterns: the longest list the app is not shown" "at most a quarter as many entries as the result has documents (or 32, when that is more)" "$compared"
  contains "$platform patterns: the write after a lost acknowledgement" "| 200 (local) | write-80 | full frame | 1 |" "$compared"
  contains "$platform patterns: documents that enter are two changes each" "| 200 (limit) | enter-80 | full frame, backing off | 1 |" "$compared"
  contains "$platform patterns: churn, place by place" "$(printf '| trickle 3 | full frame, backing off | 0.07 | 6.04 | 6.04 |\n| trickle 4 | changes-only frame | 0.07 | 6.04 | 0.08 |')" "$compared"
  # What each maximum makes of churns of 1 to 60 commits, worked out by hand. With a maximum of 4 the shim asks about
  # commits 1, 3, 6, 11, 16 and every 5th, so after n commits it still has 1, 0, 2, 1, 0 and then 4, 3, 2, 1, 0 over
  # and over to send in full: 4 + 11 x 10 = 114 over the 60 lengths, 1.9 each, and 4 at worst. It asked about 1, 1, 2,
  # 2, 2 and then 3, 4, ... 13 for five lengths each: 448 in all, 2 ms more apiece than a full frame, over a churn
  # that is 30.5 commits of 6.04 ms on average. The trickle's 10 updates are 6.04 ms in full and 0.08 ms otherwise.
  contains "$platform patterns: what a snapshot is priced at" "8.04 ms for a commit asked about, 6.04 ms for a full frame, which holds the whole result whatever changed, and 0.08 ms for an update asked about." "$compared"
  contains "$platform patterns: the maximum the shims have" "| 4 (the shims') | 1.9 | 4 | 12.1 | 24.6 | 199.2 | 1.10× | 1.07× | 211.3 |" "$compared"
  # 2: 1 and 0, then 2, 1, 0 nineteen times and a last 2: 60 in all. 8: 4 + 10, then 8 to 0 five times and 8 to 4: 224.
  # 16, cut off at the 10 updates there are: 4 + 10 + 36, then 16 to 0 (115) twice and 16 to 10 (70): 350.
  contains "$platform patterns: a lower maximum" "| 2 | 1.0 | 2 | 6.8 | 12.7 |" "$compared"
  contains "$platform patterns: a higher maximum" "| 8 | 3.7 | 8 | 23.1 | 48.5 |" "$compared"
  contains "$platform patterns: the highest maximum" "| 16 | 5.8 | 10 | 35.6 | 60.4 |" "$compared"
  # The runs' own rounds: 12 commits, 4 of them asked about, and 10 updates, 3 of them in full.
  contains "$platform patterns: measured, for scale" "| peerless-changes | 80.5 | 18.7 | 99.2 |" "$compared"
  # The summary of one run has the pattern rows too, and says what they are.
  summarize=summarize-ios-benchmark.py; [ "$platform" = ios ] || summarize=summarize-benchmark.py
  python3 -I "$root/scripts/$summarize" "$work/patterns/peerless-changes" > /dev/null ||
    fail "the $platform summary failed with pattern rows"
  contains "$platform summary: pattern rows" "| local | 200 | not-raised | 4 |" "$(cat "$work/patterns/peerless-changes/summary.md")"
  contains "$platform summary: pattern caption" "opt-in pattern phases" "$(cat "$work/patterns/peerless-changes/summary.md")"
  summary="$(cat "$work/patterns/peerless-changes/summary.md")"
  contains "$platform summary: pattern rows of both kinds of frame" "*trickle, changes-only* and *trickle, full*" "$summary"
  contains "$platform summary: the updates sent as changes" "| churn | 200 | trickle, changes-only | 14 | 15 | 0.1 [0.1–0.1] |" "$summary"
  contains "$platform summary: the updates sent in full" "| churn | 200 | trickle, full | 6 | 3000 | 6.0 [6.0–6.0] |" "$summary"
  contains "$platform summary: the size of each" "| churn | 200 | trickle, changes-only | 0.7 |" "$summary"
  lacks "$platform summary: no pattern row over both" "| churn | 200 | trickle |" "$summary"
  contains "$platform summary: a write sent both ways" "| local | 200 | write-80, full | 1 |" "$summary"
  # The other modes have one kind of callback, and nothing to say of frames.
  python3 -I "$root/scripts/$summarize" "$work/patterns/$direct" > /dev/null || fail "$summarize failed with the full-frame pattern run"
  contains "$platform summary: full frames only" "| churn | 200 | trickle | 20 |" "$(cat "$work/patterns/$direct/summary.md")"
  lacks "$platform summary: full frames only, no caption" "both kinds of frame" "$(cat "$work/patterns/$direct/summary.md")"

  # With bulk rows in the comparison as well, the pattern sections follow the bulk cases' means, which are then not in
  # the last section, so the caption names theirs.
  python3 -I "$root/scripts/compare-$platform.py" "$work/both-$platform.md" "${pattern_modes[@]/#/$work/patterns/}" \
    "$work/py/$platform/"{changes-r1,ships-r1} > /dev/null || fail "compare-$platform.py failed with bulk and pattern runs"
  contains "$platform bulk and patterns: where the means are" "The section *Bulk changes: mean cost per commit* gives each bulk case's means instead of its medians." "$(cat "$work/both-$platform.md")"
  contains "$platform bulk and patterns: that section" "## Bulk changes: mean cost per commit" "$(cat "$work/both-$platform.md")"
  lacks "$platform bulk and patterns: it is not the last" "last section" "$(cat "$work/both-$platform.md")"
  expect "$platform bulk and patterns: the last section" "## Churn, then a trickle (200 documents): cost per snapshot" "$(grep '^## ' "$work/both-$platform.md" | tail -1)"

  # What makes a run's pattern rows untrustworthy, each refused with its reason.
  pattern_refused() { # <description> <words of the reason> <mode> <file suffix> <sed script over that file>
    local description="$1" reason="$2" file="$work/spoiled/$3/$3-$4" status=0 said
    rm -rf "$work/spoiled"
    cp -R "$work/patterns" "$work/spoiled"
    sed -i.bak -e "$5" "$file"
    cmp -s "$file" "$file.bak" && fail "$platform patterns: $description: the fixture has nothing to spoil"
    rm "$file.bak"
    said="$(compare_patterns "$work/spoiled")" || status=$?
    expect "$platform patterns: $description: status" 1 "$status"
    contains "$platform patterns: $description" "$reason" "$said"
  }
  pattern_refused "full-frame listener with changes-only frames" "a $direct run whose local-200 listener used 'changes' frames" \
    "$direct" run.txt 's/^queryFrames: local-200: full;/queryFrames: local-200: changes;/'
  pattern_refused "changes listener with full frames" "a peerless-changes run whose churn-200 listener used 'full' frames" \
    peerless-changes run.txt 's/^queryFrames: churn-200: changes;/queryFrames: churn-200: full;/'
  pattern_refused "a listener without its line" "no 'queryFrames:' line for limit-200" \
    peerless-changes run.txt '/^queryFrames: limit-200:/d'
  pattern_refused "frame counts that are not the snapshots'" "but its 'event:' lines are of 2, 5, 4 and 4" \
    peerless-changes run.txt 's/^queryFrames: local-200: changes; full 2,/queryFrames: local-200: changes; full 3,/'
  pattern_refused "skipped callbacks that are not the frames not shown" "are not its skipped callbacks" \
    peerless-changes run.txt 's/^\(queryFrames: local-200: .*\)skipped callbacks 4$/\1skipped callbacks 3/'
  pattern_refused "a frame the rule does not send" "reached the listener as 'changes-only frame' listing 1 changes, where the rule for changes-only frames gives 'full frame, backing off'" \
    peerless-changes run.txt '/^event: churn 200 13 /s/full frame (backing off); 140064 bytes/changes-only frame listing 1 changes; 764 bytes/'
  pattern_refused "a list of another length" "listing 2 changes, where the rule for changes-only frames gives 'changes-only frame' for a snapshot whose list has 1" \
    peerless-changes run.txt '/^event: local 200 1 /s/listing 1 changes/listing 2 changes/'
  pattern_refused "a callback the SDK does not make" "reached the listener as 'callback', where the SDK gives 'no callback'" \
    peered-changes run.txt '/^event: network 200 1 /s/; no callback$/; callback/'
  pattern_refused "a snapshot that failed the run" "an 'event:' line that is not a snapshot the run's check passed" \
    peerless-changes run.txt '/^event: local 200 3 /s/$/; failed the check/'
  pattern_refused "a failed run whose lines read well" "a run with pattern rows whose run file does not say 'outcome: completed' (outcome: failed)" \
    peered-changes run.txt 's/^outcome: completed$/outcome: failed/'
  pattern_refused "a snapshot missing" "its 'event:' lines are not one run's snapshots in order" \
    peered-changes run.txt '/^event: network 200 3 /d'
  pattern_refused "a snapshot without its sample" "'event:' lines with no sample (local 200 2)" \
    peerless-changes samples.csv '/^local,200,2,not-raised,/d'
  pattern_refused "a frame not shown under a callback's kind" "the local 200 sample ack-1 2 is not of a snapshot its run file says reached the listener that way" \
    peerless-changes samples.csv 's/^local,200,2,not-raised,/local,200,2,ack-1,/'
  pattern_refused "a sample of nothing sent" "the local 200 sample ack-80 10 is not of a snapshot" \
    peerless-changes samples.csv 's/^local,200,9,write-80,\(.*\)$/local,200,9,write-80,\1\
local,200,10,ack-80,\1/'
  pattern_refused "a step gone" "the 'step:' lines of limit 200 do not cover its 7 snapshots" \
    peerless-changes run.txt '/^step: limit 200 enter-80 2:/d'
  # The lines the apps wrote before a step's line said what the harness's own work was, and an event's how long the
  # list without metadata changes was, are of another figure and another rule.
  pattern_refused "a step whose CPU holds the harness's work" "a 'step:' line that is not the next step of its phase" \
    peered-changes run.txt "/^step: local 200 write-1 1:/s/ without the harness's .*$//"
  pattern_refused "a snapshot without the length of its other list" "an 'event:' line that is not a snapshot the run's check passed" \
    peerless-changes run.txt '/^event: local 200 2 /s/0 without metadata changes/metadata only/'
  for pattern_mode in "${pattern_modes[@]}"; do
    pattern_refused "$pattern_mode's samples cut off before the first pattern" "'event:' lines with no sample" "$pattern_mode" samples.csv '1!d'
  done
  pattern_refused "a full frame's sample in the binding's mode" "sample trickle 14 is of a frame of 140064 bytes, where its run file says none" \
    "$direct" run.txt '/^event: churn 200 14 /s/; 140064 bytes//'
  pattern_refused "a sample of another frame" "sample write-1 1 is of a frame of 764 bytes, where its run file says 765" \
    peerless-changes run.txt '/^event: local 200 1 /s/; 764 bytes/; 765 bytes/'
  pattern_refused "a full frame's sample of another frame" "sample trickle 14 is of a frame of 140064 bytes, where its run file says 140065" \
    "$direct" run.txt '/^event: churn 200 14 /s/; 140064 bytes/; 140065 bytes/'
  pattern_refused "settle points cut off between two rows" "its settle points in limit 200 are not the ones the app takes there (without after-remove)" \
    peerless-changes settled.csv '$d'
  pattern_refused "a pattern without a settle point" "its settle points in churn 200 are not the ones the app takes there (without after-step-" \
    peered-changes settled.csv '/^churn,200,after-step-/d'
  pattern_refused "no patterns line" "a run with pattern rows and 0 'patterns:' lines" \
    peerless-changes run.txt '/^patterns: /d'
  pattern_refused "runs that did different things" "The runs did different things as the pattern 'local'" \
    peered-changes run.txt 's/^patterns: local: 2 writes/patterns: local: 3 writes/'
  # Runs need not have done the same patterns. Here peerless-changes had no churn, so nothing says how a churn's
  # snapshots reached it, and there is no maximum to work out.
  only_pattern() { # <run dir> <mode> <pattern>: takes the other patterns out of the run
    sed -i.bak -E -e "/^(event|step): /{/^(event|step): $3 /!d;}" -e "/^queryFrames: /{/^queryFrames: $3-[0-9]+:/!d;}" \
      -e "s/^patterns: (.*; )?($3: [^;]*).*/patterns: \\2/" "$1/$2-run.txt"
    sed -i.bak -n -e 1p -e "/^$3,/p" "$1/$2-samples.csv"
    sed -i.bak -n -e 1p -e "/^$3,/p" "$1/$2-settled.csv"
  }
  rm -rf "$work/apart"
  mkdir "$work/apart"
  cp -R "$work/patterns/peerless-changes" "$work/patterns/peered-changes" "$work/apart/"
  only_pattern "$work/apart/peerless-changes" peerless-changes local
  only_pattern "$work/apart/peered-changes" peered-changes churn
  python3 -I "$root/scripts/compare-$platform.py" "$work/apart-$platform.md" "$work/apart/"{peered-changes,peerless-changes} > /dev/null ||
    fail "compare-$platform.py failed with a churn that no peerless-changes run had"
  apart="$(cat "$work/apart-$platform.md")"
  contains "$platform patterns apart: the churn there is" "$(printf '| snapshot | peered-changes wall ms | peerless-changes wall ms |\n|---|---:|---:|\n| churn 1 | ')" "$apart"
  contains "$platform patterns apart: none of the other mode's" "| trickle 1 | 0.07 | – |" "$apart"
  lacks "$platform patterns apart: no way it arrived" "reached peerless-changes as" "$apart"
  lacks "$platform patterns apart: no maximum" "(the shims')" "$apart"
  # Nor is a pattern run pooled with a peerless-changes run from before the run file said which frames were used.
  status=0
  said="$(compare_patterns "$work/patterns" "$work/py/$platform/frames-r1")" || status=$?
  expect "$platform patterns: with a run from before: status" 1 "$status"
  contains "$platform patterns: with a run from before" "the two can't be pooled" "$said"
done

# The published comparisons come out of their run folders as they were published: no mode or phase added since
# changes a comparison of runs that don't have it.
republished() { # <comparison script> <published comparison> <its run folders...>
  local script="$1" published="$2"
  shift 2
  python3 -I "$root/scripts/$script" "$work/republished.md" "$@" > /dev/null || fail "$script failed for $published"
  cmp -s "$work/republished.md" "$published" || fail "$published no longer regenerates as published with $script"
}
republished compare-android.py "$root/results/android/COMPARISON.md" "$root"/results/android/20261103-*-r[12]
republished compare-android.py "$root/results/android/COMPARISON-devices.md" "$root"/results/android/*-device-r*
if [ -d "$root/results/changes-only/android" ]; then
  republished compare-android.py "$root/results/changes-only/android/COMPARISON-devices.md" "$root"/results/changes-only/android/*-device-r*
  republished compare-android.py "$root/results/changes-only/android/COMPARISON-prototype.md" "$root"/results/changes-only/android/*-backoff-r*
  republished compare-android.py "$root/results/changes-only/android/COMPARISON-prototype-pixel.md" "$root"/results/changes-only/android/*-backoff-pixel-r*
  republished compare-android.py "$root/results/changes-only/android/COMPARISON-default-devices.md" "$root"/results/changes-only/android/*-default-phone-r*
  republished compare-android.py "$root/results/changes-only/android/COMPARISON-sizes-devices.md" \
    "$root"/results/changes-only/android/*-sizes-phone-r* "$root"/results/changes-only/android/*-sizes-phone-failed/pending
fi
# The iOS ones too. Their run folders are named by their time where a plainer pattern would also match run folders
# that are not the comparison's (the load check and the tip check in results/ios, and any later run in
# results/changes-only/ios).
republished compare-ios.py "$root/results/ios/COMPARISON.md" "$root"/results/ios/20261103-15[23]*-r[12]
republished compare-ios.py "$root/results/ios/COMPARISON-high-load.md" "$root"/results/ios/20261103-155*-r[12]
republished compare-ios.py "$root/results/ios/COMPARISON-devices.md" "$root"/results/ios/*-device-r*
if [ -d "$root/results/changes-only/ios" ]; then
  republished compare-ios.py "$root/results/changes-only/ios/COMPARISON.md" "$root"/results/changes-only/ios/20261225-011*-r[12]
  republished compare-ios.py "$root/results/changes-only/ios/COMPARISON-devices.md" "$root"/results/changes-only/ios/20261225-01[34]*-device-r[12]
  republished compare-ios.py "$root/results/changes-only/ios/COMPARISON-prototype.md" "$root"/results/changes-only/ios/20261225-1[67]*-backoff-r[12]
  republished compare-ios.py "$root/results/changes-only/ios/COMPARISON-default-devices.md" "$root"/results/changes-only/ios/*-default-phone-r*
  republished compare-ios.py "$root/results/changes-only/ios/COMPARISON-sizes-devices.md" "$root"/results/changes-only/ios/*-sizes-phone-r*
fi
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
