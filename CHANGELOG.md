# Peerless changelog

All three mobile packages use the same prerelease version. The [release checklist](docs/release-operations.md)
covers compatibility, qualification and rollback.

## Unreleased

### Initial mobile preview

- Listen to Firestore documents and queries through Android and iOS bindings and receive managed snapshots.
- Read field values, metadata and document changes. Opt in to metadata-only notifications.
- Detect unsupported values explicitly. Handle terminal errors by creating a new registration after recovery.
- Validate exact core versions and compatible Firestore binding majors during a standard NuGet build.

### Adoption

Start with a single listener and retain a switch back to the ordinary binding. Dispose the old registration
before enabling the replacement. Review [listener ownership and threading](docs/mobile-api.md) and the
[tested dependency combinations](tests/consumers/README.md) before adopting the packages.

### Known limitations

- Preview APIs may change. No stable 1.0 compatibility promise has been made.
- Metadata-only callbacks still transfer full snapshots. Query size and update rate affect callback cost.
  The [workload guide](docs/mobile-workloads.md) describes how to measure this in your environment.
- The mobile shims and managed assemblies must match. Manually substituted binaries or excluded NuGet
  build targets can bypass dependency checks.
- Physical background/resume evidence does not establish a guaranteed suspension duration. Two historical
  [Pixel timeouts](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/72) remain unexplained.
- The mobile preview excludes macOS. Internal rehearsal identifiers do not denote public releases.
