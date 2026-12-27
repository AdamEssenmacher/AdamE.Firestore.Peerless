# Results

This folder holds what was written from the benchmark runs: the findings and the comparison tables. The runs
themselves are not on this branch. Each run's folder (its samples, settle points, run and host notes, and its
summary) is on the [`benchmark-runs`](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/tree/benchmark-runs)
branch, under the same path it would have here.

[`runs.ref`](runs.ref) names the commit of that branch these tables were written from. To get its runs:

```bash
scripts/fetch-benchmark-runs.sh
```

That puts them under `results/`, where the comparison commands in the findings look for them. Git ignores them
there. `scripts/test-benchmark-scripts.sh` then also writes every published comparison again and fails if one comes
out differently; without the runs it says that it skipped that. CI fetches them and does not skip it.

Four run folders are kept here as well, because the script tests use them as fixtures:
`android/20261103-143548-peered-r1`, `android/20261103-143804-peerless-direct-r1`, `ios/20261103-155704-peerless-r1`
and `ios/20261103-155839-peered-r2`.

## Adding runs

The launchers write a new run under `results/android` or `results/ios`, or under `RESULTS_DIR`. To publish runs, add
their folders to the `benchmark-runs` branch and name its new commit here:

```bash
git fetch origin benchmark-runs
git worktree add ../peerless-runs FETCH_HEAD
cp -R results/android/<run folder> ../peerless-runs/results/android/
git -C ../peerless-runs add results
git -C ../peerless-runs commit -m "Add <what the runs measured>"
git -C ../peerless-runs push origin HEAD:benchmark-runs
git -C ../peerless-runs rev-parse HEAD > results/runs.ref
```

That branch only grows: a published run stays, so an older `runs.ref` keeps working. Commit the tables written from
the runs, and `runs.ref`, with the change they belong to.
