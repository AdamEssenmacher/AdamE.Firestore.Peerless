# iOS peered-changes summary

mode: peered-changes  
launchId: a4eb5262b80c4910b750fe14e71431b3  
traceRace: False  
project: demo-peerless  
emulator: 127.0.0.1:8181  
runtime: .NET 11.0.1  
nativeAot: True  
microsoftIos: 27.3.0.0  
firebase: 12.18.0  
shimCompiledAgainstFirebase: 12.18.0  
idiom: Phone  
device: iPhone iOS 27.2 Arm64 simulator=True model=iPhone17,3  
processors: 18  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
bulkUpdates: 20 per case; one commit changes 250 then 750 then 1000 of 1000 documents  
stopwatchFrequency: 1000000000  
gc: server=False latency=Interactive available=51539607552  
gcConfig: GCGen0MaxBudget=8388608 GCRegionSize=0 GCConserveMem=0 GCDGen0GrowthPercent=0 GCDGen0GrowthMinFactor=0 GCDGen0GrowthMaxFactor=0  
peerCounterCalibration: 100 new NSObject: live +100, created +100; then disposed: live -100, created +0  
peerCounterReregistration: stale entry re-wrapped: created +1, live +0  
verify: read back as written (11 documents, 465 values)  
verifyPeerless: identical (11 documents, 465 values)  
verifyChanges: same as a full conversion (4 snapshots; 6 added, 1 removed, 1 moved, 1 replaced)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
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

launchId: a4eb5262b80c4910b750fe14e71431b3  
commit: 3b0e2a5de8b0859fd2af85e4baf3d0f20eccfe1e  
mode: peered-changes  
emulator: 127.0.0.1:8181  
simulator: iPhone17,3, iOS 27.2  
outcome: done  
build args: -m:1  
host load before: 16:55  up 6 days, 20:17, 1 user, load averages: 22.41 33.03 43.92  
host load after: 16:57  up 6 days, 20:19, 1 user, load averages: 19.23 28.17 40.77

Per callback, medians with [min–max]. Wall and CPU in ms; alloc in KiB. *Peers created* counts every NSObject
peer the runtime registered during the callback (the peer table's insertion count), whatever a GC collected
meanwhile. *Table peak* is the peer table's highest entry count sampled after each document, as an absolute
count: what an app holds. *Peak over settled* is that peak minus the count at the last settle point (forced GC,
finalizers and a main-queue turn), as Android's GREF figure is. Entries are native retains held, not live
managed peers: a GC can't remove one while a main-queue callback runs (a collected peer is unregistered by
NSObject_Disposer, which drains on the main queue), so only explicit disposal lowers them inside a callback.
*Update, after a settle* rows are the updates that come straight after a settle point; *update* rows are the
rest (as on Android: right after a settle the previous snapshot's peers are gone, so more are created).
*Bulk* rows are the opt-in phase in which one commit changes many documents of a 1,000-document query at once
(*update-250*: 250 of them), so the listener gets them in one snapshot. A bulk update straight after a settle
point is counted with the rest of its case here; `scripts/compare-ios.py` gives those rows of their own.

| phase | docs | kind | n | values | wall ms | main-queue CPU ms | GC pause ms | gen0 GCs | alloc KiB | peers created | table peak | peak over settled | write→callback ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 13.2 [13.2–13.2] | 9.2 [9.2–9.2] | 0.0 [0.0–0.0] | 0 | 2320 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 2.4 [1.4–2.5] | 2.4 [1.4–2.5] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 5 |
| query | 10 | initial | 1 | 440 | 9.6 [9.6–9.6] | 9.6 [9.6–9.6] | 0.0 [0.0–0.0] | 0 | 2280 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 2.4 [1.6–2.7] | 2.4 [1.6–2.7] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [82.0–82.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] | 5 |
| query | 10 | update | 16 | 440 | 1.3 [0.9–1.8] | 1.3 [0.9–1.8] | 0.0 [0.0–0.0] | 0 | 212 | 50.0 [49.0–53.0] | 191.5 [125.0–258.0] | 186.5 [120.0–253.0] | 3 |
| query | 100 | initial | 1 | 4400 | 95.8 [95.8–95.8] | 95.7 [95.7–95.7] | 2.3 [2.3–2.3] | 2 | 21330 | 4880.0 [4880.0–4880.0] | 3990.0 [3990.0–3990.0] | 3985.0 [3985.0–3985.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 1.4 [1.4–1.6] | 1.4 [1.4–1.6] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 8 |
| query | 100 | update | 16 | 4400 | 0.9 [0.9–1.4] | 0.9 [0.9–1.4] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 193.0 [125.0–258.0] | 188.0 [120.0–253.0] | 6 |
| query | 500 | initial | 1 | 22000 | 410.5 [410.5–410.5] | 410.5 [410.5–410.5] | 16.3 [16.3–16.3] | 12 | 107009 | 24286.0 [24286.0–24286.0] | 19533.0 [19533.0–19533.0] | 19528.0 [19528.0–19528.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 1.5 [1.5–3.1] | 1.5 [1.5–1.7] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 25 |
| query | 500 | update | 16 | 22000 | 0.9 [0.9–1.5] | 0.9 [0.9–1.4] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 193.0 [125.0–258.0] | 188.0 [120.0–253.0] | 22 |
| query | 1000 | initial | 1 | 44000 | 876.6 [876.6–876.6] | 867.5 [867.5–867.5] | 47.2 [47.2–47.2] | 26 | 212768 | 48574.0 [48574.0–48574.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1.6 [1.5–1.6] | 1.6 [1.5–1.6] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 52 |
| query | 1000 | update | 16 | 44000 | 1.0 [0.9–1.0] | 1.0 [0.9–1.0] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 193.0 [125.0–258.0] | 188.0 [120.0–253.0] | 44 |
| document | 1 | initial | 1 | 44 | 2.0 [2.0–2.0] | 2.0 [2.0–2.0] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.5 [1.4–2.7] | 1.5 [1.4–2.7] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 4 |
| document | 1 | update | 45 | 44 | 0.7 [0.6–1.2] | 0.7 [0.6–1.2] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 3 |
| bulk | 1000 | initial | 1 | 44000 | 900.0 [900.0–900.0] | 887.3 [887.3–887.3] | 47.3 [47.3–47.3] | 28 | 208340 | 48592.0 [48592.0–48592.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 220.0 [211.8–238.5] | 218.0 [210.0–231.4] | 12.5 [8.9–14.7] | 7 | 51207 | 12034.5 [11983.0–12095.0] | 10602.0 [9794.0–11400.0] | 10597.0 [9789.0–11395.0] | 279 |
| bulk | 1000 | update-750 | 20 | 44000 | 641.7 [606.3–673.3] | 626.9 [606.2–664.2] | 41.5 [24.7–46.7] | 22 | 156275 | 36387.0 [36313.0–36447.0] | 30124.5 [29213.0–30518.0] | 30119.5 [29208.0–30513.0] | 708 |
| bulk | 1000 | update-1000 | 20 | 44000 | 848.6 [816.8–910.8] | 833.9 [812.5–890.1] | 52.7 [36.4–65.2] | 29 | 208426 | 48579.5 [48487.0–48641.0] | 40321.0 [38914.0–40972.0] | 40316.0 [38909.0–40967.0] | 928 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 803 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 5 | 5 | 969 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-1 | 5 | 5 | 892 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-2 | 5 | 5 | 884 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-3 | 5 | 5 | 892 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-remove | 5 | 5 | 926 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 811 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 5 | 5 | 937 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-5 | 5 | 5 | 891 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-10 | 5 | 5 | 883 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-15 | 5 | 5 | 922 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-20 | 5 | 5 | 881 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-remove | 5 | 5 | 883 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 946 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 5 | 5 | 2304 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-5 | 5 | 5 | 2007 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-10 | 5 | 5 | 2007 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-15 | 5 | 5 | 2012 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-20 | 5 | 5 | 1999 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-remove | 5 | 5 | 2025 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 1174 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 5 | 5 | 7855 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-5 | 5 | 5 | 7703 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-10 | 5 | 5 | 7727 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-15 | 5 | 5 | 7760 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-20 | 5 | 5 | 7788 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-remove | 5 | 5 | 7824 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 2936 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 5 | 5 | 15385 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-5 | 5 | 5 | 15043 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-10 | 5 | 5 | 15062 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-15 | 5 | 5 | 15098 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-20 | 5 | 5 | 15110 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-remove | 5 | 5 | 15120 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 4719 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 4729 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 4729 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 4737 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 4737 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 4729 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 4714 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | before-listen | 5 | 5 | 5063 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-initial | 5 | 5 | 15350 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-5 | 5 | 5 | 15757 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-10 | 5 | 5 | 15759 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-15 | 5 | 5 | 15761 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-20 | 5 | 5 | 15761 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-25 | 5 | 5 | 16964 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-30 | 5 | 5 | 16987 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-35 | 5 | 5 | 16984 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-40 | 5 | 5 | 16984 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-45 | 5 | 5 | 15564 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-50 | 5 | 5 | 15598 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-55 | 5 | 5 | 16870 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-update-60 | 5 | 5 | 16870 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-remove | 5 | 5 | 16888 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
