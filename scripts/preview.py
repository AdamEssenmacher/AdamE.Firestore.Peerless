"""Build and verify a single Peerless preview. The manifest digest travels separately."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess
import time
from xml.etree import ElementTree as ET
from zipfile import ZipFile

from package_assets import validate

ROOT = Path(__file__).resolve().parents[1]
CORE = "AdamE.Firestore.Peerless"
PLATFORMS = (CORE + ".Android", CORE + ".iOS", CORE + ".macOS")
PACKAGES = (CORE, *PLATFORMS)
SUFFIXES = ("nupkg", "snupkg")


def check(condition, reason):
    if not condition:
        raise ValueError(reason)


def check_version(version):
    number = r"(?:0|[1-9][0-9]{0,8})"
    check(re.fullmatch(rf"{number}\.{number}\.{number}-preview\.[1-9][0-9]{{0,8}}", version),
          "Expected an explicit X.Y.Z-preview.N version, starting at preview.1")


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def output(*args):
    return subprocess.check_output(args, cwd=ROOT, text=True).strip()


def package_files(version):
    return [f"{name}.{version}.{ext}" for name in PACKAGES for ext in SUFFIXES]


def wait_for_index(version, packages):
    """Wait for NuGet's public index without retrying any push."""
    check_version(version)
    pending = list(packages)
    deadline = time.monotonic() + 2 * 60 * 60
    while pending and (remaining := deadline - time.monotonic()) > 0:
        package = pending[0]
        url = f"https://api.nuget.org/v3-flatcontainer/{package.lower()}/index.json"
        try:
            response = subprocess.check_output(
                ["curl", "-fsS", url], text=True, timeout=min(30, remaining))
            index = json.loads(response)
            versions = index.get("versions") if isinstance(index, dict) else None
            if isinstance(versions, list) and version in versions:
                print(f"{package} {version} is indexed.")
                pending.pop(0)
                continue
        except (subprocess.CalledProcessError, subprocess.TimeoutExpired, json.JSONDecodeError):
            # Includes an initial 404 for the first ever published version.
            pass
        time.sleep(max(0, min(30, deadline - time.monotonic())))
    if pending:
        raise TimeoutError(f"Could not confirm {version} for {', '.join(pending)} after two hours. "
                           "Stop and review partial publication.")


def build(directory, version, commit):
    check_version(version)
    check(output("git", "rev-parse", "HEAD") == commit, "Unexpected source revision")
    check(not output("git", "status", "--porcelain"), "Expected clean checkout")
    directory.mkdir(parents=True, exist_ok=False)
    for name in PACKAGES:
        subprocess.run(["dotnet", "pack", f"src/{name}", "-c", "Release", "-m:1",
                        f"-p:Version={version}", f"-p:RepositoryCommit={commit}",
                        "-p:ContinuousIntegrationBuild=true", "-p:IncludeSymbols=true",
                        "-p:SymbolPackageFormat=snupkg", "-o", directory], cwd=ROOT, check=True)
        with ZipFile(directory / f"{name}.{version}.nupkg") as archive:
            validate(ROOT, archive, name, version)
            metadata = ET.fromstring(archive.read(name + ".nuspec")).find("{*}metadata")
            check(metadata.find("{*}repository").get("commit") == commit, "Missing source revision")
            if name != CORE:
                deps = {d.get("id"): d.get("version") for d in metadata.findall(".//{*}dependency")}
                check(deps.get(CORE) == f"[{version}]", "Wrong core dependency")
        with ZipFile(directory / f"{name}.{version}.snupkg") as symbols:
            check(any(p.endswith("/" + name + ".pdb") for p in symbols.namelist()), "Missing symbols")
    manifest = {"commit": commit, "version": version, "sdk": output("dotnet", "--version"),
                "workloads": output("dotnet", "workload", "--version"),
                "xcode": output("xcodebuild", "-version"),
                "sha256": {p: sha(directory / p) for p in package_files(version)}}
    path = directory / "manifest.json"
    path.write_text(json.dumps(manifest, sort_keys=True, indent=2) + "\n")
    print("Manifest SHA-256", sha(path))
    verify(directory, version, commit, sha(path))


def verify(directory, version, commit, digest):
    check_version(version)
    files = package_files(version)
    check({p.name for p in directory.iterdir()} == set(files + ["manifest.json"]),
          "Missing or unexpected release files")
    check(all(p.is_file() and not p.is_symlink() for p in directory.iterdir()), "Expected regular files")
    path = directory / "manifest.json"
    raw = path.read_bytes()
    check(hashlib.sha256(raw).hexdigest() == digest, "Manifest digest mismatch")
    data = json.loads(raw)
    check(data["commit"] == commit and data["version"] == version, "Wrong candidate")
    check(data["sha256"] == {p: sha(directory / p) for p in files}, "Package or symbol hash mismatch")
    return data


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path)
    parser.add_argument("version")
    parser.add_argument("commit")
    operation = parser.add_mutually_exclusive_group(required=True)
    operation.add_argument("--build", action="store_true")
    operation.add_argument("--verify", metavar="MANIFEST_SHA256")
    args = parser.parse_args()
    if args.build:
        build(args.directory.resolve(), args.version, args.commit)
    else:
        verify(args.directory, args.version, args.commit, args.verify)
