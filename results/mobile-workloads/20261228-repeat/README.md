# What the repeat workload's memory growth follows, December 28, 2026

On December 24 the [repeat workload](../20261224-repeat/README.md) ended every ten-minute cycle with more native memory
in use than the one before, on both phones. Each cycle also listened to 100 documents the app hadn't seen. These runs
separate the two on the same kinds of phone, a Pixel 9 Pro XL (Android 17, API 37) and an iPhone SE, 2nd generation
(iOS 27.2.1): six cycles with new documents each time (`repeat`), and six that all listen to the first cycle's documents
(`repeat-fixed`). Writes, listeners and replacements are the same in both. All four runs used Peerless with its default
frames.

**On the iPhone the growth follows new documents, not time or updates. On the Pixel it is small, and about the same either
way.** That points to the Firestore SDK's cache on the iPhone, but no trace has named what holds the memory.

## Native memory after each cycle

Bytes in use after the listeners were disposed, 30 idle seconds and a forced collection:

| Cycle | iPhone, new documents | iPhone, same documents | Pixel, new documents | Pixel, same documents |
|---|---:|---:|---:|---:|
| 1 | 4,411,456 | 4,420,864 | 15,108,272 | 15,129,328 |
| 2 | 4,856,544 | 4,432,272 | 15,142,752 | 15,139,120 |
| 3 | 5,283,536 | 4,712,032 | 15,146,032 | 15,164,944 |
| 4 | 5,705,792 | 4,710,768 | 15,166,112 | 15,177,792 |
| 5 | 6,138,960 | 4,750,848 | 15,184,640 | 15,182,400 |
| 6 | 6,598,624 | 4,742,576 | 15,215,712 | 15,193,856 |
| **Change** | **+2,187,168** | **+321,712** | **+107,440** | **+64,528** |

The two phones count different things (Darwin malloc on the iPhone, Android's native heap on the Pixel), so compare the
columns of one phone only.

## iPhone

- **With new documents every cycle added 422,000 to 460,000 bytes.** The December 24 run grew by almost the same amount,
  2,202,848 bytes, although it sent full frames of 76,574 bytes per update, where these sent about 800. It was also an
  older build, so that doesn't show what the size of the frames does by itself.
- **With the same documents, 279,760 of the 321,712 bytes came in cycle 3.** The reading in which the step
  shows came 8.2 seconds late, and the display link's longest gap in that cycle was 8.2 seconds too. We don't know what
  caused either. The other cycles changed by
  -8,272 to +40,080 bytes.
- **The SDK keeps the documents.** From cycle 2 on, every `repeat-fixed` cycle began with documents from the SDK's cache,
  30 seconds after the last listener on them had been disposed.

## Pixel

- **The change is under 0.1 MB an hour with the same documents and just over it with new ones.** The medians of the readings
  taken while listening rose by the same amount in both runs from the second block of 3,000 writes to the sixth: 58,272
  and 57,568 bytes.
- **Such a rise has been seen without listeners.** In the [December 24 control](../20261224-android-memory/README.md) the
  native heap rose by 47,440 bytes over about a quarter of an hour with only the writer and the display probe running. That
  was an older build on a busy Mac.
- The December 24 repeat run grew by 411,504 bytes. Much has changed since then, the frames included, and these runs don't
  say what made the difference.
- No cycle began from the SDK's cache.

## Delivery and references

Every listener ended each cycle on the right version, and nothing was left registered. In three runs both listeners got
all 18,000 updates. In the iPhone's `repeat-fixed` run both missed one intermediate version, in the cycle with the 8.2-second
gap, and got the next. After every cycle the Pixel held 86 JNI global references and the iPhone five Apple peers.

## What this does not show

- **What holds the iPhone's memory.** Only a trace can say.
- **Whether the growth levels off.** No run lasted much more than an hour.
- **The ordinary binding on a phone.** With one-minute cycles on an iOS simulator it grew as much as Peerless did, by 2.16 MB
  with new documents and 0.02 MB with the same ones (Peerless: 2.16 and 0.04 MB). Those trials used a shortened copy of
  the workload and aren't published. On the Pixel it wasn't run: the rise there is no larger than the one without
  listeners.

## Conditions and runs

All four ran [75dff14](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/75dff14af84a871ba126a8cbb12284b8ad0e10b8)
as local Release NativeAOT builds on .NET 11.0.1, following the [workload guide](../../../docs/mobile-workloads.md).
Android used Firestore 26.0.2 and iOS 12.18.0. Both phones ran at the same time, `repeat-fixed` first, each with its own
Firestore emulator on one Mac, the Pixel over USB and the iPhone over Wi-Fi. The Mac's one-minute load ranged from 10 to
698, so these runs say nothing about latency.

The [run folders](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/tree/d3dddbd0c6f11f6a7da4d7046c5a876c03a8fe3e/results/mobile-workloads/20261228-repeat)
hold each run's report and samples, and the Mac's load. The Mac's local network address is replaced in them.
