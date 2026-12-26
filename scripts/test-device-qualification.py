"""No mobile tools, credentials or live devices required."""
import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest
from unittest.mock import patch
from types import SimpleNamespace

import qualify_listeners as runner
from listener_evidence import report


def fixture(root, platform):
    android = platform == "android"
    model, version = ("Pixel Test", "37") if android else ("iPhone12,8", "27.2.1")
    if platform == "ipad":
        model = "iPad16,1"
    host = "127.0.0.1" if android else "192.168.10.44"
    mode = "peerless-direct" if android else "peerless"
    runtime_device = "Pixel Test API 37 arm64-v8a" if android else "iPhone iOS 27.2.1 Arm64 simulator=False model=device"
    if platform == "ipad":
        runtime_device = "iPad iPadOS 27.2.1 Arm64 simulator=False model=device"
    manifest = dict(platform=platform, seed=7501, host=host, port="8282", model=model, os=version, commit="c"*40)
    (root / "manifest.json").write_text(json.dumps(manifest))
    for phase, token in (("stress", "a"*32), ("lifecycle", "b"*32)):
        folder = root / phase / f"example-{token}-{mode}-{phase}"
        folder.mkdir(parents=True)
        (folder / "host.txt").write_text(
            f"outcome: done\ncommit: {'c'*40}\nemulator: {host}:8282\nlaunchId: {token}\n"
            f"device: private-name ({model}), iOS {version}\nbuild args: private-key\n")
        lines = ["outcome: completed", "nativeAot: True", "project: demo-peerless", "runtime: .NET 11.0.0",
                 f"mode: {mode}", f"launchId: {token}", f"device: {runtime_device}", f"emulator: {host}:8282",
                 "disposeRace: ok (test)", "verify: identical (test)" if android else "verify: read back as written (test)"]
        if not android:
            lines.append("verifyPeerless: identical (test)")
        if platform == "ipad":
            lines.append("idiom: Pad")
        csv = ["phase,size,point,gref,wgref,surfaced_peers,peers,peers_alive"]
        if phase == "stress":
            for i in range(1001):
                if i:
                    case = ("Inside", "Concurrent", "BeforeFirst", "MidCallback")[i % 4]
                    lines.append(f"stress: begin seed=7501 cycle={i} timing={case} gc=True ticks={i}")
                if i % 100 == 0:
                    name = f"after-{i}" if i else "before"
                    lines.append(f"stress: settled {name} registered={2*i} disposed={2*i} callbacks={4*i} errors=0 liveCallbackTargets=0")
                    csv.append(f"stress,1000,{name},50,0,16,6,6")
            lines.append("stress: passed seed=7501 cycles=1000 registered=2000 disposed=2000 callbacks=4000 errors=0")
        else:
            lines.extend(["lifecycle: attached id=0", "lifecycle: attached id=1",
                          "lifecycle: frame id=0 version=1 ticks=1", "lifecycle: frame id=1 version=1 ticks=2",
                          "lifecycle: converged 1"])
            for i in range(1, 4):
                lines.extend([f"lifecycle: away {i}", f"lifecycle: transition {i} background",
                              f"lifecycle: transition {i} foreground", f"lifecycle: attached id={i+1}"])
                for version_seen in (2*i, 2*i+1):
                    lines.extend([f"lifecycle: frame id=0 version={version_seen} ticks=3",
                                  f"lifecycle: frame id={i+1} version={version_seen} ticks=4",
                                  f"lifecycle: converged {version_seen}"])
            lines.extend(["lifecycle: settled liveCallbackTargets=0",
                          "lifecycle: passed rounds=3 version=7 registrations=5 disposed=5"])
            csv.append("lifecycle,1,after,50,0,16,6,6")
            (folder / "lifecycle-host.txt").write_text("\n".join(f"emulator confirmed {i}" for i in range(2, 8)))
        (folder / "summary.md").write_text("private-name")
        (folder / f"{mode}-run.txt").write_text("\n".join(lines))
        (folder / f"{mode}-settled.csv").write_text("\n".join(csv))


class PhysicalQualification(unittest.TestCase):
    def test_usb_android_emulator_rejected(self):
        with patch.object(runner, "output", return_value="emulator-5554"):
            with self.assertRaises(AssertionError):
                runner.android(None)

    def test_usb_iphone_only(self):
        phone = {"hardwareProperties": {"deviceType": "iPhone", "reality": "simulator", "udid": "ABC",
                                        "productType": "iPhone12,8"},
                 "connectionProperties": {"transportType": "wired", "tunnelState": "connected", "pairingState": "paired"},
                 "deviceProperties": {"developerModeStatus": "enabled", "ddiServicesAvailable": True, "osVersionNumber": "27.2"}}
        with patch.object(runner, "output", side_effect=lambda *_: json.dumps({"result": {"devices": [phone]}})):
            with self.assertRaises(AssertionError):
                runner.hardware("iphone", None)
            phone["hardwareProperties"]["reality"] = "physical"
            with self.assertRaises(AssertionError):
                runner.hardware("iphone", "not-ABC")
            self.assertEqual(runner.hardware("iphone", "ABC")[1:], ("iPhone12,8", "27.2"))

    def test_development_tunnel_refresh_is_bounded_and_rechecks_the_selected_device(self):
        def listing(tunnel, *, udid="ABC", wired=True, paired=True, developer=True):
            return json.dumps({"result": {"devices": [{
                "hardwareProperties": {"deviceType": "iPad", "reality": "physical", "udid": udid,
                                       "productType": "iPad16,1"},
                "connectionProperties": {"transportType": "wired" if wired else "localNetwork",
                                         "tunnelState": tunnel, "pairingState": "paired" if paired else "unpaired"},
                "deviceProperties": {"developerModeStatus": "enabled" if developer else "disabled",
                                     "ddiServicesAvailable": tunnel == "connected", "osVersionNumber": "27.2"}
            }]}})
        idle = listing("disconnected")
        with patch.object(runner, "output", side_effect=[idle, "", listing("connected")]) as output:
            self.assertEqual(runner.hardware("ipad", "ABC"), ("ABC", "iPad16,1", "27.2"))
            self.assertEqual(output.call_args_list[1].args, (
                "xcrun", "devicectl", "device", "info", "details", "--device", "ABC", "--quiet"))
        for after in (idle, listing("connected", udid="SECOND"), listing("connected", wired=False),
                      listing("connected", paired=False), listing("connected", developer=False)):
            with patch.object(runner, "output", side_effect=[idle, "", after]), self.assertRaises(AssertionError):
                runner.hardware("ipad", "ABC")
        for before, target in ((idle, None), (idle, "OTHER"), (listing("unavailable"), "ABC"),
                               (listing("disconnected", wired=False), "ABC"),
                               (listing("disconnected", paired=False), "ABC"),
                               (listing("disconnected", developer=False), "ABC")):
            with patch.object(runner, "output", side_effect=[before]), self.assertRaises(AssertionError):
                runner.hardware("ipad", target)

    def test_selects_only_requested_wired_tablet(self):
        tablet = {"hardwareProperties": {"deviceType": "iPad", "reality": "physical", "udid": "PAD",
                                         "productType": "iPad16,1"},
                  "connectionProperties": {"transportType": "wired", "tunnelState": "connected", "pairingState": "paired"},
                  "deviceProperties": {"developerModeStatus": "enabled", "ddiServicesAvailable": True, "osVersionNumber": "27.2"}}
        devices = [tablet, dict(tablet, hardwareProperties=dict(tablet["hardwareProperties"], udid="SECOND"))]
        with patch.object(runner, "output", side_effect=lambda *_: json.dumps({"result": {"devices": devices}})):
            self.assertEqual(runner.hardware("ipad", "PAD"), ("PAD", "iPad16,1", "27.2"))
            with self.assertRaises(AssertionError):
                runner.hardware("ipad", None)
            with self.assertRaises(AssertionError):
                runner.hardware("iphone", "PAD")
            for section, name, value in (("hardwareProperties", "reality", "simulated"),
                                         ("hardwareProperties", "productType", "iPhone12,8"),
                                         ("connectionProperties", "transportType", "localNetwork"),
                                         ("deviceProperties", "ddiServicesAvailable", False)):
                with patch.dict(tablet[section], {name: value}), self.assertRaises(AssertionError):
                    runner.hardware("ipad", "PAD")

    def test_tablet_requires_native_presentation_and_matching_physical_hardware(self):
        for pattern, old, new in [
            ("stress/*/*-run.txt", "idiom: Pad", "idiom: Phone"),
            ("lifecycle/*/*-run.txt", "idiom: Pad", ""),
            ("lifecycle/*/*-run.txt", "simulator=False", "simulator=True"),
            ("stress/*/host.txt", "iPad16,1", "iPhone12,8"),
            ("manifest.json", "iPad16,1", "iPhone12,8"),
        ]:
            with self.subTest(pattern=pattern, old=old), tempfile.TemporaryDirectory() as directory:
                root = Path(directory)
                fixture(root, "ipad")
                result = report(root)
                self.assertEqual((result["model"], result["presentation"]), ("iPad16,1", "Pad"))
                path = next(root.glob(pattern))
                self.assertIn(old, path.read_text())
                path.write_text(path.read_text().replace(old, new))
                with self.assertRaises(AssertionError):
                    report(root)

    def test_tablet_replay_matches_complete_os_version_with_optional_build(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            fixture(root, "ipad")
            for path in root.rglob("*"):
                if path.is_file():
                    path.write_text(path.read_text().replace("27.2.1", "27.2"))
            host = next(root.glob("lifecycle/*/host.txt"))
            original = host.read_text()
            for version in ("27.2", "27.2 (24B8117)"):
                host.write_text(original.replace("27.2", version))
                self.assertEqual(report(root)["os_api"], "27.2")
            for version in ("27.2.1", "27.20", "27.2.1 (24B8117)", "27.2 extra"):
                with self.subTest(version=version), self.assertRaises(AssertionError):
                    host.write_text(original.replace("27.2", version))
                    report(root)

    def test_run_requires_explicit_consent_before_any_device_call(self):
        args = SimpleNamespace(target="selected", confirm_test_device=False)
        with patch.object(runner, "preflight") as preflight, self.assertRaises(AssertionError):
            runner.run_suite(args)
        preflight.assert_not_called()

    def test_failed_stress_cannot_proceed_to_lifecycle_or_publish(self):
        args = SimpleNamespace(platform="android", target="selected", seed=7501, confirm_test_device=True,
                               evidence_root=None, require_suspension=False)
        with tempfile.TemporaryDirectory() as directory, patch.dict(runner.os.environ, {"BUILD_ARGS": ""}), \
                patch.object(runner, "evidence_folder", return_value=Path(directory)), \
                patch.object(runner, "preflight", return_value=("selected", "Pixel", "37", "127.0.0.1", "8282")), \
                patch.object(runner, "output", side_effect=["", "c"*40, "c"*40, ""]), \
                patch.object(runner.subprocess, "Popen") as process, patch("sys.stderr"):
            child = process.return_value.__enter__.return_value
            child.stdout = ["private-id\n"]
            child.wait.return_value = 1
            with self.assertRaisesRegex(AssertionError, "stress failed"):
                runner.run_suite(args)
            process.assert_called_once()
            self.assertEqual(process.call_args.args[0][1:], ["android", "selected", "full", "7501"])
            self.assertFalse((Path(directory) / "manifest.json").exists())

    def test_private_evidence_is_unique_and_outside_checkout(self):
        with tempfile.TemporaryDirectory() as directory, patch.object(Path, "home", return_value=Path(directory)):
            first = runner.evidence_folder(None)
            second = runner.evidence_folder(first.parent)
            self.assertNotEqual(first, second)
            self.assertEqual(first.parent, Path(directory).resolve() / ".peerless" / "qualification")
            self.assertEqual(first.stat().st_mode & 0o777, 0o700)
            with self.assertRaisesRegex(AssertionError, "outside"):
                runner.evidence_folder(runner.ROOT / "results")

    def test_evidence_rejects_checkout_aliases_before_creating_directories(self):
        with tempfile.TemporaryDirectory() as directory:
            parent = Path(directory).resolve()
            checkout = parent / "Peerless"
            checkout.mkdir()
            link = parent / "alias"
            link.symlink_to(checkout, target_is_directory=True)
            alternate = parent / "peerless"
            aliases = [checkout, link]
            if alternate.exists() and alternate.samefile(checkout):
                aliases.append(alternate)
            else:
                # On case-sensitive volumes a different spelling can name a valid sibling.
                alternate.mkdir()
            with patch.object(runner, "ROOT", checkout):
                for alias in aliases:
                    for destination in (alias, alias / "results" / "raw"):
                        with self.subTest(destination=destination), self.assertRaisesRegex(AssertionError, "outside"):
                            runner.evidence_folder(destination)
                self.assertEqual(list(checkout.iterdir()), [])
                sibling = parent / "Peerless-logs"
                self.assertTrue(runner.evidence_folder(sibling).parent.samefile(sibling))
                if alternate not in aliases:
                    self.assertTrue(runner.evidence_folder(alternate).parent.samefile(alternate))

    def test_success_exit_with_bad_stress_evidence_stops_before_second_preflight(self):
        args = SimpleNamespace(platform="android", target="selected", seed=7501, confirm_test_device=True,
                               evidence_root=None, require_suspension=False)
        for filename, edit in [("run.txt", "stress: settled after-500"), ("settled.csv", "after-500")]:
            with self.subTest(filename=filename), tempfile.TemporaryDirectory() as directory, \
                    patch.dict(runner.os.environ, {"BUILD_ARGS": ""}), \
                    patch.object(runner, "evidence_folder", return_value=Path(directory)), \
                    patch.object(runner, "preflight", return_value=("selected", "Pixel Test", "37", "127.0.0.1", "8282")) as preflight, \
                    patch.object(runner, "output", side_effect=["", "c"*40, "c"*40, ""]), \
                    patch.object(runner.subprocess, "Popen") as process, patch("sys.stderr"):
                root = Path(directory)
                fixture(root, "android")
                (root / "manifest.json").unlink()
                file = next(root.glob(f"stress/*/*-{filename}"))
                file.write_text(file.read_text().replace(edit, "broken"))
                child = process.return_value.__enter__.return_value
                child.stdout = []
                child.wait.return_value = 0
                with self.assertRaisesRegex(AssertionError, "stress:"):
                    runner.run_suite(args)
                process.assert_called_once()
                preflight.assert_called_once()
                self.assertFalse((root / "manifest.json").exists())

    def test_lifecycle_failure_preserves_validated_stress_for_diagnosis(self):
        args = SimpleNamespace(platform="android", target="selected", seed=7501, confirm_test_device=True,
                               evidence_root=None, require_suspension=True)
        with tempfile.TemporaryDirectory() as directory, patch.dict(runner.os.environ, {"BUILD_ARGS": ""}), \
                patch.object(runner, "evidence_folder", return_value=Path(directory)), \
                patch.object(runner, "preflight", return_value=("selected", "Pixel Test", "37", "127.0.0.1", "8282")), \
                patch.object(runner, "output", side_effect=["", "c"*40, "c"*40, "", "c"*40, ""]), \
                patch.object(runner.subprocess, "Popen") as process, patch("sys.stderr"):
            root = Path(directory)
            fixture(root, "android")
            (root / "manifest.json").unlink()
            child = process.return_value.__enter__.return_value
            child.stdout = []
            child.wait.side_effect = [0, 1]
            with self.assertRaisesRegex(AssertionError, "lifecycle failed"):
                runner.run_suite(args)
            self.assertEqual(process.call_count, 2)
            self.assertEqual(process.call_args.kwargs["env"]["PEERLESS_REQUIRE_SUSPENSION"], "1")
            partial = json.loads((root / "stress.json").read_text())
            self.assertEqual(len(partial["stress"]["checkpoints"]), 11)
            self.assertNotIn("lifecycle", partial)
            self.assertFalse((root / "manifest.json").exists())

    def test_both_reports_are_allowlisted(self):
        for platform in ("android", "iphone", "ipad"):
            with tempfile.TemporaryDirectory() as directory:
                fixture(Path(directory), platform)
                result = report(Path(directory))
                self.assertEqual(len(result["stress"]["checkpoints"]), 11)
                self.assertEqual(result["lifecycle"]["host_versions"], list(range(2, 8)))
                for private in ("private", "192.168", "127.0.0.1", "8282", "a"*32):
                    self.assertNotIn(private, json.dumps(result))

    def test_query_frames_record_is_optional_and_must_be_what_an_app_gets(self):
        counted = "full 2000, changes-only 1500, not raised 3, skipped callbacks 3"
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            fixture(root, "android")
            # Archived runs predate the record.
            self.assertNotIn("query_frames", report(root)["stress"])
            stress, lifecycle = (next(root.glob(f"{phase}/*/*-run.txt")) for phase in ("stress", "lifecycle"))
            original = stress.read_text()
            stress.write_text(f"{original}\nqueryFrames: stress: changes; {counted}; 2000 listeners")
            lifecycle.write_text(lifecycle.read_text() + "\nqueryFrames: lifecycle: changes; full 5, changes-only 12, "
                                 "not raised 0, skipped callbacks 0; 5 listeners")
            result = report(root)
            self.assertEqual(result["stress"]["query_frames"],
                             dict(frames="changes", full=2000, changes_only=1500, not_raised=3))
            self.assertEqual(result["lifecycle"]["query_frames"],
                             dict(frames="changes", full=5, changes_only=12, not_raised=0))
            stress.write_text(f"{original}\nfullQueryFramesSwitch: set\n"
                              "queryFrames: stress: full; frames not counted; 2000 listeners")
            self.assertEqual(report(root)["stress"]["query_frames"], dict(frames="full"))
            for lines in ([f"queryFrames: stress: full; {counted}; 2000 listeners"],
                          ["fullQueryFramesSwitch: set", f"queryFrames: stress: changes; {counted}; 2000 listeners"],
                          [f"queryFrames: stress: changes; {counted}; 1999 listeners"],
                          [f"queryFrames: stress: changes+full; {counted}; 2000 listeners"],
                          ["queryFrames: stress: changes; frames not counted; 2000 listeners"],
                          ["queryFrames: stress: changes; full 2000, changes-only 1500, not raised 3, "
                           "skipped callbacks 2; 2000 listeners"],
                          [f"queryFrames: stress: changes; {counted}; 2000 listeners"] * 2):
                with self.subTest(lines=lines):
                    stress.write_text("\n".join([original, *lines]))
                    with self.assertRaisesRegex(AssertionError, "stress: .*query frame"):
                        report(root)

    def test_listener_result_is_optional_and_needs_changes_only_frames(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            fixture(root, "iphone")
            for phase, listeners, least in (("stress", 2000, 1250), ("lifecycle", 5, 6)):
                file = next(root.glob(f"{phase}/*/*-run.txt"))
                original = file.read_text()
                said = f"listenerResult: {phase}: 100 documents, all checked in every callback"

                def frames(changes):
                    return (f"queryFrames: {phase}: changes; full {listeners}, changes-only {changes}, not raised 0, "
                            f"skipped callbacks 0; {listeners} listeners")

                full = f"fullQueryFramesSwitch: set\nqueryFrames: {phase}: full; frames not counted; {listeners} listeners"
                # Archived runs listened to one document and don't say so.
                file.write_text(f"{original}\n{frames(0)}")
                self.assertNotIn("documents", report(root)[phase])
                for lines in ([said, frames(least)], [said, full]):
                    file.write_text("\n".join([original, *lines]))
                    self.assertEqual(report(root)[phase]["documents"], 100)
                for lines, reason in (([said, frames(least - 1)], "too few changes-only"),
                                      ([said, said, frames(least)], "listener result"),
                                      ([said.replace("100", "0"), frames(least)], "listener result"),
                                      ([said.replace("all", "some"), frames(least)], "listener result"),
                                      ([said], "listener result")):
                    with self.subTest(phase=phase, lines=lines):
                        file.write_text("\n".join([original, *lines]))
                        with self.assertRaisesRegex(AssertionError, f"{phase}: .*{reason}"):
                            report(root)
                file.write_text(original)

    def test_suspension_requires_launch_specific_observations_bracketing_each_write(self):
        for platform, method in (("android", "freezer"), ("iphone", "xctest"), ("ipad", "xctest")):
            with self.subTest(platform=platform), tempfile.TemporaryDirectory() as directory:
                root = Path(directory)
                fixture(root, platform)
                path = root / "manifest.json"
                self.assertEqual(report(root)["lifecycle"]["suspension"], "not independently confirmed")
                path.write_text(json.dumps(dict(json.loads(path.read_text()), require_suspension=True)))
                with self.assertRaisesRegex(AssertionError, "suspension"):
                    report(root)
                transcript = next(root.glob("lifecycle/*/lifecycle-host.txt"))
                events = []
                for i in range(1, 4):
                    events += [f"suspension {i} before {method} {'b'*32}", f"emulator confirmed {2*i}",
                               f"suspension {i} after {method} {'b'*32}", f"emulator confirmed {2*i+1}"]
                transcript.write_text("\n".join(events))
                result = report(root)
                self.assertEqual(result["lifecycle"]["suspension"],
                                 dict(method=method, observed_before_and_after_versions=[2, 4, 6]))
                self.assertNotIn("b"*32, json.dumps(result))
                for bad in [events[:-2] + events[-1:], [events[1], events[0]] + events[2:],
                            [events[0].replace("b"*32, "c"*32)] + events[1:],
                            [events[0].replace(method, "other")] + events[1:]]:
                    transcript.write_text("\n".join(bad))
                    with self.assertRaisesRegex(AssertionError, "suspension"):
                        report(root)

    def test_android_evidence_rejections(self):
        for pattern, old, new, reason in [
            ("**/*", "127.0.0.1", "192.168.10.44", "Expected USB Android"),
            ("**/*", "Pixel Test", "sdk_gphone64_arm64", "Expected USB Android"),
            ("stress/*/*-run.txt", "API 37 arm64-v8a", "API 37 x86_64", "Android hardware mismatch"),
            ("lifecycle/*/*-run.txt", "verify: identical (test)", "verify: DIFFERENT", "verification"),
            ("stress/*/*-settled.csv", "50,0,16", "bad,0,16", "Invalid resource reading"),
            ("stress/*/*-settled.csv", "50,0,16", "50,bad,16", "Invalid resource reading"),
            ("lifecycle/*/*-settled.csv", "50,0,16", "50,0,bad", "Invalid resource reading"),
        ]:
            with self.subTest(new=new), tempfile.TemporaryDirectory() as directory:
                root = Path(directory)
                fixture(root, "android")
                # Keep manifest, host and device lines consistent for spoofed models and endpoints.
                for file in root.glob(pattern):
                    if file.is_file():
                        file.write_text(file.read_text().replace(old, new))
                with self.assertRaisesRegex(AssertionError, reason):
                    report(root)

    def test_report_cli_errors_are_actionable_and_private(self):
        for pattern, old, new, reason in [
            ("lifecycle/*/*-run.txt", "transition 3 foreground", "transition private-id",
             "lifecycle: Unexpected lifecycle transitions"),
            ("lifecycle/*/*-run.txt", "attached id=1", "attached id=private-id", "lifecycle: Malformed listener attachment"),
            ("stress/*/*-settled.csv", "gref,", "private-id,", "stress: Missing settled CSV column gref"),
            ("manifest.json", "{", "{private-id", "Manifest: malformed evidence"),
            ("manifest.json", '"seed"', '"private-id"', "Manifest: missing required field or column"),
        ]:
            with self.subTest(pattern=pattern), tempfile.TemporaryDirectory() as directory:
                root = Path(directory)
                fixture(root, "android")
                file = next(root.glob(pattern))
                file.write_text(file.read_text().replace(old, new))
                destination = root / "last.json"
                destination.write_text("last good report")
                result = subprocess.run([sys.executable, "-B", runner.__file__, "report", directory,
                                         "--output", str(destination)], capture_output=True, text=True)
                self.assertNotEqual(result.returncode, 0)
                self.assertIn(reason, result.stderr)
                self.assertEqual(result.stdout, "")
                self.assertNotIn("private", result.stderr)
                self.assertNotIn(directory, result.stderr)
                self.assertEqual(destination.read_text(), "last good report")

    def test_output_replaced_only_on_success(self):
        with tempfile.TemporaryDirectory() as directory:
            destination = Path(directory) / "last.json"
            destination.write_text("previous")
            args = ["qualify_listeners.py", "run", "android", "--output", str(destination)]
            with patch.object(sys, "argv", args), patch.object(runner, "run_suite", return_value={"seed": 7501}):
                with patch.object(runner.os, "replace", side_effect=OSError("private path")), \
                        self.assertRaisesRegex(AssertionError, "Could not save report"):
                    runner.main()
                self.assertEqual(destination.read_text(), "previous")
                self.assertEqual(list(Path(directory).iterdir()), [destination])
                runner.main()
                self.assertEqual(json.loads(destination.read_text()), {"seed": 7501})

    def test_schedule_swap_preserving_totals_rejected(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            fixture(root, "android")
            file = next(root.glob("stress/*/*-run.txt"))
            lines = file.read_text().replace("cycle=1 timing=Concurrent", "cycle=1 timing=Inside")
            file.write_text(lines.replace("cycle=8 timing=Inside", "cycle=8 timing=Concurrent"))
            with self.assertRaisesRegex(AssertionError, "four-cycle group"):
                report(root)

    def test_fail_closed(self):
        for pattern, old, new in [
            ("stress/*/*-run.txt", "verify: read back as written (test)", "verify: DIFFERENT"),
            ("lifecycle/*/*-run.txt", "verify: read back as written (test)", ""),
            ("stress/*/*-run.txt", "verify: read back as written (test)", "verify: read back as written (test)\nverify: DIFFERENT"),
            ("stress/*/*-run.txt", "gc=True", "gc=False"),
            ("stress/*/*-run.txt", "gc=True ticks=1\n", "gc=False ticks=1\n"),
            ("stress/*/*-settled.csv", "stress,1000,", "stress,12,"),
            ("lifecycle/*/*-settled.csv", "lifecycle,1,", "lifecycle,3,"),
            ("stress/*/*-run.txt", "simulator=False", "simulator=True"),
            ("stress/*/*-run.txt", "nativeAot: True", "nativeAot: False"),
            ("stress/*/*-run.txt", "cycle=700 ", "cycle=699 "),
            ("stress/*/*-run.txt", "errors=0", "errors=1"),
            ("stress/*/*-settled.csv", "after-500", "missing"),
            ("lifecycle/*/host.txt", "b"*32, "a"*32),
            ("lifecycle/*/host.txt", "c"*40, "d"*40),
            ("lifecycle/*/*-run.txt", "liveCallbackTargets=0", "liveCallbackTargets=2"),
            ("lifecycle/*/*-run.txt", "frame id=4 version=7", "frame id=3 version=7"),
            ("lifecycle/*/*-run.txt", "transition 3 foreground", "transition 3 background"),
            ("lifecycle/*/lifecycle-host.txt", "confirmed 7", "missing"),
        ]:
            with self.subTest(pattern=pattern, old=old), tempfile.TemporaryDirectory() as directory:
                root = Path(directory)
                fixture(root, "iphone")
                file = next(root.glob(pattern))
                self.assertIn(old, file.read_text())
                file.write_text(file.read_text().replace(old, new))
                with self.assertRaises((RuntimeError, AssertionError)):
                    report(root)


if __name__ == "__main__":
    unittest.main()
