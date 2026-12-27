"""Print the version that a package built from the checked-out commit gets in a local feed."""
import os
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[1]


def local_version(root=ROOT):
    """0.1.0-local.<commit time>.g<commit>, which names the commit and sorts by when it was made.

    The time is the commit's own (committer) time in UTC as 14 digits. Amending, rebasing or squash-merging makes a
    new commit with a later time, so the newer build sorts higher even when the history got shorter. "local" sorts
    below "preview", so no local build outranks a public 0.1.0-preview.N. The fixed width keeps the order the same
    whether NuGet compares the identifier as a number or, because it is too long for its integer, as text.

    Two commits made in the same second tie on the time and are ordered by their hashes, which is arbitrary: the
    older build can sort higher. Then only a pinned version picks the newer one.

    A tree with uncommitted changes (untracked files count, as they do for scripts/pack-local.sh) gets ".dirty" on
    the end, so a build of it never shares a name with a build of the commit itself. It sorts just above that build.
    """
    def git(*args):
        return subprocess.check_output(["git", *args], cwd=root, text=True,
                                       env=dict(os.environ, TZ="UTC")).strip()
    # With log.showSignature set, git writes the verifier's output for a signed commit before the formatted line.
    stamp = git("log", "-1", "--no-show-signature", "--format=%cd", "--date=format-local:%Y%m%d%H%M%S", "HEAD")
    dirty = ".dirty" if git("status", "--porcelain", "--untracked-files=normal") else ""
    return f"0.1.0-local.{stamp}.g{git('rev-parse', '--short=8', 'HEAD')}{dirty}"


if __name__ == "__main__":
    print(local_version())
