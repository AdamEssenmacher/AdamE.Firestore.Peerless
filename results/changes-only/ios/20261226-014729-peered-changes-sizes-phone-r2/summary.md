# iOS peered-changes summary

mode: peered-changes  
launchId: c53ee9d8742b41859c9a339ca3b34051  
traceRace: False  
project: demo-peerless  
emulator: 192.168.0.102:8281  
runtime: .NET 11.0.1  
nativeAot: True  
microsoftIos: 27.3.0.0  
firebase: 12.18.0  
shimCompiledAgainstFirebase: 12.18.0  
idiom: Phone  
device: iPhone iOS 27.2.1 Arm64 simulator=False model=device  
processors: 6  
sizes: 1000,5000,10000  
updatesPerSize: 20  
singleUpdates: 50  
stopwatchFrequency: 1000000000  
gc: server=False latency=Interactive available=3100983296  
gcConfig: GCGen0MaxBudget=6291456 GCRegionSize=0 GCConserveMem=0 GCDGen0GrowthPercent=0 GCDGen0GrowthMinFactor=0 GCDGen0GrowthMaxFactor=0  
peerCounterCalibration: 100 new NSObject: live +100, created +100; then disposed: live -100, created +0  
peerCounterReregistration: stale entry re-wrapped: created +1, live +0  
verify: read back as written (11 documents, 465 values)  
verifyPeerless: identical (11 documents, 465 values)  
verifyChanges: same as a full conversion (4 snapshots; 6 added, 1 removed, 1 moved, 1 replaced)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
queryFrames: warmup-10: binding  
queryFrames: query-1000: binding  
queryFrames: query-5000: binding  
queryFrames: query-10000: binding  
outcome: completed

launchId: c53ee9d8742b41859c9a339ca3b34051  
commit: ec769abc28f28e00523412be1c3e9e40b20abac6  
mode: peered-changes  
emulator: 192.168.0.102:8281  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: none  
host load before:  1:47  up 7 days,  5:09, 1 user, load averages: 43.29 63.58 66.66  
host load after:  1:49  up 7 days,  5:10, 1 user, load averages: 13.50 46.96 59.79

Per callback, medians with [min–max]. Wall and CPU in ms; alloc in KiB. *Peers created* counts every NSObject
peer the runtime registered during the callback (the peer table's insertion count), whatever a GC collected
meanwhile. *Table peak* is the peer table's highest entry count sampled after each document, as an absolute
count: what an app holds. *Peak over settled* is that peak minus the count at the last settle point (forced GC,
finalizers and a main-queue turn), as Android's GREF figure is. Entries are native retains held, not live
managed peers: a GC can't remove one while a main-queue callback runs (a collected peer is unregistered by
NSObject_Disposer, which drains on the main queue), so only explicit disposal lowers them inside a callback.
*Update, after a settle* rows are the updates that come straight after a settle point; *update* rows are the
rest (as on Android: right after a settle the previous snapshot's peers are gone, so more are created).

| phase | docs | kind | n | values | wall ms | main-queue CPU ms | GC pause ms | gen0 GCs | alloc KiB | peers created | table peak | peak over settled | write→callback ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 48.2 [48.2–48.2] | 48.2 [48.2–48.2] | 0.0 [0.0–0.0] | 0 | 2280 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 12.9 [12.0–13.2] | 12.9 [12.0–13.1] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 39 |
| query | 1000 | initial | 1 | 44000 | 1525.3 [1525.3–1525.3] | 1522.9 [1522.9–1522.9] | 67.2 [67.2–67.2] | 47 | 218394 | 48979.0 [48979.0–48979.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 2.7 [2.6–2.7] | 2.7 [2.6–2.7] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 134 |
| query | 1000 | update | 16 | 44000 | 1.7 [1.6–1.8] | 1.7 [1.6–1.8] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 194.0 [126.0–259.0] | 188.0 [120.0–253.0] | 91 |
| query | 5000 | initial | 1 | 220000 | 7758.2 [7758.2–7758.2] | 7723.2 [7723.2–7723.2] | 397.7 [397.7–397.7] | 216 | 1076696 | 243895.0 [243895.0–243895.0] | 189222.0 [189222.0–189222.0] | 189217.0 [189217.0–189217.0] |  |
| query | 5000 | update, after a settle | 4 | 220000 | 2.7 [2.7–2.7] | 2.7 [2.7–2.7] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 411 |
| query | 5000 | update | 16 | 220000 | 2.3 [1.7–2.7] | 2.3 [1.7–2.7] | 0.0 [0.0–0.0] | 0 | 322 | 66.5 [51.0–82.0] | 103.5 [80.0–127.0] | 97.5 [74.0–121.0] | 391 |
| query | 10000 | initial | 1 | 440000 | 16280.1 [16280.1–16280.1] | 16185.3 [16185.3–16185.3] | 923.6 [923.6–923.6] | 422 | 2140198 | 487763.0 [487763.0–487763.0] | 375369.0 [375369.0–375369.0] | 375364.0 [375364.0–375364.0] |  |
| query | 10000 | update, after a settle | 4 | 440000 | 2.8 [2.7–3.0] | 2.8 [2.7–3.0] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 783 |
| query | 10000 | update | 16 | 440000 | 2.9 [2.7–3.2] | 2.9 [2.7–3.2] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 644 |
| document | 1 | initial | 1 | 44 | 14.8 [14.8–14.8] | 14.8 [14.8–14.8] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 12.7 [11.4–15.0] | 12.7 [11.3–15.0] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 33 |
| document | 1 | update | 45 | 44 | 4.3 [3.8–5.6] | 4.2 [3.7–5.6] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 14 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 943 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 6 | 6 | 920 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-1 | 6 | 6 | 844 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-2 | 6 | 6 | 844 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-3 | 6 | 6 | 892 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-remove | 5 | 5 | 907 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 1160 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 6 | 6 | 15094 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-5 | 6 | 6 | 14764 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-10 | 6 | 6 | 14781 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-15 | 6 | 6 | 14809 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-20 | 6 | 6 | 14822 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-remove | 5 | 5 | 14850 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 5000 | before-listen | 5 | 5 | 4846 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 5000 | after-initial | 6 | 6 | 69237 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 5000 | after-update-5 | 6 | 6 | 69284 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 5000 | after-update-10 | 6 | 6 | 69721 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 5000 | after-update-15 | 6 | 6 | 70151 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 5000 | after-update-20 | 6 | 6 | 70597 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 5000 | after-remove | 5 | 5 | 70607 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10000 | before-listen | 5 | 5 | 17862 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10000 | after-initial | 6 | 6 | 137926 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10000 | after-update-5 | 6 | 6 | 140661 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10000 | after-update-10 | 6 | 6 | 144158 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10000 | after-update-15 | 6 | 6 | 147638 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10000 | after-update-20 | 6 | 6 | 151143 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10000 | after-remove | 5 | 5 | 151153 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 33752 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 33778 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 33802 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 33794 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 33794 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 33797 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 33782 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
