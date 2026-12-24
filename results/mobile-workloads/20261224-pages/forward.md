# backlog / peerless-direct

Run `466f61d4`. Host load averages (1, 5 and 15 minutes) went from 94.16 122.59 109.43 to 29.77 74.50 91.59.

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| page-10 | 5 | update | 300 | 1.41 / 1.82 / 2.09 | 15.91 / 55.34 / 58.48 | 19832 | 3813 |
| normal-10 | 10 | update | 300 | 2.34 / 2.91 / 3.37 | 30.18 / 59.26 / 66.28 | 37840 | 7632 |
| normal-10 | 100 | update | 300 | 14.16 / 17.52 / 21.41 | 87.48 / 135.16 / 140.84 | 361400 | 76674 |
| normal-10 | 500 | update | 300 | 22.61 / 33.74 / 36.86 | 184.67 / 582.45 / 651.63 | 1805800 | 385475 |
| normal-10 | 1000 | update | 300 | 40.57 / 51.93 / 59.16 | 11174.15 / 20119.15 / 21023.17 | 3619288 | 772471 |
| normal-5 | 1000 | update | 150 | 45.23 / 55.93 / 61.14 | 255.06 / 354.64 / 413.85 | 3611288 | 771471 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| page-10 | 5 | 30.57 | 9.81 | 300/300 | 301 | 0 | 2529 | 1 | 33.33 |
| normal-10 | 10 | 30.60 | 9.80 | 300/300 | 301 | 0 | 1863 | 2 | 50.00 |
| normal-10 | 100 | 30.59 | 9.81 | 300/300 | 301 | 0 | 2070 | 12 | 66.67 |
| normal-10 | 500 | 30.72 | 9.76 | 300/300 | 301 | 0 | 1684 | 159 | 83.33 |
| normal-10 | 1000 | 51.62 | 5.81 | 300/300 | 301 | 0 | 3846 | 615 | 116.67 |
| normal-5 | 1000 | 30.39 | 4.94 | 150/150 | 151 | 0 | 1592 | 409 | 133.33 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| page-10 | 5 | 0.32 | 2/0/0 | 8.7 | 893672 / 4309088 / 475224 | 15175760 / 15176096 / 15173504 | 80 / 91 / 86 |
| normal-10 | 10 | 0.51 | 3/0/0 | 14.5 | 494752 / 4850328 / 508160 | 15175904 / 15177440 / 15158032 | 86 / 90 / 86 |
| normal-10 | 100 | 3.99 | 25/24/0 | 111.3 | 704936 / 3203448 / 512200 | 15160912 / 15285760 / 15285760 | 86 / 90 / 86 |
| normal-10 | 500 | 19.45 | 100/99/0 | 697.9 | 712136 / 8794704 / 512352 | 15286656 / 16447088 / 16447088 | 86 / 90 / 86 |
| normal-10 | 1000 | 23.14 | 200/188/23 | 1650.8 | 908808 / 12446072 / 529624 | 16448800 / 17872768 / 17872768 | 86 / 90 / 86 |
| normal-5 | 1000 | 19.61 | 100/97/47 | 1085.7 | 917592 / 12418888 / 529128 | 17873808 / 17889072 / 17875744 | 86 / 90 / 86 |

## Writer and callback progress

Elapsed times start with the paced loop. Behind counts versions still outstanding after draining queued observations just after each REST response. Latency and callback medians cover only observed versions in each 50-write block. The final conversion can precede the final REST response.

| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| page-10 | 5 | 50 | 4.998 | 1 | 50 | 16.57 | 1.45 | — |
| page-10 | 5 | 100 | 10.098 | 1 | 50 | 15.66 | 1.44 | — |
| page-10 | 5 | 150 | 15.203 | 1 | 50 | 15.37 | 1.44 | — |
| page-10 | 5 | 200 | 20.290 | 1 | 50 | 16.02 | 1.41 | — |
| page-10 | 5 | 250 | 25.370 | 1 | 50 | 16.86 | 1.35 | — |
| page-10 | 5 | 300 | 30.475 | 1 | 50 | 16.18 | 1.35 | 30.478 |
| normal-10 | 10 | 50 | 5.012 | 1 | 50 | 16.73 | 2.54 | — |
| normal-10 | 10 | 100 | 10.122 | 1 | 50 | 53.65 | 2.45 | — |
| normal-10 | 10 | 150 | 15.201 | 1 | 50 | 35.54 | 2.32 | — |
| normal-10 | 10 | 200 | 20.300 | 1 | 50 | 49.87 | 2.35 | — |
| normal-10 | 10 | 250 | 25.392 | 1 | 50 | 14.82 | 2.28 | — |
| normal-10 | 10 | 300 | 30.507 | 1 | 50 | 53.24 | 2.28 | 30.557 |
| normal-10 | 100 | 50 | 4.988 | 1 | 50 | 89.89 | 14.51 | — |
| normal-10 | 100 | 100 | 10.100 | 1 | 50 | 88.44 | 14.73 | — |
| normal-10 | 100 | 150 | 15.224 | 1 | 50 | 88.13 | 13.99 | — |
| normal-10 | 100 | 200 | 20.332 | 1 | 50 | 85.83 | 14.09 | — |
| normal-10 | 100 | 250 | 25.406 | 1 | 50 | 87.91 | 13.97 | — |
| normal-10 | 100 | 300 | 30.493 | 1 | 50 | 84.74 | 13.89 | 30.571 |
| normal-10 | 500 | 50 | 4.990 | 2 | 50 | 156.02 | 21.89 | — |
| normal-10 | 500 | 100 | 10.100 | 2 | 50 | 149.18 | 24.48 | — |
| normal-10 | 500 | 150 | 15.206 | 2 | 50 | 154.66 | 22.40 | — |
| normal-10 | 500 | 200 | 20.310 | 6 | 50 | 329.06 | 25.04 | — |
| normal-10 | 500 | 250 | 25.407 | 2 | 50 | 490.63 | 20.76 | — |
| normal-10 | 500 | 300 | 30.525 | 2 | 50 | 161.32 | 22.76 | 30.722 |
| normal-10 | 1000 | 50 | 5.025 | 24 | 50 | 2221.27 | 41.18 | — |
| normal-10 | 1000 | 100 | 10.122 | 43 | 50 | 5698.65 | 37.01 | — |
| normal-10 | 1000 | 150 | 15.231 | 65 | 50 | 9406.47 | 39.39 | — |
| normal-10 | 1000 | 200 | 20.341 | 83 | 50 | 13468.51 | 40.68 | — |
| normal-10 | 1000 | 250 | 25.420 | 106 | 50 | 16926.29 | 40.73 | — |
| normal-10 | 1000 | 300 | 30.519 | 129 | 50 | 19544.94 | 43.00 | 51.613 |
| normal-5 | 1000 | 50 | 9.923 | 2 | 50 | 251.38 | 47.17 | — |
| normal-5 | 1000 | 100 | 20.057 | 2 | 50 | 231.38 | 45.03 | — |
| normal-5 | 1000 | 150 | 30.160 | 2 | 50 | 277.84 | 44.81 | 30.387 |

## Delivery boundaries

Nearest-rank p50 / p95 / p99 milliseconds. REST covers all requests. Other columns pair each observed update with its own request. Before callback is inferred from write-to-done minus callback wall time. The signed gap from REST response to callback entry can be negative because the two paths race. It includes scheduling and SDK work. Android Peerless starts at Java entry and the ordinary binding at managed entry.

| Case | Docs | REST | Before callback | Response to entry | Callback wall |
|---|---:|---|---|---|---|
| page-10 | 5 | 10.70 / 14.85 / 19.27 | 14.47 / 53.55 / 56.56 | 3.21 / 43.29 / 47.11 | 1.41 / 1.82 / 2.09 |
| normal-10 | 10 | 6.13 / 9.08 / 17.71 | 27.71 / 56.53 / 63.97 | 8.00 / 49.41 / 52.65 | 2.34 / 2.91 / 3.37 |
| normal-10 | 100 | 6.92 / 17.20 / 32.64 | 72.64 / 121.73 / 126.32 | 65.36 / 113.20 / 117.60 | 14.16 / 17.52 / 21.41 |
| normal-10 | 500 | 11.05 / 20.02 / 29.80 | 160.75 / 563.97 / 626.08 | 148.71 / 551.57 / 614.35 | 22.61 / 33.74 / 36.86 |
| normal-10 | 1000 | 19.29 / 38.42 / 44.73 | 11132.88 / 20075.25 / 20981.78 | 11113.21 / 20054.64 / 20962.69 | 40.57 / 51.93 / 59.16 |
| normal-5 | 1000 | 16.78 / 28.16 / 61.80 | 208.08 / 304.14 / 369.35 | 190.28 / 277.82 / 355.34 | 45.23 / 55.93 / 61.14 |

Android stage totals in seconds for observed updates. The bridge interval covers everything between encoding and managed entry, including the copy and JNI boundary.

| Case | Docs | Java encode | Bridge | Managed decode |
|---|---:|---:|---:|---:|
| page-10 | 5 | 0.2837 | 0.0247 | 0.1282 |
| normal-10 | 10 | 0.4837 | 0.0265 | 0.2071 |
| normal-10 | 100 | 3.2325 | 0.0323 | 0.8581 |
| normal-10 | 500 | 4.8452 | 0.0376 | 2.0724 |
| normal-10 | 1000 | 8.5179 | 0.0675 | 3.6085 |
| normal-5 | 1000 | 4.4526 | 0.0326 | 2.3557 |
