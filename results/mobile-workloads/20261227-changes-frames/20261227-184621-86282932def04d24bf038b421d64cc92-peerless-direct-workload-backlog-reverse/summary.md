# backlog-reverse / peerless-direct

host load before: 18:46  up  6:13, 1 user, load averages: 20.91 64.61 129.98
host load after: 18:50  up  6:17, 1 user, load averages: 85.99 63.99 113.61

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.
Its 6 query listeners got what an app's get, changes-only frames: 1650 of them and 6 full frames, and 0 frames the app was not shown (as many callbacks that did not run).

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| normal-5 | 1000 | update | 150 | 1.05 / 1.46 / 1.64 | 244.51 / 520.85 / 580.88 | 13504 | 801 |
| normal-10 | 1000 | update | 300 | 1.07 / 1.42 / 1.50 | 8323.31 / 15697.92 / 16278.46 | 13512 | 802 |
| normal-10 | 500 | update | 300 | 1.18 / 1.38 / 1.46 | 189.19 / 602.58 / 696.52 | 9504 | 801 |
| normal-10 | 100 | update | 300 | 0.87 / 1.25 / 1.54 | 73.54 / 120.78 / 137.41 | 6304 | 799 |
| normal-10 | 10 | update | 300 | 0.64 / 1.04 / 1.20 | 20.17 / 58.44 / 72.15 | 5584 | 798 |
| page-10 | 5 | update | 300 | 0.61 / 1.04 / 1.24 | 32.09 / 85.36 / 132.98 | 5536 | 795 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 30.45 | 4.93 | 150/150 | 151 | 0 | 3499 | 10 | 100.00 |
| normal-10 | 1000 | 46.90 | 6.40 | 300/300 | 301 | 0 | 3829 | 8 | 83.33 |
| normal-10 | 500 | 31.96 | 9.39 | 300/300 | 301 | 0 | 1912 | 5 | 83.33 |
| normal-10 | 100 | 30.56 | 9.82 | 300/300 | 301 | 0 | 3297 | 1 | 33.33 |
| normal-10 | 10 | 30.61 | 9.80 | 300/300 | 301 | 0 | 2661 | 2 | 41.67 |
| page-10 | 5 | 30.62 | 9.80 | 300/300 | 301 | 0 | 3602 | 2 | 41.67 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 3.05 | 23/3/1 | 77.2 | 901336 / 8134968 / 478912 | 15104560 / 15177200 / 15125712 | 80 / 90 / 86 |
| normal-10 | 1000 | 3.96 | 45/5/1 | 117.7 | 879088 / 8353376 / 491888 | 15128784 / 15150336 / 15108096 | 86 / 90 / 86 |
| normal-10 | 500 | 2.98 | 24/2/0 | 76.1 | 695896 / 5174248 / 496112 | 15109504 / 15163552 / 15111984 | 86 / 90 / 86 |
| normal-10 | 100 | 0.75 | 5/1/0 | 23.2 | 687240 / 5133320 / 483552 | 15113792 / 15146496 / 15115200 | 86 / 90 / 86 |
| normal-10 | 10 | 0.21 | 1/0/0 | 5.5 | 511288 / 3496224 / 483704 | 15115968 / 15116752 / 15110000 | 86 / 91 / 86 |
| page-10 | 5 | 0.18 | 1/0/0 | 4.7 | 882856 / 4857424 / 491848 | 15111792 / 15122848 / 15112016 | 86 / 91 / 86 |

## Writer and callback progress

Elapsed times start with the paced loop. Behind counts versions still outstanding after draining queued observations just after each REST response. Latency and callback medians cover only observed versions in each 50-write block. The final conversion can precede the final REST response.

| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 50 | 9.955 | 1 | 50 | 254.66 | 1.10 | — |
| normal-5 | 1000 | 100 | 20.049 | 3 | 50 | 207.57 | 1.07 | — |
| normal-5 | 1000 | 150 | 30.152 | 2 | 50 | 283.39 | 0.65 | 30.437 |
| normal-10 | 1000 | 50 | 5.013 | 18 | 50 | 1451.32 | 1.06 | — |
| normal-10 | 1000 | 100 | 10.106 | 36 | 50 | 4382.98 | 1.06 | — |
| normal-10 | 1000 | 150 | 15.209 | 56 | 50 | 6618.43 | 1.06 | — |
| normal-10 | 1000 | 200 | 20.293 | 69 | 50 | 9599.84 | 1.04 | — |
| normal-10 | 1000 | 250 | 25.383 | 88 | 50 | 12618.92 | 1.09 | — |
| normal-10 | 1000 | 300 | 30.478 | 106 | 50 | 14986.67 | 1.12 | 46.878 |
| normal-10 | 500 | 50 | 5.016 | 3 | 50 | 126.02 | 1.18 | — |
| normal-10 | 500 | 100 | 10.093 | 1 | 50 | 179.23 | 1.17 | — |
| normal-10 | 500 | 150 | 15.210 | 2 | 50 | 140.74 | 1.16 | — |
| normal-10 | 500 | 200 | 21.573 | 2 | 50 | 204.81 | 1.18 | — |
| normal-10 | 500 | 250 | 26.586 | 5 | 50 | 464.35 | 1.18 | — |
| normal-10 | 500 | 300 | 31.689 | 3 | 50 | 230.34 | 1.18 | 31.952 |
| normal-10 | 100 | 50 | 5.001 | 2 | 50 | 79.02 | 0.87 | — |
| normal-10 | 100 | 100 | 10.098 | 1 | 50 | 77.25 | 0.86 | — |
| normal-10 | 100 | 150 | 15.187 | 1 | 50 | 71.78 | 0.87 | — |
| normal-10 | 100 | 200 | 20.283 | 1 | 50 | 71.97 | 0.89 | — |
| normal-10 | 100 | 250 | 25.368 | 2 | 50 | 71.73 | 0.85 | — |
| normal-10 | 100 | 300 | 30.475 | 1 | 50 | 73.31 | 0.87 | 30.547 |
| normal-10 | 10 | 50 | 5.004 | 1 | 50 | 49.32 | 0.62 | — |
| normal-10 | 10 | 100 | 10.107 | 1 | 50 | 28.58 | 0.63 | — |
| normal-10 | 10 | 150 | 15.209 | 1 | 50 | 13.58 | 0.64 | — |
| normal-10 | 10 | 200 | 20.310 | 1 | 50 | 32.51 | 0.71 | — |
| normal-10 | 10 | 250 | 25.405 | 1 | 50 | 34.96 | 0.66 | — |
| normal-10 | 10 | 300 | 30.512 | 1 | 50 | 13.07 | 0.61 | 30.555 |
| page-10 | 5 | 50 | 5.057 | 0 | 50 | 37.23 | 0.67 | — |
| page-10 | 5 | 100 | 10.126 | 1 | 50 | 31.70 | 0.60 | — |
| page-10 | 5 | 150 | 15.209 | 1 | 50 | 20.00 | 0.62 | — |
| page-10 | 5 | 200 | 20.298 | 1 | 50 | 19.82 | 0.61 | — |
| page-10 | 5 | 250 | 25.487 | 1 | 50 | 40.53 | 0.62 | — |
| page-10 | 5 | 300 | 30.553 | 0 | 50 | 42.06 | 0.56 | 30.549 |

## Delivery boundaries

Nearest-rank p50 / p95 / p99 milliseconds. REST covers all requests. Other columns pair each observed update with its own request. Before callback is inferred from write-to-done minus callback wall time. The signed gap from REST response to callback entry can be negative because the two paths race. It includes scheduling and SDK work. Android Peerless starts at Java entry and the ordinary binding at managed entry.

| Case | Docs | REST | Before callback | Response to entry | Callback wall |
|---|---:|---|---|---|---|
| normal-5 | 1000 | 21.66 / 39.71 / 108.57 | 243.20 / 520.41 / 580.43 | 214.03 / 491.70 / 556.69 | 1.05 / 1.46 / 1.64 |
| normal-10 | 1000 | 19.31 / 34.59 / 44.07 | 8322.13 / 15696.99 / 16276.98 | 8303.29 / 15675.89 / 16254.19 | 1.07 / 1.42 / 1.50 |
| normal-10 | 500 | 17.20 / 72.57 / 235.51 | 187.77 / 601.37 / 695.21 | 164.63 / 530.71 / 605.14 | 1.18 / 1.38 / 1.46 |
| normal-10 | 100 | 8.58 / 27.12 / 59.01 | 72.65 / 119.77 / 136.54 | 63.03 / 109.03 / 114.08 | 0.87 / 1.25 / 1.54 |
| normal-10 | 10 | 7.09 / 20.20 / 36.63 | 19.58 / 57.45 / 71.57 | 5.63 / 48.19 / 50.69 | 0.64 / 1.04 / 1.20 |
| page-10 | 5 | 22.07 / 80.23 / 115.26 | 31.55 / 84.87 / 131.88 | 2.03 / 40.46 / 43.68 | 0.61 / 1.04 / 1.24 |

## Android main executor

Nearest-rank p50 / p95 / p99 milliseconds. REST and snapshot delivery race. Submission is the SDK call to the executor. Dispatch includes scheduling through Java listener entry and any SDK work inside that runnable before entry.

| Case | Docs | Response to submission | Dispatch | Max dispatch ms |
|---|---:|---|---|---:|
| normal-5 | 1000 | 213.90 / 491.61 / 556.59 | 0.14 / 0.23 / 0.41 | 0.43 |
| normal-10 | 1000 | 8303.13 / 15675.76 / 16254.01 | 0.15 / 0.23 / 0.35 | 0.50 |
| normal-10 | 500 | 164.46 / 530.56 / 604.97 | 0.18 / 0.31 / 0.42 | 4.00 |
| normal-10 | 100 | 62.88 / 108.84 / 113.96 | 0.16 / 0.25 / 0.35 | 0.46 |
| normal-10 | 10 | 5.41 / 47.97 / 50.49 | 0.19 / 0.42 / 0.58 | 1.34 |
| page-10 | 5 | 1.84 / 40.31 / 43.44 | 0.19 / 0.29 / 0.51 | 1.04 |

Android stage totals in seconds for observed updates. The bridge interval covers everything between encoding and managed entry, including the copy and JNI boundary.

| Case | Docs | Java encode | Bridge | Managed decode |
|---|---:|---:|---:|---:|
| normal-5 | 1000 | 0.1038 | 0.0099 | 0.0318 |
| normal-10 | 1000 | 0.2301 | 0.0208 | 0.0765 |
| normal-10 | 500 | 0.2350 | 0.0257 | 0.0834 |
| normal-10 | 100 | 0.1928 | 0.0190 | 0.0608 |
| normal-10 | 10 | 0.1328 | 0.0189 | 0.0558 |
| page-10 | 5 | 0.1221 | 0.0189 | 0.0614 |
