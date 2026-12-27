# backlog / peerless-direct

host load before: 18:33  up 6 hrs, 1 user, load averages: 333.83 360.44 250.67
host load after: 18:37  up  6:04, 1 user, load averages: 62.26 203.69 208.36

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.
The app's full-frames switch was set, so its 6 query listeners got full frames: 1656 of them.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| page-10 | 5 | update | 300 | 1.42 / 1.76 / 1.93 | 17.64 / 56.46 / 60.22 | 19832 | 3813 |
| normal-10 | 10 | update | 300 | 2.35 / 2.76 / 3.14 | 40.62 / 59.70 / 64.00 | 37840 | 7632 |
| normal-10 | 100 | update | 300 | 14.38 / 17.20 / 21.92 | 88.63 / 133.64 / 158.49 | 361400 | 76674 |
| normal-10 | 500 | update | 300 | 23.39 / 35.63 / 39.38 | 152.29 / 285.32 / 405.60 | 1805800 | 385475 |
| normal-10 | 1000 | update | 300 | 42.68 / 57.05 / 63.08 | 8490.70 / 17694.33 / 17981.77 | 3619288 | 772471 |
| normal-5 | 1000 | update | 150 | 44.82 / 61.47 / 66.11 | 259.55 / 381.11 / 471.38 | 3611288 | 771471 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| page-10 | 5 | 30.56 | 9.82 | 300/300 | 301 | 0 | 2307 | 1 | 33.33 |
| normal-10 | 10 | 30.57 | 9.81 | 300/300 | 301 | 0 | 2569 | 1 | 33.33 |
| normal-10 | 100 | 30.66 | 9.78 | 300/300 | 301 | 0 | 2489 | 14 | 50.00 |
| normal-10 | 500 | 30.68 | 9.78 | 300/300 | 301 | 0 | 1654 | 186 | 66.67 |
| normal-10 | 1000 | 48.80 | 6.15 | 300/300 | 301 | 0 | 3481 | 870 | 133.33 |
| normal-5 | 1000 | 30.43 | 4.93 | 150/150 | 151 | 0 | 1809 | 412 | 133.33 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| page-10 | 5 | 0.34 | 2/0/0 | 9.9 | 900096 / 4622688 / 491352 | 15113760 / 15119152 / 15106688 | 80 / 91 / 86 |
| normal-10 | 10 | 0.57 | 4/0/0 | 18.1 | 515072 / 4588592 / 483784 | 15109360 / 15110448 / 15087712 | 86 / 90 / 86 |
| normal-10 | 100 | 4.62 | 24/23/0 | 114.0 | 679104 / 2600032 / 483632 | 15089792 / 15124304 / 15103568 | 86 / 90 / 86 |
| normal-10 | 500 | 22.68 | 117/116/0 | 891.0 | 688240 / 7927544 / 492400 | 15104592 / 15164096 / 15135392 | 86 / 90 / 86 |
| normal-10 | 1000 | 28.51 | 249/201/81 | 2809.9 | 888856 / 14716832 / 491536 | 15137232 / 15142704 / 15140976 | 86 / 90 / 86 |
| normal-5 | 1000 | 22.82 | 135/101/36 | 1427.1 | 891920 / 13834528 / 488408 | 15141088 / 15160640 / 15143920 | 86 / 90 / 86 |

## Writer and callback progress

Elapsed times start with the paced loop. Behind counts versions still outstanding after draining queued observations just after each REST response. Latency and callback medians cover only observed versions in each 50-write block. The final conversion can precede the final REST response.

| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| page-10 | 5 | 50 | 5.016 | 1 | 50 | 16.99 | 1.57 | — |
| page-10 | 5 | 100 | 10.116 | 1 | 50 | 20.67 | 1.49 | — |
| page-10 | 5 | 150 | 15.216 | 1 | 50 | 17.15 | 1.47 | — |
| page-10 | 5 | 200 | 20.301 | 1 | 50 | 15.47 | 1.34 | — |
| page-10 | 5 | 250 | 25.385 | 1 | 50 | 21.26 | 1.32 | — |
| page-10 | 5 | 300 | 30.481 | 1 | 50 | 19.26 | 1.32 | 30.522 |
| normal-10 | 10 | 50 | 5.003 | 1 | 50 | 22.62 | 2.55 | — |
| normal-10 | 10 | 100 | 10.116 | 1 | 50 | 53.88 | 2.42 | — |
| normal-10 | 10 | 150 | 15.199 | 1 | 50 | 19.15 | 2.34 | — |
| normal-10 | 10 | 200 | 20.302 | 1 | 50 | 53.92 | 2.30 | — |
| normal-10 | 10 | 250 | 25.386 | 1 | 50 | 52.80 | 2.31 | — |
| normal-10 | 10 | 300 | 30.474 | 1 | 50 | 32.84 | 2.26 | 30.483 |
| normal-10 | 100 | 50 | 5.033 | 1 | 50 | 88.45 | 14.61 | — |
| normal-10 | 100 | 100 | 10.153 | 1 | 50 | 85.47 | 14.50 | — |
| normal-10 | 100 | 150 | 15.252 | 1 | 50 | 89.04 | 14.61 | — |
| normal-10 | 100 | 200 | 20.349 | 2 | 50 | 97.19 | 14.43 | — |
| normal-10 | 100 | 250 | 25.460 | 2 | 50 | 89.42 | 14.33 | — |
| normal-10 | 100 | 300 | 30.572 | 1 | 50 | 85.54 | 14.17 | 30.647 |
| normal-10 | 500 | 50 | 5.038 | 1 | 50 | 154.99 | 23.97 | — |
| normal-10 | 500 | 100 | 10.132 | 2 | 50 | 196.19 | 21.38 | — |
| normal-10 | 500 | 150 | 15.230 | 1 | 50 | 148.88 | 24.18 | — |
| normal-10 | 500 | 200 | 20.332 | 1 | 50 | 156.04 | 22.96 | — |
| normal-10 | 500 | 250 | 25.424 | 1 | 50 | 139.68 | 24.01 | — |
| normal-10 | 500 | 300 | 30.514 | 2 | 50 | 148.42 | 19.57 | 30.670 |
| normal-10 | 1000 | 50 | 5.032 | 20 | 50 | 1829.27 | 40.61 | — |
| normal-10 | 1000 | 100 | 10.115 | 37 | 50 | 4132.18 | 42.09 | — |
| normal-10 | 1000 | 150 | 15.235 | 54 | 50 | 7073.66 | 43.91 | — |
| normal-10 | 1000 | 200 | 20.387 | 72 | 50 | 10015.84 | 44.15 | — |
| normal-10 | 1000 | 250 | 25.493 | 90 | 50 | 13792.67 | 42.80 | — |
| normal-10 | 1000 | 300 | 30.605 | 109 | 50 | 17211.00 | 43.65 | 48.737 |
| normal-5 | 1000 | 50 | 9.921 | 2 | 50 | 257.87 | 43.30 | — |
| normal-5 | 1000 | 100 | 20.041 | 2 | 50 | 260.03 | 44.80 | — |
| normal-5 | 1000 | 150 | 30.137 | 2 | 50 | 262.83 | 48.02 | 30.401 |

## Delivery boundaries

Nearest-rank p50 / p95 / p99 milliseconds. REST covers all requests. Other columns pair each observed update with its own request. Before callback is inferred from write-to-done minus callback wall time. The signed gap from REST response to callback entry can be negative because the two paths race. It includes scheduling and SDK work. Android Peerless starts at Java entry and the ordinary binding at managed entry.

| Case | Docs | REST | Before callback | Response to entry | Callback wall |
|---|---:|---|---|---|---|
| page-10 | 5 | 12.09 / 28.29 / 39.10 | 16.13 / 54.92 / 58.72 | 3.32 / 41.01 / 44.69 | 1.42 / 1.76 / 1.93 |
| normal-10 | 10 | 6.24 / 14.67 / 26.86 | 38.79 / 57.02 / 61.56 | 9.29 / 49.10 / 51.68 | 2.35 / 2.76 / 3.14 |
| normal-10 | 100 | 7.35 / 31.33 / 56.18 | 73.93 / 118.94 / 146.65 | 64.99 / 110.60 / 119.34 | 14.38 / 17.20 / 21.92 |
| normal-10 | 500 | 10.82 / 24.06 / 37.32 | 127.56 / 267.78 / 361.40 | 116.29 / 243.31 / 336.80 | 23.39 / 35.63 / 39.38 |
| normal-10 | 1000 | 19.46 / 47.37 / 65.99 | 8440.78 / 17648.57 / 17940.23 | 8425.22 / 17630.67 / 17913.28 | 42.68 / 57.05 / 63.08 |
| normal-5 | 1000 | 19.69 / 35.26 / 49.35 | 215.92 / 330.37 / 416.01 | 194.86 / 310.84 / 390.83 | 44.82 / 61.47 / 66.11 |

## Android main executor

Nearest-rank p50 / p95 / p99 milliseconds. REST and snapshot delivery race. Submission is the SDK call to the executor. Dispatch includes scheduling through Java listener entry and any SDK work inside that runnable before entry.

| Case | Docs | Response to submission | Dispatch | Max dispatch ms |
|---|---:|---|---|---:|
| page-10 | 5 | 3.09 / 40.78 / 44.17 | 0.20 / 0.34 / 0.56 | 31.33 |
| normal-10 | 10 | 9.09 / 48.88 / 51.45 | 0.17 / 0.27 / 0.48 | 0.70 |
| normal-10 | 100 | 64.79 / 110.43 / 119.13 | 0.15 / 0.27 / 0.51 | 4.05 |
| normal-10 | 500 | 116.16 / 243.15 / 336.36 | 0.13 / 0.32 / 0.58 | 1.48 |
| normal-10 | 1000 | 8425.06 / 17630.58 / 17913.16 | 0.13 / 0.25 / 0.95 | 1.15 |
| normal-5 | 1000 | 194.78 / 310.66 / 390.69 | 0.13 / 0.24 / 1.00 | 8.45 |

Android stage totals in seconds for observed updates. The bridge interval covers everything between encoding and managed entry, including the copy and JNI boundary.

| Case | Docs | Java encode | Bridge | Managed decode |
|---|---:|---:|---:|---:|
| page-10 | 5 | 0.2923 | 0.0196 | 0.1248 |
| normal-10 | 10 | 0.4854 | 0.0194 | 0.2010 |
| normal-10 | 100 | 3.3861 | 0.0278 | 0.8731 |
| normal-10 | 500 | 4.8619 | 0.0451 | 2.1875 |
| normal-10 | 1000 | 8.3390 | 0.0790 | 4.4775 |
| normal-5 | 1000 | 4.5356 | 0.0368 | 2.3341 |
