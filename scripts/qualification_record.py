"""Print a blank release qualification record after verifying all eight files."""
import argparse
from pathlib import Path
import re

import preview


def record(feed, version, commit, digest, run, artifact, *, archive_sha=None):
    preview.check(re.fullmatch("[0-9a-f]{40}", commit), "Expected a full commit SHA")
    preview.check(run > 0 and artifact > 0, "Expected positive run and artifact IDs")
    manifest = preview.verify(feed, version, commit, digest)
    rows = "\n".join(f"| `{name}` | `{manifest['sha256'][name]}` |"
                     for name in preview.package_files(version))
    repo = "https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless"
    if archive_sha is None:
        status = ("Only the local package bytes have been verified. Confirm the run and artifact\n"
                  "links against GitHub.")
    else:
        preview.check(re.fullmatch("[0-9a-f]{64}", archive_sha), "Expected an archive SHA-256")
        status = ("Verified the manual main dispatch, candidate job, artifact identity, archive digest,\n"
                  "manifest and eight files. Staging, tag and qualification remain pending.\n"
                  f"Archive SHA-256 `{archive_sha}`.")
    return f"""# Release qualification for {version}

**Pending.** {status} A rehearsal cannot qualify a release.

- [Source commit]({repo}/commit/{commit}) `{commit}`
- [Workflow run {run}]({repo}/actions/runs/{run}) and [artifact {artifact}]({repo}/actions/runs/{run}/artifacts/{artifact})
- Manifest SHA-256 `{digest}`
- Run type and tag (rehearsal or staged, confirm manually) — pending

| Package or symbols | SHA-256 |
|---|---|
{rows}

## Native macOS

- Clean net11.0-macos consumer build and restored core and macOS archive comparisons — pending
- Offline Firebase tests against the consumer DLLs and bundled Swift sources, with run link — pending
- Listener app against the Firestore emulator, with run link — pending

## Physical devices (#88)

| Profile | Model and OS | .NET runtime, workloads, Firebase | Release NativeAOT consumer | Correctness | Lifecycle (#76) | Resources (#85) | Workload (#65, #86) | Evidence |
|---|---|---|---|---|---|---|---|---|
| Android · Pixel 9 Pro XL | — | — | Pending | Pending | Pending | Pending | Pending | — |
| iOS · iPhone SE | — | — | Pending | Pending | Pending | Pending | Pending | — |
| iPadOS · newer iPad mini | — | — | Pending | Pending | Pending | Pending | Pending | — |

## Real application (#87)

Use the same packages as the physical consumers above. Record Android ReadyToRun app
startup separately from the required Android NativeAOT consumer test.

| Platform | Clean restore and Release startup | Auth and account switch | Navigation and listener disposal | Offline writes and resume | Server convergence | Rollback | Evidence |
|---|---|---|---|---|---|---|---|
| Android · ReadyToRun | Pending | Pending | Pending | Pending | Pending | Pending | — |
| iOS · NativeAOT | Pending | Pending | Pending | Pending | Pending | Pending | — |

## Release review (#93)

- Restore hashes and sanitized evidence for each profile — pending
- Failures, exceptions, limitations and linked issues — pending
- M1–M4 completion, hosted CI verification (#104) and release controls (#91) — pending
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
