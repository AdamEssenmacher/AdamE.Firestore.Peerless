# iOS peerless-changes summary

mode: peerless-changes  
launchId: 71a17e2bafb94c9fa67a6dda0b77e4d8  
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
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
bulkUpdates: 20 per case; one commit changes 250 then 750 then 1000 of 1000 documents  
patterns: local: 10 writes each of 1, 50, 250, 750 of 1000 documents; local-metadata: 10 writes each of 1, 50, 250, 750 of 1000 documents; churn: 2 rounds of 18 commits changing 1000 of 1000 documents, then 24 single-document updates; network: 5 rounds of network off, on and one update, 1000 documents; network-metadata: 5 rounds of network off, on and one update, 1000 documents; limit: 10 commits each of 1, 50 new documents that enter the first 1000 by name  
stopwatchFrequency: 1000000000  
gc: server=False latency=Interactive available=3100983296  
gcConfig: GCGen0MaxBudget=6291456 GCRegionSize=0 GCConserveMem=0 GCDGen0GrowthPercent=0 GCDGen0GrowthMinFactor=0 GCDGen0GrowthMaxFactor=0  
peerCounterCalibration: 100 new NSObject: live +100, created +100; then disposed: live -100, created +0  
peerCounterReregistration: stale entry re-wrapped: created +1, live +0  
verify: read back as written (11 documents, 465 values)  
verifyPeerless: identical (11 documents, 465 values)  
verifyChanges: same as the full frames (4 snapshots, 3 compared; 1 full and 3 changes-only frames; 1 added, 1 removed, 1 moved, 1 replaced, 0 rewrapped; 12 documents kept as the same object)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
frames: warmup 10: full 1, changes 0 at the initial snapshot; 3 update callbacks: full +0, changes +3  
queryFrames: warmup-10: changes; full 1, changes-only 3, not raised 0, skipped callbacks 0  
frames: query 10: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
queryFrames: query-10: changes; full 1, changes-only 20, not raised 0, skipped callbacks 0  
frames: query 100: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
queryFrames: query-100: changes; full 1, changes-only 20, not raised 0, skipped callbacks 0  
frames: query 500: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
queryFrames: query-500: changes; full 1, changes-only 20, not raised 0, skipped callbacks 0  
frames: query 1000: full 1, changes 0 at the initial snapshot; 20 update callbacks: full +0, changes +20  
queryFrames: query-1000: changes; full 1, changes-only 20, not raised 0, skipped callbacks 0  
bulk: update-250 1: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183333 bytes  
bulk: update-250 2: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183338 bytes  
bulk: update-250 3: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184090 bytes  
bulk: update-250 4: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183583 bytes  
bulk: update-250 5: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183333 bytes  
bulk: update-250 6: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183338 bytes  
bulk: update-250 7: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184090 bytes  
bulk: update-250 8: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183583 bytes  
bulk: update-250 9: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183333 bytes  
bulk: update-250 10: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183338 bytes  
bulk: update-250 11: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184090 bytes  
bulk: update-250 12: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183583 bytes  
bulk: update-250 13: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183333 bytes  
bulk: update-250 14: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183338 bytes  
bulk: update-250 15: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184090 bytes  
bulk: update-250 16: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183583 bytes  
bulk: update-250 17: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183333 bytes  
bulk: update-250 18: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183338 bytes  
bulk: update-250 19: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 184090 bytes  
bulk: update-250 20: 250 of 1000 documents changed in the callback; changes-only frame listing 250 changes; 183583 bytes  
bulk: update-750 21: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550687 bytes  
bulk: update-750 22: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 23: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550932 bytes  
bulk: update-750 24: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 25: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 26: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550937 bytes  
bulk: update-750 27: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 28: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 29: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 30: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 31: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550932 bytes  
bulk: update-750 32: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 33: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 34: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 35: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 36: 750 of 1000 documents changed in the callback; changes-only frame listing 750 changes; 550180 bytes  
bulk: update-750 37: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 38: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 39: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-750 40: 750 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 41: 1000 of 1000 documents changed in the callback; changes-only frame listing 1000 changes; 734233 bytes  
bulk: update-1000 42: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 43: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 44: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 45: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 46: 1000 of 1000 documents changed in the callback; changes-only frame listing 1000 changes; 734233 bytes  
bulk: update-1000 47: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 48: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 49: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 50: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 51: 1000 of 1000 documents changed in the callback; changes-only frame listing 1000 changes; 734233 bytes  
bulk: update-1000 52: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 53: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 54: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 55: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 56: 1000 of 1000 documents changed in the callback; changes-only frame listing 1000 changes; 734233 bytes  
bulk: update-1000 57: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 58: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 59: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
bulk: update-1000 60: 1000 of 1000 documents changed in the callback; full frame (backing off); 729480 bytes  
frames: bulk 1000: full 1, changes 0 at the initial snapshot; 60 update callbacks: full +31, changes +29  
queryFrames: bulk-1000: changes; full 32, changes-only 29, not raised 0, skipped callbacks 0  
event: local 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: local 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 1: events 1-2; callback-thread CPU 1.648 ms without the harness's 4.633 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 759 bytes  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 759 bytes  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 0.570 ms without the harness's 1.076 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 761 bytes  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 0.559 ms without the harness's 1.102 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 758 bytes  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 758 bytes  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 0.597 ms without the harness's 1.047 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 756 bytes  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 756 bytes  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 0.554 ms without the harness's 1.029 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 757 bytes  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 757 bytes  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 0.575 ms without the harness's 1.113 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 761 bytes  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 0.596 ms without the harness's 1.038 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 0.568 ms without the harness's 1.047 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 0.619 ms without the harness's 2.923 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 764 bytes  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 0.557 ms without the harness's 0.906 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 8.856 ms without the harness's 1.553 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 5.514 ms without the harness's 0.841 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36891 bytes  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36891 bytes  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 5.190 ms without the harness's 0.848 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36791 bytes  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36791 bytes  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 5.392 ms without the harness's 0.835 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 5.291 ms without the harness's 0.875 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 5.466 ms without the harness's 0.974 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36893 bytes  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36893 bytes  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 5.236 ms without the harness's 0.886 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36793 bytes  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36793 bytes  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 5.310 ms without the harness's 0.883 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36743 bytes  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36743 bytes  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 5.292 ms without the harness's 0.911 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36748 bytes  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36748 bytes  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 5.344 ms without the harness's 0.925 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 25.095 ms without the harness's 0.874 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 27.546 ms without the harness's 0.947 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 184340 bytes  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 184340 bytes  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 24.269 ms without the harness's 0.916 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183833 bytes  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183833 bytes  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 24.594 ms without the harness's 0.834 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 24.372 ms without the harness's 0.927 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 24.771 ms without the harness's 0.984 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 184340 bytes  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 184340 bytes  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 26.554 ms without the harness's 0.908 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183833 bytes  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183833 bytes  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 24.461 ms without the harness's 0.900 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 25.899 ms without the harness's 0.825 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 24.698 ms without the harness's 0.921 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 551437 bytes  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 44.239 ms without the harness's 0.871 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 730480 bytes  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 39.761 ms without the harness's 0.804 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 39.682 ms without the harness's 0.827 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 39.405 ms without the harness's 0.799 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 37.283 ms without the harness's 3.755 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 37.250 ms without the harness's 3.871 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 39.771 ms without the harness's 0.811 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 38.602 ms without the harness's 0.822 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 38.701 ms without the harness's 0.823 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 38.406 ms without the harness's 0.814 ms  
queryFrames: local-1000: changes; full 10, changes-only 31, not raised 30, skipped callbacks 30  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 739480 bytes  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 1.458 ms without the harness's 4.944 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 0.498 ms without the harness's 1.576 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 0.466 ms without the harness's 1.583 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 0.510 ms without the harness's 1.562 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 0.518 ms without the harness's 3.221 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 0.477 ms without the harness's 1.442 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 0.469 ms without the harness's 1.533 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 0.496 ms without the harness's 1.438 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 0.493 ms without the harness's 1.445 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 0.543 ms without the harness's 3.001 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 7.016 ms without the harness's 2.273 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 4.940 ms without the harness's 2.435 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37341 bytes  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37341 bytes  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 4.421 ms without the harness's 1.550 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37241 bytes  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37241 bytes  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 4.579 ms without the harness's 1.733 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 4.485 ms without the harness's 1.586 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 5.721 ms without the harness's 1.595 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37343 bytes  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37343 bytes  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 4.412 ms without the harness's 1.638 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37243 bytes  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37243 bytes  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 4.454 ms without the harness's 1.635 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37193 bytes  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37193 bytes  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 4.472 ms without the harness's 1.653 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37198 bytes  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37198 bytes  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 4.578 ms without the harness's 2.957 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 20.918 ms without the harness's 3.144 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 20.463 ms without the harness's 1.751 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 20.169 ms without the harness's 1.723 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 22.794 ms without the harness's 1.723 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 21.914 ms without the harness's 1.540 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 20.471 ms without the harness's 2.866 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 20.732 ms without the harness's 1.599 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 20.948 ms without the harness's 3.301 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 20.367 ms without the harness's 1.539 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 20.298 ms without the harness's 1.494 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558187 bytes  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 55.734 ms without the harness's 1.560 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558437 bytes  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 55.763 ms without the harness's 1.702 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 750 changes; 558432 bytes  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 57.788 ms without the harness's 1.609 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 48.449 ms without the harness's 1.503 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 52.325 ms without the harness's 1.489 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558437 bytes  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 53.463 ms without the harness's 5.137 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 54.838 ms without the harness's 1.604 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 750 changes; 557680 bytes  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 63.240 ms without the harness's 1.500 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 49.097 ms without the harness's 1.479 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 53.055 ms without the harness's 1.465 ms  
queryFrames: local-metadata-1000: changes; full 16, changes-only 65, not raised 0, skipped callbacks 0  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 36.150 ms without the harness's 0.815 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 25.722 ms without the harness's 0.780 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 36.221 ms without the harness's 0.739 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 25.517 ms without the harness's 0.732 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 26.456 ms without the harness's 0.786 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 36.362 ms without the harness's 0.733 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 25.887 ms without the harness's 0.733 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 27.527 ms without the harness's 0.764 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 25.959 ms without the harness's 0.859 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 26.526 ms without the harness's 0.787 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 36.574 ms without the harness's 0.839 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 23.109 ms without the harness's 0.796 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 23.267 ms without the harness's 0.783 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 22.952 ms without the harness's 0.737 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 25.675 ms without the harness's 0.780 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 40.927 ms without the harness's 0.746 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 22.876 ms without the harness's 0.726 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 25.842 ms without the harness's 0.734 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 28.617 ms without the harness's 0.739 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 22.892 ms without the harness's 3.838 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 0.301 ms without the harness's 0.736 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 0.260 ms without the harness's 0.741 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 0.300 ms without the harness's 0.818 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 0.286 ms without the harness's 0.817 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 0.278 ms without the harness's 0.825 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 0.260 ms without the harness's 0.826 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 0.299 ms without the harness's 0.821 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 762 bytes  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 0.287 ms without the harness's 0.905 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 0.291 ms without the harness's 0.832 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 0.325 ms without the harness's 5.869 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 0.302 ms without the harness's 0.733 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 0.267 ms without the harness's 0.737 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 0.280 ms without the harness's 0.741 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 0.274 ms without the harness's 0.739 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 0.277 ms without the harness's 0.746 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 0.280 ms without the harness's 0.741 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 0.268 ms without the harness's 0.736 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 0.281 ms without the harness's 0.748 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 0.274 ms without the harness's 0.736 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 0.262 ms without the harness's 0.770 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 0.292 ms without the harness's 2.233 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 0.285 ms without the harness's 0.734 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 38.309 ms without the harness's 0.801 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 23.233 ms without the harness's 0.801 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 36.302 ms without the harness's 0.734 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 23.501 ms without the harness's 0.815 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 27.203 ms without the harness's 0.733 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 36.242 ms without the harness's 0.734 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 25.692 ms without the harness's 0.759 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 26.099 ms without the harness's 0.793 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 23.002 ms without the harness's 0.727 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 25.772 ms without the harness's 0.743 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 40.681 ms without the harness's 0.735 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 25.815 ms without the harness's 0.731 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 26.691 ms without the harness's 0.799 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 23.218 ms without the harness's 0.776 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 23.029 ms without the harness's 0.794 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 36.718 ms without the harness's 0.776 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 22.902 ms without the harness's 0.733 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 25.855 ms without the harness's 0.813 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 28.157 ms without the harness's 0.751 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 22.863 ms without the harness's 3.812 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 0.301 ms without the harness's 0.737 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 0.279 ms without the harness's 0.772 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 0.290 ms without the harness's 0.815 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 0.283 ms without the harness's 0.877 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 0.265 ms without the harness's 0.844 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 0.282 ms without the harness's 0.836 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 0.286 ms without the harness's 0.824 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 762 bytes  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 0.289 ms without the harness's 0.828 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 0.269 ms without the harness's 0.858 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 0.312 ms without the harness's 5.564 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 0.303 ms without the harness's 0.733 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 0.273 ms without the harness's 0.779 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 0.272 ms without the harness's 0.734 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 0.281 ms without the harness's 0.738 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 0.288 ms without the harness's 0.737 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 0.278 ms without the harness's 0.735 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 0.271 ms without the harness's 0.739 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 0.277 ms without the harness's 0.744 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 0.280 ms without the harness's 0.736 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 0.267 ms without the harness's 0.742 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 0.287 ms without the harness's 2.272 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 0.285 ms without the harness's 0.749 ms  
queryFrames: churn-1000: changes; full 31, changes-only 54, not raised 0, skipped callbacks 0  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 732480 bytes  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 1: events 1-1; callback-thread CPU 0.880 ms without the harness's 0.375 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 1: events 2-2; callback-thread CPU 0.298 ms without the harness's 0.064 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: network 1000 update 1: events 3-3; callback-thread CPU 0.274 ms without the harness's 0.813 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 2: events 4-4; callback-thread CPU 0.171 ms without the harness's 0.052 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 2: events 5-5; callback-thread CPU 0.258 ms without the harness's 0.064 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: network 1000 update 2: events 6-6; callback-thread CPU 0.252 ms without the harness's 0.816 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.209 ms without the harness's 0.051 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 3: events 8-8; callback-thread CPU 0.253 ms without the harness's 0.058 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: network 1000 update 3: events 9-9; callback-thread CPU 0.284 ms without the harness's 0.840 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.166 ms without the harness's 0.062 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 4: events 11-11; callback-thread CPU 0.225 ms without the harness's 0.059 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: network 1000 update 4: events 12-12; callback-thread CPU 0.262 ms without the harness's 0.816 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.169 ms without the harness's 0.051 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 5: events 14-14; callback-thread CPU 0.262 ms without the harness's 0.055 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: network 1000 update 5: events 15-15; callback-thread CPU 0.278 ms without the harness's 0.813 ms  
queryFrames: network-1000: changes; full 1, changes-only 5, not raised 0, skipped callbacks 0  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 741480 bytes  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 1.007 ms without the harness's 3.452 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 0.248 ms without the harness's 0.804 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 0.261 ms without the harness's 0.802 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 0.171 ms without the harness's 0.758 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 0.226 ms without the harness's 0.807 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 0.268 ms without the harness's 0.806 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 0.162 ms without the harness's 0.757 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 0.209 ms without the harness's 0.816 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 0.275 ms without the harness's 0.796 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 0.167 ms without the harness's 2.212 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 0.217 ms without the harness's 0.742 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 774 bytes  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 0.271 ms without the harness's 0.731 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 0.132 ms without the harness's 0.690 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 0.196 ms without the harness's 0.730 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 777 bytes  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 0.278 ms without the harness's 0.731 ms  
queryFrames: network-metadata-1000: changes; full 1, changes-only 15, not raised 0, skipped callbacks 0  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 0.359 ms without the harness's 0.816 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 0.264 ms without the harness's 0.885 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 790 bytes  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 0.308 ms without the harness's 2.459 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 792 bytes  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 0.283 ms without the harness's 0.734 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 789 bytes  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 0.281 ms without the harness's 0.734 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 787 bytes  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 0.272 ms without the harness's 0.732 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 788 bytes  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 0.282 ms without the harness's 0.755 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 792 bytes  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 0.269 ms without the harness's 0.742 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 0.276 ms without the harness's 0.739 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 0.278 ms without the harness's 0.730 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37830 bytes  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 2.517 ms without the harness's 0.811 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37873 bytes  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 2.312 ms without the harness's 0.749 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37913 bytes  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 2.295 ms without the harness's 0.760 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37914 bytes  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 2.390 ms without the harness's 2.465 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38023 bytes  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 2.318 ms without the harness's 0.775 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38005 bytes  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 2.334 ms without the harness's 0.777 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38008 bytes  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 2.326 ms without the harness's 0.806 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38131 bytes  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 2.356 ms without the harness's 0.927 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38046 bytes  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 2.380 ms without the harness's 2.732 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38197 bytes  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 2.406 ms without the harness's 0.802 ms  
queryFrames: limit-1000: changes; full 1, changes-only 20, not raised 0, skipped callbacks 0  
outcome: completed

launchId: 71a17e2bafb94c9fa67a6dda0b77e4d8  
commit: ec769abc28f28e00523412be1c3e9e40b20abac6  
mode: peerless-changes  
emulator: 192.168.0.102:8281  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: none  
host load before:  1:29  up 7 days,  4:50, 1 user, load averages: 53.58 79.28 59.84  
host load after:  1:31  up 7 days,  4:53, 1 user, load averages: 51.73 70.64 59.52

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
The *local*, *local-metadata*, *churn*, *network*, *network-metadata*, *limit* rows are the
opt-in pattern phases, their kinds the steps a snapshot came from (the run file's `patterns:` line says what
each did, and its `event:` lines how each snapshot of the query reached the listener). A *not-raised* row is of
frames the app was not shown: Peerless applied them to the result it keeps and called nobody. A callback straight
after a settle point is counted with the rest of its kind here; `scripts/compare-ios.py` keeps those apart.
A bulk or pattern kind whose callbacks arrived as both kinds of frame has a row for each, named for it
(*trickle, changes-only* and *trickle, full*), by the run file's `bulk:` and `event:` lines.

| phase | docs | kind | n | values | wall ms | main-queue CPU ms | GC pause ms | gen0 GCs | alloc KiB | peers created | table peak | peak over settled | write→callback ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 1.8 [1.8–1.8] | 1.7 [1.7–1.7] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.8 [0.4–0.8] | 0.8 [0.4–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 26 |
| query | 10 | initial | 1 | 440 | 2.6 [2.6–2.6] | 2.5 [2.5–2.5] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 0.8 [0.6–0.8] | 0.8 [0.6–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 27 |
| query | 10 | update | 16 | 440 | 0.5 [0.4–0.8] | 0.5 [0.4–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 16 |
| query | 100 | initial | 1 | 4400 | 7.8 [7.8–7.8] | 7.8 [7.8–7.8] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 0.2 [0.2–0.2] | 0.2 [0.2–0.2] | 0.0 [0.0–0.0] | 0 | 6 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 46 |
| query | 100 | update | 16 | 4400 | 0.2 [0.1–0.2] | 0.2 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 6 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 25 |
| query | 500 | initial | 1 | 22000 | 16.0 [16.0–16.0] | 16.0 [16.0–16.0] | 0.0 [0.0–0.0] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 0.2 [0.2–0.2] | 0.2 [0.2–0.2] | 0.0 [0.0–0.0] | 0 | 9 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 89 |
| query | 500 | update | 16 | 22000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 9 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 50 |
| query | 1000 | initial | 1 | 44000 | 23.0 [23.0–23.0] | 23.0 [23.0–23.0] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 118 |
| query | 1000 | update | 16 | 44000 | 0.1 [0.1–0.2] | 0.1 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 92 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 7.0 [7.0–7.0] | 2.0 [2.0–2.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.4 [0.2–0.5] | 0.4 [0.2–0.5] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 18 |
| document | 1 | update | 45 | 44 | 0.3 [0.1–0.5] | 0.3 [0.1–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 11 |
| bulk | 1000 | initial | 1 | 44000 | 22.9 [22.9–22.9] | 22.9 [22.9–22.9] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 10.0 [9.9–13.6] | 10.0 [9.9–12.7] | 0.0 [0.0–3.6] | 0 | 872 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 126 |
| bulk | 1000 | update-750, changes-only | 5 | 44000 | 29.0 [28.9–33.0] | 29.0 [28.9–33.0] | 0.0 [0.0–3.2] | 0 | 2594 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 231 |
| bulk | 1000 | update-750, full | 15 | 44000 | 23.1 [22.9–26.2] | 23.1 [22.9–26.2] | 0.0 [0.0–3.1] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 177 |
| bulk | 1000 | update-1000, changes-only | 4 | 44000 | 36.1 [36.0–36.4] | 36.1 [36.0–36.4] | 0.0 [0.0–0.0] | 0 | 3456 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 278 |
| bulk | 1000 | update-1000, full | 16 | 44000 | 27.1 [25.2–30.0] | 26.2 [25.2–28.7] | 3.5 [2.4–5.7] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 210 |
| local | 1000 | initial | 1 | 44000 | 22.6 [22.6–22.6] | 22.6 [22.6–22.6] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 0.1 [0.1–0.6] | 0.1 [0.1–0.6] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 11.5 [8.0–16.0] | 5.5 [2.0–10.0] |  |
| local | 1000 | not-raised | 30 | 0 | 2.1 [0.1–10.1] | 2.1 [0.1–10.1] | 0.0 [0.0–0.0] | 0 | 182 | 0.0 [0.0–0.0] | 14.5 [6.0–184.0] | 8.5 [0.0–178.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 2.9 [2.7–6.2] | 2.9 [2.7–6.2] | 0.0 [0.0–0.0] | 0 | 182 | 0.0 [0.0–0.0] | 100.0 [26.0–157.0] | 94.0 [20.0–151.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 14.1 [13.8–16.9] | 14.1 [13.8–16.9] | 0.0 [0.0–2.5] | 0 | 872 | 0.0 [0.0–0.0] | 202.5 [10.0–257.0] | 196.5 [4.0–251.0] |  |
| local | 1000 | write-750, changes-only | 1 | 44000 | 43.7 [43.7–43.7] | 43.4 [43.4–43.4] | 1.0 [1.0–1.0] | 1 | 2595 | 0.0 [0.0–0.0] | 212.0 [212.0–212.0] | 206.0 [206.0–206.0] |  |
| local | 1000 | write-750, full | 9 | 44000 | 37.8 [36.4–39.0] | 37.8 [36.4–38.9] | 1.6 [0.0–2.4] | 1 | 3449 | 0.0 [0.0–0.0] | 102.0 [25.0–211.0] | 96.0 [19.0–205.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 22.5 [22.5–22.5] | 22.5 [22.5–22.5] | 0.0 [0.0–0.0] | 0 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 0.1 [0.1–0.5] | 0.1 [0.1–0.5] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 10.0 [8.0–12.0] | 4.0 [2.0–6.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 10.0 [8.0–12.0] | 4.0 [2.0–6.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 2.0 [2.0–4.3] | 2.0 [2.0–4.3] | 0.0 [0.0–0.0] | 0 | 183 | 0.0 [0.0–0.0] | 58.0 [9.0–109.0] | 52.0 [3.0–103.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 2.1 [2.1–3.3] | 2.1 [2.1–3.2] | 0.0 [0.0–1.0] | 0 | 183 | 0.0 [0.0–0.0] | 57.0 [6.0–109.0] | 51.0 [0.0–103.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 10.0 [9.9–11.5] | 10.0 [9.9–11.5] | 0.0 [0.0–1.4] | 0 | 876 | 0.0 [0.0–0.0] | 64.0 [7.0–258.0] | 58.0 [1.0–252.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 9.9 [9.8–12.1] | 9.9 [9.8–12.1] | 0.0 [0.0–2.0] | 0 | 876 | 0.0 [0.0–0.0] | 17.5 [6.0–217.0] | 11.5 [0.0–211.0] |  |
| local-metadata | 1000 | write-750, changes-only | 3 | 44000 | 30.0 [29.9–32.3] | 30.0 [29.9–32.2] | 0.0 [0.0–2.0] | 0 | 2606 | 0.0 [0.0–0.0] | 55.0 [14.0–111.0] | 49.0 [8.0–105.0] |  |
| local-metadata | 1000 | write-750, full | 7 | 44000 | 25.7 [24.8–30.2] | 25.5 [24.7–30.2] | 1.7 [0.8–6.4] | 1 | 3464 | 0.0 [0.0–0.0] | 160.0 [77.0–209.0] | 154.0 [71.0–203.0] |  |
| local-metadata | 1000 | ack-750, changes-only | 2 | 44000 | 32.1 [32.1–32.1] | 32.1 [32.1–32.1] | 2.6 [2.6–2.6] | 1 | 2606 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| local-metadata | 1000 | ack-750, full | 8 | 44000 | 23.9 [22.5–28.5] | 23.9 [22.5–28.4] | 1.0 [0.0–5.5] | 0 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–14.0] | 0.0 [0.0–8.0] |  |
| churn | 1000 | initial | 1 | 44000 | 22.6 [22.6–22.6] | 22.6 [22.6–22.6] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| churn | 1000 | churn, changes-only | 10 | 44000 | 36.1 [35.7–40.5] | 36.1 [35.7–40.5] | 0.0 [0.0–4.4] | 0 | 3456 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | churn, full | 26 | 44000 | 25.3 [22.4–27.0] | 25.3 [22.4–27.0] | 2.5 [0.0–4.4] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | trickle, changes-only | 44 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | trickle, full | 4 | 44000 | 25.2 [22.5–28.2] | 25.2 [22.5–28.2] | 2.4 [0.0–5.1] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network | 1000 | initial | 1 | 44000 | 22.6 [22.6–22.6] | 22.6 [22.6–22.6] | 0.0 [0.0–0.0] | 0 | 3456 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| network | 1000 | update | 5 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 83 |
| network-metadata | 1000 | initial | 1 | 44000 | 23.4 [23.4–23.4] | 23.4 [23.4–23.4] | 0.0 [0.0–0.0] | 0 | 3472 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 0.0 [0.0–0.4] | 0.0 [0.0–0.4] | 0.0 [0.0–0.0] | 0 | 47 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 47 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 90 |
| limit | 1000 | initial | 1 | 44000 | 22.5 [22.5–22.5] | 22.5 [22.5–22.5] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 8.0 [8.0–8.0] | 3.0 [3.0–3.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 2.1 [2.1–2.3] | 2.1 [2.1–2.3] | 0.0 [0.0–0.0] | 0 | 185 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |

## Where the time goes (Peerless: Objective-C side vs .NET side)

Medians. *ObjC→.NET* runs from the Objective-C callback's entry to entry into .NET: encoding and the
call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | ObjC encode ms | ObjC encode CPU ms | of which snapshot.data ms | ObjC→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.37 | 1.37 | 0.75 | 1.38 | 0.37 | 1.75 |
| warmup | 10 | update, after a settle | 0.7 | 0.64 | 0.64 | 0.17 | 0.65 | 0.10 | 0.77 |
| query | 10 | initial | 7.1 | 2.03 | 2.02 | 1.08 | 2.04 | 0.52 | 2.55 |
| query | 10 | update, after a settle | 0.7 | 0.64 | 0.64 | 0.17 | 0.65 | 0.11 | 0.77 |
| query | 10 | update | 0.7 | 0.42 | 0.41 | 0.11 | 0.42 | 0.08 | 0.49 |
| query | 100 | initial | 70.8 | 6.62 | 6.62 | 3.72 | 6.63 | 1.21 | 7.84 |
| query | 100 | update, after a settle | 0.7 | 0.18 | 0.17 | 0.06 | 0.18 | 0.03 | 0.21 |
| query | 100 | update | 0.7 | 0.13 | 0.13 | 0.05 | 0.13 | 0.03 | 0.16 |
| query | 500 | initial | 355.9 | 13.88 | 13.88 | 7.93 | 13.88 | 2.11 | 15.99 |
| query | 500 | update, after a settle | 0.7 | 0.13 | 0.13 | 0.05 | 0.14 | 0.03 | 0.17 |
| query | 500 | update | 0.7 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| query | 1000 | initial | 713.4 | 19.27 | 19.27 | 10.17 | 19.27 | 3.73 | 23.00 |
| query | 1000 | update, after a settle | 0.7 | 0.10 | 0.09 | 0.04 | 0.10 | 0.02 | 0.12 |
| query | 1000 | update | 0.7 | 0.09 | 0.09 | 0.03 | 0.09 | 0.02 | 0.11 |
| document | 1 | initial | 0.7 | 0.31 | 0.31 | 0.17 | 0.33 | 0.12 | 0.44 |
| document | 1 | update, after a settle | 0.7 | 0.29 | 0.28 | 0.16 | 0.29 | 0.09 | 0.38 |
| document | 1 | update | 0.7 | 0.26 | 0.26 | 0.14 | 0.27 | 0.07 | 0.35 |
| bulk | 1000 | initial | 712.4 | 19.12 | 19.13 | 10.07 | 19.13 | 3.74 | 22.87 |
| bulk | 1000 | update-250 | 179.2 | 8.97 | 8.97 | 2.65 | 8.97 | 1.08 | 10.02 |
| bulk | 1000 | update-750, changes-only | 538.0 | 26.10 | 26.10 | 7.49 | 26.11 | 2.91 | 29.02 |
| bulk | 1000 | update-750, full | 712.4 | 18.76 | 18.76 | 9.95 | 18.77 | 4.19 | 23.14 |
| bulk | 1000 | update-1000, changes-only | 717.0 | 32.21 | 32.21 | 9.84 | 32.21 | 3.86 | 36.07 |
| bulk | 1000 | update-1000, full | 712.4 | 18.73 | 18.73 | 9.89 | 18.73 | 8.40 | 27.12 |
| local | 1000 | initial | 713.4 | 18.79 | 18.79 | 9.84 | 18.79 | 3.77 | 22.57 |
| local | 1000 | write-1 | 0.7 | 0.10 | 0.10 | 0.03 | 0.10 | 0.02 | 0.12 |
| local | 1000 | not-raised | 35.9 | 1.90 | 1.90 | 0.55 | 1.90 | 0.21 | 2.12 |
| local | 1000 | write-50 | 35.9 | 2.65 | 2.65 | 0.54 | 2.65 | 0.21 | 2.86 |
| local | 1000 | write-250 | 179.3 | 12.97 | 12.97 | 2.60 | 12.98 | 1.09 | 14.07 |
| local | 1000 | write-750, changes-only | 538.5 | 39.55 | 39.35 | 7.61 | 39.55 | 4.11 | 43.67 |
| local | 1000 | write-750, full | 713.4 | 32.55 | 32.55 | 10.18 | 32.56 | 5.57 | 37.85 |
| local-metadata | 1000 | initial | 722.1 | 18.77 | 18.77 | 9.83 | 18.77 | 3.76 | 22.54 |
| local-metadata | 1000 | write-1 | 0.8 | 0.07 | 0.07 | 0.02 | 0.07 | 0.01 | 0.08 |
| local-metadata | 1000 | ack-1 | 0.8 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| local-metadata | 1000 | write-50 | 36.3 | 1.83 | 1.83 | 0.54 | 1.83 | 0.21 | 2.05 |
| local-metadata | 1000 | ack-50 | 36.3 | 1.89 | 1.89 | 0.55 | 1.89 | 0.23 | 2.12 |
| local-metadata | 1000 | write-250 | 181.5 | 8.98 | 8.98 | 2.60 | 8.98 | 1.01 | 10.04 |
| local-metadata | 1000 | ack-250 | 181.5 | 8.94 | 8.94 | 2.58 | 8.95 | 0.99 | 9.92 |
| local-metadata | 1000 | write-750, changes-only | 545.3 | 27.00 | 27.00 | 7.59 | 27.00 | 2.98 | 29.99 |
| local-metadata | 1000 | write-750, full | 722.1 | 19.86 | 19.86 | 10.19 | 19.86 | 5.74 | 25.68 |
| local-metadata | 1000 | ack-750, changes-only | 545.0 | 26.45 | 26.46 | 7.47 | 26.46 | 5.65 | 32.11 |
| local-metadata | 1000 | ack-750, full | 722.1 | 18.87 | 18.87 | 9.94 | 18.87 | 5.02 | 23.90 |
| churn | 1000 | initial | 713.4 | 18.81 | 18.82 | 9.91 | 18.82 | 3.76 | 22.58 |
| churn | 1000 | churn, changes-only | 718.0 | 32.02 | 32.02 | 9.80 | 32.02 | 4.14 | 36.06 |
| churn | 1000 | churn, full | 713.4 | 18.70 | 18.70 | 9.86 | 18.70 | 6.59 | 25.26 |
| churn | 1000 | trickle, changes-only | 0.7 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| churn | 1000 | trickle, full | 713.4 | 18.81 | 18.81 | 9.99 | 18.81 | 6.36 | 25.17 |
| network | 1000 | initial | 715.3 | 18.78 | 18.78 | 9.85 | 18.78 | 3.78 | 22.56 |
| network | 1000 | update | 0.7 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| network-metadata | 1000 | initial | 724.1 | 19.54 | 19.54 | 10.13 | 19.54 | 3.86 | 23.40 |
| network-metadata | 1000 | offline | 0.0 | 0.00 | 0.00 | 0.00 | 0.00 | 0.02 | 0.03 |
| network-metadata | 1000 | online | 0.0 | 0.01 | 0.01 | 0.00 | 0.01 | 0.02 | 0.03 |
| network-metadata | 1000 | update | 0.8 | 0.08 | 0.08 | 0.03 | 0.08 | 0.01 | 0.10 |
| limit | 1000 | initial | 713.4 | 18.70 | 18.70 | 9.84 | 18.70 | 3.77 | 22.47 |
| limit | 1000 | enter-1 | 0.8 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| limit | 1000 | enter-50 | 37.1 | 1.90 | 1.90 | 0.56 | 1.90 | 0.23 | 2.13 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 731 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 6 | 6 | 907 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-1 | 6 | 6 | 716 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-2 | 6 | 6 | 776 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-3 | 6 | 6 | 813 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-remove | 5 | 5 | 832 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 680 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 6 | 6 | 858 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-5 | 6 | 6 | 728 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-10 | 6 | 6 | 902 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-15 | 6 | 6 | 760 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-20 | 6 | 6 | 912 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-remove | 5 | 5 | 921 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 848 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 6 | 6 | 1789 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-5 | 6 | 6 | 1467 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-10 | 6 | 6 | 1485 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-15 | 6 | 6 | 1503 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-20 | 6 | 6 | 1512 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-remove | 5 | 5 | 1519 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 900 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 6 | 6 | 5347 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-5 | 6 | 6 | 4744 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-10 | 6 | 6 | 4764 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-15 | 6 | 6 | 4785 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-20 | 6 | 6 | 4772 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-remove | 5 | 5 | 4765 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 1064 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 6 | 6 | 9918 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-5 | 6 | 6 | 8846 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-10 | 6 | 6 | 8858 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-15 | 6 | 6 | 8870 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-20 | 6 | 6 | 8882 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-remove | 5 | 5 | 8875 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 711 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 6 | 6 | 765 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-12 | 6 | 6 | 698 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-24 | 6 | 6 | 704 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-36 | 6 | 6 | 708 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-48 | 6 | 6 | 701 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-remove | 5 | 5 | 760 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | before-listen | 5 | 5 | 1087 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-initial | 6 | 6 | 9922 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-5 | 6 | 6 | 9125 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-10 | 6 | 6 | 9102 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-15 | 6 | 6 | 9117 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-20 | 6 | 6 | 9110 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-25 | 6 | 6 | 9196 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-30 | 6 | 6 | 9200 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-35 | 6 | 6 | 9221 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-40 | 6 | 6 | 9205 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-45 | 6 | 6 | 9281 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-50 | 6 | 6 | 9264 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-55 | 6 | 6 | 9288 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-60 | 6 | 6 | 9273 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-remove | 5 | 5 | 9212 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | before-listen | 5 | 5 | 1119 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | after-initial | 6 | 6 | 8657 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-20 | 6 | 6 | 9279 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-40 | 6 | 6 | 9747 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-60 | 6 | 6 | 11581 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-80 | 6 | 6 | 9861 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-remove | 6 | 6 | 9886 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | before-listen | 5 | 5 | 1215 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local-metadata | 1000 | after-initial | 6 | 6 | 8784 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-20 | 6 | 6 | 9447 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-40 | 6 | 6 | 9461 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-60 | 6 | 6 | 9817 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-80 | 6 | 6 | 9507 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-remove | 6 | 6 | 9529 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | before-listen | 5 | 5 | 1236 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| churn | 1000 | after-initial | 6 | 6 | 8782 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-42 | 6 | 6 | 10235 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-84 | 6 | 6 | 10232 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-remove | 6 | 6 | 10238 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | before-listen | 5 | 5 | 1284 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network | 1000 | after-initial | 6 | 6 | 8853 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-step-15 | 6 | 6 | 9001 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-remove | 6 | 6 | 9006 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | before-listen | 5 | 5 | 1277 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network-metadata | 1000 | after-initial | 6 | 6 | 8862 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-step-15 | 6 | 6 | 9036 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-remove | 6 | 6 | 9025 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| limit | 1000 | before-listen | 5 | 5 | 1235 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| limit | 1000 | after-initial | 6 | 6 | 8772 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-10 | 6 | 6 | 9041 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-20 | 6 | 6 | 9236 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-remove | 6 | 6 | 9206 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
