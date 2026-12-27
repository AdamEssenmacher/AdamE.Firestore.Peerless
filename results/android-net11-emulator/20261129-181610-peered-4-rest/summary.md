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
disposeRace: ok (20 disposals from the thread pool while frames arrived, 11 of them while a callback was running; one from inside a callback)  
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
| warmup | 10 | initial | 1 | 440 | 2.1 [2.1–2.1] | 2.0 [2.0–2.0] | 0.0 [0.0–0.0] | 0 | 380 | 426.0 [426.0–426.0] | 352.0 [352.0–352.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 2.9 [2.3–6.1] | 2.8 [2.2–5.6] | 0.0 [0.0–0.0] | 0 | 361 | 436.0 [431.0–437.0] | 308.0 [308.0–308.0] | 20 |
| query | 100 | initial | 1 | 4400 | 44.8 [44.8–44.8] | 33.9 [33.9–33.9] | 2.4 [2.4–2.4] | 1 | 4143 | 2009.0 [2009.0–2009.0] | 1925.0 [1925.0–1925.0] |  |
| query | 100 | update, after a settle | 6 | 4400 | 22.1 [15.4–32.8] | 20.5 [15.2–29.6] | 0.0 [0.0–0.0] | 0 | 3592 | 3497.5 [3493.0–3500.0] | 3007.5 [3007.0–3008.0] | 39 |
| query | 1000 | initial | 1 | 44000 | 510.7 [510.7–510.7] | 371.4 [371.4–371.4] | 39.9 [39.9–39.9] | 6 | 38397 | 9169.0 [9169.0–9169.0] | 9082.0 [9082.0–9082.0] |  |
| query | 1000 | update, after a settle | 6 | 44000 | 491.8 [437.0–730.3] | 305.5 [274.7–470.7] | 30.1 [29.5–141.7] | 6 | 35917 | 10000.5 [9795.0–10019.0] | 5909.0 [5702.0–5926.0] | 638 |
| document | 1 | initial | 1 | 44 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 36 | 124.0 [124.0–124.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 2 | 44 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 37 | 130.0 [128.0–132.0] | 34.0 [34.0–34.0] | 7 |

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
| warmup | 10 | before-listen | 604 | 106 | 524 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 950 | 107 | 526 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 43 java.lang.String; 31 java.util.ArrayList |
| warmup | 10 | after-initial | 648 | 107 | 526 java.lang.Class; 43 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 653 | 107 | 526 java.lang.Class; 47 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 654 | 107 | 526 java.lang.Class; 47 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 655 | 107 | 526 java.lang.Class; 47 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-remove | 609 | 107 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 100 | before-listen | 609 | 106 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 100 | after-initial-unsettled | 2533 | 106 | 526 java.lang.Class; 403 java.lang.String; 392 java.util.HashMap; 392 java.util.HashMap$KeySet; 245 com.google.firebase.Timestamp; 148 java.util.ArrayList |
| query | 100 | after-initial | 1011 | 106 | 526 java.lang.Class; 403 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-1 | 1015 | 106 | 526 java.lang.Class; 407 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-2 | 1015 | 106 | 526 java.lang.Class; 407 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-3 | 1015 | 106 | 526 java.lang.Class; 407 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-4 | 1016 | 106 | 526 java.lang.Class; 407 java.lang.String; 6 android.os.Binder; 5 java.lang.Long; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-5 | 1017 | 106 | 526 java.lang.Class; 407 java.lang.String; 6 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-6 | 1018 | 106 | 526 java.lang.Class; 407 java.lang.String; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-remove | 612 | 106 | 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 1000 | before-listen | 612 | 106 | 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 1000 | after-initial-unsettled | 9239 | 106 | 4003 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 java.util.HashMap; 1000 java.util.HashMap$KeySet; 625 com.google.firebase.Timestamp; 526 java.lang.Class |
| query | 1000 | after-initial | 4614 | 106 | 4003 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-1 | 4618 | 106 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-2 | 4618 | 106 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-3 | 4618 | 106 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-4 | 4618 | 106 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-5 | 4618 | 106 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-6 | 4618 | 106 | 4007 java.lang.String; 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-remove | 612 | 106 | 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| document | 1 | before-listen | 612 | 106 | 526 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| document | 1 | after-initial-unsettled | 649 | 108 | 527 java.lang.Class; 8 java.util.HashMap; 8 java.lang.Long; 8 java.util.HashMap$KeySet; 7 java.lang.String; 6 android.os.Binder |
| document | 1 | after-initial | 619 | 108 | 527 java.lang.Class; 7 java.lang.String; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-1 | 623 | 108 | 527 java.lang.Class; 11 java.lang.String; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-2 | 623 | 108 | 527 java.lang.Class; 11 java.lang.String; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-remove | 613 | 108 | 527 java.lang.Class; 7 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
