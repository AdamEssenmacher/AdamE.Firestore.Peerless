# Checks shared by scripts/run-android-benchmark.sh and scripts/run-ios-benchmark.sh, sourced by both so the two
# platforms accept the same runs and touch only the same emulator. Each check prints its reason to stderr and exits
# the script (exit 1) when it fails.
# shellcheck shell=bash

# Workload app arguments, timeouts and reporting must be selected together. The one argument a workload takes besides
# its profile is the app's full-frames switch, which scripts/run-workload.sh adds for PEERLESS_FULL_QUERY_FRAMES=1.
check_workload_launch() {
  local platform="$1" profile="${PEERLESS_WORKLOAD:-}" arg want words
  shift
  case "$profile" in
    "")
      for arg in "$@"; do
        case "$arg" in
          workload|-workload|-workload=*|--workload|--workload=*) echo "Use scripts/run-workload.sh to launch a workload." >&2; exit 2 ;;
          *) continue ;;
        esac
      done
      return 0
      ;;
    smoke|matrix|soak|repeat|repeat-fixed|backlog|backlog-reverse)
      if [[ "$platform" == android ]]; then
        [[ $# == 3 && "$1" == --es && "$2" == workload && "$3" == "$profile" ]] && return 0
        want="--es workload $profile --ez fullQueryFrames true" words=6
      else
        [[ $# == 2 && "$1" == -workload && "$2" == "$profile" ]] && return 0
        want="-workload $profile -fullQueryFrames YES" words=4
      fi
      # Each word its own argument.
      if [[ "${PEERLESS_FULL_QUERY_FRAMES:-0}" == 1 && "$*" == "$want" && $# == "$words" ]]; then
        return 0
      fi
      ;;
  esac
  echo "Inconsistent workload arguments. Use scripts/run-workload.sh to launch a workload." >&2
  exit 2
}

# The run clears the emulator's database, so make sure it's ours: never the CI runner's emulators (8080/9099/4400), and
# the emulator hub (FIREBASE_HUB_PORT, default 4501) on <host> must report a Firestore emulator on <port>.
# Usage: check_firestore_emulator <host> <port>
check_firestore_emulator() {
  local host="$1" port="$2" hub reported
  case "$port" in
    8080|9099|4400) echo "Port $port belongs to another Firebase emulator setup on this machine (the CI runner's); use 8181." >&2; exit 1 ;;
  esac
  hub="${FIREBASE_HUB_PORT:-4501}"
  reported="$(curl -sf "http://$host:$hub/emulators" | python3 -c 'import json,sys; print(json.load(sys.stdin)["firestore"]["port"])' 2>/dev/null || true)"
  if [ "$reported" != "$port" ]; then
    echo "The Firebase emulator hub on $hub doesn't report a Firestore emulator on $port (it reports: ${reported:-nothing}). Start it with: firebase emulators:start --only firestore --project demo-peerless" >&2
    exit 1
  fi
}

# Preserve the ordinary runner budget for benchmark verification and measurement. Each stress
# round and settle has its own 30-second app deadline (ListenerStress.cs). Allow them all to finish.
benchmark_timeout_seconds() {
  local base="$1" expected="${PEERLESS_EXPECT_STRESS:-}" cycles
  case "${PEERLESS_WORKLOAD:-}" in
    "") ;;
    smoke) base=$((base + 900)) ;;
    matrix|backlog|backlog-reverse) base=$((base + 5400)) ;;
    soak|repeat|repeat-fixed) base=$((base + 7200)) ;;
    *) echo "Unknown workload profile" >&2; exit 2 ;;
  esac
  case "$expected" in
    "") echo "$base" ;;
    *" cycles=12"|*" cycles=1000")
      cycles="${expected##*=}"
      echo $((base + 30 * (cycles + 1 + (cycles + 99) / 100))) ;;
    *) echo "Unsupported stress run: $expected" >&2; exit 2 ;;
  esac
}

# The run only counts if it completed, as NativeAOT, with its verify check passed (unless ALLOW_NO_VERIFY=1), and,
# when <emulator> is given, against that emulator (the run file's "emulator: <host>:<port>" line).
# Usage: check_run_file <run-file> <verify-line-prefix> <how verify gets skipped, for the message> [<emulator>] [<launch-id>]
check_run_file() {
  local run_file="$1" verify="$2" skipped="$3" emulator="${4:-}" launch_id="${5:-}"
  grep -qx "outcome: completed" "$run_file" \
    || { echo "run failed: $(grep '^failure:' "$run_file" | cut -c1-400)" >&2; exit 1; }
  grep -qx "nativeAot: True" "$run_file" || { echo "not a NativeAOT run" >&2; exit 1; }
  if [ -n "$emulator" ]; then
    # The run must have used the emulator the script checked and cleared, however its launch arguments were spelled.
    grep -qx "emulator: $emulator" "$run_file" \
      || { echo "run used a different emulator than $emulator: $(grep '^emulator:' "$run_file")" >&2; exit 1; }
  fi
  # The same host and mode can still come from a relaunched task with stale options.
  if [ -n "$launch_id" ] && [ "$(grep '^launchId:' "$run_file")" != "launchId: $launch_id" ]; then
    echo "run has a missing, duplicate or mismatched launchId (expected $launch_id)" >&2
    exit 1
  fi
  if [ -n "${PEERLESS_WORKLOAD:-}" ]; then
    [[ "$(grep '^workloadPassed:' "$run_file")" == "workloadPassed: $PEERLESS_WORKLOAD" ]] ||
      { echo "Missing workload completion for $PEERLESS_WORKLOAD" >&2; exit 1; }
  fi
  if [ -n "${PEERLESS_EXPECT_STRESS:-}" ]; then
    grep -q "^stress: passed $PEERLESS_EXPECT_STRESS " "$run_file" \
      || { echo "missing successful stress run with $PEERLESS_EXPECT_STRESS" >&2; exit 1; }
  fi
  # A run without its verify check proves nothing about its values: refused unless ALLOW_NO_VERIFY=1.
  grep -q "^verify: $verify" "$run_file" || [[ "${ALLOW_NO_VERIFY:-0}" == "1" ]] \
    || { echo "run has no passing verify check ($skipped set ALLOW_NO_VERIFY=1 to accept)" >&2; exit 1; }
}

# Build the native diagnostic variant only for an explicit race trace. Separate .NET intermediate
# and output directories prevent a diagnostic shim from leaking into a subsequent ordinary build.
# A package candidate (BenchmarkPeerlessVersion in BUILD_ARGS) and a caller's benchmark_isolation
# get their own directories for the same reason. Every caller assigns benchmark_isolation first.
# shellcheck disable=SC2154,SC2034 # project is set by the caller, which consumes the benchmark_* results
benchmark_build_options() {
  local platform="$1" rid="$2" diagnostic=false inject=false verify=true key value enabled variant
  # The name becomes a build directory that a package build empties, so it is never free text.
  case "$platform:${benchmark_isolation:-}" in
    *:|android:memory-trace) ;;
    *) echo "Unsupported benchmark_isolation for $platform." >&2; exit 2 ;;
  esac
  if grep -Eiq '(^|[[:space:]:;,])PeerlessDiagnostics[[:space:]]*=' <<<"${BUILD_ARGS:-}"; then
    echo "The runner controls PeerlessDiagnostics. Use traceRace instead of setting PeerlessDiagnostics in BUILD_ARGS." >&2
    exit 2
  fi
  # MSBuild also reads properties from the environment, where the directory choice below would miss them.
  if grep -Eiq '^BenchmarkPeerlessVersion=' <<<"$(env)"; then
    echo "Select a package with BenchmarkPeerlessVersion in BUILD_ARGS, not the environment." >&2
    exit 2
  fi
  benchmark_package="$(grep -Eio '(^|[[:space:]:;,])BenchmarkPeerlessVersion[[:space:]]*=[^[:space:];,]*' <<<"${BUILD_ARGS:-}" || true)"
  benchmark_package="${benchmark_package#*=}"
  if [ -n "$benchmark_package" ] && ! [[ "$benchmark_package" =~ ^[0-9A-Za-z][0-9A-Za-z.+-]*$ ]]; then
    echo "Set BenchmarkPeerlessVersion once in BUILD_ARGS, to one exact package version." >&2
    exit 2
  fi
  shift 2
  while [ "$#" -gt 0 ]; do
    if [ "$platform" = android ] && [ "$1" = --ez ]; then
      key="${2:-}"; value="${3:-}"
    elif [ "$platform" = ios ] && [[ "$1" == -* ]]; then
      key="${1#-}"; value="${2:-}"
    else
      shift
      continue
    fi
    case "$key" in
      traceRace|failRace|verify) ;;
      *) shift; continue ;;
    esac
    if [ "$platform" = ios ]; then
      # Match the app's Trim before checking NSUserDefaults flag spellings.
      value="${value#"${value%%[![:space:]]*}"}"
      value="${value%"${value##*[![:space:]]}"}"
    fi
    # Reject alternate integer spellings instead of silently selecting the wrong native build.
    case "$platform:$value" in
      android:[Tt]|ios:[Yy][Ee][Ss]|*:[Tt][Rr][Uu][Ee]|*:1) enabled=true ;;
      android:[Ff]|ios:[Nn][Oo]|*:[Ff][Aa][Ll][Ss][Ee]|*:0) enabled=false ;;
      *) echo "Unsupported boolean for $key on $platform. Use true or false." >&2; exit 2 ;;
    esac
    case "$key" in
      traceRace) diagnostic="$enabled" ;;
      failRace) inject="$enabled" ;;
      verify) verify="$enabled" ;;
    esac
    shift
  done
  if [ "$inject" = true ] && { [ "$diagnostic" != true ] || [ "$verify" != true ]; }; then
    echo "failRace requires traceRace and verification enabled." >&2
    exit 2
  fi
  # A package carries only the release shim, so PeerlessDiagnostics would select nothing in it.
  if [ "$diagnostic" = true ] && [ -n "$benchmark_package" ]; then
    echo "traceRace needs the source build. Packages contain only the release shim, so remove BenchmarkPeerlessVersion." >&2
    exit 2
  fi
  # Repeat the parsed version last so the linked library always matches the chosen directory.
  benchmark_args=("-p:PeerlessDiagnostics=$diagnostic" "-p:BenchmarkPeerlessVersion=$benchmark_package")
  benchmark_bin="$project/bin/Release/net11.0-$platform/$rid"
  variant="${benchmark_isolation:-}"
  if [ "$diagnostic" = true ]; then variant="${variant:+$variant-}diagnostic"; fi
  if [ -n "$benchmark_package" ]; then variant="${variant:+$variant-}package"; fi
  benchmark_artifacts="${variant:+$project/obj/$variant}"
  if [ -n "$benchmark_artifacts" ]; then
    benchmark_args+=(--artifacts-path "$benchmark_artifacts")
    benchmark_bin="$benchmark_artifacts/bin/${project##*/}/release_$rid"
  fi
}

# Usage: benchmark_build <extra dotnet build arguments>, after benchmark_build_options.
# Start every package build from empty intermediates. The iOS SDK keeps an extracted shim until a
# newer file replaces it, so an older package restored later would stay linked to the previous one.
# shellcheck disable=SC2154,SC2086 # project is set by the caller; BUILD_ARGS holds separate arguments
benchmark_build() {
  if [ -n "$benchmark_package" ]; then
    # Delete only the two package directories the runners own, whatever the variables hold.
    case "$benchmark_artifacts" in
      "${project:?}/obj/package"|"${project:?}/obj/memory-trace-package") rm -rf -- "$benchmark_artifacts" ;;
      *) echo "Refusing to empty an unexpected package build directory: $benchmark_artifacts" >&2; exit 2 ;;
    esac
  fi
  dotnet build "$project" -c Release "$@" ${BUILD_ARGS:-} "${benchmark_args[@]}"
}

# A signed device launch may fail before the app creates its first result file.
# shellcheck disable=SC2154 # run metadata comes from the simulator or device runner
record_ios_launch() {
  {
    echo "launchId: $launch_id"
    echo "commit: $(git -C "$root" rev-parse HEAD 2>/dev/null || echo unknown)"
    echo "mode: $mode"
    echo "emulator: $host:$port"
  } > "$out/host.txt"
  {
    printf 'extras:'
    if [ "$#" -gt 0 ]; then printf ' %q' "$@"; fi
    printf '\n'
  } > "$out/launch.txt"
  echo "results: $out"
}

launch_ios() {
  if ! "$@" >> "$out/launch.txt" 2>&1; then
    cat "$out/launch.txt" >&2
    echo "outcome: launch-failed" >> "$out/host.txt"
    exit 1
  fi
}

# Diagnostics stay under pending and never affect the launcher's failure status.
report_backlog_failure() {
  local root_dir="$1" directory="$2" run_mode="$3" profile="${PEERLESS_WORKLOAD:-}"
  case "$profile" in
    backlog|backlog-reverse)
      if grep -qx 'outcome: failed' "$directory/pending/$run_mode-run.txt" 2>/dev/null; then
        python3 -I "$root_dir/scripts/summarize-workload.py" "$directory" "$profile" "$run_mode" --partial ||
          echo 'No validated partial writer checkpoints available.' >&2
      fi ;;
  esac
}
