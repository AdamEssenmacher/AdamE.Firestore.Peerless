"""What the comparison scripts (Android and iOS) require of a run file before they pool the run's rows.

A peerless-changes row is only what its name says if the run file shows that the callback arrived as the kind of
frame the row is for, and a bulk row only if the run completed. The benchmark apps write the same run-file lines on
both platforms ('frames:', 'bulk:', 'bulkUpdates:', 'outcome:'), so the checks are stated once, here, and
scripts/compare-android.py and scripts/compare-ios.py both call them. A check that fails ends the comparison with
the reason (sys.exit), naming the run to leave out.

The scripts are run with `python3 -I`, which leaves the script's folder off sys.path, so each appends scripts/ to
sys.path (after the standard library) before importing this, as for settle_points.py.
"""
import re, sys

# The shim's back-off, in the words every caption that needs it uses.
BACKOFF = (" After a snapshot whose change list was large (for documents changed in place: more than half of its "
           "result changed), the next few are sent in full without asking Firestore what changed, whatever they "
           "hold: one at first, then twice as many each time it happens again, up to 16. The first snapshot it does "
           "ask about whose list is not large ends that.")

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


def completed_proof(run, run_text, has_bulk):
    """For a run with bulk rows or of mode peerless-changes: stops unless its run file says it completed.

    The app writes a sample before it checks the callback it is of: a bulk callback's in every mode
    (BenchmarkPhases: Record, then BulkArrived), and every update's in peerless-changes (the result it rebuilt is
    checked after it). So the samples of a run that failed there include the callback that failed it, and only the
    run file says so: its lines can read as well as a good run's. A run that did not complete is not pooled. One
    outcome line, as the app writes, so this and the Runs table read the same."""
    outcomes = re.findall(r"^outcome: (.*)$", run_text, re.M)
    if outcomes != ["completed"]:
        sys.exit(f"{run}: a {'run with bulk rows' if has_bulk else 'peerless-changes run'} whose run file does "
                 "not say 'outcome: completed' "
                 f"({', '.join('outcome: ' + ended for ended in outcomes) if outcomes else 'no outcome line'}). "
                 "Such a callback's sample is written before the callback is checked, so the samples of a "
                 "failed or cut-short run can include the callback that failed it. Leave the run out.")


def bulk_repeated(run_text):
    """How many times a run with a bulk phase repeated each of its cases (its 'bulkUpdates:' line), or None when
    its run file does not say."""
    repeated = re.search(r"^bulkUpdates: (\d+) per case", run_text, re.M)
    return int(repeated.group(1)) if repeated else None


def one_bulk_length(bulk_updates):
    """Stops unless the runs with a bulk phase all repeated its cases the same number of times (bulk_updates: the
    set of their bulk_repeated values). How often the bulk phase settles follows from how many times it repeats a
    case, and what a callback costs follows from how many came since the last settle: runs that repeated their cases
    a different number of times measured different things under one name."""
    if len(bulk_updates) > 1:
        sys.exit("The runs with a bulk phase repeated each case a different number of times (bulkUpdates: "
                 + ", ".join(sorted("unknown" if n is None else str(n) for n in bulk_updates))
                 + "), so their bulk rows can't be pooled. Compare runs with one bulkUpdates value.")
