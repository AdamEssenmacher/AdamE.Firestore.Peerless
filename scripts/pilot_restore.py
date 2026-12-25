"""Compare a mobile app's NuGet restore with a verified Peerless rehearsal or candidate."""
import argparse
import base64
import hashlib
import json
from pathlib import Path
import re
import zipfile

import preview
from preview import CORE, check

PLATFORMS = {"android-arm64": "Android", "ios-arm64": "iOS", "iossimulator-arm64": "iOS"}


def check_layout(names, package):
    folders = {n.split("/")[1] for n in names if n.startswith("lib/")}
    check(len(folders) == 1, "Expected one library framework")
    framework = folders.pop()
    guards = [n for n in names if n.startswith("buildTransitive/")]
    if package == CORE:
        check(framework == "net11.0" and not guards, "Unexpected core package layout")
    else:
        platform = package.rsplit(".", 1)[1].lower()
        check(re.fullmatch(rf"net11\.0-{platform}(?:\d+(?:\.\d+)*)?", framework),
              "Unexpected mobile library framework")
        native = "peerless-shim-release.aar" if platform == "android" else package + ".resources.zip"
        check(f"lib/{framework}/{native}" in names, "Missing native payload")
        # A root guard would apply to every framework. Accept only the guard scoped to lib's TFM.
        check(guards == [f"buildTransitive/{framework}/{package}.targets"], "Unexpected dependency guard")
    dll = f"lib/{framework}/{package}.dll"
    check(dll in names, "Missing Peerless assembly")
    return dll


def check_package(cache, package, version, metadata, assets, hashes):
    expected = f"{package}/{version}".lower()
    filename = f"{package}.{version}.nupkg"
    check(metadata["type"] == "package" and metadata["path"] == expected, "Unexpected package location")
    folder = cache / expected
    archive = folder / filename.lower()
    check(archive.resolve() == archive and preview.sha(archive) == hashes[filename],
          "Restored package differs from manifest")
    sha512 = base64.b64encode(hashlib.sha512(archive.read_bytes()).digest()).decode()
    check(sha512 == metadata["sha512"], "NuGet package digest mismatch")
    with zipfile.ZipFile(archive) as contents:
        names = [n for n in contents.namelist() if n.startswith(("lib/", "buildTransitive/")) and not n.endswith("/")]
        dll = check_layout(names, package)
        for name in names:
            if name.endswith(".xml"):  # NuGet can skip XML documentation.
                continue
            path = folder / name
            check(path.resolve() == path and path.read_bytes() == contents.read(name),
                  "Extracted package asset differs from archive")
        for section in ("compile", "runtime"):
            dlls = [n for n in assets[section] if n.endswith(".dll")]
            check(dlls == [dll],
                  "Missing or ambiguous Peerless assembly")


def report(feed, version, commit, digest, lock, cache, rid):
    check(re.fullmatch("[0-9a-f]{40}", commit), "Expected a full candidate commit")
    manifest = preview.verify(feed, version, commit, digest)
    data = json.loads(lock.read_text())
    cache = cache.resolve()
    folders = list(data["packageFolders"])
    check(len(folders) == 1 and Path(folders[0]).samefile(cache),
          "Expected a single matching package cache")
    check(rid in PLATFORMS, "Unsupported runtime")
    platform = PLATFORMS[rid]
    targets = [v for k, v in data["targets"].items()
               if re.fullmatch(rf"net11\.0-{platform.lower()}(?:\d+(?:\.\d+)*)?/{rid}", k)]
    check(len(targets) == 1, "Expected exactly one matching mobile target")
    target = targets[0]
    packages = [CORE, CORE + "." + platform]
    expected = {f"{pkg}/{version}" for pkg in packages}
    ids = {pkg.lower() for pkg in preview.PACKAGES}
    actual = {key for key in target if key.partition("/")[0].lower() in ids}
    check(actual == expected, "Unexpected Peerless versions in mobile app")
    for package in packages:
        key = f"{package}/{version}"
        check(target[key]["type"] == "package", "Expected a package, not a project reference")
        check_package(cache, package, version, data["libraries"][key], target[key], manifest["sha256"])

    # A comparison aid only. Neither app identity nor private dependency names are exported.
    others = sorted((key, data["libraries"][key]["sha512"]) for key, entry in target.items()
                    if entry["type"] == "package" and key not in expected)
    return dict(candidate=version, commit=commit, manifest_sha256=digest, runtime_identifier=rid,
                other_packages_sha256=hashlib.sha256(json.dumps(others).encode()).hexdigest(),
                verified_archives={name: manifest["sha256"][name]
                                   for name in (f"{pkg}.{version}.nupkg" for pkg in packages)})


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("feed", type=Path)
    parser.add_argument("version")
    parser.add_argument("commit")
    parser.add_argument("digest")
    parser.add_argument("lock", type=Path, help="Application project.assets.json")
    parser.add_argument("cache", type=Path, help="New isolated NUGET_PACKAGES directory used for this build")
    parser.add_argument("rid", choices=PLATFORMS)
    try:
        print(json.dumps(report(**vars(parser.parse_args())), indent=2, sort_keys=True))
    except (OSError, KeyError, TypeError, AttributeError, ValueError, zipfile.BadZipFile):
        parser.error("Could not verify the restored app packages. Check the candidate, cache and selected target.")
