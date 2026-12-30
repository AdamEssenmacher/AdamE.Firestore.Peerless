"""Pack, validate and consume one platform entirely outside the repository build tree."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
from xml.sax.saxutils import escape
from zipfile import ZipFile

from local_version import local_version
from package_assets import validate

ROOT = Path(__file__).resolve().parents[1]
CORE = "AdamE.Firestore.Peerless"


# The latest row is intentionally pinned. Refresh it alongside the evidence in
# tests/consumers/README.md so CI changes only after a reviewed binding update.
BINDINGS = {
    "Android": ("AdamE.Firebase.Android.Firestore", "127.3.0-preview.1", "127.3.0-preview.1"),
    "iOS": ("AdamE.Firebase.iOS.CloudFirestore", "13.3.0.1", "13.3.0.1"),
}


def build(platform, out, work, emulator, dependencies, candidate=None, *, signed_bundle=None, usb_bundle=None):
    if signed_bundle and (platform != "iOS" or not candidate):
        raise ValueError("Signed Apple checks require a verified candidate feed")
    if usb_bundle and (platform != "Android" or not candidate or emulator != "arm64"):
        raise ValueError("USB checks require an Android arm64 candidate build")
    binding, minimum, latest = BINDINGS[platform]
    expected = {binding: latest if dependencies == "latest" else minimum}
    if platform == "Android":
        expected["Xamarin.Grpc.Core"] = "1.82.0.2"
    if out.exists() and any(out.iterdir()):
        raise SystemExit("Choose an empty output directory for the isolated consumer artifacts")
    package = CORE + "." + platform
    if candidate:
        # The release workflow checks the manifest digest before and after consumption.
        # This path never repacks or uses the global package cache.
        feed = candidate.resolve()
        version = json.loads((feed / "manifest.json").read_text())["version"]
        from preview import check_version
        check_version(version)
    else:
        # Named as scripts/pack-local.sh names a build, so a package copied to a feed sorts below public previews.
        # Unlike that script this one builds a tree with uncommitted changes, which the name then marks ".dirty":
        # in a feed, pack-local.sh would otherwise take the core package for its own build of the clean commit.
        version = local_version()
        feed = work / "feed"
        for name in (CORE, package):
            subprocess.run(["dotnet", "pack", "-m:1", f"src/{name}", "-c", "Release",
                            f"-p:Version={version}", "-o", feed], cwd=ROOT, check=True)
            with ZipFile(feed / f"{name}.{version}.nupkg") as archive:
                validate(ROOT, archive, name, version)

    app = work / "app"
    shutil.copytree(ROOT / "tests/consumers", app, ignore=shutil.ignore_patterns("bin", "obj"))
    shutil.copy2(ROOT / "global.json", app)
    # Keep the public sample synchronized with the source compiled and run below.
    sample = (app / "ItemListeners.cs").read_text().strip()
    for name in (CORE, package):
        with ZipFile(feed / f"{name}.{version}.nupkg") as archive:
            guide = archive.read("README.md").decode().replace("\r\n", "\n")
            if f"```csharp\n{sample}\n```" not in guide:
                raise RuntimeError(f"The README in {name} does not match the consumer example")
    cache = work / "packages"
    env = dict(os.environ, NUGET_PACKAGES=str(cache), NUGET_HTTP_CACHE_PATH=str(work / "http"))
    # Restrict Peerless to the just-validated feed. The SDK and bindings come from NuGet.
    (app / "NuGet.Config").write_text(f"""<configuration>
  <packageSources>
    <clear />
    <add key="local" value="{escape(str(feed))}" />
    <add key="nuget" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="local"><package pattern="{CORE}*" /></packageSource>
    <packageSource key="nuget"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>""")
    rids = ["android-arm64"] if platform == "Android" else ["iossimulator-arm64", "ios-arm64"]
    if platform == "Android" and emulator == "x64":
        rids.append("android-x64")
    if signed_bundle:
        rids = ["ios-arm64"]
    out.mkdir(parents=True, exist_ok=True)
    for rid in rids:
        simulator = rid == "iossimulator-arm64"
        args = ["dotnet", "build" if simulator else "publish", "-m:1", "-c", "Release", "-r", rid,
                f"-p:PeerlessVersion={version}", "-p:NuGetAudit=false"]
        if dependencies == "latest":
            args.append(f"-p:ConsumerFirestoreVersion={latest}")
        if usb_bundle:
            args.extend([f"-p:ApplicationId={usb_bundle}", "-p:PeerlessUsbConsumer=true"])
        if rid == "ios-arm64":
            args.extend(["-p:BuildIpa=false", "-p:ArchiveOnBuild=false"])
            if signed_bundle:
                args.extend([f"-p:ApplicationId={signed_bundle}", "-p:EnableCodeSigning=true",
                             "-p:CodesignKey=" + os.environ["CODESIGN_KEY"],
                             "-p:CodesignProvision=" + os.environ["CODESIGN_PROVISION"]])
            else:
                args.append("-p:EnableCodeSigning=false")
        subprocess.run(args, cwd=app / platform, env=env, check=True)
        for name in (CORE, package):
            file = f"{name}.{version}.nupkg"
            restored = cache / name.lower() / version / file.lower()
            if restored.read_bytes() != (feed / file).read_bytes():
                raise RuntimeError(f"Unexpected artifact resolved for {name}")
        assets = json.loads((app / platform / "obj/project.assets.json").read_text())
        if any(lib["type"] == "project" for lib in assets["libraries"].values()):
            raise RuntimeError("Consumer used a project reference")
        graph = sorted(name for name, lib in assets["libraries"].items() if lib["type"] == "package")
        for name, required in expected.items():
            if f"{name}/{required}" not in graph:
                raise RuntimeError(f"Expected {name} {required}, got {graph}")
        (out / f"{rid}-packages.txt").write_text("\n".join(graph) + "\n")
        output = app / platform / f"bin/Release/net11.0-{platform.lower()}" / rid
        if platform == "Android":
            apk, = (output / "publish").glob("*-Signed.apk")
            shutil.copy2(apk, out / f"{rid}.apk")
        else:
            subprocess.run(["ditto", "-c", "-k", "--keepParent", output / "Consumer.app",
                            out / f"{rid}.zip"], check=True)

    for artifact in feed.glob("*.nupkg"):
        shutil.copy2(artifact, out)
    for artifact in sorted(out.iterdir()):
        print(hashlib.sha256(artifact.read_bytes()).hexdigest(), artifact.name)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("platform", choices=["Android", "iOS"])
    parser.add_argument("out", type=Path)
    parser.add_argument("--emulator", choices=["arm64", "x64"], default="arm64")
    parser.add_argument("--dependencies", choices=["minimum", "latest"], default="minimum")
    parser.add_argument("--candidate", type=Path, help="Consume an already verified Peerless preview directory")
    args = parser.parse_args()
    with tempfile.TemporaryDirectory(prefix="peerless-consumer-") as directory:
        build(args.platform, args.out.resolve(), Path(directory), args.emulator, args.dependencies, args.candidate)
