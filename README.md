# Benchmark runs

The raw run folders behind the tables and findings under `results/` on `main`: each run's samples, settle points, run
and host notes, and its summary. They are kept on this branch so that changes to the library do not carry them.

`results/runs.ref` on `main` names the commit of this branch its tables were written from. On a checkout of `main`,
`scripts/fetch-benchmark-runs.sh` puts that commit's `results/` under the checkout's own, where the comparison
commands and `scripts/test-benchmark-scripts.sh` look. `results/README.md` on `main` says how to add runs.

This branch only grows: a run that was published stays, so an older `results/runs.ref` keeps working.
