# iOS peerless summary

mode: peerless  
launchId: cabdf606708d430ebca788116ca337af  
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
step: local 1000 write-1 1: events 1-2; callback-thread CPU 59.987 ms without the harness's 1.524 ms  
event: local 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 2: events 3-4; callback-thread CPU 26.924 ms without the harness's 0.868 ms  
event: local 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 3: events 5-6; callback-thread CPU 28.371 ms without the harness's 0.837 ms  
event: local 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 4: events 7-8; callback-thread CPU 25.099 ms without the harness's 0.854 ms  
event: local 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 5: events 9-10; callback-thread CPU 24.574 ms without the harness's 0.838 ms  
event: local 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 6: events 11-12; callback-thread CPU 29.867 ms without the harness's 0.808 ms  
event: local 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 7: events 13-14; callback-thread CPU 26.611 ms without the harness's 0.776 ms  
event: local 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 8: events 15-16; callback-thread CPU 24.404 ms without the harness's 3.738 ms  
event: local 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 9: events 17-18; callback-thread CPU 24.792 ms without the harness's 0.899 ms  
event: local 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
event: local 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-1 10: events 19-20; callback-thread CPU 28.931 ms without the harness's 0.800 ms  
event: local 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 1: events 21-22; callback-thread CPU 45.162 ms without the harness's 1.196 ms  
event: local 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 2: events 23-24; callback-thread CPU 23.836 ms without the harness's 0.903 ms  
event: local 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 3: events 25-26; callback-thread CPU 28.145 ms without the harness's 0.798 ms  
event: local 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 4: events 27-28; callback-thread CPU 26.120 ms without the harness's 0.838 ms  
event: local 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 5: events 29-30; callback-thread CPU 28.336 ms without the harness's 0.889 ms  
event: local 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 6: events 31-32; callback-thread CPU 26.291 ms without the harness's 0.885 ms  
event: local 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 7: events 33-34; callback-thread CPU 27.269 ms without the harness's 0.859 ms  
event: local 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 8: events 35-36; callback-thread CPU 26.984 ms without the harness's 0.878 ms  
event: local 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 9: events 37-38; callback-thread CPU 27.064 ms without the harness's 0.828 ms  
event: local 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 730471 bytes  
event: local 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-50 10: events 39-40; callback-thread CPU 24.457 ms without the harness's 7.020 ms  
event: local 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 1: events 41-42; callback-thread CPU 26.756 ms without the harness's 0.816 ms  
event: local 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 2: events 43-44; callback-thread CPU 24.889 ms without the harness's 0.880 ms  
event: local 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 3: events 45-46; callback-thread CPU 31.547 ms without the harness's 0.807 ms  
event: local 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 4: events 47-48; callback-thread CPU 24.414 ms without the harness's 3.037 ms  
event: local 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 5: events 49-50; callback-thread CPU 29.929 ms without the harness's 0.813 ms  
event: local 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 6: events 51-52; callback-thread CPU 24.519 ms without the harness's 4.714 ms  
event: local 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 7: events 53-54; callback-thread CPU 29.786 ms without the harness's 0.798 ms  
event: local 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 8: events 55-56; callback-thread CPU 29.000 ms without the harness's 0.806 ms  
event: local 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 9: events 57-58; callback-thread CPU 30.459 ms without the harness's 0.821 ms  
event: local 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 730471 bytes  
event: local 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-250 10: events 59-60; callback-thread CPU 28.123 ms without the harness's 0.797 ms  
event: local 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 1: events 61-62; callback-thread CPU 25.578 ms without the harness's 0.822 ms  
event: local 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 2: events 63-64; callback-thread CPU 26.324 ms without the harness's 0.817 ms  
event: local 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 3: events 65-66; callback-thread CPU 24.418 ms without the harness's 2.838 ms  
event: local 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 4: events 67-68; callback-thread CPU 26.263 ms without the harness's 0.817 ms  
event: local 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 5: events 69-70; callback-thread CPU 25.916 ms without the harness's 0.825 ms  
event: local 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 6: events 71-72; callback-thread CPU 27.075 ms without the harness's 0.811 ms  
event: local 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 7: events 73-74; callback-thread CPU 26.990 ms without the harness's 0.818 ms  
event: local 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 8: events 75-76; callback-thread CPU 26.877 ms without the harness's 0.818 ms  
event: local 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 9: events 77-78; callback-thread CPU 26.471 ms without the harness's 0.819 ms  
event: local 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 730471 bytes  
event: local 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: local 1000 write-750 10: events 79-80; callback-thread CPU 24.485 ms without the harness's 2.844 ms  
queryFrames: local-1000: full; full 41, changes-only 0, not raised 0, skipped callbacks 0  
event: local-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 1 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 2 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 1: events 1-2; callback-thread CPU 82.981 ms without the harness's 1.912 ms  
event: local-metadata 1000 3 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 4 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 2: events 3-4; callback-thread CPU 50.038 ms without the harness's 1.535 ms  
event: local-metadata 1000 5 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 6 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 3: events 5-6; callback-thread CPU 52.732 ms without the harness's 1.552 ms  
event: local-metadata 1000 7 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 8 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 4: events 7-8; callback-thread CPU 48.950 ms without the harness's 1.445 ms  
event: local-metadata 1000 9 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 10 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 5: events 9-10; callback-thread CPU 51.248 ms without the harness's 1.565 ms  
event: local-metadata 1000 11 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 12 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 6: events 11-12; callback-thread CPU 49.439 ms without the harness's 4.622 ms  
event: local-metadata 1000 13 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 14 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 7: events 13-14; callback-thread CPU 49.326 ms without the harness's 1.523 ms  
event: local-metadata 1000 15 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 16 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 8: events 15-16; callback-thread CPU 50.846 ms without the harness's 4.575 ms  
event: local-metadata 1000 17 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 18 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 9: events 17-18; callback-thread CPU 50.667 ms without the harness's 1.518 ms  
event: local-metadata 1000 19 write-1: size 1000, pending, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 20 ack-1: size 1000, settled, server; list 1 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-1 10: events 19-20; callback-thread CPU 55.008 ms without the harness's 1.515 ms  
event: local-metadata 1000 21 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 22 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 1: events 21-22; callback-thread CPU 67.370 ms without the harness's 1.716 ms  
event: local-metadata 1000 23 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 24 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 2: events 23-24; callback-thread CPU 53.519 ms without the harness's 1.514 ms  
event: local-metadata 1000 25 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 26 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 3: events 25-26; callback-thread CPU 51.204 ms without the harness's 1.598 ms  
event: local-metadata 1000 27 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 28 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 4: events 27-28; callback-thread CPU 52.557 ms without the harness's 1.633 ms  
event: local-metadata 1000 29 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 30 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 5: events 29-30; callback-thread CPU 55.801 ms without the harness's 1.581 ms  
event: local-metadata 1000 31 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 32 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 6: events 31-32; callback-thread CPU 52.687 ms without the harness's 1.449 ms  
event: local-metadata 1000 33 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 34 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 7: events 33-34; callback-thread CPU 49.788 ms without the harness's 1.496 ms  
event: local-metadata 1000 35 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 36 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 8: events 35-36; callback-thread CPU 55.484 ms without the harness's 1.490 ms  
event: local-metadata 1000 37 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 38 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 9: events 37-38; callback-thread CPU 52.911 ms without the harness's 1.480 ms  
event: local-metadata 1000 39 write-50: size 1000, pending, server; list 50 (0 removed, 0 structural), 50 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 40 ack-50: size 1000, settled, server; list 50 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-50 10: events 39-40; callback-thread CPU 50.133 ms without the harness's 1.511 ms  
event: local-metadata 1000 41 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 42 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 1: events 41-42; callback-thread CPU 53.058 ms without the harness's 1.536 ms  
event: local-metadata 1000 43 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 44 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 2: events 43-44; callback-thread CPU 53.300 ms without the harness's 4.823 ms  
event: local-metadata 1000 45 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 46 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 3: events 45-46; callback-thread CPU 53.824 ms without the harness's 1.536 ms  
event: local-metadata 1000 47 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 48 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 4: events 47-48; callback-thread CPU 50.536 ms without the harness's 6.394 ms  
event: local-metadata 1000 49 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 50 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 5: events 49-50; callback-thread CPU 52.628 ms without the harness's 1.482 ms  
event: local-metadata 1000 51 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 52 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 6: events 51-52; callback-thread CPU 50.596 ms without the harness's 1.462 ms  
event: local-metadata 1000 53 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 54 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 7: events 53-54; callback-thread CPU 53.045 ms without the harness's 1.489 ms  
event: local-metadata 1000 55 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 56 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 8: events 55-56; callback-thread CPU 47.474 ms without the harness's 4.764 ms  
event: local-metadata 1000 57 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 58 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 9: events 57-58; callback-thread CPU 53.211 ms without the harness's 4.489 ms  
event: local-metadata 1000 59 write-250: size 1000, pending, server; list 250 (0 removed, 0 structural), 250 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 60 ack-250: size 1000, settled, server; list 250 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-250 10: events 59-60; callback-thread CPU 55.175 ms without the harness's 1.495 ms  
event: local-metadata 1000 61 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 62 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 1: events 61-62; callback-thread CPU 51.748 ms without the harness's 1.565 ms  
event: local-metadata 1000 63 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 64 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 2: events 63-64; callback-thread CPU 50.314 ms without the harness's 1.485 ms  
event: local-metadata 1000 65 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 66 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 3: events 65-66; callback-thread CPU 51.026 ms without the harness's 1.511 ms  
event: local-metadata 1000 67 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 68 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 4: events 67-68; callback-thread CPU 47.104 ms without the harness's 3.614 ms  
event: local-metadata 1000 69 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 70 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 5: events 69-70; callback-thread CPU 51.240 ms without the harness's 1.486 ms  
event: local-metadata 1000 71 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 72 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 6: events 71-72; callback-thread CPU 49.825 ms without the harness's 1.486 ms  
event: local-metadata 1000 73 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 74 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 7: events 73-74; callback-thread CPU 51.820 ms without the harness's 1.495 ms  
event: local-metadata 1000 75 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 76 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 8: events 75-76; callback-thread CPU 48.976 ms without the harness's 4.486 ms  
event: local-metadata 1000 77 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 78 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 9: events 77-78; callback-thread CPU 52.272 ms without the harness's 1.543 ms  
event: local-metadata 1000 79 write-750: size 1000, pending, server; list 750 (0 removed, 0 structural), 750 without metadata changes; callback; 739471 bytes  
event: local-metadata 1000 80 ack-750: size 1000, settled, server; list 750 (0 removed, 0 structural), 0 without metadata changes; callback; 739471 bytes  
step: local-metadata 1000 write-750 10: events 79-80; callback-thread CPU 53.645 ms without the harness's 1.561 ms  
queryFrames: local-metadata-1000: full; full 81, changes-only 0, not raised 0, skipped callbacks 0  
event: churn 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: churn 1000 1 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 1: events 1-1; callback-thread CPU 23.111 ms without the harness's 0.814 ms  
event: churn 1000 2 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 2: events 2-2; callback-thread CPU 25.732 ms without the harness's 0.786 ms  
event: churn 1000 3 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 3: events 3-3; callback-thread CPU 22.937 ms without the harness's 0.743 ms  
event: churn 1000 4 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 4: events 4-4; callback-thread CPU 25.555 ms without the harness's 0.755 ms  
event: churn 1000 5 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 5: events 5-5; callback-thread CPU 26.324 ms without the harness's 0.793 ms  
event: churn 1000 6 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 6: events 6-6; callback-thread CPU 23.025 ms without the harness's 0.730 ms  
event: churn 1000 7 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 7: events 7-7; callback-thread CPU 26.206 ms without the harness's 0.744 ms  
event: churn 1000 8 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 8: events 8-8; callback-thread CPU 27.503 ms without the harness's 0.753 ms  
event: churn 1000 9 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 9: events 9-9; callback-thread CPU 25.794 ms without the harness's 0.728 ms  
event: churn 1000 10 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 10: events 10-10; callback-thread CPU 26.552 ms without the harness's 0.792 ms  
event: churn 1000 11 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 11: events 11-11; callback-thread CPU 24.957 ms without the harness's 0.898 ms  
event: churn 1000 12 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 12: events 12-12; callback-thread CPU 23.282 ms without the harness's 0.808 ms  
event: churn 1000 13 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 13: events 13-13; callback-thread CPU 23.317 ms without the harness's 0.780 ms  
event: churn 1000 14 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 14: events 14-14; callback-thread CPU 23.066 ms without the harness's 0.795 ms  
event: churn 1000 15 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 15: events 15-15; callback-thread CPU 25.979 ms without the harness's 0.790 ms  
event: churn 1000 16 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 16: events 16-16; callback-thread CPU 27.814 ms without the harness's 0.770 ms  
event: churn 1000 17 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 17: events 17-17; callback-thread CPU 22.809 ms without the harness's 0.733 ms  
event: churn 1000 18 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 18: events 18-18; callback-thread CPU 26.050 ms without the harness's 0.729 ms  
event: churn 1000 19 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 1: events 19-19; callback-thread CPU 26.936 ms without the harness's 0.834 ms  
event: churn 1000 20 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 2: events 20-20; callback-thread CPU 23.415 ms without the harness's 4.206 ms  
event: churn 1000 21 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 3: events 21-21; callback-thread CPU 23.288 ms without the harness's 0.803 ms  
event: churn 1000 22 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 4: events 22-22; callback-thread CPU 26.744 ms without the harness's 0.837 ms  
event: churn 1000 23 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 5: events 23-23; callback-thread CPU 29.567 ms without the harness's 0.743 ms  
event: churn 1000 24 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 6: events 24-24; callback-thread CPU 22.937 ms without the harness's 3.896 ms  
event: churn 1000 25 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 7: events 25-25; callback-thread CPU 23.206 ms without the harness's 0.780 ms  
event: churn 1000 26 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 8: events 26-26; callback-thread CPU 29.206 ms without the harness's 0.764 ms  
event: churn 1000 27 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 9: events 27-27; callback-thread CPU 25.661 ms without the harness's 0.743 ms  
event: churn 1000 28 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 10: events 28-28; callback-thread CPU 23.176 ms without the harness's 3.940 ms  
event: churn 1000 29 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 11: events 29-29; callback-thread CPU 23.347 ms without the harness's 0.778 ms  
event: churn 1000 30 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 12: events 30-30; callback-thread CPU 27.392 ms without the harness's 0.736 ms  
event: churn 1000 31 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 13: events 31-31; callback-thread CPU 25.864 ms without the harness's 0.785 ms  
event: churn 1000 32 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 14: events 32-32; callback-thread CPU 23.303 ms without the harness's 3.742 ms  
event: churn 1000 33 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 15: events 33-33; callback-thread CPU 22.921 ms without the harness's 0.735 ms  
event: churn 1000 34 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 16: events 34-34; callback-thread CPU 26.189 ms without the harness's 0.783 ms  
event: churn 1000 35 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 17: events 35-35; callback-thread CPU 27.937 ms without the harness's 0.750 ms  
event: churn 1000 36 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 18: events 36-36; callback-thread CPU 22.915 ms without the harness's 3.864 ms  
event: churn 1000 37 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 19: events 37-37; callback-thread CPU 23.313 ms without the harness's 0.789 ms  
event: churn 1000 38 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 20: events 38-38; callback-thread CPU 27.682 ms without the harness's 0.741 ms  
event: churn 1000 39 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 21: events 39-39; callback-thread CPU 25.911 ms without the harness's 0.783 ms  
event: churn 1000 40 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 22: events 40-40; callback-thread CPU 29.148 ms without the harness's 0.748 ms  
event: churn 1000 41 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 23: events 41-41; callback-thread CPU 22.988 ms without the harness's 0.731 ms  
event: churn 1000 42 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 24: events 42-42; callback-thread CPU 26.400 ms without the harness's 0.817 ms  
event: churn 1000 43 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 19: events 43-43; callback-thread CPU 22.818 ms without the harness's 0.736 ms  
event: churn 1000 44 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 20: events 44-44; callback-thread CPU 25.699 ms without the harness's 0.861 ms  
event: churn 1000 45 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 21: events 45-45; callback-thread CPU 27.136 ms without the harness's 0.764 ms  
event: churn 1000 46 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 22: events 46-46; callback-thread CPU 25.755 ms without the harness's 0.851 ms  
event: churn 1000 47 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 23: events 47-47; callback-thread CPU 29.048 ms without the harness's 0.741 ms  
event: churn 1000 48 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 24: events 48-48; callback-thread CPU 22.960 ms without the harness's 3.599 ms  
event: churn 1000 49 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 25: events 49-49; callback-thread CPU 23.018 ms without the harness's 0.860 ms  
event: churn 1000 50 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 26: events 50-50; callback-thread CPU 22.896 ms without the harness's 0.780 ms  
event: churn 1000 51 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 27: events 51-51; callback-thread CPU 22.971 ms without the harness's 0.734 ms  
event: churn 1000 52 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 28: events 52-52; callback-thread CPU 25.820 ms without the harness's 0.786 ms  
event: churn 1000 53 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 29: events 53-53; callback-thread CPU 27.893 ms without the harness's 0.762 ms  
event: churn 1000 54 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 30: events 54-54; callback-thread CPU 22.901 ms without the harness's 0.737 ms  
event: churn 1000 55 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 31: events 55-55; callback-thread CPU 26.055 ms without the harness's 0.727 ms  
event: churn 1000 56 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 32: events 56-56; callback-thread CPU 27.593 ms without the harness's 0.757 ms  
event: churn 1000 57 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 33: events 57-57; callback-thread CPU 25.746 ms without the harness's 0.731 ms  
event: churn 1000 58 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 34: events 58-58; callback-thread CPU 26.692 ms without the harness's 0.802 ms  
event: churn 1000 59 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 35: events 59-59; callback-thread CPU 23.177 ms without the harness's 0.854 ms  
event: churn 1000 60 churn: size 1000, settled, server; list 1000 (0 removed, 0 structural), 1000 without metadata changes; callback; 730471 bytes  
step: churn 1000 churn 36: events 60-60; callback-thread CPU 23.045 ms without the harness's 0.783 ms  
event: churn 1000 61 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 25: events 61-61; callback-thread CPU 26.468 ms without the harness's 0.772 ms  
event: churn 1000 62 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 26: events 62-62; callback-thread CPU 28.137 ms without the harness's 0.792 ms  
event: churn 1000 63 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 27: events 63-63; callback-thread CPU 23.081 ms without the harness's 3.914 ms  
event: churn 1000 64 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 28: events 64-64; callback-thread CPU 23.257 ms without the harness's 0.817 ms  
event: churn 1000 65 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 29: events 65-65; callback-thread CPU 27.754 ms without the harness's 0.734 ms  
event: churn 1000 66 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 30: events 66-66; callback-thread CPU 25.832 ms without the harness's 0.793 ms  
event: churn 1000 67 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 31: events 67-67; callback-thread CPU 29.039 ms without the harness's 0.750 ms  
event: churn 1000 68 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 32: events 68-68; callback-thread CPU 22.903 ms without the harness's 0.760 ms  
event: churn 1000 69 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 33: events 69-69; callback-thread CPU 26.214 ms without the harness's 0.809 ms  
event: churn 1000 70 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 34: events 70-70; callback-thread CPU 27.968 ms without the harness's 0.743 ms  
event: churn 1000 71 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 35: events 71-71; callback-thread CPU 26.096 ms without the harness's 0.764 ms  
event: churn 1000 72 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 36: events 72-72; callback-thread CPU 23.214 ms without the harness's 0.799 ms  
event: churn 1000 73 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 37: events 73-73; callback-thread CPU 29.102 ms without the harness's 0.777 ms  
event: churn 1000 74 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 38: events 74-74; callback-thread CPU 25.725 ms without the harness's 0.738 ms  
event: churn 1000 75 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 39: events 75-75; callback-thread CPU 26.251 ms without the harness's 0.776 ms  
event: churn 1000 76 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 40: events 76-76; callback-thread CPU 23.263 ms without the harness's 0.779 ms  
event: churn 1000 77 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 41: events 77-77; callback-thread CPU 27.113 ms without the harness's 0.752 ms  
event: churn 1000 78 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 42: events 78-78; callback-thread CPU 26.004 ms without the harness's 0.777 ms  
event: churn 1000 79 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 43: events 79-79; callback-thread CPU 28.898 ms without the harness's 0.740 ms  
event: churn 1000 80 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 44: events 80-80; callback-thread CPU 22.945 ms without the harness's 0.724 ms  
event: churn 1000 81 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 45: events 81-81; callback-thread CPU 26.268 ms without the harness's 0.748 ms  
event: churn 1000 82 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 46: events 82-82; callback-thread CPU 27.917 ms without the harness's 0.757 ms  
event: churn 1000 83 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 47: events 83-83; callback-thread CPU 25.931 ms without the harness's 0.797 ms  
event: churn 1000 84 trickle: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 730471 bytes  
step: churn 1000 trickle 48: events 84-84; callback-thread CPU 23.284 ms without the harness's 0.789 ms  
queryFrames: churn-1000: full; full 85, changes-only 0, not raised 0, skipped callbacks 0  
event: network 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 732471 bytes  
event: network 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 1: events 1-1; callback-thread CPU 0.863 ms without the harness's 0.284 ms  
event: network 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 1: events 2-2; callback-thread CPU 0.311 ms without the harness's 0.060 ms  
event: network 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 1: events 3-3; callback-thread CPU 23.255 ms without the harness's 0.782 ms  
event: network 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 2: events 4-4; callback-thread CPU 0.172 ms without the harness's 0.051 ms  
event: network 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 2: events 5-5; callback-thread CPU 0.220 ms without the harness's 0.063 ms  
event: network 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 2: events 6-6; callback-thread CPU 26.293 ms without the harness's 0.793 ms  
event: network 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 3: events 7-7; callback-thread CPU 0.167 ms without the harness's 0.052 ms  
event: network 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 3: events 8-8; callback-thread CPU 0.238 ms without the harness's 0.069 ms  
event: network 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 3: events 9-9; callback-thread CPU 26.853 ms without the harness's 0.822 ms  
event: network 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 4: events 10-10; callback-thread CPU 0.175 ms without the harness's 0.057 ms  
event: network 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 4: events 11-11; callback-thread CPU 0.216 ms without the harness's 0.059 ms  
event: network 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 4: events 12-12; callback-thread CPU 23.325 ms without the harness's 0.768 ms  
event: network 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 offline 5: events 13-13; callback-thread CPU 0.184 ms without the harness's 0.060 ms  
event: network 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; no callback  
step: network 1000 online 5: events 14-14; callback-thread CPU 0.216 ms without the harness's 0.072 ms  
event: network 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 732471 bytes  
step: network 1000 update 5: events 15-15; callback-thread CPU 23.318 ms without the harness's 0.783 ms  
queryFrames: network-1000: full; full 6, changes-only 0, not raised 0, skipped callbacks 0  
event: network-metadata 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 741471 bytes  
event: network-metadata 1000 1 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 1: events 1-1; callback-thread CPU 69.927 ms without the harness's 1.760 ms  
event: network-metadata 1000 2 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 1: events 2-2; callback-thread CPU 26.281 ms without the harness's 0.830 ms  
event: network-metadata 1000 3 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 1: events 3-3; callback-thread CPU 23.359 ms without the harness's 0.792 ms  
event: network-metadata 1000 4 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 2: events 4-4; callback-thread CPU 22.757 ms without the harness's 0.717 ms  
event: network-metadata 1000 5 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 2: events 5-5; callback-thread CPU 26.298 ms without the harness's 0.765 ms  
event: network-metadata 1000 6 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 2: events 6-6; callback-thread CPU 23.431 ms without the harness's 3.711 ms  
event: network-metadata 1000 7 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 3: events 7-7; callback-thread CPU 22.713 ms without the harness's 0.756 ms  
event: network-metadata 1000 8 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 3: events 8-8; callback-thread CPU 26.416 ms without the harness's 0.772 ms  
event: network-metadata 1000 9 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 3: events 9-9; callback-thread CPU 28.350 ms without the harness's 0.749 ms  
event: network-metadata 1000 10 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 4: events 10-10; callback-thread CPU 22.840 ms without the harness's 0.718 ms  
event: network-metadata 1000 11 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 4: events 11-11; callback-thread CPU 26.033 ms without the harness's 0.833 ms  
event: network-metadata 1000 12 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 4: events 12-12; callback-thread CPU 28.612 ms without the harness's 0.740 ms  
event: network-metadata 1000 13 offline: size 1000, settled, cache; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 offline 5: events 13-13; callback-thread CPU 22.860 ms without the harness's 0.706 ms  
event: network-metadata 1000 14 online: size 1000, settled, server; list 0 (0 removed, 0 structural), 0 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 online 5: events 14-14; callback-thread CPU 26.047 ms without the harness's 0.837 ms  
event: network-metadata 1000 15 update: size 1000, settled, server; list 1 (0 removed, 0 structural), 1 without metadata changes; callback; 741471 bytes  
step: network-metadata 1000 update 5: events 15-15; callback-thread CPU 26.188 ms without the harness's 0.792 ms  
queryFrames: network-metadata-1000: full; full 16, changes-only 0, not raised 0, skipped callbacks 0  
event: limit 1000 0 initial: size 1000, settled, server; list 1000 (0 removed, 1000 structural), 1000 without metadata changes; callback; 730471 bytes  
event: limit 1000 1 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730487 bytes  
step: limit 1000 enter-1 1: events 1-1; callback-thread CPU 24.906 ms without the harness's 0.760 ms  
event: limit 1000 2 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730507 bytes  
step: limit 1000 enter-1 2: events 2-2; callback-thread CPU 26.798 ms without the harness's 0.792 ms  
event: limit 1000 3 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730527 bytes  
step: limit 1000 enter-1 3: events 3-3; callback-thread CPU 23.363 ms without the harness's 0.786 ms  
event: limit 1000 4 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730547 bytes  
step: limit 1000 enter-1 4: events 4-4; callback-thread CPU 26.868 ms without the harness's 0.791 ms  
event: limit 1000 5 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730561 bytes  
step: limit 1000 enter-1 5: events 5-5; callback-thread CPU 26.383 ms without the harness's 0.807 ms  
event: limit 1000 6 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730575 bytes  
step: limit 1000 enter-1 6: events 6-6; callback-thread CPU 32.059 ms without the harness's 0.884 ms  
event: limit 1000 7 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730589 bytes  
step: limit 1000 enter-1 7: events 7-7; callback-thread CPU 23.096 ms without the harness's 0.730 ms  
event: limit 1000 8 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730607 bytes  
step: limit 1000 enter-1 8: events 8-8; callback-thread CPU 26.417 ms without the harness's 0.728 ms  
event: limit 1000 9 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730623 bytes  
step: limit 1000 enter-1 9: events 9-9; callback-thread CPU 25.983 ms without the harness's 0.782 ms  
event: limit 1000 10 enter-1: size 1000, settled, server; list 2 (1 removed, 2 structural), 2 without metadata changes; callback; 730643 bytes  
step: limit 1000 enter-1 10: events 10-10; callback-thread CPU 29.879 ms without the harness's 0.831 ms  
event: limit 1000 11 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 731499 bytes  
step: limit 1000 enter-50 1: events 11-11; callback-thread CPU 23.071 ms without the harness's 0.739 ms  
event: limit 1000 12 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 732359 bytes  
step: limit 1000 enter-50 2: events 12-12; callback-thread CPU 26.351 ms without the harness's 0.794 ms  
event: limit 1000 13 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 733202 bytes  
step: limit 1000 enter-50 3: events 13-13; callback-thread CPU 27.777 ms without the harness's 0.764 ms  
event: limit 1000 14 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 733994 bytes  
step: limit 1000 enter-50 4: events 14-14; callback-thread CPU 26.070 ms without the harness's 0.831 ms  
event: limit 1000 15 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 734881 bytes  
step: limit 1000 enter-50 5: events 15-15; callback-thread CPU 23.520 ms without the harness's 6.131 ms  
event: limit 1000 16 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 735693 bytes  
step: limit 1000 enter-50 6: events 16-16; callback-thread CPU 23.044 ms without the harness's 0.724 ms  
event: limit 1000 17 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 736451 bytes  
step: limit 1000 enter-50 7: events 17-17; callback-thread CPU 23.291 ms without the harness's 0.771 ms  
event: limit 1000 18 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 737361 bytes  
step: limit 1000 enter-50 8: events 18-18; callback-thread CPU 25.995 ms without the harness's 0.784 ms  
event: limit 1000 19 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 738068 bytes  
step: limit 1000 enter-50 9: events 19-19; callback-thread CPU 28.493 ms without the harness's 0.766 ms  
event: limit 1000 20 enter-50: size 1000, settled, server; list 100 (50 removed, 100 structural), 100 without metadata changes; callback; 738970 bytes  
step: limit 1000 enter-50 10: events 20-20; callback-thread CPU 25.980 ms without the harness's 0.744 ms  
queryFrames: limit-1000: full; full 21, changes-only 0, not raised 0, skipped callbacks 0  
outcome: completed

launchId: cabdf606708d430ebca788116ca337af  
commit: ec769abc28f28e00523412be1c3e9e40b20abac6  
mode: peerless  
emulator: 192.168.0.102:8281  
device: iPhone SE (iPhone12,8), iOS 27.2.1  
outcome: done  
build args: none  
host load before:  1:26  up 7 days,  4:48, 1 user, load averages: 124.23 102.76 63.12  
host load after:  1:29  up 7 days,  4:50, 1 user, load averages: 57.81 80.53 60.16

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
| warmup | 10 | initial | 1 | 440 | 1.8 [1.8–1.8] | 1.8 [1.8–1.8] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 2.5 [0.9–2.6] | 2.5 [0.9–2.6] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 32 |
| query | 10 | initial | 1 | 440 | 1.8 [1.8–1.8] | 1.8 [1.8–1.8] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 2.6 [2.6–2.6] | 2.6 [2.6–2.6] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 29 |
| query | 10 | update | 16 | 440 | 1.3 [1.1–2.0] | 1.3 [1.1–2.0] | 0.0 [0.0–0.0] | 0 | 36 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 15 |
| query | 100 | initial | 1 | 4400 | 7.9 [7.9–7.9] | 7.9 [7.9–7.9] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 7.6 [7.2–7.7] | 7.6 [7.2–7.7] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 56 |
| query | 100 | update | 16 | 4400 | 4.3 [3.4–5.4] | 4.3 [3.4–5.4] | 0.0 [0.0–0.0] | 0 | 345 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 26 |
| query | 500 | initial | 1 | 22000 | 14.0 [14.0–14.0] | 14.0 [14.0–14.0] | 0.0 [0.0–0.0] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 17.1 [15.5–18.2] | 17.1 [15.5–18.2] | 0.0 [0.0–0.0] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 108 |
| query | 500 | update | 16 | 22000 | 11.5 [11.4–14.5] | 11.5 [11.4–13.8] | 0.0 [0.0–2.6] | 0 | 1724 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 62 |
| query | 1000 | initial | 1 | 44000 | 22.7 [22.7–22.7] | 22.7 [22.7–22.7] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 22.7 [22.6–23.3] | 22.7 [22.6–23.3] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 147 |
| query | 1000 | update | 16 | 44000 | 25.8 [22.9–26.4] | 25.8 [22.9–26.4] | 2.8 [0.0–3.2] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 117 |
| document | 1 | initial | 1 | 44 | 0.5 [0.5–0.5] | 0.4 [0.4–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 7.0 [7.0–7.0] | 2.0 [2.0–2.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.4 [0.2–0.4] | 0.4 [0.2–0.4] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 20 |
| document | 1 | update | 45 | 44 | 0.4 [0.1–0.6] | 0.4 [0.1–0.5] | 0.0 [0.0–0.0] | 0 | 5 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 12 |
| bulk | 1000 | initial | 1 | 44000 | 22.6 [22.6–22.6] | 22.6 [22.6–22.6] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| bulk | 1000 | update-250 | 20 | 44000 | 25.8 [22.7–27.9] | 25.8 [22.7–27.9] | 2.8 [0.0–4.7] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 139 |
| bulk | 1000 | update-750 | 20 | 44000 | 25.3 [22.6–27.2] | 25.3 [22.6–27.2] | 2.6 [0.0–4.3] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 178 |
| bulk | 1000 | update-1000 | 20 | 44000 | 25.7 [22.6–30.2] | 25.7 [22.6–28.8] | 2.8 [0.0–5.8] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 201 |
| local | 1000 | initial | 1 | 44000 | 22.6 [22.6–22.6] | 22.6 [22.6–22.6] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| local | 1000 | write-1 | 10 | 44000 | 26.3 [23.9–59.1] | 26.3 [23.9–59.0] | 1.3 [0.0–5.9] | 0 | 3449 | 0.0 [0.0–0.0] | 8.0 [8.0–9.0] | 2.0 [2.0–3.0] |  |
| local | 1000 | write-50 | 10 | 44000 | 26.5 [23.3–44.4] | 26.5 [23.3–44.4] | 2.7 [0.0–4.4] | 1 | 3449 | 0.0 [0.0–0.0] | 57.0 [31.0–81.0] | 51.0 [25.0–75.0] |  |
| local | 1000 | write-250 | 10 | 44000 | 27.9 [23.7–34.3] | 27.8 [23.7–30.8] | 3.8 [0.0–6.8] | 1 | 3449 | 0.0 [0.0–0.0] | 213.0 [105.0–257.0] | 207.0 [99.0–251.0] |  |
| local | 1000 | write-750 | 10 | 44000 | 25.5 [23.6–26.4] | 25.4 [23.6–26.3] | 1.7 [0.0–2.6] | 1 | 3449 | 0.0 [0.0–0.0] | 122.5 [25.0–212.0] | 116.5 [19.0–206.0] |  |
| local-metadata | 1000 | initial | 1 | 44000 | 22.7 [22.7–22.7] | 22.7 [22.7–22.7] | 0.0 [0.0–0.0] | 0 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| local-metadata | 1000 | write-1 | 10 | 44000 | 25.6 [22.6–55.9] | 25.6 [22.6–55.9] | 1.3 [0.0–4.6] | 0 | 3464 | 0.0 [0.0–0.0] | 8.0 [8.0–8.0] | 2.0 [2.0–2.0] |  |
| local-metadata | 1000 | ack-1 | 10 | 44000 | 26.2 [22.7–30.8] | 26.2 [22.7–29.1] | 3.0 [0.0–6.1] | 1 | 3464 | 0.0 [0.0–0.0] | 7.0 [6.0–8.0] | 1.0 [0.0–2.0] |  |
| local-metadata | 1000 | write-50 | 10 | 44000 | 28.3 [23.2–40.4] | 28.3 [23.2–40.4] | 3.5 [0.0–6.9] | 1 | 3464 | 0.0 [0.0–0.0] | 57.0 [57.0–57.0] | 51.0 [51.0–51.0] |  |
| local-metadata | 1000 | ack-50 | 10 | 44000 | 25.5 [22.7–27.5] | 25.5 [22.7–27.5] | 2.8 [0.0–4.6] | 1 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–57.0] | 0.0 [0.0–51.0] |  |
| local-metadata | 1000 | write-250 | 10 | 44000 | 26.1 [23.8–29.7] | 26.1 [23.8–29.6] | 2.2 [0.0–5.4] | 1 | 3464 | 0.0 [0.0–0.0] | 181.0 [23.0–257.0] | 175.0 [17.0–251.0] |  |
| local-metadata | 1000 | ack-250 | 10 | 44000 | 26.1 [22.7–31.5] | 26.0 [22.7–28.7] | 3.1 [0.0–5.6] | 1 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–54.0] | 0.0 [0.0–48.0] |  |
| local-metadata | 1000 | write-750 | 10 | 44000 | 25.5 [23.7–30.7] | 25.3 [23.7–26.7] | 1.6 [0.0–3.0] | 1 | 3464 | 0.0 [0.0–0.0] | 171.5 [32.0–227.0] | 165.5 [26.0–221.0] |  |
| local-metadata | 1000 | ack-750 | 10 | 44000 | 25.4 [22.6–26.2] | 25.4 [22.6–26.2] | 2.7 [0.0–3.2] | 1 | 3464 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | initial | 1 | 44000 | 22.6 [22.6–22.6] | 22.6 [22.6–22.6] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| churn | 1000 | churn | 36 | 44000 | 25.2 [22.3–28.5] | 25.2 [22.3–28.5] | 2.5 [0.0–5.6] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| churn | 1000 | trickle | 48 | 44000 | 25.6 [22.6–30.1] | 25.6 [22.6–29.2] | 2.8 [0.0–6.3] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network | 1000 | initial | 1 | 44000 | 22.5 [22.5–22.5] | 22.5 [22.5–22.5] | 0.0 [0.0–0.0] | 0 | 3456 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| network | 1000 | update | 5 | 44000 | 23.0 [22.9–26.5] | 23.0 [22.9–26.5] | 0.0 [0.0–3.4] | 0 | 3456 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 109 |
| network-metadata | 1000 | initial | 1 | 44000 | 22.6 [22.6–22.6] | 22.6 [22.6–22.6] | 0.0 [0.0–0.0] | 0 | 3472 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 1.0 [1.0–1.0] |  |
| network-metadata | 1000 | offline | 5 | 44000 | 22.5 [22.4–68.8] | 22.5 [22.4–68.8] | 0.0 [0.0–0.0] | 0 | 3472 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | online | 5 | 44000 | 25.9 [25.7–26.1] | 25.9 [25.7–26.1] | 2.9 [2.8–3.0] | 1 | 3472 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| network-metadata | 1000 | update | 5 | 44000 | 25.8 [23.0–28.2] | 25.8 [23.0–28.2] | 2.6 [0.0–5.0] | 1 | 3472 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] | 117 |
| limit | 1000 | initial | 1 | 44000 | 22.5 [22.5–22.5] | 22.5 [22.5–22.5] | 0.0 [0.0–0.0] | 0 | 3449 | 0.0 [0.0–0.0] | 8.0 [8.0–8.0] | 3.0 [3.0–3.0] |  |
| limit | 1000 | enter-1 | 10 | 44000 | 26.1 [22.7–31.7] | 26.1 [22.7–31.7] | 3.0 [0.0–8.6] | 1 | 3449 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |
| limit | 1000 | enter-50 | 10 | 44000 | 25.6 [22.6–31.1] | 25.6 [22.6–28.0] | 2.6 [0.0–5.2] | 1 | 3461 | 0.0 [0.0–0.0] | 6.0 [6.0–6.0] | 0.0 [0.0–0.0] |  |

## Where the time goes (Peerless: Objective-C side vs .NET side)

Medians. *ObjC→.NET* runs from the Objective-C callback's entry to entry into .NET: encoding and the
call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | ObjC encode ms | ObjC encode CPU ms | of which snapshot.data ms | ObjC→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.40 | 1.40 | 0.77 | 1.41 | 0.36 | 1.77 |
| warmup | 10 | update, after a settle | 7.1 | 2.02 | 2.02 | 1.17 | 2.03 | 0.50 | 2.53 |
| query | 10 | initial | 7.0 | 1.37 | 1.37 | 0.76 | 1.38 | 0.38 | 1.76 |
| query | 10 | update, after a settle | 7.0 | 2.05 | 2.05 | 1.17 | 2.06 | 0.51 | 2.57 |
| query | 10 | update | 7.0 | 1.06 | 1.04 | 0.59 | 1.07 | 0.28 | 1.30 |
| query | 100 | initial | 70.8 | 6.98 | 6.98 | 3.95 | 6.99 | 0.95 | 7.94 |
| query | 100 | update, after a settle | 70.8 | 6.37 | 6.35 | 3.51 | 6.38 | 1.17 | 7.57 |
| query | 100 | update | 70.8 | 3.67 | 3.67 | 2.06 | 3.68 | 0.63 | 4.29 |
| query | 500 | initial | 355.9 | 11.70 | 11.70 | 6.20 | 11.70 | 2.29 | 13.99 |
| query | 500 | update, after a settle | 355.9 | 14.37 | 14.37 | 8.10 | 14.38 | 2.65 | 17.11 |
| query | 500 | update | 355.9 | 9.56 | 9.56 | 5.06 | 9.56 | 1.92 | 11.52 |
| query | 1000 | initial | 713.4 | 18.96 | 18.96 | 9.97 | 18.96 | 3.74 | 22.71 |
| query | 1000 | update, after a settle | 713.4 | 18.93 | 18.93 | 10.01 | 18.94 | 3.76 | 22.69 |
| query | 1000 | update | 713.4 | 18.92 | 18.92 | 10.02 | 18.93 | 6.79 | 25.80 |
| document | 1 | initial | 0.7 | 0.29 | 0.29 | 0.15 | 0.30 | 0.15 | 0.45 |
| document | 1 | update, after a settle | 0.7 | 0.28 | 0.28 | 0.16 | 0.29 | 0.09 | 0.38 |
| document | 1 | update | 0.7 | 0.27 | 0.27 | 0.15 | 0.27 | 0.08 | 0.36 |
| bulk | 1000 | initial | 712.4 | 18.82 | 18.82 | 9.90 | 18.82 | 3.73 | 22.56 |
| bulk | 1000 | update-250 | 712.4 | 18.90 | 18.90 | 10.03 | 18.91 | 6.91 | 25.81 |
| bulk | 1000 | update-750 | 712.4 | 18.80 | 18.80 | 9.95 | 18.80 | 6.57 | 25.34 |
| bulk | 1000 | update-1000 | 712.4 | 18.76 | 18.77 | 9.91 | 18.77 | 6.93 | 25.72 |
| local | 1000 | initial | 713.4 | 18.82 | 18.82 | 9.89 | 18.82 | 3.78 | 22.60 |
| local | 1000 | write-1 | 713.4 | 19.98 | 19.99 | 10.85 | 19.99 | 6.64 | 26.26 |
| local | 1000 | write-50 | 713.4 | 19.29 | 19.29 | 10.06 | 19.29 | 7.13 | 26.46 |
| local | 1000 | write-250 | 713.4 | 19.91 | 19.91 | 10.34 | 19.91 | 7.92 | 27.93 |
| local | 1000 | write-750 | 713.4 | 19.77 | 19.77 | 10.15 | 19.78 | 5.74 | 25.52 |
| local-metadata | 1000 | initial | 722.1 | 18.87 | 18.87 | 9.84 | 18.87 | 3.81 | 22.68 |
| local-metadata | 1000 | write-1 | 722.1 | 18.78 | 18.78 | 9.87 | 18.78 | 5.85 | 25.59 |
| local-metadata | 1000 | ack-1 | 722.1 | 18.89 | 18.90 | 9.99 | 18.90 | 7.25 | 26.16 |
| local-metadata | 1000 | write-50 | 722.1 | 19.46 | 19.46 | 10.16 | 19.47 | 7.79 | 28.34 |
| local-metadata | 1000 | ack-50 | 722.1 | 18.91 | 18.91 | 10.01 | 18.92 | 6.67 | 25.55 |
| local-metadata | 1000 | write-250 | 722.1 | 19.97 | 19.97 | 10.36 | 19.97 | 6.14 | 26.11 |
| local-metadata | 1000 | ack-250 | 722.1 | 18.95 | 18.96 | 10.03 | 18.96 | 7.17 | 26.12 |
| local-metadata | 1000 | write-750 | 722.1 | 19.79 | 19.79 | 10.13 | 19.79 | 5.66 | 25.47 |
| local-metadata | 1000 | ack-750 | 722.1 | 18.82 | 18.82 | 9.90 | 18.82 | 6.63 | 25.43 |
| churn | 1000 | initial | 713.4 | 18.76 | 18.76 | 9.90 | 18.76 | 3.88 | 22.64 |
| churn | 1000 | churn | 713.4 | 18.68 | 18.68 | 9.83 | 18.69 | 6.55 | 25.20 |
| churn | 1000 | trickle | 713.4 | 18.80 | 18.81 | 9.97 | 18.81 | 6.81 | 25.63 |
| network | 1000 | initial | 715.3 | 18.76 | 18.76 | 9.83 | 18.76 | 3.76 | 22.53 |
| network | 1000 | update | 715.3 | 18.88 | 18.88 | 10.01 | 18.89 | 4.11 | 23.00 |
| network-metadata | 1000 | initial | 724.1 | 18.85 | 18.85 | 9.94 | 18.85 | 3.77 | 22.62 |
| network-metadata | 1000 | offline | 724.1 | 18.74 | 18.74 | 9.88 | 18.74 | 3.80 | 22.54 |
| network-metadata | 1000 | online | 724.1 | 18.90 | 18.90 | 10.00 | 18.90 | 7.02 | 25.94 |
| network-metadata | 1000 | update | 724.1 | 18.90 | 18.90 | 9.98 | 18.90 | 6.86 | 25.83 |
| limit | 1000 | initial | 713.4 | 18.78 | 18.78 | 9.89 | 18.79 | 3.76 | 22.54 |
| limit | 1000 | enter-1 | 713.4 | 18.84 | 18.84 | 10.00 | 18.84 | 7.18 | 26.05 |
| limit | 1000 | enter-50 | 718.1 | 18.91 | 18.91 | 10.04 | 18.91 | 6.74 | 25.63 |

Callbacks off the main thread: 0. Partial snapshots skipped: 0.

## Settled peers (after forced GC, finalizers and a main-queue turn, three times)

| phase | docs | point | peer table entries | with a live peer | managed heap KiB | largest peer kinds |
|---|---:|---|---:|---:|---:|---|
| warmup | 10 | before-listen | 5 | 5 | 712 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| warmup | 10 | after-initial | 6 | 6 | 853 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-1 | 6 | 6 | 708 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-2 | 6 | 6 | 798 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-update-3 | 6 | 6 | 691 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| warmup | 10 | after-remove | 5 | 5 | 701 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | before-listen | 5 | 5 | 671 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 10 | after-initial | 6 | 6 | 799 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-5 | 6 | 6 | 702 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-10 | 6 | 6 | 708 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-15 | 6 | 6 | 708 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-update-20 | 6 | 6 | 724 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 10 | after-remove | 5 | 5 | 750 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | before-listen | 5 | 5 | 813 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 100 | after-initial | 6 | 6 | 1616 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-5 | 6 | 6 | 1328 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-10 | 6 | 6 | 1312 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-15 | 6 | 6 | 1312 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-update-20 | 6 | 6 | 1312 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 100 | after-remove | 5 | 5 | 1322 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | before-listen | 5 | 5 | 870 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 500 | after-initial | 6 | 6 | 4632 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-5 | 6 | 6 | 4084 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-10 | 6 | 6 | 4100 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-15 | 6 | 6 | 4109 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-update-20 | 6 | 6 | 4101 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 500 | after-remove | 5 | 5 | 4127 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | before-listen | 5 | 5 | 1012 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| query | 1000 | after-initial | 6 | 6 | 8495 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-5 | 6 | 6 | 7548 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-10 | 6 | 6 | 7548 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-15 | 6 | 6 | 7548 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-update-20 | 6 | 6 | 7548 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| query | 1000 | after-remove | 5 | 5 | 7574 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | before-listen | 5 | 5 | 647 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| document | 1 | after-initial | 6 | 6 | 710 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-12 | 6 | 6 | 658 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-24 | 6 | 6 | 682 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-36 | 6 | 6 | 659 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-update-48 | 6 | 6 | 651 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 DocumentReference |
| document | 1 | after-remove | 5 | 5 | 702 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | before-listen | 5 | 5 | 1038 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| bulk | 1000 | after-initial | 6 | 6 | 8537 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-5 | 6 | 6 | 8903 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-10 | 6 | 6 | 8911 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-15 | 6 | 6 | 8945 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-20 | 6 | 6 | 8945 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-25 | 6 | 6 | 9009 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-30 | 6 | 6 | 9022 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-35 | 6 | 6 | 9029 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-40 | 6 | 6 | 9021 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-45 | 6 | 6 | 9093 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-50 | 6 | 6 | 9101 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-55 | 6 | 6 | 9094 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-update-60 | 6 | 6 | 9094 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| bulk | 1000 | after-remove | 5 | 5 | 9104 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | before-listen | 5 | 5 | 1097 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local | 1000 | after-initial | 6 | 6 | 8607 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-20 | 6 | 6 | 9239 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-40 | 6 | 6 | 9268 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-60 | 6 | 6 | 9511 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-step-80 | 6 | 6 | 9755 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local | 1000 | after-remove | 6 | 6 | 9785 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | before-listen | 5 | 5 | 1215 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| local-metadata | 1000 | after-initial | 6 | 6 | 8772 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-20 | 6 | 6 | 9332 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-40 | 6 | 6 | 9363 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-60 | 6 | 6 | 9424 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-step-80 | 6 | 6 | 9522 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| local-metadata | 1000 | after-remove | 6 | 6 | 9528 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | before-listen | 5 | 5 | 1199 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| churn | 1000 | after-initial | 6 | 6 | 8732 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-42 | 6 | 6 | 8999 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-step-84 | 6 | 6 | 8990 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| churn | 1000 | after-remove | 6 | 6 | 9003 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | before-listen | 5 | 5 | 1255 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network | 1000 | after-initial | 6 | 6 | 8781 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-step-15 | 6 | 6 | 9009 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network | 1000 | after-remove | 6 | 6 | 9006 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | before-listen | 5 | 5 | 1237 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| network-metadata | 1000 | after-initial | 6 | 6 | 8809 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-step-15 | 6 | 6 | 9024 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| network-metadata | 1000 | after-remove | 6 | 6 | 9029 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 CollectionReference |
| limit | 1000 | before-listen | 5 | 5 | 1198 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore |
| limit | 1000 | after-initial | 6 | 6 | 8739 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-10 | 6 | 6 | 9017 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-step-20 | 6 | 6 | 9187 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
| limit | 1000 | after-remove | 6 | 6 | 9157 | 1 AppDelegate; 1 SceneDelegate; 1 UILabel; 1 UIWindow; 1 Firestore; 1 Query |
