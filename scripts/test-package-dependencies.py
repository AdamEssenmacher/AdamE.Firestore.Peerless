#!/usr/bin/env python3
"""Check the platform package's real manifest and restore behavior against a local feed."""
from io import BytesIO
from pathlib import Path
import os
import shutil
import subprocess
import sys
import tempfile
import time
import xml.etree.ElementTree as ET
from zipfile import ZipFile

from package_assets import AAR, XC, validate

ROOT = Path(__file__).resolve().parents[1]
CORE = "AdamE.Firestore.Peerless"
FIRESTORE = "AdamE.Firebase.Android.Firestore"
VERSION = "0.1.0-preview.dependencytest"


def pack(root, name, feed):
    subprocess.run(["dotnet", "pack", f"src/{name}", "-c", "Release",
                    f"-p:Version={VERSION}", "-o", feed], cwd=root, check=True)
    with ZipFile(feed / f"{name}.{VERSION}.nupkg") as archive:
        validate(root, archive, name, VERSION)


def check_repack(root, platform, package, feed):
    # Simulate a checkout with newer generated artifacts. Touch the iOS SDK's
    # own binding stamp too, so refreshing only the xcframework is insufficient.
    if platform == "Android":
        stale = [root / AAR]
    else:
        output = root / "src" / package / "bin/Release/net11.0-ios"
        removed = root / "ios/build/obj/iphonesimulator-arm64/Removed.o"
        subprocess.run(["xcrun", "--sdk", "iphonesimulator", "clang", "-target",
                        "arm64-apple-ios15.0-simulator", "-x", "c", "-c", "-", "-o", removed],
                       input="void obsolete_marker(void) {}", text=True, check=True)
        stale = [root / XC / "ios-arm64/libPeerlessShim.a", output / f"{package}.resources.zip"]
    for path in stale:
        path.write_bytes(b"stale shim")
    if platform == "iOS":
        stale.extend([root / XC / "Info.plist", output / f"{package}.resources.stamp"])
    future = time.time() + 3600
    for path in stale:
        os.utime(path, (future, future))
    skipped = subprocess.run(["dotnet", "pack", f"src/{package}", "--no-build", "-c", "Release",
                              "-o", feed], cwd=root, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True)
    if skipped.returncode == 0 or "must rebuild the native shim" not in skipped.stdout:
        sys.exit(f"Expected --no-build to fail for {package}: {skipped.stdout}")
    pack(root, package, feed)

    # GeneratePackageOnBuild suppresses NuGet's Build dependency. A direct
    # Pack must fail before deleting the binding archive. A real Build must work.
    args = [f"src/{package}", "-c", "Release", "--no-restore", f"-p:Version={VERSION}",
            "-p:GeneratePackageOnBuild=true", f"-p:PackageOutputPath={feed / 'build-triggered'}"]
    direct = subprocess.run(["dotnet", "pack", *args], cwd=root, stdout=subprocess.PIPE,
                            stderr=subprocess.STDOUT, text=True)
    if direct.returncode == 0 or "Use dotnet build with GeneratePackageOnBuild" not in direct.stdout:
        sys.exit(f"Expected direct GeneratePackageOnBuild pack to fail: {direct.stdout}")
    subprocess.run(["dotnet", "build", *args], cwd=root, check=True)
    with ZipFile(feed / "build-triggered" / f"{package}.{VERSION}.nupkg") as built:
        validate(root, built, package, VERSION)


def check_defects(root, platform, package, feed):
    suffix = {"Android": ".aar", "iOS": ".resources.zip", "macOS": ".m"}[platform]
    with ZipFile(feed / f"{package}.{VERSION}.nupkg") as archive:
        for defect in ("missing native asset", "version drift", "stale README", "stale icon", "wrong license",
                       "unscoped build file", "missing documentation"):
            broken = BytesIO()
            with ZipFile(broken, "w") as output:
                for name in archive.namelist():
                    if defect == "missing native asset" and name.endswith(suffix):
                        continue
                    if defect == "missing documentation" and name.endswith(".xml"):
                        continue
                    data = archive.read(name)
                    if defect == "version drift" and name.endswith(".nuspec"):
                        data = data.replace(VERSION.encode(), b"9.9.9")
                    if defect == "stale README" and name == "README.md":
                        data = b"outdated"
                    if defect == "stale icon" and name == "icon.png":
                        data = b"outdated"
                    if defect == "wrong license" and name.endswith(".nuspec"):
                        data = data.replace(b">MIT</license>", b">Apache-2.0</license>")
                    if defect == "unscoped build file" and name.startswith("build"):
                        name = f"{name.split('/')[0]}/{name.split('/')[-1]}"
                    output.writestr(name, data)
            with ZipFile(broken) as candidate:
                try:
                    validate(root, candidate, package, VERSION)
                except (KeyError, ValueError):
                    print(f"Rejected {defect} in {package}")
                else:
                    sys.exit(f"Accepted {defect} in {package}")
        # NuGet reads these folders as well as buildTransitive. A file in either installs the package for any framework.
        for folder in ("build", "buildMultiTargeting"):
            broken = BytesIO()
            with ZipFile(broken, "w") as output:
                for name in archive.namelist():
                    output.writestr(name, archive.read(name))
                output.writestr(f"{folder}/{package}.targets", b"<Project />")
            with ZipFile(broken) as candidate:
                try:
                    validate(root, candidate, package, VERSION)
                except ValueError as error:
                    if "unexpected build assets" not in str(error):
                        raise
                    print(f"Rejected extra {folder} asset in {package}")
                else:
                    sys.exit(f"Accepted extra {folder} asset in {package}")


def check(root, platform, feed):
    package = f"{CORE}.{platform}"
    pack(root, CORE, feed)
    pack(root, package, feed)
    # Keep the correct file name and package manifest but substitute a real
    # assembly from a different project.
    with ZipFile(feed / f"{CORE}.{VERSION}.nupkg") as core:
        swapped = BytesIO()
        with ZipFile(swapped, "w") as output:
            for name in core.namelist():
                data = core.read(name)
                if name.endswith(".dll"):
                    data = (root / "src" / package / "bin/Release" / f"net11.0-{platform.lower()}"
                            / f"{package}.dll").read_bytes()
                output.writestr(name, data)
        with ZipFile(swapped) as candidate:
            try:
                validate(root, candidate, CORE, VERSION)
            except ValueError as error:
                if "wrong managed assembly" not in str(error):
                    raise
                print(f"Rejected swapped DLL in {CORE}")
            else:
                sys.exit("Accepted swapped core DLL")

    if platform in ("Android", "iOS"):
        check_repack(root, platform, package, feed)
    check_defects(root, platform, package, feed)

    with ZipFile(feed / f"{package}.{VERSION}.nupkg") as archive:
        manifest = ET.fromstring(archive.read(f"{package}.nuspec"))
    expected = {CORE: f"[{VERSION}]"}
    conflicts = {CORE: "1.0.0"}
    if platform == "Android":
        expected[FIRESTORE] = "[127.3.0-preview.1,128.0.0)"
        conflicts[FIRESTORE] = "128.0.0"
        expected["Xamarin.Grpc.Core"] = "1.82.0.2"
    elif platform == "iOS":
        expected["AdamE.Firebase.iOS.CloudFirestore"] = "13.3.0.1"
        conflicts["AdamE.Firebase.iOS.CloudFirestore"] = "14.0.0"
    for name, constraint in expected.items():
        versions = [d.get("version", "").replace(" ", "") for d in manifest.findall(".//{*}dependency")
                    if d.get("id") == name]
        if versions != [constraint]:
            sys.exit(f"{package}: expected {name} {constraint}, found {versions}")

    # NuGet direct references can override transitive bounds. Consumers using NU1608
    # as an error must be able to detect either conflict before they build the app.
    project = feed / "Consumer.csproj"

    def restore(extra="", strict=True, framework=f"net11.0-{platform.lower()}"):
        project.write_text(f"""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>{framework}</TargetFramework>
    <WarningsAsErrors>{"NU1608" if strict else ""}</WarningsAsErrors>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="{package}" Version="{VERSION}" />
    {extra}
  </ItemGroup>
</Project>""")
        # Reuse only the packages restored to build Peerless. Keep fabricated
        # versions out of the developer's global NuGet cache.
        result = subprocess.run(["dotnet", "restore", project, "--source", feed, "--source", cache,
                                 "--packages", feed / "isolated", "-p:NuGetAudit=false", "--force"],
                                cwd=ROOT, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True)
        print(result.stdout)
        return result

    cache = subprocess.check_output(["dotnet", "nuget", "locals", "global-packages", "--list", "--force-english-output"],
                                    cwd=ROOT, text=True).strip().split(": ", 1)[1]
    # Plain net11.0 stands in for any unsupported framework. Its reference pack ships with the SDK.
    result = restore(framework="net11.0")
    if result.returncode == 0 or not any("NU1202" in line and package in line for line in result.stdout.splitlines()):
        sys.exit(f"Expected NU1202 when {package} is installed for an unsupported framework")
    restore().check_returncode()

    def resolve():
        result = subprocess.run(["dotnet", "msbuild", project, "-m:1", "-t:ResolvePackageAssets",
                                 "-p:Configuration=Release"], cwd=ROOT, text=True,
                                stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
        print(result.stdout)
        return result

    resolve().check_returncode()
    if platform == "macOS":
        # The property the README tells apps to use, evaluated from the restored package.
        swift = subprocess.check_output(["dotnet", "msbuild", project, "-getProperty:PeerlessMacSwiftPackage"],
                                        cwd=ROOT, stderr=subprocess.DEVNULL, text=True).strip()
        if not Path(swift).is_relative_to(feed / "isolated") or not (Path(swift) / "Package.swift").is_file():
            sys.exit(f"PeerlessMacSwiftPackage is not the restored Swift package: {swift!r}")
        print(f"PeerlessMacSwiftPackage resolved to {Path(swift).resolve()}")
    for name, version in conflicts.items():
        # Include a compile asset so ResolvePackageAssets exposes the overridden
        # version. No fixture code is loaded or executed.
        with ZipFile(feed / f"{name}.{version}.nupkg", "w") as archive:
            archive.writestr(f"lib/net11.0/{name}.dll", b"metadata-only test asset")
            archive.writestr(f"{name}.nuspec", f"""<package><metadata>
<id>{name}</id><version>{version}</version><authors>test</authors>
<description>Restore conflict fixture</description></metadata></package>""")
        reference = f'<PackageReference Include="{name}" Version="{version}" />'
        # The iOS dependency is a lower bound. There is no NU1608 for 14.x.
        if name != "AdamE.Firebase.iOS.CloudFirestore":
            result = restore(reference)
            if result.returncode == 0 or not any("NU1608" in line and f"{name} " in line and version in line
                                                 for line in result.stdout.splitlines()):
                sys.exit(f"Expected NU1608 for a direct reference to {name} {version}")

        if platform in ("Android", "iOS"):
            # Default restore permits the direct override. The package's buildTransitive
            # target must stop the consumer before compilation.
            restore(reference, strict=False).check_returncode()
            result = resolve()
            diagnostic = {FIRESTORE: "PEERLESS001", CORE: "PEERLESS002",
                          "AdamE.Firebase.iOS.CloudFirestore": "PEERLESS003"}[name]
            if not result.returncode or not any(diagnostic in line and version in line
                                                 for line in result.stdout.splitlines()):
                sys.exit(f"Expected {diagnostic} for a direct reference to {name} {version}")

    if platform == "Android":
        # Microsoft's bindings hold the same Java classes. Either one next to ours must stop the build here, with its
        # name, and one kept out of the app the way the README says must not.
        for name in ("Xamarin.Firebase.Firestore", "Xamarin.Firebase.ProtoliteWellKnownTypes"):
            with ZipFile(feed / f"{name}.99.0.0.nupkg", "w") as archive:
                archive.writestr(f"lib/net11.0/{name}.dll", b"metadata-only test asset")
                archive.writestr(f"{name}.nuspec", f"""<package><metadata>
<id>{name}</id><version>99.0.0</version><authors>test</authors>
<description>Duplicate binding fixture</description></metadata></package>""")
            restore(f'<PackageReference Include="{name}" Version="99.0.0" />').check_returncode()
            result = resolve()
            if not result.returncode or not any("PEERLESS004" in line and f"{name} 99.0.0" in line
                                                 for line in result.stdout.splitlines()):
                sys.exit(f"Expected PEERLESS004 with {name} in the app")
            restore(f'<PackageReference Include="{name}" Version="99.0.0" ExcludeAssets="all" />').check_returncode()
            resolve().check_returncode()


if __name__ == "__main__":
    if sys.argv[1:] not in (["Android"], ["iOS"], ["macOS"]):
        sys.exit(f"Usage: {sys.argv[0]} Android|iOS|macOS")
    with tempfile.TemporaryDirectory() as directory:
        # Confine stale artifacts to an isolated checkout even if a test is interrupted.
        root = Path(directory) / "sources"
        paths = subprocess.check_output(["git", "ls-files", "-z", "--cached", "--others",
                                         "--exclude-standard", "--", "src", "android", "ios",
                                         "macos", "Package.swift", "Directory.*.props", "global.json"],
                                        cwd=ROOT, text=True)
        for path in paths.rstrip("\0").split("\0"):
            if not (ROOT / path).is_file():
                continue
            (root / path).parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(ROOT / path, root / path)
        check(root, sys.argv[1], Path(directory) / "feed")
