# Mobile listener stress

## Physical qualification for #75 and #76

[December 26 device results](../results/device-qualification/20261226/README.md) include stress
checkpoints and OS suspension from the Pixel 9 Pro XL and iPhone SE with changes-only frames, the
default for query listeners. The [December 18](../results/device-qualification/20261218/README.md) and
[December 23](../results/device-qualification/20261223/README.md) checks were run with full frames,
before that became the default.

Use a clean checkout with .NET 11 and the appropriate mobile workloads. Run on one explicitly selected
test device at a time. The read-only preflight checks device identity and readiness, signing inputs on
iOS and the Firebase emulator hub. It does not verify that a signing key or profile can sign the build.

Start a dedicated demo Firestore emulator as described below. For iPhone or iPad, use the LAN configuration
on a trusted test network, allow Local Network for Peerless Bench, set CODESIGN_KEY and
CODESIGN_PROVISION, and set LAN_HOST if the device reaches this Mac on another interface. Keep the
device unlocked. In the default mode, follow the Home and reopen prompts three times. Select a wired, paired iPhone or iPad by
UDID. For Android connect only one USB phone, approve adb and select its exact serial.

**The run command installs over the benchmark app, clears the demo database twice and controls the
benchmark foreground state. Android polls app-owned files and leaves logcat and global settings untouched.**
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

# Select the dedicated tablet and verify its signed deployment separately.
python3 -B scripts/qualify_listeners.py preflight ipad --target "$TEST_IPAD_UDID"
python3 -B scripts/qualify_listeners.py run ipad --target "$TEST_IPAD_UDID" \
  --confirm-test-device --seed 7501 --output "$HOME/peerless-ipad.json"
~~~

The Apple selectors match the requested device family, USB transport, pairing and developer readiness.
For `ipad`, replay checks the physical model and OS against the host and the app in both phases.
Each phase must report UIKit's native `Pad` idiom. A missing marker, phone compatibility mode or a simulator
is rejected. The tablet selector supports older tablets too. Record the model and confirm which required
hardware profile it satisfies before copying results to the release record.

After the full stress run, the host validates the launch, all 1,000 cycles and the settled measurements.
A failed command or invalid evidence stops the run before a second preflight, install or database reset.
A valid stress run produces a private `stress.json` even if lifecycle verification later fails. The final
report rechecks both phases together. A failed step exits nonzero.
The `--output` option replaces the previous report only after validation and a successful write.
Without it, the command prints the JSON to stdout.

The runner prints the evidence directory on stderr. Each attempt gets a new owner-only directory under
`~/.peerless/qualification/`. Choose another private parent outside the checkout with `--evidence-root`.
Both successful and failed attempts stay there until you remove them. Raw logs can contain unrelated
device logs, network details, identifiers and signing metadata. Keep them out of source control and
share only the sanitized JSON after review.

~~~sh
python3 -B scripts/qualify_listeners.py report "$PRIVATE_EVIDENCE_DIRECTORY"
~~~

Replay validates both runs against the saved preflight manifest. It checks the commit, launch IDs,
physical-device metadata, endpoint, NativeAOT, verification results, 1,000-cycle schedule, settled
resource readings, six external writes and both listener deliveries for every version. It exports only
validated fields. These reports assume trusted local artifacts. They do not attest device identity
cryptographically or establish the duration of OS process suspension.

### Require OS suspension observations

Pass `--require-suspension` to any `run` command above for the additional checks in #76. For iPhone or iPad
also set `DEVELOPMENT_TEAM` to the Apple team ID with a locally installed Xcode-managed wildcard
development profile for the test device. Check **Settings → Developer → Enable UI Automation** on the
test device and keep it unlocked. The benchmark itself still uses the signing settings above.
The equivalent option for individual lifecycle runs is `PEERLESS_REQUIRE_SUSPENSION=1`.

* On Android, use a recent test OS with `am freeze`, `am unfreeze` and `dumpsys activity processes`
  support. After Home, the host requests a non-sticky freeze of the benchmark package only. It checks
  `isFrozen=true` in the benchmark process record for the original PID before and after the external
  write, then requests an unfreeze even if the check or write failed. This exercises a directed freeze.
  The OS can otherwise keep its previous foreground app runnable for the entire test.
* On iPhone and iPad, Xcode builds a separate temporary XCTest runner with a unique bundle ID. Its first
  marker timeout starts only after the benchmark build, install and launch. XCTest presses Home,
  waits for `XCUIApplicationStateRunningBackgroundSuspended`, and checks the same state again when
  the host confirms the write. File markers in the runner's own container coordinate activation with
  the host. Keep the screen unlocked and let XCTest perform all three rounds. The host disables test
  diagnostics, requests no screen captures, discards test attachments and removes the runner on exit.
  If the device disconnects during cleanup, remove the temporary ListenerProbe-Runner from the device.
  A simulator can exercise this flow without signing.

The host transcript must tie all six observations to the correct launch, platform and write order.
The exported `suspension` field names the method and the versions sampled on both sides. These samples
do not measure how long the process was suspended or guarantee continuous suspension between them.
Missing observations fail strict qualification. Default runs and older reports without those observations
retain the explicit `not independently confirmed` status.

## Individual stress runs

Run one platform at a time against a dedicated Firestore emulator. These commands use the benchmark
runners, **clear the demo-peerless database**, install over the benchmark app and collect local logs.
Android uses the benchmark’s own result files without clearing logcat or changing global settings. Use dedicated test devices.

~~~sh
firebase emulators:start --only firestore --project demo-peerless
# In a second shell, substitute the target serial or UDID.
scripts/run-listener-stress.sh android emulator-5650 short 7501
scripts/run-listener-stress.sh ios "$SIMULATOR_UDID" short 7501
~~~

The short run uses 12 cycles. For physical-device qualification in #75, use 1,000 cycles on
each platform. The Android phone needs adb reverse. The iPhone or iPad needs the signed build and
LAN emulator described in [the Apple device runner](../scripts/run-ios-device-benchmark.sh).
Set CODESIGN_KEY and CODESIGN_PROVISION before running that command.

~~~sh
ALLOW_DEVICE=1 scripts/run-listener-stress.sh android "$TEST_PHONE_SERIAL" full 7501
# After switching to the LAN emulator for the iPhone
scripts/run-listener-stress.sh iphone "$TEST_PHONE_UDID" full 7501
scripts/run-listener-stress.sh ipad "$TEST_IPAD_UDID" full 7501
~~~

Each cycle registers two Peerless listeners on the same query of 100 documents. A new version sent via emulator
REST triggers callback disposal or an external race. The witness must observe a later write after the
subject stops. A seeded shuffle covers four schedules in every group of four cycles. The subject stops
before first delivery, inside its own callback, while a callback is active, or from two workers
released together. Android alternates direct and byte-array delivery. GC pressure is seeded too.
A listener's first result often holds the cycle's first write already, and it is always a full frame. In every
other group of four cycles both listeners therefore have their first results before that write, so the subject stops
in or after a changes-only frame.

Version v writes the document at v modulo 100, so the newest version in a result says what each of the
100 documents must hold. Every callback checks all of them. A lost, misplaced or stale change fails the run.

The listeners get [changes-only frames](mobile-api.md#how-query-snapshots-are-delivered), as an app's do. Set
`PEERLESS_FULL_QUERY_FRAMES=1` for the same run with full frames. The `queryFrames: stress:` line of the run
file says which frames they got and how many. The `listenerResult: stress:` line says how many documents they
listened to. Runs without it, from before that check was added, listened to a single document. A report of a run
that has it is refused if the listeners asked for changes-only frames and got fewer than the updates that can't
have been part of a first result: 1,625 in 1,000 cycles. The lifecycle check below takes the same setting and
writes the same two lines with `lifecycle:`.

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
scripts/run-listener-lifecycle.sh ipad "$TEST_IPAD_UDID"
~~~

The host backgrounds Android with Home and opens Settings on the simulator. On a signed test iPhone or iPad
follow the console prompts to leave and reopen the running app. Keep the screen unlocked. The benchmark
models page navigation by disposing the visible page listener before leaving and creating a new generation
on each return. One overlapping listener stays active for all three rounds. Both listen to 100 documents and check
all of them in every callback, as the stress run does.

In the default mode the host waits for the platform background callback, waits six seconds, then updates
one document of the launch-specific collection through the Firestore emulator REST API. A response must confirm the
written version. After resuming, both listeners must converge before the host sends a second update.
The app rejects stale generations and checks callback retention after forced collections. Background
and foreground markers establish OS transitions. They cannot prove the precise time that the OS
suspended the process. The simulator and emulator do not replace physical qualification.

Check lifecycle-host.txt and the run file for the ordered transitions, generations and version numbers.
A failed transition leaves the collected files in pending/. The usual benchmark smoke run follows a
successful lifecycle check. Avoid pooling these runs with performance measurements.
