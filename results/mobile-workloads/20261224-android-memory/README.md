# Android native heap controls on December 24, 2026

One Pixel 9 Pro XL on Android API 37 ran the signed .NET 11.0.1 Release NativeAOT benchmark
from [c38ff8d](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/commit/c38ff8da6a7a9ec6211e56b4005d6d9396d58a2e).
The sustained run used ordinary direct-buffer delivery. Three phases shared one
process and wrote 6,000 updates each to the same first document within
each phase's 100-document collection. Both the fixed and replacement pairs of
listeners delivered **all 6,000 updates each**. All 19 replacements replayed the
expected boundary version. The three phases spent 3,668.59 s writing and checking
convergence, excluding their scheduled forced collections. This is an Android
diagnostic with local project references. It does not qualify a packaged candidate.

## What changed during the hour

The [hour summary](hour.md) and [432 time points](hour.csv) provide delivery,
display intervals, process memory, managed allocation, GC and JNI counters.
The numbered columns show medians of five consecutive 300-write block settles.
The last column is the median of three further readings after disposal. Units
are process-wide native heap allocated bytes.

| Phase | 1–5 | 6–10 | 11–15 | 16–20 | After removal |
|---|---:|---:|---:|---:|---:|
| Writer and display | 15,141,568 | 15,157,056 | 15,174,128 | 15,189,008 | 15,197,872 |
| Two fixed listeners | 15,240,384 | 15,245,344 | 15,252,992 | 15,268,064 | 15,408,848 |
| Replace the limited query | 15,418,848 | 15,420,672 | 15,421,280 | 15,421,904 | 15,421,360 |

Between blocks 6–10 and 16–20, allocation rose by **31,952 B without study
listeners**, 22,720 B with fixed listeners and 1,232 B with replacement. The
ordinary samples between settles showed a similar pattern. Their respective
30-sample medians moved by 28,584 B, 20,800 B and 4,496 B over those windows.
Repeated replacements did not produce the largest increase.

The largest step was **140,608 B between the last fixed-listener block and
the first post-disposal sample**. All three post-disposal readings agreed.
The next phase started 3,072 B higher still, and its own final disposal reduced
the counter by 672 B. The process ended 243,376 B above the writer baseline.
After the run, five same-PID `dumpsys meminfo` readings at 0, 15, 30, 60 and
90 seconds from the first idle check reported 15,070, 15,066, 15,065, 15,067
and 15,066 KiB in the Native Heap allocation column. These coarse readings
provide a separate idle check.

Each phase ended at zero harness registrations, 82 global references, zero
weak global references and 24 surfaced peers. The final managed heap was
461,080 B. The cumulative managed allocation counters changed by 57,252,736 B,
2,701,320,096 B and 2,702,435,264 B, respectively. Each phase included 138
Gen 2 collections, substantially influenced by the forced settles.

## Measurement conditions

The host was busy. We sampled its one-minute load average every 30 seconds.
Across the 126 readings the range was 26.76–953.48. For interior windows
1–20, 22–40 and 43–61 minutes from the launcher's start the respective
medians were 694.40, 66.19 and 615.16. A low-priority trace build and other
build and simulator work overlapped the writer phase. The fixed order and
varying host load limit cross-phase comparisons. No quiet-host claim is made.

Follow the [study instructions](../../../docs/android-memory.md) with the
dedicated demo Firestore ports shown there. We built both APKs separately with
`dotnet build -c Release -m:1 -p:PeerlessDiagnostics=false`, verified the package,
manifest, signature and SHA-256 and used a private launcher copy that substituted
each verified APK for its build and lookup steps. The normal APK had no
profileable entry. Both runs used the same installation, launch, database
reset, completion and verification logic. The ordinary APK SHA-256 was
`8083987d6748263701120f653c546a92f79bfbc47d3c0dbbd7974c429c81870e`.

## Allocation trace and uncertainty

A [second run](trace.md) used the [short trace profile](trace.csv) in a fresh
process. The fixed phase again had the largest step at removal, **149,456 B**
from 15,212,192 to 15,361,648. The profiler identified a specific contributor
to investigate in the runtime's GC bridge.

Perfetto recorded 73 dumps with one process and one heap, `libc.malloc`.
The first and last allocation timestamps were 5.16 s and 366.08 s after the
writer baseline. The first streaming request was rejected. The successful
in-memory retry covers most of writer, all of fixed and part of replacement.
It ends during replacement block 4, before final removal. The app counters
cover the entire run.

The last fixed block settled at 256.43 s. Between the dumps at 256.45 and
261.27 s, including two post-removal settles, three NativeAOT callsites
accounted for **142,408 B** of additional sampled live allocations. They
remained outstanding through the final dump. Two passed through
`NewObjectBucket` (73,224 and 65,088 B), the third through
`DynPtrArrayEnsureCapacityInternal` and `PushObject` (4,096 B). All three
involved `GCHeap::DiagWalkObject`, `PushAll` and `Ref_ScanBridgeObjects`.
The collection was called from `Probes.SettleAsync` in `MemorySettle`.
Other sites in that interval netted −16,384 B for an overall sampled
increase of 126,024 B. Sampling, bucket sizes and different timing prevent
an exact reconciliation with the process counter.

These are **net sampled bytes across the whole capture**, grouped by the
first relevant caller above the allocator. Sample counts are approximate.

| Caller group | Stacks | Net B |
|---|---:|---:|
| NativeAOT bridge object buckets | 2 | 138,312 |
| NativeAOT bridge pointer array | 1 | 4,096 |
| ART reference cache | 2 | 24,576 |
| ART thread attachment and creation | 2 | 20,544 |
| ART JIT code cache | 1 | 8,192 |
| ART bump pointer allocation | 3 | 12,288 |
| HWUI rendering | 2 | 8,192 |
| Total | 13 | 216,200 |

The trace locates the largest observed step in a runtime bridge walk during
forced collection. It cannot establish the lifetime of that memory after
tracing, prove a plateau, or identify every source of the earlier hour-long
soak trend. The writer-only drift and the forced GC effect argue for an
idle-host repeat with the order reversed and collections deferred to the
end before closing [#85](https://github.com/AdamEssenmacher/AdamE.Firestore.Peerless/issues/85).

## Reproducing the optional profiler pass

Use an authorized test device only. Save a signed normal APK for restoration.
Build with the same command as above, adding `--artifacts-path "$project/obj/memory-trace"`
and a temporary `-p:CustomAfterMicrosoftCommonTargets=/absolute/path/profile.targets`.
Use the Android benchmark project directory as `$project`. Make a private copy
of its manifest in `obj/memory-manifest/AndroidManifest.xml` and insert
`<profileable android:shell="true" />` inside its application element.
For this run the temporary targets file was equivalent to the following.

```xml
<Project>
  <PropertyGroup Condition="'$(MSBuildProjectName)' == 'AdamE.Firestore.Peerless.Benchmarks.Android'">
    <AndroidManifest>obj/memory-manifest/AndroidManifest.xml</AndroidManifest>
  </PropertyGroup>
</Project>
```

Use the same temporary MSBuild property in the launcher's `BUILD_ARGS` for
`--es memoryStudy trace` only. Inspect the manifest and signature first.
Attach [Perfetto heapprofd](https://perfetto.dev/docs/data-sources/native-heap-profiler)
to the exact running benchmark PID. The profile uses only this data source.
After checking the launch, collect locally with the following configuration
and keep the raw trace private. The duration here reproduces the successful
partial capture. Increase it to cover a whole fresh launch if attaching earlier.

```bash
umask 077
pid="$(adb -s "$ANDROID_SERIAL" shell pidof com.adame.firestore.peerless.benchmarks)"
[[ "$pid" =~ ^[0-9]+$ ]] || exit 1
adb -s "$ANDROID_SERIAL" shell -T perfetto --txt -c - -o - > "$PRIVATE/heap.pftrace" <<EOF
buffers { size_kb: 32768 fill_policy: DISCARD }
duration_ms: 365000
data_sources { config {
  name: "android.heapprofd"
  heapprofd_config {
    pid: $pid
    sampling_interval_bytes: 4096
    continuous_dump_config { dump_interval_ms: 5000 }
  }
} }
EOF
```

Restore the ordinary APK after the test, including on failure. Here we verified
the installed base APK against its original SHA-256 and the reverse port was
released. The temporary profileable APK SHA-256 was
`f7f5df118fc73f5c522b15fc2daa28b11729de66faa9bc2f96feeb20d3296499`.

Run [net-stacks.sql](net-stacks.sql) locally with Perfetto Trace Processor.
Verify that the capture contains only the expected process. Count each site
once, and correlate its dump timestamps with the private `bootNs` rows.
Inspect signed `size` changes grouped by `ts` in `heap_profile_allocation`
for interval totals. For the app library match the ELF build ID from
`llvm-readelf -n` against the mapping before resolving `rel_pc` values with
`llvm-addr2line -f -C -e <matching.dbg.so>`. This trace's build ID was
`5eb3e3ce4aa9d18d8e222e38eba4cef45b372e4f`. The two object-bucket stacks
shared the allocation frame at `0x3991b4` and differed at the next frame,
`0x387078` and `0x387108`. Keep original paths, PIDs and trace output private.
