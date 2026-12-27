# iOS peered summary

mode: peered  
launchId: 483d0a297d714630a6c794b08ffab248  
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

launchId: 483d0a297d714630a6c794b08ffab248  
commit: 2aa34355ce5db489cf8fd0ae55325cb99aee53bb  
mode: peered  
emulator: 192.168.0.171:8181  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: -m:1  
host load before:  1:34  up 6 days,  4:56, 2 users, load averages: 189.86 75.25 55.43  
host load after:  1:36  up 6 days,  4:58, 2 users, load averages: 58.70 67.74 55.31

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
| warmup | 10 | initial | 1 | 440 | 47.6 [47.6–47.6] | 47.5 [47.5–47.5] | 0.0 [0.0–0.0] | 0 | 2252 | 510.0 [510.0–510.0] | 437.0 [437.0–437.0] | 432.0 [432.0–432.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 46.3 [44.8–46.4] | 46.2 [44.6–46.4] | 0.0 [0.0–0.0] | 0 | 2261 | 512.0 [511.0–513.0] | 438.0 [437.0–439.0] | 433.0 [432.0–434.0] | 71 |
| query | 10 | initial | 1 | 440 | 45.8 [45.8–45.8] | 45.8 [45.8–45.8] | 0.0 [0.0–0.0] | 0 | 2252 | 510.0 [510.0–510.0] | 437.0 [437.0–437.0] | 432.0 [432.0–432.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 47.0 [46.3–48.2] | 47.0 [46.3–48.1] | 0.0 [0.0–0.0] | 0 | 2308 | 517.5 [511.0–519.0] | 443.5 [437.0–445.0] | 438.5 [432.0–440.0] | 79 |
| query | 10 | update | 16 | 440 | 19.9 [12.6–27.9] | 19.9 [12.6–27.9] | 0.4 [0.0–1.5] | 0 | 1887 | 440.5 [395.0–519.0] | 913.0 [747.0–1079.0] | 908.0 [742.0–1074.0] | 34 |
| query | 100 | initial | 1 | 4400 | 174.6 [174.6–174.6] | 174.6 [174.6–174.6] | 5.2 [5.2–5.2] | 5 | 21418 | 4860.0 [4860.0–4860.0] | 3890.0 [3890.0–3890.0] | 3885.0 [3885.0–3885.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 178.0 [177.4–178.2] | 178.0 [177.4–178.2] | 4.3 [4.2–5.6] | 4 | 20928 | 4831.0 [4820.0–4854.0] | 3897.5 [3890.0–3905.0] | 3892.5 [3885.0–3900.0] | 229 |
| query | 100 | update | 16 | 4400 | 150.9 [148.6–153.9] | 150.9 [148.6–153.9] | 7.6 [5.7–9.8] | 5 | 20766 | 4811.5 [4778.0–4822.0] | 4473.0 [4078.0–4748.0] | 4468.0 [4073.0–4743.0] | 173 |
| query | 500 | initial | 1 | 22000 | 748.0 [748.0–748.0] | 748.0 [748.0–748.0] | 31.5 [31.5–31.5] | 24 | 106342 | 24034.0 [24034.0–24034.0] | 19033.0 [19033.0–19033.0] | 19028.0 [19028.0–19028.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 750.1 [747.9–756.7] | 748.0 [745.8–754.3] | 31.6 [31.3–36.4] | 22 | 102846 | 23983.0 [23940.0–24039.0] | 19040.5 [19033.0–19048.0] | 19035.5 [19028.0–19043.0] | 850 |
| query | 500 | update | 16 | 22000 | 756.1 [748.0–765.4] | 752.0 [748.0–760.1] | 43.3 [36.8–50.6] | 23 | 103707 | 23956.5 [23917.0–24020.0] | 20021.5 [19545.0–20745.0] | 20016.5 [19540.0–20740.0] | 818 |
| query | 1000 | initial | 1 | 44000 | 1494.2 [1494.2–1494.2] | 1491.3 [1491.3–1491.3] | 72.2 [72.2–72.2] | 43 | 208153 | 47894.0 [47894.0–47894.0] | 37916.0 [37916.0–37916.0] | 37911.0 [37911.0–37911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1496.3 [1494.5–1509.9] | 1490.9 [1489.0–1504.7] | 70.9 [70.0–72.1] | 42 | 207017 | 47841.0 [47796.0–47901.0] | 37923.0 [37916.0–37930.0] | 37918.0 [37911.0–37925.0] | 1618 |
| query | 1000 | update | 16 | 44000 | 1514.0 [1497.7–1538.4] | 1505.1 [1494.1–1524.0] | 86.0 [78.0–98.7] | 42 | 206711 | 47836.0 [47702.0–47965.0] | 39219.0 [38927.0–40497.0] | 39214.0 [38922.0–40492.0] | 1622 |
| document | 1 | initial | 1 | 44 | 13.3 [13.3–13.3] | 13.3 [13.3–13.3] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 15.6 [14.5–17.0] | 15.5 [14.5–17.0] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 44 |
| document | 1 | update | 45 | 44 | 5.5 [4.4–7.0] | 5.5 [4.4–7.0] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 23 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 686 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 5 | 5 | 806 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-1 | 5 | 5 | 761 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-2 | 5 | 5 | 753 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-update-3 | 5 | 5 | 761 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-remove | 5 | 5 | 775 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 640 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 5 | 5 | 784 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-5 | 5 | 5 | 993 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-10 | 5 | 5 | 998 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-15 | 5 | 5 | 974 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-update-20 | 5 | 5 | 975 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-remove | 5 | 5 | 985 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 893 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 5 | 5 | 2230 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-5 | 5 | 5 | 2460 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-10 | 5 | 5 | 2413 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-15 | 5 | 5 | 2413 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-update-20 | 5 | 5 | 2414 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-remove | 5 | 5 | 2424 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 1631 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 5 | 5 | 7856 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-5 | 5 | 5 | 8437 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-10 | 5 | 5 | 8437 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-15 | 5 | 5 | 8420 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-update-20 | 5 | 5 | 8420 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-remove | 5 | 5 | 8430 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 3671 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 5 | 5 | 16535 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-5 | 5 | 5 | 16451 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-10 | 5 | 5 | 16435 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-15 | 5 | 5 | 16435 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-update-20 | 5 | 5 | 16435 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-remove | 5 | 5 | 16445 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 6144 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 6167 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 6183 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 6175 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 6184 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 6184 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 6160 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
