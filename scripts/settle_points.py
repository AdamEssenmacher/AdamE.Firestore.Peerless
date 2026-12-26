"""The settle-point logic shared by the benchmark summarizers and comparison scripts (Android and iOS).

A run records a settle point (forced GC, and on iOS a main-queue turn) before listening ("before-listen"), after the
initial snapshot ("after-initial") and after some updates ("after-update-N"; "after-step-N" in the pattern phases,
where N numbers the snapshots of the query's view), per phase and size. Each callback's
baseline is the count at the last settle point before it, and an update that comes straight after a settle point is
classified on its own ("update, after a settle"), since the previous snapshots' references are gone then.

The scripts are run with `python3 -I`, which leaves the script's folder off sys.path, so each appends scripts/ to
sys.path (after the standard library) before importing this, and turns off bytecode writing so no __pycache__ is left
in scripts/.
"""
import csv, re, statistics, sys

AFTER_SETTLE = "update, after a settle"
PATTERN_PHASES = ["local", "local-metadata", "churn", "network", "network-metadata", "limit"]


def whole_rows(run, name):
    """The rows of one of a run's CSV files. Stops when the file was cut short in the middle of a row: a figure of
    which only the first digits are left still reads as a figure."""
    with open(run / name) as file:
        text = file.read()
    rows = list(csv.DictReader(text.splitlines()))
    if not text.endswith("\n") or any(None in row or None in row.values() for row in rows):
        sys.exit(f"{run}: {name} has a row that is not whole, so the file was cut short. Leave the run out.")
    return rows


def settle_key(point):
    """The sample seq a settle point comes before: -1 before listening, 0 after the initial snapshot, N after update N
    (or, in a pattern phase, after the view's snapshot N: "after-step-N"); None for any other point (after-remove)."""
    if point == "before-listen": return -1
    if point == "after-initial": return 0
    if point.startswith(("after-update-", "after-step-")): return int(point.rsplit("-", 1)[1])
    return None


def settle_points(settled_rows, column):
    """(phase, size) -> [(settle key, int(row[column])), ...] in file order, for the settle points settle_key knows."""
    settles = {}
    for row in settled_rows:
        key = settle_key(row["point"])
        if key is not None:
            settles.setdefault((row["phase"], int(row["size"])), []).append((key, int(row[column])))
    return settles


def last_settled(settles, row):
    """The count at the last settle point before the sample (before-listen for an initial snapshot), or None."""
    seq = int(row["seq"])
    earlier = [v for k, v in settles.get((row["phase"], int(row["size"])), []) if k < seq]
    return float(earlier[-1]) if earlier else None


def after_settle(settles, row):
    """Whether the sample comes straight after a settle point (the one after update or snapshot seq - 1)."""
    seq = int(row["seq"])
    return seq >= 1 and any(k == seq - 1 for k, _ in settles.get((row["phase"], int(row["size"])), []))


def kind_of(settles, row):
    """The sample's kind, with an update straight after a settle point as AFTER_SETTLE."""
    return AFTER_SETTLE if row["kind"] == "update" and after_settle(settles, row) else row["kind"]


def is_partial(row):
    """Partial snapshots: kind "partial" under the phase they came from (older runs wrote them all as phase "skipped")."""
    return row["phase"] == "skipped" or row["kind"] == "partial"


def group_samples(rows, settles):
    """(phase, size, kind) -> rows, in first-seen order, leaving out partial snapshots."""
    groups = {}
    for row in rows:
        if is_partial(row): continue
        groups.setdefault((row["phase"], int(row["size"]), kind_of(settles, row)), []).append(row)
    return groups


def settled_updates(updates):
    """The updates of a phase the apps settle after: every quarter of them (BenchmarkPhases.UpdatesAsync)."""
    every = max(1, updates // 4)
    return [update for update in range(1, updates + 1) if update % every == 0]


def points_due(run_text, phase, size, updates):
    """The settle points the apps take in a phase, in order. updates is how many it had, for the phases whose run file
    does not say (the older ones do not say how many the document phase had). Returns them and how many updates it has,
    which is None in a pattern phase: its samples are checked against its 'event:' lines."""
    if phase == "bulk":
        # The cadence counts within each case, and every case also ends with a settle point (RunBulkAsync).
        found = re.search(r"^bulkUpdates: (\d+) per case; one commit changes ((?:\d+ then )*\d+) of", run_text, re.M)
        repeated, cases = (int(found.group(1)), len(found.group(2).split(" then "))) if found else (0, 0)
        each = sorted({*settled_updates(repeated), repeated})
        after = [f"after-update-{case * repeated + update}" for case in range(cases) for update in each]
        asked = repeated * cases
    elif phase in PATTERN_PHASES:
        # After the last step of each case (PatternPhases). A round of churn and trickle is one case, and so is the
        # whole of a network phase.
        steps = re.findall(rf"^step: {phase} {size} (\S+) \d+: events \d+-(\d+)", run_text, re.M)
        ends = [(name, last) for (name, last), (following, _) in zip(steps, [*steps[1:], ("", "")]) if name != following]
        if phase == "churn": ends = [end for end in ends if end[0] == "trickle"]
        if phase.startswith("network"): ends = ends[-1:]
        after, asked = [f"after-step-{last}" for _, last in ends], None
    else:
        line = {"query": "updatesPerSize", "document": "singleUpdates"}.get(phase)
        said = re.search(rf"^{line}: (\d+)$", run_text, re.M) if line else None
        asked = int(said.group(1)) if said else updates
        after = [f"after-update-{update}" for update in settled_updates(asked)]
    return ["before-listen", "after-initial", *after, "after-remove"], asked


def phases_proof(run, run_text, samples, settled_rows):
    """Stops unless both of a run's CSV files have what the apps write for each phase: a sample of every update, and
    every settle point. A file cut short between two rows reads as well as a whole one. Without its last settle points
    the callbacks that came straight after one count as ordinary ones, and move their medians; without its last
    samples a run is pooled as one of fewer callbacks. The phase a failed run stopped in may lack what comes after the
    point it reached, and no other phase may: the phases such a run finished can still be compared."""
    measured, settled = {}, {}
    for row in samples:
        if not is_partial(row) and row["kind"] != "not-raised":
            measured.setdefault((row["phase"], int(row["size"])), []).append(int(row["seq"]))
    for row in settled_rows:
        settled.setdefault((row["phase"], int(row["size"])), []).append(row["point"])
    completed = re.findall(r"^outcome: (.*)$", run_text, re.M) == ["completed"]
    for case in dict.fromkeys([*settled, *measured]):
        phase, size = case
        seqs, points = measured.get(case, []), settled.get(case, [])
        last = max(seqs, default=-1)
        due, asked = points_due(run_text, phase, size, max(last, 0))
        if not completed and case == next(reversed(settled), None):
            # What it reached: the settle points up to its last sample's, and whichever followed that.
            reached = sum(1 for point in due if (settle_key(point) if settle_key(point) is not None else last) < last)
            due, asked = due[:max(reached, len(points))], last if asked is not None else None
        if asked is not None and seqs != list(range(asked + 1)):
            sys.exit(f"{run}: its samples in {phase} {size} are not the initial snapshot's and then one of each of "
                     f"{asked} updates ({len(seqs)} samples, up to update {last}). Leave the run out.")
        if points != due:
            lost, more = [p for p in due if p not in points], [p for p in points if p not in due]
            why = " and ".join(f"{word} {', '.join(those[:3])}{', …' if len(those) > 3 else ''}"
                               for word, those in (("without", lost), ("also", more)) if those)
            sys.exit(f"{run}: its settle points in {phase} {size} are not the ones the app takes there"
                     f"{f' in {asked} updates' if asked is not None else ''} ({why or 'some twice, or in another order'}), "
                     "so they don't say which callbacks came straight after one. Leave the run out.")


def f(row, key): return float(row.get(key) or 0.0)
def med(values): return statistics.median(values) if values else 0.0


def rng(values, scale=1.0):
    """Median with [min–max], leaving out None values; "n/a" when none are left."""
    values = [v / scale for v in values if v is not None]
    if not values: return "n/a"
    return f"{med(values):.1f} [{min(values):.1f}–{max(values):.1f}]"
