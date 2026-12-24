#!/usr/bin/env bash
# Offline source and approval checks with synthetic GitHub responses.
set -euo pipefail
export GITHUB_REF=refs/heads/main GITHUB_EVENT_NAME=workflow_dispatch GITHUB_RUN_ATTEMPT=1
export GITHUB_ACTOR=owner GITHUB_TRIGGERING_ACTOR=owner GITHUB_REPOSITORY_OWNER=owner
export GITHUB_RUN_ID=42 GITHUB_REPOSITORY=owner/project VERSION=0.1.0-preview.1
GITHUB_SHA=$(git rev-parse HEAD)
export GITHUB_SHA
scratch=$(mktemp -d)
export scratch
trap 'rm -rf "$scratch"' EXIT
sleep() { echo "$1" >> "$scratch/delays"; }
export -f sleep
gh() {
  if [[ -n "${FAULT:-}" && "$2" == *"$FAULT"* ]]; then
    echo read >> "$scratch/attempts"
    if [[ ${PERSIST:-0} == 1 || ! -s "$scratch/delays" ]]; then
      echo '{"message":"HTTP 502"}'
      return 4
    fi
  fi
  case "$2" in
    */commits/refs/tags/v0.1.0-preview.1) echo "${TAG:-$GITHUB_SHA}" ;;
    */actions/workflows/ci.yml/runs\?*)
      jq -n --arg sha "$GITHUB_SHA" --arg result "${CI_RESULT:-success}" --arg event "${EVENT:-push}" '
        {workflow_runs:[{id:99,run_attempt:2,path:".github/workflows/ci.yml",head_sha:$sha,
          head_branch:"main",event:$event,status:"completed",conclusion:$result}]}' ;;
    */actions/runs/99/attempts/2/jobs\?per_page=100)
      jq -n --arg sha "$GITHUB_SHA" --arg problem "${PROBLEM:-}" '
        {total_count:5, jobs: (["Core library and tests", "Android shim, library and benchmark",
          "Android managed receiver tests (emulator)", "iOS shim, library and benchmark",
          "macOS NuGet dependencies and restore conflicts"] | map({
            name:., head_sha:$sha, run_id:99, run_attempt:2, status:"completed", conclusion:"success",
            runner_group_name:"GitHub Actions",
            labels:[if test("^(macOS|iOS)") then "xcode-27" else "ubuntu-latest" end]}))}
        | if $problem=="missing" then del(.jobs[1]) | .total_count=4
          elif $problem=="duplicate" then .jobs[0]=.jobs[1]
          elif $problem=="skipped" then .jobs[2].conclusion="skipped"
          elif $problem=="host" then .jobs[3].runner_group_name="Default"
          elif $problem=="label" then .jobs[4].labels=["ubuntu-latest"]
          elif $problem=="commit" then .jobs[0].head_sha="other"
          elif $problem=="attempt" then .jobs[2].run_attempt=1
          elif $problem=="run" then .jobs[1].run_id=100
          elif $problem=="partial" then .total_count=6
          else . end' ;;
    */actions/runs/42/approvals) echo "${REVIEWS:-[]}" ;;
    *) exit 1 ;;
  esac
}
export -f gh
scripts/check-preview-source.sh
export REVIEWS='[{"state":"approved","user":{"login":"owner"},"environments":[{"name":"nuget-preview"}]}]'
scripts/check-preview-source.sh --approved
reject() {
  if env "$@" scripts/check-preview-source.sh --approved > /dev/null; then
    echo "Unexpectedly accepted $*" >&2
    exit 1
  fi
}
reject REVIEWS='[]'
reject REVIEWS="${REVIEWS/approved/rejected}"
reject REVIEWS="${REVIEWS/owner/other}"
reject REVIEWS="${REVIEWS/nuget-preview/another-environment}"
reject GITHUB_EVENT_NAME=pull_request
reject GITHUB_REF=refs/heads/topic
reject GITHUB_TRIGGERING_ACTOR=other
reject GITHUB_RUN_ATTEMPT=2
reject TAG=moved
reject CI_RESULT=failure
reject EVENT=pull_request
for problem in missing duplicate skipped host label commit attempt run partial; do
  reject PROBLEM="$problem"
done
[[ ! -e "$scratch/delays" ]] || exit 1
for endpoint in commits workflows jobs approvals; do
  : > "$scratch/attempts"
  : > "$scratch/delays"
  FAULT=$endpoint scripts/check-preview-source.sh --approved
  [[ $(cat "$scratch/delays") == 5 && $(grep -c read "$scratch/attempts") == 2 ]] || exit 1
done
: > "$scratch/delays"
reject FAULT=approvals PERSIST=1
[[ $(paste -sd, "$scratch/delays") == 5,10,20,40,80 ]] || exit 1
: > "$scratch/delays"
reject FAULT=approvals REVIEWS='[]'
[[ $(cat "$scratch/delays") == 5 ]] || exit 1
echo "Preview source and approval checks passed"
