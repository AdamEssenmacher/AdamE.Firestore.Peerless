# iOS peered-changes summary

mode: peered-changes  
launchId: 9629025ede43464c921a97fd16c7e3e4  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 11.065 ms without the harness's 4.797 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 2.481 ms without the harness's 1.441 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 2.713 ms without the harness's 1.428 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 2.609 ms without the harness's 1.389 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 2.413 ms without the harness's 1.463 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 2.763 ms without the harness's 3.562 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 3.531 ms without the harness's 1.310 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 2.551 ms without the harness's 1.314 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 2.527 ms without the harness's 1.399 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 2.430 ms without the harness's 1.356 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 97.869 ms without the harness's 1.303 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 77.744 ms without the harness's 1.262 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 78.404 ms without the harness's 1.266 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 79.298 ms without the harness's 1.291 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 81.862 ms without the harness's 1.258 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 81.036 ms without the harness's 1.267 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 81.968 ms without the harness's 1.359 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 86.543 ms without the harness's 1.354 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 86.001 ms without the harness's 2.563 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 85.970 ms without the harness's 1.395 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 392.809 ms without the harness's 1.301 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 422.406 ms without the harness's 1.369 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 439.156 ms without the harness's 5.242 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 457.095 ms without the harness's 1.401 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 457.502 ms without the harness's 1.429 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 459.436 ms without the harness's 1.528 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 454.589 ms without the harness's 1.423 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 456.437 ms without the harness's 1.387 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 461.469 ms without the harness's 1.376 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 457.206 ms without the harness's 1.397 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 1281.722 ms without the harness's 1.441 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 1365.144 ms without the harness's 1.485 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 1374.504 ms without the harness's 1.524 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 1409.079 ms without the harness's 1.541 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 1383.250 ms without the harness's 1.527 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 1392.098 ms without the harness's 1.636 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 1407.436 ms without the harness's 6.211 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 1403.033 ms without the harness's 1.565 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 1421.093 ms without the harness's 7.650 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 1435.857 ms without the harness's 1.870 ms  
queryFrames: local-1000: binding  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 11.952 ms without the harness's 6.038 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 2.084 ms without the harness's 2.376 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 2.081 ms without the harness's 2.301 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 2.310 ms without the harness's 3.915 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 2.899 ms without the harness's 2.269 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 2.054 ms without the harness's 2.254 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 2.174 ms without the harness's 3.004 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 2.954 ms without the harness's 2.286 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 1.985 ms without the harness's 2.248 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 2.017 ms without the harness's 2.268 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 97.380 ms without the harness's 4.200 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 78.085 ms without the harness's 3.655 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 78.276 ms without the harness's 2.643 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 81.201 ms without the harness's 2.495 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 88.168 ms without the harness's 2.618 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 87.717 ms without the harness's 2.597 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 92.464 ms without the harness's 3.027 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 96.667 ms without the harness's 3.111 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 96.743 ms without the harness's 3.098 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 96.249 ms without the harness's 3.087 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 396.438 ms without the harness's 2.481 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 427.695 ms without the harness's 2.591 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 483.697 ms without the harness's 2.852 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 485.461 ms without the harness's 2.939 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 476.459 ms without the harness's 2.892 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 475.883 ms without the harness's 4.910 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 488.661 ms without the harness's 2.850 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 481.142 ms without the harness's 2.889 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 483.989 ms without the harness's 2.872 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 482.463 ms without the harness's 2.888 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 1290.370 ms without the harness's 8.310 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 1420.211 ms without the harness's 6.043 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 1415.297 ms without the harness's 2.983 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 1429.279 ms without the harness's 3.164 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 1442.358 ms without the harness's 3.102 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 1431.247 ms without the harness's 2.930 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 1430.930 ms without the harness's 7.744 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 1438.969 ms without the harness's 3.190 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 1439.146 ms without the harness's 8.298 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 1442.465 ms without the harness's 3.282 ms  
queryFrames: local-metadata-1000: binding  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 1711.384 ms without the harness's 1.337 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 1783.155 ms without the harness's 1.515 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 1804.225 ms without the harness's 3.379 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 1792.197 ms without the harness's 1.503 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 1791.443 ms without the harness's 1.503 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 1803.250 ms without the harness's 1.497 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 1811.510 ms without the harness's 1.477 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 1831.198 ms without the harness's 1.354 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 1842.934 ms without the harness's 6.248 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 1843.372 ms without the harness's 1.510 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 1841.371 ms without the harness's 1.433 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 1850.707 ms without the harness's 1.372 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 1847.827 ms without the harness's 1.522 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 1855.843 ms without the harness's 1.478 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 1842.456 ms without the harness's 1.438 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 1851.691 ms without the harness's 6.508 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 1863.162 ms without the harness's 3.889 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 1849.697 ms without the harness's 1.482 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 2.019 ms without the harness's 1.319 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 1.972 ms without the harness's 1.329 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 1.981 ms without the harness's 6.708 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 10.885 ms without the harness's 1.417 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 2.275 ms without the harness's 1.423 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 2.074 ms without the harness's 1.401 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 2.015 ms without the harness's 1.329 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 1.975 ms without the harness's 1.307 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 2.164 ms without the harness's 1.421 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 2.177 ms without the harness's 1.450 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 2.218 ms without the harness's 1.488 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 2.508 ms without the harness's 5.209 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 3.392 ms without the harness's 1.431 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 2.041 ms without the harness's 1.314 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 2.049 ms without the harness's 1.318 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 2.037 ms without the harness's 1.294 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 2.166 ms without the harness's 1.459 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 2.368 ms without the harness's 6.913 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 3.389 ms without the harness's 1.439 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 2.044 ms without the harness's 1.307 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 2.068 ms without the harness's 1.425 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 2.254 ms without the harness's 1.530 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 2.166 ms without the harness's 1.424 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 4.020 ms without the harness's 1.443 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 1715.968 ms without the harness's 1.461 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 1859.530 ms without the harness's 1.433 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 1868.890 ms without the harness's 1.398 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 1863.560 ms without the harness's 1.495 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 1861.089 ms without the harness's 1.418 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 1884.062 ms without the harness's 1.508 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 1871.774 ms without the harness's 1.392 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 1871.875 ms without the harness's 1.511 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 1864.997 ms without the harness's 1.486 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 1875.798 ms without the harness's 1.378 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 1869.390 ms without the harness's 3.689 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 1872.400 ms without the harness's 1.502 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 1879.388 ms without the harness's 1.390 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 1894.041 ms without the harness's 1.534 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 1896.575 ms without the harness's 1.508 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 1865.512 ms without the harness's 1.508 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 1865.263 ms without the harness's 1.493 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 1863.602 ms without the harness's 5.950 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 2.475 ms without the harness's 1.318 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 2.026 ms without the harness's 1.328 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 2.269 ms without the harness's 1.447 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 2.063 ms without the harness's 1.322 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 2.156 ms without the harness's 1.425 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 1.977 ms without the harness's 5.331 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 11.136 ms without the harness's 1.461 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 2.229 ms without the harness's 1.425 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 2.271 ms without the harness's 1.435 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 2.218 ms without the harness's 1.442 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 2.127 ms without the harness's 1.437 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 7.330 ms without the harness's 1.408 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 2.355 ms without the harness's 1.450 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 2.239 ms without the harness's 1.430 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 2.201 ms without the harness's 1.502 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 1.970 ms without the harness's 1.321 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 2.181 ms without the harness's 1.455 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 3.366 ms without the harness's 1.327 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 2.053 ms without the harness's 1.322 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 2.042 ms without the harness's 1.335 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 2.051 ms without the harness's 1.320 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 1.995 ms without the harness's 1.319 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 2.189 ms without the harness's 5.508 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 3.084 ms without the harness's 1.338 ms  
queryFrames: churn-1000: binding  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 1: events 1-1; callback-thread CPU 0.984 ms without the harness's 0.440 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 1: events 2-2; callback-thread CPU 0.336 ms without the harness's 0.061 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 1: events 3-3; callback-thread CPU 2.886 ms without the harness's 1.150 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 2: events 4-4; callback-thread CPU 0.117 ms without the harness's 0.050 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 2: events 5-5; callback-thread CPU 0.218 ms without the harness's 0.063 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 2: events 6-6; callback-thread CPU 1.913 ms without the harness's 1.160 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.208 ms without the harness's 0.052 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 3: events 8-8; callback-thread CPU 0.235 ms without the harness's 0.062 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 3: events 9-9; callback-thread CPU 1.909 ms without the harness's 1.161 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.154 ms without the harness's 0.054 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 4: events 11-11; callback-thread CPU 0.241 ms without the harness's 0.065 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 4: events 12-12; callback-thread CPU 1.901 ms without the harness's 1.167 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.171 ms without the harness's 0.053 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 5: events 14-14; callback-thread CPU 0.232 ms without the harness's 0.061 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network 1000 update 5: events 15-15; callback-thread CPU 1.895 ms without the harness's 1.165 ms  
queryFrames: network-1000: binding  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 1.313 ms without the harness's 8.940 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 0.264 ms without the harness's 1.156 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 2.929 ms without the harness's 1.152 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 0.163 ms without the harness's 1.088 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 0.215 ms without the harness's 1.152 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 1.927 ms without the harness's 1.164 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 0.161 ms without the harness's 1.098 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 0.211 ms without the harness's 1.222 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 2.038 ms without the harness's 3.286 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 0.182 ms without the harness's 1.125 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 0.208 ms without the harness's 1.148 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 2.863 ms without the harness's 1.165 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 0.158 ms without the harness's 1.095 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 0.207 ms without the harness's 1.152 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 1.939 ms without the harness's 1.193 ms  
queryFrames: network-metadata-1000: binding  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 3.058 ms without the harness's 1.152 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 1.973 ms without the harness's 3.104 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 2.919 ms without the harness's 1.146 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 2.046 ms without the harness's 1.159 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 1.953 ms without the harness's 1.141 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 1.913 ms without the harness's 1.175 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 1.924 ms without the harness's 1.168 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 2.133 ms without the harness's 1.894 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 2.915 ms without the harness's 1.150 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 1.933 ms without the harness's 1.169 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 80.231 ms without the harness's 1.139 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 80.374 ms without the harness's 1.150 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 80.309 ms without the harness's 1.163 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 80.671 ms without the harness's 1.180 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 81.792 ms without the harness's 1.163 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 80.951 ms without the harness's 1.154 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 80.865 ms without the harness's 1.165 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 80.049 ms without the harness's 3.157 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 79.104 ms without the harness's 1.172 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 79.598 ms without the harness's 1.209 ms  
queryFrames: limit-1000: binding  
outcome: completed

launchId: 9629025ede43464c921a97fd16c7e3e4  
commit: ec769abc28f28e00523412be1c3e9e40b20abac6  
mode: peered-changes  
emulator: 192.168.0.102:8281  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: none  
host load before:  1:36  up 7 days,  4:58, 1 user, load averages: 43.72 66.24 62.21  
host load after:  1:42  up 7 days,  5:03, 1 user, load averages: 43.66 77.44 71.53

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
| warmup | 10 | initial | 1 | 440 | 49.1 [49.1–49.1] | 49.1 [49.1–49.1] | 0.0 [0.0–0.0] | 0 | 2280 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 12.3 [12.2–13.7] | 12.3 [12.2–13.7] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 42 |
| query | 10 | initial | 1 | 440 | 47.4 [47.4–47.4] | 47.4 [47.4–47.4] | 0.0 [0.0–0.0] | 0 | 2280 | 520.0 [520.0–520.0] | 447.0 [447.0–447.0] | 442.0 [442.0–442.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 12.1 [11.0–13.3] | 12.1 [11.0–13.2] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [82.0–82.0] | 81.0 [81.0–81.0] | 75.0 [75.0–75.0] | 39 |
| query | 10 | update | 16 | 440 | 4.9 [4.6–5.7] | 4.9 [4.6–5.7] | 0.0 [0.0–0.0] | 0 | 212 | 50.0 [49.0–53.0] | 192.5 [126.0–259.0] | 186.5 [120.0–253.0] | 19 |
| query | 100 | initial | 1 | 4400 | 178.7 [178.7–178.7] | 178.7 [178.7–178.7] | 5.8 [5.8–5.8] | 5 | 21914 | 4951.0 [4951.0–4951.0] | 3990.0 [3990.0–3990.0] | 3985.0 [3985.0–3985.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 7.9 [7.5–8.4] | 7.9 [7.5–8.3] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 57 |
| query | 100 | update | 16 | 4400 | 3.5 [2.4–4.4] | 3.5 [2.4–4.4] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 194.0 [126.0–259.0] | 188.0 [120.0–253.0] | 28 |
| query | 500 | initial | 1 | 22000 | 766.7 [766.7–766.7] | 766.7 [766.7–766.7] | 32.2 [32.2–32.2] | 24 | 109236 | 24547.0 [24547.0–24547.0] | 19533.0 [19533.0–19533.0] | 19528.0 [19528.0–19528.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 3.9 [3.8–3.9] | 3.9 [3.8–3.9] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 96 |
| query | 500 | update | 16 | 22000 | 1.7 [1.6–1.8] | 1.7 [1.6–1.8] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 194.0 [126.0–259.0] | 188.0 [120.0–253.0] | 52 |
| query | 1000 | initial | 1 | 44000 | 1525.9 [1525.9–1525.9] | 1522.5 [1522.5–1522.5] | 69.4 [69.4–69.4] | 46 | 215533 | 48942.0 [48942.0–48942.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 2.7 [2.6–2.7] | 2.7 [2.6–2.7] | 0.0 [0.0–0.0] | 0 | 427 | 82.0 [81.0–82.0] | 81.0 [80.0–81.0] | 75.0 [74.0–75.0] | 122 |
| query | 1000 | update | 16 | 44000 | 1.7 [1.6–1.8] | 1.7 [1.6–1.8] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–52.0] | 194.0 [126.0–259.0] | 188.0 [120.0–253.0] | 92 |
| document | 1 | initial | 1 | 44 | 6.8 [6.8–6.8] | 6.8 [6.8–6.8] | 0.0 [0.0–0.0] | 0 | 397 | 80.0 [80.0–80.0] | 80.0 [80.0–80.0] | 75.0 [75.0–75.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 15.3 [14.5–15.6] | 15.2 [14.5–15.6] | 0.0 [0.0–0.0] | 0 | 404 | 80.0 [80.0–80.0] | 78.0 [78.0–78.0] | 73.0 [73.0–73.0] | 36 |
| document | 1 | update | 45 | 44 | 4.0 [3.7–5.3] | 4.0 [3.7–5.3] | 0.0 [0.0–0.0] | 0 | 160 | 39.0 [39.0–39.0] | 276.0 [111.0–441.0] | 271.0 [106.0–436.0] | 13 |
| bulk | 1000 | initial | 1 | 44000 | 1533.2 [1533.2–1533.2] | 1525.2 [1525.2–1525.2] | 74.0 [74.0–74.0] | 47 | 210729 | 48901.0 [48901.0–48901.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 389.4 [384.6–394.7] | 387.2 [384.3–394.7] | 19.8 [15.7–22.4] | 12 | 52341 | 12206.0 [12152.0–12283.0] | 10466.5 [9795.0–10875.0] | 10460.5 [9789.0–10869.0] | 512 |
| bulk | 1000 | update-750 | 20 | 44000 | 1199.4 [1159.9–1237.1] | 1191.0 [1154.4–1227.7] | 70.1 [51.9–77.2] | 35 | 158417 | 36679.5 [36591.0–36751.0] | 30122.0 [29214.0–30715.0] | 30116.0 [29208.0–30709.0] | 1388 |
| bulk | 1000 | update-1000 | 20 | 44000 | 1685.3 [1586.0–1798.1] | 1674.9 [1582.9–1786.3] | 96.6 [71.6–107.9] | 47 | 210871 | 48902.0 [48737.0–49007.0] | 40172.5 [38915.0–40649.0] | 40166.5 [38909.0–40643.0] | 1928 |
| local | 1000 | initial | 1 | 44000 | 1639.9 [1639.9–1639.9] | 1632.5 [1632.5–1632.5] | 78.9 [78.9–78.9] | 48 | 210888 | 48925.0 [48925.0–48925.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 2.2 [2.0–10.0] | 2.2 [2.0–10.0] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–81.0] | 174.0 [81.0–308.0] | 168.0 [75.0–302.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 79.8 [77.0–97.0] | 79.7 [76.9–96.8] | 3.3 [1.9–4.6] | 2 | 10404 | 2422.5 [2401.0–2446.0] | 2226.0 [2015.0–2593.0] | 2220.0 [2009.0–2587.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 452.3 [390.0–458.8] | 450.4 [389.7–454.3] | 22.0 [15.6–24.9] | 13 | 52565 | 12252.0 [12235.0–12290.0] | 10157.0 [9827.0–10377.0] | 10151.0 [9821.0–10371.0] |  |
| local | 1000 | write-750 | 10 | 44000 | 1395.9 [1274.9–1435.8] | 1386.8 [1271.9–1414.6] | 69.3 [58.2–76.0] | 37 | 158645 | 36714.0 [36644.0–36833.0] | 29419.0 [29254.0–30186.0] | 29413.0 [29248.0–30180.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 1623.1 [1623.1–1623.1] | 1614.6 [1614.6–1614.6] | 78.7 [78.7–78.7] | 47 | 210969 | 48953.0 [48953.0–48953.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 1.7 [1.7–10.9] | 1.7 [1.7–10.9] | 0.0 [0.0–0.0] | 0 | 220 | 51.5 [51.0–81.0] | 131.0 [81.0–226.0] | 125.0 [75.0–220.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 131.5 [7.0–182.0] | 125.5 [1.0–176.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 88.2 [77.0–95.7] | 88.1 [77.0–95.6] | 4.3 [1.9–5.6] | 3 | 10433 | 2427.0 [2418.0–2443.0] | 2343.0 [2048.0–2827.0] | 2337.0 [2042.0–2821.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 361.0 [316.0–821.0] | 355.0 [310.0–815.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 475.6 [393.5–479.6] | 472.9 [393.2–477.4] | 23.7 [15.3–26.9] | 14 | 52666 | 12258.5 [12250.0–12289.0] | 10232.0 [9827.0–10607.0] | 10226.0 [9821.0–10601.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 810.5 [395.0–1665.0] | 804.5 [389.0–1659.0] |  |
| local-metadata | 1000 | write-750 | 10 | 44000 | 1434.2 [1283.0–1440.6] | 1417.3 [1279.9–1420.9] | 76.4 [54.6–77.6] | 37 | 158771 | 36710.5 [36629.0–36781.0] | 30038.5 [29289.0–30126.0] | 30032.5 [29283.0–30120.0] |  |
| local-metadata | 1000 | ack-750 | 10 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 999.5 [777.0–1751.0] | 993.5 [771.0–1745.0] |  |
| churn | 1000 | initial | 1 | 44000 | 1634.4 [1634.4–1634.4] | 1625.9 [1625.9–1625.9] | 80.3 [80.3–80.3] | 47 | 210811 | 48921.0 [48921.0–48921.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| churn | 1000 | churn | 36 | 44000 | 1850.7 [1702.8–1893.5] | 1836.9 [1698.9–1881.7] | 105.6 [76.3–113.0] | 48 | 211003 | 48942.0 [48805.0–49011.0] | 39988.5 [38916.0–40539.0] | 39982.5 [38910.0–40533.0] |  |
| churn | 1000 | trickle | 48 | 44000 | 1.9 [1.8–7.0] | 1.9 [1.8–6.9] | 0.0 [0.0–4.2] | 0 | 217 | 51.0 [49.0–82.0] | 230.5 [80.0–1439.0] | 224.5 [74.0–1433.0] |  |
| network | 1000 | initial | 1 | 44000 | 1672.5 [1672.5–1672.5] | 1665.2 [1665.2–1665.2] | 80.8 [80.8–80.8] | 47 | 210810 | 48927.0 [48927.0–48927.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| network | 1000 | update | 5 | 44000 | 1.7 [1.7–2.7] | 1.7 [1.7–2.7] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [49.0–82.0] | 171.0 [81.0–259.0] | 165.0 [75.0–253.0] | 109 |
| network-metadata | 1000 | initial | 1 | 44000 | 1617.3 [1617.3–1617.3] | 1609.9 [1609.9–1609.9] | 76.7 [76.7–76.7] | 47 | 210733 | 48897.0 [48897.0–48897.0] | 38916.0 [38916.0–38916.0] | 38911.0 [38911.0–38911.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 87.0 [7.0–136.0] | 81.0 [1.0–130.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0.0 [0.0–0.0] | 0 | 0 | 0.0 [0.0–0.0] | 89.0 [9.0–138.0] | 83.0 [3.0–132.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 1.7 [1.7–2.7] | 1.7 [1.7–2.7] | 0.0 [0.0–0.0] | 0 | 217 | 51.0 [51.0–82.0] | 134.0 [85.0–183.0] | 128.0 [79.0–177.0] | 108 |
| limit | 1000 | initial | 1 | 44000 | 1540.4 [1540.4–1540.4] | 1533.1 [1533.1–1533.1] | 72.6 [72.6–72.6] | 48 | 211110 | 48962.0 [48962.0–48962.0] | 38918.0 [38918.0–38918.0] | 38913.0 [38913.0–38913.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 1.7 [1.7–2.7] | 1.7 [1.7–2.7] | 0.0 [0.0–0.0] | 0 | 222 | 52.0 [50.0–83.0] | 128.5 [82.0–308.0] | 122.5 [76.0–302.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 79.5 [78.4–80.8] | 79.4 [78.4–80.8] | 2.9 [1.8–4.5] | 2 | 10811 | 2511.5 [2502.0–2535.0] | 2375.5 [2097.0–2727.0] | 2369.5 [2091.0–2721.0] |  |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 943 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 6 | 6 | 922 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-1 | 6 | 6 | 853 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-2 | 6 | 6 | 853 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-3 | 6 | 6 | 901 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-remove | 5 | 5 | 904 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 796 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 6 | 6 | 914 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-5 | 6 | 6 | 875 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-10 | 6 | 6 | 867 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-15 | 6 | 6 | 874 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-20 | 6 | 6 | 882 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-remove | 5 | 5 | 892 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 932 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 6 | 6 | 2255 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-5 | 6 | 6 | 1959 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-10 | 6 | 6 | 1950 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-15 | 6 | 6 | 1973 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-20 | 6 | 6 | 1949 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-remove | 5 | 5 | 1951 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 1145 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 6 | 6 | 7766 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-5 | 6 | 6 | 7634 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-10 | 6 | 6 | 7646 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-15 | 6 | 6 | 7619 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-20 | 6 | 6 | 7616 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-remove | 5 | 5 | 7619 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 2820 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 6 | 6 | 15326 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-5 | 6 | 6 | 14994 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-10 | 6 | 6 | 15019 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-15 | 6 | 6 | 15038 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-20 | 6 | 6 | 15059 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-remove | 5 | 5 | 15061 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 4652 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 5 | 5 | 4694 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-12 | 5 | 5 | 4695 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-24 | 5 | 5 | 4703 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-36 | 5 | 5 | 4719 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-update-48 | 5 | 5 | 4695 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-remove | 5 | 5 | 4655 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | before-listen | 5 | 5 | 5012 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-initial | 6 | 6 | 15565 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-5 | 6 | 6 | 15977 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-10 | 6 | 6 | 16007 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-15 | 6 | 6 | 16027 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-20 | 6 | 6 | 15980 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-25 | 6 | 6 | 17232 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-30 | 6 | 6 | 17292 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-35 | 6 | 6 | 17264 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-40 | 6 | 6 | 17245 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-45 | 6 | 6 | 15573 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-50 | 6 | 6 | 15532 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-55 | 6 | 6 | 15578 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-60 | 6 | 6 | 15548 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-remove | 5 | 5 | 15571 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | before-listen | 5 | 5 | 5342 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | after-initial | 6 | 6 | 16927 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-20 | 6 | 6 | 15659 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-40 | 6 | 6 | 15739 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-60 | 6 | 6 | 15975 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-80 | 6 | 6 | 16667 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-remove | 5 | 5 | 16674 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local-metadata | 1000 | before-listen | 5 | 5 | 5356 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local-metadata | 1000 | after-initial | 6 | 6 | 15676 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-20 | 6 | 6 | 15743 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-40 | 6 | 6 | 15772 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-60 | 6 | 6 | 16017 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-80 | 6 | 6 | 16684 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-remove | 5 | 5 | 16706 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| churn | 1000 | before-listen | 5 | 5 | 5334 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| churn | 1000 | after-initial | 6 | 6 | 15623 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-42 | 6 | 6 | 15353 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-84 | 6 | 6 | 15367 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-remove | 5 | 5 | 15381 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network | 1000 | before-listen | 5 | 5 | 5375 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network | 1000 | after-initial | 6 | 6 | 15664 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-step-15 | 6 | 6 | 15336 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-remove | 5 | 5 | 15358 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network-metadata | 1000 | before-listen | 5 | 5 | 5337 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network-metadata | 1000 | after-initial | 6 | 6 | 16918 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-step-15 | 6 | 6 | 15291 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-remove | 5 | 5 | 15304 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| limit | 1000 | before-listen | 5 | 5 | 5286 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| limit | 1000 | after-initial | 6 | 6 | 15598 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-10 | 6 | 6 | 15364 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-20 | 6 | 6 | 15699 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-remove | 5 | 5 | 15644 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
