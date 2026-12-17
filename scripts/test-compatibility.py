"""Run the mobile compatibility suite against a private, ephemeral Firestore emulator."""

import argparse
import hashlib
from pathlib import Path
import socket
import subprocess
import tempfile
import time

ROOT = Path(__file__).resolve().parents[1]
JAR = "cloud-firestore-emulator-v1.22.0.jar"
SHA256 = "9b6498b7f62714d67f48f59b3818883cd682dbcd46b9f59511de81c97bb5166c"


def emulator_jar(work):
    cached = Path.home() / ".cache/firebase/emulators" / JAR
    if cached.is_file() and hashlib.sha256(cached.read_bytes()).hexdigest() == SHA256:
        return cached

    # Leave the Firebase CLI's cache untouched, even if its copy is incomplete.
    jar = work / JAR
    subprocess.run(["curl", "--fail", "--silent", "--show-error", "--retry", "3",
                    "--max-time", "120", "-o", jar,
                    f"https://storage.googleapis.com/firebase-preview-drop/emulator/{JAR}"], check=True)
    if hashlib.sha256(jar.read_bytes()).hexdigest() != SHA256:
        raise RuntimeError(f"Unexpected SHA-256 for {jar}")
    return jar


def run(work, platform, device):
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

    log = work / "firestore.log"
    with log.open("wb") as out:
        server = subprocess.Popen(["java", "-jar", jar, "--host", "127.0.0.1", "--port", "8181",
                                   "--project_id", "demo-peerless"], cwd=work, stdout=out, stderr=subprocess.STDOUT)
        try:
            for _ in range(120):
                if server.poll() is not None:
                    raise RuntimeError("Firestore emulator exited at startup")
                if "Dev App Server is now running" in log.read_text(errors="replace"):
                    break
                time.sleep(0.25)
            else:
                raise TimeoutError("Firestore emulator did not start within 30 seconds")
            subprocess.run([ROOT / f"scripts/test-{platform}-managed.sh", "--compat", device],
                           cwd=ROOT, check=True)
            if server.poll() is not None:
                raise RuntimeError("Firestore emulator exited during the test")
        except Exception:
            print(log.read_text(errors="replace"))
            raise
        finally:
            server.terminate()
            try:
                server.wait(timeout=10)
            except subprocess.TimeoutExpired:
                server.kill()
                server.wait()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("platform", choices=["android", "ios"])
    parser.add_argument("device", help="Android emulator serial or iOS simulator UDID")
    args = parser.parse_args()
    with tempfile.TemporaryDirectory(prefix="peerless-compat-") as directory:
        run(Path(directory), args.platform, args.device)
