# peerless-direct summary

mode: peerless-direct  
launchId: 735d18403afd474ca29a02ae6d209609  
traceRace: False  
project: demo-peerless  
emulator: 127.0.0.1:8381  
runtime: .NET 11.0.1  
nativeAot: True  
device: Pixel 9 Pro XL API 37 arm64-v8a  
byteArrayCopy: counted  
sizes: 1000,5000,10000  
updatesPerSize: 20  
singleUpdates: 50  
stopwatchFrequency: 1000000000  
gc: server=False latency=NoGCRegion available=16340099072  
verify: identical (11 documents, 465 values)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 74, after 10 refused listens 76  
queryFrames: warmup-10: full; full 4, changes-only 0, not raised 0, skipped callbacks 0  
queryFrames: query-1000: full; full 21, changes-only 0, not raised 0, skipped callbacks 0  
queryFrames: query-5000: full; full 21, changes-only 0, not raised 0, skipped callbacks 0  
queryFrames: query-10000: full; full 21, changes-only 0, not raised 0, skipped callbacks 0  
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
| warmup | 10 | initial | 1 | 440 | 1.9 [1.9–1.9] | 1.8 [1.8–1.8] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.1 [0.7–1.6] | 1.1 [0.7–1.5] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 16 |
| query | 1000 | initial | 1 | 44000 | 53.7 [53.7–53.7] | 51.9 [51.9–51.9] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 40.4 [35.0–50.1] | 39.8 [34.4–48.4] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 245 |
| query | 1000 | update | 16 | 44000 | 46.8 [35.9–56.6] | 45.0 [35.4–55.7] | 9.5 [0.0–14.6] | 1 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 248 |
| query | 5000 | initial | 1 | 220000 | 138.9 [138.9–138.9] | 137.3 [137.3–137.3] | 12.7 [12.7–12.7] | 3 | 17335 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 5000 | update, after a settle | 4 | 220000 | 128.1 [123.5–129.6] | 126.2 [121.8–127.5] | 12.6 [12.1–12.8] | 3 | 17335 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 920 |
| query | 5000 | update | 16 | 220000 | 136.1 [107.4–193.0] | 128.2 [106.4–156.2] | 27.0 [14.9–42.2] | 4 | 17335 | 83.0 [67.0–83.0] | 0.0 [-16.0–0.0] | 838 |
| query | 10000 | initial | 1 | 440000 | 383.5 [383.5–383.5] | 237.2 [237.2–237.2] | 53.1 [53.1–53.1] | 7 | 34694 | 67.0 [67.0–67.0] | -13.0 [-13.0–-13.0] |  |
| query | 10000 | update, after a settle | 4 | 440000 | 315.7 [233.2–334.3] | 219.5 [213.1–230.9] | 47.0 [39.5–50.9] | 6 | 34694 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 1634 |
| query | 10000 | update | 16 | 440000 | 312.7 [209.3–393.4] | 215.8 [191.1–249.5] | 49.8 [31.4–72.1] | 7 | 34694 | 83.0 [67.0–83.0] | 0.0 [-16.0–0.0] | 1726 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.2 [0.2–0.4] | 0.2 [0.2–0.3] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 13 |
| document | 1 | update | 45 | 44 | 0.5 [0.1–0.8] | 0.5 [0.1–0.7] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 16 |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.75 | 0.71 | 1.31 | 0.56 | 1.87 |
| warmup | 10 | update, after a settle | 7.1 | 0.74 | 0.73 | 0.81 | 0.32 | 1.12 |
| query | 1000 | initial | 713.4 | 43.54 | 41.83 | 44.65 | 9.07 | 53.73 |
| query | 1000 | update, after a settle | 713.4 | 30.77 | 30.25 | 31.01 | 9.32 | 40.43 |
| query | 1000 | update | 713.4 | 28.00 | 27.52 | 28.32 | 17.85 | 46.85 |
| query | 5000 | initial | 3588.4 | 98.58 | 97.18 | 100.21 | 38.68 | 138.89 |
| query | 5000 | update, after a settle | 3588.4 | 88.87 | 87.14 | 89.21 | 38.60 | 128.06 |
| query | 5000 | update | 3588.4 | 81.23 | 79.87 | 81.63 | 60.03 | 136.14 |
| query | 10000 | initial | 7191.9 | 257.80 | 122.56 | 262.18 | 121.32 | 383.49 |
| query | 10000 | update, after a settle | 7191.9 | 228.12 | 134.07 | 228.74 | 88.87 | 315.70 |
| query | 10000 | update | 7191.9 | 199.06 | 120.58 | 199.68 | 98.89 | 312.73 |
| document | 1 | initial | 0.7 | 0.20 | 0.19 | 0.35 | 0.06 | 0.41 |
| document | 1 | update, after a settle | 0.7 | 0.10 | 0.10 | 0.15 | 0.07 | 0.23 |
| document | 1 | update | 0.7 | 0.25 | 0.24 | 0.33 | 0.14 | 0.47 |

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
| query | 1000 | before-listen | 80 | 0 | 22 |
| query | 1000 | after-initial | 83 | 0 | 25 |
| query | 1000 | after-update-5 | 83 | 0 | 25 |
| query | 1000 | after-update-10 | 83 | 0 | 25 |
| query | 1000 | after-update-15 | 83 | 0 | 25 |
| query | 1000 | after-update-20 | 83 | 0 | 25 |
| query | 1000 | after-remove | 80 | 0 | 22 |
| query | 5000 | before-listen | 80 | 0 | 22 |
| query | 5000 | after-initial | 83 | 0 | 25 |
| query | 5000 | after-update-5 | 83 | 0 | 25 |
| query | 5000 | after-update-10 | 83 | 0 | 25 |
| query | 5000 | after-update-15 | 83 | 0 | 25 |
| query | 5000 | after-update-20 | 83 | 0 | 25 |
| query | 5000 | after-remove | 80 | 0 | 22 |
| query | 10000 | before-listen | 80 | 0 | 22 |
| query | 10000 | after-initial | 83 | 0 | 25 |
| query | 10000 | after-update-5 | 83 | 0 | 25 |
| query | 10000 | after-update-10 | 83 | 0 | 25 |
| query | 10000 | after-update-15 | 83 | 0 | 25 |
| query | 10000 | after-update-20 | 83 | 0 | 25 |
| query | 10000 | after-remove | 80 | 0 | 22 |
| document | 1 | before-listen | 80 | 0 | 22 |
| document | 1 | after-initial | 84 | 0 | 25 |
| document | 1 | after-update-12 | 84 | 0 | 25 |
| document | 1 | after-update-24 | 84 | 0 | 25 |
| document | 1 | after-update-36 | 84 | 0 | 25 |
| document | 1 | after-update-48 | 84 | 0 | 25 |
| document | 1 | after-remove | 81 | 0 | 22 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 632 | 120 | 549 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 633 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | before-listen | 633 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial-unsettled | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-5 | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-10 | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-15 | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-20 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 5000 | before-listen | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-initial-unsettled | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-initial | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-5 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-10 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-15 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-20 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-remove | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | before-listen | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-initial-unsettled | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-initial | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-5 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-10 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-15 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-20 | 628 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-remove | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 625 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 626 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
