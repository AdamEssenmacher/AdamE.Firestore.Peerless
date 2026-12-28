"""Validate the actual mobile binaries embedded alongside the managed assemblies."""
from io import BytesIO
from pathlib import Path
import plistlib
import re
import subprocess
import tempfile
from xml.etree import ElementTree as ET
from zipfile import ZipFile

AAR = Path("android/peerless-shim/build/outputs/aar/peerless-shim-release.aar")
XC = Path("ios/build/PeerlessShim.xcframework")
# Every folder NuGet reads build assets from. It matches these names without regard to case.
BUILD_FOLDERS = ("build/", "buildtransitive/", "buildmultitargeting/", "buildcrosstargeting/")


def require(condition, detail):
    if not condition:
        raise ValueError(detail)


def check_android(root, payload, assembly, scratch):
    require(payload == (root / AAR).read_bytes(), "packaged AAR differs from Gradle output")
    with ZipFile(BytesIO(payload)) as aar:
        jar = scratch / "classes.jar"
        jar.write_bytes(aar.read("classes.jar"))
    # PeerlessListeners: listen for a query and for a document, listenScheduled and dispatchStartNanos, plus the
    # query overloads of listen and listenScheduled that take which frames to send (changes-only frames, which the
    # public query listeners ask for by default, or full frames).
    for cls, count in [("PeerlessListeners", 6), ("FrameSink", 4)]:
        name = f"com.adame.firestore.peerless.{cls}"
        listing = subprocess.check_output(["javap", "-classpath", jar, "-s", name], text=True)
        methods = re.findall(r" (listen|listenScheduled|dispatchStartNanos|on\w+)\([^\n]*\);\s+descriptor: (\S+)", listing)
        require(len(methods) == count, f"unexpected Java interface for {name}: {methods}")
        for method, descriptor in methods:
            # The managed [Register] attributes carry the corresponding JNI signatures.
            require(method.encode() in assembly and descriptor.encode() in assembly,
                    f"missing managed binding for {method}{descriptor}")


def check_ios(root, payload, assembly, scratch):
    source = (root / "src/AdamE.Firestore.Peerless.iOS/Native.cs").read_text()
    match = re.search(r"const int AbiVersion = (\d+);", source)
    require(match, "Could not read AbiVersion from AdamE.Firestore.Peerless.iOS/Native.cs. "
                   "Check the constant declaration and update the ABI pattern in scripts/package_assets.py.")
    version = match.group(1)
    entries = re.findall(r'EntryPoint = "(adame_peerless_\w+)"', source)
    # With the NUL that ends a name in the assembly's metadata, so that an import whose name starts another's (as
    # adame_peerless_listen_query starts adame_peerless_listen_query_frames) is not found in the longer one.
    require(entries and all(entry.encode() + b"\0" in assembly for entry in entries), "missing managed imports")
    with ZipFile(BytesIO(payload)) as resources:
        ref = ET.fromstring(resources.read("manifest")).find("NativeReference")
        require(ref.get("Name") == XC.name and ref.findtext("Kind") == "Static"
                and ref.findtext("ForceLoad") == "true", "wrong binding manifest")
        plist = plistlib.loads(resources.read(f"{XC.name}/Info.plist"))
        slices = {item["LibraryIdentifier"]: item["SupportedArchitectures"]
                  for item in plist["AvailableLibraries"]}
        require(set(slices) == {"ios-arm64", "ios-arm64_x86_64-simulator"}, "missing iOS slice")
        for identifier, architectures in slices.items():
            prefix = f"{XC.name}/{identifier}"
            header = resources.read(f"{prefix}/Headers/PeerlessShim.h").decode()
            require(f"#define ADAME_PEERLESS_ABI_VERSION {version}" in header.splitlines(),
                    f"ABI mismatch in {identifier}")
            library = scratch / "libPeerlessShim.a"
            library.write_bytes(resources.read(f"{prefix}/{library.name}"))
            require(library.read_bytes() == (root / XC / identifier / library.name).read_bytes(),
                    f"stale packaged library in {identifier}")
            expected = {"arm64", "x86_64"} if identifier.endswith("-simulator") else {"arm64"}
            require(set(architectures) == expected, f"wrong architectures in {identifier}")
            for arch in architectures:
                symbols = subprocess.check_output(["xcrun", "nm", "-gU", "-arch", arch, library], text=True)
                require("_obsolete_marker" not in symbols.split(), f"removed object in {identifier}/{arch}")
                for entry in entries:
                    require(f"_{entry}" in symbols.split(), f"{identifier}/{arch} missing {entry}")


def check_macos(root, archive):
    # The app compiles these sources into its own host image, so they must match the managed assembly.
    folders = ("ios/PeerlessShim/src", "ios/PeerlessShim/include", "macos/PeerlessMacNative")
    # The package leaves out dotfiles such as a stray .DS_Store, and anything in a dot folder.
    sources = [root / "Package.swift", *(path for folder in folders for path in (root / folder).rglob("*")
                                         if path.is_file()
                                         and not any(part.startswith(".") for part in path.relative_to(root).parts))]
    expected = {f"swift/PeerlessMacNative/{path.relative_to(root).as_posix()}": path.read_bytes() for path in sources}
    packaged = {name: archive.read(name) for name in archive.namelist() if name.startswith("swift/")}
    require(packaged == expected, "packaged Swift package differs from its sources")


def validate(root, archive, package, version):
    metadata = ET.fromstring(archive.read(f"{package}.nuspec")).find("{*}metadata")
    require(metadata.findtext("{*}id") == package and metadata.findtext("{*}version") == version,
            f"wrong package identity for {package}")
    platform = package.split(".")[-1]
    repo = "https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless"
    source = metadata.find("{*}repository")
    license_node = metadata.find("{*}license")
    require(source is not None and source.get("type") == "git" and source.get("url") == repo
            and metadata.findtext("{*}projectUrl") == repo, f"wrong repository for {package}")
    require(license_node is not None and license_node.get("type") == "expression"
            and license_node.text == "MIT", f"wrong license for {package}")
    require("Firestore" in metadata.findtext("{*}description", ""), f"missing description for {package}")
    require(metadata.findtext("{*}icon") == "icon.png" and
            archive.read("icon.png") == (root / "src/icon.png").read_bytes(),
            f"missing or stale icon for {package}")
    readme = f"src/{package}/README.md" if platform == "macOS" else "src/MobileREADME.md"
    require(metadata.findtext("{*}readme") == "README.md" and
            archive.read("README.md") == (root / readme).read_bytes(),
            f"missing or stale README for {package}")
    tfm = "net11.0" if platform == "Peerless" else f"net11.0-{platform.lower()}"
    # Workloads add the platform version to the package's TFM folder.
    suffix = "" if platform == "Peerless" else r"(?:[0-9]+(?:\.[0-9]+)*)?"
    folders = {name.split("/")[1] for name in archive.namelist() if name.startswith("lib/")}
    require(len(folders) == 1 and re.fullmatch(re.escape(tfm) + suffix, next(iter(folders))),
            f"expected one lib/{tfm} folder for {package}, found {sorted(folders)}")
    framework = folders.pop()
    # A build file outside lib's framework folder makes NuGet accept unsupported frameworks. NuGet reads every build
    # folder, so a file in any of them counts.
    build = [name for name in archive.namelist() if name.lower().startswith(BUILD_FOLDERS)]
    expected = {"Android": [f"buildTransitive/{framework}/{package}.targets"],
                "iOS": [f"buildTransitive/{framework}/{package}.targets"],
                "macOS": [f"build/{framework}/{package}.props"]}.get(platform, [])
    require(build == expected, f"unexpected build assets in {package}: expected {expected}, found {build}")
    prefix = f"lib/{framework}/"
    require(prefix + package + ".xml" in archive.namelist(), f"missing XML documentation for {package}")
    assembly = archive.read(prefix + package + ".dll")
    built = root / "src" / package / "bin/Release" / tfm / f"{package}.dll"
    require(assembly == built.read_bytes(), f"wrong managed assembly in {package}")
    with tempfile.TemporaryDirectory() as directory:
        if platform == "Android":
            check_android(root, archive.read(prefix + AAR.name), assembly, Path(directory))
        elif platform == "iOS":
            check_ios(root, archive.read(prefix + package + ".resources.zip"), assembly, Path(directory))
        elif platform == "macOS":
            check_macos(root, archive)
    print(f"Validated {package} {version} ({framework})")
