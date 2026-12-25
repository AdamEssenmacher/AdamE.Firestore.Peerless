# peered-changes summary

mode: peered-changes  
launchId: 4e3f0017e25e48099cdf34347e14a4e2  
traceRace: False  
project: demo-peerless  
emulator: 127.0.0.1:8181  
runtime: .NET 11.0.1  
nativeAot: True  
device: Pixel 9 Pro XL API 37 arm64-v8a  
byteArrayCopy: counted  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
stopwatchFrequency: 1000000000  
gc: server=False latency=NoGCRegion available=16340099072  
verify: identical (11 documents, 465 values)  
verifyChanges: same as a full conversion (4 snapshots; 6 added, 1 removed, 1 moved, 1 replaced)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 82, after 10 refused listens 84  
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
| warmup | 10 | initial | 1 | 440 | 21.4 [21.4–21.4] | 20.9 [20.9–20.9] | 0.0 [0.0–0.0] | 0 | 368 | 442.0 [442.0–442.0] | 360.0 [360.0–360.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 2.3 [2.2–4.1] | 2.3 [2.2–4.0] | 0.0 [0.0–0.0] | 0 | 38 | 171.0 [167.0–171.0] | 38.0 [38.0–38.0] | 17 |
| query | 10 | initial | 1 | 440 | 16.5 [16.5–16.5] | 16.2 [16.2–16.2] | 0.0 [0.0–0.0] | 0 | 368 | 442.0 [442.0–442.0] | 355.0 [355.0–355.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.9 [1.2–3.5] | 1.8 [1.2–3.3] | 0.0 [0.0–0.0] | 0 | 38 | 176.5 [167.0–184.0] | 39.0 [38.0–39.0] | 37 |
| query | 10 | update | 16 | 440 | 3.2 [1.7–4.4] | 3.0 [1.7–4.2] | 0.0 [0.0–0.0] | 0 | 37 | 269.5 [204.0–336.0] | 132.5 [75.0–191.0] | 17 |
| query | 100 | initial | 1 | 4400 | 54.8 [54.8–54.8] | 54.0 [54.0–54.0] | 0.0 [0.0–0.0] | 0 | 3946 | 3609.0 [3609.0–3609.0] | 3505.0 [3505.0–3505.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 2.6 [1.9–3.0] | 2.5 [1.8–2.9] | 0.0 [0.0–0.0] | 0 | 38 | 548.0 [544.0–548.0] | 38.0 [38.0–38.0] | 93 |
| query | 100 | update | 16 | 4400 | 2.8 [1.5–6.4] | 2.7 [1.5–6.2] | 0.0 [0.0–0.0] | 0 | 37 | 638.5 [581.0–696.0] | 130.5 [75.0–186.0] | 92 |
| query | 500 | initial | 1 | 22000 | 477.5 [477.5–477.5] | 309.2 [309.2–309.2] | 21.3 [21.3–21.3] | 3 | 18899 | 7552.0 [7552.0–7552.0] | 7448.0 [7448.0–7448.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 1.8 [1.6–2.5] | 1.8 [1.6–2.4] | 0.0 [0.0–0.0] | 0 | 38 | 2148.0 [2144.0–2148.0] | 38.0 [38.0–38.0] | 134 |
| query | 500 | update | 16 | 22000 | 2.4 [1.6–6.8] | 2.2 [1.5–6.7] | 0.0 [0.0–0.0] | 0 | 37 | 2238.5 [2181.0–2296.0] | 130.5 [75.0–186.0] | 135 |
| query | 1000 | initial | 1 | 44000 | 1136.3 [1136.3–1136.3] | 715.8 [715.8–715.8] | 41.6 [41.6–41.6] | 6 | 37846 | 10516.0 [10516.0–10516.0] | 10412.0 [10412.0–10412.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1.8 [1.2–6.9] | 1.7 [1.2–6.6] | 0.0 [0.0–0.0] | 0 | 38 | 4148.0 [4144.0–4148.0] | 38.0 [38.0–38.0] | 174 |
| query | 1000 | update | 16 | 44000 | 2.8 [1.3–7.4] | 2.7 [1.2–7.0] | 0.0 [0.0–0.0] | 0 | 37 | 4238.5 [4181.0–4296.0] | 130.5 [75.0–186.0] | 192 |
| document | 1 | initial | 1 | 44 | 1.1 [1.1–1.1] | 1.1 [1.1–1.1] | 0.0 [0.0–0.0] | 0 | 36 | 141.0 [141.0–141.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.2 [1.1–2.8] | 1.2 [1.1–1.9] | 0.0 [0.0–0.0] | 0 | 37 | 154.0 [145.0–178.0] | 35.0 [34.0–35.0] | 12 |
| document | 1 | update | 45 | 44 | 3.3 [0.9–5.9] | 3.1 [0.9–5.7] | 0.0 [0.0–0.0] | 0 | 36 | 353.0 [179.0–551.0] | 238.0 [68.0–420.0] | 16 |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 0

Partial snapshots skipped: 0

## Settled references (after forced .NET + Java GC)

| phase | docs | point | GREF | weak GREF | surfaced peers |
|---|---:|---|---:|---:|---:|
| warmup | 10 | before-listen | 82 | 0 | 26 |
| warmup | 10 | after-initial | 129 | 0 | 68 |
| warmup | 10 | after-update-1 | 133 | 0 | 72 |
| warmup | 10 | after-update-2 | 133 | 0 | 72 |
| warmup | 10 | after-update-3 | 133 | 0 | 72 |
| warmup | 10 | after-remove | 87 | 0 | 26 |
| query | 10 | before-listen | 87 | 0 | 26 |
| query | 10 | after-initial | 129 | 0 | 68 |
| query | 10 | after-update-5 | 135 | 0 | 74 |
| query | 10 | after-update-10 | 140 | 0 | 79 |
| query | 10 | after-update-15 | 145 | 0 | 84 |
| query | 10 | after-update-20 | 150 | 0 | 89 |
| query | 10 | after-remove | 104 | 0 | 43 |
| query | 100 | before-listen | 104 | 0 | 43 |
| query | 100 | after-initial | 506 | 0 | 445 |
| query | 100 | after-update-5 | 510 | 0 | 449 |
| query | 100 | after-update-10 | 510 | 0 | 449 |
| query | 100 | after-update-15 | 510 | 0 | 449 |
| query | 100 | after-update-20 | 510 | 0 | 449 |
| query | 100 | after-remove | 104 | 0 | 43 |
| query | 500 | before-listen | 104 | 0 | 43 |
| query | 500 | after-initial | 2106 | 0 | 2045 |
| query | 500 | after-update-5 | 2110 | 0 | 2049 |
| query | 500 | after-update-10 | 2110 | 0 | 2049 |
| query | 500 | after-update-15 | 2110 | 0 | 2049 |
| query | 500 | after-update-20 | 2110 | 0 | 2049 |
| query | 500 | after-remove | 104 | 0 | 43 |
| query | 1000 | before-listen | 104 | 0 | 43 |
| query | 1000 | after-initial | 4106 | 0 | 4045 |
| query | 1000 | after-update-5 | 4110 | 0 | 4049 |
| query | 1000 | after-update-10 | 4110 | 0 | 4049 |
| query | 1000 | after-update-15 | 4110 | 0 | 4049 |
| query | 1000 | after-update-20 | 4110 | 0 | 4049 |
| query | 1000 | after-remove | 104 | 0 | 43 |
| document | 1 | before-listen | 104 | 0 | 43 |
| document | 1 | after-initial | 111 | 0 | 49 |
| document | 1 | after-update-12 | 115 | 0 | 53 |
| document | 1 | after-update-24 | 119 | 0 | 57 |
| document | 1 | after-update-36 | 131 | 0 | 69 |
| document | 1 | after-update-48 | 143 | 0 | 81 |
| document | 1 | after-remove | 135 | 0 | 73 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 640 | 121 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-initial-unsettled | 994 | 121 | 553 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 30 java.util.ArrayList |
| warmup | 10 | after-initial | 682 | 121 | 553 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-update-1 | 686 | 121 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-update-2 | 686 | 121 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-update-3 | 686 | 121 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-remove | 640 | 121 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | before-listen | 640 | 121 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-initial-unsettled | 994 | 121 | 553 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 30 java.util.ArrayList |
| query | 10 | after-initial | 682 | 121 | 553 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-5 | 688 | 121 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 6 java.lang.Long; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-10 | 693 | 121 | 553 java.lang.Class; 48 java.lang.String; 11 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-15 | 698 | 121 | 553 java.lang.Class; 48 java.lang.String; 16 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-20 | 703 | 121 | 553 java.lang.Class; 48 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-remove | 657 | 121 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | before-listen | 657 | 121 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-initial-unsettled | 4161 | 121 | 800 java.util.HashMap; 800 java.util.HashMap$KeySet; 553 java.lang.Class; 500 com.google.firebase.Timestamp; 404 java.lang.String; 300 java.util.ArrayList |
| query | 100 | after-initial | 1059 | 121 | 553 java.lang.Class; 404 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-5 | 1063 | 121 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-10 | 1063 | 121 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-15 | 1058 | 121 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-20 | 1058 | 121 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-remove | 652 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | before-listen | 652 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial-unsettled | 5191 | 121 | 2004 java.lang.String; 553 java.lang.Class; 500 com.google.firebase.firestore.QueryDocumentSnapshot; 500 com.google.firebase.firestore.DocumentChange; 424 java.util.HashMap; 424 java.util.HashMap$KeySet |
| query | 500 | after-initial | 2654 | 121 | 2004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-5 | 2658 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-10 | 2658 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-15 | 2658 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-20 | 2658 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-remove | 652 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | before-listen | 652 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial-unsettled | 8855 | 121 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 608 java.util.HashMap; 608 java.util.HashMap$KeySet; 553 java.lang.Class |
| query | 1000 | after-initial | 4654 | 121 | 4004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-5 | 4658 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-10 | 4658 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-15 | 4658 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-20 | 4658 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-remove | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | before-listen | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-initial-unsettled | 686 | 123 | 554 java.lang.Class; 22 java.lang.Long; 8 java.lang.String; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 5 com.google.firebase.Timestamp |
| document | 1 | after-initial | 656 | 123 | 554 java.lang.Class; 21 java.lang.Long; 8 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-12 | 660 | 123 | 554 java.lang.Class; 21 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-24 | 664 | 123 | 554 java.lang.Class; 25 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-36 | 676 | 123 | 554 java.lang.Class; 37 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-48 | 688 | 123 | 554 java.lang.Class; 49 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-remove | 680 | 123 | 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
