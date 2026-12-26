# Android soak / peerless-direct

Run `891cd31d`. Host load averages (1, 5 and 15 minutes) went from 25.43 39.82 46.11 to 44.02 68.76 86.41.

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.
Its 61 query listeners got what an app's get, changes-only frames: 36060 of them and 61 full frames, and 0 frames the app was not shown (as many callbacks that did not run).

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| soak-5 | 100 | update | 18000 | 0.55 / 0.66 / 0.75 | 75.52 / 122.32 / 140.77 | 6304 | 796 |
| soak-5 | 100 | secondary | 18000 | 0.68 / 1.07 / 1.23 | 74.71 / 121.50 / 139.68 | 5544 | 796 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| soak-5 | 100 | 3638.74 | 4.95 | 18000/18000 | 18001 | 59 | 417759 | 43 | 50.00 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| soak-5 | 100 | 0.43 | 395/35/4 | 1505.1 | 700856 / 5294368 / 474400 | 15086880 / 15167600 / 15144208 | 80 / 96 / 86 |

## Soak delivery by write number

Each block includes 3,000 writes, beginning with the warm-up block. Latency covers observed updates only. Empty blocks have no measured latency.

| Writes | Listener | Updates | p50 / p95 / p99 ms | Max ms |
|---|---|---:|---|---:|
| 1–3000 | update | 3000 | 76.03 / 122.50 / 134.49 | 266.20 |
| 1–3000 | secondary | 3000 | 75.20 / 121.64 / 133.56 | 265.35 |
| 3001–6000 | update | 3000 | 75.49 / 121.98 / 132.85 | 517.09 |
| 3001–6000 | secondary | 3000 | 74.70 / 121.15 / 131.68 | 516.10 |
| 6001–9000 | update | 3000 | 74.66 / 121.11 / 133.24 | 271.99 |
| 6001–9000 | secondary | 3000 | 73.84 / 120.25 / 132.48 | 271.26 |
| 9001–12000 | update | 3000 | 76.80 / 123.63 / 151.96 | 752.82 |
| 9001–12000 | secondary | 3000 | 76.00 / 122.85 / 150.65 | 752.08 |
| 12001–15000 | update | 3000 | 75.00 / 121.58 / 130.75 | 251.37 |
| 12001–15000 | secondary | 3000 | 74.21 / 120.68 / 129.95 | 250.47 |
| 15001–18000 | update | 3000 | 75.58 / 123.51 / 158.18 | 572.00 |
| 15001–18000 | secondary | 3000 | 74.79 / 122.62 / 157.31 | 571.15 |

## Warmed medians

Each block covers 3,000 writes after discarding the first 3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.

| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |
|---|---:|---:|---:|---:|---:|---|
| Heap bytes | 3183800.0 | 3305928.0 | 3263084.0 | 3362036.0 | 3367800.0 | Review raw series |
| Native bytes | 15114776.0 | 15124240.0 | 15135688.0 | 15146056.0 | 15155480.0 | Investigate monotonic growth |
| References | 94.0 | 95.0 | 94.0 | 94.0 | 95.0 | Review raw series |
