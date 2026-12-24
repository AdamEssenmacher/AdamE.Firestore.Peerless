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
| Wire format | Follow [the wire specification](wire-format.md). Reserve major changes for incompatibilities. Demonstrate forward skipping for new optional sections. Update fixtures and run both native writers, managed decoding, malformed-input and size-boundary tests. |

## Mac mini audit

Run `python3 -B scripts/release_preflight.py` from a trusted checkout using an administrator's authenticated
GitHub CLI. The script reads the upstream repository. Exit 1 means a prerequisite failed and 2 means
the audit was incomplete. Fix the reported configuration or investigate access before staging.
A passing automated result covers only the listed GitHub settings.

- [ ] In Actions settings verify **Require approval for all external contributors**. Never approve a fork
  workflow that targets the mini. Review workflow files, local actions, scripts and build targets before
  approving any untrusted code. An approval to run CI is separate from an approval to publish.
- [ ] Verify the runner's repository scope, group restrictions and labels in Actions settings. A label
  selects a runner and is not an access control. The normal [CI workflow](../.github/workflows/ci.yml)
  sends forks to hosted runners. A PR can also edit that workflow.
- [ ] On the Mac, identify the service account and inspect the installed job-start hook and its file
  permissions. Verify it runs before checkout, is protected from modification by untrusted jobs, and
  rejects missing or inconsistent metadata. Inspect its handling of source repository, trusted workflow,
  event, ref, owner, triggering actor and expected Apple job. Confirm environment approval cannot be
  bypassed by a different job requesting the label. Use synthetic metadata locally to test denied
  cases without scheduling any fork code on the runner. Record the hook digest and sanitized decisions.
- [ ] If isolation cannot be established, take the runner offline until enforced. Setting
  `PEERLESS_MINI_PRS=false` routes normal PRs to hosted runners but cannot constrain an edited
  workflow. Keep [#104](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/104)
  open until host controls are verified. See [GitHub's runner security guidance](https://docs.github.com/en/actions/reference/security/secure-use).

### Inspect the installed hook on the Mac mini

In Terminal on the mini, as the account used by the runner service, run this read-only check.
It reads the hook logged by the Apple jobs. It never runs the hook or prints its contents.

```sh
python3 -I - <<'PYTHON'
from pathlib import Path
import hashlib, os, stat

hook = Path.home() / "Library/PeerlessRunner/guard.sh"
if not hook.is_file() or hook.resolve() != hook:
    raise SystemExit("Check the service account and installed hook path manually")
print("SHA-256", hashlib.sha256(hook.read_bytes()).hexdigest())
for level, path in enumerate((hook, *hook.parents)):
    info = path.stat()
    print("level", level, "mode", stat.filemode(info.st_mode),
          "owned by runner", info.st_uid == os.geteuid(),
          "writable by runner", os.access(path, os.W_OK))
PYTHON
```

Level zero is the script. Higher levels are its parent directories. A service account that owns
the script can change its permissions. Write access to a parent may allow replacement even when
the script is read-only. Inspect ACLs, the service configuration and any programs the hook invokes
locally. Confirm that the configured job-start hook matches this path and that no untrusted job
can replace the script or override its inputs. A digest alone does not verify isolation.

For the denial checks above, inspect the actual hook before testing. Use a disposable offline
copy and synthetic event fixtures. Confirm missing metadata, an external head repository, a
different workflow, a renamed job and an unexpected triggering actor each fail before checkout.
A trusted control must reach the intended approval check. Keep #104 open until the installed
policy and the review results are linked. Do not submit a test fork to the live runner.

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
2. **Secure.** Complete the runner audit. Inspect effective protection for main and version tags, including
   exceptions and force updates. A protected-branch flag alone cannot prove the rules are sufficient.
   Verify the environment and [trusted publishing policy](mobile-preview.md#configure-once-before-staging)
   for the correct account, repository, workflow and environment. Run offline checks with
   `python3 -B scripts/test-preview.py`, `scripts/test-preview-source.sh` and
   `python3 -B scripts/test-release-preflight.py`. Resolve every preflight blocker.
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
Report suspected vulnerabilities privately to the maintainer. Keep raw logs in restricted storage.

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
