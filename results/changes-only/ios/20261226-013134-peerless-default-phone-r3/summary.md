# iOS peerless summary

mode: peerless  
launchId: 310bc24c70ba429c83b75f37b990839f  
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
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 58.765 ms without the harness's 1.509 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 26.988 ms without the harness's 0.848 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 28.170 ms without the harness's 0.840 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 24.165 ms without the harness's 0.852 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 24.457 ms without the harness's 0.876 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 31.010 ms without the harness's 0.794 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 27.214 ms without the harness's 0.827 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 23.914 ms without the harness's 3.755 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 24.498 ms without the harness's 0.838 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 28.807 ms without the harness's 0.872 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 24.343 ms without the harness's 0.835 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 23.726 ms without the harness's 0.867 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 27.319 ms without the harness's 0.786 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 26.221 ms without the harness's 0.846 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 28.196 ms without the harness's 0.785 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 26.188 ms without the harness's 0.859 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 27.391 ms without the harness's 0.830 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 27.061 ms without the harness's 0.846 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 27.119 ms without the harness's 0.835 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 24.342 ms without the harness's 7.180 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 26.644 ms without the harness's 0.813 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 24.697 ms without the harness's 0.883 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 31.418 ms without the harness's 0.819 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 24.369 ms without the harness's 0.803 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 29.947 ms without the harness's 0.817 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 24.357 ms without the harness's 5.184 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 29.801 ms without the harness's 0.793 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 28.890 ms without the harness's 0.811 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 29.740 ms without the harness's 0.820 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 28.410 ms without the harness's 0.792 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 25.328 ms without the harness's 0.832 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 26.206 ms without the harness's 0.816 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 25.870 ms without the harness's 0.815 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 27.113 ms without the harness's 0.808 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 28.011 ms without the harness's 0.815 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 25.460 ms without the harness's 0.804 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 26.687 ms without the harness's 0.808 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 24.535 ms without the harness's 2.794 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 26.479 ms without the harness's 0.801 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 27.249 ms without the harness's 0.813 ms  
queryFrames: local-1000: full; full 41, changes-only 0, not raised 0, skipped callbacks 0  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 85.753 ms without the harness's 2.075 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 49.957 ms without the harness's 1.585 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 52.641 ms without the harness's 1.529 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 48.836 ms without the harness's 1.473 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 51.178 ms without the harness's 1.607 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 49.188 ms without the harness's 4.634 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 49.167 ms without the harness's 1.505 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 50.941 ms without the harness's 4.675 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 50.561 ms without the harness's 1.556 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 54.562 ms without the harness's 1.521 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 68.273 ms without the harness's 1.721 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 53.341 ms without the harness's 1.575 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 50.340 ms without the harness's 1.559 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 51.289 ms without the harness's 1.543 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 55.750 ms without the harness's 1.520 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 52.564 ms without the harness's 1.456 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 49.593 ms without the harness's 1.508 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 55.304 ms without the harness's 1.500 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 52.621 ms without the harness's 1.472 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 49.956 ms without the harness's 1.498 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 52.782 ms without the harness's 1.546 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 50.391 ms without the harness's 1.556 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 47.334 ms without the harness's 1.476 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 53.278 ms without the harness's 5.073 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 55.546 ms without the harness's 1.517 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 50.114 ms without the harness's 1.649 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 47.248 ms without the harness's 3.793 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 55.804 ms without the harness's 1.476 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 54.477 ms without the harness's 1.491 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 47.205 ms without the harness's 1.532 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 51.943 ms without the harness's 1.610 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 52.081 ms without the harness's 1.547 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 49.256 ms without the harness's 1.534 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 54.815 ms without the harness's 1.482 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 55.170 ms without the harness's 1.516 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 48.992 ms without the harness's 1.479 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 54.968 ms without the harness's 1.493 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 54.626 ms without the harness's 1.496 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 49.087 ms without the harness's 4.473 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 50.821 ms without the harness's 1.466 ms  
queryFrames: local-metadata-1000: full; full 81, changes-only 0, not raised 0, skipped callbacks 0  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 22.953 ms without the harness's 0.809 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 25.605 ms without the harness's 0.786 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 22.695 ms without the harness's 0.729 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 25.535 ms without the harness's 0.742 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 26.119 ms without the harness's 0.816 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 23.115 ms without the harness's 0.732 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 25.706 ms without the harness's 0.733 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 27.289 ms without the harness's 0.751 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 25.582 ms without the harness's 0.771 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 26.510 ms without the harness's 0.808 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 22.991 ms without the harness's 0.829 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 22.986 ms without the harness's 0.775 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 23.067 ms without the harness's 0.781 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 22.953 ms without the harness's 0.818 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 25.764 ms without the harness's 0.790 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 27.752 ms without the harness's 0.760 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 22.708 ms without the harness's 0.734 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 25.812 ms without the harness's 0.730 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 26.135 ms without the harness's 0.857 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 23.118 ms without the harness's 4.167 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 23.115 ms without the harness's 0.777 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 26.734 ms without the harness's 0.796 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 29.622 ms without the harness's 0.757 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 22.813 ms without the harness's 3.960 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 23.048 ms without the harness's 0.782 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 29.089 ms without the harness's 0.744 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 25.541 ms without the harness's 0.743 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 23.073 ms without the harness's 3.819 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 23.120 ms without the harness's 0.784 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 27.150 ms without the harness's 0.767 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 25.628 ms without the harness's 0.793 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 23.160 ms without the harness's 3.804 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 22.875 ms without the harness's 0.748 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 26.576 ms without the harness's 0.801 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 27.807 ms without the harness's 0.765 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 25.848 ms without the harness's 0.736 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 22.927 ms without the harness's 0.805 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 27.103 ms without the harness's 0.727 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 25.576 ms without the harness's 0.779 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 28.804 ms without the harness's 0.760 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 22.735 ms without the harness's 0.726 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 26.138 ms without the harness's 0.798 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 22.682 ms without the harness's 0.739 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 25.727 ms without the harness's 0.791 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 26.919 ms without the harness's 0.737 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 25.648 ms without the harness's 0.790 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 29.113 ms without the harness's 0.859 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 22.794 ms without the harness's 3.650 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 22.886 ms without the harness's 0.805 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 22.834 ms without the harness's 0.777 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 22.874 ms without the harness's 0.734 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 25.697 ms without the harness's 0.793 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 27.842 ms without the harness's 0.776 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 22.777 ms without the harness's 0.738 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 25.997 ms without the harness's 0.730 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 27.439 ms without the harness's 0.745 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 25.627 ms without the harness's 0.741 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 26.497 ms without the harness's 0.837 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 23.026 ms without the harness's 0.784 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 22.916 ms without the harness's 0.846 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 26.352 ms without the harness's 0.831 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 28.016 ms without the harness's 0.744 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 22.968 ms without the harness's 3.875 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 23.085 ms without the harness's 0.774 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 27.632 ms without the harness's 0.749 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 26.062 ms without the harness's 0.788 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 28.914 ms without the harness's 0.755 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 22.899 ms without the harness's 0.733 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 26.174 ms without the harness's 0.796 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 26.086 ms without the harness's 0.804 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 29.429 ms without the harness's 0.773 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 22.771 ms without the harness's 0.730 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 26.138 ms without the harness's 0.734 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 29.320 ms without the harness's 0.756 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 25.849 ms without the harness's 0.746 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 22.912 ms without the harness's 0.779 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 26.349 ms without the harness's 0.772 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 30.296 ms without the harness's 0.913 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 25.809 ms without the harness's 0.734 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 22.849 ms without the harness's 0.724 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 26.211 ms without the harness's 0.783 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 29.520 ms without the harness's 0.743 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 25.843 ms without the harness's 0.735 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 22.813 ms without the harness's 0.730 ms  
queryFrames: churn-1000: full; full 85, changes-only 0, not raised 0, skipped callbacks 0  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 732471 bytes  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 1: events 1-1; callback-thread CPU 0.823 ms without the harness's 0.358 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 1: events 2-2; callback-thread CPU 0.335 ms without the harness's 0.062 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 1: events 3-3; callback-thread CPU 23.058 ms without the harness's 0.786 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 2: events 4-4; callback-thread CPU 0.170 ms without the harness's 0.050 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 2: events 5-5; callback-thread CPU 0.226 ms without the harness's 0.064 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 2: events 6-6; callback-thread CPU 26.084 ms without the harness's 0.786 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.200 ms without the harness's 0.061 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 3: events 8-8; callback-thread CPU 0.214 ms without the harness's 0.060 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 3: events 9-9; callback-thread CPU 27.427 ms without the harness's 1.098 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.171 ms without the harness's 0.058 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 4: events 11-11; callback-thread CPU 0.223 ms without the harness's 0.066 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 4: events 12-12; callback-thread CPU 23.164 ms without the harness's 0.857 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.187 ms without the harness's 0.062 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 5: events 14-14; callback-thread CPU 0.220 ms without the harness's 0.074 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 5: events 15-15; callback-thread CPU 23.406 ms without the harness's 0.781 ms  
queryFrames: network-1000: full; full 6, changes-only 0, not raised 0, skipped callbacks 0  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 741471 bytes  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 70.462 ms without the harness's 1.587 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 26.348 ms without the harness's 0.819 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 23.252 ms without the harness's 0.810 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 22.910 ms without the harness's 0.724 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 26.156 ms without the harness's 0.788 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 23.270 ms without the harness's 3.754 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 22.535 ms without the harness's 0.722 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 26.157 ms without the harness's 0.771 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 28.400 ms without the harness's 0.740 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 22.728 ms without the harness's 0.744 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 25.973 ms without the harness's 0.809 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 28.331 ms without the harness's 0.739 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 22.748 ms without the harness's 0.716 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 25.960 ms without the harness's 0.853 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 26.850 ms without the harness's 0.795 ms  
queryFrames: network-metadata-1000: full; full 16, changes-only 0, not raised 0, skipped callbacks 0  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730487 bytes  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 24.892 ms without the harness's 0.736 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730507 bytes  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 26.813 ms without the harness's 0.792 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730527 bytes  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 23.203 ms without the harness's 0.777 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730547 bytes  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 26.769 ms without the harness's 0.775 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730561 bytes  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 26.233 ms without the harness's 0.778 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730575 bytes  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 29.725 ms without the harness's 0.741 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730589 bytes  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 22.790 ms without the harness's 0.726 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730607 bytes  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 26.192 ms without the harness's 0.728 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730623 bytes  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 25.918 ms without the harness's 0.793 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730643 bytes  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 30.017 ms without the harness's 0.805 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 731499 bytes  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 22.873 ms without the harness's 0.737 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 732359 bytes  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 26.124 ms without the harness's 0.778 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 733202 bytes  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 27.720 ms without the harness's 0.763 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 733994 bytes  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 25.828 ms without the harness's 0.798 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 734881 bytes  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 23.280 ms without the harness's 6.038 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 735693 bytes  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 23.019 ms without the harness's 0.738 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 736451 bytes  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 22.981 ms without the harness's 0.769 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 737361 bytes  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 25.929 ms without the harness's 0.797 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 738068 bytes  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 28.712 ms without the harness's 0.753 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 738970 bytes  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 26.158 ms without the harness's 0.805 ms  
queryFrames: limit-1000: full; full 21, changes-only 0, not raised 0, skipped callbacks 0  
outcome: completed

launchId: 310bc24c70ba429c83b75f37b990839f  
commit: ec769abc28f28e00523412be1c3e9e40b20abac6  
mode: peerless  
emulator: 192.168.0.102:8281  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: none  
host load before:  1:31  up 7 days,  4:53, 1 user, load averages: 48.87 69.73 59.26  
host load after:  1:34  up 7 days,  4:55, 1 user, load averages: 85.20 79.70 64.96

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
| warmup | 10 | initial | 1 | 440 | 1.7 [1.7–1.7] | 1.7 [1.7–1.7] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.8 [1.7–2.1] | 1.8 [1.7–2.0] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 30 |
| query | 10 | initial | 1 | 440 | 1.8 [1.8–1.8] | 1.7 [1.7–1.7] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 2.4 [1.8–2.5] | 2.4 [1.8–2.5] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 37 |
| query | 10 | update | 16 | 440 | 1.6 [1.2–2.4] | 1.6 [1.2–2.4] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 17 |
| query | 100 | initial | 1 | 4400 | 7.8 [7.8–7.8] | 7.8 [7.8–7.8] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 7.9 [7.5–8.5] | 7.8 [7.5–8.4] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 56 |
| query | 100 | update | 16 | 4400 | 4.4 [3.5–6.5] | 4.4 [3.5–6.5] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 27 |
| query | 500 | initial | 1 | 22000 | 15.8 [15.8–15.8] | 15.8 [15.8–15.8] | 0.0 [0.0–0.0] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 16.5 [15.2–17.4] | 16.5 [15.2–17.4] | 0.0 [0.0–0.0] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 135 |
| query | 500 | update | 16 | 22000 | 11.4 [11.3–13.5] | 11.4 [11.3–13.5] | 0.0 [0.0–1.8] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 60 |
| query | 1000 | initial | 1 | 44000 | 22.7 [22.7–22.7] | 22.7 [22.7–22.7] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 22.6 [22.4–23.5] | 22.6 [22.4–23.5] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 148 |
| query | 1000 | update | 16 | 44000 | 25.7 [22.8–26.4] | 25.6 [22.8–26.4] | 2.8 [0.0–3.2] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 113 |
| document | 1 | initial | 1 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 7.0 [7.0–7.0] | 2.0 [2.0–2.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.4 [0.4–0.4] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 26 |
| document | 1 | update | 45 | 44 | 0.4 [0.3–0.7] | 0.4 [0.3–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 13 |
| bulk | 1000 | initial | 1 | 44000 | 22.4 [22.4–22.4] | 22.4 [22.4–22.4] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 25.8 [22.6–27.5] | 25.8 [22.6–27.5] | 2.9 [0.0–4.6] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 141 |
| bulk | 1000 | update-750 | 20 | 44000 | 25.4 [22.4–27.3] | 25.4 [22.4–27.3] | 2.7 [0.0–4.4] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 192 |
| bulk | 1000 | update-1000 | 20 | 44000 | 25.6 [22.4–30.1] | 25.6 [22.4–28.8] | 2.7 [0.0–5.7] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 216 |
| local | 1000 | initial | 1 | 44000 | 22.4 [22.4–22.4] | 22.4 [22.4–22.4] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 26.6 [23.4–57.8] | 26.6 [23.4–57.7] | 1.3 [0.0–6.6] | 0 | 3449 | 0.0 [0.0–0.0] | 8.0 [8.0–9.0] | 2.0 [2.0–3.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 26.1 [23.2–27.6] | 26.1 [23.2–27.6] | 2.7 [0.0–4.4] | 1 | 3449 | 0.0 [0.0–0.0] | 57.0 [31.0–81.0] | 51.0 [25.0–75.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 28.0 [23.6–34.0] | 27.9 [23.6–30.7] | 4.1 [0.0–6.8] | 1 | 3449 | 0.0 [0.0–0.0] | 212.5 [104.0–257.0] | 206.5 [98.0–251.0] |  |
| local | 1000 | write-750 | 10 | 44000 | 25.6 [23.7–27.2] | 25.5 [23.7–27.2] | 1.7 [0.0–3.4] | 1 | 3449 | 0.0 [0.0–0.0] | 100.0 [26.0–213.0] | 94.0 [20.0–207.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 22.5 [22.5–22.5] | 22.5 [22.5–22.5] | 0.0 [0.0–0.0] | 0 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 25.5 [22.4–58.7] | 25.5 [22.4–58.6] | 1.3 [0.0–4.7] | 0 | 3464 | 0.0 [0.0–0.0] | 8.0 [8.0–8.0] | 2.0 [2.0–2.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 26.1 [22.6–30.7] | 26.1 [22.6–29.2] | 2.9 [0.0–6.2] | 1 | 3464 | 0.0 [0.0–0.0] | 7.0 [6.0–8.0] | 1.0 [0.0–2.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 28.2 [23.0–41.5] | 28.1 [23.0–41.5] | 3.7 [0.0–6.2] | 1 | 3464 | 0.0 [0.0–0.0] | 57.0 [57.0–57.0] | 51.0 [51.0–51.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 25.7 [22.6–27.2] | 25.7 [22.6–27.2] | 2.8 [0.0–4.4] | 1 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–57.0] | 0.0 [0.0–51.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 24.6 [23.6–29.8] | 24.6 [23.6–29.7] | 0.8 [0.0–5.7] | 0 | 3464 | 0.0 [0.0–0.0] | 170.5 [18.0–257.0] | 164.5 [12.0–251.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 25.7 [22.6–31.5] | 25.7 [22.6–28.5] | 2.8 [0.0–6.0] | 1 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–54.0] | 0.0 [0.0–48.0] |  |
| local-metadata | 1000 | write-750 | 10 | 44000 | 26.6 [24.7–30.4] | 25.9 [24.6–28.3] | 2.9 [0.8–4.6] | 1 | 3464 | 0.0 [0.0–0.0] | 125.5 [37.0–208.0] | 119.5 [31.0–202.0] |  |
| local-metadata | 1000 | ack-750 | 10 | 44000 | 25.6 [22.5–27.7] | 25.6 [22.5–27.7] | 2.7 [0.0–5.1] | 1 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | initial | 1 | 44000 | 22.4 [22.4–22.4] | 22.4 [22.4–22.4] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| churn | 1000 | churn | 36 | 44000 | 25.1 [22.1–28.6] | 25.1 [22.1–28.6] | 2.4 [0.0–5.9] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | trickle | 48 | 44000 | 25.6 [22.4–33.0] | 25.6 [22.4–29.9] | 2.9 [0.0–7.4] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network | 1000 | initial | 1 | 44000 | 22.4 [22.4–22.4] | 22.4 [22.4–22.4] | 0.0 [0.0–0.0] | 0 | 3456 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| network | 1000 | update | 5 | 44000 | 23.1 [22.7–27.1] | 23.1 [22.7–27.0] | 0.0 [0.0–3.7] | 0 | 3456 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 107 |
| network-metadata | 1000 | initial | 1 | 44000 | 22.4 [22.4–22.4] | 22.4 [22.4–22.4] | 0.0 [0.0–0.0] | 0 | 3472 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 22.5 [22.2–69.3] | 22.5 [22.2–69.3] | 0.0 [0.0–0.0] | 0 | 3472 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 25.8 [25.6–26.0] | 25.8 [25.6–26.0] | 2.9 [2.8–3.0] | 1 | 3472 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 27.4 [22.9–28.0] | 26.3 [22.9–28.0] | 4.2 [0.0–5.0] | 1 | 3472 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 122 |
| limit | 1000 | initial | 1 | 44000 | 22.5 [22.5–22.5] | 22.5 [22.5–22.5] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 8.0 [8.0–8.0] | 3.0 [3.0–3.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 25.9 [22.5–29.6] | 25.9 [22.5–29.5] | 3.0 [0.0–6.6] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 25.5 [22.4–31.2] | 25.5 [22.4–28.2] | 2.6 [0.0–5.5] | 1 | 3461 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |

## Where the time goes (Peerless: Objective-C side vs .NET side)

Medians. *ObjC→.NET* runs from the Objective-C callback's entry to entry into .NET: encoding and the
call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | ObjC encode ms | ObjC encode CPU ms | of which snapshot.data ms | ObjC→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.31 | 1.31 | 0.70 | 1.32 | 0.35 | 1.68 |
| warmup | 10 | update, after a settle | 7.1 | 1.43 | 1.42 | 0.82 | 1.43 | 0.33 | 1.79 |
| query | 10 | initial | 7.0 | 1.37 | 1.36 | 0.75 | 1.38 | 0.37 | 1.75 |
| query | 10 | update, after a settle | 7.0 | 1.98 | 1.98 | 1.10 | 1.99 | 0.38 | 2.38 |
| query | 10 | update | 7.0 | 1.26 | 1.26 | 0.69 | 1.27 | 0.29 | 1.56 |
| query | 100 | initial | 70.8 | 6.69 | 6.68 | 3.79 | 6.69 | 1.08 | 7.78 |
| query | 100 | update, after a settle | 70.8 | 6.71 | 6.67 | 3.72 | 6.71 | 1.17 | 7.86 |
| query | 100 | update | 70.8 | 3.71 | 3.71 | 2.09 | 3.71 | 0.68 | 4.39 |
| query | 500 | initial | 355.9 | 13.71 | 13.71 | 7.81 | 13.71 | 2.11 | 15.83 |
| query | 500 | update, after a settle | 355.9 | 14.14 | 14.14 | 7.94 | 14.14 | 2.34 | 16.48 |
| query | 500 | update | 355.9 | 9.49 | 9.49 | 5.01 | 9.50 | 1.93 | 11.43 |
| query | 1000 | initial | 713.4 | 18.91 | 18.91 | 9.98 | 18.92 | 3.77 | 22.69 |
| query | 1000 | update, after a settle | 713.4 | 18.82 | 18.82 | 9.97 | 18.83 | 3.75 | 22.58 |
| query | 1000 | update | 713.4 | 18.83 | 18.83 | 9.96 | 18.83 | 6.81 | 25.65 |
| document | 1 | initial | 0.7 | 0.30 | 0.30 | 0.16 | 0.32 | 0.12 | 0.44 |
| document | 1 | update, after a settle | 0.7 | 0.31 | 0.31 | 0.17 | 0.32 | 0.10 | 0.42 |
| document | 1 | update | 0.7 | 0.27 | 0.27 | 0.15 | 0.28 | 0.08 | 0.36 |
| bulk | 1000 | initial | 712.4 | 18.73 | 18.73 | 9.84 | 18.74 | 3.70 | 22.43 |
| bulk | 1000 | update-250 | 712.4 | 18.85 | 18.85 | 10.01 | 18.86 | 6.94 | 25.77 |
| bulk | 1000 | update-750 | 712.4 | 18.77 | 18.77 | 9.93 | 18.78 | 6.62 | 25.40 |
| bulk | 1000 | update-1000 | 712.4 | 18.74 | 18.75 | 9.88 | 18.75 | 6.88 | 25.64 |
| local | 1000 | initial | 713.4 | 18.65 | 18.65 | 9.77 | 18.65 | 3.72 | 22.37 |
| local | 1000 | write-1 | 713.4 | 19.80 | 19.80 | 10.60 | 19.80 | 6.71 | 26.59 |
| local | 1000 | write-50 | 713.4 | 19.27 | 19.28 | 10.05 | 19.28 | 6.81 | 26.11 |
| local | 1000 | write-250 | 713.4 | 19.80 | 19.80 | 10.27 | 19.80 | 8.22 | 28.03 |
| local | 1000 | write-750 | 713.4 | 19.81 | 19.81 | 10.19 | 19.81 | 5.74 | 25.57 |
| local-metadata | 1000 | initial | 722.1 | 18.77 | 18.77 | 9.82 | 18.77 | 3.71 | 22.48 |
| local-metadata | 1000 | write-1 | 722.1 | 18.76 | 18.76 | 9.85 | 18.76 | 6.28 | 25.49 |
| local-metadata | 1000 | ack-1 | 722.1 | 18.89 | 18.89 | 9.96 | 18.89 | 7.13 | 26.06 |
| local-metadata | 1000 | write-50 | 722.1 | 19.31 | 19.31 | 10.01 | 19.31 | 7.82 | 28.18 |
| local-metadata | 1000 | ack-50 | 722.1 | 18.84 | 18.84 | 9.95 | 18.84 | 6.85 | 25.69 |
| local-metadata | 1000 | write-250 | 722.1 | 19.83 | 19.83 | 10.26 | 19.84 | 4.79 | 24.61 |
| local-metadata | 1000 | ack-250 | 722.1 | 18.88 | 18.88 | 9.95 | 18.88 | 6.84 | 25.75 |
| local-metadata | 1000 | write-750 | 722.1 | 19.78 | 19.78 | 10.10 | 19.78 | 6.87 | 26.60 |
| local-metadata | 1000 | ack-750 | 722.1 | 18.79 | 18.79 | 9.88 | 18.79 | 6.78 | 25.57 |
| churn | 1000 | initial | 713.4 | 18.66 | 18.66 | 9.76 | 18.66 | 3.71 | 22.37 |
| churn | 1000 | churn | 713.4 | 18.58 | 18.58 | 9.74 | 18.58 | 6.52 | 25.11 |
| churn | 1000 | trickle | 713.4 | 18.69 | 18.70 | 9.88 | 18.70 | 6.80 | 25.61 |
| network | 1000 | initial | 715.3 | 18.62 | 18.62 | 9.71 | 18.63 | 3.76 | 22.38 |
| network | 1000 | update | 715.3 | 18.74 | 18.75 | 9.90 | 18.75 | 4.10 | 23.08 |
| network-metadata | 1000 | initial | 724.1 | 18.71 | 18.71 | 9.80 | 18.71 | 3.71 | 22.42 |
| network-metadata | 1000 | offline | 724.1 | 18.66 | 18.66 | 9.83 | 18.66 | 3.80 | 22.46 |
| network-metadata | 1000 | online | 724.1 | 18.83 | 18.83 | 9.88 | 18.84 | 7.01 | 25.83 |
| network-metadata | 1000 | update | 724.1 | 18.81 | 18.82 | 9.89 | 18.82 | 8.55 | 27.36 |
| limit | 1000 | initial | 713.4 | 18.78 | 18.78 | 9.90 | 18.78 | 3.71 | 22.50 |
| limit | 1000 | enter-1 | 713.4 | 18.72 | 18.72 | 9.88 | 18.73 | 7.16 | 25.86 |
| limit | 1000 | enter-50 | 718.1 | 18.81 | 18.81 | 9.96 | 18.81 | 6.71 | 25.53 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 709 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 6 | 6 | 854 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-1 | 6 | 6 | 698 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-2 | 6 | 6 | 796 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-3 | 6 | 6 | 697 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-remove | 5 | 5 | 738 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 668 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 6 | 6 | 805 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-5 | 6 | 6 | 715 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-10 | 6 | 6 | 698 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-15 | 6 | 6 | 714 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-20 | 6 | 6 | 698 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-remove | 5 | 5 | 724 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 833 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 6 | 6 | 1629 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-5 | 6 | 6 | 1325 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-10 | 6 | 6 | 1333 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-15 | 6 | 6 | 1325 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-20 | 6 | 6 | 1325 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-remove | 5 | 5 | 1355 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 867 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 6 | 6 | 4647 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-5 | 6 | 6 | 4098 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-10 | 6 | 6 | 4099 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-15 | 6 | 6 | 4100 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-20 | 6 | 6 | 4115 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-remove | 5 | 5 | 4149 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 1028 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 6 | 6 | 8503 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-5 | 6 | 6 | 7564 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-10 | 6 | 6 | 7556 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-15 | 6 | 6 | 7555 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-20 | 6 | 6 | 7555 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-remove | 5 | 5 | 7557 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 638 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 6 | 6 | 700 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-12 | 6 | 6 | 651 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-24 | 6 | 6 | 667 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-36 | 6 | 6 | 651 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-48 | 6 | 6 | 659 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-remove | 5 | 5 | 702 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | before-listen | 5 | 5 | 1029 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-initial | 6 | 6 | 8504 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-5 | 6 | 6 | 8910 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-10 | 6 | 6 | 8903 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-15 | 6 | 6 | 8903 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-20 | 6 | 6 | 8903 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-25 | 6 | 6 | 9024 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-30 | 6 | 6 | 9049 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-35 | 6 | 6 | 9024 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-40 | 6 | 6 | 9037 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-45 | 6 | 6 | 9101 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-50 | 6 | 6 | 9109 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-55 | 6 | 6 | 9101 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-60 | 6 | 6 | 9141 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-remove | 5 | 5 | 9151 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | before-listen | 5 | 5 | 1144 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | after-initial | 6 | 6 | 8662 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-20 | 6 | 6 | 9270 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-40 | 6 | 6 | 9320 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-60 | 6 | 6 | 9578 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-80 | 6 | 6 | 9734 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-remove | 6 | 6 | 9756 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | before-listen | 5 | 5 | 1232 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local-metadata | 1000 | after-initial | 6 | 6 | 8796 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-20 | 6 | 6 | 9372 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-40 | 6 | 6 | 9443 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-60 | 6 | 6 | 9460 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-80 | 6 | 6 | 9472 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-remove | 6 | 6 | 9487 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | before-listen | 5 | 5 | 1198 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| churn | 1000 | after-initial | 6 | 6 | 8715 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-42 | 6 | 6 | 8959 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-84 | 6 | 6 | 8999 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-remove | 6 | 6 | 9005 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | before-listen | 5 | 5 | 1254 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network | 1000 | after-initial | 6 | 6 | 8779 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-step-15 | 6 | 6 | 9024 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-remove | 6 | 6 | 9037 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | before-listen | 5 | 5 | 1272 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network-metadata | 1000 | after-initial | 6 | 6 | 8844 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-step-15 | 6 | 6 | 9056 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-remove | 6 | 6 | 9078 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| limit | 1000 | before-listen | 5 | 5 | 1237 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| limit | 1000 | after-initial | 6 | 6 | 8777 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-10 | 6 | 6 | 9040 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-20 | 6 | 6 | 9169 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-remove | 6 | 6 | 9115 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
