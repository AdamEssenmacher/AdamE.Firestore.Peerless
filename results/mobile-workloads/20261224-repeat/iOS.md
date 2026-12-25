# repeat / peerless

host load before: 122.97 131.07 150.07
host load after: 382.96 392.79 327.27

Device iPhone iOS 27.2.1 Arm64 simulator=False model=device. Native memory uses Darwin malloc size_in_use bytes.

Percentiles use nearest rank p50 / p95 / p99. Latency covers REST send to completed conversion for observed versions only. Gaps can reflect coalescing. Display misses estimate scheduler intervals, not GPU presentation. Compare equivalent device and host conditions only.

| Case | Docs | Callback | N | Wall ms | Latency ms | Median allocated B | Median frame B |
|---|---:|---|---:|---|---|---:|---:|
| repeat-1 | 100 | update | 3000 | 6.79 / 9.02 / 9.55 | 53.17 / 80.97 / 153.06 | 361400 | 76574 |
| repeat-1 | 100 | secondary | 3000 | 0.44 / 0.65 / 0.70 | 46.05 / 73.85 / 144.88 | 19872 | 3828 |
| repeat-2 | 100 | update | 3000 | 6.80 / 9.02 / 9.57 | 53.32 / 92.65 / 155.85 | 361400 | 76574 |
| repeat-2 | 100 | secondary | 3000 | 0.44 / 0.65 / 0.69 | 46.12 / 85.67 / 148.39 | 19872 | 3828 |
| repeat-3 | 100 | update | 3000 | 6.81 / 8.98 / 9.57 | 52.71 / 90.35 / 167.75 | 361400 | 76574 |
| repeat-3 | 100 | secondary | 3000 | 0.43 / 0.65 / 0.70 | 45.57 / 83.39 / 158.00 | 19872 | 3828 |
| repeat-4 | 100 | update | 3000 | 6.78 / 8.97 / 9.51 | 51.19 / 72.70 / 107.16 | 361400 | 76574 |
| repeat-4 | 100 | secondary | 3000 | 0.43 / 0.65 / 0.68 | 44.04 / 65.58 / 99.18 | 19872 | 3828 |
| repeat-5 | 100 | update | 3000 | 6.79 / 9.05 / 9.58 | 51.92 / 69.01 / 94.67 | 361400 | 76574 |
| repeat-5 | 100 | secondary | 3000 | 0.43 / 0.65 / 0.68 | 44.78 / 61.45 / 86.49 | 19872 | 3828 |
| repeat-6 | 100 | update | 3000 | 6.77 / 9.01 / 9.51 | 53.61 / 91.58 / 142.58 | 361400 | 76574 |
| repeat-6 | 100 | secondary | 3000 | 0.43 / 0.65 / 0.68 | 46.47 / 84.63 / 135.67 | 19872 | 3828 |

## Delivery

| Case | Docs | Elapsed s | Actual Hz | Updates / writes | Final version | Replacements | UI intervals | Est. missed | Max gap ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| repeat-1 | 100 | 616.35 | 4.87 | 3000/3000 | 3001 | 9 | 36978 | 0 | 16.81 |
| repeat-2 | 100 | 615.31 | 4.88 | 3000/3000 | 3001 | 9 | 36915 | 0 | 16.81 |
| repeat-3 | 100 | 616.41 | 4.87 | 3000/3000 | 3001 | 9 | 36975 | 6 | 33.34 |
| repeat-4 | 100 | 615.17 | 4.88 | 3000/3000 | 3001 | 9 | 36907 | 0 | 16.81 |
| repeat-5 | 100 | 614.66 | 4.88 | 3000/3000 | 3001 | 9 | 36876 | 0 | 16.81 |
| repeat-6 | 100 | 615.78 | 4.87 | 3000/3000 | 3001 | 9 | 36943 | 0 | 16.81 |

## Process resources

Levels show before / sampled peak / settled. Allocation includes the harness. Reference counts are Android JNI globals or Apple peer table entries.

| Case | Docs | MiB/s | Gen 0/1/2 | GC pause ms | Heap B | Native B | References |
|---|---:|---:|---:|---:|---:|---:|---:|
| repeat-1 | 100 | 2.10 | 324/162/3 | 654.8 | 878304 / 7422288 / 633248 | 4122560 / 5610752 / 4400240 | 5 / 7 / 5 |
| repeat-2 | 100 | 2.10 | 324/162/3 | 653.5 | 830120 / 7366704 / 633248 | 4401616 / 6073376 / 4830672 | 5 / 7 / 5 |
| repeat-3 | 100 | 2.10 | 324/162/3 | 660.8 | 821896 / 7757984 / 633792 | 4835104 / 6861104 / 5259008 | 5 / 7 / 5 |
| repeat-4 | 100 | 2.10 | 324/162/3 | 653.4 | 830072 / 7451432 / 626144 | 5262288 / 6957200 / 5713376 | 5 / 7 / 5 |
| repeat-5 | 100 | 2.10 | 324/162/3 | 648.2 | 821896 / 7467800 / 626144 | 5716272 / 7275520 / 6131920 | 5 / 7 / 5 |
| repeat-6 | 100 | 2.10 | 324/162/3 | 644.9 | 821896 / 7779440 / 632984 | 6134816 / 7692528 / 6603088 | 5 / 7 / 5 |

## Native heap through disposal (bytes)

| Cycle | Last active | Disposed | After 30 s idle | Forced settle |
|---|---:|---:|---:|---:|
| repeat-1 | 5254464 | 5057984 | 4400256 | 4400240 |
| repeat-2 | 5615936 | 5419424 | 4830752 | 4830672 |
| repeat-3 | 6070608 | 5874160 | 5258160 | 5259008 |
| repeat-4 | 6549104 | 6352560 | 5712528 | 5713376 |
| repeat-5 | 6919632 | 6723184 | 6120960 | 6131920 |
| repeat-6 | 7331920 | 7132896 | 6603168 | 6603088 |

## Warmed medians

Each block covers 3,000 writes after discarding the first 3,000. Growth flags require investigation. Flat medians alone cannot establish leak freedom.

| Counter | Block 2 | Block 3 | Block 4 | Block 5 | Block 6 | Review |
|---|---:|---:|---:|---:|---:|---|
| Heap bytes | 4514796.0 | 4660048.0 | 4629988.0 | 4659456.0 | 4628200.0 | Review raw series |
| Native bytes | 5769464.0 | 6228944.0 | 6621448.0 | 7053832.0 | 7462360.0 | Investigate monotonic growth |
| References | 7.0 | 7.0 | 7.0 | 7.0 | 7.0 | Review raw series |
