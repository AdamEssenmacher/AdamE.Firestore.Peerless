# Virtual workload results for December 19, 2026

For a frequently updated list, start by measuring **10 to 100 visible documents**. At 100 documents
the p95 time spent converting a snapshot was below 3 ms on both virtual targets at a target of ten writes
per second. At 1,000 it was 11.81 ms on Android and 14.09 ms on iOS, before any app rendering.
That leaves little time in a 16.7 ms display interval. Page or narrow the query before increasing the update
rate. Validate this choice on the slowest supported phone with the actual app rendering the result.

These are exploratory runs from [102275e](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/102275e8d0d665256f3eb1d5dd6c0578823a33e5).
They used Release NativeAOT project references on an Android API 36 arm64 emulator and an iPhone 16 simulator
running iOS 27.2. They cannot qualify a NuGet release or establish a phone limit. Each Peerless run delivered
all 2,880 writes across 18 paced cases and completed five offline and online cycles at each of four result sizes.

## Metadata cost

An unchanged result still crossed the bridge in full. Both platforms produced these median frame sizes and
managed allocation counts for an unchanged server confirmation. The initial and cache callbacks at 1,000
documents had the same size and allocation as the confirmations.

| Documents | Frame bytes | Allocated bytes | Android median ms | iOS median ms |
|---:|---:|---:|---:|---:|
| 10 | 7,622 | 37,840 | 0.21 | 0.16 |
| 100 | 76,574 | 361,400 | 1.15 | 1.21 |
| 500 | 384,975 | 1,805,800 | 5.44 | 5.94 |
| 1,000 | 771,471 | 3,611,288 | 9.95 | 13.12 |

Subscribe to metadata changes when the view needs cache or pending-write state. Keep that result narrow.
A disconnect and reconnect at 1,000 documents added two frames totaling 1,542,942 bytes across the native
bridge. These are in-process bytes. The test exercises network toggles and cannot quantify local write
acknowledgments. Measure on phones before deciding whether to optimize the wire format. Any reuse scheme
would need to preserve complete snapshots, document metadata and the first delivery after replacement.

## Paced writes

At the 10/s target these are p95 callback and write-to-conversion times in milliseconds. The latter includes
the in-app REST client and the Firestore emulator. Every update changes one document.

| Query | Median frame bytes | Android callback | Android latency | iOS callback | iOS latency |
|---|---:|---:|---:|---:|---:|
| 10 documents | 7,632 | 0.44 | 10.37 | 0.53 | 4.66 |
| 100 documents | 76,674 | 1.64 | 18.45 | 2.50 | 12.06 |
| 500 documents | 385,475 | 6.33 | 53.51 | 8.14 | 30.33 |
| 1,000 documents | 772,471 | 11.81 | 99.22 | 14.09 | 52.41 |
| One 512 KiB string | 525,079 | 1.26 | 39.31 | 0.94 | 8.36 |
| Ten 64 KiB blobs | 663,092 | 0.76 | 44.02 | 1.22 | 9.08 |

The achieved rates across these six cases were **9.72–9.82/s on Android and 9.62–9.64/s on iOS**.
These are writes divided by elapsed time including final convergence. The writer serializes requests,
so these cases do not demonstrate a sustained 10/s service level.

The Android 500-document case had a 454.58 ms p99 latency and a 133.33 ms maximum display scheduling gap.
It still delivered 300/300 updates. Recheck tail stalls under controlled load on the Pixel. Keep large content
outside a hot list query when possible. Even one large text document allocated over 1 MiB per callback.

## Incomplete ordinary binding controls

Both ordinary binding runs failed at the 1,000-document, 5/s target. The rows below describe only
the partial artifacts retained for diagnosis. Neither control produced a passing matrix summary.

| Ordinary binding | 500 documents at 5/s, time for 150 updates | 1,000 documents at 5/s, last recorded update | Latency of that update |
|---|---:|---:|---:|
| Android | 49.89 s | 120 of 150, version 121 | 125.42 s |
| iOS | 67.21 s | 150 of 150, version 151 | 107.62 s |

At 500 documents, effective throughput including final convergence was 3.01/s on Android and
2.23/s on iOS against the 5/s target. Neither failed 1,000-document case had a completed delivery
record from which to calculate an achieved rate.

The Android error identifies a timeout posting to the UI thread during shutdown. The shutdown error
may have obscured a previous failure. On iOS, waiting for the final version exceeded the 60-second
deadline. The final version appeared in the CSV during cleanup. The ordinary binding conversions
fell behind the write stream well before the failed case. The host's one-minute load average went from
6.67 to 5.17 on Android and 5.33 to 4.66 on iOS. The 10/s cases were never reached for these controls.

The follow-up harness change preserves the triggering exception if cleanup also fails and includes the
last version in convergence timeouts. It does not change these outcomes. Repeat the failed controls
independently on phones, starting with smaller queries. Check end-to-end latency as well as version counts.
Reaching a final version long after traffic stops is inadequate for a live UI.

## Reproduction and limitations

Follow the [workload instructions](../../../docs/mobile-workloads.md). Run
`scripts/run-workload.sh android "$SERIAL" matrix both` and
`scripts/run-workload.sh ios "$UDID" matrix both` with separate fresh virtual targets and dedicated
demo Firestore emulators. These runs used Firestore and hub ports 8181 and 4402 on Android, 8281 and
4403 on iOS. The two platforms shared a Mac and overlapped. A build was still active during part of
the Android run. One-minute host load averages fell from 135.73 to 6.47 on Android and 81.84 to 5.33
on iOS during the Peerless runs. Ordinary bindings ran second. This ordering and changing host load prevent
a controlled speed comparison. Repeat on idle hardware and alternate order across replicas.

Full summaries include the achieved write rates, per-case percentiles, display scheduling gaps and process
resources. Display intervals estimate scheduling stalls and cannot establish GPU frame drops. Raw app and
host logs stay private.

- [Android Peerless](android-peerless.md)
- [iOS Peerless](ios-peerless.md)

Physical matrices on a common candidate and hour-long concurrent listener runs remain outstanding for
[#65](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/65),
[#85](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/85) and
[#86](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/86).
