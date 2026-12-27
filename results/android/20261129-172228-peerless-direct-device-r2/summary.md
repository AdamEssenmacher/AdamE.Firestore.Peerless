# peerless-direct summary

mode: peerless-direct  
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
disposeRace: ok (20 disposals from the thread pool while frames arrived, 11 of them while a callback was running; one from inside a callback)  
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
| warmup | 10 | initial | 1 | 440 | 3.2 [3.2–3.2] | 3.0 [3.0–3.0] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.4 [1.1–1.4] | 1.4 [1.0–1.4] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 16 |
| query | 10 | initial | 1 | 440 | 0.6 [0.6–0.6] | 0.6 [0.6–0.6] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.4 [0.6–2.2] | 1.4 [0.6–2.1] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 45 |
| query | 10 | update | 16 | 440 | 1.8 [0.8–3.2] | 1.8 [0.8–3.1] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 26 |
| query | 100 | initial | 1 | 4400 | 7.4 [7.4–7.4] | 7.2 [7.2–7.2] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 12.1 [11.8–12.5] | 11.8 [11.7–11.9] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 95 |
| query | 100 | update | 16 | 4400 | 11.8 [6.3–17.9] | 11.4 [6.0–16.6] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 88 |
| query | 500 | initial | 1 | 22000 | 27.5 [27.5–27.5] | 26.9 [26.9–26.9] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 21.7 [18.0–30.8] | 21.3 [17.7–30.3] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 163 |
| query | 500 | update | 16 | 22000 | 28.6 [20.9–40.2] | 28.1 [20.6–39.4] | 0.0 [0.0–11.5] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 213 |
| query | 1000 | initial | 1 | 44000 | 49.3 [49.3–49.3] | 48.1 [48.1–48.1] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 40.6 [37.4–47.3] | 39.4 [36.3–46.4] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 319 |
| query | 1000 | update | 16 | 44000 | 47.2 [38.7–53.5] | 46.4 [38.1–52.8] | 8.9 [0.0–15.6] | 1 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 307 |
| document | 1 | initial | 1 | 44 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.2 [0.2–0.2] | 0.2 [0.2–0.2] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 10 |
| document | 1 | update | 45 | 44 | 0.5 [0.2–0.9] | 0.4 [0.2–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 16 |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.29 | 1.15 | 2.46 | 0.77 | 3.23 |
| warmup | 10 | update, after a settle | 7.1 | 0.84 | 0.80 | 0.94 | 0.45 | 1.42 |
| query | 10 | initial | 7.0 | 0.32 | 0.32 | 0.50 | 0.14 | 0.64 |
| query | 10 | update, after a settle | 7.0 | 0.81 | 0.78 | 0.93 | 0.48 | 1.41 |
| query | 10 | update | 7.0 | 1.26 | 1.22 | 1.37 | 0.49 | 1.84 |
| query | 100 | initial | 70.8 | 4.28 | 4.13 | 4.95 | 2.43 | 7.38 |
| query | 100 | update, after a settle | 70.8 | 8.55 | 8.22 | 8.77 | 3.42 | 12.11 |
| query | 100 | update | 70.8 | 8.63 | 8.30 | 8.84 | 3.29 | 11.84 |
| query | 500 | initial | 355.9 | 19.47 | 19.06 | 20.50 | 6.97 | 27.47 |
| query | 500 | update, after a settle | 355.9 | 15.51 | 15.24 | 15.66 | 6.41 | 21.67 |
| query | 500 | update | 355.9 | 21.24 | 20.81 | 21.48 | 7.52 | 28.59 |
| query | 1000 | initial | 713.4 | 38.89 | 37.82 | 39.99 | 9.36 | 49.34 |
| query | 1000 | update, after a settle | 713.4 | 29.59 | 28.77 | 29.92 | 10.15 | 40.56 |
| query | 1000 | update | 713.4 | 28.63 | 28.12 | 28.94 | 17.62 | 47.21 |
| document | 1 | initial | 0.7 | 0.09 | 0.09 | 0.27 | 0.06 | 0.32 |
| document | 1 | update, after a settle | 0.7 | 0.10 | 0.09 | 0.14 | 0.07 | 0.21 |
| document | 1 | update | 0.7 | 0.24 | 0.23 | 0.31 | 0.15 | 0.45 |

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

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 638 | 118 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 642 | 118 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 642 | 118 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 642 | 118 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 642 | 118 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 642 | 117 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 639 | 117 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 639 | 117 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 642 | 117 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 642 | 117 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 642 | 117 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 10 | after-update-15 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 10 | after-update-20 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 10 | after-remove | 634 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | before-listen | 634 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-initial-unsettled | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-initial | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-update-5 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-update-10 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-update-15 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-update-20 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 100 | after-remove | 634 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | before-listen | 634 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-initial-unsettled | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-initial | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-update-5 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-update-10 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-update-15 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-update-20 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 500 | after-remove | 634 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | before-listen | 634 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-initial-unsettled | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-initial | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-update-5 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-update-10 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-update-15 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-update-20 | 637 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 1000 | after-remove | 634 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| document | 1 | before-listen | 634 | 117 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| document | 1 | after-initial-unsettled | 638 | 120 | 553 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| document | 1 | after-initial | 638 | 120 | 553 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| document | 1 | after-update-12 | 638 | 120 | 553 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| document | 1 | after-update-24 | 638 | 120 | 553 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| document | 1 | after-update-36 | 638 | 120 | 553 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| document | 1 | after-update-48 | 638 | 120 | 553 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| document | 1 | after-remove | 635 | 120 | 553 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
