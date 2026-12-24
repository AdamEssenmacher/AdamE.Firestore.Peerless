"""Offline tests for the release boundary. No credentials or public feed needed."""
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch
import subprocess

import preview
from qualification_record import record


class IndexTests(unittest.TestCase):
    @patch("preview.time.sleep")
    @patch("preview.time.monotonic")
    @patch("preview.subprocess.check_output")
    def test_slow_index_after_transient_failures(self, fetch, clock, sleep):
        now = [0]
        clock.side_effect = lambda: now[0]
        sleep.side_effect = lambda seconds: now.__setitem__(0, now[0] + seconds)
        fetch.side_effect = [
            subprocess.CalledProcessError(22, "curl"), subprocess.TimeoutExpired("curl", 30),
            "invalid", '{"versions":"0.1.0-preview.3"}',
            *(['{"versions":["0.1.0-preview.30"]}'] * 130),
            '{"versions":["0.1.0-preview.3"]}']
        preview.wait_for_core("0.1.0-preview.3")
        self.assertGreater(now[0], 3600)
        self.assertEqual(fetch.call_count, 135)

    @patch("preview.time.sleep")
    @patch("preview.time.monotonic")
    @patch("preview.subprocess.check_output")
    def test_missing_version_times_out_with_bounded_final_request(self, fetch, clock, sleep):
        clock.side_effect = [0, 7195, 7198, 7200]
        fetch.return_value = '{"versions":[]}'
        with self.assertRaisesRegex(TimeoutError, "partial publication"):
            preview.wait_for_core("0.1.0-preview.3")
        self.assertEqual(fetch.call_args.kwargs["timeout"], 5)
        sleep.assert_called_once_with(2)


class CandidateTests(unittest.TestCase):
    version = "0.1.0-preview.3"
    commit = "a" * 40

    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.manifest = self.root / "manifest.json"
        self.files = preview.package_files(self.version)
        for name in self.files:
            (self.root / name).write_text(name)
        self.rehash()
        self.digest = preview.sha(self.manifest)

    def rehash(self):
        self.manifest.write_text(json.dumps({
            "commit": self.commit, "version": self.version,
            "sha256": {name: preview.sha(self.root / name) for name in self.files}}))

    def verify(self):
        preview.verify(self.root, self.version, self.commit, self.digest)

    def test_record_requires_verified_files(self):
        args = (self.root, self.version, self.commit, self.digest)
        report = record(*args, 123, 456)
        self.assertIn("/actions/runs/123/artifacts/456", report)
        self.assertNotIn(str(self.root), report)
        for name in self.files:
            self.assertIn(name, report)
            self.assertIn(preview.sha(self.root / name), report)
        with self.assertRaises(ValueError):
            record(*args, 0, 456)
        with self.assertRaises(ValueError):
            record(self.root, self.version, "b" * 40, self.digest, 123, 456)
        (self.root / self.files[-1]).write_bytes(b"changed")
        with self.assertRaisesRegex(ValueError, "hash mismatch"):
            record(*args, 123, 456)

    def test_exact_inventory_and_identity(self):
        self.verify()
        with self.assertRaisesRegex(ValueError, "Wrong candidate"):
            preview.verify(self.root, self.version, "b" * 40, self.digest)
        with self.assertRaises(ValueError):
            preview.verify(self.root, "0.1.0-preview.4", self.commit, self.digest)
        extra = self.root / "unapproved.nupkg"
        extra.touch()
        with self.assertRaises(ValueError):
            self.verify()
        extra.unlink()
        (self.root / self.files[-1]).unlink()
        with self.assertRaises(ValueError):
            self.verify()

    def test_every_package_and_symbol_is_bound_to_external_digest(self):
        self.assertEqual(6, len(self.files))
        for name in self.files:
            with self.subTest(name=name):
                file = self.root / name
                file.write_text("different")
                with self.assertRaisesRegex(ValueError, "hash mismatch"):
                    self.verify()
                self.rehash()
                with self.assertRaisesRegex(ValueError, "digest mismatch"):
                    self.verify()
                file.write_text(name)
                self.rehash()
                self.verify()

    def test_reject_noncanonical_or_stable_versions(self):
        for bad in ("1.0", "1.0.0", "1.0.0-beta.1", "01.0.0-preview.1", "1.0.0-preview.01",
                    "1.0.0-preview.0", "1.0.0-preview.1+tag", self.version + "\n", "../package"):
            with self.subTest(bad=bad), self.assertRaises(ValueError):
                preview.check_version(bad)


if __name__ == "__main__":
    unittest.main()
