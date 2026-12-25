"""Compare a mobile app's NuGet restore with a verified Peerless rehearsal or candidate."""
import argparse
import base64
import hashlib
import json
from pathlib import Path
import re
import zipfile

import preview
from package_assets import BUILD_FOLDERS
from preview import CORE, check

PLATFORMS = {"android-arm64": "Android", "ios-arm64": "iOS", "iossimulator-arm64": "iOS"}


def check_layout(names, package):
    folders = {n.split("/")[1] for n in names if n.startswith("lib/")}
    check(len(folders) == 1, "Expected one library framework")
    framework = folders.pop()
    guards = [n for n in names if n.lower().startswith(BUILD_FOLDERS)]
    guard = None
    if package == CORE:
        check(framework == "net11.0" and not guards, "Unexpected core package layout")
    else:
        platform = package.rsplit(".", 1)[1].lower()
        check(re.fullmatch(rf"net11\.0-{platform}(?:\d+(?:\.\d+)*)?", framework),
              "Unexpected mobile library framework")
        native = "peerless-shim-release.aar" if platform == "android" else package + ".resources.zip"
        check(f"lib/{framework}/{native}" in names, "Missing native payload")
        # A root guard, or a file in another build folder, would apply to every framework. Accept only the guard
        # scoped to lib's TFM.
        guard = f"buildTransitive/{framework}/{package}.targets"
        check(guards == [guard], "Unexpected dependency guard")
    dll = f"lib/{framework}/{package}.dll"
    check(dll in names, "Missing Peerless assembly")
    return dll, guard


def check_extracted(folder, package, filename, contents, required):
    """The build reads the extracted folder, not the archive. Refuse any file the archive did not supply."""
    packed = {n for n in contents.namelist() if not n.endswith("/")}
    # NuGet writes these beside the package's own files.
    own = {".nupkg.metadata", filename, filename + ".sha512", package.lower() + ".nuspec"}
    found = set()
    for path in sorted(folder.rglob("*")):
        name = path.relative_to(folder).as_posix()
        check(path.resolve() == path, f"Extracted package contains a link: {name}")
        if path.is_dir() or name in own:
            continue
        if name not in packed and name.endswith(".xml.zip") and name[:-4] in packed:
            # NUGET_XMLDOC_MODE=compress stores the packed XML documentation as a one-entry archive.
            with zipfile.ZipFile(path) as document:
                entries = document.namelist()
                check(entries == [Path(name[:-4]).name] and document.read(entries[0]) == contents.read(name[:-4]),
                      f"Compressed XML documentation differs from archive: {name}")
            continue
        check(name in packed, f"Unexpected file in extracted package: {name}")
        check(path.read_bytes() == contents.read(name), f"Extracted package asset differs from archive: {name}")
        found.add(name)
    missing = sorted(set(required) - found)
    check(not missing, f"Missing extracted package asset: {', '.join(missing)}")


def check_package(cache, package, version, metadata, assets, hashes):
    expected = f"{package}/{version}".lower()
    filename = f"{package}.{version}.nupkg".lower()
    check(metadata["type"] == "package" and metadata["path"] == expected, "Unexpected package location")
    folder = cache / expected
    archive = folder / filename
    check(archive.resolve() == archive and preview.sha(archive) == hashes[f"{package}.{version}.nupkg"],
          "Restored package differs from manifest")
    sha512 = base64.b64encode(hashlib.sha512(archive.read_bytes()).digest()).decode()
    check(sha512 == metadata["sha512"], "NuGet package digest mismatch")
    with zipfile.ZipFile(archive) as contents:
        names = [n for n in contents.namelist()
                 if (n.startswith("lib/") or n.lower().startswith(BUILD_FOLDERS)) and not n.endswith("/")]
        dll, guard = check_layout(names, package)
        # NuGet can skip XML documentation.
        check_extracted(folder, package, filename, contents, [n for n in names if not n.endswith(".xml")])
    for section in ("compile", "runtime"):
        dlls = [n for n in assets.get(section, {}) if n.endswith(".dll")]
        check(dlls == [dll], f"Missing or ambiguous Peerless assembly in the target's {section} assets")
    # With build assets excluded, NuGet lists a _._ placeholder here and never imports the guard.
    check(list(assets.get("build", {})) == ([guard] if guard else []),
          "Restored target does not import the dependency guard" if guard
          else "Unexpected build assets for the core package")


def sdk_packages(data, platform):
    """NuGet lists the packs the SDK downloads, such as the NativeAOT compiler and runtime, apart from the targets."""
    frameworks = [v for k, v in data["project"]["frameworks"].items()
                  if re.fullmatch(rf"net11\.0-{platform.lower()}(?:\d+(?:\.\d+)*)?", k)]
    check(len(frameworks) == 1, "Expected exactly one matching project framework")
    return sorted((entry["name"], entry["version"]) for entry in frameworks[0].get("downloadDependencies") or [])


def report(feed, version, commit, digest, lock, cache, rid):
    check(re.fullmatch("[0-9a-f]{40}", commit), "Expected a full candidate commit")
    manifest = preview.verify(feed, version, commit, digest)
    data = json.loads(lock.read_text())
    check(isinstance(data, dict) and {"targets", "libraries", "packageFolders"} <= set(data),
          "Expected an application project.assets.json")
    # A failed restore can leave the Peerless entries intact. NuGet's messages name dependencies, so print none.
    check(not any(isinstance(entry, dict) and str(entry.get("level")).lower() == "error"
                  for entry in data.get("logs") or []), "NuGet reported restore errors")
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
    fingerprint = json.dumps([others, sdk_packages(data, platform)]).encode()
    return dict(candidate=version, commit=commit, manifest_sha256=digest, runtime_identifier=rid,
                other_packages_sha256=hashlib.sha256(fingerprint).hexdigest(),
                verified_archives={name: manifest["sha256"][name]
                                   for name in (f"{pkg}.{version}.nupkg" for pkg in packages)})


def main(arguments=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("feed", type=Path)
    parser.add_argument("version")
    parser.add_argument("commit")
    parser.add_argument("digest")
    parser.add_argument("lock", type=Path, help="Application project.assets.json")
    parser.add_argument("cache", type=Path, help="New isolated NUGET_PACKAGES directory used for this build")
    parser.add_argument("rid", choices=PLATFORMS)
    options = vars(parser.parse_args(arguments))
    advice = "Check the candidate, cache and selected target."
    try:
        receipt = report(**options)
    except (ValueError, OSError, zipfile.BadZipFile) as error:
        # Each refusal names its check. None of these reasons names a private dependency.
        parser.error(f"Could not verify the restored app packages: {error}. {advice}")
    except (KeyError, TypeError, AttributeError) as error:
        # A missing key could be a private dependency, so name only the kind of fault.
        parser.error("Could not verify the restored app packages: the manifest or project.assets.json "
                     f"has an unexpected structure ({type(error).__name__}). {advice}")
    print(json.dumps(receipt, indent=2, sort_keys=True))


if __name__ == "__main__":
    main()
