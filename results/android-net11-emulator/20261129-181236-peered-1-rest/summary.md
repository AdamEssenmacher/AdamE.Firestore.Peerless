# peered summary

mode: peered  
project: demo-peerless  
emulator: 10.0.2.2:8181  
runtime: .NET 11.0.0  
nativeAot: True  
device: sdk_gphone64_arm64 API 36 arm64-v8a  
sizes: 100,1000  
updatesPerSize: 6  
singleUpdates: 2  
stopwatchFrequency: 1000000000  
gc: server=False latency=NoGCRegion available=2592632832  
verify: identical (11 documents, 465 values)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 15 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 74, after 10 refused listens 76  
outcome: completed

Per callback, medians with [min–max]. Wall and CPU in ms; alloc in KB.

*GREF peak* is the highest .NET-side JNI global reference count seen during the callback (sampled after each
document), as an absolute count: **what an app sees**, since an app never forces the settles this benchmark
does. *Peak over settled* is that peak minus the count at the last settle point (forced .NET and Java GC).
Subtracting removes only the references that survive a full GC; references earlier callbacks left for the GC
since that settle are still included, so the figure grows with the number of callbacks since the settle.
Cadence: a settle before listening, after the initial snapshot, and after every update in the query phases; every update in the single-document phase; every update in the warmup. *Update, after a settle* rows are the updates that come
straight after a settle point; *update* rows are the rest. The .NET counter excludes ~435 cached
java.lang.Class references that ART's own table (below) includes.

| phase | docs | kind | n | values | wall ms | main-thread CPU ms | GC pause ms | gen0 GCs | alloc KB | GREF peak | peak over settled | write→done ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 4.5 [4.5–4.5] | 2.5 [2.5–2.5] | 0.0 [0.0–0.0] | 0 | 380 | 426.0 [426.0–426.0] | 352.0 [352.0–352.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 3.6 [2.7–9.9] | 2.4 [2.3–3.2] | 0.0 [0.0–0.0] | 0 | 361 | 436.0 [431.0–437.0] | 308.0 [308.0–308.0] | 15 |
| query | 100 | initial | 1 | 4400 | 25.5 [25.5–25.5] | 17.2 [17.2–17.2] | 1.5 [1.5–1.5] | 1 | 4079 | 2299.0 [2299.0–2299.0] | 2215.0 [2215.0–2215.0] |  |
| query | 100 | update, after a settle | 6 | 4400 | 25.3 [15.4–44.3] | 21.0 [14.3–23.2] | 0.0 [0.0–1.4] | 0 | 3592 | 3497.5 [2147.0–3500.0] | 3007.5 [1657.0–3008.0] | 74 |
| query | 1000 | initial | 1 | 44000 | 880.9 [880.9–880.9] | 605.7 [605.7–605.7] | 34.9 [34.9–34.9] | 6 | 38397 | 9121.0 [9121.0–9121.0] | 9034.0 [9034.0–9034.0] |  |
| query | 1000 | update, after a settle | 6 | 44000 | 612.1 [431.7–950.8] | 358.7 [284.0–521.4] | 34.3 [25.7–69.1] | 6 | 35917 | 10014.0 [9988.0–10015.0] | 5921.5 [5895.0–5925.0] | 1072 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 36 | 124.0 [124.0–124.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 2 | 44 | 0.3 [0.3–0.4] | 0.3 [0.3–0.4] | 0.0 [0.0–0.0] | 0 | 37 | 130.0 [128.0–132.0] | 34.0 [34.0–34.0] | 13 |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 0

Partial snapshots skipped: 0

## Settled references (after forced .NET + Java GC)

| phase | docs | point | GREF | weak GREF | surfaced peers |
|---|---:|---|---:|---:|---:|
| warmup | 10 | before-listen | 74 | 0 | 22 |
| warmup | 10 | after-initial | 123 | 0 | 64 |
| warmup | 10 | after-update-1 | 128 | 0 | 69 |
| warmup | 10 | after-update-2 | 129 | 0 | 70 |
| warmup | 10 | after-update-3 | 130 | 0 | 71 |
| warmup | 10 | after-remove | 84 | 0 | 25 |
| query | 100 | before-listen | 84 | 0 | 25 |
| query | 100 | after-initial | 486 | 0 | 427 |
| query | 100 | after-update-1 | 490 | 0 | 431 |
| query | 100 | after-update-2 | 490 | 0 | 431 |
| query | 100 | after-update-3 | 490 | 0 | 431 |
| query | 100 | after-update-4 | 491 | 0 | 432 |
| query | 100 | after-update-5 | 492 | 0 | 433 |
| query | 100 | after-update-6 | 493 | 0 | 434 |
| query | 100 | after-remove | 87 | 0 | 28 |
| query | 1000 | before-listen | 87 | 0 | 28 |
| query | 1000 | after-initial | 4089 | 0 | 4030 |
| query | 1000 | after-update-1 | 4093 | 0 | 4034 |
| query | 1000 | after-update-2 | 4093 | 0 | 4034 |
| query | 1000 | after-update-3 | 4093 | 0 | 4034 |
| query | 1000 | after-update-4 | 4093 | 0 | 4034 |
| query | 1000 | after-update-5 | 4093 | 0 | 4034 |
| query | 1000 | after-update-6 | 4093 | 0 | 4034 |
| query | 1000 | after-remove | 87 | 0 | 28 |
| document | 1 | before-listen | 87 | 0 | 28 |
| document | 1 | after-initial | 94 | 0 | 34 |
| document | 1 | after-update-1 | 98 | 0 | 38 |
| document | 1 | after-update-2 | 98 | 0 | 38 |
| document | 1 | after-remove | 88 | 0 | 28 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 595 | 107 | 524 java.lang.Class; 4 java.lang.ref.WeakReference; 3 java.lang.String; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| warmup | 10 | after-initial-unsettled | 941 | 108 | 526 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 43 java.lang.String; 31 java.util.ArrayList |
| warmup | 10 | after-initial | 639 | 108 | 526 java.lang.Class; 43 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| warmup | 10 | after-update-1 | 644 | 108 | 526 java.lang.Class; 47 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| warmup | 10 | after-update-2 | 645 | 108 | 526 java.lang.Class; 47 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 java.lang.Long; 3 android.os.Binder |
| warmup | 10 | after-update-3 | 646 | 108 | 526 java.lang.Class; 47 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| warmup | 10 | after-remove | 600 | 107 | 526 java.lang.Class; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 3 java.lang.String; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 100 | before-listen | 600 | 107 | 526 java.lang.Class; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 3 java.lang.String; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 100 | after-initial-unsettled | 2118 | 107 | 526 java.lang.Class; 403 java.lang.String; 280 java.util.HashMap; 280 java.util.HashMap$KeySet; 175 com.google.firebase.Timestamp; 106 java.util.ArrayList |
| query | 100 | after-initial | 1002 | 107 | 526 java.lang.Class; 403 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 100 | after-update-1 | 1006 | 107 | 526 java.lang.Class; 407 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 100 | after-update-2 | 1006 | 107 | 526 java.lang.Class; 407 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 100 | after-update-3 | 1006 | 107 | 526 java.lang.Class; 407 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 100 | after-update-4 | 1006 | 107 | 526 java.lang.Class; 407 java.lang.String; 5 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 100 | after-update-5 | 1007 | 107 | 526 java.lang.Class; 407 java.lang.String; 6 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 100 | after-update-6 | 1008 | 107 | 526 java.lang.Class; 407 java.lang.String; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 100 | after-remove | 602 | 107 | 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 java.lang.String; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | before-listen | 602 | 107 | 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 java.lang.String; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-initial-unsettled | 9635 | 107 | 4003 java.lang.String; 1112 java.util.HashMap; 1112 java.util.HashMap$KeySet; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 695 com.google.firebase.Timestamp; 526 java.lang.Class |
| query | 1000 | after-initial | 4604 | 107 | 4003 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-1 | 4608 | 107 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-2 | 4608 | 107 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-3 | 4608 | 107 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-4 | 4608 | 107 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-5 | 4608 | 107 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-6 | 4608 | 107 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-remove | 602 | 107 | 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 java.lang.String; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | before-listen | 602 | 107 | 526 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 java.lang.String; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-initial-unsettled | 639 | 109 | 527 java.lang.Class; 8 java.util.HashMap; 8 java.lang.Long; 8 java.util.HashMap$KeySet; 7 java.lang.String; 5 com.google.firebase.Timestamp |
| document | 1 | after-initial | 609 | 109 | 527 java.lang.Class; 7 java.lang.String; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-1 | 613 | 109 | 527 java.lang.Class; 11 java.lang.String; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-2 | 613 | 109 | 527 java.lang.Class; 11 java.lang.String; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-remove | 603 | 109 | 527 java.lang.Class; 7 java.lang.Long; 4 java.lang.ref.WeakReference; 3 java.lang.String; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
