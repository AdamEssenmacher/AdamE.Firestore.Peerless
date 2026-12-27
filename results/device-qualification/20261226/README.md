# Listener stress and suspension with changes-only frames, December 26, 2026

The [December 18](../20261218/README.md) and [December 23](../20261223/README.md) checks were made with full
frames. These repeat them with [changes-only frames](../../../docs/mobile-api.md#how-query-snapshots-are-delivered),
the default for query listeners since then, on the same two phones. They exercise the local Release NativeAOT
benchmark build with .NET 11.0.1, not a published package. Each phone had its own demo Firestore emulator.

Every listener has a result of 100 documents, and every callback checks all 100 of them against what the writes
must have left. [Listener stress](../../../docs/listener-stress.md) describes the runs.

## Stress

| | Pixel 9 Pro XL, Android 17 API 37 | iPhone SE, 2nd generation, iOS 27.2.1 |
|---|---:|---:|
| Report | [android.json](android.json) | [iphone.json](iphone.json) |
| Commit | [4285ea1](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/4285ea1) | [c40affa](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/c40affa) |
| Cycles | 1,000 | 1,000 |
| Listeners registered / disposed | 2,000 / 2,000 | 2,000 / 2,000 |
| Callbacks | 3,682 | 4,496 |
| From full frames | 1,750 | 1,750 |
| From changes-only frames | 1,932 | 2,746 |
| Errors | 0 | 0 |
| Live targets after settling | 0 | 0 |

Seed 7501 used each of the four disposal schedules 250 times. Every 100 cycles the counts balanced and the live
callback targets settled to zero. On the Pixel, JNI global references went from 40 to 50 by the first checkpoint and
stayed at 50, and surfaced peers stayed at 16. On the iPhone, live peers stayed at six.

## Suspension

Both phones completed three rounds of going to the background and coming back. The Pixel's app was frozen by request
and the iPhone's was suspended by iOS, and each was seen in that state before and after writes 2, 4 and 6. After each
return the persistent listener and a new page's listener both reached the current version, up to 7. All five
listeners were disposed and none of their callback targets survived. Each phone's listeners got 5 full frames, one per
listener, and 9 changes-only frames.

As on December 23, the state was observed at those two points around each write, which can't show that the app stayed
suspended in between.

## Runs that aren't in the reports

The two reports are of the last run on each phone. Between their commits only the Android launcher, the Android
app's background signal and test scripts changed. These came before:

- **One document.** The first runs, at
  [294c853](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/294c853), listened to a single
  document, as those of December 18 did. Each write then changes the whole result, so many frames are full ones and a
  changes-only frame leaves nothing to .NET's kept result. Both phones passed 1,000 cycles, with 0 errors and 0
  live targets: 3,705 callbacks on the Pixel (1,408 changes-only frames) and 4,498 on the iPhone (1,749). The Pixel
  passed its suspension check too. These runs showed that the check was too weak, which is why it now has 100
  documents.
- **The iPhone's first suspension check failed** in that set: the XCTest observer that presses Home didn't start
  within its 65 seconds. The benchmark app was waiting as it should. The Mac's load average was about 194 at the time,
  and the observer was ready in 7 seconds when started alone afterwards. Load is the likely cause, not a proven one.
- **Two Pixel launches were lost.** Android 17 relaunches an app that is updated while it is in front. That replaced
  the launch that carried the run's settings, so the app waited for a run that never came. The first time, at b433038,
  it was stopped with no data. The launcher has since noticed a lost launch and launched once more, which it had to
  do in the stress run at c40affa. That run then passed.
- **The Pixel's first run with 100 documents** passed at
  [f996cac](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/f996cac), but got only 1,034
  changes-only frames against the iPhone's 2,745. On the Pixel a listener's first result usually held the cycle's first
  write already. So the listener under test was mostly disposed in or after that full frame, and nearly all the
  changes-only frames were those of the cycle's other listener. A control run with full frames got about as many
  callbacks (2,801 against 2,784), so the low count came from the timing. A wrong update, or a last one that never
  came, would have failed the run. Half of the cycles now wait for the first results before writing.
- **The Pixel's suspension check failed once**, at c40affa, with "Unexpected lifecycle transition in round 0", after
  its stress run had passed. It was the same relaunch by Android 17: this time the activity it had started was
  replaced and stopped after the run's own had started, which the app took for going to the background. The launcher
  now also stops the app before updating it, so that Android has nothing to relaunch, and the app ignores the stop of an
  activity that has been replaced.
- **Others passed:** both checks on the Pixel at f996cac and c68485e, and on the iPhone at b433038.
