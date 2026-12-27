# iOS peered-changes summary

mode: peered-changes  
launchId: 605aa52cdff54446b1c1dbc12171d64a  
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
verifyChanges: same as a full conversion (4 snapshots; 6 added, 1 removed, 1 moved, 1 replaced)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 7.545 ms without the harness's 4.211 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 2.518 ms without the harness's 1.400 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 2.457 ms without the harness's 1.414 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 2.534 ms without the harness's 1.401 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 2.327 ms without the harness's 1.306 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 2.800 ms without the harness's 3.577 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 3.591 ms without the harness's 1.363 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 2.358 ms without the harness's 1.385 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 2.441 ms without the harness's 1.398 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 2.357 ms without the harness's 1.356 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 103.738 ms without the harness's 1.324 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 76.376 ms without the harness's 1.249 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 77.573 ms without the harness's 1.253 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 78.966 ms without the harness's 1.289 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 88.475 ms without the harness's 1.338 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 86.600 ms without the harness's 1.342 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 93.276 ms without the harness's 1.476 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 95.432 ms without the harness's 1.502 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 93.106 ms without the harness's 2.885 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 93.789 ms without the harness's 1.542 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 390.474 ms without the harness's 1.324 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 451.848 ms without the harness's 1.493 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 508.147 ms without the harness's 1.727 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 540.570 ms without the harness's 2.613 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 519.025 ms without the harness's 1.578 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 532.152 ms without the harness's 1.569 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 526.456 ms without the harness's 1.532 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 526.837 ms without the harness's 1.527 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 518.590 ms without the harness's 1.515 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 524.883 ms without the harness's 1.524 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 1386.634 ms without the harness's 1.832 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 1611.042 ms without the harness's 1.627 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 1559.386 ms without the harness's 1.669 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 1568.439 ms without the harness's 1.811 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 1575.186 ms without the harness's 1.731 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 1584.730 ms without the harness's 1.670 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 1580.470 ms without the harness's 1.759 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 1600.133 ms without the harness's 1.812 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 1596.129 ms without the harness's 2.739 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 1587.879 ms without the harness's 1.742 ms  
queryFrames: local-1000: binding  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 7.940 ms without the harness's 5.849 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 2.447 ms without the harness's 2.450 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 2.042 ms without the harness's 2.239 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 2.207 ms without the harness's 3.808 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 2.845 ms without the harness's 2.238 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 2.026 ms without the harness's 2.240 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 2.191 ms without the harness's 2.865 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 2.930 ms without the harness's 2.280 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 2.011 ms without the harness's 2.264 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 2.030 ms without the harness's 2.258 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 101.718 ms without the harness's 4.104 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 77.540 ms without the harness's 3.642 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 78.608 ms without the harness's 2.515 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 85.914 ms without the harness's 2.667 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 90.443 ms without the harness's 2.697 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 95.653 ms without the harness's 2.824 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 95.933 ms without the harness's 2.825 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 101.113 ms without the harness's 3.304 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 113.621 ms without the harness's 3.306 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 112.351 ms without the harness's 3.308 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 414.169 ms without the harness's 2.568 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 474.142 ms without the harness's 2.846 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 568.857 ms without the harness's 3.053 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 558.110 ms without the harness's 4.472 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 542.052 ms without the harness's 6.295 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 538.674 ms without the harness's 2.864 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 542.106 ms without the harness's 2.838 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 539.237 ms without the harness's 2.789 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 542.597 ms without the harness's 2.818 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 542.177 ms without the harness's 5.253 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 1538.657 ms without the harness's 3.088 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 1575.903 ms without the harness's 3.460 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 1594.004 ms without the harness's 8.814 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 1612.102 ms without the harness's 3.125 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 1601.492 ms without the harness's 3.191 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 1615.824 ms without the harness's 3.333 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 1614.862 ms without the harness's 3.066 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 1604.078 ms without the harness's 3.134 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 1594.254 ms without the harness's 3.133 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 1551.328 ms without the harness's 3.349 ms  
queryFrames: local-metadata-1000: binding  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 1679.198 ms without the harness's 1.358 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 1800.523 ms without the harness's 1.501 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 1822.403 ms without the harness's 1.487 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 1798.202 ms without the harness's 1.384 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 1828.649 ms without the harness's 1.529 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 1848.401 ms without the harness's 1.536 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 1844.760 ms without the harness's 7.780 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 1838.763 ms without the harness's 1.403 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 1834.464 ms without the harness's 1.454 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 1841.222 ms without the harness's 1.532 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 1856.916 ms without the harness's 1.560 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 1839.262 ms without the harness's 1.505 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 1864.394 ms without the harness's 1.529 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 1915.342 ms without the harness's 1.491 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 1891.852 ms without the harness's 1.536 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 1867.079 ms without the harness's 1.522 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 1845.652 ms without the harness's 1.516 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 1868.335 ms without the harness's 1.508 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 1.990 ms without the harness's 1.323 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 1.991 ms without the harness's 1.327 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 2.128 ms without the harness's 1.425 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 2.132 ms without the harness's 1.429 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 2.139 ms without the harness's 1.427 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 2.211 ms without the harness's 1.442 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 2.404 ms without the harness's 6.859 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 2.700 ms without the harness's 1.426 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 2.293 ms without the harness's 1.421 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 2.297 ms without the harness's 1.428 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 2.031 ms without the harness's 1.322 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 2.177 ms without the harness's 1.464 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 2.342 ms without the harness's 5.110 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 2.701 ms without the harness's 1.433 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 2.298 ms without the harness's 1.429 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 2.245 ms without the harness's 1.447 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 2.229 ms without the harness's 1.432 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 2.207 ms without the harness's 1.442 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 8.944 ms without the harness's 1.384 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 2.577 ms without the harness's 1.435 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 2.274 ms without the harness's 1.439 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 2.250 ms without the harness's 1.420 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 2.180 ms without the harness's 1.433 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 2.195 ms without the harness's 1.466 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 1715.911 ms without the harness's 6.733 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 1877.473 ms without the harness's 1.539 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 1878.867 ms without the harness's 1.503 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 1867.768 ms without the harness's 1.538 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 1863.317 ms without the harness's 1.406 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 1872.262 ms without the harness's 1.511 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 1870.856 ms without the harness's 7.851 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 1865.699 ms without the harness's 1.504 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 1869.393 ms without the harness's 1.480 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 1905.404 ms without the harness's 1.515 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 1888.193 ms without the harness's 1.496 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 1868.512 ms without the harness's 1.478 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 1876.765 ms without the harness's 7.086 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 1862.654 ms without the harness's 6.783 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 1863.292 ms without the harness's 1.495 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 1861.782 ms without the harness's 1.436 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 1869.191 ms without the harness's 1.479 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 1913.419 ms without the harness's 1.613 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 2.031 ms without the harness's 1.353 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 1.992 ms without the harness's 1.355 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 1.984 ms without the harness's 1.339 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 8.428 ms without the harness's 1.376 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 2.654 ms without the harness's 1.441 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 2.304 ms without the harness's 1.423 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 2.214 ms without the harness's 1.417 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 2.243 ms without the harness's 1.417 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 2.154 ms without the harness's 1.436 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 2.349 ms without the harness's 5.112 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 2.662 ms without the harness's 1.471 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 2.328 ms without the harness's 1.444 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 2.231 ms without the harness's 1.418 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 2.234 ms without the harness's 1.431 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 2.182 ms without the harness's 1.436 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 2.351 ms without the harness's 7.353 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 2.764 ms without the harness's 1.428 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 2.280 ms without the harness's 1.425 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 2.035 ms without the harness's 1.324 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 2.074 ms without the harness's 1.321 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 2.169 ms without the harness's 1.441 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 3.399 ms without the harness's 1.446 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 2.652 ms without the harness's 1.436 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 2.283 ms without the harness's 1.450 ms  
queryFrames: churn-1000: binding  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 1: events 1-1; callback-thread CPU 0.971 ms without the harness's 0.437 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 1: events 2-2; callback-thread CPU 0.331 ms without the harness's 0.065 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 1: events 3-3; callback-thread CPU 2.908 ms without the harness's 1.171 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 2: events 4-4; callback-thread CPU 0.135 ms without the harness's 0.051 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 2: events 5-5; callback-thread CPU 0.202 ms without the harness's 0.064 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 2: events 6-6; callback-thread CPU 1.914 ms without the harness's 1.147 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.142 ms without the harness's 0.050 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 3: events 8-8; callback-thread CPU 0.206 ms without the harness's 0.060 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 3: events 9-9; callback-thread CPU 1.951 ms without the harness's 1.154 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.146 ms without the harness's 0.049 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 4: events 11-11; callback-thread CPU 0.227 ms without the harness's 0.065 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 4: events 12-12; callback-thread CPU 1.899 ms without the harness's 1.202 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.143 ms without the harness's 0.054 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 5: events 14-14; callback-thread CPU 0.192 ms without the harness's 0.068 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 5: events 15-15; callback-thread CPU 1.898 ms without the harness's 1.212 ms  
queryFrames: network-1000: binding  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 1.165 ms without the harness's 8.426 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 0.287 ms without the harness's 1.183 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 2.883 ms without the harness's 1.157 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 0.152 ms without the harness's 1.092 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 0.206 ms without the harness's 1.148 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 1.946 ms without the harness's 1.224 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 0.131 ms without the harness's 1.126 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 0.215 ms without the harness's 1.166 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 1.969 ms without the harness's 1.142 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 0.266 ms without the harness's 2.982 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 0.245 ms without the harness's 1.151 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 2.882 ms without the harness's 1.147 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 0.150 ms without the harness's 1.095 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 0.213 ms without the harness's 1.172 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 1.929 ms without the harness's 1.159 ms  
queryFrames: network-metadata-1000: binding  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 2.993 ms without the harness's 1.232 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 1.911 ms without the harness's 1.166 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 4.426 ms without the harness's 1.154 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 2.137 ms without the harness's 1.129 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 1.947 ms without the harness's 1.135 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 1.964 ms without the harness's 1.150 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 1.906 ms without the harness's 1.156 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 2.156 ms without the harness's 1.920 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 2.401 ms without the harness's 1.145 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 1.959 ms without the harness's 1.142 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 79.230 ms without the harness's 1.141 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 80.484 ms without the harness's 1.154 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 80.846 ms without the harness's 1.170 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 79.998 ms without the harness's 1.193 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 81.859 ms without the harness's 1.156 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 80.759 ms without the harness's 1.169 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 81.865 ms without the harness's 1.139 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 79.101 ms without the harness's 3.361 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 79.242 ms without the harness's 1.261 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 79.321 ms without the harness's 1.224 ms  
queryFrames: limit-1000: binding  
outcome: completed

launchId: 605aa52cdff54446b1c1dbc12171d64a  
commit: ec769abc28f28e00523412be1c3e9e40b20abac6  
mode: peered-changes  
emulator: 192.168.0.102:8281  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: none  
host load before:  0:43  up 7 days,  4:04, 1 user, load averages: 86.19 39.46 42.24  
host load after:  0:48  up 7 days,  4:10, 1 user, load averages: 56.81 133.69 96.09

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

| phase | docs | kind | n | values | wall ms | main-queue CPU ms | GC pause ms | gen0 GCs | alloc KiB | peers created | table peak | peak over settled | write→callback ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 46.5 [46.5–46.5] | 46.4 [46.4–46.4] | 0.0 [0.0–0.0] | 0 | 2280 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 11.1 [10.6–13.0] | 11.1 [10.6–13.0] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 50 |
| query | 10 | initial | 1 | 440 | 47.8 [47.8–47.8] | 47.8 [47.8–47.8] | 0.0 [0.0–0.0] | 0 | 2280 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 7.5 [7.4–8.0] | 7.5 [7.4–8.0] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [82.0–82.0] | 81.0 [81.0–81.0] | 75.0 [75.0–75.0] | 28 |
| query | 10 | update | 16 | 440 | 4.8 [4.5–5.9] | 4.8 [4.5–5.9] | 0.0 [0.0–0.0] | 0 | 212 | 50.0 [49.0–53.0] | 192.5 [126.0–259.0] | 186.5 [120.0–253.0] | 22 |
| query | 100 | initial | 1 | 4400 | 181.0 [181.0–181.0] | 180.9 [180.9–180.9] | 4.9 [4.9–4.9] | 5 | 21800 | 4944.0 [4944.0–4944.0] | 3990.0 [3990.0–3990.0] | 3985.0 [3985.0–3985.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 7.5 [7.3–8.1] | 7.5 [7.3–8.1] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 81 |
| query | 100 | update | 16 | 4400 | 3.7 [3.5–4.8] | 3.7 [3.5–4.8] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 194.0 [126.0–259.0] | 188.0 [120.0–253.0] | 42 |
| query | 500 | initial | 1 | 22000 | 762.9 [762.9–762.9] | 762.9 [762.9–762.9] | 30.3 [30.3–30.3] | 24 | 108834 | 24511.0 [24511.0–24511.0] | 19533.0 [19533.0–19533.0] | 19528.0 [19528.0–19528.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 4.0 [3.8–4.0] | 4.0 [3.8–4.0] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 138 |
| query | 500 | update | 16 | 22000 | 2.0 [1.7–2.6] | 2.0 [1.7–2.6] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 194.0 [126.0–259.0] | 188.0 [120.0–253.0] | 104 |
| query | 1000 | initial | 1 | 44000 | 1519.8 [1519.8–1519.8] | 1517.2 [1517.2–1517.2] | 69.0 [69.0–69.0] | 47 | 214969 | 48948.0 [48948.0–48948.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 2.6 [2.6–2.7] | 2.6 [2.6–2.7] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 155 |
| query | 1000 | update | 16 | 44000 | 1.7 [1.6–3.0] | 1.7 [1.6–3.0] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 194.0 [126.0–259.0] | 188.0 [120.0–253.0] | 106 |
| document | 1 | initial | 1 | 44 | 15.2 [15.2–15.2] | 15.2 [15.2–15.2] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 14.3 [11.5–15.3] | 14.3 [11.5–15.3] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 51 |
| document | 1 | update | 45 | 44 | 7.9 [4.2–10.0] | 7.9 [4.2–10.0] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 35 |
| bulk | 1000 | initial | 1 | 44000 | 1519.3 [1519.3–1519.3] | 1512.0 [1512.0–1512.0] | 70.2 [70.2–70.2] | 47 | 210750 | 48912.0 [48912.0–48912.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 385.8 [382.5–388.3] | 384.0 [382.5–385.3] | 19.3 [15.4–21.7] | 12 | 52314 | 12207.5 [12127.0–12277.0] | 10311.0 [9795.0–10656.0] | 10305.0 [9789.0–10650.0] | 553 |
| bulk | 1000 | update-750 | 20 | 44000 | 1178.0 [1154.9–1187.6] | 1168.8 [1151.9–1173.5] | 67.5 [51.5–76.4] | 36 | 158457 | 36687.0 [36613.0–36746.0] | 30105.0 [29214.0–30681.0] | 30099.0 [29208.0–30675.0] | 1496 |
| bulk | 1000 | update-1000 | 20 | 44000 | 1674.1 [1543.4–2055.4] | 1666.2 [1540.0–2047.3] | 94.7 [71.6–114.7] | 47 | 210927 | 48915.0 [48757.0–49025.0] | 39963.0 [38915.0–40582.0] | 39957.0 [38909.0–40576.0] | 1984 |
| local | 1000 | initial | 1 | 44000 | 1712.5 [1712.5–1712.5] | 1705.1 [1705.1–1705.1] | 80.9 [80.9–80.9] | 47 | 210983 | 48953.0 [48953.0–48953.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 2.1 [2.0–6.8] | 2.1 [2.0–6.8] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–81.0] | 174.0 [81.0–308.0] | 168.0 [75.0–302.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 88.5 [75.5–102.6] | 88.5 [75.5–102.6] | 3.4 [1.6–4.9] | 2 | 10401 | 2421.0 [2396.0–2441.0] | 2225.5 [2015.0–2596.0] | 2219.5 [2009.0–2590.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 517.0 [387.2–537.9] | 515.9 [387.2–533.0] | 24.1 [14.6–27.8] | 13 | 52567 | 12250.5 [12220.0–12284.0] | 10127.5 [9827.0–10406.0] | 10121.5 [9821.0–10400.0] |  |
| local | 1000 | write-750 | 10 | 44000 | 1581.3 [1380.4–1596.7] | 1561.1 [1373.3–1590.0] | 81.5 [62.6–83.4] | 37 | 158647 | 36714.5 [36649.0–36756.0] | 30048.0 [29273.0–30133.0] | 30042.0 [29267.0–30127.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 1728.8 [1728.8–1728.8] | 1720.2 [1720.2–1720.2] | 84.6 [84.6–84.6] | 48 | 211026 | 48943.0 [48943.0–48943.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 1.7 [1.7–7.1] | 1.7 [1.7–7.1] | 0.0 [0.0–0.0] | 0 | 220 | 51.5 [51.0–81.0] | 131.0 [81.0–226.0] | 125.0 [75.0–220.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 131.5 [7.0–182.0] | 125.5 [1.0–176.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 93.8 [76.4–111.4] | 93.7 [76.3–111.2] | 4.6 [1.8–5.8] | 3 | 10398 | 2422.5 [2415.0–2444.0] | 2310.0 [2048.0–2832.0] | 2304.0 [2042.0–2826.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 317.5 [294.0–826.0] | 311.5 [288.0–820.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 537.4 [410.9–562.6] | 535.1 [410.8–557.1] | 24.7 [15.6–28.9] | 13 | 52545 | 12243.5 [12211.0–12265.0] | 10126.5 [9827.0–10454.0] | 10120.5 [9821.0–10448.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 707.0 [282.0–1306.0] | 701.0 [276.0–1300.0] |  |
| local-metadata | 1000 | write-750 | 10 | 44000 | 1599.8 [1530.8–1621.0] | 1576.2 [1526.9–1604.3] | 83.8 [68.1–85.9] | 38 | 158885 | 36745.0 [36666.0–36811.0] | 30077.0 [29303.0–30194.0] | 30071.0 [29297.0–30188.0] |  |
| local-metadata | 1000 | ack-750 | 10 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 1126.0 [902.0–1545.0] | 1120.0 [896.0–1539.0] |  |
| churn | 1000 | initial | 1 | 44000 | 1652.0 [1652.0–1652.0] | 1643.9 [1643.9–1643.9] | 81.0 [81.0–81.0] | 48 | 210804 | 48895.0 [48895.0–48895.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| churn | 1000 | churn | 36 | 44000 | 1857.3 [1669.5–1911.3] | 1843.1 [1665.8–1894.2] | 105.3 [75.7–113.8] | 49 | 211102 | 48951.5 [48761.0–49042.0] | 40084.5 [38916.0–40610.0] | 40078.5 [38910.0–40604.0] |  |
| churn | 1000 | trickle | 48 | 44000 | 2.0 [1.8–8.6] | 2.0 [1.8–8.6] | 0.0 [0.0–6.1] | 0 | 217 | 51.0 [48.0–65.0] | 1231.5 [1082.0–1833.0] | 1225.5 [1076.0–1827.0] |  |
| network | 1000 | initial | 1 | 44000 | 1659.4 [1659.4–1659.4] | 1652.5 [1652.5–1652.5] | 77.6 [77.6–77.6] | 47 | 210990 | 48955.0 [48955.0–48955.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| network | 1000 | update | 5 | 44000 | 1.7 [1.7–2.7] | 1.7 [1.7–2.7] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–82.0] | 171.0 [81.0–259.0] | 165.0 [75.0–253.0] | 100 |
| network-metadata | 1000 | initial | 1 | 44000 | 1533.1 [1533.1–1533.1] | 1526.5 [1526.5–1526.5] | 73.3 [73.3–73.3] | 48 | 210888 | 48916.0 [48916.0–48916.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 87.0 [7.0–185.0] | 81.0 [1.0–179.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 87.0 [7.0–138.0] | 81.0 [1.0–132.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 1.8 [1.7–2.7] | 1.8 [1.7–2.7] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [51.0–82.0] | 132.0 [83.0–183.0] | 126.0 [77.0–177.0] | 95 |
| limit | 1000 | initial | 1 | 44000 | 1535.8 [1535.8–1535.8] | 1528.8 [1528.8–1528.8] | 71.8 [71.8–71.8] | 48 | 210847 | 48923.0 [48923.0–48923.0] | 38918.0 [38918.0–38918.0] | 38913.0 [38913.0–38913.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 1.7 [1.7–4.2] | 1.7 [1.7–4.1] | 0.0 [0.0–1.8] | 0 | 222 | 52.0 [50.0–83.0] | 146.5 [82.0–292.0] | 140.5 [76.0–286.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 79.3 [78.2–80.9] | 79.3 [78.2–80.9] | 2.9 [1.7–4.6] | 2 | 10818 | 2510.5 [2502.0–2535.0] | 2415.5 [2097.0–2728.0] | 2409.5 [2091.0–2722.0] |  |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 929 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 6 | 6 | 906 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-1 | 6 | 6 | 848 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-2 | 6 | 6 | 838 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-3 | 6 | 6 | 878 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-remove | 5 | 5 | 889 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 774 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 6 | 6 | 891 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-5 | 6 | 6 | 851 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-10 | 6 | 6 | 843 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-15 | 6 | 6 | 851 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-20 | 6 | 6 | 851 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-remove | 5 | 5 | 866 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 908 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 6 | 6 | 2256 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-5 | 6 | 6 | 1958 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-10 | 6 | 6 | 1958 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-15 | 6 | 6 | 1949 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-20 | 6 | 6 | 1957 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-remove | 5 | 5 | 1960 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 1130 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 6 | 6 | 8457 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-5 | 6 | 6 | 7653 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-10 | 6 | 6 | 7666 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-15 | 6 | 6 | 7691 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-20 | 6 | 6 | 7715 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-remove | 5 | 5 | 7718 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 2870 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 6 | 6 | 16608 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-5 | 6 | 6 | 14971 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-10 | 6 | 6 | 14983 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-15 | 6 | 6 | 15003 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-20 | 6 | 6 | 15024 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-remove | 5 | 5 | 15026 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 4637 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 4655 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 4680 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 4675 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 4666 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 4659 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 4638 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | before-listen | 5 | 5 | 5008 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-initial | 6 | 6 | 15585 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-5 | 6 | 6 | 15984 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-10 | 6 | 6 | 16011 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-15 | 6 | 6 | 15977 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-20 | 6 | 6 | 15978 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-25 | 6 | 6 | 17247 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-30 | 6 | 6 | 17238 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-35 | 6 | 6 | 17241 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-40 | 6 | 6 | 17228 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-45 | 6 | 6 | 15568 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-50 | 6 | 6 | 15562 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-55 | 6 | 6 | 15530 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-60 | 6 | 6 | 15572 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-remove | 5 | 5 | 15576 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | before-listen | 5 | 5 | 5371 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | after-initial | 6 | 6 | 16956 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-20 | 6 | 6 | 15697 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-40 | 6 | 6 | 15774 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-60 | 6 | 6 | 15948 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-80 | 6 | 6 | 16665 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-remove | 5 | 5 | 16680 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local-metadata | 1000 | before-listen | 5 | 5 | 5335 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local-metadata | 1000 | after-initial | 6 | 6 | 15672 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-20 | 6 | 6 | 15765 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-40 | 6 | 6 | 15780 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-60 | 6 | 6 | 15987 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-80 | 6 | 6 | 16696 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-remove | 5 | 5 | 16711 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| churn | 1000 | before-listen | 5 | 5 | 5342 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| churn | 1000 | after-initial | 6 | 6 | 15640 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-42 | 6 | 6 | 16611 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-84 | 6 | 6 | 16593 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-remove | 5 | 5 | 16606 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network | 1000 | before-listen | 5 | 5 | 5390 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network | 1000 | after-initial | 6 | 6 | 16991 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-step-15 | 6 | 6 | 15342 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-remove | 5 | 5 | 15348 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network-metadata | 1000 | before-listen | 5 | 5 | 5367 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network-metadata | 1000 | after-initial | 6 | 6 | 16957 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-step-15 | 6 | 6 | 15316 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-remove | 5 | 5 | 15322 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| limit | 1000 | before-listen | 5 | 5 | 5315 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| limit | 1000 | after-initial | 6 | 6 | 15605 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-10 | 6 | 6 | 17009 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-20 | 6 | 6 | 15813 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-remove | 5 | 5 | 15758 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
