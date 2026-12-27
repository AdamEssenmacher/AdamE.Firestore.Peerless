# iOS peerless-changes summary

mode: peerless-changes  
launchId: 67430aab81674d57b2578d8b8decda52  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 1.419 ms without the harness's 3.828 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 759 bytes  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 759 bytes  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 0.595 ms without the harness's 1.043 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 761 bytes  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 0.574 ms without the harness's 1.024 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 758 bytes  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 758 bytes  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 0.577 ms without the harness's 1.037 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 756 bytes  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 756 bytes  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 0.605 ms without the harness's 1.012 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 757 bytes  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 757 bytes  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 0.555 ms without the harness's 1.029 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 761 bytes  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 0.549 ms without the harness's 1.093 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 0.577 ms without the harness's 1.042 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 0.645 ms without the harness's 2.960 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 764 bytes  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 0.551 ms without the harness's 0.912 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 8.761 ms without the harness's 1.577 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 5.446 ms without the harness's 0.838 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36891 bytes  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36891 bytes  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 5.195 ms without the harness's 0.852 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36791 bytes  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36791 bytes  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 5.352 ms without the harness's 0.831 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 5.301 ms without the harness's 0.877 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 5.444 ms without the harness's 1.035 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36893 bytes  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36893 bytes  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 5.199 ms without the harness's 0.885 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36793 bytes  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36793 bytes  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 5.264 ms without the harness's 0.935 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36743 bytes  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36743 bytes  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 5.213 ms without the harness's 0.896 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36748 bytes  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36748 bytes  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 5.304 ms without the harness's 0.922 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 25.372 ms without the harness's 0.865 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 27.433 ms without the harness's 0.958 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 184340 bytes  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 184340 bytes  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 24.076 ms without the harness's 0.925 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183833 bytes  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183833 bytes  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 24.681 ms without the harness's 0.832 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 24.363 ms without the harness's 0.929 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 24.848 ms without the harness's 0.941 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 184340 bytes  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 184340 bytes  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 26.555 ms without the harness's 0.906 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183833 bytes  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183833 bytes  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 25.565 ms without the harness's 0.861 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 24.501 ms without the harness's 0.828 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 24.463 ms without the harness's 0.969 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 551437 bytes  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 44.139 ms without the harness's 0.848 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 730480 bytes  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 39.817 ms without the harness's 0.832 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 38.339 ms without the harness's 0.811 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 38.087 ms without the harness's 0.825 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 39.939 ms without the harness's 0.828 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 39.125 ms without the harness's 0.812 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 37.290 ms without the harness's 2.915 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 39.183 ms without the harness's 0.823 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 39.468 ms without the harness's 0.809 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 38.912 ms without the harness's 0.814 ms  
queryFrames: local-1000: changes; full 10, changes-only 31, not raised 30, skipped callbacks 30  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 739480 bytes  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 1.399 ms without the harness's 4.467 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 0.503 ms without the harness's 1.573 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 0.484 ms without the harness's 1.568 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 0.498 ms without the harness's 1.552 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 0.481 ms without the harness's 3.146 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 0.505 ms without the harness's 1.462 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 0.469 ms without the harness's 1.441 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 0.467 ms without the harness's 1.431 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 0.476 ms without the harness's 1.437 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 0.505 ms without the harness's 1.530 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 7.040 ms without the harness's 2.262 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 4.697 ms without the harness's 2.518 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37341 bytes  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37341 bytes  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 4.422 ms without the harness's 1.542 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37241 bytes  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37241 bytes  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 4.579 ms without the harness's 1.764 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 4.552 ms without the harness's 1.594 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 5.724 ms without the harness's 1.631 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37343 bytes  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37343 bytes  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 4.422 ms without the harness's 1.636 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37243 bytes  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37243 bytes  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 4.455 ms without the harness's 1.643 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37193 bytes  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37193 bytes  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 4.439 ms without the harness's 1.665 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37198 bytes  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37198 bytes  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 4.577 ms without the harness's 3.087 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 21.201 ms without the harness's 3.351 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 20.590 ms without the harness's 1.717 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 20.127 ms without the harness's 1.662 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 21.497 ms without the harness's 1.699 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 20.459 ms without the harness's 3.288 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 22.198 ms without the harness's 1.494 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 20.356 ms without the harness's 1.498 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 20.390 ms without the harness's 1.629 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 21.955 ms without the harness's 1.543 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 21.907 ms without the harness's 1.485 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558187 bytes  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 57.383 ms without the harness's 1.561 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558437 bytes  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 56.898 ms without the harness's 1.643 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 750 changes; 558432 bytes  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 54.911 ms without the harness's 1.723 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 51.588 ms without the harness's 1.531 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 52.417 ms without the harness's 1.474 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558437 bytes  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 53.607 ms without the harness's 3.258 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 51.843 ms without the harness's 1.470 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 750 changes; 557680 bytes  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 59.912 ms without the harness's 1.518 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 49.282 ms without the harness's 1.498 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 54.036 ms without the harness's 1.518 ms  
queryFrames: local-metadata-1000: changes; full 16, changes-only 65, not raised 0, skipped callbacks 0  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 36.106 ms without the harness's 0.824 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 25.730 ms without the harness's 0.815 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 36.042 ms without the harness's 0.745 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 25.700 ms without the harness's 0.733 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 26.352 ms without the harness's 0.801 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 36.198 ms without the harness's 0.736 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 25.790 ms without the harness's 0.765 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 27.611 ms without the harness's 0.743 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 25.685 ms without the harness's 0.731 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 26.467 ms without the harness's 0.853 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 36.495 ms without the harness's 0.808 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 23.057 ms without the harness's 0.775 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 23.425 ms without the harness's 0.808 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 23.003 ms without the harness's 0.739 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 25.818 ms without the harness's 0.784 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 40.804 ms without the harness's 0.752 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 22.984 ms without the harness's 0.750 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 25.828 ms without the harness's 0.738 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 28.619 ms without the harness's 0.753 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 22.976 ms without the harness's 3.915 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 0.299 ms without the harness's 0.741 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 0.288 ms without the harness's 0.750 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 0.281 ms without the harness's 0.828 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 0.278 ms without the harness's 0.870 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 0.284 ms without the harness's 0.873 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 0.280 ms without the harness's 0.865 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 0.280 ms without the harness's 0.838 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 762 bytes  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 0.305 ms without the harness's 0.985 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 0.294 ms without the harness's 0.842 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 0.299 ms without the harness's 5.932 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 0.276 ms without the harness's 0.749 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 0.275 ms without the harness's 0.735 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 0.262 ms without the harness's 0.780 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 0.277 ms without the harness's 0.742 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 0.283 ms without the harness's 0.733 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 0.276 ms without the harness's 0.732 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 0.271 ms without the harness's 0.734 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 0.280 ms without the harness's 0.751 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 0.288 ms without the harness's 0.755 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 0.269 ms without the harness's 0.736 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 1.780 ms without the harness's 0.761 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 0.281 ms without the harness's 0.742 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 38.477 ms without the harness's 0.819 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 23.273 ms without the harness's 0.800 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 36.212 ms without the harness's 0.724 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 23.280 ms without the harness's 0.789 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 27.228 ms without the harness's 0.779 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 36.285 ms without the harness's 0.749 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 25.751 ms without the harness's 0.732 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 26.087 ms without the harness's 0.779 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 22.944 ms without the harness's 0.737 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 25.863 ms without the harness's 0.738 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 40.742 ms without the harness's 0.738 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 25.804 ms without the harness's 0.740 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 26.527 ms without the harness's 0.807 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 23.215 ms without the harness's 0.774 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 23.118 ms without the harness's 0.788 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 36.663 ms without the harness's 0.868 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 22.895 ms without the harness's 0.736 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 25.755 ms without the harness's 0.819 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 28.413 ms without the harness's 0.741 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 22.952 ms without the harness's 3.827 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 0.300 ms without the harness's 0.738 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 0.278 ms without the harness's 0.771 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 0.286 ms without the harness's 0.816 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 0.287 ms without the harness's 0.812 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 0.293 ms without the harness's 0.860 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 0.300 ms without the harness's 0.823 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 0.273 ms without the harness's 0.841 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 762 bytes  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 0.291 ms without the harness's 0.856 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 0.318 ms without the harness's 0.831 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 0.319 ms without the harness's 5.664 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 0.293 ms without the harness's 0.742 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 0.281 ms without the harness's 0.731 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 0.282 ms without the harness's 0.734 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 0.284 ms without the harness's 0.733 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 0.274 ms without the harness's 0.744 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 0.271 ms without the harness's 0.735 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 0.264 ms without the harness's 0.764 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 0.275 ms without the harness's 0.743 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 0.273 ms without the harness's 0.735 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 0.269 ms without the harness's 0.741 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 0.287 ms without the harness's 2.229 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 0.322 ms without the harness's 0.740 ms  
queryFrames: churn-1000: changes; full 31, changes-only 54, not raised 0, skipped callbacks 0  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 732480 bytes  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 1: events 1-1; callback-thread CPU 0.834 ms without the harness's 0.340 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 1: events 2-2; callback-thread CPU 0.354 ms without the harness's 0.064 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: network 1000 update 1: events 3-3; callback-thread CPU 0.275 ms without the harness's 0.819 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 2: events 4-4; callback-thread CPU 0.189 ms without the harness's 0.050 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 2: events 5-5; callback-thread CPU 0.260 ms without the harness's 0.060 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: network 1000 update 2: events 6-6; callback-thread CPU 0.276 ms without the harness's 0.806 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.153 ms without the harness's 0.051 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 3: events 8-8; callback-thread CPU 0.246 ms without the harness's 0.080 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: network 1000 update 3: events 9-9; callback-thread CPU 0.264 ms without the harness's 0.840 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.202 ms without the harness's 0.049 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 4: events 11-11; callback-thread CPU 0.201 ms without the harness's 0.056 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: network 1000 update 4: events 12-12; callback-thread CPU 0.293 ms without the harness's 0.811 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.169 ms without the harness's 0.051 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 5: events 14-14; callback-thread CPU 0.222 ms without the harness's 0.069 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: network 1000 update 5: events 15-15; callback-thread CPU 0.265 ms without the harness's 0.829 ms  
queryFrames: network-1000: changes; full 1, changes-only 5, not raised 0, skipped callbacks 0  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 741480 bytes  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 1.315 ms without the harness's 6.142 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 0.283 ms without the harness's 0.798 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 0.280 ms without the harness's 0.819 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 0.155 ms without the harness's 0.757 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 0.214 ms without the harness's 0.808 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 0.287 ms without the harness's 0.792 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 0.165 ms without the harness's 0.754 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 0.206 ms without the harness's 0.793 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 0.276 ms without the harness's 0.860 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 0.174 ms without the harness's 2.195 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 0.229 ms without the harness's 0.741 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 774 bytes  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 0.286 ms without the harness's 0.728 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 0.152 ms without the harness's 0.733 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 0.196 ms without the harness's 0.738 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 777 bytes  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 0.281 ms without the harness's 0.741 ms  
queryFrames: network-metadata-1000: changes; full 1, changes-only 15, not raised 0, skipped callbacks 0  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 0.365 ms without the harness's 0.832 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 0.291 ms without the harness's 0.816 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 790 bytes  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 0.304 ms without the harness's 2.429 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 792 bytes  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 0.305 ms without the harness's 0.746 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 789 bytes  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 0.279 ms without the harness's 0.728 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 787 bytes  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 0.290 ms without the harness's 0.730 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 788 bytes  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 0.290 ms without the harness's 0.746 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 792 bytes  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 0.273 ms without the harness's 0.738 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 0.281 ms without the harness's 0.735 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 0.269 ms without the harness's 0.740 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37830 bytes  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 2.347 ms without the harness's 0.744 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37873 bytes  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 2.258 ms without the harness's 0.761 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37913 bytes  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 2.282 ms without the harness's 0.757 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37914 bytes  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 2.342 ms without the harness's 2.417 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38023 bytes  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 2.315 ms without the harness's 0.786 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38005 bytes  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 2.330 ms without the harness's 0.782 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38008 bytes  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 2.307 ms without the harness's 0.782 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38131 bytes  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 2.347 ms without the harness's 0.937 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38046 bytes  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 2.349 ms without the harness's 2.712 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38197 bytes  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 2.409 ms without the harness's 0.823 ms  
queryFrames: limit-1000: changes; full 1, changes-only 20, not raised 0, skipped callbacks 0  
outcome: completed

launchId: 67430aab81674d57b2578d8b8decda52  
commit: ec769abc28f28e00523412be1c3e9e40b20abac6  
mode: peerless-changes  
emulator: 192.168.0.102:8281  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: none  
host load before:  1:34  up 7 days,  4:55, 1 user, load averages: 74.68 77.64 64.40  
host load after:  1:36  up 7 days,  4:58, 1 user, load averages: 46.49 67.16 62.51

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
| warmup | 10 | initial | 1 | 440 | 1.8 [1.8–1.8] | 1.8 [1.8–1.8] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.8 [0.8–0.8] | 0.8 [0.8–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 32 |
| query | 10 | initial | 1 | 440 | 1.8 [1.8–1.8] | 1.8 [1.8–1.8] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 0.7 [0.5–0.7] | 0.7 [0.5–0.7] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 28 |
| query | 10 | update | 16 | 440 | 0.5 [0.3–0.5] | 0.5 [0.3–0.5] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 16 |
| query | 100 | initial | 1 | 4400 | 7.6 [7.6–7.6] | 7.6 [7.6–7.6] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 0.2 [0.2–0.3] | 0.2 [0.2–0.3] | 0.0 [0.0–0.0] | 0 | 6 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 50 |
| query | 100 | update | 16 | 4400 | 0.2 [0.1–0.2] | 0.2 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 6 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 24 |
| query | 500 | initial | 1 | 22000 | 15.3 [15.3–15.3] | 15.3 [15.3–15.3] | 0.0 [0.0–0.0] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 0.2 [0.2–0.2] | 0.2 [0.2–0.2] | 0.0 [0.0–0.0] | 0 | 9 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 108 |
| query | 500 | update | 16 | 22000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 9 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 51 |
| query | 1000 | initial | 1 | 44000 | 23.0 [23.0–23.0] | 23.0 [23.0–23.0] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 120 |
| query | 1000 | update | 16 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 87 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 7.0 [7.0–7.0] | 2.0 [2.0–2.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 19 |
| document | 1 | update | 45 | 44 | 0.4 [0.2–0.5] | 0.4 [0.2–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 11 |
| bulk | 1000 | initial | 1 | 44000 | 22.9 [22.9–22.9] | 22.9 [22.9–22.9] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 10.0 [9.9–12.4] | 10.0 [9.9–12.4] | 0.0 [0.0–2.4] | 0 | 872 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 123 |
| bulk | 1000 | update-750, changes-only | 5 | 44000 | 29.0 [28.7–32.7] | 29.0 [28.7–32.6] | 0.0 [0.0–3.0] | 0 | 2594 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 208 |
| bulk | 1000 | update-750, full | 15 | 44000 | 23.2 [22.9–27.4] | 23.2 [22.9–26.4] | 0.0 [0.0–4.2] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 178 |
| bulk | 1000 | update-1000, changes-only | 4 | 44000 | 35.8 [35.8–36.9] | 35.8 [35.8–36.9] | 0.0 [0.0–0.0] | 0 | 3456 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 243 |
| bulk | 1000 | update-1000, full | 16 | 44000 | 27.2 [25.2–30.0] | 26.3 [25.2–28.9] | 3.5 [2.4–5.9] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 193 |
| local | 1000 | initial | 1 | 44000 | 22.7 [22.7–22.7] | 22.7 [22.7–22.7] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 0.1 [0.1–0.5] | 0.1 [0.1–0.5] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 11.5 [8.0–16.0] | 5.5 [2.0–10.0] |  |
| local | 1000 | not-raised | 30 | 0 | 2.1 [0.1–10.2] | 2.1 [0.1–10.2] | 0.0 [0.0–0.0] | 0 | 182 | 0.0 [0.0–0.0] | 34.0 [6.0–183.0] | 28.0 [0.0–177.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 2.8 [2.7–6.0] | 2.8 [2.7–6.0] | 0.0 [0.0–0.0] | 0 | 182 | 0.0 [0.0–0.0] | 100.0 [25.0–157.0] | 94.0 [19.0–151.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 14.1 [13.7–16.8] | 14.1 [13.7–16.8] | 0.0 [0.0–2.4] | 0 | 872 | 0.0 [0.0–0.0] | 178.0 [44.0–257.0] | 172.0 [38.0–251.0] |  |
| local | 1000 | write-750, changes-only | 1 | 44000 | 43.4 [43.4–43.4] | 43.3 [43.3–43.3] | 0.9 [0.9–0.9] | 1 | 2595 | 0.0 [0.0–0.0] | 212.0 [212.0–212.0] | 206.0 [206.0–206.0] |  |
| local | 1000 | write-750, full | 9 | 44000 | 38.4 [36.4–44.7] | 38.2 [36.4–39.1] | 1.8 [0.0–3.4] | 1 | 3449 | 0.0 [0.0–0.0] | 118.0 [38.0–212.0] | 112.0 [32.0–206.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 22.5 [22.5–22.5] | 22.5 [22.5–22.5] | 0.0 [0.0–0.0] | 0 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 0.1 [0.1–0.4] | 0.1 [0.1–0.4] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 10.0 [8.0–12.0] | 4.0 [2.0–6.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 10.0 [8.0–12.0] | 4.0 [2.0–6.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 2.1 [2.0–4.3] | 2.1 [2.0–4.3] | 0.0 [0.0–0.0] | 0 | 183 | 0.0 [0.0–0.0] | 58.0 [9.0–109.0] | 52.0 [3.0–103.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 2.1 [2.1–3.3] | 2.1 [2.1–3.3] | 0.0 [0.0–1.0] | 0 | 183 | 0.0 [0.0–0.0] | 57.0 [6.0–109.0] | 51.0 [0.0–103.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 10.0 [9.8–11.6] | 10.0 [9.8–11.5] | 0.0 [0.0–1.5] | 0 | 876 | 0.0 [0.0–0.0] | 209.0 [13.0–257.0] | 203.0 [7.0–251.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 10.0 [9.8–11.5] | 10.0 [9.8–11.5] | 0.0 [0.0–1.5] | 0 | 876 | 0.0 [0.0–0.0] | 22.5 [6.0–245.0] | 16.5 [0.0–239.0] |  |
| local-metadata | 1000 | write-750, changes-only | 3 | 44000 | 30.2 [30.1–30.9] | 30.2 [30.1–30.8] | 0.0 [0.0–0.9] | 0 | 2606 | 0.0 [0.0–0.0] | 70.0 [11.0–212.0] | 64.0 [5.0–206.0] |  |
| local-metadata | 1000 | write-750, full | 7 | 44000 | 25.8 [24.6–30.4] | 25.4 [24.5–26.3] | 1.8 [0.8–4.2] | 1 | 3464 | 0.0 [0.0–0.0] | 174.0 [88.0–220.0] | 168.0 [82.0–214.0] |  |
| local-metadata | 1000 | ack-750, changes-only | 2 | 44000 | 31.5 [29.5–33.6] | 31.5 [29.5–33.6] | 2.0 [0.0–4.0] | 0 | 2606 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| local-metadata | 1000 | ack-750, full | 8 | 44000 | 25.7 [22.7–26.7] | 25.7 [22.7–26.7] | 2.7 [0.0–4.0] | 1 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–11.0] | 0.0 [0.0–5.0] |  |
| churn | 1000 | initial | 1 | 44000 | 22.6 [22.6–22.6] | 22.6 [22.6–22.6] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| churn | 1000 | churn, changes-only | 10 | 44000 | 36.0 [35.7–40.4] | 36.0 [35.7–40.4] | 0.0 [0.0–4.4] | 0 | 3456 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | churn, full | 26 | 44000 | 25.3 [22.4–27.1] | 25.3 [22.4–27.1] | 2.5 [0.0–4.4] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | trickle, changes-only | 44 | 44000 | 0.1 [0.1–1.6] | 0.1 [0.1–1.6] | 0.0 [0.0–1.3] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | trickle, full | 4 | 44000 | 25.3 [22.6–28.3] | 25.3 [22.6–28.3] | 2.4 [0.0–5.1] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network | 1000 | initial | 1 | 44000 | 22.5 [22.5–22.5] | 22.5 [22.5–22.5] | 0.0 [0.0–0.0] | 0 | 3456 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| network | 1000 | update | 5 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 84 |
| network-metadata | 1000 | initial | 1 | 44000 | 22.7 [22.7–22.7] | 22.7 [22.7–22.7] | 0.0 [0.0–0.0] | 0 | 3472 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 0.0 [0.0–0.3] | 0.0 [0.0–0.3] | 0.0 [0.0–0.0] | 0 | 47 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 47 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 91 |
| limit | 1000 | initial | 1 | 44000 | 22.6 [22.6–22.6] | 22.6 [22.6–22.6] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 8.0 [8.0–8.0] | 3.0 [3.0–3.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 13 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 2.1 [2.1–2.2] | 2.1 [2.1–2.2] | 0.0 [0.0–0.0] | 0 | 185 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |

## Where the time goes (Peerless: Objective-C side vs .NET side)

Medians. *ObjC→.NET* runs from the Objective-C callback's entry to entry into .NET: encoding and the
call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | ObjC encode ms | ObjC encode CPU ms | of which snapshot.data ms | ObjC→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.37 | 1.37 | 0.76 | 1.39 | 0.36 | 1.76 |
| warmup | 10 | update, after a settle | 0.7 | 0.68 | 0.67 | 0.18 | 0.69 | 0.13 | 0.82 |
| query | 10 | initial | 7.1 | 1.41 | 1.41 | 0.79 | 1.42 | 0.35 | 1.76 |
| query | 10 | update, after a settle | 0.7 | 0.58 | 0.58 | 0.16 | 0.59 | 0.10 | 0.70 |
| query | 10 | update | 0.7 | 0.39 | 0.39 | 0.11 | 0.39 | 0.06 | 0.46 |
| query | 100 | initial | 70.8 | 6.57 | 6.57 | 3.62 | 6.57 | 1.02 | 7.59 |
| query | 100 | update, after a settle | 0.7 | 0.20 | 0.19 | 0.07 | 0.20 | 0.03 | 0.23 |
| query | 100 | update | 0.7 | 0.14 | 0.14 | 0.05 | 0.14 | 0.03 | 0.17 |
| query | 500 | initial | 355.9 | 13.16 | 13.16 | 7.46 | 13.17 | 2.12 | 15.28 |
| query | 500 | update, after a settle | 0.7 | 0.14 | 0.14 | 0.06 | 0.15 | 0.04 | 0.19 |
| query | 500 | update | 0.7 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| query | 1000 | initial | 713.4 | 19.22 | 19.22 | 10.13 | 19.22 | 3.76 | 22.98 |
| query | 1000 | update, after a settle | 0.7 | 0.10 | 0.10 | 0.03 | 0.10 | 0.02 | 0.13 |
| query | 1000 | update | 0.7 | 0.09 | 0.09 | 0.03 | 0.10 | 0.02 | 0.12 |
| document | 1 | initial | 0.7 | 0.32 | 0.32 | 0.18 | 0.33 | 0.11 | 0.45 |
| document | 1 | update, after a settle | 0.7 | 0.30 | 0.30 | 0.17 | 0.31 | 0.10 | 0.41 |
| document | 1 | update | 0.7 | 0.27 | 0.27 | 0.16 | 0.28 | 0.09 | 0.36 |
| bulk | 1000 | initial | 712.4 | 19.14 | 19.14 | 10.06 | 19.15 | 3.72 | 22.87 |
| bulk | 1000 | update-250 | 179.2 | 8.97 | 8.97 | 2.62 | 8.97 | 1.09 | 10.03 |
| bulk | 1000 | update-750, changes-only | 538.0 | 26.08 | 26.08 | 7.47 | 26.08 | 2.91 | 28.99 |
| bulk | 1000 | update-750, full | 712.4 | 18.82 | 18.82 | 9.95 | 18.83 | 4.18 | 23.20 |
| bulk | 1000 | update-1000, changes-only | 717.0 | 31.94 | 31.94 | 9.86 | 31.94 | 3.88 | 35.79 |
| bulk | 1000 | update-1000, full | 712.4 | 18.75 | 18.75 | 9.91 | 18.75 | 8.45 | 27.20 |
| local | 1000 | initial | 713.4 | 18.99 | 18.99 | 10.05 | 18.99 | 3.73 | 22.73 |
| local | 1000 | write-1 | 0.7 | 0.10 | 0.10 | 0.03 | 0.10 | 0.02 | 0.12 |
| local | 1000 | not-raised | 35.9 | 1.90 | 1.90 | 0.55 | 1.90 | 0.21 | 2.11 |
| local | 1000 | write-50 | 35.9 | 2.61 | 2.61 | 0.53 | 2.61 | 0.21 | 2.82 |
| local | 1000 | write-250 | 179.3 | 13.03 | 13.03 | 2.59 | 13.03 | 1.01 | 14.06 |
| local | 1000 | write-750, changes-only | 538.5 | 39.43 | 39.43 | 7.60 | 39.43 | 3.96 | 43.39 |
| local | 1000 | write-750, full | 713.4 | 32.56 | 32.56 | 10.17 | 32.57 | 5.82 | 38.35 |
| local-metadata | 1000 | initial | 722.1 | 18.78 | 18.79 | 9.80 | 18.79 | 3.75 | 22.53 |
| local-metadata | 1000 | write-1 | 0.8 | 0.07 | 0.07 | 0.02 | 0.07 | 0.02 | 0.09 |
| local-metadata | 1000 | ack-1 | 0.8 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| local-metadata | 1000 | write-50 | 36.3 | 1.83 | 1.83 | 0.54 | 1.83 | 0.21 | 2.06 |
| local-metadata | 1000 | ack-50 | 36.3 | 1.89 | 1.89 | 0.55 | 1.90 | 0.21 | 2.12 |
| local-metadata | 1000 | write-250 | 181.5 | 8.91 | 8.91 | 2.59 | 8.91 | 1.00 | 10.00 |
| local-metadata | 1000 | ack-250 | 181.5 | 8.97 | 8.97 | 2.58 | 8.97 | 0.99 | 9.97 |
| local-metadata | 1000 | write-750, changes-only | 545.3 | 27.10 | 27.10 | 7.61 | 27.10 | 3.00 | 30.18 |
| local-metadata | 1000 | write-750, full | 722.1 | 19.93 | 19.93 | 10.21 | 19.93 | 5.84 | 25.78 |
| local-metadata | 1000 | ack-750, changes-only | 545.0 | 26.40 | 26.40 | 7.46 | 26.41 | 5.14 | 31.55 |
| local-metadata | 1000 | ack-750, full | 722.1 | 18.88 | 18.88 | 9.97 | 18.88 | 6.76 | 25.68 |
| churn | 1000 | initial | 713.4 | 18.82 | 18.82 | 9.87 | 18.82 | 3.73 | 22.55 |
| churn | 1000 | churn, changes-only | 718.0 | 31.96 | 31.97 | 9.80 | 31.97 | 4.12 | 35.99 |
| churn | 1000 | churn, full | 713.4 | 18.70 | 18.71 | 9.88 | 18.71 | 6.55 | 25.30 |
| churn | 1000 | trickle, changes-only | 0.7 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| churn | 1000 | trickle, full | 713.4 | 18.97 | 18.97 | 10.07 | 18.97 | 6.34 | 25.32 |
| network | 1000 | initial | 715.3 | 18.73 | 18.73 | 9.81 | 18.73 | 3.79 | 22.53 |
| network | 1000 | update | 0.7 | 0.08 | 0.08 | 0.03 | 0.08 | 0.01 | 0.10 |
| network-metadata | 1000 | initial | 724.1 | 18.96 | 18.96 | 9.98 | 18.96 | 3.78 | 22.74 |
| network-metadata | 1000 | offline | 0.0 | 0.00 | 0.00 | 0.00 | 0.00 | 0.02 | 0.03 |
| network-metadata | 1000 | online | 0.0 | 0.01 | 0.01 | 0.00 | 0.01 | 0.03 | 0.03 |
| network-metadata | 1000 | update | 0.8 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| limit | 1000 | initial | 713.4 | 18.85 | 18.85 | 9.99 | 18.85 | 3.74 | 22.59 |
| limit | 1000 | enter-1 | 0.8 | 0.08 | 0.08 | 0.03 | 0.08 | 0.02 | 0.10 |
| limit | 1000 | enter-50 | 37.1 | 1.87 | 1.87 | 0.55 | 1.88 | 0.22 | 2.10 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 725 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 6 | 6 | 901 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-1 | 6 | 6 | 734 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-2 | 6 | 6 | 802 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-3 | 6 | 6 | 853 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-remove | 5 | 5 | 879 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 666 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 6 | 6 | 825 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-5 | 6 | 6 | 760 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-10 | 6 | 6 | 910 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-15 | 6 | 6 | 758 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-20 | 6 | 6 | 905 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-remove | 5 | 5 | 725 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 823 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 6 | 6 | 1768 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-5 | 6 | 6 | 1469 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-10 | 6 | 6 | 1479 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-15 | 6 | 6 | 1497 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-20 | 6 | 6 | 1498 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-remove | 5 | 5 | 1537 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 872 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 6 | 6 | 5333 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-5 | 6 | 6 | 4761 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-10 | 6 | 6 | 4773 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-15 | 6 | 6 | 4770 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-20 | 6 | 6 | 4781 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-remove | 5 | 5 | 4789 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 1040 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 6 | 6 | 9884 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-5 | 6 | 6 | 8825 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-10 | 6 | 6 | 8845 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-15 | 6 | 6 | 8858 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-20 | 6 | 6 | 8885 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-remove | 5 | 5 | 8877 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 712 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 6 | 6 | 766 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-12 | 6 | 6 | 715 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-24 | 6 | 6 | 709 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-36 | 6 | 6 | 716 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-48 | 6 | 6 | 692 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-remove | 5 | 5 | 759 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | before-listen | 5 | 5 | 1078 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-initial | 6 | 6 | 9881 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-5 | 6 | 6 | 9117 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-10 | 6 | 6 | 9110 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-15 | 6 | 6 | 9102 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-20 | 6 | 6 | 9110 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-25 | 6 | 6 | 9181 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-30 | 6 | 6 | 9175 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-35 | 6 | 6 | 9199 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-40 | 6 | 6 | 9206 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-45 | 6 | 6 | 9272 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-50 | 6 | 6 | 9280 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-55 | 6 | 6 | 9272 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-60 | 6 | 6 | 9280 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-remove | 5 | 5 | 9219 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | before-listen | 5 | 5 | 1119 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | after-initial | 6 | 6 | 8665 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-20 | 6 | 6 | 9283 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-40 | 6 | 6 | 9740 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-60 | 6 | 6 | 11625 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-80 | 6 | 6 | 9413 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-remove | 6 | 6 | 9427 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | before-listen | 5 | 5 | 1228 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local-metadata | 1000 | after-initial | 6 | 6 | 8792 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-20 | 6 | 6 | 9463 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-40 | 6 | 6 | 9451 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-60 | 6 | 6 | 9700 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-80 | 6 | 6 | 9481 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-remove | 6 | 6 | 9503 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | before-listen | 5 | 5 | 1217 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| churn | 1000 | after-initial | 6 | 6 | 8762 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-42 | 6 | 6 | 10206 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-84 | 6 | 6 | 9648 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-remove | 6 | 6 | 9678 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | before-listen | 5 | 5 | 1275 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network | 1000 | after-initial | 6 | 6 | 8836 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-step-15 | 6 | 6 | 8999 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-remove | 6 | 6 | 9023 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | before-listen | 5 | 5 | 1260 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network-metadata | 1000 | after-initial | 6 | 6 | 8854 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-step-15 | 6 | 6 | 9035 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-remove | 6 | 6 | 9048 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| limit | 1000 | before-listen | 5 | 5 | 1219 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| limit | 1000 | after-initial | 6 | 6 | 8788 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-10 | 6 | 6 | 9048 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-20 | 6 | 6 | 9213 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-remove | 6 | 6 | 9175 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
