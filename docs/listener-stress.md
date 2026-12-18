# Mobile listener stress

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
