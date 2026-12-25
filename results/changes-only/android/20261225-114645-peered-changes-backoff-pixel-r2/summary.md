# peered-changes summary

mode: peered-changes  
launchId: 288c6ab2c8c84a5e9e6b876b8650bcdf  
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
bulkUpdates: 20 per case; one commit changes 250 then 750 then 1000 of 1000 documents  
stopwatchFrequency: 1000000000  
gc: server=False latency=NoGCRegion available=16340099072  
verify: identical (11 documents, 465 values)  
verifyChanges: same as a full conversion (4 snapshots; 6 added, 1 removed, 1 moved, 1 replaced)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 82, after 10 refused listens 84  
bulk: update-250 1: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 2: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 3: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 4: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 5: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 6: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 7: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 8: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 9: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 10: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 11: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 12: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 13: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 14: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 15: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 16: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 17: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 18: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 19: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 20: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-750 21: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 22: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 23: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 24: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 25: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 26: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 27: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 28: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 29: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 30: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 31: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 32: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 33: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 34: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 35: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 36: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 37: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 38: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 39: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 40: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-1000 41: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 42: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 43: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 44: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 45: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 46: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 47: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 48: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 49: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 50: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 51: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 52: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 53: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 54: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 55: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 56: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 57: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 58: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 59: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 60: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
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
| warmup | 10 | initial | 1 | 440 | 14.2 [14.2–14.2] | 9.2 [9.2–9.2] | 0.0 [0.0–0.0] | 0 | 437 | 442.0 [442.0–442.0] | 360.0 [360.0–360.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.7 [1.0–2.8] | 1.7 [1.0–1.8] | 0.0 [0.0–0.0] | 0 | 38 | 171.0 [167.0–171.0] | 38.0 [38.0–38.0] | 14 |
| query | 10 | initial | 1 | 440 | 13.2 [13.2–13.2] | 11.5 [11.5–11.5] | 0.0 [0.0–0.0] | 0 | 368 | 442.0 [442.0–442.0] | 355.0 [355.0–355.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 2.5 [1.8–3.1] | 1.9 [1.7–2.8] | 0.0 [0.0–0.0] | 0 | 38 | 176.5 [167.0–184.0] | 39.0 [38.0–39.0] | 40 |
| query | 10 | update | 16 | 440 | 3.1 [1.6–6.5] | 2.0 [1.2–4.5] | 0.0 [0.0–0.0] | 0 | 37 | 269.5 [204.0–336.0] | 132.5 [75.0–191.0] | 52 |
| query | 100 | initial | 1 | 4400 | 55.2 [55.2–55.2] | 54.1 [54.1–54.1] | 0.0 [0.0–0.0] | 0 | 3946 | 3609.0 [3609.0–3609.0] | 3505.0 [3505.0–3505.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 3.0 [1.7–3.1] | 2.9 [1.7–3.0] | 0.0 [0.0–0.0] | 0 | 38 | 548.0 [544.0–548.0] | 38.0 [38.0–38.0] | 75 |
| query | 100 | update | 16 | 4400 | 2.9 [1.5–4.7] | 2.8 [1.5–4.6] | 0.0 [0.0–0.0] | 0 | 37 | 638.5 [581.0–696.0] | 130.5 [75.0–186.0] | 78 |
| query | 500 | initial | 1 | 22000 | 470.0 [470.0–470.0] | 314.2 [314.2–314.2] | 20.8 [20.8–20.8] | 3 | 18899 | 7552.0 [7552.0–7552.0] | 7448.0 [7448.0–7448.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 2.2 [1.8–6.5] | 2.0 [1.7–6.4] | 0.0 [0.0–0.0] | 0 | 38 | 2148.0 [2144.0–2148.0] | 38.0 [38.0–38.0] | 189 |
| query | 500 | update | 16 | 22000 | 2.5 [1.4–6.5] | 2.4 [1.4–6.1] | 0.0 [0.0–0.0] | 0 | 37 | 2238.5 [2181.0–2296.0] | 130.5 [75.0–186.0] | 172 |
| query | 1000 | initial | 1 | 44000 | 1139.0 [1139.0–1139.0] | 709.8 [709.8–709.8] | 43.3 [43.3–43.3] | 6 | 37846 | 10516.0 [10516.0–10516.0] | 10412.0 [10412.0–10412.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 6.5 [1.6–7.0] | 5.9 [1.6–6.3] | 0.0 [0.0–0.0] | 0 | 38 | 4148.0 [4144.0–4148.0] | 38.0 [38.0–38.0] | 285 |
| query | 1000 | update | 16 | 44000 | 2.4 [1.4–6.7] | 2.3 [1.3–6.6] | 0.0 [0.0–0.0] | 0 | 37 | 4238.5 [4181.0–4296.0] | 130.5 [75.0–186.0] | 221 |
| document | 1 | initial | 1 | 44 | 1.3 [1.3–1.3] | 1.3 [1.3–1.3] | 0.0 [0.0–0.0] | 0 | 36 | 141.0 [141.0–141.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.7 [1.4–3.7] | 1.4 [1.4–3.6] | 0.0 [0.0–0.0] | 0 | 37 | 154.0 [145.0–178.0] | 35.0 [34.0–35.0] | 18 |
| document | 1 | update | 45 | 44 | 3.6 [1.0–5.9] | 3.3 [0.9–5.6] | 0.0 [0.0–0.0] | 0 | 36 | 353.0 [179.0–551.0] | 238.0 [68.0–420.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 1217.5 [1217.5–1217.5] | 751.6 [751.6–751.6] | 45.6 [45.6–45.6] | 6 | 36613 | 10559.0 [10559.0–10559.0] | 10424.0 [10424.0–10424.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 353.9 [265.6–459.6] | 230.5 [166.5–270.5] | 17.4 [8.4–30.7] | 1 | 9150 | 13021.0 [9320.0–16243.0] | 8055.0 [5113.0–11106.0] | 578 |
| bulk | 1000 | update-750 | 20 | 44000 | 1389.0 [848.6–1765.2] | 849.1 [526.8–1158.8] | 67.0 [37.0–75.6] | 5 | 27450 | 25193.0 [13727.0–33720.0] | 18056.0 [8537.0–26636.0] | 1676 |
| bulk | 1000 | update-1000 | 20 | 44000 | 2102.1 [1253.9–3063.7] | 1208.6 [749.1–1785.9] | 84.3 [64.2–186.0] | 7 | 36603 | 30005.5 [17674.0–42401.0] | 22368.5 [10537.0–34259.0] | 2400 |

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
| bulk | 1000 | before-listen | 135 | 0 | 73 |
| bulk | 1000 | after-initial | 4137 | 0 | 4075 |
| bulk | 1000 | after-update-5 | 5137 | 0 | 5075 |
| bulk | 1000 | after-update-10 | 5137 | 0 | 5075 |
| bulk | 1000 | after-update-15 | 5137 | 0 | 5075 |
| bulk | 1000 | after-update-20 | 5137 | 0 | 5075 |
| bulk | 1000 | after-update-25 | 7137 | 0 | 7075 |
| bulk | 1000 | after-update-30 | 7137 | 0 | 7075 |
| bulk | 1000 | after-update-35 | 7137 | 0 | 7075 |
| bulk | 1000 | after-update-40 | 7137 | 0 | 7075 |
| bulk | 1000 | after-update-45 | 8137 | 0 | 8075 |
| bulk | 1000 | after-update-50 | 8137 | 0 | 8075 |
| bulk | 1000 | after-update-55 | 8142 | 0 | 8080 |
| bulk | 1000 | after-update-60 | 8147 | 0 | 8085 |
| bulk | 1000 | after-remove | 145 | 0 | 83 |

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
| query | 100 | after-update-15 | 1063 | 121 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-20 | 1063 | 121 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-remove | 657 | 121 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | before-listen | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-initial-unsettled | 5188 | 121 | 2004 java.lang.String; 553 java.lang.Class; 500 com.google.firebase.firestore.QueryDocumentSnapshot; 500 com.google.firebase.firestore.DocumentChange; 424 java.util.HashMap; 424 java.util.HashMap$KeySet |
| query | 500 | after-initial | 2651 | 121 | 2004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-5 | 2655 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-10 | 2655 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-15 | 2655 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-20 | 2655 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-remove | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | before-listen | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-initial-unsettled | 8852 | 121 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 608 java.util.HashMap; 608 java.util.HashMap$KeySet; 553 java.lang.Class |
| query | 1000 | after-initial | 4651 | 121 | 4004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-5 | 4655 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-10 | 4655 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-15 | 4655 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-20 | 4655 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-remove | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | before-listen | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-initial-unsettled | 686 | 123 | 554 java.lang.Class; 22 java.lang.Long; 8 java.lang.String; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 5 com.google.firebase.Timestamp |
| document | 1 | after-initial | 656 | 123 | 554 java.lang.Class; 21 java.lang.Long; 8 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-12 | 660 | 123 | 554 java.lang.Class; 21 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-24 | 664 | 123 | 554 java.lang.Class; 25 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-36 | 676 | 123 | 554 java.lang.Class; 37 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-48 | 688 | 123 | 554 java.lang.Class; 49 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-remove | 680 | 123 | 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | before-listen | 680 | 123 | 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-initial-unsettled | 8825 | 123 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 554 java.lang.Class |
| bulk | 1000 | after-initial | 4682 | 123 | 4004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-5 | 5682 | 123 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-10 | 5682 | 123 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-15 | 5682 | 123 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-20 | 5682 | 123 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-25 | 7682 | 123 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-30 | 7682 | 123 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-35 | 7682 | 123 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-40 | 7682 | 123 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-45 | 8682 | 123 | 8004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-50 | 8682 | 123 | 8004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-55 | 8687 | 123 | 8004 java.lang.String; 554 java.lang.Class; 56 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-60 | 8692 | 123 | 8004 java.lang.String; 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-remove | 690 | 123 | 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
