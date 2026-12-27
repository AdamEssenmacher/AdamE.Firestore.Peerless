# Peered vs Peerless on phones, .NET 11

Status: these runs measured a build from before changes-only frames became the default for query listeners. "Peerless"
here means full frames throughout. [What the default costs](changes-only/FINDINGS-default.md) was measured later on the
same kinds of phone.

Date: 2026-11-29. Pixel 9 Pro XL (Android 17, API 37; 6 runs) and iPhone SE 2nd gen (iOS 27.2.1; 4 runs), NativeAOT,
two runs per mode. Tables: [Android](android/COMPARISON-devices.md), [iOS](ios/COMPARISON-devices.md). These are a new
baseline: don't compare their timings with the November 3 emulator and simulator results.

| 1000 documents | Pixel peered | Pixel Peerless (direct) | iPhone peered | iPhone Peerless |
|---|---:|---:|---:|---:|
| initial, wall ms | 1,128 | 49 (23× less) | 1,480 | 20.8 (71× less) |
| update, wall ms | 1,310 | 46.9 (28× less) | 1,503 | 23.8 (63× less) |
| update, managed allocation KiB | 35,920 | 3,449 (10× less) | 206,767 | 3,449 (60× less) |
| update, JNI references at peak | 12,492 | 83 | – | – |
| update, NSObject peers created | – | – | 47,854 | 0 |
| update, GCs in the callback | 6 | 1 | 42 | 1 |

Initial rows are medians of only two samples per mode. Every published run passed its checks.

Each update changes one document, but both modes convert all 1000. An app that reads only `DocumentChanges` from the
ordinary listener converts just the changed ones. That case wasn't measured here. Converting one document through the
ordinary binding took a median of 4.2 ms (Pixel) and 4.9 ms (iPhone) in these runs, so such an app would probably beat
these full frames. [Later runs](changes-only/FINDINGS.md) confirmed that, and
[today's default](changes-only/FINDINGS-default.md) takes less time than such an app when one document changes.

## What changed in the harness

- Writes go through the emulator's REST API, so no second Firestore instance lives in the app (#23).
- Byte-array delivery includes its managed copy (#27).
- The iOS peer counter counts re-registered peers; every run now checks it (#29).
- The Android peered top-level map walk is back to the binding's dictionary enumerator (keySet plus get). The
  entrySet walk that replaced it on November 5, meant to be fairer to peered, threw, and with JavaCast crashed the
  process at 500+ documents on .NET 10 (cause unknown). A probe showed no Firestore map reaches that walk on .NET 11.
  So this baseline uses the slower walk, which favours Peerless.

## Extra collections seen on .NET 10: absent on .NET 11

On the .NET 10 emulator, with the REST writer, peered initial snapshots ran 106-115 collections at 100 documents
(3 in the November 3 runs). Four alternating runs on an emulator on .NET 11
([REST, seeder, seeder, REST](android-net11-emulator/); 1-minute load 16-24) gave:

| peered | REST writer | in-process seeder |
|---|---:|---:|
| 100 initial, gen0 GCs | 1, 1 | 0, 0 |
| 1000 initial, gen0 GCs | 6, 6 | 6, 6 |
| 100 initial, allocation MB | 4.2, 4.2 | 3.7, 3.7 |
| 1000 initial, allocation MB | 39.3, 39.3 | 37.4, 37.4 |
| 1000 update, allocation MB | 36.8, 36.8 | 36.8, 36.8 |

- The storm is gone with either writer, so it isn't a property of the REST writer alone. Its .NET 10 cause was not found.
- The REST writer still costs peered initial snapshots 5% (1000) to 13% (100) more allocation, reason unknown.
- Peered allocation fell about 4× (149 to 37 MB per 1000-document update) on the emulator too, so the phone isn't the
  reason. It came with the move to .NET 11 and its Android workload; other `main` changes weren't separated out.
- `NoGCRegion` is recorded at startup on the .NET 11 emulator as well. Nothing here requests it, collections still
  happen, and why the runtime reports it is unknown. Read the .NET 11 Android GC counts with that in mind.

## Failed and discarded runs

Ten Pixel runs failed and were deleted, so their logs are gone; some passing ones were deleted too, to republish one
set from one build.

- One ended without reporting an outcome; its cause is unknown.
- Seven were launch problems: wrong emulator address, a late line from an earlier process, or a run that never started.
  Android relaunched the app after a force-stop; `--activity-clear-task` fixed it.
- **Two peered runs in a row failed the dispose race: no frames for 60 s. Unexplained.** Both used a build from
  between the two launch fixes. The check passed in all six published runs, but it exercises the library's own
  listener, so an intermittent bug isn't ruled out. Later: a run that failed the same way was traced to
  [a backlog in the Firestore emulator](changes-only/FINDINGS-default.md#what-the-dispose-race-timeout-was) that the
  check itself caused. These two runs' logs are gone, so it can't be confirmed for them.

## Limits

- The Mac serves the emulator and was heavily loaded (1-minute load 52-345 for Android, 74-286 for iOS). Callback
  spans are timed on the phone; **write-to-callback latencies are not usable**.
- Phone hardware and OS version weren't separated. Nor was the iPhone's higher peered allocation (207 MB against
  about 127 MB on the .NET 10 simulator).
- Temperature and battery state weren't recorded. One phone of each kind.
