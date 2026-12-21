"""Run the benchmark under a per-user, per-adb-serial lock across worktrees."""
import fcntl
import hashlib
import os
from pathlib import Path
import sys

serial, script, *args = sys.argv[1:]
directory = Path.home() / ".cache" / "peerless" / "android-runs"
directory.mkdir(mode=0o700, parents=True, exist_ok=True)
name = hashlib.sha256(os.fsencode(serial)).hexdigest() + ".lock"
fd = os.open(directory / name, os.O_RDWR | os.O_CREAT | os.O_NOFOLLOW, 0o600)
try:
    fcntl.lockf(fd, fcntl.LOCK_EX | fcntl.LOCK_NB)
except (BlockingIOError, PermissionError):
    sys.exit(f"An Android benchmark or workload is already running on {serial}. Wait for it to finish.")

# POSIX record locks survive exec but are not inherited by child processes such as
# build servers. The kernel releases this lock when the launcher exits, even on a crash.
# Keep the empty file so competing processes always lock the same inode.
os.set_inheritable(fd, True)
os.environ["PEERLESS_ANDROID_LOCK_OWNER"] = str(os.getpid())
os.execvp("bash", ["bash", script, *args])
