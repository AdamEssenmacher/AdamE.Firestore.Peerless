# iOS soak / peerless

Run `d26814fa`. Host load averages (1, 5 and 15 minutes) went from 101.49 69.89 57.24 to 51.18 90.92 106.08.

Device iPhone iOS 27.2.1 Arm64 simulator=False model=device. Native memory uses Darwin malloc size_in_use bytes.
Its 61 query listeners got what an app's get, changes-only frames: 36060 of them and 61 full frames, and 0 frames the app was not shown (as many callbacks that did not run).

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| soak-5 | 100 | update | 18000 | 0.15 / 0.24 / 0.33 | 43.82 / 62.18 / 89.16 | 6304 | 796 |
| soak-5 | 100 | secondary | 18000 | 0.23 / 0.40 / 0.45 | 43.55 / 61.94 / 88.91 | 5544 | 796 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| soak-5 | 100 | 3687.48 | 4.88 | 18000/18000 | 18001 | 59 | 221233 | 0 | 16.81 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| soak-5 | 100 | 0.42 | 396/35/5 | 424.0 | 898768 / 6243336 / 650072 | 4086816 / 5573824 / 4544784 | 5 / 7 / 5 |

## Soak delivery by write number

Each block includes 3,000 writes, beginning with the warm-up block. Latency covers observed updates only. Empty blocks have no measured latency.

| Writes | Listener | Updates | p50 / p95 / p99 ms | Max ms |
|---|---|---:|---|---:|
| 1–3000 | update | 3000 | 44.51 / 65.02 / 92.13 | 285.92 |
| 1–3000 | secondary | 3000 | 44.26 / 64.81 / 91.89 | 285.66 |
| 3001–6000 | update | 3000 | 44.18 / 60.69 / 82.07 | 378.54 |
| 3001–6000 | secondary | 3000 | 43.91 / 60.44 / 81.83 | 378.33 |
| 6001–9000 | update | 3000 | 43.74 / 59.74 / 83.11 | 411.31 |
| 6001–9000 | secondary | 3000 | 43.48 / 59.41 / 82.89 | 411.09 |
| 9001–12000 | update | 3000 | 43.25 / 61.02 / 87.48 | 303.11 |
| 9001–12000 | secondary | 3000 | 42.98 / 60.78 / 87.22 | 302.86 |
| 12001–15000 | update | 3000 | 44.08 / 65.89 / 104.81 | 675.70 |
| 12001–15000 | secondary | 3000 | 43.82 / 65.64 / 104.54 | 675.45 |
| 15001–18000 | update | 3000 | 43.35 / 59.49 / 82.91 | 226.02 |
| 15001–18000 | secondary | 3000 | 43.06 / 59.19 / 82.55 | 225.74 |

## Warmed medians

Each block covers 3,000 writes after discarding the first 3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.

| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |
|---|---:|---:|---:|---:|---:|---|
| Heap bytes | 4041504.0 | 4038888.0 | 4082320.0 | 4154048.0 | 4058420.0 | Review raw series |
| Native bytes | 5342088.0 | 5324696.0 | 5334160.0 | 5322488.0 | 5322872.0 | Review raw series |
| References | 7.0 | 7.0 | 7.0 | 7.0 | 7.0 | Review raw series |
