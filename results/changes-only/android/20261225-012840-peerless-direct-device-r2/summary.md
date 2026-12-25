# peerless-direct summary

mode: peerless-direct  
launchId: adcea7c5ccda443c935692cc06c670c5  
traceRace: False  
project: demo-peerless  
emulator: 127.0.0.1:8181  
runtime: .NET 11.0.1  
nativeAot: True  
device: Pixel 9 Pro XL API 37 arm64-v8a  
byteArrayCopy: counted  
sizes: 10,100,500,1000  
updatesPerSize: 20  
singleUpdates: 50  
stopwatchFrequency: 1000000000  
gc: server=False latency=NoGCRegion available=16340099072  
verify: identical (11 documents, 465 values)  
disposeRace: ok (20 disposals from the thread pool while frames arrived, 10 of them while a callback was running; one from inside a callback)  
refusedListen: ok (IllegalStateException: The client has already been terminated); settled GREFs before 74, after 10 refused listens 76  
outcome: completed

Per callback, medians with [min–max]. Wall and CPU in ms; alloc in KB.

*GREF peak* is the highest .NET-side JNI global reference count seen during the callback (sampled after each
document), as an absolute count: **what an app sees**, since an app never forces the settles this benchmark
does. *Peak over settled* is that peak minus the count at the last settle point (forced .NET and Java GC).
Subtracting removes only the references that survive a full GC; references earlier callbacks left for the GC
since that settle are still included, so the figure grows with the number of callbacks since the settle.
Cadence: a settle before listening, after the initial snapshot, and after every 5th update in the query phases; every 12th update in the single-document phase; every update in the warmup. *Update, after a settle* rows are the updates that come
straight after a settle point; *update* rows are the rest. The .NET counter excludes ~435 cached
java.lang.Class references that ART's own table (below) includes.

| phase | docs | kind | n | values | wall ms | main-thread CPU ms | GC pause ms | gen0 GCs | alloc KB | GREF peak | peak over settled | write→done ms |
|---|---:|---|---:|---:|---|---|---|---:|---:|---|---|---:|
| warmup | 10 | initial | 1 | 440 | 2.8 [2.8–2.8] | 2.7 [2.7–2.7] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 9.0 [9.0–9.0] |  |
| warmup | 10 | update, after a settle | 3 | 440 | 1.9 [1.2–2.2] | 1.9 [1.2–2.1] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 55 |
| query | 10 | initial | 1 | 440 | 1.0 [1.0–1.0] | 1.0 [1.0–1.0] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 10 | update, after a settle | 4 | 440 | 1.3 [0.6–1.4] | 1.3 [0.6–1.4] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 54 |
| query | 10 | update | 16 | 440 | 1.5 [0.9–2.6] | 1.5 [0.9–2.4] | 0.0 [0.0–0.0] | 0 | 36 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 53 |
| query | 100 | initial | 1 | 4400 | 12.4 [12.4–12.4] | 12.2 [12.2–12.2] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 100 | update, after a settle | 4 | 4400 | 9.3 [5.8–13.7] | 9.0 [5.7–13.6] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 105 |
| query | 100 | update | 16 | 4400 | 7.1 [4.8–12.4] | 6.9 [4.6–12.1] | 0.0 [0.0–0.0] | 0 | 345 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 104 |
| query | 500 | initial | 1 | 22000 | 34.0 [34.0–34.0] | 33.1 [33.1–33.1] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 500 | update, after a settle | 4 | 22000 | 21.5 [14.5–23.8] | 21.2 [14.2–23.3] | 0.0 [0.0–0.0] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 183 |
| query | 500 | update | 16 | 22000 | 27.0 [15.6–42.1] | 26.6 [15.3–40.1] | 0.0 [0.0–17.2] | 0 | 1724 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 176 |
| query | 1000 | initial | 1 | 44000 | 51.2 [51.2–51.2] | 50.3 [50.3–50.3] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 3.0 [3.0–3.0] |  |
| query | 1000 | update, after a settle | 4 | 44000 | 44.1 [34.7–47.1] | 43.3 [33.9–46.0] | 0.0 [0.0–0.0] | 0 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 265 |
| query | 1000 | update | 16 | 44000 | 42.6 [35.0–56.7] | 42.0 [34.4–55.8] | 8.8 [0.0–14.4] | 1 | 3449 | 83.0 [83.0–83.0] | 0.0 [0.0–0.0] | 271 |
| document | 1 | initial | 1 | 44 | 0.3 [0.3–0.3] | 0.3 [0.3–0.3] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 4.0 [4.0–4.0] |  |
| document | 1 | update, after a settle | 5 | 44 | 0.3 [0.2–0.5] | 0.3 [0.2–0.5] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 17 |
| document | 1 | update | 45 | 44 | 0.5 [0.1–0.9] | 0.5 [0.1–0.8] | 0.0 [0.0–0.0] | 0 | 5 | 84.0 [84.0–84.0] | 0.0 [0.0–0.0] | 16 |

## Where the time goes (Peerless: Java side vs .NET side)

Medians. *Java→.NET* runs from the Java callback's entry to entry into .NET: encoding, copying into the
delivery buffer and the JNI call. *.NET* runs from there to the snapshot fully decoded.

| phase | docs | kind | frame KB | Java encode ms | Java encode CPU ms | Java→.NET ms | .NET decode ms | end-to-end ms |
|---|---:|---|---:|---:|---:|---:|---:|---:|
| warmup | 10 | initial | 7.1 | 1.23 | 1.08 | 2.00 | 0.85 | 2.85 |
| warmup | 10 | update, after a settle | 7.1 | 1.31 | 1.30 | 1.47 | 0.44 | 1.91 |
| query | 10 | initial | 7.0 | 0.33 | 0.33 | 0.54 | 0.45 | 0.98 |
| query | 10 | update, after a settle | 7.0 | 0.83 | 0.78 | 0.98 | 0.35 | 1.33 |
| query | 10 | update | 7.0 | 1.00 | 0.95 | 1.08 | 0.43 | 1.50 |
| query | 100 | initial | 70.8 | 9.27 | 9.15 | 10.18 | 2.25 | 12.43 |
| query | 100 | update, after a settle | 70.8 | 7.46 | 7.34 | 7.63 | 1.48 | 9.26 |
| query | 100 | update | 70.8 | 4.55 | 4.43 | 4.70 | 2.35 | 7.08 |
| query | 500 | initial | 355.9 | 26.39 | 25.63 | 27.37 | 6.64 | 34.01 |
| query | 500 | update, after a settle | 355.9 | 14.34 | 14.13 | 14.48 | 6.84 | 21.53 |
| query | 500 | update | 355.9 | 17.64 | 17.29 | 17.81 | 7.46 | 27.02 |
| query | 1000 | initial | 713.4 | 40.96 | 40.16 | 41.97 | 9.21 | 51.17 |
| query | 1000 | update, after a settle | 713.4 | 35.05 | 34.46 | 35.33 | 8.79 | 44.05 |
| query | 1000 | update | 713.4 | 26.52 | 26.11 | 26.75 | 17.33 | 42.59 |
| document | 1 | initial | 0.7 | 0.09 | 0.09 | 0.24 | 0.05 | 0.30 |
| document | 1 | update, after a settle | 0.7 | 0.15 | 0.11 | 0.21 | 0.09 | 0.30 |
| document | 1 | update | 0.7 | 0.25 | 0.24 | 0.31 | 0.15 | 0.48 |

Emergency GCs forced by the runtime's GREF threshold (logcat `monodroid-gc`, whole run): 0

Partial snapshots skipped: 0

## Settled references (after forced .NET + Java GC)

| phase | docs | point | GREF | weak GREF | surfaced peers |
|---|---:|---|---:|---:|---:|
| warmup | 10 | before-listen | 74 | 0 | 22 |
| warmup | 10 | after-initial | 83 | 0 | 25 |
| warmup | 10 | after-update-1 | 83 | 0 | 25 |
| warmup | 10 | after-update-2 | 83 | 0 | 25 |
| warmup | 10 | after-update-3 | 83 | 0 | 25 |
| warmup | 10 | after-remove | 80 | 0 | 22 |
| query | 10 | before-listen | 80 | 0 | 22 |
| query | 10 | after-initial | 83 | 0 | 25 |
| query | 10 | after-update-5 | 83 | 0 | 25 |
| query | 10 | after-update-10 | 83 | 0 | 25 |
| query | 10 | after-update-15 | 83 | 0 | 25 |
| query | 10 | after-update-20 | 83 | 0 | 25 |
| query | 10 | after-remove | 80 | 0 | 22 |
| query | 100 | before-listen | 80 | 0 | 22 |
| query | 100 | after-initial | 83 | 0 | 25 |
| query | 100 | after-update-5 | 83 | 0 | 25 |
| query | 100 | after-update-10 | 83 | 0 | 25 |
| query | 100 | after-update-15 | 83 | 0 | 25 |
| query | 100 | after-update-20 | 83 | 0 | 25 |
| query | 100 | after-remove | 80 | 0 | 22 |
| query | 500 | before-listen | 80 | 0 | 22 |
| query | 500 | after-initial | 83 | 0 | 25 |
| query | 500 | after-update-5 | 83 | 0 | 25 |
| query | 500 | after-update-10 | 83 | 0 | 25 |
| query | 500 | after-update-15 | 83 | 0 | 25 |
| query | 500 | after-update-20 | 83 | 0 | 25 |
| query | 500 | after-remove | 80 | 0 | 22 |
| query | 1000 | before-listen | 80 | 0 | 22 |
| query | 1000 | after-initial | 83 | 0 | 25 |
| query | 1000 | after-update-5 | 83 | 0 | 25 |
| query | 1000 | after-update-10 | 83 | 0 | 25 |
| query | 1000 | after-update-15 | 83 | 0 | 25 |
| query | 1000 | after-update-20 | 83 | 0 | 25 |
| query | 1000 | after-remove | 80 | 0 | 22 |
| document | 1 | before-listen | 80 | 0 | 22 |
| document | 1 | after-initial | 84 | 0 | 25 |
| document | 1 | after-update-12 | 84 | 0 | 25 |
| document | 1 | after-update-24 | 84 | 0 | 25 |
| document | 1 | after-update-36 | 84 | 0 | 25 |
| document | 1 | after-update-48 | 84 | 0 | 25 |
| document | 1 | after-remove | 81 | 0 | 22 |

## ART's JNI tables (ground truth)

| phase | docs | point | ART global refs | ART weak global refs | largest global kinds |
|---|---:|---|---:|---:|---|
| warmup | 10 | before-listen | 635 | 116 | 549 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial-unsettled | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-initial | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-1 | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-2 | 639 | 116 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-update-3 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| warmup | 10 | after-remove | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | before-listen | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial-unsettled | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-initial | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-5 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-10 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-15 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-update-20 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 10 | after-remove | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | before-listen | 636 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial-unsettled | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-initial | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-5 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-10 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-15 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-update-20 | 639 | 115 | 550 java.lang.Class; 6 android.os.Binder; 4 java.lang.String; 4 java.lang.ref.WeakReference; 4 android.os.Handler$MessengerImpl; 3 dalvik.system.PathClassLoader |
| query | 100 | after-remove | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | before-listen | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial-unsettled | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-initial | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-5 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-10 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-15 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-update-20 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 500 | after-remove | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | before-listen | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial-unsettled | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-initial | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-5 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-10 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-15 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-update-20 | 634 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| query | 1000 | after-remove | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | before-listen | 631 | 115 | 550 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial-unsettled | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-initial | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-12 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-24 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-36 | 635 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 android.os.Binder; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.content.ContentProvider$Transport |
| document | 1 | after-update-48 | 629 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
| document | 1 | after-remove | 626 | 118 | 551 java.lang.Class; 4 java.lang.String; 4 java.lang.ref.WeakReference; 3 dalvik.system.PathClassLoader; 3 android.os.Binder; 3 android.content.ContentProvider$Transport |
