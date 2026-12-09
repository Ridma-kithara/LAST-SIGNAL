# D24 — Verification and Checksums Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Determination:** **THE FINAL D24 macOS INTEL PLAYER PASSES 41/41 D24 CHECKS, 14/14 STARTUP CHECKS AND 110/110 D23 REGRESSION CHECKS, ALL EXIT 0. THE D24 RELEASE MANIFEST VERIFIES 942/942 AND THE PRESERVED D23 MANIFEST VERIFIES 316/316. THE WINDOWS AND APPLE SILICON BUILDS ARE STATIC/BUILD-VERIFIED ONLY.**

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
| `D24/Checksums/D24_RELEASE_SHA256.txt` | 942 | **942 / 942 OK** | Covers macOS Intel, Apple Silicon, Windows x64 and the Windows ZIP |
| `Checksums/D23_RELEASE_SHA256.txt` | 316 | **316 / 316 OK** | Preserved baseline; D23 bundle symlinked from `Archive.noindex/` |
| `Evidence/D24/D24_EVIDENCE_MANIFEST.sha256` | 63 | **63 / 63 OK** | All D24 evidence JSON/PNG, including the cast stage and menu shots |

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

```
cd LAST_SIGNAL_BUILDS/D24
shasum -a 256 -c Checksums/D24_RELEASE_SHA256.txt
cd ..
shasum -a 256 -c Checksums/D23_RELEASE_SHA256.txt
cd ../LAST_SIGNAL/Documentation/04_Audit/Evidence/D24
shasum -a 256 -c D24_EVIDENCE_MANIFEST.sha256
```

```
APP="LAST_SIGNAL_BUILDS/D24/macOS/Intel/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL"
"$APP" -verifyD24    -logFile d24.log
"$APP" -verifyStartup -logFile startup.log
"$APP" -verifyD23    -logFile d23.log
```

Note: the D24 manifest paths are relative to the `D24` folder; the D23 manifest paths
are relative to `LAST_SIGNAL_BUILDS`. Running a manifest from the wrong directory will
report unreadable files, not corrupt ones.

## E. Limitations

- Verification is assertion-based on built-player hooks, not human acceptance
  testing of every mission branch.
- The D23 regression suite runs on the D24 binary but is not a substitute for a full
  M1–M30 narrative playthrough.
- Windows and Apple Silicon artifacts passed the same build pipeline but were not
  executed.
