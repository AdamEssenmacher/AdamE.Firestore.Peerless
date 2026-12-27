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
| warmup | 10 | initial | 1 | 440 | 11.1 [11.1–11.1] | 10.7 [10.7–10.7] | 0.0 [0.0–0.0] | 0 | 380 | 426.0 [426.0–426.0] | 352.0 [352.0–352.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 15.4 [7.7–15.5] | 14.9 [7.6–15.3] | 0.0 [0.0–0.0] | 0 | 361 | 436.0 [431.0–437.0] | 308.0 [308.0–308.0] | 33 |
| query | 10 | initial | 1 | 440 | 16.5 [16.5–16.5] | 16.2 [16.2–16.2] | 0.0 [0.0–0.0] | 0 | 367 | 429.0 [429.0–429.0] | 345.0 [345.0–345.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 13.9 [9.3–16.5] | 13.6 [9.2–15.5] | 0.0 [0.0–0.0] | 0 | 361 | 442.5 [433.0–450.0] | 308.0 [307.0–308.0] | 54 |
| query | 10 | update | 16 | 440 | 14.4 [10.1–24.3] | 13.1 [9.5–23.6] | 0.0 [0.0–0.0] | 0 | 360 | 1208.0 [739.0–1678.0] | 1074.0 [613.0–1536.0] | 46 |
| query | 100 | initial | 1 | 4400 | 46.2 [46.2–46.2] | 45.7 [45.7–45.7] | 0.0 [0.0–0.0] | 0 | 3942 | 3506.0 [3506.0–3506.0] | 3405.0 [3405.0–3405.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 75.4 [51.7–85.8] | 74.4 [51.0–84.4] | 0.0 [0.0–0.0] | 0 | 3592 | 3514.0 [3510.0–3514.0] | 3007.0 [3007.0–3007.0] | 172 |
| query | 100 | update | 16 | 4400 | 134.6 [77.3–167.9] | 90.2 [75.8–117.7] | 9.6 [0.0–17.7] | 1 | 3592 | 5367.0 [4812.0–5502.0] | 4860.0 [4305.0–4995.0] | 209 |
| query | 500 | initial | 1 | 22000 | 470.1 [470.1–470.1] | 320.1 [320.1–320.1] | 24.0 [24.0–24.0] | 3 | 18286 | 7156.0 [7156.0–7156.0] | 7055.0 [7055.0–7055.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 453.3 [437.2–534.1] | 276.6 [267.8–350.4] | 23.2 [22.2–27.1] | 3 | 17959 | 7451.5 [7425.0–7454.0] | 5346.5 [5318.0–5347.0] | 577 |
| query | 500 | update | 16 | 22000 | 573.9 [535.1–626.6] | 366.1 [339.0–404.8] | 37.0 [32.2–62.6] | 4 | 17966 | 8466.0 [8007.0–8504.0] | 6360.5 [5900.0–6397.0] | 711 |
| query | 1000 | initial | 1 | 44000 | 1143.7 [1143.7–1143.7] | 726.6 [726.6–726.6] | 49.1 [49.1–49.1] | 6 | 36572 | 9600.0 [9600.0–9600.0] | 9499.0 [9499.0–9499.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1112.1 [1080.6–1143.8] | 657.8 [631.2–689.9] | 47.4 [46.7–48.4] | 6 | 35917 | 10034.0 [10030.0–10034.0] | 5927.0 [5927.0–5927.0] | 1439 |
| query | 1000 | update | 16 | 44000 | 1307.0 [1193.3–1437.4] | 803.5 [730.2–922.3] | 66.8 [59.5–83.0] | 6 | 35920 | 12491.5 [11019.0–13989.0] | 8384.5 [6916.0–9882.0] | 1643 |
| document | 1 | initial | 1 | 44 | 1.9 [1.9–1.9] | 1.8 [1.8–1.8] | 0.0 [0.0–0.0] | 0 | 36 | 138.0 [138.0–138.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.1 [1.1–2.3] | 1.1 [1.1–2.2] | 0.0 [0.0–0.0] | 0 | 37 | 151.0 [142.0–175.0] | 35.0 [34.0–35.0] | 10 |
| document | 1 | update | 45 | 44 | 4.7 [1.0–6.3] | 4.3 [1.0–5.7] | 0.0 [0.0–0.0] | 0 | 36 | 350.0 [176.0–548.0] | 238.0 [68.0–420.0] | 17 |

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
| warmup | 10 | before-listen | 634 | 97 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 980 | 98 | 553 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 31 java.util.ArrayList |
| warmup | 10 | after-initial | 678 | 98 | 553 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 683 | 98 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 684 | 98 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 685 | 98 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-remove | 639 | 98 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | before-listen | 639 | 98 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-initial-unsettled | 983 | 98 | 553 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 31 java.util.ArrayList |
| query | 10 | after-initial | 681 | 98 | 553 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-5 | 682 | 98 | 553 java.lang.Class; 48 java.lang.String; 6 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 687 | 98 | 553 java.lang.Class; 48 java.lang.String; 11 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 692 | 98 | 553 java.lang.Class; 48 java.lang.String; 16 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 697 | 98 | 553 java.lang.Class; 48 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 10 | after-remove | 651 | 98 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | before-listen | 651 | 98 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial-unsettled | 4055 | 98 | 800 java.util.HashMap; 800 java.util.HashMap$KeySet; 553 java.lang.Class; 500 com.google.firebase.Timestamp; 404 java.lang.String; 301 java.util.ArrayList |
| query | 100 | after-initial | 1053 | 98 | 553 java.lang.Class; 404 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-5 | 1057 | 98 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-10 | 1057 | 98 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-15 | 1057 | 98 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-20 | 1057 | 98 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-remove | 651 | 98 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | before-listen | 651 | 98 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial-unsettled | 4371 | 98 | 2004 java.lang.String; 553 java.lang.Class; 500 com.google.firebase.firestore.QueryDocumentSnapshot; 336 java.util.HashMap; 336 java.util.HashMap$KeySet; 210 com.google.firebase.Timestamp |
| query | 500 | after-initial | 2653 | 98 | 2004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-5 | 2657 | 98 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-10 | 2657 | 98 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-15 | 2654 | 98 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-20 | 2654 | 98 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-remove | 648 | 98 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | before-listen | 648 | 98 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-initial-unsettled | 7764 | 98 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 584 java.util.HashMap; 584 java.util.HashMap$KeySet; 553 java.lang.Class; 365 com.google.firebase.Timestamp |
| query | 1000 | after-initial | 4650 | 98 | 4004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-5 | 4654 | 98 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-10 | 4654 | 98 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-15 | 4654 | 98 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-20 | 4654 | 98 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-remove | 648 | 98 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | before-listen | 648 | 98 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-initial-unsettled | 685 | 100 | 554 java.lang.Class; 22 java.lang.Long; 8 java.lang.String; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 5 com.google.firebase.Timestamp |
| document | 1 | after-initial | 655 | 100 | 554 java.lang.Class; 21 java.lang.Long; 8 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-12 | 659 | 100 | 554 java.lang.Class; 21 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-24 | 663 | 100 | 554 java.lang.Class; 25 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-36 | 675 | 100 | 554 java.lang.Class; 37 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-48 | 687 | 100 | 554 java.lang.Class; 49 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-remove | 679 | 100 | 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
