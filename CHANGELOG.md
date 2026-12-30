# Peerless changelog

All three mobile packages use the same prerelease version. The [release checklist](docs/release-operations.md)
covers compatibility, qualification and rollback.

## 0.1.0-preview.2

[AdamE.Firestore.Peerless.macOS](https://www.nuget.org/packages/AdamE.Firestore.Peerless.macOS/0.1.0-preview.2)
was published separately from the same tag. It supports native macOS 14 and later on .NET 11 and
requires core 0.1.0-preview.2. See the [native host setup guide](src/AdamE.Firestore.Peerless.macOS/README.md).

This preview moves iOS to Firebase 13. The Android package and the public API are unchanged from 0.1.0-preview.1, whose
[known limitations](#known-limitations) still apply. The published iOS measurements were made with Firebase 12.18.

- **Breaking:** iOS now requires `AdamE.Firebase.iOS.CloudFirestore` 13.3.0.1 or a newer 13.x. Remove or update any
  direct 12.x reference. By default, restore stops with `NU1605` for that downgrade. If restore allows 12.x, the
  build stops with `PEERLESS003`. Apps that need Firebase 12 can stay on Peerless 0.1.0-preview.1.
- Choose `AdamE.Firebase.iOS.*` bindings that require the same exact `AdamE.Firebase.iOS.Core` version. For example,
  Auth 13.3.0 requires Core 13.3.0, while CloudFirestore 13.3.0.1 requires Core 13.3.0.1. Restoring those bindings
  together can fail with `NU1107`. Auth 13.3.0.1 is the one that matches.
- The CloudFirestore 13.3.0.1 binding links Firebase into the app's executable instead of adding frameworks to the app.
- The BSON types that Firebase 13 adds on iOS arrive as `Unsupported`, as they already do on Android. So do bytes that
  carry a BSON subtype.
- The experimental macOS library uses Firebase 13.3.0.

## 0.1.0-preview.1

### Initial mobile preview

- Listen to Firestore documents and queries through Android and iOS bindings and receive managed snapshots.
- Read field values and metadata. Every callback delivers the full current result. Opt in to metadata-only
  notifications.
- Changes-only frames, the default for query listeners on Android, and on iOS when Firestore calls back on the main
  queue. After the first snapshot usually only the documents that changed are encoded and decoded, and .NET builds the
  complete result from the previous one. Documents that did not change are then usually the same objects in both
  snapshots. Document listeners, and query listeners of an iOS instance with a custom callback queue, always use full frames. See
  [how query snapshots are delivered](docs/mobile-api.md#how-query-snapshots-are-delivered).
  - To use full frames everywhere, call `AppContext.SetSwitch("AdamE.Firestore.Peerless.FullQueryFrames", true)` before
    registering listeners.
  - These query listeners are registered with Firestore with metadata changes, whatever the app asks for. The app is
    called for the same snapshots as before, but Firestore's snapshots-in-sync event also fires for the query's
    metadata-only updates, and each of those costs one native callback on the main thread.
  - Each of these listeners keeps the documents of its last result in memory until it is disposed or fails, even when
    the app no longer holds that snapshot.
  - One pattern costs clearly more than full frames: an app that listens without metadata changes and repeatedly
    writes a large part of a result in one batch. With 1,000 documents such a write cost 1.3 times as much on a Pixel 9
    Pro XL when 250 were written, and 1.6 times (1.5 on an iPhone SE) when 750 were. The
    [wire format](docs/wire-format.md#where-changes-only-frames-cost-more-than-full-frames) explains this and the
    smaller cases, such as repeated changes to most of a result.
- Detect unsupported values explicitly. Handle terminal errors by creating a new registration after recovery.
- Validate exact core versions and compatible Firestore binding majors during a standard NuGet build.
- The Android package uses Firestore 27.3, through `AdamE.Firebase.Android.Firestore`, an unofficial fork of Microsoft's
  binding. The version it depends on, 127.3.0-preview.1, is itself a preview. An app can't also contain Microsoft's
  `Xamarin.Firebase.Firestore`: the build stops with PEERLESS004. See
  [what to do when another package brings it in](src/MobileREADME.md#if-another-package-uses-microsofts-firestore-binding).

### Adoption

Start with a single listener and retain a switch back to the ordinary binding. Dispose the old registration
before enabling the replacement. Review [listener ownership and threading](docs/mobile-api.md) and the
[tested dependency combinations](tests/consumers/README.md) before adopting the packages.

### Known limitations

- Preview APIs may change. No stable 1.0 compatibility promise has been made.
- There is no equivalent of `DocumentChanges`, `ListenSource`, `ServerTimestampBehavior`, or Android's executor and
  activity-scoped listeners. The [migration guide](src/MobileREADME.md#what-peerless-does-not-support) lists the
  alternatives.
- Vector values arrive as `Unsupported`, with only their type name. So do the BSON types that Firestore 27 adds on
  Android, and bytes that carry a BSON subtype.
- On Android, encoding a very large result can run out of memory where the ordinary listener would not. A
  failure caught during encoding stops the listener with an error.
- Document listeners, and query listeners that use full frames, transfer the full snapshot on every callback,
  metadata-only ones included. Other query listeners usually transfer only the changed documents after the first
  snapshot, and the full result again after large changes. Query size and update rate still affect callback cost.
  The [workload guide](docs/mobile-workloads.md) describes how to measure this in your environment.
- Changes-only frames have not been measured on results of more than 10,000 documents. Each update allocates at least
  8 bytes per document of the result, however little changed.
- Physical testing covers one device of each kind: a Pixel 9 Pro XL, an iPhone SE and an iPad mini. The Android
  results describe that one phone.
- The mobile shims and managed assemblies must match. Manually substituted binaries or excluded NuGet
  build targets can bypass dependency checks.
- Physical background/resume evidence does not establish a guaranteed suspension duration. Two historical
  [Pixel timeouts](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/72) can no longer be explained for
  certain. A later one was traced to
  [the benchmark flooding the Firestore emulator](results/changes-only/FINDINGS-default.md#what-the-dispose-race-timeout-was).
- The original mobile preview excluded macOS. Native macOS is available separately in 0.1.0-preview.2.
  Mac Catalyst is unsupported.
- Internal rehearsal identifiers do not denote public releases.
