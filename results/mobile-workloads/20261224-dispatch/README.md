# Android listener scheduling on December 24, 2026

**Start with a small, visible page for a frequently changing list.** On this Pixel,
the first five documents of 1,000 and full 10- and 100-document collections met the
exploratory timing budget below in both orders. The larger queries missed it. The
100-document callback alone took up to 18.14 ms at p95, enough to consume a 60 Hz
frame's time budget before the UI renders anything. Profile the application's UI
before adopting even that size.

## Experimental budget

We used these criteria to compare the six cases, without defining a release requirement.
Every planned version had to arrive, all registrations had to settle at zero, p95
send-to-conversion latency had to be at most two target write periods, final conversion
had to complete within one target period after the last REST response, and the worst
display scheduler gap had to stay at or below 100 ms. For 10 writes/s a period is 100 ms.
Both [forward](forward.md) and [reverse](reverse.md) sweeps met the delivery and
registration criteria for every case. Each delivered 1,650 updates.

Values below are forward / reverse. Final lag in milliseconds uses the difference
between rounded timestamps from the writer tables. Negative values mean that conversion
completed before the REST response.

| Query | Target writes/s | p95 latency ms | Final lag ms | Worst scheduler gap ms | Budget in both orders |
|---|---:|---:|---:|---:|---|
| First 5 of 1,000 | 10 | 77 / 56 | −4 / 3 | 33 / 33 | Met |
| All 10 | 10 | 67 / 58 | 7 / −3 | 33 / 42 | Met |
| All 100 | 10 | 143 / 132 | 77 / 75 | 33 / 50 | Met |
| All 500 | 10 | 1,562 / 2,493 | 1,107 / 2,277 | 67 / 67 | Missed |
| All 1,000 | 10 | 26,435 / 24,377 | 28,222 / 25,630 | 117 / 142 | Missed |
| All 1,000 | 5 | 699 / 1,721 | 487 / 1,039 | 117 / 133 | Missed |

## Where the delay accumulated

For 1,000 documents at target 10/s, the median interval from REST response to
Firestore requesting executor dispatch was **11.86 / 11.71 seconds**. From executor
submission to Java listener entry the median was **0.15 / 0.14 milliseconds** and
the maximum was 1.20 / 0.76 milliseconds. Median callback conversion took 42.87 /
43.93 milliseconds. Dispatch to the main thread contributed little to this observed
delay. The slow callbacks can still cause display gaps or indirectly affect upstream work.

This narrows [#126](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/126)
to the path before executor submission in these traces. The measurements cannot
separate emulator processing, transport, client SDK work or contention. Keep
[#86](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/86) and
#126 open for controlled host and representative application validation. The
[previous comparison](../20261224-pages/README.md) used the default executor
without the timing wrapper and also showed a substantial backlog.

## Reproduction and limitations

The physical Pixel 9 Pro XL ran API 37 and .NET 11.0.1 Release NativeAOT from
[9c953bb](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/9c953bb44cfbd6ad7fe0ae58002016ba1aa5426f)
with source references, a private loopback Firestore demo emulator and USB reverse
forwarding. Run the [dedicated workloads](../../../docs/mobile-workloads.md)
sequentially using `backlog peerless` then `backlog-reverse peerless`. The writer
targets the first document. Smaller pages change which documents are visible.
Scheduler intervals approximate responsiveness and exclude actual UI rendering.

The phone reported thermal status 0 before and after each run. The 18-logical-CPU
host was heavily loaded. One-second iostat samples taken roughly every ten seconds
during each launch, including build time, showed 0% idle in 17 of 27 samples forward
and 22 of 29 in reverse. One-minute load averages ranged from 64.09 to 180.42
and 137.78 to 228.63 respectively. Treat these as diagnostic observations on one
device. They cannot establish a quiet-host baseline, general supported rate or
qualification of staged packages.
