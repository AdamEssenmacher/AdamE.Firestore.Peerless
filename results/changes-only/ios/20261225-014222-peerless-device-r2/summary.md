# iOS peerless summary

mode: peerless  
launchId: 5ae17fad1462419c9f076b78210e35f0  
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

launchId: 5ae17fad1462419c9f076b78210e35f0  
commit: 2aa34355ce5db489cf8fd0ae55325cb99aee53bb  
mode: peerless  
emulator: 192.168.0.171:8181  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: -m:1  
host load before:  1:42  up 6 days,  5:03, 2 users, load averages: 11.57 30.69 41.59  
host load after:  1:43  up 6 days,  5:05, 2 users, load averages: 10.38 27.02 39.48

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
| warmup | 10 | initial | 1 | 440 | 1.7 [1.7–1.7] | 1.7 [1.7–1.7] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.8 [1.8–2.5] | 1.8 [1.7–2.5] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 29 |
| query | 10 | initial | 1 | 440 | 1.5 [1.5–1.5] | 1.5 [1.5–1.5] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 2.1 [1.7–2.5] | 2.1 [1.7–2.5] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 29 |
| query | 10 | update | 16 | 440 | 1.5 [1.0–1.9] | 1.5 [1.0–1.9] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 17 |
| query | 100 | initial | 1 | 4400 | 8.0 [8.0–8.0] | 7.9 [7.9–7.9] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 7.6 [7.3–7.9] | 7.6 [7.3–7.8] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 58 |
| query | 100 | update | 16 | 4400 | 4.6 [3.3–5.4] | 4.6 [3.3–5.4] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 30 |
| query | 500 | initial | 1 | 22000 | 14.2 [14.2–14.2] | 14.2 [14.2–14.2] | 0.0 [0.0–0.0] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 15.7 [15.4–16.7] | 15.7 [15.4–16.7] | 0.0 [0.0–0.0] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 106 |
| query | 500 | update | 16 | 22000 | 11.4 [11.3–13.5] | 11.4 [11.3–13.5] | 0.0 [0.0–1.8] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 65 |
| query | 1000 | initial | 1 | 44000 | 22.6 [22.6–22.6] | 22.6 [22.6–22.6] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 22.6 [22.5–22.9] | 22.6 [22.5–22.9] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 149 |
| query | 1000 | update | 16 | 44000 | 25.6 [22.8–26.2] | 25.6 [22.8–26.2] | 2.7 [0.0–3.2] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 118 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 7.0 [7.0–7.0] | 2.0 [2.0–2.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.4 [0.2–0.4] | 0.4 [0.2–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 20 |
| document | 1 | update | 45 | 44 | 0.4 [0.2–0.6] | 0.4 [0.2–0.5] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 13 |

## Where the time goes (Peerless: Objective-C side vs .NET side)

Medians. *ObjC→.NET* runs from the Objective-C callback's entry to entry into .NET: encoding and the
call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | ObjC encode ms | ObjC encode CPU ms | of which snapshot.data ms | ObjC→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.31 | 1.31 | 0.70 | 1.33 | 0.38 | 1.71 |
| warmup | 10 | update, after a settle | 7.1 | 1.51 | 1.46 | 0.84 | 1.52 | 0.38 | 1.84 |
| query | 10 | initial | 7.0 | 1.23 | 1.23 | 0.65 | 1.24 | 0.30 | 1.54 |
| query | 10 | update, after a settle | 7.0 | 1.70 | 1.70 | 0.94 | 1.71 | 0.38 | 2.09 |
| query | 10 | update | 7.0 | 1.23 | 1.23 | 0.66 | 1.23 | 0.29 | 1.52 |
| query | 100 | initial | 70.8 | 6.70 | 6.70 | 3.71 | 6.72 | 1.23 | 7.95 |
| query | 100 | update, after a settle | 70.8 | 6.40 | 6.38 | 3.61 | 6.41 | 1.17 | 7.59 |
| query | 100 | update | 70.8 | 3.84 | 3.84 | 2.05 | 3.85 | 0.72 | 4.59 |
| query | 500 | initial | 355.9 | 12.13 | 12.13 | 6.59 | 12.14 | 2.08 | 14.22 |
| query | 500 | update, after a settle | 355.9 | 13.38 | 13.38 | 7.28 | 13.38 | 2.36 | 15.72 |
| query | 500 | update | 355.9 | 9.48 | 9.48 | 5.02 | 9.48 | 1.99 | 11.44 |
| query | 1000 | initial | 713.4 | 18.88 | 18.88 | 9.96 | 18.88 | 3.71 | 22.59 |
| query | 1000 | update, after a settle | 713.4 | 18.86 | 18.86 | 10.00 | 18.86 | 3.75 | 22.61 |
| query | 1000 | update | 713.4 | 18.76 | 18.76 | 9.95 | 18.77 | 6.82 | 25.60 |
| document | 1 | initial | 0.7 | 0.29 | 0.29 | 0.16 | 0.30 | 0.10 | 0.40 |
| document | 1 | update, after a settle | 0.7 | 0.30 | 0.29 | 0.16 | 0.30 | 0.09 | 0.40 |
| document | 1 | update | 0.7 | 0.27 | 0.27 | 0.15 | 0.28 | 0.08 | 0.36 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 716 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| warmup | 10 | after-initial | 6 | 6 | 854 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| warmup | 10 | after-update-1 | 6 | 6 | 681 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| warmup | 10 | after-update-2 | 6 | 6 | 787 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| warmup | 10 | after-update-3 | 6 | 6 | 862 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| warmup | 10 | after-remove | 5 | 5 | 685 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| query | 10 | before-listen | 5 | 5 | 657 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| query | 10 | after-initial | 6 | 6 | 786 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 10 | after-update-5 | 6 | 6 | 691 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 10 | after-update-10 | 6 | 6 | 690 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 10 | after-update-15 | 6 | 6 | 690 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 10 | after-update-20 | 6 | 6 | 698 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 10 | after-remove | 5 | 5 | 739 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| query | 100 | before-listen | 5 | 5 | 796 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| query | 100 | after-initial | 6 | 6 | 1583 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 100 | after-update-5 | 6 | 6 | 1319 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 100 | after-update-10 | 6 | 6 | 1309 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 100 | after-update-15 | 6 | 6 | 1309 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 100 | after-update-20 | 6 | 6 | 1325 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 100 | after-remove | 5 | 5 | 1335 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| query | 500 | before-listen | 5 | 5 | 868 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| query | 500 | after-initial | 6 | 6 | 4632 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 500 | after-update-5 | 6 | 6 | 4084 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 500 | after-update-10 | 6 | 6 | 4091 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 500 | after-update-15 | 6 | 6 | 4107 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 500 | after-update-20 | 6 | 6 | 4091 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 500 | after-remove | 5 | 5 | 4114 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| query | 1000 | before-listen | 5 | 5 | 1020 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| query | 1000 | after-initial | 6 | 6 | 8495 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 1000 | after-update-5 | 6 | 6 | 7556 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 1000 | after-update-10 | 6 | 6 | 7547 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 1000 | after-update-15 | 6 | 6 | 7547 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 1000 | after-update-20 | 6 | 6 | 7550 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 CollectionReference |
| query | 1000 | after-remove | 5 | 5 | 7552 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| document | 1 | before-listen | 5 | 5 | 625 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
| document | 1 | after-initial | 6 | 6 | 687 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 DocumentReference |
| document | 1 | after-update-12 | 6 | 6 | 636 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 DocumentReference |
| document | 1 | after-update-24 | 6 | 6 | 636 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 DocumentReference |
| document | 1 | after-update-36 | 6 | 6 | 651 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 DocumentReference |
| document | 1 | after-update-48 | 6 | 6 | 636 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow; 1 DocumentReference |
| document | 1 | after-remove | 5 | 5 | 687 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 Firestore; 1 UIWindow |
