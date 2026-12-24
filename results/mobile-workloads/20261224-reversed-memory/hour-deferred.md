# Android memory study (hour-deferred)

| Phase | Active s | Writes | Primary updates | Secondary updates | Swaps | Display intervals | Missed | Baseline B | Warm change B | Removed change B |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| replace | 1213.19 | 6000 | 6000 | 6000 | 19 | 135568 | 386 | 15188128 | 38832 | 189744 |
| fixed | 1212.79 | 6000 | 6000 | 6000 | 0 | 138079 | 468 | 15379696 | -1744 | 2864 |
| writer | 1212.27 | 6000 | 0 | 0 | 0 | 145316 | 0 | 15384400 | 10672 | 7440 |

Native heap changes are process-wide. Warm change compares the last and first third of active unforced blocks after dropping the first quarter (round down, minimum one observation per median). Removed change is the median of three post-disposal samples minus the phase baseline. Short runs exercise the harness only.
