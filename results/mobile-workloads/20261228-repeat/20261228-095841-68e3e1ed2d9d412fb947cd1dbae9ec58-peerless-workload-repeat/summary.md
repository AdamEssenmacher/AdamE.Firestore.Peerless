# repeat / peerless

host load before:  9:59  up 21:25, 1 user, load averages: 29.93 52.41 105.65
host load after: 11:04  up 22:31, 1 user, load averages: 461.53 252.83 193.81

Device iPhone iOS 27.2.1 Arm64 simulator=False model=device. Native memory uses Darwin malloc size_in_use bytes.
Its 66 query listeners got what an app's get, changes-only frames: 36060 of them and 66 full frames, and 0 frames the app was not shown (as many callbacks that did not run).

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| repeat-1 | 100 | update | 3000 | 0.15 / 0.24 / 0.33 | 45.77 / 77.03 / 132.34 | 6304 | 798 |
| repeat-1 | 100 | secondary | 3000 | 0.27 / 0.40 / 0.44 | 45.49 / 76.77 / 132.04 | 5544 | 798 |
| repeat-2 | 100 | update | 3000 | 0.15 / 0.24 / 0.32 | 43.68 / 63.78 / 94.69 | 6304 | 798 |
| repeat-2 | 100 | secondary | 3000 | 0.22 / 0.39 / 0.44 | 43.42 / 63.56 / 94.42 | 5544 | 798 |
| repeat-3 | 100 | update | 3000 | 0.15 / 0.24 / 0.33 | 44.39 / 74.41 / 113.81 | 6304 | 798 |
| repeat-3 | 100 | secondary | 3000 | 0.23 / 0.38 / 0.44 | 44.13 / 74.16 / 113.56 | 5544 | 798 |
| repeat-4 | 100 | update | 3000 | 0.15 / 0.25 / 0.33 | 45.78 / 77.20 / 125.52 | 6304 | 798 |
| repeat-4 | 100 | secondary | 3000 | 0.24 / 0.40 / 0.45 | 45.51 / 76.91 / 125.00 | 5544 | 798 |
| repeat-5 | 100 | update | 3000 | 0.15 / 0.24 / 0.32 | 42.67 / 62.33 / 83.14 | 6304 | 798 |
| repeat-5 | 100 | secondary | 3000 | 0.22 / 0.40 / 0.45 | 42.41 / 61.88 / 82.89 | 5544 | 798 |
| repeat-6 | 100 | update | 3000 | 0.15 / 0.24 / 0.33 | 44.13 / 66.75 / 94.23 | 6304 | 798 |
| repeat-6 | 100 | secondary | 3000 | 0.22 / 0.39 / 0.45 | 43.87 / 66.47 / 93.95 | 5544 | 798 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| repeat-1 | 100 | 615.38 | 4.88 | 3000/3000 | 3001 | 9 | 36919 | 0 | 16.81 |
| repeat-2 | 100 | 614.96 | 4.88 | 3000/3000 | 3001 | 9 | 36894 | 0 | 16.85 |
| repeat-3 | 100 | 618.29 | 4.85 | 3000/3000 | 3001 | 9 | 37094 | 0 | 16.81 |
| repeat-4 | 100 | 615.08 | 4.88 | 3000/3000 | 3001 | 9 | 36902 | 0 | 16.82 |
| repeat-5 | 100 | 614.34 | 4.88 | 3000/3000 | 3001 | 9 | 36858 | 0 | 16.80 |
| repeat-6 | 100 | 616.34 | 4.87 | 3000/3000 | 3001 | 9 | 36977 | 0 | 16.80 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| repeat-1 | 100 | 0.42 | 66/6/2 | 90.4 | 897016 / 5896200 / 641528 | 4134400 / 5617360 / 4411456 | 5 / 7 / 5 |
| repeat-2 | 100 | 0.42 | 66/6/2 | 79.8 | 833184 / 5864528 / 660584 | 4411472 / 5980800 / 4856544 | 5 / 7 / 5 |
| repeat-3 | 100 | 0.42 | 66/6/2 | 78.9 | 833464 / 5834536 / 658336 | 4859760 / 6514800 / 5283536 | 5 / 7 / 5 |
| repeat-4 | 100 | 0.42 | 66/6/2 | 82.3 | 833736 / 5782728 / 642840 | 5284912 / 7130288 / 5705792 | 5 / 7 / 5 |
| repeat-5 | 100 | 0.42 | 66/6/2 | 83.2 | 833688 / 6161056 / 640832 | 5705920 / 7377616 / 6138960 | 5 / 7 / 5 |
| repeat-6 | 100 | 0.42 | 66/6/2 | 72.7 | 833976 / 5792512 / 648648 | 6139024 / 7596896 / 6598624 | 5 / 7 / 5 |

## Native heap through disposal (bytes)

| Cycle | Last active | Disposed | After 30 s idle | Forced settle |
|---|---:|---:|---:|---:|
| repeat-1 | 5206288 | 5009136 | 4411536 | 4411456 |
| repeat-2 | 5641888 | 5445184 | 4857680 | 4856544 |
| repeat-3 | 6070080 | 5872864 | 5284608 | 5283536 |
| repeat-4 | 6544560 | 6347888 | 5706352 | 5705792 |
| repeat-5 | 6968736 | 6769808 | 6140288 | 6138960 |
| repeat-6 | 7332448 | 7135760 | 6600112 | 6598624 |

## Warmed medians

Each block covers 3,000 writes after discarding the first 3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.

| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |
|---|---:|---:|---:|---:|---:|---|
| Heap bytes | 3894404.0 | 3798484.0 | 3829748.0 | 3907328.0 | 3901688.0 | Review raw series |
| Native bytes | 5793288.0 | 6228064.0 | 6645192.0 | 7062384.0 | 7451680.0 | Investigate monotonic growth |
| References | 7.0 | 7.0 | 7.0 | 7.0 | 7.0 | Review raw series |
