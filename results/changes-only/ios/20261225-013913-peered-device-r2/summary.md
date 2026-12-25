# iOS peered summary

mode: peered  
launchId: fb5793b9c6e845dd86d08b2a32b4633c  
traceRace: False  
project: demo-peerless  
emulator: 192.168.0.171:8181  
runtime: .NET 11.0.1  
nativeAot: True  
microsoftIos: 27.3.0.0  
firebase: 12.18.0  
shimCompiledAgainstFirebase: 12.18.0  
idiom: Phone  
device: iPhone iOS 27.2.1 Arm64 simulator=False model=device  
processors: 6  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
stopwatchFrequency: 1000000000  
gc: server=False latency=Interactive available=3100983296  
gcConfig: GCGen0MaxBudget=6291456 GCRegionSize=0 GCConserveMem=0 GCDGen0GrowthPercent=0 GCDGen0GrowthMinFactor=0 GCDGen0GrowthMaxFactor=0  
peerCounterCalibration: 100 new NSObject: live +100, created +100; then disposed: live -100, created +0  
peerCounterReregistration: stale entry re-wrapped: created +1, live +0  
verify: read back as written (11 documents, 465 values)  
verifyPeerless: identical (11 documents, 465 values)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
outcome: completed

launchId: fb5793b9c6e845dd86d08b2a32b4633c  
commit: 2aa34355ce5db489cf8fd0ae55325cb99aee53bb  
mode: peered  
emulator: 192.168.0.171:8181  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: -m:1  
host load before:  1:39  up 6 days, 5 hrs, 2 users, load averages: 23.58 48.06 49.19  
host load after:  1:41  up 6 days,  5:02, 2 users, load averages: 12.48 36.68 44.59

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
| warmup | 10 | initial | 1 | 440 | 48.4 [48.4–48.4] | 48.4 [48.4–48.4] | 0.0 [0.0–0.0] | 0 | 2252 | 510.0 [510.0–510.0] | 437.0 [437.0–437.0] | 432.0 [432.0–432.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 46.8 [45.1–48.3] | 46.6 [45.0–48.1] | 0.0 [0.0–0.0] | 0 | 2261 | 512.0 [511.0–513.0] | 438.0 [437.0–439.0] | 433.0 [432.0–434.0] | 95 |
| query | 10 | initial | 1 | 440 | 47.3 [47.3–47.3] | 47.2 [47.2–47.2] | 0.0 [0.0–0.0] | 0 | 2252 | 510.0 [510.0–510.0] | 437.0 [437.0–437.0] | 432.0 [432.0–432.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 47.2 [45.9–47.7] | 47.1 [45.8–47.7] | 0.0 [0.0–0.0] | 0 | 2308 | 517.5 [511.0–519.0] | 443.5 [437.0–445.0] | 438.5 [432.0–440.0] | 74 |
| query | 10 | update | 16 | 440 | 18.4 [13.2–22.3] | 18.4 [13.2–22.3] | 0.4 [0.0–1.2] | 0 | 1887 | 440.5 [395.0–519.0] | 914.5 [750.0–1079.0] | 909.5 [745.0–1074.0] | 31 |
| query | 100 | initial | 1 | 4400 | 172.8 [172.8–172.8] | 172.8 [172.8–172.8] | 5.2 [5.2–5.2] | 5 | 21330 | 4842.0 [4842.0–4842.0] | 3890.0 [3890.0–3890.0] | 3885.0 [3885.0–3885.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 176.2 [174.3–177.5] | 176.2 [174.3–177.5] | 5.0 [4.3–5.7] | 4 | 21139 | 4847.0 [4822.0–4860.0] | 3897.5 [3890.0–3905.0] | 3892.5 [3885.0–3900.0] | 227 |
| query | 100 | update | 16 | 4400 | 150.1 [148.0–152.0] | 150.1 [148.0–152.0] | 7.5 [5.6–9.4] | 5 | 20683 | 4813.5 [4796.0–4832.0] | 4254.5 [4063.0–4713.0] | 4249.5 [4058.0–4708.0] | 168 |
| query | 500 | initial | 1 | 22000 | 748.8 [748.8–748.8] | 748.8 [748.8–748.8] | 31.3 [31.3–31.3] | 24 | 106385 | 24044.0 [24044.0–24044.0] | 19033.0 [19033.0–19033.0] | 19028.0 [19028.0–19028.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 752.4 [748.3–760.2] | 750.2 [746.5–758.1] | 32.5 [31.0–34.8] | 22 | 102836 | 23998.0 [23945.0–24028.0] | 19040.5 [19033.0–19048.0] | 19035.5 [19028.0–19043.0] | 844 |
| query | 500 | update | 16 | 22000 | 757.2 [747.1–769.6] | 752.8 [747.1–761.3] | 43.3 [35.8–49.6] | 23 | 103688 | 23965.5 [23924.0–23993.0] | 20040.0 [19550.0–20763.0] | 20035.0 [19545.0–20758.0] | 817 |
| query | 1000 | initial | 1 | 44000 | 1490.6 [1490.6–1490.6] | 1490.5 [1490.5–1490.5] | 72.1 [72.1–72.1] | 42 | 207717 | 47822.0 [47822.0–47822.0] | 37916.0 [37916.0–37916.0] | 37911.0 [37911.0–37911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1495.6 [1494.6–1501.1] | 1490.3 [1489.0–1496.1] | 69.9 [69.2–70.7] | 42 | 207410 | 47938.0 [47867.0–47953.0] | 37923.0 [37916.0–37930.0] | 37918.0 [37911.0–37925.0] | 1625 |
| query | 1000 | update | 16 | 44000 | 1517.3 [1496.8–1531.2] | 1506.7 [1496.8–1518.5] | 85.6 [78.1–99.2] | 43 | 206824 | 47896.0 [47758.0–47979.0] | 39251.5 [38923.0–40698.0] | 39246.5 [38918.0–40693.0] | 1621 |
| document | 1 | initial | 1 | 44 | 14.7 [14.7–14.7] | 14.7 [14.7–14.7] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 14.8 [14.1–15.8] | 14.7 [14.0–15.8] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 37 |
| document | 1 | update | 45 | 44 | 4.2 [3.7–5.7] | 4.2 [3.7–5.7] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 15 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 688 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 5 | 5 | 792 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-1 | 5 | 5 | 755 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-2 | 5 | 5 | 755 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-3 | 5 | 5 | 755 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-remove | 5 | 5 | 758 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 639 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 5 | 5 | 792 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-5 | 5 | 5 | 1003 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-10 | 5 | 5 | 984 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-15 | 5 | 5 | 992 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-20 | 5 | 5 | 993 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-remove | 5 | 5 | 808 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 895 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 5 | 5 | 2239 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-5 | 5 | 5 | 2450 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-10 | 5 | 5 | 2423 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-15 | 5 | 5 | 2431 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-20 | 5 | 5 | 2422 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-remove | 5 | 5 | 2424 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 1631 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 5 | 5 | 7864 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-5 | 5 | 5 | 8445 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-10 | 5 | 5 | 8454 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-15 | 5 | 5 | 8429 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-20 | 5 | 5 | 8437 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-remove | 5 | 5 | 8463 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 3670 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 5 | 5 | 16540 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-5 | 5 | 5 | 16466 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-10 | 5 | 5 | 16443 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-15 | 5 | 5 | 16442 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-20 | 5 | 5 | 16436 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-remove | 5 | 5 | 16439 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 6136 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 6151 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 6183 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 6178 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 6178 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 6179 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 6155 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
