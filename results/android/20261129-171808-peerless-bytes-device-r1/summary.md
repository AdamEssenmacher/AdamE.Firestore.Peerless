# peerless-bytes summary

mode: peerless-bytes  
project: demo-peerless  
emulator: 127.0.0.1:8181  
runtime: .NET 11.0.0  
nativeAot: True  
device: Pixel 9 Pro XL API 37 arm64-v8a  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
stopwatchFrequency: 1000000000  
gc: server=False latency=NoGCRegion available=16340099072  
verify: identical (11 documents, 465 values)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 74, after 10 refused listens 76  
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
| warmup | 10 | initial | 1 | 440 | 2.9 [2.9–2.9] | 2.7 [2.7–2.7] | 0.0 [0.0–0.0] | 0 | 43 | 82.0 [82.0–82.0] | 8.0 [8.0–8.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 2.6 [1.3–3.1] | 2.5 [1.3–3.0] | 0.0 [0.0–0.0] | 0 | 43 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 72 |
| query | 10 | initial | 1 | 440 | 1.4 [1.4–1.4] | 1.3 [1.3–1.3] | 0.0 [0.0–0.0] | 0 | 43 | 82.0 [82.0–82.0] | 2.0 [2.0–2.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.2 [0.7–1.7] | 1.1 [0.7–1.6] | 0.0 [0.0–0.0] | 0 | 43 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 45 |
| query | 10 | update | 16 | 440 | 1.8 [0.6–3.5] | 1.7 [0.6–3.5] | 0.0 [0.0–0.0] | 0 | 43 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 56 |
| query | 100 | initial | 1 | 4400 | 6.8 [6.8–6.8] | 6.6 [6.6–6.6] | 0.0 [0.0–0.0] | 0 | 416 | 82.0 [82.0–82.0] | 2.0 [2.0–2.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 6.4 [5.5–13.2] | 6.2 [5.3–12.9] | 0.0 [0.0–0.0] | 0 | 416 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 97 |
| query | 100 | update | 16 | 4400 | 7.8 [4.8–13.8] | 7.6 [4.5–13.4] | 0.0 [0.0–0.0] | 0 | 416 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 124 |
| query | 500 | initial | 1 | 22000 | 38.2 [38.2–38.2] | 26.6 [26.6–26.6] | 0.0 [0.0–0.0] | 0 | 2080 | 82.0 [82.0–82.0] | 2.0 [2.0–2.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 27.7 [21.9–32.0] | 27.1 [15.8–31.3] | 0.0 [0.0–0.0] | 0 | 2080 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 244 |
| query | 500 | update | 16 | 22000 | 28.8 [23.5–39.8] | 28.3 [23.3–38.9] | 0.0 [0.0–11.7] | 0 | 2080 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 230 |
| query | 1000 | initial | 1 | 44000 | 51.6 [51.6–51.6] | 50.2 [50.2–50.2] | 0.0 [0.0–0.0] | 0 | 4162 | 82.0 [82.0–82.0] | 2.0 [2.0–2.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 48.1 [46.3–49.0] | 46.9 [45.4–47.9] | 0.0 [0.0–0.0] | 0 | 4162 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 398 |
| query | 1000 | update | 16 | 44000 | 51.6 [39.9–56.8] | 49.8 [39.3–54.2] | 10.0 [0.0–17.7] | 1 | 4162 | 82.0 [66.0–82.0] | 0.0 [-16.0–0.0] | 452 |
| document | 1 | initial | 1 | 44 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 6 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.3 [0.2–0.6] | 0.3 [0.2–0.5] | 0.0 [0.0–0.0] | 0 | 6 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 17 |
| document | 1 | update | 45 | 44 | 0.6 [0.2–1.0] | 0.6 [0.2–1.0] | 0.0 [0.0–0.0] | 0 | 6 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 16 |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.22 | 1.05 | 1.98 | 0.88 | 2.85 |
| warmup | 10 | update, after a settle | 7.1 | 1.32 | 1.25 | 1.89 | 0.70 | 2.59 |
| query | 10 | initial | 7.0 | 0.84 | 0.82 | 0.99 | 0.38 | 1.36 |
| query | 10 | update, after a settle | 7.0 | 0.55 | 0.54 | 0.81 | 0.34 | 1.16 |
| query | 10 | update | 7.0 | 1.01 | 0.99 | 1.24 | 0.57 | 1.79 |
| query | 100 | initial | 70.8 | 5.17 | 4.98 | 5.61 | 1.20 | 6.80 |
| query | 100 | update, after a settle | 70.8 | 4.35 | 4.23 | 4.71 | 1.78 | 6.37 |
| query | 100 | update | 70.8 | 4.84 | 4.74 | 5.20 | 2.45 | 7.76 |
| query | 500 | initial | 355.9 | 29.77 | 19.53 | 30.45 | 7.76 | 38.20 |
| query | 500 | update, after a settle | 355.9 | 19.82 | 19.32 | 20.50 | 7.22 | 27.72 |
| query | 500 | update | 355.9 | 19.30 | 18.93 | 19.98 | 8.28 | 28.81 |
| query | 1000 | initial | 713.4 | 41.41 | 40.13 | 42.28 | 9.32 | 51.60 |
| query | 1000 | update, after a settle | 713.4 | 36.93 | 35.93 | 37.99 | 10.13 | 48.12 |
| query | 1000 | update | 713.4 | 31.15 | 30.08 | 32.20 | 18.69 | 51.65 |
| document | 1 | initial | 0.7 | 0.10 | 0.09 | 0.20 | 0.07 | 0.26 |
| document | 1 | update, after a settle | 0.7 | 0.10 | 0.10 | 0.22 | 0.07 | 0.28 |
| document | 1 | update | 0.7 | 0.24 | 0.24 | 0.43 | 0.18 | 0.63 |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 0

Partial snapshots skipped: 0

## Settled references (after forced .NET + Java GC)

| phase | docs | point | GREF | weak GREF | surfaced peers |
|---|---:|---|---:|---:|---:|
| warmup | 10 | before-listen | 74 | 0 | 22 |
| warmup | 10 | after-initial | 82 | 0 | 24 |
| warmup | 10 | after-update-1 | 82 | 0 | 24 |
| warmup | 10 | after-update-2 | 82 | 0 | 24 |
| warmup | 10 | after-update-3 | 82 | 0 | 24 |
| warmup | 10 | after-remove | 80 | 0 | 22 |
| query | 10 | before-listen | 80 | 0 | 22 |
| query | 10 | after-initial | 82 | 0 | 24 |
| query | 10 | after-update-5 | 82 | 0 | 24 |
| query | 10 | after-update-10 | 82 | 0 | 24 |
| query | 10 | after-update-15 | 82 | 0 | 24 |
| query | 10 | after-update-20 | 82 | 0 | 24 |
| query | 10 | after-remove | 80 | 0 | 22 |
| query | 100 | before-listen | 80 | 0 | 22 |
| query | 100 | after-initial | 82 | 0 | 24 |
| query | 100 | after-update-5 | 82 | 0 | 24 |
| query | 100 | after-update-10 | 82 | 0 | 24 |
| query | 100 | after-update-15 | 82 | 0 | 24 |
| query | 100 | after-update-20 | 82 | 0 | 24 |
| query | 100 | after-remove | 80 | 0 | 22 |
| query | 500 | before-listen | 80 | 0 | 22 |
| query | 500 | after-initial | 82 | 0 | 24 |
| query | 500 | after-update-5 | 82 | 0 | 24 |
| query | 500 | after-update-10 | 82 | 0 | 24 |
| query | 500 | after-update-15 | 82 | 0 | 24 |
| query | 500 | after-update-20 | 82 | 0 | 24 |
| query | 500 | after-remove | 80 | 0 | 22 |
| query | 1000 | before-listen | 80 | 0 | 22 |
| query | 1000 | after-initial | 82 | 0 | 24 |
| query | 1000 | after-update-5 | 82 | 0 | 24 |
| query | 1000 | after-update-10 | 82 | 0 | 24 |
| query | 1000 | after-update-15 | 82 | 0 | 24 |
| query | 1000 | after-update-20 | 82 | 0 | 24 |
| query | 1000 | after-remove | 80 | 0 | 22 |
| document | 1 | before-listen | 80 | 0 | 22 |
| document | 1 | after-initial | 83 | 0 | 24 |
| document | 1 | after-update-12 | 83 | 0 | 24 |
| document | 1 | after-update-24 | 83 | 0 | 24 |
| document | 1 | after-update-36 | 83 | 0 | 24 |
| document | 1 | after-update-48 | 83 | 0 | 24 |
| document | 1 | after-remove | 81 | 0 | 22 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 638 | 103 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 641 | 103 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 641 | 103 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 641 | 103 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 641 | 102 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 641 | 102 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 639 | 102 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 639 | 102 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 641 | 102 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 641 | 102 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 10 | after-update-10 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 10 | after-update-15 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 10 | after-update-20 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 10 | after-remove | 634 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | before-listen | 634 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-initial-unsettled | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-initial | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-update-5 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-update-10 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-update-15 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-update-20 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-remove | 634 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | before-listen | 634 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-initial-unsettled | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-initial | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-update-5 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-update-10 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-update-15 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-update-20 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-remove | 634 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | before-listen | 634 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-initial-unsettled | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-initial | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-update-5 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-update-10 | 636 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-update-15 | 629 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-20 | 629 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 627 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 627 | 102 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 630 | 105 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 630 | 105 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 630 | 105 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 630 | 105 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 630 | 105 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 630 | 105 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 628 | 105 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
