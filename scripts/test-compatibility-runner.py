"""Offline regressions for the compatibility runner's cache and port handling."""

import hashlib
import json
import os
import signal
import subprocess
import sys
import time
import importlib.util
from pathlib import Path
import tempfile
import unittest
from unittest.mock import Mock, patch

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

    @patch.object(compat, "run_command")
    def test_valid_cache_avoids_network(self, download):
        self.cached.write_bytes(b"valid")
        self.assertEqual(compat.emulator_jar(self.work), self.cached)
        download.assert_not_called()

    @patch.object(compat, "run_command")
    def test_corrupt_cache_is_preserved_and_download_verified(self, download):
        self.cached.write_bytes(b"partial")
        def provide(data):
            def write(command):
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

    @patch.object(compat, "run_command")
    def test_readiness_validates_a_commit_outside_listener_targets(self, run):
        fixture = "a"*32
        name = f"projects/demo-peerless/databases/(default)/documents/compat_{fixture}/access/independent/ready"
        response = self.work / "ready.json"
        data = dict(name=name, fields={"marker": {"stringValue": "ready"}}, updateTime="2026-01-02T00:00:00Z")
        response.write_text(json.dumps(data))
        compat.warm_up(fixture, response)
        command = run.call_args.args[0]
        self.assertEqual(command[-1], f"http://127.0.0.1:8181/v1/{name}")
        self.assertEqual(command[command.index("--request")+1], "PATCH")
        self.assertEqual(command[command.index("--max-time")+1], "180")
        self.assertEqual(command[command.index("--output")+1], response)
        self.assertEqual(json.loads(command[command.index("--data")+1]), {"fields": data["fields"]})
        for invalid in (dict(name="wrong"), dict(fields={}), dict(updateTime=None)):
            with self.subTest(invalid=invalid), self.assertRaisesRegex(RuntimeError, "readiness write"):
                response.write_text(json.dumps(data | invalid))
                compat.warm_up(fixture, response)

    @patch.object(compat, "warm_up")
    def test_startup_wait_is_bounded_and_requires_a_live_server(self, warm):
        log = self.work / "firestore.log"
        log.write_text("")
        server = Mock()
        server.poll.return_value = None
        with patch.object(compat.time, "monotonic", side_effect=[0, 120]), self.assertRaises(TimeoutError):
            compat.wait_ready(server, log, "fixture")
        warm.assert_not_called()
        log.write_text("Dev App Server is now running")
        server.poll.side_effect = [None, 1]
        with self.assertRaisesRegex(RuntimeError, "exited during readiness"):
            compat.wait_ready(server, log, "fixture")
        warm.assert_called_once()

    @patch.object(compat, "run_command")
    @patch.object(compat, "emulator_process")
    @patch.object(compat.socket, "socket")
    def test_failed_readiness_blocks_mobile_launch(self, socket, emulator, run):
        self.cached.write_bytes(b"valid")
        server = emulator.return_value.__enter__.return_value
        server.poll.return_value = None
        def start(*args, **kwargs):
            kwargs["stdout"].write(b"Dev App Server is now running")
            kwargs["stdout"].flush()
            return emulator.return_value

        emulator.side_effect = start
        run.side_effect = subprocess.CalledProcessError(28, "curl")
        with self.assertRaises(subprocess.CalledProcessError):
            compat.run(self.work, "ios", "simulator")
        run.assert_called_once()
        self.assertEqual(run.call_args.args[0][0], "curl")

    @patch.object(compat.signal, "signal")
    @patch.object(compat, "run")
    def test_both_platforms_run_the_same_three_passes(self, run, handlers):
        # What an app gets first, then full frames by the app's switch, then changes-only frames with no back-off.
        passes = ["default", "full", "changes-always"]
        for platform in ("android", "ios"):
            with self.subTest(platform=platform):
                run.reset_mock()
                with patch.object(sys, "argv", ["test-compatibility.py", platform, "device"]):
                    compat.main()
                self.assertEqual([call.args[1:] for call in run.call_args_list],
                                 [(platform, "device", frames) for frames in passes])
                # Each pass has its own emulator's files, gone before the next starts.
                work = [call.args[0] for call in run.call_args_list]
                self.assertEqual(len(set(work)), len(passes))
                self.assertFalse(any(directory.exists() for directory in work))

    @patch.object(compat, "warm_up")
    @patch.object(compat, "run_command")
    @patch.object(compat, "emulator_process")
    @patch.object(compat.socket, "socket")
    def test_mobile_launch_is_told_its_fixture_and_frames(self, socket, emulator, run, warm):
        self.cached.write_bytes(b"valid")
        emulator.return_value.__enter__.return_value.poll.return_value = None
        def start(*args, **kwargs):
            kwargs["stdout"].write(b"Dev App Server is now running")
            kwargs["stdout"].flush()
            return emulator.return_value

        emulator.side_effect = start
        for frames in ("default", "full", "changes-always"):
            with self.subTest(frames=frames):
                run.reset_mock()
                with patch.dict(os.environ, PEERLESS_COMPAT_FRAMES="inherited"):
                    compat.run(self.work, "android", "emulator-5554", frames)
                run.assert_called_once()
                self.assertEqual(run.call_args.args[0][1:], ["--compat", "emulator-5554"])
                env = run.call_args.kwargs["env"]
                self.assertEqual(env["PEERLESS_COMPAT_FRAMES"], frames)
                self.assertEqual(env["PEERLESS_COMPAT_FIXTURE"], warm.call_args.args[0])
                rules = (self.work / "compat.rules").read_text()
                self.assertIn(f"match /compat_{env['PEERLESS_COMPAT_FIXTURE']}/changes/{{view}}/{{id}}", rules)
                # The write a case needs the server to reject: a locked document is never updated.
                self.assertIn("allow update: if database == '(default)' && validFixture() && !id.matches('locked.*');",
                              rules)

        # A caller that names no pass gets what an app gets.
        run.reset_mock()
        with patch.dict(os.environ, PEERLESS_COMPAT_FRAMES="inherited"):
            compat.run(self.work, "android", "emulator-5554")
        self.assertEqual(run.call_args.kwargs["env"]["PEERLESS_COMPAT_FRAMES"], "default")

    @patch.object(compat.os, "killpg", side_effect=PermissionError)
    @patch.object(compat.subprocess, "Popen")
    def test_emulator_shutdown_targets_only_owned_jvm(self, popen, killpg):
        for slow in (False, True):
            with self.subTest(slow=slow):
                server = popen.return_value
                server.reset_mock()
                server.wait.side_effect = [subprocess.TimeoutExpired("java", 10), 0] if slow else [0]
                with compat.emulator_process(["java"]) as child:
                    self.assertIs(child, server)
                server.terminate.assert_called_once_with()
                self.assertEqual(server.kill.call_count, int(slow))
                server.wait.assert_called_with(timeout=2 if slow else 10)
                killpg.assert_not_called()

    @patch.object(compat.os, "killpg")
    @patch.object(compat.subprocess, "Popen")
    def test_group_permission_error_preserves_command_result(self, popen, killpg):
        for status in (0, 23):
            with self.subTest(status=status):
                child = popen.return_value
                child.reset_mock()
                child.poll.return_value = child.returncode = status
                # TERM succeeds, then Darwin rejects the group liveness probe.
                killpg.side_effect = [None, PermissionError()]
                if status:
                    with self.assertRaises(subprocess.CalledProcessError) as failure:
                        compat.run_command(["curl"])
                    self.assertEqual(failure.exception.returncode, status)
                else:
                    compat.run_command(["test-ios-managed.sh"])
                child.wait.assert_called_once_with(timeout=2)
                child.kill.assert_not_called()

    @patch.object(compat.os, "killpg", side_effect=PermissionError)
    @patch.object(compat.subprocess, "Popen")
    def test_group_permission_error_still_reaps_running_child_on_cancellation(self, popen, killpg):
        child = popen.return_value
        child.wait.side_effect = [subprocess.TimeoutExpired("runner", 2), -signal.SIGKILL]
        with self.assertRaises(SystemExit) as failure:
            with compat.process_group(["runner"]):
                raise SystemExit(143)
        self.assertEqual(failure.exception.code, 143)
        child.kill.assert_called_once_with()
        self.assertEqual(child.wait.call_count, 2)
        child.wait.assert_called_with(timeout=2)

    def test_sigterm_reaps_server_and_stubborn_runner_and_signals_descendant(self):
        # Never touch a device, a real jar or a host port. Only signal the wrapper.
        scripts = self.work / "scripts"
        scripts.mkdir()
        server = self.work / "java"
        server.write_text("""#!/bin/sh
echo $$ > "$STUB_DIR/server.pid"
echo 'Dev App Server is now running'
exec sleep 60
""")
        runner = scripts / "test-android-managed.sh"
        runner.write_text("""#!/bin/sh
echo $$ > runner.pid
sh -c 'trap "touch signalled; exit 0" TERM; touch ready; while true; do sleep 1; done' &
trap '' TERM
wait
exec sleep 60
""")
        server.chmod(0o755)
        runner.chmod(0o755)
        bootstrap = """
import importlib.util, sys
from pathlib import Path
from unittest.mock import MagicMock
spec = importlib.util.spec_from_file_location("compat", sys.argv.pop(1))
compat = importlib.util.module_from_spec(spec)
spec.loader.exec_module(compat)
compat.socket.socket = MagicMock()
compat.emulator_jar = lambda work: work / "stub.jar"
compat.warm_up = lambda fixture, response: None
compat.ROOT = Path.cwd()
compat.main()
"""
        env = dict(os.environ, STUB_DIR=str(self.work), PATH=f"{self.work}:{os.environ['PATH']}")
        wrapper = subprocess.Popen([sys.executable, "-B", "-c", bootstrap, compat.__file__, "android", "emulator-5554"],
                                   cwd=self.work, env=env)
        try:
            for _ in range(100):
                if (self.work / "ready").exists():
                    break
                self.assertIsNone(wrapper.poll())
                time.sleep(0.05)
            else:
                self.fail("Managed runner did not start")
            wrapper.terminate()
            time.sleep(0.25)
            wrapper.terminate()  # A repeated signal must not interrupt cleanup.
            self.assertEqual(wrapper.wait(timeout=10), 128 + signal.SIGTERM)
            self.assertTrue((self.work / "signalled").exists())
            for name in ("server.pid", "runner.pid"):
                with self.assertRaises(ProcessLookupError):
                    os.kill(int((self.work / name).read_text()), 0)
        finally:
            if wrapper.poll() is None:
                wrapper.kill()
                wrapper.wait(timeout=5)
            for path in self.work.glob("*.pid"):
                try:
                    stop = os.kill if path.name == "server.pid" else os.killpg
                    stop(int(path.read_text()), signal.SIGKILL)
                except (ProcessLookupError, PermissionError):
                    pass


if __name__ == "__main__":
    unittest.main()
