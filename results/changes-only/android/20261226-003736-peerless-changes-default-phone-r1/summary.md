# peerless-changes summary

mode: peerless-changes  
launchId: 19cbc0ab9dbb4adfb63cd89f321a7105  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 5.859 ms without the harness's 11.901 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 759 bytes  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 759 bytes  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 5.083 ms without the harness's 8.488 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 761 bytes  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 4.676 ms without the harness's 14.132 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 758 bytes  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 758 bytes  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 4.905 ms without the harness's 14.030 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 756 bytes  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 756 bytes  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 4.578 ms without the harness's 8.383 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 757 bytes  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 757 bytes  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 14.420 ms without the harness's 8.149 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 761 bytes  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 4.012 ms without the harness's 11.366 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 4.023 ms without the harness's 10.462 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 4.038 ms without the harness's 10.751 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 764 bytes  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 4.562 ms without the harness's 8.615 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 36.518 ms without the harness's 3.236 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 30.834 ms without the harness's 2.998 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36891 bytes  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36891 bytes  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 34.877 ms without the harness's 4.369 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36791 bytes  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36791 bytes  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 38.917 ms without the harness's 3.814 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 30.114 ms without the harness's 3.367 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 34.194 ms without the harness's 2.705 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36893 bytes  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36893 bytes  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 33.461 ms without the harness's 2.776 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36793 bytes  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36793 bytes  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 35.989 ms without the harness's 4.566 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36743 bytes  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36743 bytes  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 31.038 ms without the harness's 4.313 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36748 bytes  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36748 bytes  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 34.476 ms without the harness's 3.481 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 62.275 ms without the harness's 3.834 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 61.896 ms without the harness's 3.462 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 184340 bytes  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 184340 bytes  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 60.703 ms without the harness's 1.719 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183833 bytes  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183833 bytes  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 52.060 ms without the harness's 2.372 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 65.854 ms without the harness's 2.502 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 57.195 ms without the harness's 2.942 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 184340 bytes  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 184340 bytes  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 53.830 ms without the harness's 11.414 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183833 bytes  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183833 bytes  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 58.528 ms without the harness's 2.769 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 65.748 ms without the harness's 3.416 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 63.155 ms without the harness's 2.565 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 551437 bytes  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 82.339 ms without the harness's 2.300 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 730480 bytes  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 78.350 ms without the harness's 2.049 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 77.082 ms without the harness's 2.250 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 84.907 ms without the harness's 2.191 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 84.149 ms without the harness's 1.732 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 71.723 ms without the harness's 2.198 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 71.375 ms without the harness's 1.674 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 68.616 ms without the harness's 3.220 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 70.378 ms without the harness's 1.912 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 76.378 ms without the harness's 3.644 ms  
queryFrames: local-1000: changes; full 10, changes-only 31, not raised 30, skipped callbacks 30  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 739480 bytes  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 3.007 ms without the harness's 7.519 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 2.431 ms without the harness's 12.727 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 3.861 ms without the harness's 22.128 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 4.068 ms without the harness's 21.586 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 3.524 ms without the harness's 31.433 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 4.019 ms without the harness's 21.537 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 3.400 ms without the harness's 19.518 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 4.039 ms without the harness's 18.455 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 2.732 ms without the harness's 16.521 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 3.199 ms without the harness's 11.968 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 33.000 ms without the harness's 9.585 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 29.569 ms without the harness's 6.504 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37341 bytes  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37341 bytes  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 26.319 ms without the harness's 7.434 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37241 bytes  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37241 bytes  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 27.735 ms without the harness's 6.364 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 28.640 ms without the harness's 7.151 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 7.261 ms without the harness's 6.162 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37343 bytes  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37343 bytes  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 20.518 ms without the harness's 14.286 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37243 bytes  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37243 bytes  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 17.282 ms without the harness's 5.532 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37193 bytes  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37193 bytes  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 15.636 ms without the harness's 5.774 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37198 bytes  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37198 bytes  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 18.499 ms without the harness's 5.334 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 55.525 ms without the harness's 7.261 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 52.617 ms without the harness's 15.276 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 51.353 ms without the harness's 5.735 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 69.464 ms without the harness's 4.309 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 48.368 ms without the harness's 5.328 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 49.664 ms without the harness's 12.250 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 41.003 ms without the harness's 5.576 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 52.029 ms without the harness's 4.180 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 40.203 ms without the harness's 5.059 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 44.443 ms without the harness's 5.170 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558187 bytes  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 100.818 ms without the harness's 4.190 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558437 bytes  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 98.425 ms without the harness's 3.440 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 750 changes; 558432 bytes  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 108.051 ms without the harness's 4.150 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 71.399 ms without the harness's 3.888 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 89.294 ms without the harness's 4.352 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558437 bytes  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 91.282 ms without the harness's 18.514 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 77.460 ms without the harness's 4.054 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 750 changes; 557680 bytes  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 110.008 ms without the harness's 4.341 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 81.977 ms without the harness's 4.601 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 102.025 ms without the harness's 5.790 ms  
queryFrames: local-metadata-1000: changes; full 16, changes-only 65, not raised 0, skipped callbacks 0  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 74.897 ms without the harness's 2.176 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 39.134 ms without the harness's 2.558 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 69.373 ms without the harness's 1.745 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 41.926 ms without the harness's 2.331 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 43.866 ms without the harness's 2.158 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 70.686 ms without the harness's 1.502 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 35.927 ms without the harness's 2.043 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 36.724 ms without the harness's 2.414 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 38.226 ms without the harness's 2.232 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 46.812 ms without the harness's 1.847 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 63.204 ms without the harness's 1.911 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 41.353 ms without the harness's 2.293 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 48.594 ms without the harness's 1.800 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 38.650 ms without the harness's 2.104 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 45.127 ms without the harness's 2.175 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 75.234 ms without the harness's 1.655 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 52.295 ms without the harness's 2.861 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 44.566 ms without the harness's 1.988 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 35.406 ms without the harness's 2.283 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 50.212 ms without the harness's 1.630 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 0.912 ms without the harness's 1.374 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 2.263 ms without the harness's 3.173 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 1.506 ms without the harness's 9.857 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 2.541 ms without the harness's 22.642 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 1.770 ms without the harness's 7.598 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 2.460 ms without the harness's 9.510 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 2.222 ms without the harness's 9.457 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 762 bytes  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 1.920 ms without the harness's 9.174 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 1.848 ms without the harness's 10.202 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 1.698 ms without the harness's 10.791 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 1.961 ms without the harness's 25.771 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 2.300 ms without the harness's 8.128 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 1.763 ms without the harness's 10.338 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 2.384 ms without the harness's 8.615 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 1.115 ms without the harness's 2.835 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 2.039 ms without the harness's 10.696 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 1.978 ms without the harness's 12.407 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 2.064 ms without the harness's 11.205 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 0.925 ms without the harness's 2.949 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 2.384 ms without the harness's 11.472 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 1.836 ms without the harness's 8.673 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 2.314 ms without the harness's 9.802 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 83.078 ms without the harness's 1.883 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 25.111 ms without the harness's 2.316 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 63.656 ms without the harness's 1.475 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 52.457 ms without the harness's 3.115 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 46.753 ms without the harness's 1.674 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 76.889 ms without the harness's 2.505 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 56.030 ms without the harness's 2.050 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 35.608 ms without the harness's 13.815 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 40.109 ms without the harness's 2.447 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 40.879 ms without the harness's 1.965 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 81.569 ms without the harness's 1.350 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 33.640 ms without the harness's 2.167 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 48.827 ms without the harness's 1.844 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 48.939 ms without the harness's 2.498 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 42.444 ms without the harness's 14.599 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 76.045 ms without the harness's 2.290 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 32.318 ms without the harness's 2.247 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 38.517 ms without the harness's 1.963 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 46.497 ms without the harness's 1.482 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 44.036 ms without the harness's 1.855 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 1.041 ms without the harness's 2.531 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 1.053 ms without the harness's 2.374 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 1.070 ms without the harness's 3.153 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 1.811 ms without the harness's 9.501 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 1.573 ms without the harness's 9.648 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 1.844 ms without the harness's 11.250 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 2.213 ms without the harness's 11.243 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 762 bytes  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 1.914 ms without the harness's 10.874 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 2.010 ms without the harness's 21.499 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 2.160 ms without the harness's 9.451 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 2.069 ms without the harness's 11.398 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 1.857 ms without the harness's 11.933 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 1.869 ms without the harness's 10.178 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 1.708 ms without the harness's 10.929 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 1.959 ms without the harness's 10.160 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 2.439 ms without the harness's 11.587 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 1.959 ms without the harness's 9.012 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 1.772 ms without the harness's 8.856 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 2.015 ms without the harness's 8.655 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 1.826 ms without the harness's 24.400 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 1.773 ms without the harness's 8.620 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 2.287 ms without the harness's 9.715 ms  
queryFrames: churn-1000: changes; full 31, changes-only 54, not raised 0, skipped callbacks 0  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 732480 bytes  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 1: events 1-1; callback-thread CPU 1.903 ms without the harness's 0.295 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 1: events 2-2; callback-thread CPU 1.597 ms without the harness's 0.330 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: network 1000 update 1: events 3-3; callback-thread CPU 1.737 ms without the harness's 13.752 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 2: events 4-4; callback-thread CPU 1.004 ms without the harness's 0.155 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 2: events 5-5; callback-thread CPU 1.512 ms without the harness's 0.304 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: network 1000 update 2: events 6-6; callback-thread CPU 2.122 ms without the harness's 10.489 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 3: events 7-7; callback-thread CPU 1.061 ms without the harness's 0.162 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 3: events 8-8; callback-thread CPU 1.183 ms without the harness's 0.231 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: network 1000 update 3: events 9-9; callback-thread CPU 1.937 ms without the harness's 11.772 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.788 ms without the harness's 0.131 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 4: events 11-11; callback-thread CPU 1.444 ms without the harness's 0.304 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: network 1000 update 4: events 12-12; callback-thread CPU 2.392 ms without the harness's 12.672 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.954 ms without the harness's 0.134 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 5: events 14-14; callback-thread CPU 1.548 ms without the harness's 0.279 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: network 1000 update 5: events 15-15; callback-thread CPU 1.785 ms without the harness's 10.724 ms  
queryFrames: network-1000: changes; full 1, changes-only 5, not raised 0, skipped callbacks 0  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 741480 bytes  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 2.577 ms without the harness's 12.497 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 2.254 ms without the harness's 12.189 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 1.736 ms without the harness's 12.421 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 1.195 ms without the harness's 11.035 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 1.715 ms without the harness's 13.483 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 2.216 ms without the harness's 9.859 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 0.484 ms without the harness's 3.401 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 1.463 ms without the harness's 9.337 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 1.302 ms without the harness's 7.217 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 0.674 ms without the harness's 9.561 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 0.538 ms without the harness's 1.467 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 774 bytes  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 1.625 ms without the harness's 10.212 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 0.793 ms without the harness's 8.854 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 1.879 ms without the harness's 11.948 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 777 bytes  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 1.777 ms without the harness's 8.749 ms  
queryFrames: network-metadata-1000: changes; full 1, changes-only 15, not raised 0, skipped callbacks 0  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 0.841 ms without the harness's 2.222 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 2.384 ms without the harness's 15.957 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 790 bytes  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 3.020 ms without the harness's 14.817 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 792 bytes  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 2.406 ms without the harness's 8.025 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 789 bytes  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 3.129 ms without the harness's 9.691 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 787 bytes  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 0.880 ms without the harness's 1.708 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 788 bytes  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 0.699 ms without the harness's 1.677 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 792 bytes  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 2.300 ms without the harness's 9.261 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 1.824 ms without the harness's 10.542 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 2.637 ms without the harness's 15.087 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37830 bytes  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 15.712 ms without the harness's 4.145 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37873 bytes  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 4.253 ms without the harness's 1.899 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37913 bytes  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 16.584 ms without the harness's 4.271 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37914 bytes  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 22.324 ms without the harness's 10.533 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38023 bytes  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 14.431 ms without the harness's 3.605 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38005 bytes  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 9.836 ms without the harness's 5.935 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38008 bytes  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 3.413 ms without the harness's 1.715 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38131 bytes  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 16.304 ms without the harness's 3.569 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38046 bytes  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 16.725 ms without the harness's 8.560 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38197 bytes  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 16.985 ms without the harness's 3.399 ms  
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
| warmup | 10 | initial | 1 | 440 | 2.9 [2.9–2.9] | 2.8 [2.8–2.8] | 0.0 [0.0–0.0] | 0 | 36 | 85.0 [85.0–85.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.6 [0.3–0.7] | 0.6 [0.3–0.6] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 13 |
| query | 10 | initial | 1 | 440 | 1.3 [1.3–1.3] | 1.3 [1.3–1.3] | 0.0 [0.0–0.0] | 0 | 36 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 0.7 [0.6–1.0] | 0.6 [0.5–1.0] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 13 |
| query | 10 | update | 16 | 440 | 0.7 [0.2–1.2] | 0.6 [0.2–1.1] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 18 |
| query | 100 | initial | 1 | 4400 | 6.5 [6.5–6.5] | 6.3 [6.3–6.3] | 0.0 [0.0–0.0] | 0 | 345 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 0.7 [0.6–0.8] | 0.7 [0.6–0.7] | 0.0 [0.0–0.0] | 0 | 6 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 74 |
| query | 100 | update | 16 | 4400 | 1.1 [0.5–1.8] | 1.0 [0.5–1.7] | 0.0 [0.0–0.0] | 0 | 6 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 68 |
| query | 500 | initial | 1 | 22000 | 19.1 [19.1–19.1] | 18.7 [18.7–18.7] | 0.0 [0.0–0.0] | 0 | 1724 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 0.6 [0.5–0.6] | 0.5 [0.5–0.6] | 0.0 [0.0–0.0] | 0 | 9 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 124 |
| query | 500 | update | 16 | 22000 | 0.6 [0.5–1.4] | 0.6 [0.4–1.3] | 0.0 [0.0–0.0] | 0 | 9 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 130 |
| query | 1000 | initial | 1 | 44000 | 52.1 [52.1–52.1] | 51.0 [51.0–51.0] | 0.0 [0.0–0.0] | 0 | 3449 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1.3 [0.7–1.7] | 1.3 [0.7–1.7] | 0.0 [0.0–0.0] | 0 | 13 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 242 |
| query | 1000 | update | 16 | 44000 | 0.6 [0.4–1.7] | 0.6 [0.3–1.7] | 0.0 [0.0–0.0] | 0 | 13 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 178 |
| document | 1 | initial | 1 | 44 | 0.8 [0.8–0.8] | 0.8 [0.8–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.2 [0.2–0.7] | 0.2 [0.2–0.6] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 13 |
| document | 1 | update | 45 | 44 | 0.5 [0.2–1.1] | 0.5 [0.2–0.9] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 53.2 [53.2–53.2] | 50.8 [50.8–50.8] | 0.0 [0.0–0.0] | 0 | 3449 | 86.0 [86.0–86.0] | 3.0 [3.0–3.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 29.1 [17.0–43.6] | 28.6 [16.7–42.8] | 0.0 [0.0–17.4] | 0 | 872 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 274 |
| bulk | 1000 | update-750, changes-only | 5 | 44000 | 65.5 [58.4–72.6] | 64.3 [57.6–71.4] | 0.0 [0.0–11.0] | 0 | 2594 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 308 |
| bulk | 1000 | update-750, full | 15 | 44000 | 47.0 [33.3–57.4] | 46.1 [32.9–56.3] | 0.0 [0.0–16.6] | 0 | 3449 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 292 |
| bulk | 1000 | update-1000, changes-only | 4 | 44000 | 75.3 [71.7–78.4] | 71.8 [68.1–74.9] | 0.0 [0.0–0.0] | 0 | 3456 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 324 |
| bulk | 1000 | update-1000, full | 16 | 44000 | 51.7 [38.8–66.0] | 50.5 [38.4–64.6] | 13.0 [9.6–17.4] | 1 | 3449 | 86.0 [69.0–86.0] | 0.0 [-17.0–0.0] | 299 |
| local | 1000 | initial | 1 | 44000 | 35.9 [35.9–35.9] | 35.1 [35.1–35.1] | 0.0 [0.0–0.0] | 0 | 3449 | 91.0 [91.0–91.0] | 8.0 [8.0–8.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 1.0 [0.9–1.6] | 1.0 [0.9–1.5] | 0.0 [0.0–0.0] | 0 | 13 | 95.0 [93.0–98.0] | 4.0 [2.0–7.0] |  |
| local | 1000 | not-raised | 30 | 0 | 16.0 [0.9–27.7] | 15.8 [0.9–27.3] | 0.0 [0.0–9.6] | 0 | 182 | 94.0 [92.0–97.0] | 2.0 [0.0–6.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 16.3 [14.1–19.4] | 15.8 [12.9–19.1] | 0.0 [0.0–0.0] | 0 | 182 | 94.0 [93.0–96.0] | 2.0 [1.0–4.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 34.6 [30.7–45.0] | 34.1 [30.3–44.6] | 0.0 [0.0–14.2] | 0 | 872 | 94.0 [93.0–95.0] | 2.0 [1.0–3.0] |  |
| local | 1000 | write-750, changes-only | 1 | 44000 | 78.6 [78.6–78.6] | 77.1 [77.1–77.1] | 0.0 [0.0–0.0] | 0 | 2595 | 93.0 [93.0–93.0] | 1.0 [1.0–1.0] |  |
| local | 1000 | write-750, full | 9 | 44000 | 73.0 [61.8–81.1] | 71.8 [60.8–79.7] | 10.8 [0.0–16.6] | 1 | 3449 | 93.0 [93.0–94.0] | 1.0 [1.0–2.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 46.2 [46.2–46.2] | 45.1 [45.1–45.1] | 0.0 [0.0–0.0] | 0 | 3464 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 0.7 [0.2–0.9] | 0.7 [0.2–0.9] | 0.0 [0.0–0.0] | 0 | 13 | 94.5 [93.0–97.0] | 2.5 [1.0–5.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 1.1 [0.3–1.3] | 1.1 [0.3–1.2] | 0.0 [0.0–0.0] | 0 | 13 | 94.5 [93.0–97.0] | 2.5 [1.0–5.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 11.6 [2.6–14.9] | 11.4 [2.6–14.4] | 0.0 [0.0–0.0] | 0 | 183 | 94.5 [93.0–96.0] | 2.5 [1.0–4.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 14.5 [2.8–21.1] | 14.3 [2.8–20.7] | 0.0 [0.0–6.2] | 0 | 183 | 94.0 [93.0–96.0] | 2.0 [1.0–4.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 27.6 [18.0–34.8] | 26.8 [17.4–34.2] | 0.0 [0.0–8.4] | 0 | 876 | 93.5 [93.0–94.0] | 1.5 [1.0–2.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 22.2 [17.6–44.8] | 21.7 [17.4–44.0] | 0.0 [0.0–12.5] | 0 | 876 | 93.0 [92.0–94.0] | 1.0 [0.0–2.0] |  |
| local-metadata | 1000 | write-750, changes-only | 3 | 44000 | 76.1 [68.4–82.0] | 63.0 [55.2–72.4] | 8.2 [0.0–15.5] | 1 | 2606 | 93.0 [93.0–93.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | write-750, full | 7 | 44000 | 41.4 [35.0–64.5] | 40.3 [34.3–51.4] | 0.0 [0.0–19.3] | 0 | 3464 | 93.0 [93.0–93.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | ack-750, changes-only | 2 | 44000 | 67.1 [60.3–73.9] | 64.9 [59.4–70.4] | 11.2 [7.1–15.2] | 1 | 2606 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |
| local-metadata | 1000 | ack-750, full | 8 | 44000 | 40.0 [22.6–48.2] | 39.3 [22.4–47.3] | 4.6 [0.0–13.6] | 0 | 3464 | 92.5 [92.0–93.0] | 0.5 [0.0–1.0] |  |
| churn | 1000 | initial | 1 | 44000 | 37.3 [37.3–37.3] | 36.8 [36.8–36.8] | 0.0 [0.0–0.0] | 0 | 3449 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| churn | 1000 | churn, changes-only | 10 | 44000 | 75.0 [61.2–81.8] | 73.7 [60.0–80.5] | 2.8 [0.0–12.6] | 0 | 3456 | 92.0 [74.0–92.0] | 0.0 [-18.0–0.0] |  |
| churn | 1000 | churn, full | 26 | 44000 | 40.3 [24.4–55.7] | 39.6 [24.2–54.9] | 10.1 [0.0–21.2] | 1 | 3449 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | trickle, changes-only | 44 | 44000 | 1.0 [0.3–1.7] | 1.0 [0.3–1.3] | 0.0 [0.0–0.0] | 0 | 13 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | trickle, full | 4 | 44000 | 45.7 [35.4–49.9] | 44.4 [34.9–49.2] | 12.8 [0.0–16.0] | 1 | 3449 | 92.0 [74.0–92.0] | 0.0 [-18.0–0.0] |  |
| network | 1000 | initial | 1 | 44000 | 47.3 [47.3–47.3] | 46.3 [46.3–46.3] | 0.0 [0.0–0.0] | 0 | 3456 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| network | 1000 | update | 5 | 44000 | 1.0 [1.0–1.2] | 1.0 [0.9–1.2] | 0.0 [0.0–0.0] | 0 | 13 | 98.0 [94.0–102.0] | 6.0 [2.0–10.0] | 174 |
| network-metadata | 1000 | initial | 1 | 44000 | 37.3 [37.3–37.3] | 36.7 [36.7–36.7] | 0.0 [0.0–0.0] | 0 | 3472 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 0.3 [0.2–1.3] | 0.3 [0.1–1.3] | 0.0 [0.0–0.0] | 0 | 47 | 96.0 [94.0–98.0] | 4.0 [2.0–6.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 0.7 [0.1–1.0] | 0.6 [0.1–1.0] | 0.0 [0.0–0.0] | 0 | 47 | 96.0 [94.0–98.0] | 4.0 [2.0–6.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 1.0 [0.6–1.1] | 1.0 [0.5–1.1] | 0.0 [0.0–0.0] | 0 | 13 | 96.0 [94.0–98.0] | 4.0 [2.0–6.0] | 171 |
| limit | 1000 | initial | 1 | 44000 | 44.1 [44.1–44.1] | 43.4 [43.4–43.4] | 0.0 [0.0–0.0] | 0 | 3449 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 1.2 [0.3–1.7] | 1.2 [0.3–1.7] | 0.0 [0.0–0.0] | 0 | 13 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 15.3 [3.0–21.7] | 15.0 [3.0–21.3] | 0.0 [0.0–0.0] | 0 | 185 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.25 | 1.12 | 2.23 | 0.67 | 2.89 |
| warmup | 10 | update, after a settle | 0.7 | 0.36 | 0.35 | 0.47 | 0.11 | 0.62 |
| query | 10 | initial | 7.1 | 0.74 | 0.72 | 1.02 | 0.29 | 1.30 |
| query | 10 | update, after a settle | 0.7 | 0.39 | 0.38 | 0.49 | 0.18 | 0.65 |
| query | 10 | update | 0.7 | 0.42 | 0.42 | 0.49 | 0.14 | 0.65 |
| query | 100 | initial | 70.8 | 5.10 | 4.97 | 5.51 | 0.97 | 6.49 |
| query | 100 | update, after a settle | 0.7 | 0.39 | 0.37 | 0.52 | 0.20 | 0.70 |
| query | 100 | update | 0.7 | 0.64 | 0.58 | 0.78 | 0.28 | 1.07 |
| query | 500 | initial | 355.9 | 14.16 | 13.81 | 15.00 | 4.11 | 19.11 |
| query | 500 | update, after a settle | 0.7 | 0.28 | 0.26 | 0.39 | 0.16 | 0.55 |
| query | 500 | update | 0.7 | 0.29 | 0.28 | 0.39 | 0.19 | 0.57 |
| query | 1000 | initial | 713.4 | 41.90 | 40.99 | 43.02 | 9.06 | 52.08 |
| query | 1000 | update, after a settle | 0.7 | 0.79 | 0.78 | 0.99 | 0.36 | 1.35 |
| query | 1000 | update | 0.7 | 0.28 | 0.27 | 0.41 | 0.21 | 0.63 |
| document | 1 | initial | 0.7 | 0.25 | 0.24 | 0.66 | 0.11 | 0.77 |
| document | 1 | update, after a settle | 0.7 | 0.12 | 0.11 | 0.16 | 0.08 | 0.23 |
| document | 1 | update | 0.7 | 0.26 | 0.26 | 0.33 | 0.15 | 0.48 |
| bulk | 1000 | initial | 712.4 | 43.33 | 41.06 | 44.35 | 8.82 | 53.16 |
| bulk | 1000 | update-250 | 179.2 | 23.08 | 22.23 | 23.21 | 3.71 | 29.11 |
| bulk | 1000 | update-750, changes-only | 538.0 | 56.26 | 55.20 | 56.49 | 8.11 | 65.46 |
| bulk | 1000 | update-750, full | 712.4 | 29.85 | 29.34 | 30.14 | 13.50 | 47.04 |
| bulk | 1000 | update-1000, changes-only | 717.0 | 67.61 | 63.71 | 67.82 | 7.49 | 75.30 |
| bulk | 1000 | update-1000, full | 712.4 | 30.68 | 29.91 | 30.98 | 21.81 | 51.71 |
| local | 1000 | initial | 713.4 | 25.07 | 24.44 | 26.11 | 9.81 | 35.92 |
| local | 1000 | write-1 | 0.7 | 0.77 | 0.77 | 0.81 | 0.18 | 0.97 |
| local | 1000 | not-raised | 35.9 | 14.16 | 13.94 | 14.25 | 1.70 | 16.04 |
| local | 1000 | write-50 | 35.9 | 15.46 | 14.96 | 15.54 | 0.76 | 16.31 |
| local | 1000 | write-250 | 179.3 | 29.38 | 29.14 | 29.48 | 3.16 | 34.61 |
| local | 1000 | write-750, changes-only | 538.5 | 72.78 | 71.32 | 72.96 | 5.65 | 78.60 |
| local | 1000 | write-750, full | 713.4 | 55.56 | 54.62 | 55.79 | 16.77 | 73.04 |
| local-metadata | 1000 | initial | 722.1 | 36.53 | 35.58 | 37.50 | 8.67 | 46.17 |
| local-metadata | 1000 | write-1 | 0.8 | 0.50 | 0.50 | 0.54 | 0.14 | 0.70 |
| local-metadata | 1000 | ack-1 | 0.8 | 0.69 | 0.69 | 0.77 | 0.30 | 1.10 |
| local-metadata | 1000 | write-50 | 36.3 | 10.20 | 9.97 | 10.29 | 0.79 | 11.64 |
| local-metadata | 1000 | ack-50 | 36.3 | 13.24 | 13.00 | 13.33 | 1.13 | 14.55 |
| local-metadata | 1000 | write-250 | 181.5 | 23.04 | 22.64 | 23.15 | 2.79 | 27.57 |
| local-metadata | 1000 | ack-250 | 181.5 | 19.31 | 18.77 | 19.41 | 2.95 | 22.18 |
| local-metadata | 1000 | write-750, changes-only | 545.3 | 61.24 | 49.82 | 61.35 | 13.26 | 76.08 |
| local-metadata | 1000 | write-750, full | 722.1 | 31.18 | 29.09 | 31.45 | 9.31 | 41.38 |
| local-metadata | 1000 | ack-750, changes-only | 545.0 | 49.94 | 48.16 | 50.18 | 16.96 | 67.13 |
| local-metadata | 1000 | ack-750, full | 722.1 | 23.34 | 22.94 | 23.55 | 12.38 | 40.04 |
| churn | 1000 | initial | 713.4 | 24.45 | 24.07 | 25.42 | 11.90 | 37.32 |
| churn | 1000 | churn, changes-only | 718.0 | 59.34 | 58.24 | 59.52 | 14.72 | 75.03 |
| churn | 1000 | churn, full | 713.4 | 26.06 | 25.59 | 26.27 | 16.92 | 40.35 |
| churn | 1000 | trickle, changes-only | 0.7 | 0.67 | 0.65 | 0.75 | 0.24 | 0.97 |
| churn | 1000 | trickle, full | 713.4 | 26.11 | 25.38 | 26.39 | 21.43 | 45.71 |
| network | 1000 | initial | 715.3 | 37.86 | 37.00 | 38.71 | 8.57 | 47.28 |
| network | 1000 | update | 0.7 | 0.64 | 0.64 | 0.74 | 0.31 | 1.02 |
| network-metadata | 1000 | initial | 724.1 | 25.46 | 25.06 | 26.79 | 10.50 | 37.28 |
| network-metadata | 1000 | offline | 0.0 | 0.05 | 0.05 | 0.09 | 0.24 | 0.32 |
| network-metadata | 1000 | online | 0.0 | 0.07 | 0.07 | 0.15 | 0.49 | 0.69 |
| network-metadata | 1000 | update | 0.8 | 0.53 | 0.53 | 0.59 | 0.35 | 0.95 |
| limit | 1000 | initial | 713.4 | 33.37 | 32.81 | 34.48 | 9.63 | 44.11 |
| limit | 1000 | enter-1 | 0.8 | 0.91 | 0.90 | 0.98 | 0.20 | 1.19 |
| limit | 1000 | enter-50 | 37.1 | 14.10 | 13.88 | 14.21 | 1.14 | 15.30 |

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
| warmup | 10 | before-listen | 634 | 122 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 635 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 635 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-remove | 635 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | before-listen | 635 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial-unsettled | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-5 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-10 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-15 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-20 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-remove | 635 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | before-listen | 635 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial-unsettled | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-5 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-10 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-15 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-20 | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-remove | 635 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | before-listen | 635 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial-unsettled | 638 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial | 633 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-5 | 633 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-10 | 633 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-15 | 633 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-20 | 633 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 630 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 630 | 122 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 634 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 634 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 634 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 634 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 634 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 634 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | before-listen | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial-unsettled | 634 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial | 634 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-5 | 634 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-10 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-15 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-20 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-25 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-30 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-35 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-40 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-45 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-50 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-55 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-60 | 631 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-remove | 628 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | before-listen | 628 | 125 | 552 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-initial-unsettled | 636 | 126 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-initial | 636 | 126 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-20 | 637 | 91 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-40 | 637 | 91 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-60 | 637 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-80 | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-remove | 633 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | before-listen | 632 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-initial-unsettled | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-initial | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-20 | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-40 | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-60 | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-80 | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-remove | 633 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | before-listen | 632 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-initial-unsettled | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-initial | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-step-42 | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-step-84 | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-remove | 633 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | before-listen | 632 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-initial-unsettled | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-initial | 637 | 93 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-step-15 | 637 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-remove | 633 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | before-listen | 632 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-initial-unsettled | 637 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-initial | 637 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-step-15 | 637 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-remove | 633 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | before-listen | 632 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-initial-unsettled | 637 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-initial | 637 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-step-10 | 637 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-step-20 | 637 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-remove | 633 | 100 | 555 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
