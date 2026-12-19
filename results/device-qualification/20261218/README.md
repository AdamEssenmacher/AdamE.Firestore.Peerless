# Physical listener checks on December 18, 2026

These tests ran on [b89bdfc](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/b89bdfc8f900bc99c85de5f1690b7c4bb5fe6d70) with .NET 11.0.0 Release NativeAOT.
Both devices used the existing stress and lifecycle runners against an isolated demo Firestore emulator.
The device preflights and report parser were tested during qualification. The new combined command
was developed alongside these runs. The reports were generated from the two individual runs per phone,
with their private preflight metadata supplied separately.

| Device | Cycles | Registered / disposed | Callbacks | Errors | Live targets after settling |
|---|---:|---:|---:|---:|---:|
| [Pixel 9 Pro XL, Android 17 API 37](android.json) | 1,000 | 2,000 / 2,000 | 4,087 | 0 | 0 |
| [iPhone SE, 2nd generation, iOS 27.2.1](iphone.json) | 1,000 | 2,000 / 2,000 | 4,497 | 0 | 0 |

Seed 7501 exercised each disposal schedule 250 times. Counts balanced and callback targets settled to
zero every 100 cycles. Android surfaced peers stayed at 16. JNI global references increased from 40
to 50 at the first checkpoint and stayed at 50 through cycle 1,000. iOS live peers stayed at six.

Both devices completed three background and foreground rounds with the persistent listener and
a fresh page listener after each return. The host confirmed versions 2–7. Both listeners converged
at every step, all five handles were disposed and every callback target was collected. The phones
also passed ordinary verification, race checks and the smoke workload.

The first iPhone stress attempt failed before seeding with a network routing error. Its retry passed.
The first lifecycle attempt timed out waiting for the first Home action. A coordinated retry with the
operator completed all rounds. Only successful runs appear in the JSON. Raw device logs stay private.

These runs did not reproduce the historical [Pixel timeout](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/72).
They establish background and foreground transitions. They do not independently confirm OS suspension
or qualify the public NuGet packages. See [reproduction instructions](../../../docs/listener-stress.md).
