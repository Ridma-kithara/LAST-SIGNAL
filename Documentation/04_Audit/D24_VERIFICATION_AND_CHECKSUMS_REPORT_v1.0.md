# D24 — Verification and Checksums Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Determination:** **THE FINAL D24 macOS INTEL PLAYER PASSES 41/41 D24 CHECKS, 14/14 STARTUP CHECKS AND 110/110 D23 REGRESSION CHECKS, ALL EXIT 0. THE CONSOLIDATED D24 DISTRIBUTION MANIFEST VERIFIES 436/436 AND THE PRESERVED D23 MANIFEST VERIFIES 316/316; THE 942-ENTRY BUILD-TIME MANIFEST IS KEPT AS THE BUILDER'S RECORD. THE WINDOWS AND APPLE SILICON BUILDS ARE STATIC/BUILD-VERIFIED ONLY.**

---

## A. Built-player verification results

| Suite | Command | Result | Where |
|---|---|---|---|
| D24 acceptance | `-verifyD24` | **41 passed / 0 failed, exit 0** | `Logs/D24_final_verifyD24.log` |
| Startup/menu | `-verifyStartup` | **14 passed / 0 failed, exit 0** | `Logs/D24_final_startup.log` |
| D23 regression | `-verifyD23` | **110 passed / 0 failed, exit 0** | `Logs/D24_release_verifyD23.log` |

### A.1 The 41 D24 checks

Startup and menu (12): three owner video clips load; total duration ≥ 12 s (13.2 s
delivered); three ordered stages; LAST SIGNAL sting present; menu controller loads;
cinematic menu layer runs; rain + dual fog layers animate; New Game / Continue /
Settings present; six authored camera shots; a moving camera with per-shot lens
change; the generated 4,450-tree forest; two additional menu compositions captured.

Campaign (2): mission service exists; campaign starts at M1.

Cast (10): 13 D24 prefabs load; 13 rigged and LOD-switched; 13 with three skinned
LOD meshes; 13 on URP materials; 13 heads with Blink/JawOpen/Smile/BrowRaise; Rowan's
player rig present and animated; Rowan's skinned mesh renders; all 14 canonical
characters instantiate together on the in-engine stage; three characters are posed
at two runtime bone states as cloth-deformation evidence; the 14-character resolution
check holds in the running player.

Wildlife (6): 51-animal population; four species placed (goat 12, gull 15, rat 21,
eel 3); 0 bad placements; 48 land animals grounded; 64 observed state transitions;
gulls take off and navigate in flight.

Field Cutter (4): inventory exists; cutter equips on HandR; swing executes; swing
completes and returns to rest.

Save/Continue (2): slot-3 write/read round-trip; Continue listing exposes the save.

### A.2 Evidence JSON

`Evidence/D24/D24_BUILT_PLAYER_VERIFICATION.json` records `passes: 41`,
`failures: 0`, `startup_videos: 3`, `canonical_characters: 14`, `wildlife: 51`,
species split, and the stated limitations.

## B. What is proven and what is not

**Proven on the final Intel player:** the startup video sequence and hand-off, the
animated menu, campaign start at M1, the 13 cast prefabs (rig, LODs, URP, shape
keys), Rowan's rig, 14 character resolution, 51 animals of four species with real
behaviour and valid placement, Field Cutter equip/swing, and save round-trip.

**Not proven:** the full M1–M30 playthrough on this final binary (the chain is
verified by the D23 content/regression suite and prior playthrough evidence, not a
single continuous 30-mission run), Windows runtime, Apple Silicon runtime, voice/
score, and the missing cinematics. The Word report and defect register state these
gaps.

## C. Release checksums

| Manifest | Entries | Verified | Notes |
|---|---:|---:|---|
| `Builds/Release/D24_RELEASE_SHA256.txt` | 436 | **436 / 436 OK** | Distribution manifest for the consolidated release: Windows x64, macOS Intel, Apple Silicon, Windows ZIP |
| `Builds/Release/D24_BUILD_TREE_SHA256_942.txt` | 942 | **942 / 942 at build time** | Build-time manifest of the original `D24` tree, kept unchanged. Not re-runnable from the consolidated layout: 506 debug entries (Apple Silicon dSYM/IL2CPP symbols, one burst cache) were not carried over |
| `Builds/Release/prior_release_checksums/D23_RELEASE_SHA256.txt` | 316 | **316 / 316 OK** | Preserved baseline; D23 bundle symlinked from `Archive.noindex/` |
| `Evidence/D24/D24_EVIDENCE_MANIFEST.sha256` | 63 | **63 / 63 OK** | All D24 evidence JSON/PNG, including the cast stage and menu shots |

**Re-capture note (9 December 2026).** The three verification suites were re-run from
the consolidated `Builds/macOS/Intel/` location (41/41, 14/14 and 110/110, all exit 0).
Sixteen capture files are non-deterministic renders — the three ident frames plus the
menu stage, eight cast-stage frames, the wildlife and Field Cutter shots — and were
rewritten by that run. `D24_EVIDENCE_MANIFEST.sha256` was regenerated over the current
files and verifies **63 / 63 OK**. The document media in
`Documentation/06_D24_Release/media/` still holds the 8 December frames; both sets are
captures of the same build. No hand-editing was performed on any capture.

Key artifact hashes:

| Artifact | SHA-256 |
|---|---|
| `Windows/x64/LAST SIGNAL.exe` | `fb0c712f30d435af802571a154a93b24f6f7e4a4c1b422c9f6540a62ebb15d6e` |
| `Windows/x64/UnityPlayer.dll` | `38db99e19730fad74e8cc21758c87ffe7387b7774ebd9a14405c62ae481f2550` |
| `Packages/LAST_SIGNAL_D24_Windows_x64.zip` | `566de7e3c113668570edf8a675795101d7530b8ba39df70801a8cce23ca84bc0` |
| `macOS/Intel/.../Contents/MacOS/LAST SIGNAL` | `c29c42319f72646f2e3e782e9cc81850178ca132ac918d42b656eaf00a9d2cd1` |
| `macOS/AppleSilicon.noindex/.../Contents/MacOS/LAST SIGNAL` | `72de386e202b49b8a243d8d24a53c9100c90c9c7c3161773b064f4641b65479d` |

Architecture bytes (`file`):

- Intel: `Mach-O 64-bit executable x86_64`
- Apple Silicon: `Mach-O 64-bit executable arm64`
- Windows: `PE32+ executable (GUI) x86-64, for MS Windows`

## D. Reproduce

**Release location (consolidated 9 December 2026).** Every D24 deliverable now lives
inside the project directory. The former external staging root
`/Users/ridma/Games/LAST_SIGNAL_BUILDS/` was consolidated into:

| Old path | New path |
|---|---|
| `LAST_SIGNAL_BUILDS/D24/Windows/x64/` | `LAST_SIGNAL/Builds/Windows/x64/` |
| `LAST_SIGNAL_BUILDS/D24/macOS/Intel/` | `LAST_SIGNAL/Builds/macOS/Intel/` |
| `LAST_SIGNAL_BUILDS/D24/macOS/AppleSilicon.noindex/` | `LAST_SIGNAL/Builds/macOS/AppleSilicon.noindex/` (reachable at `Builds/macOS/AppleSilicon/` by symlink) |
| `LAST_SIGNAL_BUILDS/D24/Packages/*.zip` | `LAST_SIGNAL/Builds/Release/LAST_SIGNAL_D24_Windows_x64.zip` |
| `LAST_SIGNAL_BUILDS/Archive.noindex/` | `LAST_SIGNAL/Builds/Archive.noindex/` |
| `LAST_SIGNAL_BUILDS/Checksums/` | `LAST_SIGNAL/Builds/Release/prior_release_checksums/` |
| `LAST_SIGNAL_BUILDS/D24/Documentation/` | `LAST_SIGNAL/Project Reports/` and `LAST_SIGNAL/Documentation/06_D24_Release/` |

Every shippable artefact hash was re-computed from the new paths and is identical to the
build-time value; only the locations changed. One qualification, stated plainly: the
original tree also held **506 build-debug entries** — chiefly the Apple Silicon
`GameAssembly.dSYM` / IL2CPP symbol folder and one burst cache — that were not carried
into the consolidated release. They are debug artefacts, not shippable files, and no
delivered player refers to them. That is why the 942-entry manifest is reported as
build-time verification rather than current verification.

```
cd LAST_SIGNAL
shasum -a 256 -c Builds/Release/D24_RELEASE_SHA256.txt          # 436 / 436 OK
cd Builds
shasum -a 256 -c Release/prior_release_checksums/D23_RELEASE_SHA256.txt   # 316 / 316 OK
cd ../Documentation/04_Audit/Evidence/D24
shasum -a 256 -c D24_EVIDENCE_MANIFEST.sha256                    # 63 / 63 OK
```

```
APP="LAST_SIGNAL/Builds/macOS/Intel/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL"
"$APP" -verifyD24    -logFile d24.log
"$APP" -verifyStartup -logFile startup.log
"$APP" -verifyD23    -logFile d23.log
```

Note: `D24_RELEASE_SHA256.txt` paths are relative to the project root `LAST_SIGNAL/`.
`D24_BUILD_TREE_SHA256_942.txt` paths are relative to the pre-consolidation `D24` build
root, which no longer exists; the file is a historical record, not a live check. The D23
manifest paths are relative to `LAST_SIGNAL/Builds/`. Running a manifest from the wrong
directory reports unreadable files, not corrupt ones.

## E. Limitations

- Verification is assertion-based on built-player hooks, not human acceptance
  testing of every mission branch.
- The D23 regression suite runs on the D24 binary but is not a substitute for a full
  M1–M30 narrative playthrough.
- Windows and Apple Silicon artifacts passed the same build pipeline but were not
  executed.
