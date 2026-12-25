"""Exercise restore checks and cancellation without touching an emulator, a real device or the Firebase cache."""
import base64
import hashlib
import importlib.util
import json
import io
import os
from pathlib import Path
import plistlib
import signal
from types import SimpleNamespace
import socket
import subprocess
import sys
import tempfile
import time
import unittest
import zipfile
from contextlib import redirect_stderr
from unittest.mock import patch
from xml.etree import ElementTree as ET

import pilot_restore as pilot
import qualify_apple_consumer as apple
import qualify_android_consumer as android

spec = importlib.util.spec_from_file_location("consumer", Path(__file__).with_name("test-consumers.py"))
consumer = importlib.util.module_from_spec(spec)
spec.loader.exec_module(consumer)


class PilotRestoreTests(unittest.TestCase):
    def prepare(self, rid="android-arm64", guard=None, extra=None):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        root = Path(temp.name)
        feed, self.cache, self.lock = root / "feed", root / "cache", root / "private-lock.json"
        feed.mkdir()
        version, commit = "0.1.0-preview.1", "a" * 40
        platform = pilot.PLATFORMS[rid]
        self.target = {"Private.App/1": {"type": "project"}, "Private.Binding/1": {"type": "package"}}
        libraries = {"Private.Binding/1": {"sha512": "digest"}}
        self.data = {"targets": {"net11.0-" + platform.lower() + "/" + rid: self.target},
                     "libraries": libraries, "packageFolders": {str(self.cache): {}},
                     "project": {"frameworks": {"net11.0-" + platform.lower(): {"downloadDependencies": [
                         {"name": "Microsoft.NETCore.App.Runtime.NativeAOT." + rid, "version": "[11.0.1, 11.0.1]"},
                         {"name": "runtime.osx-arm64.Microsoft.DotNet.ILCompiler", "version": "[11.0.1, 11.0.1]"}]}}}}
        for filename in pilot.preview.package_files(version):
            (feed / filename).touch()
        for package in (pilot.CORE, pilot.CORE + "." + platform):
            self.key = f"{package}/{version}"
            name = f"{package}.{version}.nupkg"
            self.folder = self.cache / self.key.lower()
            self.folder.mkdir(parents=True)
            framework = "net11.0"
            if package != pilot.CORE:
                framework += "-android37.0" if platform == "Android" else "-ios27.2"
            dll = f"lib/{framework}/{package}.dll"
            self.native = f"lib/{framework}/" + ("peerless-shim-release.aar" if platform == "Android"
                                             else package + ".resources.zip")
            self.lib = self.folder / "lib" / framework
            self.target[self.key] = {"type": "package", "compile": {dll: {}}, "runtime": {dll: {}}}
            with zipfile.ZipFile(feed / name, "w") as z:
                z.writestr(dll, b"managed")
                self.xml = dll[:-4] + ".xml"
                z.writestr(self.xml, b"<doc/>")
                if package != pilot.CORE:
                    z.writestr(self.native, b"native")
                    folder = f"buildTransitive/{framework}/" if guard is None else guard
                    self.scoped = f"buildTransitive/{framework}/"
                    z.writestr(folder + package + ".targets", b"targets")
                    # NuGet lists the selected buildTransitive file under the target's build assets.
                    self.target[self.key]["build"] = {folder + package + ".targets": {}}
                    if extra:
                        z.writestr(extra + package + ".targets", b"extra")
                z.extractall(self.folder)
            # NuGet's own files in a restored package folder.
            for own in (".nupkg.metadata", name.lower() + ".sha512", package.lower() + ".nuspec"):
                (self.folder / own).touch()
            self.archive = self.folder / name.lower()
            self.archive.write_bytes((feed / name).read_bytes())
            sha512 = base64.b64encode(hashlib.sha512(self.archive.read_bytes()).digest()).decode()
            libraries[self.key] = {"path": self.key.lower(), "type": "package", "sha512": sha512}
        manifest = feed / "manifest.json"
        hashes = {p.name: pilot.preview.sha(p) for p in feed.iterdir()}
        manifest.write_text(json.dumps({"commit": commit, "version": version, "sha256": hashes}))
        self.args = dict(feed=feed, version=version, commit=commit, digest=pilot.preview.sha(manifest),
                         lock=self.lock, cache=self.cache, rid=rid)

    def report(self):
        self.lock.write_text(json.dumps(self.data))
        return pilot.report(**self.args)

    def test_restore_fingerprint_omits_private_dependencies_and_paths(self):
        for rid in pilot.PLATFORMS:
            with self.subTest(rid=rid):
                self.prepare(rid)
                result = self.report()
                self.assertEqual(len(result["verified_archives"]), 2)
                self.assertNotIn("Private", json.dumps(result))
                self.assertNotIn(str(self.cache.parent), json.dumps(result))
                self.data["libraries"]["Private.Binding/1"]["sha512"] = "changed"
                self.assertNotEqual(result["other_packages_sha256"], self.report()["other_packages_sha256"])

    def test_restore_fingerprint_covers_packages_the_sdk_downloads(self):
        for rid in pilot.PLATFORMS:
            with self.subTest(rid=rid):
                self.prepare(rid)
                frameworks = self.data["project"]["frameworks"]
                selected = next(iter(frameworks.values()))
                original = self.report()["other_packages_sha256"]
                selected["downloadDependencies"].reverse()
                frameworks["net11.0-macos"] = {"downloadDependencies": [{"name": "Other", "version": "[1, 1]"}]}
                self.assertEqual(original, self.report()["other_packages_sha256"])
                for package in selected["downloadDependencies"]:
                    with self.subTest(package=package["name"]):
                        package["version"] = "[11.0.2, 11.0.2]"
                        self.assertNotEqual(original, self.report()["other_packages_sha256"])
                        package["version"] = "[11.0.1, 11.0.1]"
                # NuGet omits the list when the SDK downloads nothing.
                del selected["downloadDependencies"]
                self.assertNotEqual(original, self.report()["other_packages_sha256"])
                frameworks.pop("net11.0-" + pilot.PLATFORMS[rid].lower())
                with self.assertRaisesRegex(ValueError, "matching project framework"):
                    self.report()

    def test_guard_outside_the_lib_framework_folder_is_rejected(self):
        for rid in pilot.PLATFORMS:
            for guard in ("buildTransitive/", "buildTransitive/net10.0/", "buildTransitive/net11.0-ios19.0/", None):
                with self.subTest(rid=rid, guard=guard):
                    self.prepare(rid, guard=guard, extra=None if guard else "buildTransitive/")
                    with self.assertRaisesRegex(ValueError, "dependency guard"):
                        self.report()

    def test_build_asset_beside_the_scoped_guard_is_rejected(self):
        # NuGet reads these folders too. A file in one makes the package install for any framework.
        for rid in pilot.PLATFORMS:
            for folder in ("build/", "buildMultiTargeting/", "buildCrossTargeting/", "Build/"):
                with self.subTest(rid=rid, folder=folder):
                    self.prepare(rid, extra=folder)
                    with self.assertRaisesRegex(ValueError, "dependency guard"):
                        self.report()
        for folder in pilot.BUILD_FOLDERS:
            names = [f"lib/net11.0/{pilot.CORE}.dll", f"{folder}{pilot.CORE}.targets"]
            with self.subTest(folder=folder), self.assertRaisesRegex(ValueError, "core package layout"):
                pilot.check_layout(names, pilot.CORE)

    def test_failed_restore_is_rejected_without_naming_dependencies(self):
        self.prepare()
        self.data["logs"] = [{"code": "NU1603", "level": "Warning", "message": "Private.Binding 1 was not found."}]
        self.report()
        self.data["logs"].append({"code": "NU1101", "level": "Error", "libraryId": "Private.Missing",
                                  "message": "Unable to find package Private.Missing."})
        with self.assertRaises(ValueError) as refused:
            self.report()
        self.assertEqual(str(refused.exception), "NuGet reported restore errors")

    def test_compressed_xml_documentation_is_checked_against_the_archive(self):
        def compress(data=b"<doc/>", entry=None, name=None):
            # NUGET_XMLDOC_MODE=compress writes a one-entry archive in place of the XML file.
            self.prepare()
            xml = self.folder / self.xml
            xml.unlink()
            with zipfile.ZipFile(xml.with_name(name or xml.name + ".zip"), "w") as z:
                z.writestr(entry or xml.name, data)

        compress()
        self.report()
        self.prepare()
        (self.folder / self.xml).unlink()  # NUGET_XMLDOC_MODE=skip
        self.report()
        for fault in (dict(data=b"<doc>changed</doc>"), dict(entry="Other.xml")):
            compress(**fault)
            with self.subTest(fault=fault), self.assertRaisesRegex(ValueError, "Compressed XML documentation"):
                self.report()
        compress(name="Unrelated.xml.zip")
        with self.assertRaisesRegex(ValueError, "Unexpected file in extracted package"):
            self.report()

    def test_guard_cannot_validate_an_unrelated_library_framework(self):
        package = pilot.CORE + ".Android"
        for tfm in ("net11.0", "net11.0-ios27.2", "net11.0-android37.0/extra", "net11.0-androidtest"):
            names = [f"lib/{tfm}/{package}.dll", f"lib/{tfm}/peerless-shim-release.aar",
                     f"buildTransitive/{tfm}/{package}.targets"]
            with self.subTest(tfm=tfm), self.assertRaises(ValueError):
                pilot.check_layout(names, package)

    def test_target_that_does_not_import_the_guard_is_rejected(self):
        for rid in pilot.PLATFORMS:
            self.prepare(rid)
            guard = next(iter(self.target[self.key]["build"]))
            # ExcludeAssets="build;buildTransitive" leaves the placeholder. The files and assemblies still match.
            for build in ({self.scoped + "_._": {}}, {}, None, {guard: {}, "build/Other.targets": {}}):
                with self.subTest(rid=rid, build=build):
                    self.prepare(rid)
                    if build is None:
                        del self.target[self.key]["build"]
                    else:
                        self.target[self.key]["build"] = build
                    with self.assertRaisesRegex(ValueError, "does not import the dependency guard"):
                        self.report()
        self.prepare()
        self.target[pilot.CORE + "/0.1.0-preview.1"]["build"] = {"build/Other.targets": {}}
        with self.assertRaisesRegex(ValueError, "core package"):
            self.report()

    def test_files_only_in_the_extracted_folder_are_rejected(self):
        for rid in pilot.PLATFORMS:
            self.prepare(rid)
            package = self.key.partition("/")[0]
            for extra in (self.lib.relative_to(self.folder).as_posix() + "/extra.aar",
                          f"buildTransitive/{package}.targets", f"build/{package}.targets",
                          "runtimes/android-arm64/native/extra.so"):
                with self.subTest(rid=rid, extra=extra):
                    self.prepare(rid)
                    (self.folder / extra).parent.mkdir(parents=True, exist_ok=True)
                    (self.folder / extra).write_bytes(b"extra")
                    with self.assertRaisesRegex(ValueError, "Unexpected file in extracted package: " + extra):
                        self.report()
        self.prepare()
        (self.folder / self.native).unlink()
        (self.folder / self.native).symlink_to(self.archive)
        with self.assertRaisesRegex(ValueError, "contains a link"):
            self.report()
        self.prepare()
        (self.folder / self.native).unlink()
        with self.assertRaisesRegex(ValueError, "Missing extracted package asset"):
            self.report()

    def test_guard_path_packed_by_the_mobile_projects_passes_the_layout_check(self):
        # The verifier and the projects must agree on the layout. Workloads append the platform version.
        for platform, version in (("Android", "37.0"), ("iOS", "27.2")):
            package = pilot.CORE + "." + platform
            project = ET.parse(Path(pilot.preview.ROOT, "src", package, package + ".csproj"))
            framework = project.findtext(".//TargetFramework")
            guards = [item.get("PackagePath") for item in project.iter("None")
                      if item.get("Include").endswith("Peerless.Mobile.targets")]
            self.assertEqual(len(guards), 1)
            guard = guards[0].replace("$(TargetFramework)", framework).replace("$(TargetPlatformVersion)", version)
            guard = guard.replace("$(MSBuildProjectName)", package)
            native = "peerless-shim-release.aar" if platform == "Android" else package + ".resources.zip"
            with self.subTest(platform=platform, guard=guard):
                lib = f"lib/{framework}{version}/"
                self.assertEqual(pilot.check_layout([lib + package + ".dll", lib + native, guard], package),
                                 (lib + package + ".dll", guard))

    def test_command_line_names_the_failed_check(self):
        def arguments():
            self.lock.write_text(json.dumps(self.data))
            return [str(self.args[name]) for name in ("feed", "version", "commit", "digest", "lock", "cache", "rid")]

        def run():
            errors = io.StringIO()
            with redirect_stderr(errors), self.assertRaises(SystemExit) as stopped:
                pilot.main(arguments())
            self.assertEqual(stopped.exception.code, 2)
            return errors.getvalue()

        self.prepare()
        self.data["packageFolders"]["/another/cache"] = {}
        self.assertIn("Expected a single matching package cache", run())
        self.prepare()
        self.target[self.key]["build"] = {self.scoped + "_._": {}}
        self.assertIn("does not import the dependency guard", run())
        self.prepare()
        self.archive.unlink()
        self.assertIn(self.archive.name, run())
        self.prepare()
        del self.data["libraries"]["Private.Binding/1"]
        message = run()
        self.assertIn("unexpected structure (KeyError)", message)
        self.assertNotIn("Private", message)
        self.prepare()
        output = io.StringIO()
        with patch("sys.stdout", output):
            pilot.main(arguments())
        self.assertEqual(json.loads(output.getvalue())["candidate"], "0.1.0-preview.1")

    def test_mismatched_restore_is_rejected(self):
        for fault in ("commit", "digest", "cache", "rid", "sha512", "project", "version",
                      "platform", "dll", "archive", "native", "targets"):
            with self.subTest(fault=fault), self.assertRaises(ValueError):
                self.prepare()
                if fault == "commit":
                    self.args["commit"] = "b" * 40
                elif fault == "digest":
                    self.args["digest"] = "0" * 64
                elif fault == "cache":
                    self.args["cache"] = self.cache.parent
                elif fault == "rid":
                    self.args["rid"] = "ios-arm64"
                elif fault == "sha512":
                    self.data["libraries"][self.key]["sha512"] = "wrong"
                elif fault == "project":
                    self.target[self.key]["type"] = "project"
                elif fault == "version":
                    self.target[pilot.CORE + "/0.1.0-preview.2"] = {}
                elif fault == "platform":
                    self.target[pilot.CORE + ".iOS/0.1.0-preview.1"] = {}
                elif fault == "dll":
                    self.target[self.key]["runtime"] = {}
                elif fault == "archive":
                    self.archive.write_bytes(b"wrong")
                elif fault == "native":
                    (self.folder / self.native).write_bytes(b"wrong")
                elif fault == "targets":
                    next((self.folder / "buildTransitive").rglob("*.targets")).write_bytes(b"wrong")
                self.report()


class ConsumerTests(unittest.TestCase):
    def test_usb_requires_explicit_consent_and_verified_manifest(self):
        with tempfile.TemporaryDirectory() as folder, patch.object(android, "hardware") as hardware:
            args = SimpleNamespace(target="phone", confirm_test_device=False, feed=Path(folder),
                                   version="0.1.0-preview.1", commit="a"*40, digest="0"*64)
            with self.assertRaises(AssertionError):
                android.qualify(args, Path(folder))
            args.confirm_test_device = True
            with self.assertRaisesRegex(ValueError, "Missing or unexpected"):
                android.qualify(args, Path(folder))
            args.target = None
            with self.assertRaises(AssertionError):
                android.qualify(args, Path(folder))
            hardware.assert_not_called()

    def test_usb_validates_target_packages_and_unique_apk_before_launch(self):
        for fault in ("restore", "package", "change", "build-only", "ok"):
            with self.subTest(fault=fault), tempfile.TemporaryDirectory() as folder, \
                    patch.object(android.preview, "verify") as verify, patch.object(android.builder, "build") as build, \
                    patch.object(android, "hardware") as hardware, patch.object(android, "launch") as launch, \
                    patch.object(android.secrets, "token_hex", return_value="id"), \
                    patch.object(android.consumer, "run") as run, patch.object(android.consumer, "smoke") as smoke:
                work = Path(folder)
                artifacts = work / "artifacts"
                artifacts.mkdir()
                (artifacts / "android-arm64.apk").write_bytes(b"apk")
                deploy = fault != "build-only"
                args = SimpleNamespace(target="phone" if deploy else None, confirm_test_device=deploy,
                                       feed=work, version="v", commit="c", digest="d", dependencies="minimum")
                device = ("phone", "Pixel", "37")
                hardware.side_effect = [device, () if fault == "change" else device]
                hashes = {}
                for suffix in ("", ".Android"):
                    package = artifacts / f"{android.builder.CORE}{suffix}.v.nupkg"
                    package.write_bytes(b"package")
                    hashes[package.name] = android.preview.sha(package)
                if fault == "restore":
                    package.write_bytes(b"different")
                verify.return_value = {"sha256": hashes}
                name = android.consumer.BUNDLE + ".probeid"
                run.return_value = "other" if fault == "package" else name
                smoke.side_effect = lambda *a, **kw: kw["physical_launch"]("run")
                if fault in ("ok", "build-only"):
                    android.qualify(args, work)
                    self.assertEqual(build.call_args.kwargs["usb_bundle"], name)
                    self.assertIsNone(run.call_args.kwargs["stderr"])
                    self.assertEqual(verify.call_count, 2)
                else:
                    with self.assertRaises(AssertionError):
                        android.qualify(args, work)
                if not deploy:
                    hardware.assert_not_called()
                    smoke.assert_not_called()
                self.assertEqual(launch.call_count, int(fault == "ok"))

    def test_usb_preserves_existing_resources_and_cleans_up_on_failure(self):
        bundle = "example.probe"
        port = f"tcp:{android.consumer.PORT}"
        for fault in ("collision", "reserved", "install", "component", "changed", "cancel", "ok"):
            with self.subTest(fault=fault), patch.object(android.consumer, "run") as run:
                calls = []
                def adb(command, **kwargs):
                    self.assertEqual(command[:3], ["adb", "-s", "phone"])
                    calls.append(command[3:])
                    if "packages" in command:
                        return "package:" + bundle if fault == "collision" else ""
                    if "--no-rebind" in command and fault == "reserved":
                        raise subprocess.CalledProcessError(1, command)
                    if "install" in command and fault == "install":
                        raise RuntimeError("install")
                    if "resolve-activity" in command:
                        return ("other" if fault == "component" else bundle) + "/.Main"
                    if "logcat" in command:
                        if fault == "cancel":
                            raise SystemExit(130)
                        return "CONSUMER token PASS"
                    if "--list" in command:
                        return f"usb {port} " + ("tcp:1234" if fault == "changed" else port)
                    return ""
                run.side_effect = adb
                if fault == "ok":
                    self.assertEqual(android.launch("phone", bundle, Path("file.apk"), "token"), "CONSUMER token PASS")
                else:
                    with self.assertRaises((AssertionError, RuntimeError, subprocess.CalledProcessError, SystemExit)):
                        android.launch("phone", bundle, Path("file.apk"), "token")
                acquired = fault not in ("collision", "reserved")
                self.assertEqual(["uninstall", bundle] in calls, acquired)
                self.assertEqual(["reverse", "--remove", port] in calls, acquired and fault != "changed")
                if acquired:
                    self.assertIn(["reverse", "--no-rebind", port, port], calls)
                if fault == "component":
                    self.assertFalse(any("start" in call for call in calls))


    def test_usb_cleanup_preserves_primary_failure_and_cancellation(self):
        for cleanup in ("list", "mapping", "remove"):
            for primary in (SystemExit(130), subprocess.CalledProcessError(1, "install", output="unplugged")):
                with self.subTest(cleanup=cleanup, primary=primary), patch.object(android.consumer, "run") as run, \
                        patch("sys.stderr", new_callable=io.StringIO) as log:
                    failure = subprocess.CalledProcessError(1, "reverse")
                    mappings = "usb tcp:8383 tcp:8383"
                    run.side_effect = ["", "", primary, "", failure if cleanup == "list" else
                                       "" if cleanup == "mapping" else mappings, failure]
                    with self.assertRaises(type(primary)) as error:
                        android.launch("phone", "example.probe", Path("file.apk"), "token")
                    self.assertIs(error.exception, primary)
                    self.assertIn("USB mapping cleanup also failed", log.getvalue())

    def test_manifest_parser_can_keep_jvm_diagnostics_out_of_stdout(self):
        code = "import sys; print('Picked up JAVA_TOOL_OPTIONS', file=sys.stderr); print('example.probe')"
        with tempfile.TemporaryFile() as errors:
            actual = android.consumer.run([sys.executable, "-c", code], stderr=errors)
            self.assertEqual(actual.strip(), "example.probe")
            errors.seek(0)
            self.assertIn(b"JAVA_TOOL_OPTIONS", errors.read())

    def test_signed_consumer_requires_explicit_install_consent_and_approved_bytes(self):
        for target, consent in (("tablet", False), (None, True)):
            with patch.object(apple, "hardware") as hardware, self.assertRaises(AssertionError):
                apple.qualify(SimpleNamespace(target=target, confirm_test_device=consent), None)
            hardware.assert_not_called()
        with tempfile.TemporaryDirectory() as folder, patch.object(apple, "hardware") as hardware, \
                patch.dict(os.environ, CODESIGN_KEY="local", CODESIGN_PROVISION="local"):
            args = SimpleNamespace(target="tablet", confirm_test_device=True, feed=Path(folder),
                                   version="0.1.0-preview.1", commit="a"*40, digest="0"*64)
            with self.assertRaisesRegex(ValueError, "Missing or unexpected"):
                apple.qualify(args, Path(folder))
            hardware.assert_not_called()

    def test_signed_consumer_rechecks_artifacts_and_device_before_install(self):
        for fault in ("hash", "family", "signature", "device", "network", "build-only", "ok"):
            with self.subTest(fault=fault), tempfile.TemporaryDirectory() as folder, \
                    patch.dict(os.environ, CODESIGN_KEY="local", CODESIGN_PROVISION="local"), \
                    patch.object(apple.preview, "verify") as verify, patch.object(apple.builder, "build"), \
                    patch.object(apple, "hardware") as hardware, patch.object(apple, "lan_address") as network, \
                    patch.object(apple.secrets, "token_hex", return_value="id"), \
                    patch.object(apple.consumer, "run") as run, patch.object(apple.consumer, "smoke") as smoke, \
                    patch.object(apple, "launch") as launch:
                work = Path(folder)
                deploy = fault != "build-only"
                args = SimpleNamespace(target="tablet" if deploy else None, confirm_test_device=deploy,
                                       platform="ipad", feed=work, version="v", commit="c", digest="d",
                                       dependencies="minimum")
                device = ("tablet", "iPad16,1", "27.2.1")
                hardware.side_effect = [device, () if fault == "device" else device]
                network.side_effect = ["192.168.0.5", "192.168.0.6" if fault == "network" else "192.168.0.5"]
                hashes = {}
                (work / "artifacts").mkdir()
                for suffix in ("", ".iOS"):
                    package = work / "artifacts" / f"{apple.builder.CORE}{suffix}.v.nupkg"
                    package.write_bytes(b"package")
                    hashes[package.name] = apple.preview.sha(package)
                if fault == "hash":
                    package.write_bytes(b"different")
                verify.return_value = {"sha256": hashes}
                (work / "Consumer.app").mkdir()
                (work / "Consumer.app/Info.plist").write_bytes(plistlib.dumps({
                    "CFBundleIdentifier": apple.consumer.BUNDLE + ".probeid",
                    "UIDeviceFamily": [1] if fault == "family" else [1, 2]}))
                if fault == "signature":
                    run.side_effect = ["", subprocess.CalledProcessError(1, "codesign")]
                smoke.side_effect = lambda *a, **kw: kw["physical_launch"]("run")
                if fault in ("ok", "build-only"):
                    apple.qualify(args, work)
                    self.assertEqual(verify.call_count, 2)
                    self.assertEqual(run.call_args.args[0][:4], ["codesign", "--verify", "--deep", "--strict"])
                else:
                    with self.assertRaises((AssertionError, subprocess.CalledProcessError)):
                        apple.qualify(args, work)
                if not deploy:
                    hardware.assert_not_called()
                    smoke.assert_not_called()
                self.assertEqual(launch.call_count, int(fault == "ok"))

    def test_signed_consumer_refuses_wildcard_public_and_unassigned_hosts(self):
        with patch.object(apple, "output", return_value="inet 192.168.0.5 netmask"):
            for addr in ("0.0.0.0", "127.0.0.1", "192.168.0.6", "8.8.8.8", "169.254.1.2"):
                with patch.dict(os.environ, LAN_HOST=addr), self.assertRaises(AssertionError):
                    apple.lan_address()
            with patch.dict(os.environ, LAN_HOST="192.168.0.5"):
                self.assertEqual(apple.lan_address(), "192.168.0.5")

    def test_signed_consumer_only_removes_its_own_bundle_on_failure(self):
        for failure in ("install", "launch", "phone", "ok"):
            with self.subTest(failure=failure), patch.object(apple.consumer, "run") as run, \
                    patch.object(apple.consumer, "uninstall") as uninstall:
                name = "com.adame.firestore.peerless.consumer.probetest"
                run.side_effect = [RuntimeError("install") if failure == "install" else "",
                                   RuntimeError("launch") if failure == "launch" else
                                   "PEERLESS_IDIOM Phone" if failure == "phone" else "PEERLESS_IDIOM Pad"]
                args = ("tablet", name, Path("app"), "192.168.0.5", "fresh", "Pad")
                if failure == "ok":
                    self.assertIn("Pad", apple.launch(*args))
                else:
                    with self.assertRaises((RuntimeError, AssertionError)):
                        apple.launch(*args)
                uninstall.assert_called_once_with(["xcrun", "devicectl", "device", "uninstall", "app",
                                                   "--device", "tablet", name])

    def test_consumer_rejects_unknown_model_before_install(self):
        for model in ("", "unknown", "iPhone"):
            with patch.object(consumer, "run", return_value=model) as run, self.assertRaisesRegex(RuntimeError, "simulator family"):
                consumer.ios("udid", Path(), "token", Path())
            self.assertEqual(run.call_count, 1)

    def test_ipad_consumer_requires_native_presentation(self):
        for idiom in ("Pad", "Phone", ""):
            with self.subTest(idiom=idiom), patch.object(consumer, "run") as run:
                run.side_effect = ["iPad16,1", "", "", f"timestamp PEERLESS_IDIOM {idiom}\r\n", ""]
                if idiom == "Pad":
                    self.assertIn("PEERLESS_IDIOM Pad", consumer.ios("udid", Path(), "token", Path()))
                else:
                    with self.assertRaisesRegex(RuntimeError, "native iPad"):
                        consumer.ios("udid", Path(), "token", Path())
                self.assertIn("uninstall", run.call_args.args[0])

    def test_capture_and_exit_status(self):
        self.assertEqual(consumer.run([sys.executable, "-c", "print('A' * 200000)"]), "A" * 200000 + "\n")
        with self.assertRaises(subprocess.CalledProcessError) as error:
            consumer.run([sys.executable, "-c", "import sys; print('failure', file=sys.stderr); sys.exit(17)"])
        self.assertEqual(error.exception.output.strip(), "failure")
        self.assertEqual(error.exception.returncode, 17)

    def test_cancel_stuck_launch_and_install(self):
        for device, signum in [("00000000-0000-0000-0000-000000000000", signal.SIGTERM),
                               ("emulator-5554", signal.SIGINT)]:
            with self.subTest(device=device), tempfile.TemporaryDirectory() as directory:
                self.cancel(Path(directory), device, signum)

    def cancel(self, work, device, signum):
        with socket.socket() as probe:
            probe.bind(("127.0.0.1", 0))
            port = probe.getsockname()[1]
        # Fake commands ignore TERM. Even a stuck uninstall must not mask
        # the original signal or keep the independent server alive.
        stub = work / "java"
        stub.write_text(f"""#!{sys.executable}
import os, signal, socket, sys, time
from pathlib import Path
def block(name):
    signal.signal(signal.SIGTERM, signal.SIG_IGN)
    Path(os.environ['STUB'], name + '.pid').write_text(str(os.getpid()))
    time.sleep(60)
if '-jar' in sys.argv:
    server = socket.socket()
    server.bind(('127.0.0.1', int(sys.argv[sys.argv.index('--port') + 1])))
    server.listen()
    print('Dev App Server is now running', flush=True)
    block('server')
elif 'uninstall' in sys.argv:
    signal.signal(signal.SIGTERM, signal.SIG_IGN)
    time.sleep(60)
elif 'launch' in sys.argv or ('install' in sys.argv and 'simctl' not in sys.argv):
    block('device')
elif 'SIMULATOR_MODEL_IDENTIFIER' in sys.argv:
    print('iPhone18,3')
elif 'getprop' in sys.argv:
    print('arm64-v8a')
""")
        stub.chmod(0o755)
        for name in ("adb", "ditto", "xcrun"):
            (work / name).symlink_to(stub)
        bootstrap = """
import base64
import hashlib
import importlib.util
import json, sys
spec = importlib.util.spec_from_file_location("consumer", sys.argv.pop(1))
consumer = importlib.util.module_from_spec(spec)
spec.loader.exec_module(consumer)
# The wrapper may terminate a slow uninstall before the stub interpreter
# starts. Capture the actual pid at spawn, independent of child startup.
from pathlib import Path
from subprocess import Popen
def capture_uninstall(command, **kwargs):
    child = Popen(command, **kwargs)
    if 'uninstall' in command:
        Path('uninstall.pid').write_text(str(child.pid))
    return child
consumer.subprocess.Popen = capture_uninstall
consumer.PORT = int(sys.argv.pop(1))
consumer.compat.emulator_jar = lambda work: work / "stub.jar"
consumer.main()
"""
        env = dict(os.environ, STUB=str(work), PATH=f"{work}:{os.environ['PATH']}")
        wrapper = subprocess.Popen([sys.executable, "-B", "-c", bootstrap, consumer.__file__,
                                    str(port), device, str(work)], env=env, cwd=work)
        try:
            for _ in range(200):
                if (work / "device.pid").exists():
                    break
                self.assertIsNone(wrapper.poll())
                time.sleep(0.05)
            else:
                self.fail("Device stub never launched")
            wrapper.send_signal(signum)
            time.sleep(0.1)
            wrapper.terminate()
            self.assertEqual(wrapper.wait(timeout=5), 128 + signum)
            for name in ("server", "device", "uninstall"):
                with self.assertRaises(ProcessLookupError):
                    os.kill(int((work / f"{name}.pid").read_text()), 0)
            with socket.socket() as probe:
                probe.bind(("127.0.0.1", port))
        finally:
            if wrapper.poll() is None:
                wrapper.kill()
                wrapper.wait(timeout=3)
            for pid in work.glob("*.pid"):
                try:
                    os.kill(int(pid.read_text()), signal.SIGKILL)
                except ProcessLookupError:
                    pass


if __name__ == "__main__":
    unittest.main()
