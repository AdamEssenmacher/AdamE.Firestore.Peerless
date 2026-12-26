# peerless-direct summary

mode: peerless-direct  
launchId: 562663ae4daf42b9acb89cd88524d086  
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
disposeRace: ok (20 disposals from the thread pool while frames arrived, 11 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 74, after 10 refused listens 76  
queryFrames: warmup-10: full; full 4, changes-only 0, not raised 0, skipped callbacks 0  
queryFrames: query-10: full; full 21, changes-only 0, not raised 0, skipped callbacks 0  
queryFrames: query-100: full; full 21, changes-only 0, not raised 0, skipped callbacks 0  
queryFrames: query-500: full; full 21, changes-only 0, not raised 0, skipped callbacks 0  
queryFrames: query-1000: full; full 21, changes-only 0, not raised 0, skipped callbacks 0  
bulk: update-250 1: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 2: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 3: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 4: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 5: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 6: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 7: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 8: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 9: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 10: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 11: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 12: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 13: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 14: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 15: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 16: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 17: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 18: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 19: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-250 20: 250 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 21: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 22: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 23: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 24: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 25: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 26: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 27: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 28: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 29: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 30: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 31: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 32: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 33: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 34: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 35: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 36: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 37: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 38: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 39: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-750 40: 750 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 41: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 42: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 43: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 44: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 45: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 46: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 47: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 48: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 49: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 50: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 51: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 52: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 53: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 54: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 55: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 56: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 57: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 58: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 59: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
bulk: update-1000 60: 1000 of 1000 documents changed in the callback; full frame; 729471 bytes  
queryFrames: bulk-1000: full; full 61, changes-only 0, not raised 0, skipped callbacks 0  
event: local 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: local 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 1: events 1-2; callback-thread CPU 46.535 ms without the harness's 2.390 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 57.125 ms without the harness's 1.925 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 59.183 ms without the harness's 1.704 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 35.565 ms without the harness's 1.598 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 46.141 ms without the harness's 1.800 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 48.627 ms without the harness's 3.176 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 59.637 ms without the harness's 1.639 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 39.792 ms without the harness's 1.719 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 42.838 ms without the harness's 1.705 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 55.355 ms without the harness's 2.534 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 43.753 ms without the harness's 2.211 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 51.614 ms without the harness's 1.893 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 54.408 ms without the harness's 1.507 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 43.341 ms without the harness's 1.871 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 40.613 ms without the harness's 1.770 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 47.444 ms without the harness's 2.229 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 57.720 ms without the harness's 3.072 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 45.005 ms without the harness's 1.841 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 40.306 ms without the harness's 2.205 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 54.575 ms without the harness's 2.811 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 38.759 ms without the harness's 2.501 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 55.720 ms without the harness's 2.956 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 58.243 ms without the harness's 2.991 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 38.118 ms without the harness's 16.337 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 46.136 ms without the harness's 2.189 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 43.887 ms without the harness's 2.431 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 55.663 ms without the harness's 3.115 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 53.457 ms without the harness's 2.034 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 40.554 ms without the harness's 13.616 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 38.487 ms without the harness's 2.061 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 49.784 ms without the harness's 2.699 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 52.893 ms without the harness's 2.965 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 55.156 ms without the harness's 2.093 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 58.944 ms without the harness's 2.237 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 52.624 ms without the harness's 1.957 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 54.498 ms without the harness's 2.364 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 43.915 ms without the harness's 15.677 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 42.338 ms without the harness's 2.128 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 43.829 ms without the harness's 2.555 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 44.729 ms without the harness's 2.347 ms  
queryFrames: local-1000: full; full 41, changes-only 0, not raised 0, skipped callbacks 0  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 86.678 ms without the harness's 3.838 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 73.617 ms without the harness's 3.253 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 65.545 ms without the harness's 3.897 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 83.509 ms without the harness's 3.753 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 71.651 ms without the harness's 3.746 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 81.829 ms without the harness's 3.315 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 84.098 ms without the harness's 4.571 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 81.592 ms without the harness's 3.943 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 74.878 ms without the harness's 3.682 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 79.152 ms without the harness's 3.813 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 97.057 ms without the harness's 4.268 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 75.234 ms without the harness's 3.131 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 71.846 ms without the harness's 3.635 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 87.192 ms without the harness's 4.247 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 80.398 ms without the harness's 3.702 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 80.956 ms without the harness's 4.224 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 72.548 ms without the harness's 3.324 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 84.981 ms without the harness's 20.322 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 72.222 ms without the harness's 3.397 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 85.104 ms without the harness's 18.741 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 82.382 ms without the harness's 4.418 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 87.034 ms without the harness's 3.383 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 75.538 ms without the harness's 3.589 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 99.417 ms without the harness's 5.023 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 82.078 ms without the harness's 4.331 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 93.603 ms without the harness's 3.580 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 69.683 ms without the harness's 3.720 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 91.995 ms without the harness's 4.452 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 67.415 ms without the harness's 18.052 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 87.336 ms without the harness's 5.659 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 94.643 ms without the harness's 5.417 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 98.825 ms without the harness's 3.882 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 76.145 ms without the harness's 15.481 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 89.651 ms without the harness's 4.372 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 90.765 ms without the harness's 17.913 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 74.812 ms without the harness's 4.305 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 98.600 ms without the harness's 5.929 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 91.122 ms without the harness's 5.393 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 101.369 ms without the harness's 5.625 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 103.471 ms without the harness's 4.235 ms  
queryFrames: local-metadata-1000: full; full 81, changes-only 0, not raised 0, skipped callbacks 0  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 45.833 ms without the harness's 2.743 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 52.779 ms without the harness's 2.436 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 35.856 ms without the harness's 2.047 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 55.023 ms without the harness's 1.916 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 51.928 ms without the harness's 1.743 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 53.978 ms without the harness's 1.763 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 35.881 ms without the harness's 14.297 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 37.364 ms without the harness's 2.355 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 35.634 ms without the harness's 1.941 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 48.199 ms without the harness's 1.994 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 36.222 ms without the harness's 2.057 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 54.075 ms without the harness's 1.654 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 48.078 ms without the harness's 2.213 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 52.170 ms without the harness's 1.752 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 33.518 ms without the harness's 14.191 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 37.496 ms without the harness's 2.449 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 41.446 ms without the harness's 2.096 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 42.955 ms without the harness's 1.823 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 47.366 ms without the harness's 1.823 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 52.080 ms without the harness's 1.371 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 32.262 ms without the harness's 1.852 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 36.524 ms without the harness's 2.233 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 44.110 ms without the harness's 2.095 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 47.061 ms without the harness's 1.539 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 36.301 ms without the harness's 2.375 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 30.311 ms without the harness's 1.792 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 43.168 ms without the harness's 1.757 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 48.733 ms without the harness's 1.347 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 29.925 ms without the harness's 1.747 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 35.470 ms without the harness's 1.694 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 45.287 ms without the harness's 1.900 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 55.491 ms without the harness's 1.449 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 30.055 ms without the harness's 1.876 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 34.376 ms without the harness's 1.866 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 44.768 ms without the harness's 1.790 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 51.187 ms without the harness's 1.343 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 39.928 ms without the harness's 1.727 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 34.393 ms without the harness's 1.896 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 45.379 ms without the harness's 1.825 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 49.900 ms without the harness's 1.573 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 31.122 ms without the harness's 1.823 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 33.874 ms without the harness's 1.773 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 45.628 ms without the harness's 2.376 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 51.466 ms without the harness's 2.224 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 40.033 ms without the harness's 1.832 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 53.952 ms without the harness's 1.814 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 49.510 ms without the harness's 1.636 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 39.488 ms without the harness's 15.182 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 39.791 ms without the harness's 2.235 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 41.051 ms without the harness's 2.232 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 38.587 ms without the harness's 2.147 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 50.604 ms without the harness's 1.850 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 50.316 ms without the harness's 1.923 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 36.102 ms without the harness's 2.125 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 50.606 ms without the harness's 2.540 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 41.591 ms without the harness's 1.843 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 53.152 ms without the harness's 2.565 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 49.622 ms without the harness's 2.092 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 41.414 ms without the harness's 2.129 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 38.711 ms without the harness's 1.994 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 45.433 ms without the harness's 1.454 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 39.825 ms without the harness's 1.818 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 35.834 ms without the harness's 11.450 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 33.444 ms without the harness's 1.701 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 44.728 ms without the harness's 1.440 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 43.818 ms without the harness's 1.968 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 37.480 ms without the harness's 14.562 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 34.417 ms without the harness's 1.680 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 48.040 ms without the harness's 1.643 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 44.080 ms without the harness's 2.236 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 33.181 ms without the harness's 17.028 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 36.199 ms without the harness's 1.738 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 35.653 ms without the harness's 1.632 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 47.366 ms without the harness's 1.788 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 34.368 ms without the harness's 12.447 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 34.812 ms without the harness's 1.722 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 45.444 ms without the harness's 1.381 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 36.721 ms without the harness's 2.248 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 37.095 ms without the harness's 17.025 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 33.554 ms without the harness's 1.835 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 43.931 ms without the harness's 1.474 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 43.192 ms without the harness's 1.780 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 33.849 ms without the harness's 11.354 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 35.258 ms without the harness's 1.845 ms  
queryFrames: churn-1000: full; full 85, changes-only 0, not raised 0, skipped callbacks 0  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 732471 bytes  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 1: events 1-1; callback-thread CPU 3.574 ms without the harness's 0.305 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 1: events 2-2; callback-thread CPU 1.450 ms without the harness's 0.306 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 1: events 3-3; callback-thread CPU 44.068 ms without the harness's 1.826 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 2: events 4-4; callback-thread CPU 2.754 ms without the harness's 0.179 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 2: events 5-5; callback-thread CPU 1.668 ms without the harness's 0.149 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 2: events 6-6; callback-thread CPU 57.118 ms without the harness's 2.159 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 3: events 7-7; callback-thread CPU 1.385 ms without the harness's 0.102 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 3: events 8-8; callback-thread CPU 3.123 ms without the harness's 0.190 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 3: events 9-9; callback-thread CPU 56.864 ms without the harness's 1.537 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 4: events 10-10; callback-thread CPU 1.239 ms without the harness's 0.096 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 4: events 11-11; callback-thread CPU 1.232 ms without the harness's 0.140 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 4: events 12-12; callback-thread CPU 34.610 ms without the harness's 1.817 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.609 ms without the harness's 0.065 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 5: events 14-14; callback-thread CPU 1.478 ms without the harness's 0.180 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 5: events 15-15; callback-thread CPU 41.632 ms without the harness's 1.834 ms  
queryFrames: network-1000: full; full 6, changes-only 0, not raised 0, skipped callbacks 0  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 741471 bytes  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 44.133 ms without the harness's 2.168 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 51.765 ms without the harness's 1.453 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 35.351 ms without the harness's 2.133 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 23.940 ms without the harness's 1.382 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 25.657 ms without the harness's 2.355 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 37.634 ms without the harness's 8.684 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 23.186 ms without the harness's 0.991 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 28.976 ms without the harness's 1.871 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 46.024 ms without the harness's 2.109 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 36.486 ms without the harness's 2.186 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 43.896 ms without the harness's 1.614 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 43.843 ms without the harness's 1.482 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 34.623 ms without the harness's 2.054 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 43.305 ms without the harness's 2.406 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 43.242 ms without the harness's 1.664 ms  
queryFrames: network-metadata-1000: full; full 16, changes-only 0, not raised 0, skipped callbacks 0  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730487 bytes  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 47.214 ms without the harness's 3.136 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730507 bytes  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 36.991 ms without the harness's 2.216 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730527 bytes  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 38.368 ms without the harness's 2.230 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730547 bytes  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 50.683 ms without the harness's 1.805 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730561 bytes  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 52.169 ms without the harness's 1.325 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730575 bytes  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 47.033 ms without the harness's 1.575 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730589 bytes  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 33.125 ms without the harness's 2.265 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730607 bytes  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 54.449 ms without the harness's 2.533 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730623 bytes  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 52.127 ms without the harness's 1.426 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730643 bytes  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 50.862 ms without the harness's 1.440 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 731499 bytes  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 39.312 ms without the harness's 2.257 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 732359 bytes  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 49.856 ms without the harness's 1.585 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 733202 bytes  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 43.454 ms without the harness's 1.513 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 733994 bytes  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 40.548 ms without the harness's 0.897 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 734881 bytes  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 29.615 ms without the harness's 15.826 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 735693 bytes  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 42.132 ms without the harness's 2.322 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 736451 bytes  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 33.538 ms without the harness's 1.777 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 737361 bytes  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 44.745 ms without the harness's 1.511 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 738068 bytes  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 48.344 ms without the harness's 1.279 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 738970 bytes  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 49.187 ms without the harness's 2.329 ms  
queryFrames: limit-1000: full; full 21, changes-only 0, not raised 0, skipped callbacks 0  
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
| warmup | 10 | initial | 1 | 440 | 1.3 [1.3–1.3] | 1.2 [1.2–1.2] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.7 [0.5–1.2] | 0.7 [0.5–1.2] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 52 |
| query | 10 | initial | 1 | 440 | 1.4 [1.4–1.4] | 1.3 [1.3–1.3] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.3 [0.7–1.7] | 1.3 [0.6–1.7] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 59 |
| query | 10 | update | 16 | 440 | 1.8 [0.5–2.6] | 1.7 [0.5–2.5] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 40 |
| query | 100 | initial | 1 | 4400 | 5.7 [5.7–5.7] | 5.5 [5.5–5.5] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 7.2 [5.6–12.4] | 6.8 [5.4–12.2] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 105 |
| query | 100 | update | 16 | 4400 | 11.8 [5.3–14.9] | 11.6 [5.2–14.6] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 77 |
| query | 500 | initial | 1 | 22000 | 17.2 [17.2–17.2] | 16.9 [16.9–16.9] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 31.2 [21.7–36.2] | 30.0 [21.0–35.4] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 229 |
| query | 500 | update | 16 | 22000 | 26.0 [16.7–41.4] | 25.2 [16.6–40.6] | 0.0 [0.0–10.9] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 185 |
| query | 1000 | initial | 1 | 44000 | 53.1 [53.1–53.1] | 52.0 [52.0–52.0] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 41.2 [37.7–47.8] | 40.5 [37.1–46.8] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 321 |
| query | 1000 | update | 16 | 44000 | 46.8 [36.1–56.4] | 45.8 [35.6–55.4] | 8.4 [0.0–16.9] | 1 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 286 |
| document | 1 | initial | 1 | 44 | 0.6 [0.6–0.6] | 0.5 [0.5–0.5] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.2 [0.2–0.6] | 0.2 [0.2–0.6] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 12 |
| document | 1 | update | 45 | 44 | 0.5 [0.1–1.0] | 0.5 [0.1–0.9] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 47.6 [47.6–47.6] | 46.7 [46.7–46.7] | 0.0 [0.0–0.0] | 0 | 3449 | 84.0 [84.0–84.0] | 3.0 [3.0–3.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 47.0 [33.9–61.1] | 46.5 [33.5–57.0] | 12.5 [0.0–19.0] | 1 | 3449 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 268 |
| bulk | 1000 | update-750 | 20 | 44000 | 48.4 [36.7–65.6] | 47.4 [36.2–63.7] | 9.5 [0.0–17.6] | 1 | 3449 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 307 |
| bulk | 1000 | update-1000 | 20 | 44000 | 54.0 [34.6–69.5] | 51.6 [33.5–63.1] | 12.6 [0.0–19.1] | 1 | 3449 | 84.0 [68.0–84.0] | 0.0 [-16.0–0.0] | 341 |
| local | 1000 | initial | 1 | 44000 | 39.5 [39.5–39.5] | 38.8 [38.8–38.8] | 0.0 [0.0–0.0] | 0 | 3449 | 89.0 [89.0–89.0] | 8.0 [8.0–8.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 46.5 [33.1–60.1] | 45.4 [32.7–58.0] | 4.0 [0.0–16.1] | 0 | 3449 | 91.0 [91.0–92.0] | 2.0 [2.0–3.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 45.1 [37.5–56.8] | 44.0 [36.9–55.2] | 4.2 [0.0–15.3] | 0 | 3449 | 91.0 [91.0–92.0] | 1.0 [1.0–2.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 41.7 [36.1–59.8] | 40.8 [35.7–54.3] | 0.0 [0.0–14.2] | 0 | 3449 | 91.0 [91.0–92.0] | 1.0 [1.0–2.0] |  |
| local | 1000 | write-750 | 10 | 44000 | 47.2 [41.0–53.5] | 46.1 [40.0–52.5] | 0.0 [0.0–14.7] | 0 | 3449 | 91.0 [91.0–92.0] | 1.0 [1.0–2.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 41.3 [41.3–41.3] | 40.4 [40.4–40.4] | 0.0 [0.0–0.0] | 0 | 3464 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 41.2 [30.7–52.4] | 40.6 [30.3–51.4] | 5.8 [0.0–15.5] | 0 | 3464 | 91.0 [91.0–91.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 33.7 [27.5–48.2] | 33.3 [27.3–47.3] | 4.0 [0.0–12.7] | 0 | 3464 | 90.5 [90.0–91.0] | 0.5 [0.0–1.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 46.2 [28.7–57.0] | 44.6 [28.4–53.7] | 6.3 [0.0–15.2] | 0 | 3464 | 91.0 [74.0–91.0] | 1.0 [-16.0–1.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 36.5 [27.3–53.3] | 35.7 [27.0–52.4] | 3.6 [0.0–15.9] | 0 | 3464 | 90.5 [90.0–91.0] | 0.5 [0.0–1.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 38.7 [32.4–54.9] | 38.0 [32.1–53.8] | 4.1 [0.0–18.7] | 0 | 3464 | 91.0 [74.0–91.0] | 1.0 [-16.0–1.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 43.0 [30.2–53.7] | 42.5 [29.7–52.7] | 12.5 [0.0–19.0] | 1 | 3464 | 90.5 [90.0–91.0] | 0.5 [0.0–1.0] |  |
| local-metadata | 1000 | write-750 | 10 | 44000 | 44.6 [37.9–59.5] | 43.7 [37.2–58.6] | 4.3 [0.0–16.6] | 0 | 3464 | 91.0 [74.0–91.0] | 1.0 [-16.0–1.0] |  |
| local-metadata | 1000 | ack-750 | 10 | 44000 | 48.0 [29.8–58.7] | 45.2 [29.4–54.6] | 8.9 [0.0–17.9] | 1 | 3464 | 90.0 [90.0–91.0] | 0.0 [0.0–1.0] |  |
| churn | 1000 | initial | 1 | 44000 | 31.7 [31.7–31.7] | 31.2 [31.2–31.2] | 0.0 [0.0–0.0] | 0 | 3449 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| churn | 1000 | churn | 36 | 44000 | 44.7 [33.6–54.6] | 42.7 [32.9–53.6] | 7.4 [0.0–16.7] | 1 | 3449 | 90.0 [73.0–90.0] | 0.0 [-17.0–0.0] |  |
| churn | 1000 | trickle | 48 | 44000 | 39.7 [29.6–55.6] | 36.2 [29.2–54.7] | 3.7 [0.0–20.5] | 0 | 3449 | 90.0 [73.0–90.0] | 0.0 [-17.0–0.0] |  |
| network | 1000 | initial | 1 | 44000 | 49.4 [49.4–49.4] | 48.3 [48.3–48.3] | 0.0 [0.0–0.0] | 0 | 3456 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| network | 1000 | update | 5 | 44000 | 42.7 [34.5–57.6] | 42.2 [34.0–56.1] | 0.0 [0.0–14.5] | 0 | 3456 | 92.0 [90.0–92.0] | 2.0 [0.0–2.0] | 275 |
| network-metadata | 1000 | initial | 1 | 44000 | 47.8 [47.8–47.8] | 46.6 [46.6–46.6] | 0.0 [0.0–0.0] | 0 | 3472 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 34.9 [22.3–44.3] | 34.2 [22.0–43.2] | 0.0 [0.0–0.0] | 0 | 3472 | 92.0 [92.0–92.0] | 2.0 [2.0–2.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 44.3 [23.8–51.1] | 42.7 [23.7–50.4] | 15.1 [4.1–15.8] | 1 | 3472 | 90.0 [90.0–90.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 43.7 [35.3–45.8] | 42.7 [34.8–45.1] | 9.4 [0.0–12.4] | 1 | 3472 | 90.0 [90.0–90.0] | 0.0 [0.0–0.0] | 245 |
| limit | 1000 | initial | 1 | 44000 | 49.0 [49.0–49.0] | 47.1 [47.1–47.1] | 0.0 [0.0–0.0] | 0 | 3449 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 49.0 [33.2–56.4] | 48.0 [32.6–52.6] | 12.6 [0.0–21.1] | 1 | 3449 | 90.0 [73.0–90.0] | 0.0 [-17.0–0.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 42.4 [29.5–47.1] | 41.6 [29.2–46.8] | 10.8 [0.0–17.5] | 1 | 3461 | 90.0 [90.0–90.0] | 0.0 [0.0–0.0] |  |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.59 | 0.48 | 1.00 | 0.33 | 1.34 |
| warmup | 10 | update, after a settle | 7.1 | 0.38 | 0.37 | 0.47 | 0.20 | 0.67 |
| query | 10 | initial | 7.0 | 0.73 | 0.73 | 1.09 | 0.28 | 1.37 |
| query | 10 | update, after a settle | 7.0 | 0.89 | 0.84 | 1.02 | 0.30 | 1.31 |
| query | 10 | update | 7.0 | 1.18 | 1.18 | 1.24 | 0.59 | 1.83 |
| query | 100 | initial | 70.8 | 3.91 | 3.80 | 4.46 | 1.20 | 5.66 |
| query | 100 | update, after a settle | 70.8 | 5.19 | 4.77 | 5.30 | 1.96 | 7.24 |
| query | 100 | update | 70.8 | 8.17 | 8.04 | 8.33 | 3.33 | 11.80 |
| query | 500 | initial | 355.9 | 11.95 | 11.75 | 12.82 | 4.38 | 17.20 |
| query | 500 | update, after a settle | 355.9 | 24.33 | 23.73 | 24.57 | 6.52 | 31.17 |
| query | 500 | update | 355.9 | 17.60 | 17.30 | 17.84 | 7.99 | 25.96 |
| query | 1000 | initial | 713.4 | 42.42 | 41.48 | 43.65 | 9.47 | 53.12 |
| query | 1000 | update, after a settle | 713.4 | 30.49 | 29.98 | 30.81 | 10.35 | 41.22 |
| query | 1000 | update | 713.4 | 29.39 | 28.03 | 29.67 | 16.78 | 46.78 |
| document | 1 | initial | 0.7 | 0.19 | 0.18 | 0.42 | 0.15 | 0.57 |
| document | 1 | update, after a settle | 0.7 | 0.11 | 0.11 | 0.15 | 0.08 | 0.23 |
| document | 1 | update | 0.7 | 0.24 | 0.24 | 0.30 | 0.15 | 0.48 |
| bulk | 1000 | initial | 712.4 | 37.38 | 36.63 | 38.50 | 9.13 | 47.63 |
| bulk | 1000 | update-250 | 712.4 | 27.02 | 26.78 | 27.25 | 21.50 | 47.01 |
| bulk | 1000 | update-750 | 712.4 | 32.40 | 31.50 | 32.73 | 17.15 | 48.37 |
| bulk | 1000 | update-1000 | 712.4 | 34.18 | 33.33 | 34.52 | 20.84 | 54.02 |
| local | 1000 | initial | 713.4 | 28.66 | 28.08 | 29.65 | 9.84 | 39.49 |
| local | 1000 | write-1 | 713.4 | 33.20 | 32.15 | 33.45 | 12.61 | 46.54 |
| local | 1000 | write-50 | 713.4 | 31.23 | 30.34 | 31.48 | 12.07 | 45.08 |
| local | 1000 | write-250 | 713.4 | 30.90 | 30.21 | 31.10 | 10.28 | 41.74 |
| local | 1000 | write-750 | 713.4 | 35.59 | 34.86 | 35.83 | 10.25 | 47.18 |
| local-metadata | 1000 | initial | 722.1 | 28.72 | 28.17 | 30.07 | 11.27 | 41.34 |
| local-metadata | 1000 | write-1 | 722.1 | 24.76 | 24.37 | 24.92 | 15.38 | 41.16 |
| local-metadata | 1000 | ack-1 | 722.1 | 23.22 | 22.94 | 23.42 | 12.83 | 33.71 |
| local-metadata | 1000 | write-50 | 722.1 | 26.95 | 26.54 | 27.24 | 18.33 | 46.18 |
| local-metadata | 1000 | ack-50 | 722.1 | 23.62 | 23.33 | 23.81 | 11.74 | 36.48 |
| local-metadata | 1000 | write-250 | 722.1 | 23.19 | 23.05 | 23.39 | 14.05 | 38.71 |
| local-metadata | 1000 | ack-250 | 722.1 | 22.75 | 22.43 | 23.02 | 20.03 | 42.98 |
| local-metadata | 1000 | write-750 | 722.1 | 32.24 | 31.55 | 32.48 | 12.45 | 44.61 |
| local-metadata | 1000 | ack-750 | 722.1 | 28.65 | 28.04 | 28.87 | 17.82 | 48.03 |
| churn | 1000 | initial | 713.4 | 20.20 | 19.91 | 21.12 | 10.60 | 31.72 |
| churn | 1000 | churn | 713.4 | 29.78 | 29.13 | 30.06 | 14.25 | 44.69 |
| churn | 1000 | trickle | 713.4 | 25.31 | 24.91 | 25.65 | 14.44 | 39.66 |
| network | 1000 | initial | 715.3 | 39.13 | 38.20 | 40.24 | 9.15 | 49.38 |
| network | 1000 | update | 715.3 | 33.68 | 33.12 | 34.02 | 10.38 | 42.75 |
| network-metadata | 1000 | initial | 724.1 | 37.56 | 36.59 | 38.77 | 9.03 | 47.80 |
| network-metadata | 1000 | offline | 724.1 | 24.34 | 23.81 | 24.59 | 10.33 | 34.91 |
| network-metadata | 1000 | online | 724.1 | 18.59 | 18.40 | 18.83 | 23.89 | 44.27 |
| network-metadata | 1000 | update | 724.1 | 24.73 | 24.37 | 25.05 | 18.63 | 43.67 |
| limit | 1000 | initial | 713.4 | 38.75 | 36.93 | 39.76 | 9.27 | 49.03 |
| limit | 1000 | enter-1 | 713.4 | 24.61 | 24.28 | 24.83 | 22.23 | 48.95 |
| limit | 1000 | enter-50 | 718.1 | 22.82 | 22.58 | 23.01 | 18.64 | 42.37 |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 0

Partial snapshots skipped: 0

## Settled references (after forced .NET + Java GC)

| phase | docs | point | GREF | weak GREF | surfaced peers |
|---|---:|---|---:|---:|---:|
| warmup | 10 | before-listen | 74 | 0 | 22 |
| warmup | 10 | after-initial | 83 | 0 | 25 |
| warmup | 10 | after-update-1 | 83 | 0 | 25 |
| warmup | 10 | after-update-2 | 83 | 0 | 25 |
| warmup | 10 | after-update-3 | 83 | 0 | 25 |
| warmup | 10 | after-remove | 80 | 0 | 22 |
| query | 10 | before-listen | 80 | 0 | 22 |
| query | 10 | after-initial | 83 | 0 | 25 |
| query | 10 | after-update-5 | 83 | 0 | 25 |
| query | 10 | after-update-10 | 83 | 0 | 25 |
| query | 10 | after-update-15 | 83 | 0 | 25 |
| query | 10 | after-update-20 | 83 | 0 | 25 |
| query | 10 | after-remove | 80 | 0 | 22 |
| query | 100 | before-listen | 80 | 0 | 22 |
| query | 100 | after-initial | 83 | 0 | 25 |
| query | 100 | after-update-5 | 83 | 0 | 25 |
| query | 100 | after-update-10 | 83 | 0 | 25 |
| query | 100 | after-update-15 | 83 | 0 | 25 |
| query | 100 | after-update-20 | 83 | 0 | 25 |
| query | 100 | after-remove | 80 | 0 | 22 |
| query | 500 | before-listen | 80 | 0 | 22 |
| query | 500 | after-initial | 83 | 0 | 25 |
| query | 500 | after-update-5 | 83 | 0 | 25 |
| query | 500 | after-update-10 | 83 | 0 | 25 |
| query | 500 | after-update-15 | 83 | 0 | 25 |
| query | 500 | after-update-20 | 83 | 0 | 25 |
| query | 500 | after-remove | 80 | 0 | 22 |
| query | 1000 | before-listen | 80 | 0 | 22 |
| query | 1000 | after-initial | 83 | 0 | 25 |
| query | 1000 | after-update-5 | 83 | 0 | 25 |
| query | 1000 | after-update-10 | 83 | 0 | 25 |
| query | 1000 | after-update-15 | 83 | 0 | 25 |
| query | 1000 | after-update-20 | 83 | 0 | 25 |
| query | 1000 | after-remove | 80 | 0 | 22 |
| document | 1 | before-listen | 80 | 0 | 22 |
| document | 1 | after-initial | 84 | 0 | 25 |
| document | 1 | after-update-12 | 84 | 0 | 25 |
| document | 1 | after-update-24 | 84 | 0 | 25 |
| document | 1 | after-update-36 | 84 | 0 | 25 |
| document | 1 | after-update-48 | 84 | 0 | 25 |
| document | 1 | after-remove | 81 | 0 | 22 |
| bulk | 1000 | before-listen | 81 | 0 | 22 |
| bulk | 1000 | after-initial | 84 | 0 | 25 |
| bulk | 1000 | after-update-5 | 84 | 0 | 25 |
| bulk | 1000 | after-update-10 | 84 | 0 | 25 |
| bulk | 1000 | after-update-15 | 84 | 0 | 25 |
| bulk | 1000 | after-update-20 | 84 | 0 | 25 |
| bulk | 1000 | after-update-25 | 84 | 0 | 25 |
| bulk | 1000 | after-update-30 | 84 | 0 | 25 |
| bulk | 1000 | after-update-35 | 84 | 0 | 25 |
| bulk | 1000 | after-update-40 | 84 | 0 | 25 |
| bulk | 1000 | after-update-45 | 84 | 0 | 25 |
| bulk | 1000 | after-update-50 | 84 | 0 | 25 |
| bulk | 1000 | after-update-55 | 84 | 0 | 25 |
| bulk | 1000 | after-update-60 | 84 | 0 | 25 |
| bulk | 1000 | after-remove | 81 | 0 | 22 |
| local | 1000 | before-listen | 81 | 0 | 22 |
| local | 1000 | after-initial | 89 | 0 | 28 |
| local | 1000 | after-step-20 | 90 | 0 | 28 |
| local | 1000 | after-step-40 | 90 | 0 | 28 |
| local | 1000 | after-step-60 | 90 | 0 | 28 |
| local | 1000 | after-step-80 | 90 | 0 | 28 |
| local | 1000 | after-remove | 86 | 0 | 24 |
| local-metadata | 1000 | before-listen | 85 | 0 | 23 |
| local-metadata | 1000 | after-initial | 90 | 0 | 28 |
| local-metadata | 1000 | after-step-20 | 90 | 0 | 28 |
| local-metadata | 1000 | after-step-40 | 90 | 0 | 28 |
| local-metadata | 1000 | after-step-60 | 90 | 0 | 28 |
| local-metadata | 1000 | after-step-80 | 90 | 0 | 28 |
| local-metadata | 1000 | after-remove | 86 | 0 | 24 |
| churn | 1000 | before-listen | 85 | 0 | 23 |
| churn | 1000 | after-initial | 90 | 0 | 28 |
| churn | 1000 | after-step-42 | 90 | 0 | 28 |
| churn | 1000 | after-step-84 | 90 | 0 | 28 |
| churn | 1000 | after-remove | 86 | 0 | 24 |
| network | 1000 | before-listen | 85 | 0 | 23 |
| network | 1000 | after-initial | 90 | 0 | 28 |
| network | 1000 | after-step-15 | 90 | 0 | 28 |
| network | 1000 | after-remove | 86 | 0 | 24 |
| network-metadata | 1000 | before-listen | 85 | 0 | 23 |
| network-metadata | 1000 | after-initial | 90 | 0 | 28 |
| network-metadata | 1000 | after-step-15 | 90 | 0 | 28 |
| network-metadata | 1000 | after-remove | 86 | 0 | 24 |
| limit | 1000 | before-listen | 85 | 0 | 23 |
| limit | 1000 | after-initial | 90 | 0 | 28 |
| limit | 1000 | after-step-10 | 90 | 0 | 28 |
| limit | 1000 | after-step-20 | 90 | 0 | 28 |
| limit | 1000 | after-remove | 86 | 0 | 24 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 632 | 115 | 549 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 633 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 633 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 10 | after-remove | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | before-listen | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-initial-unsettled | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-initial | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-5 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-10 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-15 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-20 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 100 | after-remove | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | before-listen | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial-unsettled | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-5 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-10 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-15 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-20 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 500 | after-remove | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | before-listen | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial-unsettled | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-5 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-10 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-15 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-20 | 628 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 625 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 626 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | before-listen | 626 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial-unsettled | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-5 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-10 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-15 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-20 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-25 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-30 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-35 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-40 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-45 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-50 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-55 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-60 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-remove | 626 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | before-listen | 626 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-initial-unsettled | 634 | 120 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-initial | 634 | 120 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-20 | 635 | 91 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-40 | 635 | 91 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-60 | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-step-80 | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-remove | 631 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | before-listen | 630 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-initial-unsettled | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-initial | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-20 | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-40 | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-60 | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-80 | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-remove | 631 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | before-listen | 630 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-initial-unsettled | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-initial | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-step-42 | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-step-84 | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-remove | 631 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | before-listen | 630 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-initial-unsettled | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-initial | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-step-15 | 635 | 91 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-remove | 631 | 91 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | before-listen | 630 | 91 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-initial-unsettled | 635 | 91 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-initial | 635 | 91 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-step-15 | 635 | 91 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-remove | 631 | 91 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | before-listen | 630 | 91 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-initial-unsettled | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-initial | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-step-10 | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-step-20 | 635 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-remove | 631 | 92 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
