#!/usr/bin/env bash
# Puts the published benchmark runs under results/, where the comparison commands and
# scripts/test-benchmark-scripts.sh look for them.
#
# The run folders (each run's samples, settle points, run and host notes, and its summary) are not on this branch. They
# are on the benchmark-runs branch of this repository, and results/runs.ref names the commit of it that this checkout's
# tables were written from. This script fetches that commit, unless the repository already has it, and unpacks its
# results/ over this one. Git ignores the folders it writes (.gitignore), and results/.runs-fetched says which commit
# they came from. See results/README.md.
#
# Usage: scripts/fetch-benchmark-runs.sh [remote]     (the remote to fetch from; origin unless given)
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
remote="${1:-origin}"
ref="$(tr -d '[:space:]' < "$root/results/runs.ref")"
[[ "$ref" =~ ^[0-9a-f]{40}$ ]] || { echo "results/runs.ref does not hold a commit id." >&2; exit 1; }

if ! git -C "$root" cat-file -e "$ref^{commit}" 2>/dev/null; then
  git -C "$root" fetch --quiet --no-tags --depth 1 "$remote" "$ref" \
    || { echo "Could not fetch the benchmark runs ($ref) from $remote." >&2; exit 1; }
fi
# The note goes first and comes back last, so a fetch that stopped halfway does not pass for a whole one.
rm -f "$root/results/.runs-fetched"
# Four run folders are tracked here as well as published there (results/README.md). A file that git tracks is left as
# the checkout has it, so a change made to one here is not undone.
git -C "$root" archive "$ref" results | tar -x -C "$root" -X <(git -C "$root" ls-files results)
echo "$ref" > "$root/results/.runs-fetched"
echo "The benchmark runs of ${ref:0:7} are under results/."
