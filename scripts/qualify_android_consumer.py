"""Verify an isolated NativeAOT package consumer on a dedicated USB Android phone."""
import argparse
import json
from pathlib import Path
import secrets
import signal
import subprocess
import sys
import tempfile

import preview
from physical_consumer import builder, consumer, verify_restore
from qualify_listeners import hardware, require


def launch(identity, bundle, apk, token):
    adb = ["adb", "-s", identity]
    port = f"tcp:{consumer.PORT}"
    packages = consumer.run([*adb, "shell", "pm", "list", "packages", "-u", bundle])
    require(not packages.strip(), "Expected an unused application ID.")
    consumer.compat.check_cancelled()
    # Do not interrupt adb between reserving the port and entering the cleanup block.
    consumer.run([*adb, "reverse", "--no-rebind", port, port], cleanup=True)
    try:
        consumer.compat.check_cancelled()
        try:
            consumer.run([*adb, "install", apk])
            return consumer.launch_android(adb, bundle, token)
        finally:
            consumer.uninstall([*adb, "uninstall", bundle])
    finally:
        release_mapping(adb, port)


def release_mapping(adb, port):
    active_failure = sys.exc_info()[0] is not None
    try:
        mappings = consumer.run([*adb, "reverse", "--list"], cleanup=True)
        require(any(line.split()[1:] == [port, port] for line in mappings.splitlines()),
                "USB mapping changed. Inspect it manually before retrying.")
        consumer.run([*adb, "reverse", "--remove", port], cleanup=True)
    except (OSError, subprocess.SubprocessError, AssertionError) as error:
        if not active_failure and not consumer.compat.cancelled:
            raise
        print(f"USB mapping cleanup also failed: {error}", file=sys.stderr)


def qualify(args, work):
    require(bool(args.target) == args.confirm_test_device, "Specify both --target and --confirm-test-device for installation.")
    candidate = args.feed.resolve()
    preview.verify(candidate, args.version, args.commit, args.digest)
    if args.target:
        target = hardware("android", args.target)
    bundle = consumer.BUNDLE + ".probe" + secrets.token_hex(12)
    artifacts = work / "artifacts"
    builder.build("Android", artifacts, work, "arm64", args.dependencies, candidate, usb_bundle=bundle)
    verify_restore(args, artifacts, "Android")
    apk = artifacts / "android-arm64.apk"
    actual = consumer.run(["apkanalyzer", "manifest", "application-id", apk], stderr=None).strip()
    require(actual == bundle, "Expected the unique application ID in the APK.")
    if not args.target:
        print("USB consumer build verified. No device selected or installed.")
        return

    def install(token):
        require(hardware("android", args.target) == target, "Device changed during preparation.")
        return launch(args.target, bundle, apk, token)

    consumer.smoke(args.target, artifacts, work, physical_launch=install)
    consumer.compat.check_cancelled()
    print(json.dumps(dict(model=target[1], api=target[2], version=args.version, commit=args.commit,
                          digest=args.digest, dependencies=args.dependencies, apk_sha256=preview.sha(apk),
                          result="passed"), sort_keys=True))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("feed", type=Path)
    parser.add_argument("version")
    parser.add_argument("commit")
    parser.add_argument("digest")
    parser.add_argument("--dependencies", choices=["minimum", "latest"], default="minimum")
    parser.add_argument("--target")
    parser.add_argument("--confirm-test-device", action="store_true")
    args = parser.parse_args()
    signal.signal(signal.SIGTERM, consumer.compat.cancel)
    signal.signal(signal.SIGINT, consumer.compat.cancel)
    with tempfile.TemporaryDirectory(prefix="peerless-usb-consumer-") as directory:
        qualify(args, Path(directory))
