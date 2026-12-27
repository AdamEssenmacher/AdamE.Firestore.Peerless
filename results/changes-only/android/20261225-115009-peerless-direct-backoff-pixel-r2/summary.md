# peerless-direct summary

mode: peerless-direct  
launchId: d62e90862f9b469487d29b742b4b0d3c  
traceRace: False  
project: demo-peerless  
emulator: 127.0.0.1:8181  
runtime: .NET 11.0.1  
nativeAot: True  
device: Pixel 9 Pro XL API 37 arm64-v8a  
byteArrayCopy: counted  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
bulkUpdates: 20 per case; one commit changes 250 then 750 then 1000 of 1000 documents  
stopwatchFrequency: 1000000000  
gc: server=False latency=NoGCRegion available=16340099072  
verify: identical (11 documents, 465 values)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 74, after 10 refused listens 76  
bulk: update-250 1: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 2: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 3: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 4: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 5: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 6: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 7: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 8: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 9: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 10: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 11: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 12: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 13: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 14: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 15: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 16: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 17: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 18: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 19: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 20: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 21: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 22: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 23: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 24: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 25: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 26: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 27: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 28: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 29: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 30: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 31: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 32: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 33: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 34: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 35: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 36: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 37: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 38: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 39: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 40: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 41: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 42: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 43: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 44: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 45: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 46: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 47: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 48: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 49: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 50: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 51: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 52: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 53: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 54: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 55: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 56: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 57: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 58: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 59: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 60: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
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
| warmup | 10 | initial | 1 | 440 | 1.8 [1.8–1.8] | 1.7 [1.7–1.7] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.1 [1.0–1.1] | 1.0 [0.7–1.1] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 18 |
| query | 10 | initial | 1 | 440 | 2.5 [2.5–2.5] | 2.5 [2.5–2.5] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.4 [1.1–2.0] | 1.3 [1.1–2.0] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 54 |
| query | 10 | update | 16 | 440 | 1.4 [1.0–2.7] | 1.3 [0.8–2.0] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 52 |
| query | 100 | initial | 1 | 4400 | 5.4 [5.4–5.4] | 5.2 [5.2–5.2] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 6.3 [5.9–6.9] | 5.5 [5.2–6.3] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 119 |
| query | 100 | update | 16 | 4400 | 11.2 [5.2–15.0] | 11.0 [5.0–14.7] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 80 |
| query | 500 | initial | 1 | 22000 | 31.5 [31.5–31.5] | 26.0 [26.0–26.0] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 25.6 [16.9–26.4] | 24.9 [16.4–25.5] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 197 |
| query | 500 | update | 16 | 22000 | 20.3 [14.0–34.5] | 18.8 [12.6–29.2] | 0.0 [0.0–12.1] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 149 |
| query | 1000 | initial | 1 | 44000 | 38.6 [38.6–38.6] | 37.5 [37.5–37.5] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 45.6 [43.4–47.9] | 41.1 [38.6–42.1] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 268 |
| query | 1000 | update | 16 | 44000 | 47.9 [35.8–62.6] | 43.9 [33.3–50.6] | 9.8 [0.0–18.2] | 1 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 292 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.3 [0.2–0.5] | 0.3 [0.2–0.5] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 10 |
| document | 1 | update | 45 | 44 | 0.5 [0.1–0.9] | 0.5 [0.1–0.6] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 48.4 [48.4–48.4] | 45.5 [45.5–45.5] | 0.0 [0.0–0.0] | 0 | 3449 | 84.0 [84.0–84.0] | 3.0 [3.0–3.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 48.6 [36.9–63.5] | 46.1 [33.4–53.1] | 13.1 [0.0–25.5] | 1 | 3449 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 275 |
| bulk | 1000 | update-750 | 20 | 44000 | 48.6 [36.8–67.2] | 44.0 [34.2–61.1] | 11.3 [0.0–22.9] | 1 | 3449 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 348 |
| bulk | 1000 | update-1000 | 20 | 44000 | 52.8 [44.4–63.1] | 48.8 [38.7–57.3] | 12.2 [0.0–16.6] | 1 | 3449 | 84.0 [68.0–84.0] | 0.0 [-16.0–0.0] | 370 |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.87 | 0.75 | 1.36 | 0.46 | 1.81 |
| warmup | 10 | update, after a settle | 7.1 | 0.77 | 0.54 | 0.83 | 0.30 | 1.07 |
| query | 10 | initial | 7.0 | 1.39 | 1.38 | 1.88 | 0.61 | 2.49 |
| query | 10 | update, after a settle | 7.0 | 0.90 | 0.80 | 1.04 | 0.37 | 1.42 |
| query | 10 | update | 7.0 | 0.92 | 0.82 | 1.08 | 0.37 | 1.43 |
| query | 100 | initial | 70.8 | 3.78 | 3.67 | 4.31 | 1.05 | 5.36 |
| query | 100 | update, after a settle | 70.8 | 4.43 | 3.97 | 4.60 | 1.52 | 6.27 |
| query | 100 | update | 70.8 | 7.72 | 7.57 | 7.93 | 2.89 | 11.15 |
| query | 500 | initial | 355.9 | 22.31 | 18.58 | 23.11 | 8.40 | 31.51 |
| query | 500 | update, after a settle | 355.9 | 17.36 | 16.95 | 17.54 | 7.21 | 25.56 |
| query | 500 | update | 355.9 | 12.98 | 11.71 | 13.15 | 7.76 | 20.27 |
| query | 1000 | initial | 713.4 | 26.16 | 25.24 | 27.32 | 11.31 | 38.63 |
| query | 1000 | update, after a settle | 713.4 | 33.84 | 30.45 | 34.13 | 11.06 | 45.61 |
| query | 1000 | update | 713.4 | 28.29 | 26.21 | 28.93 | 18.22 | 47.85 |
| document | 1 | initial | 0.7 | 0.13 | 0.12 | 0.34 | 0.08 | 0.42 |
| document | 1 | update, after a settle | 0.7 | 0.12 | 0.11 | 0.18 | 0.11 | 0.29 |
| document | 1 | update | 0.7 | 0.23 | 0.22 | 0.30 | 0.15 | 0.47 |
| bulk | 1000 | initial | 712.4 | 36.95 | 34.53 | 38.08 | 10.36 | 48.44 |
| bulk | 1000 | update-250 | 712.4 | 29.51 | 25.17 | 29.77 | 22.30 | 48.64 |
| bulk | 1000 | update-750 | 712.4 | 32.06 | 29.39 | 32.31 | 19.37 | 48.57 |
| bulk | 1000 | update-1000 | 712.4 | 33.98 | 29.94 | 34.29 | 21.00 | 52.84 |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 0

Partial snapshots skipped: 0

## Settled references (after forced .NET + Java GC)

| phase | docs | point | GREF | weak GREF | surfaced peers |
|---|---:|---|---:|---:|---:|
| warmup | 10 | before-listen | 74 | 0 | 22 |
| warmup | 10 | after-initial | 83 | 0 | 25 |
| warmup | 10 | after-update-1 | 83 | 0 | 25 |
| warmup | 10 | after-update-2 | 83 | 0 | 25 |
| warmup | 10 | after-update-3 | 83 | 0 | 25 |
| warmup | 10 | after-remove | 80 | 0 | 22 |
| query | 10 | before-listen | 80 | 0 | 22 |
| query | 10 | after-initial | 83 | 0 | 25 |
| query | 10 | after-update-5 | 83 | 0 | 25 |
| query | 10 | after-update-10 | 83 | 0 | 25 |
| query | 10 | after-update-15 | 83 | 0 | 25 |
| query | 10 | after-update-20 | 83 | 0 | 25 |
| query | 10 | after-remove | 80 | 0 | 22 |
| query | 100 | before-listen | 80 | 0 | 22 |
| query | 100 | after-initial | 83 | 0 | 25 |
| query | 100 | after-update-5 | 83 | 0 | 25 |
| query | 100 | after-update-10 | 83 | 0 | 25 |
| query | 100 | after-update-15 | 83 | 0 | 25 |
| query | 100 | after-update-20 | 83 | 0 | 25 |
| query | 100 | after-remove | 80 | 0 | 22 |
| query | 500 | before-listen | 80 | 0 | 22 |
| query | 500 | after-initial | 83 | 0 | 25 |
| query | 500 | after-update-5 | 83 | 0 | 25 |
| query | 500 | after-update-10 | 83 | 0 | 25 |
| query | 500 | after-update-15 | 83 | 0 | 25 |
| query | 500 | after-update-20 | 83 | 0 | 25 |
| query | 500 | after-remove | 80 | 0 | 22 |
| query | 1000 | before-listen | 80 | 0 | 22 |
| query | 1000 | after-initial | 83 | 0 | 25 |
| query | 1000 | after-update-5 | 83 | 0 | 25 |
| query | 1000 | after-update-10 | 83 | 0 | 25 |
| query | 1000 | after-update-15 | 83 | 0 | 25 |
| query | 1000 | after-update-20 | 83 | 0 | 25 |
| query | 1000 | after-remove | 80 | 0 | 22 |
| document | 1 | before-listen | 80 | 0 | 22 |
| document | 1 | after-initial | 84 | 0 | 25 |
| document | 1 | after-update-12 | 84 | 0 | 25 |
| document | 1 | after-update-24 | 84 | 0 | 25 |
| document | 1 | after-update-36 | 84 | 0 | 25 |
| document | 1 | after-update-48 | 84 | 0 | 25 |
| document | 1 | after-remove | 81 | 0 | 22 |
| bulk | 1000 | before-listen | 81 | 0 | 22 |
| bulk | 1000 | after-initial | 84 | 0 | 25 |
| bulk | 1000 | after-update-5 | 84 | 0 | 25 |
| bulk | 1000 | after-update-10 | 84 | 0 | 25 |
| bulk | 1000 | after-update-15 | 84 | 0 | 25 |
| bulk | 1000 | after-update-20 | 84 | 0 | 25 |
| bulk | 1000 | after-update-25 | 84 | 0 | 25 |
| bulk | 1000 | after-update-30 | 84 | 0 | 25 |
| bulk | 1000 | after-update-35 | 84 | 0 | 25 |
| bulk | 1000 | after-update-40 | 84 | 0 | 25 |
| bulk | 1000 | after-update-45 | 84 | 0 | 25 |
| bulk | 1000 | after-update-50 | 84 | 0 | 25 |
| bulk | 1000 | after-update-55 | 84 | 0 | 25 |
| bulk | 1000 | after-update-60 | 84 | 0 | 25 |
| bulk | 1000 | after-remove | 81 | 0 | 22 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 630 | 120 | 549 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 631 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 631 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-remove | 631 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | before-listen | 631 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial-unsettled | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-5 | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-10 | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-15 | 634 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-20 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-remove | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | before-listen | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial-unsettled | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-5 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-10 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-15 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-20 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-remove | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | before-listen | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial-unsettled | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-5 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-10 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-15 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-20 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 626 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | before-listen | 626 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial-unsettled | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-5 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-10 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-15 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-20 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-25 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-30 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-35 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-40 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-45 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-50 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-55 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-60 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-remove | 626 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
