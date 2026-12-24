"""Validate one Android study and export only numeric counters and fixed labels."""
import argparse
from collections import defaultdict
import csv
from itertools import groupby
import math
from pathlib import Path
import re
from statistics import median

PROFILES = {"smoke": (2, 2), "trace": (4, 30), "hour": (20, 60), "extended": (60, 60)}
for duration, dimensions in (("short", (4, 30)), ("hour", (20, 60))):
    for variant in ("reverse", "deferred"):
        PROFILES[f"{duration}-{variant}"] = dimensions
PHASES = ("writer", "fixed", "replace")
MODE = "peerless-direct"


def require(condition, message):
    if not condition:
        raise ValueError(message)


def notes(path):
    result = defaultdict(list)
    for line in path.read_text().splitlines():
        key, _, value = line.partition(": ")
        result[key].append(value)
    return result


def validate(directory, profile):
    blocks, seconds = PROFILES[profile]
    step = 5 * seconds
    writes = blocks * step
    raw = directory / "pending" if (directory / "pending").is_dir() else directory
    run = notes(raw / f"{MODE}-run.txt")
    host = notes(directory / "host.txt")
    require(len(host["launchId"]) == 1 and re.fullmatch("[0-9a-f]{32}", host["launchId"][0])
            and run["launchId"] == host["launchId"] and host["outcome"] == ["done"], "launch mismatch")
    for name, value in (("memoryStudy", profile), ("memoryPassed", profile), ("mode", MODE),
                        ("nativeAot", "True"), ("project", "demo-peerless"), ("outcome", "completed"),
                        ("nativeMemory", "Android native heap allocated bytes")):
        require(run[name] == [value], f"missing or inconsistent {name}")
    for name, prefix in (("verify", "identical ("), ("disposeRace", "ok ("), ("refusedListen", "ok (")):
        require(len(run[name]) == 1 and run[name][0].startswith(prefix), f"failed {name}")

    def table(name):
        with (raw / f"{MODE}-{name}.csv").open(newline="") as stream:
            return list(csv.DictReader(stream))

    samples = table("samples")
    settled = table("settled")
    # Both reversed variants include a post-disposal idle interval before forced collection.
    reverse = profile.endswith(("-reverse", "-deferred"))
    deferred = profile.endswith("-deferred")
    phases = PHASES[::-1] if reverse else PHASES
    listeners = tuple(p for p in phases if p != "writer")
    require(tuple(key for key, _ in groupby(samples, key=lambda row: row["phase"])) == listeners,
            "unexpected listener phase order")
    markers = []
    resources = []
    report = []
    previous = None
    last_ns = 0
    for i, phase in enumerate(phases):
        active = 0 if phase == "writer" else 2
        stride = 10 if profile == "smoke" else 300
        attach = list(range(1, writes + 1, stride)) if phase == "replace" else [1]
        groups = defaultdict(list)
        previous_secondary = None
        phase_samples = [row for row in samples if row["phase"] == phase]
        # Both initial server snapshots are awaited in sequence before the first write.
        if active:
            require([(row["kind"], int(row["seq"])) for row in phase_samples[:2]] ==
                    [("initial", 1), ("attach", 1)], f"{phase} initial snapshot order")
        block = 0
        for row in phase_samples:
            kind = row["kind"]
            require(kind in ("initial", "update", "attach", "secondary") and row["size"] == "100"
                    and row["documents"] == ("5" if kind in ("attach", "secondary") else "100")
                    and row["main_thread"] == "1" and row["from_cache"] == "0"
                    and int(row["frame_bytes"]) > 0, f"bad {phase} snapshot")
            version = int(row["seq"])
            if kind in ("update", "secondary") and version > (block + 1) * step + 1:
                # Either stream may arrive first inside one block. The writer waits for
                # both boundary deliveries and any replacement before the next block.
                boundary = (block + 1) * step + 1
                require(groups["update"][-1:] == groups["secondary"][-1:] == [boundary]
                        and (boundary not in attach or groups["attach"][-1:] == [boundary]),
                        f"{phase} delivery before block convergence")
                block += 1
            if kind in ("attach", "secondary"):
                # Keep the limited listener's CSV order even when primary callbacks interleave.
                if kind == "attach":
                    expected_previous = None if version == 1 else ("secondary", version)
                    require(previous_secondary == expected_previous, f"{phase} attachment order")
                else:
                    require(previous_secondary is not None, f"{phase} delivery before attachment")
                previous_secondary = kind, version
            groups[kind].append(version)
        if active:
            require(groups["initial"] == [1] and groups["attach"] == attach, f"{phase} attachments")
            for kind in ("update", "secondary"):
                versions = groups[kind]
                require(versions == sorted(set(versions)) and versions and versions[0] > 1
                        and versions[-1] == writes + 1 and set(range(step + 1, writes + 2, step)) <= set(versions),
                        f"{phase} {kind} failed block convergence")
        label, intervals, missed = run["frames"][i].split(",")
        require(label == phase and int(intervals) > 0 and int(missed) >= 0, f"{phase} display")
        points = [("before", 0)]
        duration = 0
        for b in range(1, blocks + 1):
            label, index, count, elapsed, first, second, swaps = run["block"][i * blocks + b - 1].split(",")
            end = b * step
            expected = end + 1 if active else 0
            replacements = min(end // stride, len(attach) - 1) if phase == "replace" else 0
            require(label == phase and list(map(int, [index, count, first, second, swaps])) ==
                    [b, end, expected, expected, replacements] and math.isfinite(float(elapsed))
                    and float(elapsed) >= seconds, f"{phase} block {b} timing or delivery")
            duration += float(elapsed)
            points += [(f"sample-{n}", active) for n in range(end - step + 50, end + 1, 50)]
            points.append((f"block-{b}", active))
        if reverse:
            points += [(f"idle-{n}", 0) for n in range(4)]
        points += [(f"removed-{n}", 0) for n in range(1, 4)]
        native = []
        for point, expected in points:
            label, size, name, *values = run["resource"][len(resources)].split(",")
            require((label, size, name) == (phase, "100", point) and len(values) == 10, f"{phase} {point} resource")
            values = [float(x) if n == 8 else int(x) for n, x in enumerate(values)]
            require(all(math.isfinite(x) and x >= 0 for x in values) and values[1] == expected
                    and values[4] > 0, f"{phase} {point} invalid counter")
            if previous:
                require(all(values[n] >= previous[n] for n in (0, 3, 5, 6, 7, 8)), f"{phase} {point} counter regression")
            if point in ("idle-1", "idle-2", "idle-3"):
                require(values[0] - previous[0] >= 9900, f"{phase} {point} idle interval")
            previous = values
            extra = ["", ""]
            if not point.startswith(("sample-", "idle-")):
                native.append(values[4])
            if point == "before" or point.startswith("removed-") or (point.startswith("block-") and not deferred):
                row = settled[len(markers)]
                tag, where, ns = run["bootNs"][len(markers)].split(",")
                require((tag, where) == (phase, point) and int(ns) > last_ns and
                        (row["phase"], row["size"], row["point"]) == (phase, "100", point),
                        f"{phase} {point} settlement mismatch")
                last_ns = int(ns)
                markers.append((phase, point, last_ns))
                extra = [int(row[k]) for k in ("wgref", "surfaced_peers")]
                require(min(*extra, int(row["gref"])) >= 0, f"{phase} invalid peers")
            if not resources:
                origin = values[0]
            resources.append([phase, point, values[0] - origin, *values[1:], *extra])
        warmed = native[1 + blocks // 4:1 + blocks]
        width = max(1, len(warmed) // 3)
        drift = median(warmed[-width:]) - median(warmed[:width])
        report.append(f"| {phase} | {duration:.2f} | {writes} | {len(groups['update'])} | {len(groups['secondary'])} | "
                      f"{replacements} | {int(intervals)} | {int(missed)} | {native[0]} | {drift:.0f} | "
                      f"{median(native[-3:]) - native[0]:.0f} |")
    require(len(resources) == len(run["resource"]) and len(markers) == len(settled) == len(run["bootNs"])
            and len(run["block"]) == 3 * blocks and len(run["frames"]) == 3, "extra records")
    return resources, report, markers


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path)
    parser.add_argument("profile", choices=PROFILES)
    args = parser.parse_args()
    try:
        rows, report, _ = validate(args.directory, args.profile)
    except (IndexError, KeyError, OSError, ValueError) as error:
        raise SystemExit(f"invalid study: {error}") from error
    with (args.directory / "memory.csv").open("w", newline="") as stream:
        data = csv.writer(stream, lineterminator="\n")
        data.writerow("phase,point,elapsed_ms,active,heap_bytes,allocated_bytes,native_bytes,gc0,gc1,gc2,pause_ms,gref,wgref,surfaced".split(","))
        data.writerows(rows)
    blocks = "unforced" if args.profile.endswith("-deferred") else "settled"
    (args.directory / "summary.md").write_text("\n".join([
        f"# Android memory study ({args.profile})", "",
        "| Phase | Active s | Writes | Primary updates | Secondary updates | Swaps | Display intervals | Missed | Baseline B | Warm change B | Removed change B |",
        "|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|", *report, "",
        f"Native heap changes are process-wide. Warm change compares the last and first third of active {blocks} "
        "blocks after dropping the first quarter (round down, minimum one observation per median). Removed change "
        "is the median of three post-disposal samples minus the phase baseline. Short runs exercise the harness only.", ""]))


if __name__ == "__main__":
    main()
