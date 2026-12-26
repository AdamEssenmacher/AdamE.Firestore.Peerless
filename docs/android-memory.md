# Isolate Android native heap growth

This is a diagnostic companion to the [mobile workload soak](mobile-workloads.md).
It runs the verified Release NativeAOT benchmark with direct buffer delivery and an
in-memory Firestore cache. It measures process counters. It cannot, by itself, assign
a byte to a particular listener, or qualify a NuGet package.

## Run on one dedicated Pixel

Use a quiet host, USB debugging on an already authorized test phone and a dedicated
demo Firestore emulator. Keep the app visible and the device unlocked. Choose unused
ports, run the emulator configuration below in a private working directory and leave
it running during the experiment. The launcher deletes this emulator's documents.

```json
{
  "emulators": {
    "firestore": { "host": "127.0.0.1", "port": 8686, "websocketPort": 9156 },
    "hub": { "port": 4556 },
    "logging": { "port": 4656 },
    "ui": { "enabled": false },
    "singleProjectMode": true
  }
}
```

```bash
# In the private directory containing the above firebase.json
JAVA_TOOL_OPTIONS=-XX:ActiveProcessorCount=3 firebase emulators:start --only firestore --project demo-peerless
```

In a second shell, from the repository root, select the approved device explicitly.

```bash
export ALLOW_DEVICE=1 FIRESTORE_PORT=8686 FIREBASE_HUB_PORT=4556
export DOTNET_PROCESSOR_COUNT=3 JAVA_TOOL_OPTIONS=-XX:ActiveProcessorCount=3 BUILD_ARGS=-m:1
scripts/run-android-benchmark.sh "$ANDROID_SERIAL" peerless-direct --es memoryStudy hour
```

Use `smoke` for a wiring check, `trace` for a short profiler run, `hour` for
20 active minutes per phase or `extended` for 60 per phase. The trace profile uses
a separate build tree and a 15-second attachment window. It does not enable profiling
or collect a trace on its own. No study mode changes global settings or clears logcat.
The app holds the screen awake only while it is visible and running the study.
The runner requires an unused reverse port and removes its own forwarding rule.
Stop the dedicated emulator after testing.

## Compare the three phases

Each launch runs all three phases in a single process, after ordinary verification.
Each phase starts with an independent 100-document collection. A REST writer targets
five serialized updates per second to the first document and a display callback runs
throughout each phase. There is no catch-up burst after a slow commit.

1. **Writer** has no study listeners. The process still includes the SDK and its
   verification caches, the app, the writer, display probe and file output.
2. **Fixed** adds a 100-document listener and a five-document limited query
   including metadata. Both remain registered until the phase ends.
3. **Replace** also detaches and reattaches the limited query after each 300 writes
   except the final boundary. Smoke uses ten writes per replacement.

Every block with listeners checks both listeners' convergence at its last version. A replacement
also waits for server confirmation. Missing intermediate versions can reflect
coalescing, so compare the delivered and written counts. The clock for each block
excludes any scheduled full collections between blocks. There are six ordinary
samples per 300 writes and one forced settle per minute of target writes in the
hour and extended profiles. The trace profile settles every 150 writes and smoke
every ten. After each phase the app releases both registrations and the display
callback and takes three more settles with a one-second pause before each.
The active registration count covers the harness. It cannot detect a native
registration retained after a successful disposal call.

Both listeners get [changes-only frames](mobile-api.md#how-query-snapshots-are-delivered), as an app's
do. The `queryFrames: memoryStudy:` line of the run file says which frames they got and how many. The
results published so far used full frames, so do not compare them directly with new runs.

## Separate startup and GC effects

The original profiles run writer, fixed, then replace. Use the pairs below to put
replacement first, followed by fixed and writer, in a new process for each launch.
Use the same signed Release build and emulator setup throughout. Avoid concurrent
builds or device tests and record host load during each run.

| Profile | Blocks per phase | Forced collections during active blocks |
|---|---|---|
| `short-reverse` | 4 × 30 seconds | At every block end |
| `short-deferred` | 4 × 30 seconds | None |
| `hour-reverse` | 20 × 60 seconds | At every block end |
| `hour-deferred` | 20 × 60 seconds | None |

For example, replace `hour` in the command above with `hour-deferred`. Use the
short pair to check the effect of forced GC under the same phase order. Use
the hour pair for a sustained comparison. A short run alone cannot establish a
plateau. The runtime may collect naturally in every profile.

Each reversed phase begins with a forced baseline. After the final block and
disposal, take ordinary readings immediately and at ten-second intervals through
30 seconds (`idle-0` through `idle-3`). Then take the original three forced
settles (`removed-1` through `removed-3`). Compare the last block, the idle
interval and the first forced reading separately. Deferred block readings and
all idle readings omit settled weak and surfaced peer counts. The CSV still
reports current global references at each reading. A rise first seen during
forced collection may reflect the runtime's GC bridge, as seen in the
[earlier native trace](../results/mobile-workloads/20261224-android-memory/README.md).

Caches and allocator state can carry over across phases. A slope difference
alone cannot establish causality. The repeated collections also perturb the
unforced one-hour soak. Look at process-wide allocated bytes, settled and active native
heap medians, final post-removal levels, Gen 2 collection counts and JNI counts
together. Do not classify a single unreplicated run as a leak or as a release pass.

## Evidence and replay

The launcher defaults to `~/.peerless/qualification/android-memory`. Keep raw
files, boot timestamps, paths, device diagnostics, profiles and failed artifacts
private. Recheck a result using its original profile.

```bash
python3 -I scripts/android_memory.py "$RUN_DIRECTORY" hour
```

Only `memory.csv` and `summary.md` are intended for publication after review.
The CSV reports elapsed time from the first baseline. It includes managed heap,
cumulative managed allocation and pause time, process native heap allocated bytes,
registration count and .NET JNI references. Weak JNI references and surfaced
peers are measured only at settles. For trace correlation use the private
`bootNs` rows on the device boot clock, never wall-clock time on the host.
