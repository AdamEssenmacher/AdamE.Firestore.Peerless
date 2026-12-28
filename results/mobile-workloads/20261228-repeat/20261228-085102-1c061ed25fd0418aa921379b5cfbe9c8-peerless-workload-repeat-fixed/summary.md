# repeat-fixed / peerless

host load before:  8:53  up 20:20, 1 user, load averages: 168.94 80.56 77.19
host load after:  9:58  up 21:25, 1 user, load averages: 27.73 54.15 107.84

Device iPhone iOS 27.2.1 Arm64 simulator=False model=device. Native memory uses Darwin malloc size_in_use bytes.
Its 66 query listeners got what an app's get, changes-only frames: 36058 of them and 66 full frames, and 0 frames the app was not shown (as many callbacks that did not run).

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| repeat-fixed-1 | 100 | update | 3000 | 0.15 / 0.24 / 0.33 | 44.98 / 71.09 / 126.06 | 6320 | 804 |
| repeat-fixed-1 | 100 | secondary | 3000 | 0.23 / 0.38 / 0.42 | 44.73 / 70.82 / 125.80 | 5560 | 804 |
| repeat-fixed-2 | 100 | update | 3000 | 0.15 / 0.24 / 0.33 | 45.84 / 83.24 / 131.65 | 6320 | 804 |
| repeat-fixed-2 | 100 | secondary | 3000 | 0.23 / 0.39 / 0.43 | 45.60 / 82.96 / 131.40 | 5560 | 804 |
| repeat-fixed-3 | 100 | update | 2999 | 0.15 / 0.24 / 0.33 | 45.25 / 77.67 / 125.45 | 6320 | 804 |
| repeat-fixed-3 | 100 | secondary | 2999 | 0.22 / 0.40 / 0.44 | 45.00 / 77.39 / 125.25 | 5560 | 804 |
| repeat-fixed-4 | 100 | update | 3000 | 0.15 / 0.23 / 0.33 | 47.37 / 86.74 / 143.58 | 6320 | 804 |
| repeat-fixed-4 | 100 | secondary | 3000 | 0.22 / 0.40 / 0.44 | 47.13 / 86.54 / 143.26 | 5560 | 804 |
| repeat-fixed-5 | 100 | update | 3000 | 0.15 / 0.23 / 0.33 | 47.03 / 83.73 / 127.54 | 6320 | 804 |
| repeat-fixed-5 | 100 | secondary | 3000 | 0.22 / 0.40 / 0.44 | 46.80 / 83.45 / 127.33 | 5560 | 804 |
| repeat-fixed-6 | 100 | update | 3000 | 0.15 / 0.24 / 0.32 | 44.79 / 64.84 / 90.89 | 6320 | 804 |
| repeat-fixed-6 | 100 | secondary | 3000 | 0.22 / 0.39 / 0.44 | 44.52 / 64.62 / 90.64 | 5560 | 804 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| repeat-fixed-1 | 100 | 615.26 | 4.88 | 3000/3000 | 3001 | 9 | 36913 | 0 | 16.83 |
| repeat-fixed-2 | 100 | 615.76 | 4.87 | 3000/3000 | 3001 | 9 | 36943 | 0 | 16.81 |
| repeat-fixed-3 | 100 | 622.56 | 4.82 | 2999/3000 | 3001 | 9 | 36853 | 497 | 8182.37 |
| repeat-fixed-4 | 100 | 614.98 | 4.88 | 3000/3000 | 3001 | 9 | 36896 | 0 | 16.81 |
| repeat-fixed-5 | 100 | 616.04 | 4.87 | 3000/3000 | 3001 | 9 | 36960 | 0 | 16.81 |
| repeat-fixed-6 | 100 | 614.74 | 4.88 | 3000/3000 | 3001 | 9 | 36881 | 0 | 16.82 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| repeat-fixed-1 | 100 | 0.42 | 66/6/1 | 84.1 | 884208 / 6005640 / 646408 | 4070240 / 5462944 / 4420864 | 5 / 7 / 5 |
| repeat-fixed-2 | 100 | 0.42 | 66/6/1 | 83.7 | 838888 / 5978776 / 677520 | 4421376 / 5573920 / 4432272 | 5 / 7 / 5 |
| repeat-fixed-3 | 100 | 0.42 | 66/6/1 | 74.7 | 837600 / 5903408 / 640216 | 4436608 / 5841264 / 4712032 | 5 / 7 / 5 |
| repeat-fixed-4 | 100 | 0.42 | 66/6/1 | 83.1 | 833144 / 5908536 / 640288 | 4713824 / 5945952 / 4710768 | 5 / 7 / 5 |
| repeat-fixed-5 | 100 | 0.42 | 66/6/1 | 77.1 | 834360 / 5897192 / 644344 | 4710864 / 5870912 / 4750848 | 5 / 7 / 5 |
| repeat-fixed-6 | 100 | 0.42 | 66/6/1 | 75.2 | 834408 / 5925424 / 641128 | 4750944 / 5881232 / 4742576 | 5 / 7 / 5 |

## Native heap through disposal (bytes)

| Cycle | Last active | Disposed | After 30 s idle | Forced settle |
|---|---:|---:|---:|---:|
| repeat-fixed-1 | 5177680 | 4980912 | 4422288 | 4420864 |
| repeat-fixed-2 | 5176048 | 4979312 | 4432960 | 4432272 |
| repeat-fixed-3 | 5450352 | 5251968 | 4713520 | 4712032 |
| repeat-fixed-4 | 5496048 | 5298896 | 4710624 | 4710768 |
| repeat-fixed-5 | 5501504 | 5304800 | 4751760 | 4750848 |
| repeat-fixed-6 | 5519872 | 5323264 | 4732128 | 4742576 |

The Firestore SDK still had the documents, and delivered them from its cache, at the start of: repeat-fixed-2, repeat-fixed-3, repeat-fixed-4, repeat-fixed-5, repeat-fixed-6.

## Warmed medians

Each block covers 3,000 writes after discarding the first 3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.

| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |
|---|---:|---:|---:|---:|---:|---|
| Heap bytes | 3975096.0 | 3913748.0 | 3937328.0 | 3963332.0 | 3938060.0 | Review raw series |
| Native bytes | 5303472.0 | 5433400.0 | 5632992.0 | 5615792.0 | 5588432.0 | Review raw series |
| References | 7.0 | 7.0 | 7.0 | 7.0 | 7.0 | Review raw series |
