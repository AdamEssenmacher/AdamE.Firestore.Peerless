# Android memory study (trace)

| Phase | Active s | Writes | Primary updates | Secondary updates | Swaps | Display intervals | Missed | Baseline B | Warm change B | Removed change B |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| writer | 121.20 | 600 | 0 | 0 | 0 | 12998 | 11 | 15198832 | -7888 | -21440 |
| fixed | 121.47 | 600 | 600 | 600 | 0 | 12780 | 83 | 15179296 | 9328 | 182352 |
| replace | 121.25 | 600 | 600 | 600 | 1 | 14294 | 59 | 15363680 | -5120 | 4080 |

Native heap changes are process-wide. Warm change compares the last and first third of active settled blocks after dropping the first quarter (round down, minimum one observation per median). Removed change is the median of three post-disposal samples minus the phase baseline. Short runs exercise the harness only.
