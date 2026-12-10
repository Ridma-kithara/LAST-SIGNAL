# Verification

All D25 results below were produced on the final D25 macOS Intel build
(`8b75cc11…c7ef1`, 2304×1440, macOS Intel test host) on 11 December 2026 unless stated
otherwise. Every run exited 0. The D24 numbers are preserved as history, not replaced.

| Suite | Result | What it asserts |
|---|---|---|
| `-verifyD25Play` | **39 / 39** | Asynchronous loading screen and milestones, blocked input, combat clips, four-bus mix applied and persisted, real light/heavy damage, guard reduction, dodge i-frames, stamina refusal, **exactly one AudioListener in the island, active island music, built ambience, audible master, 43/43 D25 clips** |
| `-verifyD25` | **61 / 61** | 31-entry catalogue, M1→M30 + D12 walkthrough, real D12 charger/frame/decision gate, 14 cinematic clips, menu title stages, 14 characters, four wildlife species, ending precedence |
| `-verifyD23` | **113 / 113** | 31-entry catalogue, M1–M30 + D12 chain, D12 station/objective resolution, M30 → ending resolution |
| `-verifyD24` | **41 / 41** | Preserved D24 acceptance: cast prefabs, Rowan's live rig, menu/startup, save/Continue, Field Cutter |
| `-verifyStartup` | **14 / 14** | Three ident stages, skip path, no ident replay, menu options present |
| D25 distribution checksums | **434 / 434 OK** | `Builds/Release/D25_RELEASE_SHA256.txt` (rebuilt 11 December 2026) |
| D25 release packages | **3 / 3 OK** | `Builds/Release/D25_RELEASE_ASSETS_SHA256.txt` |
| D24 distribution checksums (preserved) | **436 / 436 OK** | `Builds/Release/D24_RELEASE_SHA256.txt` |
| D24 build-tree manifest (preserved) | **942 / 942 at build** | Historical record; 506 debug entries were not carried into the release |
| D23 baseline checksums (preserved) | **316 / 316 OK** | `Builds/Release/prior_release_checksums/D23_RELEASE_SHA256.txt` |
| D24 evidence manifest (preserved) | **63 / 63 OK** | `Documentation/04_Audit/Evidence/D24/D24_EVIDENCE_MANIFEST.sha256` |

The machine-readable D25 record is
`Documentation/04_Audit/Evidence/D25/D25_BUILT_PLAYER_VERIFICATION.json`.

## D12 gate

The walkthrough drives the gate through the shipped interaction path: pre-charge
checklist, charger breaker, frame-path station opening the real `FrameConsole`, a legal
Disclosure commit with one mast disabled, the two-option Counterweight panel and the
final PSN message panel. It does not use an `ApplyForTest` shortcut. D12 sits between
M28 and M29 and raises `d12_complete`.

## Performance

Reference host, 2304×1440, island scene (D24 measurement preserved; D25 does not claim
a new frame-rate target):

| Metric | Value |
|---|---|
| Average frame rate | 32.5 fps |
| Mean frame time | 30.74 ms |
| p95 / p99 | 38.63 ms / 41.05 ms |
| Longest frame | 44.02 ms |
| Script time | 10.02 ms |
| Frames sampled | 859 |

The performance report states plainly that this is below 60 fps on the 2019 Intel host.

## What verification does not prove

- Combat checks are assertion-based and use one live Warden; they do not prove that every
  encounter in every mission feels balanced to a human player.
- It is assertion-based, not human acceptance testing of every mission branch.
- Windows x64 and Apple Silicon were built but never launched; every build record keeps
  `runtime_tested_on_host: false`.
- The 14 prefabs resolving is a coverage check, not evidence of AAA character quality.
- C01-A and C10 exist in the cinematic library but have no automatic playback trigger.
- Voice, lip-sync, original score and final mix do not exist.

Reproduce:

```bash
cd LAST_SIGNAL
shasum -a 256 -c Builds/Release/D25_RELEASE_SHA256.txt
APP="Builds/macOS/Intel/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL"
"$APP" -verifyD25Play ; "$APP" -verifyD25 ; "$APP" -verifyD24
"$APP" -verifyStartup ; "$APP" -verifyD23
```

`-verifyD25Play` also writes `D25_PLAY_VERIFY.log` and two screenshots under
`Documentation/04_Audit/Evidence/D25/`.

Full D25 record: `Documentation/07_D25_Production/D25_PRODUCTION_MATRIX.md`.
