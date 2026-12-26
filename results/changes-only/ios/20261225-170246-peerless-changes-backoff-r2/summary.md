# iOS peerless-changes summary

mode: peerless-changes  
launchId: 2dc29064462b4c39a239236af58f6d5a  
traceRace: False  
project: demo-peerless  
emulator: 127.0.0.1:8181  
runtime: .NET 11.0.1  
nativeAot: True  
microsoftIos: 27.3.0.0  
firebase: 12.18.0  
shimCompiledAgainstFirebase: 12.18.0  
idiom: Phone  
device: iPhone iOS 27.2 Arm64 simulator=True model=iPhone17,3  
processors: 18  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
bulkUpdates: 20 per case; one commit changes 250 then 750 then 1000 of 1000 documents  
stopwatchFrequency: 1000000000  
gc: server=False latency=Interactive available=51539607552  
gcConfig: GCGen0MaxBudget=8388608 GCRegionSize=0 GCConserveMem=0 GCDGen0GrowthPercent=0 GCDGen0GrowthMinFactor=0 GCDGen0GrowthMaxFactor=0  
peerCounterCalibration: 100 new NSObject: live +100, created +100; then disposed: live -100, created +0  
peerCounterReregistration: stale entry re-wrapped: created +1, live +0  
verify: read back as written (11 documents, 465 values)  
verifyPeerless: identical (11 documents, 465 values)  
verifyChanges: same as the full frames (4 snapshots, 3 compared; 1 full and 3 changes-only frames; 1 added, 1 removed, 1 moved, 1 replaced, 0 rewrapped; 12 documents kept as the same object)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
frames: warmup 10: full 1, changes 0 at the initial snapshot; 3 update callbacks: full +0, changes +3  
frames: query 10: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
frames: query 100: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
frames: query 500: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
frames: query 1000: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
bulk: update-250 1: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes  
bulk: update-250 2: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183337 bytes  
bulk: update-250 3: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184089 bytes  
bulk: update-250 4: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183582 bytes  
bulk: update-250 5: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes  
bulk: update-250 6: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183337 bytes  
bulk: update-250 7: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184089 bytes  
bulk: update-250 8: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183582 bytes  
bulk: update-250 9: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes  
bulk: update-250 10: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183337 bytes  
bulk: update-250 11: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184089 bytes  
bulk: update-250 12: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183582 bytes  
bulk: update-250 13: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes  
bulk: update-250 14: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183337 bytes  
bulk: update-250 15: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184089 bytes  
bulk: update-250 16: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183582 bytes  
bulk: update-250 17: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183332 bytes  
bulk: update-250 18: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183337 bytes  
bulk: update-250 19: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184089 bytes  
bulk: update-250 20: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183582 bytes  
bulk: update-750 21: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550686 bytes  
bulk: update-750 22: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 23: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550931 bytes  
bulk: update-750 24: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 25: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 26: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550936 bytes  
bulk: update-750 27: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 28: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 29: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 30: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 31: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550931 bytes  
bulk: update-750 32: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 33: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 34: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 35: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 36: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 37: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 38: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 39: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 40: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550179 bytes  
bulk: update-1000 41: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 42: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 43: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 44: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 45: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 46: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 47: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 48: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 49: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 50: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 51: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 52: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 53: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 54: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 55: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 56: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 57: 1000 of 1000 documents changed in the callback; changes-only frame listing 1000 changes; 734232 bytes  
bulk: update-1000 58: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 59: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 60: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
frames: bulk 1000: full 1, changes 0 at the initial snapshot; 60 update callbacks: full +34, changes +26  
outcome: completed

launchId: 2dc29064462b4c39a239236af58f6d5a  
commit: 3b0e2a5de8b0859fd2af85e4baf3d0f20eccfe1e  
mode: peerless-changes  
emulator: 127.0.0.1:8181  
simulator: iPhone17,3, iOS 27.2  
outcome: done  
build args: -m:1  
host load before: 17:02  up 6 days, 20:24, 1 user, load averages: 37.56 38.33 41.52  
host load after: 17:03  up 6 days, 20:25, 1 user, load averages: 92.64 53.14 46.74

Per callback, medians with [min–max]. Wall and CPU in ms; alloc in KiB. *Peers created* counts every NSObject
peer the runtime registered during the callback (the peer table's insertion count), whatever a GC collected
meanwhile. *Table peak* is the peer table's highest entry count sampled after each document, as an absolute
count: what an app holds. *Peak over settled* is that peak minus the count at the last settle point (forced GC,
finalizers and a main-queue turn), as Android's GREF figure is. Entries are native retains held, not live
managed peers: a GC can't remove one while a main-queue callback runs (a collected peer is unregistered by
NSObject_Disposer, which drains on the main queue), so only explicit disposal lowers them inside a callback.
*Update, after a settle* rows are the updates that come straight after a settle point; *update* rows are the
rest (as on Android: right after a settle the previous snapshot's peers are gone, so more are created).
*Bulk* rows are the opt-in phase in which one commit changes many documents of a 1,000-document query at once
(*update-250*: 250 of them), so the listener gets them in one snapshot. A bulk update straight after a settle
point is counted with the rest of its case here; `scripts/compare-ios.py` gives those rows of their own.

| phase | docs | kind | n | values | wall ms | main-queue CPU ms | GC pause ms | gen0 GCs | alloc KiB | peers created | table peak | peak over settled | write→callback ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 2 |
| query | 10 | initial | 1 | 440 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 2 |
| query | 10 | update | 16 | 440 | 0.1 [0.0–0.1] | 0.1 [0.0–0.1] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 2 |
| query | 100 | initial | 1 | 4400 | 1.1 [1.1–1.1] | 1.1 [1.1–1.1] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 6 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 8 |
| query | 100 | update | 16 | 4400 | 0.1 [0.0–0.1] | 0.1 [0.0–0.1] | 0.0 [0.0–0.0] | 0 | 6 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 5 |
| query | 500 | initial | 1 | 22000 | 5.4 [5.4–5.4] | 5.4 [5.4–5.4] | 0.0 [0.0–0.0] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 9 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 32 |
| query | 500 | update | 16 | 22000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 9 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 27 |
| query | 1000 | initial | 1 | 44000 | 11.0 [11.0–11.0] | 11.0 [11.0–11.0] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 115 |
| query | 1000 | update | 16 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 103 |
| document | 1 | initial | 1 | 44 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 7.0 [7.0–7.0] | 2.0 [2.0–2.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.1 [0.0–0.1] | 0.1 [0.0–0.1] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 2 |
| document | 1 | update | 45 | 44 | 0.0 [0.0–0.1] | 0.0 [0.0–0.1] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 1 |
| bulk | 1000 | initial | 1 | 44000 | 11.6 [11.6–11.6] | 11.6 [11.6–11.6] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 5.3 [4.7–7.8] | 5.3 [4.7–7.8] | 0.0 [0.0–1.9] | 0 | 872 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 60 |
| bulk | 1000 | update-750 | 20 | 44000 | 13.9 [11.5–17.9] | 13.9 [11.5–17.8] | 0.0 [0.0–2.8] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 126 |
| bulk | 1000 | update-1000 | 20 | 44000 | 14.1 [11.5–21.5] | 14.1 [11.5–21.5] | 2.1 [0.0–2.5] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 149 |

## Where the time goes (Peerless: Objective-C side vs .NET side)

Medians. *ObjC→.NET* runs from the Objective-C callback's entry to entry into .NET: encoding and the
call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | ObjC encode ms | ObjC encode CPU ms | of which snapshot.data ms | ObjC→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.23 | 0.23 | 0.12 | 0.23 | 0.05 | 0.29 |
| warmup | 10 | update, after a settle | 0.7 | 0.09 | 0.09 | 0.03 | 0.10 | 0.02 | 0.12 |
| query | 10 | initial | 7.1 | 0.21 | 0.21 | 0.12 | 0.22 | 0.05 | 0.27 |
| query | 10 | update, after a settle | 0.7 | 0.07 | 0.07 | 0.02 | 0.07 | 0.02 | 0.09 |
| query | 10 | update | 0.7 | 0.06 | 0.06 | 0.02 | 0.06 | 0.01 | 0.08 |
| query | 100 | initial | 70.8 | 0.94 | 0.93 | 0.49 | 0.94 | 0.21 | 1.15 |
| query | 100 | update, after a settle | 0.7 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| query | 100 | update | 0.7 | 0.05 | 0.05 | 0.02 | 0.05 | 0.01 | 0.06 |
| query | 500 | initial | 355.9 | 4.42 | 4.42 | 2.37 | 4.42 | 1.02 | 5.45 |
| query | 500 | update, after a settle | 0.7 | 0.05 | 0.05 | 0.02 | 0.06 | 0.02 | 0.07 |
| query | 500 | update | 0.7 | 0.06 | 0.06 | 0.02 | 0.06 | 0.02 | 0.07 |
| query | 1000 | initial | 713.4 | 8.95 | 8.95 | 4.88 | 8.95 | 2.05 | 11.01 |
| query | 1000 | update, after a settle | 0.7 | 0.06 | 0.06 | 0.02 | 0.07 | 0.02 | 0.08 |
| query | 1000 | update | 0.7 | 0.06 | 0.06 | 0.02 | 0.06 | 0.02 | 0.08 |
| document | 1 | initial | 0.7 | 0.04 | 0.04 | 0.02 | 0.04 | 0.02 | 0.06 |
| document | 1 | update, after a settle | 0.7 | 0.04 | 0.04 | 0.02 | 0.04 | 0.01 | 0.05 |
| document | 1 | update | 0.7 | 0.03 | 0.03 | 0.02 | 0.03 | 0.01 | 0.04 |
| bulk | 1000 | initial | 712.4 | 9.16 | 9.16 | 4.85 | 9.16 | 2.41 | 11.57 |
| bulk | 1000 | update-250 | 179.2 | 4.66 | 4.65 | 1.31 | 4.66 | 0.59 | 5.31 |
| bulk | 1000 | update-750 | 712.4 | 10.37 | 10.34 | 5.39 | 10.37 | 2.29 | 13.90 |
| bulk | 1000 | update-1000 | 712.4 | 10.16 | 10.08 | 5.51 | 10.16 | 4.45 | 14.13 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 781 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 6 | 6 | 954 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-1 | 6 | 6 | 772 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-2 | 6 | 6 | 839 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-3 | 6 | 6 | 876 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-remove | 5 | 5 | 894 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 744 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 6 | 6 | 898 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-5 | 6 | 6 | 796 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-10 | 6 | 6 | 955 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-15 | 6 | 6 | 830 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-20 | 6 | 6 | 977 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-remove | 5 | 5 | 782 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 888 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 6 | 6 | 1804 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-5 | 6 | 6 | 1517 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-10 | 6 | 6 | 1543 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-15 | 6 | 6 | 1561 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-20 | 6 | 6 | 1570 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-remove | 5 | 5 | 1577 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 927 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 6 | 6 | 5354 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-5 | 6 | 6 | 4801 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-10 | 6 | 6 | 4806 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-15 | 6 | 6 | 4815 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-20 | 6 | 6 | 4827 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-remove | 5 | 5 | 4836 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 1108 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 6 | 6 | 9906 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-5 | 6 | 6 | 8879 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-10 | 6 | 6 | 8891 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-15 | 6 | 6 | 8912 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-20 | 6 | 6 | 8916 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-remove | 5 | 5 | 8901 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 759 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 6 | 6 | 821 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-12 | 6 | 6 | 786 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-24 | 6 | 6 | 780 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-36 | 6 | 6 | 788 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-48 | 6 | 6 | 762 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-remove | 5 | 5 | 812 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | before-listen | 5 | 5 | 1173 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-initial | 6 | 6 | 9989 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-5 | 6 | 6 | 9194 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-10 | 6 | 6 | 9171 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-15 | 6 | 6 | 9171 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-20 | 6 | 6 | 9196 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-25 | 6 | 6 | 9291 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-30 | 6 | 6 | 9279 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-35 | 6 | 6 | 9291 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-40 | 6 | 6 | 9307 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-45 | 6 | 6 | 9353 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-50 | 6 | 6 | 9353 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-55 | 6 | 6 | 9345 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-60 | 6 | 6 | 9321 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-remove | 5 | 5 | 9245 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
