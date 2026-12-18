"""Offline tests for the ordering of the launch-specific emulator writes."""
import subprocess
import unittest
from unittest.mock import Mock, patch

from listener_lifecycle import check_transitions, coordinate, wait_for_marker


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
