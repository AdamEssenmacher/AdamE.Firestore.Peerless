# iOS peered-changes summary

mode: peered-changes  
launchId: e2c635ad5f8b423a871b2e6e774f629c  
traceRace: False  
project: demo-peerless  
emulator: 127.0.0.1:8181  
runtime: .NET 11.0.1  
nativeAot: True  
microsoftIos: 27.3.0.0  
firebase: 12.18.0  
shimCompiledAgainstFirebase: 12.18.0  
idiom: Phone  
device: iPhone iOS 27.2 Arm64 simulator=True model=iPhone12,1  
processors: 18  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
stopwatchFrequency: 1000000000  
gc: server=False latency=Interactive available=51539607552  
gcConfig: GCGen0MaxBudget=8388608 GCRegionSize=0 GCConserveMem=0 GCDGen0GrowthPercent=0 GCDGen0GrowthMinFactor=0 GCDGen0GrowthMaxFactor=0  
peerCounterCalibration: 100 new NSObject: live +100, created +100; then disposed: live -100, created +0  
peerCounterReregistration: stale entry re-wrapped: created +1, live +0  
verify: read back as written (11 documents, 465 values)  
verifyPeerless: identical (11 documents, 465 values)  
verifyChanges: same as a full conversion (4 snapshots; 6 added, 1 removed, 1 moved, 1 replaced)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
outcome: completed

launchId: e2c635ad5f8b423a871b2e6e774f629c  
commit: 2aa34355ce5db489cf8fd0ae55325cb99aee53bb  
mode: peered-changes  
emulator: 127.0.0.1:8181  
simulator: iPhone12,1, iOS 27.2  
outcome: done  
build args: -m:1  
host load before:  1:16  up 6 days,  4:38, 2 users, load averages: 72.15 54.75 47.76  
host load after:  1:17  up 6 days,  4:39, 2 users, load averages: 55.74 53.40 47.72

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
| warmup | 10 | initial | 1 | 440 | 12.9 [12.9–12.9] | 9.5 [9.5–9.5] | 0.0 [0.0–0.0] | 0 | 2320 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.5 [1.5–1.6] | 1.5 [1.5–1.6] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 5 |
| query | 10 | initial | 1 | 440 | 8.8 [8.8–8.8] | 8.8 [8.8–8.8] | 0.0 [0.0–0.0] | 0 | 2280 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.5 [1.4–1.5] | 1.5 [1.4–1.5] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [82.0–82.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] | 5 |
| query | 10 | update | 16 | 440 | 0.9 [0.8–1.0] | 0.9 [0.8–1.0] | 0.0 [0.0–0.0] | 0 | 212 | 50.0 [49.0–53.0] | 191.5 [125.0–258.0] | 186.5 [120.0–253.0] | 3 |
| query | 100 | initial | 1 | 4400 | 85.8 [85.8–85.8] | 85.7 [85.7–85.7] | 2.5 [2.5–2.5] | 2 | 21409 | 4896.0 [4896.0–4896.0] | 3990.0 [3990.0–3990.0] | 3985.0 [3985.0–3985.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 1.5 [1.4–1.5] | 1.5 [1.4–1.5] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 12 |
| query | 100 | update | 16 | 4400 | 0.9 [0.9–1.0] | 0.9 [0.9–1.0] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 193.0 [125.0–258.0] | 188.0 [120.0–253.0] | 8 |
| query | 500 | initial | 1 | 22000 | 418.3 [418.3–418.3] | 418.0 [418.0–418.0] | 17.7 [17.7–17.7] | 12 | 106998 | 24280.0 [24280.0–24280.0] | 19533.0 [19533.0–19533.0] | 19528.0 [19528.0–19528.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 1.5 [1.5–1.6] | 1.5 [1.5–1.6] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 28 |
| query | 500 | update | 16 | 22000 | 1.0 [0.9–1.3] | 1.0 [0.9–1.3] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 193.0 [125.0–258.0] | 188.0 [120.0–253.0] | 28 |
| query | 1000 | initial | 1 | 44000 | 867.5 [867.5–867.5] | 860.2 [860.2–860.2] | 50.0 [50.0–50.0] | 25 | 212412 | 48523.0 [48523.0–48523.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1.5 [1.5–25.9] | 1.5 [1.5–2.5] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 126 |
| query | 1000 | update | 16 | 44000 | 1.0 [0.9–12.1] | 1.0 [0.9–1.4] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 193.0 [125.0–258.0] | 188.0 [120.0–253.0] | 67 |
| document | 1 | initial | 1 | 44 | 1.4 [1.4–1.4] | 1.4 [1.4–1.4] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.9 [1.3–2.1] | 1.9 [1.3–2.1] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 5 |
| document | 1 | update | 45 | 44 | 0.7 [0.6–1.1] | 0.7 [0.6–1.1] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 2 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 886 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 5 | 5 | 961 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-1 | 5 | 5 | 867 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-2 | 5 | 5 | 859 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-3 | 5 | 5 | 859 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-remove | 5 | 5 | 869 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 794 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 5 | 5 | 934 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-5 | 5 | 5 | 875 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-10 | 5 | 5 | 877 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-15 | 5 | 5 | 917 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-20 | 5 | 5 | 876 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-remove | 5 | 5 | 878 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 949 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 5 | 5 | 2295 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-5 | 5 | 5 | 1992 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-10 | 5 | 5 | 1990 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-15 | 5 | 5 | 1995 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-20 | 5 | 5 | 1990 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-remove | 5 | 5 | 1992 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 1180 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 5 | 5 | 7805 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-5 | 5 | 5 | 7661 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-10 | 5 | 5 | 7685 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-15 | 5 | 5 | 7713 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-20 | 5 | 5 | 7726 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-remove | 5 | 5 | 7730 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 2878 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 5 | 5 | 15375 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-5 | 5 | 5 | 15044 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-10 | 5 | 5 | 15068 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-15 | 5 | 5 | 15079 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-20 | 5 | 5 | 15099 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-remove | 5 | 5 | 15102 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 4685 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 4696 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 4719 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 4719 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 4719 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 4719 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 4704 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
