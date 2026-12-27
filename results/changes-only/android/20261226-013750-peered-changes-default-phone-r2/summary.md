# peered-changes summary

mode: peered-changes  
launchId: b9fa9803a8544a0283458ff59f155246  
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
verifyChanges: same as a full conversion (4 snapshots; 6 added, 1 removed, 1 moved, 1 replaced)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 82, after 10 refused listens 84  
queryFrames: warmup-10: binding  
queryFrames: query-10: binding  
queryFrames: query-100: binding  
queryFrames: query-500: binding  
queryFrames: query-1000: binding  
bulk: update-250 1: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 2: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 3: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 4: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 5: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 6: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 7: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 8: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 9: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 10: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 11: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 12: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 13: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 14: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 15: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 16: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 17: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 18: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 19: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-250 20: 250 of 1000 documents changed in the callback; 250 DocumentChanges  
bulk: update-750 21: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 22: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 23: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 24: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 25: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 26: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 27: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 28: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 29: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 30: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 31: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 32: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 33: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 34: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 35: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 36: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 37: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 38: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 39: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-750 40: 750 of 1000 documents changed in the callback; 750 DocumentChanges  
bulk: update-1000 41: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 42: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 43: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 44: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 45: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 46: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 47: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 48: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 49: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 50: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 51: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 52: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 53: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 54: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 55: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 56: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 57: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 58: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 59: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
bulk: update-1000 60: 1000 of 1000 documents changed in the callback; 1000 DocumentChanges  
queryFrames: bulk-1000: binding  
event: local 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: local 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 1: events 1-2; callback-thread CPU 3.732 ms without the harness's 2.960 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 4.362 ms without the harness's 4.743 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 8.419 ms without the harness's 11.711 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 7.897 ms without the harness's 10.090 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 7.472 ms without the harness's 10.651 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 8.816 ms without the harness's 9.302 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 6.679 ms without the harness's 7.796 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 8.008 ms without the harness's 14.543 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 7.828 ms without the harness's 5.952 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 7.751 ms without the harness's 7.468 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 53.049 ms without the harness's 3.285 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 63.926 ms without the harness's 11.849 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 53.956 ms without the harness's 2.878 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 55.960 ms without the harness's 3.793 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 79.343 ms without the harness's 2.802 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 55.003 ms without the harness's 2.376 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 71.194 ms without the harness's 3.508 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 85.856 ms without the harness's 2.621 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 62.003 ms without the harness's 3.355 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 82.445 ms without the harness's 2.344 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 197.155 ms without the harness's 2.826 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 256.735 ms without the harness's 2.208 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 238.831 ms without the harness's 3.268 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 214.949 ms without the harness's 2.687 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 246.324 ms without the harness's 1.986 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 245.182 ms without the harness's 2.914 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 246.708 ms without the harness's 2.807 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 289.138 ms without the harness's 4.216 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 238.718 ms without the harness's 3.201 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 256.318 ms without the harness's 2.155 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 578.868 ms without the harness's 2.432 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 748.747 ms without the harness's 2.531 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 871.389 ms without the harness's 2.679 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 1008.747 ms without the harness's 3.027 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 1135.624 ms without the harness's 16.694 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 1357.423 ms without the harness's 3.297 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 1463.745 ms without the harness's 3.527 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 1623.133 ms without the harness's 3.594 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 1762.719 ms without the harness's 3.951 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 834.237 ms without the harness's 2.650 ms  
queryFrames: local-1000: binding  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 4.606 ms without the harness's 5.804 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 2.307 ms without the harness's 7.061 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 2.339 ms without the harness's 5.961 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 6.956 ms without the harness's 22.120 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 7.814 ms without the harness's 26.501 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 6.098 ms without the harness's 24.520 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 7.098 ms without the harness's 21.827 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 3.425 ms without the harness's 20.760 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 7.685 ms without the harness's 23.047 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 7.441 ms without the harness's 15.555 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 62.638 ms without the harness's 5.755 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 68.703 ms without the harness's 7.871 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 57.976 ms without the harness's 7.537 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 75.182 ms without the harness's 6.211 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 54.618 ms without the harness's 5.780 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 63.939 ms without the harness's 13.944 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 54.121 ms without the harness's 6.620 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 58.126 ms without the harness's 6.944 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 68.903 ms without the harness's 5.411 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 57.963 ms without the harness's 6.437 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 185.773 ms without the harness's 4.644 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 210.851 ms without the harness's 4.103 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 218.058 ms without the harness's 4.211 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 220.996 ms without the harness's 4.538 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 221.241 ms without the harness's 3.970 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 276.116 ms without the harness's 3.462 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 245.683 ms without the harness's 14.389 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 227.371 ms without the harness's 4.055 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 231.730 ms without the harness's 3.818 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 255.428 ms without the harness's 4.014 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 572.280 ms without the harness's 4.347 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 736.109 ms without the harness's 4.330 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 872.580 ms without the harness's 4.847 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 1025.919 ms without the harness's 5.020 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 1163.791 ms without the harness's 5.349 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 1343.204 ms without the harness's 5.536 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 1421.328 ms without the harness's 5.534 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 1612.907 ms without the harness's 18.752 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 1753.261 ms without the harness's 5.854 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 886.200 ms without the harness's 4.146 ms  
queryFrames: local-metadata-1000: binding  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 811.345 ms without the harness's 2.495 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 1025.961 ms without the harness's 3.085 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 1248.153 ms without the harness's 3.439 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 1517.815 ms without the harness's 2.666 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 1852.353 ms without the harness's 3.452 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 2135.257 ms without the harness's 2.762 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 1453.873 ms without the harness's 2.356 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 1381.908 ms without the harness's 13.938 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 1694.565 ms without the harness's 2.491 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 2092.293 ms without the harness's 3.356 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 2379.712 ms without the harness's 2.991 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 2879.131 ms without the harness's 2.814 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 1642.590 ms without the harness's 2.185 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 1382.316 ms without the harness's 14.948 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 1712.731 ms without the harness's 2.182 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 2008.977 ms without the harness's 3.399 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 2379.367 ms without the harness's 3.557 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 2768.412 ms without the harness's 3.187 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 10.572 ms without the harness's 2.327 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 6.695 ms without the harness's 2.701 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 7.407 ms without the harness's 6.388 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 7.347 ms without the harness's 4.907 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 11.525 ms without the harness's 8.301 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 38.768 ms without the harness's 1.999 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 2.314 ms without the harness's 4.988 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 2.648 ms without the harness's 27.120 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 2.351 ms without the harness's 4.193 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 5.587 ms without the harness's 10.236 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 5.716 ms without the harness's 9.669 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 1.590 ms without the harness's 3.769 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 1.862 ms without the harness's 3.441 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 6.483 ms without the harness's 13.057 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 6.198 ms without the harness's 11.846 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 7.925 ms without the harness's 15.974 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 7.361 ms without the harness's 39.854 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 1.397 ms without the harness's 3.609 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 2.520 ms without the harness's 7.808 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 3.572 ms without the harness's 7.398 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 2.048 ms without the harness's 5.390 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 5.310 ms without the harness's 12.854 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 6.052 ms without the harness's 14.111 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 2.534 ms without the harness's 5.899 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 761.285 ms without the harness's 2.944 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 1507.097 ms without the harness's 3.200 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 1542.642 ms without the harness's 2.888 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 933.469 ms without the harness's 3.291 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 1221.647 ms without the harness's 3.099 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 1440.119 ms without the harness's 2.354 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 1280.519 ms without the harness's 2.754 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 1383.432 ms without the harness's 2.418 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 1720.934 ms without the harness's 3.249 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 2051.864 ms without the harness's 2.981 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 2435.709 ms without the harness's 2.911 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 2869.162 ms without the harness's 2.806 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 1442.600 ms without the harness's 2.091 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 1238.967 ms without the harness's 2.899 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 1464.445 ms without the harness's 3.082 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 1681.884 ms without the harness's 2.050 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 1024.665 ms without the harness's 3.451 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 1304.847 ms without the harness's 2.624 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 5.500 ms without the harness's 4.788 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 6.881 ms without the harness's 4.698 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 5.340 ms without the harness's 6.794 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 5.115 ms without the harness's 5.635 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 3.819 ms without the harness's 5.202 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 10.743 ms without the harness's 7.068 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 55.283 ms without the harness's 3.239 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 2.133 ms without the harness's 3.989 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 1.793 ms without the harness's 4.157 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 5.224 ms without the harness's 36.978 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 1.505 ms without the harness's 3.246 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 2.192 ms without the harness's 4.070 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 5.164 ms without the harness's 11.859 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 7.079 ms without the harness's 12.641 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 6.414 ms without the harness's 12.857 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 7.575 ms without the harness's 10.813 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 6.669 ms without the harness's 11.659 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 8.052 ms without the harness's 38.708 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 1.695 ms without the harness's 4.819 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 5.844 ms without the harness's 11.937 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 5.068 ms without the harness's 14.385 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 6.863 ms without the harness's 12.757 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 2.488 ms without the harness's 6.626 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 2.651 ms without the harness's 7.572 ms  
queryFrames: churn-1000: binding  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 1: events 1-1; callback-thread CPU 1.621 ms without the harness's 0.097 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 1: events 2-2; callback-thread CPU 2.270 ms without the harness's 0.151 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 1: events 3-3; callback-thread CPU 6.152 ms without the harness's 13.302 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 2: events 4-4; callback-thread CPU 0.845 ms without the harness's 0.160 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 2: events 5-5; callback-thread CPU 1.388 ms without the harness's 0.257 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 2: events 6-6; callback-thread CPU 7.613 ms without the harness's 6.463 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.494 ms without the harness's 0.064 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 3: events 8-8; callback-thread CPU 0.852 ms without the harness's 0.098 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 3: events 9-9; callback-thread CPU 7.298 ms without the harness's 9.555 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.888 ms without the harness's 0.187 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 4: events 11-11; callback-thread CPU 1.182 ms without the harness's 0.233 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 4: events 12-12; callback-thread CPU 8.230 ms without the harness's 8.824 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.618 ms without the harness's 0.166 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 5: events 14-14; callback-thread CPU 1.473 ms without the harness's 0.325 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 5: events 15-15; callback-thread CPU 6.886 ms without the harness's 11.116 ms  
queryFrames: network-1000: binding  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 2.262 ms without the harness's 4.255 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 0.990 ms without the harness's 4.162 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 2.783 ms without the harness's 3.332 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 0.458 ms without the harness's 4.564 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 1.215 ms without the harness's 3.296 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 2.488 ms without the harness's 3.499 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 0.275 ms without the harness's 2.739 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 0.670 ms without the harness's 3.838 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 1.851 ms without the harness's 8.870 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 0.670 ms without the harness's 11.351 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 1.354 ms without the harness's 20.824 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 6.503 ms without the harness's 12.231 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 0.586 ms without the harness's 11.114 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 0.947 ms without the harness's 4.266 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 2.081 ms without the harness's 3.627 ms  
queryFrames: network-metadata-1000: binding  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 2.316 ms without the harness's 3.826 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 2.626 ms without the harness's 4.195 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 2.687 ms without the harness's 4.446 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 4.993 ms without the harness's 6.966 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 2.049 ms without the harness's 3.100 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 6.825 ms without the harness's 14.261 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 7.285 ms without the harness's 10.412 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 2.546 ms without the harness's 3.424 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 7.868 ms without the harness's 10.543 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 7.783 ms without the harness's 6.785 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 66.746 ms without the harness's 2.774 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 76.437 ms without the harness's 2.596 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 65.191 ms without the harness's 3.274 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 85.374 ms without the harness's 2.690 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 63.906 ms without the harness's 2.637 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 83.465 ms without the harness's 2.588 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 64.056 ms without the harness's 2.677 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 66.092 ms without the harness's 15.741 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 66.530 ms without the harness's 2.589 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 56.748 ms without the harness's 4.175 ms  
queryFrames: limit-1000: binding  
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

| phase | docs | kind | n | values | wall ms | main-thread CPU ms | GC pause ms | gen0 GCs | alloc KB | GREF peak | peak over settled | write→done ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 12.9 [12.9–12.9] | 12.5 [12.5–12.5] | 0.0 [0.0–0.0] | 0 | 368 | 442.0 [442.0–442.0] | 360.0 [360.0–360.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 3.4 [2.6–3.5] | 3.2 [2.6–3.3] | 0.0 [0.0–0.0] | 0 | 38 | 171.0 [167.0–171.0] | 38.0 [38.0–38.0] | 70 |
| query | 10 | initial | 1 | 440 | 16.6 [16.6–16.6] | 16.1 [16.1–16.1] | 0.0 [0.0–0.0] | 0 | 368 | 442.0 [442.0–442.0] | 355.0 [355.0–355.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.8 [1.2–3.5] | 1.7 [1.2–3.5] | 0.0 [0.0–0.0] | 0 | 38 | 176.5 [167.0–184.0] | 39.0 [38.0–39.0] | 37 |
| query | 10 | update | 16 | 440 | 2.8 [1.6–4.6] | 2.7 [1.6–4.4] | 0.0 [0.0–0.0] | 0 | 37 | 269.5 [204.0–336.0] | 132.5 [75.0–191.0] | 54 |
| query | 100 | initial | 1 | 4400 | 49.6 [49.6–49.6] | 49.0 [49.0–49.0] | 0.0 [0.0–0.0] | 0 | 3946 | 3609.0 [3609.0–3609.0] | 3505.0 [3505.0–3505.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 2.8 [2.1–4.2] | 2.7 [2.1–4.1] | 0.0 [0.0–0.0] | 0 | 38 | 548.0 [544.0–548.0] | 38.0 [38.0–38.0] | 96 |
| query | 100 | update | 16 | 4400 | 2.6 [1.7–4.9] | 2.5 [1.6–4.7] | 0.0 [0.0–0.0] | 0 | 37 | 638.5 [581.0–696.0] | 130.5 [75.0–186.0] | 77 |
| query | 500 | initial | 1 | 22000 | 507.8 [507.8–507.8] | 331.8 [331.8–331.8] | 23.4 [23.4–23.4] | 3 | 18899 | 7552.0 [7552.0–7552.0] | 7448.0 [7448.0–7448.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 1.9 [1.6–3.2] | 1.8 [1.6–3.2] | 0.0 [0.0–0.0] | 0 | 38 | 2148.0 [2144.0–2148.0] | 38.0 [38.0–38.0] | 149 |
| query | 500 | update | 16 | 22000 | 2.5 [1.6–6.6] | 2.4 [1.5–6.3] | 0.0 [0.0–0.0] | 0 | 37 | 2238.5 [2181.0–2296.0] | 130.5 [75.0–186.0] | 133 |
| query | 1000 | initial | 1 | 44000 | 1163.9 [1163.9–1163.9] | 742.3 [742.3–742.3] | 42.6 [42.6–42.6] | 6 | 37846 | 10516.0 [10516.0–10516.0] | 10412.0 [10412.0–10412.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 1.6 [1.4–6.6] | 1.6 [1.3–6.3] | 0.0 [0.0–0.0] | 0 | 38 | 4148.0 [4144.0–4148.0] | 38.0 [38.0–38.0] | 274 |
| query | 1000 | update | 16 | 44000 | 2.8 [1.3–7.1] | 2.7 [1.3–7.0] | 0.0 [0.0–0.0] | 0 | 37 | 4238.5 [4181.0–4296.0] | 130.5 [75.0–186.0] | 267 |
| document | 1 | initial | 1 | 44 | 2.2 [2.2–2.2] | 2.2 [2.2–2.2] | 0.0 [0.0–0.0] | 0 | 36 | 141.0 [141.0–141.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.2 [1.1–1.6] | 1.2 [1.1–1.5] | 0.0 [0.0–0.0] | 0 | 37 | 154.0 [145.0–178.0] | 35.0 [34.0–35.0] | 13 |
| document | 1 | update | 45 | 44 | 4.0 [0.9–6.5] | 3.7 [0.9–5.4] | 0.0 [0.0–0.0] | 0 | 36 | 353.0 [179.0–551.0] | 238.0 [68.0–420.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 1173.1 [1173.1–1173.1] | 739.2 [739.2–739.2] | 43.0 [43.0–43.0] | 6 | 36613 | 10559.0 [10559.0–10559.0] | 10424.0 [10424.0–10424.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 329.9 [270.4–415.9] | 221.6 [182.9–263.5] | 16.7 [8.5–26.2] | 1 | 9150 | 13021.0 [9285.0–16243.0] | 8055.0 [5113.0–11106.0] | 560 |
| bulk | 1000 | update-750 | 20 | 44000 | 1369.2 [831.3–1710.8] | 849.6 [533.2–1149.5] | 64.4 [36.5–84.1] | 5 | 27451 | 25193.0 [13727.0–33720.0] | 18056.0 [8537.0–26636.0] | 1675 |
| bulk | 1000 | update-1000 | 20 | 44000 | 1989.1 [1163.8–2468.1] | 1038.8 [729.4–1575.1] | 81.1 [63.2–130.4] | 7 | 36603 | 30549.5 [17703.0–42396.0] | 22412.5 [10526.0–34259.0] | 2238 |
| local | 1000 | initial | 1 | 44000 | 1161.2 [1161.2–1161.2] | 721.7 [721.7–721.7] | 49.6 [49.6–49.6] | 6 | 36612 | 10540.0 [10540.0–10540.0] | 10395.0 [10395.0–10395.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 6.0 [1.3–6.7] | 5.6 [1.3–6.5] | 0.0 [0.0–0.0] | 0 | 37 | 4273.0 [4188.0–4426.0] | 121.0 [36.0–274.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 59.9 [51.3–158.9] | 58.9 [50.2–81.5] | 0.0 [0.0–16.9] | 0 | 1798 | 7285.5 [5675.0–8630.0] | 3168.5 [1558.0–4513.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 343.2 [268.0–480.6] | 242.1 [192.7–286.8] | 22.4 [8.5–30.9] | 2 | 9150 | 8942.5 [7305.0–11500.0] | 6589.5 [4952.0–9147.0] |  |
| local | 1000 | write-750 | 10 | 44000 | 1573.3 [831.4–3497.2] | 1068.4 [570.9–1757.5] | 68.1 [35.7–120.4] | 6 | 27454 | 25897.5 [9738.0–46046.0] | 24744.5 [8585.0–44893.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 1211.4 [1211.4–1211.4] | 759.5 [759.5–759.5] | 51.3 [51.3–51.3] | 6 | 36628 | 10569.0 [10569.0–10569.0] | 10420.0 [10420.0–10420.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 4.6 [1.1–6.1] | 4.5 [1.0–6.1] | 0.0 [0.0–0.0] | 0 | 37 | 4263.5 [4188.0–4339.0] | 110.5 [35.0–186.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 0.2 [0.1–0.3] | 0.2 [0.1–0.3] | 0.0 [0.0–0.0] | 0 | 0 | 4228.5 [4160.0–4304.0] | 75.5 [7.0–151.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 59.6 [54.2–134.9] | 58.9 [53.3–74.5] | 0.0 [0.0–16.0] | 0 | 1799 | 7016.5 [5675.0–7794.0] | 2899.5 [1558.0–3677.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 0.1 [0.1–0.2] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 0 | 5925.0 [4364.0–7486.0] | 1808.0 [247.0–3369.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 341.7 [263.0–443.6] | 222.5 [182.9–274.3] | 23.6 [9.4–39.4] | 2 | 9153 | 9215.0 [7503.0–11409.0] | 6862.0 [5150.0–9056.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 0.0 [0.0–0.1] | 0.0 [0.0–0.1] | 0.0 [0.0–0.0] | 0 | 0 | 6762.0 [3314.0–8368.0] | 4409.0 [961.0–6015.0] |  |
| local-metadata | 1000 | write-750 | 10 | 44000 | 1880.0 [860.3–2508.6] | 1093.4 [569.2–1750.9] | 73.4 [37.3–93.6] | 6 | 27466 | 30482.0 [9684.0–46071.0] | 29329.0 [8531.0–44918.0] |  |
| local-metadata | 1000 | ack-750 | 10 | 44000 | 0.1 [0.0–0.1] | 0.1 [0.0–0.1] | 0.0 [0.0–0.0] | 0 | 0 | 22965.5 [5524.0–45240.0] | 21812.5 [4371.0–44087.0] |  |
| churn | 1000 | initial | 1 | 44000 | 1227.0 [1227.0–1227.0] | 780.0 [780.0–780.0] | 50.5 [50.5–50.5] | 6 | 36612 | 10575.0 [10575.0–10575.0] | 10426.0 [10426.0–10426.0] |  |
| churn | 1000 | churn | 36 | 44000 | 2568.8 [1226.7–4147.4] | 1511.2 [760.0–2877.1] | 91.3 [60.3–162.8] | 7 | 36603 | 32619.0 [14424.0–46076.0] | 28464.0 [10267.0–41919.0] |  |
| churn | 1000 | trickle | 48 | 44000 | 4.4 [0.7–10.8] | 4.3 [0.6–10.7] | 0.0 [0.0–0.0] | 0 | 37 | 4379.0 [4195.0–41506.0] | 222.0 [42.0–37353.0] |  |
| network | 1000 | initial | 1 | 44000 | 1151.7 [1151.7–1151.7] | 724.3 [724.3–724.3] | 47.6 [47.6–47.6] | 6 | 36620 | 10564.0 [10564.0–10564.0] | 10391.0 [10391.0–10391.0] |  |
| network | 1000 | update | 5 | 44000 | 6.4 [5.2–7.4] | 6.3 [5.0–7.2] | 0.0 [0.0–0.0] | 0 | 37 | 4295.0 [4217.0–4373.0] | 118.0 [40.0–196.0] | 232 |
| network-metadata | 1000 | initial | 1 | 44000 | 1218.9 [1218.9–1218.9] | 750.1 [750.1–750.1] | 49.7 [49.7–49.7] | 6 | 36635 | 10564.0 [10564.0–10564.0] | 10391.0 [10391.0–10391.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 0.1 [0.0–0.2] | 0.1 [0.0–0.2] | 0.0 [0.0–0.0] | 0 | 0 | 4224.0 [4181.0–4267.0] | 47.0 [4.0–90.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 0.1 [0.1–0.2] | 0.1 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 0 | 4226.0 [4183.0–4269.0] | 49.0 [6.0–92.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 1.9 [1.3–5.6] | 1.8 [1.3–5.5] | 0.0 [0.0–0.0] | 0 | 37 | 4264.0 [4221.0–4307.0] | 87.0 [44.0–130.0] | 170 |
| limit | 1000 | initial | 1 | 44000 | 1230.4 [1230.4–1230.4] | 757.9 [757.9–757.9] | 51.2 [51.2–51.2] | 6 | 36612 | 10599.0 [10599.0–10599.0] | 10426.0 [10426.0–10426.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 3.2 [1.4–6.9] | 3.1 [1.4–6.8] | 0.0 [0.0–0.0] | 0 | 37 | 4298.0 [4216.0–4456.0] | 121.0 [39.0–279.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 66.6 [55.6–157.5] | 65.5 [55.3–83.6] | 0.0 [0.0–18.1] | 0 | 1849 | 7835.5 [5984.0–9870.0] | 3654.5 [1803.0–5689.0] |  |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 12 (e.g. "46080 outstanding GREFs. Performing a full GC!")

Partial snapshots skipped: 0

## Settled references (after forced .NET + Java GC)

| phase | docs | point | GREF | weak GREF | surfaced peers |
|---|---:|---|---:|---:|---:|
| warmup | 10 | before-listen | 82 | 0 | 26 |
| warmup | 10 | after-initial | 129 | 0 | 68 |
| warmup | 10 | after-update-1 | 133 | 0 | 72 |
| warmup | 10 | after-update-2 | 133 | 0 | 72 |
| warmup | 10 | after-update-3 | 133 | 0 | 72 |
| warmup | 10 | after-remove | 87 | 0 | 26 |
| query | 10 | before-listen | 87 | 0 | 26 |
| query | 10 | after-initial | 129 | 0 | 68 |
| query | 10 | after-update-5 | 135 | 0 | 74 |
| query | 10 | after-update-10 | 140 | 0 | 79 |
| query | 10 | after-update-15 | 145 | 0 | 84 |
| query | 10 | after-update-20 | 150 | 0 | 89 |
| query | 10 | after-remove | 104 | 0 | 43 |
| query | 100 | before-listen | 104 | 0 | 43 |
| query | 100 | after-initial | 506 | 0 | 445 |
| query | 100 | after-update-5 | 510 | 0 | 449 |
| query | 100 | after-update-10 | 510 | 0 | 449 |
| query | 100 | after-update-15 | 510 | 0 | 449 |
| query | 100 | after-update-20 | 510 | 0 | 449 |
| query | 100 | after-remove | 104 | 0 | 43 |
| query | 500 | before-listen | 104 | 0 | 43 |
| query | 500 | after-initial | 2106 | 0 | 2045 |
| query | 500 | after-update-5 | 2110 | 0 | 2049 |
| query | 500 | after-update-10 | 2110 | 0 | 2049 |
| query | 500 | after-update-15 | 2110 | 0 | 2049 |
| query | 500 | after-update-20 | 2110 | 0 | 2049 |
| query | 500 | after-remove | 104 | 0 | 43 |
| query | 1000 | before-listen | 104 | 0 | 43 |
| query | 1000 | after-initial | 4106 | 0 | 4045 |
| query | 1000 | after-update-5 | 4110 | 0 | 4049 |
| query | 1000 | after-update-10 | 4110 | 0 | 4049 |
| query | 1000 | after-update-15 | 4110 | 0 | 4049 |
| query | 1000 | after-update-20 | 4110 | 0 | 4049 |
| query | 1000 | after-remove | 104 | 0 | 43 |
| document | 1 | before-listen | 104 | 0 | 43 |
| document | 1 | after-initial | 111 | 0 | 49 |
| document | 1 | after-update-12 | 115 | 0 | 53 |
| document | 1 | after-update-24 | 119 | 0 | 57 |
| document | 1 | after-update-36 | 131 | 0 | 69 |
| document | 1 | after-update-48 | 143 | 0 | 81 |
| document | 1 | after-remove | 135 | 0 | 73 |
| bulk | 1000 | before-listen | 135 | 0 | 73 |
| bulk | 1000 | after-initial | 4137 | 0 | 4075 |
| bulk | 1000 | after-update-5 | 5137 | 0 | 5075 |
| bulk | 1000 | after-update-10 | 5137 | 0 | 5075 |
| bulk | 1000 | after-update-15 | 5137 | 0 | 5075 |
| bulk | 1000 | after-update-20 | 5137 | 0 | 5075 |
| bulk | 1000 | after-update-25 | 7137 | 0 | 7075 |
| bulk | 1000 | after-update-30 | 7137 | 0 | 7075 |
| bulk | 1000 | after-update-35 | 7137 | 0 | 7075 |
| bulk | 1000 | after-update-40 | 7137 | 0 | 7075 |
| bulk | 1000 | after-update-45 | 8137 | 0 | 8075 |
| bulk | 1000 | after-update-50 | 8137 | 0 | 8075 |
| bulk | 1000 | after-update-55 | 8142 | 0 | 8080 |
| bulk | 1000 | after-update-60 | 8147 | 0 | 8085 |
| bulk | 1000 | after-remove | 145 | 0 | 83 |
| local | 1000 | before-listen | 145 | 0 | 83 |
| local | 1000 | after-initial | 4152 | 0 | 4088 |
| local | 1000 | after-step-20 | 4117 | 0 | 4052 |
| local | 1000 | after-step-40 | 2353 | 0 | 2288 |
| local | 1000 | after-step-60 | 1153 | 0 | 1088 |
| local | 1000 | after-step-80 | 3153 | 0 | 3088 |
| local | 1000 | after-remove | 149 | 0 | 84 |
| local-metadata | 1000 | before-listen | 149 | 0 | 84 |
| local-metadata | 1000 | after-initial | 4153 | 0 | 4088 |
| local-metadata | 1000 | after-step-20 | 4117 | 0 | 4052 |
| local-metadata | 1000 | after-step-40 | 2353 | 0 | 2288 |
| local-metadata | 1000 | after-step-60 | 1153 | 0 | 1088 |
| local-metadata | 1000 | after-step-80 | 3153 | 0 | 3088 |
| local-metadata | 1000 | after-remove | 149 | 0 | 84 |
| churn | 1000 | before-listen | 149 | 0 | 84 |
| churn | 1000 | after-initial | 4153 | 0 | 4088 |
| churn | 1000 | after-step-42 | 4157 | 0 | 4092 |
| churn | 1000 | after-step-84 | 4181 | 0 | 4116 |
| churn | 1000 | after-remove | 173 | 0 | 108 |
| network | 1000 | before-listen | 173 | 0 | 108 |
| network | 1000 | after-initial | 4177 | 0 | 4112 |
| network | 1000 | after-step-15 | 4181 | 0 | 4116 |
| network | 1000 | after-remove | 173 | 0 | 108 |
| network-metadata | 1000 | before-listen | 173 | 0 | 108 |
| network-metadata | 1000 | after-initial | 4177 | 0 | 4112 |
| network-metadata | 1000 | after-step-15 | 4181 | 0 | 4116 |
| network-metadata | 1000 | after-remove | 173 | 0 | 108 |
| limit | 1000 | before-listen | 173 | 0 | 108 |
| limit | 1000 | after-initial | 4177 | 0 | 4112 |
| limit | 1000 | after-step-10 | 4181 | 0 | 4116 |
| limit | 1000 | after-step-20 | 4377 | 0 | 4312 |
| limit | 1000 | after-remove | 173 | 0 | 108 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 643 | 122 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-initial-unsettled | 997 | 122 | 553 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 30 java.util.ArrayList |
| warmup | 10 | after-initial | 685 | 122 | 553 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-update-1 | 689 | 122 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-update-2 | 689 | 122 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-update-3 | 689 | 121 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-remove | 643 | 121 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | before-listen | 643 | 121 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-initial-unsettled | 997 | 121 | 553 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 30 java.util.ArrayList |
| query | 10 | after-initial | 685 | 121 | 553 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-5 | 691 | 121 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 6 java.lang.Long; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-10 | 696 | 121 | 553 java.lang.Class; 48 java.lang.String; 11 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-15 | 701 | 121 | 553 java.lang.Class; 48 java.lang.String; 16 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-20 | 706 | 121 | 553 java.lang.Class; 48 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-remove | 660 | 121 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | before-listen | 660 | 121 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-initial-unsettled | 4164 | 121 | 800 java.util.HashMap; 800 java.util.HashMap$KeySet; 553 java.lang.Class; 500 com.google.firebase.Timestamp; 404 java.lang.String; 300 java.util.ArrayList |
| query | 100 | after-initial | 1062 | 121 | 553 java.lang.Class; 404 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-5 | 1066 | 121 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-10 | 1066 | 121 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-15 | 1061 | 121 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-20 | 1061 | 121 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-remove | 655 | 121 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | before-listen | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-initial-unsettled | 5188 | 121 | 2004 java.lang.String; 553 java.lang.Class; 500 com.google.firebase.firestore.QueryDocumentSnapshot; 500 com.google.firebase.firestore.DocumentChange; 424 java.util.HashMap; 424 java.util.HashMap$KeySet |
| query | 500 | after-initial | 2651 | 121 | 2004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-5 | 2655 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-10 | 2655 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-15 | 2655 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-20 | 2655 | 121 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-remove | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | before-listen | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-initial-unsettled | 8852 | 121 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 608 java.util.HashMap; 608 java.util.HashMap$KeySet; 553 java.lang.Class |
| query | 1000 | after-initial | 4651 | 121 | 4004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-5 | 4655 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-10 | 4655 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-15 | 4655 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-20 | 4655 | 121 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-remove | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | before-listen | 649 | 121 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-initial-unsettled | 686 | 123 | 554 java.lang.Class; 22 java.lang.Long; 8 java.lang.String; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 5 com.google.firebase.Timestamp |
| document | 1 | after-initial | 656 | 123 | 554 java.lang.Class; 21 java.lang.Long; 8 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-12 | 660 | 123 | 554 java.lang.Class; 21 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-24 | 664 | 123 | 554 java.lang.Class; 25 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-36 | 676 | 123 | 554 java.lang.Class; 37 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-48 | 688 | 123 | 554 java.lang.Class; 49 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-remove | 680 | 123 | 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | before-listen | 680 | 123 | 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-initial-unsettled | 8825 | 123 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 554 java.lang.Class |
| bulk | 1000 | after-initial | 4682 | 123 | 4004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-5 | 5682 | 123 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-10 | 5682 | 123 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-15 | 5682 | 123 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-20 | 5682 | 123 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-25 | 7682 | 123 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-30 | 7682 | 123 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-35 | 7682 | 123 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-40 | 7682 | 123 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-45 | 8682 | 123 | 8004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-50 | 8682 | 123 | 8004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-55 | 8687 | 123 | 8004 java.lang.String; 554 java.lang.Class; 56 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-60 | 8692 | 123 | 8004 java.lang.String; 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-remove | 690 | 123 | 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | before-listen | 690 | 123 | 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-initial-unsettled | 8841 | 125 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 556 java.lang.Class |
| local | 1000 | after-initial | 4697 | 125 | 4004 java.lang.String; 556 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-20 | 4662 | 91 | 3968 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-40 | 2898 | 91 | 2204 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-60 | 1698 | 92 | 1004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-80 | 3698 | 93 | 3004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-remove | 694 | 93 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | before-listen | 694 | 93 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-initial-unsettled | 8870 | 93 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 600 java.util.HashMap; 600 java.util.HashMap$KeySet; 557 java.lang.Class |
| local-metadata | 1000 | after-initial | 4698 | 93 | 4004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-20 | 4662 | 93 | 3968 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-40 | 2898 | 93 | 2204 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-60 | 1698 | 93 | 1004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-80 | 3698 | 93 | 3004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-remove | 694 | 93 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | before-listen | 694 | 93 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-initial-unsettled | 8841 | 93 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 557 java.lang.Class |
| churn | 1000 | after-initial | 4698 | 93 | 4004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-step-42 | 4702 | 99 | 4008 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-step-84 | 4726 | 100 | 4008 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-remove | 718 | 100 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network | 1000 | before-listen | 718 | 100 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network | 1000 | after-initial-unsettled | 8894 | 100 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 600 java.util.HashMap; 600 java.util.HashMap$KeySet; 557 java.lang.Class |
| network | 1000 | after-initial | 4722 | 100 | 4004 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network | 1000 | after-step-15 | 4726 | 101 | 4008 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network | 1000 | after-remove | 718 | 101 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network-metadata | 1000 | before-listen | 718 | 101 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network-metadata | 1000 | after-initial-unsettled | 8894 | 101 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 600 java.util.HashMap; 600 java.util.HashMap$KeySet; 557 java.lang.Class |
| network-metadata | 1000 | after-initial | 4722 | 101 | 4004 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network-metadata | 1000 | after-step-15 | 4726 | 101 | 4008 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network-metadata | 1000 | after-remove | 718 | 101 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| limit | 1000 | before-listen | 718 | 101 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| limit | 1000 | after-initial-unsettled | 8865 | 101 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 557 java.lang.Class |
| limit | 1000 | after-initial | 4722 | 101 | 4004 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| limit | 1000 | after-step-10 | 4726 | 101 | 4008 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| limit | 1000 | after-step-20 | 4922 | 101 | 4204 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| limit | 1000 | after-remove | 718 | 101 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
