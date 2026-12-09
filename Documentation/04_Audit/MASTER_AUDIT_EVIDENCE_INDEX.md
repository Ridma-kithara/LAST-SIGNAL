# LAST SIGNAL — MASTER AUDIT EVIDENCE INDEX

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MASTER-EVI-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | COMPLETE — EVIDENCE FROZEN AT AUDIT DATE |
| Scope | Source hashes, project inventory, test/performance records, visual evidence, official-asset usage and the chain of custody for the master audit. |
| Authority | This document is an audit/planning record. It does not edit the Story Bible v1.5, Production Bible v1.3, frozen Phase 4/5 assets or the Phase 6 completion report/verdict. |
| Purpose | Make every audit finding reproducible and distinguish direct evidence from report-derived evidence and unavailable evidence. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only audit boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/` and
> `Documentation/05_Production/`. Phase 7 work has not started.

## 1. Evidence policy

The audit uses four evidence classes and labels them honestly:

| Class | What it proves | What it does not prove |
|---|---|---|
| Authorship | A file, script, prefab or scene contains the intended content | That it runs, is reachable, or looks right |
| Execution | A test or built-player run exercised the content | That every route, edge case or platform works |
| Visual | A capture shows a stated view | That every region, state or distance looks right |
| Canon | The delivered content matches the signed source | That the feature is implemented |

A script existing is not proof of functionality. A prefab existing is not proof
of placement. A screenshot is not proof of visual quality across the game. A
Phase 6 test result is preserved as evidence of that test, not re-run as a claim
in this audit.

## 2. Immutable authoritative sources

| Document | Version / extent | SHA-256 | Use in this audit |
|---|---|---|---|
| Story Bible v1.5 (Markdown) | 8,198 lines | c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5 | Narrative canon, characters, factions, regions, M1–M30 + D12, endings |
| Story Bible v1.5 (PDF) | 163 pages | 8df98c334c819aa0c9e3aeee55f4b1e0c21a34d9889e9e0980349a9be8c33954 | Final signed narrative source |
| Production Bible v1.3 (Markdown) | 10,141 lines | 9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624 | Production, asset, UI, audio, cinematic, accessibility and architecture requirements |
| Production Bible v1.3 (PDF) | 196 pages | 4c1d718653283c854ff9e639f532245125eeb71a73e0a4feacbce430a9822147 | Final signed production source |
| Complete Master Document (PDF) | 360 pages | b059678acd73e108129962689ea89a6de2e70537d50adad52ded5518c3eb4ab3 | Combined reference |
| Registers and Compliance (PDF) | 53 pages | cdcc0581cc9db90c0aafbac9e7a2a1b463e6a5423b87361f14664e351ff7f3a6 | Registers and compliance reference |
| Master Audit (PDF) | — | 47d1af5127c7c0fccf8775881c95bb7c66393f7aaaee996f6692a16e6963a13e | Prior master audit reference |
| Phase 1 completion / Phase 2 progress | — | 0ff2ec0dc9edbb013e38b608c070ca8e279f391f25e67494678374fa3425a2de | Official asset acquisition and import history |
| Phase 3 asset production report | — | 86cf1baf6887e7d54d843211af56ed46280653f1dba92740dede0124829e4821 | Official wrapper prefabs, colliders, provenance and 91/91 validation |
| Phase 4 final quality upgrade report | — | 5c0daba4c34d5a514860f275ca167948c508c5d2aca69bcd80f307ee6514a897 | Phase 4 quality and frozen scene |
| Phase 4 follow-up completion report | — | 15a47d744cc2381eba58986b70d339dfd2d60a97020820f9033fc841774525f5 | Phase 4 close-out and known limitations |
| Phase 4 follow-up C01 storyboard | 85 lines | d8ab55a2c800d2ae52630966b4f8731f7571fce4ef15914ec314645d3ccd80fe | C01 beat shape, teaser provenance and what remains unshot |
| Prologue teaser 1080p | 28 s | 9d63a0dadf8262ac90f603900f8103fccd1eac7f2fb94e572c8528a3e42a3851 | Canon-safe marketing teaser; not final C01 |
| Phase 5 completion report | — | 45bd3842636b7163414bce71d3a52eef572eb34cfd4591aac08c60afd1f1bfb0 | Characters, wildlife, vegetation, weather and visual evidence |
| Phase 6 completion report | — | 97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678 | Frozen verdict, tests, performance and limitations |
| Phase 6 evidence index | — | a7508b365ec1354578f6566170689ef8360dc51a26de54afd5c56c6c00e965b4 | Evidence paths and hashes |
| Phase 6 validation report | — | 379ba626bf600742748ce622c734f4c50ae591ea29aa4ecfdbde25ced6cd5338 | 154/154 validation and frozen-hash checks |
| Phase 6 macOS smoke test | — | 7408f42be356bd6f2b523174a73fce12e35331376c043e0fc274df69bccb0c74 | 69/69 built-player checks and FPS |
| Phase 6 requirements register | — | 8f3d77ad63f7b2b8f75403c57b909f0b05c89c9bd1e2d620df3ba2b19c7e96a7 | Prior status vocabulary and coverage |
| Phase 6 future systems register | — | 9ca6fdf1fa7566ff0a57d61515a7c7348cde7a109412f087c2529a1344378498 | Prior future allocation and blockers |
| Independent final release audit | — | 16162f689f9c4ca6fa57992742cff743b60d95ce07cfc99709569544eefc10a4 | Independent release findings |
| GAMORA Official Asset Register | v1.0, 29 Nov 2026 | a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e | Authoritative asset register (stale acquisition state) |
| Production Bible §A.6.2 correction proposal | — | 20ca8f571d4a84d6dd793b34311949f89ff32fe1e47bea40a9a83cbe78103b10 | Pending owner correction |
| GAMORA compliance checklist | — | 9f18b99b4b2bb82ac5235f9cf36498048724be9560995b5c5a65f9a69eff9a7a | Competition compliance proxy |
| Phase 5 character register | JSON | bf61526ee8b14ea5a6839c318b7690557a58741e80c77b9ee6b0a1a852c94de9 | Rowan geometry, bones, actions, materials, provenance |
| Phase 5 wildlife register | JSON | 5e36a518a8b9e0ee031f447be6b5f0df12d34596c9693c6e3c1a681ba9e1219b | Eight species, anatomy, animations and provenance |

## 3. Frozen-file verification

| Frozen input | Expected SHA-256 | Observed SHA-256 | Result |
|---|---|---|---|
| `UnityProject/Assets/Scenes/Island_Phase4.unity` | `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b` | `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b` | MATCH |
| `UnityProject/Assets/Scenes/Island_Phase5.unity` | `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141` | `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141` | MATCH |
| `UnityProject/Assets/Scenes/Island_Phase6.unity` | `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc` | `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc` | MATCH |
| `Documentation/04_Audit/PHASE_6_COMPLETION_REPORT.md` | `97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678` | `97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678` | MATCH |
| `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | MATCH |
| `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | MATCH |

## 4. Project inventory

| Item | Count / value |
|---|---:|
| Authored scenes | 5 |
| Runtime scripts | 58 |
| Editor scripts | 20 |
| Prefabs | 67 |
| `.asset` files | 79 |
| FBX files | 117 |
| Blender `.blend` files | 56 |
| WAV files | 18 |
| Shaders | 4 |
| Materials | 131 |
| PNG textures | 162 |
| Animator controllers | 9 |
| Official wrapper prefabs | 4 |
| Canon mission entries | 31 |

Texture resolutions: 63×1024², 42×2048², 34×512², 8×4096², 2×2048×4096, plus
small atlases. Most Rowan maps are 1K; terrain is 2K; the radio is 4K.

## 5. Test evidence

| Gate | Result | Source |
|---|---|---|
| Phase 6 validation | 154 / 154 | `Documentation/04_Audit/PHASE_6_VALIDATION_REPORT.txt` |
| Phase 6 EditMode | 63 / 63 | `Documentation/04_Audit/PHASE_6_COMPLETION_REPORT.md` |
| Phase 6 PlayMode | 29 / 29 | `Documentation/04_Audit/PHASE_6_COMPLETION_REPORT.md` |
| Phase 6 built-player smoke | 69 / 69 | `Documentation/04_Audit/PHASE_6_MACOS_SMOKE_TEST.txt` |
| Phase 2 regression | 44 / 44 | Phase 6 report |
| Phase 3 regression | 91 / 91 | Phase 6 report |
| Phase 4 regression | 224 / 224 | Phase 6 report |
| Phase 5 regression | 148 / 148 | Phase 6 report |

The master audit did not re-run these tests. They remain the Phase 6 record.

## 6. Performance evidence

| Resolution | Preset | FPS |
|---|---|---:|
| 1080p | Low | 64.7 |
| 1080p | Medium | 58.7 |
| 1080p | High | 45.5 |
| 1080p | Ultra | 34.1 |
| 720p | Ultra | 34.4 |

Target: 1080p Medium 60 fps. The Phase 6 medium result is 1.3 fps short; High and
Ultra are well below. No Unity Profiler/GPU capture exists. The macOS player is
x86_64 only. The Windows build exists but was never executed.

## 7. Visual evidence reviewed

| Evidence | Use |
|---|---|
| `Documentation/04_Audit/Evidence/Phase5/` Rowan face/full renders | Character silhouette, materials, face quality |
| Boar/deer/macaque/hornbill/crab renders | Wildlife anatomy and material quality |
| Phase 6 island overview / spawn coast | Terrain, water, foliage, lighting and scale |
| `Documentation/03_Production/Cinematic/PHASE4_FOLLOWUP_STORYBOARD.md` | C01 beat shape and unshot requirements |
| `Documentation/03_Production/Cinematic/Exports/LAST_SIGNAL_Prologue_Teaser_1080p.mp4` | 28 s marketing teaser; not final C01 |
| `PHASE5_CHARACTER_REGISTER.json` | Rowan geometry, bones, actions, materials |
| `PHASE5_WILDLIFE_REGISTER.json` | Species, triangles, bones, animations |
| `SCENE_AND_ASSET_FACTS.md` | Island constants, map regions, missions, textures |
| `WILDLIFE_FACTS.md` | Per-species triangle/bone/animation table |

No complete capture set exists for every region, character, UI state or
cinematic. The visual audit is therefore a minimum gap list.

## 8. Official asset evidence

| Prefab | GUID | In playable scene? |
|---|---|---|
| `PRP_Crate_Wooden_A` | `d4135ee3cadc2445d9c161a3a139a1f1` | No; `AssetVerification.unity` only |
| `PRP_Cable_Power_A` | `6fcf5a5a5aa6d45a59d2085df9ddeabb` | No; `AssetVerification.unity` only |
| `STR_Bridge_Kakoyto_A` | `80d4f3304ee0044a0aa834f701b5f6eb` | No; `AssetVerification.unity` only |
| `PRP_Radio_Vintage_Prototype_A` | `4bdc8e1e34f594a30a0eaef9785902aa` | No; non-official Poly Haven prototype |

Evidence: `OFFICIAL_ASSET_USAGE_CHECK.txt` (GUID counts per scene). The Military
Radio remains `PAID_NOT_ACQUIRED`.

## 9. Documentation inconsistencies recorded

| Record | Current text | Actual project state | Disposition |
|---|---|---|---|
| `GAMORA_Official_Asset_Register.md` | All four official assets `NOT ACQUIRED` | Crate, cable and bridge acquired/hashed; radio not acquired | Owner correction/reissue (`GOV-11`) |
| Production Bible §A.6.2 | All four assets unacquired; authentication is the only blocker | Three acquired; radio price/owner decision is the blocker | Pending correction (`GOV-10`) |
| `MainMenuController.versionLabel` | `PHASE 5 · LIVING ISLAND` | Loads `Island_Phase6` | Code correction in Phase 9 |
| Phase 6 report | `PARTIALLY COMPLETE` | Still accurate | Preserve unchanged |
| Canon scale vs project | 214 km² / 780 m / 70.3 km² | 260 m × 260 m / 48 m | Owner scope decision (`GOV-13`) |

## 10. New audit artifacts

| Artifact | SHA-256 |
|---|---|
| `MASTER_CANON_IMPLEMENTATION_GAP_AUDIT.md` | `dcabdca3b7e8329324e1f44fd84d945da0ac983e1a00456a961c8d75074ac0aa` |
| `MASTER_VISUAL_QUALITY_GAP_AUDIT.md` | `79946bb48b6a00dd74227c754211443551113cf54ab0f42e6003f4c7caf9040a` |
| `MASTER_FUTURE_PHASE_REQUIREMENTS_REGISTER.md` | `383612d5d4fe022fadb7cc57832a0d48245ea4d6c1e2e73d725e10322f3c9d6c` |
| `MASTER_AUDIT_EVIDENCE_INDEX.md` | See `MASTER_AUDIT_DOCUMENT_HASHES.txt` (self-reference avoided) |
| `MASTER_CANON_IMPLEMENTATION_GAP_AUDIT_COMPLETION_REPORT.md` | See `MASTER_AUDIT_DOCUMENT_HASHES.txt` |
| `Evidence/Master/REQUIREMENT_DATASET.json` | `fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59` |

The sidecar `MASTER_AUDIT_DOCUMENT_HASHES.txt` records the final hashes of all
five master documents and the dataset after generation.

## 11. Commands used (reproducible)

```bash
# Frozen hashes
shasum -a 256 UnityProject/Assets/Scenes/Island_Phase4.unity   UnityProject/Assets/Scenes/Island_Phase5.unity   UnityProject/Assets/Scenes/Island_Phase6.unity

# Official prefab usage (GUID count per scene)
strings -n 4 UnityProject/Assets/Scenes/Island_Phase6.unity | grep -c <guid>

# Project inventory
find UnityProject/Assets -name '*.cs' | wc -l
find UnityProject/Assets -name '*.prefab' | wc -l
find UnityProject/Assets -name '*.wav' | wc -l

# Texture resolutions
python3 -c "import glob,struct,collections; ..."

# PDF text extraction (read-only)
python3 -c "import pypdf; ..."
```

## 12. Evidence limitations

- Windows / RTX 5050 execution and performance: unavailable.
- True 4K capture and performance: unavailable.
- Physical controller: unavailable.
- Unity Profiler / GPU trace: unavailable.
- Complete visual capture set: unavailable.
- External GAMORA organiser brief / judging rubric: unavailable.
- Official Military Radio file/licence: unavailable (`PAID_NOT_ACQUIRED`).
- Audio audition: not performed in a treated environment.
- Phase 4/5/6 tests: preserved from reports, not re-run.
- No Git history; filesystem hashes are the chain of custody.

## 13. Chain of custody

1. Inputs hashed before drafting (`SHA256_MANIFEST.json` / `.txt`).
2. Requirement dataset built and counted (`REQUIREMENT_DATASET.json` / `.csv`).
3. Master documents generated from that dataset.
4. Documents hashed after generation; sidecar written.
5. Frozen files re-checked against their expected hashes.
6. No project asset, scene, script, prefab, material, texture, Blender file,
   Story Bible, Production Bible or Phase 6 report was edited.

## 14. D18 addendum (6 December 2026)

- Section 12's "Phase 4/5/6 tests ... not re-run" and Section 13's "no project script ... edited" describe the earlier document-generation run and are preserved as history.
- D18 added narrative, audio, accessibility and archive systems and re-ran the full suite: EditMode 102/102, PlayMode 43/43, built-player startup failures=0, built-player smoke failures=0, macOS development build Succeeded.
- D18 evidence lives under `Documentation/04_Audit/Evidence/P01/D18_*`; hashes are in `D18_EVIDENCE_MANIFEST.json`.
- Current truth is the D18 report and dataset v1.7, not the historical completion claims above.

## 15. D19 addendum (6 December 2026)

- The historical claims in Sections 12–13 remain history; D19 changed project scripts, mission assets, the campaign manifest, tests and audit records.
- D19 made M3–M6 playable at the existing 260 m southern-slice scale, added the Tideline NPC set, a provisional Warden patrol/search agent, and the D19 regression suite.
- Re-verification: EditMode **102/102**, PlayMode **50/50** (including seven D19 tests), macOS development build **Succeeded** (0 errors, 1 audited warning), built startup **failures=0**, built smoke **failures=0** including nine D19 presence/playability checks.
- Requirement dataset reissued to **v1.8**; v1.7 is preserved under `Evidence/Master/_superseded/`.
- Traceability matrix reissued as **v1.1**; the v1.0 files remain untouched as history.
- Current truth is `D19_CONSOLIDATED_EXECUTION_REPORT_v1.0.md`, `D19_DEFECT_REGISTER_v1.0.md` and dataset v1.8 — not any earlier completion claim.
- D19 did not modify `Documentation/Final`; reissue still requires backup and owner approval.

## 16. D20 addendum (6 December 2026)

- D20 rebuilt the world around the canonical layout and added the first in-engine opening cut.
- Verification: compile clean; EditMode **116/116**; PlayMode **59/59**; macOS development build **Succeeded** (0 errors, 1 audited warning, 773,392,967 bytes); built startup **failures=0**; built smoke **failures=0** (132 checks); built cinematic verification **21/21 PASS, failures=0, exit=0**; nine 1920×1080 captures.
- D20 established the baseline `Builds/D20`; `Builds/D21` preserves it.
- Canon constants (214 km², 70.3 km² envelope, 780 m Vessa, 96.2 m Cormorant Tower) are unchanged.

## 17. D21 addendum (7 December 2026)

- D21 added the global URP grade, terrain/scenic normal maps, denser canopy HLOD, ocean normals and the reusable data-driven cinematic runtime (`D21CinematicPlayer`) for C02 and C15.
- D21 added the canon-safe four-card New Game context sequence, a ten-shot C01 prelude carrying only approved M1 lines, a `SYS_CONTINUE` island-to-save transition, exact-pose Continue restore and corrupt/unreadable save handling.
- Verification: compile 0 errors; EditMode **116/116**; PlayMode **66/66**; macOS development build **Succeeded** (0 errors, 1 audited warning, 773,442,069 bytes); built cinematic verification **34/34 PASS, failures=0, exit=0**; built New Game/Continue verification **52/52 PASS, failures=0, exit=0**; built startup **10/10 PASS**; built gameplay smoke **132/132 PASS**.
- Requirement dataset reissued to **v2.1**; v2.0 is preserved under `Evidence/Master/_superseded/`. Traceability matrix reissued as **v1.2**; the cinematic/animation matrix is also reissued as **v1.2**; v1.0/v1.1 remain as history.
- Canonical character, wildlife and story-object registers now record the full cast/species/prop gaps rather than a generic completion claim.
- Current truth is `D21_CONSOLIDATED_EXECUTION_REPORT_v1.0.md`, the D21 defect/character/wildlife/object/completeness reports and dataset v2.1 — not any earlier completion claim.
- D21 did not modify `Documentation/Final`; any reissue still requires backup and owner approval. GOV-09 Military Radio remains unacquired and open.

## 18. D22 addendum (7 December 2026)

- D22 added real, persisted URP/engine graphics controls (`D22GraphicsSettings`): render scale, texture quality, shadow quality, anti-aliasing, V-Sync, post-processing, motion blur, depth of field and SSAO on High/Ultra. Every value was read back in the built player.
- D22 added all four canonical endings as five-beat in-engine presentations: C11 Clear Sky (2:00), C12 Black Box (2:00), C13 Open Channel (2:20) and C14 Standing Watch (2:20), each ending on its canonical title card with an automatic credit roll. `-reviewEndings` plays all four in real time.
- Three native builds were produced under the (now retired) staging root `/Users/ridma/Games/LAST_SIGNAL_BUILDS/`; the D22 artefacts were later archived to `LAST_SIGNAL/Builds/Archive.noindex/Project_Builds/Windows_D22/` and `.../D22/`. Original statement: macOS Intel x86_64 Mono (774,099,093 bytes), macOS Apple Silicon arm64 IL2CPP (815,474,115 bytes) and Windows x64 Mono (765,533,922 bytes), plus a Windows friend-test ZIP.
- Verification on the final macOS Intel build: `-verifyD22` **96/96**, `-verifyCinematic` **34/34**, `-verifyIntroContinue` **52/52**, `-verifyStartup` **10/10**, `-smokeTest` **132/132**; EditMode **116/116**; PlayMode **66/66**. Apple Silicon and Windows were architecture-verified only and were not launched.
- Requirement dataset reissued to **v2.2**; v2.1 is preserved under `Evidence/Master/_superseded/`. Both traceability matrices were reissued as **v1.3**; v1.2 remains as history.
- `D22_EVIDENCE_MANIFEST.sha256` records 80 project evidence files and verifies **80/80 OK**. The D22 release manifest (preserved at `LAST_SIGNAL/Builds/Release/prior_release_checksums/D22_RELEASE_SHA256.txt`) records 1,243 release files and verified **1,243/1,243 OK** at the time; its paths point at the retired staging tree, so it is a historical record, not a live check.
- Current truth is `D22_CONSOLIDATED_EXECUTION_REPORT_v1.0.md`, the D22 visual/cinematic/graphics/platform/defect reports, the character/animal/object registers and dataset v2.2 — not any earlier completion claim. The verdict remains **PARTIALLY COMPLETE**.
- D22 did not modify `Documentation/Final`; any reissue still requires backup and owner approval. GOV-09 Military Radio remains unacquired and open.

## 19. D23, D24 and D25 addenda (8–9 December 2026)

- D23 consolidated the campaign and cast work; D24 delivered the verified release
  candidate (`main` @ `23c5778`): 41/41 D24 built-player checks, 14/14 startup,
  110/110 D23 regression, 436/436 distribution, 316/316 preserved D23 checksums,
  63/63 evidence files, three platform builds and the D24 report set.
- D25 is the master production phase on top of the preserved D24 baseline. It authors
  the D12 canon gate (Story Bible v1.5 §H.5, Act IV) between M28 and M29, links it with
  `autoStartMissionId`, and drives it through the real stations, frame console and
  two-option decision panel. It adds the emblem → title → menu sequence and extends the
  in-engine cinematic library to 14 clips (C01-A, C02–C10, C15–C18), while preserving
  C11–C14 endings and the precedence Open Channel → Standing Watch → Black Box → Clear Sky.
- D25 built-player verification: **61/61 PASS, failures=0, exit=0**, with 31/31 campaign
  entries completed in the walk, `d12_stations=true`, `d12_complete=true`,
  `frame_committed=true`, 13/13 distinct cast signatures, 13/13 shaped heads,
  14 cinematic clips and 51 wildlife agents (12/15/21/3). Record:
  `Documentation/04_Audit/Evidence/D25/D25_BUILT_PLAYER_VERIFICATION.json`.
- D25 produced Windows x64, macOS Intel and macOS Apple Silicon players plus a Windows
  ZIP. Only the Intel player was launched; every build record writes
  `runtime_tested_on_host: false`, and the Intel runtime proof is the separate
  `D25_RUNTIME_INTEL.json`. No runtime claim is made for Windows or Apple Silicon.
- D25 distribution and evidence records are `Builds/Release/D25_RELEASE_SHA256.txt`,
  `BUILD_NOTES_D25.md`, `Documentation/07_D25_Production/D25_PRODUCTION_MATRIX.md`,
  `D25_DEFECT_REGISTER.md`, `D25_EVIDENCE_INDEX.md` and the three D25 captures.
- D25 did not delete or downgrade D24 work. The D24 players are archived intact under
  `Builds/Archive.noindex/D24_builds/`; the D24 manifests, evidence and reports are
  preserved; Git history is not rewritten.
- Current truth is the D25 matrix, defect register, evidence index and the three files
  in `Project Reports/` — not any earlier completion claim. GOV-09 remains unacquired;
  voice, lip-sync, score/mix, character performance and AAA art remain open.
