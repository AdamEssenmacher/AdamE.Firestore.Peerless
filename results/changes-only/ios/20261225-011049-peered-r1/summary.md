# iOS peered summary

mode: peered  
launchId: 96993ec5b0464d4c985fca4e7e06a5bf  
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
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
outcome: completed

launchId: 96993ec5b0464d4c985fca4e7e06a5bf  
commit: 2aa34355ce5db489cf8fd0ae55325cb99aee53bb  
mode: peered  
emulator: 127.0.0.1:8181  
simulator: iPhone12,1, iOS 27.2  
outcome: done  
build args: -m:1  
host load before:  1:10  up 6 days,  4:32, 2 users, load averages: 29.94 27.42 39.13  
host load after:  1:12  up 6 days,  4:33, 2 users, load averages: 33.53 28.43 38.48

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
| warmup | 10 | initial | 1 | 440 | 8.3 [8.3–8.3] | 8.3 [8.3–8.3] | 0.0 [0.0–0.0] | 0 | 2252 | 510.0 [510.0–510.0] | 437.0 [437.0–437.0] | 432.0 [432.0–432.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 8.7 [7.9–10.3] | 8.7 [7.9–10.3] | 0.0 [0.0–0.0] | 0 | 2261 | 512.0 [511.0–513.0] | 438.0 [437.0–439.0] | 433.0 [432.0–434.0] | 12 |
| query | 10 | initial | 1 | 440 | 10.8 [10.8–10.8] | 10.8 [10.8–10.8] | 0.0 [0.0–0.0] | 0 | 2252 | 510.0 [510.0–510.0] | 437.0 [437.0–437.0] | 432.0 [432.0–432.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 10.5 [8.3–10.6] | 10.5 [8.3–10.6] | 0.0 [0.0–0.0] | 0 | 2308 | 517.5 [511.0–519.0] | 443.5 [437.0–445.0] | 438.5 [432.0–440.0] | 13 |
| query | 10 | update | 16 | 440 | 6.4 [6.3–8.7] | 6.4 [6.3–8.6] | 0.0 [0.0–0.9] | 0 | 1618 | 395.0 [395.0–458.0] | 1233.5 [754.0–1713.0] | 1228.5 [749.0–1708.0] | 9 |
| query | 100 | initial | 1 | 4400 | 82.5 [82.5–82.5] | 82.2 [82.2–82.2] | 2.7 [2.7–2.7] | 2 | 20908 | 4783.0 [4783.0–4783.0] | 3890.0 [3890.0–3890.0] | 3885.0 [3885.0–3885.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 81.3 [80.5–82.5] | 81.2 [80.5–82.4] | 2.7 [2.5–3.0] | 2 | 20440 | 4787.0 [4778.0–4794.0] | 3897.5 [3890.0–3905.0] | 3892.5 [3885.0–3900.0] | 88 |
| query | 100 | update | 16 | 4400 | 81.3 [79.3–87.6] | 81.2 [79.3–87.4] | 2.9 [2.1–6.2] | 2 | 20340 | 4758.5 [4739.0–4780.0] | 4641.0 [4003.0–5558.0] | 4636.0 [3998.0–5553.0] | 89 |
| query | 500 | initial | 1 | 22000 | 405.5 [405.5–405.5] | 405.4 [405.4–405.4] | 18.9 [18.9–18.9] | 12 | 103450 | 23810.0 [23810.0–23810.0] | 19033.0 [19033.0–19033.0] | 19028.0 [19028.0–19028.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 411.9 [398.1–420.8] | 406.8 [398.0–415.8] | 19.3 [16.1–21.3] | 13 | 102144 | 23797.5 [23751.0–23824.0] | 19040.5 [19033.0–19048.0] | 19035.5 [19028.0–19043.0] | 436 |
| query | 500 | update | 16 | 22000 | 423.5 [410.2–509.3] | 415.0 [409.2–424.8] | 27.8 [23.5–113.5] | 14 | 101928 | 23788.0 [23723.0–23837.0] | 20260.0 [19784.0–21133.0] | 20255.0 [19779.0–21128.0] | 451 |
| query | 1000 | initial | 1 | 44000 | 834.0 [834.0–834.0] | 827.6 [827.6–827.6] | 42.2 [42.2–42.2] | 25 | 205702 | 47549.0 [47549.0–47549.0] | 37916.0 [37916.0–37916.0] | 37911.0 [37911.0–37911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 847.8 [837.4–857.1] | 840.0 [831.6–845.4] | 44.0 [41.2–46.9] | 25 | 202426 | 47551.5 [47537.0–47584.0] | 37923.0 [37916.0–37930.0] | 37918.0 [37911.0–37925.0] | 901 |
| query | 1000 | update | 16 | 44000 | 861.0 [844.6–1249.0] | 847.0 [834.7–898.4] | 63.1 [50.8–75.0] | 26 | 204863 | 47532.0 [47414.0–47583.0] | 39842.0 [39129.0–40553.0] | 39837.0 [39124.0–40548.0] | 917 |
| document | 1 | initial | 1 | 44 | 1.5 [1.5–1.5] | 1.5 [1.5–1.5] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.4 [1.3–3.2] | 1.4 [1.3–3.2] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 4 |
| document | 1 | update | 45 | 44 | 0.7 [0.7–0.8] | 0.7 [0.7–0.8] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 3 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 700 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 5 | 5 | 848 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-1 | 5 | 5 | 801 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-2 | 5 | 5 | 801 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-3 | 5 | 5 | 793 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-remove | 5 | 5 | 820 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 685 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 5 | 5 | 838 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-5 | 5 | 5 | 1043 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-10 | 5 | 5 | 1043 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-15 | 5 | 5 | 1046 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-20 | 5 | 5 | 1046 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-remove | 5 | 5 | 1057 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 957 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 5 | 5 | 2299 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-5 | 5 | 5 | 2663 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-10 | 5 | 5 | 2855 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-15 | 5 | 5 | 2913 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-20 | 5 | 5 | 2983 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-remove | 5 | 5 | 2994 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 1948 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 5 | 5 | 7910 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-5 | 5 | 5 | 8491 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-10 | 5 | 5 | 8484 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-15 | 5 | 5 | 8492 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-20 | 5 | 5 | 8484 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-remove | 5 | 5 | 8494 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 3726 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 5 | 5 | 15351 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-5 | 5 | 5 | 16513 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-10 | 5 | 5 | 16497 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-15 | 5 | 5 | 17852 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-20 | 5 | 5 | 16511 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-remove | 5 | 5 | 16514 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 6182 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 6189 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 6213 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 6215 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 6215 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 6228 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 6205 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
