# Android listener disposal and forced GC on December 24, 2026

The large native heap increase moved from the fixed phase to the replacement
phase when we reversed their order. In all three fresh processes the increase
occurred at the first forced collection **after** disposing of the first pair,
after 30 seconds of idle observation. Disposal itself reduced the native heap
counter by 320 bytes in each of the six listener phases.

## Measurement

One Pixel 9 Pro XL running Android API 37 arm64 used the signed .NET 11.0.1
Release NativeAOT benchmark at [0cddaec](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/0cddaec7dbd54f68678ea012eab423fc1874ca60)
with project references and direct buffer delivery. The APK SHA-256 was
`c705b886dde86310bac0f15e01ddd425eaa80e59fcb0d18d16cae00d947c8db7`
for all three launches. Follow the [study procedure](../../../docs/android-memory.md)
using an isolated demo emulator. The active phase order was replace, fixed,
writer. Use the CSV for individual samples and the linked reports for delivery,
display intervals, durations and heap changes.

| Profile | Blocks per phase | Forced GC at block end | Measured host load, min / median / max | Median CPU idle |
|---|---:|---|---:|---:|
| [short-reverse](short-reverse.md) · [CSV](short-reverse.csv) | 4 | Yes | 6.76 / 12.39 / 24.92 | 50% |
| [short-deferred](short-deferred.md) · [CSV](short-deferred.csv) | 4 | No | 15.08 / 27.66 / 45.51 | 16% |
| [hour-deferred](hour-deferred.md) · [CSV](hour-deferred.csv) | 20 | No | 13.00 / 73.00 / 487.25 | 4% |

Host sampling used `iostat -C -w 30` during each launcher invocation, including
build and install. Exclude the first cumulative reading, then use the one-minute
load and CPU idle columns (17, 17 and 126 samples). The host has 18 logical
CPUs. Contention varied, especially during the long run. Avoid timing or CPU
efficiency comparisons between runs.

## When the native heap changed

Process native heap allocated bytes. Disposal compares the last block to
`idle-0`, idle compares `idle-0` to `idle-3`, and forced compares `idle-3`
to `removed-1`. Each forced settle requests three rounds of managed and Java
collection. The final column counts Gen 2 collections between the baseline
and the last block, including scheduled block settles where enabled.

| Profile | Phase | Disposal | Idle | Forced | Active Gen 2 |
|---|---|---:|---:|---:|---:|
| short-reverse | replace | −320 | −96 | +149,488 | 24 |
| short-reverse | fixed | −320 | −96 | −128 | 24 |
| short-deferred | replace | −320 | +6,528 | +155,120 | 0 |
| short-deferred | fixed | −320 | +10,640 | −10,672 | 0 |
| hour-deferred | replace | −320 | −27,152 | +167,184 | 6 |
| hour-deferred | fixed | −320 | −30,912 | +32 | 6 |
| hour-deferred | writer | −64 | 0 | −11,440 | 0 |

This timing is consistent with the [earlier native trace](../20261224-android-memory/README.md)
that attributed most of a similar increase to the NativeAOT GC bridge.
Deferring scheduled collection throughout the active phase did not remove
the step. The new runs did not record stacks. These deltas span entire
intervals and cannot attribute each allocation to a particular API call.

## Sustained delivery and remaining uncertainty

The hour run completed 18,000 writes over 3,638.25 active seconds at a target
of five writes per second. Both listeners delivered 6,000 updates each in
each listener phase. All 19 replacements replayed the required version. The
two short runs each delivered 600 updates per listener in both phases and
verified one replacement. Every phase finished with zero tracked registrations,
82 global references, zero weak references and 24 surfaced peers.

Native heap medians in bytes for consecutive groups of five unforced block ends:

| Phase | 1–5 | 6–10 | 11–15 | 16–20 | Median after forced settles |
|---|---:|---:|---:|---:|---:|
| replace | 15,179,648 | 15,184,208 | 15,189,424 | 15,223,040 | 15,377,872 |
| fixed | 15,390,592 | 15,395,536 | 15,392,832 | 15,393,792 | 15,382,560 |
| writer | 15,384,192 | 15,392,608 | 15,392,704 | 15,403,280 | 15,391,840 |

The first phase's warmed block medians still rose by 38,832 bytes. The
second phase fell by 1,744 bytes and the writer alone rose by 10,672.
After the first phase's forced settles, the last two post-disposal medians
added 13,968 bytes in total. A long run in one order cannot distinguish
cache warmup from retained listener allocations. Keep [#85](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/85)
open for a quiet repeat on the same candidate on both platforms. Compare
replacement early and late with the same collection policy and repeat
listener phases in one process to test whether growth continues.
