"""Validate one dedicated workload run, then publish descriptive statistics."""
import argparse
import csv
import math
import re
from collections import defaultdict
from pathlib import Path
from statistics import median


REPEATS = ("repeat", "repeat-fixed")


def plan(profile, page=False):
    if profile in REPEATS:
        return {(f"{profile}-{cycle}", 100): (3000, 600, 9) for cycle in range(1, 7)}
    if profile == "soak":
        return {("soak-5", 100): (18000, 3600, 59)}
    if profile == "smoke":
        return {("metadata", 10): None, ("normal-5", 10): (10, 2, 0),
                ("text-1", 1): (2, 2, 0), ("blob-1", 10): (2, 2, 0), ("soak-5", 10): (30, 6, 2)}
    if profile in ("backlog", "backlog-reverse"):
        cases = {("page-10", 5): (300, 30, 0)} if page else {}
        cases.update({("normal-10", n): (300, 30, 0) for n in (10, 100, 500, 1000)})
        cases["normal-5", 1000] = (150, 30, 0)
        return cases if profile == "backlog" else dict(reversed(list(cases.items())))
    if profile != "matrix":
        raise ValueError("unknown profile")
    sizes = (10, 100, 500, 1000)
    cases = {("metadata", n): None for n in sizes}
    for rate in (1, 5, 10):
        for shape, n in [("normal", n) for n in sizes] + [("text", 1), ("blob", 10)]:
            cases[(f"{shape}-{rate}", n)] = (30 * rate, 30, 0)
    return cases


def require(ok, message):
    if not ok:
        raise ValueError(message)


def nonnegative(value):
    number = float(value)
    require(math.isfinite(number) and number >= 0, f"invalid measurement {value}")
    return number


def percentiles(values):
    # Nearest rank. No interpolation of small samples.
    values = sorted(nonnegative(x) for x in values)
    require(values, "empty measurement set")
    return " / ".join(f"{values[math.ceil(len(values) * p) - 1]:.2f}" for p in (.50, .95, .99))


def latency_ms(row):
    # Both platforms measure through conversion end, despite different CSV headers.
    return nonnegative(row.get("write_to_done_ms", row.get("write_to_callback_ms")))


def soak_delivery(grouped, writes):
    """Expose transient latency and coalescing hidden by whole-run percentiles."""
    lines = ["", "## Soak delivery by write number", "",
             "Each block includes 3,000 writes, beginning with the warm-up block. "
             "Latency covers observed updates only. Empty blocks have no measured latency.", "",
             "| Writes | Listener | Updates | p50 / p95 / p99 ms | Max ms |",
             "|---|---|---:|---|---:|"]
    for start in range(0, writes, 3000):
        stop = start + 3000
        for kind in ("update", "secondary"):
            # The seed is version 1. An attachment replays the current version, not a new write.
            values = [latency_ms(r) for r in grouped[kind] if start < int(r["seq"]) - 1 <= stop]
            stats = f"{percentiles(values)} | {max(values):.2f}" if values else "— | —"
            lines.append(f"| {start + 1}–{stop} | {kind} | {len(values)} | {stats} |")
    return lines


def backlog_delivery(cases, run, deliveries, samples):
    """Separate writer progress, conversion time, and end-to-end lag without assuming one callback per write."""
    require(list(deliveries) == list(cases), "unexpected case order")
    progress = defaultdict(list)
    for row in run["writer"]:
        phase, size, sent, seconds, version = row.split(",")
        progress[phase, int(size)].append((int(sent), nonnegative(seconds), int(version)))
    completed = {}
    for row in run["converted"]:
        phase, size, seconds = row.split(",")
        key = phase, int(size)
        require(key not in completed, f"{key} duplicate completion")
        completed[key] = nonnegative(seconds)
    require(set(progress) == set(completed) == set(cases), "missing or unexpected writer timing")
    lines = ["", "## Writer and callback progress", "",
             "Elapsed times start with the paced loop. Behind counts versions still outstanding after draining "
             "queued observations just after each REST response. Latency and callback medians cover only observed "
             "versions in each 50-write block. The final conversion can precede the final REST response.", "",
             "| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |",
             "|---|---:|---:|---:|---:|---:|---:|---:|---:|"]
    for key, (count, _, _) in cases.items():
        phase, size = key
        elapsed = deliveries[key][1]
        require(0 < completed[key] <= elapsed, f"{key} invalid completion time")
        updates = {int(r["seq"]): r for r in samples[key] if r["kind"] == "update"}
        require([p[0] for p in progress[key]] == list(range(50, count + 1, 50)), f"{key} writer checkpoints")
        previous, last = 0, 1
        for sent, seconds, version in progress[key]:
            require(previous < seconds <= elapsed and last <= version <= sent + 1 and
                    (version == 1 or version in updates), f"{key} invalid writer progress")
            previous, last = seconds, version
            block = [r for v, r in updates.items() if sent - 50 < v - 1 <= sent]
            timing = (f"{median(map(latency_ms, block)):.2f} | "
                      f"{median(float(r['wall_us']) for r in block) / 1000:.2f}") if block else "— | —"
            final = f"{completed[key]:.3f}" if sent == count else "—"
            lines.append(f"| {phase} | {size} | {sent} | {seconds:.3f} | {sent + 1 - version} | "
                         f"{len(block)} | {timing} | {final} |")
    return lines


def read_run(directory, mode):
    run = defaultdict(list)
    for line in (directory / f"{mode}-run.txt").read_text().splitlines():
        key, _, value = line.partition(": ")
        run[key].append(value)
    require(run["backlogVersion"] in ([], ["2"]), "unknown backlog format")
    return run


def query_frames(run, mode):
    """What the run file says the workload's query listeners were sent ('queryFrames: workload: ...'), as a sentence
    for the summary; empty for a run from before the line was written. A Peerless workload listens as an app does:
    changes-only frames, or full frames when the run set the app's switch for them."""
    said = run["queryFrames"]
    if not said:
        return ""
    require(len(said) == 1, "repeated queryFrames")
    if mode == "peered":
        require(said == ["workload: binding"], "ordinary binding with Peerless frames")
        return ""
    found = re.fullmatch(r"workload: (changes|full); full (\d+), changes-only (\d+), not raised (\d+), "
                         r"skipped callbacks (\d+); (\d+) listeners", said[0])
    require(found, "unreadable queryFrames")
    switch = run["fullQueryFramesSwitch"] == ["set"]
    require(found[1] == ("full" if switch else "changes"), "query frames other than an app's")
    full, changes, hidden, skipped, listeners = map(int, found.groups()[1:])
    require(hidden == skipped and listeners > 0 and (found[1] == "changes" or changes == hidden == 0),
            "inconsistent queryFrames counts")
    if switch:
        return (f"The app's full-frames switch was set, so its {listeners} query listeners got full frames: "
                f"{full} of them.")
    return (f"Its {listeners} query listeners got what an app's get, changes-only frames: {changes} of them and "
            f"{full} full frames, and {hidden} frames the app was not shown (as many callbacks that did not run).")


def partial(directory, profile, mode):
    """Only failed app launches with matching host/run identity may yield diagnostics."""
    require(profile in ("backlog", "backlog-reverse"), "not a backlog run")
    run = read_run(directory / "pending", mode)
    host = (directory / "host.txt").read_text().splitlines()
    for key in ("launchId", "mode", "emulator"):
        matches = [line.partition(": ")[2] for line in host if line.startswith(key + ": ")]
        require(len(matches) == 1 and matches[0] and matches == run[key], f"{key} mismatch")
    for key, value in dict(mode=mode, workload=profile, outcome="failed",
                           nativeAot="True", project="demo-peerless").items():
        require(run[key] == [value], f"missing or inconsistent {key}")
    require(not run["workloadPassed"] and len(run["failure"]) == 1, "conflicting outcome")
    cases = plan(profile, bool(run["backlogVersion"]))
    progress = defaultdict(list)
    for row in run["writer"]:
        phase, size, sent, seconds, version = row.split(",")
        key = phase, int(size)
        require(key in cases, "unexpected writer case")
        sent, seconds, version = int(sent), nonnegative(seconds), int(version)
        last_sent, last_time, last_version = progress[key][-1] if progress[key] else (0, 0, 1)
        require(sent == last_sent + 50 and sent <= cases[key][0] and seconds > last_time
                and last_version <= version <= sent + 1, "invalid writer checkpoint")
        progress[key].append((sent, seconds, version))
    require(progress and list(progress) == list(cases)[:len(progress)], "missing or unexpected progress")
    deadlines = {}
    for row in run["deadline"]:
        phase, size, version, seconds = row.split(",")
        key = phase, int(size)
        require(key in progress and key not in deadlines, "unexpected deadline")
        sent, previous, observed = progress[key][-1]
        require(sent == cases[key][0] and observed <= int(version) <= sent and
                nonnegative(seconds) >= previous, "invalid deadline")
        deadlines[key] = f"Timed out at v{int(version)} after {float(seconds):.3f} s"
    lines = [f"# FAILED — {profile} / {mode}", "",
             "Partial diagnostics only. No qualification or successful delivery is implied. "
             "Behind counts outstanding versions at each writer checkpoint. A missing deadline "
             "marker does not establish convergence.", "",
             "| Case | Docs | Writes | Response s | Observed version | Behind | Deadline |",
             "|---|---:|---:|---:|---:|---:|---|"]
    for key in cases:
        phase, size = key
        if key not in progress:
            lines.append(f"| {phase} | {size} | — | — | — | — | No checkpoint |")
        for sent, seconds, version in progress[key]:
            status = deadlines.get(key, "—") if sent == cases[key][0] else "—"
            lines.append(f"| {phase} | {size} | {sent} | {seconds:.3f} | {version} | "
                         f"{sent + 1 - version} | {status} |")
    return "\n".join(lines) + "\n"


def dispatch_intervals(rows, responses):
    """Split write-to-entry per observed version, before computing any percentiles."""
    submitted, dispatch = [], []
    for row in rows:
        wait = nonnegative(row["dispatch_us"]) / 1000
        before = latency_ms(row) - nonnegative(row["wall_us"]) / 1000 - wait
        # Latency is rounded to .001 ms, the other two inputs to .001 us.
        require(before >= -.001, "dispatch exceeds write-to-entry interval")
        submitted.append(before - responses[int(row["seq"]) - 2])
        dispatch.append(wait)
    return submitted, dispatch


def signed_percentiles(values):
    ordered = sorted(values)
    return " / ".join(f"{ordered[math.ceil(len(ordered) * p) - 1]:.2f}" for p in (.50, .95, .99))


def stages(cases, run, samples, mode):
    rest = {}
    for line in run["restMs"]:
        phase, size, *durations = line.split(",")
        key = phase, int(size)
        require(key in cases and key not in rest and len(durations) == cases[key][0], "invalid response series")
        rest[key] = list(map(nonnegative, durations))
    require(set(rest) == set(cases), "missing response series")
    lines = ["", "## Delivery boundaries", "",
             "Nearest-rank p50 / p95 / p99 milliseconds. REST covers all requests. Other columns "
             "pair each observed update with its own request. Before callback is inferred from "
             "write-to-done minus callback wall time. The signed gap from REST response to callback "
             "entry can be negative because the two paths race. It includes scheduling and SDK work. "
             "Android Peerless starts at Java entry and the ordinary binding at managed entry.", "",
             "| Case | Docs | REST | Before callback | Response to entry | Callback wall |",
             "|---|---:|---|---|---|---|"]
    for key in cases:
        rows = [row for row in samples[key] if row["kind"] == "update"]
        wall = [nonnegative(r["wall_us"]) / 1000 for r in rows]
        before = [latency_ms(r) - duration for r, duration in zip(rows, wall)]
        signed = signed_percentiles(ms - rest[key][int(r["seq"]) - 2] for ms, r in zip(before, rows))
        lines.append(f"| {key[0]} | {key[1]} | {percentiles(rest[key])} | "
                     f"{percentiles(before)} | {signed} | {percentiles(wall)} |")
    marker = run.get("dispatch", [])
    require(not marker or (marker == ["android-main"] and mode == "peerless-direct"),
            "invalid dispatch marker")
    if mode == "peerless-direct":
        require(all(("dispatch_us" in row) == bool(marker)
                    for key in cases for row in samples[key]), "dispatch marker and CSV disagree")
    if marker:
        lines.extend(["", "## Android main executor", "",
                      "Nearest-rank p50 / p95 / p99 milliseconds. REST and snapshot delivery race. "
                      "Submission is the SDK call to the executor. Dispatch includes scheduling through "
                      "Java listener entry and any SDK work inside that runnable before entry.", "",
                      "| Case | Docs | Response to submission | Dispatch | Max dispatch ms |",
                      "|---|---:|---|---|---:|"])
        for key in cases:
            updates = [row for row in samples[key] if row["kind"] == "update"]
            submitted, dispatch = dispatch_intervals(updates, rest[key])
            lines.append(f"| {key[0]} | {key[1]} | {signed_percentiles(submitted)} | "
                         f"{percentiles(dispatch)} | {max(dispatch):.2f} |")
    if mode == "peerless-direct":
        lines.extend(["", "Android stage totals in seconds for observed updates. The bridge interval covers "
                      "everything between encoding and managed entry, including the copy and JNI boundary.", "",
                      "| Case | Docs | Java encode | Bridge | Managed decode |",
                      "|---|---:|---:|---:|---:|"])
        for key in cases:
            rows = [row for row in samples[key] if row["kind"] == "update"]
            encode, arrival, decode = (sum(nonnegative(r[column]) for r in rows) / 1e6
                                       for column in ("java_encode_us", "java_to_dotnet_us", "dotnet_us"))
            lines.append(f"| {key[0]} | {key[1]} | {encode:.4f} | {arrival-encode:.4f} | {decode:.4f} |")
    return lines


def summarize(directory, profile, mode):
    run = read_run(directory, mode)
    cases = plan(profile, bool(run["backlogVersion"]))
    require(not run["deadline"] and not run["failure"], "failed workload")
    for key, value in dict(workload=profile, workloadPassed=profile, mode=mode, outcome="completed",
                           nativeAot="True", project="demo-peerless").items():
        require(run[key] == [value], f"missing or inconsistent {key}")
    direct = mode != "peered"
    deliveries = {}
    for line in run["delivery"]:
        phase, size, writes, elapsed, last, swaps, frames, missed, worst = line.split(",")
        key = phase, int(size)
        require(key not in deliveries, f"duplicate delivery {key}")
        deliveries[key] = (int(writes), nonnegative(elapsed), int(last), int(swaps),
                           int(frames), int(missed), nonnegative(worst))
    require(set(deliveries) == {k for k in cases if cases[k]}, "missing or unexpected delivery case")
    if profile in REPEATS:
        require(list(deliveries) == list(cases), "repeat cycle order")
    resources = defaultdict(list)
    for line in run["resource"]:
        phase, size, point, *values = line.split(",")
        require(len(values) == 10, "resource row width")
        key = phase, int(size)
        if profile in REPEATS:
            require(key not in resources or key == next(reversed(resources)), "mixed resource cycles")
        resources[key].append((point, *map(nonnegative, values)))

    def rows(suffix):
        groups = defaultdict(list)
        with (directory / f"{mode}-{suffix}.csv").open(newline="") as stream:
            for row in csv.DictReader(stream):
                key = row["phase"], int(row["size"])
                if profile in REPEATS:
                    require(key not in groups or key == next(reversed(groups)), f"mixed {suffix} cycles")
                groups[key].append(row)
        return groups

    samples, settled = rows("samples"), rows("settled")
    require(set(samples) == set(settled) == set(resources) == set(cases), "incomplete workload matrix")
    host = (directory / "host.txt").read_text().splitlines()
    sent = query_frames(run, mode)
    lines = [f"# {profile} / {mode}", "", *[s for s in host if s.startswith("host load ")],
             "", f"Device {run['device'][0]}. Native memory uses {run['nativeMemory'][0]}.",
             *([sent] if sent else []),
             "", "Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion "
             "for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, "
             "not GPU presentation. Compare equivalent device and host conditions only.", "",
             "| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |",
             "|---|---:|---|---:|---|---|---:|---:|"]
    delivery_lines, resource_lines, trends, blocks = [], [], [], []
    def trend(name, levels):
        rising = all(a < b for a, b in zip(levels, levels[1:]))
        trends.append(f"| {name} | " + " | ".join(f"{v:.1f}" for v in levels) +
                      (" | Investigate monotonic growth |" if rising else " | Review raw series |"))

    repeat_lines = []
    previous = None
    if profile in REPEATS:
        require(all(list(group) == list(cases) for group in (resources, samples, settled)), "repeat cycle order")
    for key, expected in cases.items():
        phase, size = key
        case = samples[key]
        require([s["point"] for s in settled[key]] == ["before-listen", "after-remove"], f"{key} settle points")
        points = resources[key]
        if profile in REPEATS:
            require([p[0] for p in points[-4:]] == ["end", "disposed", "idle", "settled"] and
                    all(p[2] == 0 for p in points[-3:]) and points[-2][1] - points[-3][1] >= 29900,
                    f"{key} disposal or idle interval")
            if previous:
                require(all(points[0][i] >= previous[i] for i in (1, 4, 6, 7, 8, 9)), f"{key} cycle reset")
            previous = points[-1]
            repeat_lines.append(f"| {phase} | " + " | ".join(str(int(p[5])) for p in points[-4:]) + " |")
        require(points[0][0] == "before" and points[-1][0] == "settled" and
                points[0][2] == points[-1][2] == 0, f"{key} missing before/settled resources")
        # Time, active counts, heap, cumulative allocation, native, GC0/1/2, pause ms and peers.
        for a, b in zip(points, points[1:]):
            require(all(b[i] >= a[i] for i in (1, 4, 6, 7, 8, 9)), f"{key} counter regression at {b[0]}")
        # Report allocation rates over active time only. Keep idle samples for process peaks.
        if profile in REPEATS:
            points = points[:-3] + points[-1:]
        require(case[0]["kind"] == "initial" and int(case[0]["seq"]) == 1, f"{key} initial")
        grouped = defaultdict(list)
        for row in case:
            kind = row["kind"]
            require(row["main_thread"] == "1", f"{key} unexpected callback thread")
            require(int(row["documents"]) == (5 if kind in ("attach", "secondary") else size), f"{key} document count")
            # A later repeat-fixed cycle can start from documents the SDK kept. The run file then has no server
            # confirmation of that first snapshot, only of the limited listener's.
            if not (profile == "repeat-fixed" and kind == "initial" and phase != "repeat-fixed-1"):
                require(row["from_cache"] == ("1" if kind == "cache" else "0"), f"{key} cache transition")
            if direct:
                require(nonnegative(row["frame_bytes"]) > 0, f"{key} empty frame")
            grouped[kind].append(row)

        if expected is None:
            require([r["kind"] for r in case] == ["initial"] + ["cache", "confirm"] * 5 and
                    all(r["seq"] == "1" for r in case), f"{key} metadata transitions")
            report_kinds = ["initial", "cache", "confirm"]
        else:
            count, seconds, replacements = expected
            writes, elapsed, last, swaps, frames, missed, worst = deliveries[key]
            require((writes, last, swaps) == (count, count + 1, replacements), f"{key} convergence")
            require(elapsed >= seconds and frames > 0 and missed >= 0, f"{key} duration/display")
            versions = [int(r["seq"]) for r in grouped["update"]]
            require(versions == sorted(set(versions)) and versions and versions[0] >= 2 and versions[-1] == last,
                    f"{key} missing or reordered updates")
            require(len(grouped["initial"]) == 1 and set(grouped) <= {"initial", "update", "attach", "secondary"},
                    f"{key} unexpected callback")
            active = 2 if replacements else 1
            require(points[1][0] == "active" and points[-2][0] == "end" and
                    all(p[2] == active for p in points[1:-1]), f"{key} active listeners")
            require(sum(p[0] == "replace" for p in points) == replacements, f"{key} replacements")
            require(sum(p[0] == "sample" for p in points) == seconds // 10, f"{key} resource series")
            if replacements:
                stride = count // (replacements + 1)
                require([int(r["seq"]) for r in grouped["attach"]] == list(range(1, last, stride)),
                        f"{key} secondary registration")
                secondary = [int(r["seq"]) for r in grouped["secondary"]]
                require(secondary and secondary[0] >= 2 and secondary[-1] == last and
                        secondary == sorted(set(secondary)) and
                        set(range(1 + stride, last + 1, stride)) <= set(secondary),
                        f"{key} secondary convergence")
            else:
                require(not grouped["attach"] and not grouped["secondary"], f"{key} unexpected secondary")
            if profile in REPEATS:
                require(case[1]["kind"] == "attach", f"{key} late initial attachment")
                require(points[-2][1] - points[1][1] >= elapsed * 1000 - 1, f"{key} truncated active interval")
                limited = [(r["kind"], int(r["seq"])) for r in case if r["kind"] in ("attach", "secondary")]
                for i, (kind, version) in enumerate(limited[1:], 1):
                    if kind == "attach":
                        require(limited[i - 1] == ("secondary", version), f"{key} replay order")
                expected_points = ["before", "active"]
                for n in range(1, 61):
                    if n % 6 == 0 and n < 60:
                        expected_points.append("replace")
                    expected_points.append("sample")
                require([p[0] for p in points] == expected_points + ["end", "settled"], f"{key} sample order")
            if profile == "soak":
                blocks = soak_delivery(grouped, writes)
                # Trim the first ten minutes of target writes. Equal-write blocks remain
                # comparable even if the measured write rate falls short of target.
                series = [p for p in points if p[0] == "sample"][60:]
                for name, index in [("Heap bytes", 3), ("Native bytes", 5), ("References", 10)]:
                    levels = [median(p[index] for p in series[start:start+60]) for start in range(0, 300, 60)]
                    trend(name, levels)
            report_kinds = ["update"] + (["secondary"] if replacements else [])
            delivery_lines.append(f"| {phase} | {size} | {elapsed:.2f} | {writes / elapsed:.2f} | {len(versions)}/{writes} | "
                                  f"{last} | {swaps} | {frames} | {missed} | {worst:.2f} |")
            start, end = points[1], points[-2]
            duration = (end[1] - start[1]) / 1000
            require(duration > 0, f"{key} resource duration")
            resource_lines.append(f"| {phase} | {size} | {(end[4] - start[4]) / duration / 1048576:.2f} | "
                                  f"{int(end[6]-start[6])}/{int(end[7]-start[7])}/{int(end[8]-start[8])} | "
                                  f"{end[9]-start[9]:.1f} | " + " | ".join(
                                      f"{int(points[0][i])} / {int(max(p[i] for p in resources[key]))} / {int(points[-1][i])}"
                                      for i in (3, 5, 10)) + " |")
        for kind in report_kinds:
            group = grouped[kind]
            wall = percentiles(float(r["wall_us"]) / 1000 for r in group)
            latency = percentiles(latency_ms(r) for r in group) if expected else "—"
            alloc = median(nonnegative(r["alloc_bytes"]) for r in group)
            frame = str(int(median(float(r["frame_bytes"]) for r in group))) if direct else "—"
            lines.append(f"| {phase} | {size} | {kind} | {len(group)} | {wall} | {latency} | {alloc:.0f} | {frame} |")
    lines += ["", "## Delivery", "", "| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | "
              "UI intervals | Est. missed | Max gap ms |", "|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|", *delivery_lines,
              "", "## Process resources", "", "Levels show before / sampled peak / settled. Allocation includes "
              "the harness. Reference counts are Android JNI globals or Apple peer table entries.", "",
              "| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |",
              "|---|---:|---:|---:|---:|---:|---:|---:|", *resource_lines]
    if profile in ("backlog", "backlog-reverse"):
        lines.extend(backlog_delivery(cases, run, deliveries, samples))
        if run["backlogVersion"]:
            lines.extend(stages(cases, run, samples, mode))
    if repeat_lines:
        for name, index in [("Heap bytes", 3), ("Native bytes", 5), ("References", 10)]:
            levels = [median(row[index] for row in group if row[0] == "sample")
                      for group in list(resources.values())[1:]]
            trend(name, levels)
        lines += ["", "## Native heap through disposal (bytes)", "",
                  "| Cycle | Last active | Disposed | After 30 s idle | Forced settle |",
                  "|---|---:|---:|---:|---:|", *repeat_lines]
    if profile == "repeat-fixed":
        kept = [phase for phase, size in cases if samples[phase, size][0]["from_cache"] == "1"]
        lines += ["", "The Firestore SDK still had the documents, and delivered them from its cache, at the start of: "
                  f"{', '.join(kept) or 'no cycle'}."]
    lines.extend(blocks)
    if trends:
        lines += ["", "## Warmed medians", "", "Each block covers 3,000 writes after discarding the first "
                  "3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.", "",
                  "| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |",
                  "|---|---:|---:|---:|---:|---:|---|", *trends]
    return "\n".join(lines) + "\n"


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path)
    parser.add_argument("profile", choices=("smoke", "matrix", "soak", *REPEATS, "backlog", "backlog-reverse"))
    parser.add_argument("mode", choices=("peered", "peerless", "peerless-direct"))
    parser.add_argument("--partial", action="store_true", help="write only pending/partial.md for a failed sweep")
    args = parser.parse_args()
    if args.partial:
        target = args.directory / "pending" / "partial.md"
        target.write_text(partial(args.directory, args.profile, args.mode))
        print(target)
        raise SystemExit(0)
    summary = summarize(args.directory, args.profile, args.mode)
    (args.directory / "summary.md").write_text(summary)
    print(args.directory / "summary.md")
