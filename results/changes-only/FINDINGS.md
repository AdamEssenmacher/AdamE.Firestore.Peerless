# An ordinary listener that reads only `DocumentChanges`, against Peerless

Status: this measured a build from before changes-only frames became the default for query listeners. "Peerless" here
means full frames throughout. [What the default costs now](FINDINGS-default.md) has been measured on the same phones.
[The wire format](../../docs/wire-format.md#version-11-changes-only-frames) has both kinds.

Date: 2026-12-25. Pixel 9 Pro XL (Android 17, API 37) and iPhone SE 2nd gen (iOS 27.2.1), Release NativeAOT on
.NET 11, two passing runs per mode per phone, modes alternated. The same plan also ran on an Android emulator and an
iOS simulator. Tables: [Pixel](android/COMPARISON-devices.md), [iPhone](ios/COMPARISON-devices.md),
[emulator](android/COMPARISON.md), [simulator](ios/COMPARISON.md).

Every earlier comparison measured Peerless against an ordinary listener that converts every document of every
snapshot (`peered`). The new `peered-changes` mode is the ordinary binding as a careful app uses it: it converts only
the documents in `QuerySnapshot.DocumentChanges` and applies them, by the SDK's indexes, to a list it keeps.

## Result

**When one document of a larger result changes, the changes-only listener does far less work than Peerless. Peerless
is ahead for first loads, results of about ten documents, and single-document listeners.**

Median wall time per callback in ms, on the phones. Each update changes one document.

| | Pixel: full conversion | Pixel: changes only | Pixel: Peerless | iPhone: full conversion | iPhone: changes only | iPhone: Peerless |
|---|---:|---:|---:|---:|---:|---:|
| 1 document listener, update | 3.58 | 3.30 | **0.46** | 4.96 | 4.49 | **0.36** |
| 10 documents, update | 15.4 | 3.16 | **1.56** | 19.7 | 5.20 | **1.41** |
| 100 documents, update | 137 | **2.67** | 7.82 | 151 | **3.48** | 4.96 |
| 500 documents, update | 543 | **2.25** | 25.3 | 757 | **1.69** | 11.4 |
| 1,000 documents, update | 1,292 | **2.89** | 43.7 | 1,516 | **1.72** | 25.6 |
| 1,000 documents, initial | 1,107 | 1,137 | **46.0** | 1,492 | 1,531 | **22.5** |

*Update* rows leave out the update straight after each forced collection, as the other comparisons do. Initial rows
are medians of two samples per mode.

- **The cause is how each scales.** A changes-only update costs one document's conversion whatever the result size
  (2.3–3.2 ms on the Pixel and 1.7–5.2 ms on the iPhone, about what one update costs these phones' ordinary
  single-document listener). Peerless
  encodes and decodes the whole result on every update, so its cost grows with the result.
- **The crossover is between 10 and 100 documents on both phones** for a one-document change. It wasn't located more
  closely than that.
- **Managed allocation follows the same pattern.** At 1,000 documents an update allocates 3,449 KiB with Peerless,
  against 37 KiB (Pixel) and 217 KiB (iPhone) for changes only.
- **Peers still favour Peerless.** A changes-only update creates about 51 `NSObject` peers on the iPhone and adds
  about 36 JNI global references on the Pixel; Peerless adds none. Those references stay until a collection, so
  they add up from one update to the next: the benchmark forces a collection after every fifth update, and between
  two of them the peak stood 75 to 186 above the count just after the last one (median 130). During updates at
  1,000 documents the changes-only listener's absolute JNI count had a median peak of 4,238 and reached 4,296
  before the next forced collection (Peerless: 83), mostly references the first load left behind.
- **First loads are unchanged.** The first snapshot lists every document as added, so `peered-changes` does the same
  work as `peered` there, and Peerless is 24–68× faster than either.
- **Collections.** A changes-only update ran no GC inside the callback at any size. Peerless ran a median of one per
  update at 1,000 documents.

Write-to-converted latency was closer than callback time (1,000 documents, median: Pixel 214 ms changes-only and
267 ms Peerless; iPhone 96 ms and 123 ms), because most of it is outside the callback. The Mac that served the
Firestore emulator was loaded (1-minute load 13–190 during the phone runs), so these latencies rank nothing.

## What this does not show

- **Many documents changing at once.** Every update here changes one document. A changes-only listener's cost grows
  with the number changed, so Peerless should win again once enough of a large result changes together. Where that
  happens wasn't located. In later runs on the Pixel, with 250 of 1,000 documents changed in one commit, the
  changes-only listener took a mean of 353 ms per callback against 47 ms for Peerless (Android emulator: 120 ms
  against 10 ms; see the [prototype](PROTOTYPE.md)). No case between 1 and 250 was run.
- **Other value shapes.** Same 16-field documents as every other benchmark here.
- **More than one phone of each kind**, temperature or battery state. The Pixel reported thermal status 0 before and
  after its runs.
- **What a user sees.** These are conversion times, before any rendering.

## A prototype that closes the gap

An internal, off-by-default [prototype](PROTOTYPE.md) has the Android shim send only the changed documents. In
later runs on the Pixel it took 0.94 ms for a one-document change to 1,000 documents, against 47.6 ms for Peerless
today and 2.61 ms for the changes-only listener (Android emulator: 0.09, 10.2 and 0.26 ms). It was then ported to
iOS, where it has been run on a simulator but not on an iPhone: 0.08 ms on the simulator, against 11.7 ms for
Peerless today and 0.96 ms for the changes-only listener. One way for it to keep an out-of-date number is known and
not closed; it is wider on iOS than on Android (see the prototype's write-up).

## How the mode is checked

`peered-changes` runs first verify the list they build: a query ordered by `version` descending and limited to five
of ten documents is updated so that documents enter, leave, move and change in place, and after every snapshot the
list must equal a full conversion of that snapshot, order included. A run that never saw a removal, a move and an
in-place replacement fails. All eight `peered-changes` runs reported
`same as a full conversion (4 snapshots; 6 added, 1 removed, 1 moved, 1 replaced)`.

The change's kind is taken from its indexes (no old index: added; no new index: removed), so the Java `Type` enum is
never read. In a document-listener phase there are no `DocumentChanges`, so `peered-changes` does what `peered` does.

## A failed Pixel run

The first Pixel run (`peered`, [20261225-011835](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/tree/benchmark-runs/results/changes-only/android/20261225-011835-peered-device-r1)) failed before measuring
anything: the dispose-race check threw `TimeoutException` (60 s without the frames it waits for). `verify` had
passed. That check exercises Peerless's own listener in every mode, so it is not specific to `peered` or to the new
mode. The host's 1-minute load went from 35 to 107 during the run. Its `pending/` files are kept, and its logcat is
kept locally (not committed). The six runs after it, and a repeat of the failed one (`-r3`), passed the check. This
matches the two unexplained Pixel timeouts in
[#72](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/72); its cause was not found here either. A later
run that failed the same way was traced to
[a backlog in the Firestore emulator](FINDINGS-default.md#what-the-dispose-race-timeout-was) that the check itself caused.

## Reproduction

To measure it again, run each mode into a new folder and compare those runs. Without `RESULTS_DIR` the launchers
write under `results/android` and `results/ios`, where the commands for the archived tables below do not look.

```bash
firebase emulators:start --only firestore --project demo-peerless
export RESULTS_DIR="$(mktemp -d)"
for mode in peered peered-changes peerless-direct; do
  ALLOW_DEVICE=1 scripts/run-android-benchmark.sh <adb-serial> $mode
done
scripts/compare-android.py "$RESULTS_DIR/COMPARISON.md" "$RESULTS_DIR"/*
```

For the iPhone, start the emulator with `--config firebase.lan.json`, run
`scripts/run-ios-device-benchmark.sh <udid> <mode>` for each mode with `RESULTS_DIR` set the same way (see that script
for signing), then `scripts/compare-ios.py "$RESULTS_DIR/COMPARISON.md" "$RESULTS_DIR"/*`.

The archived tables come from the published runs, which `scripts/fetch-benchmark-runs.sh` puts under `results/`
(see [results/README.md](../README.md)). These commands write the tables again from those runs, and read no new one:

```bash
scripts/compare-android.py results/changes-only/android/COMPARISON-devices.md results/changes-only/android/*-device-r*
scripts/compare-ios.py results/changes-only/ios/COMPARISON-devices.md results/changes-only/ios/*-device-r*
```

The run files name commit 2aa3435, the parent of the change that adds this mode: the apps were built from that
commit plus this change, uncommitted at the time.
