# Qualifying the public Peerless preview

[Peerless preview](../.github/workflows/preview.yml) builds core, Android, iOS and native macOS at one version.
The build has read-only repository permissions. Promotion is a separate job on a fresh hosted runner.
See #91 for workflow evidence and #93 for the first mobile release decision.
The [native macOS package](../src/AdamE.Firestore.Peerless.macOS/README.md) first shipped
[separately for preview.2](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/actions/runs/52808957931).

Use the [maintainer checklist](release-operations.md) for version selection, release evidence and
incident response. Run `python3 -B scripts/release_preflight.py` as the repository administrator
before staging. It reads GitHub settings and makes no changes. It cannot verify job history,
verify the publishing account at NuGet.org or authorize a release.

## Rehearse without publishing

Pull requests touching the workflow or its driver run a dry build of the GitHub merge commit.
For a manual rehearsal select **Peerless preview**, choose main, enter a version such as
`0.1.0-preview.3` and leave **stage** unchecked. A dry run can never promote. Its artifact
is for testing the procedure. For release qualification use the staged run below.

The run summary identifies the source SHA and SHA-256 digest of manifest.json. Download
`mobile-preview-<run ID>-<attempt>` and extract it into an empty directory. The artifact holds
all four nupkg files and their portable PDB symbol packages for 60 days, subject to repository
retention. The manifest records the SDK, workload set, Xcode version and eight file hashes.
Obtain the digest from the run summary independently of the download.
For older six-file releases, use the verifier from the corresponding release tag.

To reproduce on a clean checkout with the CI toolchain (including the `android`, `ios` and
`macos` workloads), use a new directory outside the checkout.
Set VERSION to an unused X.Y.Z-preview.N version and FEED to the destination path.

```sh
python3 -B scripts/test-preview.py
scripts/test-preview-source.sh
python3 -B scripts/preview.py "$FEED" "$VERSION" "$(git rev-parse HEAD)" --build
```

To check a downloaded candidate set COMMIT and DIGEST from the trusted run summary,
then run the following from that checkout. Pass the feed to each app as a local-only source
for the Peerless package IDs and use an empty NuGet cache. The isolated consumer driver
uses this mapping and checks each restored package against the original bytes.

```sh
python3 -B scripts/preview.py "$FEED" "$VERSION" "$COMMIT" --verify "$DIGEST"
scripts/test-macos-package.sh "$FEED" "$VERSION"
python3 -B scripts/test-macos-listeners.py "$VERSION" --candidate "$FEED"
for platform in Android iOS; do
  for graph in minimum latest; do
    python3 -B scripts/build-consumers.py "$platform" "$FEED-$platform-$graph" \
      --candidate "$FEED" --dependencies "$graph"
  done
done
python3 -B scripts/preview.py "$FEED" "$VERSION" "$COMMIT" --verify "$DIGEST"
```

Review [the package matrix and smoke instructions](../tests/consumers/README.md).
The workflow checks the package contents, native shims, core tests and isolated builds.
Runtime testing of the exact staged packages on physical devices and in the real app remains a release gate.

## Record qualification evidence

Use the trusted run summary for VERSION, COMMIT and DIGEST. Copy the numeric RUN and ARTIFACT IDs
from the GitHub artifact link. For an owner dispatch on main, use a trusted checkout and the
authenticated GitHub CLI. Set PARENT to an existing private directory outside the checkout.

```sh
python3 -B scripts/fetch_candidate.py "$PARENT" "$VERSION" "$COMMIT" "$DIGEST" "$RUN" "$ARTIFACT"
```

The command checks the first attempt, candidate job success, artifact identity and GitHub
archive digest. It verifies the supplied manifest digest and all eight files before printing a new
directory containing `feed/` and `qualification.md`. This also works while promotion waits for
approval. A successful download does not prove staging. Confirm the stage input and tag separately.

For an offline check of an already extracted feed, write the record outside the feed.

```sh
python3 -B scripts/qualification_record.py "$FEED" "$VERSION" "$COMMIT" "$DIGEST" "$RUN" "$ARTIFACT" > qualification.md
```

The generator verifies the manifest, source, version and all eight files before printing a blank
record. It cannot authenticate the supplied links or tell a rehearsal from a staged run. Confirm
the run, artifact, tag and staging input on GitHub before attaching evidence to #93. Start a new
record for every build. Never carry a passing result over from a different manifest.

Record the [macOS consumer, Firebase and listener results](../tests/consumers/README.md#native-macos)
from the candidate job, including the run link and the tested version. The mobile device and
application checks below cover Android and iOS.

For the first preview (#88) qualify the Pixel 9 Pro XL, iPhone SE and a newer iPad mini.
State the single-device limit on Android. The older iPad is optional. Record the actual iPadOS
version, deployment and app presentation mode. Use the dedicated [tablet selector](listener-stress.md)
and retain the physical model and native `Pad` presentation from both phases. Verify the package
consumer and lifecycle results independently. An iPad simulator rehearsal cannot qualify the tablet row.
Use the [USB Android consumer](../tests/consumers/README.md#usb-android-check) on the Pixel and
the [signed Apple consumer](../tests/consumers/README.md#signed-iphone-and-ipad-check)
to exercise verified package bytes on a dedicated iPhone or iPad.

Record model, OS, runtime,
workloads and Firebase versions. Restore the exact packages into empty caches, compare the restored
archives with the manifest and record the Release NativeAOT consumer build settings. Exercise the
[listener scenarios](listener-stress.md) and [workloads](mobile-workloads.md). For #87 use the
same packages in a real app on both platforms. Check final state against server data and rehearse
switching back to ordinary listeners or a known-good version. A source benchmark can inform query
limits but cannot establish that the packaged application passed.

For a repeatable real-app exercise, use an isolated install and synthetic accounts
on a test backend. Preserve app signing and deployment safeguards. Record the
actual runtime mode separately on each platform. For #87 use Release ReadyToRun
on Android and Release NativeAOT on iOS, matching the pilot’s deployment modes.
For #88 demonstrate Release NativeAOT independently through the physical package
consumers on Android and Apple devices. Use the same staged bytes for both gates.

Before each pilot build, export the same application revision with all required
build inputs into a new directory and use an empty, dedicated NuGet cache.
Set the desired package version before the first restore. Record the SDK,
workloads, bindings, build options and shrinker settings. Keep signing and
backend settings private. After building, check the app project's restore
against the trusted feed and its separately supplied digest.

```bash
python3 -B scripts/pilot_restore.py "$FEED" "$VERSION" "$COMMIT" "$DIGEST" \
  "$APP_ASSETS_JSON" "$NUGET_PACKAGES" android-arm64
```

Use the app's `obj/project.assets.json` for the relevant Release build and
`ios-arm64` for Apple hardware. The `iossimulator-arm64` option covers rehearsal
only. The check verifies the core and platform archives, selected assemblies,
extracted native files and the dependency guard under the library framework.
It also requires the restored target to import that guard, so do not exclude
the platform package's `build` or `buildTransitive` assets. Each Peerless
folder in the cache may hold only what its archive supplied, so leave the
cache untouched between the build and the check. A restore that reported
errors is refused, even when the Peerless packages restored. A refusal names
the check that failed. The archived 0.1.0-preview.10 through .12 rehearsals used a root-level guard.
For historical reproduction only, use [the verifier at 112eeeb](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/blob/112eeebbd3eea92aa5cf4f5cbdc45f018ba53877/scripts/pilot_restore.py)
from that checkout. Always use the current verifier for new candidates. Compare
`other_packages_sha256` across builds for the same runtime identifier to detect
other NuGet package changes without printing private dependency names. It includes
packs the SDK downloads, such as the NativeAOT compiler and runtime. Some of these
are specific to the build host, so compare builds from the same host type.
Review the final binary, app sources, native dependency graph, signing and
runtime mode separately. Keep the receipt private until reviewed.

For an unexpected difference, compare the candidate and fallback on clean
targets in both installation orders. Keep fixtures, host load and device
settings comparable. On gesture-enabled Android, check preview movement,
cancellation and committed Back separately from button navigation.

1. Cold-start the Release app and sign into account A. Open a live list and
   compare expected IDs and values with a server read. Navigate away and back.
2. Take the client offline. Issue an edit, check pending state, background and
   resume the app, then reconnect. Confirm the server value and cleared pending
   state before switching accounts.
3. Sign out and sign into account B. Change A’s records from the fixture and
   confirm that no stale A data or events reach B. Verify a fresh B update.
4. Restore the fallback listener or known-good package on the same fixture.
   Compare final state, startup, subscription count and cleanup with the candidate.
   Keep interrupted steps pending and preserve failure evidence privately.

Replace each pending cell with a result and link sanitized traces for the row. Include failures,
test duration, environment limitations and follow-up issues. Record a skipped test as unverified.
Keep raw evidence private. Unexplained crashes, stalls, resource growth or data discrepancies
block publication. The completed record supports the owner's decision and cannot approve a release.

## Configure once before staging

1. Resolve #104 and review workflow changes. Protect main and version tags against unreviewed changes.
2. Create the GitHub environment **nuget-preview**, restrict deployments to main, require the
   repository owner as reviewer and disable administrative bypass. The owner must be able to
   review their own dispatch.
3. Set environment variable `NUGET_USER` to the publishing user's NuGet.org account.
   Configure a [NuGet trusted publishing policy](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing)
   for this owner, repository, `preview.yml` and environment `nuget-preview`. Confirm ownership
   or availability for all four IDs. The policy must allow pushing new versions of
   `AdamE.Firestore.Peerless`, `AdamE.Firestore.Peerless.Android`, `AdamE.Firestore.Peerless.iOS`
   and `AdamE.Firestore.Peerless.macOS`. Do not store a long-lived API key.
4. Ensure the repository permits the promotion job's OIDC exchange and release creation.
   A missing environment reviewer leaves no recorded approval and the workflow fails before login.

## Stage, qualify, approve

1. Wait for successful push CI on the selected main commit. Tag that commit `vX.Y.Z-preview.N`.
   Dispatch **Peerless preview** from main at that same revision as the owner with **stage** enabled.
   Enter the version without the tag's leading v. Use a fresh dispatch for each new candidate.
2. Leave promotion waiting. Record the run, artifact ID and manifest digest on #93. Download and
   verify as above. Qualify those files for #87 and #88. Record physical profiles, application rollback,
   known limitations and all required M1–M4 evidence. Keep user data and device identifiers private.
3. Approve **nuget-preview** only after the explicit #93 release decision and verification of the
   exact candidate. Reject if qualification fails or the approval window expires. A new build needs
   new evidence. Reruns cannot promote.
4. The job rechecks the tag, source CI, recorded owner approval and manifest before obtaining a
   short-lived credential. It verifies all eight hashes before each push. Core must be visible in
   NuGet's version index before any platform package is pushed. The 270-minute job allows up
   to two hours for indexing, with 30-second polling and bounded requests. Once core appears,
   it rechecks the source and approval and obtains a fresh credential for Android, iOS and macOS.
   Failed GitHub reads retry five times with exponential backoff (5 to 80 seconds).
   A changed tag, unsuccessful CI or missing owner approval stops the job immediately.
   The three platform packages share a second two-hour indexing deadline. The job creates
   the GitHub prerelease with its manifest only after every version appears on NuGet.org.
   Verify public restores on all three platforms and check symbol availability separately.

If a push or indexing fails, stop and inventory the public versions and symbol status.
Do not blindly skip duplicates or rebuild under the same version. Record the partial release on
#93 and agree on recovery before proceeding. If a new version is needed, repeat qualification.
