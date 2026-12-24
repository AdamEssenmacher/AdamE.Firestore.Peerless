# Physical iPad rehearsal on December 24, 2026

A wired iPad mini (iPad16,1, iPadOS 27.2.1) reported native Pad presentation.
The [verified package rehearsal](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/88#issuecomment-8047355570)
covered a standalone signed Release NativeAOT consumer on this tablet, the iPhone
SE and the Pixel 9 Pro XL. A read-only device details request refreshed each
Apple development tunnel after the initial pre-install checks stopped. The
runner now automatically attempts that refresh once for an explicitly selected,
paired USB device and repeats the hardware checks.

The [stress and suspension report](ipad.json) covers a separate Release
NativeAOT source build at [fbb95f0](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/fbb95f0322bf94db4e30bde92cb957139a9afccd).
Use the [iPad qualification command](../../../docs/listener-stress.md) with
seed 7501 and `--require-suspension`. The first attempt failed while seeding
with a network routing error on first launch. A port check then prevented
immediate reuse of the emulator port. Repeating on dedicated fresh ports
with Local Network allowed passed both phases.

- Across 1,000 stress cycles the benchmark received 4,498 callbacks. It disposed
  all 2,000 registrations and reported zero errors and zero live callback targets.
- XCTest observed suspension before and after writes at versions 2, 4 and 6.
  After three background and foreground cycles the app reached version 7.
  All five lifecycle registrations were disposed. No callback targets remained.
  The observations do not establish continuous suspension or its duration.

These source runs exercise correctness under varying host load. They do not
establish performance limits or qualify the future staged packages.
