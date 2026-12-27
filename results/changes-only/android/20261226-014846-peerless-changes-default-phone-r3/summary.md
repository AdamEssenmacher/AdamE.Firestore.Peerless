# peerless-changes summary

mode: peerless-changes  
launchId: 1c07864c28cd4144be9a99d6c6ebf2b0  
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
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 3.944 ms without the harness's 3.189 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 759 bytes  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 759 bytes  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 4.927 ms without the harness's 12.854 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 761 bytes  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 3.935 ms without the harness's 10.393 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 758 bytes  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 758 bytes  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 5.102 ms without the harness's 11.728 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 756 bytes  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 756 bytes  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 4.983 ms without the harness's 11.457 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 757 bytes  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 757 bytes  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 18.049 ms without the harness's 13.459 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 761 bytes  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 3.638 ms without the harness's 9.316 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 5.187 ms without the harness's 10.014 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 760 bytes  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 760 bytes  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 4.557 ms without the harness's 12.852 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 1 changes; 764 bytes  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 4.078 ms without the harness's 9.692 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 34.070 ms without the harness's 4.094 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 37.946 ms without the harness's 3.001 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36891 bytes  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36891 bytes  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 36.625 ms without the harness's 4.118 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36791 bytes  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36791 bytes  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 22.004 ms without the harness's 3.941 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 33.903 ms without the harness's 2.649 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36741 bytes  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36741 bytes  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 33.459 ms without the harness's 3.769 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36893 bytes  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36893 bytes  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 32.677 ms without the harness's 3.054 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36793 bytes  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36793 bytes  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 37.569 ms without the harness's 3.611 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36743 bytes  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36743 bytes  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 30.999 ms without the harness's 3.388 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 36748 bytes  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 50 changes; 36748 bytes  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 26.039 ms without the harness's 4.757 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 65.213 ms without the harness's 2.933 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 57.233 ms without the harness's 2.770 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 184340 bytes  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 184340 bytes  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 68.033 ms without the harness's 1.783 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183833 bytes  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183833 bytes  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 65.635 ms without the harness's 3.076 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 72.049 ms without the harness's 2.674 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 49.463 ms without the harness's 3.240 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 184340 bytes  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 184340 bytes  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 56.296 ms without the harness's 11.178 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183833 bytes  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183833 bytes  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 64.640 ms without the harness's 3.513 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183583 bytes  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183583 bytes  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 57.913 ms without the harness's 3.464 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 183588 bytes  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame, not raised, listing 250 changes; 183588 bytes  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 57.332 ms without the harness's 2.514 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 551437 bytes  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 91.098 ms without the harness's 2.099 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 730480 bytes  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 82.978 ms without the harness's 2.143 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 84.142 ms without the harness's 2.693 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 83.091 ms without the harness's 2.556 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 70.458 ms without the harness's 1.742 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 67.916 ms without the harness's 2.360 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 86.372 ms without the harness's 1.644 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 71.212 ms without the harness's 2.493 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 75.682 ms without the harness's 1.528 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame; 730480 bytes  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 82.360 ms without the harness's 1.980 ms  
queryFrames: local-1000: changes; full 10, changes-only 31, not raised 30, skipped callbacks 30  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 739480 bytes  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 2.841 ms without the harness's 5.739 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 3.584 ms without the harness's 15.358 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 3.001 ms without the harness's 23.364 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 3.895 ms without the harness's 26.772 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 3.565 ms without the harness's 13.003 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 3.102 ms without the harness's 10.559 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 3.196 ms without the harness's 25.423 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 3.509 ms without the harness's 18.586 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 769 bytes  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 3.455 ms without the harness's 19.840 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 3.979 ms without the harness's 16.512 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 26.781 ms without the harness's 7.454 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 30.635 ms without the harness's 8.068 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37341 bytes  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37341 bytes  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 32.874 ms without the harness's 5.966 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37241 bytes  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37241 bytes  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 20.657 ms without the harness's 7.034 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 24.158 ms without the harness's 5.142 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37191 bytes  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 18.733 ms without the harness's 8.319 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37343 bytes  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37343 bytes  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 40.179 ms without the harness's 9.024 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37243 bytes  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37243 bytes  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 25.937 ms without the harness's 5.536 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37193 bytes  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37193 bytes  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 26.647 ms without the harness's 4.662 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; changes-only frame listing 50 changes; 37198 bytes  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 50 changes; 37198 bytes  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 35.238 ms without the harness's 7.725 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 59.202 ms without the harness's 6.244 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 48.712 ms without the harness's 14.302 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 57.998 ms without the harness's 5.011 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 68.914 ms without the harness's 6.164 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 53.338 ms without the harness's 5.317 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 51.687 ms without the harness's 15.130 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186590 bytes  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 49.503 ms without the harness's 6.167 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 186083 bytes  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 56.672 ms without the harness's 6.018 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185833 bytes  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 45.448 ms without the harness's 5.530 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 250 changes; 185838 bytes  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 54.643 ms without the harness's 6.150 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558187 bytes  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 117.167 ms without the harness's 5.139 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558437 bytes  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 105.146 ms without the harness's 3.650 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 750 changes; 558432 bytes  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 104.479 ms without the harness's 3.237 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 86.722 ms without the harness's 4.031 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 90.460 ms without the harness's 5.053 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; changes-only frame listing 750 changes; 558437 bytes  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 99.677 ms without the harness's 14.235 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 81.860 ms without the harness's 4.701 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 750 changes; 557680 bytes  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 115.823 ms without the harness's 3.740 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 76.805 ms without the harness's 4.832 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; full frame (backing off); 739480 bytes  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; full frame (backing off); 739480 bytes  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 101.440 ms without the harness's 5.870 ms  
queryFrames: local-metadata-1000: changes; full 16, changes-only 65, not raised 0, skipped callbacks 0  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 74.507 ms without the harness's 2.326 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 42.763 ms without the harness's 2.344 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 70.335 ms without the harness's 1.545 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 45.258 ms without the harness's 2.228 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 47.070 ms without the harness's 1.949 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 80.710 ms without the harness's 1.474 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 38.930 ms without the harness's 2.374 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 34.485 ms without the harness's 2.529 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 37.643 ms without the harness's 2.087 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 44.928 ms without the harness's 1.809 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 69.108 ms without the harness's 1.677 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 40.339 ms without the harness's 2.069 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 47.892 ms without the harness's 1.563 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 36.287 ms without the harness's 2.292 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 48.838 ms without the harness's 2.304 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 85.388 ms without the harness's 1.718 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 48.567 ms without the harness's 1.973 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 50.129 ms without the harness's 1.935 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 33.833 ms without the harness's 2.486 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 47.468 ms without the harness's 1.556 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 0.882 ms without the harness's 2.522 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 1.086 ms without the harness's 3.174 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 2.003 ms without the harness's 8.337 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 2.215 ms without the harness's 24.644 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 1.504 ms without the harness's 7.431 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 1.303 ms without the harness's 7.504 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 1.646 ms without the harness's 8.178 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 762 bytes  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 0.760 ms without the harness's 1.620 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 1.071 ms without the harness's 2.800 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 1.132 ms without the harness's 2.203 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 1.878 ms without the harness's 25.207 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 2.530 ms without the harness's 12.435 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 2.154 ms without the harness's 10.665 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 1.826 ms without the harness's 9.739 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 2.172 ms without the harness's 12.118 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 1.565 ms without the harness's 11.144 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 1.570 ms without the harness's 9.538 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 2.240 ms without the harness's 16.131 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 2.131 ms without the harness's 9.151 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 2.115 ms without the harness's 8.939 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 1.489 ms without the harness's 8.378 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 2.051 ms without the harness's 8.640 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 79.372 ms without the harness's 1.534 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 27.947 ms without the harness's 2.480 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 70.227 ms without the harness's 1.563 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 38.148 ms without the harness's 2.539 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 43.906 ms without the harness's 1.958 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 74.474 ms without the harness's 1.550 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 42.933 ms without the harness's 2.386 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 41.080 ms without the harness's 20.446 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 37.737 ms without the harness's 2.255 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 42.526 ms without the harness's 1.757 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 67.851 ms without the harness's 1.578 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 42.084 ms without the harness's 1.829 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 45.092 ms without the harness's 1.884 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 39.197 ms without the harness's 2.185 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 47.241 ms without the harness's 2.093 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; changes-only frame listing 1000 changes; 735233 bytes  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 78.941 ms without the harness's 2.448 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 50.821 ms without the harness's 1.962 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 48.724 ms without the harness's 1.652 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 30.015 ms without the harness's 2.163 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; full frame (backing off); 730480 bytes  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 47.803 ms without the harness's 2.268 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 0.882 ms without the harness's 1.681 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 0.649 ms without the harness's 1.602 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 1.155 ms without the harness's 2.669 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 1.515 ms without the harness's 23.880 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 1.760 ms without the harness's 7.411 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 2.139 ms without the harness's 9.603 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 1.971 ms without the harness's 9.520 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 762 bytes  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 2.573 ms without the harness's 9.323 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 761 bytes  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 2.176 ms without the harness's 9.083 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 2.148 ms without the harness's 9.210 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 766 bytes  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 1.738 ms without the harness's 25.319 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 0.805 ms without the harness's 2.592 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 1.972 ms without the harness's 8.251 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 1.825 ms without the harness's 8.634 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 1.574 ms without the harness's 10.330 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 767 bytes  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 2.448 ms without the harness's 9.575 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 0.880 ms without the harness's 2.658 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 770 bytes  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 0.999 ms without the harness's 4.984 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 1.837 ms without the harness's 11.074 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 771 bytes  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 1.982 ms without the harness's 8.923 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 2.008 ms without the harness's 12.017 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 2.412 ms without the harness's 9.186 ms  
queryFrames: churn-1000: changes; full 31, changes-only 54, not raised 0, skipped callbacks 0  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 732480 bytes  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 1: events 1-1; callback-thread CPU 2.060 ms without the harness's 0.330 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 1: events 2-2; callback-thread CPU 1.772 ms without the harness's 0.423 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: network 1000 update 1: events 3-3; callback-thread CPU 3.028 ms without the harness's 12.364 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 2: events 4-4; callback-thread CPU 0.885 ms without the harness's 0.167 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 2: events 5-5; callback-thread CPU 1.704 ms without the harness's 0.345 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 764 bytes  
step: network 1000 update 2: events 6-6; callback-thread CPU 2.562 ms without the harness's 9.353 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.894 ms without the harness's 0.096 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 3: events 8-8; callback-thread CPU 1.753 ms without the harness's 0.406 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 763 bytes  
step: network 1000 update 3: events 9-9; callback-thread CPU 2.187 ms without the harness's 11.905 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.888 ms without the harness's 0.160 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 4: events 11-11; callback-thread CPU 1.574 ms without the harness's 0.308 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 765 bytes  
step: network 1000 update 4: events 12-12; callback-thread CPU 1.357 ms without the harness's 7.741 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.579 ms without the harness's 0.073 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; nothing sent  
step: network 1000 online 5: events 14-14; callback-thread CPU 2.187 ms without the harness's 0.413 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 768 bytes  
step: network 1000 update 5: events 15-15; callback-thread CPU 2.220 ms without the harness's 7.558 ms  
queryFrames: network-1000: changes; full 1, changes-only 5, not raised 0, skipped callbacks 0  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 741480 bytes  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 2.144 ms without the harness's 12.005 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 2.127 ms without the harness's 12.049 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 1.652 ms without the harness's 13.246 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 1.029 ms without the harness's 9.003 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 1.561 ms without the harness's 10.216 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 773 bytes  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 1.201 ms without the harness's 4.216 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 1.334 ms without the harness's 10.533 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 1.532 ms without the harness's 8.645 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 772 bytes  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 2.096 ms without the harness's 10.286 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 0.973 ms without the harness's 8.807 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 1.060 ms without the harness's 1.775 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 774 bytes  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 2.207 ms without the harness's 9.989 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 0.945 ms without the harness's 9.100 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; changes-only frame listing 0 changes; 35 bytes  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 1.929 ms without the harness's 10.612 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; changes-only frame listing 1 changes; 777 bytes  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 1.960 ms without the harness's 11.848 ms  
queryFrames: network-metadata-1000: changes; full 1, changes-only 15, not raised 0, skipped callbacks 0  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; full frame; 730480 bytes  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 1.112 ms without the harness's 3.002 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 0.938 ms without the harness's 2.768 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 790 bytes  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 2.987 ms without the harness's 14.043 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 792 bytes  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 2.370 ms without the harness's 10.943 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 789 bytes  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 2.840 ms without the harness's 10.939 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 787 bytes  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 1.950 ms without the harness's 9.223 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 788 bytes  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 2.299 ms without the harness's 9.908 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 792 bytes  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 2.122 ms without the harness's 8.521 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 1.950 ms without the harness's 10.397 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; changes-only frame listing 2 changes; 791 bytes  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 2.613 ms without the harness's 14.348 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37830 bytes  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 17.906 ms without the harness's 3.391 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37873 bytes  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 19.162 ms without the harness's 3.726 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37913 bytes  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 18.728 ms without the harness's 3.496 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 37914 bytes  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 12.766 ms without the harness's 10.600 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38023 bytes  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 19.287 ms without the harness's 3.255 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38005 bytes  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 14.948 ms without the harness's 2.970 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38008 bytes  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 15.813 ms without the harness's 3.188 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38131 bytes  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 5.986 ms without the harness's 1.726 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38046 bytes  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 16.315 ms without the harness's 12.503 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; changes-only frame listing 100 changes; 38197 bytes  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 4.154 ms without the harness's 2.221 ms  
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
| warmup | 10 | initial | 1 | 440 | 1.6 [1.6–1.6] | 1.5 [1.5–1.5] | 0.0 [0.0–0.0] | 0 | 36 | 85.0 [85.0–85.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.5 [0.3–1.2] | 0.5 [0.3–1.2] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 14 |
| query | 10 | initial | 1 | 440 | 0.7 [0.7–0.7] | 0.7 [0.7–0.7] | 0.0 [0.0–0.0] | 0 | 36 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 0.6 [0.3–1.2] | 0.6 [0.3–1.1] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 36 |
| query | 10 | update | 16 | 440 | 0.4 [0.2–1.2] | 0.4 [0.2–1.1] | 0.0 [0.0–0.0] | 0 | 5 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 16 |
| query | 100 | initial | 1 | 4400 | 5.7 [5.7–5.7] | 5.5 [5.5–5.5] | 0.0 [0.0–0.0] | 0 | 345 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 0.9 [0.7–1.2] | 0.9 [0.7–1.1] | 0.0 [0.0–0.0] | 0 | 6 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 68 |
| query | 100 | update | 16 | 4400 | 0.7 [0.4–1.5] | 0.6 [0.4–1.5] | 0.0 [0.0–0.0] | 0 | 6 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 66 |
| query | 500 | initial | 1 | 22000 | 28.7 [28.7–28.7] | 28.1 [28.1–28.1] | 0.0 [0.0–0.0] | 0 | 1724 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 0.7 [0.6–0.7] | 0.6 [0.5–0.7] | 0.0 [0.0–0.0] | 0 | 9 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 163 |
| query | 500 | update | 16 | 22000 | 0.7 [0.6–1.6] | 0.7 [0.5–1.5] | 0.0 [0.0–0.0] | 0 | 9 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 112 |
| query | 1000 | initial | 1 | 44000 | 49.9 [49.9–49.9] | 48.7 [48.7–48.7] | 0.0 [0.0–0.0] | 0 | 3449 | 85.0 [85.0–85.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 0.6 [0.4–1.7] | 0.5 [0.4–1.7] | 0.0 [0.0–0.0] | 0 | 13 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 216 |
| query | 1000 | update | 16 | 44000 | 0.7 [0.4–1.9] | 0.7 [0.4–1.8] | 0.0 [0.0–0.0] | 0 | 13 | 85.0 [85.0–85.0] | 0.0 [0.0–0.0] | 170 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.3 [0.2–0.4] | 0.3 [0.2–0.3] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 12 |
| document | 1 | update | 45 | 44 | 0.5 [0.2–0.9] | 0.5 [0.2–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 40.6 [40.6–40.6] | 39.9 [39.9–39.9] | 0.0 [0.0–0.0] | 0 | 3449 | 86.0 [86.0–86.0] | 3.0 [3.0–3.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 28.5 [21.8–35.6] | 28.1 [21.6–34.9] | 0.0 [0.0–14.1] | 0 | 872 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 228 |
| bulk | 1000 | update-750, changes-only | 5 | 44000 | 66.5 [56.9–73.1] | 65.2 [56.1–72.1] | 0.0 [0.0–16.7] | 0 | 2594 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 347 |
| bulk | 1000 | update-750, full | 15 | 44000 | 45.8 [27.4–56.8] | 44.7 [27.0–55.5] | 0.0 [0.0–15.6] | 0 | 3449 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 289 |
| bulk | 1000 | update-1000, changes-only | 4 | 44000 | 71.8 [61.7–74.6] | 70.5 [59.1–73.2] | 0.0 [0.0–0.0] | 0 | 3456 | 86.0 [86.0–86.0] | 0.0 [0.0–0.0] | 343 |
| bulk | 1000 | update-1000, full | 16 | 44000 | 53.6 [43.0–66.5] | 51.4 [41.7–58.9] | 13.1 [9.9–20.2] | 1 | 3449 | 86.0 [69.0–86.0] | 0.0 [-17.0–0.0] | 334 |
| local | 1000 | initial | 1 | 44000 | 44.7 [44.7–44.7] | 43.6 [43.6–43.6] | 0.0 [0.0–0.0] | 0 | 3449 | 91.0 [91.0–91.0] | 8.0 [8.0–8.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 1.0 [0.6–1.2] | 1.0 [0.6–1.2] | 0.0 [0.0–0.0] | 0 | 13 | 95.0 [93.0–98.0] | 4.0 [2.0–7.0] |  |
| local | 1000 | not-raised | 30 | 0 | 14.4 [0.3–26.1] | 14.2 [0.3–25.5] | 0.0 [0.0–13.3] | 0 | 182 | 94.0 [92.0–97.0] | 2.0 [0.0–6.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 17.3 [12.6–18.2] | 17.0 [11.9–17.9] | 0.0 [0.0–0.0] | 0 | 182 | 94.0 [93.0–96.0] | 2.0 [1.0–4.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 35.0 [25.8–50.6] | 34.5 [25.4–49.6] | 0.0 [0.0–13.9] | 0 | 872 | 94.0 [93.0–95.0] | 2.0 [1.0–3.0] |  |
| local | 1000 | write-750, changes-only | 1 | 44000 | 86.8 [86.8–86.8] | 85.3 [85.3–85.3] | 0.0 [0.0–0.0] | 0 | 2595 | 93.0 [93.0–93.0] | 1.0 [1.0–1.0] |  |
| local | 1000 | write-750, full | 9 | 44000 | 76.2 [63.7–83.1] | 74.7 [62.5–81.4] | 9.6 [0.0–14.1] | 1 | 3449 | 93.0 [93.0–94.0] | 1.0 [1.0–2.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 40.1 [40.1–40.1] | 38.8 [38.8–38.8] | 0.0 [0.0–0.0] | 0 | 3464 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 0.7 [0.2–0.8] | 0.7 [0.2–0.8] | 0.0 [0.0–0.0] | 0 | 13 | 94.5 [93.0–96.0] | 2.5 [1.0–4.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 1.0 [0.4–1.4] | 1.0 [0.4–1.4] | 0.0 [0.0–0.0] | 0 | 13 | 94.0 [93.0–96.0] | 2.0 [1.0–4.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 12.3 [3.9–16.1] | 12.0 [3.8–15.8] | 0.0 [0.0–0.0] | 0 | 183 | 94.0 [93.0–96.0] | 2.0 [1.0–4.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 14.7 [11.9–23.6] | 14.5 [11.7–23.1] | 0.0 [0.0–9.0] | 0 | 183 | 93.5 [92.0–95.0] | 1.5 [0.0–3.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 27.3 [22.1–32.8] | 26.9 [21.9–31.7] | 0.0 [0.0–10.0] | 0 | 876 | 93.5 [93.0–94.0] | 1.5 [1.0–2.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 24.0 [19.1–31.7] | 23.7 [19.0–31.8] | 0.0 [0.0–11.7] | 0 | 876 | 93.0 [92.0–94.0] | 1.0 [0.0–2.0] |  |
| local-metadata | 1000 | write-750, changes-only | 3 | 44000 | 68.3 [67.7–80.7] | 66.6 [66.4–73.3] | 9.7 [0.0–13.4] | 1 | 2606 | 93.0 [93.0–93.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | write-750, full | 7 | 44000 | 41.4 [24.0–58.5] | 39.2 [23.6–54.6] | 0.0 [0.0–16.2] | 0 | 3464 | 93.0 [93.0–93.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | ack-750, changes-only | 2 | 44000 | 73.4 [66.7–80.1] | 72.2 [65.5–78.8] | 12.2 [6.6–17.7] | 1 | 2606 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |
| local-metadata | 1000 | ack-750, full | 8 | 44000 | 40.0 [26.4–51.8] | 39.2 [26.0–50.2] | 5.0 [0.0–14.3] | 0 | 3464 | 92.5 [92.0–93.0] | 0.5 [0.0–1.0] |  |
| churn | 1000 | initial | 1 | 44000 | 38.0 [38.0–38.0] | 37.4 [37.4–37.4] | 0.0 [0.0–0.0] | 0 | 3449 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| churn | 1000 | churn, changes-only | 10 | 44000 | 73.3 [66.8–84.1] | 72.1 [65.7–82.7] | 2.9 [0.0–14.4] | 0 | 3456 | 92.0 [74.0–92.0] | 0.0 [-18.0–0.0] |  |
| churn | 1000 | churn, full | 26 | 44000 | 42.2 [26.6–50.8] | 41.4 [26.1–49.6] | 10.4 [0.0–14.7] | 1 | 3449 | 92.0 [74.0–92.0] | 0.0 [-18.0–0.0] |  |
| churn | 1000 | trickle, changes-only | 44 | 44000 | 0.9 [0.2–1.4] | 0.9 [0.2–1.4] | 0.0 [0.0–0.0] | 0 | 13 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | trickle, full | 4 | 44000 | 39.2 [29.7–47.4] | 38.7 [29.3–46.8] | 6.9 [0.0–15.9] | 0 | 3449 | 83.0 [74.0–92.0] | -9.0 [-18.0–0.0] |  |
| network | 1000 | initial | 1 | 44000 | 36.5 [36.5–36.5] | 35.9 [35.9–35.9] | 0.0 [0.0–0.0] | 0 | 3456 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| network | 1000 | update | 5 | 44000 | 1.3 [0.7–1.9] | 1.3 [0.7–1.8] | 0.0 [0.0–0.0] | 0 | 13 | 98.0 [94.0–102.0] | 6.0 [2.0–10.0] | 170 |
| network-metadata | 1000 | initial | 1 | 44000 | 40.9 [40.9–40.9] | 37.8 [37.8–37.8] | 0.0 [0.0–0.0] | 0 | 3472 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 0.5 [0.4–1.2] | 0.4 [0.4–1.0] | 0.0 [0.0–0.0] | 0 | 47 | 96.0 [94.0–98.0] | 4.0 [2.0–6.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 0.6 [0.1–1.0] | 0.6 [0.1–1.0] | 0.0 [0.0–0.0] | 0 | 47 | 96.0 [94.0–98.0] | 4.0 [2.0–6.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 1.0 [0.5–1.2] | 1.0 [0.5–1.2] | 0.0 [0.0–0.0] | 0 | 13 | 96.0 [94.0–98.0] | 4.0 [2.0–6.0] | 175 |
| limit | 1000 | initial | 1 | 44000 | 48.8 [48.8–48.8] | 47.7 [47.7–47.7] | 0.0 [0.0–0.0] | 0 | 3449 | 92.0 [92.0–92.0] | 5.0 [5.0–5.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 1.3 [0.4–1.9] | 1.3 [0.4–1.9] | 0.0 [0.0–0.0] | 0 | 13 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 15.6 [3.8–18.8] | 15.3 [3.7–18.5] | 0.0 [0.0–0.0] | 0 | 185 | 92.0 [92.0–92.0] | 0.0 [0.0–0.0] |  |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.62 | 0.58 | 1.14 | 0.44 | 1.58 |
| warmup | 10 | update, after a settle | 0.7 | 0.30 | 0.29 | 0.36 | 0.12 | 0.48 |
| query | 10 | initial | 7.1 | 0.36 | 0.35 | 0.55 | 0.15 | 0.70 |
| query | 10 | update, after a settle | 0.7 | 0.40 | 0.38 | 0.48 | 0.14 | 0.63 |
| query | 10 | update | 0.7 | 0.31 | 0.30 | 0.36 | 0.10 | 0.45 |
| query | 100 | initial | 70.8 | 3.72 | 3.68 | 4.16 | 1.52 | 5.68 |
| query | 100 | update, after a settle | 0.7 | 0.47 | 0.46 | 0.64 | 0.25 | 0.89 |
| query | 100 | update | 0.7 | 0.38 | 0.36 | 0.49 | 0.17 | 0.66 |
| query | 500 | initial | 355.9 | 21.09 | 20.64 | 21.92 | 6.79 | 28.70 |
| query | 500 | update, after a settle | 0.7 | 0.35 | 0.33 | 0.49 | 0.18 | 0.67 |
| query | 500 | update | 0.7 | 0.32 | 0.31 | 0.46 | 0.21 | 0.67 |
| query | 1000 | initial | 713.4 | 39.51 | 38.51 | 40.55 | 9.33 | 49.88 |
| query | 1000 | update, after a settle | 0.7 | 0.28 | 0.27 | 0.39 | 0.17 | 0.56 |
| query | 1000 | update | 0.7 | 0.32 | 0.30 | 0.46 | 0.24 | 0.75 |
| document | 1 | initial | 0.7 | 0.12 | 0.11 | 0.31 | 0.07 | 0.38 |
| document | 1 | update, after a settle | 0.7 | 0.13 | 0.13 | 0.20 | 0.08 | 0.29 |
| document | 1 | update | 0.7 | 0.27 | 0.26 | 0.35 | 0.16 | 0.52 |
| bulk | 1000 | initial | 712.4 | 29.11 | 28.50 | 30.49 | 10.16 | 40.65 |
| bulk | 1000 | update-250 | 179.2 | 21.07 | 20.75 | 21.26 | 4.27 | 28.46 |
| bulk | 1000 | update-750, changes-only | 538.0 | 51.54 | 50.29 | 51.75 | 6.69 | 66.54 |
| bulk | 1000 | update-750, full | 712.4 | 33.15 | 31.89 | 33.44 | 9.98 | 45.78 |
| bulk | 1000 | update-1000, changes-only | 717.0 | 63.48 | 62.24 | 63.69 | 7.60 | 71.80 |
| bulk | 1000 | update-1000, full | 712.4 | 30.80 | 29.55 | 31.07 | 22.39 | 53.55 |
| local | 1000 | initial | 713.4 | 34.37 | 33.43 | 35.26 | 9.43 | 44.69 |
| local | 1000 | write-1 | 0.7 | 0.78 | 0.77 | 0.83 | 0.17 | 1.04 |
| local | 1000 | not-raised | 35.9 | 12.74 | 12.49 | 12.85 | 1.27 | 14.41 |
| local | 1000 | write-50 | 35.9 | 16.39 | 16.03 | 16.45 | 0.87 | 17.32 |
| local | 1000 | write-250 | 179.3 | 31.29 | 30.87 | 31.43 | 2.77 | 34.97 |
| local | 1000 | write-750, changes-only | 538.5 | 79.85 | 78.36 | 80.13 | 6.71 | 86.83 |
| local | 1000 | write-750, full | 713.4 | 60.86 | 59.79 | 60.99 | 15.10 | 76.19 |
| local-metadata | 1000 | initial | 722.1 | 27.24 | 26.81 | 29.06 | 11.02 | 40.08 |
| local-metadata | 1000 | write-1 | 0.8 | 0.49 | 0.49 | 0.54 | 0.14 | 0.71 |
| local-metadata | 1000 | ack-1 | 0.8 | 0.68 | 0.68 | 0.75 | 0.25 | 1.00 |
| local-metadata | 1000 | write-50 | 36.3 | 11.55 | 11.28 | 11.62 | 0.70 | 12.30 |
| local-metadata | 1000 | ack-50 | 36.3 | 12.93 | 12.66 | 13.02 | 1.35 | 14.75 |
| local-metadata | 1000 | write-250 | 181.5 | 20.77 | 20.50 | 20.89 | 2.88 | 27.33 |
| local-metadata | 1000 | ack-250 | 181.5 | 18.55 | 18.29 | 18.66 | 3.02 | 24.02 |
| local-metadata | 1000 | write-750, changes-only | 545.3 | 59.09 | 53.86 | 59.38 | 13.97 | 68.26 |
| local-metadata | 1000 | write-750, full | 722.1 | 29.49 | 28.82 | 29.80 | 9.34 | 41.35 |
| local-metadata | 1000 | ack-750, changes-only | 545.0 | 56.32 | 55.23 | 56.51 | 16.89 | 73.41 |
| local-metadata | 1000 | ack-750, full | 722.1 | 26.05 | 25.23 | 26.27 | 13.18 | 39.97 |
| churn | 1000 | initial | 713.4 | 26.50 | 25.95 | 27.65 | 10.40 | 38.05 |
| churn | 1000 | churn, changes-only | 718.0 | 61.55 | 60.48 | 61.72 | 11.51 | 73.31 |
| churn | 1000 | churn, full | 713.4 | 27.20 | 26.55 | 27.40 | 18.29 | 42.20 |
| churn | 1000 | trickle, changes-only | 0.7 | 0.65 | 0.63 | 0.72 | 0.21 | 0.92 |
| churn | 1000 | trickle, full | 713.4 | 22.56 | 22.20 | 22.83 | 15.03 | 39.17 |
| network | 1000 | initial | 715.3 | 25.35 | 24.85 | 26.18 | 10.31 | 36.49 |
| network | 1000 | update | 0.7 | 0.74 | 0.73 | 0.87 | 0.41 | 1.28 |
| network-metadata | 1000 | initial | 724.1 | 26.51 | 26.15 | 27.71 | 13.21 | 40.92 |
| network-metadata | 1000 | offline | 0.0 | 0.10 | 0.09 | 0.17 | 0.27 | 0.47 |
| network-metadata | 1000 | online | 0.0 | 0.08 | 0.08 | 0.16 | 0.47 | 0.60 |
| network-metadata | 1000 | update | 0.8 | 0.66 | 0.66 | 0.73 | 0.31 | 1.05 |
| limit | 1000 | initial | 713.4 | 38.06 | 37.15 | 39.24 | 9.52 | 48.76 |
| limit | 1000 | enter-1 | 0.8 | 1.00 | 1.00 | 1.07 | 0.23 | 1.29 |
| limit | 1000 | enter-50 | 37.1 | 14.42 | 14.13 | 14.50 | 0.92 | 15.60 |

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
| warmup | 10 | before-listen | 637 | 122 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 641 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 641 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 641 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 641 | 122 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 638 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 638 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-remove | 638 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | before-listen | 638 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial-unsettled | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-5 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-10 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-15 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-20 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-remove | 638 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | before-listen | 638 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial-unsettled | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-5 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-10 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-15 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-20 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-remove | 638 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | before-listen | 638 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial-unsettled | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-initial | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-5 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-10 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-15 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-update-20 | 641 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 1000 | after-remove | 638 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| document | 1 | before-listen | 638 | 121 | 551 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| document | 1 | after-initial-unsettled | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| document | 1 | after-initial | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| document | 1 | after-update-12 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| document | 1 | after-update-24 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| document | 1 | after-update-36 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| document | 1 | after-update-48 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| document | 1 | after-remove | 639 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | before-listen | 639 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-initial-unsettled | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-initial | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-5 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-10 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-15 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-20 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-25 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-30 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-35 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-40 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-45 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-50 | 642 | 124 | 552 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-55 | 637 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-60 | 637 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-remove | 634 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local | 1000 | before-listen | 634 | 124 | 552 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-initial-unsettled | 642 | 125 | 554 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-initial | 642 | 125 | 554 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-20 | 643 | 91 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-40 | 643 | 91 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-60 | 643 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-80 | 643 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-remove | 639 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | before-listen | 638 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-initial-unsettled | 643 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-initial | 643 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-20 | 643 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-40 | 643 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-60 | 643 | 92 | 555 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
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
