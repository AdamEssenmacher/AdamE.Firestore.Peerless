"""Run a native macOS app from Peerless packages against a private Firestore emulator.

Restores one exact version from NuGet.org, or from a verified preview feed with --candidate."""
import argparse
import os
from pathlib import Path
import platform
import shutil
import signal
import subprocess
import tempfile

import preview
from physical_consumer import consumer

compat = consumer.compat
MAC = preview.CORE + ".macOS"
PUBLIC = """<configuration>
  <packageSources><clear /><add key="nuget" value="https://api.nuget.org/v3/index.json" /></packageSources>
</configuration>
"""


def build(version, work, candidate=None):
    """Follow the package's README in a directory outside the repository, with empty NuGet caches."""
    app = work / "app"
    fixtures = preview.ROOT / "tests/consumers"
    shutil.copytree(fixtures / "macOSApp", app, ignore=shutil.ignore_patterns("bin", "obj", ".build"))
    shutil.copy2(preview.ROOT / "global.json", app)
    cache = work / "packages"
    env = dict(os.environ, NUGET_PACKAGES=str(cache), NUGET_HTTP_CACHE_PATH=str(work / "http"))
    if candidate:
        # Only the candidate feed can supply Peerless.
        shutil.copy2(fixtures / "macOS/NuGet.Config", app)
        env["PEERLESS_FEED"] = str(candidate)
    else:
        (app / "NuGet.Config").write_text(PUBLIC)
    rid = {"arm64": "osx-arm64", "x86_64": "osx-x64"}[platform.machine()]
    options = [f"-p:PeerlessVersion={version}", f"-p:RuntimeIdentifier={rid}"]
    compat.run_command(["dotnet", "restore", *options], cwd=app, env=env)
    if candidate:
        for name in (preview.CORE, MAC):
            file = f"{name}.{version}.nupkg"
            restored = cache / name.lower() / version / file.lower()
            preview.check(restored.read_bytes() == (candidate / file).read_bytes(),
                          f"Unexpected artifact resolved for {name}")
    swift = subprocess.check_output(["dotnet", "msbuild", *options, "-getProperty:PeerlessMacSwiftPackage"],
                                    cwd=app, env=env, text=True).strip()
    # SwiftPM names a local package after its folder, so resolve the ../.. in the property first.
    env["PEERLESS_SWIFT_PACKAGE"] = str(Path(swift).resolve())
    compat.run_command(["swift", "build", "--package-path", "FirestoreHost", "-c", "release"], cwd=app, env=env)
    compat.run_command(["dotnet", "publish", "-c", "Release", *options], cwd=app, env=env)
    return app / "bin/Release/net11.0-macos" / rid / "Consumer.app"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("version")
    parser.add_argument("--candidate", type=Path, help="Consume an already verified Peerless preview directory")
    args = parser.parse_args()
    preview.check_version(args.version)
    signal.signal(signal.SIGTERM, compat.cancel)
    signal.signal(signal.SIGINT, compat.cancel)
    with tempfile.TemporaryDirectory(prefix="peerless-mac-consumer-") as directory:
        work = Path(directory).resolve()
        bundle = build(args.version, work, args.candidate and args.candidate.resolve())

        def launch(token):
            # Longer than the app's own limits, so that the app reports what it was waiting for.
            result = consumer.run([bundle / "Contents/MacOS/Consumer"], limit=450,
                                  env=dict(os.environ, CONSUMER_RUN=token))
            print(result)
            return result

        consumer.smoke("macOS", None, work, physical_launch=launch)
    compat.check_cancelled()
    print(f"macOS listeners passed with {args.version} from {args.candidate or 'NuGet.org'}")


if __name__ == "__main__":
    main()
