"""Offline report and launcher checks. No Firebase, devices or mobile workloads."""
import csv
import importlib.util
import os
import re
from pathlib import Path
import shutil
import signal
import subprocess
import tempfile
import time
import unittest

SCRIPTS = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location("report", SCRIPTS / "summarize-workload.py")
report = importlib.util.module_from_spec(spec)
spec.loader.exec_module(report)


class Workloads(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.out = Path(temp.name)
        (self.out / "host.txt").write_text("host load before: test\nhost load after: test\n")

    def fixture(self, profile="smoke", mode="peerless", page=False):
        run = [f"mode: {mode}", "device: synthetic", "project: demo-peerless", "nativeAot: True",
               f"workload: {profile}", f"workloadPassed: {profile}", "nativeMemory: test", "outcome: completed"]
        if page:
            run.append("backlogVersion: 2")
        with (self.out / f"{mode}-settled.csv").open("w") as settle, (self.out / f"{mode}-samples.csv").open("w") as data:
            settled, samples = csv.writer(settle), csv.writer(data)
            settled.writerow(["phase", "size", "point"])
            samples.writerow(["phase", "size", "seq", "kind", "main_thread", "from_cache", "documents",
                              "wall_us", "alloc_bytes", "frame_bytes", "write_to_done_ms"])
            for (phase, size), case in report.plan(profile, page).items():
                def record(version, kind):
                    samples.writerow([phase, size, version, kind, 1, int(kind == "cache"),
                                      5 if kind in ("attach", "secondary") else size, 300, 2000,
                                      "" if mode == "peered" else 1024, 4.1])

                def resource(point, active):
                    elapsed = len(run) * (30000 if profile in report.REPEATS else 1000)
                    run.append(f"resource: {phase},{size},{point},{elapsed},{active},1024,10000,512,0,0,0,0,10")

                settled.writerow([phase, size, "before-listen"])
                settled.writerow([phase, size, "after-remove"])
                record(1, "initial")
                resource("before", 0)
                if case is None:
                    for _ in range(5):
                        record(1, "cache")
                        record(1, "confirm")
                else:
                    writes, seconds, swaps = case
                    active = 2 if swaps else 1
                    resource("active", active)
                    if profile not in report.REPEATS:
                        record(writes + 1, "update")  # Updates may coalesce, but the final version is mandatory.
                    if profile in ("backlog", "backlog-reverse"):
                        if page:
                            run.append(f"restMs: {phase},{size}," + "10," * (writes - 1) + "5")
                        for sent in range(50, writes + 1, 50):
                            run.append(f"writer: {phase},{size},{sent},{sent * seconds / writes},1")
                        run.append(f"converted: {phase},{size},{seconds}")
                    if swaps:
                        stride = writes // (swaps + 1)
                        for v in range(1, writes + 1, stride):
                            record(v, "attach")
                            if profile in report.REPEATS and v + stride == writes + 1:
                                record(writes + 1, "update")
                            record(v + stride, "secondary")
                        if profile not in report.REPEATS:
                            for _ in range(swaps):
                                resource("replace", active)
                    for n in range(1, seconds // 10 + 1):
                        if profile in report.REPEATS and n % 6 == 0 and n < 60:
                            resource("replace", active)
                        resource("sample", active)
                    resource("end", active)
                    run.append(f"delivery: {phase},{size},{writes},{seconds},{writes+1},{swaps},60,0,17")
                if profile in report.REPEATS:
                    resource("disposed", 0)
                    resource("idle", 0)
                resource("settled", 0)
        (self.out / f"{mode}-run.txt").write_text("\n".join(run))

    def test_profiles_allow_coalescing_and_ordinary_bindings_without_frame_bytes(self):
        for profile, mode in [("smoke", "peerless"), ("matrix", "peerless-direct"), ("soak", "peered")]:
            self.fixture(profile, mode)
            self.assertIn("Process resources", report.summarize(self.out, profile, mode))

    def test_fixed_repeat_is_checked_and_reported_like_repeat(self):
        self.fixture("repeat-fixed", "peered")
        self.assertIn("| repeat-fixed-6 | 512 | 512 | 512 | 512 |", report.summarize(self.out, "repeat-fixed", "peered"))
        with self.assertRaises(ValueError):
            report.summarize(self.out, "repeat", "peered")

    def test_only_a_later_fixed_cycle_may_start_from_the_cache(self):
        for profile, cycle, allowed in [("repeat-fixed", 2, True), ("repeat-fixed", 1, False), ("repeat", 2, False)]:
            with self.subTest(profile=profile, cycle=cycle):
                self.fixture(profile)
                path = self.out / "peerless-samples.csv"
                rows = path.read_text()
                first = f"{profile}-{cycle},100,1,initial,1,0,"
                self.assertEqual(1, rows.count(first))
                path.write_text(rows.replace(first, first[:-2] + "1,"))
                if allowed:
                    self.assertIn("at the start of: repeat-fixed-2.", report.summarize(self.out, profile, "peerless"))
                else:
                    with self.assertRaises(ValueError):
                        report.summarize(self.out, profile, "peerless")

    def test_repeat_preserves_cycle_order_and_requires_idle(self):
        self.fixture("repeat")
        summary = report.summarize(self.out, "repeat", "peerless")
        self.assertIn("| repeat-6 | 512 | 512 | 512 | 512 |", summary)
        run = self.out / "peerless-run.txt"
        lines = run.read_text().splitlines()
        pos = next(i for i, line in enumerate(lines) if line.startswith("resource: repeat-2,100,idle,"))
        before = next(i for i, line in enumerate(lines) if line.startswith("resource: repeat-2,100,before,"))
        for idx, replacement in [(pos, lines[pos-1].replace("disposed", "idle")),
                                 (pos, lines[pos].replace(",0,1024", ",1,1024")),
                                 (before, lines[before].replace(",10000,", ",0,"))]:
            with self.subTest(replacement=replacement):
                run.write_text("\n".join(lines[:idx] + [replacement] + lines[idx+1:]))
                with self.assertRaises(ValueError):
                    report.summarize(self.out, "repeat", "peerless")
        run.write_text("\n".join(lines))
        path = self.out / "peerless-samples.csv"
        samples = path.read_text().splitlines()
        for i, j in [(3, 4), (4, 6), (4, len(samples)-1)]:
            reordered = samples.copy()
            reordered.insert(j, reordered.pop(i))
            path.write_text("\n".join(reordered))
            with self.assertRaises(ValueError):
                report.summarize(self.out, "repeat", "peerless")

    def test_repeat_trends_use_only_warmed_samples_and_report_idle_peaks(self):
        self.fixture("repeat")
        path = self.out / "peerless-run.txt"
        lines = path.read_text().splitlines()
        for i, line in enumerate(lines):
            if line.startswith("resource:"):
                fields = line.split(",")
                if fields[2] == "sample":
                    fields[7] = fields[0][-1]
                elif fields[2] == "idle":
                    fields[7] = "2560"
                lines[i] = ",".join(fields)
        path.write_text("\n".join(lines))
        summary = report.summarize(self.out, "repeat", "peerless")
        self.assertIn("| Native bytes | 2.0 | 3.0 | 4.0 | 5.0 | 6.0 | Investigate", summary)
        self.assertIn("| 512 / 2560 / 512 |", summary)
        self.assertIn("| repeat-1 | 512 | 512 | 2560 | 512 |", summary)

    def test_reject_invalid_or_incomplete_evidence(self):
        for file, before, after in [
            ("run.txt", "outcome: completed", "outcome: failed"),
            ("run.txt", "workloadPassed: smoke", "workloadPassed: soak"),
            ("run.txt", "soak-5,10,30,6,31,2", "soak-5,10,30,5,31,2"),
            ("run.txt", "soak-5,10,30,6,31,2", "soak-5,10,30,6,31,0"),
            ("samples.csv", "31,update", "30,update"),
            ("samples.csv", "31,secondary", "30,secondary"),
            ("samples.csv", "attach,1,0", "attach,1,1"),
            ("samples.csv", "confirm,1,0", "confirm,1,1"),
            ("samples.csv", "2000,1024", "2000,0"),
            ("samples.csv", "1024,4.1", "1024,nan"),
            ("settled.csv", "after-remove", "missing"),
        ]:
            with self.subTest(before=before, after=after):
                self.fixture()
                path = self.out / ("peerless-" + file)
                self.assertIn(before, path.read_text())
                path.write_text(path.read_text().replace(before, after))
                with self.assertRaises(ValueError):
                    report.summarize(self.out, "smoke", "peerless")

    def test_each_gc_counter_and_pause_time_must_be_monotonic(self):
        self.fixture()
        path = self.out / "peerless-run.txt"
        original = path.read_text()
        active = next(line for line in original.splitlines() if "normal-5,10,active," in line)
        for column, metric in enumerate(("gen0", "gen1", "gen2", "pause_ms"), start=8):
            with self.subTest(metric=metric):
                fields = active.split(",")
                fields[column] = "0.125" if metric == "pause_ms" else "1"
                path.write_text(original.replace(active, ",".join(fields)))
                with self.assertRaisesRegex(ValueError, "counter regression at end"):
                    report.summarize(self.out, "smoke", "peerless")

    def test_soak_delivery_distinguishes_boundary_writes_attachments_and_empty_blocks(self):
        self.fixture("soak")
        path = self.out / "peerless-samples.csv"
        lines = path.read_text().splitlines()
        row = next(line for line in lines if ",update," in line)
        lines[lines.index(row):lines.index(row)] = [
            row.replace(",18001,", ",3001,").replace("4.1", "12.5"),
            row.replace(",18001,", ",3002,").replace("4.1", "80.5"),
        ]
        path.write_text("\n".join(lines).replace("write_to_done_ms", "write_to_callback_ms"))
        summary = report.summarize(self.out, "soak", "peerless")
        self.assertIn("| 1–3000 | update | 1 | 12.50 / 12.50 / 12.50 | 12.50 |", summary)
        self.assertIn("| 3001–6000 | update | 1 | 80.50 / 80.50 / 80.50 | 80.50 |", summary)
        self.assertIn("| 6001–9000 | update | 0 | — | — |", summary)
        self.assertIn("| 15001–18000 | secondary | 10 |", summary)

    def test_soak_warning_shows_small_increases_in_large_byte_counts(self):
        self.fixture("soak")
        path = self.out / "peerless-run.txt"
        lines = path.read_text().splitlines()
        for i, index in enumerate(j for j, line in enumerate(lines) if ",sample," in line):
            lines[index] = lines[index].replace(",512,", f",{10000000 + i // 60},")
        path.write_text("\n".join(lines))
        summary = report.summarize(self.out, "soak", "peerless")
        self.assertIn("| Native bytes | 10000001.0 | 10000002.0 | 10000003.0 | 10000004.0 | 10000005.0 | "
                      "Investigate monotonic growth |", summary)
        self.assertIn("| soak-5 | 100 | 3600.00 | 5.00 |", summary)

    def test_backlog_tracks_acknowledged_but_undelivered_versions_and_accepts_empty_blocks(self):
        for profile in ("backlog", "backlog-reverse"):
            self.fixture(profile)
            summary = report.summarize(self.out, profile, "peerless")
            self.assertIn("| normal-10 | 10 | 50 | 5.000 | 50 | 0 | — | — | — |", summary)
            self.assertIn("| normal-10 | 10 | 300 | 30.000 | 300 | 1 | 4.10 | 0.30 | 30.000 |", summary)
            self.assertEqual(profile == "backlog", summary.index("normal-10") < summary.index("normal-5"))

    def failed_backlog(self):
        self.fixture("backlog", page=True)
        pending = self.out / "pending"
        pending.mkdir()
        path = pending / "peerless-run.txt"
        data = (self.out / path.name).read_text().replace("workloadPassed: backlog", "failure: deadline")
        data = data.replace("outcome: completed", "outcome: failed")
        data = data.replace("converted: page-10,5,30", "deadline: page-10,5,214,90")
        data = data.replace("delivery: page-10,5,300,30,301,0,60,0,17", "")
        identity = "launchId: token\nemulator: localhost:8181\n"
        (self.out / "host.txt").write_text(identity + "mode: peerless\n")
        path.write_text(identity + data)
        return path

    def test_failed_backlog_records_deadline_and_later_checkpoints_but_no_pass(self):
        path = self.failed_backlog()
        subprocess.run(["python3", SCRIPTS / "summarize-workload.py", self.out, "backlog", "peerless",
                        "--partial"], check=True, capture_output=True)
        text = (path.parent / "partial.md").read_text()
        self.assertIn("# FAILED", text)
        self.assertIn("Timed out at v214 after 90.000 s", text)
        self.assertIn("| normal-5 | 1000 | 150 | 30.000 | 1 | 150 |", text)
        self.assertFalse((self.out / "summary.md").exists())
        with self.assertRaises(ValueError):
            report.summarize(path.parent, "backlog", "peerless")
        path.write_text(path.read_text().split("writer: normal-10,10,50")[0])
        self.assertIn("No checkpoint", report.partial(self.out, "backlog", "peerless"))

    def test_partial_rejects_stale_launch_wrong_outcome_and_invalid_checkpoints(self):
        path = self.failed_backlog()
        text = path.read_text()
        for before, after in [("launchId: token", "launchId: stale"), ("outcome: failed", "outcome: completed"),
                              ("50,5.0,1", "50,5.0,55"), ("5,214,90", "5,301,90")]:
            with self.subTest(before=before):
                self.assertIn(before, text)
                path.write_text(text.replace(before, after))
                with self.assertRaises(ValueError):
                    report.partial(self.out, "backlog", "peerless")

    def test_backlog_stage_latency_pairs_coalesced_versions_to_their_own_response(self):
        self.fixture("backlog", page=True)
        summary = report.summarize(self.out, "backlog", "peerless")
        self.assertIn("page-10 | 5 | 10.00 / 10.00 / 10.00 | 3.80 / 3.80 / 3.80 | -1.20 / -1.20 / -1.20", summary)
        path = self.out / "peerless-run.txt"
        path.write_text(path.read_text().replace("restMs: page-10,5,10,", "restMs: page-10,5,"))
        with self.assertRaisesRegex(ValueError, "response series"):
            report.summarize(self.out, "backlog", "peerless")

    def test_dispatch_uses_observed_versions_and_allows_early_submission(self):
        rows = [dict(seq="2", write_to_done_ms="10", wall_us="2000", dispatch_us="7000"),
                dict(seq="4", write_to_done_ms="16", wall_us="3000", dispatch_us="1000")]
        self.assertEqual(([-1, 9], [7, 1]), report.dispatch_intervals(rows, [2, 30, 3]))
        for invalid in ("-1", "nan", "inf", "9000", ""):
            with self.subTest(invalid=invalid), self.assertRaises(ValueError):
                report.dispatch_intervals([dict(rows[0], dispatch_us=invalid)], [2])

    def test_dispatch_requires_complete_and_consistent_trace(self):
        cases = {("page-10", 5): (1, 1, 0)}
        run = {"restMs": ["page-10,5,2"], "dispatch": ["android-main"]}
        row = dict(seq="2", kind="update", write_to_done_ms="10", wall_us="2000", dispatch_us="7000",
                   java_encode_us="1500", java_to_dotnet_us="1750", dotnet_us="250")
        rows = {("page-10", 5): [row]}
        lines = report.stages(cases, run, rows, "peerless-direct")
        self.assertIn("| page-10 | 5 | -1.00 / -1.00 / -1.00 | 7.00 / 7.00 / 7.00 | 7.00 |", lines)
        for marker in ([], ["unknown"], ["android-main", "android-main"]):
            with self.assertRaisesRegex(ValueError, "dispatch"):
                report.stages(cases, dict(run, dispatch=marker), rows, "peerless-direct")
        del row["dispatch_us"]
        with self.assertRaisesRegex(ValueError, "dispatch"):
            report.stages(cases, run, rows, "peerless-direct")

    def test_android_conversion_breakdown_keeps_encode_out_of_bridge(self):
        rows = {("normal-10", 10): [
            dict(seq="2", kind="update", write_to_done_ms="12", wall_us="5000",
                 java_encode_us="2000", java_to_dotnet_us="3000", dotnet_us="2000")]}
        lines = report.stages({("normal-10", 10): (1, 1, 0)}, {"restMs": ["normal-10,10,4"]},
                              rows, "peerless-direct")
        self.assertIn("| normal-10 | 10 | 0.0020 | 0.0010 | 0.0020 |", lines)

    def test_backlog_rejects_invalid_progress_or_completion(self):
        self.fixture("backlog")
        path = self.out / "peerless-run.txt"
        text = path.read_text()
        for before, after in [
            ("writer: normal-10,10,50,5.0,1", ""),
            ("writer: normal-10,10,50,5.0,1", "writer: normal-10,10,50,5.0,52"),
            ("writer: normal-10,10,100,10.0,1", "writer: normal-10,10,100,4.0,1"),
            ("converted: normal-5,1000,30", ""),
            ("converted: normal-5,1000,30", "converted: normal-5,1000,31"),
            ("converted: normal-5,1000,30", "converted: normal-5,1000,nan"),
        ]:
            with self.subTest(after=after):
                self.assertIn(before, text)
                path.write_text(text.replace(before, after))
                with self.assertRaises(ValueError):
                    report.summarize(self.out, "backlog", "peerless")

    def test_matrix_requires_every_resource_sample(self):
        self.fixture("matrix")
        path = self.out / "peerless-run.txt"
        lines = path.read_text().splitlines()
        lines.remove(next(line for line in lines if ",sample," in line))
        path.write_text("\n".join(lines))
        with self.assertRaisesRegex(ValueError, "resource series"):
            report.summarize(self.out, "matrix", "peerless")

    def test_secondary_cannot_precede_writes_or_exceed_final_version(self):
        for version in (1, 999):
            with self.subTest(version=version):
                self.fixture()
                path = self.out / "peerless-samples.csv"
                lines = path.read_text().splitlines()
                first = next(i for i, line in enumerate(lines) if ",secondary," in line)
                row = lines[first].split(",")
                row[2] = str(version)
                lines.insert(first if version == 1 else len(lines), ",".join(row))
                path.write_text("\n".join(lines))
                with self.assertRaisesRegex(ValueError, "secondary convergence"):
                    report.summarize(self.out, "smoke", "peerless")

    def test_query_frames_line_is_reported_and_must_be_what_an_app_gets(self):
        def run_with(mode, *lines):
            self.fixture("smoke", mode)
            path = self.out / f"{mode}-run.txt"
            path.write_text(path.read_text() + "\n" + "\n".join(lines))
            return report.summarize(self.out, "smoke", mode)

        counted = "full 6, changes-only 40, not raised 2, skipped callbacks 2; 6 listeners"
        # A run from before the line was written says nothing about its frames, and its summary is what it was.
        self.fixture("smoke", "peerless")
        self.assertNotIn("query listeners", report.summarize(self.out, "smoke", "peerless"))
        summary = run_with("peerless", f"queryFrames: workload: changes; {counted}")
        self.assertIn("Its 6 query listeners got what an app's get, changes-only frames: 40 of them and 6 full "
                      "frames, and 2 frames the app was not shown", summary)
        summary = run_with("peerless-direct", "fullQueryFramesSwitch: set",
                           "queryFrames: workload: full; full 46, changes-only 0, not raised 0, skipped callbacks 0; 6 listeners")
        self.assertIn("The app's full-frames switch was set, so its 6 query listeners got full frames: 46", summary)
        self.assertNotIn("query listeners", run_with("peered", "queryFrames: workload: binding"))
        for mode, lines, reason in [
                ("peerless", [f"queryFrames: workload: full; {counted}"], "query frames other than an app's"),
                ("peerless", ["fullQueryFramesSwitch: set", f"queryFrames: workload: changes; {counted}"],
                 "query frames other than an app's"),
                ("peerless", [f"queryFrames: workload: changes+full; {counted}"], "unreadable queryFrames"),
                ("peerless", ["queryFrames: workload: changes; frames not counted; 6 listeners"], "unreadable queryFrames"),
                ("peerless", ["queryFrames: workload: changes; full 6, changes-only 40, not raised 2, "
                              "skipped callbacks 1; 6 listeners"], "inconsistent queryFrames counts"),
                ("peerless", [f"queryFrames: workload: changes; {counted}"] * 2, "repeated queryFrames"),
                ("peered", [f"queryFrames: workload: changes; {counted}"], "ordinary binding with Peerless frames")]:
            with self.subTest(mode=mode, lines=lines), self.assertRaisesRegex(Exception, re.escape(reason)):
                run_with(mode, *lines)

    def test_full_frames_switch_is_the_only_extra_workload_argument(self):
        for platform, args in (("android", ["--es", "workload", "smoke", "--ez", "fullQueryFrames", "true"]),
                               ("ios", ["-workload", "smoke", "-fullQueryFrames", "YES"])):
            def check(extras, **env):
                return subprocess.run(
                    ["bash", "-c", 'source "$0"; check_workload_launch "$@"', SCRIPTS / "lib" / "benchmark-checks.sh",
                     platform, *extras],
                    env=dict(os.environ, PEERLESS_WORKLOAD="smoke", **env), capture_output=True, text=True).returncode
            with self.subTest(platform=platform):
                self.assertEqual(check(args, PEERLESS_FULL_QUERY_FRAMES="1"), 0)
                self.assertEqual(check(args), 2)
                self.assertEqual(check(args[:-1] + ["false"], PEERLESS_FULL_QUERY_FRAMES="1"), 2)
                self.assertEqual(check([" ".join(args)], PEERLESS_FULL_QUERY_FRAMES="1"), 2)
                self.assertEqual(check(args + ["--ei", "updates", "1"], PEERLESS_FULL_QUERY_FRAMES="1"), 2)

    def test_launchers_reject_direct_or_mismatched_workload_arguments(self):
        for platform in ("android", "ios", "ios-device"):
            runner = SCRIPTS / f"run-{platform}-benchmark.sh"
            args = ["--es", "workload", "smoke"] if platform == "android" else ["-workload", "smoke"]
            for profile, extras in [("", args), ("matrix", args), ("smoke", []), ("smoke", args * 2)]:
                with self.subTest(platform=platform, profile=profile, extras=extras):
                    result = subprocess.run([runner, "unused", "peered", *extras],
                                            env=dict(os.environ, PEERLESS_WORKLOAD=profile),
                                            capture_output=True, text=True)
                    self.assertEqual(result.returncode, 2, result.stderr)
                    self.assertIn("run-workload.sh", result.stderr)

    def test_invalid_profile_rejected_before_any_device_operation(self):
        result = subprocess.run([SCRIPTS / "run-workload.sh", "android", "unused", "typo"], capture_output=True)
        self.assertEqual(result.returncode, 2)

    def test_device_lock_spans_worktrees_ports_and_modes_and_releases_on_exit(self):
        other = self.out / "other" / "scripts"
        (other / "lib").mkdir(parents=True)
        for name in ("run-android-benchmark.sh", "lib/android-benchmark-lock.py",
                     "lib/benchmark-checks.sh", "lib/logcat-buffers.sh"):
            shutil.copy2(SCRIPTS / name, other / name)
        # Hold the owner inside a fake build. No adb calls should reach the contested device.
        for name, body in {
            "adb": 'echo "$*" >> "$TRACE"; exit 0',
            "curl": """printf '{"firestore":{"port":%s}}' "$FIRESTORE_PORT" """,
            "dotnet": """touch "$TRACE.build"
while [ -e "$TRACE.hold" ]; do sleep 0.05; done
exit 42""",
        }.items():
            tool = self.out / name
            tool.write_text("#!/bin/sh\n" + body + "\n")
            tool.chmod(0o700)

        def launch(root, serial, port, workload, trace):
            env = dict(os.environ, HOME=str(self.out), PATH=f"{self.out}:{os.environ['PATH']}",
                       ALLOW_DEVICE="1", FIRESTORE_PORT=str(port), TRACE=str(self.out / trace),
                       PEERLESS_WORKLOAD="smoke" if workload else "")
            args = ["--es", "workload", "smoke"] if workload else []
            return subprocess.Popen([root / "run-android-benchmark.sh", serial, "peered", *args],
                                    env=env, stderr=subprocess.PIPE, text=True)

        for serial, workload in [("phone-A", True), ("emulator-5556", False)]:
            with self.subTest(serial=serial):
                hold = self.out / "owner.hold"
                hold.touch()
                with launch(SCRIPTS, serial, 8181, workload, "owner") as owner:
                    try:
                        ready = self.out / "owner.build"
                        deadline = time.monotonic() + 15
                        while not ready.exists() and owner.poll() is None and time.monotonic() < deadline:
                            time.sleep(.05)
                        self.assertTrue(ready.exists(), "owner never reached build")
                        ready.unlink()
                        for mode in (True, False):
                            with launch(other, serial, 8281, mode, "contender") as contender:
                                _, error = contender.communicate(timeout=15)
                                self.assertEqual(contender.returncode, 1, error)
                                self.assertIn(f"already running on {serial}", error)
                                self.assertFalse((self.out / "contender").exists())
                        with launch(other, "phone-B", 8381, True, "independent") as independent:
                            _, error = independent.communicate(timeout=15)
                            self.assertEqual(independent.returncode, 42, error)
                        # Exercise both an ordinary unsuccessful exit and a launcher killed
                        # without running its EXIT trap while the build child is still alive.
                        if not workload:
                            owner.kill()
                            owner.wait(timeout=15)
                            with launch(other, serial, 8281, True, "after-kill") as after_kill:
                                _, error = after_kill.communicate(timeout=15)
                                self.assertEqual(after_kill.returncode, 42, error)
                    finally:
                        hold.unlink()
                        owner.communicate(timeout=15)
                    self.assertEqual(owner.returncode, 42 if workload else -signal.SIGKILL)
                with launch(other, serial, 8281, not workload, "retry") as retry:
                    _, error = retry.communicate(timeout=15)
                    self.assertEqual(retry.returncode, 42, error)

    def test_percentiles_are_nearest_rank(self):
        self.assertEqual(report.percentiles(range(1, 101)), "50.00 / 95.00 / 99.00")


if __name__ == "__main__":
    unittest.main()
