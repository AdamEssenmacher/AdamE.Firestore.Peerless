"""What the comparison scripts (Android and iOS) require of a run file before they pool the run's rows.

A peerless-changes row is only what its name says if the run file shows that the callback arrived as the kind of
frame the row is for, and a bulk row only if the run completed. The benchmark apps write the same run-file lines on
both platforms ('frames:', 'bulk:', 'bulkUpdates:', 'outcome:'), so the checks are stated once, here, and
scripts/compare-android.py and scripts/compare-ios.py both call them. A check that fails ends the comparison with
the reason (sys.exit), naming the run to leave out.

Since changes-only frames ship, a run file also says which frames each query listener really used and how many of
each kind it got ('queryFrames:'), and a run with pattern phases says what each did ('patterns:'), how every
snapshot of the query reached the listener ('event:') and what a step cost the callback thread ('step:'). The
second half of this file reads those, and restates the shims' rule for when a snapshot is sent as a changes-only
frame (ChangesBackoff, held to benchmarks/Shared/ChangesBackoff.vectors.txt as the apps' statement of it is) so a
run's 'event:' lines can be replayed through it.

The scripts are run with `python3 -I`, which leaves the script's folder off sys.path, so each appends scripts/ to
sys.path (after the standard library) before importing this, as for settle_points.py.
"""
import re, sys
from collections import Counter

# The most snapshots in a row the shims send in full without asking Firestore what changed, and the same for the
# builds before changes-only frames shipped, which the published comparisons are of.
MAX_BACKOFF = 4
MAX_BACKOFF_BEFORE = 16


def back_off(ships):
    """The shim's back-off, in the words every caption that needs it uses. ships: whether the runs are of Peerless as
    it ships, and not of the builds before."""
    return (" After a snapshot whose change list was large (for documents changed in place: more than half of its "
            "result changed), the next few are sent in full without asking Firestore what changed, whatever they "
            "hold: one at first, then twice as many each time it happens again, up to "
            f"{MAX_BACKOFF if ships else MAX_BACKOFF_BEFORE}. The first snapshot it does "
            "ask about whose list is not large ends that.")


def asked_from_cold(ships):
    """Which commits of a run that each change more than half of the result the shim asks about, in the captions'
    words."""
    return ("From cold, the shim asks about commits 1, 3, 6, 11 and "
            + (f"16 of a run in which each changes more than half, and about every {MAX_BACKOFF + 1}th after that"
               if ships else "20 of a run in which each changes more than half, and about every 17th after that"))


# How the app says a peerless-changes bulk callback arrived (BenchmarkRunner.BulkArrived), when it arrived as the
# shim's rule sends it. Nothing else is read: a full frame names why the rule sent one (a run from before the
# back-off says "(fallback)", a frame the shim no longer sends, and a full frame the rule did not send names no
# reason), and the line of a callback that failed its run goes on to say so, whichever kind of frame it was.
BULK_LINE = re.compile(r"bulk: (?P<kind>update-\d+) (?P<seq>\d+): (?P<changed>\d+) of (?P<size>\d+) documents changed "
                       r"in the callback; (?P<how>changes-only frame listing (?P<listed>\d+) changes"
                       r"|full frame \((?:backing off|too many changes to list)\))(?:; \d+ bytes)?$")


def frames_proof(run, run_text, rows, ships):
    """For a peerless-changes run: stops unless its run file shows which kind of frame every row measured. The app
    fails a run whose frames are not what its rows are for, but a failed or cut-short run's folder can be given here
    as well, and its full-frame rows would be pooled under this mode's name. The bulk callbacks are also replayed
    through this module's statement of the shims' rule, and each has to have arrived as the frame it gives. ships:
    whether the run is of Peerless as it ships, whose back-off has another maximum than the builds before. Notes on
    each bulk row which kind of frame it measured."""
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
    arrived, rule = {}, None
    for line in re.findall(r"^bulk: .*$", run_text, re.M):
        said = BULK_LINE.match(line)
        if not said:
            sys.exit(f"{run}: a 'bulk:' line that is neither a changes-only frame nor a full frame sent while "
                     f"backing off ({line}). A failed run has such lines, and so has one from before the back-off, "
                     "which measured another rule (or named these frames otherwise). Leave the run out.")
        callback = said.group("kind", "seq")
        if callback in arrived:
            sys.exit(f"{run}: two 'bulk:' lines for {' '.join(callback)}. Leave the run out.")
        # One listener's snapshots in order, every case's: the back-off carries from one case into the next. Each is
        # one commit from outside that changed documents where they are, after a first snapshot of them all.
        size, changed = int(said.group("size")), int(said.group("changed"))
        if rule is None:
            rule = ChangesBackoff(max_backoff=MAX_BACKOFF if ships else MAX_BACKOFF_BEFORE)
            rule.next(size, False, False, size, 0, size, size)
        due, how = rule.next(size, False, False, changed, 0, 0, changed), event_arrival(said.group("how"))
        # (A callback without its line leaves a gap that the check below names better.)
        if how != (due, changed if due == CHANGES else None) and len(arrived) + 1 == int(said.group("seq")):
            sys.exit(f"{run}: the bulk callback {' '.join(callback)} arrived as a {said.group('how')}, where the rule "
                     f"for changes-only frames gives '{ARRIVAL_NAMES[due]}' for a snapshot in which {changed} of "
                     f"{size} documents changed (or the run is of a build with another rule). Leave the run out.")
        arrived[callback] = "changes" if how[0] == CHANGES else "full"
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


def frame_bytes_proof(run, of_lines):
    """Stops unless each sample is of a frame as long as its run-file line says, or of none where the line names no
    length, as the binding's don't (of_lines: samples, each with that length or None). Samples of another run, or of
    full frames, can fit the lines in every other way, and the lines are what says which kind of frame a sample
    measured."""
    for row, sent in of_lines:
        if row["frame_bytes"] != ("" if sent is None else str(sent)):
            sys.exit(f"{run}: the {row['phase']} {row['size']} sample {row['kind']} {row['seq']} is of a frame of "
                     f"{row['frame_bytes'] or 'no'} bytes, where its run file says {'none' if sent is None else sent}, "
                     "so the run file and the samples are not of the same callbacks. Leave the run out.")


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
    lines = re.findall(r"^bulk: (update-\d+) (\d+): ", run_text, re.M)
    said = Counter(lines)
    sizes = {(kind, seq): int(sent) for kind, seq, sent in
             re.findall(r"^bulk: (update-\d+) (\d+): .*; (\d+) bytes$", run_text, re.M)}
    measured = Counter((row["kind"], row["seq"]) for row in rows
                       if row["phase"] == "bulk" and row["kind"].startswith("update-"))
    if said != measured:
        apart = sorted((said - measured) + (measured - said), key=lambda callback: (int(callback[1]), callback[0]))
        sys.exit(f"{run}: its run file has {sum(said.values())} 'bulk:' lines and its samples have "
                 f"{sum(measured.values())} bulk updates, which are not of the same callbacks ({', '.join(' '.join(c) for c in apart[:5])}"
                 f"{', …' if len(apart) > 5 else ''}). Leave the run out.")
    if [int(seq) for _, seq in lines] != list(range(1, len(lines) + 1)):
        sys.exit(f"{run}: its 'bulk:' lines are not one run's callbacks in order. Leave the run out.")
    frame_bytes_proof(run, [(row, sizes.get((row["kind"], row["seq"]))) for row in rows
                            if row["phase"] == "bulk" and row["kind"].startswith("update-")])
    repeated = int(asked.group(1))
    cases = Counter(kind for kind, _ in measured.elements())
    if cases != Counter({f"update-{changed}": repeated for changed in asked.group(2).split(" then ")}):
        sys.exit(f"{run}: its run file says it repeated each bulk case {repeated} times ({asked.group(0)}), but it has "
                 + (", ".join(f"{count} of {kind}" for kind, count in sorted(cases.items())) or "none")
                 + ". Leave the run out.")
    return repeated


def one_bulk_length(bulk_updates):
    """Stops unless the runs with a bulk phase all repeated its cases the same number of times (bulk_updates: the
    set of what bulk_proof returned for each). How often the bulk phase settles follows from how many times it repeats a
    case, and what a callback costs follows from how many came since the last settle: runs that repeated their cases
    a different number of times measured different things under one name."""
    if len(bulk_updates) > 1:
        sys.exit("The runs with a bulk phase repeated each case a different number of times (bulkUpdates: "
                 + ", ".join(sorted(str(n) for n in bulk_updates))
                 + "), so their bulk rows can't be pooled. Compare runs with one bulkUpdates value.")


# The shims' rule for changes-only frames, restated: what a shim does with each snapshot of one query listener's
# view. benchmarks/Shared/ChangesBackoff.cs is the apps' statement of it and says the rule in words; this one lets a
# comparison check a run file's frames without believing the app's own check, and replay a run's snapshots under
# another back-off maximum. Both are held to benchmarks/Shared/ChangesBackoff.vectors.txt.
# (MAX_BACKOFF is above, with the captions.)
MIN_NOT_RAISED_CAP = 32
SMALL_BASE = 32
MAX_STRUCTURAL_CHANGES = 1024
# What the rule does with a snapshot, in the vectors' words.
CHANGES, NOT_RAISED, FULL_BACKING_OFF, FULL_TOO_LONG, FULL, NOTHING = (
    "changes", "not-raised", "full-backing-off", "full-too-long", "full", "nothing")


def max_not_raised_changes(size):
    """The longest list sent in a frame the app is not shown, for a new result of this size."""
    return max(MIN_NOT_RAISED_CAP, size // 4)


def sizes_say_full(base_count, size):
    return (base_count == 0 or size == 0 or 2 * size < base_count or size > 2 * base_count
            or abs(size - base_count) > MAX_STRUCTURAL_CHANGES)


def large(changes, carried, structural, size):
    return changes + carried > size or (structural > MAX_STRUCTURAL_CHANGES and 4 * structural > size)


class ChangesBackoff:
    """One listener's encoder, as far as the rule goes. `metadata`: the app asked for metadata changes. `always`: the
    mode that never backs off. `max_backoff`: the most snapshots in a row sent in full without asking."""

    def __init__(self, metadata=False, always=False, max_backoff=MAX_BACKOFF):
        self.metadata, self.always, self.max_backoff = metadata, always, max_backoff
        self.base_valid, self.base_count = False, 0
        self.seen_first, self.prev_pending, self.prev_from_cache = False, False, False
        # The entries of the list built for the last snapshot, when it had pending writes; 0 when none was built.
        self.pending_listed = 0
        self.base_lost_to_back_off = False
        self.quiet = self.backoff = 0

    def _sent(self, size, quiet, backoff):
        self.base_count, self.base_valid = size, True
        self.quiet, self.backoff = quiet, backoff
        self.base_lost_to_back_off = False

    def next(self, size, pending, from_cache, changes, removed, structural, changed_without_metadata):
        """The listener's next snapshot: its result's size, whether it has pending writes and is from the cache,
        its change list with metadata changes (entries, removals, entries not replaced where they are) and how many
        entries its change list without metadata changes has. Answers what the shim does with it."""
        usable, self.base_valid = self.base_valid, False
        first, was_pending, was_from_cache = not self.seen_first, self.prev_pending, self.prev_from_cache
        listed_before, self.pending_listed = self.pending_listed, 0
        self.seen_first, self.prev_pending, self.prev_from_cache = True, pending, from_cache
        quiet, backoff = self.quiet, self.backoff

        settled = not pending and not was_pending
        shown = self.metadata or first or (settled and from_cache == was_from_cache)
        possible = usable and not sizes_say_full(self.base_count, size)
        if usable and self.base_count <= SMALL_BASE and size > 2 * self.base_count:
            quiet = backoff = 0
        backing_off = possible and self.quiet > 0
        if not possible or backing_off:
            if not shown and not (usable and size != self.base_count):
                if pending:
                    self.pending_listed = changed_without_metadata
                if changed_without_metadata == 0:
                    if settled:
                        self.base_valid = usable
                    elif backing_off:
                        self.base_lost_to_back_off = True
                    return NOTHING
            quiet_one = backing_off or self.base_lost_to_back_off
            if quiet_one:
                quiet = self.quiet - 1
            self._sent(size, quiet, backoff)
            return FULL_BACKING_OFF if quiet_one else FULL

        # After a write whose list was too long for a frame the app is not shown, whether the app is shown this
        # snapshot is settled by the list without metadata changes before the other is built. (The shim does this only
        # when the result is as long as the base. Another length means that list has an entry, which answers the same.)
        if not self.metadata and was_pending and listed_before > max_not_raised_changes(size):
            if changed_without_metadata == 0:
                return NOTHING
            shown = True
        if pending:
            self.pending_listed = changes
        if not shown and not (structural > 0 or (changes > 0 and (settled or changed_without_metadata > 0))):
            if changes == 0:
                self.base_valid = usable
                return NOTHING
            if changes > max_not_raised_changes(size):
                return NOTHING
            self._sent(size, quiet, backoff)
            return NOT_RAISED
        if not self.always:
            if large(changes, changes - removed, structural, size):
                backoff = 1 if self.backoff == 0 else min(2 * self.backoff, self.max_backoff)
            else:
                backoff = 0
            quiet = backoff
        self._sent(size, quiet, backoff)
        return CHANGES if structural <= MAX_STRUCTURAL_CHANGES else FULL_TOO_LONG


def rule_vectors(text):
    """Runs benchmarks/Shared/ChangesBackoff.vectors.txt (its text) through ChangesBackoff. Returns how many
    snapshots it checked and what went wrong, one line per wrong answer."""
    wrong, checked, name, rule = [], 0, None, None
    for number, line in enumerate(text.splitlines(), 1):
        line = line.strip()
        if not line or line.startswith("#"):
            continue
        if line.startswith("case "):
            name, rule = line[5:], None
        elif line.startswith("options "):
            words = line.split()[1:]
            rule = ChangesBackoff(metadata=words[0] == "metadata", always="always" in words,
                                  max_backoff=next((int(w[4:]) for w in words if w.startswith("max=")), MAX_BACKOFF))
        else:
            size, pending, cache, changes, removed, structural, changed, equals, due, quiet, backoff = line.split()
            got = rule.next(int(size), pending == "p", cache == "c", int(changes), int(removed), int(structural),
                            int(changed))
            checked += 1
            if (got, rule.quiet, rule.backoff) != (due, int(quiet), int(backoff)):
                wrong.append(f"line {number} ({name}): {line}: got {got} {rule.quiet} {rule.backoff}")
    return checked, wrong


# Which frames a mode's measured query listeners must have used, in the words of the run file's 'queryFrames:'
# lines: the ordinary binding has none, the Peerless modes named for a delivery are full frames asked for by name,
# and peerless-changes is whatever the public overloads choose, which has to be changes-only frames.
FRAMES_OF_MODE = {"peered": "binding", "peered-changes": "binding", "peerless": "full", "peerless-direct": "full",
                  "peerless-bytes": "full", "peerless-changes": "changes"}
# The 'queryFrames:' lines of the harnesses that listen as an app does: one line for all of a harness's listeners.
HARNESSES = ("lifecycle", "stress", "workload", "memoryStudy")
QUERY_FRAMES_LINE = re.compile(
    r"queryFrames: ([\w-]+): ([\w+-]+)"
    r"(?:; full (\d+), changes-only (\d+), not raised (\d+), skipped callbacks (\d+)|; frames not counted)?"
    r"(?:; (\d+) listeners)?$")
# What the captions say of peerless-changes: a run file with 'queryFrames:' lines is of Peerless as it ships, and
# one without is of the builds before, where the app asked for the frames itself.
SHIPS = (" peerless-changes is Peerless as it ships: a query listener gets the frames the public overloads choose, "
         "which the run files show were changes-only frames (their `queryFrames:` lines). A snapshot is sent as only "
         "its changed documents, and .NET applies them to the result it kept.")
RULE = (back_off(ships=True) + " A snapshot whose result or whose base is empty, or that is under half the size of "
        "the one before it, over twice its size or more than 1,024 documents apart from it, is sent in full without "
        "asking as well, and leaves that count where it was, except that a result of 32 documents or fewer that more "
        "than doubles forgets it.")
# The kinds of frame a row can hold (row["frame"]), and the words for them.
FRAME_KINDS = (("changes", "changes-only"), ("full", "full"))
# The words for a row whose run file does not say: in the summary of a failed run, the callback that failed it.
FRAME_NOT_SAID = "of a kind the run file does not say"


def kinds_apart(rows):
    """Rows apart by the kind of frame they measured, as (its words, its rows). One entry with no words when they are
    all of one kind: a median over two is the cost of neither."""
    apart = [(words, [row for row in rows if row.get("frame") == frame])
             for frame, words in (*FRAME_KINDS, (None, FRAME_NOT_SAID))]
    apart = [(words, of_kind) for words, of_kind in apart if of_kind]
    return apart if len(apart) > 1 else [("", rows)]


def query_frames(run, run_text, mode, rows):
    """Reads a run file's 'queryFrames:' lines: which frames each query listener really used, and how many frames
    of each kind it got. Stops when a measured listener used other frames than the run's mode says (the mode's rows
    would then be another mode's figures), or when a listener whose rows are compared has no line. Returns
    label -> (frames, full, changes-only, not raised, skipped callbacks, listeners), counts None where the line has
    none; empty for a run from before the lines were written, which says nothing either way."""
    said = {}
    for line in re.findall(r"^queryFrames: .*$", run_text, re.M):
        found = QUERY_FRAMES_LINE.match(line)
        if not found:
            sys.exit(f"{run}: a 'queryFrames:' line that can't be read ({line}). Leave the run out.")
        label, frames = found.group(1), found.group(2)
        if label in said:
            sys.exit(f"{run}: two 'queryFrames:' lines for {label}, where a run writes one, so the run file is not "
                     "of one run. Leave the run out.")
        said[label] = (frames, *(None if n is None else int(n) for n in found.groups()[2:]))
        if label in HARNESSES:
            continue
        if frames != FRAMES_OF_MODE[mode]:
            sys.exit(f"{run}: a {mode} run whose {label} listener used '{frames}' frames ({line}), where {mode} "
                     f"measures '{FRAMES_OF_MODE[mode]}'. Its rows are not this mode's. Leave the run out.")
        if frames != "binding" and (said[label][1] is None or said[label][3] != said[label][4]):
            sys.exit(f"{run}: the {label} listener's frames are not counted, or its frames the app was not shown "
                     f"are not its skipped callbacks ({line}). Leave the run out.")
    if said:
        for label in sorted({f"{row['phase']}-{row['size']}" for row in rows if row["phase"] != "document"}):
            if label not in said:
                sys.exit(f"{run}: no 'queryFrames:' line for {label}, whose rows are compared, so nothing shows "
                         "which frames its listener used. Leave the run out.")
    return said


def one_frames_format(with_lines):
    """Stops unless the peerless-changes runs all have 'queryFrames:' lines or all lack them (with_lines: the set of
    which). The ones without are of the builds before changes-only frames shipped, and the caption can only be of
    one of the two."""
    if len(with_lines) > 1:
        sys.exit("Some of the peerless-changes runs have 'queryFrames:' lines in their run files and some have "
                 "none: the ones without are of builds from before changes-only frames were what an app gets, and "
                 "the two can't be pooled. Compare them apart.")


# The opt-in pattern phases (benchmarks/Shared/PatternPhases.cs), in the order their rows come.
PATTERN_PHASES = ["local", "local-metadata", "churn", "network", "network-metadata", "limit"]
# How an 'event:' line says a snapshot of the view reached the measured listener, and the word used for it here:
# the rule's word for a listener with changes-only frames, and whether the SDK called it for any other.
CALLBACK, NO_CALLBACK = "callback", "no callback"
EVENT_HOW = [(r"changes-only frame listing (\d+) changes", CHANGES),
             (r"changes-only frame, not raised, listing (\d+) changes", NOT_RAISED),
             (r"full frame \(backing off\)", FULL_BACKING_OFF),
             (r"full frame \(too many changes to list\)", FULL_TOO_LONG),
             (r"full frame", FULL), (r"nothing sent", NOTHING), (r"callback", CALLBACK), (r"no callback", NO_CALLBACK)]
EVENT_LINE = re.compile(
    r"event: ([\w-]+) (\d+) (\d+) ([\w-]+): size (\d+), (pending|settled), (cache|server); "
    r"list (\d+) \((\d+) removed, (\d+) structural\), (\d+) without metadata changes; (.+?)(?:; (\d+) bytes)?$")
STEP_LINE = re.compile(r"step: ([\w-]+) (\d+) ([\w-]+) (\d+): events (\d+)-(\d+); "
                       r"callback-thread CPU (-?[\d.]+) ms without the harness's ([\d.]+) ms$")
# In the tables' words.
ARRIVAL_NAMES = {CHANGES: "changes-only frame", NOT_RAISED: "changes-only frame, not raised",
                 FULL_BACKING_OFF: "full frame, backing off", FULL_TOO_LONG: "full frame, too many changes to list",
                 FULL: "full frame", NOTHING: "nothing sent", CALLBACK: "callback", NO_CALLBACK: "no callback"}


def event_arrival(how):
    """How a snapshot reached the measured listener by the words of its 'event:' or 'bulk:' line, as (the word for it
    here, the changes the frame listed or None). None when they are not the words of a snapshot that passed the run's
    check."""
    for pattern, word in EVENT_HOW:
        said = re.fullmatch(pattern, how)
        if said:
            return word, int(said.group(1)) if said.groups() else None
    return None


def frames_told(mode, run_text, rows):
    """For the summary of one run: gives each bulk and pattern row the kind of frame its callback arrived as
    (row["frame"], as frames_proof and pattern_proof do), from the run file's 'bulk:' and 'event:' lines, and returns
    whether it did. It checks nothing, so a failed run can be summarized too; a row whose line can't be read is left
    without. Only a peerless-changes run has both kinds of frame, and one from before the 'queryFrames:' lines keeps
    the summary it was published with."""
    if mode != "peerless-changes" or not re.search(r"^queryFrames: ", run_text, re.M):
        return False
    told = {}
    for line in re.findall(r"^bulk: .*$", run_text, re.M):
        if said := BULK_LINE.match(line):
            told[("bulk", *said.group("kind", "seq"))] = "full" if said.group("listed") is None else "changes"
    for line in re.findall(r"^event: .*$", run_text, re.M):
        if (found := EVENT_LINE.match(line)) and (how := event_arrival(found.group(12))):
            told[found.group(1, 2, 3)] = "changes" if how[0] in (CHANGES, NOT_RAISED) else "full"
    named = False
    for row in rows:
        # A bulk phase's initial snapshot has no line, and is always a full frame.
        if row["phase"] in PATTERN_PHASES or row["phase"] == "bulk" and row["kind"].startswith("update-"):
            key = "kind" if row["phase"] == "bulk" else "size"
            row["frame"] = told.get((row["phase"], row[key], row["seq"]))
            named = True
    return named


def patterns_said(run, run_text):
    """A run's 'patterns:' line, as pattern -> what the run did under that name."""
    said = re.findall(r"^patterns: (.*)$", run_text, re.M)
    if len(said) != 1:
        sys.exit(f"{run}: a run with pattern rows and {len(said)} 'patterns:' lines in its run file, where a run "
                 "writes one. Leave the run out.")
    return dict(part.split(": ", 1) for part in said[0].split("; "))


def pattern_proof(run, run_text, mode, rows, frames):
    """For a run with pattern rows (rows: those rows; frames: what query_frames returned): stops unless its run
    file shows, snapshot by snapshot, what the view gave and how the measured listener got it, the samples are of
    those snapshots, and, for a listener with changes-only frames, each arrived as this module's statement of the
    shims' rule sends it. The app checks the same against its own statement of the rule and fails the run; this
    does not take its word. Gives each row its event (row["event"]: the kind of the snapshot it is of, which a
    frame the app was not shown has no other record of), how it arrived (row["arrival"]) and, for a listener with
    changes-only frames, which kind of frame that was (row["frame"], as a bulk row's). Returns the run's events and
    steps, in file order, as dictionaries."""
    outcomes = re.findall(r"^outcome: (.*)$", run_text, re.M)
    if outcomes != ["completed"]:
        sys.exit(f"{run}: a run with pattern rows whose run file does not say 'outcome: completed' "
                 f"({', '.join('outcome: ' + ended for ended in outcomes) if outcomes else 'no outcome line'}). "
                 "A callback's sample is written before the callback is checked, so the samples of a failed or "
                 "cut-short run can include the callback that failed it. Leave the run out.")
    asked = patterns_said(run, run_text)
    events, by_case = [], {}
    for line in re.findall(r"^event: .*$", run_text, re.M):
        found = EVENT_LINE.match(line)
        how = found and event_arrival(found.group(12))
        if not how:
            sys.exit(f"{run}: an 'event:' line that is not a snapshot the run's check passed ({line}). A failed run "
                     "has such lines. Leave the run out.")
        event = dict(phase=found.group(1), size=int(found.group(2)), seq=int(found.group(3)), kind=found.group(4),
                     view=(int(found.group(5)), found.group(6) == "pending", found.group(7) == "cache",
                           int(found.group(8)), int(found.group(9)), int(found.group(10)), int(found.group(11))),
                     arrival=how[0], listed=how[1],
                     bytes=int(found.group(13)) if found.group(13) else None, rows=[])
        case = by_case.setdefault((event["phase"], event["size"]), [])
        if event["phase"] not in asked or event["seq"] != len(case):
            sys.exit(f"{run}: its 'event:' lines are not one run's snapshots in order ({line}). Leave the run out.")
        case.append(event)
        events.append(event)

    for (phase, size), case in by_case.items():
        label = f"{phase}-{size}"
        if label not in frames:
            sys.exit(f"{run}: no 'queryFrames:' line for {label}, so nothing shows which frames its listener used. "
                     "Leave the run out.")
        used = frames[label][0]
        metadata = phase.endswith("-metadata")
        rule = ChangesBackoff(metadata=metadata) if used == "changes" else None
        for event in case:
            if rule:
                due = rule.next(*event["view"])
            else:
                due = CALLBACK if metadata or event["seq"] == 0 or event["view"][6] > 0 else NO_CALLBACK
            if event["arrival"] != due or event["listed"] not in (None, event["view"][3]):
                sys.exit(f"{run}: snapshot {event['seq']} of {label} ({event['kind']}) reached the listener as "
                         f"'{ARRIVAL_NAMES[event['arrival']]}'"
                         + (f" listing {event['listed']} changes" if event["listed"] is not None else "")
                         + f", where {'the rule for changes-only frames' if rule else 'the SDK'} gives "
                         f"'{ARRIVAL_NAMES[due]}' for a snapshot whose list has {event['view'][3]}. Leave the run out.")
        if used != "binding":
            sent = [event["arrival"] for event in case]
            counted = (sum(1 for how in sent if how in (FULL, FULL_BACKING_OFF, FULL_TOO_LONG, CALLBACK)),
                       sent.count(CHANGES), sent.count(NOT_RAISED), sent.count(NOT_RAISED))
            if frames[label][1:5] != counted:
                sys.exit(f"{run}: the {label} listener counted full {frames[label][1]}, changes-only "
                         f"{frames[label][2]}, not raised {frames[label][3]} frames and {frames[label][4]} skipped "
                         f"callbacks, but its 'event:' lines are of {counted[0]}, {counted[1]}, {counted[2]} and "
                         f"{counted[3]}. Leave the run out.")

    for row in rows:
        case = by_case.get((row["phase"], int(row["size"])), [])
        seq = int(row["seq"])
        event = case[seq] if 0 <= seq < len(case) else None
        if (event is None or event["rows"] or event["arrival"] in (NOTHING, NO_CALLBACK)
                or row["kind"] != ("not-raised" if event["arrival"] == NOT_RAISED else event["kind"])):
            sys.exit(f"{run}: the {row['phase']} {row['size']} sample {row['kind']} {row['seq']} is not of a "
                     "snapshot its run file says reached the listener that way, so the run file and the samples "
                     "are not of the same callbacks. Leave the run out.")
        frame_bytes_proof(run, [(row, event["bytes"])])
        event["rows"].append(row)
        row["event"], row["arrival"] = event["kind"], event["arrival"]
        if frames[f"{row['phase']}-{row['size']}"][0] == "changes":
            row["frame"] = "changes" if event["arrival"] in (CHANGES, NOT_RAISED) else "full"
    missing = [event for event in events if not event["rows"] and event["arrival"] not in (NOTHING, NO_CALLBACK)]
    if missing:
        sys.exit(f"{run}: 'event:' lines with no sample ("
                 + ", ".join(f"{e['phase']} {e['size']} {e['seq']}" for e in missing[:5])
                 + "), so the run file and the samples are not of the same callbacks. Leave the run out.")

    steps, covered = [], {}
    for line in re.findall(r"^step: .*$", run_text, re.M):
        found = STEP_LINE.match(line)
        step = found and dict(phase=found.group(1), size=int(found.group(2)), name=found.group(3),
                              number=int(found.group(4)), first=int(found.group(5)), last=int(found.group(6)),
                              cpu_ms=float(found.group(7)))
        case = by_case.get((step["phase"], step["size"]), []) if step else []
        # Each step's snapshots follow the step before's, from the first after the initial one.
        if not step or step["first"] != covered.get((step["phase"], step["size"]), 0) + 1 or not (
                step["first"] <= step["last"] < len(case)):
            sys.exit(f"{run}: a 'step:' line that is not the next step of its phase ({line}). Leave the run out.")
        covered[(step["phase"], step["size"])] = step["last"]
        step["events"] = case[step["first"]:step["last"] + 1]
        steps.append(step)
    for key, case in by_case.items():
        if covered.get(key, 0) != len(case) - 1:
            sys.exit(f"{run}: the 'step:' lines of {key[0]} {key[1]} do not cover its {len(case)} snapshots. "
                     "Leave the run out.")
    return asked, events, steps
