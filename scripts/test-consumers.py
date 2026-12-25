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
import sys
import tempfile
import time

spec = importlib.util.spec_from_file_location("compat", Path(__file__).with_name("test-compatibility.py"))
compat = importlib.util.module_from_spec(spec)
spec.loader.exec_module(compat)

PORT = 8383
BUNDLE = "com.adame.firestore.peerless.consumer"


def run(command, *, cleanup=False, limit=None, stderr=subprocess.STDOUT, **kwargs):
    # Capture to disk so a verbose logcat or inherited stdout cannot block polling.
    with tempfile.TemporaryFile() as output, compat.process_group(
        command, cleanup=cleanup, grace=0.25, stdout=output, stderr=stderr, **kwargs
    ) as child:
        start = time.monotonic()
        deadline = start + (limit or (15 if cleanup else 100))
        while child.poll() is None:
            if compat.cancelled:
                if not cleanup:
                    compat.check_cancelled()
                # Give uninstall a short chance even on cancellation, leaving time
                # for the JVM to release its port before CI escalates to SIGKILL.
                deadline = min(deadline, time.monotonic() + 0.5)
            if time.monotonic() >= deadline:
                raise subprocess.TimeoutExpired(command, round(deadline - start, 2))
            time.sleep(0.05)
        if not cleanup:
            compat.check_cancelled()
        output.seek(0)
        text = output.read().decode(errors="replace")
        if child.returncode:
            raise subprocess.CalledProcessError(child.returncode, command, output=text)
        return text


def uninstall(command):
    active_failure = sys.exc_info()[0] is not None
    try:
        # A busy CI simulator can take over 15 seconds to remove an app.
        run(command, cleanup=True, limit=60)
    except (OSError, subprocess.SubprocessError) as error:
        if not active_failure and not compat.cancelled:
            raise
        print(f"Uninstall also failed: {error}", file=sys.stderr)


def android(device, artifacts, token):
    adb = ["adb", "-s", device]
    abi = run([*adb, "shell", "getprop", "ro.product.cpu.abi"]).strip()
    rid = {"arm64-v8a": "android-arm64", "x86_64": "android-x64"}[abi]
    try:
        run([*adb, "install", "-r", artifacts / f"{rid}.apk"])
        return launch_android(adb, BUNDLE, token)
    finally:
        uninstall([*adb, "uninstall", BUNDLE])


def launch_android(adb, bundle, token):
    activity = run([*adb, "shell", "cmd", "package", "resolve-activity", "--brief", bundle])
    component = activity.strip().splitlines()[-1]
    if not re.fullmatch(re.escape(bundle) + r"/[A-Za-z0-9_.]+", component):
        raise RuntimeError("Expected the consumer launcher in the installed package")
    run([*adb, "shell", "am", "start", "-S", "-n", component, "--es", "run", token])
    deadline = time.monotonic() + 90
    while time.monotonic() < deadline:
        compat.check_cancelled()
        output = run([*adb, "logcat", "-d", "-v", "raw", "-s", "PeerlessConsumer:I"])
        if token in output:
            return output
        for _ in range(10):
            compat.check_cancelled()
            time.sleep(0.1)
    raise TimeoutError("No Android consumer result")


def ios(device, artifacts, token, work):
    ctl = ["xcrun", "simctl"]
    model = run([*ctl, "getenv", device, "SIMULATOR_MODEL_IDENTIFIER"]).strip()
    if not re.fullmatch(r"(?:iPhone|iPad)[0-9]+,[0-9]+", model):
        raise RuntimeError("Could not determine simulator family")
    run(["ditto", "-x", "-k", artifacts / "iossimulator-arm64.zip", work])
    try:
        run([*ctl, "install", device, work / "Consumer.app"])
        result = run([*ctl, "launch", "--console-pty", "--terminate-running-process", device, BUNDLE],
                     env=dict(os.environ, SIMCTL_CHILD_CONSUMER_RUN=token))
        if model.startswith("iPad") and not any(line.endswith("PEERLESS_IDIOM Pad") for line in result.splitlines()):
            raise RuntimeError("Consumer did not launch with native iPad presentation")
        return result
    finally:
        uninstall([*ctl, "uninstall", device, BUNDLE])


def smoke(device, artifacts, work, *, host="127.0.0.1", physical_launch=None):
    if physical_launch is None and not re.fullmatch(r"emulator-[0-9]+|[0-9A-Fa-f]{8}(?:-[0-9A-Fa-f]{4}){3}-[0-9A-Fa-f]{12}", device):
        raise SystemExit("Use emulator-<port> or an iOS simulator UDID")
    with socket.socket() as probe:
        probe.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
        probe.bind((host, PORT))

    # The JVM is private to this run. Only the seeded fixture collection is accessible.
    rules = work / "firestore.rules"
    rules.write_text("""rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {
    match /items/{id} {
      allow read: if true;
      allow write: if id == 'one';
    }
  }
}
""")
    token = secrets.token_hex(16)
    log = work / "firestore.log"
    command = ["java", "-jar", compat.emulator_jar(work), "--host", host, "--port", str(PORT),
               "--project_id", "demo-peerless-consumer", "--rules", rules]
    with log.open("wb") as out, compat.emulator_process(
        command, grace=0.5, cwd=work, stdout=out, stderr=subprocess.STDOUT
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
            if physical_launch is not None:
                result = physical_launch(token)
            elif device.startswith("emulator-"):
                result = android(device, artifacts, token)
            else:
                result = ios(device, artifacts, token, work)
            if physical_launch is None:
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


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("device")
    parser.add_argument("artifacts", type=Path)
    args = parser.parse_args()
    signal.signal(signal.SIGTERM, compat.cancel)
    signal.signal(signal.SIGINT, compat.cancel)
    try:
        with tempfile.TemporaryDirectory(prefix="peerless-smoke-") as directory:
            smoke(args.device, args.artifacts.resolve(), Path(directory))
    finally:
        compat.check_cancelled()


if __name__ == "__main__":
    main()
