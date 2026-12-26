# peerless-direct summary

mode: peerless-direct  
launchId: 3459fc2914f843ffa484da4556ec9628  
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
| warmup | 10 | initial | 1 | 440 | 1.8 [1.8–1.8] | 1.7 [1.7–1.7] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.1 [1.0–1.5] | 1.0 [1.0–1.5] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 16 |
| query | 1000 | initial | 1 | 44000 | 57.0 [57.0–57.0] | 55.7 [55.7–55.7] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 46.8 [45.1–49.7] | 45.9 [44.1–48.7] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 339 |
| query | 1000 | update | 16 | 44000 | 46.8 [36.8–57.4] | 45.9 [36.5–56.4] | 9.3 [0.0–14.6] | 1 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 264 |
| query | 5000 | initial | 1 | 220000 | 129.4 [129.4–129.4] | 127.7 [127.7–127.7] | 13.1 [13.1–13.1] | 3 | 17335 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 5000 | update, after a settle | 4 | 220000 | 125.2 [121.6–130.0] | 123.6 [120.1–128.2] | 12.9 [12.3–14.4] | 3 | 17335 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 840 |
| query | 5000 | update | 16 | 220000 | 135.4 [121.1–162.1] | 129.9 [106.2–151.3] | 23.6 [13.9–39.3] | 3 | 17335 | 83.0 [67.0–83.0] | 0.0 [-16.0–0.0] | 833 |
| query | 10000 | initial | 1 | 440000 | 376.5 [376.5–376.5] | 262.3 [262.3–262.3] | 53.1 [53.1–53.1] | 7 | 34694 | 67.0 [67.0–67.0] | -13.0 [-13.0–-13.0] |  |
| query | 10000 | update, after a settle | 4 | 440000 | 317.3 [301.8–326.8] | 218.2 [214.1–227.5] | 46.4 [40.1–51.7] | 6 | 34694 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 1646 |
| query | 10000 | update | 16 | 440000 | 298.1 [206.6–427.4] | 217.7 [195.6–285.0] | 51.9 [31.6–74.2] | 7 | 34694 | 83.0 [67.0–83.0] | 0.0 [-16.0–0.0] | 1649 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.3 [0.2–0.5] | 0.3 [0.2–0.5] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 11 |
| document | 1 | update | 45 | 44 | 0.5 [0.1–0.6] | 0.4 [0.1–0.6] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 16 |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.72 | 0.62 | 1.27 | 0.51 | 1.78 |
| warmup | 10 | update, after a settle | 7.1 | 0.68 | 0.68 | 0.75 | 0.35 | 1.05 |
| query | 1000 | initial | 713.4 | 47.60 | 46.48 | 48.68 | 8.35 | 57.02 |
| query | 1000 | update, after a settle | 713.4 | 36.58 | 35.85 | 36.88 | 9.92 | 46.78 |
| query | 1000 | update | 713.4 | 29.50 | 28.66 | 29.79 | 16.67 | 46.75 |
| query | 5000 | initial | 3588.4 | 88.04 | 86.50 | 89.72 | 39.64 | 129.36 |
| query | 5000 | update, after a settle | 3588.4 | 86.49 | 85.10 | 86.88 | 37.04 | 125.19 |
| query | 5000 | update | 3588.4 | 85.63 | 84.08 | 85.95 | 59.06 | 135.41 |
| query | 10000 | initial | 7191.9 | 252.22 | 150.72 | 256.35 | 120.14 | 376.49 |
| query | 10000 | update, after a settle | 7191.9 | 227.52 | 131.42 | 228.14 | 90.95 | 317.29 |
| query | 10000 | update | 7191.9 | 197.72 | 123.74 | 198.79 | 100.56 | 298.12 |
| document | 1 | initial | 0.7 | 0.17 | 0.16 | 0.34 | 0.06 | 0.40 |
| document | 1 | update, after a settle | 0.7 | 0.15 | 0.13 | 0.20 | 0.10 | 0.30 |
| document | 1 | update | 0.7 | 0.25 | 0.24 | 0.32 | 0.14 | 0.46 |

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
| warmup | 10 | before-listen | 635 | 116 | 549 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | before-listen | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial-unsettled | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-5 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-10 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-15 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-20 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | before-listen | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-initial-unsettled | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-initial | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-5 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-10 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-15 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-20 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-remove | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | before-listen | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-initial-unsettled | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-initial | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-5 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-10 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-15 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-20 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-remove | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 626 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
