# Pixel workload limits and listener timing

On December 24, 2026 a Pixel 9 Pro XL (API 37) ran the Release NativeAOT benchmark
from [fcb8808](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/fcb880839fd5ae73a9ef80e8773db84a6ab0e46b).
The .NET 11.0.1 app connected by USB reverse port to a local demo Firestore emulator.
These are source builds on one device. They do not qualify a release or establish a
universal throughput limit.

## How much to listen to

For a rapidly changing list, start with the visible page. Updating the first document
in a collection of 1,000 at a target 10 writes/s produced markedly different results
depending on whether the query requested five or all 1,000 documents. The
[forward](forward.md) and [reverse](reverse.md) Peerless sweeps each delivered all
1,650 updates, including 300 per case at 10/s. The table pairs results in that order.
Timing differences use the rounded writer checkpoints in those reports.

| Query | Target writes/s | p95 write to conversion (ms) | Versions behind at final response | Last response to final conversion (s) |
|---|---:|---:|---:|---:|
| First 5 of 1,000 | 10 | 55 / 57 | 1 / 1 | 0.003 / 0.003 |
| All 10 | 10 | 59 / 58 | 1 / 1 | 0.050 / 0.007 |
| All 100 | 10 | 135 / 135 | 1 / 2 | 0.078 / 0.084 |
| All 500 | 10 | 582 / 1,873 | 2 / 16 | 0.197 / 1.440 |
| All 1,000 | 10 | 20,119 / 23,328 | 129 / 130 | 21.094 / 24.446 |
| All 1,000 | 5 | 355 / 386 | 2 / 2 | 0.227 / 0.220 |

At 10/s the page delivered a 3,813-byte median frame instead of 772,471 bytes.
Estimated missed display intervals went from 615 / 651 to 1 / 1. Limiting the query
also changes which data is visible. Measure against the application's actual data,
rendering and navigation. Do not assume that the full 1,000-document query at 10/s
can stay current, or that catching up at 5/s implies smooth display.

## Where did the delay accumulate?

At 1,000 documents and 10/s, median REST duration was 19.29 / 19.48 ms. Pairing each
observed version with its own write gave a median of 11.11 / 11.65 **seconds** from
REST response to estimated Java listener entry. Median conversion after entry took
40.57 / 41.85 **milliseconds**. Across all 300 updates the Java encode, bridge and
managed decode totals add up to about 12.19 / 12.47 seconds. Even charging the entire
conversion total to the period after the last response cannot explain the tail.

Earlier callbacks can delay later callbacks on the same UI thread. This timing also
includes transport, emulator and SDK work, thread scheduling and any pauses before
callback entry. These data cannot separate those causes. Repeat with a quiet host and
trace the SDK executor enqueue and dispatch points before attributing the residual to
a specific implementation or changing the frame format.

## Failed ordinary binding control

The same forward sweep with ordinary binding reached v301 for the first three
cases. The full 500 and 1,000 document cases at 10/s only reached v140 and v42
respectively at their deadlines. The final 1,000 document case at 5/s reached v52
of v151. These versions do not establish how many writes would eventually arrive.

After each timeout, the sweep removed the registration and recorded another settle
point. The run reached all six cases, exited with status 1 and produced a failed
diagnostic under `pending` without a success summary. This exercises the failure
path in [#133](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/133).
The incomplete control and variable host load preclude a general speed comparison.

## Conditions and replay

With the [dedicated demo emulator setup](../../../docs/mobile-workloads.md), run one
command at a time against the same test Pixel. The launcher clears the emulator's data.

```bash
ALLOW_DEVICE=1 scripts/run-workload.sh android "$ANDROID_SERIAL" backlog peerless
ALLOW_DEVICE=1 scripts/run-workload.sh android "$ANDROID_SERIAL" backlog-reverse peerless
ALLOW_DEVICE=1 scripts/run-workload.sh android "$ANDROID_SERIAL" backlog peered
```

The phone was connected to power and reported thermal status 0 before and after each
run. One-minute host load sampled approximately every 15 seconds ranged from 20.95
to 124.14 across the launches. The ordinary run began at 50.24 and ended at 28.17
by the launcher's measurements. Concurrent host activity was substantial and variable,
so this is not a quiet-host baseline. Keep [#126](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/126)
and [#86](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/86) open.
