# peerless-direct summary

mode: peerless-direct  
launchId: d4786924861e40ce9ae2ff7e4342cf0e  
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
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 41.670 ms without the harness's 2.357 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 51.315 ms without the harness's 2.044 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 53.240 ms without the harness's 1.666 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 37.974 ms without the harness's 1.810 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 41.312 ms without the harness's 1.631 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 49.460 ms without the harness's 2.309 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 57.878 ms without the harness's 1.810 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 39.899 ms without the harness's 1.956 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 45.293 ms without the harness's 2.163 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 54.831 ms without the harness's 3.025 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 42.778 ms without the harness's 2.465 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 55.788 ms without the harness's 2.923 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 56.133 ms without the harness's 1.823 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 43.159 ms without the harness's 1.917 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 37.018 ms without the harness's 1.899 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 47.954 ms without the harness's 2.917 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 56.051 ms without the harness's 1.821 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 44.099 ms without the harness's 1.918 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 41.415 ms without the harness's 1.587 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 48.572 ms without the harness's 2.145 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 45.276 ms without the harness's 2.467 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 48.708 ms without the harness's 2.487 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 50.838 ms without the harness's 5.324 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 39.737 ms without the harness's 14.075 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 38.502 ms without the harness's 1.708 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 51.197 ms without the harness's 2.356 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 45.085 ms without the harness's 3.257 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 48.877 ms without the harness's 3.142 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 34.247 ms without the harness's 15.388 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 39.901 ms without the harness's 1.625 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 52.351 ms without the harness's 2.306 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 40.858 ms without the harness's 3.219 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 55.922 ms without the harness's 2.264 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 55.791 ms without the harness's 2.685 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 63.460 ms without the harness's 2.459 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 56.605 ms without the harness's 2.543 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 49.084 ms without the harness's 13.298 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 50.192 ms without the harness's 2.117 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 45.619 ms without the harness's 2.724 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 48.187 ms without the harness's 1.984 ms  
queryFrames: local-1000: full; full 41, changes-only 0, not raised 0, skipped callbacks 0  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 93.248 ms without the harness's 4.174 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 77.845 ms without the harness's 3.226 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 56.054 ms without the harness's 3.357 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 78.683 ms without the harness's 3.608 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 79.104 ms without the harness's 5.153 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 81.678 ms without the harness's 3.826 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 71.186 ms without the harness's 4.409 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 77.361 ms without the harness's 7.117 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 76.513 ms without the harness's 3.631 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 79.071 ms without the harness's 4.012 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 86.074 ms without the harness's 4.321 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 73.671 ms without the harness's 3.326 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 77.397 ms without the harness's 4.087 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 76.925 ms without the harness's 3.467 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 77.161 ms without the harness's 3.359 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 75.916 ms without the harness's 4.072 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 69.671 ms without the harness's 3.315 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 81.513 ms without the harness's 19.025 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 75.641 ms without the harness's 3.786 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 72.636 ms without the harness's 17.186 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 85.617 ms without the harness's 3.999 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 81.714 ms without the harness's 3.394 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 75.236 ms without the harness's 4.128 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 101.065 ms without the harness's 4.328 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 85.304 ms without the harness's 3.344 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 94.494 ms without the harness's 4.407 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 67.480 ms without the harness's 4.706 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 81.017 ms without the harness's 4.060 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 68.036 ms without the harness's 14.561 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 90.814 ms without the harness's 5.052 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 95.604 ms without the harness's 5.380 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 96.250 ms without the harness's 3.923 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 75.538 ms without the harness's 17.697 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 86.061 ms without the harness's 4.050 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 84.338 ms without the harness's 13.265 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 74.846 ms without the harness's 3.623 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 94.878 ms without the harness's 5.190 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 92.081 ms without the harness's 3.950 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 98.895 ms without the harness's 5.464 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 96.452 ms without the harness's 3.270 ms  
queryFrames: local-metadata-1000: full; full 81, changes-only 0, not raised 0, skipped callbacks 0  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 47.686 ms without the harness's 2.313 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 49.215 ms without the harness's 1.745 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 38.074 ms without the harness's 2.118 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 53.320 ms without the harness's 1.952 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 43.728 ms without the harness's 1.860 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 49.532 ms without the harness's 1.893 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 43.175 ms without the harness's 1.680 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 40.414 ms without the harness's 2.830 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 39.986 ms without the harness's 2.125 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 45.662 ms without the harness's 1.632 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 38.273 ms without the harness's 2.254 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 53.615 ms without the harness's 1.767 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 46.460 ms without the harness's 1.775 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 36.602 ms without the harness's 2.162 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 48.753 ms without the harness's 2.120 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 54.608 ms without the harness's 2.084 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 53.446 ms without the harness's 2.686 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 45.149 ms without the harness's 1.658 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 32.928 ms without the harness's 2.065 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 42.357 ms without the harness's 1.554 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 46.281 ms without the harness's 1.856 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 39.473 ms without the harness's 1.576 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 33.049 ms without the harness's 1.782 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 47.917 ms without the harness's 1.450 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 49.632 ms without the harness's 1.804 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 40.551 ms without the harness's 2.011 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 35.576 ms without the harness's 2.050 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 50.265 ms without the harness's 1.434 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 42.672 ms without the harness's 1.453 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 49.154 ms without the harness's 1.440 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 32.227 ms without the harness's 1.942 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 46.074 ms without the harness's 1.439 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 42.340 ms without the harness's 1.775 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 51.602 ms without the harness's 1.274 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 32.033 ms without the harness's 1.822 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 46.436 ms without the harness's 1.588 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 52.837 ms without the harness's 3.702 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 46.783 ms without the harness's 1.589 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 32.364 ms without the harness's 1.841 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 51.085 ms without the harness's 1.471 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 44.355 ms without the harness's 2.014 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 51.688 ms without the harness's 1.373 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 39.560 ms without the harness's 2.473 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 51.180 ms without the harness's 2.223 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 44.432 ms without the harness's 1.955 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 57.236 ms without the harness's 2.382 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 46.720 ms without the harness's 2.206 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 38.379 ms without the harness's 10.260 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 38.170 ms without the harness's 2.138 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 33.477 ms without the harness's 2.349 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 49.837 ms without the harness's 1.712 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 48.520 ms without the harness's 2.016 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 52.483 ms without the harness's 1.738 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 46.404 ms without the harness's 1.810 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 34.255 ms without the harness's 9.508 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 39.506 ms without the harness's 2.053 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 38.759 ms without the harness's 2.231 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 51.069 ms without the harness's 2.104 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 43.443 ms without the harness's 2.322 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 55.809 ms without the harness's 1.675 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 32.327 ms without the harness's 13.013 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 32.536 ms without the harness's 2.409 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 47.907 ms without the harness's 1.614 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 41.362 ms without the harness's 1.680 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 39.319 ms without the harness's 15.956 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 31.974 ms without the harness's 1.838 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 40.123 ms without the harness's 1.441 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 46.954 ms without the harness's 1.488 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 31.213 ms without the harness's 12.843 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 32.736 ms without the harness's 1.742 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 44.915 ms without the harness's 1.444 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 48.688 ms without the harness's 1.715 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 38.733 ms without the harness's 15.391 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 30.353 ms without the harness's 1.851 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 42.700 ms without the harness's 1.431 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 46.540 ms without the harness's 1.983 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 33.715 ms without the harness's 11.561 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 34.485 ms without the harness's 1.707 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 42.625 ms without the harness's 1.507 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 43.241 ms without the harness's 1.866 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 38.920 ms without the harness's 15.157 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 31.251 ms without the harness's 1.868 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 40.783 ms without the harness's 1.455 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 46.911 ms without the harness's 1.840 ms  
queryFrames: churn-1000: full; full 85, changes-only 0, not raised 0, skipped callbacks 0  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 732471 bytes  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 1: events 1-1; callback-thread CPU 1.298 ms without the harness's 0.268 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 1: events 2-2; callback-thread CPU 1.323 ms without the harness's 0.288 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 1: events 3-3; callback-thread CPU 45.569 ms without the harness's 2.190 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 2: events 4-4; callback-thread CPU 1.204 ms without the harness's 0.121 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 2: events 5-5; callback-thread CPU 2.627 ms without the harness's 0.118 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 2: events 6-6; callback-thread CPU 51.668 ms without the harness's 1.768 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.435 ms without the harness's 0.065 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 3: events 8-8; callback-thread CPU 0.952 ms without the harness's 0.142 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 3: events 9-9; callback-thread CPU 53.861 ms without the harness's 1.739 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.693 ms without the harness's 0.087 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 4: events 11-11; callback-thread CPU 1.192 ms without the harness's 0.135 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 4: events 12-12; callback-thread CPU 33.031 ms without the harness's 1.755 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 5: events 13-13; callback-thread CPU 1.046 ms without the harness's 0.123 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 5: events 14-14; callback-thread CPU 1.364 ms without the harness's 0.126 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 5: events 15-15; callback-thread CPU 44.112 ms without the harness's 1.670 ms  
queryFrames: network-1000: full; full 6, changes-only 0, not raised 0, skipped callbacks 0  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 741471 bytes  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 44.624 ms without the harness's 1.919 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 51.813 ms without the harness's 2.761 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 35.853 ms without the harness's 2.424 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 33.850 ms without the harness's 1.568 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 44.462 ms without the harness's 3.031 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 34.124 ms without the harness's 9.760 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 32.384 ms without the harness's 1.661 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 42.129 ms without the harness's 1.637 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 41.533 ms without the harness's 1.913 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 27.389 ms without the harness's 1.360 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 49.505 ms without the harness's 2.451 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 43.974 ms without the harness's 1.287 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 34.337 ms without the harness's 1.882 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 47.087 ms without the harness's 3.107 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 49.406 ms without the harness's 1.474 ms  
queryFrames: network-metadata-1000: full; full 16, changes-only 0, not raised 0, skipped callbacks 0  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730487 bytes  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 43.467 ms without the harness's 1.611 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730507 bytes  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 47.368 ms without the harness's 2.171 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730527 bytes  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 38.612 ms without the harness's 2.361 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730547 bytes  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 47.394 ms without the harness's 1.908 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730561 bytes  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 50.137 ms without the harness's 1.407 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730575 bytes  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 47.314 ms without the harness's 1.375 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730589 bytes  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 33.969 ms without the harness's 2.234 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730607 bytes  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 57.734 ms without the harness's 2.048 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730623 bytes  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 51.440 ms without the harness's 1.320 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730643 bytes  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 48.222 ms without the harness's 1.349 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 731499 bytes  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 35.390 ms without the harness's 2.321 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 732359 bytes  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 43.981 ms without the harness's 1.822 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 733202 bytes  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 43.263 ms without the harness's 1.406 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 733994 bytes  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 52.863 ms without the harness's 1.321 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 734881 bytes  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 33.754 ms without the harness's 11.371 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 735693 bytes  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 35.163 ms without the harness's 2.263 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 736451 bytes  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 34.593 ms without the harness's 1.710 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 737361 bytes  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 50.409 ms without the harness's 1.631 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 738068 bytes  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 44.995 ms without the harness's 1.442 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 738970 bytes  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 48.772 ms without the harness's 2.128 ms  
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
| warmup | 10 | initial | 1 | 440 | 2.1 [2.1–2.1] | 2.0 [2.0–2.0] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 0.8 [0.6–2.1] | 0.8 [0.6–2.1] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 13 |
| query | 10 | initial | 1 | 440 | 0.7 [0.7–0.7] | 0.7 [0.7–0.7] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 0.6 [0.6–1.1] | 0.6 [0.6–1.1] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 10 |
| query | 10 | update | 16 | 440 | 1.6 [0.5–2.4] | 1.5 [0.5–2.3] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 15 |
| query | 100 | initial | 1 | 4400 | 6.6 [6.6–6.6] | 6.5 [6.5–6.5] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 6.1 [4.6–11.9] | 6.0 [4.5–11.8] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 86 |
| query | 100 | update | 16 | 4400 | 11.8 [4.7–15.1] | 11.6 [4.6–14.8] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 102 |
| query | 500 | initial | 1 | 22000 | 19.0 [19.0–19.0] | 18.7 [18.7–18.7] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 22.5 [18.1–25.1] | 20.9 [16.0–24.5] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 160 |
| query | 500 | update | 16 | 22000 | 24.8 [12.7–39.7] | 24.4 [12.5–39.0] | 0.0 [0.0–12.6] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 156 |
| query | 1000 | initial | 1 | 44000 | 30.6 [30.6–30.6] | 29.9 [29.9–29.9] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 37.2 [35.5–45.9] | 36.5 [34.5–44.9] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 232 |
| query | 1000 | update | 16 | 44000 | 44.8 [32.8–58.1] | 43.9 [32.5–51.5] | 9.0 [0.0–13.6] | 1 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 216 |
| document | 1 | initial | 1 | 44 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.2 [0.2–0.2] | 0.2 [0.2–0.2] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 10 |
| document | 1 | update | 45 | 44 | 0.5 [0.1–0.8] | 0.4 [0.1–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 15 |
| bulk | 1000 | initial | 1 | 44000 | 37.4 [37.4–37.4] | 36.9 [36.9–36.9] | 0.0 [0.0–0.0] | 0 | 3449 | 84.0 [84.0–84.0] | 3.0 [3.0–3.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 46.4 [30.7–66.2] | 45.9 [30.3–58.0] | 12.6 [0.0–20.5] | 1 | 3449 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 250 |
| bulk | 1000 | update-750 | 20 | 44000 | 51.9 [34.7–58.0] | 50.7 [34.1–56.8] | 10.9 [0.0–18.2] | 1 | 3449 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 282 |
| bulk | 1000 | update-1000 | 20 | 44000 | 50.8 [31.4–61.5] | 48.0 [31.0–56.4] | 11.3 [0.0–16.6] | 1 | 3449 | 84.0 [68.0–84.0] | 0.0 [-16.0–0.0] | 303 |
| local | 1000 | initial | 1 | 44000 | 41.8 [41.8–41.8] | 41.2 [41.2–41.2] | 0.0 [0.0–0.0] | 0 | 3449 | 89.0 [89.0–89.0] | 8.0 [8.0–8.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 46.3 [35.2–58.4] | 45.5 [34.5–56.0] | 3.6 [0.0–15.6] | 0 | 3449 | 91.0 [91.0–92.0] | 2.0 [2.0–3.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 44.6 [35.9–56.0] | 43.1 [35.2–54.5] | 4.0 [0.0–15.2] | 0 | 3449 | 91.0 [91.0–92.0] | 1.0 [1.0–2.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 45.0 [33.0–49.1] | 42.6 [32.5–48.3] | 0.0 [0.0–12.5] | 0 | 3449 | 91.0 [91.0–92.0] | 1.0 [1.0–2.0] |  |
| local | 1000 | write-750 | 10 | 44000 | 48.7 [37.0–60.4] | 47.6 [36.2–59.3] | 0.0 [0.0–14.5] | 0 | 3449 | 91.0 [91.0–92.0] | 1.0 [1.0–2.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 39.5 [39.5–39.5] | 38.8 [38.8–38.8] | 0.0 [0.0–0.0] | 0 | 3464 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 45.4 [21.6–50.9] | 43.2 [21.4–47.8] | 6.3 [0.0–16.4] | 0 | 3464 | 91.0 [91.0–91.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 34.0 [28.9–48.5] | 33.5 [28.5–48.0] | 3.2 [0.0–14.2] | 0 | 3464 | 90.0 [90.0–91.0] | 0.0 [0.0–1.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 41.1 [26.1–50.0] | 38.6 [25.6–49.1] | 6.6 [0.0–14.3] | 0 | 3464 | 91.0 [74.0–91.0] | 1.0 [-16.0–1.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 37.5 [23.5–49.0] | 36.9 [23.3–48.2] | 5.0 [0.0–15.4] | 0 | 3464 | 90.5 [90.0–91.0] | 0.5 [0.0–1.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 37.6 [31.4–54.2] | 37.0 [31.1–52.3] | 3.7 [0.0–17.4] | 0 | 3464 | 91.0 [74.0–91.0] | 1.0 [-16.0–1.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 44.4 [28.1–50.4] | 42.3 [27.8–48.3] | 11.6 [0.0–16.6] | 1 | 3464 | 90.0 [90.0–91.0] | 0.0 [0.0–1.0] |  |
| local-metadata | 1000 | write-750 | 10 | 44000 | 45.2 [37.5–61.2] | 44.0 [36.9–60.1] | 5.0 [0.0–18.4] | 0 | 3464 | 91.0 [74.0–91.0] | 1.0 [-16.0–1.0] |  |
| local-metadata | 1000 | ack-750 | 10 | 44000 | 44.7 [29.4–61.7] | 43.9 [29.0–55.6] | 9.6 [0.0–20.8] | 1 | 3464 | 90.0 [90.0–91.0] | 0.0 [0.0–1.0] |  |
| churn | 1000 | initial | 1 | 44000 | 47.6 [47.6–47.6] | 46.2 [46.2–46.2] | 0.0 [0.0–0.0] | 0 | 3449 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| churn | 1000 | churn | 36 | 44000 | 45.7 [33.4–57.8] | 44.4 [32.9–56.6] | 9.6 [0.0–17.8] | 1 | 3449 | 90.0 [73.0–90.0] | 0.0 [-17.0–0.0] |  |
| churn | 1000 | trickle | 48 | 44000 | 42.4 [29.8–55.2] | 41.8 [29.4–51.0] | 9.1 [0.0–22.0] | 1 | 3449 | 90.0 [73.0–90.0] | 0.0 [-17.0–0.0] |  |
| network | 1000 | initial | 1 | 44000 | 48.0 [48.0–48.0] | 47.0 [47.0–47.0] | 0.0 [0.0–0.0] | 0 | 3456 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| network | 1000 | update | 5 | 44000 | 45.4 [32.8–53.0] | 44.5 [32.2–52.2] | 0.0 [0.0–14.4] | 0 | 3456 | 92.0 [90.0–92.0] | 2.0 [0.0–2.0] | 222 |
| network-metadata | 1000 | initial | 1 | 44000 | 46.0 [46.0–46.0] | 45.0 [45.0–45.0] | 0.0 [0.0–0.0] | 0 | 3472 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 34.0 [26.5–44.7] | 33.4 [26.1–43.6] | 0.0 [0.0–0.0] | 0 | 3472 | 92.0 [92.0–92.0] | 2.0 [2.0–2.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 48.2 [41.9–56.8] | 46.4 [41.4–50.3] | 13.9 [8.3–20.2] | 1 | 3472 | 90.0 [90.0–90.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 41.8 [33.7–49.5] | 41.0 [33.1–48.6] | 8.3 [0.0–12.0] | 1 | 3472 | 90.0 [90.0–90.0] | 0.0 [0.0–0.0] | 288 |
| limit | 1000 | initial | 1 | 44000 | 46.9 [46.9–46.9] | 45.5 [45.5–45.5] | 0.0 [0.0–0.0] | 0 | 3449 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 47.3 [33.7–64.7] | 46.6 [33.2–56.2] | 12.5 [0.0–23.9] | 1 | 3449 | 90.0 [73.0–90.0] | 0.0 [-17.0–0.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 43.9 [33.8–52.9] | 43.1 [33.2–52.1] | 11.3 [0.0–19.6] | 1 | 3461 | 90.0 [73.0–90.0] | 0.0 [-17.0–0.0] |  |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.12 | 1.02 | 1.64 | 0.46 | 2.11 |
| warmup | 10 | update, after a settle | 7.1 | 0.55 | 0.54 | 0.60 | 0.23 | 0.81 |
| query | 10 | initial | 7.0 | 0.34 | 0.34 | 0.52 | 0.15 | 0.68 |
| query | 10 | update, after a settle | 7.0 | 0.43 | 0.39 | 0.48 | 0.16 | 0.64 |
| query | 10 | update | 7.0 | 1.04 | 0.99 | 1.15 | 0.42 | 1.56 |
| query | 100 | initial | 70.8 | 4.44 | 4.39 | 4.87 | 1.76 | 6.63 |
| query | 100 | update, after a settle | 70.8 | 4.08 | 4.00 | 4.26 | 1.92 | 6.14 |
| query | 100 | update | 70.8 | 8.47 | 8.37 | 8.68 | 3.21 | 11.80 |
| query | 500 | initial | 355.9 | 13.63 | 13.36 | 14.46 | 4.52 | 18.98 |
| query | 500 | update, after a settle | 355.9 | 15.44 | 14.74 | 15.64 | 6.74 | 22.51 |
| query | 500 | update | 355.9 | 15.89 | 15.61 | 16.14 | 7.24 | 24.81 |
| query | 1000 | initial | 713.4 | 23.38 | 22.74 | 23.92 | 6.64 | 30.56 |
| query | 1000 | update, after a settle | 713.4 | 26.69 | 26.25 | 27.20 | 10.12 | 37.21 |
| query | 1000 | update | 713.4 | 27.64 | 27.08 | 27.92 | 16.66 | 44.83 |
| document | 1 | initial | 0.7 | 0.10 | 0.09 | 0.26 | 0.06 | 0.32 |
| document | 1 | update, after a settle | 0.7 | 0.11 | 0.10 | 0.15 | 0.08 | 0.22 |
| document | 1 | update | 0.7 | 0.24 | 0.23 | 0.31 | 0.14 | 0.45 |
| bulk | 1000 | initial | 712.4 | 23.72 | 23.41 | 24.90 | 12.48 | 37.38 |
| bulk | 1000 | update-250 | 712.4 | 27.68 | 27.30 | 28.02 | 20.93 | 46.41 |
| bulk | 1000 | update-750 | 712.4 | 34.04 | 33.18 | 34.34 | 19.03 | 51.90 |
| bulk | 1000 | update-1000 | 712.4 | 31.30 | 30.50 | 31.65 | 19.87 | 50.81 |
| local | 1000 | initial | 713.4 | 30.94 | 30.40 | 31.91 | 9.84 | 41.76 |
| local | 1000 | write-1 | 713.4 | 31.58 | 30.36 | 31.77 | 12.59 | 46.30 |
| local | 1000 | write-50 | 713.4 | 31.01 | 29.67 | 31.30 | 13.69 | 44.61 |
| local | 1000 | write-250 | 713.4 | 27.43 | 27.19 | 27.66 | 9.63 | 44.99 |
| local | 1000 | write-750 | 713.4 | 37.30 | 36.42 | 37.59 | 9.34 | 48.74 |
| local-metadata | 1000 | initial | 722.1 | 27.53 | 26.97 | 28.74 | 10.78 | 39.52 |
| local-metadata | 1000 | write-1 | 722.1 | 23.41 | 22.85 | 23.57 | 16.43 | 45.38 |
| local-metadata | 1000 | ack-1 | 722.1 | 23.32 | 22.93 | 23.54 | 11.19 | 34.02 |
| local-metadata | 1000 | write-50 | 722.1 | 23.90 | 23.43 | 24.23 | 15.92 | 41.14 |
| local-metadata | 1000 | ack-50 | 722.1 | 23.89 | 23.54 | 24.15 | 13.35 | 37.45 |
| local-metadata | 1000 | write-250 | 722.1 | 26.15 | 25.78 | 26.42 | 11.23 | 37.55 |
| local-metadata | 1000 | ack-250 | 722.1 | 23.26 | 22.92 | 23.47 | 19.92 | 44.38 |
| local-metadata | 1000 | write-750 | 722.1 | 30.86 | 30.28 | 31.09 | 13.74 | 45.18 |
| local-metadata | 1000 | ack-750 | 722.1 | 25.74 | 25.21 | 25.99 | 17.85 | 44.66 |
| churn | 1000 | initial | 713.4 | 37.19 | 35.96 | 38.15 | 9.46 | 47.61 |
| churn | 1000 | churn | 713.4 | 29.72 | 29.02 | 29.98 | 16.43 | 45.70 |
| churn | 1000 | trickle | 713.4 | 23.35 | 23.03 | 23.55 | 18.61 | 42.44 |
| network | 1000 | initial | 715.3 | 36.77 | 36.05 | 37.91 | 10.07 | 47.98 |
| network | 1000 | update | 715.3 | 30.96 | 30.35 | 31.20 | 10.42 | 45.40 |
| network-metadata | 1000 | initial | 724.1 | 36.26 | 35.44 | 37.11 | 8.90 | 46.02 |
| network-metadata | 1000 | offline | 724.1 | 26.65 | 24.50 | 26.89 | 7.59 | 34.05 |
| network-metadata | 1000 | online | 724.1 | 23.36 | 23.08 | 23.57 | 21.61 | 48.25 |
| network-metadata | 1000 | update | 724.1 | 22.80 | 22.36 | 22.99 | 17.26 | 41.80 |
| limit | 1000 | initial | 713.4 | 36.88 | 35.61 | 37.73 | 9.17 | 46.91 |
| limit | 1000 | enter-1 | 713.4 | 26.02 | 25.65 | 26.23 | 20.95 | 47.30 |
| limit | 1000 | enter-50 | 718.1 | 24.38 | 24.00 | 24.68 | 19.36 | 43.92 |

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
| warmup | 10 | before-listen | 635 | 121 | 549 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 639 | 121 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 639 | 121 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 639 | 121 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 639 | 121 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-remove | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | before-listen | 636 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial-unsettled | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-5 | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-10 | 639 | 120 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-15 | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 100 | after-update-20 | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 100 | after-remove | 631 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | before-listen | 631 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial-unsettled | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-5 | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-10 | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-15 | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-20 | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-remove | 631 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | before-listen | 631 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial-unsettled | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-5 | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-10 | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-15 | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-20 | 634 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 631 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 631 | 120 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 635 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 635 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 635 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 635 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 635 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 635 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 632 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | before-listen | 626 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial-unsettled | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-initial | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-5 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-10 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-15 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-20 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-25 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-30 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-35 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-40 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-45 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-50 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-55 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-update-60 | 629 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| bulk | 1000 | after-remove | 626 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | before-listen | 626 | 123 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-initial-unsettled | 634 | 125 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-initial | 634 | 125 | 553 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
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
| network | 1000 | after-step-15 | 635 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-remove | 631 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | before-listen | 630 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-initial-unsettled | 635 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-initial | 635 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-step-15 | 635 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-remove | 631 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | before-listen | 630 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-initial-unsettled | 635 | 104 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-initial | 635 | 104 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-step-10 | 635 | 104 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-step-20 | 635 | 104 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-remove | 631 | 104 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
