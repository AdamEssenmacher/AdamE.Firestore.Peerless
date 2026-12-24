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
    */actions/workflows/ci.yml/runs\?*) echo "{\"workflow_runs\":[{\"head_sha\":\"$GITHUB_SHA\",\"conclusion\":\"${CI_RESULT:-success}\"}]}" ;;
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
[[ ! -e "$scratch/delays" ]] || exit 1
for endpoint in commits workflows approvals; do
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
