# iOS peered summary

mode: peered  
project: demo-peerless  
emulator: 192.168.0.76:8181  
runtime: .NET 11.0.0  
nativeAot: True  
microsoftIos: 27.2.0.0  
firebase: 12.18.0  
shimCompiledAgainstFirebase: 12.18.0  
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

outcome: done  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
emulator: 192.168.0.76:8181 (over Wi-Fi)  
build args: none  
host load before: 16:01  up 1 day,  6:04, 1 user, load averages: 73.81 184.24 183.47  
host load after: 16:03  up 1 day,  6:06, 1 user, load averages: 117.40 166.22 176.45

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
| warmup | 10 | initial | 1 | 440 | 47.7 [47.7–47.7] | 47.6 [47.6–47.6] | 0.0 [0.0–0.0] | 0 | 2252 | 510.0 [510.0–510.0] | 437.0 [437.0–437.0] | 432.0 [432.0–432.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 47.8 [45.9–48.9] | 47.8 [45.9–48.8] | 0.0 [0.0–0.0] | 0 | 2261 | 512.0 [511.0–513.0] | 438.0 [437.0–439.0] | 433.0 [432.0–434.0] | 74 |
| query | 10 | initial | 1 | 440 | 45.8 [45.8–45.8] | 45.7 [45.7–45.7] | 0.0 [0.0–0.0] | 0 | 2252 | 510.0 [510.0–510.0] | 437.0 [437.0–437.0] | 432.0 [432.0–432.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 46.0 [45.8–48.0] | 46.0 [45.8–47.9] | 0.0 [0.0–0.0] | 0 | 2308 | 517.5 [511.0–519.0] | 443.5 [437.0–445.0] | 438.5 [432.0–440.0] | 74 |
| query | 10 | update | 16 | 440 | 20.8 [13.1–28.0] | 20.8 [13.1–28.0] | 0.4 [0.0–1.5] | 0 | 1887 | 440.5 [395.0–519.0] | 914.5 [750.0–1079.0] | 909.5 [745.0–1074.0] | 38 |
| query | 100 | initial | 1 | 4400 | 172.3 [172.3–172.3] | 172.3 [172.3–172.3] | 5.2 [5.2–5.2] | 5 | 21418 | 4860.0 [4860.0–4860.0] | 3890.0 [3890.0–3890.0] | 3885.0 [3885.0–3885.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 176.2 [173.1–177.7] | 176.2 [173.1–177.7] | 4.3 [4.3–5.6] | 4 | 20947 | 4831.0 [4825.0–4854.0] | 3897.5 [3890.0–3905.0] | 3892.5 [3885.0–3900.0] | 235 |
| query | 100 | update | 16 | 4400 | 150.1 [147.2–151.9] | 150.1 [147.2–151.9] | 7.8 [5.9–9.5] | 5 | 20777 | 4813.0 [4778.0–4829.0] | 4438.5 [4078.0–4748.0] | 4433.5 [4073.0–4743.0] | 188 |
| query | 500 | initial | 1 | 22000 | 741.3 [741.3–741.3] | 741.3 [741.3–741.3] | 31.6 [31.6–31.6] | 24 | 106329 | 24034.0 [24034.0–24034.0] | 19033.0 [19033.0–19033.0] | 19028.0 [19028.0–19028.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 742.5 [741.3–742.8] | 740.4 [739.3–740.9] | 31.5 [31.3–31.8] | 22 | 102674 | 23978.5 [23966.0–23996.0] | 19040.5 [19033.0–19048.0] | 19035.5 [19028.0–19043.0] | 846 |
| query | 500 | update | 16 | 22000 | 751.2 [741.0–758.9] | 745.0 [741.0–754.0] | 43.8 [37.5–47.8] | 24 | 103714 | 23954.0 [23922.0–24000.0] | 19844.5 [19545.0–20507.0] | 19839.5 [19540.0–20502.0] | 812 |
| query | 1000 | initial | 1 | 44000 | 1478.4 [1478.4–1478.4] | 1475.4 [1475.4–1475.4] | 72.8 [72.8–72.8] | 43 | 207550 | 47785.0 [47785.0–47785.0] | 37916.0 [37916.0–37916.0] | 37911.0 [37911.0–37911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1486.9 [1481.5–1491.7] | 1481.7 [1476.2–1486.8] | 70.8 [69.0–74.6] | 42 | 207241 | 47876.5 [47850.0–47964.0] | 37923.0 [37916.0–37930.0] | 37918.0 [37911.0–37925.0] | 1621 |
| query | 1000 | update | 16 | 44000 | 1502.7 [1483.7–1550.1] | 1490.9 [1483.7–1540.1] | 85.3 [78.4–100.2] | 42 | 206767 | 47850.5 [47772.0–47948.0] | 39269.5 [38923.0–40539.0] | 39264.5 [38918.0–40534.0] | 1627 |
| document | 1 | initial | 1 | 44 | 16.0 [16.0–16.0] | 16.0 [16.0–16.0] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 15.2 [13.8–16.1] | 15.2 [13.7–16.1] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 62 |
| document | 1 | update | 45 | 44 | 5.4 [4.0–10.6] | 5.3 [4.0–10.5] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 23 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 709 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 5 | 5 | 805 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-1 | 5 | 5 | 753 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-2 | 5 | 5 | 769 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-3 | 5 | 5 | 777 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-remove | 5 | 5 | 819 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 660 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 5 | 5 | 807 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-5 | 5 | 5 | 813 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-10 | 5 | 5 | 977 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-15 | 5 | 5 | 1000 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-20 | 5 | 5 | 1001 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-remove | 5 | 5 | 834 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 903 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 5 | 5 | 2224 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-5 | 5 | 5 | 2557 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-10 | 5 | 5 | 2424 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-15 | 5 | 5 | 2432 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-20 | 5 | 5 | 2424 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-remove | 5 | 5 | 2450 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 1642 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 5 | 5 | 7867 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-5 | 5 | 5 | 8447 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-10 | 5 | 5 | 8439 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-15 | 5 | 5 | 8433 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-20 | 5 | 5 | 8431 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-remove | 5 | 5 | 8449 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 3681 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 5 | 5 | 16533 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-5 | 5 | 5 | 16458 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-10 | 5 | 5 | 16449 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-15 | 5 | 5 | 16433 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-20 | 5 | 5 | 16438 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-remove | 5 | 5 | 16450 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 6147 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 6146 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 6179 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 6179 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 6171 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 6180 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 6148 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
