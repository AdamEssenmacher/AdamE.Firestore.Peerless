# Physical suspension checks on December 23, 2026

These standalone lifecycle runs used the Release NativeAOT benchmark from
[960686a](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/960686a732c2ab5a3aa5a28ef6e7ac02172b41f8)
with the host runner fixes in this change. The commit in each report identifies the benchmark source.
Each phone had its own dedicated demo Firestore emulator. The [December 18 checks](../20261218/README.md)
cover listener stress separately. These runs exercise the local benchmark build, not a published package.

## Pixel 9 Pro XL, Android API 37

[Android evidence](android.json) records three Home and foreground rounds. The host explicitly requested
a non-sticky freeze of the benchmark package after each background transition. It observed the same
process frozen before and after the emulator confirmed writes 2, 4 and 6. The app resumed and the
persistent listener and a new page listener converged at each version through 7. Five registrations were
disposed and zero callback targets survived settling. The runner polled the app's own result files
without clearing logcat or modifying global settings.

## Scope

The observations cover the two sampling points around each background write. They cannot establish
continuous suspension throughout the interval. The report excludes raw logs and identifiers. Replay used
`listener_evidence.validate_phases` with `("lifecycle",)` and `require_suspension=true`. The stress seed
was omitted because these runs did not perform stress cycles. See [operator instructions](../../../docs/listener-stress.md).
