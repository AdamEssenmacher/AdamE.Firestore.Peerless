# backlog / peerless-direct

Run `c904a7ec`. Host load averages (1, 5 and 15 minutes) went from 17.90 16.21 12.08 to 469.15 193.61 83.85.

Device Pixel 9 Pro XL API 37 arm64-v8a. Native memory uses Android native heap allocated bytes.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| normal-10 | 10 | update | 300 | 2.39 / 3.10 / 3.34 | 50.96 / 59.90 / 62.55 | 37840 | 7632 |
| normal-10 | 100 | update | 300 | 14.13 / 17.54 / 20.10 | 92.11 / 136.06 / 139.91 | 361400 | 76674 |
| normal-10 | 500 | update | 300 | 23.46 / 33.59 / 37.02 | 453.69 / 814.83 / 984.06 | 1805800 | 385475 |
| normal-10 | 1000 | update | 300 | 43.76 / 55.73 / 58.74 | 19074.37 / 48309.64 / 48716.57 | 3619288 | 772471 |
| normal-5 | 1000 | update | 150 | 46.32 / 55.92 / 60.67 | 533.71 / 5747.77 / 6040.03 | 3611288 | 771471 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-10 | 10 | 30.60 | 9.80 | 300/300 | 301 | 0 | 1879 | 0 | 24.96 |
| normal-10 | 100 | 30.60 | 9.80 | 300/300 | 301 | 0 | 3145 | 12 | 50.00 |
| normal-10 | 500 | 31.84 | 9.42 | 300/300 | 301 | 0 | 1813 | 164 | 83.33 |
| normal-10 | 1000 | 82.81 | 3.62 | 300/300 | 301 | 0 | 5022 | 710 | 116.67 |
| normal-5 | 1000 | 36.71 | 4.09 | 150/150 | 151 | 0 | 2056 | 417 | 116.67 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| normal-10 | 10 | 0.51 | 3/0/0 | 11.8 | 478648 / 4727832 / 426112 | 15190848 / 15197184 / 15185392 | 80 / 90 / 86 |
| normal-10 | 100 | 3.99 | 24/23/0 | 102.4 | 621432 / 4385904 / 431352 | 15186400 / 15295488 / 15295488 | 86 / 90 / 86 |
| normal-10 | 500 | 18.77 | 100/99/0 | 788.7 | 632464 / 8723392 / 432528 | 15297440 / 16454496 / 16454496 | 86 / 90 / 86 |
| normal-10 | 1000 | 14.42 | 201/195/55 | 1908.0 | 828984 / 8744096 / 440880 | 16456448 / 17879776 / 17879776 | 86 / 90 / 86 |
| normal-5 | 1000 | 16.24 | 100/98/48 | 1061.8 | 828848 / 12372448 / 435064 | 17880608 / 17895312 / 17882432 | 86 / 90 / 86 |

## Writer and callback progress

Elapsed times start with the paced loop. Behind counts versions still outstanding after draining queued observations just after each REST response. Latency and callback medians cover only observed versions in each 50-write block. The final conversion can precede the final REST response.

| Case | Docs | Writes | Response s | Behind | Updates | Median latency ms | Median callback ms | Final conversion s |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| normal-10 | 10 | 50 | 5.005 | 1 | 50 | 54.74 | 2.66 | — |
| normal-10 | 10 | 100 | 10.094 | 1 | 50 | 16.90 | 2.38 | — |
| normal-10 | 10 | 150 | 15.185 | 1 | 50 | 54.51 | 2.32 | — |
| normal-10 | 10 | 200 | 20.292 | 1 | 50 | 34.42 | 2.33 | — |
| normal-10 | 10 | 250 | 25.401 | 1 | 50 | 18.56 | 2.34 | — |
| normal-10 | 10 | 300 | 30.502 | 1 | 50 | 16.39 | 2.39 | 30.551 |
| normal-10 | 100 | 50 | 5.017 | 2 | 50 | 92.50 | 14.87 | — |
| normal-10 | 100 | 100 | 10.114 | 1 | 50 | 92.68 | 14.14 | — |
| normal-10 | 100 | 150 | 15.200 | 1 | 50 | 92.53 | 14.48 | — |
| normal-10 | 100 | 200 | 20.283 | 1 | 50 | 92.10 | 14.12 | — |
| normal-10 | 100 | 250 | 25.388 | 2 | 50 | 93.27 | 13.97 | — |
| normal-10 | 100 | 300 | 30.501 | 1 | 50 | 89.86 | 13.12 | 30.585 |
| normal-10 | 500 | 50 | 5.010 | 5 | 50 | 458.32 | 23.94 | — |
| normal-10 | 500 | 100 | 10.121 | 3 | 50 | 206.38 | 23.70 | — |
| normal-10 | 500 | 150 | 15.209 | 5 | 50 | 297.08 | 23.57 | — |
| normal-10 | 500 | 200 | 20.331 | 7 | 50 | 619.49 | 23.95 | — |
| normal-10 | 500 | 250 | 25.432 | 4 | 50 | 617.88 | 19.69 | — |
| normal-10 | 500 | 300 | 30.629 | 6 | 50 | 442.44 | 25.41 | 31.835 |
| normal-10 | 1000 | 50 | 5.022 | 23 | 50 | 2043.31 | 41.34 | — |
| normal-10 | 1000 | 100 | 10.115 | 44 | 50 | 5811.69 | 39.49 | — |
| normal-10 | 1000 | 150 | 15.214 | 66 | 50 | 14129.88 | 44.51 | — |
| normal-10 | 1000 | 200 | 20.417 | 94 | 50 | 29866.90 | 49.21 | — |
| normal-10 | 1000 | 250 | 27.344 | 123 | 50 | 41560.13 | 47.42 | — |
| normal-10 | 1000 | 300 | 33.269 | 153 | 50 | 47544.66 | 41.72 | 82.806 |
| normal-5 | 1000 | 50 | 9.921 | 2 | 50 | 287.03 | 42.85 | — |
| normal-5 | 1000 | 100 | 20.115 | 9 | 50 | 545.92 | 45.87 | — |
| normal-5 | 1000 | 150 | 30.690 | 21 | 50 | 3883.60 | 48.99 | 36.710 |
