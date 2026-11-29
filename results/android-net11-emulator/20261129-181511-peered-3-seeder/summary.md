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
| warmup | 10 | initial | 1 | 440 | 4.1 [4.1–4.1] | 4.0 [4.0–4.0] | 0.0 [0.0–0.0] | 0 | 378 | 439.0 [439.0–439.0] | 352.0 [352.0–352.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 3.0 [2.9–3.7] | 2.9 [2.7–3.7] | 0.0 [0.0–0.0] | 0 | 361 | 449.0 [444.0–450.0] | 308.0 [308.0–308.0] | 13 |
| query | 100 | initial | 1 | 4400 | 41.1 [41.1–41.1] | 38.1 [38.1–38.1] | 0.0 [0.0–0.0] | 0 | 3656 | 3504.0 [3504.0–3504.0] | 3405.0 [3405.0–3405.0] |  |
| query | 100 | update, after a settle | 6 | 4400 | 35.4 [31.5–42.3] | 30.5 [28.4–37.8] | 0.0 [0.0–0.0] | 0 | 3591 | 3512.5 [3508.0–3515.0] | 3007.5 [3007.0–3008.0] | 59 |
| query | 1000 | initial | 1 | 44000 | 570.0 [570.0–570.0] | 401.2 [401.2–401.2] | 32.4 [32.4–32.4] | 6 | 36569 | 9860.0 [9860.0–9860.0] | 9749.0 [9749.0–9749.0] |  |
| query | 1000 | update, after a settle | 6 | 44000 | 611.2 [548.4–1340.9] | 396.7 [356.4–862.6] | 37.1 [32.6–61.1] | 6 | 35914 | 10025.5 [9841.0–10104.0] | 5909.5 [5724.0–5987.0] | 922 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 36 | 147.0 [147.0–147.0] | 36.0 [36.0–36.0] |  |
| document | 1 | update, after a settle | 2 | 44 | 0.4 [0.4–0.4] | 0.4 [0.3–0.4] | 0.0 [0.0–0.0] | 0 | 36 | 160.0 [158.0–162.0] | 41.0 [41.0–41.0] | 10 |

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
| warmup | 10 | before-listen | 621 | 110 | 530 java.lang.Class; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 3 java.lang.String |
| warmup | 10 | after-initial-unsettled | 967 | 111 | 532 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 43 java.lang.String; 31 java.util.ArrayList |
| warmup | 10 | after-initial | 665 | 111 | 532 java.lang.Class; 43 java.lang.String; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 4 java.lang.Long |
| warmup | 10 | after-update-1 | 670 | 111 | 532 java.lang.Class; 47 java.lang.String; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 5 java.lang.Long; 4 java.lang.ref.WeakReference |
| warmup | 10 | after-update-2 | 671 | 111 | 532 java.lang.Class; 47 java.lang.String; 8 android.os.Binder; 6 java.lang.Long; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| warmup | 10 | after-update-3 | 672 | 111 | 532 java.lang.Class; 47 java.lang.String; 8 android.os.Binder; 7 java.lang.Long; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| warmup | 10 | after-remove | 626 | 111 | 532 java.lang.Class; 8 android.os.Binder; 7 java.lang.Long; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
| query | 100 | before-listen | 628 | 110 | 532 java.lang.Class; 9 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
| query | 100 | after-initial-unsettled | 4032 | 110 | 800 java.util.HashMap; 800 java.util.HashMap$KeySet; 532 java.lang.Class; 500 com.google.firebase.Timestamp; 403 java.lang.String; 301 java.util.ArrayList |
| query | 100 | after-initial | 1030 | 110 | 532 java.lang.Class; 403 java.lang.String; 9 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-1 | 1034 | 110 | 532 java.lang.Class; 407 java.lang.String; 9 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-2 | 1034 | 110 | 532 java.lang.Class; 407 java.lang.String; 9 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-3 | 1034 | 110 | 532 java.lang.Class; 407 java.lang.String; 9 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-4 | 1035 | 110 | 532 java.lang.Class; 407 java.lang.String; 10 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-5 | 1036 | 110 | 532 java.lang.Class; 407 java.lang.String; 11 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-update-6 | 1037 | 110 | 532 java.lang.Class; 407 java.lang.String; 12 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 100 | after-remove | 631 | 110 | 532 java.lang.Class; 12 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
| query | 1000 | before-listen | 640 | 110 | 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference; 3 java.lang.String |
| query | 1000 | after-initial-unsettled | 6306 | 110 | 4003 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 532 java.lang.Class; 184 java.util.HashMap; 184 java.util.HashMap$KeySet; 115 com.google.firebase.Timestamp |
| query | 1000 | after-initial | 4642 | 110 | 4003 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 1000 | after-update-1 | 4646 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 8 android.os.Binder; 6 android.os.Handler$MessengerImpl; 4 java.lang.ref.WeakReference |
| query | 1000 | after-update-2 | 4636 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-3 | 4636 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-4 | 4636 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-5 | 4636 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-6 | 4636 | 110 | 4007 java.lang.String; 532 java.lang.Class; 21 java.lang.Long; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-remove | 630 | 110 | 532 java.lang.Class; 21 java.lang.Long; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| document | 1 | before-listen | 630 | 110 | 532 java.lang.Class; 21 java.lang.Long; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| document | 1 | after-initial-unsettled | 666 | 112 | 532 java.lang.Class; 22 java.lang.Long; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 7 java.lang.String; 5 com.google.firebase.Timestamp |
| document | 1 | after-initial | 636 | 112 | 532 java.lang.Class; 21 java.lang.Long; 7 java.lang.String; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-1 | 640 | 112 | 532 java.lang.Class; 21 java.lang.Long; 11 java.lang.String; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-2 | 640 | 112 | 532 java.lang.Class; 21 java.lang.Long; 11 java.lang.String; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-remove | 630 | 112 | 532 java.lang.Class; 21 java.lang.Long; 5 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
