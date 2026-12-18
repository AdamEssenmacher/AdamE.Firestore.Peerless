"""Offline tests for the ordering of the launch-specific emulator writes."""
import unittest

from listener_lifecycle import coordinate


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
            expected = f"transition {version // 2} background" if background else f"converged {version - 1}"
            self.assertEqual(markers[-1], expected)
            writes.append(version)

        coordinate(markers.append, leave, enter, write, lambda _: None)
        self.assertEqual(writes, list(range(2, 8)))
        self.assertTrue(markers[-1].startswith("passed rounds=3"))

    def test_missing_background_marker_stops_external_writes(self):
        def wait(marker):
            if marker.endswith(" background"):
                raise TimeoutError(marker)

        with self.assertRaises(TimeoutError):
            coordinate(wait, lambda: None, self.fail, self.fail, self.fail)


if __name__ == "__main__":
    unittest.main()
