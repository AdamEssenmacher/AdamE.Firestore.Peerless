"""Fetch a manual main preview into a new private directory. Never dispatch or promote."""
import argparse
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
import zipfile

import preview
from qualification_record import record

REPO = "AdamEssenmacher/AdamE.Firestore.Peerless"


def get(path):
    return subprocess.check_output(["gh", "api", f"repos/{REPO}/actions/{path}"])


def fetch(parent, version, commit, digest, run, artifact):
    preview.check_version(version)
    preview.check(run > 0 and artifact > 0, "Expected positive run and artifact IDs")
    source = json.loads(get(f"runs/{run}"))
    owner = REPO.split("/")[0]
    preview.check(source["id"] == run and source["path"] == ".github/workflows/preview.yml"
                  and source["event"] == "workflow_dispatch" and source["head_branch"] == "main"
                  and source["head_sha"] == commit and source["run_attempt"] == 1
                  and source["head_repository"]["full_name"] == REPO
                  and source["actor"]["login"] == source["triggering_actor"]["login"] == owner,
                  "Expected the first attempt of an owner dispatch on main at the specified commit")
    jobs = json.loads(get(f"runs/{run}/attempts/1/jobs"))["jobs"]
    preview.check(any(j["name"] == "candidate" and j["conclusion"] == "success" for j in jobs),
                  "Candidate build did not pass")
    item = json.loads(get(f"artifacts/{artifact}"))
    origin = item["workflow_run"]
    preview.check(item["id"] == artifact and item["expired"] is False
                  and item["name"] == f"mobile-preview-{run}-1"
                  and origin["id"] == run and origin["head_sha"] == commit,
                  "Expired or mismatched artifact")
    with tempfile.TemporaryDirectory(dir=parent) as scratch:
        root = Path(scratch)
        archive = root / "archive.zip"
        archive.write_bytes(get(f"artifacts/{artifact}/zip"))
        checksum = preview.sha(archive)
        preview.check(item["digest"] == "sha256:" + checksum, "Archive digest mismatch")
        feed = root / "feed"
        feed.mkdir()
        names = preview.package_files(version) + ["manifest.json"]
        with zipfile.ZipFile(archive) as bundle:
            preview.check(sorted(bundle.namelist()) == sorted(names), "Unexpected archive entries")
            for name in names:
                with bundle.open(name) as src, (feed / name).open("xb") as dst:
                    shutil.copyfileobj(src, dst)
        report = record(feed, version, commit, digest, run, artifact)
        report += f"\nManual main run and artifact verified. Archive SHA-256 `{checksum}`.\n"
        (root / "qualification.md").write_text(report, encoding="utf-8")
        archive.unlink()
        destination = Path(tempfile.mkdtemp(prefix="peerless-candidate-", dir=parent))
        # Both directories share a filesystem. Replace only the empty directory we reserved.
        root.rename(destination)
        return destination


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("parent", type=Path)
    parser.add_argument("version")
    parser.add_argument("commit")
    parser.add_argument("digest")
    parser.add_argument("run", type=int)
    parser.add_argument("artifact", type=int)
    try:
        print(fetch(**vars(parser.parse_args())))
    except (OSError, subprocess.CalledProcessError, ValueError, KeyError, TypeError, zipfile.BadZipFile) as e:
        parser.error(str(e))
