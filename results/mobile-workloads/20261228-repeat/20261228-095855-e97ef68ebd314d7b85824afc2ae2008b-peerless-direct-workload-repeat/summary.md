# repeat / peerless-direct

host load before:  9:59  up 21:26, 1 user, load averages: 28.96 51.46 104.69
host load after: 11:03  up 22:30, 1 user, load averages: 409.77 191.28 168.82

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.
Its 66 query listeners got what an app's get, changes-only frames: 36060 of them and 66 full frames, and 0 frames the app was not shown (as many callbacks that did not run).

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| repeat-1 | 100 | update | 3000 | 1.00 / 1.38 / 1.59 | 78.85 / 137.44 / 186.62 | 6304 | 798 |
| repeat-1 | 100 | secondary | 3000 | 0.52 / 0.66 / 0.82 | 81.13 / 140.41 / 188.49 | 5544 | 798 |
| repeat-2 | 100 | update | 3000 | 1.00 / 1.35 / 1.53 | 76.51 / 123.40 / 142.97 | 6304 | 798 |
| repeat-2 | 100 | secondary | 3000 | 0.49 / 0.62 / 0.77 | 78.91 / 126.07 / 145.64 | 5544 | 798 |
| repeat-3 | 100 | update | 3000 | 0.56 / 0.68 / 0.75 | 80.53 / 135.68 / 168.96 | 6304 | 798 |
| repeat-3 | 100 | secondary | 3000 | 0.77 / 1.15 / 1.30 | 79.55 / 135.03 / 168.50 | 5544 | 798 |
| repeat-4 | 100 | update | 3000 | 0.92 / 1.30 / 1.46 | 78.98 / 130.17 / 172.11 | 6304 | 798 |
| repeat-4 | 100 | secondary | 3000 | 0.47 / 0.59 / 0.69 | 81.28 / 132.49 / 173.98 | 5544 | 798 |
| repeat-5 | 100 | update | 3000 | 0.55 / 0.66 / 0.76 | 76.63 / 124.48 / 145.36 | 6304 | 798 |
| repeat-5 | 100 | secondary | 3000 | 0.77 / 1.15 / 1.29 | 75.81 / 123.50 / 144.42 | 5544 | 798 |
| repeat-6 | 100 | update | 3000 | 0.54 / 0.66 / 0.80 | 80.48 / 129.66 / 148.82 | 6304 | 798 |
| repeat-6 | 100 | secondary | 3000 | 0.77 / 1.14 / 1.28 | 79.74 / 128.78 / 146.99 | 5544 | 798 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| repeat-1 | 100 | 607.24 | 4.94 | 3000/3000 | 3001 | 9 | 72681 | 11 | 58.33 |
| repeat-2 | 100 | 606.10 | 4.95 | 3000/3000 | 3001 | 9 | 69439 | 9 | 58.33 |
| repeat-3 | 100 | 606.22 | 4.95 | 3000/3000 | 3001 | 9 | 70827 | 7 | 50.00 |
| repeat-4 | 100 | 606.31 | 4.95 | 3000/3000 | 3001 | 9 | 66438 | 9 | 58.33 |
| repeat-5 | 100 | 606.20 | 4.95 | 3000/3000 | 3001 | 9 | 69050 | 7 | 41.67 |
| repeat-6 | 100 | 606.10 | 4.95 | 3000/3000 | 3001 | 9 | 68667 | 11 | 75.00 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| repeat-1 | 100 | 0.42 | 65/6/1 | 259.1 | 692024 / 5175848 / 472480 | 15099504 / 15132528 / 15108272 | 80 / 95 / 86 |
| repeat-2 | 100 | 0.43 | 65/6/1 | 263.4 | 667576 / 5150344 / 473816 | 15110288 / 15174672 / 15142752 | 86 / 95 / 86 |
| repeat-3 | 100 | 0.43 | 65/6/1 | 250.9 | 668912 / 5361920 / 474864 | 15144656 / 15177360 / 15146032 | 86 / 95 / 86 |
| repeat-4 | 100 | 0.43 | 65/6/1 | 255.5 | 669960 / 5348128 / 476720 | 15147056 / 15190432 / 15166112 | 86 / 95 / 86 |
| repeat-5 | 100 | 0.43 | 65/6/1 | 251.7 | 671816 / 5384840 / 477960 | 15166880 / 15216448 / 15184640 | 86 / 95 / 86 |
| repeat-6 | 100 | 0.43 | 65/6/1 | 245.7 | 673056 / 5382448 / 480440 | 15185168 / 15240384 / 15215712 | 86 / 95 / 86 |

## Native heap through disposal (bytes)

| Cycle | Last active | Disposed | After 30 s idle | Forced settle |
|---|---:|---:|---:|---:|
| repeat-1 | 15113664 | 15113408 | 15120000 | 15108272 |
| repeat-2 | 15143968 | 15143712 | 15154288 | 15142752 |
| repeat-3 | 15146576 | 15146320 | 15156896 | 15146032 |
| repeat-4 | 15167328 | 15167072 | 15177648 | 15166112 |
| repeat-5 | 15185456 | 15185200 | 15195776 | 15184640 |
| repeat-6 | 15234208 | 15233952 | 15227648 | 15215712 |

## Warmed medians

Each block covers 3,000 writes after discarding the first 3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.

| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |
|---|---:|---:|---:|---:|---:|---|
| Heap bytes | 3106796.0 | 3166488.0 | 3217780.0 | 3139340.0 | 3113624.0 | Review raw series |
| Native bytes | 15144272.0 | 15158040.0 | 15171552.0 | 15189776.0 | 15201840.0 | Investigate monotonic growth |
| References | 94.0 | 94.0 | 94.0 | 94.0 | 94.0 | Review raw series |
