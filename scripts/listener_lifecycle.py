"""Host driver for the mobile benchmark apps. Called after the runner validates the demo emulator."""
from contextlib import nullcontext
import json
import os
import re
import subprocess
import sys
import time
from http.client import HTTPConnection
from pathlib import Path

BUNDLE = "com.adame.firestore.peerless.benchmarks"
# benchmarks/Shared/ListenerResult.cs: version v writes the document at v modulo this. The app checks the whole result
# in every callback, so a write of any other document fails the run.
DOCUMENTS = 100


def command(*args):
    return subprocess.run(args, check=True, capture_output=True, text=True, timeout=15).stdout


def coordinate(wait, background, foreground, write, pause=time.sleep, observe=None, thaw=None):
    """Only write after receiving the corresponding marker from this launch."""
    for cycle in range(1, 4):
        wait(f"away {cycle}")
        background()
        wait(f"transition {cycle} background")
        try:
            if observe:
                observe(cycle, "before")
            else:
                pause(6)
            wait(f"transition {cycle} background")
            write(2 * cycle)
            if observe:
                observe(cycle, "after")
        finally:
            if thaw:
                thaw()
        wait(f"transition {cycle} background")
        foreground()
        wait(f"transition {cycle} foreground")
        wait(f"converged {2 * cycle}")
        wait(f"transition {cycle} foreground")
        write(2 * cycle + 1)
    wait("passed rounds=3 version=7 registrations=5 disposed=5")


def check_transitions(lines, marker):
    # Read the entire transition prefix, not merely the presence of an earlier matching marker.
    expected = [f"lifecycle: transition {cycle} {state}"
                for cycle in range(1, 4) for state in ("background", "foreground")]
    if marker.startswith("transition "):
        count = expected.index(f"lifecycle: {marker}") + 1
    elif marker.startswith("converged "):
        count = int(marker.split()[1])
    elif marker.startswith("away "):
        count = 2 * (int(marker.split()[1]) - 1)
    else:
        count = len(expected)
    observed = [line for line in lines if line.startswith("lifecycle: transition ")]
    if observed != expected[:count]:
        raise RuntimeError(f"Unexpected lifecycle transitions at {marker}: {observed}")


def wait_for_marker(read, launch, marker):
    deadline = time.monotonic() + 75
    while time.monotonic() < deadline:
        try:
            lines = read().splitlines()
        except (FileNotFoundError, subprocess.CalledProcessError, subprocess.TimeoutExpired):
            lines = []
        if f"launchId: {launch}" in lines:
            if "outcome: failed" in lines:
                raise RuntimeError(f"App failed while waiting for {marker}")
            if f"lifecycle: {marker}" in lines:
                check_transitions(lines, marker)
                print(marker, flush=True)
                return
        time.sleep(0.5)
    raise TimeoutError(f"No {marker} for launch {launch}")


def frozen(dump, pid):
    # Restrict the flag to this exact process record. Even a filtered dumpsys contains other processes.
    for record in re.split(r"(?m)^\s*\*APP\* ", dump)[1:]:
        first = record.splitlines()[0]
        if f" {pid}:{BUNDLE}/" in first:
            flag = re.search(r"\bisFrozen=(true|false)\b", record)
            return flag is not None and flag[1] == "true"
    return False


def run(platform, target, launch, port, path, out, host):
    def adb(*args):
        return command("adb", "-s", target, "shell", *args)

    def read():
        if platform == "android":
            return adb("cat", path)
        if platform == "ios":
            return Path(path).read_text()
        local = Path(out) / "ios-console.txt"
        local.unlink(missing_ok=True)
        command("xcrun", "devicectl", "device", "copy", "from", "--device", target,
                "--domain-type", "appDataContainer", "--domain-identifier", BUNDLE,
                "--source", path, "--destination", str(local))
        data = local.read_text()
        local.unlink()
        return data

    def wait(marker):
        wait_for_marker(read, launch, marker)

    strict = os.environ.get("PEERLESS_REQUIRE_SUSPENSION") == "1"
    probe = None
    cycle = 0
    pid = None
    if strict and platform != "android":
        # The launchers use isolated Python. Only allow this script directory for the probe.
        sys.path.insert(0, str(Path(__file__).resolve().parent))
        import listener_probe as probe

    def observe(index, edge):
        if probe:
            if edge == "after":
                probe.marker(platform, target, bundle, f"written{index}", send=True)
            probe.wait(platform, target, bundle, f"{edge}{index}")
            method = "xctest"
        else:
            if edge == "before":
                # The previous foreground app can stay in LAST indefinitely. Never change global freezer policy.
                adb("am", "freeze", BUNDLE)
            deadline = time.monotonic() + 15
            while not frozen(adb("dumpsys", "activity", "processes", BUNDLE), pid):
                if edge == "after" or time.monotonic() >= deadline:
                    raise RuntimeError("Benchmark process not confirmed frozen.")
                time.sleep(0.5)
            method = "freezer"
        print(f"suspension {index} {edge} {method} {launch}", flush=True)

    def background():
        nonlocal cycle, pid
        cycle += 1
        if probe:
            probe.marker(platform, target, bundle, f"home{cycle}", send=True)
            return
        if platform == "android" and strict:
            pid = adb("pidof", BUNDLE).strip()
            if not pid.isdecimal():
                raise RuntimeError("Expected one benchmark process.")
        if platform == "android":
            adb("input", "keyevent", "KEYCODE_HOME")
        elif platform == "ios":
            command("xcrun", "simctl", "launch", target, "com.apple.Preferences")
        else:
            print("Press Home on the test device now.", flush=True)

    def foreground():
        if probe:
            probe.marker(platform, target, bundle, f"resume{cycle}", send=True)
        elif platform == "android":
            component = adb("cmd", "package", "resolve-activity", "--brief", BUNDLE).splitlines()[-1]
            if not component.startswith(BUNDLE + "/"):
                raise RuntimeError("Could not resolve the benchmark activity")
            adb("am", "start", "--activity-single-top", "-n", component)
        elif platform == "ios":
            command("xcrun", "simctl", "launch", target, BUNDLE)
        else:
            print("Reopen the running benchmark on the test device now.", flush=True)

    def write(version):
        # Use the same checked emulator as the runner. Never follow redirects or consult a system proxy.
        url = ("/v1/projects/demo-peerless/databases/(default)/documents/"
               f"lifecycle-{launch}/doc-{version % DOCUMENTS:05d}?updateMask.fieldPaths=version&currentDocument.exists=true")
        body = json.dumps({"fields": {"version": {"integerValue": str(version)}}})
        connection = HTTPConnection(host, int(port), timeout=10)
        try:
            connection.request("PATCH", url, body, {"Content-Type": "application/json", "Authorization": "Bearer owner"})
            response = connection.getresponse()
            if response.status != 200 or json.load(response)["fields"]["version"]["integerValue"] != str(version):
                raise RuntimeError(f"Emulator failed to confirm version {version} (HTTP {response.status})")
        finally:
            connection.close()
        print(f"emulator confirmed {version}", flush=True)

    def thaw():
        adb("am", "unfreeze", BUNDLE)

    with probe.running(platform, target) if probe else nullcontext() as bundle:
        coordinate(wait, background, foreground, write, observe=observe if strict else None,
                   thaw=thaw if strict and platform == "android" else None)


if __name__ == "__main__":
    try:
        run(*sys.argv[1:])
    except subprocess.SubprocessError as error:
        # Avoid storing a device UDID or unfiltered launch command in the host transcript.
        sys.exit("Lifecycle target command failed: " + type(error).__name__)
