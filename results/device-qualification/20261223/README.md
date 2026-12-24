# Physical suspension checks on December 23, 2026

These standalone lifecycle runs used the Release NativeAOT benchmark from
[960686a](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/960686a732c2ab5a3aa5a28ef6e7ac02172b41f8)
with the host runner fixes in [37c563a](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/37c563a2d8da968c570784ce783b2a7b074a1a45).
The reports identify the checkout at launch. The Pixel ran before the host changes were committed,
and the iPhone ran afterward. The benchmark app source was identical.
Each phone had its own dedicated demo Firestore emulator. The [December 18 checks](../20261218/README.md)
cover listener stress separately. These runs exercise the local benchmark build, not a published package.

## Pixel 9 Pro XL, Android API 37

[Android evidence](android.json) records three Home and foreground rounds. The host explicitly requested
a non-sticky freeze of the benchmark package after each background transition. It observed the same
process frozen before and after the emulator confirmed writes 2, 4 and 6. The app resumed and the
persistent listener and a new page listener converged at each version through 7. Five registrations were
disposed and zero callback targets survived settling. The runner polled the app's own result files
without clearing logcat or modifying global settings.

## iPhone SE (2nd generation), iOS 27.2.1

[iPhone evidence](iphone.json) records three rounds using a temporary signed XCTest observer with
UI automation enabled. The observer pressed Home, waited for iOS to suspend the benchmark and checked
`XCUIApplicationStateRunningBackgroundSuspended` before and after writes 2, 4 and 6. It then activated
the same app. Both listeners converged through version 7. Five registrations were disposed and zero
callback targets survived settling. The observer passed and its removal was verified on the device.

## Scope

The observations cover the two sampling points around each background write. They cannot establish
continuous suspension throughout the interval. Each report excludes raw logs and identifiers. Replay used
`listener_evidence.validate_phases` with `("lifecycle",)` and `require_suspension=true`. The stress seed
was omitted because these runs did not perform stress cycles. See [operator instructions](../../../docs/listener-stress.md).
