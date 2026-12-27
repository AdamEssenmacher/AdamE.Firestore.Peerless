# Changes-only frames as the default, on two phones

Date: 2026-12-26. Pixel 9 Pro XL (Android 17, API 37) and iPhone SE 2nd gen (iOS 27.2.1), Release NativeAOT on .NET 11,
all apps built from commit ec769ab. Tables: [Pixel](android/COMPARISON-default-devices.md) and
[iPhone](ios/COMPARISON-default-devices.md) with three passing runs per mode, and up to 10,000 documents on the
[Pixel](android/COMPARISON-sizes-devices.md) and the [iPhone](ios/COMPARISON-sizes-devices.md) with two, except for the
binding on the Pixel, whose [four runs all failed at 10,000](#10000-documents-with-the-binding-on-the-pixel).

Three ways to listen to the same query are compared:

- **Ordinary binding** (`peered-changes`): reads only `QuerySnapshot.DocumentChanges` and applies them to a list it keeps.
- **Full frames** (`peerless-direct` on Android, `peerless` on iOS): Peerless sending the whole result every time, as it
  did before.
- **Peerless** (`peerless-changes`): the default now. Its native part, the shim, usually asks Firestore which documents
  changed and sends .NET only those. Otherwise it sends the whole result. The
  [wire format](../../docs/wire-format.md#version-11-changes-only-frames) says when it does which.

Times are medians on the callback thread, in ms, unless a table says otherwise. *Update* rows leave out the update
straight after each forced collection, as the other comparisons do. Every document has the same 16 fields.

## Result

**When one document changes, Peerless now costs less than the ordinary binding at every size where both were measured:
10 to 5,000 documents on the Pixel and 10 to 10,000 on the iPhone. Its cost hardly grows with the result.** The
exception is the first few updates after most of a result changed, which
[go in full](#many-documents-changing-at-once).

One document changed on the server:

| Documents in the result | Pixel: binding | Pixel: full frames | Pixel: Peerless | iPhone: binding | iPhone: full frames | iPhone: Peerless |
|---:|---:|---:|---:|---:|---:|---:|
| 10 | 2.92 | 1.64 | **0.66** | 4.93 | 1.31 | **0.48** |
| 100 | 3.35 | 11.8 | **1.02** | 3.55 | 4.29 | **0.16** |
| 500 | 2.43 | 26.6 | **0.69** | 1.70 | 11.5 | **0.10** |
| 1,000 | 3.09 | 44.7 | **0.72** | 1.71 | 25.7 | **0.12** |
| 5,000 | 4.93 | 136 | **1.20** | 2.28 | 130 | **0.14** |
| 10,000 | not finished | 308 | **1.41** | 2.91 | 274 | **0.15** |

The rows up to 1,000 come from the default runs and the last two from the size runs. The Pixel's figures vary more from
one set of runs to the other than the iPhone's: at 1,000 documents Peerless took 0.72 ms in the default runs and 1.47 ms
in the size runs, and the binding 3.09 and 4.13 ms.

- **Allocation.** An update of one document in 1,000 allocates 13 KiB of managed memory, against 3,449 KiB with full
  frames and 37 KiB (Pixel) or 217 KiB (iPhone) with the binding. At 10,000 documents it is 83 KiB: 8 bytes for each
  document of the result, plus the changed one.
- **Peers.** Peerless creates none for an update. With 1,000 documents the binding creates about 51 `NSObject` peers on
  the iPhone (82 with 10,000) and adds about 37 JNI global references on the Pixel.
- **Collections.** The median update ran none inside the callback at any size. With full frames it ran 1 at 1,000
  documents and 7 at 10,000.
- **First loads are full frames, as before**, and cost what they did: 1,000 documents took 49.9 ms on the Pixel and
  23.0 ms on the iPhone, against 1,164 and 1,524 ms for the binding.
- **Document listeners** always use full frames. An update took 0.51 ms on the Pixel and 0.36 ms on the iPhone, against
  3.81 and 4.53 ms.

## Writes by the app itself

A local write reaches a listener twice: with pending writes, and again when the server has acknowledged it. An app that
didn't ask for metadata changes sees only the first, but Peerless handles both. So this table gives the cost of the whole
step, both snapshots included, for 1,000 documents. (At 750 Peerless sends nothing for the second one. The little it does
there isn't timed and isn't in the figure.)

| Documents in one batch | Pixel: binding | Pixel: full frames | Pixel: Peerless | iPhone: binding | iPhone: full frames | iPhone: Peerless |
|---:|---:|---:|---:|---:|---:|---:|
| 1 | 6.07 | 47.5 | **2.31** | 2.14 | 26.4 | **0.22** |
| 50 | 66.1 | 46.9 | **31.6** | 79.4 | 26.5 | **4.94** |
| 250 | 368 | **42.5** | 56.9 | 452 | 28.3 | **24.1** |
| 750 | 1,725 | **47.4** | 73.7 | 1,407 | **25.5** | 38.4 |

With metadata changes, where the app sees both snapshots:

| Documents in one batch | Pixel: binding | Pixel: full frames | Pixel: Peerless | iPhone: binding | iPhone: full frames | iPhone: Peerless |
|---:|---:|---:|---:|---:|---:|---:|
| 1 | 5.04 | 77.4 | **1.67** | 1.69 | 50.1 | **0.18** |
| 50 | 64.8 | 76.7 | **25.3** | 86.0 | 51.8 | **4.13** |
| 250 | 364 | 82.6 | **51.8** | 475 | 52.4 | **20.0** |

At 750 documents Peerless's steps were of two kinds. Those in which the shim asked Firestore what changed took 106 ms on
the Pixel and 55.6 ms on the iPhone. Those it sent in full without asking took 82.6 and 50.9 ms, against 90.7 and
51.0 ms with full frames.

**Repeated batch writes to a large part of a result are where the default costs clearly more than full frames**, when
the app didn't ask for metadata changes. (Other changes to most of a result cost up to 1.14 times as much, see
[below](#many-documents-changing-at-once).) On the Pixel that already holds at 250 of 1,000 documents (1.3 times) and not at 50. On
the iPhone it holds at 750 and not at 250. At 750 it is 1.6 times on the Pixel and 1.5 times on the iPhone. The binding
costs far more than either there.

## Many documents changing at once

Mean cost of one commit on the server, for 1,000 documents, over 60 commits per case:

| Changed per commit | Pixel: binding | Pixel: full frames | Pixel: Peerless | iPhone: binding | iPhone: full frames | iPhone: Peerless |
|---:|---:|---:|---:|---:|---:|---:|
| 250 | 350 | 46.1 | **29.9** | 388 | 24.9 | **10.5** |
| 750 | 1,305 | **48.5** | 50.9 | 1,185 | **24.8** | 25.7 |
| 1,000 | 1,843 | **50.9** | 56.1 | 1,681 | **26.5** | 29.1 |

- **Asking Firestore what changed is the dear part.** With all 1,000 documents changed, a snapshot the shim asked about
  took 74.0 ms on the Pixel and 36.0 ms on the iPhone, against 40.5 and 25.3 ms for a full frame sent without asking.
- **So the shim backs off**, for at most 4 snapshots at a time. Eighteen commits that each changed the whole result cost
  1.13 times what they cost with full frames on the Pixel and 1.14 times on the iPhone.
- **The small updates after such a burst are cheap again quickly.** In every round the first two of 24 went in full and
  the rest as changes: 24 updates took 102 ms on the Pixel and 53 ms on the iPhone, against 960 and 611 ms with full
  frames and 198 and 53 ms with the binding.
- **A maximum of 4 is still the cheapest of 2, 4, 8 and 16 on both phones**, priced with these runs' costs over bursts of
  1 to 60 commits. The comparisons end with that estimate.

## Snapshots in which no document changed

Going offline or online changes only `isFromCache`. With metadata changes that takes Peerless 0.37 to 0.55 ms on the
Pixel and 0.03 ms on the iPhone for 1,000 documents, against 33 to 44 ms and 22 to 26 ms with full frames. The binding's
listener has nothing to convert and takes 0.07 to 0.13 ms and 0.01 ms. The same goes for the acknowledgement of a write.
There Peerless does work the binding's listener doesn't, but the write and its acknowledgement together still cost
Peerless less, as the tables above show.

## 10,000 documents with the binding on the Pixel

All four Pixel runs of the binding failed at 10,000 documents: it did not finish converting the first snapshot within the
benchmark's 60 s. In three of them the log shows why. .NET's Android runtime runs a full collection for new global
references once about 46,000 are held, and the conversion stayed at that number: the runtime announced such a collection
106 to 142 times before the timeout, and Android's log shows 54 to 72 completed. In the fourth the log has no such line,
but 19 collections of 1.3 to 1.7 s followed each other from about 7 s after the listener was added until the timeout. The
iPhone's binding finished the same load in 16.3 s; Peerless took 0.29 s on the Pixel and 0.26 s on the iPhone.

The 5,000-document figures of the Pixel's binding come from those four runs, which had finished that size before they
failed. Its first load of 5,000 documents took 9.3 s.

## Runs that failed

Six Pixel runs of this set failed. Their files are kept in the folders ending in `-failed`; no logcat is committed.

- **Four at 10,000 documents**, as described above.
- **Two in the dispose-race check**: no frame for 60 s, the timeout already seen in
  [#72](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/72) and in
  [an earlier set](FINDINGS.md#a-failed-pixel-run). In one of them
  ([20261226-005853](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/tree/benchmark-runs/results/changes-only/android/20261226-005853-peerless-changes-default-phone-failed)) the phone's screen had gone off and
  locked before the app started, which may have been the cause. The phone was kept awake for the runs after it; the
  benchmark script doesn't do that itself. In the other
  ([20261226-005216](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/tree/benchmark-runs/results/changes-only/android/20261226-005216-peered-changes-default-phone-failed)) the phone was awake. Neither run was
  traced, but a later one that failed the same way was.

### What the dispose-race timeout was

Nine more runs were made with Firestore's own logging on, and the sixth failed the same way. The check writes documents
in a loop while it adds and removes listeners, and it wrote as fast as the Firestore emulator answered. In the failing run
the emulator's answers had piled up. One listener got its first snapshot after 58.7 s. The next was registered normally
and the SDK sent its request within 4 ms, but for 60 s only older messages arrived, about 7,000 a second. They kept coming
for another minute after the writes had stopped. The shim was never called in that time, so neither it nor .NET lost
anything. Firestore's logging writes a line for every message and may itself have slowed their arrival, so these rates hold
only for traced runs. The timeout also happened without it.

For each write the emulator sends the whole result again, 53 messages. Without a pause the writes came every 2 to 3 ms,
which makes about 20,000 messages a second, and only about 7,000 a second arrived in the failing run. The check now waits
5 ms between writes. They then come about every 9 ms, which makes about 6,000. Five traced runs with that pause passed.
Their busiest second had only about 2,000 messages, because messages arrived for only about a quarter of the check's time:
it removes each listener after a few frames and adds the next one 0.3 s later. In the eight runs that passed without the
pause the busiest second had 4,000 to 7,000. Ten listeners in each run were still disposed while a callback was running. Five passes don't prove a rare failure gone; that
the writes no longer outrun the answers is the better evidence. The runs measured here were built before that change, which
touches only the check.

The untraced timeouts look the same from outside. Four of their logs are left: those of the two runs above, of the earlier
set's run, and of a check run made the evening before with an earlier build. In these the check had already run for 21 to
115 s when the last listener was added, where a passing run needs about 9 s for all twenty. Those logs don't contain
Firestore's messages, so it can't be confirmed that they had this cause.

## What this does not show

- **Other value shapes**, larger documents, or results of more than 10,000 documents.
- **Documents that are added, removed or moved in large numbers.** One document and 50 at a time entering a `limit` query
  were measured (Pixel 1.33 and 15.8 ms, iPhone 0.10 and 2.11 ms), and nothing larger.
- **More than one phone of each kind**, or a warm phone. The Pixel reported thermal status 0 after every run.
- **Latency.** The Mac that served the Firestore emulators was loaded (1-minute load 4 to 157), so the time from a write
  to its callback ranks nothing.
- **What a user sees.** These are conversion times, before any rendering.

## How the frames were checked

Each `peerless-changes` run first compares the snapshots built from changes-only frames with full frames of the same
updates. The comparison scripts then replay the bulk updates and the patterns, snapshot by snapshot, through their own
statement of the shims' rule ([`frames_proof.py`](../../scripts/frames_proof.py)): which kind of frame each had to be, and in
the patterns whether the app was to be shown it. A query's ordinary updates change one document each, and every one of
them had to arrive as a changes-only frame. A run with one snapshot that doesn't fit is refused. None was.

## Reproduction

```bash
firebase emulators:start --only firestore --project demo-peerless
ALL=local,local-metadata,churn,network,network-metadata,limit
ALLOW_DEVICE=1 scripts/run-android-benchmark.sh <adb-serial> peerless-changes --ei bulkUpdates 20 --es pattern $ALL
ALLOW_DEVICE=1 scripts/run-android-benchmark.sh <adb-serial> peerless-changes --es sizes 1000,5000,10000
```

For the iPhone, start the emulator with `--config firebase.lan.json` and use
`scripts/run-ios-device-benchmark.sh <udid> peerless-changes` with `-bulkUpdates 20 -pattern $ALL`, or with
`-sizes 1000,5000,10000` (see that script for signing). Keep the phone unlocked and its screen on. The tables come from
`scripts/compare-android.py` and `scripts/compare-ios.py` with the run folders as arguments. For a failed run, name its
`pending` folder to include the phases it finished.
