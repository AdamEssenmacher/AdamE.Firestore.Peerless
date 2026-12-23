"""Print a blank mobile qualification record after verifying all six files."""
import argparse
from pathlib import Path
import re

import preview


def record(feed, version, commit, digest, run, artifact):
    preview.check(re.fullmatch("[0-9a-f]{40}", commit), "Expected a full commit SHA")
    preview.check(run > 0 and artifact > 0, "Expected positive run and artifact IDs")
    manifest = preview.verify(feed, version, commit, digest)
    rows = "\n".join(f"| `{name}` | `{manifest['sha256'][name]}` |"
                     for name in preview.package_files(version))
    repo = "https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless"
    return f"""# Mobile qualification for {version}

**Pending.** Only the local package bytes have been verified. Confirm the run and artifact
links against GitHub. A rehearsal cannot qualify a release.

- [Source commit]({repo}/commit/{commit}) `{commit}`
- [Workflow run {run}]({repo}/actions/runs/{run}) and [artifact {artifact}]({repo}/actions/runs/{run}/artifacts/{artifact})
- Manifest SHA-256 `{digest}`
- Run type and tag (rehearsal or staged, confirm manually) — pending

| Package or symbols | SHA-256 |
|---|---|
{rows}

## Physical devices (#88)

| Profile | Model and OS | .NET runtime, workloads, Firebase | Correctness | Lifecycle (#76) | Resources (#85) | Workload (#65, #86) | Evidence |
|---|---|---|---|---|---|---|---|
| Android constrained | — | — | Pending | Pending | Pending | Pending | — |
| Android current | — | — | Pending | Pending | Pending | Pending | — |
| iOS constrained | — | — | Pending | Pending | Pending | Pending | — |
| iOS current | — | — | Pending | Pending | Pending | Pending | — |

## Real application (#87)

| Platform | Clean restore and NativeAOT startup | Auth and account switch | Navigation and listener disposal | Offline writes and resume | Server convergence | Rollback | Evidence |
|---|---|---|---|---|---|---|---|
| Android | Pending | Pending | Pending | Pending | Pending | Pending | — |
| iOS | Pending | Pending | Pending | Pending | Pending | Pending | — |

## Release review (#93)

- Restore hashes and sanitized evidence for each profile — pending
- Failures, exceptions, limitations and linked issues — pending
- M1–M4 completion, runner audit (#104) and release controls (#91) — pending
- Explicit owner decision and link — pending

Keep identifiers, app names, raw logs and private paths out of this record.
"""


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("feed", type=Path)
    parser.add_argument("version")
    parser.add_argument("commit")
    parser.add_argument("digest")
    parser.add_argument("run", type=int)
    parser.add_argument("artifact", type=int)
    try:
        print(record(**vars(parser.parse_args())))
    except (OSError, ValueError, KeyError, TypeError) as error:
        parser.error(str(error))
