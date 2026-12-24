"""Offline tests for the ordering of the launch-specific emulator writes."""
import os
from pathlib import Path
import plistlib
import subprocess
import tempfile
import unittest
from unittest.mock import Mock, patch

import listener_probe
from listener_lifecycle import BUNDLE, check_transitions, coordinate, frozen, wait_for_marker


class LifecycleDriver(unittest.TestCase):
    def test_three_background_and_foreground_writes(self):
        background = False
        writes = []
        markers = []

        def leave():
            nonlocal background
            self.assertFalse(background)
            self.assertEqual(markers[-1], f"away {len(writes) // 2 + 1}")
            background = True

        def enter():
            nonlocal background
            self.assertTrue(background)
            self.assertEqual(writes[-1] % 2, 0)
            background = False

        def write(version):
            self.assertEqual(background, version % 2 == 0)
            expected = f"transition {version // 2} background" if background else f"transition {version // 2} foreground"
            self.assertEqual(markers[-1], expected)
            writes.append(version)

        coordinate(markers.append, leave, enter, write, lambda _: None)
        self.assertEqual(writes, list(range(2, 8)))
        self.assertTrue(markers[-1].startswith("passed rounds=3"))

    def test_frozen_must_match_the_current_benchmark_process(self):
        current = f"  *APP* UID 123 ProcessRecord{{abc 99:{BUNDLE}/u0a123}}\n    isFrozen=true\n"
        other = current.replace(BUNDLE, BUNDLE + ":worker")
        self.assertTrue(frozen(current, "99"))
        self.assertFalse(frozen(current, "9"))
        self.assertFalse(frozen(other, "99"))
        self.assertFalse(frozen(current.replace("true", "false") + other, "99"))

    def test_required_observations_bracket_background_writes(self):
        events = []
        coordinate(Mock(), Mock(), Mock(), events.append, self.fail,
                   lambda cycle, edge: events.append((cycle, edge)))
        self.assertEqual(events, [x for i in range(1, 4) for x in ((i, "before"), 2*i, (i, "after"), 2*i+1)])

    def test_failed_observation_blocks_next_action(self):
        for edge in ("before", "after"):
            def observe(cycle, step):
                if step == edge:
                    raise TimeoutError(step)
            writes = []
            with self.assertRaises(TimeoutError):
                coordinate(Mock(), Mock(), self.fail, writes.append, self.fail, observe)
            self.assertEqual(writes, [] if edge == "before" else [2])

    def test_failed_background_write_still_thaws(self):
        thaw = Mock()
        with self.assertRaises(TimeoutError):
            coordinate(Mock(), Mock(), self.fail, Mock(side_effect=TimeoutError), self.fail, Mock(), thaw)
        thaw.assert_called_once()

    def test_build_and_install_do_not_consume_xctest_deadline(self):
        with tempfile.TemporaryDirectory() as directory, \
                patch.object(listener_probe.uuid, "uuid4", return_value=Mock(hex="a"*32)), \
                patch.object(subprocess, "run") as run, patch.object(subprocess, "Popen") as start:
            root = Path(directory)
            plan = root / "Build/Products/test.xctestrun"
            plan.parent.mkdir(parents=True)
            bundle = "com.adame.firestore.peerless.ListenerProbe." + "a"*32 + ".xctrunner"
            target = {"TestHostBundleIdentifier": bundle, "DSTROOTPath": "/tmp/ListenerProbe.dst"}
            plan.write_bytes(plistlib.dumps({"TestConfigurations": [{"TestTargets": [target]}]}))

            def build(command, **kwargs):
                start.assert_not_called()
                if command == ["benchmark"]:
                    self.assertEqual(kwargs["env"]["PEERLESS_PROBE_PLAN"], str(plan))
                    raise subprocess.CalledProcessError(1, command)

            run.side_effect = build
            with self.assertRaises(subprocess.CalledProcessError):
                listener_probe.observe("ios", "test", ["benchmark"], root)
            self.assertEqual(run.call_count, 2)
            start.assert_not_called()
            test = plistlib.loads(plan.read_bytes())["TestConfigurations"][0]["TestTargets"][0]
            self.assertNotIn("DSTROOTPath", test)
            self.assertEqual(test["SystemAttachmentLifetime"], "deleteAlways")
            self.assertEqual(test["PreferredScreenCaptureFormat"], "none")

    def test_physical_observer_requires_signing_and_names_automation_prerequisite(self):
        for platform in ("iphone", "ipad"):
            with self.subTest(platform=platform), self.assertRaisesRegex(RuntimeError, "Enable UI Automation"):
                listener_probe.wait(platform, "test", "bundle", "ready", Mock())
            with tempfile.TemporaryDirectory() as folder, patch.dict(os.environ, DEVELOPMENT_TEAM=""), \
                    self.assertRaisesRegex(RuntimeError, "DEVELOPMENT_TEAM"):
                listener_probe.observe(platform, "test", ["benchmark"], Path(folder))

    def test_probe_failure_stops_xctest_and_removes_only_its_unique_bundle(self):
        with tempfile.TemporaryDirectory() as directory, \
                patch.object(listener_probe, "wait", side_effect=RuntimeError("probe failed")), \
                patch.object(subprocess, "run") as run, patch.object(subprocess, "Popen") as start:
            plan = Path(directory) / "Build/Products/test.xctestrun"
            plan.parent.mkdir(parents=True)
            bundle = "com.adame.firestore.peerless.ListenerProbe." + "a"*32 + ".xctrunner"
            target = {"TestHostBundleIdentifier": bundle}
            plan.write_bytes(plistlib.dumps({"TestConfigurations": [{"TestTargets": [target]}]}))
            start.return_value.poll.return_value = None
            with patch.dict(os.environ, {"PEERLESS_PROBE_PLAN": str(plan)}), \
                    self.assertRaisesRegex(RuntimeError, "probe failed"), listener_probe.running("iphone", "test"):
                self.fail("The driver cannot run until XCTest is ready")
            start.return_value.terminate.assert_called_once()
            run.assert_called_once()
            self.assertEqual(run.call_args.args[0], ["xcrun", "devicectl", "device", "uninstall", "app",
                                                      "--device", "test", bundle])

    def test_background_again_before_last_write(self):
        lines = []
        writes = []

        def wait(marker):
            if marker.startswith("transition ") and f"lifecycle: {marker}" not in lines:
                lines.append(f"lifecycle: {marker}")
            check_transitions(lines, marker)
            if marker == "converged 6":
                lines.append("lifecycle: transition 3 background")

        with self.assertRaisesRegex(RuntimeError, "Unexpected lifecycle transitions"):
            coordinate(wait, lambda: None, lambda: None, writes.append, lambda _: None)
        self.assertEqual(writes, [2, 3, 4, 5, 6])

    @patch("listener_lifecycle.time.sleep")
    def test_slow_device_read_retries(self, sleep):
        read = Mock(side_effect=[subprocess.TimeoutExpired("adb", 15),
                                 "launchId: unit\nlifecycle: away 1\n"])
        wait_for_marker(read, "unit", "away 1")
        self.assertEqual(read.call_count, 2)
        sleep.assert_called_once()

    @patch("listener_lifecycle.time.sleep")
    @patch("listener_lifecycle.time.monotonic", side_effect=[0, 0, 20, 75])
    def test_persistent_read_timeouts_respect_original_deadline(self, clock, sleep):
        read = Mock(side_effect=subprocess.TimeoutExpired("devicectl", 15))
        with self.assertRaisesRegex(TimeoutError, "No away 1"):
            wait_for_marker(read, "unit", "away 1")
        self.assertEqual(read.call_count, 2)

    def test_missing_background_marker_stops_external_writes(self):
        def wait(marker):
            if marker.endswith(" background"):
                raise TimeoutError(marker)

        with self.assertRaises(TimeoutError):
            coordinate(wait, lambda: None, self.fail, self.fail, self.fail)


if __name__ == "__main__":
    unittest.main()
