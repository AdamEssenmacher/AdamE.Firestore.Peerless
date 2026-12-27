# backlog-reverse / peerless-direct

host load before: 18:41  up  6:08, 1 user, load averages: 32.15 113.85 167.33
host load after: 18:45  up  6:12, 1 user, load averages: 24.98 79.28 141.18

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.
Its 6 query listeners got what an app's get, changes-only frames: 1650 of them and 6 full frames, and 0 frames the app was not shown (as many callbacks that did not run).

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| normal-5 | 1000 | update | 150 | 1.19 / 1.53 / 1.85 | 260.55 / 1150.13 / 1198.35 | 13504 | 801 |
| normal-10 | 1000 | update | 300 | 1.11 / 1.42 / 1.50 | 3888.91 / 7445.86 / 8371.05 | 13512 | 802 |
| normal-10 | 500 | update | 300 | 1.16 / 1.44 / 1.55 | 115.95 / 181.39 / 211.47 | 9504 | 801 |
| normal-10 | 100 | update | 300 | 0.84 / 1.24 / 1.40 | 71.18 / 113.79 / 120.36 | 6304 | 799 |
| normal-10 | 10 | update | 300 | 0.63 / 1.06 / 1.18 | 24.52 / 56.83 / 60.95 | 5584 | 798 |
| page-10 | 5 | update | 300 | 0.58 / 0.98 / 1.11 | 12.66 / 52.64 / 54.73 | 5536 | 795 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 30.28 | 4.95 | 150/150 | 151 | 0 | 3510 | 9 | 100.00 |
| normal-10 | 1000 | 38.91 | 7.71 | 300/300 | 301 | 0 | 2938 | 10 | 100.00 |
| normal-10 | 500 | 30.60 | 9.80 | 300/300 | 301 | 0 | 1832 | 3 | 66.67 |
| normal-10 | 100 | 30.56 | 9.82 | 300/300 | 301 | 0 | 2783 | 2 | 50.00 |
| normal-10 | 10 | 30.59 | 9.81 | 300/300 | 301 | 0 | 2451 | 1 | 33.33 |
| page-10 | 5 | 30.58 | 9.81 | 300/300 | 301 | 0 | 3078 | 1 | 33.33 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 3.07 | 23/3/1 | 83.3 | 897352 / 8329144 / 478848 | 15083744 / 15156224 / 15107888 | 80 / 90 / 86 |
| normal-10 | 1000 | 4.77 | 45/5/1 | 101.6 | 879016 / 8448944 / 491376 | 15110960 / 15139056 / 15096784 | 86 / 90 / 86 |
| normal-10 | 500 | 3.11 | 24/2/0 | 71.5 | 695504 / 5193936 / 487200 | 15098320 / 15156080 / 15100416 | 86 / 90 / 86 |
| normal-10 | 100 | 0.75 | 5/1/0 | 28.2 | 678328 / 5111296 / 486056 | 15102224 / 15139568 / 15112384 | 86 / 90 / 86 |
| normal-10 | 10 | 0.21 | 1/0/0 | 4.7 | 510512 / 3462208 / 483720 | 15113088 / 15117072 / 15105024 | 86 / 91 / 86 |
| page-10 | 5 | 0.18 | 1/0/0 | 4.8 | 883352 / 4862968 / 484128 | 15107008 / 15118064 / 15107360 | 86 / 91 / 86 |

## Writer and callback progress

Elapsed times start with the paced loop. Behind counts versions still outstanding after draining queued observations just after each REST response. Latency and callback medians cover only observed versions in each 50-write block. The final conversion can precede the final REST response.

| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 50 | 9.907 | 1 | 50 | 219.98 | 1.24 | — |
| normal-5 | 1000 | 100 | 20.004 | 6 | 50 | 945.15 | 1.13 | — |
| normal-5 | 1000 | 150 | 30.092 | 1 | 50 | 179.93 | 1.19 | 30.255 |
| normal-10 | 1000 | 50 | 5.026 | 11 | 50 | 930.22 | 1.13 | — |
| normal-10 | 1000 | 100 | 10.125 | 23 | 50 | 2220.17 | 1.07 | — |
| normal-10 | 1000 | 150 | 15.220 | 32 | 50 | 3389.92 | 1.12 | — |
| normal-10 | 1000 | 200 | 20.316 | 41 | 50 | 4436.11 | 1.11 | — |
| normal-10 | 1000 | 250 | 25.422 | 53 | 50 | 6184.47 | 1.11 | — |
| normal-10 | 1000 | 300 | 30.529 | 66 | 50 | 7311.41 | 1.15 | 38.897 |
| normal-10 | 500 | 50 | 5.008 | 3 | 50 | 144.24 | 1.17 | — |
| normal-10 | 500 | 100 | 10.101 | 2 | 50 | 131.44 | 1.15 | — |
| normal-10 | 500 | 150 | 15.192 | 1 | 50 | 117.53 | 1.17 | — |
| normal-10 | 500 | 200 | 20.281 | 2 | 50 | 111.81 | 1.15 | — |
| normal-10 | 500 | 250 | 25.390 | 2 | 50 | 115.86 | 1.17 | — |
| normal-10 | 500 | 300 | 30.483 | 2 | 50 | 113.41 | 1.18 | 30.593 |
| normal-10 | 100 | 50 | 5.004 | 1 | 50 | 71.79 | 0.87 | — |
| normal-10 | 100 | 100 | 10.089 | 1 | 50 | 72.36 | 0.82 | — |
| normal-10 | 100 | 150 | 15.179 | 1 | 50 | 71.23 | 0.84 | — |
| normal-10 | 100 | 200 | 20.285 | 1 | 50 | 70.62 | 0.83 | — |
| normal-10 | 100 | 250 | 25.383 | 1 | 50 | 70.90 | 0.85 | — |
| normal-10 | 100 | 300 | 30.467 | 1 | 50 | 70.28 | 0.83 | 30.533 |
| normal-10 | 10 | 50 | 5.022 | 1 | 50 | 49.89 | 0.69 | — |
| normal-10 | 10 | 100 | 10.126 | 1 | 50 | 17.88 | 0.66 | — |
| normal-10 | 10 | 150 | 15.219 | 1 | 50 | 49.05 | 0.72 | — |
| normal-10 | 10 | 200 | 20.311 | 1 | 50 | 16.49 | 0.60 | — |
| normal-10 | 10 | 250 | 25.406 | 1 | 50 | 48.86 | 0.58 | — |
| normal-10 | 10 | 300 | 30.493 | 1 | 50 | 15.65 | 0.57 | 30.498 |
| page-10 | 5 | 50 | 4.998 | 1 | 50 | 14.78 | 0.62 | — |
| page-10 | 5 | 100 | 10.101 | 1 | 50 | 10.98 | 0.60 | — |
| page-10 | 5 | 150 | 15.199 | 1 | 50 | 10.33 | 0.57 | — |
| page-10 | 5 | 200 | 20.293 | 1 | 50 | 11.87 | 0.58 | — |
| page-10 | 5 | 250 | 25.398 | 1 | 50 | 15.85 | 0.55 | — |
| page-10 | 5 | 300 | 30.480 | 1 | 50 | 14.89 | 0.55 | 30.483 |

## Delivery boundaries

Nearest-rank p50 / p95 / p99 milliseconds. REST covers all requests. Other columns pair each observed update with its own request. Before callback is inferred from write-to-done minus callback wall time. The signed gap from REST response to callback entry can be negative because the two paths race. It includes scheduling and SDK work. Android Peerless starts at Java entry and the ordinary binding at managed entry.

| Case | Docs | REST | Before callback | Response to entry | Callback wall |
|---|---:|---|---|---|---|
| normal-5 | 1000 | 20.56 / 42.23 / 77.66 | 259.29 / 1148.86 / 1196.82 | 231.05 / 1130.25 / 1176.86 | 1.19 / 1.53 / 1.85 |
| normal-10 | 1000 | 14.37 / 20.87 / 25.29 | 3887.82 / 7444.78 / 8369.95 | 3873.92 / 7417.27 / 8355.68 | 1.11 / 1.42 / 1.50 |
| normal-10 | 500 | 11.45 / 18.86 / 22.77 | 115.02 / 180.27 / 210.32 | 103.49 / 168.27 / 197.17 | 1.16 / 1.44 / 1.55 |
| normal-10 | 100 | 6.54 / 12.44 / 15.96 | 70.31 / 112.99 / 119.50 | 63.65 / 105.17 / 112.22 | 0.84 / 1.24 / 1.40 |
| normal-10 | 10 | 6.46 / 12.09 / 13.82 | 23.94 / 55.97 / 60.02 | 13.08 / 48.38 / 51.12 | 0.63 / 1.06 / 1.18 |
| page-10 | 5 | 8.27 / 15.35 / 22.18 | 12.08 / 51.90 / 54.08 | 2.30 / 43.57 / 46.06 | 0.58 / 0.98 / 1.11 |

## Android main executor

Nearest-rank p50 / p95 / p99 milliseconds. REST and snapshot delivery race. Submission is the SDK call to the executor. Dispatch includes scheduling through Java listener entry and any SDK work inside that runnable before entry.

| Case | Docs | Response to submission | Dispatch | Max dispatch ms |
|---|---:|---|---|---:|
| normal-5 | 1000 | 230.93 / 1130.10 / 1176.61 | 0.16 / 0.25 / 0.59 | 0.61 |
| normal-10 | 1000 | 3873.76 / 7417.12 / 8355.54 | 0.15 / 0.24 / 0.50 | 0.54 |
| normal-10 | 500 | 103.35 / 168.15 / 196.93 | 0.17 / 0.27 / 0.45 | 0.56 |
| normal-10 | 100 | 63.45 / 104.99 / 112.04 | 0.15 / 0.26 / 0.45 | 0.49 |
| normal-10 | 10 | 12.87 / 48.00 / 50.55 | 0.19 / 0.50 / 0.94 | 1.61 |
| page-10 | 5 | 2.11 / 43.33 / 45.88 | 0.19 / 0.31 / 0.58 | 1.24 |

Android stage totals in seconds for observed updates. The bridge interval covers everything between encoding and managed entry, including the copy and JNI boundary.

| Case | Docs | Java encode | Bridge | Managed decode |
|---|---:|---:|---:|---:|
| normal-5 | 1000 | 0.1297 | 0.0125 | 0.0409 |
| normal-10 | 1000 | 0.2377 | 0.0218 | 0.0790 |
| normal-10 | 500 | 0.2279 | 0.0257 | 0.0797 |
| normal-10 | 100 | 0.1874 | 0.0184 | 0.0599 |
| normal-10 | 10 | 0.1295 | 0.0195 | 0.0548 |
| page-10 | 5 | 0.1164 | 0.0182 | 0.0582 |
