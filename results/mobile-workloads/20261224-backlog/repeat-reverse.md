# backlog-reverse / peerless-direct

Run `89c50c85`. Host load averages (1, 5 and 15 minutes) went from 142.41 150.30 317.56 to 262.84 183.42 293.34.

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| normal-5 | 1000 | update | 150 | 45.31 / 54.76 / 58.97 | 372.61 / 587.25 / 645.40 | 3611288 | 771471 |
| normal-10 | 1000 | update | 300 | 42.37 / 55.00 / 71.98 | 13036.76 / 24379.52 / 25180.09 | 3619288 | 772471 |
| normal-10 | 500 | update | 300 | 25.13 / 34.30 / 37.51 | 909.26 / 1501.89 / 1634.82 | 1805800 | 385475 |
| normal-10 | 100 | update | 300 | 13.94 / 17.19 / 20.16 | 89.11 / 140.59 / 153.60 | 361400 | 76674 |
| normal-10 | 10 | update | 300 | 2.06 / 2.57 / 2.90 | 53.68 / 156.44 / 242.17 | 37840 | 7632 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 30.53 | 4.91 | 150/150 | 151 | 0 | 1434 | 397 | 133.33 |
| normal-10 | 1000 | 56.28 | 5.33 | 300/300 | 301 | 0 | 3453 | 708 | 133.33 |
| normal-10 | 500 | 31.49 | 9.53 | 300/300 | 301 | 0 | 2708 | 238 | 83.33 |
| normal-10 | 100 | 30.54 | 9.82 | 300/300 | 301 | 0 | 1834 | 11 | 50.00 |
| normal-10 | 10 | 33.55 | 8.94 | 300/300 | 301 | 0 | 3855 | 2 | 41.67 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 19.52 | 100/94/44 | 1033.1 | 898064 / 12374744 / 461824 | 15168784 / 17864112 / 17864112 | 80 / 90 / 86 |
| normal-10 | 1000 | 21.22 | 201/196/54 | 2047.3 | 858400 / 8758256 / 466528 | 17866400 / 17893152 / 17847776 | 86 / 90 / 86 |
| normal-10 | 500 | 18.98 | 100/99/0 | 669.2 | 666880 / 8746368 / 467752 | 17849184 / 17906608 / 17851360 | 86 / 90 / 86 |
| normal-10 | 100 | 4.00 | 24/23/0 | 104.7 | 658880 / 4420272 / 467752 | 17853152 / 17884576 / 17854432 | 86 / 90 / 86 |
| normal-10 | 10 | 0.46 | 3/0/0 | 14.0 | 483072 / 4687952 / 463560 | 17855328 / 17860304 / 17847968 | 86 / 90 / 86 |

## Writer and callback progress

Elapsed times start with the paced loop. Behind counts versions still outstanding after draining queued observations just after each REST response. Latency and callback medians cover only observed versions in each 50-write block. The final conversion can precede the final REST response.

| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 50 | 9.929 | 4 | 50 | 511.85 | 47.04 | — |
| normal-5 | 1000 | 100 | 20.027 | 2 | 50 | 307.29 | 44.60 | — |
| normal-5 | 1000 | 150 | 30.164 | 2 | 50 | 328.60 | 46.23 | 30.531 |
| normal-10 | 1000 | 50 | 5.020 | 25 | 50 | 2611.58 | 42.56 | — |
| normal-10 | 1000 | 100 | 10.450 | 48 | 50 | 7194.03 | 40.42 | — |
| normal-10 | 1000 | 150 | 15.524 | 71 | 50 | 10741.70 | 43.38 | — |
| normal-10 | 1000 | 200 | 20.615 | 91 | 50 | 15185.71 | 41.54 | — |
| normal-10 | 1000 | 250 | 25.725 | 115 | 50 | 19514.30 | 44.27 | — |
| normal-10 | 1000 | 300 | 30.845 | 138 | 50 | 23481.48 | 40.94 | 56.273 |
| normal-10 | 500 | 50 | 5.793 | 9 | 50 | 899.65 | 26.07 | — |
| normal-10 | 500 | 100 | 10.977 | 16 | 50 | 1388.91 | 24.81 | — |
| normal-10 | 500 | 150 | 16.093 | 13 | 50 | 1311.03 | 25.81 | — |
| normal-10 | 500 | 200 | 21.184 | 9 | 50 | 1049.37 | 23.89 | — |
| normal-10 | 500 | 250 | 26.288 | 6 | 50 | 757.23 | 23.24 | — |
| normal-10 | 500 | 300 | 31.382 | 2 | 50 | 292.21 | 25.55 | 31.485 |
| normal-10 | 100 | 50 | 4.989 | 1 | 50 | 88.42 | 14.05 | — |
| normal-10 | 100 | 100 | 10.090 | 1 | 50 | 89.94 | 14.23 | — |
| normal-10 | 100 | 150 | 15.174 | 1 | 50 | 88.63 | 13.77 | — |
| normal-10 | 100 | 200 | 20.250 | 1 | 50 | 93.95 | 14.27 | — |
| normal-10 | 100 | 250 | 25.357 | 1 | 50 | 87.25 | 13.60 | — |
| normal-10 | 100 | 300 | 30.470 | 1 | 50 | 87.13 | 13.57 | 30.516 |
| normal-10 | 10 | 50 | 5.006 | 1 | 50 | 51.72 | 2.21 | — |
| normal-10 | 10 | 100 | 10.108 | 1 | 50 | 21.80 | 2.17 | — |
| normal-10 | 10 | 150 | 15.218 | 1 | 50 | 33.48 | 2.06 | — |
| normal-10 | 10 | 200 | 21.030 | 0 | 50 | 57.08 | 2.03 | — |
| normal-10 | 10 | 250 | 27.247 | 1 | 50 | 65.73 | 2.00 | — |
| normal-10 | 10 | 300 | 33.463 | 1 | 50 | 60.18 | 2.00 | 33.465 |
