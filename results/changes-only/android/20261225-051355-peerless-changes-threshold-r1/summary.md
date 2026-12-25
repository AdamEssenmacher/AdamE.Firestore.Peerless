# peerless-changes summary

mode: peerless-changes  
launchId: f707718933e24d84a0049a87fa14b285  
traceRace: False  
project: demo-peerless  
emulator: 10.0.2.2:8181  
runtime: .NET 11.0.1  
nativeAot: True  
device: sdk_gphone64_arm64 API 36 arm64-v8a  
byteArrayCopy: counted  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
bulkUpdates: 20 per case; one commit changes 250 then 750 then 1000 of 1000 documents  
stopwatchFrequency: 1000000000  
gc: server=False latency=NoGCRegion available=2592632832  
verify: identical (11 documents, 465 values)  
verifyChanges: same as the full frames (4 snapshots, 3 compared; 1 full and 3 changes-only frames; 1 added, 1 removed, 1 moved, 1 replaced, 0 rewrapped; 12 documents kept as the same object)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 11 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 76, after 10 refused listens 78  
frames: warmup 10: full 1, changes 0 at the initial snapshot; 3 update callbacks: full +0, changes +3  
frames: query 10: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
frames: query 100: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
frames: query 500: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
frames: query 1000: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
bulk: update-250 1: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes  
bulk: update-250 2: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183337 bytes  
bulk: update-250 3: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184089 bytes  
bulk: update-250 4: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183582 bytes  
bulk: update-250 5: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes  
bulk: update-250 6: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183337 bytes  
bulk: update-250 7: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184089 bytes  
bulk: update-250 8: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183582 bytes  
bulk: update-250 9: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes  
bulk: update-250 10: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183337 bytes  
bulk: update-250 11: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184089 bytes  
bulk: update-250 12: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183582 bytes  
bulk: update-250 13: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes  
bulk: update-250 14: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183337 bytes  
bulk: update-250 15: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184089 bytes  
bulk: update-250 16: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183582 bytes  
bulk: update-250 17: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes  
bulk: update-250 18: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183337 bytes  
bulk: update-250 19: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184089 bytes  
bulk: update-250 20: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183582 bytes  
bulk: update-750 21: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550686 bytes  
bulk: update-750 22: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550936 bytes  
bulk: update-750 23: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550931 bytes  
bulk: update-750 24: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550179 bytes  
bulk: update-750 25: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550686 bytes  
bulk: update-750 26: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550936 bytes  
bulk: update-750 27: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550931 bytes  
bulk: update-750 28: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550179 bytes  
bulk: update-750 29: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550686 bytes  
bulk: update-750 30: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550936 bytes  
bulk: update-750 31: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550931 bytes  
bulk: update-750 32: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550179 bytes  
bulk: update-750 33: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550686 bytes  
bulk: update-750 34: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550936 bytes  
bulk: update-750 35: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550931 bytes  
bulk: update-750 36: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550179 bytes  
bulk: update-750 37: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550686 bytes  
bulk: update-750 38: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550936 bytes  
bulk: update-750 39: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550931 bytes  
bulk: update-750 40: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550179 bytes  
bulk: update-1000 41: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 42: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 43: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 44: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 45: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 46: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 47: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 48: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 49: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 50: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 51: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 52: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 53: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 54: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 55: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 56: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 57: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 58: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 59: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
bulk: update-1000 60: 1000 of 1000 documents changed in the callback; full frame (fallback); 729480 bytes  
frames: bulk 1000: full 1, changes 0 at the initial snapshot; 60 update callbacks: full +20, changes +40  
outcome: completed

Per callback, medians with [min–max]. Wall and CPU in ms; alloc in KB.

*GREF peak* is the highest .NET-side JNI global reference count seen during the callback (sampled after each
document), as an absolute count: **what an app sees**, since an app never forces the settles this benchmark
does. *Peak over settled* is that peak minus the count at the last settle point (forced .NET and Java GC).
Subtracting removes only the references that survive a full GC; references earlier callbacks left for the GC
since that settle are still included, so the figure grows with the number of callbacks since the settle.
Cadence: a settle before listening, after the initial snapshot, and after every 5th update in the query phases; every 12th update in the single-document phase; every update in the warmup. *Update, after a settle* rows are the updates that come
straight after a settle point; *update* rows are the rest. The .NET counter excludes ~435 cached
java.lang.Class references that ART's own table (below) includes.

| phase | docs | kind | n | values | wall ms | main-thread CPU ms | GC pause ms | gen0 GCs | alloc KB | GREF peak | peak over settled | write→done ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 36 | 85.0 [85.0–85.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.1 [0.1–0.2] | 0.1 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 12 |
| query | 10 | initial | 1 | 440 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 36 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 0.1 [0.1–0.2] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 9 |
| query | 10 | update | 16 | 440 | 0.1 [0.1–0.2] | 0.1 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 16 |
| query | 100 | initial | 1 | 4400 | 1.5 [1.5–1.5] | 1.4 [1.4–1.4] | 0.0 [0.0–0.0] | 0 | 345 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 6 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 17 |
| query | 100 | update | 16 | 4400 | 0.1 [0.1–0.7] | 0.1 [0.0–0.1] | 0.0 [0.0–0.0] | 0 | 6 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 15 |
| query | 500 | initial | 1 | 22000 | 4.8 [4.8–4.8] | 4.7 [4.7–4.7] | 0.0 [0.0–0.0] | 0 | 1724 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 9 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 59 |
| query | 500 | update | 16 | 22000 | 0.1 [0.1–0.2] | 0.1 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 9 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 41 |
| query | 1000 | initial | 1 | 44000 | 12.2 [12.2–12.2] | 10.7 [10.7–10.7] | 1.8 [1.8–1.8] | 1 | 3449 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 82 |
| query | 1000 | update | 16 | 44000 | 0.1 [0.1–0.2] | 0.1 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 13 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 80 |
| document | 1 | initial | 1 | 44 | 0.6 [0.6–0.6] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.1 [0.1–0.2] | 0.1 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 14 |
| document | 1 | update | 45 | 44 | 0.1 [0.1–0.2] | 0.1 [0.0–0.2] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 11.6 [11.6–11.6] | 10.1 [10.1–10.1] | 1.8 [1.8–1.8] | 1 | 3449 | 86.0 [86.0–86.0] | 3.0 [3.0–3.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 5.7 [3.9–7.6] | 4.9 [3.8–6.8] | 0.0 [0.0–3.0] | 0 | 872 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 94 |
| bulk | 1000 | update-750 | 20 | 44000 | 14.4 [11.2–18.5] | 13.6 [11.0–17.5] | 0.0 [0.0–4.7] | 0 | 2594 | 86.0 [69.0–86.0] | 0.0 [-17.0–0.0] | 126 |
| bulk | 1000 | update-1000 | 20 | 44000 | 20.1 [15.5–22.9] | 18.6 [15.1–20.9] | 3.6 [0.0–4.7] | 1 | 3449 | 86.0 [69.0–86.0] | 0.0 [-17.0–0.0] | 147 |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.12 | 0.11 | 0.21 | 0.05 | 0.26 |
| warmup | 10 | update, after a settle | 0.7 | 0.07 | 0.07 | 0.09 | 0.03 | 0.12 |
| query | 10 | initial | 7.1 | 0.15 | 0.15 | 0.23 | 0.06 | 0.29 |
| query | 10 | update, after a settle | 0.7 | 0.07 | 0.07 | 0.09 | 0.03 | 0.12 |
| query | 10 | update | 0.7 | 0.07 | 0.06 | 0.08 | 0.02 | 0.10 |
| query | 100 | initial | 70.8 | 0.89 | 0.89 | 1.06 | 0.45 | 1.51 |
| query | 100 | update, after a settle | 0.7 | 0.07 | 0.07 | 0.09 | 0.02 | 0.11 |
| query | 100 | update | 0.7 | 0.07 | 0.06 | 0.08 | 0.02 | 0.10 |
| query | 500 | initial | 355.9 | 2.96 | 2.96 | 3.09 | 1.66 | 4.75 |
| query | 500 | update, after a settle | 0.7 | 0.06 | 0.06 | 0.08 | 0.02 | 0.10 |
| query | 500 | update | 0.7 | 0.05 | 0.05 | 0.07 | 0.02 | 0.10 |
| query | 1000 | initial | 713.4 | 7.21 | 6.04 | 7.43 | 4.74 | 12.18 |
| query | 1000 | update, after a settle | 0.7 | 0.06 | 0.06 | 0.08 | 0.02 | 0.10 |
| query | 1000 | update | 0.7 | 0.06 | 0.05 | 0.07 | 0.03 | 0.10 |
| document | 1 | initial | 0.7 | 0.13 | 0.12 | 0.54 | 0.04 | 0.58 |
| document | 1 | update, after a settle | 0.7 | 0.05 | 0.05 | 0.06 | 0.02 | 0.09 |
| document | 1 | update | 0.7 | 0.04 | 0.04 | 0.06 | 0.02 | 0.08 |
| bulk | 1000 | initial | 712.4 | 6.63 | 5.64 | 6.85 | 4.71 | 11.55 |
| bulk | 1000 | update-250 | 179.2 | 3.41 | 3.36 | 3.43 | 0.74 | 5.67 |
| bulk | 1000 | update-750 | 537.9 | 11.60 | 10.70 | 11.64 | 2.52 | 14.44 |
| bulk | 1000 | update-1000 | 712.4 | 13.79 | 12.84 | 13.82 | 6.12 | 20.07 |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 0

Partial snapshots skipped: 0

## Settled references (after forced .NET + Java GC)

| phase | docs | point | GREF | weak GREF | surfaced peers |
|---|---:|---|---:|---:|---:|
| warmup | 10 | before-listen | 76 | 0 | 23 |
| warmup | 10 | after-initial | 85 | 0 | 26 |
| warmup | 10 | after-update-1 | 85 | 0 | 26 |
| warmup | 10 | after-update-2 | 85 | 0 | 26 |
| warmup | 10 | after-update-3 | 85 | 0 | 26 |
| warmup | 10 | after-remove | 82 | 0 | 23 |
| query | 10 | before-listen | 82 | 0 | 23 |
| query | 10 | after-initial | 85 | 0 | 26 |
| query | 10 | after-update-5 | 85 | 0 | 26 |
| query | 10 | after-update-10 | 85 | 0 | 26 |
| query | 10 | after-update-15 | 85 | 0 | 26 |
| query | 10 | after-update-20 | 85 | 0 | 26 |
| query | 10 | after-remove | 82 | 0 | 23 |
| query | 100 | before-listen | 82 | 0 | 23 |
| query | 100 | after-initial | 85 | 0 | 26 |
| query | 100 | after-update-5 | 85 | 0 | 26 |
| query | 100 | after-update-10 | 85 | 0 | 26 |
| query | 100 | after-update-15 | 85 | 0 | 26 |
| query | 100 | after-update-20 | 85 | 0 | 26 |
| query | 100 | after-remove | 82 | 0 | 23 |
| query | 500 | before-listen | 82 | 0 | 23 |
| query | 500 | after-initial | 85 | 0 | 26 |
| query | 500 | after-update-5 | 85 | 0 | 26 |
| query | 500 | after-update-10 | 85 | 0 | 26 |
| query | 500 | after-update-15 | 85 | 0 | 26 |
| query | 500 | after-update-20 | 85 | 0 | 26 |
| query | 500 | after-remove | 82 | 0 | 23 |
| query | 1000 | before-listen | 82 | 0 | 23 |
| query | 1000 | after-initial | 85 | 0 | 26 |
| query | 1000 | after-update-5 | 85 | 0 | 26 |
| query | 1000 | after-update-10 | 85 | 0 | 26 |
| query | 1000 | after-update-15 | 85 | 0 | 26 |
| query | 1000 | after-update-20 | 85 | 0 | 26 |
| query | 1000 | after-remove | 82 | 0 | 23 |
| document | 1 | before-listen | 82 | 0 | 23 |
| document | 1 | after-initial | 86 | 0 | 26 |
| document | 1 | after-update-12 | 86 | 0 | 26 |
| document | 1 | after-update-24 | 86 | 0 | 26 |
| document | 1 | after-update-36 | 86 | 0 | 26 |
| document | 1 | after-update-48 | 86 | 0 | 26 |
| document | 1 | after-remove | 83 | 0 | 23 |
| bulk | 1000 | before-listen | 83 | 0 | 23 |
| bulk | 1000 | after-initial | 86 | 0 | 26 |
| bulk | 1000 | after-update-5 | 86 | 0 | 26 |
| bulk | 1000 | after-update-10 | 86 | 0 | 26 |
| bulk | 1000 | after-update-15 | 86 | 0 | 26 |
| bulk | 1000 | after-update-20 | 86 | 0 | 26 |
| bulk | 1000 | after-update-25 | 86 | 0 | 26 |
| bulk | 1000 | after-update-30 | 86 | 0 | 26 |
| bulk | 1000 | after-update-35 | 86 | 0 | 26 |
| bulk | 1000 | after-update-40 | 86 | 0 | 26 |
| bulk | 1000 | after-update-45 | 86 | 0 | 26 |
| bulk | 1000 | after-update-50 | 86 | 0 | 26 |
| bulk | 1000 | after-update-55 | 86 | 0 | 26 |
| bulk | 1000 | after-update-60 | 86 | 0 | 26 |
| bulk | 1000 | after-remove | 83 | 0 | 23 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 606 | 107 | 525 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 610 | 107 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 610 | 107 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 610 | 107 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 610 | 107 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 610 | 107 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 607 | 107 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 607 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 10 | after-remove | 607 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 100 | before-listen | 607 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial-unsettled | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-5 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-10 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-15 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-20 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 100 | after-remove | 607 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 500 | before-listen | 607 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial-unsettled | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-5 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-10 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-15 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-20 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 500 | after-remove | 607 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 1000 | before-listen | 607 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial-unsettled | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-5 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-10 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-15 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-20 | 610 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-remove | 607 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| document | 1 | before-listen | 607 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| document | 1 | after-initial-unsettled | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| document | 1 | after-initial | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| document | 1 | after-update-12 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| document | 1 | after-update-24 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| document | 1 | after-update-36 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| document | 1 | after-update-48 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| document | 1 | after-remove | 608 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | before-listen | 608 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-initial-unsettled | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-initial | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-5 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-10 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-15 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-20 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-25 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-30 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-35 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-40 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-45 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-50 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-55 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-60 | 611 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-remove | 608 | 109 | 527 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
