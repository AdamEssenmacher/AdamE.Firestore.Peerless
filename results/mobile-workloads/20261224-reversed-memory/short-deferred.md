# Android memory study (short-deferred)

| Phase | Active s | Writes | Primary updates | Secondary updates | Swaps | Display intervals | Missed | Baseline B | Warm change B | Removed change B |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| replace | 121.26 | 600 | 600 | 600 | 1 | 13586 | 70 | 15206752 | 192 | 142096 |
| fixed | 121.36 | 600 | 600 | 600 | 0 | 12412 | 44 | 15351760 | -17200 | -3408 |
| writer | 121.13 | 600 | 0 | 0 | 0 | 11543 | 1 | 15350448 | -8000 | -8016 |

Native heap changes are process-wide. Warm change compares the last and first third of active unforced blocks after dropping the first quarter (round down, minimum one observation per median). Removed change is the median of three post-disposal samples minus the phase baseline. Short runs exercise the harness only.
