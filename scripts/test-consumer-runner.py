"""Exercise cancellation without touching an emulator, a real device or the Firebase cache."""
import importlib.util
import os
from pathlib import Path
import signal
import socket
import subprocess
import sys
import tempfile
import time
import unittest

spec = importlib.util.spec_from_file_location("consumer", Path(__file__).with_name("test-consumers.py"))
consumer = importlib.util.module_from_spec(spec)
spec.loader.exec_module(consumer)


class ConsumerTests(unittest.TestCase):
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
elif 'getprop' in sys.argv:
    print('arm64-v8a')
""")
        stub.chmod(0o755)
        for name in ("adb", "ditto", "xcrun"):
            (work / name).symlink_to(stub)
        bootstrap = """
import importlib.util, sys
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
