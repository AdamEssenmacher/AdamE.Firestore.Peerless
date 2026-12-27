# peered-changes summary

mode: peered-changes  
launchId: ca307628ff46442fb328576ead964793  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 2.958 ms without the harness's 2.200 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 4.685 ms without the harness's 7.229 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 8.143 ms without the harness's 10.370 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 7.865 ms without the harness's 10.070 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 7.987 ms without the harness's 11.741 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 8.765 ms without the harness's 10.986 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 8.778 ms without the harness's 11.863 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 8.426 ms without the harness's 18.959 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 8.256 ms without the harness's 12.589 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 8.332 ms without the harness's 11.848 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 69.587 ms without the harness's 2.902 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 70.802 ms without the harness's 14.374 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 64.004 ms without the harness's 4.543 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 58.807 ms without the harness's 5.409 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 94.101 ms without the harness's 3.329 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 66.472 ms without the harness's 3.127 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 67.417 ms without the harness's 3.052 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 88.451 ms without the harness's 2.929 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 71.410 ms without the harness's 4.537 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 84.891 ms without the harness's 2.756 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 200.751 ms without the harness's 3.158 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 231.716 ms without the harness's 2.046 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 230.563 ms without the harness's 2.907 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 217.971 ms without the harness's 3.190 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 283.926 ms without the harness's 2.031 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 238.180 ms without the harness's 3.169 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 238.908 ms without the harness's 2.142 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 266.252 ms without the harness's 2.693 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 245.307 ms without the harness's 2.735 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 266.517 ms without the harness's 1.964 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 586.218 ms without the harness's 2.270 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 755.869 ms without the harness's 2.372 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 892.408 ms without the harness's 2.864 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 1043.571 ms without the harness's 3.115 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 1196.854 ms without the harness's 3.919 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 1358.829 ms without the harness's 3.562 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 1427.378 ms without the harness's 3.371 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 1634.883 ms without the harness's 3.321 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 1756.675 ms without the harness's 3.405 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 810.135 ms without the harness's 2.561 ms  
queryFrames: local-1000: binding  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 3.714 ms without the harness's 7.422 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 3.438 ms without the harness's 8.106 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 2.985 ms without the harness's 18.539 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 6.687 ms without the harness's 26.635 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 7.351 ms without the harness's 33.161 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 6.900 ms without the harness's 22.537 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 3.292 ms without the harness's 18.551 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 6.109 ms without the harness's 26.387 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 7.414 ms without the harness's 26.773 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 7.085 ms without the harness's 22.047 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 67.780 ms without the harness's 8.269 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 74.375 ms without the harness's 7.417 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 66.538 ms without the harness's 6.732 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 87.554 ms without the harness's 6.583 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 58.474 ms without the harness's 6.936 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 70.918 ms without the harness's 13.420 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 60.428 ms without the harness's 5.787 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 66.548 ms without the harness's 5.832 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 75.886 ms without the harness's 6.524 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 61.587 ms without the harness's 8.710 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 195.635 ms without the harness's 8.747 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 236.774 ms without the harness's 3.697 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 213.648 ms without the harness's 7.658 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 209.581 ms without the harness's 7.668 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 240.277 ms without the harness's 3.773 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 246.426 ms without the harness's 4.519 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 250.018 ms without the harness's 22.235 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 230.281 ms without the harness's 7.564 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 265.366 ms without the harness's 3.866 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 247.850 ms without the harness's 4.614 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 587.411 ms without the harness's 4.260 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 737.712 ms without the harness's 4.295 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 844.476 ms without the harness's 4.853 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 1007.554 ms without the harness's 5.137 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 1135.044 ms without the harness's 5.345 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 1303.711 ms without the harness's 5.561 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 1448.374 ms without the harness's 5.489 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 1639.892 ms without the harness's 20.607 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 1778.396 ms without the harness's 5.773 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 872.746 ms without the harness's 4.495 ms  
queryFrames: local-metadata-1000: binding  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 767.151 ms without the harness's 2.015 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 1029.335 ms without the harness's 3.707 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 1294.376 ms without the harness's 3.183 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 1518.888 ms without the harness's 2.810 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 1830.541 ms without the harness's 2.642 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 2104.417 ms without the harness's 2.453 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 1499.026 ms without the harness's 2.742 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 1400.319 ms without the harness's 15.161 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 1758.449 ms without the harness's 2.541 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 2026.977 ms without the harness's 4.155 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 2426.660 ms without the harness's 3.176 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 2761.643 ms without the harness's 3.066 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 1585.271 ms without the harness's 24.937 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 1422.022 ms without the harness's 2.601 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 1702.382 ms without the harness's 2.753 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 2061.316 ms without the harness's 15.378 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 2346.071 ms without the harness's 2.543 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 2748.952 ms without the harness's 3.420 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 6.957 ms without the harness's 18.644 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 8.013 ms without the harness's 6.170 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 8.662 ms without the harness's 5.738 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 7.614 ms without the harness's 5.866 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 12.345 ms without the harness's 7.521 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 20.530 ms without the harness's 6.421 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 20.251 ms without the harness's 5.965 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 15.247 ms without the harness's 6.966 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 20.040 ms without the harness's 15.223 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 8.052 ms without the harness's 6.573 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 17.680 ms without the harness's 6.945 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 18.441 ms without the harness's 7.339 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 20.503 ms without the harness's 6.166 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 9.626 ms without the harness's 7.136 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 19.843 ms without the harness's 6.602 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 18.887 ms without the harness's 7.097 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 9.469 ms without the harness's 8.888 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 57.048 ms without the harness's 14.701 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 2.329 ms without the harness's 4.747 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 2.611 ms without the harness's 5.135 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 5.105 ms without the harness's 7.632 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 6.429 ms without the harness's 13.152 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 6.447 ms without the harness's 12.281 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 6.033 ms without the harness's 14.451 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 750.983 ms without the harness's 2.693 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 1043.261 ms without the harness's 2.577 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 1288.944 ms without the harness's 3.434 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 918.492 ms without the harness's 3.239 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 1220.530 ms without the harness's 3.015 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 1434.497 ms without the harness's 3.444 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 1286.928 ms without the harness's 24.173 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 1404.812 ms without the harness's 2.826 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 1691.592 ms without the harness's 2.614 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 2056.953 ms without the harness's 2.869 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 2348.395 ms without the harness's 2.618 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 2815.332 ms without the harness's 3.294 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 1531.300 ms without the harness's 2.882 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 1390.797 ms without the harness's 3.116 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 1705.600 ms without the harness's 3.506 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 2056.901 ms without the harness's 2.476 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 2446.255 ms without the harness's 2.558 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 2687.062 ms without the harness's 2.961 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 7.743 ms without the harness's 2.591 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 8.122 ms without the harness's 29.867 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 9.737 ms without the harness's 4.589 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 10.488 ms without the harness's 5.016 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 6.273 ms without the harness's 3.652 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 19.821 ms without the harness's 4.979 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 18.675 ms without the harness's 5.194 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 17.524 ms without the harness's 5.903 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 20.704 ms without the harness's 5.416 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 16.965 ms without the harness's 10.858 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 19.379 ms without the harness's 4.862 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 8.831 ms without the harness's 4.886 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 17.855 ms without the harness's 5.350 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 18.498 ms without the harness's 5.396 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 7.182 ms without the harness's 3.973 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 19.461 ms without the harness's 6.210 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 19.130 ms without the harness's 7.401 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 19.712 ms without the harness's 5.977 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 18.791 ms without the harness's 34.852 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 7.748 ms without the harness's 5.067 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 5.689 ms without the harness's 5.133 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 10.374 ms without the harness's 6.050 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 15.626 ms without the harness's 6.224 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 17.467 ms without the harness's 8.997 ms  
queryFrames: churn-1000: binding  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 1: events 1-1; callback-thread CPU 1.660 ms without the harness's 0.230 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 1: events 2-2; callback-thread CPU 1.490 ms without the harness's 0.115 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 1: events 3-3; callback-thread CPU 3.083 ms without the harness's 4.415 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 2: events 4-4; callback-thread CPU 1.176 ms without the harness's 0.053 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 2: events 5-5; callback-thread CPU 1.175 ms without the harness's 0.128 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 2: events 6-6; callback-thread CPU 7.062 ms without the harness's 12.547 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.834 ms without the harness's 0.168 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 3: events 8-8; callback-thread CPU 1.354 ms without the harness's 0.263 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 3: events 9-9; callback-thread CPU 6.446 ms without the harness's 10.525 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.648 ms without the harness's 0.152 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 4: events 11-11; callback-thread CPU 1.344 ms without the harness's 0.274 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 4: events 12-12; callback-thread CPU 7.820 ms without the harness's 13.382 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.829 ms without the harness's 0.163 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 5: events 14-14; callback-thread CPU 1.538 ms without the harness's 0.348 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 5: events 15-15; callback-thread CPU 7.109 ms without the harness's 8.688 ms  
queryFrames: network-1000: binding  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 1.333 ms without the harness's 4.012 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 0.943 ms without the harness's 4.288 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 3.022 ms without the harness's 4.313 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 0.472 ms without the harness's 6.220 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 1.009 ms without the harness's 5.664 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 2.882 ms without the harness's 5.451 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 0.408 ms without the harness's 4.825 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 0.648 ms without the harness's 3.270 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 1.946 ms without the harness's 9.503 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 0.339 ms without the harness's 1.965 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 1.385 ms without the harness's 17.361 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 3.816 ms without the harness's 15.923 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 0.558 ms without the harness's 11.830 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 1.116 ms without the harness's 13.155 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 2.148 ms without the harness's 4.260 ms  
queryFrames: network-metadata-1000: binding  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 2.302 ms without the harness's 3.805 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 3.179 ms without the harness's 4.890 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 3.422 ms without the harness's 5.273 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 2.910 ms without the harness's 4.242 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 6.146 ms without the harness's 11.194 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 8.418 ms without the harness's 10.484 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 6.939 ms without the harness's 13.081 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 8.059 ms without the harness's 7.792 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 1.784 ms without the harness's 2.666 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 2.362 ms without the harness's 3.091 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 66.251 ms without the harness's 2.714 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 64.773 ms without the harness's 2.548 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 57.924 ms without the harness's 3.006 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 92.943 ms without the harness's 3.297 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 65.961 ms without the harness's 2.746 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 81.818 ms without the harness's 2.248 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 61.404 ms without the harness's 2.758 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 69.392 ms without the harness's 12.351 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 70.443 ms without the harness's 3.182 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 54.155 ms without the harness's 3.316 ms  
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
| warmup | 10 | initial | 1 | 440 | 18.5 [18.5–18.5] | 15.1 [15.1–15.1] | 0.0 [0.0–0.0] | 0 | 373 | 442.0 [442.0–442.0] | 360.0 [360.0–360.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.8 [1.4–3.4] | 1.8 [1.4–3.3] | 0.0 [0.0–0.0] | 0 | 38 | 171.0 [167.0–171.0] | 38.0 [38.0–38.0] | 16 |
| query | 10 | initial | 1 | 440 | 17.5 [17.5–17.5] | 17.1 [17.1–17.1] | 0.0 [0.0–0.0] | 0 | 368 | 442.0 [442.0–442.0] | 355.0 [355.0–355.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 2.0 [1.3–3.8] | 2.0 [1.3–3.6] | 0.0 [0.0–0.0] | 0 | 38 | 176.5 [167.0–184.0] | 39.0 [38.0–39.0] | 34 |
| query | 10 | update | 16 | 440 | 2.9 [1.1–6.2] | 2.8 [1.1–5.6] | 0.0 [0.0–0.0] | 0 | 37 | 269.5 [204.0–336.0] | 132.5 [75.0–191.0] | 15 |
| query | 100 | initial | 1 | 4400 | 50.2 [50.2–50.2] | 49.7 [49.7–49.7] | 0.0 [0.0–0.0] | 0 | 3946 | 3609.0 [3609.0–3609.0] | 3505.0 [3505.0–3505.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 2.7 [1.8–3.2] | 2.6 [1.8–2.7] | 0.0 [0.0–0.0] | 0 | 38 | 548.0 [544.0–548.0] | 38.0 [38.0–38.0] | 74 |
| query | 100 | update | 16 | 4400 | 3.7 [2.1–6.5] | 3.6 [2.0–6.3] | 0.0 [0.0–0.0] | 0 | 37 | 638.5 [581.0–696.0] | 130.5 [75.0–186.0] | 77 |
| query | 500 | initial | 1 | 22000 | 470.0 [470.0–470.0] | 303.4 [303.4–303.4] | 20.6 [20.6–20.6] | 3 | 18899 | 7552.0 [7552.0–7552.0] | 7448.0 [7448.0–7448.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 1.5 [1.3–2.8] | 1.5 [1.3–2.7] | 0.0 [0.0–0.0] | 0 | 38 | 2148.0 [2144.0–2148.0] | 38.0 [38.0–38.0] | 162 |
| query | 500 | update | 16 | 22000 | 2.2 [1.3–7.2] | 2.0 [1.3–7.0] | 0.0 [0.0–0.0] | 0 | 37 | 2238.5 [2181.0–2296.0] | 130.5 [75.0–186.0] | 167 |
| query | 1000 | initial | 1 | 44000 | 1179.7 [1179.7–1179.7] | 751.4 [751.4–751.4] | 45.5 [45.5–45.5] | 6 | 37846 | 10516.0 [10516.0–10516.0] | 10412.0 [10412.0–10412.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 4.5 [1.8–6.4] | 4.3 [1.7–6.1] | 0.0 [0.0–0.0] | 0 | 38 | 4148.0 [4144.0–4148.0] | 38.0 [38.0–38.0] | 291 |
| query | 1000 | update | 16 | 44000 | 2.3 [1.5–6.7] | 2.3 [1.5–6.5] | 0.0 [0.0–0.0] | 0 | 37 | 4238.5 [4181.0–4296.0] | 130.5 [75.0–186.0] | 288 |
| document | 1 | initial | 1 | 44 | 2.4 [2.4–2.4] | 2.2 [2.2–2.2] | 0.0 [0.0–0.0] | 0 | 36 | 141.0 [141.0–141.0] | 37.0 [37.0–37.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 2.7 [2.2–3.1] | 2.6 [2.2–3.0] | 0.0 [0.0–0.0] | 0 | 37 | 154.0 [145.0–178.0] | 35.0 [34.0–35.0] | 83 |
| document | 1 | update | 45 | 44 | 3.1 [1.1–5.8] | 3.0 [1.1–5.6] | 0.0 [0.0–0.0] | 0 | 36 | 353.0 [179.0–551.0] | 238.0 [68.0–420.0] | 23 |
| bulk | 1000 | initial | 1 | 44000 | 1168.3 [1168.3–1168.3] | 749.8 [749.8–749.8] | 43.8 [43.8–43.8] | 6 | 36613 | 10559.0 [10559.0–10559.0] | 10424.0 [10424.0–10424.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 337.7 [265.8–436.0] | 235.5 [182.4–266.8] | 17.3 [8.8–26.7] | 1 | 9150 | 13021.0 [9285.0–16243.0] | 8055.0 [5113.0–11106.0] | 707 |
| bulk | 1000 | update-750 | 20 | 44000 | 1357.8 [822.0–1706.5] | 849.0 [522.6–1143.7] | 64.2 [36.9–79.7] | 5 | 27451 | 25178.5 [13727.0–33749.0] | 18051.0 [8566.0–26612.0] | 1703 |
| bulk | 1000 | update-1000 | 20 | 44000 | 1997.7 [1215.8–2540.6] | 1037.5 [754.5–1594.9] | 83.1 [64.0–126.1] | 7 | 36603 | 30535.5 [17674.0–42401.0] | 22398.5 [10537.0–34266.0] | 2443 |
| local | 1000 | initial | 1 | 44000 | 1172.2 [1172.2–1172.2] | 733.6 [733.6–733.6] | 48.4 [48.4–48.4] | 6 | 36612 | 10540.0 [10540.0–10540.0] | 10395.0 [10395.0–10395.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 6.2 [0.9–7.0] | 6.0 [0.9–6.6] | 0.0 [0.0–0.0] | 0 | 37 | 4273.0 [4188.0–4426.0] | 121.0 [36.0–274.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 66.7 [58.2–177.7] | 65.3 [57.2–91.5] | 0.0 [0.0–21.7] | 0 | 1798 | 7285.5 [5675.0–8630.0] | 3168.5 [1558.0–4513.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 353.5 [268.6–451.8] | 233.9 [196.9–280.8] | 23.8 [9.6–33.2] | 2 | 9150 | 8942.5 [7305.0–11500.0] | 6589.5 [4952.0–9147.0] |  |
| local | 1000 | write-750 | 10 | 44000 | 1651.1 [861.9–3474.9] | 1117.7 [582.5–1752.0] | 69.5 [36.8–118.5] | 6 | 27455 | 25857.0 [9744.0–46046.0] | 24704.0 [8591.0–44893.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 1213.6 [1213.6–1213.6] | 770.1 [770.1–770.1] | 50.3 [50.3–50.3] | 6 | 36628 | 10540.0 [10540.0–10540.0] | 10391.0 [10391.0–10391.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 4.6 [1.0–6.0] | 4.4 [1.0–5.6] | 0.0 [0.0–0.0] | 0 | 37 | 4245.5 [4188.0–4332.0] | 92.5 [35.0–179.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 0.2 [0.1–0.3] | 0.2 [0.1–0.3] | 0.0 [0.0–0.0] | 0 | 0 | 4228.5 [4160.0–4304.0] | 75.5 [7.0–151.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 66.5 [58.0–160.7] | 65.2 [57.1–84.4] | 0.0 [0.0–18.2] | 0 | 1799 | 7005.0 [5675.0–7796.0] | 2888.0 [1558.0–3679.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 0 | 5896.0 [4364.0–7482.0] | 1779.0 [247.0–3365.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 365.8 [266.4–434.9] | 237.3 [192.1–263.2] | 24.4 [8.3–37.2] | 2 | 9153 | 9194.5 [7503.0–11397.0] | 6841.5 [5150.0–9044.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 0.1 [0.0–0.2] | 0.1 [0.0–0.2] | 0.0 [0.0–0.0] | 0 | 0 | 6762.0 [3314.0–8427.0] | 4409.0 [961.0–6074.0] |  |
| local-metadata | 1000 | write-750 | 10 | 44000 | 1859.6 [900.3–2550.8] | 1068.9 [583.7–1776.0] | 76.1 [37.1–83.5] | 6 | 27466 | 30476.0 [9678.0–46071.0] | 29323.0 [8525.0–44918.0] |  |
| local-metadata | 1000 | ack-750 | 10 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 0 | 22994.0 [5524.0–45269.0] | 21841.0 [4371.0–44116.0] |  |
| churn | 1000 | initial | 1 | 44000 | 1181.4 [1181.4–1181.4] | 742.3 [742.3–742.3] | 49.6 [49.6–49.6] | 6 | 36612 | 10575.0 [10575.0–10575.0] | 10426.0 [10426.0–10426.0] |  |
| churn | 1000 | churn | 36 | 44000 | 2558.8 [1214.8–4028.4] | 1637.6 [750.0–2813.6] | 88.3 [60.4–136.7] | 7 | 36603 | 32655.5 [14435.0–46069.0] | 28502.5 [10278.0–41912.0] |  |
| churn | 1000 | trickle | 48 | 44000 | 10.9 [1.0–21.1] | 10.8 [1.0–19.4] | 0.0 [0.0–0.0] | 0 | 37 | 40447.0 [4195.0–44491.0] | 36290.0 [42.0–40338.0] |  |
| network | 1000 | initial | 1 | 44000 | 1207.4 [1207.4–1207.4] | 767.1 [767.1–767.1] | 51.8 [51.8–51.8] | 6 | 36620 | 10564.0 [10564.0–10564.0] | 10391.0 [10391.0–10391.0] |  |
| network | 1000 | update | 5 | 44000 | 5.9 [2.4–6.4] | 5.8 [2.4–6.3] | 0.0 [0.0–0.0] | 0 | 37 | 4295.0 [4217.0–4373.0] | 118.0 [40.0–196.0] | 189 |
| network-metadata | 1000 | initial | 1 | 44000 | 1210.2 [1210.2–1210.2] | 745.3 [745.3–745.3] | 51.2 [51.2–51.2] | 6 | 36635 | 10593.0 [10593.0–10593.0] | 10420.0 [10420.0–10420.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 0.1 [0.1–0.1] | 0.1 [0.1–0.1] | 0.0 [0.0–0.0] | 0 | 0 | 4224.0 [4181.0–4267.0] | 47.0 [4.0–90.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 0.1 [0.1–0.2] | 0.1 [0.1–0.2] | 0.0 [0.0–0.0] | 0 | 0 | 4226.0 [4183.0–4269.0] | 49.0 [6.0–92.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 2.4 [1.5–3.2] | 2.4 [1.5–3.2] | 0.0 [0.0–0.0] | 0 | 37 | 4264.0 [4221.0–4307.0] | 87.0 [44.0–130.0] | 224 |
| limit | 1000 | initial | 1 | 44000 | 1206.0 [1206.0–1206.0] | 758.7 [758.7–758.7] | 49.4 [49.4–49.4] | 6 | 36612 | 10599.0 [10599.0–10599.0] | 10426.0 [10426.0–10426.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 2.7 [1.3–7.3] | 2.6 [1.3–7.1] | 0.0 [0.0–0.0] | 0 | 37 | 4298.0 [4216.0–4456.0] | 121.0 [39.0–279.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 67.8 [52.3–168.5] | 65.1 [52.0–92.1] | 0.0 [0.0–17.9] | 0 | 1849 | 7835.5 [5984.0–9870.0] | 3654.5 [1803.0–5689.0] |  |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 9 (e.g. "46080 outstanding GREFs. Performing a full GC!")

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
| query | 500 | after-initial-unsettled | 5194 | 126 | 2004 java.lang.String; 553 java.lang.Class; 500 com.google.firebase.firestore.QueryDocumentSnapshot; 500 com.google.firebase.firestore.DocumentChange; 424 java.util.HashMap; 424 java.util.HashMap$KeySet |
| query | 500 | after-initial | 2657 | 126 | 2004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-5 | 2655 | 126 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-10 | 2655 | 126 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-15 | 2655 | 126 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-update-20 | 2655 | 126 | 2008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 500 | after-remove | 649 | 126 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | before-listen | 649 | 126 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-initial-unsettled | 8852 | 126 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 608 java.util.HashMap; 608 java.util.HashMap$KeySet; 553 java.lang.Class |
| query | 1000 | after-initial | 4651 | 126 | 4004 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-5 | 4655 | 126 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-10 | 4655 | 126 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-15 | 4655 | 126 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-update-20 | 4655 | 126 | 4008 java.lang.String; 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| query | 1000 | after-remove | 649 | 126 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | before-listen | 649 | 126 | 553 java.lang.Class; 21 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-initial-unsettled | 686 | 128 | 554 java.lang.Class; 22 java.lang.Long; 8 java.lang.String; 8 java.util.HashMap; 8 java.util.HashMap$KeySet; 5 com.google.firebase.Timestamp |
| document | 1 | after-initial | 656 | 128 | 554 java.lang.Class; 21 java.lang.Long; 8 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-12 | 660 | 128 | 554 java.lang.Class; 21 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-24 | 664 | 128 | 554 java.lang.Class; 25 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-36 | 676 | 128 | 554 java.lang.Class; 37 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-update-48 | 688 | 128 | 554 java.lang.Class; 49 java.lang.Long; 12 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| document | 1 | after-remove | 680 | 128 | 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | before-listen | 680 | 128 | 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-initial-unsettled | 8825 | 128 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 554 java.lang.Class |
| bulk | 1000 | after-initial | 4682 | 128 | 4004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-5 | 5682 | 128 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-10 | 5682 | 128 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-15 | 5682 | 128 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-20 | 5682 | 128 | 5004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-25 | 7682 | 128 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-30 | 7682 | 128 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-35 | 7682 | 128 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-40 | 7682 | 128 | 7004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-45 | 8682 | 128 | 8004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-50 | 8682 | 128 | 8004 java.lang.String; 554 java.lang.Class; 51 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-55 | 8687 | 128 | 8004 java.lang.String; 554 java.lang.Class; 56 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-update-60 | 8692 | 128 | 8004 java.lang.String; 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| bulk | 1000 | after-remove | 690 | 128 | 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | before-listen | 690 | 128 | 554 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-initial-unsettled | 8841 | 130 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 556 java.lang.Class |
| local | 1000 | after-initial | 4697 | 130 | 4004 java.lang.String; 556 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-20 | 4662 | 91 | 3968 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-40 | 2898 | 91 | 2204 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-60 | 1698 | 92 | 1004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-step-80 | 3698 | 92 | 3004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local | 1000 | after-remove | 694 | 92 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | before-listen | 694 | 92 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-initial-unsettled | 8870 | 92 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 600 java.util.HashMap; 600 java.util.HashMap$KeySet; 557 java.lang.Class |
| local-metadata | 1000 | after-initial | 4698 | 92 | 4004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-20 | 4662 | 92 | 3968 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-40 | 2898 | 92 | 2204 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-60 | 1698 | 92 | 1004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-step-80 | 3698 | 92 | 3004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| local-metadata | 1000 | after-remove | 694 | 92 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | before-listen | 694 | 92 | 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-initial-unsettled | 8841 | 92 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 592 java.util.HashMap; 592 java.util.HashMap$KeySet; 557 java.lang.Class |
| churn | 1000 | after-initial | 4698 | 92 | 4004 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-step-42 | 4702 | 98 | 4008 java.lang.String; 557 java.lang.Class; 61 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-step-84 | 4726 | 98 | 4008 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| churn | 1000 | after-remove | 718 | 98 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network | 1000 | before-listen | 718 | 98 | 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
| network | 1000 | after-initial-unsettled | 8894 | 98 | 4004 java.lang.String; 1000 com.google.firebase.firestore.QueryDocumentSnapshot; 1000 com.google.firebase.firestore.DocumentChange; 600 java.util.HashMap; 600 java.util.HashMap$KeySet; 557 java.lang.Class |
| network | 1000 | after-initial | 4722 | 98 | 4004 java.lang.String; 557 java.lang.Class; 85 java.lang.Long; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder |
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
