"""The comparison scripts' sections for the opt-in pattern phases (benchmarks/Shared/PatternPhases.cs): the app's own
writes, churn then a trickle, the network off and on, and new documents that enter under a limit.

scripts/compare-android.py and scripts/compare-ios.py both use it, each with its own column names. A run's rows only
get here through frames_proof.pattern_proof, which is what says the rows are of the snapshots the run file lists and
that each reached the listener the way the shims' rule sends it.

The scripts are run with `python3 -I`, which leaves the script's folder off sys.path, so each appends scripts/ to
sys.path (after the standard library) before importing this, as for frames_proof.py and settle_points.py.
"""
import re, statistics, sys
from collections import defaultdict

from frames_proof import (ARRIVAL_NAMES, CHANGES, FRAME_KINDS, FULL, FULL_BACKING_OFF, FULL_TOO_LONG, MAX_BACKOFF,
                          MIN_NOT_RAISED_CAP, NOTHING, NOT_RAISED, PATTERN_PHASES, RULE, ChangesBackoff, pattern_proof)
from settle_points import after_settle

SUFFIX = {phase: f" ({phase})" for phase in PATTERN_PHASES}
# The back-off maxima the churn section compares, and the lengths of churn it averages over. One length is no
# comparison: which snapshots after the churn go in full depends on where in a back-off its last commit falls.
MAXIMA = (2, 4, 8, 16)
CHURNS = range(1, 61)
# The order a pattern's kinds come in, where a name alone would sort an acknowledgement before its write.
VERBS = {"write": 0, "ack": 1, "churn": 0, "trickle": 1, "offline": 0, "online": 1, "update": 2, "enter": 0}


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


def by_kind(groups, figure):
    """One cell of a table from a row's groups, each its name and what it is of: the figure, or each kind's."""
    return ", ".join(figure(of_kind) + (f" ({words})" if words else "") for words, of_kind in groups)


def places(events):
    """Where each snapshot of a churn phase falls in its round, as (round, kind, place, event): the churn commits, then
    the trickle's updates, each numbered from 1."""
    counts, placed, round_of = defaultdict(int), [], 0
    for event in events[1:]:
        if event["kind"] == "churn" and counts["trickle"] > 0:
            counts.clear()
            round_of += 1
        counts[event["kind"]] += 1
        placed.append((round_of, event["kind"], counts[event["kind"]], event))
    return placed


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
                 "whole step, less the harness's own work on it, which the apps measure and take off (counting what "
                 "a snapshot held, keeping its sample, and the listener that watches the query's view beside the "
                 "measured one). What is left is the callbacks, the shim's work on a snapshot it sent nothing for "
                 "(which no sample has), what the SDK and the binding do on that thread to hand each snapshot to "
                 "both listeners, and the few turns of the thread the harness takes, to read its clock and to wait out a "
                 "snapshot the app is not shown, which are as many in every mode. The last two are there whatever the "
                 "listener does, so read a step of a fraction of a millisecond against the other modes, not as the "
                 "listener's own cost."
                 + (" Steps of peerless-changes that sent different kinds of frame are given apart." if
                    "peerless-changes" in modes else ""),
                 "",
                 "| docs | step | " + " | ".join(f"{m} steps | {m} callbacks | {m} wall ms | {m} thread CPU ms"
                                                for m in modes) + " |",
                 "|---:|---|" + "---:|" * (4 * len(modes))]

        def frames_of(step):
            sent = [name for frame, name in FRAME_KINDS
                    if any(row.get("frame") == frame for event in step["events"] for row in event["rows"])]
            return " and ".join(sent)

        for phase, size, name in cases:
            cells = []
            for mode in modes:
                steps = [step for step in self.steps.get((mode, phase, size, name), []) if not step["settled"]]
                sent = defaultdict(list)
                for step in steps:
                    sent[frames_of(step)].append(step)
                groups = sorted(sent.items()) if len(sent) > 1 else [("", steps)]
                called = lambda of: median([sum(1 for event in step["events"] for row in event["rows"]
                                                if row["arrival"] != NOT_RAISED) for step in of])
                # A step in which nothing reached the listener has no samples to sum.
                wall = lambda of: median([sum(float(row["wall_us"]) for event in step["events"] for row in event["rows"])
                                          for step in of if any(event["rows"] for event in step["events"])], 1000)
                cells.append(" | ".join([
                    by_kind(groups, lambda of: str(len(of))),
                    cell(called(steps), 0) if len({called(of) for _, of in groups}) == 1 else
                    by_kind(groups, lambda of: cell(called(of), 0)),
                    by_kind(groups, lambda of: cell(wall(of))),
                    by_kind(groups, lambda of: cell(median([step["cpu_ms"] for step in of])))]))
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
                 f"app is not called for when its list has at most a quarter as many entries as the result has "
                 f"documents (or {MIN_NOT_RAISED_CAP}, when that is more); with a longer list nothing is sent "
                 "and the next snapshot goes in full, and with an empty one nothing is sent and nothing is lost. "
                 "After a write with a longer list than that, the shim asks only whether the app is shown the next "
                 "snapshot, and builds its list when it is. "
                 f"*snapshots* counts every one, the ones straight after a settle point too; *frame {self.unit}*, "
                 f"*wall ms* and *encode ms* ({self.native}, and the SDK's change list when the shim asks for it) "
                 "are medians over them. A snapshot nothing was sent for has no sample: what it cost is part of its "
                 "step's thread CPU above, with the rest that figure holds.", "",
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
        by_place = defaultdict(lambda: defaultdict(list))  # (kind, place) -> mode -> events
        for mode in modes:
            for events in self.events.get((mode, "churn", size), []):
                for _, kind, place, event in places(events):
                    by_place[(kind, place)][mode].append(event)
        ordered = sorted(by_place, key=lambda key: (VERBS[key[0]], key[1]))
        # Some run of the mode has to have had this churn, at this size: it may have run other patterns only.
        changes = bool(self.events.get(("peerless-changes", "churn", size)))
        lines = [f"## Churn, then a trickle ({size:,} documents): cost per snapshot", "",
                 f"`{self.asked['churn'][0]}`. Each row is one place in a round: the wall time of the callback for "
                 "that commit or update, a median over the rounds of all runs of the mode. No settle point comes "
                 "inside a round, so only a round's first commit follows one."
                 + (" The second column is how the snapshot reached peerless-changes: a churn can end while the shim "
                    "is backing off, and the first updates of the trickle are then sent in full although one "
                    "document changed." if changes else ""), "",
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
        return lines + (self._maxima(modes, size) if changes else [])

    def _maxima(self, modes, size):
        """The back-off's maximum: what each of MAXIMA would make of churns of every length in CHURNS, each followed by
        the runs' trickle, by this module's statement of the rule and at the costs the runs measured."""
        rounds = {mode: defaultdict(lambda: defaultdict(list)) for mode in modes}  # mode -> round -> kind -> wall ms
        costs = defaultdict(list)  # how a snapshot reached peerless-changes -> wall ms
        for mode in modes:
            for number_of, events in enumerate(self.events.get((mode, "churn", size), [])):
                for round_of, kind, _, event in places(events):
                    for row in event["rows"]:
                        wall = float(row["wall_us"]) / 1000
                        rounds[mode][(number_of, round_of)][kind].append(wall)
                        if mode == "peerless-changes":
                            costs["full" if row["frame"] == "full" else kind].append(wall)
        full, asked, small = mean(costs["full"]), mean(costs["churn"]), mean(costs["trickle"])
        sequence = self.events[("peerless-changes", "churn", size)][0]
        churn, trickle = (next(event["view"] for event in sequence if event["kind"] == kind) for kind in ("churn", "trickle"))
        updates = max(place for _, kind, place, _ in places(sequence) if kind == "trickle")

        lines = [f"What the back-off's maximum makes of it; the shims' is {MAX_BACKOFF}. This table is an estimate, not "
                 f"a measurement: for churns of every length from {CHURNS[0]} to {CHURNS[-1]} commits, each followed by "
                 f"the runs' {updates} single-document updates and each from cold, the comparison's own statement of "
                 "the rule says which snapshots the shim asks Firestore about and which it sends in full without "
                 "asking. Each is priced at the mean wall time peerless-changes measured above: "
                 f"{cell(asked)} ms for a commit asked about, {cell(full)} ms for a full frame, which holds the whole "
                 f"result whatever changed, and {cell(small)} ms for an update asked about. *mean* is over the "
                 f"{len(CHURNS)} lengths and *worst* is the length that comes out dearest: for one length any of the "
                 "maxima can come out ahead, by where in a back-off its last commit falls. What the maximum decides "
                 "is how many updates after the churn can still go in full, which is at most the maximum itself, and "
                 "how often the shim asks in a long churn, which is once in every maximum + 1 commits. *÷ all in "
                 "full* is the churn's cost over that of as many full frames.", ""]
        if None in (full, asked, small):
            return lines + ["The runs have no snapshot of one of the three kinds, so there is nothing to price them at.", ""]
        lines += [f"| back-off maximum | the {updates} updates after: in full, mean | in full, worst | ms, mean | ms, worst "
                  "| the churn: ms, mean | ÷ all in full, mean | ÷ all in full, endless | both: ms, mean |",
                  "|---:|---:|---:|---:|---:|---:|---:|---:|---:|"]
        for maximum in MAXIMA:
            after, whole = [], []  # of each length: (updates in full, their ms), and the churn's ms
            for length in CHURNS:
                rule = ChangesBackoff(max_backoff=maximum)
                rule.next(*sequence[0]["view"])
                whole.append(sum(asked if rule.next(*churn) == CHANGES else full for _ in range(length)))
                sent = [rule.next(*trickle) for _ in range(updates)]
                in_full = sum(1 for how in sent if how != CHANGES)
                after.append((in_full, in_full * full + (updates - in_full) * small))
            in_full, ms = zip(*after)
            ours = " (the shims')" if maximum == MAX_BACKOFF else ""
            lines.append(f"| {maximum}{ours} | "
                         f"{cell(mean(in_full), 1)} | {max(in_full)} | {cell(mean(ms), 1)} | {cell(max(ms), 1)} | "
                         f"{cell(mean(whole), 1)} | "
                         f"{cell(mean([cost / (length * full) for length, cost in zip(CHURNS, whole)]))}× | "
                         f"{cell((asked + maximum * full) / ((maximum + 1) * full))}× | "
                         f"{cell(mean(whole) + mean(ms), 1)} |")
        lines += ["", "What the runs' own rounds cost, for scale: means over the rounds.", "",
                  "| mode | the churn: ms | the updates after: ms | both: ms |", "|---|---:|---:|---:|"]
        for mode in modes:
            of_round = [tuple(sum(kinds[kind]) for kind in ("churn", "trickle")) for kinds in rounds[mode].values()]
            commits, after = (mean([cost[index] for cost in of_round]) for index in (0, 1))
            lines.append(f"| {mode} | {cell(commits, 1)} | {cell(after, 1)} | "
                         f"{cell(None if commits is None else commits + after, 1)} |")
        return lines + [""]
