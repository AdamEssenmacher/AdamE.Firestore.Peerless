# backlog / peerless-direct

Run `d5df411b`. Host load averages (1, 5 and 15 minutes) went from 25.48 204.25 391.31 to 120.94 147.95 323.80.

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| normal-10 | 10 | update | 300 | 2.40 / 3.00 / 4.11 | 53.05 / 59.80 / 63.25 | 37840 | 7632 |
| normal-10 | 100 | update | 300 | 14.37 / 18.07 / 21.28 | 92.53 / 137.75 / 148.40 | 361400 | 76674 |
| normal-10 | 500 | update | 300 | 22.98 / 33.25 / 35.96 | 445.66 / 714.23 / 739.62 | 1805800 | 385475 |
| normal-10 | 1000 | update | 300 | 44.18 / 55.94 / 60.55 | 17065.85 / 35958.59 / 36979.22 | 3619288 | 772471 |
| normal-5 | 1000 | update | 150 | 45.25 / 55.39 / 60.57 | 543.80 / 717.54 / 781.15 | 3611288 | 771471 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-10 | 10 | 30.57 | 9.81 | 300/300 | 301 | 0 | 1832 | 1 | 33.33 |
| normal-10 | 100 | 30.61 | 9.80 | 300/300 | 301 | 0 | 2388 | 6 | 66.67 |
| normal-10 | 500 | 30.69 | 9.77 | 300/300 | 301 | 0 | 1695 | 146 | 50.00 |
| normal-10 | 1000 | 69.30 | 4.33 | 300/300 | 301 | 0 | 6009 | 738 | 116.67 |
| normal-5 | 1000 | 30.49 | 4.92 | 150/150 | 151 | 0 | 1695 | 414 | 116.67 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| normal-10 | 10 | 0.51 | 3/0/0 | 15.2 | 514272 / 4800224 / 463312 | 15196544 / 15203312 / 15189952 | 80 / 90 / 86 |
| normal-10 | 100 | 3.99 | 24/23/0 | 115.7 | 658632 / 6564256 / 468136 | 15191712 / 15292128 / 15292128 | 86 / 90 / 86 |
| normal-10 | 500 | 19.47 | 100/99/0 | 716.7 | 669248 / 8756232 / 473256 | 15294208 / 16462976 / 16462976 | 86 / 90 / 86 |
| normal-10 | 1000 | 17.24 | 201/195/50 | 1874.7 | 869712 / 8460968 / 471040 | 16463056 / 17887216 / 17887216 | 86 / 90 / 86 |
| normal-5 | 1000 | 19.55 | 100/98/48 | 1041.7 | 867080 / 12392456 / 470384 | 17887920 / 17896672 / 17888336 | 86 / 90 / 86 |

## Writer and callback progress

Elapsed times start with the paced loop. Behind counts versions still outstanding after draining queued observations just after each REST response. Latency and callback medians cover only observed versions in each 50-write block. The final conversion can precede the final REST response.

| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-10 | 10 | 50 | 5.011 | 1 | 50 | 17.66 | 2.64 | — |
| normal-10 | 10 | 100 | 10.101 | 1 | 50 | 53.45 | 2.49 | — |
| normal-10 | 10 | 150 | 15.184 | 1 | 50 | 51.24 | 2.38 | — |
| normal-10 | 10 | 200 | 20.284 | 1 | 50 | 53.65 | 2.37 | — |
| normal-10 | 10 | 250 | 25.372 | 1 | 50 | 54.03 | 2.37 | — |
| normal-10 | 10 | 300 | 30.469 | 1 | 50 | 45.53 | 2.31 | 30.477 |
| normal-10 | 100 | 50 | 5.012 | 1 | 50 | 97.90 | 15.62 | — |
| normal-10 | 100 | 100 | 10.107 | 1 | 50 | 91.83 | 14.69 | — |
| normal-10 | 100 | 150 | 15.214 | 1 | 50 | 94.15 | 14.45 | — |
| normal-10 | 100 | 200 | 20.319 | 2 | 50 | 91.84 | 14.12 | — |
| normal-10 | 100 | 250 | 25.434 | 2 | 50 | 91.96 | 14.29 | — |
| normal-10 | 100 | 300 | 30.518 | 1 | 50 | 87.50 | 13.59 | 30.596 |
| normal-10 | 500 | 50 | 5.012 | 4 | 50 | 325.03 | 24.88 | — |
| normal-10 | 500 | 100 | 10.109 | 7 | 50 | 624.86 | 20.65 | — |
| normal-10 | 500 | 150 | 15.212 | 6 | 50 | 688.47 | 21.64 | — |
| normal-10 | 500 | 200 | 20.299 | 5 | 50 | 533.00 | 23.59 | — |
| normal-10 | 500 | 250 | 25.409 | 2 | 50 | 266.57 | 22.66 | — |
| normal-10 | 500 | 300 | 30.497 | 2 | 50 | 198.08 | 23.33 | 30.693 |
| normal-10 | 1000 | 50 | 5.014 | 23 | 50 | 2153.12 | 41.37 | — |
| normal-10 | 1000 | 100 | 10.120 | 45 | 50 | 6013.31 | 39.87 | — |
| normal-10 | 1000 | 150 | 15.218 | 66 | 50 | 11100.41 | 44.70 | — |
| normal-10 | 1000 | 200 | 20.299 | 89 | 50 | 23461.04 | 49.24 | — |
| normal-10 | 1000 | 250 | 25.757 | 117 | 50 | 31469.15 | 47.94 | — |
| normal-10 | 1000 | 300 | 32.038 | 151 | 50 | 35478.72 | 41.89 | 69.287 |
| normal-5 | 1000 | 50 | 9.941 | 3 | 50 | 549.73 | 46.08 | — |
| normal-5 | 1000 | 100 | 20.037 | 4 | 50 | 641.65 | 45.50 | — |
| normal-5 | 1000 | 150 | 30.137 | 2 | 50 | 336.72 | 44.79 | 30.486 |
