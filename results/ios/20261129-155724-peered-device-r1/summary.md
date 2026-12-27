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
host load before: 15:58  up 1 day,  6:01, 1 user, load averages: 285.88 270.05 207.12  
host load after: 16:00  up 1 day,  6:03, 1 user, load averages: 155.83 225.07 196.57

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
| warmup | 10 | initial | 1 | 440 | 47.0 [47.0–47.0] | 47.0 [47.0–47.0] | 0.0 [0.0–0.0] | 0 | 2252 | 510.0 [510.0–510.0] | 437.0 [437.0–437.0] | 432.0 [432.0–432.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 47.8 [44.8–48.2] | 47.7 [44.8–48.2] | 0.0 [0.0–0.0] | 0 | 2261 | 512.0 [511.0–513.0] | 438.0 [437.0–439.0] | 433.0 [432.0–434.0] | 67 |
| query | 10 | initial | 1 | 440 | 45.6 [45.6–45.6] | 45.5 [45.5–45.5] | 0.0 [0.0–0.0] | 0 | 2252 | 510.0 [510.0–510.0] | 437.0 [437.0–437.0] | 432.0 [432.0–432.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 46.5 [43.3–47.9] | 46.4 [43.3–47.9] | 0.0 [0.0–0.0] | 0 | 2308 | 517.5 [511.0–519.0] | 443.5 [437.0–445.0] | 438.5 [432.0–440.0] | 73 |
| query | 10 | update | 16 | 440 | 18.6 [12.5–22.7] | 18.3 [12.5–22.7] | 0.4 [0.0–1.9] | 0 | 1887 | 440.5 [395.0–519.0] | 913.0 [747.0–1079.0] | 908.0 [742.0–1074.0] | 33 |
| query | 100 | initial | 1 | 4400 | 171.9 [171.9–171.9] | 171.9 [171.9–171.9] | 5.2 [5.2–5.2] | 5 | 21330 | 4842.0 [4842.0–4842.0] | 3890.0 [3890.0–3890.0] | 3885.0 [3885.0–3885.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 175.4 [174.3–177.1] | 175.3 [174.3–177.1] | 4.3 [4.2–5.5] | 4 | 20952 | 4832.0 [4827.0–4854.0] | 3897.5 [3890.0–3905.0] | 3892.5 [3885.0–3900.0] | 220 |
| query | 100 | update | 16 | 4400 | 149.3 [146.8–151.0] | 149.3 [146.8–151.0] | 7.8 [5.7–9.5] | 5 | 20768 | 4805.5 [4783.0–4829.0] | 4453.0 [4078.0–4730.0] | 4448.0 [4073.0–4725.0] | 169 |
| query | 500 | initial | 1 | 22000 | 741.9 [741.9–741.9] | 741.5 [741.5–741.5] | 31.5 [31.5–31.5] | 24 | 106327 | 24028.0 [24028.0–24028.0] | 19033.0 [19033.0–19033.0] | 19028.0 [19028.0–19028.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 742.7 [741.8–747.9] | 740.6 [739.8–745.8] | 31.3 [30.8–34.3] | 22 | 102898 | 23993.0 [23940.0–24051.0] | 19040.5 [19033.0–19048.0] | 19035.5 [19028.0–19043.0] | 834 |
| query | 500 | update | 16 | 22000 | 750.4 [740.8–760.3] | 745.4 [740.8–753.9] | 43.6 [36.5–50.0] | 24 | 103818 | 23972.0 [23938.0–24027.0] | 19976.0 [19545.0–20867.0] | 19971.0 [19540.0–20862.0] | 809 |
| query | 1000 | initial | 1 | 44000 | 1480.8 [1480.8–1480.8] | 1477.8 [1477.8–1477.8] | 72.5 [72.5–72.5] | 43 | 207922 | 47861.0 [47861.0–47861.0] | 37916.0 [37916.0–37916.0] | 37911.0 [37911.0–37911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1484.1 [1480.2–1485.6] | 1479.0 [1474.2–1480.1] | 69.8 [68.8–71.4] | 42 | 207454 | 47914.0 [47757.0–47957.0] | 37923.0 [37916.0–37930.0] | 37918.0 [37911.0–37925.0] | 1629 |
| query | 1000 | update | 16 | 44000 | 1507.0 [1482.1–1547.3] | 1494.1 [1482.1–1534.6] | 85.8 [79.5–98.3] | 43 | 206832 | 47862.5 [47672.0–47966.0] | 39332.5 [38923.0–40353.0] | 39327.5 [38918.0–40348.0] | 1615 |
| document | 1 | initial | 1 | 44 | 15.1 [15.1–15.1] | 15.1 [15.1–15.1] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 15.0 [14.4–15.9] | 15.0 [14.4–15.9] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 36 |
| document | 1 | update | 45 | 44 | 4.6 [3.7–9.0] | 4.6 [3.7–8.9] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 18 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 691 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 5 | 5 | 811 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-1 | 5 | 5 | 750 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-2 | 5 | 5 | 758 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-3 | 5 | 5 | 750 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-remove | 5 | 5 | 760 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 657 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 5 | 5 | 811 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-5 | 5 | 5 | 1006 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-10 | 5 | 5 | 978 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-15 | 5 | 5 | 986 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-20 | 5 | 5 | 994 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-remove | 5 | 5 | 817 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 903 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 5 | 5 | 2232 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-5 | 5 | 5 | 2550 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-10 | 5 | 5 | 2424 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-15 | 5 | 5 | 2416 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-20 | 5 | 5 | 2416 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-remove | 5 | 5 | 2443 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 1619 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 5 | 5 | 7866 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-5 | 5 | 5 | 8433 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-10 | 5 | 5 | 8434 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-15 | 5 | 5 | 8418 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-20 | 5 | 5 | 8425 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-remove | 5 | 5 | 8459 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 3682 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 5 | 5 | 16555 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-5 | 5 | 5 | 16453 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-10 | 5 | 5 | 16447 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-15 | 5 | 5 | 16430 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-20 | 5 | 5 | 16430 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-remove | 5 | 5 | 16433 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 6131 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 6154 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 6171 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 6179 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 6179 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 6171 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 6156 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
