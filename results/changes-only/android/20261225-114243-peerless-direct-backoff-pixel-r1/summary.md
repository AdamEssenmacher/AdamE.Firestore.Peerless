# peerless-direct summary

mode: peerless-direct  
launchId: 75af71d55da6426dbd6a4b2be88fc651  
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
| warmup | 10 | initial | 1 | 440 | 2.1 [2.1–2.1] | 1.8 [1.8–1.8] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.7 [0.5–1.3] | 0.7 [0.5–1.2] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 15 |
| query | 10 | initial | 1 | 440 | 1.5 [1.5–1.5] | 1.5 [1.5–1.5] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.3 [0.7–2.2] | 1.3 [0.7–2.2] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 37 |
| query | 10 | update | 16 | 440 | 1.2 [0.5–2.8] | 1.0 [0.5–2.7] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 16 |
| query | 100 | initial | 1 | 4400 | 6.1 [6.1–6.1] | 5.9 [5.9–5.9] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 6.7 [6.3–6.9] | 6.3 [5.8–6.6] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 82 |
| query | 100 | update | 16 | 4400 | 9.4 [4.8–17.3] | 8.0 [4.4–16.9] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 79 |
| query | 500 | initial | 1 | 22000 | 22.1 [22.1–22.1] | 21.7 [21.7–21.7] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 28.2 [14.4–36.8] | 27.0 [14.2–35.3] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 188 |
| query | 500 | update | 16 | 22000 | 25.8 [20.4–35.0] | 25.2 [20.0–32.0] | 0.0 [0.0–10.0] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 177 |
| query | 1000 | initial | 1 | 44000 | 45.2 [45.2–45.2] | 42.4 [42.4–42.4] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 40.2 [38.6–47.5] | 39.1 [34.9–46.9] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 302 |
| query | 1000 | update | 16 | 44000 | 47.3 [35.1–55.1] | 44.2 [34.6–52.5] | 9.2 [0.0–17.4] | 1 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 256 |
| document | 1 | initial | 1 | 44 | 0.5 [0.5–0.5] | 0.5 [0.5–0.5] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.3 [0.2–0.4] | 0.3 [0.2–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 11 |
| document | 1 | update | 45 | 44 | 0.4 [0.1–1.2] | 0.4 [0.1–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 37.2 [37.2–37.2] | 34.9 [34.9–34.9] | 0.0 [0.0–0.0] | 0 | 3449 | 84.0 [84.0–84.0] | 3.0 [3.0–3.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 47.3 [17.6–57.6] | 44.7 [17.2–55.8] | 12.3 [0.0–18.8] | 1 | 3449 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 270 |
| bulk | 1000 | update-750 | 20 | 44000 | 51.1 [39.9–69.8] | 47.9 [35.6–62.7] | 10.7 [0.0–23.1] | 1 | 3449 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 283 |
| bulk | 1000 | update-1000 | 20 | 44000 | 51.2 [42.1–63.3] | 47.3 [39.7–57.9] | 12.3 [0.0–18.3] | 1 | 3449 | 84.0 [68.0–84.0] | 0.0 [-16.0–0.0] | 312 |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.79 | 0.62 | 1.41 | 0.72 | 2.13 |
| warmup | 10 | update, after a settle | 7.1 | 0.41 | 0.40 | 0.47 | 0.19 | 0.67 |
| query | 10 | initial | 7.0 | 0.70 | 0.68 | 1.19 | 0.29 | 1.49 |
| query | 10 | update, after a settle | 7.0 | 0.88 | 0.86 | 0.99 | 0.31 | 1.30 |
| query | 10 | update | 7.0 | 0.70 | 0.66 | 0.77 | 0.39 | 1.18 |
| query | 100 | initial | 70.8 | 3.44 | 3.31 | 3.89 | 2.18 | 6.07 |
| query | 100 | update, after a settle | 70.8 | 4.57 | 4.27 | 4.72 | 1.88 | 6.66 |
| query | 100 | update | 70.8 | 6.18 | 5.22 | 6.33 | 2.71 | 9.41 |
| query | 500 | initial | 355.9 | 18.41 | 18.03 | 18.79 | 3.28 | 22.07 |
| query | 500 | update, after a settle | 355.9 | 20.10 | 19.39 | 20.50 | 6.33 | 28.20 |
| query | 500 | update | 355.9 | 16.68 | 16.32 | 16.89 | 7.94 | 25.80 |
| query | 1000 | initial | 713.4 | 34.02 | 31.84 | 35.07 | 10.10 | 45.18 |
| query | 1000 | update, after a settle | 713.4 | 31.00 | 29.47 | 31.23 | 10.23 | 40.22 |
| query | 1000 | update | 713.4 | 27.20 | 26.01 | 27.45 | 17.08 | 47.33 |
| document | 1 | initial | 0.7 | 0.19 | 0.18 | 0.45 | 0.09 | 0.54 |
| document | 1 | update, after a settle | 0.7 | 0.14 | 0.13 | 0.19 | 0.10 | 0.30 |
| document | 1 | update | 0.7 | 0.22 | 0.22 | 0.29 | 0.13 | 0.43 |
| bulk | 1000 | initial | 712.4 | 23.25 | 22.26 | 24.29 | 12.90 | 37.19 |
| bulk | 1000 | update-250 | 712.4 | 26.01 | 25.08 | 26.42 | 21.44 | 47.35 |
| bulk | 1000 | update-750 | 712.4 | 32.74 | 30.47 | 32.98 | 18.49 | 51.10 |
| bulk | 1000 | update-1000 | 712.4 | 32.44 | 30.26 | 32.71 | 20.18 | 51.25 |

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
| warmup | 10 | before-listen | 635 | 116 | 549 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-remove | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | before-listen | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial-unsettled | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-5 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-10 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-15 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-20 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-remove | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | before-listen | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial-unsettled | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-5 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-10 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-15 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-20 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-remove | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | before-listen | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial-unsettled | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-5 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-10 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-15 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-20 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 632 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | before-listen | 632 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial-unsettled | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-5 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-10 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-15 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-20 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-25 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-30 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-35 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-40 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-45 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-50 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-55 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-60 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-remove | 626 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
