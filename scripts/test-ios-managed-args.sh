#!/usr/bin/env bash
# Argument regression checks. Never build and never touch a simulator.
set -euo pipefail
runner="$(dirname "$0")/test-ios-managed.sh"
# The runner's first command that does any work is its build, so a valid invocation ends there with 42 (its EXIT trap
# removes the two temporary files it has made by then). Nothing may get as far as a simulator.
dotnet() { exit 42; }
xcrun() { exit 43; }
# The runner asks which Firebase version the last build embedded; here it is told nothing.
plutil() { return 1; }
export -f dotnet
export -f xcrun
export -f plutil

check() {
  local expected=$1 status=0
  shift
  bash "$runner" "$@" >/dev/null 2>&1 || status=$?
  if [[ $status != "$expected" ]]; then
    echo "Expected exit $expected, got $status for arguments: $*" >&2
    exit 1
  fi
}

check 2
check 2 --compat
check 2 --unknown
check 2 ""
check 2 simulator-udid extra
check 2 --compat simulator-udid extra
# A valid invocation reaches the stubbed build.
check 42 simulator-udid
unset PEERLESS_COMPAT_FIXTURE PEERLESS_COMPAT_FRAMES
check 2 --compat simulator-udid
export PEERLESS_COMPAT_FIXTURE=invalid
check 2 --compat simulator-udid
export PEERLESS_COMPAT_FIXTURE=0123456789abcdef0123456789abcdef
check 42 --compat simulator-udid
# The compatibility pass over changes-only frames is chosen by name; anything else is refused before the build.
export PEERLESS_COMPAT_FRAMES=change
check 2 --compat simulator-udid
export PEERLESS_COMPAT_FRAMES=
check 42 --compat simulator-udid
export PEERLESS_COMPAT_FRAMES=changes
check 42 --compat simulator-udid
export PEERLESS_COMPAT_FRAMES=full
check 42 --compat simulator-udid
# Receiver tests have no such pass and ignore it.
export PEERLESS_COMPAT_FRAMES=change
check 42 simulator-udid
