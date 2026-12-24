# Android memory study (short-reverse)

| Phase | Active s | Writes | Primary updates | Secondary updates | Swaps | Display intervals | Missed | Baseline B | Warm change B | Removed change B |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| replace | 121.17 | 600 | 600 | 600 | 1 | 10971 | 77 | 15174272 | -368 | 138848 |
| fixed | 121.11 | 600 | 600 | 600 | 0 | 13769 | 75 | 15314928 | 1280 | 4992 |
| writer | 121.11 | 600 | 0 | 0 | 0 | 13198 | 7 | 15321728 | -7744 | -7824 |

Native heap changes are process-wide. Warm change compares the last and first third of active settled blocks after dropping the first quarter (round down, minimum one observation per median). Removed change is the median of three post-disposal samples minus the phase baseline. Short runs exercise the harness only.
