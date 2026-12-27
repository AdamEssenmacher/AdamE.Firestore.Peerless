# backlog / peerless-direct

host load before: 18:28  up  5:55, 1 user, load averages: 569.62 340.93 202.39
host load after: 18:32  up  5:59, 1 user, load averages: 434.70 375.21 249.41

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.
Its 6 query listeners got what an app's get, changes-only frames: 1650 of them and 6 full frames, and 0 frames the app was not shown (as many callbacks that did not run).

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| page-10 | 5 | update | 300 | 0.72 / 1.08 / 1.28 | 20.22 / 60.71 / 159.07 | 5536 | 795 |
| normal-10 | 10 | update | 300 | 0.62 / 0.97 / 1.14 | 51.12 / 58.90 / 67.87 | 5584 | 798 |
| normal-10 | 100 | update | 300 | 0.88 / 1.21 / 1.47 | 75.48 / 125.20 / 131.32 | 6304 | 799 |
| normal-10 | 500 | update | 300 | 1.21 / 1.40 / 1.52 | 1384.20 / 1859.11 / 2197.53 | 9504 | 801 |
| normal-10 | 1000 | update | 300 | 1.14 / 1.43 / 1.62 | 14538.58 / 22633.72 / 23474.01 | 13512 | 802 |
| normal-5 | 1000 | update | 150 | 1.08 / 1.40 / 1.51 | 302.74 / 1419.98 / 1832.88 | 13504 | 801 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| page-10 | 5 | 31.04 | 9.67 | 300/300 | 301 | 0 | 3099 | 2 | 41.67 |
| normal-10 | 10 | 30.87 | 9.72 | 300/300 | 301 | 0 | 3656 | 2 | 41.67 |
| normal-10 | 100 | 30.58 | 9.81 | 300/300 | 301 | 0 | 3366 | 2 | 50.00 |
| normal-10 | 500 | 32.79 | 9.15 | 300/300 | 301 | 0 | 1986 | 5 | 66.67 |
| normal-10 | 1000 | 57.71 | 5.20 | 300/300 | 301 | 0 | 3500 | 8 | 83.33 |
| normal-5 | 1000 | 33.97 | 4.42 | 150/150 | 151 | 0 | 2042 | 10 | 100.00 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| page-10 | 5 | 0.18 | 1/0/0 | 5.4 | 900776 / 2971224 / 497328 | 15105600 / 15107376 / 15105536 | 80 / 91 / 86 |
| normal-10 | 10 | 0.21 | 1/0/0 | 5.6 | 521048 / 3498584 / 484720 | 15108224 / 15108464 / 15080752 | 86 / 91 / 86 |
| normal-10 | 100 | 0.75 | 5/1/0 | 26.2 | 680040 / 5112840 / 485200 | 15082576 / 15122208 / 15103328 | 86 / 90 / 86 |
| normal-10 | 500 | 2.90 | 24/2/1 | 82.6 | 689808 / 4982208 / 498088 | 15104128 / 15168288 / 15116320 | 86 / 90 / 86 |
| normal-10 | 1000 | 3.22 | 46/5/1 | 111.8 | 910992 / 8322088 / 494648 | 15119200 / 15168496 / 15120640 | 86 / 90 / 86 |
| normal-5 | 1000 | 2.73 | 23/3/1 | 64.9 | 894496 / 7485784 / 490472 | 15121664 / 15175536 / 15123200 | 86 / 90 / 86 |

## Writer and callback progress

Elapsed times start with the paced loop. Behind counts versions still outstanding after draining queued observations just after each REST response. Latency and callback medians cover only observed versions in each 50-write block. The final conversion can precede the final REST response.

| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| page-10 | 5 | 50 | 4.990 | 1 | 50 | 20.97 | 0.71 | — |
| page-10 | 5 | 100 | 10.096 | 1 | 50 | 23.16 | 0.70 | — |
| page-10 | 5 | 150 | 15.482 | 1 | 50 | 22.89 | 0.80 | — |
| page-10 | 5 | 200 | 20.579 | 1 | 50 | 17.29 | 0.75 | — |
| page-10 | 5 | 250 | 25.858 | 1 | 50 | 19.56 | 0.69 | — |
| page-10 | 5 | 300 | 30.944 | 1 | 50 | 15.98 | 0.61 | 30.947 |
| normal-10 | 10 | 50 | 4.998 | 1 | 50 | 19.91 | 0.70 | — |
| normal-10 | 10 | 100 | 10.105 | 1 | 50 | 52.00 | 0.66 | — |
| normal-10 | 10 | 150 | 15.202 | 1 | 50 | 53.15 | 0.64 | — |
| normal-10 | 10 | 200 | 20.300 | 1 | 50 | 37.79 | 0.60 | — |
| normal-10 | 10 | 250 | 25.666 | 1 | 50 | 50.74 | 0.61 | — |
| normal-10 | 10 | 300 | 30.775 | 1 | 50 | 51.05 | 0.59 | 30.779 |
| normal-10 | 100 | 50 | 5.001 | 1 | 50 | 75.34 | 0.93 | — |
| normal-10 | 100 | 100 | 10.096 | 2 | 50 | 75.34 | 0.87 | — |
| normal-10 | 100 | 150 | 15.193 | 2 | 50 | 77.48 | 0.87 | — |
| normal-10 | 100 | 200 | 20.279 | 1 | 50 | 77.25 | 0.89 | — |
| normal-10 | 100 | 250 | 25.372 | 1 | 50 | 74.91 | 0.87 | — |
| normal-10 | 100 | 300 | 30.480 | 1 | 50 | 73.84 | 0.86 | 30.545 |
| normal-10 | 500 | 50 | 5.011 | 3 | 50 | 141.98 | 1.15 | — |
| normal-10 | 500 | 100 | 10.127 | 3 | 50 | 217.71 | 1.23 | — |
| normal-10 | 500 | 150 | 15.223 | 16 | 50 | 1291.83 | 1.17 | — |
| normal-10 | 500 | 200 | 20.309 | 14 | 50 | 1454.38 | 1.22 | — |
| normal-10 | 500 | 250 | 25.389 | 16 | 50 | 1491.59 | 1.20 | — |
| normal-10 | 500 | 300 | 30.526 | 18 | 50 | 1825.71 | 1.27 | 32.783 |
| normal-10 | 1000 | 50 | 5.591 | 27 | 50 | 3515.04 | 1.15 | — |
| normal-10 | 1000 | 100 | 12.552 | 48 | 50 | 8521.28 | 1.06 | — |
| normal-10 | 1000 | 150 | 18.120 | 72 | 50 | 12757.35 | 1.09 | — |
| normal-10 | 1000 | 200 | 23.179 | 96 | 50 | 15782.95 | 1.17 | — |
| normal-10 | 1000 | 250 | 28.841 | 121 | 50 | 18651.00 | 1.15 | — |
| normal-10 | 1000 | 300 | 33.936 | 141 | 50 | 21825.74 | 1.22 | 57.696 |
| normal-5 | 1000 | 50 | 10.866 | 2 | 50 | 389.92 | 1.09 | — |
| normal-5 | 1000 | 100 | 21.009 | 2 | 50 | 235.81 | 1.08 | — |
| normal-5 | 1000 | 150 | 31.800 | 7 | 50 | 513.11 | 1.07 | 33.958 |

## Delivery boundaries

Nearest-rank p50 / p95 / p99 milliseconds. REST covers all requests. Other columns pair each observed update with its own request. Before callback is inferred from write-to-done minus callback wall time. The signed gap from REST response to callback entry can be negative because the two paths race. It includes scheduling and SDK work. Android Peerless starts at Java entry and the ordinary binding at managed entry.

| Case | Docs | REST | Before callback | Response to entry | Callback wall |
|---|---:|---|---|---|---|
| page-10 | 5 | 14.22 / 41.11 / 151.26 | 19.36 / 59.63 / 158.28 | 3.26 / 41.78 / 45.90 | 0.72 / 1.08 / 1.28 |
| normal-10 | 10 | 6.52 / 15.72 / 26.21 | 50.43 / 58.08 / 67.16 | 42.29 / 50.44 / 51.55 | 0.62 / 0.97 / 1.14 |
| normal-10 | 100 | 6.99 / 21.41 / 37.83 | 74.31 / 124.17 / 130.62 | 66.37 / 114.76 / 121.46 | 0.88 / 1.21 / 1.47 |
| normal-10 | 500 | 15.77 / 45.78 / 70.79 | 1383.14 / 1858.09 / 2196.30 | 1369.31 / 1843.83 / 2183.90 | 1.21 / 1.40 / 1.52 |
| normal-10 | 1000 | 37.36 / 175.07 / 291.44 | 14537.46 / 22632.38 / 23472.65 | 14491.47 / 22609.35 / 23449.84 | 1.14 / 1.43 / 1.62 |
| normal-5 | 1000 | 44.37 / 274.74 / 429.76 | 301.49 / 1418.95 / 1831.87 | 238.40 / 1389.56 / 1696.33 | 1.08 / 1.40 / 1.51 |

## Android main executor

Nearest-rank p50 / p95 / p99 milliseconds. REST and snapshot delivery race. Submission is the SDK call to the executor. Dispatch includes scheduling through Java listener entry and any SDK work inside that runnable before entry.

| Case | Docs | Response to submission | Dispatch | Max dispatch ms |
|---|---:|---|---|---:|
| page-10 | 5 | 2.99 / 41.51 / 45.58 | 0.20 / 0.42 / 0.97 | 37.68 |
| normal-10 | 10 | 42.08 / 49.93 / 51.36 | 0.17 / 0.33 / 0.64 | 1.06 |
| normal-10 | 100 | 66.25 / 114.60 / 121.32 | 0.14 / 0.23 / 0.37 | 1.76 |
| normal-10 | 500 | 1369.12 / 1843.60 / 2183.73 | 0.18 / 0.26 / 0.43 | 3.47 |
| normal-10 | 1000 | 14491.31 / 22609.17 / 23449.58 | 0.16 / 0.25 / 0.35 | 0.59 |
| normal-5 | 1000 | 238.20 / 1389.42 / 1696.27 | 0.16 / 0.24 / 0.35 | 0.42 |

Android stage totals in seconds for observed updates. The bridge interval covers everything between encoding and managed entry, including the copy and JNI boundary.

| Case | Docs | Java encode | Bridge | Managed decode |
|---|---:|---:|---:|---:|
| page-10 | 5 | 0.1461 | 0.0212 | 0.0611 |
| normal-10 | 10 | 0.1294 | 0.0488 | 0.0509 |
| normal-10 | 100 | 0.1988 | 0.0176 | 0.0674 |
| normal-10 | 500 | 0.2390 | 0.0253 | 0.0810 |
| normal-10 | 1000 | 0.2368 | 0.0221 | 0.0767 |
| normal-5 | 1000 | 0.1145 | 0.0110 | 0.0370 |
