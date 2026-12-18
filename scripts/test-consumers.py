"""Run the isolated NativeAOT package consumer on a dedicated emulator or simulator."""
import argparse
import importlib.util
import os
from pathlib import Path
import re
import secrets
import signal
import socket
import subprocess
import tempfile
import time

spec = importlib.util.spec_from_file_location("compat", Path(__file__).with_name("test-compatibility.py"))
compat = importlib.util.module_from_spec(spec)
spec.loader.exec_module(compat)

BUNDLE = "com.adame.firestore.peerless.consumer"


def run(command, **kwargs):
    return subprocess.check_output(command, timeout=100, stderr=subprocess.STDOUT, text=True, **kwargs)


def android(device, artifacts, token):
    adb = ["adb", "-s", device]
    abi = run([*adb, "shell", "getprop", "ro.product.cpu.abi"]).strip()
    rid = {"arm64-v8a": "android-arm64", "x86_64": "android-x64"}[abi]
    run([*adb, "install", "-r", artifacts / f"{rid}.apk"])
    try:
        activity = run([*adb, "shell", "cmd", "package", "resolve-activity", "--brief", BUNDLE])
        run([*adb, "shell", "am", "start", "-S", "-n", activity.splitlines()[-1], "--es", "run", token])
        deadline = time.monotonic() + 90
        while time.monotonic() < deadline:
            compat.check_cancelled()
            output = run([*adb, "logcat", "-d", "-v", "raw", "-s", "PeerlessConsumer:I"])
            if token in output:
                return output
            time.sleep(1)
        raise TimeoutError("No Android consumer result")
    finally:
        run([*adb, "uninstall", BUNDLE])


def ios(device, artifacts, token, work):
    ctl = ["xcrun", "simctl"]
    run(["ditto", "-x", "-k", artifacts / "iossimulator-arm64.zip", work])
    run([*ctl, "install", device, work / "Consumer.app"])
    try:
        return run([*ctl, "launch", "--console-pty", "--terminate-running-process", device, BUNDLE],
                   env=dict(os.environ, SIMCTL_CHILD_CONSUMER_RUN=token))
    finally:
        run([*ctl, "uninstall", device, BUNDLE])


def smoke(device, artifacts, work):
    if not re.fullmatch(r"emulator-[0-9]+|[0-9A-Fa-f]{8}(?:-[0-9A-Fa-f]{4}){3}-[0-9A-Fa-f]{12}", device):
        raise SystemExit("Use emulator-<port> or an iOS simulator UDID")
    with socket.socket() as probe:
        probe.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
        probe.bind(("127.0.0.1", 8383))

    # The JVM is private to this run. Only the seeded fixture collection is accessible.
    rules = work / "firestore.rules"
    rules.write_text("""rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {
    match /items/{id} { allow read, write: if true; }
  }
}
""")
    token = secrets.token_hex(16)
    log = work / "firestore.log"
    command = ["java", "-jar", compat.emulator_jar(work), "--host", "127.0.0.1", "--port", "8383",
               "--project_id", "demo-peerless-consumer", "--rules", rules]
    with log.open("wb") as out, compat.emulator_process(
        command, cwd=work, stdout=out, stderr=subprocess.STDOUT
    ) as server:
        try:
            for _ in range(120):
                compat.check_cancelled()
                if server.poll() is not None:
                    raise RuntimeError("Firestore emulator exited")
                if "Dev App Server is now running" in log.read_text(errors="replace"):
                    break
                time.sleep(0.25)
            else:
                raise TimeoutError("Firestore emulator startup timeout")
            if device.startswith("emulator-"):
                result = android(device, artifacts, token)
            else:
                result = ios(device, artifacts, token, work)
            print(result)
            compat.check_cancelled()
            # iOS prefixes stdout with a timestamp, process name and PID.
            outcomes = [line.split(f"CONSUMER {token} ", 1)[1] for line in result.splitlines()
                        if f"CONSUMER {token} " in line]
            if server.poll() is not None or outcomes != ["PASS"]:
                raise RuntimeError("Consumer smoke test failed")
        except Exception as error:
            if isinstance(error, subprocess.CalledProcessError):
                print(error.output)
            print(log.read_text(errors="replace"))
            raise


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("device")
    parser.add_argument("artifacts", type=Path)
    args = parser.parse_args()
    signal.signal(signal.SIGTERM, compat.cancel)
    signal.signal(signal.SIGINT, compat.cancel)
    with tempfile.TemporaryDirectory(prefix="peerless-smoke-") as directory:
        smoke(args.device, args.artifacts.resolve(), Path(directory))
