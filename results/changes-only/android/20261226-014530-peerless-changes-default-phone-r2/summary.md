# peerless-changes summary

mode: peerless-changes  
launchId: 602cf51dd34d4e57a065a4d799fef40e  
traceRace: False  
project: demo-peerless  
emulator: 127.0.0.1:8381  
runtime: .NET 11.0.1  
nativeAot: True  
device: Pixel 9 Pro XL API 37 arm64-v8a  
byteArrayCopy: counted  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
bulkUpdates: 20 per case; one commit changes 250 then 750 then 1000 of 1000 documents  
patterns: local: 10 writes each of 1, 50, 250, 750 of 1000 documents; local-metadata: 10 writes each of 1, 50, 250, 750 of 1000 documents; churn: 2 rounds of 18 commits changing 1000 of 1000 documents, then 24 single-document updates; network: 5 rounds of network off, on and one update, 1000 documents; network-metadata: 5 rounds of network off, on and one update, 1000 documents; limit: 10 commits each of 1, 50 new documents that enter the first 1000 by name  
stopwatchFrequency: 1000000000  
gc: server=False latency=NoGCRegion available=16340099072  
verify: identical (11 documents, 465 values)  
verifyChanges: same as the full frames (4 snapshots, 3 compared; 1 full and 3 changes-only frames; 1 added, 1 removed, 1 moved, 1 replaced, 0 rewrapped; 12 documents kept as the same object)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 12 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 76, after 10 refused listens 78  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 4.765 ms without the harness's 5.865 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 759 bytes  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 759 bytes  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 4.645 ms without the harness's 11.214 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 761 bytes  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 3.297 ms without the harness's 11.237 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 758 bytes  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 758 bytes  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 4.055 ms without the harness's 11.456 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 756 bytes  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 756 bytes  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 5.267 ms without the harness's 11.261 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 757 bytes  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 757 bytes  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 4.892 ms without the harness's 22.689 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 761 bytes  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 4.235 ms without the harness's 12.059 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 3.927 ms without the harness's 9.510 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 4.391 ms without the harness's 11.166 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 764 bytes  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 4.124 ms without the harness's 9.505 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 32.116 ms without the harness's 3.307 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 39.401 ms without the harness's 4.082 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36891 bytes  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36891 bytes  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 26.832 ms without the harness's 2.366 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36791 bytes  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36791 bytes  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 31.326 ms without the harness's 3.168 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 21.860 ms without the harness's 3.452 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 32.938 ms without the harness's 4.271 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36893 bytes  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36893 bytes  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 28.308 ms without the harness's 2.254 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36793 bytes  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36793 bytes  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 41.411 ms without the harness's 4.656 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36743 bytes  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36743 bytes  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 32.548 ms without the harness's 3.255 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36748 bytes  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36748 bytes  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 26.551 ms without the harness's 2.435 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 73.655 ms without the harness's 3.676 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 58.130 ms without the harness's 3.659 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 184340 bytes  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 184340 bytes  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 60.256 ms without the harness's 2.123 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183833 bytes  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183833 bytes  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 64.631 ms without the harness's 3.116 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 65.715 ms without the harness's 2.699 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 55.698 ms without the harness's 2.422 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 184340 bytes  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 184340 bytes  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 57.249 ms without the harness's 12.090 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183833 bytes  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183833 bytes  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 52.873 ms without the harness's 3.358 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 55.867 ms without the harness's 3.342 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 51.777 ms without the harness's 2.530 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 551437 bytes  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 82.933 ms without the harness's 2.056 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 730480 bytes  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 85.429 ms without the harness's 1.722 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 76.054 ms without the harness's 2.146 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 87.711 ms without the harness's 2.675 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 77.019 ms without the harness's 2.372 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 71.883 ms without the harness's 2.065 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 68.856 ms without the harness's 1.827 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 75.388 ms without the harness's 2.346 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 82.939 ms without the harness's 1.970 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 79.037 ms without the harness's 2.818 ms  
queryFrames: local-1000: changes; full 10, changes-only 31, not raised 30, skipped callbacks 30  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 739480 bytes  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 4.715 ms without the harness's 21.776 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 3.524 ms without the harness's 21.319 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 2.620 ms without the harness's 9.633 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 3.334 ms without the harness's 12.393 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 4.138 ms without the harness's 29.563 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 4.022 ms without the harness's 17.155 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 3.646 ms without the harness's 18.698 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 3.512 ms without the harness's 21.521 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 3.099 ms without the harness's 16.502 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 3.216 ms without the harness's 14.798 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 33.067 ms without the harness's 7.266 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 24.897 ms without the harness's 6.698 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37341 bytes  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37341 bytes  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 27.815 ms without the harness's 12.179 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37241 bytes  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37241 bytes  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 26.510 ms without the harness's 5.273 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 30.918 ms without the harness's 7.340 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 20.784 ms without the harness's 6.331 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37343 bytes  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37343 bytes  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 28.069 ms without the harness's 13.607 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37243 bytes  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37243 bytes  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 20.816 ms without the harness's 8.054 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37193 bytes  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37193 bytes  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 28.243 ms without the harness's 5.116 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37198 bytes  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37198 bytes  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 17.735 ms without the harness's 6.459 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 55.565 ms without the harness's 6.846 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 53.391 ms without the harness's 14.849 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 54.536 ms without the harness's 4.832 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 65.693 ms without the harness's 4.151 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 56.722 ms without the harness's 5.837 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 53.034 ms without the harness's 15.940 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 53.787 ms without the harness's 6.488 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 50.962 ms without the harness's 4.101 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 58.554 ms without the harness's 6.003 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 53.191 ms without the harness's 5.592 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558187 bytes  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 112.697 ms without the harness's 4.227 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558437 bytes  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 103.724 ms without the harness's 3.567 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 750 changes; 558432 bytes  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 112.263 ms without the harness's 4.047 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 81.387 ms without the harness's 4.166 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 82.179 ms without the harness's 3.682 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558437 bytes  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 101.892 ms without the harness's 16.769 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 92.361 ms without the harness's 4.875 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 750 changes; 557680 bytes  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 113.441 ms without the harness's 5.554 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 79.318 ms without the harness's 4.866 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 110.409 ms without the harness's 5.223 ms  
queryFrames: local-metadata-1000: changes; full 16, changes-only 65, not raised 0, skipped callbacks 0  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 72.453 ms without the harness's 1.936 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 41.360 ms without the harness's 2.700 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 64.623 ms without the harness's 2.193 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 39.940 ms without the harness's 2.448 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 46.971 ms without the harness's 1.783 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 74.852 ms without the harness's 1.187 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 31.163 ms without the harness's 1.849 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 36.334 ms without the harness's 2.551 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 36.165 ms without the harness's 2.293 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 47.871 ms without the harness's 1.825 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 70.439 ms without the harness's 1.867 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 41.386 ms without the harness's 2.046 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 44.427 ms without the harness's 1.947 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 35.950 ms without the harness's 2.213 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 29.863 ms without the harness's 1.324 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 98.053 ms without the harness's 3.162 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 50.960 ms without the harness's 2.101 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 50.183 ms without the harness's 1.869 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 34.960 ms without the harness's 2.077 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 46.121 ms without the harness's 1.566 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 0.801 ms without the harness's 2.570 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 1.513 ms without the harness's 3.297 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 1.575 ms without the harness's 7.626 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 1.448 ms without the harness's 22.068 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 2.203 ms without the harness's 8.169 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 1.748 ms without the harness's 10.444 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 2.281 ms without the harness's 8.766 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 762 bytes  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 2.428 ms without the harness's 10.667 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 1.926 ms without the harness's 8.656 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 2.092 ms without the harness's 9.197 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 2.355 ms without the harness's 26.606 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 1.614 ms without the harness's 11.056 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 2.245 ms without the harness's 9.245 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 1.916 ms without the harness's 9.045 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 0.915 ms without the harness's 2.072 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 0.771 ms without the harness's 2.583 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 1.721 ms without the harness's 9.723 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 1.927 ms without the harness's 13.829 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 1.794 ms without the harness's 9.171 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 2.221 ms without the harness's 8.826 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 1.974 ms without the harness's 12.080 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 1.848 ms without the harness's 11.275 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 81.722 ms without the harness's 1.674 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 25.097 ms without the harness's 2.521 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 59.175 ms without the harness's 1.533 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 43.422 ms without the harness's 2.502 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 43.390 ms without the harness's 1.925 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 84.356 ms without the harness's 1.392 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 35.149 ms without the harness's 2.082 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 35.824 ms without the harness's 15.369 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 34.457 ms without the harness's 2.000 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 31.002 ms without the harness's 2.023 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 68.335 ms without the harness's 1.690 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 40.754 ms without the harness's 2.337 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 49.652 ms without the harness's 1.719 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 37.300 ms without the harness's 2.415 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 47.001 ms without the harness's 2.201 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 74.443 ms without the harness's 1.620 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 46.339 ms without the harness's 1.622 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 52.336 ms without the harness's 1.734 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 35.931 ms without the harness's 2.327 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 44.092 ms without the harness's 1.546 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 1.203 ms without the harness's 2.286 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 0.859 ms without the harness's 1.787 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 2.344 ms without the harness's 8.520 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 2.007 ms without the harness's 25.485 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 1.719 ms without the harness's 8.054 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 1.921 ms without the harness's 9.468 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 1.818 ms without the harness's 8.846 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 762 bytes  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 2.269 ms without the harness's 13.059 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 1.938 ms without the harness's 9.130 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 2.102 ms without the harness's 9.331 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 1.830 ms without the harness's 25.039 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 1.830 ms without the harness's 7.456 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 1.738 ms without the harness's 11.746 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 1.986 ms without the harness's 11.957 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 1.869 ms without the harness's 9.470 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 2.475 ms without the harness's 10.621 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 2.300 ms without the harness's 8.826 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 2.228 ms without the harness's 13.597 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 2.648 ms without the harness's 9.056 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 1.659 ms without the harness's 8.833 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 1.879 ms without the harness's 9.656 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 2.530 ms without the harness's 8.959 ms  
queryFrames: churn-1000: changes; full 31, changes-only 54, not raised 0, skipped callbacks 0  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 732480 bytes  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 1: events 1-1; callback-thread CPU 1.625 ms without the harness's 0.290 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 1: events 2-2; callback-thread CPU 1.387 ms without the harness's 0.282 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: network 1000 update 1: events 3-3; callback-thread CPU 1.753 ms without the harness's 12.200 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 2: events 4-4; callback-thread CPU 1.692 ms without the harness's 0.146 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 2: events 5-5; callback-thread CPU 1.775 ms without the harness's 0.330 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: network 1000 update 2: events 6-6; callback-thread CPU 2.027 ms without the harness's 10.134 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 3: events 7-7; callback-thread CPU 1.024 ms without the harness's 0.102 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 3: events 8-8; callback-thread CPU 1.562 ms without the harness's 0.293 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: network 1000 update 3: events 9-9; callback-thread CPU 2.079 ms without the harness's 11.927 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.506 ms without the harness's 0.087 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 4: events 11-11; callback-thread CPU 1.482 ms without the harness's 0.262 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: network 1000 update 4: events 12-12; callback-thread CPU 1.418 ms without the harness's 9.389 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.734 ms without the harness's 0.078 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 5: events 14-14; callback-thread CPU 1.462 ms without the harness's 0.300 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: network 1000 update 5: events 15-15; callback-thread CPU 2.368 ms without the harness's 11.415 ms  
queryFrames: network-1000: changes; full 1, changes-only 5, not raised 0, skipped callbacks 0  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 741480 bytes  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 3.481 ms without the harness's 14.242 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 2.313 ms without the harness's 10.170 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 1.972 ms without the harness's 8.951 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 0.861 ms without the harness's 5.404 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 1.137 ms without the harness's 3.676 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 0.938 ms without the harness's 2.332 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 0.907 ms without the harness's 11.219 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 1.987 ms without the harness's 10.860 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 1.537 ms without the harness's 11.035 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 0.978 ms without the harness's 9.767 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 0.646 ms without the harness's 2.237 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 774 bytes  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 2.052 ms without the harness's 10.984 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 0.800 ms without the harness's 7.662 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 0.747 ms without the harness's 3.371 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 777 bytes  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 2.110 ms without the harness's 8.853 ms  
queryFrames: network-metadata-1000: changes; full 1, changes-only 15, not raised 0, skipped callbacks 0  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 3.180 ms without the harness's 12.512 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 1.296 ms without the harness's 3.524 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 790 bytes  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 2.786 ms without the harness's 16.338 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 792 bytes  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 2.687 ms without the harness's 10.511 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 789 bytes  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 2.390 ms without the harness's 8.617 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 787 bytes  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 2.434 ms without the harness's 8.773 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 788 bytes  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 2.324 ms without the harness's 10.550 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 792 bytes  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 2.232 ms without the harness's 8.714 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 2.088 ms without the harness's 8.535 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 2.487 ms without the harness's 13.171 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37830 bytes  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 16.607 ms without the harness's 3.732 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37873 bytes  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 5.727 ms without the harness's 3.374 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37913 bytes  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 20.065 ms without the harness's 3.962 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37914 bytes  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 15.990 ms without the harness's 11.304 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38023 bytes  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 22.058 ms without the harness's 6.039 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38005 bytes  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 19.341 ms without the harness's 2.666 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38008 bytes  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 20.276 ms without the harness's 2.872 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38131 bytes  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 14.825 ms without the harness's 2.274 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38046 bytes  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 16.185 ms without the harness's 8.511 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38197 bytes  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 18.668 ms without the harness's 3.779 ms  
queryFrames: limit-1000: changes; full 1, changes-only 20, not raised 0, skipped callbacks 0  
outcome: completed

Per callback, medians with [min–max]. Wall and CPU in ms; alloc in KB.

*GREF peak* is the highest .NET-side JNI global reference count seen during the callback (sampled after each
document), as an absolute count: **what an app sees**, since an app never forces the settles this benchmark
does. *Peak over settled* is that peak minus the count at the last settle point (forced .NET and Java GC).
Subtracting removes only the references that survive a full GC; references earlier callbacks left for the GC
since that settle are still included, so the figure grows with the number of callbacks since the settle.
Cadence: a settle before listening, after the initial snapshot, and after every 5th update in the query phases; every 12th update in the single-document phase; every update in the warmup. *Update, after a settle* rows are the updates that come
straight after a settle point; *update* rows are the rest. The .NET counter excludes ~435 cached
java.lang.Class references that ART's own table (below) includes.
The *local*, *local-metadata*, *churn*, *network*, *network-metadata*, *limit* rows are the
opt-in pattern phases, their kinds the steps a snapshot came from (the run file's `patterns:` line says what
each did, and its `event:` lines how each snapshot of the query reached the listener). A *not-raised* row is of
frames the app was not shown: Peerless applied them to the result it keeps and called nobody. A callback straight
after a settle point is counted with the rest of its kind here; `scripts/compare-android.py` keeps those apart.
A bulk or pattern kind whose callbacks arrived as both kinds of frame has a row for each, named for it
(*trickle, changes-only* and *trickle, full*), by the run file's `bulk:` and `event:` lines.

| phase | docs | kind | n | values | wall ms | main-thread CPU ms | GC pause ms | gen0 GCs | alloc KB | GREF peak | peak over settled | write→done ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 2.9 [2.9–2.9] | 2.9 [2.9–2.9] | 0.0 [0.0–0.0] | 0 | 36 | 85.0 [85.0–85.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.8 [0.3–1.0] | 0.8 [0.3–0.9] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 57 |
| query | 10 | initial | 1 | 440 | 0.7 [0.7–0.7] | 0.7 [0.7–0.7] | 0.0 [0.0–0.0] | 0 | 36 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 0.8 [0.6–1.1] | 0.8 [0.6–1.1] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 15 |
| query | 10 | update | 16 | 440 | 0.8 [0.2–1.1] | 0.8 [0.2–1.1] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 17 |
| query | 100 | initial | 1 | 4400 | 5.5 [5.5–5.5] | 5.5 [5.5–5.5] | 0.0 [0.0–0.0] | 0 | 345 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 0.8 [0.7–1.2] | 0.8 [0.7–1.2] | 0.0 [0.0–0.0] | 0 | 6 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 80 |
| query | 100 | update | 16 | 4400 | 1.0 [0.4–1.2] | 1.0 [0.4–1.2] | 0.0 [0.0–0.0] | 0 | 6 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 74 |
| query | 500 | initial | 1 | 22000 | 34.0 [34.0–34.0] | 33.0 [33.0–33.0] | 0.0 [0.0–0.0] | 0 | 1724 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 0.7 [0.6–1.8] | 0.7 [0.5–1.8] | 0.0 [0.0–0.0] | 0 | 9 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 156 |
| query | 500 | update | 16 | 22000 | 0.8 [0.6–1.9] | 0.8 [0.6–1.8] | 0.0 [0.0–0.0] | 0 | 9 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 158 |
| query | 1000 | initial | 1 | 44000 | 39.5 [39.5–39.5] | 38.9 [38.9–38.9] | 0.0 [0.0–0.0] | 0 | 3449 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1.5 [0.6–2.2] | 1.5 [0.6–2.1] | 0.0 [0.0–0.0] | 0 | 13 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 459 |
| query | 1000 | update | 16 | 44000 | 1.4 [0.3–2.4] | 1.4 [0.3–2.3] | 0.0 [0.0–0.0] | 0 | 13 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 291 |
| document | 1 | initial | 1 | 44 | 1.3 [1.3–1.3] | 1.2 [1.2–1.2] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.3 [0.2–0.4] | 0.3 [0.2–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 14 |
| document | 1 | update | 45 | 44 | 0.5 [0.1–0.9] | 0.5 [0.1–0.7] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 50.3 [50.3–50.3] | 49.0 [49.0–49.0] | 0.0 [0.0–0.0] | 0 | 3449 | 86.0 [86.0–86.0] | 3.0 [3.0–3.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 30.9 [22.5–44.2] | 30.5 [22.1–43.4] | 0.0 [0.0–13.1] | 0 | 872 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 251 |
| bulk | 1000 | update-750, changes-only | 5 | 44000 | 70.0 [60.4–72.7] | 68.5 [59.1–70.7] | 0.0 [0.0–12.6] | 0 | 2594 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 333 |
| bulk | 1000 | update-750, full | 15 | 44000 | 46.6 [31.5–53.2] | 45.6 [31.0–51.9] | 0.0 [0.0–15.4] | 0 | 3449 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 326 |
| bulk | 1000 | update-1000, changes-only | 4 | 44000 | 75.5 [74.2–77.6] | 73.7 [72.7–75.8] | 0.0 [0.0–0.0] | 0 | 3456 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 345 |
| bulk | 1000 | update-1000, full | 16 | 44000 | 52.8 [37.5–68.9] | 50.8 [36.7–62.1] | 12.7 [9.9–19.4] | 1 | 3449 | 86.0 [69.0–86.0] | 0.0 [-17.0–0.0] | 310 |
| local | 1000 | initial | 1 | 44000 | 48.4 [48.4–48.4] | 47.3 [47.3–47.3] | 0.0 [0.0–0.0] | 0 | 3449 | 91.0 [91.0–91.0] | 8.0 [8.0–8.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 1.0 [0.6–1.4] | 1.0 [0.6–1.1] | 0.0 [0.0–0.0] | 0 | 13 | 95.0 [93.0–98.0] | 4.0 [2.0–7.0] |  |
| local | 1000 | not-raised | 30 | 0 | 14.5 [0.6–26.3] | 14.3 [0.5–25.6] | 0.0 [0.0–9.6] | 0 | 182 | 94.0 [93.0–98.0] | 2.0 [1.0–7.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 15.9 [12.5–20.0] | 15.4 [11.4–19.5] | 0.0 [0.0–0.0] | 0 | 182 | 94.0 [93.0–96.0] | 2.0 [1.0–4.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 37.2 [29.2–45.6] | 36.1 [28.3–44.6] | 0.0 [0.0–12.9] | 0 | 872 | 94.0 [93.0–95.0] | 2.0 [1.0–3.0] |  |
| local | 1000 | write-750, changes-only | 1 | 44000 | 78.6 [78.6–78.6] | 76.9 [76.9–76.9] | 0.0 [0.0–0.0] | 0 | 2595 | 93.0 [93.0–93.0] | 1.0 [1.0–1.0] |  |
| local | 1000 | write-750, full | 9 | 44000 | 73.6 [63.9–84.3] | 72.5 [62.8–82.9] | 8.0 [0.0–14.9] | 1 | 3449 | 93.0 [93.0–94.0] | 1.0 [1.0–2.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 38.4 [38.4–38.4] | 38.1 [38.1–38.1] | 0.0 [0.0–0.0] | 0 | 3464 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 0.8 [0.2–1.2] | 0.8 [0.2–1.1] | 0.0 [0.0–0.0] | 0 | 13 | 95.0 [93.0–97.0] | 3.0 [1.0–5.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 1.1 [0.4–1.2] | 1.0 [0.4–1.2] | 0.0 [0.0–0.0] | 0 | 13 | 95.0 [93.0–97.0] | 3.0 [1.0–5.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 10.1 [3.1–14.8] | 9.9 [3.1–14.0] | 0.0 [0.0–0.0] | 0 | 183 | 94.0 [93.0–96.0] | 2.0 [1.0–4.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 16.2 [12.6–17.4] | 15.9 [12.4–17.1] | 0.0 [0.0–0.0] | 0 | 183 | 94.0 [93.0–96.0] | 2.0 [1.0–4.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 28.2 [22.6–30.7] | 27.7 [22.5–30.2] | 0.0 [0.0–6.8] | 0 | 876 | 93.5 [93.0–94.0] | 1.5 [1.0–2.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 24.9 [19.2–40.3] | 24.3 [19.1–39.8] | 0.0 [0.0–14.4] | 0 | 876 | 93.0 [92.0–94.0] | 1.0 [0.0–2.0] |  |
| local-metadata | 1000 | write-750, changes-only | 3 | 44000 | 74.3 [65.7–75.1] | 73.0 [64.4–73.5] | 11.3 [0.0–14.3] | 1 | 2606 | 93.0 [93.0–93.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | write-750, full | 7 | 44000 | 43.0 [38.2–64.1] | 39.7 [36.2–58.2] | 0.0 [0.0–17.4] | 0 | 3464 | 93.0 [93.0–93.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | ack-750, changes-only | 2 | 44000 | 66.6 [60.6–72.7] | 65.6 [59.6–71.5] | 12.2 [7.2–17.3] | 1 | 2606 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |
| local-metadata | 1000 | ack-750, full | 8 | 44000 | 41.7 [26.1–50.8] | 40.9 [25.7–49.0] | 4.9 [0.0–13.3] | 0 | 3464 | 92.5 [92.0–93.0] | 0.5 [0.0–1.0] |  |
| churn | 1000 | initial | 1 | 44000 | 38.6 [38.6–38.6] | 35.0 [35.0–35.0] | 0.0 [0.0–0.0] | 0 | 3449 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| churn | 1000 | churn, changes-only | 10 | 44000 | 73.4 [59.0–98.4] | 72.4 [58.3–96.8] | 4.8 [0.0–17.5] | 0 | 3456 | 92.0 [74.0–92.0] | 0.0 [-18.0–0.0] |  |
| churn | 1000 | churn, full | 26 | 44000 | 40.1 [24.3–50.6] | 39.6 [23.9–50.0] | 9.7 [0.0–18.0] | 1 | 3449 | 92.0 [74.0–92.0] | 0.0 [-18.0–0.0] |  |
| churn | 1000 | trickle, changes-only | 44 | 44000 | 1.0 [0.3–1.4] | 1.0 [0.3–1.3] | 0.0 [0.0–0.0] | 0 | 13 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | trickle, full | 4 | 44000 | 40.2 [32.2–45.9] | 39.4 [32.0–45.3] | 6.2 [0.0–13.1] | 0 | 3449 | 83.0 [74.0–92.0] | -9.0 [-18.0–0.0] |  |
| network | 1000 | initial | 1 | 44000 | 38.8 [38.8–38.8] | 38.1 [38.1–38.1] | 0.0 [0.0–0.0] | 0 | 3456 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| network | 1000 | update | 5 | 44000 | 1.0 [0.8–1.2] | 0.9 [0.7–1.2] | 0.0 [0.0–0.0] | 0 | 13 | 98.0 [94.0–102.0] | 6.0 [2.0–10.0] | 174 |
| network-metadata | 1000 | initial | 1 | 44000 | 36.6 [36.6–36.6] | 36.0 [36.0–36.0] | 0.0 [0.0–0.0] | 0 | 3472 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 0.4 [0.3–1.8] | 0.4 [0.3–1.7] | 0.0 [0.0–0.0] | 0 | 47 | 96.0 [94.0–98.0] | 4.0 [2.0–6.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 0.3 [0.1–1.0] | 0.3 [0.1–1.0] | 0.0 [0.0–0.0] | 0 | 47 | 96.0 [94.0–98.0] | 4.0 [2.0–6.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 1.1 [0.3–1.2] | 1.1 [0.3–1.2] | 0.0 [0.0–0.0] | 0 | 13 | 96.0 [94.0–98.0] | 4.0 [2.0–6.0] | 170 |
| limit | 1000 | initial | 1 | 44000 | 35.8 [35.8–35.8] | 34.9 [34.9–34.9] | 0.0 [0.0–0.0] | 0 | 3449 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 1.4 [0.6–1.9] | 1.4 [0.6–1.8] | 0.0 [0.0–0.0] | 0 | 13 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 17.0 [5.1–21.2] | 16.8 [5.1–20.8] | 0.0 [0.0–0.0] | 0 | 185 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.03 | 0.97 | 1.90 | 1.01 | 2.92 |
| warmup | 10 | update, after a settle | 0.7 | 0.42 | 0.41 | 0.56 | 0.20 | 0.77 |
| query | 10 | initial | 7.1 | 0.34 | 0.34 | 0.54 | 0.15 | 0.69 |
| query | 10 | update, after a settle | 0.7 | 0.58 | 0.56 | 0.66 | 0.17 | 0.83 |
| query | 10 | update | 0.7 | 0.49 | 0.48 | 0.61 | 0.16 | 0.83 |
| query | 100 | initial | 70.8 | 3.93 | 3.84 | 4.31 | 1.23 | 5.54 |
| query | 100 | update, after a settle | 0.7 | 0.42 | 0.41 | 0.56 | 0.20 | 0.77 |
| query | 100 | update | 0.7 | 0.63 | 0.59 | 0.77 | 0.25 | 1.04 |
| query | 500 | initial | 355.9 | 26.65 | 25.84 | 27.70 | 6.31 | 34.01 |
| query | 500 | update, after a settle | 0.7 | 0.38 | 0.36 | 0.52 | 0.20 | 0.72 |
| query | 500 | update | 0.7 | 0.38 | 0.37 | 0.52 | 0.29 | 0.82 |
| query | 1000 | initial | 713.4 | 29.05 | 28.52 | 30.18 | 9.33 | 39.52 |
| query | 1000 | update, after a settle | 0.7 | 0.95 | 0.94 | 1.17 | 0.36 | 1.52 |
| query | 1000 | update | 0.7 | 0.85 | 0.84 | 1.01 | 0.37 | 1.37 |
| document | 1 | initial | 0.7 | 0.45 | 0.41 | 1.12 | 0.15 | 1.27 |
| document | 1 | update, after a settle | 0.7 | 0.13 | 0.13 | 0.18 | 0.08 | 0.27 |
| document | 1 | update | 0.7 | 0.28 | 0.27 | 0.36 | 0.14 | 0.51 |
| bulk | 1000 | initial | 712.4 | 39.45 | 38.27 | 40.69 | 9.65 | 50.34 |
| bulk | 1000 | update-250 | 179.2 | 22.80 | 22.37 | 23.01 | 3.89 | 30.94 |
| bulk | 1000 | update-750, changes-only | 538.0 | 56.58 | 55.48 | 56.78 | 9.42 | 69.96 |
| bulk | 1000 | update-750, full | 712.4 | 30.34 | 29.27 | 30.57 | 10.88 | 46.64 |
| bulk | 1000 | update-1000, changes-only | 717.0 | 68.04 | 66.44 | 68.24 | 7.83 | 75.45 |
| bulk | 1000 | update-1000, full | 712.4 | 31.38 | 30.54 | 31.68 | 21.95 | 52.76 |
| local | 1000 | initial | 713.4 | 37.76 | 36.80 | 38.90 | 9.51 | 48.41 |
| local | 1000 | write-1 | 0.7 | 0.76 | 0.76 | 0.80 | 0.20 | 1.01 |
| local | 1000 | not-raised | 35.9 | 13.04 | 12.81 | 13.12 | 1.19 | 14.54 |
| local | 1000 | write-50 | 35.9 | 15.12 | 14.50 | 15.19 | 0.81 | 15.89 |
| local | 1000 | write-250 | 179.3 | 30.11 | 29.84 | 30.23 | 3.07 | 37.21 |
| local | 1000 | write-750, changes-only | 538.5 | 73.41 | 71.66 | 73.55 | 5.08 | 78.63 |
| local | 1000 | write-750, full | 713.4 | 60.21 | 59.08 | 60.46 | 14.63 | 73.63 |
| local-metadata | 1000 | initial | 722.1 | 27.91 | 27.65 | 28.91 | 9.49 | 38.40 |
| local-metadata | 1000 | write-1 | 0.8 | 0.53 | 0.54 | 0.58 | 0.16 | 0.75 |
| local-metadata | 1000 | ack-1 | 0.8 | 0.68 | 0.66 | 0.76 | 0.28 | 1.09 |
| local-metadata | 1000 | write-50 | 36.3 | 9.56 | 9.36 | 9.62 | 0.69 | 10.11 |
| local-metadata | 1000 | ack-50 | 36.3 | 14.37 | 14.13 | 14.46 | 1.18 | 16.18 |
| local-metadata | 1000 | write-250 | 181.5 | 24.86 | 24.31 | 25.00 | 2.54 | 28.22 |
| local-metadata | 1000 | ack-250 | 181.5 | 21.62 | 21.09 | 21.73 | 2.91 | 24.91 |
| local-metadata | 1000 | write-750, changes-only | 545.3 | 56.54 | 55.12 | 56.75 | 18.37 | 74.32 |
| local-metadata | 1000 | write-750, full | 722.1 | 31.29 | 29.14 | 31.56 | 9.90 | 42.97 |
| local-metadata | 1000 | ack-750, changes-only | 545.0 | 49.39 | 48.46 | 49.52 | 17.13 | 66.65 |
| local-metadata | 1000 | ack-750, full | 722.1 | 26.32 | 25.77 | 26.52 | 12.89 | 41.68 |
| churn | 1000 | initial | 713.4 | 26.32 | 22.96 | 27.45 | 11.18 | 38.63 |
| churn | 1000 | churn, changes-only | 718.0 | 61.22 | 59.81 | 61.42 | 12.25 | 73.38 |
| churn | 1000 | churn, full | 713.4 | 23.85 | 23.47 | 24.07 | 16.62 | 40.07 |
| churn | 1000 | trickle, changes-only | 0.7 | 0.67 | 0.66 | 0.75 | 0.23 | 1.00 |
| churn | 1000 | trickle, full | 713.4 | 25.10 | 24.69 | 25.35 | 14.53 | 40.17 |
| network | 1000 | initial | 715.3 | 27.95 | 27.43 | 28.77 | 10.06 | 38.83 |
| network | 1000 | update | 0.7 | 0.65 | 0.61 | 0.80 | 0.24 | 1.04 |
| network-metadata | 1000 | initial | 724.1 | 24.80 | 24.40 | 25.99 | 10.60 | 36.58 |
| network-metadata | 1000 | offline | 0.0 | 0.06 | 0.06 | 0.11 | 0.26 | 0.38 |
| network-metadata | 1000 | online | 0.0 | 0.04 | 0.04 | 0.12 | 0.18 | 0.30 |
| network-metadata | 1000 | update | 0.8 | 0.58 | 0.59 | 0.67 | 0.29 | 1.09 |
| limit | 1000 | initial | 713.4 | 23.74 | 23.17 | 25.15 | 10.61 | 35.76 |
| limit | 1000 | enter-1 | 0.8 | 1.04 | 1.04 | 1.14 | 0.28 | 1.38 |
| limit | 1000 | enter-50 | 37.1 | 15.78 | 15.59 | 15.87 | 1.06 | 16.98 |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 0

Partial snapshots skipped: 0

## Settled references (after forced .NET + Java GC)

| phase | docs | point | GREF | weak GREF | surfaced peers |
|---|---:|---|---:|---:|---:|
| warmup | 10 | before-listen | 76 | 0 | 23 |
| warmup | 10 | after-initial | 85 | 0 | 26 |
| warmup | 10 | after-update-1 | 85 | 0 | 26 |
| warmup | 10 | after-update-2 | 85 | 0 | 26 |
| warmup | 10 | after-update-3 | 85 | 0 | 26 |
| warmup | 10 | after-remove | 82 | 0 | 23 |
| query | 10 | before-listen | 82 | 0 | 23 |
| query | 10 | after-initial | 85 | 0 | 26 |
| query | 10 | after-update-5 | 85 | 0 | 26 |
| query | 10 | after-update-10 | 85 | 0 | 26 |
| query | 10 | after-update-15 | 85 | 0 | 26 |
| query | 10 | after-update-20 | 85 | 0 | 26 |
| query | 10 | after-remove | 82 | 0 | 23 |
| query | 100 | before-listen | 82 | 0 | 23 |
| query | 100 | after-initial | 85 | 0 | 26 |
| query | 100 | after-update-5 | 85 | 0 | 26 |
| query | 100 | after-update-10 | 85 | 0 | 26 |
| query | 100 | after-update-15 | 85 | 0 | 26 |
| query | 100 | after-update-20 | 85 | 0 | 26 |
| query | 100 | after-remove | 82 | 0 | 23 |
| query | 500 | before-listen | 82 | 0 | 23 |
| query | 500 | after-initial | 85 | 0 | 26 |
| query | 500 | after-update-5 | 85 | 0 | 26 |
| query | 500 | after-update-10 | 85 | 0 | 26 |
| query | 500 | after-update-15 | 85 | 0 | 26 |
| query | 500 | after-update-20 | 85 | 0 | 26 |
| query | 500 | after-remove | 82 | 0 | 23 |
| query | 1000 | before-listen | 82 | 0 | 23 |
| query | 1000 | after-initial | 85 | 0 | 26 |
| query | 1000 | after-update-5 | 85 | 0 | 26 |
| query | 1000 | after-update-10 | 85 | 0 | 26 |
| query | 1000 | after-update-15 | 85 | 0 | 26 |
| query | 1000 | after-update-20 | 85 | 0 | 26 |
| query | 1000 | after-remove | 82 | 0 | 23 |
| document | 1 | before-listen | 82 | 0 | 23 |
| document | 1 | after-initial | 86 | 0 | 26 |
| document | 1 | after-update-12 | 86 | 0 | 26 |
| document | 1 | after-update-24 | 86 | 0 | 26 |
| document | 1 | after-update-36 | 86 | 0 | 26 |
| document | 1 | after-update-48 | 86 | 0 | 26 |
| document | 1 | after-remove | 83 | 0 | 23 |
| bulk | 1000 | before-listen | 83 | 0 | 23 |
| bulk | 1000 | after-initial | 86 | 0 | 26 |
| bulk | 1000 | after-update-5 | 86 | 0 | 26 |
| bulk | 1000 | after-update-10 | 86 | 0 | 26 |
| bulk | 1000 | after-update-15 | 86 | 0 | 26 |
| bulk | 1000 | after-update-20 | 86 | 0 | 26 |
| bulk | 1000 | after-update-25 | 86 | 0 | 26 |
| bulk | 1000 | after-update-30 | 86 | 0 | 26 |
| bulk | 1000 | after-update-35 | 86 | 0 | 26 |
| bulk | 1000 | after-update-40 | 86 | 0 | 26 |
| bulk | 1000 | after-update-45 | 86 | 0 | 26 |
| bulk | 1000 | after-update-50 | 86 | 0 | 26 |
| bulk | 1000 | after-update-55 | 86 | 0 | 26 |
| bulk | 1000 | after-update-60 | 86 | 0 | 26 |
| bulk | 1000 | after-remove | 83 | 0 | 23 |
| local | 1000 | before-listen | 83 | 0 | 23 |
| local | 1000 | after-initial | 91 | 0 | 29 |
| local | 1000 | after-step-20 | 92 | 0 | 29 |
| local | 1000 | after-step-40 | 92 | 0 | 29 |
| local | 1000 | after-step-60 | 92 | 0 | 29 |
| local | 1000 | after-step-80 | 92 | 0 | 29 |
| local | 1000 | after-remove | 88 | 0 | 25 |
| local-metadata | 1000 | before-listen | 87 | 0 | 24 |
| local-metadata | 1000 | after-initial | 92 | 0 | 29 |
| local-metadata | 1000 | after-step-20 | 92 | 0 | 29 |
| local-metadata | 1000 | after-step-40 | 92 | 0 | 29 |
| local-metadata | 1000 | after-step-60 | 92 | 0 | 29 |
| local-metadata | 1000 | after-step-80 | 92 | 0 | 29 |
| local-metadata | 1000 | after-remove | 88 | 0 | 25 |
| churn | 1000 | before-listen | 87 | 0 | 24 |
| churn | 1000 | after-initial | 92 | 0 | 29 |
| churn | 1000 | after-step-42 | 92 | 0 | 29 |
| churn | 1000 | after-step-84 | 92 | 0 | 29 |
| churn | 1000 | after-remove | 88 | 0 | 25 |
| network | 1000 | before-listen | 87 | 0 | 24 |
| network | 1000 | after-initial | 92 | 0 | 29 |
| network | 1000 | after-step-15 | 92 | 0 | 29 |
| network | 1000 | after-remove | 88 | 0 | 25 |
| network-metadata | 1000 | before-listen | 87 | 0 | 24 |
| network-metadata | 1000 | after-initial | 92 | 0 | 29 |
| network-metadata | 1000 | after-step-15 | 92 | 0 | 29 |
| network-metadata | 1000 | after-remove | 88 | 0 | 25 |
| limit | 1000 | before-listen | 87 | 0 | 24 |
| limit | 1000 | after-initial | 92 | 0 | 29 |
| limit | 1000 | after-step-10 | 92 | 0 | 29 |
| limit | 1000 | after-step-20 | 92 | 0 | 29 |
| limit | 1000 | after-remove | 88 | 0 | 25 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 633 | 122 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| warmup | 10 | after-initial-unsettled | 637 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| warmup | 10 | after-initial | 637 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| warmup | 10 | after-update-1 | 637 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| warmup | 10 | after-update-2 | 637 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| warmup | 10 | after-update-3 | 637 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| warmup | 10 | after-remove | 634 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10 | before-listen | 634 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10 | after-initial-unsettled | 637 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10 | after-initial | 637 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10 | after-update-5 | 637 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10 | after-update-10 | 637 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10 | after-update-15 | 637 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10 | after-update-20 | 637 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10 | after-remove | 628 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | before-listen | 628 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-initial-unsettled | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-initial | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-5 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-10 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-15 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-20 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-remove | 628 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | before-listen | 628 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial-unsettled | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-5 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-10 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-15 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-20 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-remove | 628 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | before-listen | 628 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial-unsettled | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-5 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-10 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-15 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-20 | 631 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 628 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 628 | 121 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 629 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | before-listen | 629 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial-unsettled | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-5 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-10 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-15 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-20 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-25 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-30 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-35 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-40 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-45 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-50 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-55 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-60 | 632 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-remove | 629 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | before-listen | 629 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-initial-unsettled | 637 | 125 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-initial | 636 | 125 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-20 | 637 | 91 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-40 | 637 | 91 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-60 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-80 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-remove | 633 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | before-listen | 632 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-initial-unsettled | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-initial | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-20 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-40 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-60 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-80 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-remove | 633 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | before-listen | 632 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-initial-unsettled | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-initial | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-step-42 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-step-84 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-remove | 633 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | before-listen | 632 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-initial-unsettled | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-initial | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-step-15 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-remove | 633 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | before-listen | 632 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-initial-unsettled | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-initial | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-step-15 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-remove | 633 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | before-listen | 632 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-initial-unsettled | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-initial | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-step-10 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-step-20 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-remove | 633 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
