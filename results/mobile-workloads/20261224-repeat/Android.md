# repeat / peerless-direct

host load before: 111.04 127.83 148.46
host load after: 307.71 381.32 321.00

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| repeat-1 | 100 | update | 3000 | 13.37 / 17.76 / 20.88 | 93.60 / 142.98 / 203.53 | 361400 | 76574 |
| repeat-1 | 100 | secondary | 3000 | 1.27 / 1.62 / 1.80 | 79.75 / 128.86 / 190.03 | 19872 | 3828 |
| repeat-2 | 100 | update | 3000 | 13.29 / 17.50 / 20.86 | 92.02 / 141.52 / 184.36 | 361400 | 76574 |
| repeat-2 | 100 | secondary | 3000 | 1.23 / 1.58 / 5.40 | 78.03 / 127.94 / 169.58 | 19872 | 3828 |
| repeat-3 | 100 | update | 3000 | 14.13 / 18.53 / 21.61 | 91.88 / 143.46 / 196.84 | 361400 | 76574 |
| repeat-3 | 100 | secondary | 3000 | 0.57 / 1.07 / 1.53 | 93.29 / 145.20 / 198.51 | 19872 | 3828 |
| repeat-4 | 100 | update | 3000 | 14.22 / 18.25 / 21.37 | 90.58 / 135.92 / 152.57 | 361400 | 76574 |
| repeat-4 | 100 | secondary | 3000 | 0.54 / 1.07 / 1.51 | 92.12 / 137.53 / 155.26 | 19872 | 3828 |
| repeat-5 | 100 | update | 3000 | 14.15 / 18.74 / 22.02 | 89.75 / 136.90 / 150.66 | 361400 | 76574 |
| repeat-5 | 100 | secondary | 3000 | 0.54 / 1.07 / 1.50 | 91.46 / 138.58 / 155.43 | 19872 | 3828 |
| repeat-6 | 100 | update | 3000 | 13.36 / 17.66 / 20.85 | 91.71 / 141.02 / 181.41 | 361400 | 76574 |
| repeat-6 | 100 | secondary | 3000 | 1.25 / 1.57 / 1.69 | 77.59 / 126.28 / 167.44 | 19872 | 3828 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| repeat-1 | 100 | 607.26 | 4.94 | 3000/3000 | 3001 | 9 | 69548 | 244 | 75.00 |
| repeat-2 | 100 | 606.53 | 4.95 | 3000/3000 | 3001 | 9 | 68880 | 200 | 66.67 |
| repeat-3 | 100 | 607.03 | 4.94 | 3000/3000 | 3001 | 9 | 67410 | 236 | 75.00 |
| repeat-4 | 100 | 607.00 | 4.94 | 3000/3000 | 3001 | 9 | 67832 | 246 | 66.67 |
| repeat-5 | 100 | 606.55 | 4.95 | 3000/3000 | 3001 | 9 | 67785 | 269 | 66.67 |
| repeat-6 | 100 | 606.81 | 4.94 | 3000/3000 | 3001 | 9 | 67293 | 210 | 66.67 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| repeat-1 | 100 | 2.13 | 324/323/3 | 1676.6 | 687048 / 5626016 / 467912 | 15176256 / 15394480 / 15394480 | 80 / 96 / 86 |
| repeat-2 | 100 | 2.13 | 324/323/3 | 1679.3 | 658816 / 5484696 / 469488 | 15396432 / 15521088 / 15507008 | 86 / 96 / 86 |
| repeat-3 | 100 | 2.13 | 324/323/3 | 1720.8 | 661616 / 5580120 / 472848 | 15509248 / 15625072 / 15595984 | 86 / 96 / 86 |
| repeat-4 | 100 | 2.13 | 324/323/3 | 1629.6 | 663752 / 5580856 / 475808 | 15596880 / 15692160 / 15668480 | 86 / 96 / 86 |
| repeat-5 | 100 | 2.13 | 324/323/3 | 1733.7 | 666712 / 5586424 / 477624 | 15669504 / 15763088 / 15734320 | 86 / 96 / 86 |
| repeat-6 | 100 | 2.13 | 324/323/3 | 1682.4 | 668528 / 5563584 / 479536 | 15735216 / 15831280 / 15805984 | 86 / 96 / 86 |

## Native heap through disposal (bytes)

| Cycle | Last active | Disposed | After 30 s idle | Forced settle |
|---|---:|---:|---:|---:|
| repeat-1 | 15247024 | 15246768 | 15264608 | 15394480 |
| repeat-2 | 15508848 | 15508592 | 15518736 | 15507008 |
| repeat-3 | 15596560 | 15596240 | 15606912 | 15595984 |
| repeat-4 | 15673104 | 15672848 | 15679408 | 15668480 |
| repeat-5 | 15739344 | 15739088 | 15745696 | 15734320 |
| repeat-6 | 15807296 | 15807040 | 15806544 | 15805984 |

## Warmed medians

Each block covers 3,000 writes after discarding the first 3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.

| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |
|---|---:|---:|---:|---:|---:|---|
| Heap bytes | 3278932.0 | 3319552.0 | 3299176.0 | 3305584.0 | 3290840.0 | Review raw series |
| Native bytes | 15479328.0 | 15580072.0 | 15655160.0 | 15715296.0 | 15799400.0 | Investigate monotonic growth |
| References | 94.0 | 94.0 | 94.0 | 94.0 | 94.0 | Review raw series |
