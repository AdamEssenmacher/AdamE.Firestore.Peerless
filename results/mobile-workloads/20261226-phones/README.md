# One-hour soaks with changes-only frames, December 26, 2026

The [December 23 soaks](../20261223-phones/README.md#sustained-listeners-and-disposal) were made with full frames.
These repeat them with [changes-only frames](../../../docs/mobile-api.md#how-query-snapshots-are-delivered), the
default for query listeners since then, on the same two phones: a Pixel 9 Pro XL (Android 17, API 37) and an iPhone SE,
2nd generation (iOS 27.2.1). A 100-document query and an overlapping limit-five query listen for an hour while one
document is written about five times a second. The limit-five listener is replaced 59 times.

**Both phones delivered all 18,000 writes to both listeners and ended on version 18,001.** Each run's 61 listeners
got 61 full frames, one each, and 36,060 changes-only frames. Every callback checked that all documents were there, in
order and at the right version. Nothing was left registered at the end.

## Against the full-frame soaks

Times are the 100-document listener's medians, with p95 in brackets.

| | Pixel, full | Pixel, changes-only | iPhone, full | iPhone, changes-only |
|---|---:|---:|---:|---:|
| Callback, ms | 13.88 (18.51) | 0.55 (0.66) | 6.94 (9.21) | 0.15 (0.24) |
| Write to result, ms | 90.34 (136.29) | 75.52 (122.32) | 53.30 (81.28) | 43.82 (62.18) |
| Slowest write to result, ms | 647.68 | 752.82 | 2,123.71 | 675.70 |
| Frame, bytes | 76,374 | 796 | 76,374 | 796 |
| Managed bytes allocated per callback | 361,400 | 6,304 | 361,400 | 6,304 |
| Managed allocation of the process, MiB/s | 2.13 | 0.43 | 2.10 | 0.42 |
| Garbage collection pauses over the hour, ms | 10,200 | 1,505 | 4,025 | 424 |
| Estimated missed display intervals | 1,228 | 43 | 0 | 0 |

What to keep in mind:

- **The runs are three days and many commits apart**, and the Mac that writes the documents and runs the Firestore
  emulator was busy in all four. Callback times, bytes and allocations come from the phone and don't depend on it.
  Write to result does.
- **The limit-five listener gains less, and on the Pixel its median callback was slower:** 0.68 ms against 0.55 with
  full frames (p99 1.23 against 1.54). On the iPhone it went from 0.50 to 0.23. A full frame of five documents was
  only 3,818 bytes to begin with. We haven't looked into why the Pixel's median rose.
- **The slowest updates aren't Peerless's work.** On each phone the slowest one took over 670 ms from write to result,
  and its callback took under 0.5 ms. Both listeners saw it late.

## Memory over the hour

Active follows the first deliveries, end follows the last write, and settled follows removal and forced collections.

| Device and metric | Before | Active | End | Settled |
|---|---:|---:|---:|---:|
| Pixel managed heap B | 700,856 | 1,385,576 | 1,158,576 | 474,400 |
| Pixel native heap allocated B | 15,086,880 | 15,087,472 | 15,163,712 | 15,144,208 |
| Pixel JNI globals | 80 | 86 | 93 | 86 |
| iPhone managed heap B | 898,768 | 1,634,744 | 5,895,224 | 650,072 |
| iPhone Darwin malloc in use B | 4,086,816 | 5,188,272 | 5,238,784 | 4,544,784 |
| iPhone Apple peer entries | 5 | 5 | 6 | 5 |

The Pixel's native heap still rises slowly, as it did with full frames: its median grew by 40,704 bytes from the
second block of 3,000 writes to the sixth, against 146,800 on December 23. A
[control on December 24](../20261224-android-memory/README.md) saw such growth with only the writer and the display
probe running and no listeners at all. The iPhone's native median fell slightly.

## Runs

The [Pixel report](android-soak.md) is of commit
[c68485e](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/c68485e) and the
[iPhone report](ios-soak.md) of
[98937ea](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/98937ea). c68485e directly follows it,
and changes only the listener stress run, its checks and its guide.

A first iPhone attempt, at f996cac, failed within a minute. The benchmark's check of changes-only frames, written for
the ordinary phases, refused the first sample of any workload whose listeners get changes-only frames. No workload
had been run in the apps since that check was added. [98937ea](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/98937ea) fixed it.

These are local Release NativeAOT builds, not published packages, on one phone of each kind.
