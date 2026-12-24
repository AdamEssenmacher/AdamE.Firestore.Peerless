#!/usr/bin/env python3
"""Physical M1 qualification. Preflight is read-only. Only run invokes the mobile runners."""
import argparse
import ipaddress
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import tempfile

from listener_evidence import APPLE, report, require, validate_phases

ROOT = Path(__file__).resolve().parents[1]


def output(*cmd):
    return subprocess.run(cmd, cwd=ROOT, check=True, text=True, capture_output=True, timeout=20).stdout.strip()


def apple(target, family, *, refresh=True):
    devices = json.loads(output("xcrun", "devicectl", "list", "devices", "--json-output",
                                "/dev/stdout", "--quiet"))["result"]["devices"]
    matches = []
    for device in devices:
        hw = device["hardwareProperties"]
        conn = device["connectionProperties"]
        if (hw.get("deviceType") == family and hw.get("reality") == "physical"
                and conn.get("transportType") == "wired" and conn.get("pairingState") == "paired"
                and (not target or hw["udid"] == target)):
            if conn.get("tunnelState") == "connected":
                matches.append(device)
            elif (refresh and target and conn.get("tunnelState") == "disconnected"
                  and device["deviceProperties"].get("developerModeStatus") == "enabled"):
                # Signing a build can outlast the Xcode tunnel. Only query the explicitly
                # chosen, wired device once. Revalidate all metadata from a fresh listing.
                output("xcrun", "devicectl", "device", "info", "details", "--device", target, "--quiet")
                return apple(target, family, refresh=False)
    require(len(matches) == 1, f"Select a single connected, paired USB {family} by UDID.")
    props = matches[0]["deviceProperties"]
    hw = matches[0]["hardwareProperties"]
    require(props.get("developerModeStatus") == "enabled" and props.get("ddiServicesAvailable"),
            f"Enable Developer Mode and prepare the {family} for development in Xcode.")
    return hw["udid"], hw["productType"], props["osVersionNumber"]


def android(target):
    # adb -d selects USB hardware and refuses ambiguous selections. Never fall back to the default serial.
    serial = output("adb", "-d", "get-serialno")
    require(serial and serial != "unknown" and not serial.startswith("emulator-") and (not target or serial == target),
            "Connect one authorized USB Android device matching the selected serial.")

    def prop(key):
        return output("adb", "-s", serial, "shell", "getprop", key)

    require(prop("ro.kernel.qemu") != "1" and prop("ro.boot.qemu") != "1"
            and prop("sys.boot_completed") == "1" and prop("ro.product.cpu.abi") == "arm64-v8a",
            "Expected booted Android arm64 hardware.")
    return serial, prop("ro.product.model"), prop("ro.build.version.sdk")


def hardware(platform, target):
    identity, model, version = android(target) if platform == "android" else apple(target, APPLE[platform])
    require(re.fullmatch(r"[a-zA-Z0-9._-]+", identity) and model, "Invalid hardware metadata.")
    require(re.fullmatch(r"\d+(?:\.\d+){0,2}", version), "Missing OS version.")
    if platform in APPLE:
        require(re.fullmatch(APPLE[platform] + r"\d+,\d+", model), "Invalid Apple hardware model.")
    else:
        require(int(version) >= 24 and "sdk_gphone" not in model.lower(), "Unsupported Android target.")
    return identity, model, version


def preflight(platform, target):
    identity, model, version = hardware(platform, target)
    system = {"android": "API", "iphone": "iOS", "ipad": "iPadOS"}[platform]
    print(f"{platform} physical USB device detected. {system} {version}.", file=sys.stderr)
    host = "127.0.0.1"
    if platform in APPLE:
        require(os.getenv("CODESIGN_KEY") and os.getenv("CODESIGN_PROVISION"),
                "Set CODESIGN_KEY and CODESIGN_PROVISION for the Apple benchmark.")
        host = os.getenv("LAN_HOST") or output("ipconfig", "getifaddr", "en0")
        ip = ipaddress.IPv4Address(host)
        require(ip.is_private and not ip.is_loopback and not ip.is_unspecified and not ip.is_link_local,
                "Set LAN_HOST to the private IPv4 address of this Mac on the test network.")
        require(host in output("ifconfig").split(), "LAN_HOST must be an address on this Mac.")
    port = os.getenv("FIRESTORE_PORT", "8181")
    hub = os.getenv("FIREBASE_HUB_PORT", "4501")
    for number in (port, hub):
        require(re.fullmatch(r"[1-9][0-9]{0,4}", number) and 1024 <= int(number) <= 65535
                and number not in {"8080", "9099", "4400"}, "Use dedicated, non-reserved emulator ports.")
    if platform == "android":
        for line in output("adb", "-s", identity, "reverse", "--list").splitlines():
            fields = line.split()
            if len(fields) >= 2 and fields[1] == f"tcp:{port}":
                require(fields[2:] == [f"tcp:{port}"], "An existing reverse mapping points elsewhere.")
    require(output("dotnet", "--version").startswith("11."), "The benchmark requires the .NET 11 SDK.")
    emulator = json.loads(output("curl", "--noproxy", "*", "-fsS", "--max-time", "5",
                                 f"http://{host}:{hub}/emulators"))
    require(emulator["firestore"]["port"] == int(port), "Firestore port differs from the emulator hub.")
    return identity, model, version, host, port


def evidence_folder(root):
    base = (root or Path.home() / ".peerless" / "qualification").expanduser().resolve()
    # resolve() can preserve alternate spellings on case-insensitive volumes.
    # Check filesystem identity before creating even a missing parent in the checkout.
    for ancestor in (base, *base.parents):
        try:
            inside = ancestor.samefile(ROOT)
        except FileNotFoundError:
            continue
        require(not inside, "Keep private evidence outside the checkout.")
    base.mkdir(mode=0o700, parents=True, exist_ok=True)
    return Path(tempfile.mkdtemp(prefix="listeners-", dir=base))


def run_suite(args):
    require(args.target and args.confirm_test_device, "run requires --target and --confirm-test-device.")
    require(0 <= args.seed <= 999999999, "Seed must be between 0 and 999999999.")
    if args.require_suspension and args.platform in APPLE:
        require(os.getenv("DEVELOPMENT_TEAM"), "Set DEVELOPMENT_TEAM for the signed XCTest observer.")
    require(not os.getenv("BUILD_ARGS"), "Unset BUILD_ARGS for repeatable qualification.")
    require(not output("git", "status", "--porcelain"), "Use a clean checkout for qualification.")
    commit = output("git", "rev-parse", "HEAD")
    device = preflight(args.platform, args.target)
    identity, model, version, host, port = device
    manifest = dict(platform=args.platform, model=model, os=version, commit=commit, seed=args.seed,
                    host=host, port=port, require_suspension=args.require_suspension)
    folder = evidence_folder(args.evidence_root)
    print(f"Private evidence directory: {folder}", file=sys.stderr, flush=True)
    env = dict(os.environ, FIRESTORE_PORT=port, LAN_HOST=host, ALLOW_DEVICE="1",
               PEERLESS_REQUIRE_SUSPENSION="1" if args.require_suspension else "0",
               BUILD_ARGS="-m:1", DOTNET_PROCESSOR_COUNT="3", JAVA_TOOL_OPTIONS="-XX:ActiveProcessorCount=3")
    for key in ("PEERLESS_EXPECT_STRESS", "PEERLESS_LIFECYCLE", "ALLOW_NO_VERIFY"):
        env.pop(key, None)
    for phase in ("stress", "lifecycle"):
        if phase == "lifecycle":
            stress = validate_phases(folder, manifest, ("stress",))
            save_report(folder / "stress.json", json.dumps(stress, indent=2, sort_keys=True) + "\n")
            require(preflight(args.platform, args.target) == device, "Target or emulator changed between runs.")
        require(output("git", "rev-parse", "HEAD") == commit and not output("git", "status", "--porcelain"),
                "The source tree changed during qualification.")
        env["RESULTS_DIR"] = str(folder / phase)
        cmd = [str(ROOT / "scripts" / f"run-listener-{phase}.sh"), args.platform, identity]
        if phase == "stress":
            cmd.extend(["full", str(args.seed)])
        print(f"Starting {phase}. Keep the device unlocked.", file=sys.stderr, flush=True)
        with (folder / f"{phase}.log").open("w") as log:
            with subprocess.Popen(cmd, cwd=ROOT, env=env, text=True, errors="replace",
                                  stdout=subprocess.PIPE, stderr=subprocess.STDOUT) as child:
                for line in child.stdout:
                    log.write(line)
                    log.flush()
                    if line.startswith(("Press Home on the test", "Reopen the running benchmark")):
                        print(line.strip(), file=sys.stderr, flush=True)
                require(child.wait() == 0, f"{phase} failed. Inspect the private log.")
    require(output("git", "rev-parse", "HEAD") == commit and not output("git", "status", "--porcelain"),
            "The source tree changed during qualification.")
    (folder / "manifest.json").write_text(json.dumps(manifest))
    return report(folder)


def save_report(destination, content):
    # Same-directory replacement keeps the last validated report intact on failure.
    temporary = None
    try:
        with tempfile.NamedTemporaryFile(mode="w", dir=destination.parent, delete=False) as temporary:
            temporary.write(content)
        os.replace(temporary.name, destination)
    except OSError:
        if temporary is not None:
            Path(temporary.name).unlink(missing_ok=True)
        raise AssertionError("Could not save report. Check the output directory and permissions.") from None


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    modes = parser.add_subparsers(required=True, dest="mode")
    for action in ("preflight", "run"):
        command = modes.add_parser(action)
        command.add_argument("platform", choices=("android", *APPLE))
        command.add_argument("--target", help="Exact Android serial or Apple device UDID")
        if action == "run":
            command.add_argument("--confirm-test-device", action="store_true",
                                 help="Install benchmark, reset demo data and exercise this dedicated device")
            command.add_argument("--require-suspension", action="store_true",
                                 help="Require OS observations around each background write. Installs and removes "
                                      "a separate signed XCTest runner on iPhone or iPad.")
            command.add_argument("--evidence-root", type=Path,
                                 help="Parent of new private run directory (default ~/.peerless/qualification)")
            command.add_argument("--seed", type=int, default=7501)
    replay = modes.add_parser("report")
    replay.add_argument("directory", type=Path)
    for command in (modes.choices["run"], replay):
        command.add_argument("--output", type=Path, help="Atomically replace the JSON report after validation")
    args = parser.parse_args()
    if args.mode == "preflight":
        preflight(args.platform, args.target)
        print("Preflight passed. No benchmark launched.")
        return
    result = run_suite(args) if args.mode == "run" else report(args.directory)
    content = json.dumps(result, indent=2, sort_keys=True) + "\n"
    if args.output:
        save_report(args.output, content)
    else:
        sys.stdout.write(content)


if __name__ == "__main__":
    try:
        main()
    except AssertionError as failure:
        sys.exit(str(failure))
    except subprocess.CalledProcessError as failure:
        sys.exit(f"{failure.cmd[0]} failed. Verify USB pairing, required tools, network and emulator configuration.")
    except (OSError, ValueError, TypeError, KeyError, RuntimeError, subprocess.TimeoutExpired):
        sys.exit("Device, network or artifact check failed. Review prerequisites and private logs.")
