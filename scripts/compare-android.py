#!/usr/bin/env python3
"""Side-by-side comparison of Android benchmark runs (any mix of peered / peered-changes / peerless-direct /
peerless-changes / peerless-bytes).

Usage: scripts/compare-android.py OUT.md RUN_DIR [RUN_DIR ...]
Runs of the same mode are pooled: each table cell is the median over every matching callback in every run of that mode.
"""
import re, statistics, sys
from collections import Counter, defaultdict
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.append(str(Path(__file__).resolve().parent))  # python3 -I leaves scripts/ off sys.path
from settle_points import after_settle, kind_of, last_settled, phases_proof, settle_points, whole_rows

out = Path(sys.argv[1])
MODES = ["peered", "peered-changes", "peerless-direct", "peerless-changes", "peerless-bytes"]
# The phases compared, in the order their rows come. "bulk" is the opt-in phase (--ei bulkUpdates N) where one commit
# changes many documents of a 1,000-document query; a run without it has no such rows.
PHASES = ["query", "document", "bulk"]


def mode_of(run):
    return next((p.name[: -len("-samples.csv")] for p in run.glob("*-samples.csv")), None)


# Folders that aren't runs (the check folders a `results/android/*/` glob also matches) are skipped.
runs = [Path(arg) for arg in sys.argv[2:] if mode_of(Path(arg))]
if not runs:
    sys.exit("No run folders (with a *-samples.csv) given.")


# Two published runs count the byte-array copy but predate the run file's "byteArrayCopy: counted" line.
COUNTED_BEFORE_NOTE = {
    "20261129-171808-peerless-bytes-device-r1",
    "20261129-172356-peerless-bytes-device-r2",
}


def counts_copy(run):
    """Whether a peerless-bytes run's allocation includes the managed copy of each frame (issue #27)."""
    run_file = run / "peerless-bytes-run.txt"
    lines = run_file.read_text().splitlines() if run_file.exists() else []
    return "byteArrayCopy: counted" in lines or run.resolve().name in COUNTED_BEFORE_NOTE


def bytes_caption():
    counted = {counts_copy(run) for run in runs if mode_of(run) == "peerless-bytes"}
    if not counted:
        return ""
    if counted == {True}:
        return (" The peerless-bytes column includes the managed copy of each frame's byte[]: the receiver makes it "
                "after the sampler's first probe (issue #27).")
    if counted == {False}:
        return (" The peerless-bytes column also leaves out the managed copy of each frame's byte[], which the JNI "
                "stub makes before the sampler's first probe (issue #27).")
    return (" The peerless-bytes column mixes runs that include the managed copy of each frame's byte[] with runs "
            "that leave it out (issue #27), so don't read it as either.")


def case_kind(settles, row):
    """The sample's kind as the tables name it. A bulk update straight after a settle point gets a row of its own, as
    an ordinary update does (kind_of): it is the cheapest of its kind of frame in every mode, and how many of a
    case's callbacks it is depends on how many updates the run asked for. (A peerless-changes case can be two kinds
    of frame, and either row may hold both: the last section tells them apart.)"""
    kind = kind_of(settles, row)
    if row["phase"] == "bulk" and kind.startswith("update-") and after_settle(settles, row):
        return f"{kind}, after a settle"
    return kind


# How the app says a peerless-changes bulk callback arrived (BenchmarkRunner.BulkArrived), when it arrived as the
# shim's rule sends it. Nothing else is read: a full frame names why the rule sent one (a run from before the
# back-off says "(fallback)", a frame the shim no longer sends, and a full frame the rule did not send names no
# reason), and the line of a callback that failed its run goes on to say so, whichever kind of frame it was.
BULK_LINE = re.compile(r"bulk: (update-\d+) (\d+): \d+ of \d+ documents changed in the callback; "
                       r"(changes-only frame listing \d+ changes|full frame \((?:backing off|too many changes to "
                       r"list)\))(?:; \d+ bytes)?$")


def frames_proof(run, run_text, rows):
    """For a peerless-changes run: stops unless its run file shows which kind of frame every row measured. The app
    fails a run whose frames are not what its rows are for, but a failed or cut-short run's folder can be given here
    as well, and its full-frame rows would be pooled under this mode's name. Notes on each bulk row which kind of
    frame it measured."""
    sizes = sorted({int(row["size"]) for row in rows if row["phase"] == "query"})
    for size in sizes:
        said = re.findall(rf"^frames: query {size}: .*$", run_text, re.M)
        if not said:
            sys.exit(f"{run}: a peerless-changes run with no 'frames: query {size}:' line in its run file, so nothing "
                     "shows that its updates arrived as changes-only frames. Leave the run out.")
        # The app writes one when the size's listener ends. Two are two listeners' worth, and which of them the
        # samples are of is then anyone's guess.
        if len(said) > 1:
            sys.exit(f"{run}: {len(said)} 'frames: query {size}:' lines in its run file, where a run writes one, so "
                     "the run file is not of one run. Leave the run out.")
        line = re.fullmatch(r".*; (\d+) update callbacks: full \+(\d+), changes \+(\d+)", said[0])
        if not line or line.group(2) != "0" or line.group(3) != line.group(1):
            sys.exit(f"{run}: not every query {size} update arrived as a changes-only frame ({said[0]}). "
                     "Leave the run out.")
        # The line's counts agree with each other, which says nothing about the samples: they have to be of as
        # many update callbacks as the line counted, or it is another run's line (or no update was counted at all).
        updates = sum(1 for row in rows if row["phase"] == "query" and int(row["size"]) == size and row["kind"] == "update")
        if int(line.group(1)) != updates:
            sys.exit(f"{run}: its run file counts {line.group(1)} query {size} update callbacks ({said[0]}), but its "
                     f"samples have {updates}, so the run file and the samples are not of the same callbacks. "
                     "Leave the run out.")
    # A bulk case is both kinds of frame once the shim backs off, so each bulk row is given the kind its callback
    # arrived as (row["frame"]): the run file has a 'bulk:' line per callback, named by case and sequence as the
    # sample is. Every row needs its line and every line its row, or the two files are not of the same callbacks.
    arrived = {}
    for line in re.findall(r"^bulk: .*$", run_text, re.M):
        said = BULK_LINE.match(line)
        if not said:
            sys.exit(f"{run}: a 'bulk:' line that is neither a changes-only frame nor a full frame sent while "
                     f"backing off ({line}). A failed run has such lines, and so has one from before the back-off, "
                     "which measured another rule (or named these frames otherwise). Leave the run out.")
        callback = (said.group(1), said.group(2))
        if callback in arrived:
            sys.exit(f"{run}: two 'bulk:' lines for {' '.join(callback)}. Leave the run out.")
        arrived[callback] = "changes" if said.group(3).startswith("changes-only") else "full"
    for row in rows:
        if row["phase"] != "bulk" or not row["kind"].startswith("update-"):
            continue
        row["frame"] = arrived.pop((row["kind"], row["seq"]), None)
        if row["frame"] is None:
            sys.exit(f"{run}: no 'bulk:' line for the bulk sample {row['kind']} {row['seq']}, so nothing shows "
                     "which kind of frame it measured. Leave the run out.")
    if arrived:
        sys.exit(f"{run}: 'bulk:' lines with no sample ({', '.join(' '.join(c) for c in sorted(arrived))}), so the "
                 "run file and the samples are not of the same callbacks. Leave the run out.")


def bulk_proof(run, run_text, rows):
    """For a run with bulk rows, of any mode: stops unless its samples are of every bulk callback its run file has a
    'bulk:' line for, one each, and those are every case the run says it had, as often as it says it repeated each
    ('bulkUpdates:'). A samples file cut short would otherwise pass for a run of fewer callbacks, and the means are
    over few enough that the missing ones move them. Returns how often the run repeated a case."""
    asked = re.search(r"^bulkUpdates: (\d+) per case; one commit changes ((?:\d+ then )*\d+) of \d+ documents$",
                      run_text, re.M)
    if not asked:
        sys.exit(f"{run}: a run with bulk rows whose run file has no 'bulkUpdates:' line that says which cases it had "
                 "and how often it repeated each. Leave the run out.")
    said = Counter(re.findall(r"^bulk: (update-\d+) (\d+): ", run_text, re.M))
    measured = Counter((row["kind"], row["seq"]) for row in rows
                       if row["phase"] == "bulk" and row["kind"].startswith("update-"))
    if said != measured:
        apart = sorted((said - measured) + (measured - said), key=lambda callback: (int(callback[1]), callback[0]))
        sys.exit(f"{run}: its run file has {sum(said.values())} 'bulk:' lines and its samples have {sum(measured.values())} bulk "
                 f"updates, which are not of the same callbacks ({', '.join(' '.join(c) for c in apart[:5])}"
                 f"{', …' if len(apart) > 5 else ''}). Leave the run out.")
    repeated = int(asked.group(1))
    cases = Counter(kind for kind, _ in measured.elements())
    if cases != Counter({f"update-{changed}": repeated for changed in asked.group(2).split(" then ")}):
        sys.exit(f"{run}: its run file says it repeated each bulk case {repeated} times ({asked.group(0)}), but it has "
                 + (", ".join(f"{count} of {kind}" for kind, count in sorted(cases.items())) or "none")
                 + ". Leave the run out.")
    return repeated


samples = defaultdict(list)  # (mode, phase, size, kind) -> rows
commits = defaultdict(list)  # (mode, size, a bulk case's kind) -> its rows, the ones straight after a settle too
settled = defaultdict(list)  # (mode, phase, size, point) -> gref
art = defaultdict(list)      # (mode, phase, size, point) -> ART global refs
notes = []
bulk_updates = set()         # how many times the runs with a bulk phase repeated each of its cases
for run in runs:
    mode = mode_of(run)
    run_settled = whole_rows(run, f"{mode}-settled.csv")
    for row in run_settled:
        settled[(mode, row["phase"], int(row["size"]), row["point"])].append(int(row["gref"]))

    # Peak over the last settle point before the sample (recorded by newer runs, reconstructed for older ones), with
    # the same settle-point logic as summary.md (scripts/settle_points.py).
    settles = settle_points(run_settled, "gref")
    run_text = (run / f"{mode}-run.txt").read_text()
    run_rows = []
    all_rows = whole_rows(run, f"{mode}-samples.csv")
    for row in all_rows:
        # Partial snapshots are skipped: older runs wrote them under phase "skipped", newer ones as kind "partial".
        if row["phase"] not in PHASES or row["kind"] == "partial":
            continue
        run_rows.append(row)
        if not row.get("gref_peak_over_settled") and row.get("gref_peak"):
            base = last_settled(settles, row)
            if base is not None:
                row["gref_peak_over_settled"] = str(float(row["gref_peak"]) - base)
        # Updates that come straight after a settle point are reported on their own, in every mode: forced GCs at the
        # settle point make some of the following peered callbacks run GC storms (see results/android-peered).
        kind = case_kind(settles, row)
        samples[(mode, row["phase"], int(row["size"]), kind)].append(row)
        if row["phase"] == "bulk" and row["kind"].startswith("update-"):
            row["settled"] = after_settle(settles, row)
            commits[(mode, int(row["size"]), row["kind"])].append(row)
    if mode == "peerless-changes":
        frames_proof(run, run_text, run_rows)
    # (A run file with 'bulk:' lines is of such a run even if its samples lost every bulk row.)
    has_bulk = any(row["phase"] == "bulk" for row in run_rows) or bool(re.search(r"^bulk: ", run_text, re.M))
    if has_bulk or mode == "peerless-changes":
        # The app writes a sample before it checks the callback it is of: a bulk callback's in every mode
        # (BenchmarkPhases: Record, then BulkArrived), and every update's in peerless-changes (the result it
        # rebuilt is checked after it). So the samples of a run that failed there include the callback that failed
        # it, and only the run file says so: its lines can read as well as a good run's. A run that did not
        # complete is not pooled. One outcome line, as the app writes, so this and the Runs table read the same.
        outcomes = re.findall(r"^outcome: (.*)$", run_text, re.M)
        if outcomes != ["completed"]:
            sys.exit(f"{run}: a {'run with bulk rows' if has_bulk else 'peerless-changes run'} whose run file does "
                     "not say 'outcome: completed' "
                     f"({', '.join('outcome: ' + ended for ended in outcomes) if outcomes else 'no outcome line'}). "
                     "Such a callback's sample is written before the callback is checked, so the samples of a "
                     "failed or cut-short run can include the callback that failed it. Leave the run out.")
    if has_bulk:
        bulk_updates.add(bulk_proof(run, run_text, run_rows))
    phases_proof(run, run_text, all_rows, run_settled)
    summary = (run / "summary.md").read_text() if (run / "summary.md").exists() else ""
    summary = summary.split("## ART's JNI tables", 1)[1] if "## ART's JNI tables" in summary else ""
    for m in re.finditer(r"^\| (\w+) \| (\d+) \| ([\w-]+) \| (\d+) \| (\d+) \|", summary, re.M):
        if m.group(1) in ("query", "document"):
            art[(mode, m.group(1), int(m.group(2)), m.group(3))].append(int(m.group(4)))
    host = (run / "host.txt").read_text() if (run / "host.txt").exists() else ""
    loads = re.findall(r"load averages?: ([\d.]+)", host)
    # The last verify note wins: a check that noted its verdict and then threw is noted again as THREW. Pipes are
    # escaped so the note stays in its Markdown table cell.
    verifies = re.findall(r"^verify: (.*)$", run_text, re.M)
    verify = verifies[-1].replace("|", "\\|") if verifies else None
    # That check compares full frames with the binding. What says this mode's own frames give the same snapshots is
    # its second check, so a peerless-changes run shows that verdict beside it.
    if mode == "peerless-changes":
        changes_only = re.findall(r"^verifyChanges: (.*)$", run_text, re.M)
        verify = (f"{verify if verify else '?'}; changes-only frames: "
                  + (changes_only[-1].replace("|", "\\|") if changes_only else "?"))
    outcome = re.search(r"^outcome: (.*)$", run_text, re.M)
    notes.append(f"| {run.name} | {mode} | {outcome.group(1) if outcome else '?'} | "
                 f"{' → '.join(loads) if loads else '?'} | {verify if verify else '?'} |")


def med(rows, key, scale=1.0):
    values = [float(r[key]) for r in rows if r.get(key)]
    return statistics.median(values) / scale if values else None


def cell(value, digits=1):
    return "–" if value is None else f"{value:,.{digits}f}"


present = [m for m in MODES if any(k[0] == m for k in samples)]
# Kinds sort by name, a number in one by its value (update-250 before update-1000).
cases = sorted({k[1:] for k in samples},
               key=lambda c: (PHASES.index(c[0]), c[1], re.sub(r"\d+", lambda n: n.group().zfill(9), c[2])))
bulk = any(c[0] == "bulk" for c in cases)
# How often the bulk phase settles follows from how many times it repeats a case, and what a callback costs follows
# from how many came since the last settle: runs that repeated their cases a different number of times measured
# different things under one name.
if len(bulk_updates) > 1:
    sys.exit("The runs with a bulk phase repeated each case a different number of times (bulkUpdates: "
             + ", ".join(sorted(str(n) for n in bulk_updates))
             + "), so their bulk rows can't be pooled. Compare runs with one bulkUpdates value.")

# Each ordinary mode's figure over Peerless's, when both were run: (mode, the Peerless mode it is divided by, heading).
RATIOS = [(m, "peerless-direct", f"{m} ÷ direct") for m in ("peered", "peered-changes")
          if m in present and "peerless-direct" in present]
# The two that send or convert only what changed, against each other.
if "peered-changes" in present and "peerless-changes" in present:
    RATIOS.append(("peered-changes", "peerless-changes", "peered-changes ÷ peerless-changes"))
# The shim's back-off, in the words every caption that needs it uses.
BACKOFF = (" After a snapshot whose change list was large (for documents changed in place: more than half of its "
           "result changed), the next few are sent in full without asking Firestore what changed, whatever they "
           "hold: one at first, then twice as many each time it happens again, up to 16. The first snapshot it does "
           "ask about whose list is not large ends that.")
CHANGES = (" peered-changes converts only `DocumentChanges`, into a list it keeps; the other modes convert every document. "
           "Its document-listener rows do the same work as peered." if "peered-changes" in present else "")
CHANGES += (" peerless-changes is Peerless sending a query snapshot as only its changed documents (an internal "
            "prototype, off by default); .NET applies them to the result it kept." + BACKOFF
            + " Its document-listener rows do the same work as peerless-direct."
            if "peerless-changes" in present else "")
CHANGES += (" In the bulk rows one commit changed that many of the query's 1,000 documents at once (`update-250`: "
            "250 of them), so the listener got them in one snapshot. Each was modified where it is (the query has no "
            "order or limit), so the bulk rows say nothing about documents added, removed or moved. The last section "
            "gives each bulk case's means instead of its medians."
            + (" A peerless-changes bulk row can hold both kinds of frame, so its median (and its *frame KB*) is of "
               "whichever kind the callback in the middle was; the last section tells the kinds apart."
               if "peerless-changes" in present else "") if bulk else "")

lines = ["# Android: peered vs Peerless (generated)", "",
         f"Generated by `scripts/compare-android.py` from {len(runs)} runs. Every cell is a median over all callbacks of "
         "that case in all runs of that mode. Wall and CPU span the whole path each mode has: peered from entry into the "
         ".NET listener; Peerless from entry into the Java listener (so it includes encoding). Both end with the "
         "snapshot fully converted into the same .NET value model." + CHANGES, "",
         "## Runs", "", "| run | mode | outcome | host load (1-min) before → after | peered = peerless check |",
         "|---|---|---|---|---|", *notes, ""]


SUFFIX = {"document": " (doc)", "bulk": " (bulk)"}
# The bulk phase settles after every quarter of a case's commits, and after its last.
BULK_CADENCE = ""
if bulk:
    repeated = next(iter(bulk_updates))
    every = max(1, repeated // 4)
    BULK_CADENCE = (" In the bulk phase: after " + ("every commit." if every == 1 else
                                                   f"every {every} commits of a case and after its last."))


def table(title, key, scale, digits, explain):
    lines.extend([f"## {title}", "", explain, "",
                  "| docs | kind | " + " | ".join(present + [name for _, _, name in RATIOS]) + " |",
                  "|---:|---|" + "---:|" * (len(present) + len(RATIOS))])
    for phase, size, kind in cases:
        values = {m: med(samples.get((m, phase, size, kind), []), key, scale) for m in present}
        label = f"{size}{SUFFIX.get(phase, '')}"
        ratio = ""
        for mode, over, _ in RATIOS:
            p, d = values[mode], values[over]
            # Two significant figures below 10×, so a ratio near or under 1 (Peerless no faster, or slower) shows.
            ratio += (f" {p / d:,.0f}× |" if p / d >= 10 else f" {p / d:.2g}× |") if p and d else " – |"
        lines.append(f"| {label} | {kind} | " + " | ".join(cell(values[m], digits) for m in present) + " |" + ratio)
    lines.append("")


table("Wall time per snapshot (ms)", "wall_us", 1000, 2, "Callback start to fully converted.")
table("Main-thread CPU per snapshot (ms)", "thread_cpu_us", 1000, 2,
      "Thread CPU time on the callback (main) thread over the same span; for Peerless this includes Java encoding.")
table("Managed allocation per snapshot (KB)", "alloc_bytes", 1024, 0,
      ".NET allocations on the callback thread. Java-side allocations (getData() maps, the frame buffer) aren't counted in either mode."
      + bytes_caption())
table("JNI global references at peak during a snapshot (absolute)", "gref_peak", 1, 0,
      "The highest .NET-side count seen during the callback (sampled per document in peered mode): what an app sees, "
      "since an app never forces the settles this benchmark does. The .NET counter leaves out ~435 java.lang.Class "
      "references Java.Interop caches.")
table("JNI global references at peak during a snapshot, over the last settle point", "gref_peak_over_settled", 1, 0,
      "The peak minus the count at the last settle point (forced .NET and Java GC). That removes only references that "
      "survive a full GC; references earlier callbacks left for the GC since the settle are still included, so the "
      "figure grows with the callbacks since it. Cadence: a settle before listening, after the initial snapshot and "
      "after every 5th update (every 12th in the single-document phase)." + BULK_CADENCE)
table("GCs during a snapshot", "gen0", 1, 0, "Collections of any generation that started inside the callback.")

lines += ["## Settled JNI global references (after forced .NET + Java GC)", "",
          "ART's own global reference table at the settle points (median across runs).", "",
          "| docs | point | " + " | ".join(present) + " |", "|---:|---|" + "---:|" * len(present)]
for phase, size in sorted({(k[1], k[2]) for k in art}, key=lambda c: (c[0] != "query", c[1])):
    # The mid-run row is the last update settle the case has (update 20 in the query phase, 48 in the document phase).
    updates = sorted({k[3] for k in art if k[1:3] == (phase, size) and re.fullmatch(r"after-update-\d+", k[3])},
                     key=lambda p: int(p.rsplit("-", 1)[1]))
    for point in ("before-listen", "after-initial", *updates[-1:], "after-remove"):
        if not any(art.get((m, phase, size, point)) for m in present):
            continue
        values = [art.get((m, phase, size, point)) for m in present]
        lines.append(f"| {size}{' (doc)' if phase == 'document' else ''} | {point} | "
                     + " | ".join(f"{statistics.median(v):,.0f}" if v else "–" for v in values) + " |")
lines.append("")

if any(m.startswith("peerless") for m in present):
    lines += ["## Peerless: where the time goes", "",
              "Medians. *Encode* is the Java writer alone. *Java→.NET* is Java callback entry to .NET entry (encode, "
              "copy into the delivery buffer, JNI call). *.NET* is .NET entry to fully decoded."
              + (" For peerless-changes, *Encode* also covers the SDK working out the snapshot's change list, which "
                 "the shim asks for before it writes anything, unless it is backing off: it then sends a full frame "
                 "without asking. *frame KB* shows which was sent"
                 + (", except in a bulk row, which can hold both kinds." if bulk else ".")
                 if "peerless-changes" in present else ""), "",
              "| mode | docs | kind | frame KB | encode ms | encode CPU ms | Java→.NET ms | .NET ms | end-to-end ms |",
              "|---|---:|---|---:|---:|---:|---:|---:|---:|"]
    for m in [m for m in present if m.startswith("peerless")]:
        for phase, size, kind in cases:
            rows = samples.get((m, phase, size, kind), [])
            if not rows:
                continue
            lines.append(f"| {m} | {size}{SUFFIX.get(phase, '')} | {kind} | "
                         f"{cell(med(rows, 'frame_bytes', 1024))} | {cell(med(rows, 'java_encode_us', 1000), 2)} | "
                         f"{cell(med(rows, 'java_encode_cpu_us', 1000), 2)} | {cell(med(rows, 'java_to_dotnet_us', 1000), 2)} | "
                         f"{cell(med(rows, 'dotnet_us', 1000), 2)} | {cell(med(rows, 'wall_us', 1000), 2)} |")
    lines.append("")



def mean(rows, key, scale=1.0):
    values = [float(r[key]) for r in rows if r.get(key)]
    return statistics.fmean(values) / scale if values else None


# The tables above give medians: what the callback in the middle cost. When a case's callbacks are not all one kind
# of frame, what a run of such commits costs is their mean.
if bulk:
    changed = sorted({key[1:] for key in commits}, key=lambda case: (case[0], int(case[1].split("-")[1])))
    modes = [m for m in present if any((m, *case) in commits for case in changed)]
    both = "peerless-changes" in modes and "peerless-direct" in modes
    repeated = next(iter(bulk_updates))
    each = f"{repeated} commits each (`bulkUpdates`)"
    lines += ["## Bulk changes: mean cost per commit", "",
              "What one commit of a bulk case costs on average: the mean over every callback of the case in all runs "
              "of the mode, the ones straight after a settle point included. *callbacks* is how many that is, and one "
              "slow callback among so few moves a mean as it would not move a median. The tables above give medians, "
              "and a median is what the callback in the middle cost, which says little about a run of commits that "
              "do not all cost alike."
              + (" In peerless-changes they don't: one case's commits can arrive as both kinds of frame." + BACKOFF
                 + " A snapshot it does ask about is sent as a changes-only frame however much of the result changed."
                 f" The cases ran in the order of the rows on one listener, {each}, and the back-off carries from "
                 "one case into the next. So the peerless-changes rows are not like for like: how many of a case's "
                 "commits the shim asked about depends on how many commits a case is and on where the case before "
                 "left the back-off. From cold, the shim asks about commits 1, 3, 6, 11 and 20 of a run in which "
                 "each changes more than half, and about every 17th after that; a case that follows such a run "
                 "starts already backed off."
                 if "peerless-changes" in modes else "")
              + (" The last column is the peerless-changes mean wall time over peerless-direct's." if both else ""), "",
              "| docs | kind | " + " | ".join(f"{m} callbacks | {m} wall ms | {m} CPU ms | {m} alloc KB" for m in modes)
              + (" | peerless-changes ÷ direct (wall) |" if both else " |"),
              "|---:|---|" + "---:|" * (4 * len(modes) + both)]
    for size, kind in changed:
        rows = {m: commits.get((m, size, kind), []) for m in modes}
        ratio = ""
        if both:
            p, d = mean(rows["peerless-changes"], "wall_us"), mean(rows["peerless-direct"], "wall_us")
            ratio = (f" {p / d:,.0f}× |" if p / d >= 10 else f" {p / d:.2g}× |") if p and d else " – |"
        lines.append(f"| {size} (bulk) | {kind} | " + " | ".join(
            f"{len(rows[m])} | {cell(mean(rows[m], 'wall_us', 1000), 2)} | "
            f"{cell(mean(rows[m], 'thread_cpu_us', 1000), 2)} | {cell(mean(rows[m], 'alloc_bytes', 1024), 0)}"
            for m in modes) + " |" + ratio)
    lines.append("")
    if "peerless-changes" in modes:
        lines += ["How the peerless-changes commits arrived, from the `bulk:` lines of its run files, a row for each "
                  "kind of frame. A full frame here is one the shim's rule sends while it is backing off. That it "
                  "was sent without asking Firestore what changed is the rule, not something a run sees; *encode ms* "
                  "(the Java writer, and the SDK's change list when the shim asks for it) is where asking shows. "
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
                                          f"{cell(med(apart[settled], 'java_encode_us', 1000), 2)}"
                                          for settled in (False, True)) + " |")
        lines.append("")

out.write_text("\n".join(lines) + "\n")
print("\n".join(lines))
