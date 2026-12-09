# D24 — Consolidated Execution Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Baseline:** D23 preserved read-only; D24 is a new release candidate with separate evidence.
**Engine/tooling:** Unity 6000.6.7f1 (URP), Blender 4.5.17 LTS, macOS x86_64 build host.

**Determination:** **D24 IS A COMPLETE, PLAYABLE macOS INTEL RELEASE CANDIDATE AND A BUILT-ONLY WINDOWS x64 / APPLE SILICON CANDIDATE. THE THREE OWNER VIDEO IDENTS, THE ANIMATED 3D MENU, ALL 14 CANONICAL CHARACTERS, THE FOUR WILDLIFE SPECIES, THE M1–M30 CAMPAIGN AND THE C11–C14 ENDINGS WORK IN THE SHIPPED macOS PLAYER (41/41 D24, 110/110 D23, 14/14 startup checks). D24 IS NOT A FINAL AAA GAME: C01-A AND C03–C10/C16–C18 REMAIN UNPRODUCED, CHARACTER LIKENESSES REMAIN PROCEDURAL ON SHARED TOPOLOGY, THERE IS NO APPROVED VOICE, SCORE OR FINAL MIX, AND WINDOWS / APPLE SILICON RUNTIME REMAIN UNTESTED ON THIS HOST.**

---

## A. What D24 changed

| Area | D24 change | Evidence |
|---|---|---|
| Startup | Video-first three-stage ident sequence using the three owner MP4 masters (RK VANTAGE 5.0 s, NEXUS FORGE 5.0 s, LAST SIGNAL 3.2 s, 1920×1080 H.264, no audio tracks), per-stage sprite fallback, skip grace, `StageCount = 3` | `-verifyStartup` 14 PASS / 0 FAIL; captured RK/NEXUS/LAST SIGNAL frames in `Evidence/D24/` |
| Ident audio | New original procedural `STING_LAST_SIGNAL.wav` (3.0 s, mono 44.1 kHz) added beside the existing RK/NEXUS stings | `Resources/Boot/`; startup verifier loads it |
| Main menu | Version label is now `RELEASE CANDIDATE · D24`; menu driven by a realtime 3D island diorama plus 2.5D rain/fog/vignette/lightning layers | `MenuDiorama.cs`, `MenuCinematic.cs`; menu captures |
| Characters | Per-character facial proportion profiles and four facial shape keys (Blink, JawOpen, Smile, BrowRaise) authored in Blender; all 13 cast prefabs re-imported; Rowan remains the live player rig | `Assets_Custom/Exports/D23_CHARACTER_REGISTER.json`; 13/13 shape keys and 14/14 characters checked in the built player |
| Asset pipeline | Model prefabs are unpacked to plain prefabs and FBX files are always re-copied, preventing silent loss of animators after re-export | `D23AssetPipeline.cs`; D24 verifier reads animator/LOD/shape keys from the built player |
| Wildlife | Replaced constant drift with goat/gull/rat/eel state machines, habitat placement, player-threat reactions, gull flight and distance-based update throttling | `D24Wildlife.cs`; 51 animals, 12/15/21/3 by species; transitions and gull flight observed in the built player |
| Builds | Windows x64, macOS Intel (Mono2x) and macOS Apple Silicon (IL2CPP) built from the same project; Windows ZIP packaged | `D24Build.cs`; `Evidence/D24/D24_BUILD_*.json` |
| Performance | Built-player probe with real hardware, resolution, quality tier, frame-time percentiles and engine markers | `D24_PERFORMANCE_*.json`; 30 s samples per run |
| Distribution | One playable LAST SIGNAL app remains visible to Spotlight; obsolete bundles archived under `Archive.noindex/` without deleting evidence | `Archive.noindex/ARCHIVE_MANIFEST.txt` |

## B. Verification summary (same macOS Intel player)

| Gate | Command | Result | Where |
|---|---|---|---|
| D24 features | `-verifyD24` | **30 / 30 pass, 0 fail, exit 0** | `Logs/D24_final_verifyD24.log`; `D24_BUILT_PLAYER_VERIFICATION.json` |
| Startup idents | `-verifyStartup` | **0 failures, exit 0** (14 PASS lines) | `Logs/D24_final_startup.log`; three ident PNGs |
| Campaign regression | `-verifyD23` | **110 / 110 pass, 0 fail, exit 0** | `Logs/D24_verifyD23.log` |
| D23 release checksums | `shasum -c` | **316 / 316 OK** (D23 bundle reachable through the preserved archive symlink) | `Builds/Release/prior_release_checksums/D23_RELEASE_SHA256.txt` |
| D24 release checksums | `shasum -c` | see `D24_VERIFICATION_AND_CHECKSUMS_v1.0.md` | `Builds/Release/D24_RELEASE_SHA256.txt` (436 entries) and `D24_BUILD_TREE_SHA256_942.txt` |
| Performance | `-verifyPerf` | 38.1 fps average at Low / 1280×720, CPU main-thread bound (see §F) | `D24_PERFORMANCE_0_1280x720.json` |

The 30 D24 checks cover: 3 startup videos load, total delivered ident duration, three ordered stages, LAST SIGNAL sting, menu controller, animated menu layer, rain/fog counts, New Game/Continue/Settings buttons, mission service at M1, 13 cast prefabs, rig + LOD for 13, three skinned LOD meshes, URP materials, four shape keys on all 13, Rowan rig and skinned mesh, 14 characters resolving, 51 animals, four species placed, zero bad placements, land-animal grounding, state-machine transitions, gull flight, player inventory, Field Cutter equip on the hand anchor, cutting swing start and completion, save slot round-trip and Continue listing.

## C. Campaign and endings

- 30 missions (M1–M30) and 192 objectives ship in one catalogue; the built-player regression completes the chain 30/30 (missions) with no mission left active.
- M30 writes `burst.completed` and the canonical resolver starts **C11 Clear Sky**; C12 Black Box, C13 Open Channel and C14 Standing Watch remain selectable outcomes. No fifth ending exists.
- The merchant/quest-prop loops, objective stations, Quiet Limit gauge (from M7) and the recovered Field Cutter equip/swing are exercised in the built player.
- Idris Maren and Emilia Rusk remain deceased: they appear only through the opening recording/flashback framing and outcome text, never as living, controllable cast.

## D. Characters

14 canonical characters resolve: the 13 D23 cast prefabs plus Rowan as the live player rig. All 13 prefabs carry 180-bone humanoid rigs, five-finger hands, three skinned LOD meshes (≈32.5k / 13.8k / 6k triangles), URP materials and four facial shape keys. Faces now differ by per-character jaw, cheek, nose, mouth, brow, eye, chin, forehead and hair-length profiles.

**This is not proof of AAA character quality.** The cast shares the project-owned P01 topology and texture layout; likenesses are procedural interpretations, there is no scanned performance, no unique costume sculpt, no lip-sync take and no approved voice. Rowan's rig is the established player character and does not carry the new facial shape-key set. See `D24_CANONICAL_CHARACTER_REGISTER_v1.0.md`.

## E. Wildlife

51 animals are placed on real terrain and water: 12 feral goats, 15 island gulls, 21 ship rats and 3 reef eels. Goats roam/graze/look/flee; gulls perch/call/take off/circle/land; rats scurry/sniff/freeze and flee; eels swim, emerge and hide and never stand on land. The built-player verifier measured real state transitions, gulls in flight, correct host habitat and grounding, with zero bad placements. Rigs and clips are the existing D23 procedural creatures; the D24 work is behaviour and placement, not new hero models. See `D24_WILDLIFE_REGISTER_v1.0.md`.

## F. Performance on this host

Measured with the shipped macOS Intel player (30 s sample, 3 s warm-up, vSync off, target frame rate uncapped) on a 2019 Intel Core i9-9980HK / Radeon Pro 5500M / 64 GB / macOS 26.7.3:

| Setting | Resolution | Average FPS | p95 frame | Player loop | Scripts | Present wait |
|---|---|---:|---:|---:|---:|---:|
| Low | 1280×720 | 38.1 | 32.9 ms | 26.2 ms | 9.7 ms | 0.0 ms |
| Low | 320×180 | 39.6 | 31.9 ms | — | — | — |
| 2304×1440 | 2304×1440 | 32.5 | 38.63 ms | 30.74 ms | 10.02 ms | 0.0 ms |

The frame time is unchanged from 320×180 to 2304×1440 and barely moves when wildlife, cast, UI, terrain streaming, visuals or the campaign world are destroyed for diagnosis. That establishes a **CPU main-thread ceiling of ~30 ms on this host** (the final 2304×1440 run measured 32.5 fps, p95 38.63 ms, 859 frames), not a GPU bottleneck: `Gfx.WaitForPresentOnGfxThread` is 0.0 ms and the player loop equals the frame time. This host does not reach 60 fps in the island scene. It is documented as an open performance defect, not claimed as optimised. See `D24_PERFORMANCE_AND_HARDWARE_REPORT_v1.0.md`.

## G. Builds and distribution

| Target | Artifact | Status |
|---|---|---|
| macOS Intel | `Builds/macOS/Intel/LAST SIGNAL.app` (x86_64) | Built and runtime-tested on this host |
| Windows x64 | `Builds/Windows/x64/LAST SIGNAL.exe` + `LAST SIGNAL_Data/` | Built; **not executed** (no Windows host) |
| Windows ZIP | `Builds/Release/LAST_SIGNAL_D24_Windows_x64.zip` | Packaged; `__MACOSX` metadata excluded; extract-tested |
| macOS Apple Silicon | `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` (arm64, IL2CPP) | Built; **not executed** (no Apple Silicon host) |

Only the macOS Intel app is exposed to Spotlight; the Apple Silicon bundle lives in a `.noindex` folder and all older build trees are archived under `LAST_SIGNAL/Builds/Archive.noindex/`. All D24 deliverables were consolidated into the project directory on 9 December 2026 (`Builds/`, `Project Reports/`, `Documentation/06_D24_Release/`); artefact hashes were re-verified after the move and are unchanged. Nothing was deleted. See `D24_PLATFORM_BUILD_REPORT_v1.0.md` and `D24_SPOTLIGHT_AND_DISTRIBUTION_REPORT_v1.0.md`.

## H. Remaining gaps (honest)

| ID | Gap | Status |
|---|---|---|
| D24-R01 | C01-A cockpit-crash prelude and C03–C10/C16–C18 cinematics | **OPEN / BLOCKED** — require cockpit set, missing character performances, approved voice |
| D24-R02 | AAA character quality: scanned likeness, unique sculpts, costume sculpts, lip-sync takes | **OPEN** — procedural shared topology is the delivered level |
| D24-R03 | Approved voice cast, score and final mix | **OPEN / BLOCKED** — no source delivered |
| D24-R04 | Windows and Apple Silicon runtime proof | **OPEN** — build-only on this Mac |
| D24-R05 | `GOV-09` Military Radio paid asset | **BLOCKED / NOT ACQUIRED** — in-house prop used instead |
| D24-R06 | Performance below 60 fps on the 2019 Intel host | **OPEN** — measured and documented |
| D24-R07 | Menu diorama is low-cost: flat-ish silhouette and some shading bands; 2.5D layers | **ACCEPTED AS DELIVERED** — documented cosmetic limitation |
| D24-R08 | Rowan has no facial shape-key set (live rig predates D24 face work) | **OPEN** — 13 prefabs only |

## I. Preservation

- D23 sources, checksums, reports and `Documents/Final/` were not rewritten.
- D24 builds land in a separate tree (`D24/`) with their own checksums and evidence.
- Archived app bundles were moved, not deleted; the D23 checksum manifest still verifies 316/316 through the retained symlink.
- No paid, downloaded or cloud-hosted asset was added; the three MP4 idents are owner-supplied.

## J. Determination

D24 delivers the requested release-candidate experience end to end: three owner idents → animated 3D menu → New Game → C01 opening → M1–M30 campaign → canonical ending → credits, with a working Save/Continue, Settings, Field Cutter, Quiet Limit, 14 characters and four wildlife species in the built macOS player. It does **not** close the AAA character, voice/score, missing-cinematic, Windows-runtime or performance gaps, and the D24 documents state each of those plainly rather than treating asset counts as proof of quality.
