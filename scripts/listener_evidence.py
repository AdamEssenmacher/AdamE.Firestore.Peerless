"""Validate the two physical runs and export only fixed labels and validated metrics."""
import csv
import json
import re
from collections import Counter
from contextlib import contextmanager

from listener_lifecycle import check_transitions

APPLE = {"iphone": "iPhone", "ipad": "iPad"}


def require(condition, message):
    if not condition:
        raise AssertionError(message)


def one(lines, name):
    prefix = name + ": "
    values = [line[len(prefix):] for line in lines if line.startswith(prefix)]
    require(len(values) == 1, f"Missing or repeated {name}.")
    return values[0]


def query_frames(lines, phase, listeners):
    """What the run file says the phase's listeners were sent, or None for a run from before it said. They are
    registered as an app registers them: changes-only frames, or full frames when the run set the app's switch."""
    said = [line for line in lines if line.startswith(f"queryFrames: {phase}: ")]
    if not said:
        return None
    require(len(said) == 1, "Repeated query frames record.")
    match = re.fullmatch(rf"queryFrames: {phase}: (changes|full)(?:; full (\d+), changes-only (\d+), not raised (\d+), "
                         r"skipped callbacks (\d+)|; frames not counted); (\d+) listeners", said[0])
    switch = [line for line in lines if line.startswith("fullQueryFramesSwitch: ")] == ["fullQueryFramesSwitch: set"]
    require(match and match[1] == ("full" if switch else "changes") and int(match[6]) == listeners,
            "Listeners did not get an app's query frames.")
    if match[2] is None:
        require(match[1] == "full", "Uncounted changes-only query frames.")
        return dict(frames=match[1])
    require(match[4] == match[5] and (match[1] == "changes" or match[3] == "0"), "Inconsistent query frame counts.")
    return dict(frames=match[1], full=int(match[2]), changes_only=int(match[3]), not_raised=int(match[4]))


def listener_result(lines, phase, frames):
    """How many documents the phase's listeners listened to, all of them checked in every callback, or None for a run
    from before it said: those listened to one. Only a larger result shows that changes-only frames were put into the
    result .NET keeps, so a run that says it had one must have been sent some."""
    said = [line for line in lines if line.startswith(f"listenerResult: {phase}: ")]
    if not said:
        return None
    match = re.fullmatch(rf"listenerResult: {phase}: ([1-9]\d*) documents, all checked in every callback", said[0])
    require(len(said) == 1 and match and frames, "Malformed or repeated listener result.")
    # The updates that no timing can fold into a listener's first result, each of one document. Stress: in the 125
    # groups of four cycles that wait for the first results, three subjects get one, and so do the witnesses beside
    # them, and every witness gets the later write. In the other 125 the later write follows a result that three of
    # the witnesses already have. Lifecycle: six versions reach the persistent listener, and each of the three pages
    # attached after a resume has the even version before the odd one is written.
    least = {"stress": 125 * (3 + 3 + 4) + 125 * 3, "lifecycle": 6 + 3}[phase]
    require(frames["frames"] == "full" or frames["changes_only"] >= least,
            "Listeners were sent too few changes-only query frames.")
    return int(match[1])


def stress(lines, seed):
    cases = Counter()
    group = set()
    points = []
    for line in lines:
        if line.startswith("stress: begin"):
            match = re.fullmatch(r"stress: begin seed=(\d+) cycle=(\d+) timing=(\w+) gc=(True|False) ticks=\d+", line)
            require(match and int(match[1]) == seed and int(match[2]) == sum(cases.values()) + 1,
                    "Wrong stress seed or cycle order.")
            cycle = int(match[2])
            require(cycle != 1 or match[4] == "True", "First stress cycle must force GC.")
            group.add(match[3])
            if cycle % 4 == 0:
                require(group == {"Inside", "Concurrent", "BeforeFirst", "MidCallback"},
                        "Each four-cycle group must cover all disposal schedules.")
                group.clear()
            cases[match[3]] += 1
        if line.startswith("stress: settled"):
            count = 100 * len(points)
            name = f"after-{count}" if count else "before"
            match = re.fullmatch(f"stress: settled {name} registered={2*count} disposed={2*count} "
                                 r"callbacks=(\d+) errors=0 liveCallbackTargets=0", line)
            require(match and count == sum(cases.values()), "Incomplete or unbalanced stress checkpoint.")
            callbacks = int(match[1])
            require(not points or callbacks > points[-1]["callbacks"], "Missing listener delivery.")
            points.append(dict(cycles=count, registered=count*2, disposed=count*2, callbacks=callbacks,
                               errors=0, live_targets=0))
    require(len(points) == 11 and cases == dict(Inside=250, Concurrent=250, BeforeFirst=250, MidCallback=250),
            "Expected 1,000 cycles covering each disposal schedule.")
    verdict = f"stress: passed seed={seed} cycles=1000 registered=2000 disposed=2000 callbacks={points[-1]['callbacks']} errors=0"
    require([x for x in lines if x.startswith("stress: passed")] == [verdict], "Invalid stress verdict.")
    return points


def lifecycle(lines, driver, launch, android, strict):
    try:
        check_transitions(lines, "passed")
    except RuntimeError:
        raise AssertionError("Unexpected lifecycle transitions. Check the three Home and reopen pairs.") from None
    markers, deliveries = [], []
    versions = {}
    page = 0
    for line in lines:
        if not line.startswith("lifecycle: "):
            continue
        marker = line.removeprefix("lifecycle: ")
        if marker.startswith("frame "):
            match = re.fullmatch(r"frame id=(\d+) version=(\d+) ticks=\d+", marker)
            require(match, "Invalid lifecycle frame.")
            listener, version = int(match[1]), int(match[2])
            require(listener in (0, page) and versions.get(listener, 0) < version <= 7,
                    "Delivery to stale listener or duplicate version.")
            versions[listener] = version
            continue
        if marker.startswith("away "):
            page = 0
        if marker.startswith("attached id="):
            require(re.fullmatch(r"attached id=[0-4]", marker), "Malformed listener attachment.")
            page = int(marker.split("=")[1])
        if marker.startswith("converged "):
            require(re.fullmatch(r"converged [1-7]", marker), "Malformed convergence marker.")
            version = int(marker.split()[1])
            require(page and versions.get(0) == versions.get(page) == version,
                    "Missing persistent or visible page delivery.")
            deliveries.append(dict(page=page, version=version))
        markers.append(marker)
    expected = ["attached id=0", "attached id=1", "converged 1"]
    for i in range(1, 4):
        expected.extend([f"away {i}", f"transition {i} background", f"transition {i} foreground",
                         f"attached id={i+1}", f"converged {2*i}", f"converged {2*i+1}"])
    expected.extend(["settled liveCallbackTargets=0", "passed rounds=3 version=7 registrations=5 disposed=5"])
    require(markers == expected, "Incomplete or unexpected lifecycle transitions.")
    writes = [line for line in driver if line.startswith("emulator confirmed")]
    require(writes == [f"emulator confirmed {i}" for i in range(2, 8)], "Missing external writes.")
    suspension = "not independently confirmed"
    observed = [line for line in driver if line.startswith(("suspension", "emulator confirmed"))]
    if strict or observed != writes:
        method = "freezer" if android else "xctest"
        expected_events = []
        for cycle in range(1, 4):
            expected_events.extend([f"suspension {cycle} before {method} {launch}",
                                    f"emulator confirmed {2*cycle}",
                                    f"suspension {cycle} after {method} {launch}",
                                    f"emulator confirmed {2*cycle+1}"])
        require(observed == expected_events, "Missing, stale or unordered suspension observations.")
        suspension = dict(method=method, observed_before_and_after_versions=[2, 4, 6])
    return dict(rounds=3, host_versions=list(range(2, 8)), registered=5, disposed=5, live_targets=0,
                trace=expected, deliveries=deliveries, suspension=suspension)


@contextmanager
def checking(label):
    # Artifact contents, paths and exception arguments can contain private identifiers.
    try:
        yield
    except AssertionError as failure:
        # require() messages contain only fixed labels and check names.
        raise AssertionError(f"{label}: {failure}") from None
    except KeyError:
        raise AssertionError(f"{label}: missing required field or column.") from None
    except OSError:
        raise AssertionError(f"{label}: missing or unreadable artifact.") from None
    except (ValueError, TypeError, AttributeError, IndexError, csv.Error):
        raise AssertionError(f"{label}: malformed evidence.") from None


def report(folder):
    with checking("Manifest"):
        meta = json.loads((folder / "manifest.json").read_text())
    return validate_phases(folder, meta, ("stress", "lifecycle"))


def validate_phases(folder, meta, phases):
    with checking("Manifest"):
        platform, commit, seed = meta["platform"], meta["commit"], meta["seed"]
        model, version = meta["model"], meta["os"]
        strict = meta.get("require_suspension", False)
        require(type(strict) is bool, "Invalid suspension requirement.")
        require(platform in ("android", *APPLE) and re.fullmatch("[0-9a-f]{40}", commit)
                and type(seed) is int and 0 <= seed < 10**9 and re.fullmatch(r"\d+(\.\d+){0,2}", version),
                "Invalid physical run manifest.")
        android = platform == "android"
        if android:
            require(model and "sdk_gphone" not in model.lower() and meta["host"] == "127.0.0.1",
                    "Expected USB Android with a reversed endpoint.")
        else:
            require(re.fullmatch(APPLE[platform] + r"\d+,\d+", model), "Expected matching Apple hardware.")
    result = dict(platform=platform, commit=commit, seed=seed, os_api=version)
    mode = "peerless-direct" if android else "peerless"
    launches = set()
    for phase in phases:
        with checking(phase):
            runs = [path for path in (folder / phase).iterdir() if path.is_dir()]
            require(len(runs) == 1, "Each phase needs exactly one run.")
            run = runs[0]
            require(not (run / "pending").exists() and (run / "summary.md").is_file(),
                    "Missing summary or unpromoted artifacts.")
            host = (run / "host.txt").read_text().splitlines()
            lines = (run / f"{mode}-run.txt").read_text().splitlines()
            launch = one(host, "launchId")
            require(re.fullmatch("[0-9a-f]{32}", launch) and launch not in launches and
                    launch == one(lines, "launchId") and f"-{launch}-{mode}-" in run.name,
                    "Stale, malformed or repeated launch identity.")
            launches.add(launch)
            require(one(host, "outcome") == "done" and one(host, "commit") == commit
                    and one(lines, "outcome") == "completed" and one(lines, "nativeAot") == "True"
                    and one(lines, "mode") == mode and one(lines, "project") == "demo-peerless"
                    and one(lines, "emulator") == one(host, "emulator") == f"{meta['host']}:{meta['port']}"
                    and one(lines, "disposeRace").startswith("ok (")
                    and one(lines, "verify" if android else "verifyPeerless").startswith("identical ("),
                    "Rejected build, endpoint, outcome or verification.")
            if not android:
                require(one(lines, "verify").startswith("read back as written ("), "Failed Apple device read-back.")
            runtime = one(lines, "runtime")
            require(re.fullmatch(r"\.NET 11\.\d+\.\d+", runtime) and result.get("runtime", runtime) == runtime,
                    "Inconsistent or unsupported runtime.")
            result["runtime"] = runtime
            device = one(lines, "device")
            if android:
                require(device == f"{model} API {version} arm64-v8a", "Android hardware mismatch.")
            else:
                systems = ("iOS", "iPadOS") if platform == "ipad" else ("iOS",)
                require(device in {f"{APPLE[platform]} {system} {version} Arm64 simulator=False model=device"
                                   for system in systems} and
                        re.fullmatch(r".+ " + re.escape(f"({model}), iOS {version}") + r"(?: \([A-Za-z0-9]+\))?",
                                     one(host, "device")),
                        "Apple hardware mismatch.")
                # Archived iPhone runs predate the idiom marker. Always require it for tablets.
                if platform == "ipad" or any(line.startswith("idiom:") for line in lines):
                    idiom = "Pad" if platform == "ipad" else "Phone"
                    require(one(lines, "idiom") == idiom, "Unexpected device presentation.")
                    result["presentation"] = idiom
                result["model"] = model
            metrics = ("gref", "wgref", "surfaced_peers") if android else ("peers", "peers_alive")
            with (run / f"{mode}-settled.csv").open() as source:
                reader = csv.DictReader(source)
                for key in ("phase", "size", "point", *metrics):
                    require(key in (reader.fieldnames or ()), f"Missing settled CSV column {key}.")
                rows = [row for row in reader if row["phase"] == phase]
            if phase == "stress":
                points = stress(lines, seed)
                result[phase] = dict(checkpoints=points, schedule_counts=dict.fromkeys(
                    ["Inside", "Concurrent", "BeforeFirst", "MidCallback"], 250))
                names = ["before"] + [f"after-{i}" for i in range(100, 1001, 100)]
            else:
                driver = (run / "lifecycle-host.txt").read_text().splitlines()
                result[phase] = lifecycle(lines, driver, launch, android, strict)
                points = [result[phase]]
                names = ["after"]
            # Fixed labels and counts only, like the rest of the record.
            frames = query_frames(lines, phase, 2000 if phase == "stress" else 5)
            if frames:
                result[phase]["query_frames"] = frames
            documents = listener_result(lines, phase, frames)
            if documents:
                result[phase]["documents"] = documents
            require([row["point"] for row in rows] == names, "Missing settle measurements.")
            expected_size = "1000" if phase == "stress" else "1"
            for row, point in zip(rows, points):
                require(row["size"] == expected_size, "Incorrect settled workload size.")
                for key in metrics:
                    require(row[key] and row[key].isascii() and row[key].isdigit(), f"Invalid resource reading for {key}.")
                    point[key] = int(row[key])
    return result
