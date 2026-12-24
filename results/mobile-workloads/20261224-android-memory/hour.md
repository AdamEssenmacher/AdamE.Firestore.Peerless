# Android memory study (hour)

| Phase | Active s | Writes | Primary updates | Secondary updates | Swaps | Display intervals | Missed | Baseline B | Warm change B | Removed change B |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| writer | 1220.47 | 6000 | 0 | 0 | 0 | 137610 | 64 | 15177984 | 31952 | 19888 |
| fixed | 1212.43 | 6000 | 6000 | 6000 | 0 | 133303 | 584 | 15199680 | 22720 | 209168 |
| replace | 1235.69 | 6000 | 6000 | 6000 | 19 | 132116 | 551 | 15411920 | 1232 | 9440 |

Native heap changes are process-wide. Warm change compares the last and first third of active settled blocks after dropping the first quarter (round down, minimum one observation per median). Removed change is the median of three post-disposal samples minus the phase baseline. Short runs exercise the harness only.
