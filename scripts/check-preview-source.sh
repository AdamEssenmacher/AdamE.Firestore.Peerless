#!/usr/bin/env bash
# A candidate eligible for publication must be the exact tagged, tested main commit.
set -euo pipefail
[[ "$GITHUB_REF" == refs/heads/main && "$GITHUB_EVENT_NAME" == workflow_dispatch ]] || exit 1
[[ "$GITHUB_RUN_ATTEMPT" == 1 && "$GITHUB_ACTOR" == "$GITHUB_REPOSITORY_OWNER" ]] || exit 1
[[ "$GITHUB_TRIGGERING_ACTOR" == "$GITHUB_REPOSITORY_OWNER" ]] || exit 1
[[ "$(git rev-parse HEAD)" == "$GITHUB_SHA" ]] || exit 1
[[ "$(gh api "repos/$GITHUB_REPOSITORY/commits/refs/tags/v$VERSION" --jq .sha)" == "$GITHUB_SHA" ]] || exit 1
gh api "repos/$GITHUB_REPOSITORY/actions/workflows/ci.yml/runs?branch=main&event=push&head_sha=$GITHUB_SHA" |
  jq -e --arg sha "$GITHUB_SHA" '.workflow_runs[0] | .head_sha == $sha and .conclusion == "success"'
if [[ ${1:-} == --approved ]]; then
  # GitHub can create a referenced environment without protection rules.
  # Fail closed unless the owner actually approved this run for this environment.
  gh api "repos/$GITHUB_REPOSITORY/actions/runs/$GITHUB_RUN_ID/approvals" |
    jq -e --arg owner "$GITHUB_REPOSITORY_OWNER" '
      any(.[]; .state == "approved" and .user.login == $owner and
        any(.environments[]; .name == "nuget-preview"))'
fi
