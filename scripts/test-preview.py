"""Offline tests for the release boundary. No credentials or public feed needed."""
import json
import zipfile
import fetch_candidate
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
        preview.wait_for_index("0.1.0-preview.3", [preview.CORE])
        self.assertGreater(now[0], 3600)
        self.assertEqual(fetch.call_count, 135)

    @patch("preview.time.sleep")
    @patch("preview.time.monotonic")
    @patch("preview.subprocess.check_output")
    def test_missing_version_times_out_with_bounded_final_request(self, fetch, clock, sleep):
        clock.side_effect = [0, 7195, 7198, 7200]
        fetch.return_value = '{"versions":[]}'
        with self.assertRaisesRegex(TimeoutError, "partial publication"):
            preview.wait_for_index("0.1.0-preview.3", [preview.CORE])
        self.assertEqual(fetch.call_args.kwargs["timeout"], 5)
        sleep.assert_called_once_with(2)

    @patch("preview.time.sleep")
    @patch("preview.subprocess.check_output")
    def test_waits_for_every_platform_including_delayed_macos(self, fetch, sleep):
        version = "0.1.0-preview.3"
        ready = json.dumps({"versions": [version]})
        fetch.side_effect = [ready, ready, '{"versions":[]}', ready]
        preview.wait_for_index(version, preview.PLATFORMS)
        self.assertEqual([call.args[0][-1] for call in fetch.call_args_list], [
            f"https://api.nuget.org/v3-flatcontainer/adame.firestore.peerless.{platform}/index.json"
            for platform in ("android", "ios", "macos", "macos")])
        sleep.assert_called_once()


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

    def test_manual_download(self):
        owner = fetch_candidate.REPO.split("/")[0]
        run = dict(id=123, path=".github/workflows/preview.yml", event="workflow_dispatch",
                   head_branch="main", head_sha=self.commit, run_attempt=1,
                   head_repository=dict(full_name=fetch_candidate.REPO),
                   actor=dict(login=owner), triggering_actor=dict(login=owner))
        job = dict(name="candidate", conclusion="success")
        origin = dict(id=123, head_sha=self.commit)
        archive = self.root / "test.zip"
        with zipfile.ZipFile(archive, "w") as bundle:
            for name in self.files + ["manifest.json"]:
                bundle.write(self.root / name, name)
        item = dict(id=456, expired=False, name="mobile-preview-123-1",
                    workflow_run=origin, digest="sha256:" + preview.sha(archive))

        def download(digest=self.digest):
            responses = {"runs/123": run, "runs/123/attempts/1/jobs": {"jobs": [job]},
                         "artifacts/456": item}
            def read(path):
                return archive.read_bytes() if path == "artifacts/456/zip" else json.dumps(responses[path])
            with patch("fetch_candidate.get", side_effect=read):
                return fetch_candidate.fetch(self.root, self.version, self.commit, digest, 123, 456)

        for target, bad in [
            (run, dict(event="pull_request", path="other", head_branch="topic", run_attempt=2,
                       head_sha="b"*40, triggering_actor=dict(login="other"),
                       actor=dict(login="other"), head_repository=dict(full_name="other"))),
            (job, dict(conclusion="failure", name="other")),
            (origin, dict(id=124, head_sha="c"*40)),
            (item, dict(id=457, expired=True, name="other", digest="bad")),
        ]:
            for key, value in bad.items():
                with self.subTest(key=key), patch.dict(target, {key: value}), self.assertRaises(ValueError):
                    download()
        with self.assertRaisesRegex(ValueError, "Manifest digest"):
            download("0"*64)
        self.assertFalse(list(self.root.glob("peerless-candidate-*")))
        result = download()
        preview.verify(result / "feed", self.version, self.commit, self.digest)
        online = (result / "qualification.md").read_text()
        self.assertIn(preview.sha(archive), online)
        self.assertIn("Verified the manual main dispatch", online)
        self.assertIn("Staging, tag and qualification remain pending", online)
        self.assertNotIn("Only the local package bytes", online)
        with zipfile.ZipFile(archive, "a") as bundle:
            bundle.writestr("../extra", b"unexpected")
        item["digest"] = "sha256:" + preview.sha(archive)
        with self.assertRaisesRegex(ValueError, "archive entries"):
            download()
        self.assertEqual(list(self.root.glob("peerless-candidate-*")), [result])

    def test_record_requires_verified_files(self):
        args = (self.root, self.version, self.commit, self.digest)
        report = record(*args, 123, 456)
        self.assertIn("/actions/runs/123/artifacts/456", report)
        self.assertNotIn(str(self.root), report)
        self.assertIn("Only the local package bytes", report)
        self.assertNotIn("Verified the manual main dispatch", report)
        self.assertIn("Android · ReadyToRun", report)
        self.assertIn("Release NativeAOT consumer", report)
        self.assertIn("iOS · NativeAOT", report)
        self.assertIn("Native macOS", report)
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

    def test_rejects_mobile_only_manifest_even_with_matching_digest(self):
        for name in self.files.copy():
            if ".macOS." in name:
                (self.root / name).unlink()
                self.files.remove(name)
        self.rehash()
        with self.assertRaisesRegex(ValueError, "Missing or unexpected"):
            preview.verify(self.root, self.version, self.commit, preview.sha(self.manifest))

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
        self.assertCountEqual(self.files, [
            f"AdamE.Firestore.Peerless{platform}.{self.version}.{suffix}"
            for platform in ("", ".Android", ".iOS", ".macOS") for suffix in ("nupkg", "snupkg")
        ])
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
