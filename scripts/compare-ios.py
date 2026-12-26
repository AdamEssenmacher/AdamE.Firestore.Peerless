#!/usr/bin/env python3
"""Side-by-side comparison of iOS benchmark runs (any mix of peered / peered-changes / peerless /
peerless-changes).

Usage: scripts/compare-ios.py OUT.md RUN_DIR [RUN_DIR ...]
Runs of the same mode are pooled: each table cell is the median over every matching callback in every run of that mode.
"""
import re, statistics, sys
from collections import defaultdict
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.append(str(Path(__file__).resolve().parent))  # python3 -I leaves scripts/ off sys.path
from frames_proof import (PATTERN_PHASES, RULE, SHIPS, asked_from_cold, back_off, bulk_proof, completed_proof,
                          frames_proof, kinds_apart, one_bulk_length, one_frames_format, query_frames)
from pattern_tables import Patterns, kind_rank
from settle_points import after_settle, kind_of, last_settled, phases_proof, settle_points, whole_rows

out = Path(sys.argv[1])
# The documented globs also match rejected launches whose samples remain under pending/.
runs = [run for run in map(Path, sys.argv[2:]) if any(run.glob("*-samples.csv"))]
if not runs:
    sys.exit("No run folders (with a *-samples.csv) given.")
MODES = ["peered", "peered-changes", "peerless", "peerless-changes"]
# The phases compared, in the order their rows come. "bulk" is the opt-in phase (-bulkUpdates N) where one commit
# changes many documents of a 1,000-document query; a run without it has no such rows. The pattern phases are opt-in
# too (-pattern local,churn; scripts/pattern_tables.py has their sections).
PHASES = ["query", "document", "bulk", *PATTERN_PHASES]


def mode_of(run):
    return next(p.name[: -len("-samples.csv")] for p in run.glob("*-samples.csv"))


def case_kind(settles, row):
    """The sample's kind as the tables name it. A bulk update straight after a settle point gets a row of its own, as
    an ordinary update does (kind_of): it is the cheapest of its kind of frame in every mode, and how many of a
    case's callbacks it is depends on how many updates the run asked for. (A peerless-changes case can be two kinds
    of frame, and either row may hold both: frame_kinds tells them apart.)"""
    kind = kind_of(settles, row)
    if row["phase"] == "bulk" and kind.startswith("update-") and after_settle(settles, row):
        return f"{kind}, after a settle"
    return kind


samples = defaultdict(list)  # (mode, phase, size, kind) -> rows
commits = defaultdict(list)  # (mode, size, a bulk case's kind) -> its rows, the ones straight after a settle too
settled = defaultdict(list)  # (mode, phase, size, point) -> peer table entries
notes = []
bulk_updates = set()         # how many times the runs with a bulk phase repeated each of its cases
patterns = Patterns(direct="peerless", encode="native_encode_us", unit="KiB", native="the Objective-C side")
ships = set()                # whether each peerless-changes run file says which frames its listeners used
for run in runs:
    mode = mode_of(run)
    # As on Android (scripts/settle_points.py): each sample's baseline is the peer table at the last settle point
    # before it, and updates straight after a settle are kept apart (*update, after a settle*), since the previous
    # snapshots' entries are gone then.
    run_settled = whole_rows(run, f"{mode}-settled.csv")
    run_settles = settle_points(run_settled, "peers")
    for row in run_settled:
        if row["phase"] in ("query", "document"):
            settled[(mode, row["phase"], int(row["size"]), row["point"])].append(int(row["peers"]))
    run_rows = []
    all_rows = whole_rows(run, f"{mode}-samples.csv")
    for row in all_rows:
        # Partial snapshots are skipped: older runs wrote them under phase "skipped", newer ones as kind "partial".
        if row["phase"] not in PHASES or row["kind"] == "partial":
            continue
        run_rows.append(row)
        base = last_settled(run_settles, row)
        row["peers_over_settled"] = str(float(row["peers_peak"]) - base) if base is not None else ""
        # A pattern row is named once its run file has said which snapshot it is of (below).
        if row["phase"] in PATTERN_PHASES:
            continue
        kind = case_kind(run_settles, row)
        samples[(mode, row["phase"], int(row["size"]), kind)].append(row)
        if row["phase"] == "bulk" and row["kind"].startswith("update-"):
            row["settled"] = after_settle(run_settles, row)
            commits[(mode, int(row["size"]), row["kind"])].append(row)
    # The phases a failed run finished can be pooled by naming its pending/ folder. Its name and host.txt are the parent's.
    home = run.parent if run.name == "pending" else run
    host = (home / "host.txt").read_text() if (home / "host.txt").exists() else ""
    loads = re.findall(r"load averages?: ([\d.]+)", host)
    text = (run / f"{mode}-run.txt").read_text()
    # The same checks as compare-android.py makes, and the same code (scripts/frames_proof.py): a peerless-changes
    # run has to show which kind of frame each of its rows measured, and a run whose samples can include the
    # callback that failed it has to have completed.
    # And which frames the run's listeners really used, where its run file says (runs from before it did say
    # nothing): a run whose listeners used other frames than its mode is named for is refused.
    frames = query_frames(run, text, mode, run_rows)
    if mode == "peerless-changes":
        ships.add(bool(frames))
        frames_proof(run, text, run_rows, ships=bool(frames))
    pattern_rows = [row for row in run_rows if row["phase"] in PATTERN_PHASES]
    # (A run file with 'event:' or 'bulk:' lines is of such a run even if its samples lost every row of the phase.)
    if pattern_rows or re.search(r"^event: ", text, re.M):
        for row, kind in patterns.add(run, text, mode, pattern_rows, run_settles, frames):
            samples[(mode, row["phase"], int(row["size"]), kind)].append(row)
    has_bulk = any(row["phase"] == "bulk" for row in run_rows) or bool(re.search(r"^bulk: ", text, re.M))
    if has_bulk or mode == "peerless-changes":
        completed_proof(run, text, has_bulk)
    if has_bulk:
        bulk_updates.add(bulk_proof(run, text, run_rows))
    phases_proof(run, text, all_rows, run_settled)
    def note(key):
        found = re.search(rf"^{key}: (.*)$", text, re.M)
        return found.group(1) if found else "?"
    # The removal check is written as 'disposeRace' by current builds and was 'verifyRemoval' in earlier ones.
    removal = note('disposeRace')
    if removal == "?":
        removal = note('verifyRemoval')
    # That check compares full frames with the binding. What says this mode's own frames give the same snapshots is
    # its second check, so a peerless-changes run shows that verdict beside it. The last such note wins (a check that
    # noted its verdict and then threw is noted again), and pipes are escaped so it stays in its Markdown table cell.
    same = note('verifyPeerless')
    if mode == "peerless-changes":
        changes_only = re.findall(r"^verifyChanges: (.*)$", text, re.M)
        same += "; changes-only frames: " + (changes_only[-1].replace("|", "\\|") if changes_only else "?")
    notes.append(f"| {home.name} | {mode} | {note('outcome')} | {' → '.join(loads) if loads else '?'} | "
                 f"{note('verify')} | {same} | {removal} |")


def med(rows, key, scale=1.0):
    values = [float(r[key]) for r in rows if r.get(key)]
    return statistics.median(values) / scale if values else None


def cell(value, digits=1):
    return "–" if value is None else f"{value:,.{digits}f}"


def frame_kinds(rows):
    """The callbacks of a table's row apart by the kind of frame they arrived as, as (its words, its callbacks): one
    entry without words when they are of one kind (frames_proof.kinds_apart), and in the comparisons published before
    changes-only frames shipped, which gave one figure for both."""
    return kinds_apart(rows) if SHIPPED else [("", rows)]


present = [m for m in MODES if any(k[0] == m for k in samples)]
# The initial snapshot, the updates, then the rest by name, a number in one by its value (update-250 before
# update-1000).
cases = sorted({k[1:] for k in samples},
               key=lambda c: (PHASES.index(c[0]), c[1], kind_rank(c[0], c[2]), {"initial": 0, "update": 1}.get(c[2], 2),
                              re.sub(r"\d+", lambda n: n.group().zfill(9), c[2])))
bulk = any(c[0] == "bulk" for c in cases)
# Runs that repeated the bulk cases a different number of times measured different things under one name.
one_bulk_length(bulk_updates)
# Nor are peerless-changes runs of Peerless as it ships and runs of the builds before it one mode's runs.
one_frames_format(ships)
# The comparisons published before keep their wording, and their one median over both kinds of frame, word for word.
SHIPPED = ships == {True}

# Each ordinary mode's figure over Peerless's, when both were run: (mode, the Peerless mode it is divided by, heading).
RATIOS = [(m, "peerless", f"{m} ÷ peerless") for m in ("peered", "peered-changes")
          if m in present and "peerless" in present]
# The two that send or convert only what changed, against each other.
if "peered-changes" in present and "peerless-changes" in present:
    RATIOS.append(("peered-changes", "peerless-changes", "peered-changes ÷ peerless-changes"))
CHANGES = (" peered-changes converts only `DocumentChanges`, into a list it keeps; the other modes convert every document. "
           "Its document-listener rows do the same work as peered." if "peered-changes" in present else "")
# The runs published before changes-only frames shipped keep the caption they were published with, word for word.
CHANGES += ((SHIPS + RULE if SHIPPED else
             " peerless-changes is Peerless sending a query snapshot as only its changed documents (an internal "
             "prototype, off by default); .NET applies them to the result it kept." + back_off(ships=False))
            + " Its document-listener rows do the same work as peerless."
            if "peerless-changes" in present else "")
# Where the bulk cases' means are: the last section, unless the pattern phases' sections follow it.
MEANS = "section *Bulk changes: mean cost per commit*" if patterns else "last section"
CHANGES += (" In the bulk rows one commit changed that many of the query's 1,000 documents at once (`update-250`: "
            "250 of them), so the listener got them in one snapshot. Each was modified where it is (the query has no "
            "order or limit), so the bulk rows say nothing about documents added, removed or moved. The "
            f"{MEANS} gives each bulk case's means instead of its medians."
            + (" A peerless-changes bulk row can hold both kinds of frame, so its median (and its *frame KiB*) is of "
               f"whichever kind the callback in the middle was; the {MEANS} tells the kinds apart."
               if "peerless-changes" in present and not SHIPPED else "") if bulk else "")
CHANGES += (" The callbacks of one peerless-changes row can have arrived as both kinds of frame, which cost nothing "
            "alike. Such a row gives each kind's median with how many callbacks it is of, and no figure over the two."
            if SHIPPED and (bulk or patterns) else "")
CHANGES += patterns.caption()

lines = ["# iOS: peered vs Peerless (generated)", "",
         f"Generated by `scripts/compare-ios.py` from {len(runs)} runs. Every cell is a median over all callbacks of "
         "that case in all runs of that mode. Wall and CPU span the whole path each mode has: peered from entry into the "
         ".NET listener; Peerless from entry into the Objective-C listener (so it includes encoding). Peered ends with "
         "the snapshot converted into plain .NET values, Peerless with it decoded into the Peerless model. As on Android, "
         "*update* rows leave out the updates straight after a settle point, which are listed as *update, after a "
         "settle*. Alloc in KiB." + CHANGES, "",
         "## Runs", "",
         "| run | mode | outcome | host load (1-min) before → after | read back as written | peered = Peerless | removal mutes |",
         "|---|---|---|---|---|---|---|", *notes, ""]


def times(ratio):
    # Whole numbers only from 10× up, so a narrow win or a loss (under 1×) isn't rounded to 1× or 0×.
    return f"{ratio:,.0f}×" if ratio >= 10 else f"{ratio:.1f}×" if ratio >= 1 else f"{ratio:.2f}×"


SUFFIX = {"document": " (doc)", "bulk": " (bulk)", **{phase: f" ({phase})" for phase in PATTERN_PHASES}}
# The bulk phase settles after every quarter of a case's commits, and after its last.
BULK_CADENCE = ""
if bulk:
    repeated = next(iter(bulk_updates))
    every = max(1, repeated // 4)
    BULK_CADENCE = (" In the bulk phase a settle point comes after "
                    + ("every commit." if every == 1 else f"every {every} commits of a case and after its last."))


def table(title, key, scale, digits, explain):
    lines.extend([f"## {title}", "", explain, "",
                  "| docs | kind | " + " | ".join(present + [name for _, _, name in RATIOS]) + " |",
                  "|---:|---|" + "---:|" * (len(present) + len(RATIOS))])
    for phase, size, kind in cases:
        # What a mode's callbacks of the case give: one median, or, for both kinds of frame, one of each.
        values = {m: [(med(rows, key, scale), len(rows), words)
                      for words, rows in frame_kinds(samples.get((m, phase, size, kind), []))] for m in present}
        label = f"{size}{SUFFIX.get(phase, '')}"
        ratio = ""
        for mode, over, _ in RATIOS:
            # Only peerless-changes has two kinds, and it is only ever divided by.
            p = values[mode][0][0]
            ratio += " " + ", ".join((times(p / d) if p and d else "–") + (f" ({words})" if words else "")
                                     for d, _, words in values[over]) + " |"
        lines.append(f"| {label} | {kind} | " + " | ".join(
            ", ".join(cell(value, digits) + (f" ({count} {words})" if words else "") for value, count, words in values[m])
            for m in present) + " |" + ratio)
    lines.append("")


table("Wall time per snapshot (ms)", "wall_us", 1000, 2, "Callback start to fully converted.")
table("Main-queue CPU per snapshot (ms)", "thread_cpu_us", 1000, 2,
      "Thread CPU time on the callback (main) thread over the same span; for Peerless this includes Objective-C encoding.")
table("Managed allocation per snapshot (KiB)", "alloc_bytes", 1024, 0,
      ".NET allocations on the callback thread. Objective-C allocations (snapshot.data's dictionaries, the frame buffer) aren't counted in either mode.")
table("NSObject peers created per snapshot", "peers_created", 1, 0,
      "Every peer the runtime registered during the callback (the peer table's insertion count).")
table("NSObject peer table at peak during a snapshot, absolute", "peers_peak", 1, 0,
      "The table's highest entry count during the callback (sampled per document in peered mode): what an app holds. "
      "Entries are native retains held; a GC can't remove one while the main-queue callback runs (NSObject_Disposer "
      "drains on the main queue). Peerless's figure is the app's own entries.")
table("NSObject peer table at peak, over the last settle", "peers_over_settled", 1, 0,
      "The absolute peak minus the table's count at the last settle point (always the app's own 7), as Android's GREF "
      "figure subtracts its settled count." + BULK_CADENCE)
table("GCs during a snapshot", "gen0", 1, 0, "Collections of any generation that started inside the callback.")

lines += ["## Settled peers (after forced GC, finalizers and a main-queue turn)", "",
          "The runtime's peer table at the settle points (median across runs).", "",
          "| docs | point | " + " | ".join(present) + " |", "|---:|---|" + "---:|" * len(present)]
for phase, size in sorted({(k[1], k[2]) for k in settled}, key=lambda c: (c[0] != "query", c[1])):
    for point in ("before-listen", "after-initial", "after-update-20", "after-update-48", "after-remove"):
        if not any(settled.get((m, phase, size, point)) for m in present):
            continue
        values = [settled.get((m, phase, size, point)) for m in present]
        lines.append(f"| {size}{' (doc)' if phase == 'document' else ''} | {point} | "
                     + " | ".join(f"{statistics.median(v):,.0f}" if v else "–" for v in values) + " |")
lines.append("")

# A comparison without peerless-changes has the one Peerless mode's rows, and no column to say whose they are.
peerless_modes = [m for m in present if m.startswith("peerless")]
if peerless_modes:
    by_mode = "peerless-changes" in present
    lines += ["## Peerless: where the time goes", "",
              "Medians. *Encode* is the Objective-C side alone, including Firestore's `snapshot.data` (shown separately). *ObjC→.NET* is Objective-C callback entry to .NET "
              "entry (encode and the call). *.NET* is .NET entry to fully decoded."
              + (" For peerless-changes, *Encode* also covers the SDK working out the snapshot's change list, which "
                 "the shim asks for before it writes anything, unless it is backing off: it then sends a full frame "
                 "without asking. *frame KiB* shows which was sent"
                 + ("; a row that would hold both kinds is two rows here, each with how many callbacks it is of."
                    if SHIPPED and (bulk or patterns) else
                    ", except in a bulk row, which can hold both kinds." if bulk else ".")
                 if by_mode else ""), "",
              ("| mode " if by_mode else "")
              + "| docs | kind | frame KiB | encode ms | encode CPU ms | of which snapshot.data ms | ObjC→.NET ms | .NET ms | end-to-end ms |",
              ("|---" if by_mode else "") + "|---:|---|---:|---:|---:|---:|---:|---:|---:|"]
    for m in peerless_modes:
        for phase, size, kind in cases:
            for words, rows in frame_kinds(samples.get((m, phase, size, kind), [])):
                if not rows:
                    continue
                lines.append((f"| {m} " if by_mode else "")
                             + f"| {size}{SUFFIX.get(phase, '')} | {kind}{f', {len(rows)} {words}' if words else ''} | "
                             f"{cell(med(rows, 'frame_bytes', 1024))} | {cell(med(rows, 'native_encode_us', 1000), 2)} | "
                             f"{cell(med(rows, 'native_encode_cpu_us', 1000), 2)} | {cell(med(rows, 'native_data_us', 1000), 2)} | {cell(med(rows, 'native_to_dotnet_us', 1000), 2)} | "
                             f"{cell(med(rows, 'dotnet_us', 1000), 2)} | {cell(med(rows, 'wall_us', 1000), 2)} |")
    lines.append("")


def mean(rows, key, scale=1.0):
    values = [float(r[key]) for r in rows if r.get(key)]
    return statistics.fmean(values) / scale if values else None


# The tables above give medians: what the callback in the middle cost. When a case's callbacks are not all one kind
# of frame, what a run of such commits costs is their mean. As in compare-android.py, with this platform's names.
if bulk:
    changed = sorted({key[1:] for key in commits}, key=lambda case: (case[0], int(case[1].split("-")[1])))
    modes = [m for m in present if any((m, *case) in commits for case in changed)]
    both = "peerless-changes" in modes and "peerless" in modes
    repeated = next(iter(bulk_updates))
    each = f"{repeated} commits each (`bulkUpdates`)"
    lines += ["## Bulk changes: mean cost per commit", "",
              "What one commit of a bulk case costs on average: the mean over every callback of the case in all runs "
              "of the mode, the ones straight after a settle point included. *callbacks* is how many that is, and one "
              "slow callback among so few moves a mean as it would not move a median. The tables above give medians, "
              "and a median is what the callback in the middle cost, which says little about a run of commits that "
              "do not all cost alike."
              + (" In peerless-changes they don't: one case's commits can arrive as both kinds of frame." + back_off(SHIPPED)
                 + " A snapshot it does ask about is sent as a changes-only frame however much of the result changed."
                 f" The cases ran in the order of the rows on one listener, {each}, and the back-off carries from "
                 "one case into the next. So the peerless-changes rows are not like for like: how many of a case's "
                 "commits the shim asked about depends on how many commits a case is and on where the case before "
                 "left the back-off. " + asked_from_cold(SHIPPED) + "; a case that follows such a run "
                 "starts already backed off."
                 if "peerless-changes" in modes else "")
              + (" The last column is the peerless-changes mean wall time over peerless's." if both else ""), "",
              "| docs | kind | " + " | ".join(f"{m} callbacks | {m} wall ms | {m} CPU ms | {m} alloc KiB" for m in modes)
              + (" | peerless-changes ÷ peerless (wall) |" if both else " |"),
              "|---:|---|" + "---:|" * (4 * len(modes) + both)]
    for size, kind in changed:
        rows = {m: commits.get((m, size, kind), []) for m in modes}
        ratio = ""
        if both:
            p, d = mean(rows["peerless-changes"], "wall_us"), mean(rows["peerless"], "wall_us")
            ratio = f" {times(p / d)} |" if p and d else " – |"
        lines.append(f"| {size} (bulk) | {kind} | " + " | ".join(
            f"{len(rows[m])} | {cell(mean(rows[m], 'wall_us', 1000), 2)} | "
            f"{cell(mean(rows[m], 'thread_cpu_us', 1000), 2)} | {cell(mean(rows[m], 'alloc_bytes', 1024), 0)}"
            for m in modes) + " |" + ratio)
    lines.append("")
    if "peerless-changes" in modes:
        lines += ["How the peerless-changes commits arrived, from the `bulk:` lines of its run files, a row for each "
                  "kind of frame. A full frame here is one the shim's rule sends while it is backing off. That it "
                  "was sent without asking Firestore what changed is the rule, not something a run sees; *encode ms* "
                  "(the Objective-C side, and the SDK's change list when the shim asks for it) is where asking shows. "
                  "The commit straight after a settle point is the cheapest of its kind, and the commits the shim "
                  "asks about can fall on it more often than the rest do, so those callbacks are counted and given "
                  "apart: *wall ms* and *encode ms* are medians over the callbacks that did not come straight "
                  "after a settle point, and the last two columns are medians over the ones that did.", "",
                  "| docs | kind | frame | callbacks | of them after a settle | wall ms | encode ms | "
                  "wall ms, after a settle | encode ms, after a settle |",
                  "|---:|---|---|---:|---:|---:|---:|---:|---:|"]
        for size, kind in changed:
            rows = commits.get(("peerless-changes", size, kind), [])
            for frame, name in (("changes", "changes-only"), ("full", "full")):
                sent = [row for row in rows if row["frame"] == frame]
                apart = {settled: [row for row in sent if row["settled"] == settled] for settled in (False, True)}
                lines.append(f"| {size} (bulk) | {kind} | {name} | {len(sent)} | {len(apart[True])} | "
                             + " | ".join(f"{cell(med(apart[settled], 'wall_us', 1000), 2)} | "
                                          f"{cell(med(apart[settled], 'native_encode_us', 1000), 2)}"
                                          for settled in (False, True)) + " |")
        lines.append("")

lines += patterns.sections(present)

out.write_text("\n".join(lines) + "\n")
print("\n".join(lines))
