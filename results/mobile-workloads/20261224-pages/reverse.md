# backlog-reverse / peerless-direct

Run `62add00e`. Host load averages (1, 5 and 15 minutes) went from 27.45 71.15 90.00 to 48.53 57.86 79.21.

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| normal-5 | 1000 | update | 150 | 44.73 / 55.17 / 57.85 | 272.97 / 385.54 / 425.40 | 3611288 | 771471 |
| normal-10 | 1000 | update | 300 | 41.85 / 53.02 / 57.18 | 11718.94 / 23327.99 / 24336.21 | 3619288 | 772471 |
| normal-10 | 500 | update | 300 | 23.94 / 34.79 / 39.11 | 708.61 / 1873.12 / 1918.35 | 1805800 | 385475 |
| normal-10 | 100 | update | 300 | 13.86 / 17.42 / 22.08 | 87.76 / 135.19 / 143.40 | 361400 | 76674 |
| normal-10 | 10 | update | 300 | 2.07 / 2.53 / 2.85 | 50.60 / 58.40 / 66.17 | 37840 | 7632 |
| page-10 | 5 | update | 300 | 1.21 / 1.69 / 2.48 | 15.33 / 57.04 / 88.04 | 19832 | 3813 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 30.38 | 4.94 | 150/150 | 151 | 0 | 1917 | 382 | 116.67 |
| normal-10 | 1000 | 55.00 | 5.45 | 300/300 | 301 | 0 | 2988 | 651 | 116.67 |
| normal-10 | 500 | 32.01 | 9.37 | 300/300 | 301 | 0 | 1767 | 167 | 66.67 |
| normal-10 | 100 | 30.60 | 9.80 | 300/300 | 301 | 0 | 2567 | 10 | 50.00 |
| normal-10 | 10 | 30.57 | 9.81 | 300/300 | 301 | 0 | 1831 | 2 | 50.00 |
| page-10 | 5 | 30.57 | 9.81 | 300/300 | 301 | 0 | 2959 | 1 | 33.33 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 19.62 | 99/92/36 | 989.0 | 863616 / 19616096 / 440792 | 15179280 / 17883616 / 17883616 | 80 / 90 / 86 |
| normal-10 | 1000 | 21.71 | 201/196/43 | 1845.4 | 836768 / 8240432 / 452600 | 17886832 / 17924064 / 17864816 | 86 / 90 / 86 |
| normal-10 | 500 | 18.67 | 100/99/0 | 735.7 | 652952 / 6630208 / 455232 | 17866224 / 17909776 / 17876464 | 86 / 90 / 86 |
| normal-10 | 100 | 3.99 | 24/23/0 | 117.0 | 646480 / 6558208 / 449456 | 17877360 / 17914528 / 17893456 | 86 / 90 / 86 |
| normal-10 | 10 | 0.51 | 3/0/0 | 12.0 | 464776 / 4673456 / 441296 | 17894224 / 17898784 / 17886832 | 86 / 90 / 86 |
| page-10 | 5 | 0.31 | 2/0/0 | 8.4 | 840928 / 4216272 / 441704 | 17888384 / 17888832 / 17888016 | 86 / 91 / 86 |

## Writer and callback progress

Elapsed times start with the paced loop. Behind counts versions still outstanding after draining queued observations just after each REST response. Latency and callback medians cover only observed versions in each 50-write block. The final conversion can precede the final REST response.

| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-5 | 1000 | 50 | 9.929 | 2 | 50 | 267.93 | 42.58 | — |
| normal-5 | 1000 | 100 | 20.024 | 1 | 50 | 287.60 | 44.75 | — |
| normal-5 | 1000 | 150 | 30.157 | 2 | 50 | 272.21 | 48.22 | 30.377 |
| normal-10 | 1000 | 50 | 5.026 | 24 | 50 | 2246.33 | 40.77 | — |
| normal-10 | 1000 | 100 | 10.121 | 44 | 50 | 6052.22 | 41.02 | — |
| normal-10 | 1000 | 150 | 15.214 | 68 | 50 | 9756.40 | 40.33 | — |
| normal-10 | 1000 | 200 | 20.326 | 89 | 50 | 13812.06 | 45.65 | — |
| normal-10 | 1000 | 250 | 25.457 | 107 | 50 | 18270.57 | 45.81 | — |
| normal-10 | 1000 | 300 | 30.548 | 130 | 50 | 22582.15 | 40.71 | 54.994 |
| normal-10 | 500 | 50 | 5.012 | 2 | 50 | 146.28 | 26.10 | — |
| normal-10 | 500 | 100 | 10.104 | 2 | 50 | 149.57 | 20.60 | — |
| normal-10 | 500 | 150 | 15.259 | 7 | 50 | 409.76 | 24.41 | — |
| normal-10 | 500 | 200 | 20.385 | 9 | 50 | 885.36 | 24.86 | — |
| normal-10 | 500 | 250 | 25.457 | 18 | 50 | 1676.25 | 24.72 | — |
| normal-10 | 500 | 300 | 30.568 | 16 | 50 | 1658.24 | 23.15 | 32.008 |
| normal-10 | 100 | 50 | 4.998 | 1 | 50 | 86.48 | 14.16 | — |
| normal-10 | 100 | 100 | 10.093 | 1 | 50 | 85.50 | 13.96 | — |
| normal-10 | 100 | 150 | 15.201 | 2 | 50 | 88.61 | 13.79 | — |
| normal-10 | 100 | 200 | 20.296 | 2 | 50 | 92.27 | 13.68 | — |
| normal-10 | 100 | 250 | 25.409 | 1 | 50 | 85.03 | 13.90 | — |
| normal-10 | 100 | 300 | 30.508 | 2 | 50 | 88.44 | 13.64 | 30.592 |
| normal-10 | 10 | 50 | 4.997 | 1 | 50 | 48.20 | 2.19 | — |
| normal-10 | 10 | 100 | 10.096 | 1 | 50 | 17.76 | 2.11 | — |
| normal-10 | 10 | 150 | 15.192 | 1 | 50 | 50.52 | 2.02 | — |
| normal-10 | 10 | 200 | 20.280 | 1 | 50 | 51.04 | 2.05 | — |
| normal-10 | 10 | 250 | 25.376 | 1 | 50 | 51.61 | 2.06 | — |
| normal-10 | 10 | 300 | 30.475 | 1 | 50 | 50.54 | 2.06 | 30.482 |
| page-10 | 5 | 50 | 4.998 | 1 | 50 | 15.01 | 1.35 | — |
| page-10 | 5 | 100 | 10.100 | 1 | 50 | 17.54 | 1.25 | — |
| page-10 | 5 | 150 | 15.198 | 1 | 50 | 18.15 | 1.19 | — |
| page-10 | 5 | 200 | 20.273 | 1 | 50 | 15.35 | 1.19 | — |
| page-10 | 5 | 250 | 25.376 | 1 | 50 | 14.32 | 1.21 | — |
| page-10 | 5 | 300 | 30.486 | 1 | 50 | 14.54 | 1.16 | 30.489 |

## Delivery boundaries

Nearest-rank p50 / p95 / p99 milliseconds. REST covers all requests. Other columns pair each observed update with its own request. Before callback is inferred from write-to-done minus callback wall time. The signed gap from REST response to callback entry can be negative because the two paths race. It includes scheduling and SDK work. Android Peerless starts at Java entry and the ordinary binding at managed entry.

| Case | Docs | REST | Before callback | Response to entry | Callback wall |
|---|---:|---|---|---|---|
| normal-5 | 1000 | 19.58 / 27.86 / 42.45 | 224.30 / 338.45 / 379.17 | 203.88 / 300.58 / 357.99 | 44.73 / 55.17 / 57.85 |
| normal-10 | 1000 | 19.48 / 26.65 / 48.50 | 11675.22 / 23285.62 / 24300.19 | 11654.01 / 23249.84 / 24276.55 | 41.85 / 53.02 / 57.18 |
| normal-10 | 500 | 15.18 / 41.92 / 58.95 | 690.64 / 1851.22 / 1888.71 | 671.01 / 1831.21 / 1869.92 | 23.94 / 34.79 / 39.11 |
| normal-10 | 100 | 7.91 / 28.66 / 75.25 | 73.29 / 121.50 / 130.62 | 63.86 / 110.39 / 116.51 | 13.86 / 17.42 / 22.08 |
| normal-10 | 10 | 6.09 / 10.49 / 25.48 | 48.54 / 55.89 / 64.47 | 42.49 / 48.20 / 51.19 | 2.07 / 2.53 / 2.85 |
| page-10 | 5 | 10.27 / 27.93 / 82.42 | 13.95 / 55.39 / 86.73 | 2.40 / 43.14 / 46.11 | 1.21 / 1.69 / 2.48 |

Android stage totals in seconds for observed updates. The bridge interval covers everything between encoding and managed entry, including the copy and JNI boundary.

| Case | Docs | Java encode | Bridge | Managed decode |
|---|---:|---:|---:|---:|
| normal-5 | 1000 | 4.4522 | 0.0359 | 2.1834 |
| normal-10 | 1000 | 8.4126 | 0.0773 | 3.9828 |
| normal-10 | 500 | 5.0329 | 0.0462 | 2.1464 |
| normal-10 | 100 | 3.0838 | 0.0293 | 0.9000 |
| normal-10 | 10 | 0.4070 | 0.0191 | 0.2038 |
| page-10 | 5 | 0.2408 | 0.0498 | 0.1234 |
