"""Run the mobile compatibility suite against a private, ephemeral Firestore emulator."""

import argparse
from contextlib import contextmanager
import hashlib
import json
import os
from pathlib import Path
import signal
import socket
import subprocess
import tempfile
import time
import uuid

ROOT = Path(__file__).resolve().parents[1]
JAR = "cloud-firestore-emulator-v1.22.0.jar"
SHA256 = "9b6498b7f62714d67f48f59b3818883cd682dbcd46b9f59511de81c97bb5166c"
# What the public query overloads resolve to in each pass, which the platform script is told in
# PEERLESS_COMPAT_FRAMES and hands to the test app:
#   default         nothing is set, as in an app: changes-only frames, where a snapshot after the first is built from
#                   the one before it and the documents that changed. The cases only those need run too.
#   full            the app sets the AdamE.Firestore.Peerless.FullQueryFrames switch, and no changes-only frame may
#                   be decoded. Of the cases beside the shared ones, Android runs its seeded run of mixed writes
#                   and iOS all of them.
#   changes-always  the app sets the tests' override: a changes-only frame wherever the shim would consider one, with
#                   no back-off.
# Each pass has its own emulator and fixture, so none sees another's documents.
PASSES = {"android": ("default", "full", "changes-always"), "ios": ("default", "full", "changes-always")}


# Only record cancellation in the handler. Raising there can interrupt Popen before we
# have a process handle, or interrupt cleanup when a second signal arrives.
cancelled = None


def cancel(signum, frame):
    global cancelled
    cancelled = cancelled or signum


def check_cancelled():
    if cancelled:
        raise SystemExit(128 + cancelled)


@contextmanager
def process_group(command, *, cleanup=False, grace=2, **kwargs):
    if not cleanup:
        check_cancelled()
    child = subprocess.Popen(command, start_new_session=True, **kwargs)
    try:
        yield child
    finally:
        # A script may leave children running even if its own process already exited.
        try:
            os.killpg(child.pid, signal.SIGTERM)
            deadline = time.monotonic() + grace
            while time.monotonic() < deadline:
                child.poll()
                os.killpg(child.pid, 0)
                time.sleep(0.05)
            os.killpg(child.pid, signal.SIGKILL)
        except (ProcessLookupError, PermissionError):
            # Darwin can report EPERM for a group containing only zombies.
            # Reap our own child regardless of whether group signalling worked.
            pass
        try:
            child.wait(timeout=2)
        except subprocess.TimeoutExpired:
            child.kill()
            child.wait(timeout=2)


def run_command(command, **kwargs):
    with process_group(command, **kwargs) as child:
        while child.poll() is None:
            check_cancelled()
            time.sleep(0.1)
        check_cancelled()
        if child.returncode:
            raise subprocess.CalledProcessError(child.returncode, command)


def emulator_jar(work):
    cached = Path.home() / ".cache/firebase/emulators" / JAR
    if cached.is_file() and hashlib.sha256(cached.read_bytes()).hexdigest() == SHA256:
        return cached

    # Leave the Firebase CLI's cache untouched, even if its copy is incomplete.
    jar = work / JAR
    run_command(["curl", "--fail", "--silent", "--show-error", "--retry", "3",
                 "--max-time", "120", "-o", jar,
                 f"https://storage.googleapis.com/firebase-preview-drop/emulator/{JAR}"])
    if hashlib.sha256(jar.read_bytes()).hexdigest() != SHA256:
        raise RuntimeError(f"Unexpected SHA-256 for {jar}")
    return jar


@contextmanager
def emulator_process(command, *, grace=10, **kwargs):
    # The jar runs directly in one JVM. On macOS the group can outlive that JVM
    # and signalling the remaining members may fail with EPERM.
    check_cancelled()
    server = subprocess.Popen(command, start_new_session=True, **kwargs)
    try:
        yield server
    finally:
        server.terminate()
        try:
            server.wait(timeout=grace)
        except subprocess.TimeoutExpired:
            server.kill()
            server.wait(timeout=2)


def wait_ready(server, log, fixture):
    deadline = time.monotonic() + 120
    while True:
        check_cancelled()
        if server.poll() is not None:
            raise RuntimeError("Firestore emulator exited at startup")
        if "Dev App Server is now running" in log.read_text(errors="replace"):
            break
        if time.monotonic() >= deadline:
            raise TimeoutError("Firestore emulator did not start within 120 seconds")
        time.sleep(0.25)

    warm_up(fixture, log.with_name("ready.json"))
    if server.poll() is not None:
        raise RuntimeError("Firestore emulator exited during readiness check")
    print("Firestore emulator ready after fixture write", flush=True)


def warm_up(fixture, response):
    # A startup banner alone does not exercise REST dispatch, the rules engine or a commit.
    # Use a separate document in this disposable emulator. Leave the guarded target cold.
    # On busy hosted macOS runners this first write has taken over 60 seconds.
    name = f"projects/demo-peerless/databases/(default)/documents/compat_{fixture}/access/independent/ready"
    fields = {"marker": {"stringValue": "ready"}}
    run_command(["curl", "--disable", "--noproxy", "*", "--fail", "--silent", "--show-error", "--max-time", "180",
                 "--request", "PATCH", "--header", "Content-Type: application/json",
                 "--data", json.dumps({"fields": fields}), "--output", response, f"http://127.0.0.1:8181/v1/{name}"])
    result = json.loads(response.read_text())
    if result.get("name") != name or result.get("fields") != fields or not result.get("updateTime"):
        raise RuntimeError("Firestore readiness write did not confirm the expected fixture")


def run(work, platform, device, frames="default"):
    # Never reuse a server that might belong to another test or developer.
    with socket.socket() as probe:
        probe.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
        try:
            probe.bind(("127.0.0.1", 8181))
        except OSError as error:
            raise SystemExit(
                f"Cannot bind 127.0.0.1:8181 ({error}). This wrapper starts its own Firestore emulator. "
                "Stop any existing emulator on port 8181 before retrying."
            ) from None

    jar = emulator_jar(work)
    fixture = uuid.uuid4().hex
    # Only this private emulator loads the fixture. Its random collection name
    # is shared by both app launches. Never update the project's deployed rules.
    rules = work / "compat.rules"
    rules.write_text("""rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {
    // Test-only documents carry a marker string or an integer rank.
    function validFixture() {
      return request.resource.data.get('marker', null) is string
          || request.resource.data.get('rank', null) is int;
    }
    match /compat_FIXTURE/{id} {
      allow read, delete: if database == '(default)';
      allow create, update: if database == '(default)' && validFixture();
    }
    match /compat_FIXTURE/access/{target}/{id} {
      allow read: if database == '(default)' && (target == 'independent'
          || (target == 'guarded' && exists(/databases/$(database)/documents/compat_FIXTURE/grant)));
      allow create, update: if database == '(default)' && validFixture();
      allow delete: if database == '(default)';
    }
    // One collection for each case that only changes-only frames need, away from the documents the other cases
    // order by rank. A document whose id starts with "locked" can be created but never updated: the write a case
    // needs the server to reject after the device has shown it.
    match /compat_FIXTURE/changes/{view}/{id} {
      allow read, delete: if database == '(default)';
      allow create: if database == '(default)' && validFixture();
      allow update: if database == '(default)' && validFixture() && !id.matches('locked.*');
    }
  }
}
""".replace("FIXTURE", fixture))

    log = work / "firestore.log"
    command = ["java", "-jar", jar, "--host", "127.0.0.1", "--port", "8181", "--project_id", "demo-peerless",
               "--rules", rules]
    with log.open("wb") as out, emulator_process(
        command, cwd=work, stdout=out, stderr=subprocess.STDOUT
    ) as server:
        try:
            wait_ready(server, log, fixture)
            run_command([ROOT / f"scripts/test-{platform}-managed.sh", "--compat", device],
                        cwd=ROOT, env=dict(os.environ, PEERLESS_COMPAT_FIXTURE=fixture, PEERLESS_COMPAT_FRAMES=frames))
            if server.poll() is not None:
                raise RuntimeError("Firestore emulator exited during the test")
        except Exception:
            print(log.read_text(errors="replace"))
            raise


def main():
    signal.signal(signal.SIGTERM, cancel)
    signal.signal(signal.SIGINT, cancel)
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("platform", choices=["android", "ios"])
    parser.add_argument("device", help="Android emulator serial or iOS simulator UDID")
    args = parser.parse_args()
    passes = PASSES[args.platform]
    for frames in passes:
        if len(passes) > 1:
            print(f"Compatibility pass: {frames} frames", flush=True)
        with tempfile.TemporaryDirectory(prefix="peerless-compat-") as directory:
            run(Path(directory), args.platform, args.device, frames)
    check_cancelled()


if __name__ == "__main__":
    main()
