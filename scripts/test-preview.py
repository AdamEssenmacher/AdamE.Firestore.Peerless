"""Offline tests for the release boundary. No credentials or public feed needed."""
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

import preview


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
