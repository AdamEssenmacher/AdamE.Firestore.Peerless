# Physical phone workloads on December 23, 2026

**Start with a page of ten visible documents for a frequently changing list.** Profile the slowest
supported phone with the actual app rendering its results before raising that limit. At a target of
ten writes per second, ten documents took about 2.4 ms or less at p95 to convert on these two phones.
At 100 documents conversion alone took 17.62 ms at p95 on the Pixel and 9.06 ms on the iPhone.
A 60 Hz frame allows 16.7 ms for the entire UI. Narrow the query, page on demand and move large
text and binary fields outside hot result sets. One 512 KiB string allocated over 1 MiB per conversion.

We ran Release NativeAOT benchmarks from [1975207](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/1975207e6eec01f7f33db45af02b4b258c684489)
on a Pixel 9 Pro XL (API 37) and iPhone SE, second generation (iOS 27.2.1). Both Peerless matrices
observed **2,880 of 2,880 writes** across 18 cases, with five offline and online cycles at each of
four query sizes. The [Pixel report](android-matrix.md) and [iPhone report](ios-matrix.md) include
the full 1, 5 and 10 writes/s results, display intervals, allocator samples, reference counts and GC
statistics. These apps use project references. They measure this harness on these devices and do
not establish NuGet candidate qualification or general device limits.

## Sustained update rates

These p95 times in milliseconds cover a target of ten writes per second. Each write changes one
document. Latency includes the REST client, network path, local Firestore emulator, listener
delivery and conversion. Achieved Hz divides writes by elapsed time through final convergence.

| Query | Pixel Hz | Pixel callback | Pixel latency | SE Hz | SE callback | SE latency |
|---|---:|---:|---:|---:|---:|---:|
| 10 documents | 9.83 | 2.41 | 58.16 | 9.54 | 2.33 | 30.21 |
| 100 documents | 9.82 | 17.62 | 132.98 | 9.55 | 9.06 | 56.49 |
| 500 documents | 9.80 | 35.46 | 202.68 | 9.57 | 13.39 | 77.28 |
| 1,000 documents | 7.60 | 48.29 | 8,057.11 | 9.55 | 27.32 | 130.95 |
| One 512 KiB string | 9.80 | 16.90 | 128.03 | 9.58 | 2.87 | 57.13 |
| Ten 64 KiB blobs | 9.80 | 9.14 | 202.26 | 9.57 | 3.69 | 52.54 |

### The last version can arrive too late for a live UI

At 1,000 documents and a target of ten writes/s the Pixel delivered every version, yet the last
write took **9.02 seconds** to reach completed conversion. Estimated missed display intervals
were 507 on the Pixel and 257 on the SE, with maximum gaps of 116.67 and 50.00 ms. The SE kept
latency relatively flat while still missing display intervals. At five writes/s the Pixel's p95
latency was 329.49 ms and estimated missed intervals were 399.

| Median write latency in ms | Writes 1–50 | 51–100 | 101–150 | 151–200 | 201–250 | 251–300 |
|---|---:|---:|---:|---:|---:|---:|
| Pixel | 1,169.84 | 1,969.99 | 3,030.16 | 4,624.62 | 5,834.71 | 7,879.31 |
| SE | 119.16 | 120.32 | 117.81 | 118.17 | 118.59 | 121.41 |

To reproduce this table, take `normal-10` rows with size 1000 and kind `update`. Group by
`(seq - 2) // 50` and average the two central latency values in each sorted group of 50.
Android calls this column `write_to_done_ms` and iOS calls it `write_to_callback_ms`. Both end
at completed conversion. The totals show a growing queue somewhere along the Pixel path. They
cannot isolate transport, SDK scheduling or conversion costs. Track the investigation in
[#126](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/126) under
[#86](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/86). Avoid this query
shape and rate pending controlled repeats.

## Unchanged metadata snapshots

Each confirmation still carried the full snapshot. These medians cover five server confirmations
after reconnecting at each query size. The frame and allocation counts matched across platforms.
Frame sizes measure bytes crossing the in-process bridge.

| Documents | Frame bytes | Managed bytes | Pixel conversion ms | SE conversion ms |
|---|---:|---:|---:|---:|
| 10 | 7,622 | 37,840 | 2.42 | 0.99 |
| 100 | 76,574 | 361,400 | 6.30 | 3.48 |
| 500 | 384,975 | 1,805,800 | 18.86 | 11.78 |
| 1,000 | 771,471 | 3,611,288 | 31.31 | 26.07 |

At 1,000 documents one cache transition followed by one server confirmation added 1,542,942
bridge bytes. Each callback can exceed a 60 Hz frame budget even before presentation. Enable
metadata events only where the UI needs them. The cost warrants a reuse experiment for large
queries in [#65](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/65).
This workload toggles connectivity and cannot quantify local write acknowledgments.

A prototype should start each registration with a full frame. Only reuse immutable field values
when the native SDK proves the document data and order unchanged for the immediately preceding
snapshot. Carry query and per-document metadata on each delivery and reconstruct complete
snapshots for callers retaining earlier versions. Require a matching registration generation
and base sequence, and fall back to a full frame on any ambiguity or replacement. Measure retained
memory, latency and correctness through reconnects, pending writes and replacement before changing
the protocol. Metadata reuse alone would leave the ordinary changed-document backlog unaddressed.

## Sustained listeners and disposal

The [Pixel soak](android-soak.md) ran 3,636.33 seconds and the [SE soak](ios-soak.md) ran
3,693.51 seconds. Each used a 100-document query plus an overlapping limit-five query, replacing
the latter 59 times. Both listeners on both phones observed all 18,000 updates and converged on
version 18,001. Each phone recorded two active harness registrations at all 360 regular samples,
and zero before attachment and after disposal. Replacement checks waited for server confirmation.

The Pixel primary reached 647.68 ms worst latency and the SE reached 2,123.71 ms. Two SE primary
updates took more than one second. On the slowest SE update (version 15,330) the secondary also
took 2,116.71 ms, while conversions took 6.93 and 0.43 ms respectively. The next primary update
arrived in 49.92 ms. This does not locate the delay, but it rules out conversion alone as the
explanation. The Pixel had 1,228 estimated missed intervals over the hour and the SE had zero.
These scheduling probes cannot measure actual GPU presentation or the rendering cost of an app.

### Resource counters

The following points come from the workload's `resource` rows. Active follows initial deliveries,
end follows final convergence before removal, and settled follows removal and forced collections.

| Device and metric | Before | Active | End | Settled |
|---|---:|---:|---:|---:|
| Pixel managed heap B | 655,192 | 1,274,176 | 1,529,808 | 434,496 |
| Pixel native heap allocated B | 15,191,856 | 15,192,960 | 15,416,144 | 15,533,904 |
| Pixel JNI globals | 80 | 86 | 92 | 86 |
| SE managed heap B | 902,000 | 1,555,784 | 3,948,064 | 641,656 |
| SE Darwin malloc in use B | 4,156,016 | 5,277,232 | 5,284,992 | 4,592,080 |
| SE Apple peer entries | 5 | 5 | 6 | 5 |

**Android native allocation needs investigation before closing [#85](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/85).**
From block two to six, the median rose 146,800 bytes. Individual values fluctuated, with 196
decreases over 359 sample transitions. Removing every sixth regular sample to exclude replacement
boundaries still gives increasing warmed medians of 15,252,456, 15,276,096, 15,305,584, 15,351,544
and 15,398,872 bytes. The final settled value was 342,048 bytes above the pre-listen value,
including a 117,760-byte rise between end and settled.

The separate settled CSV measures globals before the subsequent reporting code. On the Pixel it
shows 74 to 86 globals, zero weak globals throughout both settle points, and 22 to 24 surfaced
peers. The independent Pixel matrix also started at 74 globals, rose to 80 after metadata and
settled at 86 globals and 24 surfaced peers after each of the 18 paced cases. That is consistent
with a fixed warm-up cost but cannot establish ownership of those globals. On the SE the settled
CSV showed the same five live peers before and after. Its warmed native medians fluctuated and
settled allocation remained 436,064 bytes above the cold baseline.

Both managed heaps settled below their initial levels. The harness allocates a fixed 18,002-element
managed timestamp array, bounds each listener queue at 256 entries and streams samples to files.
It does not retain an expanding result history. The counters include the REST writer, SDK, runtime,
display probe and output code. They do not measure process RSS or attribute allocations to specific
listeners. Zero harness registrations establishes balanced disposal calls only.

Repeat on an idle host with native allocation tracing and multiple settle points in one process.
Compare an identical writer and display probe with no listeners, two fixed listeners, and then
replacements. Check whether native allocations plateau after warm-up and identify retained stacks
before attributing the growth to a particular component.

## Incomplete ordinary Firebase binding controls

These independent `peered` launches passed startup verification but timed out waiting for
version 151 at a target of five writes/s. The partial results below are diagnostic only. Neither
control reached the ten-write/s cases or produced a passing matrix report.

| Device and run | Documents at timeout | Last version at 60 s convergence deadline | Last version in partial CSV | Its latency | Host one-minute load before / after |
|---|---:|---:|---:|---:|---:|
| Pixel `01caf1d6` | 1,000 | 46 | 46 | 81.07 s | 305.99 / 117.47 |
| SE `8fa6f164` | 500 | 100 | 119 | 85.02 s | 109.34 / 116.69 |

The deadline begins after the writer finishes. Cleanup drains queued events, so the CSV can
advance beyond the version captured by the exception. The Pixel took 85.12 s for the preceding
500-document, 150-write case. Both controls had already taken about 49.4 s for 30 writes at
1,000 documents and a target of one write/s. Repeat these controls independently before drawing
comparative conclusions.

## Reproduction and limitations

Follow the [workload setup](../../../docs/mobile-workloads.md) at the linked harness commit.
For the additional per-block tables, use this evidence revision's `scripts/summarize-workload.py`
on the completed result directories. Keep private the raw samples, device output and launch
details, including failed results under `pending`. The report links above contain only aggregates,
short run identifiers, platform metadata and host load averages.

Use a fresh dedicated Firestore emulator per platform and the demo project. In separate temporary
configs derived from `firebase.json`, set Firestore, hub, logging and websocket ports to
8484/4504/4604/9154 for Android and 8787/4507/4607/9157 for iOS. Use loopback for Android
and bind Firestore and its hub to the Mac's reachable LAN address for the SE on a trusted test
network. Stop the emulators after testing. Supply the iOS signing environment from the setup
guide. Run these commands in separate shells with staggered starts, keeping the app in the foreground.

```bash
# Android via adb reverse
export ALLOW_DEVICE=1 FIRESTORE_PORT=8484 FIREBASE_HUB_PORT=4504
scripts/run-workload.sh android "$ANDROID_SERIAL" matrix peerless
scripts/run-workload.sh android "$ANDROID_SERIAL" soak peerless
scripts/run-workload.sh android "$ANDROID_SERIAL" matrix peered
```

```bash
# iPhone via Wi-Fi
export FIRESTORE_PORT=8787 FIREBASE_HUB_PORT=4507
scripts/run-workload.sh iphone "$IPHONE_UDID" matrix peerless
scripts/run-workload.sh iphone "$IPHONE_UDID" soak peerless
scripts/run-workload.sh iphone "$IPHONE_UDID" matrix peered
```

These single runs overlapped on one Mac with variable load. The one-minute load average reached
124.46 during the Pixel matrix and 389.57 at the end of its soak. The two devices used different
transports. No refresh rate was forced. Pixel battery saver was off at run boundaries and spot
thermal status checks read zero. SE thermal and power modes were unrecorded. Controls ran last.
Repeat on an idle host in alternating order before making speed comparisons. The 30-second cases
use serialized REST requests paced to a target. They cannot establish sustained ten-write/s capacity
or predict production network latency.
