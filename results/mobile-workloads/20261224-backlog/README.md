# Pixel snapshot backlog investigation

**Keep hot lists small and measure on the target phone.** Start with ten documents and load
additional pages on demand. The [earlier phone matrix](../20261223-phones/README.md) and the
[loaded forward sweep](loaded-forward.md) both show that 1,000 documents at a target of ten
writes per second can end up seconds behind the writer. At 100 documents, p95 conversion alone
already took about 17.5 ms in both runs. A 60 Hz frame allows 16.7 ms before any app work.

This investigation concerns [#126](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/126)
under [#86](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/86). High host load
prevents a controlled estimate of the sustainable rate. These measurements do not qualify
a release or establish a supported upper limit.

## Loaded host on December 24

The first sweep completed all 1,350 updates. At a target of ten writes/s each case changed one
document 300 times. Times start with the paced loop. The version distance is measured after draining
available observations just after the final REST response. The latency columns are medians by write
number, measured from the start of a write to completed conversion.

| Documents | Last REST response s | Versions behind | Last conversion s | First 50 ms | Last 50 ms |
|---|---:|---:|---:|---:|---:|
| 10 | 30.502 | 1 | 30.551 | 54.74 | 16.39 |
| 100 | 30.501 | 1 | 30.585 | 92.50 | 89.86 |
| 500 | 30.629 | 6 | 31.835 | 458.32 | 442.44 |
| 1,000 | 33.269 | 153 | 82.806 | 2,043.31 | 47,544.66 |

At 1,000 documents the writer finished in 33.27 seconds, then the listener needed **49.54 more
seconds**. Summing `wall_us` across all 300 updates gives just 13.10 seconds spent converting
snapshots on the main thread, including 9.00 seconds in Java encoding and 4.02 seconds on the
.NET side. Even charging every conversion to the final drain cannot explain that delay. The
remaining time includes work outside the measured callback, potentially emulator delivery,
transport, SDK processing, scheduling, or the harness's post-conversion accounting. These data
cannot distinguish those costs or justify changing the wire protocol.

The same query at five writes/s lagged by 21 versions after the last response, taking another
6.02 seconds to finish. All five cases returned to zero active harness registrations after removal.
The full report includes conversion percentiles, achieved rates, display probes, memory and
reference counts. Estimated missed scheduler intervals cannot measure GPU presentations.

### Failed reverse sweep

Run `776fa8a1` started with 1,000 documents at five writes/s. Its 150 REST responses took 37.51 s
and final conversion took 62.11 s. At ten writes/s the 300 responses took 35.02 s. The observed
version was 90 of 301 at the last checkpoint and 233 at the 60-second convergence deadline.
The run failed and stopped before smaller cases. This timeout cannot establish permanent loss.
The failed case has no valid delivery summary or settled counters.

[Issue #133](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/133) tracks
reporting partial checkpoints when convergence times out. The 60-second deadline was unchanged
for every launch in this investigation.

## Paired repeats after load subsided

Both the [forward](repeat-forward.md) and [reverse](repeat-reverse.md) repeats delivered all
1,350 updates per run. Each case returned to zero active harness registrations after disposal.
The host's one-minute load average had fallen to 25.48 at the first launch. It rose to 120.94
by the end of that run and from 142.41 to 262.84 during the reverse run. CPU idle samples
dropped as low as zero. These runs reproduce the backlog in both orders under contention.
A quiet-host baseline is still missing.

| Documents | Target writes/s | Versions behind at final response, forward / reverse | Response to final conversion s, forward / reverse | p95 callback ms, forward / reverse |
|---|---:|---:|---:|---:|
| 10 | 10 | 1 / 1 | 0.008 / 0.002 | 3.00 / 2.57 |
| 100 | 10 | 1 / 1 | 0.078 / 0.046 | 18.07 / 17.19 |
| 500 | 10 | 2 / 2 | 0.196 / 0.103 | 33.25 / 34.30 |
| 1,000 | 10 | 151 / 138 | 37.249 / 25.428 | 55.94 / 55.00 |
| 1,000 | 5 | 2 / 2 | 0.349 / 0.367 | 55.39 / 54.76 |

The time differences above use the displayed checkpoint timestamps. At 1,000 documents and
ten writes/s, median latency rose from 2.15 to 35.48 seconds across the first and last
50 writes in the forward sweep, and from 2.61 to 23.48 seconds in reverse. Total measured
callback wall time for all 300 writes was 13.34 and 12.91 seconds respectively. This again
leaves substantial delay outside conversion. Estimated missed display intervals were 738 and
708. Even at five writes/s the same result size missed an estimated 414 and 397 intervals.

At 500 documents the reverse sweep briefly fell 16 versions behind before ending two behind.
At ten documents the reverse sweep achieved only 8.94 writes/s through convergence. The writer
itself took 33.46 seconds for 300 responses. Small final version distances alone cannot establish
throughput. For an interactive view, use the small page as a starting point, check end-to-end
latency and UI scheduling together, and keep 500–1,000 document results off frequently updated
screens until validated in the actual app.

## Conditions and reproduction

Follow the [workload instructions](../../../docs/mobile-workloads.md) at harness commit
[0fb671a](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/0fb671ac344a500727658305e63e866873ec7875).
The repeats used [223b65a](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/223b65ad9966d42ed5c8fa8022ccdd5c48bbad12)
with identical benchmark and timing code. All four runs used signed Release NativeAOT project references with direct buffers on a Pixel 9 Pro XL,
Android API 37, and a dedicated demo Firestore emulator on the Mac via USB reverse forwarding.
The loopback Firestore and hub ports were 8484 and 4504. The benchmark's verification passed on
all four launches. Private evidence includes the failed run under `pending`.

The 18-logical-CPU host's one-minute load average rose from 17.90 to 469.15 during the first run
and reached 996.60 in periodic samples across the original pair of launches and builds. A spot check reported
0.1% CPU idle. The phone reported nominal thermal status and battery saver off before each start.
The high load and fixed order of the first sweep confound query size with host contention.
Repeat both orders on an idle host before assigning a cause or making throughput claims.
