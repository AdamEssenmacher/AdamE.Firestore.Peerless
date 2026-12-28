# repeat-fixed / peerless-direct

host load before:  8:54  up 20:21, 1 user, load averages: 354.53 154.85 105.55
host load after:  9:58  up 21:25, 1 user, load averages: 26.46 53.02 106.81

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.
Its 66 query listeners got what an app's get, changes-only frames: 36060 of them and 66 full frames, and 0 frames the app was not shown (as many callbacks that did not run).

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| repeat-fixed-1 | 100 | update | 3000 | 0.60 / 0.75 / 0.88 | 77.17 / 126.42 / 152.93 | 6320 | 804 |
| repeat-fixed-1 | 100 | secondary | 3000 | 0.81 / 1.16 / 1.33 | 76.32 / 125.49 / 152.08 | 5560 | 804 |
| repeat-fixed-2 | 100 | update | 3000 | 0.57 / 0.68 / 0.79 | 79.34 / 143.14 / 207.12 | 6320 | 804 |
| repeat-fixed-2 | 100 | secondary | 3000 | 0.79 / 1.13 / 1.29 | 78.48 / 142.22 / 206.62 | 5560 | 804 |
| repeat-fixed-3 | 100 | update | 3000 | 0.55 / 0.67 / 0.75 | 79.67 / 132.54 / 168.96 | 6320 | 804 |
| repeat-fixed-3 | 100 | secondary | 3000 | 0.74 / 1.09 / 1.23 | 78.87 / 131.80 / 168.12 | 5560 | 804 |
| repeat-fixed-4 | 100 | update | 3000 | 0.55 / 0.66 / 0.75 | 80.15 / 152.41 / 225.71 | 6320 | 804 |
| repeat-fixed-4 | 100 | secondary | 3000 | 0.75 / 1.10 / 1.22 | 79.30 / 151.58 / 224.87 | 5560 | 804 |
| repeat-fixed-5 | 100 | update | 3000 | 0.55 / 0.67 / 0.77 | 78.66 / 143.54 / 204.90 | 6320 | 804 |
| repeat-fixed-5 | 100 | secondary | 3000 | 0.74 / 1.10 / 1.23 | 77.86 / 142.63 / 204.37 | 5560 | 804 |
| repeat-fixed-6 | 100 | update | 3000 | 0.55 / 0.66 / 0.75 | 76.81 / 124.90 / 149.86 | 6320 | 804 |
| repeat-fixed-6 | 100 | secondary | 3000 | 0.75 / 1.08 / 1.24 | 75.99 / 123.91 / 148.98 | 5560 | 804 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| repeat-fixed-1 | 100 | 606.04 | 4.95 | 3000/3000 | 3001 | 9 | 69275 | 10 | 58.33 |
| repeat-fixed-2 | 100 | 607.35 | 4.94 | 3000/3000 | 3001 | 9 | 71714 | 10 | 50.00 |
| repeat-fixed-3 | 100 | 605.72 | 4.95 | 3000/3000 | 3001 | 9 | 70278 | 10 | 58.33 |
| repeat-fixed-4 | 100 | 606.59 | 4.95 | 3000/3000 | 3001 | 9 | 69825 | 8 | 50.00 |
| repeat-fixed-5 | 100 | 607.41 | 4.94 | 3000/3000 | 3001 | 9 | 68147 | 8 | 66.67 |
| repeat-fixed-6 | 100 | 606.37 | 4.95 | 3000/3000 | 3001 | 9 | 64525 | 9 | 66.67 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| repeat-fixed-1 | 100 | 0.43 | 65/6/1 | 249.5 | 661312 / 5104408 / 454744 | 15119152 / 15152960 / 15129328 | 80 / 95 / 86 |
| repeat-fixed-2 | 100 | 0.43 | 65/6/1 | 258.2 | 635448 / 5275408 / 438296 | 15131472 / 15168944 / 15139120 | 86 / 95 / 86 |
| repeat-fixed-3 | 100 | 0.43 | 65/6/1 | 248.3 | 633992 / 5295256 / 439096 | 15140992 / 15196416 / 15164944 | 86 / 95 / 86 |
| repeat-fixed-4 | 100 | 0.43 | 65/6/1 | 250.1 | 634792 / 5269744 / 440240 | 15166816 / 15205568 / 15177792 | 86 / 95 / 86 |
| repeat-fixed-5 | 100 | 0.43 | 65/6/1 | 252.5 | 635936 / 5269144 / 441288 | 15178640 / 15213440 / 15182400 | 86 / 95 / 86 |
| repeat-fixed-6 | 100 | 0.43 | 65/6/1 | 257.6 | 636984 / 5284616 / 441384 | 15184544 / 15223792 / 15193856 | 86 / 95 / 86 |

## Native heap through disposal (bytes)

| Cycle | Last active | Disposed | After 30 s idle | Forced settle |
|---|---:|---:|---:|---:|
| repeat-fixed-1 | 15128944 | 15128688 | 15139312 | 15129328 |
| repeat-fixed-2 | 15139536 | 15139280 | 15149904 | 15139120 |
| repeat-fixed-3 | 15170000 | 15169744 | 15176256 | 15164944 |
| repeat-fixed-4 | 15178736 | 15178480 | 15189104 | 15177792 |
| repeat-fixed-5 | 15194800 | 15194544 | 15193312 | 15182400 |
| repeat-fixed-6 | 15194272 | 15194016 | 15204640 | 15193856 |

The Firestore SDK still had the documents, and delivered them from its cache, at the start of: no cycle.

## Warmed medians

Each block covers 3,000 writes after discarding the first 3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.

| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |
|---|---:|---:|---:|---:|---:|---|
| Heap bytes | 3172396.0 | 3175400.0 | 3163604.0 | 3169212.0 | 3176256.0 | Review raw series |
| Native bytes | 15150384.0 | 15173648.0 | 15182584.0 | 15194160.0 | 15208656.0 | Investigate monotonic growth |
| References | 94.0 | 94.0 | 94.0 | 94.0 | 94.0 | Review raw series |
