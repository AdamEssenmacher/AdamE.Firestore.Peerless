# iPad mini matrix on December 24, 2026

All 2,880 writes reached the listener across 18 cases. The app also completed five
offline and online cycles at each of four query sizes. See the [matrix](ipad-matrix.md)
for conversion times, latency, display intervals and process resources.

We used a signed Release NativeAOT build from
[bb13989](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/bb139895eab42974a17d8f5f14f96a74c100a1b8)
with .NET 11.0.1 and Firebase 12.18.0. The physical iPad mini (iPad16,1) ran iPadOS
27.2.1 in native Pad mode. The [matrix command](../../../docs/mobile-workloads.md#commands)
used `ipad`, `matrix` and `peerless` with a dedicated Firestore emulator on the LAN.
This measures a source build using project references. Staged package checks for #88
and real application checks for #87 remain separate.

## Ten writes per second

| Documents | Achieved Hz | Conversion p95 ms | Write to conversion p95 ms | Process allocation MiB/s |
|---:|---:|---:|---:|---:|
| 10 | 9.53 | 1.11 | 22.69 | 0.50 |
| 100 | 9.55 | 5.29 | 43.40 | 3.89 |
| 500 | 9.55 | 9.92 | 76.41 | 19.02 |
| 1,000 | 9.11 | 15.54 | 141.94 | 36.28 |

At 1,000 documents, p99 conversion took 17.62 ms. That exceeds one 60 Hz display
interval even before rendering. The display probe estimated seven missed intervals
across the matrix, all in the 1,000-document cases targeting one or five writes per
second. These probes measure scheduling. Real application rendering needs its own
test. Keep frequently changing lists small and page on demand.

## Resource observations and limits

After every update case the Apple peer table returned to five entries and the managed
heap settled below 696,000 bytes. Darwin malloc in-use bytes rose from 11,825,616
after the first case to 36,504,112 after the last, peaking at 44,185,168 in sampled
data. Each case used a new collection. This run cannot separate cache retention from
other native growth. Keep the resource investigation in #85 open.

The emulator host was heavily loaded. LAN latency, thermal state, display settings
and power mode were uncontrolled. Avoid ranking this single run against the
[phone results](../20261223-phones/README.md) from a different host load and commit.
