# iOS soak / peerless

Run `b924a312`. Host load averages (1, 5 and 15 minutes) went from 9.63 17.72 27.24 to 117.47 100.25 90.25.

Device iPhone iOS 27.2.1 Arm64 simulator=False model=device. Native memory uses Darwin malloc size_in_use bytes.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| soak-5 | 100 | update | 18000 | 6.94 / 9.21 / 9.87 | 53.30 / 81.28 / 116.33 | 361400 | 76374 |
| soak-5 | 100 | secondary | 18000 | 0.50 / 0.65 / 0.71 | 46.06 / 74.16 / 109.14 | 19872 | 3818 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| soak-5 | 100 | 3693.51 | 4.87 | 18000/18000 | 18001 | 59 | 221595 | 0 | 16.82 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| soak-5 | 100 | 2.10 | 1948/974/19 | 4024.5 | 902000 / 7982272 / 641656 | 4156016 / 5675488 / 4592080 | 5 / 7 / 5 |

## Soak delivery by write number

Each block includes 3,000 writes, beginning with the warm-up block. Latency covers observed updates only. Empty blocks have no measured latency.

| Writes | Listener | Updates | p50 / p95 / p99 ms | Max ms |
|---|---|---:|---|---:|
| 1–3000 | update | 3000 | 52.03 / 68.50 / 88.39 | 630.22 |
| 1–3000 | secondary | 3000 | 44.80 / 61.21 / 80.89 | 623.33 |
| 3001–6000 | update | 3000 | 51.83 / 65.04 / 76.29 | 590.73 |
| 3001–6000 | secondary | 3000 | 44.64 / 57.64 / 69.17 | 583.87 |
| 6001–9000 | update | 3000 | 51.73 / 70.43 / 115.06 | 371.64 |
| 6001–9000 | secondary | 3000 | 44.39 / 62.98 / 106.92 | 362.12 |
| 9001–12000 | update | 3000 | 56.83 / 95.59 / 133.29 | 1079.65 |
| 9001–12000 | secondary | 3000 | 49.57 / 88.29 / 126.44 | 1071.60 |
| 12001–15000 | update | 3000 | 54.06 / 78.70 / 102.09 | 564.47 |
| 12001–15000 | secondary | 3000 | 46.73 / 71.50 / 94.69 | 555.54 |
| 15001–18000 | update | 3000 | 55.91 / 96.37 / 153.04 | 2123.71 |
| 15001–18000 | secondary | 3000 | 48.65 / 88.92 / 144.62 | 2116.71 |

## Warmed medians

Each block covers 3,000 writes after discarding the first 3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.

| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |
|---|---:|---:|---:|---:|---:|---|
| Heap bytes | 4548288.0 | 4911604.0 | 4623880.0 | 4461712.0 | 4542416.0 | Review raw series |
| Native bytes | 5350648.0 | 5338296.0 | 5360936.0 | 5427680.0 | 5401408.0 | Review raw series |
| References | 7.0 | 7.0 | 7.0 | 7.0 | 7.0 | Review raw series |
