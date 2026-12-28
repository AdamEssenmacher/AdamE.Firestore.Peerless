# Pixel backlog sweeps with changes-only frames, December 27, 2026

The [earlier sweeps](../20261224-dispatch/README.md) found updates to a 1,000-document query falling further and further
behind at a target of ten writes a second. They were made with full frames. These repeat them on the same phone, a Pixel 9 Pro XL,
with [changes-only frames](../../../docs/mobile-api.md#how-query-snapshots-are-delivered), the default since then, and with
full frames beside them.

**The backlog is still there, and Peerless's callback is not its cause.** For every write, the Firestore emulator sends
the listener the whole result again: at 1,000 documents, about 1 MiB for one changed document. Changes-only frames took
the callback from 43 ms to 1.1 ms, but nearly all of the delay comes before the Firestore SDK asks to run it.

**So these runs don't show what a large query does against the Firestore service.** We haven't measured that.

## What the emulator sends

A small listener on the Mac, with no phone and no Firestore SDK, subscribed over gRPC while one document was updated, at a
target of ten times a second. It counted what arrived:

| Query | Sent per write | Write to update, p50 / p95 ms | Versions behind at the end |
|---|---:|---:|---:|
| All 100 documents | 100 documents, 101 KiB | 10 / 39 | 0 |
| First 5 of 1,000 | 5 documents, 5 KiB | 10 / 31 | 0 |
| All 1,000 documents | 1,000 documents, 1,013 KiB | 17 / 65 | 0 |

This establishes how much the emulator (v1.22.0) sends. At 1,000 documents the listener saw all 300 updates, and had the
latest one at each check, made after every 50th write's response. The check didn't record the write rate it achieved, so it
doesn't show that the emulator can sustain ten writes a second. Nor does it show how the emulator did during the phone's
sweeps: it ran separately, when the Mac's one-minute load was about 40, and the sweeps' median loads were 31 to 484.

So the phone's delay, which comes before the SDK's request to run the callback, could arise in any of these:

- the emulator, or its competition with other work on the Mac
- moving about 10 MiB a second over USB (`adb` moved 16 to 17 MiB a second to this phone in a separate test)
- the Firestore SDK's handling of 1,000 documents per write on the phone

These runs don't separate them.

Firestore's documentation says a listener is
[charged one read](https://cloud.google.com/firestore/pricing) each time a document in its result is added or updated. That
suggests the service sends only the changed document, but it isn't a measurement of what it sends.

## 1,000 documents at a target of ten writes a second

The sweeps are in the order they ran. Each made 300 writes, and all 300 updates arrived in every one. Load is the
median of the Mac's one-minute load average during the sweep, on 18 logical CPUs. Catching up is the time from the last
write's response to the last update's conversion.

Ten a second is the target. The writer waits for each response before the next write and never catches up in a burst, so
slow responses lower the rate. Achieved is the 300 writes over the time to the last one's response. Sweep 1 wrote about a
tenth more slowly than the others, so its backlog did not build up at the same rate of writes.

| Sweep | Load | Achieved writes/s | Callback, p50 / p95 ms | All 300 callbacks, s | Write to result, p95 ms | Catching up, s | Est. missed display intervals |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1. Changes-only, forward | 484 | 8.84 | 1.14 / 1.43 | 0.3 | 22,634 | 23.8 | 8 |
| 2. Full, forward | 139 | 9.80 | 42.68 / 57.05 | 12.9 | 17,694 | 18.1 | 870 |
| 3. Full, reverse | 72 | 9.78 | 42.86 / 60.00 | 13.1 | 18,940 | 19.6 | 785 |
| 4. Changes-only, reverse | 52 | 9.83 | 1.11 / 1.42 | 0.3 | 7,446 | 8.4 | 10 |
| 5. Changes-only, reverse | 31 | 9.84 | 1.07 / 1.42 | 0.3 | 15,698 | 16.4 | 8 |

The median time from the write's response to the SDK's request to run the callback was 3.9 to 14.5 seconds. From that
request to the callback the median was at most 0.16 ms. Nearly all of the delay is before Peerless is called.

Don't read the catching-up times as a gain or a loss from changes-only frames. They ranged from 8.4 to 23.8 seconds with
the same kind of frame, and not in the order of the load.

## The other cases

Write to result, p95 ms:

| Query | Target writes/s | Changes-only, sweeps 1 / 4 / 5 | Full, sweeps 2 / 3 |
|---|---:|---:|---:|
| First 5 of 1,000 | 10 | 61 / 53 / 85 | 56 / 54 |
| All 10 | 10 | 59 / 57 / 58 | 60 / 57 |
| All 100 | 10 | 125 / 114 / 121 | 134 / 131 |
| All 500 | 10 | 1,859 / 181 / 603 | 285 / 235 |
| All 1,000 | 5 | 1,420 / 1,150 / 521 | 381 / 693 |

At the target of ten, these cases achieved 9.70 to 9.87 writes a second, except 9.47 for 500 documents in sweep 5. At the
target of five they achieved 4.96 to 4.98, except 4.72 in sweep 1.

Median callback, ms:

| Query | Changes-only | Full |
|---|---:|---:|
| First 5 of 1,000 | 0.58 to 0.72 | 1.26 to 1.42 |
| All 10 | 0.62 to 0.64 | 2.09 to 2.35 |
| All 100 | 0.84 to 0.88 | 13.83 to 14.38 |
| All 500 | 1.16 to 1.21 | 23.39 to 24.63 |
| All 1,000, target of 5 writes/s | 1.05 to 1.19 | 44.57 to 44.82 |

Up to 100 documents, every sweep stayed within the [earlier budget](../20261224-dispatch/README.md#experimental-budget) for
latency, final lag and display gaps. No sweep of 500 or 1,000 documents did. With changes-only frames that was because
updates reached Peerless late, at least at the end of the run. With full frames the median callback alone also took longer
than a 60 Hz frame's 16.7 ms.

## Conditions and runs

All five ran [fbca741](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/fbca741b8c4268b2a4edb54e65d74466ee5ce1f8)
as a local Release NativeAOT build on Android API 37 with .NET 11.0.1, through a private emulator and USB reverse
forwarding, following the [workload guide](../../../docs/mobile-workloads.md#identifying-a-growing-backlog). The phone's
thermal status was 0 before each of the first four and after the fifth. During the fifth, `adb` also sampled the
app's CPU use on the phone every few seconds. Other work kept the Mac busy, so this is still not
a quiet-host baseline. Callback times come from the phone. The times from write to result depend on both.

The [run folders](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/tree/782013559a2b0f3159a220244693305c7303054e/results/mobile-workloads/20261227-changes-frames)
hold each sweep's report and samples, the Mac's load, and the emulator check with its script and output.
