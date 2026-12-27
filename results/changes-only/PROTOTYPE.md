# Changes-only frames: a prototype for Android

Date: 2026-12-25. Pixel 9 Pro XL (Android 17, API 37) and an Android emulator (API 36, arm64, on a Mac), Release
NativeAOT on .NET 11, two runs per mode on each, modes alternated. Tables:
[Pixel](android/COMPARISON-prototype-pixel.md), [emulator](android/COMPARISON-prototype.md),
[first version, emulator](android/COMPARISON-threshold.md).

[The changes-only comparison](FINDINGS.md) found that an ordinary listener reading only `DocumentChanges` beats
Peerless when one document of a large result changes, because Peerless encodes and decodes the whole result for
every snapshot. This prototype removes that cost. The Android shim sends a query snapshot as only its changed
documents, and .NET applies them to the result it kept, so the app still receives a complete
`FirestoreQuerySnapshot`. It is internal and off by default; no public API changed.

## Result

**For a one-document change to 1,000 documents the prototype took 0.94 ms on the Pixel, against 47.6 ms for Peerless
today and 2.61 ms for the ordinary listener reading only changes (emulator: 0.09, 10.2 and 0.26 ms). In these runs
a commit that changed most of the result cost 6 to 7% more on average than with Peerless today; from a cold start
it costs more (see [What it costs](#what-it-costs)).**

Median wall time per callback in ms, on the Pixel (`peerless-changes` is the prototype):

| | Changes-only ordinary listener | Peerless today | Prototype |
|---|---:|---:|---:|
| 10 documents, update of one | 2.51 | 1.36 | **0.62** |
| 100 documents, update of one | 2.73 | 9.86 | **0.83** |
| 500 documents, update of one | 2.41 | 24.0 | **0.69** |
| 1,000 documents, update of one | 2.61 | 47.6 | **0.94** |
| 1,000 documents, initial | 1,137 | **41.9** | 49.1 |
| 1 document listener, update | 3.43 | 0.46 | 0.51 |

On the emulator:

| | Changes-only ordinary listener | Peerless today | Prototype |
|---|---:|---:|---:|
| 10 documents, update of one | 0.37 | 0.21 | **0.11** |
| 100 documents, update of one | 0.33 | 1.02 | **0.10** |
| 500 documents, update of one | 0.26 | 3.69 | **0.10** |
| 1,000 documents, update of one | 0.26 | 10.2 | **0.09** |
| 1,000 documents, initial | 436 | **10.5** | 11.4 |
| 1 document listener, update | 0.39 | 0.07 | 0.07 |

*Update* rows leave out the update straight after each forced collection. Initial rows are medians of two samples
per mode.

- **The prototype's cost barely grows with the result.** On the Pixel a one-document update took a median of
  0.62 ms at 10 documents and 0.94 ms at 1,000 (its .NET part 0.13 and 0.26 ms), where Peerless today goes from 1.4
  to 47.6 ms. On the emulator it stayed at 0.1 ms.
- **Allocation.** A one-document update of 1,000 allocates 13 KB of managed memory, against 3,449 KB for Peerless
  today and 37 KB for the ordinary listener, on both. It grows by 8 bytes per kept document (5 KB at 10 documents).
  Documents that did not change are the same objects as in the previous snapshot.
- **No collection ran inside a one-document update callback** at any size. Peerless today runs a median of one per
  update at 1,000 documents.
- **First loads do the same work as today, plus keeping the result.** The first snapshot is always a full frame.
  At 1,000 documents they measured slower in three of the four pairs of medians (Pixel: 49.1 against 41.9 ms, and
  42.1 against 42.8 ms for the bulk phase's load; emulator: 11.4 against 10.5 ms, and 10.6 against 9.7 ms). At
  smaller sizes on the Pixel it went both ways (100 documents: 10.5 against 5.7 ms; 500: 22.0 against 26.8 ms).
  Each median is of two loads and the Pixel's ranges at 1,000 overlap (39.7 to 53.6 ms against 37.2 to 48.4 ms), so
  these runs cannot say whether a first load costs more.
- **Single-document listeners** run the same code in both modes. The prototype's updates still measured about 10%
  slower (Pixel 0.51 against 0.46 ms, emulator 0.074 against 0.068 ms), in all four pairs of runs. The prototype
  always ran after Peerless today, and two runs per mode cannot say whether the difference is real.
- **JNI references** per listener are the same as for Peerless today (3 over the settled count in both modes). The
  prototype's process holds two more throughout, already before the first measured listener is registered; where
  they come from was not traced.

## Many documents changing at once

One commit changed 250, 750 or all 1,000 of the 1,000 documents, 20 times each on one listener. Mean wall time per
commit in ms, over 40 callbacks per case, on the Pixel:

| Changed per commit | Changes-only ordinary listener | Peerless today | Prototype | Prototype ÷ today |
|---:|---:|---:|---:|---:|
| 250 | 353 | 46.7 | 30.4 | 0.65× |
| 750 | 1,334 | 50.3 | 53.5 | 1.06× |
| 1,000 | 1,975 | 52.6 | 56.3 | 1.07× |

On the emulator:

| Changed per commit | Changes-only ordinary listener | Peerless today | Prototype | Prototype ÷ today |
|---:|---:|---:|---:|---:|
| 250 | 120 | 9.95 | 5.52 | 0.55× |
| 750 | 661 | 10.5 | 11.2 | 1.06× |
| 1,000 | 970 | 10.9 | 11.6 | 1.06× |

- **The ordinary changes-only listener loses its lead quickly.** On the Pixel it cost about 1.4 ms per changed
  document at 250 changed and about 2 ms at 1,000 (emulator: about 0.5 and 1 ms). Extrapolating from the 250 case,
  Peerless today is ahead once roughly 30 of 1,000 documents change together on the Pixel and roughly 20 on the
  emulator; no case between 1 and 250 was run.
- **Asking the SDK what changed is the expensive part.** On the emulator `getDocumentChanges()` cost about 9 to 10 µs
  per change, about as much as encoding and decoding that document. A snapshot the shim asks about therefore costs
  more than a full frame once more than about half of the result changed (15.2 ms at 750 changed, 20.5 ms at 1,000,
  against 10.6 to 12.1 ms for a full frame).
- **The Pixel is consistent with that, and cannot place it closely.** A changes-only frame took a median of
  29.3 ms at 250 changed, 70.1 ms at 750 and 88.5 ms at 1,000, against 49.1 to 57.3 ms for a full frame sent while
  backing off (callbacks straight after a forced collection left out). A straight line through those three medians
  meets a full frame's cost between about 500 and 600 changed; comparing only callbacks with no collection inside
  puts it nearer 400 to 480. The back-off's rule is half of the result. The medians at 750 and 1,000 are of 4 and 2
  callbacks; the other 6 changes-only frames at 750 came straight after a forced collection and took a median of
  65.3 ms.
- **So the shim backs off.** After a snapshot whose change list was large (for documents changed in place, more
  than half of the result), it sends the next snapshot in full without asking, then the next 2, 4, 8 and 16 each
  time that happens again. The first list it asks for that is not large ends the back-off. With 20 commits per
  case the shim asked about 10 of the 40 commits that changed 750 documents and 2 of the 40 that changed 1,000, on
  both.

The first version had a fixed rule instead: ask every time, and send a full frame when more than three quarters
changed. It paid for the list and the full frame together, and on the emulator took 15.7 ms at 750 changed and
20.9 ms at 1,000, against 11.4 and 11.8 ms for Peerless today (medians). It was not run on the Pixel. Its
[table](android/COMPARISON-threshold.md) was generated by the comparison script as it was then; the current script
refuses those runs' `bulk:` lines.

## What it costs

- **Memory.** A listener in this mode keeps its last result alive until it stops, whether or not the app does.
- **A tail after a burst.** A snapshot sent while backing off is sent in full whatever it holds. After a run of
  large changes, up to 16 later snapshots are full frames, however small and however much later. After one large
  change on its own, one is.
- **Worse than today in some patterns.** These are computed from the measured costs, not measured: about 1.26×
  today's cost over the first 20 wholesale changes from a cold start (emulator costs; about 1.2× with the Pixel's),
  and about 2× for a result that repeatedly fills and empties with a small change in between, because the small
  change ends the back-off each time. The bulk cases above are not cold: the back-off carries from the 750 case
  into the 1,000 case.
- **An app that writes into its own large query** gets full frames around each write: a snapshot with pending
  writes, and the one after it, are never sent as changes.
- **A result of one document** is mostly sent in full, since any change to it is more than half. That costs nothing
  at that size, but the back-off stays if the result then grows.
- **At most 1,024 changes per frame.** A longer list is sent as a full frame after the list has been paid for.
- **Applying changes is quadratic in the worst case** (each move shifts the list). Moves, additions and removals
  were tested for correctness but not timed; the bulk cases only change documents in place.

## How it is checked

- **Unit tests.** 83 shim tests and 417 core tests pass. They include the frame format against a golden fixture,
  15 ways a decoder rejects a bad frame without changing its state, and the back-off sequence.
- **On the emulator only, against the ordinary binding.** The compatibility suite runs a second time with every query
  listener in changes mode, and each rebuilt snapshot must equal the binding's snapshot for the same event. Four
  more cases cover metadata-only changes, an ordered and limited query whose documents enter, leave and move, and
  local writes racing outside ones; a fifth fails unless changes-only frames were really decoded. Both passes are
  green: 5 + 1 cases in full mode and 10 + 2 in changes mode. Removing the decoder's metadata rewrap is caught.
- **In every benchmark run, on the Pixel and the emulator.** A full-frame listener and a changes-mode listener
  watch the same query, and their snapshots must be equal after each change. Each timed one-document update must
  arrive as exactly one changes-only frame, and the rebuilt result is checked after it. In the bulk cases each
  commit must arrive as the kind of frame a separate statement of the back-off rule predicts.
- **Review.** Each stage (design, implementation, device tests, benchmark, back-off) went to independent
  adversarial reviewers. None found a way for a wrong snapshot to reach an app.

## What this does not show

- **More than one phone.** One Pixel, two runs per mode, on one day. The Mac serving the Firestore emulator was
  loaded throughout (1-minute load 6 to 22 during the first set of runs, 22 to 290 during the second). Callback
  time is spent on the phone and the two sets' bulk means are within 10% of each other, but the second set was the
  slower in 8 of 9 cases (prototype ÷ today 1.05 and 1.06 in the first set, 1.08 in the second), so an effect of a
  few percent from load or heat is not ruled out. The Pixel's thermal status was 0 when read by hand after the last
  run; the run files do not record it.
- **Where between 250 and 750 the break-even lies on the Pixel.** No case between them was run, and the estimate
  above rests on few callbacks.
- **The compatibility suite on a phone.** It ran on the emulator. On the Pixel the checks are the ones built into
  each benchmark run.
- **iOS and macOS.** Only the Android shim sends these frames.
- **Listeners that include metadata changes** were tested for correctness, not timed. With them, one delete in a
  limited query rewraps every kept document twice.
- **Other value shapes**, and results larger than 1,000 documents.
- **Whether an outside change can overtake the echo of a local write** in production. On the emulator it never
  did (20 of 20 rounds), and the shim sends full frames around local writes either way.

## Reproduction

To measure it again, run each mode into a new folder and compare those runs. Without `RESULTS_DIR` the launcher
writes under `results/android`, where the commands for the archived tables below do not look.

```bash
firebase emulators:start --only firestore --project demo-peerless
export RESULTS_DIR="$(mktemp -d)"
for mode in peerless-changes peerless-direct peered-changes; do
  scripts/run-android-benchmark.sh emulator-5650 $mode --ei bulkUpdates 20   # a phone: ALLOW_DEVICE=1 and its adb serial
done
scripts/compare-android.py "$RESULTS_DIR/COMPARISON.md" "$RESULTS_DIR"/*
python3 scripts/test-compatibility.py android emulator-5650   # both passes; stop the emulator above first
```

The archived tables come from the published runs, which `scripts/fetch-benchmark-runs.sh` puts under `results/`
(see [results/README.md](../README.md)). These commands write the tables again from those runs, and read no new one:

```bash
scripts/compare-android.py results/changes-only/android/COMPARISON-prototype.md results/changes-only/android/*-backoff-r*
scripts/compare-android.py results/changes-only/android/COMPARISON-prototype-pixel.md results/changes-only/android/*-backoff-pixel-r*
```

The format is in [docs/wire-format.md](../../docs/wire-format.md) (version 1.1). The run files name commit
2aa3435: the apps were built from that commit plus this change, uncommitted at the time.
