# peered summary

mode: peered  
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
| warmup | 10 | initial | 1 | 440 | 13.2 [13.2–13.2] | 12.6 [12.6–12.6] | 0.0 [0.0–0.0] | 0 | 377 | 426.0 [426.0–426.0] | 352.0 [352.0–352.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 12.4 [11.7–16.9] | 12.2 [11.4–16.5] | 0.0 [0.0–0.0] | 0 | 361 | 436.0 [431.0–437.0] | 308.0 [308.0–308.0] | 67 |
| query | 10 | initial | 1 | 440 | 17.3 [17.3–17.3] | 16.9 [16.9–16.9] | 0.0 [0.0–0.0] | 0 | 367 | 429.0 [429.0–429.0] | 345.0 [345.0–345.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 10.7 [8.3–20.0] | 10.6 [8.2–19.5] | 0.0 [0.0–0.0] | 0 | 361 | 442.5 [433.0–450.0] | 308.0 [307.0–308.0] | 24 |
| query | 10 | update | 16 | 440 | 14.9 [9.6–22.7] | 14.5 [9.4–22.3] | 0.0 [0.0–0.0] | 0 | 360 | 1208.0 [739.0–1678.0] | 1074.0 [613.0–1536.0] | 35 |
| query | 100 | initial | 1 | 4400 | 55.0 [55.0–55.0] | 54.4 [54.4–54.4] | 0.0 [0.0–0.0] | 0 | 3942 | 3506.0 [3506.0–3506.0] | 3405.0 [3405.0–3405.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 60.3 [48.5–73.9] | 59.6 [47.9–73.0] | 0.0 [0.0–0.0] | 0 | 3592 | 3514.0 [3510.0–3514.0] | 3007.0 [3007.0–3007.0] | 154 |
| query | 100 | update | 16 | 4400 | 138.4 [50.0–167.4] | 93.9 [49.8–112.0] | 10.6 [0.0–14.1] | 1 | 3592 | 5364.5 [4812.0–5502.0] | 4859.5 [4305.0–4995.0] | 218 |
| query | 500 | initial | 1 | 22000 | 486.7 [486.7–486.7] | 315.5 [315.5–315.5] | 21.6 [21.6–21.6] | 3 | 18286 | 7156.0 [7156.0–7156.0] | 7055.0 [7055.0–7055.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 500.6 [478.0–507.6] | 314.1 [285.3–325.6] | 24.6 [22.1–25.7] | 3 | 17959 | 7451.5 [7425.0–7454.0] | 5346.5 [5318.0–5347.0] | 694 |
| query | 500 | update | 16 | 22000 | 566.6 [533.9–589.2] | 368.6 [327.6–389.6] | 39.8 [28.2–60.3] | 4 | 17965 | 8466.0 [8005.0–8504.0] | 6360.0 [5898.0–6397.0] | 744 |
| query | 1000 | initial | 1 | 44000 | 1112.9 [1112.9–1112.9] | 695.0 [695.0–695.0] | 45.0 [45.0–45.0] | 6 | 36572 | 9600.0 [9600.0–9600.0] | 9499.0 [9499.0–9499.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1091.8 [1083.7–1115.1] | 645.5 [639.1–652.8] | 49.4 [48.8–50.2] | 6 | 35917 | 10034.0 [10030.0–10034.0] | 5927.0 [5927.0–5927.0] | 1463 |
| query | 1000 | update | 16 | 44000 | 1327.4 [1203.8–1476.5] | 808.3 [727.2–925.4] | 66.7 [60.1–80.5] | 6 | 35920 | 12491.5 [10995.0–13989.0] | 8385.0 [6888.0–9882.0] | 1659 |
| document | 1 | initial | 1 | 44 | 1.1 [1.1–1.1] | 1.1 [1.1–1.1] | 0.0 [0.0–0.0] | 0 | 36 | 138.0 [138.0–138.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.3 [1.2–2.6] | 1.2 [1.2–2.5] | 0.0 [0.0–0.0] | 0 | 37 | 151.0 [142.0–175.0] | 35.0 [34.0–35.0] | 14 |
| document | 1 | update | 45 | 44 | 4.0 [1.0–5.8] | 3.6 [1.0–5.6] | 0.0 [0.0–0.0] | 0 | 36 | 350.0 [176.0–548.0] | 238.0 [68.0–420.0] | 16 |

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
| query | 10 | before-listen | 84 | 0 | 25 |
| query | 10 | after-initial | 126 | 0 | 67 |
| query | 10 | after-update-5 | 132 | 0 | 73 |
| query | 10 | after-update-10 | 137 | 0 | 78 |
| query | 10 | after-update-15 | 142 | 0 | 83 |
| query | 10 | after-update-20 | 147 | 0 | 88 |
| query | 10 | after-remove | 101 | 0 | 42 |
| query | 100 | before-listen | 101 | 0 | 42 |
| query | 100 | after-initial | 503 | 0 | 444 |
| query | 100 | after-update-5 | 507 | 0 | 448 |
| query | 100 | after-update-10 | 507 | 0 | 448 |
| query | 100 | after-update-15 | 507 | 0 | 448 |
| query | 100 | after-update-20 | 507 | 0 | 448 |
| query | 100 | after-remove | 101 | 0 | 42 |
| query | 500 | before-listen | 101 | 0 | 42 |
| query | 500 | after-initial | 2103 | 0 | 2044 |
| query | 500 | after-update-5 | 2107 | 0 | 2048 |
| query | 500 | after-update-10 | 2107 | 0 | 2048 |
| query | 500 | after-update-15 | 2107 | 0 | 2048 |
| query | 500 | after-update-20 | 2107 | 0 | 2048 |
| query | 500 | after-remove | 101 | 0 | 42 |
| query | 1000 | before-listen | 101 | 0 | 42 |
| query | 1000 | after-initial | 4103 | 0 | 4044 |
| query | 1000 | after-update-5 | 4107 | 0 | 4048 |
| query | 1000 | after-update-10 | 4107 | 0 | 4048 |
| query | 1000 | after-update-15 | 4107 | 0 | 4048 |
| query | 1000 | after-update-20 | 4107 | 0 | 4048 |
| query | 1000 | after-remove | 101 | 0 | 42 |
| document | 1 | before-listen | 101 | 0 | 42 |
| document | 1 | after-initial | 108 | 0 | 48 |
| document | 1 | after-update-12 | 112 | 0 | 52 |
| document | 1 | after-update-24 | 116 | 0 | 56 |
| document | 1 | after-update-36 | 128 | 0 | 68 |
| document | 1 | after-update-48 | 140 | 0 | 80 |
| document | 1 | after-remove | 132 | 0 | 72 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 638 | 119 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 984 | 120 | 553 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 31 java.util.ArrayList |
| warmup | 10 | after-initial | 682 | 120 | 553 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 687 | 120 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 688 | 120 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 689 | 119 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-remove | 643 | 119 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | before-listen | 643 | 119 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-initial-unsettled | 987 | 119 | 553 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 31 java.util.ArrayList |
| query | 10 | after-initial | 680 | 119 | 553 java.lang.Class; 44 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 686 | 119 | 553 java.lang.Class; 48 java.lang.String; 6 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 691 | 119 | 553 java.lang.Class; 48 java.lang.String; 11 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 696 | 119 | 553 java.lang.Class; 48 java.lang.String; 16 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 701 | 119 | 553 java.lang.Class; 48 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 10 | after-remove | 655 | 119 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | before-listen | 655 | 119 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial-unsettled | 4059 | 119 | 800 java.util.HashMap; 800 java.util.HashMap$KeySet; 553 java.lang.Class; 500 com.google.firebase.Timestamp; 404 java.lang.String; 301 java.util.ArrayList |
| query | 100 | after-initial | 1057 | 119 | 553 java.lang.Class; 404 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-5 | 1061 | 119 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-10 | 1061 | 119 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-15 | 1061 | 119 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-20 | 1061 | 119 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-remove | 655 | 119 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | before-listen | 655 | 119 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial-unsettled | 4375 | 119 | 2004 java.lang.String; 553 java.lang.Class; 500 com.google.firebase.firestore.QueryDocumentSnapshot; 336 java.util.HashMap; 336 java.util.HashMap$KeySet; 210 com.google.firebase.Timestamp |
| query | 500 | after-initial | 2657 | 119 | 2004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-5 | 2661 | 119 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-10 | 2661 | 119 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-15 | 2661 | 119 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-20 | 2661 | 119 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-remove | 655 | 119 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | before-listen | 655 | 119 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial-unsettled | 7771 | 119 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 584 java.util.HashMap; 584 java.util.HashMap$KeySet; 553 java.lang.Class; 365 com.google.firebase.Timestamp |
| query | 1000 | after-initial | 4657 | 119 | 4004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-5 | 4661 | 119 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-10 | 4661 | 119 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-15 | 4654 | 119 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-20 | 4654 | 119 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-remove | 648 | 119 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | before-listen | 648 | 119 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-initial-unsettled | 685 | 121 | 554 java.lang.Class; 22 java.lang.Long; 8 java.lang.String; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 5 com.google.firebase.Timestamp |
| document | 1 | after-initial | 655 | 121 | 554 java.lang.Class; 21 java.lang.Long; 8 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-12 | 659 | 121 | 554 java.lang.Class; 21 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-24 | 663 | 121 | 554 java.lang.Class; 25 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-36 | 675 | 121 | 554 java.lang.Class; 37 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-48 | 687 | 121 | 554 java.lang.Class; 49 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-remove | 679 | 121 | 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
