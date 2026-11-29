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
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 87, after 10 refused listens 89  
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
| warmup | 10 | initial | 1 | 440 | 2.6 [2.6–2.6] | 2.6 [2.6–2.6] | 0.0 [0.0–0.0] | 0 | 380 | 439.0 [439.0–439.0] | 352.0 [352.0–352.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 3.0 [2.7–15.4] | 2.8 [2.6–4.0] | 0.0 [0.0–0.0] | 0 | 361 | 449.0 [444.0–450.0] | 308.0 [308.0–308.0] | 19 |
| query | 100 | initial | 1 | 4400 | 31.0 [31.0–31.0] | 28.8 [28.8–28.8] | 0.0 [0.0–0.0] | 0 | 3656 | 3504.0 [3504.0–3504.0] | 3405.0 [3405.0–3405.0] |  |
| query | 100 | update, after a settle | 6 | 4400 | 30.6 [23.7–39.1] | 26.2 [23.0–34.0] | 0.0 [0.0–0.0] | 0 | 3591 | 3512.5 [3508.0–3515.0] | 3007.5 [3007.0–3008.0] | 46 |
| query | 1000 | initial | 1 | 44000 | 466.0 [466.0–466.0] | 329.3 [329.3–329.3] | 29.9 [29.9–29.9] | 6 | 36569 | 9860.0 [9860.0–9860.0] | 9749.0 [9749.0–9749.0] |  |
| query | 1000 | update, after a settle | 6 | 44000 | 557.2 [457.2–673.5] | 362.3 [292.5–461.0] | 33.2 [27.5–44.6] | 6 | 35913 | 10038.5 [10011.0–10043.0] | 5921.5 [5894.0–5926.0] | 680 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 36 | 147.0 [147.0–147.0] | 36.0 [36.0–36.0] |  |
| document | 1 | update, after a settle | 2 | 44 | 0.3 [0.3–0.4] | 0.3 [0.3–0.4] | 0.0 [0.0–0.0] | 0 | 36 | 156.5 [151.0–162.0] | 37.5 [34.0–41.0] | 14 |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 2 (e.g. "46080 outstanding GREFs. Performing a full GC!")

Partial snapshots skipped: 0

## Settled references (after forced .NET + Java GC)

| phase | docs | point | GREF | weak GREF | surfaced peers |
|---|---:|---|---:|---:|---:|
| warmup | 10 | before-listen | 87 | 0 | 29 |
| warmup | 10 | after-initial | 136 | 0 | 71 |
| warmup | 10 | after-update-1 | 141 | 0 | 76 |
| warmup | 10 | after-update-2 | 142 | 0 | 77 |
| warmup | 10 | after-update-3 | 143 | 0 | 78 |
| warmup | 10 | after-remove | 97 | 0 | 32 |
| query | 100 | before-listen | 99 | 0 | 34 |
| query | 100 | after-initial | 501 | 0 | 436 |
| query | 100 | after-update-1 | 505 | 0 | 440 |
| query | 100 | after-update-2 | 505 | 0 | 440 |
| query | 100 | after-update-3 | 505 | 0 | 440 |
| query | 100 | after-update-4 | 506 | 0 | 441 |
| query | 100 | after-update-5 | 507 | 0 | 442 |
| query | 100 | after-update-6 | 508 | 0 | 443 |
| query | 100 | after-remove | 102 | 0 | 37 |
| query | 1000 | before-listen | 111 | 0 | 46 |
| query | 1000 | after-initial | 4113 | 0 | 4048 |
| query | 1000 | after-update-1 | 4117 | 0 | 4052 |
| query | 1000 | after-update-2 | 4117 | 0 | 4052 |
| query | 1000 | after-update-3 | 4117 | 0 | 4052 |
| query | 1000 | after-update-4 | 4117 | 0 | 4052 |
| query | 1000 | after-update-5 | 4117 | 0 | 4052 |
| query | 1000 | after-update-6 | 4117 | 0 | 4052 |
| query | 1000 | after-remove | 111 | 0 | 46 |
| document | 1 | before-listen | 111 | 0 | 46 |
| document | 1 | after-initial | 117 | 0 | 52 |
| document | 1 | after-update-1 | 121 | 0 | 56 |
| document | 1 | after-update-2 | 121 | 0 | 56 |
| document | 1 | after-remove | 111 | 0 | 46 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 619 | 110 | 530 java.lang.Class; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 3 java.lang.String |
| warmup | 10 | after-initial-unsettled | 965 | 111 | 532 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 43 java.lang.String; 31 java.util.ArrayList |
| warmup | 10 | after-initial | 663 | 111 | 532 java.lang.Class; 43 java.lang.String; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 4 java.lang.Long |
| warmup | 10 | after-update-1 | 668 | 111 | 532 java.lang.Class; 47 java.lang.String; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 5 java.lang.Long; 4 java.lang.ref.WeakReference |
| warmup | 10 | after-update-2 | 669 | 111 | 532 java.lang.Class; 47 java.lang.String; 8 android.os.Binder; 6 java.lang.Long; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| warmup | 10 | after-update-3 | 670 | 111 | 532 java.lang.Class; 47 java.lang.String; 8 android.os.Binder; 7 java.lang.Long; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| warmup | 10 | after-remove | 624 | 111 | 532 java.lang.Class; 8 android.os.Binder; 7 java.lang.Long; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
| query | 100 | before-listen | 626 | 110 | 532 java.lang.Class; 9 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
| query | 100 | after-initial-unsettled | 4030 | 110 | 800 java.util.HashMap; 800 java.util.HashMap$KeySet; 532 java.lang.Class; 500 com.google.firebase.Timestamp; 403 java.lang.String; 301 java.util.ArrayList |
| query | 100 | after-initial | 1028 | 110 | 532 java.lang.Class; 403 java.lang.String; 9 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-1 | 1032 | 110 | 532 java.lang.Class; 407 java.lang.String; 9 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-2 | 1032 | 110 | 532 java.lang.Class; 407 java.lang.String; 9 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-3 | 1032 | 110 | 532 java.lang.Class; 407 java.lang.String; 9 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-4 | 1033 | 110 | 532 java.lang.Class; 407 java.lang.String; 10 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-5 | 1034 | 110 | 532 java.lang.Class; 407 java.lang.String; 11 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-6 | 1035 | 110 | 532 java.lang.Class; 407 java.lang.String; 12 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-remove | 629 | 110 | 532 java.lang.Class; 12 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
| query | 1000 | before-listen | 638 | 110 | 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
| query | 1000 | after-initial-unsettled | 6304 | 110 | 4003 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 532 java.lang.Class; 184 java.util.HashMap; 184 java.util.HashMap$KeySet; 115 com.google.firebase.Timestamp |
| query | 1000 | after-initial | 4640 | 110 | 4003 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 1000 | after-update-1 | 4644 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 1000 | after-update-2 | 4644 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 1000 | after-update-3 | 4644 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 1000 | after-update-4 | 4644 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 1000 | after-update-5 | 4644 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 1000 | after-update-6 | 4644 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 1000 | after-remove | 638 | 110 | 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
| document | 1 | before-listen | 638 | 110 | 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
| document | 1 | after-initial-unsettled | 674 | 112 | 532 java.lang.Class; 22 java.lang.Long; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 8 android.os.Binder; 7 java.lang.String |
| document | 1 | after-initial | 644 | 112 | 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 7 java.lang.String; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| document | 1 | after-update-1 | 648 | 112 | 532 java.lang.Class; 21 java.lang.Long; 11 java.lang.String; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| document | 1 | after-update-2 | 648 | 112 | 532 java.lang.Class; 21 java.lang.Long; 11 java.lang.String; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| document | 1 | after-remove | 638 | 112 | 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
