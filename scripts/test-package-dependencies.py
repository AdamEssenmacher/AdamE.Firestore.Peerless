#!/usr/bin/env python3
"""Check the platform package's real manifest and restore behavior against a local feed."""
from pathlib import Path
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET
from zipfile import ZipFile

ROOT = Path(__file__).resolve().parents[1]
CORE = "AdamE.Firestore.Peerless"
FIRESTORE = "Xamarin.Firebase.Firestore"
VERSION = "0.1.0-preview.dependencytest"


def check(platform, feed):
    package = f"{CORE}.{platform}"
    for name in (CORE, package):
        subprocess.run(["dotnet", "pack", f"src/{name}", "-c", "Release",
                        f"-p:Version={VERSION}", "-o", feed], cwd=ROOT, check=True)

    with ZipFile(feed / f"{package}.{VERSION}.nupkg") as archive:
        manifest = ET.fromstring(archive.read(f"{package}.nuspec"))
    expected = {CORE: f"[{VERSION}]"}
    conflicts = {CORE: "1.0.0"}
    if platform == "Android":
        expected[FIRESTORE] = "[126.0.2.4,127.0.0)"
        conflicts[FIRESTORE] = "127.0.0"
    for name, constraint in expected.items():
        versions = [d.get("version", "").replace(" ", "") for d in manifest.findall(".//{*}dependency")
                    if d.get("id") == name]
        if versions != [constraint]:
            sys.exit(f"{package}: expected {name} {constraint}, found {versions}")

    # NuGet direct references can override transitive bounds. Consumers using NU1608
    # as an error must be able to detect either conflict before they build the app.
    project = feed / "Consumer.csproj"

    def restore(extra=""):
        project.write_text(f"""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0-{platform.lower()}</TargetFramework>
    <WarningsAsErrors>NU1608</WarningsAsErrors>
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
    restore().check_returncode()
    for name, version in conflicts.items():
        # Restore only needs package metadata for this intentionally incompatible version.
        with ZipFile(feed / f"{name}.{version}.nupkg", "w") as archive:
            archive.writestr(f"{name}.nuspec", f"""<package><metadata>
<id>{name}</id><version>{version}</version><authors>test</authors>
<description>Restore conflict fixture</description></metadata></package>""")
        result = restore(f'<PackageReference Include="{name}" Version="{version}" />')
        if result.returncode == 0 or not any("NU1608" in line and f"{name} " in line and version in line
                                             for line in result.stdout.splitlines()):
            sys.exit(f"Expected NU1608 for a direct reference to {name} {version}")


if __name__ == "__main__":
    if sys.argv[1:] not in (["Android"], ["iOS"], ["macOS"]):
        sys.exit(f"Usage: {sys.argv[0]} Android|iOS|macOS")
    with tempfile.TemporaryDirectory() as directory:
        check(sys.argv[1], Path(directory))
