"""Offline regressions for the compatibility runner's cache and port handling."""

import hashlib
import importlib.util
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

spec = importlib.util.spec_from_file_location("compat", Path(__file__).with_name("test-compatibility.py"))
compat = importlib.util.module_from_spec(spec)
spec.loader.exec_module(compat)


class RunnerTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.work = Path(temp.name)
        self.cached = self.work / ".cache/firebase/emulators" / compat.JAR
        self.cached.parent.mkdir(parents=True)
        home = patch.object(Path, "home", return_value=self.work)
        digest = patch.object(compat, "SHA256", hashlib.sha256(b"valid").hexdigest())
        for mock in (home, digest):
            mock.start()
            self.addCleanup(mock.stop)

    @patch.object(compat.subprocess, "run")
    def test_valid_cache_avoids_network(self, download):
        self.cached.write_bytes(b"valid")
        self.assertEqual(compat.emulator_jar(self.work), self.cached)
        download.assert_not_called()

    @patch.object(compat.subprocess, "run")
    def test_corrupt_cache_is_preserved_and_download_verified(self, download):
        self.cached.write_bytes(b"partial")
        def provide(data):
            def write(command, check):
                self.assertTrue(check)
                destination = command[command.index("-o") + 1]
                self.assertEqual(destination, self.work / compat.JAR)
                destination.write_bytes(data)
            return write

        download.side_effect = provide(b"valid")
        self.assertEqual(compat.emulator_jar(self.work), self.work / compat.JAR)
        download.side_effect = provide(b"untrusted")
        with self.assertRaisesRegex(RuntimeError, "Unexpected SHA-256"):
            compat.emulator_jar(self.work)
        self.assertEqual(self.cached.read_bytes(), b"partial")

    @patch.object(compat, "emulator_jar")
    @patch.object(compat.socket, "socket")
    def test_busy_port_reports_instructions_before_download(self, probe, jar):
        probe.return_value.__enter__.return_value.bind.side_effect = OSError("Address already in use")
        with self.assertRaisesRegex(SystemExit, "8181.*starts its own Firestore emulator"):
            compat.run(self.work, "android", "emulator-5554")
        jar.assert_not_called()


if __name__ == "__main__":
    unittest.main()
