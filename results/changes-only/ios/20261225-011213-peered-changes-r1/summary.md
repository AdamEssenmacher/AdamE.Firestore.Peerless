# iOS peered-changes summary

mode: peered-changes  
launchId: 0287459bfb42418d8836a314b3d393ac  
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

launchId: 0287459bfb42418d8836a314b3d393ac  
commit: 2aa34355ce5db489cf8fd0ae55325cb99aee53bb  
mode: peered-changes  
emulator: 127.0.0.1:8181  
simulator: iPhone12,1, iOS 27.2  
outcome: done  
build args: -m:1  
host load before:  1:12  up 6 days,  4:34, 2 users, load averages: 50.98 32.94 39.81  
host load after:  1:13  up 6 days,  4:35, 2 users, load averages: 65.77 40.11 42.00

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
| warmup | 10 | initial | 1 | 440 | 14.1 [14.1–14.1] | 10.1 [10.1–10.1] | 0.0 [0.0–0.0] | 0 | 2320 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.4 [1.4–1.4] | 1.4 [1.4–1.4] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 15 |
| query | 10 | initial | 1 | 440 | 9.0 [9.0–9.0] | 9.0 [9.0–9.0] | 0.0 [0.0–0.0] | 0 | 2280 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.5 [1.4–104.9] | 1.5 [1.4–5.2] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [82.0–82.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] | 12 |
| query | 10 | update | 16 | 440 | 0.9 [0.9–1.1] | 0.9 [0.9–1.1] | 0.0 [0.0–0.0] | 0 | 212 | 50.0 [49.0–53.0] | 191.5 [125.0–258.0] | 186.5 [120.0–253.0] | 4 |
| query | 100 | initial | 1 | 4400 | 154.7 [154.7–154.7] | 85.8 [85.8–85.8] | 4.4 [4.4–4.4] | 2 | 21330 | 4880.0 [4880.0–4880.0] | 3990.0 [3990.0–3990.0] | 3985.0 [3985.0–3985.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 1.5 [1.4–1.9] | 1.5 [1.4–1.9] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 23 |
| query | 100 | update | 16 | 4400 | 1.0 [0.9–1.1] | 1.0 [0.9–1.1] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 193.0 [125.0–258.0] | 188.0 [120.0–253.0] | 10 |
| query | 500 | initial | 1 | 22000 | 420.1 [420.1–420.1] | 419.6 [419.6–419.6] | 19.8 [19.8–19.8] | 12 | 107029 | 24290.0 [24290.0–24290.0] | 19533.0 [19533.0–19533.0] | 19528.0 [19528.0–19528.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 1.5 [1.5–1.7] | 1.5 [1.5–1.7] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 35 |
| query | 500 | update | 16 | 22000 | 1.0 [0.9–1.0] | 1.0 [0.9–1.0] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 193.0 [125.0–258.0] | 188.0 [120.0–253.0] | 29 |
| query | 1000 | initial | 1 | 44000 | 870.0 [870.0–870.0] | 860.4 [860.4–860.4] | 62.7 [62.7–62.7] | 26 | 212701 | 48559.0 [48559.0–48559.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1.5 [1.5–1.6] | 1.5 [1.5–1.5] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 80.0 [79.0–80.0] | 75.0 [74.0–75.0] | 77 |
| query | 1000 | update | 16 | 44000 | 1.0 [0.9–1.1] | 1.0 [0.9–1.1] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 193.0 [125.0–258.0] | 188.0 [120.0–253.0] | 78 |
| document | 1 | initial | 1 | 44 | 1.6 [1.6–1.6] | 1.6 [1.6–1.6] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.6 [1.4–293.8] | 1.6 [1.4–6.9] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 12 |
| document | 1 | update | 45 | 44 | 0.7 [0.7–18.1] | 0.7 [0.7–1.5] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 4 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 795 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 5 | 5 | 965 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-1 | 5 | 5 | 871 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-2 | 5 | 5 | 865 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-3 | 5 | 5 | 881 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-remove | 5 | 5 | 900 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 790 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 5 | 5 | 932 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-5 | 5 | 5 | 874 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-10 | 5 | 5 | 887 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-15 | 5 | 5 | 916 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-20 | 5 | 5 | 876 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-remove | 5 | 5 | 886 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 964 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 5 | 5 | 2149 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-5 | 5 | 5 | 1981 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-10 | 5 | 5 | 1965 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-15 | 5 | 5 | 1970 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-20 | 5 | 5 | 1965 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-remove | 5 | 5 | 1967 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 1140 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 5 | 5 | 7841 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-5 | 5 | 5 | 7695 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-10 | 5 | 5 | 7715 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-15 | 5 | 5 | 7735 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-20 | 5 | 5 | 7756 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-remove | 5 | 5 | 7758 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 2923 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 5 | 5 | 16672 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-5 | 5 | 5 | 15002 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-10 | 5 | 5 | 15023 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-15 | 5 | 5 | 15051 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-20 | 5 | 5 | 15063 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-remove | 5 | 5 | 15066 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 4686 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 4705 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 4744 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 4728 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 4729 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 4730 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 4696 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
