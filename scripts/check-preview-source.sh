#!/usr/bin/env bash
# A candidate eligible for publication must be the exact tagged, tested main commit.
set -euo pipefail

# Buffer each read so an error response cannot contaminate the next result.
# Only command failures retry. All tag, CI and approval decisions stay outside.
github_read() {
  local delay response
  for delay in 0 5 10 20 40 80; do
    if (( delay )); then
      echo "GitHub read failed. Retrying in ${delay}s." >&2
      sleep "$delay"
    fi
    if response=$(gh api "$@"); then
      printf '%s\n' "$response"
      return 0
    fi
  done
  return 1
}

[[ "$GITHUB_REF" == refs/heads/main && "$GITHUB_EVENT_NAME" == workflow_dispatch ]] || exit 1
[[ "$GITHUB_RUN_ATTEMPT" == 1 && "$GITHUB_ACTOR" == "$GITHUB_REPOSITORY_OWNER" ]] || exit 1
[[ "$GITHUB_TRIGGERING_ACTOR" == "$GITHUB_REPOSITORY_OWNER" ]] || exit 1
[[ "$(git rev-parse HEAD)" == "$GITHUB_SHA" ]] || exit 1
[[ "$(github_read "repos/$GITHUB_REPOSITORY/commits/refs/tags/v$VERSION" --jq .sha)" == "$GITHUB_SHA" ]] || exit 1
# A successful workflow can still contain skipped jobs. Require all five checks
# to have passed on hosted runners in the job list of the latest attempt. After
# a partial rerun GitHub lists the jobs it carried over under the new attempt
# number, so this accepts them and cannot tell which attempt ran each job.
# scripts/test-preview-source.sh compares the required list with ci.yml.
ci_run=$(github_read "repos/$GITHUB_REPOSITORY/actions/workflows/ci.yml/runs?branch=main&event=push&head_sha=$GITHUB_SHA" |
  jq -er --arg sha "$GITHUB_SHA" '
    .workflow_runs[0] | select(.head_sha == $sha and .head_branch == "main" and .event == "push"
      and .path == ".github/workflows/ci.yml" and .status == "completed" and .conclusion == "success")
    | [.id, .run_attempt] | select(all(.[]; type == "number" and . > 0 and . == floor)) | @tsv')
IFS=$'\t' read -r run_id attempt <<< "$ci_run"
github_read "repos/$GITHUB_REPOSITORY/actions/runs/$run_id/attempts/$attempt/jobs?per_page=100" |
  jq -e --arg sha "$GITHUB_SHA" --argjson run "$run_id" --argjson attempt "$attempt" '
    def required: {
      "Core library and tests": ["ubuntu-latest"],
      "Android shim, library and benchmark": ["ubuntu-latest"],
      "Android managed receiver tests (emulator)": ["ubuntu-latest"],
      "iOS shim, library and benchmark": ["xcode-27"],
      "macOS NuGet dependencies and restore conflicts": ["xcode-27"]
    };
    .total_count == (.jobs | length) and (.jobs | map(.name) | sort) == (required | keys)
    and all(.jobs[]; .head_sha == $sha and .run_id == $run and .run_attempt == $attempt
      and .status == "completed" and .conclusion == "success"
      and .runner_group_name == "GitHub Actions" and .labels == required[.name])'
if [[ ${1:-} == --approved ]]; then
  # GitHub can create a referenced environment without protection rules.
  # Fail closed unless the owner actually approved this run for this environment.
  github_read "repos/$GITHUB_REPOSITORY/actions/runs/$GITHUB_RUN_ID/approvals" |
    jq -e --arg owner "$GITHUB_REPOSITORY_OWNER" '
      any(.[]; .state == "approved" and .user.login == $owner and
        any(.environments[]; .name == "nuget-preview"))'
fi
