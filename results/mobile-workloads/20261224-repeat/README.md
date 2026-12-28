# Repeated phone listener lifetimes on December 24, 2026

Both phones delivered all 18,000 updates to **each** listener in six successive
cycles with 54 limited-query replacements per phone. The native heap after
settling increased every cycle on both devices. This remains an open
[resource investigation](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/85).
[Later runs](../20261228-repeat/README.md) compared new documents with the same ones.

| Phone | Active seconds | Settled native B, cycle 1 → 6 | Change B | Managed heap B, cycle 1 → 6 | Settled references |
|---|---:|---:|---:|---:|---:|
| [Pixel 9 Pro XL, API 37](Android.md) · [samples](Android.csv) | 3,641.18 | 15,394,480 → 15,805,984 | +411,504 | 467,912 → 479,536 | 86 JNI globals |
| [iPhone SE, iOS 27.2.1](iOS.md) · [samples](iOS.csv) | 3,693.68 | 4,400,240 → 6,603,088 | +2,202,848 | 633,248 → 632,984 | 5 Apple peers |

All six cycles finished with zero tracked registrations. Android had zero weak
global references and 24 surfaced peers after each removal settle. Active
native medians rose monotonically in cycles 2–6 as well. The two allocator
metrics cover different parts of each process and cannot be compared directly.

## What the controls show

On Android the first forced settle after idle added 129,872 bytes, in line with
the [earlier GC observations](../20261224-reversed-memory/README.md). The
remaining five forced settles all reduced the native counter. Growth across
cycles therefore needs an explanation beyond that first step. On the SE every
disposal and idle interval released memory, yet the subsequent settled levels
kept rising.

Each cycle created a fresh 100-document collection. The in-memory SDK cache
could grow as a result. This experiment cannot isolate SDK caching, runtime
retention and listener lifetime. Repeat on a quiet host with a fixed set of
document keys and continuously increasing versions. Compare that with fresh
collections and an ordinary binding control using the same replacement
schedule. Profile retained allocations if the fixed working set still grows.
These measurements do not establish a leak or a plateau.

## Reproduction

These measurements used [harness e29df76](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/e29df76107272669fdf49d4afa6210edc47987f5).
At that revision a package run shared the ordinary `obj` directory with the
source build and its restored assets were in `obj/project.assets.json`. For new
runs use [781445a](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/781445a62100809a47a4c77e718a75468dccd030)
or later with the [repeat procedure](../../../docs/mobile-workloads.md#repeat-on-candidate-packages).
From there the runners build packages in `obj/package`, which the procedure's
checks expect. These benchmarks use internal APIs, so pair the harness with a
compatible library build. Both physical apps used Release NativeAOT, isolated package
caches, and the [nonpublishing rehearsal](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/actions/runs/51684071671)
of 0.1.0-preview.12 at bb139895eab42974a17d8f5f14f96a74c100a1b8.
The manifest digest was `8fc8c8fd3370338cada6b9198cec78b30a8032d3e82e6f0aab8fec2cd6b2c86f`.
We verified the restored core and platform archives against the manifest
before and after running. Android used Xamarin.Firebase.Firestore 126.0.2.4
and Xamarin.Grpc.Core 1.82.0.2. iOS used AdamE.Firebase.iOS.CloudFirestore
12.18.0. The checks do not qualify a staged release.

| Archive | SHA-256 |
|---|---|
| Core | `5bfe43896e7e235fbf4dbb0f1338603984ee6ba2e9f0defcbb82f069096ec383` |
| Android | `4a0263884e4cd05926a1a4261380eda1c3715334bc697a301d3df34a349c5a18` |
| iOS | `090ac13dca022a6689916db09495d6fb85cb31830c61b9673eaea403b65843e6` |

The phones ran concurrently against separate demo Firestore emulators on
one 18-logical-CPU Mac, over USB reverse forwarding on Android and LAN on
iOS. The host stayed busy. With `iostat -C -w 30` during each launch,
excluding the initial cumulative row, the 128 Android and 130 iOS observations
both had 0% median CPU idle. One-minute host load ranged from 47.03 to 727.48.
Thermal state, power modes and adaptive refresh were uncontrolled. Avoid
throughput or latency conclusions. The reports retain load averages with
session details removed. Each CSV contains the run's resource rows with
elapsed time relative to its first reading. Raw device files remain private.
