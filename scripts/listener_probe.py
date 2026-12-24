"""Run a temporary standalone XCTest observer around one iOS lifecycle benchmark."""
from contextlib import contextmanager
import os
from pathlib import Path
import plistlib
import re
import shutil
import subprocess
import sys
import tempfile
import time
import uuid


def marker(platform, target, bundle, name, send=False):
    # One runner bundle per launch, one file per step. No benchmark or personal app files.
    if platform == "ios":
        folder = subprocess.check_output(["xcrun", "simctl", "get_app_container", target, bundle, "data"],
                                         text=True, stderr=subprocess.DEVNULL, timeout=10).strip()
        path = Path(folder) / "Documents" / name
        if send:
            path.write_text("ok")
        return path.is_file() and path.read_text() == "ok"
    with tempfile.TemporaryDirectory() as tmp:
        remote, local = f"Documents/{name}", str(Path(tmp) / name)
        if send:
            Path(local).write_text("ok")
        source, destination = (local, remote) if send else (remote, local)
        subprocess.run(["xcrun", "devicectl", "device", "copy", "to" if send else "from", "--device", target,
                        "--domain-type", "appDataContainer", "--domain-identifier", bundle,
                        "--source", source, "--destination", destination], check=True, capture_output=True, timeout=12)
        return send or Path(local).read_text() == "ok"


def wait(platform, target, bundle, name, process=None):
    deadline = time.monotonic() + 65
    while time.monotonic() < deadline:
        if process is not None and process.poll() is not None:
            break
        try:
            if marker(platform, target, bundle, name):
                return
        except (FileNotFoundError, subprocess.SubprocessError):
            pass
        time.sleep(0.5)
    if platform in ("iphone", "ipad") and name == "ready":
        raise RuntimeError("XCTest did not start. Check signing, unlock the device and check Enable UI Automation in Developer settings.")
    raise RuntimeError(f"XCTest did not confirm {name}.")


def xcode(platform, target):
    destination = "platform=iOS Simulator" if platform == "ios" else "platform=iOS"
    return ["xcodebuild", "-destination", destination + ",id=" + target, "-parallel-testing-enabled", "NO",
            "-collect-test-diagnostics", "never", "-jobs", "2"]


def observe(platform, target, runner, tmp):
    identifier = "com.adame.firestore.peerless.ListenerProbe." + uuid.uuid4().hex
    bundle = identifier + ".xctrunner"
    source = Path(__file__).parent
    shutil.copytree(source / "ListenerProbe.xcodeproj", tmp / "ListenerProbe.xcodeproj")
    shutil.copy(source / "ListenerProbe.m", tmp)
    build = xcode(platform, target) + [
        "-project", str(tmp / "ListenerProbe.xcodeproj"), "-scheme", "ListenerProbe",
        "-derivedDataPath", str(tmp), "PRODUCT_BUNDLE_IDENTIFIER=" + identifier, "build-for-testing"
    ]
    if platform in ("iphone", "ipad"):
        # Xcode-managed wildcard profiles cannot be used with manual signing. No provisioning updates.
        if not os.getenv("DEVELOPMENT_TEAM"):
            raise RuntimeError("Set DEVELOPMENT_TEAM for the signed XCTest observer.")
        build.extend(["CODE_SIGN_STYLE=Automatic", "DEVELOPMENT_TEAM=" + os.environ["DEVELOPMENT_TEAM"]])
    subprocess.run(build, check=True, timeout=180)
    plan, = (tmp / "Build/Products").glob("*.xctestrun")
    config = plistlib.loads(plan.read_bytes())
    test, = config["TestConfigurations"][0]["TestTargets"]
    if test["TestHostBundleIdentifier"] != bundle:
        raise RuntimeError("Unexpected XCTest bundle.")
    # Only install the signed test app. A DSTROOT requests an internal system-root install
    # on physical devices, which retail iOS does not support.
    test.pop("DSTROOTPath", None)
    test.update(SystemAttachmentLifetime="deleteAlways", UserAttachmentLifetime="deleteAlways",
                PreferredScreenCaptureFormat="none")
    plan.write_bytes(plistlib.dumps(config))
    # Do not start the XCTest clock during NativeAOT build, install or database reset.
    subprocess.run(runner, env=dict(os.environ, PEERLESS_PROBE_PLAN=str(plan)), check=True)


@contextmanager
def running(platform, target):
    """Called by the lifecycle driver only after the benchmark app launches."""
    plan = Path(os.environ["PEERLESS_PROBE_PLAN"])
    config = plistlib.loads(plan.read_bytes())
    test, = config["TestConfigurations"][0]["TestTargets"]
    bundle = test["TestHostBundleIdentifier"]
    if not re.fullmatch(r"com\.adame\.firestore\.peerless\.ListenerProbe\.[0-9a-f]{32}\.xctrunner", bundle):
        raise RuntimeError("Unexpected XCTest bundle.")
    tmp = plan.parents[2]
    cleanup = (["xcrun", "simctl", "uninstall", target, bundle] if platform == "ios" else
               ["xcrun", "devicectl", "device", "uninstall", "app", "--device", target, bundle])
    # The driver transcript may be shared. Keep Xcode's private target details out of it.
    process = subprocess.Popen(xcode(platform, target) + [
        "-xctestrun", str(plan), "-resultBundlePath", str(tmp / "report.xcresult"), "test-without-building"
    ], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    try:
        wait(platform, target, bundle, "ready", process)
        yield bundle
        if process.wait(timeout=60):
            raise RuntimeError("XCTest observer failed.")
    finally:
        try:
            if process.poll() is None:
                process.terminate()
                try:
                    process.wait(timeout=15)
                except subprocess.TimeoutExpired:
                    process.kill()
                    process.wait()
        finally:
            subprocess.run(cleanup, check=True, capture_output=True, timeout=25)


if __name__ == "__main__":
    try:
        with tempfile.TemporaryDirectory() as tmp:
            observe(sys.argv[1], sys.argv[2], sys.argv[3:], Path(tmp))
    except subprocess.SubprocessError as error:
        sys.exit("Lifecycle probe command failed: " + type(error).__name__)
    except RuntimeError as error:
        sys.exit(str(error))
