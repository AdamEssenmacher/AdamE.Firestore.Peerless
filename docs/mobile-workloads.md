# Mobile snapshot workloads

Run the same NativeAOT benchmark apps, emulator checks and verification steps as the baseline benchmarks.
Use dedicated targets. Each launch clears the configured Firestore emulator database and reinstalls the benchmark.
On Android, baseline and workload launchers share one lock per adb serial under the current user’s home
directory. It covers phones and emulators across worktrees and Firestore ports. Wait for the running command
to exit before reusing a serial. Independent devices still need separate dedicated Firestore instances.
Workloads poll app-owned results and leave Android logcat buffers and hidden API policy alone. Both apps
keep the screen awake during workload runs. Leave the app in the foreground and record thermal state,
power mode, display settings, host load and network conditions alongside each physical run.

## Commands

From the repository root, start the dedicated emulator with
`firebase emulators:start --only firestore --project demo-peerless`. The normal hub and Firestore ports are
4501 and 8181. For iPhones and iPads use the LAN setup and signing variables in `scripts/run-ios-device-benchmark.sh`.
The benchmark launchers share their usual prerequisites and safety checks.

```bash
scripts/run-workload.sh android emulator-5656 smoke both
scripts/run-workload.sh ios "$SIMULATOR_UDID" smoke both

# Run only on the selected dedicated devices, one invocation at a time.
ALLOW_DEVICE=1 scripts/run-workload.sh android "$ANDROID_SERIAL" matrix both
scripts/run-workload.sh iphone "$IPHONE_UDID" matrix both
scripts/run-workload.sh ipad "$IPAD_UDID" matrix both
ALLOW_DEVICE=1 scripts/run-workload.sh android "$ANDROID_SERIAL" soak peerless
scripts/run-workload.sh iphone "$IPHONE_UDID" soak peerless
scripts/run-workload.sh ipad "$IPAD_UDID" soak peerless
ALLOW_DEVICE=1 scripts/run-workload.sh android "$ANDROID_SERIAL" repeat peerless
scripts/run-workload.sh iphone "$IPHONE_UDID" repeat peerless
ALLOW_DEVICE=1 scripts/run-workload.sh android "$ANDROID_SERIAL" repeat-fixed peerless
scripts/run-workload.sh iphone "$IPHONE_UDID" repeat-fixed peerless
```

The final argument selects `peerless` (default, direct buffer on Android), `peered` (ordinary binding),
or `both` (two sequential independent runs, Peerless first). Alternate order across replicas using separate commands.
Peerless query listeners listen as an app's do, with
[changes-only frames](mobile-api.md#how-query-snapshots-are-delivered). Set `PEERLESS_FULL_QUERY_FRAMES=1` to run the
same workload with full frames. The `queryFrames: workload:` line of the run file says which frames the listeners got
and how many. Compare only runs with the same setting.
Use a clean checkout at the same candidate commit on both platforms. Compare results from equivalent devices and
build settings. Simulator smoke runs do not qualify a release or substitute for phone runs.

| Profile | Cases |
|---|---|
| smoke | Five cache/server cycles for 10 documents, short normal, text and blob runs, then 30 writes with two listener replacements |
| matrix | Five cache/server cycles each at 10, 100, 500 and 1,000 documents. Thirty seconds each at 1, 5 and 10 writes/s for all four sizes plus a single 512 KiB text payload and ten 64 KiB blobs |
| backlog | 30 seconds per query. First watch the first five of 1,000 documents at 10 writes/s, then full collections of 10, 100, 500 and 1,000 at 10 writes/s, then 1,000 at 5 writes/s |
| backlog-reverse | Same six cases in reverse order, starting with 1,000 at 5 writes/s |
| repeat | Six cycles in one process. Each runs 3,000 writes at 5/s on a fresh 100-document collection with a second limited listener and nine replacements. Both listeners are disposed between cycles |
| repeat-fixed | The same six cycles, but all of them listen to the first cycle's 100 documents, whose versions continue from cycle to cycle. Each cycle still seeds its own collection, as in `repeat`, and nothing listens to it |
| soak | At least 3,600 seconds, 18,000 writes targeting 5/s across a 100-document query and a concurrent limit-five query. Replace the latter every 300 writes, 59 times |

The limited secondary query requests metadata changes. Each attachment waits for a server-confirmed snapshot
at the current version before the writer continues, even if the cache already contains the right documents.

## Repeat on candidate packages

Both benchmark projects normally reference the source tree. For a package rehearsal,
use a verified feed, with a fresh private package cache and a NuGet configuration
that maps `AdamE.Firestore.Peerless*` exclusively to the feed as in
[`build-consumers.py`](../scripts/build-consumers.py). Set
`BUILD_ARGS="-p:BenchmarkPeerlessVersion=$VERSION -p:RestoreConfigFile=$CONFIG"`
with an exact version from the verified manifest and a config path without spaces.
Launch through the runners. They build a package candidate in the benchmark project's
`obj/package` directory, apart from the source build, and empty it before every
build. Intermediates from the source tree or an earlier package, such as an
extracted iOS shim, therefore cannot reach the app. A direct `dotnet build` with
the property shares `obj` and `bin` with the source build and lacks this guarantee.
After restore check `obj/package/obj/<project name>/project.assets.json` for the
expected core, platform and Firestore binding packages. Compare SHA-256 of both
restored Peerless archives to the manifest before relying on the results. The
version switch alone does not verify provenance.

Packages contain only the release shim. The runners reject `traceRace` together
with a package version, so take race traces from the source build.

Each repeat cycle seeds a different collection. This prevents stale initial
versions, but the in-memory cache can grow as new documents arrive. Take
ordinary resource readings during writes and on disposal, then again after a
30-second idle interval. Force a settle before attaching and again after idle
in every cycle. Compare the native changes at each boundary with the warmed
medians of cycles 2–6 and with the uninterrupted soak. The report retains peak
readings from all stages and computes allocation rates over active time alone.
A new high after settling can warrant a trace even if all handles were disposed.

`repeat-fixed` is the control for that. The two profiles differ only in whether each cycle listens to documents
the Firestore SDK hasn't seen, so compare their settled native bytes from cycle to cycle:

| Settled native bytes | What it suggests |
|---|---|
| Rise in `repeat` only | The growth follows new documents. Run `repeat` with `peered` to compare |
| Rise in both | The growth follows time, writes or listener replacements. Run `repeat-fixed` with `peered` to compare |
| Rise in neither | The earlier growth didn't recur. This alone doesn't establish that nothing leaks |

A similar rise with the ordinary binding points to a cause the two may share, such as the Firestore SDK. It doesn't rule
Peerless out: native bytes are a total for the process or its allocator, so equal rises can come from different
allocations. Only a trace of what was retained can say what grew.
[Both profiles have been run on both phones](../results/mobile-workloads/20261228-repeat/README.md).

In the samples CSV `seq` counts from the start of each cycle in both profiles, so 1 is the version a cycle begins with.
The `repeat-fixed` report also says which cycles began with documents the Firestore SDK had kept in its cache after the
listeners were disposed.

## How to read the artifacts

The launcher creates one directory per run in `results/workloads/<platform>` or under `RESULTS_DIR`.
Keep raw CSVs, run and host text files, summary and local diagnostics together. Failed pulls and app failures stay
in the run directory, with unverified artifacts under `pending`. Do not mix these with the regular comparison
scripts' baseline input. To regenerate a report, run e.g.
`python3 scripts/summarize-workload.py "$RUN_DIR" smoke peerless-direct` (iOS uses `peerless`).
The normal runner validates the emulator, launch ID, verification and NativeAOT before invoking this reporter.

- Metadata cases register with metadata changes included. The REST writer is idle after seeding. The harness disables
  networking, observes the unchanged cached result and reconnects for server confirmation. Both callbacks must
  retain the original size and version. Compare the cache and confirm costs to the initial result, especially the
  frame byte column. Ordinary bindings have no encoded frame. This measures network transitions, not local write acknowledgments.
- Every ordinary update increments the version on the first document, preserving other payload fields. Every
  Peerless callback also checks that the other documents are all there, in order and still at the seeded version.
  It doesn't compare their other fields. Write start and completed conversion use the same process stopwatch. The
  callback captures its own version before another frame can replace it. In the samples CSV, `seq` is that version,
  starting at 1. Both the main and the overlapping limited query must converge on the last version. A replacement
  must observe current data before the next write.
- REST requests are serialized to avoid late writes overwriting newer versions. Writes are paced independently of
  callbacks between replacement barriers. Slow acknowledgments reduce actual Hz. There is no catch-up burst.
  Latency percentiles only cover observed versions. Fewer updates than writes may indicate coalescing. Check
  throughput and gaps together with p95/p99 rather than treating a low latency at low throughput as success.
- The soak report groups primary and secondary updates into six consecutive blocks of 3,000 writes.
  Read counts and maximum latency alongside percentiles to catch a backlog that later drains. Version 1
  is the seed, so block 1 covers versions 2 through 3,001. Attachments are excluded from delivery counts.
  The resource trend table omits the first block for warm-up and shows medians of the 60 regular samples
  in each subsequent block. Blocks span equal write counts and can take different lengths of time.
- UI intervals come from Android Choreographer and iOS CADisplayLink while writes run. Gaps estimate missed
  scheduler intervals from the initial Android refresh rate or the previous iOS target interval. Adaptive refresh,
  OS scheduling, debugger and host load can alter them. These are not GPU presentation counters.
- Resource rows in the run file contain phase, size, point, monotonic milliseconds, active harness registrations,
  managed heap bytes, cumulative managed allocation bytes, native bytes, GC counts 0/1/2, cumulative pause ms
  and references. Sample every ten target seconds plus replacement and boundary points. Android native heap
  allocation and Darwin malloc in-use bytes are platform-specific allocator views, not process RSS. Reference
  counters use Java.Interop globals or Apple peer entries. The settled CSV includes platform detail after forced
  collections. Zero active harness handles only establishes balanced disposal calls, not SDK-internal reclamation.
- Delivery rows contain phase, size, writes, elapsed seconds, final primary version, replacements, UI intervals,
  estimated missed intervals and maximum gap ms. The report checks expected cases, metadata transitions, final
  versions, duration, replacements and settle points. Any unexpected error or nonconvergence fails the run.

## Identifying a growing backlog

Use separate launches on the same dedicated target. For Android run
`ALLOW_DEVICE=1 scripts/run-workload.sh android "$ANDROID_SERIAL" backlog peerless` and then
repeat with `backlog-reverse`. Pause competing builds, monitor host load during the run and repeat
on a quiet host if the emulator stalls. See the [Pixel diagnosis](../results/mobile-workloads/20261224-backlog/README.md).

**The emulator sends far more than what changed.** For every write it sends a listener the whole result again, not just
the changed document: about 1 MiB per write at 1,000 documents. Updates can fall seconds behind before Peerless is called.
Judge Peerless by the callback times, the dispatch times and the display gaps. A backlog at 500 or 1,000 documents in
these runs doesn't establish a limit of Peerless or of the Firestore service, which has not been measured. Nor do the runs
show how much of the delay comes from the emulator, the Mac's load, USB or the Firestore SDK. See
[what the emulator sends](../results/mobile-workloads/20261227-changes-frames/README.md#what-the-emulator-sends).

The writer records elapsed seconds immediately after every 50th serialized REST update returns,
then drains queued observations and records the latest version seen. Subtract that version from
the number of writes plus one (the seed) for the outstanding version distance. This measures
progress through versions, not queue length. The listener can coalesce changes or finish a callback
during the drain. Separate timestamps record the last conversion relative to the same start.
The delivery table includes the final pacing interval and convergence checks. The last conversion
can finish before the corresponding REST response. Inspect the version distance, observed callback
count and latency for each 50-write block together.

## Exploratory measurements

Except for the December 26 soaks and the December 27 sweeps, the published results linked from this section to the end
of the guide, and the Pixel diagnosis above, were measured with full frames, before changes-only frames became the
default for query listeners. Their callback costs, query sizes and backlogs do not describe the default.

See the [virtual matrix results](../results/mobile-workloads/20261219-virtual/README.md) for the full Peerless summaries,
diagnostics from the incomplete ordinary binding controls and guidance on choosing an initial query size.

## Physical device results

The [December 26 soaks](../results/mobile-workloads/20261226-phones/README.md) ran both phones for an hour with
changes-only frames, the default for query listeners, and compares them with the earlier soaks.

The [December 27 sweeps](../results/mobile-workloads/20261227-changes-frames/README.md) repeat the Pixel's backlog runs
with changes-only and full frames. At 1,000 documents the callback fell from 43 ms to 1.1 ms. The backlog remained, and
nearly all of it arose before the callback. The runs don't show where.

See the [physical matrices and hour-long soaks](../results/mobile-workloads/20261223-phones/README.md)
for measured callback costs, query sizing, latency and resource trends. The Pixel accumulated a
backlog at 1,000 documents and a target of ten writes/s. Its warmed native allocation medians
also rose during the 100-document soak. Track these findings in
[#126](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/126) and
[#85](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/85).
Repeat with the intended package candidate and app workload before making release claims.

## Backlog diagnostics (format 2)

The [paired Pixel sweeps](../results/mobile-workloads/20261224-pages/README.md)
show the effect of limiting the live query and why a 1,000-document listener at
ten writes/s is outside the operating range demonstrated against the emulator.

The page control seeds the same 1,000-document shape but subscribes with limit five.
Every write targets the first document. Compare this with the full 1,000-document case
before choosing a page size. A limited listener does less work and also returns less data.

Each completed case stores a REST duration for every write. Pair each observed version
with its own response even when callbacks coalesce. Subtract measured callback wall time
from send-to-conversion latency to estimate the time before callback entry. The remaining
gap relative to the response includes scheduling, SDK and transport effects. REST and
listener delivery race, so a negative gap is possible. Android direct runs also split wall
time across Java encoding, the rest of the path to managed entry and managed decoding.
This cannot separate individual causes inside the Firestore SDK.

If final backlog convergence exceeds 60 seconds, record the last version at the deadline,
dispose the listener and display probe, settle and continue the sweep. Initialization,
callback and cleanup failures still interrupt the run. **Any timeout fails the run.**
The launcher leaves matching failed run diagnostics in `pending/partial.md` when at
least one 50-write checkpoint exists. It never promotes them into a successful summary.
Regenerate a diagnostic for a failed app run with matching host and app identity using
`python3 scripts/summarize-workload.py "$RUN_DIR" backlog-reverse peerless-direct --partial`.
Earlier five-case runs remain readable without a deadline marker or the new stage data.

### Locating delay on Android

Android direct backlog sweeps opt into a timing wrapper around the Google Tasks main
executor. All other profiles and public listeners keep their existing dispatch path.
The wrapper timestamps submission on the SDK thread and associates that timestamp
with the exact runnable while it executes. The shim already timestamps Java listener
entry before encoding. The difference is `dispatch_us` in the samples CSV. It includes
the post, waiting for the main thread, and any work inside the runnable before listener
entry. It is an upper bound on time in that main queue. The clock reads and extra
wrapper can perturb scheduling.

For each observed update, subtract callback wall time, dispatch and the corresponding
REST request duration from write-to-conversion latency. This estimates elapsed time
from REST completion to the SDK requesting dispatch. A negative value means dispatch
was requested before the REST response arrived. The emulator, transport, Firestore
client, contention and earlier callback work can all influence the measurement.
Compare the two parts per version before computing percentiles. Subtracting aggregate
percentiles would combine different events. The older reports have no submission
timestamps and cannot make this distinction.

[Paired Pixel measurements](../results/mobile-workloads/20261224-dispatch/README.md)
compare the timing budget across all six cases. The five-document page and the 10-
and 100-document collections stayed within that budget on this hardware. Start small
and measure rendering alongside listener delivery.

**Match diagnostic builds to the package source.** The Android benchmark uses
internal managed and JNI methods, including `listenScheduled` and `dispatchStartNanos`.
Use a candidate built from the same source as the harness. The earlier
`0.1.0-preview.12` package lacks these methods. To replay its repeat-cycle evidence,
use the harness from [#139](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/pull/139)
before this instrumentation. Rebuild the candidate for the combined source before
qualifying the new diagnostics. Normal public application APIs do not require these probes.
