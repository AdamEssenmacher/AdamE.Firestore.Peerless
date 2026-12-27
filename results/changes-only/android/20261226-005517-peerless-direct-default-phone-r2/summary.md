# peerless-direct summary

mode: peerless-direct  
launchId: d489c5d91dc54c41a681c2c1deea2cd3  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 42.660 ms without the harness's 2.162 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 50.183 ms without the harness's 1.999 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 50.878 ms without the harness's 2.905 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 37.378 ms without the harness's 1.739 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 40.940 ms without the harness's 1.635 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 46.931 ms without the harness's 3.302 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 48.521 ms without the harness's 1.654 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 43.163 ms without the harness's 1.684 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 34.712 ms without the harness's 2.033 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 55.925 ms without the harness's 3.371 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 39.704 ms without the harness's 1.547 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 55.261 ms without the harness's 2.026 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 53.594 ms without the harness's 1.502 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 39.693 ms without the harness's 1.733 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 33.638 ms without the harness's 1.903 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 48.792 ms without the harness's 2.506 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 52.851 ms without the harness's 5.633 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 36.908 ms without the harness's 1.894 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 40.942 ms without the harness's 1.945 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 51.477 ms without the harness's 2.605 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 37.880 ms without the harness's 2.688 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 49.908 ms without the harness's 3.668 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 54.706 ms without the harness's 2.192 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 39.861 ms without the harness's 17.282 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 44.714 ms without the harness's 2.044 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 38.945 ms without the harness's 2.640 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 60.672 ms without the harness's 3.656 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 55.280 ms without the harness's 2.700 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 42.317 ms without the harness's 18.286 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 38.994 ms without the harness's 1.969 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 61.204 ms without the harness's 3.872 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 46.136 ms without the harness's 2.311 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 56.800 ms without the harness's 2.799 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 61.701 ms without the harness's 1.916 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 55.076 ms without the harness's 2.234 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 55.174 ms without the harness's 1.814 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 47.418 ms without the harness's 15.301 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 42.082 ms without the harness's 1.900 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 50.292 ms without the harness's 2.468 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 44.657 ms without the harness's 1.960 ms  
queryFrames: local-1000: full; full 41, changes-only 0, not raised 0, skipped callbacks 0  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 91.823 ms without the harness's 4.155 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 77.935 ms without the harness's 3.281 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 74.912 ms without the harness's 4.101 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 74.396 ms without the harness's 3.936 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 76.456 ms without the harness's 4.197 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 84.152 ms without the harness's 4.070 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 76.766 ms without the harness's 3.309 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 79.531 ms without the harness's 4.757 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 73.295 ms without the harness's 3.937 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 78.780 ms without the harness's 4.569 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 83.446 ms without the harness's 3.746 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 76.372 ms without the harness's 3.256 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 71.878 ms without the harness's 3.604 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 84.714 ms without the harness's 3.609 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 77.697 ms without the harness's 3.799 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 76.319 ms without the harness's 4.047 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 86.500 ms without the harness's 5.776 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 83.707 ms without the harness's 18.788 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 70.926 ms without the harness's 4.139 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 78.339 ms without the harness's 19.757 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 78.104 ms without the harness's 7.367 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 76.747 ms without the harness's 2.882 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 72.076 ms without the harness's 4.688 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 102.143 ms without the harness's 3.962 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 84.475 ms without the harness's 3.369 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 99.986 ms without the harness's 5.309 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 73.740 ms without the harness's 4.239 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 96.122 ms without the harness's 5.394 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 68.747 ms without the harness's 14.503 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 92.889 ms without the harness's 5.141 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 93.433 ms without the harness's 5.263 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 103.377 ms without the harness's 3.747 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 80.370 ms without the harness's 16.715 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 85.642 ms without the harness's 4.437 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 87.902 ms without the harness's 16.617 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 75.718 ms without the harness's 3.962 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 98.623 ms without the harness's 6.768 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 89.077 ms without the harness's 3.794 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 103.918 ms without the harness's 5.605 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 99.421 ms without the harness's 4.228 ms  
queryFrames: local-metadata-1000: full; full 81, changes-only 0, not raised 0, skipped callbacks 0  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 49.277 ms without the harness's 2.779 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 31.593 ms without the harness's 1.158 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 33.061 ms without the harness's 2.281 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 50.417 ms without the harness's 2.014 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 45.641 ms without the harness's 1.735 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 55.184 ms without the harness's 1.943 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 33.767 ms without the harness's 11.961 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 36.672 ms without the harness's 2.659 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 37.072 ms without the harness's 1.859 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 44.969 ms without the harness's 1.919 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 37.684 ms without the harness's 2.063 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 47.789 ms without the harness's 1.721 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 50.537 ms without the harness's 1.864 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 49.672 ms without the harness's 1.790 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 34.779 ms without the harness's 14.482 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 35.747 ms without the harness's 2.369 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 37.575 ms without the harness's 2.222 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 49.666 ms without the harness's 2.111 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 48.257 ms without the harness's 2.063 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 54.049 ms without the harness's 1.316 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 30.260 ms without the harness's 1.952 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 27.881 ms without the harness's 1.120 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 46.897 ms without the harness's 1.964 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 46.575 ms without the harness's 1.404 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 33.438 ms without the harness's 2.240 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 32.332 ms without the harness's 1.737 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 42.633 ms without the harness's 1.409 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 46.503 ms without the harness's 1.400 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 31.852 ms without the harness's 1.767 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 32.035 ms without the harness's 1.801 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 41.526 ms without the harness's 1.492 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 49.733 ms without the harness's 1.389 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 29.781 ms without the harness's 1.779 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 34.458 ms without the harness's 1.770 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 39.646 ms without the harness's 1.683 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 46.434 ms without the harness's 1.377 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 31.688 ms without the harness's 1.947 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 36.697 ms without the harness's 1.766 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 44.055 ms without the harness's 2.090 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 55.058 ms without the harness's 1.413 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 32.787 ms without the harness's 1.976 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 33.237 ms without the harness's 1.730 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 46.453 ms without the harness's 2.426 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 52.026 ms without the harness's 2.643 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 45.364 ms without the harness's 2.083 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 57.366 ms without the harness's 1.663 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 48.204 ms without the harness's 2.424 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 44.811 ms without the harness's 19.983 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 40.916 ms without the harness's 2.047 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 42.056 ms without the harness's 2.105 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 37.823 ms without the harness's 2.011 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 56.342 ms without the harness's 1.643 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 45.444 ms without the harness's 1.736 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 36.796 ms without the harness's 2.343 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 47.681 ms without the harness's 2.024 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 49.999 ms without the harness's 1.929 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 53.213 ms without the harness's 1.574 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 52.571 ms without the harness's 1.687 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 38.120 ms without the harness's 2.403 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 36.640 ms without the harness's 2.135 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 43.892 ms without the harness's 1.504 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 45.962 ms without the harness's 1.809 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 36.891 ms without the harness's 14.599 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 32.676 ms without the harness's 1.764 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 40.476 ms without the harness's 1.489 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 42.997 ms without the harness's 1.894 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 35.853 ms without the harness's 13.937 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 34.376 ms without the harness's 1.798 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 45.159 ms without the harness's 1.514 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 44.368 ms without the harness's 2.110 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 36.331 ms without the harness's 14.172 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 31.725 ms without the harness's 1.782 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 43.348 ms without the harness's 1.383 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 40.871 ms without the harness's 1.755 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 37.413 ms without the harness's 13.925 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 33.941 ms without the harness's 1.654 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 41.561 ms without the harness's 1.564 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 44.534 ms without the harness's 1.843 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 33.405 ms without the harness's 11.550 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 32.744 ms without the harness's 1.820 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 41.215 ms without the harness's 1.614 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 41.991 ms without the harness's 1.892 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 35.316 ms without the harness's 13.290 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 30.644 ms without the harness's 1.516 ms  
queryFrames: churn-1000: full; full 85, changes-only 0, not raised 0, skipped callbacks 0  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 732471 bytes  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 1: events 1-1; callback-thread CPU 2.705 ms without the harness's 0.191 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 1: events 2-2; callback-thread CPU 1.539 ms without the harness's 0.324 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 1: events 3-3; callback-thread CPU 40.947 ms without the harness's 2.074 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 2: events 4-4; callback-thread CPU 0.586 ms without the harness's 0.069 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 2: events 5-5; callback-thread CPU 1.165 ms without the harness's 0.111 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 2: events 6-6; callback-thread CPU 54.618 ms without the harness's 1.913 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.500 ms without the harness's 0.096 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 3: events 8-8; callback-thread CPU 1.842 ms without the harness's 0.139 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 3: events 9-9; callback-thread CPU 62.195 ms without the harness's 2.927 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.869 ms without the harness's 0.113 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 4: events 11-11; callback-thread CPU 3.272 ms without the harness's 0.158 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 4: events 12-12; callback-thread CPU 31.068 ms without the harness's 1.575 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 5: events 13-13; callback-thread CPU 1.701 ms without the harness's 0.078 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 5: events 14-14; callback-thread CPU 2.041 ms without the harness's 0.161 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 5: events 15-15; callback-thread CPU 33.668 ms without the harness's 1.758 ms  
queryFrames: network-1000: full; full 6, changes-only 0, not raised 0, skipped callbacks 0  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 741471 bytes  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 41.019 ms without the harness's 1.893 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 50.919 ms without the harness's 2.677 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 36.158 ms without the harness's 2.257 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 34.902 ms without the harness's 1.638 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 44.441 ms without the harness's 3.250 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 36.361 ms without the harness's 8.282 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 31.134 ms without the harness's 1.758 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 41.486 ms without the harness's 1.605 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 45.196 ms without the harness's 2.415 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 27.891 ms without the harness's 1.573 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 27.329 ms without the harness's 1.818 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 46.642 ms without the harness's 1.465 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 34.861 ms without the harness's 2.234 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 40.951 ms without the harness's 1.526 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 43.984 ms without the harness's 1.562 ms  
queryFrames: network-metadata-1000: full; full 16, changes-only 0, not raised 0, skipped callbacks 0  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730487 bytes  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 40.499 ms without the harness's 1.633 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730507 bytes  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 44.379 ms without the harness's 2.220 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730527 bytes  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 38.207 ms without the harness's 2.529 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730547 bytes  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 51.932 ms without the harness's 1.705 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730561 bytes  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 51.200 ms without the harness's 1.345 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730575 bytes  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 44.596 ms without the harness's 1.427 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730589 bytes  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 32.984 ms without the harness's 2.100 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730607 bytes  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 48.765 ms without the harness's 3.028 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730623 bytes  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 41.308 ms without the harness's 1.435 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730643 bytes  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 46.622 ms without the harness's 1.436 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 731499 bytes  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 32.743 ms without the harness's 2.353 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 732359 bytes  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 45.378 ms without the harness's 1.853 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 733202 bytes  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 46.167 ms without the harness's 1.427 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 733994 bytes  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 52.186 ms without the harness's 1.417 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 734881 bytes  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 34.403 ms without the harness's 12.053 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 735693 bytes  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 40.698 ms without the harness's 2.166 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 736451 bytes  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 32.143 ms without the harness's 1.579 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 737361 bytes  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 40.031 ms without the harness's 1.518 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 738068 bytes  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 41.949 ms without the harness's 1.488 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 738970 bytes  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 50.658 ms without the harness's 2.129 ms  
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
| warmup | 10 | initial | 1 | 440 | 2.2 [2.2–2.2] | 2.1 [2.1–2.1] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.9 [0.6–2.1] | 1.9 [0.6–2.1] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 54 |
| query | 10 | initial | 1 | 440 | 0.7 [0.7–0.7] | 0.7 [0.7–0.7] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.5 [0.6–2.0] | 1.5 [0.6–2.0] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 36 |
| query | 10 | update | 16 | 440 | 1.6 [1.2–2.8] | 1.5 [1.1–2.8] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 52 |
| query | 100 | initial | 1 | 4400 | 11.5 [11.5–11.5] | 11.2 [11.2–11.2] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 5.9 [4.7–6.3] | 5.8 [4.6–6.2] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 75 |
| query | 100 | update | 16 | 4400 | 11.7 [5.4–17.1] | 11.4 [5.4–16.7] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 89 |
| query | 500 | initial | 1 | 22000 | 24.2 [24.2–24.2] | 23.7 [23.7–23.7] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 28.1 [18.3–35.3] | 27.4 [17.8–34.4] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 213 |
| query | 500 | update | 16 | 22000 | 28.7 [13.7–38.5] | 28.1 [13.5–37.9] | 0.0 [0.0–11.4] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 178 |
| query | 1000 | initial | 1 | 44000 | 66.8 [66.8–66.8] | 65.2 [65.2–65.2] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 40.7 [38.2–45.5] | 38.1 [33.1–44.9] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 256 |
| query | 1000 | update | 16 | 44000 | 42.4 [36.9–55.6] | 41.7 [36.4–54.6] | 8.9 [0.0–16.3] | 1 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 234 |
| document | 1 | initial | 1 | 44 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.2 [0.2–0.4] | 0.2 [0.2–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 16 |
| document | 1 | update | 45 | 44 | 0.5 [0.1–0.9] | 0.4 [0.1–0.6] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 16 |
| bulk | 1000 | initial | 1 | 44000 | 50.0 [50.0–50.0] | 49.2 [49.2–49.2] | 0.0 [0.0–0.0] | 0 | 3449 | 84.0 [84.0–84.0] | 3.0 [3.0–3.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 47.6 [29.2–55.1] | 46.9 [28.9–53.9] | 12.4 [0.0–19.6] | 1 | 3449 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 240 |
| bulk | 1000 | update-750 | 20 | 44000 | 51.9 [29.1–57.9] | 50.9 [28.7–56.5] | 10.8 [0.0–18.1] | 1 | 3449 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 275 |
| bulk | 1000 | update-1000 | 20 | 44000 | 50.7 [41.1–58.8] | 48.5 [40.1–57.6] | 11.7 [0.0–16.9] | 1 | 3449 | 84.0 [68.0–84.0] | 0.0 [-16.0–0.0] | 310 |
| local | 1000 | initial | 1 | 44000 | 39.6 [39.6–39.6] | 38.8 [38.8–38.8] | 0.0 [0.0–0.0] | 0 | 3449 | 89.0 [89.0–89.0] | 8.0 [8.0–8.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 44.6 [31.1–54.1] | 43.4 [30.6–52.9] | 4.6 [0.0–14.8] | 0 | 3449 | 91.5 [91.0–92.0] | 2.5 [2.0–3.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 43.2 [31.8–54.5] | 42.2 [31.3–53.7] | 4.1 [0.0–14.6] | 0 | 3449 | 91.0 [91.0–92.0] | 1.0 [1.0–2.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 42.0 [36.7–63.0] | 41.0 [36.0–59.6] | 0.0 [0.0–13.1] | 0 | 3449 | 91.0 [91.0–92.0] | 1.0 [1.0–2.0] |  |
| local | 1000 | write-750 | 10 | 44000 | 49.5 [39.6–58.9] | 48.0 [38.7–57.5] | 0.0 [0.0–14.7] | 0 | 3449 | 91.0 [91.0–92.0] | 1.0 [1.0–2.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 41.1 [41.1–41.1] | 36.4 [36.4–36.4] | 0.0 [0.0–0.0] | 0 | 3464 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 43.4 [30.2–55.4] | 42.7 [29.6–51.8] | 6.4 [0.0–17.8] | 0 | 3464 | 91.0 [91.0–91.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 35.9 [26.5–49.7] | 35.2 [26.3–48.8] | 3.9 [0.0–15.3] | 0 | 3464 | 90.0 [90.0–91.0] | 0.0 [0.0–1.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 41.7 [28.8–53.8] | 40.8 [28.4–51.7] | 6.8 [0.0–18.0] | 0 | 3464 | 91.0 [74.0–91.0] | 1.0 [-16.0–1.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 35.1 [24.2–45.9] | 34.6 [23.5–45.6] | 4.0 [0.0–13.7] | 0 | 3464 | 90.5 [90.0–91.0] | 0.5 [0.0–1.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 39.8 [28.8–57.3] | 39.3 [28.6–52.9] | 4.5 [0.0–18.6] | 0 | 3464 | 91.0 [74.0–91.0] | 1.0 [-16.0–1.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 46.6 [29.3–51.3] | 45.9 [29.1–49.8] | 12.3 [0.0–21.8] | 1 | 3464 | 90.0 [90.0–91.0] | 0.0 [0.0–1.0] |  |
| local-metadata | 1000 | write-750 | 10 | 44000 | 47.1 [37.9–56.3] | 44.9 [37.1–55.0] | 4.3 [0.0–17.9] | 0 | 3464 | 91.0 [74.0–91.0] | 1.0 [-16.0–1.0] |  |
| local-metadata | 1000 | ack-750 | 10 | 44000 | 46.2 [31.4–67.0] | 45.0 [30.7–62.8] | 9.7 [0.0–15.0] | 1 | 3464 | 90.0 [90.0–91.0] | 0.0 [0.0–1.0] |  |
| churn | 1000 | initial | 1 | 44000 | 35.3 [35.3–35.3] | 34.9 [34.9–34.9] | 0.0 [0.0–0.0] | 0 | 3449 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| churn | 1000 | churn | 36 | 44000 | 45.3 [30.9–56.9] | 44.5 [30.4–55.9] | 6.3 [0.0–17.0] | 1 | 3449 | 90.0 [73.0–90.0] | 0.0 [-17.0–0.0] |  |
| churn | 1000 | trickle | 48 | 44000 | 37.8 [25.8–54.0] | 37.3 [25.7–53.1] | 7.6 [0.0–21.2] | 1 | 3449 | 90.0 [73.0–90.0] | 0.0 [-17.0–0.0] |  |
| network | 1000 | initial | 1 | 44000 | 47.9 [47.9–47.9] | 47.0 [47.0–47.0] | 0.0 [0.0–0.0] | 0 | 3456 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| network | 1000 | update | 5 | 44000 | 40.7 [29.5–59.7] | 40.1 [29.3–58.6] | 0.0 [0.0–14.1] | 0 | 3456 | 92.0 [90.0–92.0] | 2.0 [0.0–2.0] | 276 |
| network-metadata | 1000 | initial | 1 | 44000 | 40.0 [40.0–40.0] | 39.4 [39.4–39.4] | 0.0 [0.0–0.0] | 0 | 3472 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 34.9 [27.7–37.2] | 34.0 [27.3–36.8] | 0.0 [0.0–0.0] | 0 | 3472 | 92.0 [92.0–92.0] | 2.0 [2.0–2.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 44.1 [23.9–50.1] | 40.9 [23.8–49.2] | 11.7 [7.4–14.6] | 1 | 3472 | 90.0 [90.0–90.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 44.1 [36.1–44.9] | 43.5 [35.4–44.1] | 9.6 [0.0–12.7] | 1 | 3472 | 90.0 [90.0–90.0] | 0.0 [0.0–0.0] | 247 |
| limit | 1000 | initial | 1 | 44000 | 45.6 [45.6–45.6] | 38.7 [38.7–38.7] | 0.0 [0.0–0.0] | 0 | 3449 | 90.0 [90.0–90.0] | 5.0 [5.0–5.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 44.4 [33.0–53.9] | 43.8 [32.6–51.1] | 12.2 [0.0–18.7] | 1 | 3449 | 90.0 [73.0–90.0] | 0.0 [-17.0–0.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 41.3 [30.0–52.3] | 40.7 [29.7–51.5] | 12.6 [0.0–20.0] | 1 | 3461 | 90.0 [87.0–90.0] | 0.0 [-3.0–0.0] |  |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 0.98 | 0.92 | 1.66 | 0.58 | 2.24 |
| warmup | 10 | update, after a settle | 7.1 | 1.26 | 1.21 | 1.42 | 0.50 | 1.92 |
| query | 10 | initial | 7.0 | 0.35 | 0.34 | 0.52 | 0.15 | 0.67 |
| query | 10 | update, after a settle | 7.0 | 0.97 | 0.96 | 1.09 | 0.40 | 1.51 |
| query | 10 | update | 7.0 | 1.01 | 0.98 | 1.09 | 0.45 | 1.58 |
| query | 100 | initial | 70.8 | 9.26 | 9.03 | 10.05 | 1.48 | 11.53 |
| query | 100 | update, after a settle | 70.8 | 3.50 | 3.36 | 3.66 | 1.83 | 5.94 |
| query | 100 | update | 70.8 | 8.28 | 8.11 | 8.48 | 3.09 | 11.66 |
| query | 500 | initial | 355.9 | 15.52 | 15.18 | 16.50 | 7.70 | 24.20 |
| query | 500 | update, after a settle | 355.9 | 20.71 | 20.25 | 20.90 | 7.22 | 28.05 |
| query | 500 | update | 355.9 | 18.08 | 17.80 | 18.27 | 8.27 | 28.71 |
| query | 1000 | initial | 713.4 | 44.38 | 43.27 | 45.94 | 20.82 | 66.75 |
| query | 1000 | update, after a settle | 713.4 | 28.99 | 26.76 | 29.52 | 11.16 | 40.68 |
| query | 1000 | update | 713.4 | 27.47 | 26.47 | 27.74 | 16.98 | 42.39 |
| document | 1 | initial | 0.7 | 0.11 | 0.10 | 0.26 | 0.06 | 0.32 |
| document | 1 | update, after a settle | 0.7 | 0.10 | 0.10 | 0.15 | 0.08 | 0.23 |
| document | 1 | update | 0.7 | 0.24 | 0.24 | 0.31 | 0.14 | 0.46 |
| bulk | 1000 | initial | 712.4 | 39.42 | 38.83 | 40.38 | 9.62 | 49.99 |
| bulk | 1000 | update-250 | 712.4 | 26.26 | 25.87 | 26.51 | 21.06 | 47.61 |
| bulk | 1000 | update-750 | 712.4 | 33.19 | 32.47 | 33.50 | 18.79 | 51.94 |
| bulk | 1000 | update-1000 | 712.4 | 31.56 | 30.78 | 31.89 | 20.70 | 50.72 |
| local | 1000 | initial | 713.4 | 30.14 | 29.55 | 31.01 | 8.58 | 39.59 |
| local | 1000 | write-1 | 713.4 | 28.83 | 27.85 | 29.04 | 14.46 | 44.59 |
| local | 1000 | write-50 | 713.4 | 29.70 | 29.04 | 29.98 | 12.57 | 43.23 |
| local | 1000 | write-250 | 713.4 | 32.16 | 31.42 | 32.40 | 10.67 | 42.03 |
| local | 1000 | write-750 | 713.4 | 37.02 | 36.23 | 37.31 | 11.95 | 49.49 |
| local-metadata | 1000 | initial | 722.1 | 27.22 | 23.76 | 28.64 | 12.41 | 41.05 |
| local-metadata | 1000 | write-1 | 722.1 | 24.46 | 23.99 | 24.65 | 17.11 | 43.35 |
| local-metadata | 1000 | ack-1 | 722.1 | 22.93 | 22.68 | 23.11 | 12.27 | 35.85 |
| local-metadata | 1000 | write-50 | 722.1 | 25.70 | 25.16 | 25.97 | 16.78 | 41.69 |
| local-metadata | 1000 | ack-50 | 722.1 | 21.57 | 21.34 | 21.75 | 12.73 | 35.10 |
| local-metadata | 1000 | write-250 | 722.1 | 26.54 | 25.60 | 26.78 | 11.78 | 39.80 |
| local-metadata | 1000 | ack-250 | 722.1 | 23.15 | 22.71 | 23.39 | 21.20 | 46.64 |
| local-metadata | 1000 | write-750 | 722.1 | 32.17 | 31.47 | 32.43 | 12.48 | 47.08 |
| local-metadata | 1000 | ack-750 | 722.1 | 27.85 | 27.07 | 28.07 | 17.77 | 46.19 |
| churn | 1000 | initial | 713.4 | 24.43 | 24.09 | 25.29 | 10.05 | 35.34 |
| churn | 1000 | churn | 713.4 | 30.16 | 29.08 | 30.41 | 12.30 | 45.33 |
| churn | 1000 | trickle | 713.4 | 23.41 | 23.12 | 23.64 | 14.44 | 37.76 |
| network | 1000 | initial | 715.3 | 37.37 | 36.65 | 38.38 | 9.53 | 47.91 |
| network | 1000 | update | 715.3 | 30.60 | 30.10 | 30.84 | 9.81 | 40.66 |
| network-metadata | 1000 | initial | 724.1 | 27.35 | 26.96 | 28.49 | 11.46 | 39.95 |
| network-metadata | 1000 | offline | 724.1 | 24.22 | 23.65 | 24.46 | 9.59 | 34.90 |
| network-metadata | 1000 | online | 724.1 | 20.90 | 20.69 | 21.10 | 22.04 | 44.12 |
| network-metadata | 1000 | update | 724.1 | 24.20 | 23.74 | 24.46 | 17.06 | 44.11 |
| limit | 1000 | initial | 713.4 | 31.40 | 27.40 | 32.90 | 12.72 | 45.62 |
| limit | 1000 | enter-1 | 713.4 | 23.31 | 22.96 | 23.52 | 21.06 | 44.44 |
| limit | 1000 | enter-50 | 718.1 | 21.89 | 21.65 | 22.08 | 21.22 | 41.33 |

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
| warmup | 10 | before-listen | 635 | 116 | 549 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-remove | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | before-listen | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial-unsettled | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-5 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-10 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-15 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-20 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-remove | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | before-listen | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial-unsettled | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-initial | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 500 | after-update-5 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-10 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-15 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-20 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-remove | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | before-listen | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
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
| local | 1000 | after-step-80 | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local | 1000 | after-remove | 631 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | before-listen | 630 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-initial-unsettled | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-initial | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-20 | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-40 | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-60 | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-step-80 | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| local-metadata | 1000 | after-remove | 631 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | before-listen | 630 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-initial-unsettled | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-initial | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-step-42 | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-step-84 | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| churn | 1000 | after-remove | 631 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | before-listen | 630 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-initial-unsettled | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-initial | 635 | 93 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-step-15 | 635 | 102 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network | 1000 | after-remove | 631 | 102 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | before-listen | 630 | 102 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-initial-unsettled | 635 | 102 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-initial | 635 | 102 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-step-15 | 635 | 102 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| network-metadata | 1000 | after-remove | 631 | 102 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | before-listen | 630 | 102 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-initial-unsettled | 635 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-initial | 635 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-step-10 | 635 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-step-20 | 635 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| limit | 1000 | after-remove | 631 | 103 | 554 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
