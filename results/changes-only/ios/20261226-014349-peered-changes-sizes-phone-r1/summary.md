# iOS peered-changes summary

mode: peered-changes  
launchId: 7756813537314a32810e95758b3e9618  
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

launchId: 7756813537314a32810e95758b3e9618  
commit: ec769abc28f28e00523412be1c3e9e40b20abac6  
mode: peered-changes  
emulator: 192.168.0.102:8281  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: none  
host load before:  1:43  up 7 days,  5:05, 1 user, load averages: 16.57 59.42 65.16  
host load after:  1:45  up 7 days,  5:07, 1 user, load averages: 63.28 68.94 68.49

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
| warmup | 10 | initial | 1 | 440 | 46.0 [46.0–46.0] | 45.9 [45.9–45.9] | 0.0 [0.0–0.0] | 0 | 2280 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 12.2 [11.6–12.2] | 12.2 [11.6–12.2] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 39 |
| query | 1000 | initial | 1 | 44000 | 1520.9 [1520.9–1520.9] | 1518.8 [1518.8–1518.8] | 65.1 [65.1–65.1] | 47 | 218575 | 48917.0 [48917.0–48917.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 2.7 [2.6–2.7] | 2.7 [2.6–2.7] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 130 |
| query | 1000 | update | 16 | 44000 | 1.7 [1.6–1.7] | 1.7 [1.6–1.7] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 194.0 [126.0–259.0] | 188.0 [120.0–253.0] | 97 |
| query | 5000 | initial | 1 | 220000 | 7765.0 [7765.0–7765.0] | 7729.7 [7729.7–7729.7] | 398.6 [398.6–398.6] | 215 | 1077402 | 243974.0 [243974.0–243974.0] | 189222.0 [189222.0–189222.0] | 189217.0 [189217.0–189217.0] |  |
| query | 5000 | update, after a settle | 4 | 220000 | 2.7 [2.6–2.8] | 2.7 [2.6–2.8] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 449 |
| query | 5000 | update | 16 | 220000 | 2.2 [1.7–2.7] | 2.2 [1.7–2.7] | 0.0 [0.0–0.0] | 0 | 322 | 66.5 [51.0–82.0] | 103.5 [80.0–127.0] | 97.5 [74.0–121.0] | 456 |
| query | 10000 | initial | 1 | 440000 | 16266.7 [16266.7–16266.7] | 16175.0 [16175.0–16175.0] | 919.4 [919.4–919.4] | 424 | 2132657 | 487331.0 [487331.0–487331.0] | 375369.0 [375369.0–375369.0] | 375364.0 [375364.0–375364.0] |  |
| query | 10000 | update, after a settle | 4 | 440000 | 2.8 [2.7–3.2] | 2.8 [2.7–3.2] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 851 |
| query | 10000 | update | 16 | 440000 | 3.4 [2.7–4.0] | 3.4 [2.7–4.0] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 904 |
| document | 1 | initial | 1 | 44 | 13.0 [13.0–13.0] | 13.0 [13.0–13.0] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 7.2 [6.7–8.1] | 7.0 [6.7–8.1] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 20 |
| document | 1 | update | 45 | 44 | 3.8 [3.4–6.9] | 3.7 [3.4–6.8] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 17 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 935 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 6 | 6 | 913 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-1 | 6 | 6 | 860 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-2 | 6 | 6 | 852 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-3 | 6 | 6 | 900 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-remove | 5 | 5 | 918 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 1152 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 6 | 6 | 16365 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-5 | 6 | 6 | 14753 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-10 | 6 | 6 | 14758 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-15 | 6 | 6 | 14778 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-20 | 6 | 6 | 14814 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-remove | 5 | 5 | 14833 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 5000 | before-listen | 5 | 5 | 4804 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 5000 | after-initial | 6 | 6 | 69212 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 5000 | after-update-5 | 6 | 6 | 69282 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 5000 | after-update-10 | 6 | 6 | 69720 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 5000 | after-update-15 | 6 | 6 | 70173 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 5000 | after-update-20 | 6 | 6 | 70627 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 5000 | after-remove | 5 | 5 | 70629 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10000 | before-listen | 5 | 5 | 17872 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10000 | after-initial | 6 | 6 | 139473 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10000 | after-update-5 | 6 | 6 | 142199 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10000 | after-update-10 | 6 | 6 | 145704 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10000 | after-update-15 | 6 | 6 | 149177 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10000 | after-update-20 | 6 | 6 | 152673 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10000 | after-remove | 5 | 5 | 152683 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 35315 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 35326 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 35345 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 35337 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 35337 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 35353 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 35321 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
