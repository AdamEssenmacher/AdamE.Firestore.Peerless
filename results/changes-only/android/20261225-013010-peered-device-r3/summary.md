# peered summary

mode: peered  
launchId: 694a52b2abb64886b0db9710ff03027b  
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
disposeRace: ok (20 disposals from the thread pool while frames arrived, 13 of them while a callback was running; one from inside a callback)  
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
| warmup | 10 | initial | 1 | 440 | 9.7 [9.7–9.7] | 9.3 [9.3–9.3] | 0.0 [0.0–0.0] | 0 | 377 | 426.0 [426.0–426.0] | 352.0 [352.0–352.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 10.5 [10.4–14.4] | 10.3 [10.2–14.1] | 0.0 [0.0–0.0] | 0 | 359 | 436.0 [431.0–437.0] | 308.0 [308.0–308.0] | 62 |
| query | 10 | initial | 1 | 440 | 16.2 [16.2–16.2] | 15.9 [15.9–15.9] | 0.0 [0.0–0.0] | 0 | 365 | 429.0 [429.0–429.0] | 345.0 [345.0–345.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 11.7 [9.3–13.2] | 11.5 [9.2–13.0] | 0.0 [0.0–0.0] | 0 | 359 | 442.5 [433.0–450.0] | 308.0 [307.0–308.0] | 28 |
| query | 10 | update | 16 | 440 | 16.6 [7.4–21.5] | 15.8 [7.2–20.7] | 0.0 [0.0–0.0] | 0 | 358 | 1208.0 [739.0–1678.0] | 1074.0 [613.0–1536.0] | 66 |
| query | 100 | initial | 1 | 4400 | 49.3 [49.3–49.3] | 48.7 [48.7–48.7] | 0.0 [0.0–0.0] | 0 | 3918 | 3506.0 [3506.0–3506.0] | 3405.0 [3405.0–3405.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 51.9 [48.2–53.4] | 51.3 [47.3–52.9] | 0.0 [0.0–0.0] | 0 | 3568 | 3514.0 [3510.0–3514.0] | 3007.0 [3007.0–3007.0] | 150 |
| query | 100 | update | 16 | 4400 | 136.7 [69.9–156.9] | 85.1 [69.2–105.4] | 9.0 [0.0–15.3] | 1 | 3569 | 5428.0 [4725.0–5536.0] | 4921.0 [4218.0–5029.0] | 212 |
| query | 500 | initial | 1 | 22000 | 484.6 [484.6–484.6] | 317.0 [317.0–317.0] | 25.6 [25.6–25.6] | 3 | 18169 | 7205.0 [7205.0–7205.0] | 7104.0 [7104.0–7104.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 459.8 [420.1–534.7] | 280.4 [271.6–353.4] | 22.8 [17.9–25.0] | 3 | 17842 | 7479.5 [7423.0–7483.0] | 5372.5 [5320.0–5376.0] | 579 |
| query | 500 | update | 16 | 22000 | 545.9 [491.1–568.2] | 345.2 [307.3–369.0] | 50.2 [31.9–66.0] | 4 | 17848 | 8505.5 [8039.0–8540.0] | 6399.5 [5936.0–6433.0] | 673 |
| query | 1000 | initial | 1 | 44000 | 1096.2 [1096.2–1096.2] | 681.6 [681.6–681.6] | 41.8 [41.8–41.8] | 6 | 36338 | 9659.0 [9659.0–9659.0] | 9558.0 [9558.0–9558.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 998.3 [977.6–1029.4] | 611.2 [603.0–646.5] | 40.9 [40.6–41.2] | 5 | 35681 | 10054.5 [10036.0–10069.0] | 5947.5 [5933.0–5962.0] | 1202 |
| query | 1000 | update | 16 | 44000 | 1304.9 [1163.2–1445.5] | 786.2 [695.0–903.2] | 65.8 [59.0–81.3] | 6 | 35685 | 12556.0 [11035.0–14050.0] | 8450.5 [6928.0–9944.0] | 1506 |
| document | 1 | initial | 1 | 44 | 1.1 [1.1–1.1] | 1.1 [1.1–1.1] | 0.0 [0.0–0.0] | 0 | 36 | 138.0 [138.0–138.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.3 [1.1–2.1] | 1.2 [1.1–2.1] | 0.0 [0.0–0.0] | 0 | 37 | 151.0 [142.0–175.0] | 35.0 [34.0–35.0] | 14 |
| document | 1 | update | 45 | 44 | 3.7 [0.9–5.6] | 3.5 [0.9–5.1] | 0.0 [0.0–0.0] | 0 | 36 | 350.0 [176.0–548.0] | 238.0 [68.0–420.0] | 16 |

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
| warmup | 10 | before-listen | 632 | 114 | 549 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 978 | 115 | 551 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 31 java.util.ArrayList |
| warmup | 10 | after-initial | 676 | 115 | 551 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 681 | 115 | 551 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 682 | 115 | 551 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 683 | 115 | 551 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-remove | 637 | 115 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | before-listen | 637 | 115 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-initial-unsettled | 981 | 115 | 551 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 31 java.util.ArrayList |
| query | 10 | after-initial | 679 | 115 | 551 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-5 | 685 | 115 | 551 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 6 java.lang.Long; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-10 | 690 | 115 | 551 java.lang.Class; 48 java.lang.String; 11 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-15 | 695 | 115 | 551 java.lang.Class; 48 java.lang.String; 16 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-20 | 700 | 115 | 551 java.lang.Class; 48 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-remove | 654 | 115 | 551 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | before-listen | 654 | 115 | 551 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-initial-unsettled | 4058 | 115 | 800 java.util.HashMap; 800 java.util.HashMap$KeySet; 551 java.lang.Class; 500 com.google.firebase.Timestamp; 404 java.lang.String; 301 java.util.ArrayList |
| query | 100 | after-initial | 1056 | 115 | 551 java.lang.Class; 404 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-5 | 1060 | 115 | 551 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-10 | 1060 | 115 | 551 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-15 | 1060 | 115 | 551 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-20 | 1055 | 115 | 551 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 100 | after-remove | 649 | 115 | 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | before-listen | 649 | 115 | 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial-unsettled | 4253 | 115 | 2004 java.lang.String; 551 java.lang.Class; 500 com.google.firebase.firestore.QueryDocumentSnapshot; 304 java.util.HashMap; 304 java.util.HashMap$KeySet; 190 com.google.firebase.Timestamp |
| query | 500 | after-initial | 2651 | 115 | 2004 java.lang.String; 551 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-5 | 2655 | 115 | 2008 java.lang.String; 551 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-10 | 2652 | 115 | 2008 java.lang.String; 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-15 | 2652 | 115 | 2008 java.lang.String; 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-20 | 2652 | 115 | 2008 java.lang.String; 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-remove | 646 | 115 | 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | before-listen | 646 | 115 | 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-initial-unsettled | 7588 | 115 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 551 java.lang.Class; 536 java.util.HashMap; 536 java.util.HashMap$KeySet; 335 com.google.firebase.Timestamp |
| query | 1000 | after-initial | 4648 | 115 | 4004 java.lang.String; 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-5 | 4652 | 115 | 4008 java.lang.String; 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-10 | 4652 | 115 | 4008 java.lang.String; 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-15 | 4652 | 115 | 4008 java.lang.String; 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-20 | 4652 | 115 | 4008 java.lang.String; 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-remove | 646 | 115 | 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | before-listen | 646 | 115 | 551 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-initial-unsettled | 683 | 117 | 552 java.lang.Class; 22 java.lang.Long; 8 java.lang.String; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 5 com.google.firebase.Timestamp |
| document | 1 | after-initial | 653 | 117 | 552 java.lang.Class; 21 java.lang.Long; 8 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-12 | 657 | 117 | 552 java.lang.Class; 21 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-24 | 661 | 117 | 552 java.lang.Class; 25 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-36 | 673 | 117 | 552 java.lang.Class; 37 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-48 | 685 | 117 | 552 java.lang.Class; 49 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-remove | 677 | 117 | 552 java.lang.Class; 51 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
