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


def require(condition, detail):
    if not condition:
        raise ValueError(detail)


def check_android(root, payload, assembly, scratch):
    require(payload == (root / AAR).read_bytes(), "packaged AAR differs from Gradle output")
    with ZipFile(BytesIO(payload)) as aar:
        jar = scratch / "classes.jar"
        jar.write_bytes(aar.read("classes.jar"))
    for cls, count in [("PeerlessListeners", 2), ("FrameSink", 4)]:
        name = f"com.adame.firestore.peerless.{cls}"
        listing = subprocess.check_output(["javap", "-classpath", jar, "-s", name], text=True)
        methods = re.findall(r" (listen|on\w+)\([^\n]*\);\s+descriptor: (\S+)", listing)
        require(len(methods) == count, f"unexpected Java interface for {name}: {methods}")
        for method, descriptor in methods:
            # The managed [Register] attributes carry the corresponding JNI signatures.
            require(method.encode() in assembly and descriptor.encode() in assembly,
                    f"missing managed binding for {method}{descriptor}")


def check_ios(root, payload, assembly, scratch):
    source = (root / "src/AdamE.Firestore.Peerless.iOS/Native.cs").read_text()
    version = re.search(r"const int AbiVersion = (\d+);", source).group(1)
    entries = re.findall(r'EntryPoint = "(adame_peerless_\w+)"', source)
    require(entries and all(entry.encode() in assembly for entry in entries), "missing managed imports")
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
                for entry in entries:
                    require(f"_{entry}" in symbols.split(), f"{identifier}/{arch} missing {entry}")


def validate(root, archive, package, version):
    metadata = ET.fromstring(archive.read(f"{package}.nuspec")).find("{*}metadata")
    require(metadata.findtext("{*}id") == package and metadata.findtext("{*}version") == version,
            f"wrong package identity for {package}")
    platform = package.split(".")[-1]
    framework = {"Android": "net11.0-android37.0", "iOS": "net11.0-ios27.2",
                 "Peerless": "net11.0"}.get(platform)
    if framework is None:
        return
    prefix = f"lib/{framework}/"
    assembly = archive.read(prefix + package + ".dll")
    require(assembly.startswith(b"MZ"), "invalid assembly")
    with tempfile.TemporaryDirectory() as directory:
        if platform == "Android":
            check_android(root, archive.read(prefix + AAR.name), assembly, Path(directory))
        elif platform == "iOS":
            check_ios(root, archive.read(prefix + package + ".resources.zip"), assembly, Path(directory))
    print(f"Validated {package} {version} ({framework})")
