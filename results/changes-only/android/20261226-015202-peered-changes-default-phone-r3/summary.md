# peered-changes summary

mode: peered-changes  
launchId: b3264c0b667a4f3a994397c0d320db46  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 3.398 ms without the harness's 1.825 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 3.778 ms without the harness's 4.555 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 8.276 ms without the harness's 9.950 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 7.847 ms without the harness's 11.565 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 8.495 ms without the harness's 9.085 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 8.823 ms without the harness's 7.831 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 7.896 ms without the harness's 10.680 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 8.496 ms without the harness's 18.746 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 7.573 ms without the harness's 9.647 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 7.445 ms without the harness's 10.028 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 60.721 ms without the harness's 4.266 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 61.005 ms without the harness's 12.169 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 53.924 ms without the harness's 2.787 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 53.111 ms without the harness's 4.932 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 76.516 ms without the harness's 2.769 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 59.043 ms without the harness's 3.183 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 66.725 ms without the harness's 3.414 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 84.197 ms without the harness's 2.859 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 65.643 ms without the harness's 3.055 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 83.237 ms without the harness's 2.706 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 197.851 ms without the harness's 2.716 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 220.051 ms without the harness's 2.168 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 224.484 ms without the harness's 2.649 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 210.908 ms without the harness's 2.321 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 279.150 ms without the harness's 2.051 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 236.454 ms without the harness's 2.382 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 248.060 ms without the harness's 2.180 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 260.148 ms without the harness's 2.199 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 261.719 ms without the harness's 2.483 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 279.061 ms without the harness's 2.011 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 586.458 ms without the harness's 2.461 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 780.232 ms without the harness's 2.611 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 866.475 ms without the harness's 2.816 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 1010.745 ms without the harness's 3.372 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 1158.501 ms without the harness's 17.488 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 1334.030 ms without the harness's 3.469 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 1446.146 ms without the harness's 3.440 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 1588.581 ms without the harness's 3.524 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 1747.995 ms without the harness's 3.275 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 822.191 ms without the harness's 2.697 ms  
queryFrames: local-1000: binding  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 4.201 ms without the harness's 8.238 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 4.287 ms without the harness's 10.340 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 4.124 ms without the harness's 9.718 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 4.454 ms without the harness's 20.240 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 8.608 ms without the harness's 31.414 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 6.912 ms without the harness's 28.320 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 6.306 ms without the harness's 15.532 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 7.561 ms without the harness's 20.907 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 7.475 ms without the harness's 10.449 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 3.965 ms without the harness's 18.594 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 64.193 ms without the harness's 8.248 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 70.268 ms without the harness's 6.758 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 61.494 ms without the harness's 5.934 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 73.684 ms without the harness's 5.690 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 58.603 ms without the harness's 6.816 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 68.147 ms without the harness's 13.836 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 53.853 ms without the harness's 6.007 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 65.261 ms without the harness's 6.908 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 69.734 ms without the harness's 6.191 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 62.918 ms without the harness's 5.752 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 190.125 ms without the harness's 4.526 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 199.525 ms without the harness's 3.834 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 234.504 ms without the harness's 4.433 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 213.834 ms without the harness's 4.572 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 227.110 ms without the harness's 4.522 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 239.002 ms without the harness's 4.497 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 249.387 ms without the harness's 14.803 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 230.361 ms without the harness's 3.974 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 235.114 ms without the harness's 4.421 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 262.969 ms without the harness's 6.764 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 565.386 ms without the harness's 4.150 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 710.841 ms without the harness's 4.172 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 840.192 ms without the harness's 4.818 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 1031.537 ms without the harness's 5.074 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 1171.965 ms without the harness's 5.668 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 1266.155 ms without the harness's 5.592 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 1427.332 ms without the harness's 17.223 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 1596.563 ms without the harness's 21.235 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 1885.521 ms without the harness's 5.798 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 877.697 ms without the harness's 3.866 ms  
queryFrames: local-metadata-1000: binding  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 777.006 ms without the harness's 2.510 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 1031.018 ms without the harness's 3.426 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 1278.964 ms without the harness's 2.528 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 1557.016 ms without the harness's 2.922 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 1827.594 ms without the harness's 2.599 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 2146.862 ms without the harness's 2.848 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 1463.580 ms without the harness's 2.809 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 1398.512 ms without the harness's 14.645 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 1709.580 ms without the harness's 2.590 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 2133.039 ms without the harness's 3.282 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 2382.564 ms without the harness's 3.576 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 2734.420 ms without the harness's 2.410 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 1561.329 ms without the harness's 23.092 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 1409.249 ms without the harness's 2.655 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 1738.760 ms without the harness's 2.513 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 1996.479 ms without the harness's 2.696 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 2345.805 ms without the harness's 2.668 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 2719.155 ms without the harness's 3.445 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 8.875 ms without the harness's 3.751 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 6.113 ms without the harness's 5.207 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 8.326 ms without the harness's 5.751 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 7.048 ms without the harness's 5.365 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 10.269 ms without the harness's 31.768 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 7.756 ms without the harness's 4.792 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 7.272 ms without the harness's 7.305 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 16.756 ms without the harness's 6.338 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 16.794 ms without the harness's 6.677 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 20.073 ms without the harness's 6.353 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 8.020 ms without the harness's 6.275 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 17.229 ms without the harness's 5.627 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 18.199 ms without the harness's 16.682 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 7.950 ms without the harness's 4.869 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 11.205 ms without the harness's 7.026 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 17.189 ms without the harness's 6.098 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 17.158 ms without the harness's 7.743 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 16.772 ms without the harness's 6.632 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 18.201 ms without the harness's 6.530 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 7.113 ms without the harness's 5.858 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 17.573 ms without the harness's 6.525 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 16.341 ms without the harness's 3.963 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 3.964 ms without the harness's 21.527 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 7.676 ms without the harness's 7.717 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 747.296 ms without the harness's 2.787 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 1031.695 ms without the harness's 2.172 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 1284.182 ms without the harness's 2.209 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 911.217 ms without the harness's 3.280 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 1227.989 ms without the harness's 4.038 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 1421.863 ms without the harness's 3.580 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 1325.571 ms without the harness's 23.409 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 1407.618 ms without the harness's 2.325 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 1741.803 ms without the harness's 3.108 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 2027.709 ms without the harness's 3.988 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 2375.686 ms without the harness's 2.545 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 2777.992 ms without the harness's 2.180 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 1555.487 ms without the harness's 2.972 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 1431.190 ms without the harness's 2.782 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 1745.212 ms without the harness's 2.354 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 856.475 ms without the harness's 2.709 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 862.659 ms without the harness's 3.628 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 1207.195 ms without the harness's 3.727 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 6.272 ms without the harness's 3.694 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 5.190 ms without the harness's 30.342 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 3.596 ms without the harness's 4.089 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 4.550 ms without the harness's 4.724 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 5.059 ms without the harness's 6.170 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 2.881 ms without the harness's 4.979 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 5.426 ms without the harness's 5.903 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 3.458 ms without the harness's 5.014 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 10.726 ms without the harness's 6.807 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 11.536 ms without the harness's 21.698 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 9.563 ms without the harness's 7.694 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 11.677 ms without the harness's 9.019 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 5.343 ms without the harness's 6.665 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 4.595 ms without the harness's 4.544 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 10.837 ms without the harness's 8.950 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 11.408 ms without the harness's 9.672 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 11.285 ms without the harness's 8.387 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 11.059 ms without the harness's 10.860 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 11.821 ms without the harness's 23.321 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 7.629 ms without the harness's 23.731 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 6.533 ms without the harness's 11.563 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 6.604 ms without the harness's 10.791 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 7.033 ms without the harness's 12.622 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 6.937 ms without the harness's 8.526 ms  
queryFrames: churn-1000: binding  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 1: events 1-1; callback-thread CPU 4.683 ms without the harness's 0.195 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 1: events 2-2; callback-thread CPU 4.057 ms without the harness's 0.165 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 1: events 3-3; callback-thread CPU 1.824 ms without the harness's 2.665 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 2: events 4-4; callback-thread CPU 0.934 ms without the harness's 0.073 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 2: events 5-5; callback-thread CPU 1.608 ms without the harness's 0.345 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 2: events 6-6; callback-thread CPU 8.011 ms without the harness's 9.222 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.612 ms without the harness's 0.162 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 3: events 8-8; callback-thread CPU 1.293 ms without the harness's 0.245 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 3: events 9-9; callback-thread CPU 7.113 ms without the harness's 11.208 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.657 ms without the harness's 0.054 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 4: events 11-11; callback-thread CPU 1.823 ms without the harness's 0.323 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 4: events 12-12; callback-thread CPU 7.646 ms without the harness's 12.009 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.759 ms without the harness's 0.166 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 5: events 14-14; callback-thread CPU 1.674 ms without the harness's 0.359 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 5: events 15-15; callback-thread CPU 6.441 ms without the harness's 10.686 ms  
queryFrames: network-1000: binding  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 1.507 ms without the harness's 4.031 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 0.680 ms without the harness's 3.443 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 3.400 ms without the harness's 4.804 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 0.465 ms without the harness's 3.869 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 0.576 ms without the harness's 4.609 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 5.225 ms without the harness's 12.437 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 0.916 ms without the harness's 13.960 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 1.005 ms without the harness's 3.620 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 3.013 ms without the harness's 13.219 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 0.693 ms without the harness's 11.882 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 0.909 ms without the harness's 3.787 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 7.353 ms without the harness's 8.146 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 0.517 ms without the harness's 3.776 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 1.272 ms without the harness's 16.570 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 7.218 ms without the harness's 12.591 ms  
queryFrames: network-metadata-1000: binding  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 3.212 ms without the harness's 3.296 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 3.107 ms without the harness's 4.549 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 1.889 ms without the harness's 4.067 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 2.076 ms without the harness's 2.999 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 2.972 ms without the harness's 4.072 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 7.864 ms without the harness's 8.042 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 7.862 ms without the harness's 12.368 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 3.945 ms without the harness's 5.733 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 6.919 ms without the harness's 6.563 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 6.758 ms without the harness's 12.551 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 69.189 ms without the harness's 2.650 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 63.654 ms without the harness's 3.120 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 55.029 ms without the harness's 4.147 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 82.639 ms without the harness's 2.999 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 65.971 ms without the harness's 2.670 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 80.726 ms without the harness's 3.220 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 63.853 ms without the harness's 2.502 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 66.439 ms without the harness's 13.048 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 68.442 ms without the harness's 2.557 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 59.282 ms without the harness's 3.568 ms  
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
| warmup | 10 | initial | 1 | 440 | 16.6 [16.6–16.6] | 16.3 [16.3–16.3] | 0.0 [0.0–0.0] | 0 | 436 | 442.0 [442.0–442.0] | 360.0 [360.0–360.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 2.6 [2.1–3.1] | 2.5 [2.1–3.0] | 0.0 [0.0–0.0] | 0 | 38 | 171.0 [167.0–171.0] | 38.0 [38.0–38.0] | 18 |
| query | 10 | initial | 1 | 440 | 16.9 [16.9–16.9] | 16.6 [16.6–16.6] | 0.0 [0.0–0.0] | 0 | 368 | 442.0 [442.0–442.0] | 355.0 [355.0–355.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 2.4 [2.2–2.6] | 2.4 [2.2–2.6] | 0.0 [0.0–0.0] | 0 | 38 | 176.5 [167.0–184.0] | 39.0 [38.0–39.0] | 39 |
| query | 10 | update | 16 | 440 | 3.2 [1.1–5.8] | 3.1 [1.1–5.5] | 0.0 [0.0–0.0] | 0 | 37 | 269.5 [204.0–336.0] | 132.5 [75.0–191.0] | 16 |
| query | 100 | initial | 1 | 4400 | 53.0 [53.0–53.0] | 52.4 [52.4–52.4] | 0.0 [0.0–0.0] | 0 | 3946 | 3609.0 [3609.0–3609.0] | 3505.0 [3505.0–3505.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 2.6 [2.1–4.1] | 2.6 [2.1–3.9] | 0.0 [0.0–0.0] | 0 | 38 | 548.0 [544.0–548.0] | 38.0 [38.0–38.0] | 78 |
| query | 100 | update | 16 | 4400 | 3.2 [1.7–7.0] | 3.1 [1.7–6.6] | 0.0 [0.0–0.0] | 0 | 37 | 638.5 [581.0–696.0] | 130.5 [75.0–186.0] | 80 |
| query | 500 | initial | 1 | 22000 | 496.4 [496.4–496.4] | 318.9 [318.9–318.9] | 23.1 [23.1–23.1] | 3 | 18899 | 7552.0 [7552.0–7552.0] | 7448.0 [7448.0–7448.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 2.4 [1.4–2.7] | 2.3 [1.4–2.7] | 0.0 [0.0–0.0] | 0 | 38 | 2148.0 [2144.0–2148.0] | 38.0 [38.0–38.0] | 171 |
| query | 500 | update | 16 | 22000 | 2.6 [1.6–5.0] | 2.5 [1.5–4.9] | 0.0 [0.0–0.0] | 0 | 37 | 2238.5 [2181.0–2296.0] | 130.5 [75.0–186.0] | 169 |
| query | 1000 | initial | 1 | 44000 | 1118.0 [1118.0–1118.0] | 703.6 [703.6–703.6] | 41.6 [41.6–41.6] | 6 | 37846 | 10516.0 [10516.0–10516.0] | 10412.0 [10412.0–10412.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 4.1 [1.4–6.6] | 3.9 [1.3–6.2] | 0.0 [0.0–0.0] | 0 | 38 | 4148.0 [4144.0–4148.0] | 38.0 [38.0–38.0] | 286 |
| query | 1000 | update | 16 | 44000 | 4.5 [1.6–6.4] | 4.4 [1.6–6.2] | 0.0 [0.0–0.0] | 0 | 37 | 4238.5 [4181.0–4296.0] | 130.5 [75.0–186.0] | 246 |
| document | 1 | initial | 1 | 44 | 1.7 [1.7–1.7] | 1.7 [1.7–1.7] | 0.0 [0.0–0.0] | 0 | 36 | 141.0 [141.0–141.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 1.3 [1.1–2.9] | 1.2 [1.1–2.7] | 0.0 [0.0–0.0] | 0 | 37 | 154.0 [145.0–178.0] | 35.0 [34.0–35.0] | 12 |
| document | 1 | update | 45 | 44 | 3.9 [0.9–6.6] | 3.6 [0.9–5.7] | 0.0 [0.0–0.0] | 0 | 36 | 353.0 [179.0–551.0] | 238.0 [68.0–420.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 1104.0 [1104.0–1104.0] | 685.1 [685.1–685.1] | 44.1 [44.1–44.1] | 6 | 36613 | 10559.0 [10559.0–10559.0] | 10424.0 [10424.0–10424.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 338.7 [267.4–455.5] | 235.1 [182.8–279.0] | 17.2 [8.6–25.3] | 1 | 9150 | 13021.0 [9285.0–16208.0] | 8055.0 [5113.0–11077.0] | 600 |
| bulk | 1000 | update-750 | 20 | 44000 | 1373.7 [846.5–1683.6] | 849.5 [530.5–1136.4] | 63.1 [36.9–80.4] | 5 | 27450 | 25193.0 [13727.0–33755.0] | 18056.0 [8566.0–26618.0] | 1654 |
| bulk | 1000 | update-1000 | 20 | 44000 | 1813.9 [1167.8–2458.1] | 1030.6 [745.6–1585.3] | 81.9 [64.1–140.2] | 7 | 36603 | 25370.5 [17703.0–42401.0] | 17231.0 [10525.0–34259.0] | 2107 |
| local | 1000 | initial | 1 | 44000 | 1190.2 [1190.2–1190.2] | 736.3 [736.3–736.3] | 49.8 [49.8–49.8] | 6 | 36612 | 10568.0 [10568.0–10568.0] | 10423.0 [10423.0–10423.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 5.9 [0.8–6.7] | 5.8 [0.8–6.6] | 0.0 [0.0–0.0] | 0 | 37 | 4273.0 [4188.0–4426.0] | 121.0 [36.0–274.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 63.1 [50.1–156.2] | 61.9 [49.8–82.5] | 0.0 [0.0–19.7] | 0 | 1798 | 7285.5 [5675.0–8630.0] | 3168.5 [1558.0–4513.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 347.7 [258.6–483.4] | 238.5 [193.3–275.9] | 20.5 [9.2–31.3] | 2 | 9150 | 8928.5 [7305.0–11500.0] | 6575.5 [4952.0–9147.0] |  |
| local | 1000 | write-750 | 10 | 44000 | 1639.2 [868.0–3814.5] | 1078.6 [579.3–1745.0] | 69.6 [37.3–112.2] | 6 | 27454 | 25897.5 [9738.0–46075.0] | 24744.5 [8585.0–44922.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 1198.1 [1198.1–1198.1] | 754.9 [754.9–754.9] | 49.1 [49.1–49.1] | 6 | 36628 | 10540.0 [10540.0–10540.0] | 10391.0 [10391.0–10391.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 3.9 [1.4–6.5] | 3.7 [1.4–6.0] | 0.0 [0.0–0.0] | 0 | 37 | 4263.5 [4188.0–4339.0] | 110.5 [35.0–186.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 0.2 [0.1–0.4] | 0.2 [0.1–0.3] | 0.0 [0.0–0.0] | 0 | 0 | 4228.5 [4160.0–4304.0] | 75.5 [7.0–151.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 64.1 [53.6–143.4] | 62.9 [52.7–72.4] | 0.0 [0.0–12.9] | 0 | 1799 | 7016.5 [5675.0–7794.0] | 2899.5 [1558.0–3677.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 0.1 [0.0–0.2] | 0.1 [0.0–0.2] | 0.0 [0.0–0.0] | 0 | 0 | 5925.0 [4364.0–7486.0] | 1808.0 [247.0–3369.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 349.6 [265.3–426.7] | 230.6 [187.6–261.0] | 23.3 [9.3–31.1] | 2 | 9153 | 9232.5 [7503.0–11409.0] | 6879.5 [5150.0–9056.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 0.1 [0.0–0.1] | 0.1 [0.0–0.1] | 0.0 [0.0–0.0] | 0 | 0 | 6762.0 [3315.0–8368.0] | 4409.0 [962.0–6015.0] |  |
| local-metadata | 1000 | write-750 | 10 | 44000 | 1870.2 [809.8–2639.8] | 1099.6 [562.3–1883.1] | 74.8 [37.3–98.3] | 5 | 27466 | 30482.0 [9684.0–46071.0] | 29329.0 [8531.0–44918.0] |  |
| local-metadata | 1000 | ack-750 | 10 | 44000 | 0.1 [0.0–0.1] | 0.1 [0.0–0.1] | 0.0 [0.0–0.0] | 0 | 0 | 22951.5 [5524.0–45240.0] | 21798.5 [4371.0–44087.0] |  |
| churn | 1000 | initial | 1 | 44000 | 1187.4 [1187.4–1187.4] | 749.2 [749.2–749.2] | 51.2 [51.2–51.2] | 6 | 36612 | 10575.0 [10575.0–10575.0] | 10426.0 [10426.0–10426.0] |  |
| churn | 1000 | churn | 36 | 44000 | 2443.6 [1158.5–4029.5] | 1508.5 [746.4–2776.7] | 90.6 [62.5–171.9] | 7 | 36603 | 32371.5 [14435.0–46061.0] | 28216.5 [10278.0–41904.0] |  |
| churn | 1000 | trickle | 48 | 44000 | 7.3 [2.5–19.0] | 7.2 [2.4–18.6] | 0.0 [0.0–1.0] | 0 | 37 | 28304.5 [4203.0–43015.0] | 24147.5 [50.0–38862.0] |  |
| network | 1000 | initial | 1 | 44000 | 1201.2 [1201.2–1201.2] | 763.4 [763.4–763.4] | 52.0 [52.0–52.0] | 6 | 36620 | 10599.0 [10599.0–10599.0] | 10426.0 [10426.0–10426.0] |  |
| network | 1000 | update | 5 | 44000 | 6.4 [1.3–6.9] | 6.2 [1.3–6.8] | 0.0 [0.0–0.0] | 0 | 37 | 4295.0 [4217.0–4373.0] | 118.0 [40.0–196.0] | 218 |
| network-metadata | 1000 | initial | 1 | 44000 | 1173.2 [1173.2–1173.2] | 737.7 [737.7–737.7] | 50.5 [50.5–50.5] | 6 | 36635 | 10564.0 [10564.0–10564.0] | 10391.0 [10391.0–10391.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 0 | 4224.0 [4181.0–4267.0] | 47.0 [4.0–90.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 0.1 [0.1–0.2] | 0.1 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 0 | 4226.0 [4183.0–4269.0] | 49.0 [6.0–92.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 4.5 [2.4–6.3] | 4.5 [2.3–6.2] | 0.0 [0.0–0.0] | 0 | 37 | 4264.0 [4221.0–4307.0] | 87.0 [44.0–130.0] | 226 |
| limit | 1000 | initial | 1 | 44000 | 1205.9 [1205.9–1205.9] | 758.5 [758.5–758.5] | 52.1 [52.1–52.1] | 6 | 36612 | 10599.0 [10599.0–10599.0] | 10426.0 [10426.0–10426.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 2.8 [1.4–6.8] | 2.8 [1.3–6.6] | 0.0 [0.0–0.0] | 0 | 37 | 4298.0 [4216.0–4456.0] | 121.0 [39.0–279.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 67.7 [53.1–159.9] | 64.7 [52.8–81.2] | 0.0 [0.0–16.9] | 0 | 1849 | 7835.5 [5984.0–9870.0] | 3654.5 [1803.0–5689.0] |  |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 10 (e.g. "46080 outstanding GREFs. Performing a full GC!")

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
| warmup | 10 | before-listen | 643 | 127 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-initial-unsettled | 997 | 127 | 553 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 30 java.util.ArrayList |
| warmup | 10 | after-initial | 685 | 127 | 553 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-update-1 | 689 | 127 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-update-2 | 689 | 127 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-update-3 | 689 | 126 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| warmup | 10 | after-remove | 643 | 126 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | before-listen | 643 | 126 | 553 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-initial-unsettled | 997 | 126 | 553 java.lang.Class; 80 java.util.HashMap; 80 java.util.HashMap$KeySet; 50 com.google.firebase.Timestamp; 44 java.lang.String; 30 java.util.ArrayList |
| query | 10 | after-initial | 685 | 126 | 553 java.lang.Class; 44 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 java.lang.Long; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-5 | 691 | 126 | 553 java.lang.Class; 48 java.lang.String; 6 android.os.Binder; 6 java.lang.Long; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-10 | 696 | 126 | 553 java.lang.Class; 48 java.lang.String; 11 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-15 | 701 | 126 | 553 java.lang.Class; 48 java.lang.String; 16 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-update-20 | 706 | 126 | 553 java.lang.Class; 48 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 10 | after-remove | 660 | 126 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | before-listen | 660 | 126 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-initial-unsettled | 4164 | 126 | 800 java.util.HashMap; 800 java.util.HashMap$KeySet; 553 java.lang.Class; 500 com.google.firebase.Timestamp; 404 java.lang.String; 300 java.util.ArrayList |
| query | 100 | after-initial | 1062 | 126 | 553 java.lang.Class; 404 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-5 | 1066 | 126 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-10 | 1066 | 126 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-15 | 1066 | 126 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-update-20 | 1066 | 126 | 553 java.lang.Class; 408 java.lang.String; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 100 | after-remove | 660 | 126 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | before-listen | 660 | 126 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-initial-unsettled | 5199 | 126 | 2004 java.lang.String; 553 java.lang.Class; 500 com.google.firebase.firestore.DocumentChange; 500 com.google.firebase.firestore.QueryDocumentSnapshot; 424 java.util.HashMap; 424 java.util.HashMap$KeySet |
| query | 500 | after-initial | 2662 | 126 | 2004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-update-5 | 2666 | 126 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-update-10 | 2666 | 126 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-update-15 | 2666 | 126 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-update-20 | 2666 | 126 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 500 | after-remove | 660 | 126 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | before-listen | 660 | 126 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-initial-unsettled | 8863 | 126 | 4004 java.lang.String; 1000 com.google.firebase.firestore.DocumentChange; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 608 java.util.HashMap; 608 java.util.HashMap$KeySet; 553 java.lang.Class |
| query | 1000 | after-initial | 4662 | 126 | 4004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-5 | 4666 | 126 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-10 | 4666 | 126 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-15 | 4666 | 126 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-update-20 | 4666 | 126 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| query | 1000 | after-remove | 660 | 126 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | before-listen | 660 | 126 | 553 java.lang.Class; 21 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-initial-unsettled | 697 | 128 | 554 java.lang.Class; 22 java.lang.Long; 8 java.lang.String; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 6 android.os.Binder |
| document | 1 | after-initial | 667 | 128 | 554 java.lang.Class; 21 java.lang.Long; 8 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-12 | 671 | 128 | 554 java.lang.Class; 21 java.lang.Long; 12 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-24 | 675 | 128 | 554 java.lang.Class; 25 java.lang.Long; 12 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-36 | 687 | 128 | 554 java.lang.Class; 37 java.lang.Long; 12 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-update-48 | 699 | 128 | 554 java.lang.Class; 49 java.lang.Long; 12 java.lang.String; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| document | 1 | after-remove | 691 | 128 | 554 java.lang.Class; 51 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| bulk | 1000 | before-listen | 691 | 128 | 554 java.lang.Class; 51 java.lang.Long; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| bulk | 1000 | after-initial-unsettled | 8836 | 128 | 4004 java.lang.String; 1000 com.google.firebase.firestore.DocumentChange; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 554 java.lang.Class |
| bulk | 1000 | after-initial | 4693 | 128 | 4004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| bulk | 1000 | after-update-5 | 5693 | 128 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| bulk | 1000 | after-update-10 | 5693 | 128 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| bulk | 1000 | after-update-15 | 5693 | 128 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| bulk | 1000 | after-update-20 | 5693 | 128 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| bulk | 1000 | after-update-25 | 7693 | 128 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 6 android.os.Binder; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl |
| bulk | 1000 | after-update-30 | 7688 | 128 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-35 | 7688 | 128 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-40 | 7688 | 128 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-45 | 8688 | 128 | 8004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| bulk | 1000 | after-update-50 | 8682 | 128 | 8004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-55 | 8687 | 128 | 8004 java.lang.String; 554 java.lang.Class; 56 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-60 | 8692 | 128 | 8004 java.lang.String; 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-remove | 690 | 128 | 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | before-listen | 690 | 128 | 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-initial-unsettled | 8869 | 130 | 4004 java.lang.String; 1000 com.google.firebase.firestore.DocumentChange; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 600 java.util.HashMap; 600 java.util.HashMap$KeySet; 556 java.lang.Class |
| local | 1000 | after-initial | 4697 | 130 | 4004 java.lang.String; 556 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-20 | 4662 | 91 | 3968 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-40 | 2898 | 91 | 2204 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-60 | 1698 | 92 | 1004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-80 | 3698 | 92 | 3004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-remove | 694 | 92 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | before-listen | 694 | 92 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-initial-unsettled | 8870 | 92 | 4004 java.lang.String; 1000 com.google.firebase.firestore.DocumentChange; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 600 java.util.HashMap; 600 java.util.HashMap$KeySet; 557 java.lang.Class |
| local-metadata | 1000 | after-initial | 4698 | 92 | 4004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-20 | 4662 | 92 | 3968 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-40 | 2898 | 92 | 2204 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-60 | 1698 | 92 | 1004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-80 | 3698 | 92 | 3004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-remove | 694 | 92 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | before-listen | 694 | 92 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-initial-unsettled | 8841 | 92 | 4004 java.lang.String; 1000 com.google.firebase.firestore.DocumentChange; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 557 java.lang.Class |
| churn | 1000 | after-initial | 4698 | 92 | 4004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-step-42 | 4702 | 92 | 4008 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-step-84 | 4726 | 92 | 4008 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-remove | 718 | 92 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network | 1000 | before-listen | 718 | 92 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network | 1000 | after-initial-unsettled | 8865 | 92 | 4004 java.lang.String; 1000 com.google.firebase.firestore.DocumentChange; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 557 java.lang.Class |
| network | 1000 | after-initial | 4722 | 92 | 4004 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network | 1000 | after-step-15 | 4726 | 92 | 4008 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network | 1000 | after-remove | 718 | 92 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network-metadata | 1000 | before-listen | 718 | 92 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network-metadata | 1000 | after-initial-unsettled | 8894 | 92 | 4004 java.lang.String; 1000 com.google.firebase.firestore.DocumentChange; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 600 java.util.HashMap; 600 java.util.HashMap$KeySet; 557 java.lang.Class |
| network-metadata | 1000 | after-initial | 4722 | 92 | 4004 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network-metadata | 1000 | after-step-15 | 4726 | 92 | 4008 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network-metadata | 1000 | after-remove | 718 | 92 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| limit | 1000 | before-listen | 718 | 92 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| limit | 1000 | after-initial-unsettled | 8865 | 92 | 4004 java.lang.String; 1000 com.google.firebase.firestore.DocumentChange; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 557 java.lang.Class |
| limit | 1000 | after-initial | 4722 | 92 | 4004 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| limit | 1000 | after-step-10 | 4726 | 92 | 4008 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| limit | 1000 | after-step-20 | 4922 | 92 | 4204 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| limit | 1000 | after-remove | 718 | 92 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
