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
| warmup | 10 | initial | 1 | 440 | 0.7 [0.7–0.7] | 0.7 [0.7–0.7] | 0.0 [0.0–0.0] | 0 | 43 | 82.0 [82.0–82.0] | 8.0 [8.0–8.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.3 [1.2–1.9] | 1.2 [1.1–1.7] | 0.0 [0.0–0.0] | 0 | 43 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 20 |
| query | 10 | initial | 1 | 440 | 0.6 [0.6–0.6] | 0.6 [0.6–0.6] | 0.0 [0.0–0.0] | 0 | 43 | 82.0 [82.0–82.0] | 2.0 [2.0–2.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.2 [0.8–2.3] | 1.1 [0.7–2.3] | 0.0 [0.0–0.0] | 0 | 43 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 14 |
| query | 10 | update | 16 | 440 | 1.4 [0.6–3.1] | 1.4 [0.3–3.0] | 0.0 [0.0–0.0] | 0 | 43 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 16 |
| query | 100 | initial | 1 | 4400 | 4.2 [4.2–4.2] | 4.1 [4.1–4.1] | 0.0 [0.0–0.0] | 0 | 416 | 82.0 [82.0–82.0] | 2.0 [2.0–2.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 7.0 [5.5–8.4] | 6.8 [5.4–8.2] | 0.0 [0.0–0.0] | 0 | 416 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 79 |
| query | 100 | update | 16 | 4400 | 6.9 [5.4–15.9] | 6.7 [5.3–15.4] | 0.0 [0.0–0.0] | 0 | 416 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 80 |
| query | 500 | initial | 1 | 22000 | 27.8 [27.8–27.8] | 27.2 [27.2–27.2] | 0.0 [0.0–0.0] | 0 | 2080 | 82.0 [82.0–82.0] | 2.0 [2.0–2.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 24.7 [16.3–30.4] | 24.3 [16.0–29.8] | 0.0 [0.0–0.0] | 0 | 2080 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 198 |
| query | 500 | update | 16 | 22000 | 27.4 [12.4–37.9] | 26.9 [12.3–37.1] | 0.0 [0.0–11.6] | 0 | 2080 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 188 |
| query | 1000 | initial | 1 | 44000 | 39.6 [39.6–39.6] | 39.0 [39.0–39.0] | 0.0 [0.0–0.0] | 0 | 4162 | 82.0 [82.0–82.0] | 2.0 [2.0–2.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 35.0 [26.6–38.9] | 34.4 [26.1–38.2] | 0.0 [0.0–0.0] | 0 | 4162 | 82.0 [82.0–82.0] | 0.0 [0.0–0.0] | 220 |
| query | 1000 | update | 16 | 44000 | 47.3 [40.2–63.3] | 46.4 [39.2–62.2] | 11.2 [0.0–21.0] | 1 | 4162 | 82.0 [66.0–82.0] | 0.0 [-16.0–0.0] | 269 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 6 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.3 [0.3–0.4] | 0.3 [0.2–0.4] | 0.0 [0.0–0.0] | 0 | 6 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 15 |
| document | 1 | update | 45 | 44 | 0.6 [0.2–1.3] | 0.6 [0.2–1.2] | 0.0 [0.0–0.0] | 0 | 6 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 15 |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.38 | 0.34 | 0.53 | 0.19 | 0.72 |
| warmup | 10 | update, after a settle | 7.1 | 0.74 | 0.67 | 0.92 | 0.39 | 1.31 |
| query | 10 | initial | 7.0 | 0.32 | 0.31 | 0.41 | 0.22 | 0.63 |
| query | 10 | update, after a settle | 7.0 | 0.63 | 0.57 | 0.87 | 0.31 | 1.17 |
| query | 10 | update | 7.0 | 0.84 | 0.80 | 1.08 | 0.42 | 1.44 |
| query | 100 | initial | 70.8 | 2.83 | 2.72 | 3.06 | 1.17 | 4.23 |
| query | 100 | update, after a settle | 70.8 | 4.62 | 4.51 | 5.13 | 1.80 | 7.04 |
| query | 100 | update | 70.8 | 4.11 | 4.00 | 4.50 | 2.55 | 6.88 |
| query | 500 | initial | 355.9 | 19.75 | 19.30 | 20.56 | 7.22 | 27.78 |
| query | 500 | update, after a settle | 355.9 | 16.54 | 16.29 | 17.34 | 6.32 | 24.67 |
| query | 500 | update | 355.9 | 17.05 | 16.62 | 17.79 | 8.84 | 27.42 |
| query | 1000 | initial | 713.4 | 27.57 | 27.13 | 28.65 | 10.99 | 39.65 |
| query | 1000 | update, after a settle | 713.4 | 23.22 | 22.85 | 24.13 | 10.23 | 35.04 |
| query | 1000 | update | 713.4 | 27.75 | 27.22 | 28.86 | 19.42 | 47.30 |
| document | 1 | initial | 0.7 | 0.15 | 0.14 | 0.28 | 0.09 | 0.37 |
| document | 1 | update, after a settle | 0.7 | 0.12 | 0.11 | 0.22 | 0.07 | 0.28 |
| document | 1 | update | 0.7 | 0.25 | 0.25 | 0.43 | 0.18 | 0.64 |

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
| warmup | 10 | before-listen | 638 | 119 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 641 | 119 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 641 | 119 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 641 | 119 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 641 | 119 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 641 | 118 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 639 | 118 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 639 | 118 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 641 | 118 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 641 | 118 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 641 | 118 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 636 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 10 | after-update-15 | 636 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 10 | after-update-20 | 636 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 gcau |
| query | 10 | after-remove | 627 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | before-listen | 627 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-initial-unsettled | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-initial | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-5 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-10 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-15 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-20 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-remove | 627 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | before-listen | 627 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial-unsettled | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-5 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-10 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-15 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-20 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-remove | 627 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | before-listen | 627 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial-unsettled | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-5 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-10 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-15 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-20 | 629 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 627 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 627 | 118 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 630 | 121 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 630 | 121 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 630 | 121 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 630 | 121 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 630 | 121 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 630 | 121 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 628 | 121 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
