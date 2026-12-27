# peered summary

mode: peered  
launchId: a1dc7f9aef444d88aea847eda4fa43d1  
traceRace: False  
project: demo-peerless  
emulator: 10.0.2.2:8181  
runtime: .NET 11.0.1  
nativeAot: True  
device: sdk_gphone64_arm64 API 36 arm64-v8a  
byteArrayCopy: counted  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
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
Cadence: a settle before listening, after the initial snapshot, and after every 5th update in the query phases; every 12th update in the single-document phase; every update in the warmup. *Update, after a settle* rows are the updates that come
straight after a settle point; *update* rows are the rest. The .NET counter excludes ~435 cached
java.lang.Class references that ART's own table (below) includes.

| phase | docs | kind | n | values | wall ms | main-thread CPU ms | GC pause ms | gen0 GCs | alloc KB | GREF peak | peak over settled | write→done ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 2.0 [2.0–2.0] | 1.9 [1.9–1.9] | 0.0 [0.0–0.0] | 0 | 377 | 426.0 [426.0–426.0] | 352.0 [352.0–352.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 2.5 [1.6–3.1] | 2.4 [1.6–2.9] | 0.0 [0.0–0.0] | 0 | 359 | 436.0 [431.0–437.0] | 308.0 [308.0–308.0] | 13 |
| query | 10 | initial | 1 | 440 | 1.6 [1.6–1.6] | 1.5 [1.5–1.5] | 0.0 [0.0–0.0] | 0 | 365 | 429.0 [429.0–429.0] | 345.0 [345.0–345.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 2.4 [1.9–2.8] | 2.2 [1.9–2.7] | 0.0 [0.0–0.0] | 0 | 359 | 442.5 [433.0–450.0] | 308.0 [307.0–308.0] | 14 |
| query | 10 | update | 16 | 440 | 3.0 [2.0–8.0] | 2.6 [2.0–5.9] | 0.0 [0.0–0.0] | 0 | 358 | 1208.0 [739.0–1678.0] | 1074.0 [613.0–1536.0] | 15 |
| query | 100 | initial | 1 | 4400 | 39.1 [39.1–39.1] | 25.9 [25.9–25.9] | 3.2 [3.2–3.2] | 1 | 3919 | 2656.0 [2656.0–2656.0] | 2555.0 [2555.0–2555.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 26.9 [25.8–30.6] | 20.6 [18.6–25.8] | 0.0 [0.0–1.9] | 0 | 3568 | 3512.0 [2164.0–3514.0] | 3007.0 [1657.0–3007.0] | 44 |
| query | 100 | update | 16 | 4400 | 55.5 [22.5–70.9] | 36.3 [20.6–50.5] | 5.8 [0.0–6.9] | 1 | 3569 | 5469.5 [4008.0–5556.0] | 4962.5 [3501.0–5049.0] | 70 |
| query | 500 | initial | 1 | 22000 | 453.6 [453.6–453.6] | 325.5 [325.5–325.5] | 34.2 [34.2–34.2] | 4 | 18170 | 7000.0 [7000.0–7000.0] | 6899.0 [6899.0–6899.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 179.0 [164.8–190.9] | 125.1 [112.8–129.1] | 14.4 [12.4–15.6] | 3 | 17842 | 7480.0 [7342.0–7484.0] | 5373.0 [5239.0–5377.0] | 227 |
| query | 500 | update | 16 | 22000 | 238.5 [191.9–294.7] | 171.9 [138.6–210.7] | 20.3 [14.8–27.9] | 4 | 17848 | 8456.0 [7900.0–8537.0] | 6349.0 [5797.0–6430.0] | 292 |
| query | 1000 | initial | 1 | 44000 | 440.2 [440.2–440.2] | 313.2 [313.2–313.2] | 28.1 [28.1–28.1] | 6 | 36338 | 9300.0 [9300.0–9300.0] | 9199.0 [9199.0–9199.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 436.8 [396.6–472.3] | 282.4 [248.2–315.3] | 28.1 [24.9–34.4] | 6 | 35682 | 10065.0 [10034.0–10068.0] | 5958.0 [5931.0–5961.0] | 566 |
| query | 1000 | update | 16 | 44000 | 632.7 [475.4–809.5] | 431.7 [320.7–547.5] | 40.0 [34.6–55.6] | 7 | 35686 | 12528.0 [11008.0–14109.0] | 8421.0 [6901.0–10002.0] | 720 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 36 | 138.0 [138.0–138.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.2 [0.2–0.3] | 0.2 [0.2–0.3] | 0.0 [0.0–0.0] | 0 | 37 | 151.0 [142.0–175.0] | 35.0 [34.0–35.0] | 14 |
| document | 1 | update | 45 | 44 | 0.4 [0.2–2.8] | 0.3 [0.2–2.7] | 0.0 [0.0–0.0] | 0 | 36 | 350.0 [176.0–548.0] | 238.0 [68.0–420.0] | 16 |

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
| warmup | 10 | before-listen | 604 | 107 | 524 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 950 | 108 | 526 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 43 java.lang.String; 31 java.util.ArrayList |
| warmup | 10 | after-initial | 648 | 108 | 526 java.lang.Class; 43 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 653 | 108 | 526 java.lang.Class; 47 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 654 | 108 | 526 java.lang.Class; 47 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 655 | 108 | 526 java.lang.Class; 47 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-remove | 609 | 108 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 10 | before-listen | 609 | 107 | 526 java.lang.Class; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 10 | after-initial-unsettled | 953 | 107 | 526 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 43 java.lang.String; 31 java.util.ArrayList |
| query | 10 | after-initial | 651 | 107 | 526 java.lang.Class; 43 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-5 | 657 | 107 | 526 java.lang.Class; 47 java.lang.String; 6 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-10 | 662 | 107 | 526 java.lang.Class; 47 java.lang.String; 11 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-15 | 667 | 107 | 526 java.lang.Class; 47 java.lang.String; 16 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-20 | 672 | 107 | 526 java.lang.Class; 47 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-remove | 626 | 107 | 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 100 | before-listen | 626 | 107 | 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 100 | after-initial-unsettled | 1854 | 107 | 526 java.lang.Class; 403 java.lang.String; 200 java.util.HashMap; 200 java.util.HashMap$KeySet; 125 com.google.firebase.Timestamp; 100 com.google.firebase.firestore.QueryDocumentSnapshot |
| query | 100 | after-initial | 1028 | 107 | 526 java.lang.Class; 403 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-5 | 1032 | 107 | 526 java.lang.Class; 407 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-10 | 1032 | 107 | 526 java.lang.Class; 407 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-15 | 1032 | 107 | 526 java.lang.Class; 407 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-20 | 1032 | 107 | 526 java.lang.Class; 407 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-remove | 626 | 107 | 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 500 | before-listen | 626 | 107 | 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 500 | after-initial-unsettled | 3939 | 107 | 2003 java.lang.String; 526 java.lang.Class; 500 com.google.firebase.firestore.QueryDocumentSnapshot; 224 java.util.HashMap; 224 java.util.HashMap$KeySet; 140 com.google.firebase.Timestamp |
| query | 500 | after-initial | 2628 | 107 | 2003 java.lang.String; 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-update-5 | 2632 | 107 | 2007 java.lang.String; 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-update-10 | 2632 | 107 | 2007 java.lang.String; 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-update-15 | 2632 | 107 | 2007 java.lang.String; 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-update-20 | 2632 | 107 | 2007 java.lang.String; 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-remove | 626 | 107 | 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 1000 | before-listen | 626 | 107 | 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| query | 1000 | after-initial-unsettled | 9076 | 107 | 4003 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 952 java.util.HashMap; 952 java.util.HashMap$KeySet; 595 com.google.firebase.Timestamp; 526 java.lang.Class |
| query | 1000 | after-initial | 4625 | 107 | 4003 java.lang.String; 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-5 | 4629 | 107 | 4007 java.lang.String; 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-10 | 4629 | 107 | 4007 java.lang.String; 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-15 | 4629 | 107 | 4007 java.lang.String; 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-20 | 4629 | 107 | 4007 java.lang.String; 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-remove | 623 | 107 | 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| document | 1 | before-listen | 623 | 107 | 526 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
| document | 1 | after-initial-unsettled | 660 | 109 | 527 java.lang.Class; 22 java.lang.Long; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 7 java.lang.String; 6 android.os.Binder |
| document | 1 | after-initial | 630 | 109 | 527 java.lang.Class; 21 java.lang.Long; 7 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-12 | 634 | 109 | 527 java.lang.Class; 21 java.lang.Long; 11 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-24 | 638 | 109 | 527 java.lang.Class; 25 java.lang.Long; 11 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-36 | 650 | 109 | 527 java.lang.Class; 37 java.lang.Long; 11 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-48 | 662 | 109 | 527 java.lang.Class; 49 java.lang.Long; 11 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-remove | 654 | 109 | 527 java.lang.Class; 51 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 java.lang.String |
