# backlog-reverse / peerless-direct

host load before: 18:37  up  6:04, 1 user, load averages: 63.98 192.96 204.37
host load after: 18:41  up  6:08, 1 user, load averages: 29.59 117.58 169.57

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.
The app's full-frames switch was set, so its 6 query listeners got full frames: 1656 of them.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| normal-5 | 1000 | update | 150 | 44.57 / 60.36 / 64.34 | 336.21 / 693.21 / 759.93 | 3611288 | 771471 |
| normal-10 | 1000 | update | 300 | 42.86 / 60.00 / 63.34 | 9469.48 / 18940.02 / 19520.35 | 3619288 | 772471 |
| normal-10 | 500 | update | 300 | 24.63 / 35.90 / 37.92 | 143.02 / 235.37 / 281.02 | 1805800 | 385475 |
| normal-10 | 100 | update | 300 | 13.83 / 16.67 / 19.75 | 84.37 / 131.17 / 135.97 | 361400 | 76674 |
| normal-10 | 10 | update | 300 | 2.09 / 2.52 / 6.60 | 51.30 / 56.90 / 60.48 | 37840 | 7632 |
| page-10 | 5 | update | 300 | 1.26 / 1.75 / 2.06 | 12.03 / 53.72 / 58.30 | 19832 | 3813 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 30.49 | 4.92 | 150/150 | 151 | 0 | 2454 | 430 | 133.33 |
| normal-10 | 1000 | 50.26 | 5.97 | 300/300 | 301 | 0 | 2906 | 785 | 133.33 |
| normal-10 | 500 | 30.59 | 9.81 | 300/300 | 301 | 0 | 2378 | 227 | 50.00 |
| normal-10 | 100 | 30.63 | 9.79 | 300/300 | 301 | 0 | 2987 | 16 | 66.67 |
| normal-10 | 10 | 30.48 | 9.84 | 300/300 | 301 | 0 | 1826 | 1 | 33.33 |
| page-10 | 5 | 30.65 | 9.79 | 300/300 | 301 | 0 | 2059 | 0 | 16.69 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 22.78 | 136/101/36 | 1428.1 | 902440 / 9878584 / 517304 | 15100256 / 15146368 / 15138416 | 80 / 90 / 86 |
| normal-10 | 1000 | 27.68 | 268/192/71 | 3091.5 | 921504 / 13818264 / 530256 | 15139824 / 15140992 / 15111360 | 86 / 90 / 86 |
| normal-10 | 500 | 22.75 | 117/116/0 | 809.6 | 731088 / 7704896 / 523616 | 15112768 / 15177968 / 15114464 | 86 / 90 / 86 |
| normal-10 | 100 | 4.62 | 24/23/0 | 112.8 | 714744 / 3114024 / 519576 | 15115232 / 15139136 / 15116576 | 86 / 90 / 86 |
| normal-10 | 10 | 0.57 | 4/0/0 | 19.9 | 539088 / 4614440 / 519424 | 15117664 / 15129408 / 15110944 | 86 / 90 / 86 |
| page-10 | 5 | 0.34 | 2/0/0 | 6.2 | 918576 / 4586296 / 519656 | 15112624 / 15123088 / 15112208 | 86 / 91 / 86 |

## Writer and callback progress

Elapsed times start with the paced loop. Behind counts versions still outstanding after draining queued observations just after each REST response. Latency and callback medians cover only observed versions in each 50-write block. The final conversion can precede the final REST response.

| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 50 | 9.967 | 2 | 50 | 372.47 | 45.37 | — |
| normal-5 | 1000 | 100 | 20.070 | 2 | 50 | 303.09 | 44.09 | — |
| normal-5 | 1000 | 150 | 30.215 | 2 | 50 | 418.21 | 43.60 | 30.482 |
| normal-10 | 1000 | 50 | 5.027 | 19 | 50 | 1726.27 | 41.83 | — |
| normal-10 | 1000 | 100 | 10.165 | 35 | 50 | 4105.99 | 46.02 | — |
| normal-10 | 1000 | 150 | 15.317 | 56 | 50 | 7750.65 | 44.97 | — |
| normal-10 | 1000 | 200 | 20.438 | 75 | 50 | 11705.88 | 41.13 | — |
| normal-10 | 1000 | 250 | 25.537 | 97 | 50 | 15127.51 | 42.96 | — |
| normal-10 | 1000 | 300 | 30.660 | 117 | 50 | 18676.34 | 43.28 | 50.262 |
| normal-10 | 500 | 50 | 5.013 | 2 | 50 | 141.15 | 23.31 | — |
| normal-10 | 500 | 100 | 10.124 | 2 | 50 | 184.86 | 21.73 | — |
| normal-10 | 500 | 150 | 15.211 | 2 | 50 | 151.58 | 24.47 | — |
| normal-10 | 500 | 200 | 20.292 | 2 | 50 | 135.04 | 25.56 | — |
| normal-10 | 500 | 250 | 25.385 | 2 | 50 | 142.48 | 26.05 | — |
| normal-10 | 500 | 300 | 30.462 | 2 | 50 | 141.65 | 25.43 | 30.583 |
| normal-10 | 100 | 50 | 5.012 | 1 | 50 | 84.28 | 14.32 | — |
| normal-10 | 100 | 100 | 10.116 | 1 | 50 | 82.84 | 13.33 | — |
| normal-10 | 100 | 150 | 15.226 | 1 | 50 | 84.97 | 13.85 | — |
| normal-10 | 100 | 200 | 20.332 | 2 | 50 | 85.98 | 13.81 | — |
| normal-10 | 100 | 250 | 25.437 | 1 | 50 | 83.84 | 13.81 | — |
| normal-10 | 100 | 300 | 30.534 | 1 | 50 | 85.07 | 13.70 | 30.616 |
| normal-10 | 10 | 50 | 4.992 | 1 | 50 | 52.61 | 2.27 | — |
| normal-10 | 10 | 100 | 10.080 | 1 | 50 | 50.73 | 2.07 | — |
| normal-10 | 10 | 150 | 15.151 | 1 | 50 | 51.46 | 2.01 | — |
| normal-10 | 10 | 200 | 20.243 | 1 | 50 | 15.02 | 2.04 | — |
| normal-10 | 10 | 250 | 25.316 | 1 | 50 | 34.26 | 2.08 | — |
| normal-10 | 10 | 300 | 30.380 | 1 | 50 | 51.73 | 2.07 | 30.388 |
| page-10 | 5 | 50 | 4.995 | 1 | 50 | 12.09 | 1.35 | — |
| page-10 | 5 | 100 | 10.107 | 1 | 50 | 13.94 | 1.33 | — |
| page-10 | 5 | 150 | 15.212 | 1 | 50 | 13.42 | 1.32 | — |
| page-10 | 5 | 200 | 20.332 | 1 | 50 | 10.85 | 1.25 | — |
| page-10 | 5 | 250 | 25.443 | 1 | 50 | 11.38 | 1.21 | — |
| page-10 | 5 | 300 | 30.555 | 1 | 50 | 10.98 | 1.18 | 30.557 |

## Delivery boundaries

Nearest-rank p50 / p95 / p99 milliseconds. REST covers all requests. Other columns pair each observed update with its own request. Before callback is inferred from write-to-done minus callback wall time. The signed gap from REST response to callback entry can be negative because the two paths race. It includes scheduling and SDK work. Android Peerless starts at Java entry and the ordinary binding at managed entry.

| Case | Docs | REST | Before callback | Response to entry | Callback wall |
|---|---:|---|---|---|---|
| normal-5 | 1000 | 22.56 / 55.44 / 82.69 | 291.00 / 658.53 / 718.13 | 264.76 / 636.81 / 688.71 | 44.57 / 60.36 / 64.34 |
| normal-10 | 1000 | 20.97 / 42.35 / 57.16 | 9412.82 / 18889.11 / 19480.79 | 9394.95 / 18868.67 / 19467.03 | 42.86 / 60.00 / 63.34 |
| normal-10 | 500 | 9.99 / 16.64 / 23.16 | 117.58 / 207.93 / 254.19 | 106.62 / 197.04 / 235.26 | 24.63 / 35.90 / 37.92 |
| normal-10 | 100 | 6.37 / 9.82 / 15.26 | 70.30 / 115.40 / 122.06 | 63.50 / 107.52 / 114.05 | 13.83 / 16.67 / 19.75 |
| normal-10 | 10 | 4.99 / 7.69 / 12.48 | 49.16 / 54.39 / 58.28 | 44.29 / 48.95 / 51.01 | 2.09 / 2.52 / 6.60 |
| page-10 | 5 | 7.24 / 11.18 / 20.31 | 10.57 / 52.32 / 56.78 | 2.82 / 45.10 / 47.92 | 1.26 / 1.75 / 2.06 |

## Android main executor

Nearest-rank p50 / p95 / p99 milliseconds. REST and snapshot delivery race. Submission is the SDK call to the executor. Dispatch includes scheduling through Java listener entry and any SDK work inside that runnable before entry.

| Case | Docs | Response to submission | Dispatch | Max dispatch ms |
|---|---:|---|---|---:|
| normal-5 | 1000 | 264.64 / 636.68 / 688.58 | 0.15 / 0.28 / 0.51 | 0.53 |
| normal-10 | 1000 | 9394.74 / 18868.53 / 19466.92 | 0.13 / 0.25 / 0.99 | 23.79 |
| normal-10 | 500 | 106.48 / 196.85 / 235.10 | 0.15 / 0.33 / 0.45 | 26.34 |
| normal-10 | 100 | 63.35 / 107.31 / 113.85 | 0.15 / 0.25 / 0.32 | 2.63 |
| normal-10 | 10 | 44.07 / 48.74 / 50.70 | 0.18 / 0.43 / 0.64 | 0.82 |
| page-10 | 5 | 2.62 / 44.85 / 47.69 | 0.20 / 0.37 / 0.63 | 0.84 |

Android stage totals in seconds for observed updates. The bridge interval covers everything between encoding and managed entry, including the copy and JNI boundary.

| Case | Docs | Java encode | Bridge | Managed decode |
|---|---:|---:|---:|---:|
| normal-5 | 1000 | 4.4734 | 0.0376 | 2.3510 |
| normal-10 | 1000 | 7.9009 | 0.0753 | 5.1290 |
| normal-10 | 500 | 5.0950 | 0.0427 | 2.0890 |
| normal-10 | 100 | 3.1831 | 0.0285 | 0.8838 |
| normal-10 | 10 | 0.4181 | 0.0191 | 0.2160 |
| page-10 | 5 | 0.2468 | 0.0218 | 0.1298 |
