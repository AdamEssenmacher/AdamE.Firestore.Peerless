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
# Build the job fixture from the CI workflow, so a renamed, added or relabeled
# job fails here until the required list in the check matches it. Emit one
# record per job and refuse any job this cannot read exactly: a matrix, or
# anything but a plain name and one plain runs-on label on their own lines.
read_ci_jobs() {
  awk '
    function flush() { if (job != "") print job "\t" name "\t" (matrix ? "" : runner); job = "" }
    /^jobs:/ { jobs = 1; next }
    jobs && /^[^ #]/ { flush(); jobs = 0 }
    jobs && /^  [^ #]/ { flush(); job = $1; sub(/:.*/, "", job); name = runner = ""; matrix = 0 }
    jobs && /^    strategy:/ { matrix = 1 }
    jobs && sub(/^    name: /, "") { name = $0 }
    jobs && sub(/^    runs-on: /, "") { runner = $0 }
    END { flush() }
  ' | jq -Rnc '[inputs | split("\t") | {job: .[0], name: .[1], labels: [.[2]]}
      | if (.name | test("^[^\"\u0027$#]+$")) and (.labels[0] | test("^[A-Za-z0-9._-]+$")) then del(.job)
        else error("Cannot read the name and runner label of CI job \(.job)") end]'
}
ci_jobs=$(read_ci_jobs < .github/workflows/ci.yml)
export ci_jobs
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
      jq -n --arg sha "$GITHUB_SHA" --arg result "${CI_RESULT:-success}" --arg event "${EVENT:-push}" \
        --arg path "${RUN_PATH:-.github/workflows/ci.yml}" --arg branch "${BRANCH:-main}" \
        --arg status "${RUN_STATUS:-completed}" --argjson id "${RUN_ID:-99}" --argjson attempt "${ATTEMPT:-2}" '
        {workflow_runs:[{id:$id,run_attempt:$attempt,path:$path,head_sha:$sha,
          head_branch:$branch,event:$event,status:$status,conclusion:$result}]}' ;;
    */actions/runs/*/attempts/*/jobs\?per_page=100)
      # Answer for whichever run and attempt the check asks about, so only its
      # own number checks can reject a malformed id.
      local run=${2#*/actions/runs/} attempt=${2#*/attempts/}
      jq -n --arg sha "$GITHUB_SHA" --arg problem "${PROBLEM:-}" --argjson jobs "$ci_jobs" \
        --argjson run "${run%%/*}" --argjson attempt "${attempt%%/*}" '
        {total_count:($jobs | length), jobs: ($jobs | map(. + {
            head_sha:$sha, run_id:$run, run_attempt:$attempt, status:"completed", conclusion:"success",
            runner_group_name:"GitHub Actions"}))}
        | if $problem=="missing" then del(.jobs[1]) | .total_count=4
          elif $problem=="duplicate" then .jobs[0]=.jobs[1]
          elif $problem=="skipped" then .jobs[2].conclusion="skipped"
          elif $problem=="running" then .jobs[2].status="in_progress"
          elif $problem=="host" then .jobs[3].runner_group_name="Default"
          elif $problem=="label" then .jobs[4].labels=["self-hosted"]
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
reject RUN_PATH=.github/workflows/other.yml
reject BRANCH=topic
reject RUN_STATUS=in_progress
for number in '"99"' 0 99.5; do
  reject RUN_ID="$number"
done
for number in '"2"' 0 2.5; do
  reject ATTEMPT="$number"
done
for problem in missing duplicate skipped running host label commit attempt run partial; do
  reject PROBLEM="$problem"
done
# A sixth CI job must reach the check and be rejected there. One the fixture
# cannot read must fail this test instead of dropping out of the job list.
with_job() {
  { cat .github/workflows/ci.yml; printf '  extra:\n'; printf '    %s\n' "$@"; } | read_ci_jobs
}
unreadable() {
  if with_job "$@" > /dev/null 2>&1; then
    echo "Unexpectedly read CI job: $*" >&2
    exit 1
  fi
}
extra=$(with_job 'name: Extra' 'runs-on: ubuntu-latest')
[[ $(jq length <<< "$extra") == 6 ]] || exit 1
reject ci_jobs="$extra"
unreadable 'name: Extra' 'runs-on:' '  - ubuntu-latest'
unreadable 'name: Extra' 'runs-on: [ubuntu-latest]'
unreadable 'name: Extra' 'runs-on: ubuntu-latest' 'strategy:'
unreadable 'name: "Extra"' 'runs-on: ubuntu-latest'
unreadable 'runs-on: ubuntu-latest'
unreadable 'name: Extra' 'uses: ./.github/workflows/other.yml'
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
