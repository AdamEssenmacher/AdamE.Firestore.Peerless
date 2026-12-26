# peerless-changes summary

mode: peerless-changes  
launchId: 9ebbe30ab55c472d8229a23e2abd390b  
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
verifyChanges: same as the full frames (4 snapshots, 3 compared; 1 full and 3 changes-only frames; 1 added, 1 removed, 1 moved, 1 replaced, 0 rewrapped; 12 documents kept as the same object)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 76, after 10 refused listens 78  
frames: warmup 10: full 1, changes 0 at the initial snapshot; 3 update callbacks: full +0, changes +3  
queryFrames: warmup-10: changes; full 1, changes-only 3, not raised 0, skipped callbacks 0  
frames: query 1000: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
queryFrames: query-1000: changes; full 1, changes-only 20, not raised 0, skipped callbacks 0  
frames: query 5000: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
queryFrames: query-5000: changes; full 1, changes-only 20, not raised 0, skipped callbacks 0  
frames: query 10000: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
queryFrames: query-10000: changes; full 1, changes-only 20, not raised 0, skipped callbacks 0  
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
| warmup | 10 | initial | 1 | 440 | 1.9 [1.9–1.9] | 1.7 [1.7–1.7] | 0.0 [0.0–0.0] | 0 | 36 | 85.0 [85.0–85.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.9 [0.4–1.1] | 0.9 [0.3–1.1] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 18 |
| query | 1000 | initial | 1 | 44000 | 54.5 [54.5–54.5] | 53.2 [53.2–53.2] | 0.0 [0.0–0.0] | 0 | 3449 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 0.5 [0.5–0.8] | 0.5 [0.4–0.8] | 0.0 [0.0–0.0] | 0 | 13 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 205 |
| query | 1000 | update | 16 | 44000 | 1.5 [0.6–1.9] | 1.5 [0.6–1.8] | 0.0 [0.0–0.0] | 0 | 13 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 243 |
| query | 5000 | initial | 1 | 220000 | 139.8 [139.8–139.8] | 137.4 [137.4–137.4] | 13.1 [13.1–13.1] | 3 | 17335 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 5000 | update, after a settle | 4 | 220000 | 1.3 [1.0–1.8] | 1.3 [0.8–1.8] | 0.0 [0.0–0.0] | 0 | 44 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 718 |
| query | 5000 | update | 16 | 220000 | 1.3 [0.3–2.1] | 1.2 [0.3–2.0] | 0.0 [0.0–0.0] | 0 | 44 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 774 |
| query | 10000 | initial | 1 | 440000 | 271.4 [271.4–271.4] | 238.6 [238.6–238.6] | 51.8 [51.8–51.8] | 7 | 34694 | 68.0 [68.0–68.0] | -14.0 [-14.0–-14.0] |  |
| query | 10000 | update, after a settle | 4 | 440000 | 1.8 [1.7–2.1] | 1.8 [1.7–2.1] | 0.0 [0.0–0.0] | 0 | 83 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 1273 |
| query | 10000 | update | 16 | 440000 | 1.4 [1.1–5.1] | 1.4 [1.0–5.0] | 0.0 [0.0–3.0] | 0 | 83 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 1389 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.2 [0.2–0.4] | 0.2 [0.2–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 11 |
| document | 1 | update | 45 | 44 | 0.5 [0.1–0.9] | 0.5 [0.1–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 16 |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.73 | 0.67 | 1.27 | 0.59 | 1.86 |
| warmup | 10 | update, after a settle | 0.7 | 0.51 | 0.50 | 0.71 | 0.20 | 0.93 |
| query | 1000 | initial | 713.4 | 44.50 | 43.34 | 45.70 | 8.79 | 54.49 |
| query | 1000 | update, after a settle | 0.7 | 0.27 | 0.26 | 0.37 | 0.15 | 0.51 |
| query | 1000 | update | 0.7 | 0.97 | 0.94 | 1.13 | 0.37 | 1.53 |
| query | 5000 | initial | 3588.4 | 97.92 | 95.74 | 99.56 | 40.26 | 139.81 |
| query | 5000 | update, after a settle | 0.7 | 0.89 | 0.87 | 0.98 | 0.30 | 1.28 |
| query | 5000 | update | 0.7 | 0.87 | 0.85 | 0.98 | 0.24 | 1.27 |
| query | 10000 | initial | 7191.9 | 142.55 | 140.98 | 145.37 | 126.04 | 271.41 |
| query | 10000 | update, after a settle | 0.7 | 1.12 | 1.11 | 1.29 | 0.66 | 1.81 |
| query | 10000 | update | 0.7 | 1.00 | 0.97 | 1.13 | 0.28 | 1.41 |
| document | 1 | initial | 0.7 | 0.12 | 0.11 | 0.28 | 0.10 | 0.38 |
| document | 1 | update, after a settle | 0.7 | 0.12 | 0.11 | 0.16 | 0.07 | 0.23 |
| document | 1 | update | 0.7 | 0.25 | 0.24 | 0.33 | 0.13 | 0.47 |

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
| query | 1000 | before-listen | 82 | 0 | 23 |
| query | 1000 | after-initial | 85 | 0 | 26 |
| query | 1000 | after-update-5 | 85 | 0 | 26 |
| query | 1000 | after-update-10 | 85 | 0 | 26 |
| query | 1000 | after-update-15 | 85 | 0 | 26 |
| query | 1000 | after-update-20 | 85 | 0 | 26 |
| query | 1000 | after-remove | 82 | 0 | 23 |
| query | 5000 | before-listen | 82 | 0 | 23 |
| query | 5000 | after-initial | 85 | 0 | 26 |
| query | 5000 | after-update-5 | 85 | 0 | 26 |
| query | 5000 | after-update-10 | 85 | 0 | 26 |
| query | 5000 | after-update-15 | 85 | 0 | 26 |
| query | 5000 | after-update-20 | 85 | 0 | 26 |
| query | 5000 | after-remove | 82 | 0 | 23 |
| query | 10000 | before-listen | 82 | 0 | 23 |
| query | 10000 | after-initial | 85 | 0 | 26 |
| query | 10000 | after-update-5 | 85 | 0 | 26 |
| query | 10000 | after-update-10 | 85 | 0 | 26 |
| query | 10000 | after-update-15 | 85 | 0 | 26 |
| query | 10000 | after-update-20 | 85 | 0 | 26 |
| query | 10000 | after-remove | 82 | 0 | 23 |
| document | 1 | before-listen | 82 | 0 | 23 |
| document | 1 | after-initial | 86 | 0 | 26 |
| document | 1 | after-update-12 | 86 | 0 | 26 |
| document | 1 | after-update-24 | 86 | 0 | 26 |
| document | 1 | after-update-36 | 86 | 0 | 26 |
| document | 1 | after-update-48 | 86 | 0 | 26 |
| document | 1 | after-remove | 83 | 0 | 23 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 634 | 126 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 638 | 126 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 638 | 126 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 638 | 126 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 638 | 126 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 638 | 126 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 635 | 126 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | before-listen | 635 | 126 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial-unsettled | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-5 | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-10 | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-15 | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-20 | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 630 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | before-listen | 630 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-initial-unsettled | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-initial | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-5 | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-10 | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-15 | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-update-20 | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 5000 | after-remove | 630 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10000 | before-listen | 630 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-initial-unsettled | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-initial | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-5 | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-10 | 633 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-15 | 630 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-update-20 | 630 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 10000 | after-remove | 627 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 627 | 126 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 631 | 129 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 631 | 129 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 631 | 129 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 631 | 129 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 631 | 129 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 631 | 129 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 628 | 129 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
