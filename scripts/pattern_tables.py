"""The comparison scripts' sections for the opt-in pattern phases (benchmarks/Shared/PatternPhases.cs): the app's own
writes, churn then a trickle, the network off and on, and deletes and inserts under a limit.

scripts/compare-android.py and scripts/compare-ios.py both use it, each with its own column names. A run's rows only
get here through frames_proof.pattern_proof, which is what says the rows are of the snapshots the run file lists and
that each reached the listener the way the shims' rule sends it.

The scripts are run with `python3 -I`, which leaves the script's folder off sys.path, so each appends scripts/ to
sys.path (after the standard library) before importing this, as for frames_proof.py and settle_points.py.
"""
import re, statistics, sys
from collections import defaultdict

from frames_proof import (ARRIVAL_NAMES, CHANGES, FULL, FULL_BACKING_OFF, FULL_TOO_LONG, NOTHING, NOT_RAISED,
                          NO_CALLBACK, PATTERN_PHASES, RULE, ChangesBackoff, pattern_proof)
from settle_points import after_settle

SUFFIX = {phase: f" ({phase})" for phase in PATTERN_PHASES}
# The back-off maxima the churn section replays a run's snapshots under: the one the shims have, and two below it.
MAXIMA = (4, 8, 16)
# The order a pattern's kinds come in, where a name alone would sort an acknowledgement before its write.
VERBS = {"write": 0, "ack": 1, "churn": 0, "trickle": 1, "offline": 0, "online": 1, "update": 2, "delete": 0, "insert": 1}


def kind_rank(phase, kind):
    """Where a pattern row's kind sorts among its phase's: the initial snapshot, then each case's steps in the order
    they ran, the smaller cases first. () for a phase that is not a pattern's, which then sorts as it always did."""
    if phase not in PATTERN_PHASES:
        return ()
    name = kind.split(",")[0]
    verb, _, number = name.partition("-")
    return (name != "initial", int(number) if number.isdigit() else 0, VERBS.get(verb, 9))


def median(values, scale=1.0):
    values = [value for value in values if value is not None]
    return statistics.median(values) / scale if values else None


def mean(values, scale=1.0):
    values = [value for value in values if value is not None]
    return statistics.fmean(values) / scale if values else None


def number(row, key):
    return float(row[key]) if row.get(key) else None


def cell(value, digits=2):
    return "–" if value is None else f"{value:,.{digits}f}"


def times(ratio):
    return "–" if ratio is None else f"{ratio:,.0f}×" if ratio >= 10 else f"{ratio:.2g}×"


class Patterns:
    """The pattern rows of the runs being compared. `direct`: the name of this platform's full-frame Peerless mode.
    `encode`: the samples column with the native side's encode time. `unit`: what this platform's tables call 1,024
    bytes. `native`: what its captions call the shim's side."""

    def __init__(self, direct, encode, unit, native):
        self.direct, self.encode, self.unit, self.native = direct, encode, unit, native
        self.asked = {}                  # pattern -> (what the runs did under that name, the first run that said so)
        self.steps = defaultdict(list)   # (mode, phase, size, step name) -> steps, each with its events
        self.events = defaultdict(list)  # (mode, phase, size) -> one list of events per run

    def add(self, run, run_text, mode, rows, settles, frames):
        """One run's pattern rows, checked (frames_proof.pattern_proof). Returns each row with the kind the tables
        name it by: the kind of the snapshot it is of, which says so when the app was not shown it, and when the
        callback came straight after a settle point (as an update's does)."""
        asked, events, steps = pattern_proof(run, run_text, mode, rows, frames)
        for pattern, did in asked.items():
            said, first = self.asked.setdefault(pattern, (did, run))
            if said != did:
                sys.exit(f"The runs did different things as the pattern '{pattern}' ({first}: {said}; {run}: {did}), "
                         "so their rows can't be pooled. Compare runs with the same pattern arguments.")
        by_case = defaultdict(list)
        for event in events:
            by_case[(mode, event["phase"], event["size"])].append(event)
            for row in event["rows"]:
                row["settled"] = after_settle(settles, row)
        for case, of_case in by_case.items():
            self.events[case].append(of_case)
        for step in steps:
            # A step straight after a settle point is kept out of the step figures, as its callbacks are kept apart.
            step["settled"] = any((step["first"] - 1) == key for key, _ in settles.get((step["phase"], step["size"]), []))
            self.steps[(mode, step["phase"], step["size"], step["name"])].append(step)
        named = []
        for row in rows:
            kind = row["event"] + (", not raised" if row["arrival"] == NOT_RAISED else "")
            named.append((row, kind + (", after a settle" if row["settled"] else "")))
        return named

    def __bool__(self):
        return bool(self.events)

    def caption(self):
        """What the pattern rows are, for the comparison's opening paragraph."""
        if not self:
            return ""
        return (" The rows marked with a pattern's name (*1000 (local)*) are of the opt-in pattern phases: "
                + "; ".join(f"`{pattern}`: {did}" for pattern, (did, _) in self.asked.items())
                + ". Their kinds name the step a snapshot came from (`write-50` and `ack-50`: the app's own batch "
                "that set a field on 50 documents, and the server's acknowledgement of it), and a row *, not raised* "
                "is of frames the app was not shown: Peerless applied them to the result it keeps and called nobody. "
                "A mode has no row for a snapshot its listener was not called for. In the `local` patterns "
                "peered-changes reads `DocumentChanges` as an app does, which leaves out the documents whose "
                "pending state alone changed, so it converts nothing for an acknowledgement. The sections after "
                "the tables say what each step cost and how each snapshot arrived.")

    def sections(self, present):
        """The pattern sections, as lines: empty when no run had a pattern phase."""
        if not self:
            return []
        modes = [mode for mode in present if any(key[0] == mode for key in self.events)]
        lines = self._steps(modes)
        if any(key[0] == "peerless-changes" for key in self.events):
            lines += self._arrivals()
        for size in sorted({key[2] for key in self.events if key[1] == "churn"}):
            lines += self._churn(modes, size)
        return lines

    def _steps(self, modes):
        cases = sorted({key[1:] for key in self.steps},
                       key=lambda case: (PATTERN_PHASES.index(case[0]), case[1], kind_rank(case[0], case[2])))
        lines = ["## Patterns: what one step costs", "",
                 "A step is one action and the snapshots of the query's view that follow from it: a local write is "
                 "its snapshot with pending writes and the one that acknowledges it, the network going off or on is "
                 "one snapshot in which no document changed. Medians over a case's steps, leaving out the step "
                 "straight after a settle point (*steps* is how many that leaves). *callbacks* is how many times "
                 "the app's listener was called in one step. *wall ms* is the sum over the step's samples, the "
                 "frames the app was not shown included (– when nothing reached the listener, so there is no "
                 "sample). *thread CPU ms* is what the callback thread used over the "
                 "whole step: the callbacks, the shim's work on a snapshot it sent nothing for (which no sample "
                 "has), and the callback of the listener that watches the view, which is the ordinary binding's "
                 "with metadata changes, reads only the snapshot's size and metadata, and is there in every mode.",
                 "",
                 "| docs | step | " + " | ".join(f"{m} steps | {m} callbacks | {m} wall ms | {m} thread CPU ms"
                                                for m in modes) + " |",
                 "|---:|---|" + "---:|" * (4 * len(modes))]
        for phase, size, name in cases:
            cells = []
            for mode in modes:
                steps = [step for step in self.steps.get((mode, phase, size, name), []) if not step["settled"]]
                called = [sum(1 for event in step["events"] for row in event["rows"] if row["arrival"] != NOT_RAISED)
                          for step in steps]
                # A step in which nothing reached the listener has no samples to sum.
                wall = [sum(float(row["wall_us"]) for event in step["events"] for row in event["rows"]) for step in steps
                        if any(event["rows"] for event in step["events"])]
                cells.append(f"{len(steps)} | {cell(median(called), 0)} | {cell(median(wall, 1000))} | "
                             f"{cell(median([step['cpu_ms'] for step in steps]))}")
            lines.append(f"| {size}{SUFFIX[phase]} | {name} | " + " | ".join(cells) + " |")
        return lines + [""]

    def _arrivals(self):
        groups = defaultdict(list)  # (phase, size, kind, arrival) -> events
        for (mode, phase, size), runs in self.events.items():
            if mode == "peerless-changes":
                for events in runs:
                    for event in events:
                        groups[(phase, size, event["kind"], event["arrival"])].append(event)
        order = [CHANGES, NOT_RAISED, FULL, FULL_BACKING_OFF, FULL_TOO_LONG, NOTHING]
        lines = ["## Patterns: how each snapshot reached peerless-changes", "",
                 "From the `event:` lines of the peerless-changes run files, each of which the comparison checked "
                 "against its own statement of the shims' rule (`scripts/frames_proof.py`)." + RULE
                 + " A snapshot the app is not shown (the acknowledgement of a write, or a change of where the "
                 "result came from, for a listener that did not ask for metadata changes) is sent as a frame the "
                 "app is not called for when its list has at most 32 entries; with a longer list nothing is sent "
                 "and the next snapshot goes in full, and with an empty one nothing is sent and nothing is lost. "
                 f"*snapshots* counts every one, the ones straight after a settle point too; *frame {self.unit}*, "
                 f"*wall ms* and *encode ms* ({self.native}, and the SDK's change list when the shim asks for it) "
                 "are medians over them. A snapshot nothing was sent for has no sample: what it cost is in the "
                 "step's thread CPU above.", "",
                 f"| docs | snapshot | reached the listener as | snapshots | frame {self.unit} | wall ms | encode ms |",
                 "|---:|---|---|---:|---:|---:|---:|"]
        for phase, size, kind, arrival in sorted(groups, key=lambda g: (PATTERN_PHASES.index(g[0]), g[1],
                                                                        kind_rank(g[0], g[2]), order.index(g[3]))):
            events = groups[(phase, size, kind, arrival)]
            rows = [row for event in events for row in event["rows"]]
            lines.append(f"| {size}{SUFFIX[phase]} | {kind} | {ARRIVAL_NAMES[arrival]} | {len(events)} | "
                         f"{cell(median([event['bytes'] for event in events], 1024), 1)} | "
                         f"{cell(median([number(row, 'wall_us') for row in rows], 1000))} | "
                         f"{cell(median([number(row, self.encode) for row in rows], 1000))} |")
        return lines + [""]

    def _churn(self, modes, size):
        # Where a snapshot falls in a round: the churn commits, then the trickle's updates, each numbered from 1.
        def places(events):
            counts, placed = defaultdict(int), []
            round_of = 0
            for event in events[1:]:
                if event["kind"] == "churn" and counts["trickle"] > 0:
                    counts.clear()
                    round_of += 1
                counts[event["kind"]] += 1
                placed.append((round_of, event["kind"], counts[event["kind"]], event))
            return placed

        by_place = defaultdict(lambda: defaultdict(list))  # (kind, place) -> mode -> events
        for mode in modes:
            for events in self.events.get((mode, "churn", size), []):
                for _, kind, place, event in places(events):
                    by_place[(kind, place)][mode].append(event)
        ordered = sorted(by_place, key=lambda key: (VERBS[key[0]], key[1]))
        changes = "peerless-changes" in modes
        lines = [f"## Churn, then a trickle ({size:,} documents): cost per snapshot", "",
                 f"`{self.asked['churn'][0]}`. Each row is one place in a round: the wall time of the callback for "
                 "that commit or update, a median over the rounds of all runs of the mode. No settle point comes "
                 "inside a round, so only a round's first commit follows one."
                 + (" The second column is how the snapshot reached peerless-changes: after the churn the shim is "
                    "backing off, so the first updates of the trickle are sent in full although one document "
                    "changed." if changes else ""), "",
                 "| snapshot | " + ("reached peerless-changes as | " if changes else "")
                 + " | ".join(f"{m} wall ms" for m in modes) + " |",
                 "|---|" + ("---|" if changes else "") + "---:|" * len(modes)]
        for kind, place in ordered:
            of_place = by_place[(kind, place)]
            how = ""
            if changes:
                arrived = sorted({event["arrival"] for event in of_place.get("peerless-changes", [])})
                how = " or ".join(ARRIVAL_NAMES[arrival] for arrival in arrived) + " | "
            lines.append(f"| {kind} {place} | {how}" + " | ".join(
                cell(median([number(row, "wall_us") for event in of_place.get(mode, []) for row in event["rows"]], 1000))
                for mode in modes) + " |")
        lines.append("")
        if not changes:
            return lines

        # What each kind of snapshot cost peerless-changes by how it arrived, as measured; then the same snapshots
        # under each maximum, by this module's statement of the rule, priced at those means.
        measured = defaultdict(list)
        for events in self.events[("peerless-changes", "churn", size)]:
            for event in events[1:]:
                measured[(event["kind"], event["arrival"])] += [float(row["wall_us"]) for row in event["rows"]]
        price = {key: statistics.fmean(values) / 1000 for key, values in measured.items() if values}
        sequence = self.events[("peerless-changes", "churn", size)][0]
        rounds = max(place[0] for place in places(sequence)) + 1

        def replay(maximum):
            rule = ChangesBackoff(max_backoff=maximum)
            rule.next(*sequence[0]["view"])
            return [(event["kind"], rule.next(*event["view"])) for event in sequence[1:]]

        lines += ["What the back-off's maximum would make of the same snapshots. The counts in a maximum's row are "
                  "not measured: they are one run's snapshots, replayed through the rule with that maximum. The "
                  "costs are estimates: each snapshot is priced at the mean wall time peerless-changes measured, at "
                  "the maximum the shims have (16), for a snapshot of its kind that arrived that way (– when the "
                  "runs have no such snapshot to price it by). *asked* "
                  "snapshots are the ones the shim asks Firestore about and sends as changes-only frames; the "
                  "others go in full without asking. A lower maximum asks about more of the churn, where a "
                  "changes-only frame of the whole result costs more than a full one, and sends fewer of the "
                  "trickle's updates in full. Per round; the last rows are the modes' measured means, for scale.", "",
                  "| back-off maximum | churn commits asked / in full | trickle updates in full / asked | "
                  "churn ms | trickle ms | round ms |",
                  "|---|---:|---:|---:|---:|---:|"]
        for maximum in MAXIMA:
            sent = replay(maximum)
            count = lambda kind, asked: sum(1 for of, how in sent if of == kind and (how == CHANGES) == asked) / rounds
            cost = {kind: (sum(price[(of, how)] for of, how in sent if of == kind) / rounds
                           if all((of, how) in price for of, how in sent if of == kind) else None)
                    for kind in ("churn", "trickle")}
            whole = None if None in cost.values() else cost["churn"] + cost["trickle"]
            lines.append(f"| {maximum}{', estimated' if maximum != 16 else ', estimated from its own means'} | "
                         f"{count('churn', True):g} / {count('churn', False):g} | "
                         f"{count('trickle', False):g} / {count('trickle', True):g} | "
                         f"{cell(cost['churn'])} | {cell(cost['trickle'])} | {cell(whole)} |")
        for mode in modes:
            totals = defaultdict(list)
            for events in self.events.get((mode, "churn", size), []):
                per_round = defaultdict(lambda: defaultdict(float))
                for round_of, kind, _, event in places(events):
                    per_round[round_of][kind] += sum(float(row["wall_us"]) for row in event["rows"]) / 1000
                for of_round in per_round.values():
                    for kind in ("churn", "trickle"):
                        totals[kind].append(of_round[kind])
            churn, trickle = mean(totals["churn"]), mean(totals["trickle"])
            lines.append(f"| {mode}, measured | | | {cell(churn)} | {cell(trickle)} | "
                         f"{cell(None if churn is None or trickle is None else churn + trickle)} |")
        return lines + [""]
