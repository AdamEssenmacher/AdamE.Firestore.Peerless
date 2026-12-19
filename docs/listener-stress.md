# Mobile listener stress

## Physical qualification for #75 and #76

[December 18 device results](../results/device-qualification/20261218/README.md) include stress
checkpoints and lifecycle traces from the Pixel 9 Pro XL and iPhone SE.

Use a clean checkout with .NET 11 and the appropriate mobile workloads. Run on one explicitly selected
test device at a time. The read-only preflight checks device identity and readiness, signing inputs on
iOS and the Firebase emulator hub. It does not verify that a signing key or profile can sign the build.

Start a dedicated demo Firestore emulator as described below. For iPhone, use the LAN configuration
on a trusted test network, allow Local Network for Peerless Bench, set CODESIGN_KEY and
CODESIGN_PROVISION, and set LAN_HOST if the phone reaches this Mac on another interface. Keep the
phone unlocked and follow the Home and reopen prompts three times. Select a wired, paired iPhone by
UDID. For Android connect only one USB phone, approve adb and select its exact serial.

**The run command installs over the benchmark app, clears the demo database twice and controls the
benchmark foreground state. Android also clears logcat and temporarily changes the hidden API policy.**
Run the following commands in a separate shell from the Firestore emulator. Use a private destination
outside the checkout for the JSON report.

~~~sh
python3 -B scripts/qualify_listeners.py preflight android --target "$TEST_PHONE_SERIAL"
python3 -B scripts/qualify_listeners.py run android --target "$TEST_PHONE_SERIAL" \
  --confirm-test-device --seed 7501 --output "$HOME/peerless-android.json"

# Use the LAN emulator instead of the loopback server for the iPhone.
python3 -B scripts/qualify_listeners.py preflight iphone --target "$TEST_PHONE_UDID"
python3 -B scripts/qualify_listeners.py run iphone --target "$TEST_PHONE_UDID" \
  --confirm-test-device --seed 7501 --output "$HOME/peerless-iphone.json"
~~~

Each run uses the full stress schedule followed by lifecycle verification. A failed step exits nonzero.
The `--output` option replaces the previous report only after validation and a successful write.
Without it, the command prints the JSON to stdout. The runner prints a private temporary directory on stderr. Save that directory somewhere private before
temporary storage expires if you need to retain the original evidence. It can contain unrelated device
logs, network details, device identifiers and signing metadata. Only share the sanitized JSON after review.

~~~sh
python3 -B scripts/qualify_listeners.py report "$PRIVATE_EVIDENCE_DIRECTORY"
~~~

Replay validates both runs against the saved preflight manifest. It checks the commit, launch IDs,
physical-device metadata, endpoint, NativeAOT, verification results, 1,000-cycle schedule, settled
resource readings, six external writes and both listener deliveries for every version. It exports only
validated fields. These reports assume trusted local artifacts. They do not attest device identity
cryptographically or establish the duration of OS process suspension.

## Individual stress runs

Run one platform at a time against a dedicated Firestore emulator. These commands use the benchmark
runners, **clear the demo-peerless database**, install over the benchmark app and collect local logs.
Android also clears logcat and temporarily changes the hidden API policy. Use dedicated test devices.

~~~sh
firebase emulators:start --only firestore --project demo-peerless
# In a second shell, substitute the target serial or UDID.
scripts/run-listener-stress.sh android emulator-5650 short 7501
scripts/run-listener-stress.sh ios "$SIMULATOR_UDID" short 7501
~~~

The short run uses 12 cycles. For physical-device qualification in #75, use 1,000 cycles on
each platform. The Android phone needs adb reverse. The iPhone needs the signed build and
LAN emulator described in [the iPhone runner](../scripts/run-ios-device-benchmark.sh).
Set CODESIGN_KEY and CODESIGN_PROVISION before running that command.

~~~sh
ALLOW_DEVICE=1 scripts/run-listener-stress.sh android "$TEST_PHONE_SERIAL" full 7501
# After switching to the LAN emulator for the iPhone
scripts/run-listener-stress.sh iphone "$TEST_PHONE_UDID" full 7501
~~~

Each cycle registers two Peerless listeners on the same query. A new version sent via emulator REST
triggers callback disposal or an external race. The witness must observe a later write after the
subject stops. A seeded shuffle covers four schedules in every group of four cycles. The subject stops
before first delivery, inside its own callback, while a callback is active, or from two workers
released together. Android alternates direct and byte-array delivery. GC pressure is seeded too.
Replay with the same seed and .NET version to repeat the schedule. OS scheduling and SDK timing vary.

Inspect the launch directory printed by the runner. The run file records seed, cycle, schedule,
collection points and counters. The settled CSV includes peer counts before churn and every 100 cycles
plus the final point. Handle counts measure registrations and first successful disposals. Weak references
detect retained callback targets after forced collections, allowing the last pair to remain on a worker
stack. Neither count directly measures Firestore internals. The runner fails on late callbacks,
unexpected errors, older retained targets, unbalanced handle counts, missed writes or a 30-second
round timeout. A blocked round ends the run. The launcher adds 30 seconds per cycle and
per settle to its ordinary wait budget so full runs can finish on a slower LAN. Preserve pending results and raw logs locally.
Sanitize logs before sharing. A passing run does not explain the historical Pixel timeout in #72.

The stress phase precedes ordinary benchmark verification and a small smoke workload. Keep
these results separate from performance runs. CI runs a device-free coordinator test with a
deliberately broken subscription.

~~~sh
dotnet run --project tests/ListenerStress -c Release
~~~

## Background and foreground transitions

Use the same dedicated targets and emulator setup as above. Run one command at a time.

~~~sh
scripts/run-listener-lifecycle.sh android emulator-5684
scripts/run-listener-lifecycle.sh ios "$SIMULATOR_UDID"
ALLOW_DEVICE=1 scripts/run-listener-lifecycle.sh android "$TEST_PHONE_SERIAL"
scripts/run-listener-lifecycle.sh iphone "$TEST_PHONE_UDID"
~~~

The host backgrounds Android with Home and opens Settings on the simulator. On a signed test iPhone
follow the console prompts to leave and reopen the running app. Keep the screen unlocked. The benchmark
models page navigation by disposing the visible page listener before leaving and creating a new generation
on each return. One overlapping listener stays active for all three rounds.

The host waits for the platform background callback, allows six seconds for suspension, then updates
the launch-specific document through the Firestore emulator REST API. A response must confirm the
written version. After resuming, both listeners must converge before the host sends a second update.
The app rejects stale generations and checks callback retention after forced collections. Background
and foreground markers establish OS transitions. They cannot prove the precise time that the OS
suspended the process. The simulator and emulator do not replace physical qualification.

Check lifecycle-host.txt and the run file for the ordered transitions, generations and version numbers.
A failed transition leaves the collected files in pending/. The usual benchmark smoke run follows a
successful lifecycle check. Avoid pooling these runs with performance measurements.
