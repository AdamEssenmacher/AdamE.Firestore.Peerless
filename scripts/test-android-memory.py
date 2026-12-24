"""Exercise the study's independent evidence checks without Android or Firebase."""
from pathlib import Path
import tempfile
import unittest

import android_memory as memory


class MemoryEvidence(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.folder = Path(tmp.name)
        self.samples = self.folder / "peerless-direct-samples.csv"
        self.settled = self.folder / "peerless-direct-settled.csv"
        self.run = self.folder / "peerless-direct-run.txt"
        self.write("smoke")

    def write(self, profile):
        count, seconds = memory.PROFILES[profile]
        launch = "launchId: " + "1" * 32
        (self.folder / "host.txt").write_text(launch + "\noutcome: done\n")
        run = [launch, f"memoryStudy: {profile}", f"memoryPassed: {profile}", "mode: peerless-direct",
               "project: demo-peerless", "nativeAot: True", "outcome: completed", "verify: identical (ok)",
               "nativeMemory: Android native heap allocated bytes", "disposeRace: ok (done)", "refusedListen: ok (done)"]
        samples = ["phase,size,seq,kind,documents,main_thread,from_cache,frame_bytes"]
        settled = ["phase,size,point,gref,wgref,surfaced_peers"]
        deferred = profile.endswith("-deferred")
        reverse = deferred or profile.endswith("-reverse")
        phases = ("replace", "fixed", "writer") if reverse else ("writer", "fixed", "replace")
        for phase in phases:
            active = 0 if phase == "writer" else 2

            def resource(point, expected):
                run.append(f"resource: {phase},100,{point},{len(run)*10000},{expected},500,900,640,2,1,1,10,20")
                if not point.startswith(("sample", "idle")) and not (deferred and point.startswith("block")):
                    run.append(f"bootNs: {phase},{point},{len(run)*1000000000}")
                    settled.append(f"{phase},100,{point},20,0,30")

            resource("before", 0)
            if active:
                samples.extend([f"{phase},100,1,initial,100,1,0,50", f"{phase},100,1,attach,5,1,0,50"])
            swaps = 0
            for b in range(1, count + 1):
                end = b * seconds * 5
                last = end + 1 if active else 0
                if active:
                    samples.extend([f"{phase},100,{last},update,100,1,0,50", f"{phase},100,{last},secondary,5,1,0,50"])
                if phase == "replace" and b < count and (seconds == 2 or end % 300 == 0):
                    swaps += 1
                    samples.append(f"replace,100,{last},attach,5,1,0,50")
                for n in range(end - seconds * 5 + 50, end + 1, 50):
                    resource(f"sample-{n}", active)
                run.append(f"block: {phase},{b},{end},{seconds},{last},{last},{swaps}")
                resource(f"block-{b}", active)
            run.append(f"frames: {phase},120,0")
            if reverse:
                for n in range(4):
                    resource(f"idle-{n}", 0)
            for n in range(1, 4):
                resource(f"removed-{n}", 0)
        self.run.write_text("\n".join(run))
        self.samples.write_text("\n".join(samples))
        self.settled.write_text("\n".join(settled))

    def test_all_profiles_allow_coalescing_with_convergence(self):
        for profile in memory.PROFILES:
            with self.subTest(profile=profile):
                self.write(profile)
                resources, report, markers = memory.validate(self.folder, profile)
                self.assertEqual(3, len(report))
                block_settles = 0 if profile.endswith("-deferred") else memory.PROFILES[profile][0]
                self.assertEqual(3 * (block_settles + 4), len(markers))
                self.assertEqual(0, resources[-1][3])

    def test_reverse_variants_distinguish_block_probes_and_disposal(self):
        for profile in ("hour-deferred", "short-reverse"):
            with self.subTest(profile=profile):
                self.write(profile)
                rows, report, _ = memory.validate(self.folder, profile)
                self.assertEqual(["replace", "fixed", "writer"], [r.split()[1] for r in report])
                self.assertEqual(12, sum(r[1].startswith("idle-") for r in rows))
                for row in rows:
                    if row[1].startswith("block-"):
                        self.assertEqual("" if profile == "hour-deferred" else 30, row[-1])
                lines = self.run.read_text().splitlines()
                i = next(i for i, line in enumerate(lines) if line.startswith("resource: replace,100,idle-1,"))
                lines[i] = lines[i-1].replace("idle-0", "idle-1")
                self.run.write_text("\n".join(lines))
                with self.assertRaisesRegex(ValueError, "idle interval"):
                    memory.validate(self.folder, profile)

    def test_reverse_runs_cannot_be_relabelled(self):
        for source, target in [("hour", "hour-reverse"), ("hour-reverse", "hour-deferred"),
                               ("hour-deferred", "hour-reverse")]:
            with self.subTest(source=source):
                self.write(source)
                self.run.write_text(self.run.read_text().replace(source, target))
                with self.assertRaises(ValueError):
                    memory.validate(self.folder, target)

    def test_reject_incomplete_or_unrelated_evidence(self):
        for path, old, new in [
            (self.samples, "fixed,100,11,update", "writer,100,11,update"),
            (self.samples, "replace,100,11,attach", "replace,100,10,attach"),
            (self.samples, "fixed,100,11,secondary", "fixed,100,9,secondary"),
            (self.settled, "replace,100,removed-3", "replace,100,removed-2"),
            (self.run, "memoryPassed: smoke", "memoryPassed: hour"),
            (self.run, "launchId: 1", "launchId: 2"),
            (self.run, "fixed,2,20,2", "fixed,2,20,nan"),
            (self.run, "frames: writer,120", "frames: writer,0"),
            (self.run, "writer,1,10,2,0,0,0", "writer,1,10,2,1,1,0"),
            (self.run, "replace,2,20,2,21,21,1", "replace,2,20,2,21,21,0"),
            (self.run, "bootNs: fixed,before", "bootNs: writer,before"),
        ]:
            with self.subTest(old=old):
                self.write("smoke")
                self.assertIn(old, path.read_text())
                path.write_text(path.read_text().replace(old, new))
                with self.assertRaises(ValueError):
                    memory.validate(self.folder, "smoke")

    def test_both_initial_snapshots_must_precede_updates_in_each_phase(self):
        original = self.samples.read_text().splitlines()
        for phase in ("fixed", "replace"):
            for kind in ("initial", "attach"):
                with self.subTest(phase=phase, kind=kind):
                    lines = original.copy()
                    row = next(line for line in lines if line.startswith(f"{phase},100,1,{kind},"))
                    lines.remove(row)
                    end = max(i for i, line in enumerate(lines) if line.startswith(phase + ","))
                    lines.insert(end + 1, row)
                    self.samples.write_text("\n".join(lines))
                    with self.assertRaisesRegex(ValueError, "initial snapshot order"):
                        memory.validate(self.folder, "smoke")

    def test_streams_can_interleave_only_inside_the_same_block_and_phase(self):
        lines = self.samples.read_text().splitlines()
        i = next(i for i, line in enumerate(lines) if line.startswith("fixed,100,11,update,"))
        lines[i], lines[i + 1] = lines[i + 1], lines[i]
        self.samples.write_text("\n".join(lines))
        memory.validate(self.folder, "smoke")
        lines[i + 1], lines[i + 3] = lines[i + 3], lines[i + 1]
        self.samples.write_text("\n".join(lines))
        with self.assertRaisesRegex(ValueError, "before block convergence"):
            memory.validate(self.folder, "smoke")
        lines[i + 1], lines[i + 3] = lines[i + 3], lines[i + 1]
        lines.append(lines.pop(i))
        self.samples.write_text("\n".join(lines))
        with self.assertRaisesRegex(ValueError, "phase order"):
            memory.validate(self.folder, "smoke")

    def test_reject_replay_before_boundary_or_after_delivery_resumes(self):
        lines = self.samples.read_text().splitlines()
        replay = next(line for line in lines if line.startswith("replace,100,11,attach,"))
        lines.remove(replay)
        boundary = next(i for i, line in enumerate(lines) if line.startswith("replace,100,11,secondary,"))
        for index, reason in ((boundary, "attachment order"), (len(lines), "before block convergence")):
            with self.subTest(index=index):
                self.samples.write_text("\n".join(lines[:index] + [replay] + lines[index:]))
                with self.assertRaisesRegex(ValueError, reason):
                    memory.validate(self.folder, "smoke")

    def test_large_heap_deltas_keep_every_byte(self):
        lines = self.run.read_text().splitlines()
        for index, line in enumerate(lines):
            if line.startswith(("resource: fixed,100,block-2,", "resource: fixed,100,removed-")):
                lines[index] = line.replace(",640,", ",12346310,")
        self.run.write_text("\n".join(lines))
        _, report, _ = memory.validate(self.folder, "smoke")
        self.assertTrue(report[1].endswith("| 12345670 | 12345670 |"), report[1])

    def test_reject_retained_registration_and_missing_samples(self):
        self.write("hour")
        original = self.run.read_text()
        for point in ("removed-3", "sample-6000"):
            data = original.splitlines()
            i = next(i for i, line in enumerate(data) if line.startswith(f"resource: fixed,100,{point},"))
            if point.startswith("removed"):
                data[i] = data[i].replace(",0,500,", ",1,500,")
            else:
                data.pop(i)
            self.run.write_text("\n".join(data))
            with self.assertRaises(ValueError):
                memory.validate(self.folder, "hour")


if __name__ == "__main__":
    unittest.main()
