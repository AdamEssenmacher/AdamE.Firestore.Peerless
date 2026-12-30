# Mobile preview release operations

The maintainer owns the decision to release. Keep a single record on
[#93](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/93) for the first public preview.
Use a new release issue for each later version. Never put application data, device identifiers, signing
profiles, access tokens or private log paths into a public report.

## Version and compatibility policy

Use `0.1.0-preview.N` for the initial preview series. Start at `0.1.0-preview.1` if unused on all three IDs.
Check version history, including unlisted releases, as the NuGet owner. Increment N for each subsequent
public candidate. Reserve one version across core, Android and iOS and use the matching `v` tag.
If any package reached NuGet, treat that version as spent for the entire set. A CI dry run alone
does not consume a public version. Record the artifact ID and digest even if a rehearsal used the same number.

Consumers should pin all Peerless references to one exact version. Prefer additive changes. Breaking
changes during preview require a conspicuous breaking-change entry, affected platforms, old and new
signatures or behavior, a migration example and a tested fallback in the release notes. A change in
ordering, callback thread, null handling, metadata, exception or disposal behavior can break consumers
without affecting signatures.

| Change | Evidence required before tagging |
|---|---|
| Public API or behavior | Review [the contract and analyzer inventory](mobile-api.md#reviewing-an-api-change), compare against the last shipped baseline and run compatibility scenarios. Move accepted declarations into the shipped baseline in the reviewed release commit. |
| Firebase, gRPC, SDK or workload update | Refresh [the dependency matrix](../tests/consumers/README.md) and pinned versions. Build minimum and latest consumers on each platform. Verify incompatible overrides, mixed core versions, native linking and startup. |
| Native boundary | Review callback ownership, thread use, JNI descriptors, exported symbols and layout. Change matching native and managed ABI versions together for incompatible changes. Exercise mismatch and cleanup paths. |
| Wire format | Follow [the wire specification](wire-format.md). Reserve major changes for incompatibilities. Demonstrate forward skipping for new optional sections. Update fixtures and run both native writers, managed decoding by the stateless and the listener's own decoder, malformed-input and size-boundary tests. A change to changes-only frames also needs all three passes of `scripts/test-compatibility.py` on each platform: default, full and changes-only wherever possible. |

## Hosted CI

Use hosted runners for all CI and preview jobs. Keep self-hosted runners disconnected from
this repository. A pull request can change its own workflow, so workflow conditions alone
cannot enforce which machines accept jobs.

Run `python3 -B scripts/release_preflight.py` from a trusted checkout using an administrator's
authenticated GitHub CLI. Exit 1 indicates a failed prerequisite and 2 an incomplete check.
The script requires zero repository runners, including offline registrations. Check Actions
settings for any additional shared runner access and verify the actual runner assignments
in the source CI run. Stop if any job used a private machine. Recheck after a repository transfer.

At staging and before each publishing login, `scripts/check-preview-source.sh` requires the
latest push CI run for the selected main commit to have passed. All five jobs in its latest
attempt must match the expected names, hosted group and platform labels. After a partial rerun
GitHub lists the jobs it did not rerun under the new attempt, so the check accepts results
carried over from an earlier attempt of the same run. Open the run's attempt history to see
which attempt ran each job.

`scripts/test-preview-source.sh` reads the job names and labels from `.github/workflows/ci.yml`.
When it fails after a CI change, update the job list in the check script in the same pull
request. It also fails on a job it cannot read exactly, such as a matrix or a list of runner
labels. Extend the test and the check together before adding one. Keep the independent runner
inventory check above.

Keep **Require approval for all external contributors** enabled. Review workflow files, local
actions, scripts and build targets before approving external contributions. Only the protected
preview environment authorizes promotion after the release decision.

## Verify the repository rules and publisher

Run the preflight as a repository administrator. Inspect the active [repository rulesets](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/settings/rules)
and compare their scope with this table. Use separate branch and tag rulesets.

| Target | Required rules | Manual check |
|---|---|---|
| `refs/heads/main` | Require a pull request, block force pushes and deletion | Verify owner merges are possible and the maintainer has reviewed the exact tested commit. |
| `refs/tags/v*` | Block updates and deletion | Verify the owner can create a new version tag. Never move a published version. |

The script checks for these explicit patterns in active repository rulesets with no exclusions
or bypass actors. It can combine rules across matching sets. It cannot certify equivalent wildcards,
classic protection, inherited policies or rules whose bypass list is hidden from the caller.
Investigate a blocked result against the [GitHub rules API](https://docs.github.com/en/rest/repos/rules).
Read access to a protected branch alone cannot establish the tag policy. Review any additional
rules and confirm the source commit and tag against #93 before dispatch.

In [NuGet trusted publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)
check the publishing account's package rights and confirm the policy is active. Match owner
`AdamEssenmacher`, repository `AdamE.Firestore.Peerless`, workflow file `preview.yml` and
environment `nuget-preview`. Set the GitHub environment variable `NUGET_USER` to the NuGet
profile name. Do not enter an email, API key or organization name in place of the publishing user.
If NuGet marks the policy temporarily active, check the activation window again at promotion.

Record the audit date, ruleset IDs, review of exceptions, and policy status under #91.
Keep account details, tokens and runner paths private. A dry run skips login and cannot confirm
that the account may publish. Publication still requires the independent #93 approval.

## Release checklist

1. **Prepare.** Review the change table above, unresolved defects and [changelog](../CHANGELOG.md).
   Replace the unreleased heading with the intended version in the release PR, document known limitations,
   and test instructions from clean consumer projects. Verify README, license, repository and package metadata.
   Include the planned version, previous good version and rollback owner in the release issue.
2. **Secure.** Confirm hosted CI. Inspect effective protection for main and version tags, including
   exceptions and force updates. A protected-branch flag alone cannot prove the rules are sufficient.
   Verify the environment and [trusted publishing policy](mobile-preview.md#configure-once-before-staging)
   for the correct account, repository, workflow and environment. Enable GitHub's
   [private vulnerability reporting](https://docs.github.com/en/code-security/security-advisories/working-with-repository-security-advisories/configuring-private-vulnerability-reporting-for-a-repository)
   so consumers have a private way to report a security problem. The preflight blocks while it is
   off. Run offline checks with `python3 -B scripts/test-preview.py`, `scripts/test-preview-source.sh`
   and `python3 -B scripts/test-release-preflight.py`. Resolve every preflight blocker.
3. **Stage.** Wait for successful push CI on the exact reviewed main commit. Follow the
   [staging procedure](mobile-preview.md#stage-qualify-approve). Record the commit, tag, run URL, artifact
   ID, manifest digest and six hashes. Never promote a PR rehearsal. Rebuilding invalidates qualification.
4. **Qualify.** Test the extracted artifacts from empty caches. Attach [device evidence](listener-stress.md),
   [resource and workload results](mobile-workloads.md), the Pixel 9 Pro XL, iPhone SE and newer iPad mini,
   and a real application
   rollback rehearsal. Distinguish source benchmarks from tests of the actual packages. Record unresolved
   limitations and stop for data loss, incorrect state, crashes, stalls, sustained resource growth or a missing
   gate. Require explicit owner approval on the release issue and the protected deployment.
5. **Verify.** Confirm all three public versions, symbol status and release notes. In fresh consumers
   remove local feeds and use empty NuGet caches. Pin the public versions and run document and query
   listeners on both platforms. Compare final server state, terminal recovery and disposal. Link package
   pages, smoke results and GitHub release from the issue. Mark the version good only after these checks.

## Regression report and rollback

Record the first bad and last good versions, platform and OS, .NET and Firebase versions, configuration,
listener type, cache and metadata options, workload size and rate, reproduction seed or steps, expected
and observed results, frequency, sanitized stack or timing summary and whether rollback restored behavior.
Report suspected vulnerabilities with **Report a vulnerability** on the repository's Security tab, never in
a public issue. Keep raw logs in restricted storage.

Stop rollout and alert affected consumers. Switch affected listeners to the ordinary binding or pin the
previous good package set and rebuild the app. Dispose registrations before switching, invalidate stale
callbacks and compare application state after reconnect. Do not discard pending writes to force convergence.
For an already distributed app, use its tested feature switch or deliver a replacement app build.

### Worked incident

Suppose preview.2 first delivers a callback after disposal on Android while preview.1 passes the same
fixture. Pause adoption of the whole preview.2 set. Reproduce the race against both versions, record the
seed and switch the affected feature to ordinary listeners. Revert all Peerless references to preview.1,
restore from a clean cache, then verify disposal and server convergence. If there is no prior release,
keep the ordinary binding. Warn consumers in the release notes and changelog. As package owner,
[unlist the affected versions](https://learn.microsoft.com/nuget/nuget-org/policies/deleting-packages)
and document the reason. Exact pins can still restore unlisted packages. Add a regression test and
qualify preview.3 from a new commit and tag through every gate. Link the fix and migration from the
bad release. Verify an affected consumer before recommending re-enablement.

### Partial publication

If core appears but either platform fails, stop. Record which push succeeded, which failed and what is
still indexing. Inventory all three public IDs and symbols, retain the manifest and compare source metadata
and package contents. Repository signing can change downloaded archive bytes. Do not use a signed archive
mismatch alone as proof of tampering. Escalate uncertain provenance before continuing. If only indexing
is delayed, recheck the public feed before declaring a missing package. Never rerun promotion, skip a
duplicate or substitute a new binary under the spent version. Mark incomplete sets unusable, warn consumers,
unlist incomplete versions as appropriate and repeat the full checklist with a fresh synchronized version.
If all packages arrived and only release notes failed, reconcile the release record without pushing again.

## Native macOS for 0.1.0-preview.2

The macOS library was already in the released source. Its dependency on core is exact.
Use the existing protected publisher to add only this package and its symbols. Leave the
mobile package set, release manifest and tag unchanged.

From main, dispatch `preview.yml` with `version=0.1.0-preview.2`, `macos_only=true` and
`stage=true`. Leave stage off for a rehearsal. The macOS jobs are restricted to this
specific source commit and version. They verify the previous main CI run for the tagged
source when staging. The workflow itself comes from current main.

Before approving the nuget-preview deployment, check the mac-candidate log for a clean
macOS consumer build, the Firebase tests against the restored package, and both hashes
in the run summary. The tests use local writes with Firebase networking disabled.
After publication, verify the exact version on NuGet.org and restore it from a clean
cache without the candidate feed. The native host setup is in the
[macOS guide](../src/AdamE.Firestore.Peerless.macOS/README.md).

Once the public restore succeeds, update the [README](../README.md). Replace the macOS
availability notice with the NuGet.org link and exact install command, link the native
host guide, and describe local packing as an option for testing unreleased changes.
Record the separate publication of `AdamE.Firestore.Peerless.macOS` under
[0.1.0-preview.2 in the changelog](../CHANGELOG.md#010-preview2). Qualify the
[known limitation](../CHANGELOG.md#known-limitations) so readers can see that the
original mobile release excluded macOS and the native macOS package is now available
separately at the same version. Keep the original mobile release history intact.

In that same cleanup PR, retire the one-time rehearsal so future preview changes
do not rebuild this tag on Xcode. Remove `mac-candidate`, `mac-promote`, `MAC_SOURCE`,
the `macos_only` input and its mobile job conditions, and `scripts/test-macos-package.sh`
along with its workflow path filter. Remove the obsolete dispatch instructions from
both guides. Confirm the mobile rehearsal still passes and keep the regular macOS CI job.
