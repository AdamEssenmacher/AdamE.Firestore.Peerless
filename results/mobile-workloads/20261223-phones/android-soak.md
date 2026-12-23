# Android soak / peerless-direct

Run `36156186`. Host load averages (1, 5 and 15 minutes) went from 10.24 21.70 32.29 to 389.57 167.19 89.82.

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| soak-5 | 100 | update | 18000 | 13.88 / 18.51 / 21.38 | 90.34 / 136.29 / 158.51 | 361400 | 76374 |
| soak-5 | 100 | secondary | 18000 | 0.55 / 1.06 / 1.54 | 91.88 / 137.92 / 161.69 | 19872 | 3818 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| soak-5 | 100 | 3636.33 | 4.95 | 18000/18000 | 18001 | 59 | 412133 | 1228 | 83.33 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| soak-5 | 100 | 2.13 | 1946/1945/19 | 10200.0 | 655192 / 5663968 / 434496 | 15191856 / 15533904 / 15533904 | 80 / 97 / 86 |

## Soak delivery by write number

Each block includes 3,000 writes, beginning with the warm-up block. Latency covers observed updates only. Empty blocks have no measured latency.

| Writes | Listener | Updates | p50 / p95 / p99 ms | Max ms |
|---|---|---:|---|---:|
| 1–3000 | update | 3000 | 89.83 / 135.89 / 153.98 | 348.27 |
| 1–3000 | secondary | 3000 | 91.39 / 137.53 / 154.87 | 349.02 |
| 3001–6000 | update | 3000 | 91.00 / 135.74 / 149.05 | 592.25 |
| 3001–6000 | secondary | 3000 | 92.62 / 137.31 / 150.85 | 593.89 |
| 6001–9000 | update | 3000 | 90.68 / 135.37 / 142.46 | 220.91 |
| 6001–9000 | secondary | 3000 | 92.19 / 137.00 / 144.58 | 222.06 |
| 9001–12000 | update | 3000 | 88.84 / 135.62 / 162.04 | 419.69 |
| 9001–12000 | secondary | 3000 | 90.45 / 137.22 / 162.77 | 420.53 |
| 12001–15000 | update | 3000 | 91.38 / 138.62 / 167.81 | 396.67 |
| 12001–15000 | secondary | 3000 | 92.95 / 140.63 / 169.79 | 397.91 |
| 15001–18000 | update | 3000 | 91.13 / 136.88 / 173.27 | 647.68 |
| 15001–18000 | secondary | 3000 | 92.68 / 138.47 / 174.00 | 648.32 |

## Warmed medians

Each block covers 3,000 writes after discarding the first 3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.

| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |
|---|---:|---:|---:|---:|---:|---|
| Heap bytes | 3377556.0 | 3414248.0 | 3371560.0 | 3411564.0 | 3384836.0 | Review raw series |
| Native bytes | 15252456.0 | 15275488.0 | 15306208.0 | 15351544.0 | 15399256.0 | Investigate monotonic growth |
| References | 95.0 | 94.0 | 95.0 | 95.0 | 95.0 | Review raw series |
