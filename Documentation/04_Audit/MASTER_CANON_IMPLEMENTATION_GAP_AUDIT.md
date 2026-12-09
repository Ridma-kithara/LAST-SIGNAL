# LAST SIGNAL — MASTER CANON IMPLEMENTATION GAP AUDIT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MASTER-AUD-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | COMPLETE — READ-ONLY AUDIT; PROJECT IMPLEMENTATION NOT COMPLETE |
| Scope | All 329 auditable requirements derived from Story Bible v1.5, Production Bible v1.3 and the delivered Unity/Blender project. |
| Authority | This document is an audit/planning record. It does not edit the Story Bible v1.5, Production Bible v1.3, frozen Phase 4/5 assets or the Phase 6 completion report/verdict. |
| Purpose | Record, with evidence, exactly what is implemented, what is partial, what is missing, and what requires visual, functional, owner or external closure. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only audit boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/` and
> `Documentation/05_Production/`. Phase 7 work has not started.

## 1. Executive summary

The delivered project is a **credible vertical slice with a small, tested survival and
mission loop**, not the full LAST SIGNAL campaign described by the Story Bible.
Two missions are playable (M1 and M2). M3–M6 exist as locked journal records or
summaries. M7–M30 and D12 do not exist. The island is a 260 m × 260 m southern
slice with a 48 m maximum height, not the canon 214 km² Vessa Island with 780 m
Mount Vessa and a 70.3 km² playable envelope. Rowan is the only human character
model and is a stylised low-poly interpretation. Thirteen named characters and
four supporting cast members are absent. Four canon wildlife species are absent.
The campaign's dialogue, factions, combat, stealth, traversal, cinematics,
endings and accessibility layer are absent. The Phase 6 functional core is real:
154/154 validation, 63/63 EditMode, 29/29 PlayMode and 69/69 built-player checks
passed, and the Phase 6 verdict remains `PARTIALLY COMPLETE`.

**Status distribution (exactly one status per requirement):**

| Status | Count | Share |
|---|---:|---:|
| `VERIFIED_COMPLETE` | 36 | 10.9% |
| `PARTIALLY_IMPLEMENTED` | 100 | 30.4% |
| `NOT_IMPLEMENTED` | 159 | 48.3% |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 | 7.3% |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 | 0.6% |
| `BLOCKED` | 4 | 1.2% |
| `REQUIRES_OWNER_APPROVAL` | 3 | 0.9% |
| `SOURCE_NOT_AVAILABLE` | 1 | 0.3% |
| **Total** | **329** | **100%** |

The audit is complete against the available evidence. It does not claim the game
is complete. The project is not Phase 7-ready: the foundation work in Phase 7A
must precede the campaign build in Phase 7B and the systems work in Phase 7C.

## 2. Scope, authority and method

### 2.1 Scope

The audit covers every applicable requirement in these areas:

- Story, narrative, canon continuity, factions, endings and mission structure.
- Human characters, rigs, animation, clothing and equipment.
- Wildlife roster, behaviour, anatomy and audio.
- Enemies, human AI, combat, stealth and faction behaviour.
- Island geography, regions, landmarks, interiors, weather, water and traversal.
- Survival, crafting, inventory, economy, trade and difficulty.
- Tools, props, quest items, weapons and official Fab assets.
- All 31 mission entries: M1–M30 and D12.
- UI, audio, music, voice and the 18 cinematics (C01–C18).
- Accessibility A-01–A-17.
- Technical architecture, save schema, performance and platform parity.
- Visual quality and art direction.

### 2.2 Method

1. Extracted the requirement set from Story Bible v1.5 and Production Bible v1.3,
   including the mission matrix, character/wildlife budgets, prop/tool registers,
   UI acceptance, audio rules, cinematic list, accessibility list and architecture.
2. Inventoried the Unity project: 5 authored scenes, 58 runtime scripts, 20 editor
   scripts, 67 prefabs, 79 `.asset` files, 117 FBX, 56 `.blend`, 18 WAV, 4 shaders,
   131 materials, 162 PNG textures and 9 animator controllers.
3. Cross-checked each requirement against code, scene content, prefab GUIDs,
   asset registers, test logs, performance logs and visual evidence.
4. Assigned exactly one status per requirement.
5. Allocated every non-verified requirement to a future phase, an owner decision
   or an evidence-acquisition task.
6. Hashed the authoritative inputs and new audit documents.

### 2.3 Evidence standard

An existing script, prefab, test file or screenshot is **not** proof that a
requirement is complete. The audit distinguishes:

- **Authorship evidence** — the file exists and contains the intended code/content.
- **Execution evidence** — a test or built-player run exercised it.
- **Visual evidence** — a capture shows the result at a stated view.
- **Canon evidence** — the delivered content matches the signed source.

`VERIFIED_COMPLETE` is used only when the evidence covers the whole requirement.
When only authorship evidence exists, the status is `PARTIALLY_IMPLEMENTED` or
`REQUIRES_FUNCTIONAL_VERIFICATION`. When the gap is visual quality, the status is
`REQUIRES_VISUAL_QUALITY_UPGRADE`, even if the underlying feature exists.

### 2.4 Status vocabulary

| Status | Meaning |
|---|---|
| `VERIFIED_COMPLETE` | Implemented and directly verified against the requirement. No outstanding work. |
| `PARTIALLY_IMPLEMENTED` | Some code/content exists, but the full requirement is not met. |
| `NOT_IMPLEMENTED` | No implementation exists. |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | The feature may exist, but its visual quality is below the authored direction and needs art work. |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | Implementation exists, but the required execution/fault/performance evidence has not been produced. |
| `BLOCKED` | Cannot be closed with the available hardware, file, licence or external dependency. |
| `REQUIRES_OWNER_APPROVAL` | A decision or authoritative-document correction is required before the requirement can be closed. |
| `SOURCE_NOT_AVAILABLE` | The primary source needed to audit the requirement is not in the project. |

### 2.5 Immutable inputs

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

### 2.6 Frozen-file verification

| Frozen input | Expected SHA-256 | Observed SHA-256 | Result |
|---|---|---|---|
| `UnityProject/Assets/Scenes/Island_Phase4.unity` | `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b` | `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b` | MATCH |
| `UnityProject/Assets/Scenes/Island_Phase5.unity` | `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141` | `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141` | MATCH |
| `UnityProject/Assets/Scenes/Island_Phase6.unity` | `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc` | `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc` | MATCH |
| `Documentation/04_Audit/PHASE_6_COMPLETION_REPORT.md` | `97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678` | `97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678` | MATCH |
| `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | MATCH |
| `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | MATCH |

All six frozen inputs match their recorded hashes. The Phase 6 report and its
`PARTIALLY COMPLETE` verdict were not edited. The Story Bible and Production
Bible were not edited. Phase 4, 5 and 6 scenes are byte-identical to their frozen
hashes.

## 3. Coverage by domain

| Domain | Total | Verified | Partial | Missing | Visual | Functional | Blocked | Owner | Source |
|---|---|---|---|---|---|---|---|---|---|
| Governance and source integrity | 13 | 7 | 1 | 0 | 0 | 0 | 1 | 3 | 1 |
| Story, narrative and canon | 17 | 1 | 8 | 8 | 0 | 0 | 0 | 0 | 0 |
| Human characters | 27 | 2 | 3 | 19 | 3 | 0 | 0 | 0 | 0 |
| Clothing and equipment | 11 | 1 | 1 | 9 | 0 | 0 | 0 | 0 | 0 |
| Wildlife | 17 | 4 | 6 | 6 | 1 | 0 | 0 | 0 | 0 |
| Enemies, factions and AI | 15 | 0 | 1 | 14 | 0 | 0 | 0 | 0 | 0 |
| Island and environment | 33 | 5 | 13 | 14 | 1 | 0 | 0 | 0 | 0 |
| Survival and gameplay | 30 | 8 | 12 | 10 | 0 | 0 | 0 | 0 | 0 |
| Tools, props and equipment items | 26 | 2 | 10 | 14 | 0 | 0 | 0 | 0 | 0 |
| Campaign missions M1–M30 and D12 | 40 | 1 | 11 | 28 | 0 | 0 | 0 | 0 | 0 |
| UI, audio and cinematics | 31 | 3 | 14 | 12 | 2 | 0 | 0 | 0 | 0 |
| Accessibility A-01–A-17 | 17 | 0 | 3 | 14 | 0 | 0 | 0 | 0 | 0 |
| Technical architecture and performance | 30 | 2 | 14 | 11 | 0 | 0 | 3 | 0 | 0 |
| Visual quality and art direction | 22 | 0 | 3 | 0 | 17 | 2 | 0 | 0 | 0 |
| **Total** | 329 | 36 | 100 | 159 | 24 | 2 | 4 | 3 | 1 |

The 24 `REQUIRES_VISUAL_QUALITY_UPGRADE` rows are expanded in
`MASTER_VISUAL_QUALITY_GAP_AUDIT.md`. They remain in this register so that the
master count is complete and every requirement has exactly one status.

## 4. Cross-cutting findings

1. **Canon scale is not implemented.** The playable island is 260 m × 260 m
   (0.0676 km²) with a 48 m maximum height. Canon is 214 km², approximately
   22 km × 14 km, with Mount Vessa at 780 m and a 70.3 km² playable envelope.
   This is a scope decision as well as an implementation gap (`ENV-01`–`ENV-03`,
   `GOV-13`).
2. **The campaign is 2/31 playable.** M1 and M2 work. M3–M6 are locked records.
   M7–M30 and D12 have no definition or content. There are 25 completely absent
   mission entries.
3. **The cast is 1/14 named characters.** Rowan exists as a stylised low-poly
   model. Noor, Ostrander, Strand, Kestrel, Maren's body, Nuwan, Isha, the Cantor,
   Pell, Vask, Miri, Hal and Rusk are absent. All four supporting cast are absent.
4. **The official asset story is inconsistent.** The crate, cable and bridge are
   acquired, hashed and hardened, but their prefabs appear only in
   `AssetVerification.unity` — not in any playable scene. The Military Radio is
   still `PAID_NOT_ACQUIRED`. The Official Asset Register still says all four are
   `NOT ACQUIRED`, which is stale; the §A.6.2 correction is still pending.
5. **The art is a blockout/stylised interpretation.** The Production Bible asks
   for realistic, performance-balanced art. Rowan is 4,812 triangles with 15
   materials, 53 bones and 0 blend shapes against a 60,000-triangle, 4-material,
   180-bone, 40-blendshape target. Wildlife is 40–1,084 triangles against
   1,200–12,000-triangle budgets. The island renders as a small low-poly slice.
6. **The narrative presentation layer is absent.** There is no dialogue system,
   no voice, no radio interface, no frame console, no C01–C18 cinematic, no
   faction trust and no ending logic. Five intro text cards are the only opening.
7. **The human threat layer is absent.** There is no Warden, Harrow, Choir or
   PSN actor; no weapon, combat, stealth, perception, suspicion, squad, cover or
   patrol AI. The only damage source is environmental or a boar contact.
8. **Traversal and vehicles are absent.** No swimming, diving, climbing, ladders,
   ziplines, skiff, truck, funicular, cart or crane interaction exists.
9. **The wildlife roster does not match canon.** Six regional species were added
   (axis deer, toque macaque, grey hornbill, junglefowl, monitor lizard, birdwing
   butterfly). Four canon species are absent (feral goat, reef eel, rat, gull).
   Only boar and crab overlap the canon six.
10. **UI and accessibility are prototypes.** The map, inventory, crafting,
    journal and mission tabs work. There is no dialogue UI, radio UI, frame
    console, difficulty screen, remapping, colourblind preset, text scaling,
    screen reader, audio mixer or subtitle renderer. The subtitle toggle has no
    consumer.
11. **Performance is close at Medium but unproven for the real target.** The
    macOS x86_64 development player reaches 58.7 fps at 1080p Medium, 45.5 at
    High and 34.1 at Ultra. The 60 fps target is missed at Medium. Windows,
    true 4K, controller and profiler evidence are unavailable.
12. **The documentation set has stale/contradictory records.** The Official Asset
    Register, §A.6.2 and the main-menu `PHASE 5 · LIVING ISLAND` label all
    contradict the current project state. They require owner correction, not a
    silent audit edit.

## 5. Domain findings and requirement register


### 5.1 Governance and source integrity

**13 requirements.** Verified 7; partial 1; missing 0; visual upgrade 0; functional verification 0; blocked 1; owner approval 3; source unavailable 1.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| GOV-01 | Story Bible v1.5 is present, readable and authoritative | `VERIFIED_COMPLETE` | — | — |
| GOV-02 | Production Bible v1.3 is present, readable and authoritative | `VERIFIED_COMPLETE` | — | — |
| GOV-03 | Final PDF documentation set is present and readable | `VERIFIED_COMPLETE` | — | — |
| GOV-04 | Phase 4 and Phase 5 frozen scenes are unchanged | `VERIFIED_COMPLETE` | — | — |
| GOV-05 | Phase 6 completion report and PARTIALLY COMPLETE verdict are preserved | `VERIFIED_COMPLETE` | — | — |
| GOV-06 | No Phase 7 scene, mission, character or system has been started | `VERIFIED_COMPLETE` | — | — |
| GOV-07 | Audit is read-only against project assets and frozen documents | `VERIFIED_COMPLETE` | — | — |
| GOV-08 | Three free official Fab assets are acquired, verified and integrated into gameplay | `PARTIALLY_IMPLEMENTED` | 7A | P0 |
| GOV-09 | Official Fab Military Radio is acquired and imported | `BLOCKED` | OWNER | P0 |
| GOV-10 | Production Bible §A.6.2 correction is approved and published | `REQUIRES_OWNER_APPROVAL` | OWNER | P0 |
| GOV-11 | Official asset register matches current acquisition state | `REQUIRES_OWNER_APPROVAL` | OWNER | P0 |
| GOV-12 | External GAMORA 2026 organiser brief and judging rubric are available | `SOURCE_NOT_AVAILABLE` | EVIDENCE | P1 |
| GOV-13 | Canon-scale world target is confirmed or formally descoped | `REQUIRES_OWNER_APPROVAL` | OWNER | P0 |

#### Evidence and disposition

**GOV-01 — Story Bible v1.5 is present, readable and authoritative**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md`; 8,198 lines; SHA-256 `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5`; final PDF 163 pages, SHA-256 `8df98c334c819aa0c9e3aeee55f4b1e0c21a34d9889e9e0980349a9be8c33954`.  

**GOV-02 — Production Bible v1.3 is present, readable and authoritative**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md`; 10,141 lines; SHA-256 `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624`; final PDF 196 pages, SHA-256 `4c1d718653283c854ff9e639f532245125eeb71a73e0a4feacbce430a9822147`.  

**GOV-03 — Final PDF documentation set is present and readable**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Five PDFs read with `pypdf`: Story Bible 163 pp, Production Bible 196 pp, Complete Master 360 pp, Registers and Compliance 53 pp, Master Audit; hashes recorded in the evidence index.  

**GOV-04 — Phase 4 and Phase 5 frozen scenes are unchanged**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Phase 4 scene SHA-256 `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b`; Phase 5 scene `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141`; both match the frozen reports.  

**GOV-05 — Phase 6 completion report and PARTIALLY COMPLETE verdict are preserved**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `Documentation/04_Audit/PHASE_6_COMPLETION_REPORT.md`; SHA-256 `97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678`; verdict `PARTIALLY COMPLETE` unchanged; 154/154 validation, 63/63 EditMode, 29/29 PlayMode, 69/69 smoke.  

**GOV-06 — No Phase 7 scene, mission, character or system has been started**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Project inventory contains only `MainMenu`, `AssetVerification`, `Island_Phase4`, `Island_Phase5`, `Island_Phase6` (plus one generated test scene); no Phase 7 asset, scene or mission file exists.  

**GOV-07 — Audit is read-only against project assets and frozen documents**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: All project edits in this audit are new files under `Documentation/04_Audit/` and `Documentation/05_Production/`; hashes of the bibles, frozen scenes, reports and inspected scripts were captured before drafting and are re-checked in the evidence manifest.  

**GOV-08 — Three free official Fab assets are acquired, verified and integrated into gameplay**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: GOV-11  
Evidence: Wooden Crate, Power Cable and Bridge have `ACQUIRED_AND_VERIFIED` provenance, hashes and hardened wrapper prefabs (`PROV_Wooden_Crate`, `PROV_Power_Cable`, `PROV_Bridge`; Phase 1 completion report; Phase 3 91/91 validation). All four wrapper GUIDs resolve only in `AssetVerification.unity`; none appear in `Island_Phase4/5/6` or `MainMenu`, and no runtime script instantiates them.  
Gap: Acquisition and prefab hardening are verified; gameplay integration is not. The playable slice uses generated substitutes, not the official prefabs.  
Acceptance: Each official prefab is placed in at least one playable scene, exercised by an interaction or mission, and captured in the built player.  
Test: Scene GUID reference check, PlayMode interaction test and built-player capture.  

**GOV-09 — Official Fab Military Radio is acquired and imported**  
Status: `BLOCKED` · Phase: Owner Decision and Owner-Gated Queue · Priority: P0 · Dependencies: —  
Evidence: `PROV_Radio_Prototype` records the official radio as `PAID_NOT_ACQUIRED`; the in-project radio is a Poly Haven CC0 prototype, explicitly non-official. Listing shows USD 0 Personal / USD 10.99 Professional; owner decision unresolved.  
Gap: Official radio slot remains empty. No licensed file, hash or import verification exists.  
Acceptance: A licensed Military Radio file exists, has a recorded hash and licence, and is imported and tested.  
Test: File/hash/licence check, Unity import validation and in-scene placement capture.  

**GOV-10 — Production Bible §A.6.2 correction is approved and published**  
Status: `REQUIRES_OWNER_APPROVAL` · Phase: Owner Decision and Owner-Gated Queue · Priority: P0 · Dependencies: —  
Evidence: `Documentation/04_Audit/PRODUCTION_BIBLE_A.6.2_CORRECTION_PROPOSAL.md`; status `PENDING_OWNER_APPROVAL`; the v1.3 text still says all four assets are unacquired and treats authentication as the only blocker.  
Gap: Authoritative text is stale. Corrected text must be approved for v1.4; v1.3 must remain preserved.  
Acceptance: Owner signs the correction; v1.4 carries the approved paragraph and a change-log entry; v1.3 remains byte-identical.  
Test: Signed approval record and version diff.  

**GOV-11 — Official asset register matches current acquisition state**  
Status: `REQUIRES_OWNER_APPROVAL` · Phase: Owner Decision and Owner-Gated Queue · Priority: P0 · Dependencies: GOV-10  
Evidence: `Documentation/Assets/GAMORA_Official_Asset_Register.md` still records all four as `NOT ACQUIRED`, but `PROV_Wooden_Crate`, `PROV_Power_Cable` and `PROV_Bridge` record `ACQUIRED_AND_VERIFIED` and Phase 3 records integration.  
Gap: Authoritative register contradicts provenance and project files. It must be corrected or explicitly superseded.  
Acceptance: Register is reissued with 3 acquired + 1 blocked, or a signed supersession note is added; hashes and licence rows reconcile.  
Test: Register-to-provenance cross-check and owner signature.  

**GOV-12 — External GAMORA 2026 organiser brief and judging rubric are available**  
Status: `SOURCE_NOT_AVAILABLE` · Phase: Evidence Acquisition Queue · Priority: P1 · Dependencies: —  
Evidence: No organiser brief or judging rubric file was found in `Documentation/`; the audit uses Production Bible §H and `GAMORA_Compliance_Checklist.md` as the available proxy.  
Gap: Cannot independently verify the external competition wording, weighting or submission rules.  
Acceptance: The organiser brief is added to the audit evidence set and the compliance mapping is re-checked against it.  
Test: Document comparison against §H and the compliance checklist.  

**GOV-13 — Canon-scale world target is confirmed or formally descoped**  
Status: `REQUIRES_OWNER_APPROVAL` · Phase: Owner Decision and Owner-Gated Queue · Priority: P0 · Dependencies: ENV-01,ENV-02,ENV-03  
Evidence: The Story Bible requires a 214 km² Vessa Island with a 70.3 km² playable envelope and 780 m Mount Vessa. The project contains a 260 m × 260 m southern slice with a 48 m maximum height. No signed scope decision reconciles the two.  
Gap: Without an owner decision, Phase 7B cannot know whether to build the canon island or revise the target. Building 214 km² is a multi-year content effort, not a phase task.  
Acceptance: The owner signs either the full canon-scale target or a formally revised playable envelope, and the Story/Production Bible change is recorded.  
Test: Signed scope decision and Bible change-log entry.  


### 5.2 Story, narrative and canon

**17 requirements.** Verified 1; partial 8; missing 8; visual upgrade 0; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| STO-01 | Vessa Island premise, history and the Silence Field are delivered in playable narrative | `PARTIALLY_IMPLEMENTED` | 7B | P1 |
| STO-02 | Five-act campaign structure (Acts I–V) is playable | `NOT_IMPLEMENTED` | 7B | P0 |
| STO-03 | 30-mission campaign plus D12 is authored and playable | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| STO-04 | Four endings and their gates are implemented (Clear Sky, Black Box, Open Channel, Standing Watch) | `NOT_IMPLEMENTED` | 7B | P0 |
| STO-05 | Six factions exist as world actors (Driftward, Warden Corps, Harrow Salvage, Hollow Choir, Meridian Remnants, PSN) | `NOT_IMPLEMENTED` | 7A | P0 |
| STO-06 | Named cast arcs, relationships and outcomes are dramatised | `PARTIALLY_IMPLEMENTED` | 7A | P0 |
| STO-07 | Branching dialogue, player choices and consequences are implemented | `NOT_IMPLEMENTED` | 7A | P0 |
| STO-08 | Noor mystery and M2 letter/cargo evidence are delivered | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| STO-09 | Silence Field, Hard Pulse and Array reveal chain is playable | `NOT_IMPLEMENTED` | 7B | P0 |
| STO-10 | Faction trust/reputation model (0–100 thresholds) is implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| STO-11 | Array, seven masts and frame-engineering narrative is represented | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| STO-12 | D12 Quiet Window dispatch is delivered between M28 and M29 | `NOT_IMPLEMENTED` | 7B | P1 |
| STO-13 | Ending-specific character and island outcomes are delivered | `NOT_IMPLEMENTED` | 7B | P0 |
| STO-14 | Canon continuity is preserved; no invented named character, faction or location | `VERIFIED_COMPLETE` | — | — |
| STO-15 | Lore documents, letters, manifests and readable evidence are implemented | `PARTIALLY_IMPLEMENTED` | 7A | P1 |
| STO-16 | Campaign time budget (486 minutes + 12-minute D12) is achievable | `PARTIALLY_IMPLEMENTED` | 7B | P2 |
| STO-17 | Opening image and crash premise are delivered as canon | `PARTIALLY_IMPLEMENTED` | 7B | P1 |

#### Evidence and disposition

**STO-01 — Vessa Island premise, history and the Silence Field are delivered in playable narrative**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: MIS-01,MIS-02,UAC-25  
Evidence: Five canon-safe intro cards (`IntroSequence.cs`); M1/M2 summaries and objectives; environmental lore inspectables; item descriptions. No full premise/history delivery.  
Gap: The intro is a text-card placeholder; the island's history, Meridian collapse and Silence Field are not dramatised or discovered in play.  
Acceptance: The premise and the Silence Field are delivered through playable scenes, documents and radio without contradicting v1.5.  
Test: PlayMode narrative test, lore journal coverage and built-player capture.  

**STO-02 — Five-act campaign structure (Acts I–V) is playable**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-07,MIS-19,MIS-30  
Evidence: Only Act I missions M1/M2 are playable; M3–M6 are locked records; no Act II–V content exists.  
Gap: Acts II–V, their transitions and act-level pacing are absent.  
Acceptance: All five acts are playable in order with the canon transitions and act cards.  
Test: End-to-end campaign PlayMode test and chapter-select smoke check.  

**STO-03 — 30-mission campaign plus D12 is authored and playable**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-03,MIS-07,MIS-31  
Evidence: M1/M2 playable; M3–M6 recorded and locked; M7–M30 and D12 absent. `MissionService.IsPlayable` returns true only for M1/M2.  
Gap: 2 of 31 mission entries playable; 4 partial records; 25 absent.  
Acceptance: Every M1–M30 and D12 entry is playable in canon order with objectives, content and persistence.  
Test: Per-mission PlayMode tests plus a full campaign smoke run.  

**STO-04 — Four endings and their gates are implemented (Clear Sky, Black Box, Open Channel, Standing Watch)**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-31,MIS-36,TUL-11  
Evidence: No ending name, gate, branch or epilogue exists in scripts or scenes; the only narrative closure is the M1/M2 objective text.  
Gap: All four endings and the mast-count/evidence/Counterweight gates are absent.  
Acceptance: All four endings are reachable, mutually exclusive and gated by the canon rules.  
Test: Branch-route PlayMode tests and ending captures.  

**STO-05 — Six factions exist as world actors (Driftward, Warden Corps, Harrow Salvage, Hollow Choir, Meridian Remnants, PSN)**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-08,ENV-07,ENM-01  
Evidence: No faction actor, HQ, patrol, trader, dialogue or trust state exists. Only names in canon/reference text and one `Warden ration` item.  
Gap: Factions are lore-only; no world presence or social simulation.  
Acceptance: Each faction has a presence, at least one named representative, territory and a trust path.  
Test: Faction presence scene checks, dialogue tests and trust-state tests.  

**STO-06 — Named cast arcs, relationships and outcomes are dramatised**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-08,CHR-21  
Evidence: Rowan exists as a playable model; no other named character has a model, dialogue or scene. Relationship matrix is documentation-only.  
Gap: 13 named characters and the four supporting cast are absent; no relationship or outcome state.  
Acceptance: Every named character is encounterable and their canon arc/outcome is represented.  
Test: Character encounter matrix and dialogue/outcome tests.  

**STO-07 — Branching dialogue, player choices and consequences are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: UAC-11,STO-10  
Evidence: No dialogue system, choice UI, consequence flag or relationship state exists; settings has a subtitle toggle with no consumer.  
Gap: No social or narrative choice layer.  
Acceptance: Dialogue and choices are data-driven, recorded in save, and affect trust/outcomes.  
Test: Dialogue runner tests, save round-trip and branch-route tests.  

**STO-08 — Noor mystery and M2 letter/cargo evidence are delivered**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-02,TUL-02  
Evidence: M2 has `recover_tidewatch`, `recover_flightlog` and `open_cargo_pod`; the cargo pod and flight log exist. No Noor letter item, no readable letter, no M2 narrative beat beyond objective text.  
Gap: The personal mystery and Noor's letter are not present.  
Acceptance: M2 delivers the letter, the Harrow manifest clue and the first interference trace as canon.  
Test: M2 PlayMode test and document/journal capture.  

**STO-09 — Silence Field, Hard Pulse and Array reveal chain is playable**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: STO-04,TUL-10  
Evidence: No Hard Pulse event, no Array chain, no field suppression mechanic, no reveal beats after M2.  
Gap: The central mystery and its mechanical consequences are absent.  
Acceptance: The reveal chain is playable and the field state affects radio, Tidewatch and missions.  
Test: Scripted reveal tests and field-state PlayMode tests.  

**STO-10 — Faction trust/reputation model (0–100 thresholds) is implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: STO-05,STO-07  
Evidence: No trust value, threshold or consequence exists in scripts or save.  
Gap: The social model is absent.  
Acceptance: Trust values persist and change dialogue, access, prices and ending routes.  
Test: Trust threshold tests and save round-trip.  

**STO-11 — Array, seven masts and frame-engineering narrative is represented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-04,TUL-09,TUL-11  
Evidence: One relay mast/receiver prop and a relay plateau exist; no seven-mast network, no frame console, no chain state.  
Gap: 1 of 7 masts, no Array/frame fiction in play.  
Acceptance: Seven masts, the chain state and the frame-engineering rules are playable and legible.  
Test: Mast-state tests and frame-console route tests.  

**STO-12 — D12 Quiet Window dispatch is delivered between M28 and M29**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: MIS-28  
Evidence: No `D12`, `Quiet Window` or related event exists in project code or content.  
Gap: The optional interlude and its 12-minute budget are absent.  
Acceptance: D12 is playable as a 12-minute interlude with its own objective and consequence.  
Test: D12 PlayMode test and timing capture.  

**STO-13 — Ending-specific character and island outcomes are delivered**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: STO-04  
Evidence: No ending branch, epilogue, character outcome or island outcome state exists.  
Gap: The four endings' outcomes are absent.  
Acceptance: Each ending delivers the canon character/island outcomes and evidence state.  
Test: Ending-route tests and capture review.  

**STO-14 — Canon continuity is preserved; no invented named character, faction or location**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Phase 5/6 reports and scene content use only canon names (`Wreck Coast`, `Tideline Camp`, `Greenroof Jungle`, `Lumen Station`, `Meridian Annex`, `The Throat`, `Cormorant Tower`, `The Hollows`); no new named story entity was added.  

**STO-15 — Lore documents, letters, manifests and readable evidence are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: SUR-22,MIS-02  
Evidence: `flight_log`, `safety_card`, `tide_keeper_rubbing`, `camp_map`, `beacon`, `first_aid_kit`; lore inspectables and journal. No Noor letter, Lantern Pages, manifest, maintenance log or Ledger evidence.  
Gap: Only a small subset of canon documents exists.  
Acceptance: All canon evidence documents are readable, collectible and journal-linked.  
Test: Document inventory test and journal capture.  

**STO-16 — Campaign time budget (486 minutes + 12-minute D12) is achievable**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P2 · Dependencies: STO-03  
Evidence: Only M1/M2 are playable; no measured full-campaign duration exists. Mission definitions carry act/location but no duration budget or pacing check.  
Gap: Cannot verify the 486+12 minute target; most content absent.  
Acceptance: A full campaign route is timed and falls within the canon budget or an approved revision.  
Test: Timed playtest with per-act breakdown.  

**STO-17 — Opening image and crash premise are delivered as canon**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: UAC-25  
Evidence: Five intro text cards restate the approved premise; no C01 cinematic, crash set piece or cockpit hand-off exists.  
Gap: The opening is a placeholder, not the canon C01 sequence.  
Acceptance: C01 The Fall is playable/in-engine, skippable after first view and hands control to the player.  
Test: C01 capture and skip/resume test.  


### 5.3 Human characters

**27 requirements.** Verified 2; partial 3; missing 19; visual upgrade 3; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| CHR-01 | Rowan Hale playable character model meets the realistic character target | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8A | P0 |
| CHR-02 | Rowan rig is a Unity Humanoid avatar with the full skeleton budget | `PARTIALLY_IMPLEMENTED` | 8A | P0 |
| CHR-03 | Rowan facial blend shapes and lip sync are implemented | `NOT_IMPLEMENTED` | 8A | P0 |
| CHR-04 | Rowan clothing and equipment read at the authored detail target | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8A | P1 |
| CHR-05 | Rowan hand/object alignment is correct | `VERIFIED_COMPLETE` | — | — |
| CHR-06 | Rowan nine canonical actions are authored and integrated | `VERIFIED_COMPLETE` | — | — |
| CHR-07 | Rowan animation quality meets the realistic target | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8C | P1 |
| CHR-08 | Noor Hale character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P0 |
| CHR-09 | Marguerite Ostrander character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P0 |
| CHR-10 | Captain Lucan Strand character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P0 |
| CHR-11 | Vanya “Kestrel” Rook character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P0 |
| CHR-12 | Captain Idris Maren body/scene presence | `NOT_IMPLEMENTED` | 7A | P0 |
| CHR-13 | Nuwan Karunaratne character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P0 |
| CHR-14 | Isha Wren character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P0 |
| CHR-15 | Elan Ward / The Cantor character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P0 |
| CHR-16 | Old Pell character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P1 |
| CHR-17 | Lieutenant Soren Vask character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P2 |
| CHR-18 | Miri Tal character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P1 |
| CHR-19 | Halden “Hal” Pike character model, rig and scenes | `NOT_IMPLEMENTED` | 7A | P2 |
| CHR-20 | Dr. Emilia Rusk recording/body presence | `NOT_IMPLEMENTED` | 7A | P2 |
| CHR-21 | Four supporting cast members are present | `NOT_IMPLEMENTED` | 7A | P2 |
| CHR-22 | NPC dialogue, voice and barks are implemented | `NOT_IMPLEMENTED` | 7A | P0 |
| CHR-23 | NPC schedules and world behaviour are implemented | `NOT_IMPLEMENTED` | 7C | P0 |
| CHR-24 | Shared hair and cloth shaders are used | `NOT_IMPLEMENTED` | 8A | P1 |
| CHR-25 | Player collision and six hit volumes are authored | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| CHR-26 | Character LODs meet the four-level target | `PARTIALLY_IMPLEMENTED` | 8A | P1 |
| CHR-27 | Character footsteps, gear and voice audio are implemented | `NOT_IMPLEMENTED` | 8C | P1 |

#### Evidence and disposition

**CHR-01 — Rowan Hale playable character model meets the realistic character target**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P0 · Dependencies: CHR-02,CHR-03  
Evidence: `Assets_Custom/Exports/PHASE5_CHARACTER_REGISTER.json`: 4,812 LOD0 triangles, 15 materials, 53 bones, 0 blend shapes, 3 LODs, 1 UV map; skin/hair textures 1K; renders `CHR_Rowan_Phase5_face.png` and `_full.png` show a stylised low-poly interpretation.  
Gap: Target is 60,000 LOD0 triangles, 4 materials, 180 bones, 40 facial blend shapes, 4 LODs, 4K head / 2K body textures; delivered asset is far below and visibly stylised.  
Acceptance: Rowan meets the G.2.1 realistic budget and reads as the canon character in face, hands, hair and gear.  
Test: Art review against G.2.1, before/after turnarounds, in-engine close-up and performance check.  

**CHR-02 — Rowan rig is a Unity Humanoid avatar with the full skeleton budget**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P0 · Dependencies: CHR-01  
Evidence: 53-bone generic rig with 30 finger bones and hand anchors (`PHASE5_CHARACTER_REGISTER.json`; `CharacterRigController.cs`). No Unity Avatar, no 180-bone budget, no 6 hit volumes.  
Gap: Generic rig works for the slice but does not meet the Humanoid/180-bone target; retargeting to NPCs is unproven.  
Acceptance: Rig is Humanoid, retargetable, 180 bones, with 6 hit volumes and all canon actions.  
Test: Avatar validation, retarget test and hit-volume verification.  

**CHR-03 — Rowan facial blend shapes and lip sync are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P0 · Dependencies: CHR-01  
Evidence: Blender inspection reports `shapekeys []`; no facial animation controller, viseme set or lip-sync track exists.  
Gap: The 40-shape face and any dialogue lip sync are absent.  
Acceptance: 40 facial shapes, visemes and lip sync drive dialogue and emotional beats.  
Test: Blend-shape inventory, viseme test and dialogue capture.  

**CHR-04 — Rowan clothing and equipment read at the authored detail target**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: CHR-01,EQP-01  
Evidence: 15 materials include shirt, trousers, boots, pack, brace, Tidewatch, eyes, hair and lips; textures are 1K; geometry is simple and flat-shaded in renders.  
Gap: No cloth/hair shader, no worn/dirty states, no garment layering; detail is below the realistic target.  
Acceptance: Garments and gear meet the G.2/G.7 material and silhouette targets with worn/clean states.  
Test: Material/texture review, turnaround capture and cloth/hair shader check.  

**CHR-05 — Rowan hand/object alignment is correct**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Grip anchors on palm midpoint; right/left anchor error 0.0000 m; `CharacterRigController` and EditMode tests pass.  

**CHR-06 — Rowan nine canonical actions are authored and integrated**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Idle, Walk, Run, CrouchIdle, CrouchWalk, Jump, Interact, Reach, LookAround; `CHR_Rowan_Phase5.controller`; PlayMode animation test passes.  

**CHR-07 — Rowan animation quality meets the realistic target**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P1 · Dependencies: CHR-06  
Evidence: Nine clips exist and pass functional tests; no frame-by-frame quality review, no motion-capture/retarget polish, no facial layer.  
Gap: Clips are functional but not assessed as realistic; locomotion, transitions and interaction weight need art direction.  
Acceptance: Locomotion, transitions and interactions read naturally at gameplay and cinematic distance.  
Test: Animation review reel, transition capture and motion-quality sign-off.  

**CHR-08 — Noor Hale character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-02  
Evidence: No Noor mesh, prefab, animation controller, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: Noor is modelled, rigged, animated, voiced and encounterable in her canon scenes.  
Test: Character encounter test and capture.  

**CHR-09 — Marguerite Ostrander character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-02  
Evidence: No Ostrander mesh, prefab, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: Ostrander is modelled, rigged, voiced and encounterable in her canon scenes.  
Test: Character encounter test and capture.  

**CHR-10 — Captain Lucan Strand character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-02  
Evidence: No Strand mesh, prefab, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: Strand is modelled, rigged, voiced and encounterable in his canon scenes.  
Test: Character encounter test and capture.  

**CHR-11 — Vanya “Kestrel” Rook character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-02  
Evidence: No Kestrel mesh, prefab, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: Kestrel is modelled, rigged, voiced and encounterable in her canon scenes.  
Test: Character encounter test and capture.  

**CHR-12 — Captain Idris Maren body/scene presence**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-02,MIS-02  
Evidence: Only `Maren's flight log` item text exists; no Maren body, cockpit scene or voice recording.  
Gap: Named character absent; the M2 body/cockpit beat is not staged.  
Acceptance: Maren's body and cockpit scene are staged with the canon dignity and evidence.  
Test: M2 scene capture and asset check.  

**CHR-13 — Nuwan Karunaratne character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-02  
Evidence: No Nuwan mesh, prefab, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: Nuwan is modelled, rigged, voiced and encounterable in Tideline.  
Test: Character encounter test and capture.  

**CHR-14 — Isha Wren character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-02  
Evidence: No Isha mesh, prefab, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: Isha is modelled, rigged, voiced and encounterable in her canon scenes.  
Test: Character encounter test and capture.  

**CHR-15 — Elan Ward / The Cantor character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-02  
Evidence: No Cantor mesh, robe/mask, prefab, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: The Cantor is modelled, robed/masked, voiced and encounterable in the Hollows.  
Test: Character encounter test and capture.  

**CHR-16 — Old Pell character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: CHR-02  
Evidence: No Pell mesh, prefab, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: Pell is modelled, rigged, voiced and encounterable on the Greenroof rim.  
Test: Character encounter test and capture.  

**CHR-17 — Lieutenant Soren Vask character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: CHR-02  
Evidence: No Vask mesh, prefab, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: Vask is modelled, rigged, voiced and encounterable in Warden content.  
Test: Character encounter test and capture.  

**CHR-18 — Miri Tal character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: CHR-02  
Evidence: No Miri mesh, prefab, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: Miri is modelled, rigged, voiced and encounterable in Tideline.  
Test: Character encounter test and capture.  

**CHR-19 — Halden “Hal” Pike character model, rig and scenes**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: CHR-02  
Evidence: No Hal mesh, prefab, dialogue or scene object exists.  
Gap: Named character absent.  
Acceptance: Hal is modelled, rigged, voiced and encounterable in Harrow content.  
Test: Character encounter test and capture.  

**CHR-20 — Dr. Emilia Rusk recording/body presence**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: CHR-02  
Evidence: No Rusk model or recording exists; only canon text references her.  
Gap: Named character absent.  
Acceptance: Rusk's recording and remains are staged in Vault 9/Ledger content.  
Test: Scene capture and audio playback test.  

**CHR-21 — Four supporting cast members are present**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: CHR-02  
Evidence: No supporting-cast model, nameplate, dialogue or scene object exists.  
Gap: Supporting cast absent.  
Acceptance: All four supporting cast are cast, placed and voiced where canon requires.  
Test: Cast inventory test and capture.  

**CHR-22 — NPC dialogue, voice and barks are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: UAC-11,STO-07  
Evidence: No dialogue runner, voice clips, lips sync or subtitle consumer exists; `Subtitles` is persisted but unused.  
Gap: No spoken or written NPC dialogue.  
Acceptance: Dialogue is authored, voiced where required, subtitled and recorded in save.  
Test: Dialogue runner test, subtitle coverage test and audio capture.  

**CHR-23 — NPC schedules and world behaviour are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: TEC-17,CHR-22  
Evidence: No NPC AI, schedule, patrol, workstation or social behaviour exists.  
Gap: NPCs cannot inhabit the world.  
Acceptance: Named NPCs have daily schedules, work/idle states and mission-aware placement.  
Test: Schedule simulation test and observation capture.  

**CHR-24 — Shared hair and cloth shaders are used**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: CHR-01  
Evidence: Rowan uses distinct URP Lit materials; no shared hair/cloth shader exists.  
Gap: No shader-based hair/cloth treatment.  
Acceptance: Hair and cloth use the approved shared shaders with wet/worn response.  
Test: Shader/material inspection and close-up capture.  

**CHR-25 — Player collision and six hit volumes are authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: CHR-02,ENM-06  
Evidence: Capsule-based controller collision works; no six hit volumes or damage-region model.  
Gap: Only a capsule exists.  
Acceptance: Player has capsule plus six hit volumes and damage regions.  
Test: Collider inventory and combat hit test.  

**CHR-26 — Character LODs meet the four-level target**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: CHR-01  
Evidence: Rowan has 3 LODs (4,812 / 3,372 / 2,758 tris), not 4.  
Gap: One LOD level short; NPC LODs absent.  
Acceptance: Player and named NPCs have 4 LODs at the authored budgets.  
Test: LOD inventory and screen-size transition review.  

**CHR-27 — Character footsteps, gear and voice audio are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P1 · Dependencies: TEC-18  
Evidence: No footstep system, gear foley or player voice; audio bank contains only ambience and wildlife SFX.  
Gap: Character audio layer absent.  
Acceptance: Surface-aware footsteps, gear foley and player effort/voice are implemented.  
Test: Audio event test and mix capture.  


### 5.4 Clothing and equipment

**11 requirements.** Verified 1; partial 1; missing 9; visual upgrade 0; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| EQP-01 | Wearable equipment slots (body, feet, hands, back, waist, head) exist | `PARTIALLY_IMPLEMENTED` | 7C | P0 |
| EQP-02 | Field jacket with three colour variants and +10 warmth | `NOT_IMPLEMENTED` | 7C | P1 |
| EQP-03 | Rain shell with wetness resistance and two variants | `NOT_IMPLEMENTED` | 7C | P1 |
| EQP-04 | Work boots with grip and −10% noise | `NOT_IMPLEMENTED` | 7C | P1 |
| EQP-05 | Gloves with climb +5% and two variants | `NOT_IMPLEMENTED` | 7C | P2 |
| EQP-06 | Headlamp with hands-free light | `NOT_IMPLEMENTED` | 7C | P1 |
| EQP-07 | Faraday pouch protects electronics | `NOT_IMPLEMENTED` | 7C | P0 |
| EQP-08 | Coupling harness carries components | `NOT_IMPLEMENTED` | 7C | P0 |
| EQP-09 | Clothing has worn and clean material states | `NOT_IMPLEMENTED` | 8A | P1 |
| EQP-10 | Clothing changes are restricted to shelters | `NOT_IMPLEMENTED` | 7C | P2 |
| EQP-11 | Pack and belt carrying slots are implemented | `VERIFIED_COMPLETE` | — | — |

#### Evidence and disposition

**EQP-01 — Wearable equipment slots (body, feet, hands, back, waist, head) exist**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: SUR-17  
Evidence: Phase 6 has 12 pack slots and 4 belt slots (`PlayerInventory.cs`), but no body/feet/hands/head equipment slots or wearable items.  
Gap: Only pack/belt carrying is implemented; the equipment layer is absent.  
Acceptance: Six wearable slots exist, accept items, affect stats and persist.  
Test: Equipment slot tests and save round-trip.  

**EQP-02 — Field jacket with three colour variants and +10 warmth**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: EQP-01  
Evidence: No field jacket item, mesh, variant or warmth modifier exists.  
Gap: Item and effect absent.  
Acceptance: Jacket exists in three variants, adds warmth and shows worn state.  
Test: Item/equipment test and visual capture.  

**EQP-03 — Rain shell with wetness resistance and two variants**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: EQP-01  
Evidence: No rain shell item, mesh or wetness-resistance effect exists.  
Gap: Item and effect absent.  
Acceptance: Rain shell exists in two variants and reduces wetness gain.  
Test: Wetness test and visual capture.  

**EQP-04 — Work boots with grip and −10% noise**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: EQP-01  
Evidence: No boots item; Rowan's mesh has boot materials but no equipment effect.  
Gap: Item and effect absent.  
Acceptance: Boots exist in two variants and modify grip/noise.  
Test: Movement/noise test.  

**EQP-05 — Gloves with climb +5% and two variants**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: EQP-01,ENV-27  
Evidence: No gloves item or climb modifier exists.  
Gap: Item and effect absent.  
Acceptance: Gloves exist in two variants and modify climbing.  
Test: Climb test and visual capture.  

**EQP-06 — Headlamp with hands-free light**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: EQP-01,TUL-25  
Evidence: No headlamp item, light or battery behaviour exists.  
Gap: Item and effect absent.  
Acceptance: Headlamp provides a hands-free light with battery drain.  
Test: Light/battery test and night capture.  

**EQP-07 — Faraday pouch protects electronics**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: TUL-04  
Evidence: No Faraday pouch item, protection state or electronics degradation exists.  
Gap: Item and effect absent.  
Acceptance: Faraday pouch exists and protects carried electronics from field pulses.  
Test: Pulse-protection test.  

**EQP-08 — Coupling harness carries components**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: TUL-08  
Evidence: No coupling harness item or component-carry state exists.  
Gap: Item and effect absent.  
Acceptance: Harness exists and enables safe component carry.  
Test: Carry/weight test.  

**EQP-09 — Clothing has worn and clean material states**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: EQP-01  
Evidence: No worn/clean state, dirt layer or material swap exists.  
Gap: Condition states absent.  
Acceptance: Every garment has worn/clean states driven by play.  
Test: State transition test and visual capture.  

**EQP-10 — Clothing changes are restricted to shelters**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: EQP-01,SUR-04  
Evidence: No clothing-change interaction or shelter restriction exists.  
Gap: Rule absent.  
Acceptance: Clothing can be changed only at a shelter, with a clear prompt.  
Test: Interaction test at shelter and non-shelter.  

**EQP-11 — Pack and belt carrying slots are implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: 12 pack slots, 4 belt slots, 40 kg capacity, load tiers and persistence (`PlayerInventory.cs`; Phase 6 validation).  


### 5.5 Wildlife

**17 requirements.** Verified 4; partial 6; missing 6; visual upgrade 1; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| WLD-01 | Feral goat is implemented with idle/graze/walk/run/die and flee behaviour | `NOT_IMPLEMENTED` | 7A | P1 |
| WLD-02 | Wild boar is implemented with territorial charge, root and death behaviour | `PARTIALLY_IMPLEMENTED` | 7A | P1 |
| WLD-03 | Reef eel is implemented with swim/strike and night water bite | `NOT_IMPLEMENTED` | 7A | P2 |
| WLD-04 | Rat is implemented with idle/scurry and food theft | `NOT_IMPLEMENTED` | 7A | P2 |
| WLD-05 | Gull flock is implemented with glide/flap/land/take-off and disturbance | `NOT_IMPLEMENTED` | 7A | P2 |
| WLD-06 | Land crab is implemented with idle/scuttle and edible yield | `PARTIALLY_IMPLEMENTED` | 7A | P2 |
| WLD-07 | Shared creature shader, three LODs and authored triangle budgets | `PARTIALLY_IMPLEMENTED` | 8A | P1 |
| WLD-08 | Wildlife animation sets match the authored behaviour | `PARTIALLY_IMPLEMENTED` | 8C | P1 |
| WLD-09 | Wildlife behaviour model (flee, territorial, predatory, scavenger, ambient) | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| WLD-10 | Hunting, killing and food yield are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| WLD-11 | Wildlife noise alerts human enemies | `NOT_IMPLEMENTED` | 7C | P2 |
| WLD-12 | Wildlife activity windows, habitat and group alarm are implemented | `VERIFIED_COMPLETE` | — | — |
| WLD-13 | Wildlife calls and flee audio are implemented | `PARTIALLY_IMPLEMENTED` | 8C | P2 |
| WLD-14 | Wildlife collision is authored | `VERIFIED_COMPLETE` | — | — |
| WLD-15 | Wildlife visual fidelity meets the realistic direction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8A | P1 |
| WLD-16 | Wildlife scientific names, provenance and conservation metadata are recorded | `VERIFIED_COMPLETE` | — | — |
| WLD-17 | Additional regional species are present as a positive differentiator | `VERIFIED_COMPLETE` | — | — |

#### Evidence and disposition

**WLD-01 — Feral goat is implemented with idle/graze/walk/run/die and flee behaviour**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: WLD-07  
Evidence: No feral goat mesh, rig, animation or profile exists; the 8-species Phase 5 set does not include a goat.  
Gap: Canon species absent.  
Acceptance: Goat is modelled, animated, flees, can be cornered for food and is placed in its habitat.  
Test: Species profile test, behaviour test and capture.  

**WLD-02 — Wild boar is implemented with territorial charge, root and death behaviour**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: WLD-08,WLD-09  
Evidence: `ANI_WildBoar_A` exists: 958 tris, 19 bones, actions Eat/Flee/Graze/Idle/Look/Run/Walk; contact defence deals 5.5 damage every 0.85 s. No root, charge or die action; no hunting reward.  
Gap: Boar exists and defends, but the full territorial/charge/death set is incomplete.  
Acceptance: Boar has root, charge, die and food yield, with charge telegraph and counterplay.  
Test: Behaviour test and animation inventory.  

**WLD-03 — Reef eel is implemented with swim/strike and night water bite**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: WLD-07,ENV-26  
Evidence: No reef eel mesh, rig, animation or water-bite behaviour exists.  
Gap: Canon species absent.  
Acceptance: Eel swims, strikes in water at night and can be avoided.  
Test: Water behaviour test and capture.  

**WLD-04 — Rat is implemented with idle/scurry and food theft**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: WLD-07  
Evidence: No rat mesh, rig, animation or scavenging behaviour exists.  
Gap: Canon species absent.  
Acceptance: Rats scurry, steal unattended food and act as a noise cue.  
Test: Scavenge test and capture.  

**WLD-05 — Gull flock is implemented with glide/flap/land/take-off and disturbance**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: WLD-07  
Evidence: No gull mesh, flock, animation or disturbance behaviour exists; the grey hornbill is a different species.  
Gap: Canon species absent.  
Acceptance: Gull flock circles, lands, rises when disturbed and reveals player position.  
Test: Flock behaviour test and capture.  

**WLD-06 — Land crab is implemented with idle/scuttle and edible yield**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: WLD-08,WLD-10  
Evidence: `ANI_LandCrab_A` exists: 418 tris, 22 bones, actions Claw/Flee/Idle/Scuttle. It flees and scuttles; no die action or edible yield.  
Gap: Crab exists but the food loop and death state are missing.  
Acceptance: Crab has death, edible yield and full scuttle/flee behaviour.  
Test: Behaviour/food test and capture.  

**WLD-07 — Shared creature shader, three LODs and authored triangle budgets**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: WLD-15  
Evidence: 8 species have 3 LODs and 12–25 bones; triangle counts are 40–1,084, far below the G.4 budgets (boar 958 vs 12,000; deer 720 vs 8,000). Materials include shared fur/feather/eye sets.  
Gap: LOD count is met, but the geometry is low-detail and does not use the authored budget; no shared creature shader.  
Acceptance: Species meet G.4 budgets, share the creature shader and keep 3 LODs.  
Test: Mesh/shader audit and LOD capture.  

**WLD-08 — Wildlife animation sets match the authored behaviour**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P1 · Dependencies: WLD-07  
Evidence: Actions per species: macaque 8, boar 7, deer 7, monitor 9, junglefowl 9, hornbill 9, crab 4, butterfly 2. Missing canon actions include boar root/charge/die, crab die and the four absent species.  
Gap: Animation sets are broad but omit key behaviour and the absent species.  
Acceptance: Every species has its full idle/locomotion/behaviour/death set.  
Test: Animation inventory and behaviour-driven playback test.  

**WLD-09 — Wildlife behaviour model (flee, territorial, predatory, scavenger, ambient)**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: WLD-01,WLD-03,WLD-04,WLD-05  
Evidence: `WildlifeAgent`/`WildlifeManager` implement Idle, Wander, Graze, Look, Call, Flee, Defend, Sleep, Fly, Rest, group alarm and habitat. Boar defends; no predatory eel, scavenging rat or gull disturbance; no scent/food distraction.  
Gap: Core state machine exists, but most canon species-specific behaviours are absent.  
Acceptance: Each species exhibits its authored temperament and counterplay.  
Test: Per-species behaviour tests.  

**WLD-10 — Hunting, killing and food yield are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: WLD-09,SUR-13  
Evidence: Phase 6 explicitly omits hunting/killing; wildlife has no health, death loot or carcass. Canon says killing wildlife is allowed and yields food.  
Gap: The food loop from wildlife is absent.  
Acceptance: Wildlife can be killed, yields food and makes noise, without affecting endings.  
Test: Hunt/kill/loot test and noise propagation test.  

**WLD-11 — Wildlife noise alerts human enemies**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: ENM-07,WLD-10  
Evidence: No human enemy exists, so noise propagation to enemies is untestable and unimplemented.  
Gap: Cross-system feature absent.  
Acceptance: Wildlife noise raises human alert states and can reveal the player.  
Test: Alert propagation test.  

**WLD-12 — Wildlife activity windows, habitat and group alarm are implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `SpeciesProfile.IsActiveAt` (diurnal/crepuscular/nocturnal), terrain sampling, home territory, group alarm; PlayMode crab sleep and flee tests; 8/8 prefabs validated.  

**WLD-13 — Wildlife calls and flee audio are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P2 · Dependencies: TEC-18  
Evidence: 18 WAV clips including bird calls, boar grunt, deer alarm, macaque call, hornbill call, water splash, insect/frog beds; 3D one-shot AudioSources on 8/8 prefabs. No death/hunt sounds; no mix bus.  
Gap: Calls exist, but the full behaviour audio and mix are incomplete.  
Acceptance: Every species has call, flee, death and interaction audio on a mixer bus.  
Test: Audio inventory and spatial playback test.  

**WLD-14 — Wildlife collision is authored**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Capsule colliders on 124/124 ground agents; butterfly intentionally collider-free; Phase 5 validation.  

**WLD-15 — Wildlife visual fidelity meets the realistic direction**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: WLD-07  
Evidence: Renders of boar, deer, macaque, hornbill and crab show low-poly, flat-shaded, stylised anatomy; 40–1,084 triangles; 1K albedo/normal maps.  
Gap: Anatomy, fur/feather/shell detail and materials are below the realistic G.4 target.  
Acceptance: Wildlife reads as the real species at gameplay distance with correct anatomy and material response.  
Test: Art review, turnarounds and in-engine distance captures.  

**WLD-16 — Wildlife scientific names, provenance and conservation metadata are recorded**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `PHASE5_WILDLIFE_REGISTER.json`: scientific/common names, origin, habitat, diet, conservation status, blend/FBX and provenance for 8 species.  

**WLD-17 — Additional regional species are present as a positive differentiator**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Axis deer, toque macaque, grey hornbill, junglefowl, monitor lizard and birdwing butterfly are authored, rigged and placed; they supplement, but do not replace, the canon six.  


### 5.6 Enemies, factions and AI

**15 requirements.** Verified 0; partial 1; missing 14; visual upgrade 0; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| ENM-01 | Warden Corps patrols and checkpoints are implemented | `NOT_IMPLEMENTED` | 7C | P0 |
| ENM-02 | Harrow Salvage crews are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| ENM-03 | Hollow Choir conditional allies/hostiles are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| ENM-04 | Meridian Remnants presence is implemented | `NOT_IMPLEMENTED` | 7C | P2 |
| ENM-05 | PSN presence and protocol are implemented | `NOT_IMPLEMENTED` | 7B | P1 |
| ENM-06 | Human combat (weapons, damage, death, reactions) is implemented | `NOT_IMPLEMENTED` | 7C | P0 |
| ENM-07 | Stealth, perception, detection and alert escalation are implemented | `NOT_IMPLEMENTED` | 7C | P0 |
| ENM-08 | Squad tactics, cover and flanking are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| ENM-09 | Unique encounters and set-piece enemies are implemented | `NOT_IMPLEMENTED` | 7B | P1 |
| ENM-10 | Enemy patrol territory and schedules are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| ENM-11 | Enemy dialogue, barks and voice are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| ENM-12 | Enemy visual assets, rigs and modular kits are authored | `NOT_IMPLEMENTED` | 7A | P0 |
| ENM-13 | Faction trust and reputation affect encounters | `NOT_IMPLEMENTED` | 7C | P1 |
| ENM-14 | Wildlife defensive damage is implemented | `PARTIALLY_IMPLEMENTED` | 7C | P2 |
| ENM-15 | Companion and escort AI is implemented | `NOT_IMPLEMENTED` | 7C | P2 |

#### Evidence and disposition

**ENM-01 — Warden Corps patrols and checkpoints are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: CHR-10,TEC-17  
Evidence: No Warden NPC, patrol route, checkpoint, weapon or alert state exists.  
Gap: The principal human threat is absent.  
Acceptance: Wardens patrol, inspect, challenge, search and escalate as canon.  
Test: Patrol/alert PlayMode test.  

**ENM-02 — Harrow Salvage crews are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: CHR-11,TEC-17  
Evidence: No Harrow NPC, salvage crew, territory or encounter exists.  
Gap: Faction threat absent.  
Acceptance: Harrow crews occupy salvage sites and react to theft/evidence.  
Test: Encounter test.  

**ENM-03 — Hollow Choir conditional allies/hostiles are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: CHR-15,TEC-17  
Evidence: No Choir NPC, ritual, Gallery or conditional hostility exists.  
Gap: Faction presence absent.  
Acceptance: Choir behaviour changes with trust and mission state.  
Test: Trust/hostility test.  

**ENM-04 — Meridian Remnants presence is implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: STO-05  
Evidence: No Meridian Remnant NPC, recording or automated system exists.  
Gap: Faction presence absent.  
Acceptance: Meridian remnants appear through recordings, systems and at least one encounter.  
Test: Content inventory test.  

**ENM-05 — PSN presence and protocol are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: STO-04,TUL-15  
Evidence: No PSN contact, protocol, receiver or ending handshake exists.  
Gap: The external authority is absent.  
Acceptance: PSN contact is reachable and its protocol gates the endings.  
Test: Radio/ending route test.  

**ENM-06 — Human combat (weapons, damage, death, reactions) is implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: TUL-16,CHR-25  
Evidence: No weapon, damage, death, hit reaction, cover or combat audio exists; the only damage is environmental/boar contact.  
Gap: Combat layer absent.  
Acceptance: Weapons, damage, death, reactions and combat audio work for player and enemies.  
Test: Combat PlayMode test and capture.  

**ENM-07 — Stealth, perception, detection and alert escalation are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: ENM-06,TEC-17  
Evidence: No sight/hearing model, suspicion meter, stealth takedown, hiding or alert escalation exists.  
Gap: Stealth layer absent.  
Acceptance: Perception, suspicion, search and lockdown states work and are readable.  
Test: Stealth/alert PlayMode test.  

**ENM-08 — Squad tactics, cover and flanking are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: ENM-06,ENM-07  
Evidence: No squad coordination, cover selection or flanking AI exists.  
Gap: Tactical AI absent.  
Acceptance: Enemies use cover, suppress, flank and retreat coherently.  
Test: Squad behaviour test.  

**ENM-09 — Unique encounters and set-piece enemies are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: MIS-30  
Evidence: No unique encounter, boss, scripted assault or M29 lockdown exists.  
Gap: Set-piece content absent.  
Acceptance: The canon unique encounters are authored and testable.  
Test: Encounter tests and captures.  

**ENM-10 — Enemy patrol territory and schedules are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: ENM-01,TEC-17  
Evidence: No territory map, patrol schedule or faction overlap exists.  
Gap: World AI absent.  
Acceptance: Patrols follow authored territories and schedules that react to alert state.  
Test: Schedule/territory test.  

**ENM-11 — Enemy dialogue, barks and voice are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: CHR-22,TEC-18  
Evidence: No enemy voice, bark, radio chatter or subtitle line exists.  
Gap: Enemy audio absent.  
Acceptance: Enemies bark, radio and react with voiced/subtitled lines.  
Test: Audio/subtitle test.  

**ENM-12 — Enemy visual assets, rigs and modular kits are authored**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-02  
Evidence: No enemy mesh, rig, armour kit or weapon model exists.  
Gap: Enemy art absent.  
Acceptance: Faction-specific modular enemies and weapons meet the G.3/G.6 budgets.  
Test: Asset inventory and turnaround review.  

**ENM-13 — Faction trust and reputation affect encounters**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: STO-10,ENM-03  
Evidence: No trust value or encounter consequence exists.  
Gap: Social/combat link absent.  
Acceptance: Trust changes patrol behaviour, access, dialogue and endings.  
Test: Trust-consequence test.  

**ENM-14 — Wildlife defensive damage is implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: WLD-02  
Evidence: Boar contact deals 5.5 damage every 0.85 s and causes bleeding; no other species damages the player and there is no combat model.  
Gap: Only one defensive contact exists.  
Acceptance: All authored defensive wildlife behaves correctly within the combat model.  
Test: Damage test and capture.  

**ENM-15 — Companion and escort AI is implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: CHR-22,TEC-17  
Evidence: No companion, escort, follow or command AI exists.  
Gap: Companion layer absent.  
Acceptance: Companions follow, wait, interact and survive mission routes.  
Test: Companion route test.  


### 5.7 Island and environment

**33 requirements.** Verified 5; partial 13; missing 14; visual upgrade 1; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| ENV-01 | Vessa Island is 214 km², roughly 22 km N–S × 14 km E–W | `NOT_IMPLEMENTED` | 7B | P0 |
| ENV-02 | Mount Vessa rises to 780 m on the central ridge | `NOT_IMPLEMENTED` | 7B | P0 |
| ENV-03 | The 70.3 km² playable envelope is authored | `NOT_IMPLEMENTED` | 7B | P0 |
| ENV-04 | Seven relay masts are placed and interactable | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| ENV-05 | Cormorant Tower is a 96 m landmark | `NOT_IMPLEMENTED` | 7B | P0 |
| ENV-06 | Wreck Coast region (6.2 km²) is authored | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| ENV-07 | Tideline Camp region (1.4 km²) is authored | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| ENV-08 | Greenroof Jungle region (28 km²) is authored | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| ENV-09 | Silverfall Dam region (4.8 km²) is authored | `NOT_IMPLEMENTED` | 7B | P0 |
| ENV-10 | Meridian Annex region (3.6 km²) is authored | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| ENV-11 | Wreck Harbor region is authored | `NOT_IMPLEMENTED` | 7B | P1 |
| ENV-12 | The Hollows cave network is authored | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| ENV-13 | Cinder Ridge region is authored | `NOT_IMPLEMENTED` | 7B | P1 |
| ENV-14 | Lumen Station region is authored | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| ENV-15 | Cormorant Tower region is authored | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| ENV-16 | The Throat passage is authored | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| ENV-17 | Coastline, beaches and reef are authored at canon scale | `PARTIALLY_IMPLEMENTED` | 7B | P1 |
| ENV-18 | Jungle and forest canopy are authored | `PARTIALLY_IMPLEMENTED` | 8B | P1 |
| ENV-19 | Caves and underground interiors are authored | `NOT_IMPLEMENTED` | 7B | P0 |
| ENV-20 | Dam, reservoir and spillway are authored | `NOT_IMPLEMENTED` | 7B | P0 |
| ENV-21 | Harbor, dry dock and crane are authored | `NOT_IMPLEMENTED` | 7B | P1 |
| ENV-22 | Interiors for Annex, Lumen and Tower are authored | `NOT_IMPLEMENTED` | 7B | P0 |
| ENV-23 | Weather (wind, rain, storm, wetness) is implemented | `VERIFIED_COMPLETE` | — | — |
| ENV-24 | Day/night cycle is implemented | `VERIFIED_COMPLETE` | — | — |
| ENV-25 | Tides, currents and dynamic water hazards are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| ENV-26 | Swimming, diving and water traversal are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| ENV-27 | Climbing and vertical traversal are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| ENV-28 | Foliage wind, wetness and player push respond to weather | `VERIFIED_COMPLETE` | — | — |
| ENV-29 | Terrain collision and walkability are verified | `VERIFIED_COMPLETE` | — | — |
| ENV-30 | Environmental storytelling props and landmark dressing are authored | `PARTIALLY_IMPLEMENTED` | 7B | P1 |
| ENV-31 | Survey map represents the real playable geography | `PARTIALLY_IMPLEMENTED` | 7B | P1 |
| ENV-32 | Local horror/dread zones are implemented | `VERIFIED_COMPLETE` | — | — |
| ENV-33 | Environment art meets the realistic, performance-balanced direction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8B | P0 |

#### Evidence and disposition

**ENV-01 — Vessa Island is 214 km², roughly 22 km N–S × 14 km E–W**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-02,ENV-03  
Evidence: `IslandLayout.cs`: `Size = 260 m`, `MaxHeight = 48 m`, heightmap 1025². This is a 260 m × 260 m southern slice, not the canon island.  
Gap: Land area and dimensions are ~0.07 km² vs 214 km².  
Acceptance: The playable island matches the canon dimensions, area and coastline.  
Test: World-scale measurement and map overlay.  

**ENV-02 — Mount Vessa rises to 780 m on the central ridge**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-01  
Evidence: Maximum terrain height is 48 m; no Mount Vessa, central ridge or 780 m elevation exists.  
Gap: The island's defining mountain is absent.  
Acceptance: Mount Vessa and the central ridge are traversable and visually dominant.  
Test: Height audit and summit capture.  

**ENV-03 — The 70.3 km² playable envelope is authored**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-01  
Evidence: The entire playable slice is 0.0676 km²; no 70.3 km² connected envelope exists.  
Gap: Playable area is three orders of magnitude short.  
Acceptance: The connected playable envelope matches the canon area and route network.  
Test: Area measurement and route traversal test.  

**ENV-04 — Seven relay masts are placed and interactable**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: TUL-11,STO-11  
Evidence: One relay mast/receiver and a relay plateau exist (`COM_RelayMast`, `PROP_Radio_Relay`); no seven-mast network or mast state.  
Gap: 1 of 7 masts.  
Acceptance: All seven masts are placed, repairable/disableable and feed the chain.  
Test: Mast inventory and state test.  

**ENV-05 — Cormorant Tower is a 96 m landmark**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-15  
Evidence: Only a map label and horror-zone name; no tower geometry, interior or 96 m height.  
Gap: Landmark absent.  
Acceptance: Cormorant Tower is a 96 m enterable landmark with the control station.  
Test: Height/asset check and interior capture.  

**ENV-06 — Wreck Coast region (6.2 km²) is authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-01,MIS-02  
Evidence: Spawn beach, wreck debris, dune shelter, fuselage/wing/tail markers and coastal resources exist in a compressed area.  
Gap: Beach and wreck set exist, but the region is a slice, not 6.2 km²; the aircraft is not three accessible sections with a flooded rear cabin.  
Acceptance: Wreck Coast matches the canon landmarks, scale and traversal.  
Test: Region walkthrough and landmark capture.  

**ENV-07 — Tideline Camp region (1.4 km²) is authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: CHR-13,CHR-18,STO-05  
Evidence: Camp station, workbench, storage crate, water tower prop and camp map exist; no village, jetty, kitchen, trade or dialogue spaces.  
Gap: A compressed camp station, not the working village.  
Acceptance: Tideline is a dense social hub with all canon landmarks and NPCs.  
Test: Region walkthrough and NPC/dialogue capture.  

**ENV-08 — Greenroof Jungle region (28 km²) is authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: WLD-01,ENV-27  
Evidence: Forest slice with 12 species and 1,666 planted instances; no 28 km² basin, ranger station, Hum Zones or canopy ridge.  
Gap: Jungle slice exists, but the region's scale and landmarks are absent.  
Acceptance: Greenroof is a 28 km² navigable jungle with its canon landmarks.  
Test: Region walkthrough and landmark capture.  

**ENV-09 — Silverfall Dam region (4.8 km²) is authored**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-20  
Evidence: No dam, spillway, reservoir, service chamber or flooded gallery exists.  
Gap: Region absent.  
Acceptance: Silverfall Dam and its interiors are playable.  
Test: Region walkthrough and dam capture.  

**ENV-10 — Meridian Annex region (3.6 km²) is authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-22  
Evidence: A `DREAD_MeridianAnnex` volume, map marker and Meridian wall/floor props exist; no annex building, lab, Vault 9 or interior.  
Gap: Placeholder zone only.  
Acceptance: The Annex is an enterable institutional complex with its canon rooms.  
Test: Interior walkthrough and capture.  

**ENV-11 — Wreck Harbor region is authored**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: ENV-21  
Evidence: No harbor, dry dock, crane, salvage yard, jetty or skiff exists.  
Gap: Region absent.  
Acceptance: Wreck Harbor is a working salvage port with its canon landmarks.  
Test: Region walkthrough and capture.  

**ENV-12 — The Hollows cave network is authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-19  
Evidence: A `DREAD_Hollows` volume and map marker exist; no cave geometry, Gallery, Listeners' chamber or acoustic system.  
Gap: Named zone only; the cave network is absent.  
Acceptance: The Hollows is a navigable cave network with the Gallery and Counterweight chamber.  
Test: Cave walkthrough and acoustics test.  

**ENV-13 — Cinder Ridge region is authored**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: ENV-01  
Evidence: No Cinder Ridge terrain, ash field, wreck line or landmark exists.  
Gap: Region absent.  
Acceptance: Cinder Ridge is a distinct volcanic region with its canon landmarks.  
Test: Region walkthrough and capture.  

**ENV-14 — Lumen Station region is authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-22,TUL-13  
Evidence: Relay plateau, Lumen Station map marker and `DREAD_LumenStation` volume exist; no station building, Operator Desk, Ledger Core room or interiors.  
Gap: Relay plateau placeholder only.  
Acceptance: Lumen Station is an enterable control station with its canon rooms.  
Test: Interior walkthrough and capture.  

**ENV-15 — Cormorant Tower region is authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-05  
Evidence: Map marker and `DREAD_CormorantTower` volume exist; no tower, plateau, control room or ascent.  
Gap: Named zone only.  
Acceptance: The Tower region is traversable and the tower is enterable.  
Test: Region walkthrough and ascent capture.  

**ENV-16 — The Throat passage is authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-12,TUL-12  
Evidence: Map region and `DREAD_Throat` volume sit at the stream/bridge crossing; no cave throat, tidal passage or Counterweight closure geometry.  
Gap: Compressed surface placeholder.  
Acceptance: The Throat is a traversable cave passage that can be sealed.  
Test: Passage walkthrough and seal test.  

**ENV-17 — Coastline, beaches and reef are authored at canon scale**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: ENV-01,ENV-25  
Evidence: Beach ring, ocean surface, shore foam and coastal props exist around the 260 m slice; no reef, currents, sea stacks or 6.2 km coast.  
Gap: Coast reads as a small island, not the canon coastline.  
Acceptance: Coastline, reef and beaches match the canon geography and hazards.  
Test: Coastal traversal and capture.  

**ENV-18 — Jungle and forest canopy are authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P1 · Dependencies: ENV-08  
Evidence: 12 species and 1,666 instances create a readable forest; canopy is low and uniform, with no 28 km² basin or vertical layering.  
Gap: Forest slice, not the canon jungle.  
Acceptance: Jungle has emergent/canopy/understory layers, trails and landmarks.  
Test: Canopy capture and density measurement.  

**ENV-19 — Caves and underground interiors are authored**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-12  
Evidence: No cave mesh, tunnel, chamber, acoustics or underground lighting exists.  
Gap: Underground layer absent.  
Acceptance: Caves are navigable, lit, acoustically distinct and mission-ready.  
Test: Cave walkthrough and acoustics test.  

**ENV-20 — Dam, reservoir and spillway are authored**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-09  
Evidence: No dam wall, reservoir, spillway, pressure puzzle or flooded service passage exists.  
Gap: Dam content absent.  
Acceptance: Dam and spillway are playable with the canon water/pressure puzzle.  
Test: Dam walkthrough and puzzle test.  

**ENV-21 — Harbor, dry dock and crane are authored**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: ENV-11  
Evidence: No harbor, dry dock, crane, salvage yard or skiff exists.  
Gap: Harbor content absent.  
Acceptance: Harbor and dry dock are playable with the canon salvage route.  
Test: Harbor walkthrough and capture.  

**ENV-22 — Interiors for Annex, Lumen and Tower are authored**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: ENV-10,ENV-14,ENV-15  
Evidence: No enterable Annex, Lumen or Tower interior exists; only exterior props and zone volumes.  
Gap: Interior content absent.  
Acceptance: All canon interiors are enterable and mission-ready.  
Test: Interior walkthrough and capture.  

**ENV-23 — Weather (wind, rain, storm, wetness) is implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `IslandWeather` drives wind, wetness, storm state and rain particles; weather globals drive foliage and exposure; PlayMode weather test passes.  

**ENV-24 — Day/night cycle is implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `IslandTimeOfDay` drives sun/moon, clock, night exposure and dread; smoke test confirms clock and weather present.  

**ENV-25 — Tides, currents and dynamic water hazards are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: ENV-17,ENV-26  
Evidence: Ocean is a surface shader/plane; no tide state, current, rip, flooding or water-level change.  
Gap: Water is visual only; no tidal simulation.  
Acceptance: Tides/currents change routes and create the canon hazards.  
Test: Tide-state test and route capture.  

**ENV-26 — Swimming, diving and water traversal are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: ENV-25  
Evidence: No swim state, dive, breath, water entry/exit or underwater traversal exists.  
Gap: Water traversal absent.  
Acceptance: Player can swim/dive with stamina, breath and cold exposure.  
Test: Water traversal PlayMode test.  

**ENV-27 — Climbing and vertical traversal are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: ENV-22  
Evidence: No climb, ledge, ladder, rope, zipline or vault system exists; controller is ground-based.  
Gap: Vertical traversal absent.  
Acceptance: Climbing/ledges/ladders support the canon routes.  
Test: Climb route PlayMode test.  

**ENV-28 — Foliage wind, wetness and player push respond to weather**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `LAST SIGNAL/Foliage` shader exposes `_LS_WindMultiplier`, `_LS_Wetness`, `_LS_PlayerPush`, `_LS_PlayerRadius`, `_LS_PlayerPosition`; validated 12/12 species.  

**ENV-29 — Terrain collision and walkability are verified**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Deterministic height field, 1025² heightmap, terrain collider, trail clearing and walkability tests (coast below sea level, camp/spawn above sea level, trail clears vegetation).  

**ENV-30 — Environmental storytelling props and landmark dressing are authored**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: ENV-06,ENV-07  
Evidence: Wreck debris, dune shelter, camp props, lintel carving, relay installation and Meridian wall fragments exist; most canon landmarks and interiors are absent.  
Gap: A small prop set supports the slice, not the full island.  
Acceptance: Every canon landmark has authored environmental storytelling.  
Test: Landmark inventory and capture.  

**ENV-31 — Survey map represents the real playable geography**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: ENV-01  
Evidence: 7 compressed regions, 37 markers, 128² fog and 320² survey texture aligned to the 260 m height field; canon has 10 regions and a 70.3 km² envelope.  
Gap: Map is internally consistent but represents a compressed slice, not the canon island.  
Acceptance: Map covers all canon regions at their true relative positions and scale.  
Test: Map-to-world coordinate audit.  

**ENV-32 — Local horror/dread zones are implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Five local URP Volumes and triggers (`DREAD_Hollows`, `DREAD_MeridianAnnex`, `DREAD_LumenStation`, `DREAD_CormorantTower`, `DREAD_Throat`) with vignette, colour, grain and chromatic aberration; 5/5 validation and PlayMode test.  

**ENV-33 — Environment art meets the realistic, performance-balanced direction**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P0 · Dependencies: ENV-01,ENV-18,VIS-08  
Evidence: Overview and gameplay renders show a small, low-poly island with flat lighting, simple water and uniform foliage; terrain max 48 m; textures mostly 1K/2K.  
Gap: The environment reads as a stylised blockout, not the realistic island the Bible directs.  
Acceptance: The island reads as a believable southern-ocean volcano with realistic terrain, water, foliage and light.  
Test: Art review, before/after captures and performance check.  


### 5.8 Survival and gameplay

**30 requirements.** Verified 8; partial 12; missing 10; visual upgrade 0; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| SUR-01 | Health, damage and injury model is implemented | `VERIFIED_COMPLETE` | — | — |
| SUR-02 | Hydration and calories are simulated | `VERIFIED_COMPLETE` | — | — |
| SUR-03 | Warmth, wetness and cold exposure are simulated | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| SUR-04 | Stamina, rest, sleep and exhaustion are simulated | `VERIFIED_COMPLETE` | — | — |
| SUR-05 | Bleeding, infection, fracture and illness have treatment loops | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| SUR-06 | Death and recovery follow the canon failure rule | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| SUR-07 | Shelters, rest and safe-camp function are implemented | `VERIFIED_COMPLETE` | — | — |
| SUR-08 | Fire lighting, fuel and heat are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| SUR-09 | Cooking and food preparation are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| SUR-10 | Water collection, boiling and purification are implemented | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| SUR-11 | Foraging and plant identification are implemented | `PARTIALLY_IMPLEMENTED` | 7C | P2 |
| SUR-12 | Fishing is implemented | `NOT_IMPLEMENTED` | 7C | P2 |
| SUR-13 | Trapping and snaring are implemented | `NOT_IMPLEMENTED` | 7C | P2 |
| SUR-14 | Butchering and carcass harvest are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| SUR-15 | Food spoilage and storage preservation are implemented | `PARTIALLY_IMPLEMENTED` | 7C | P2 |
| SUR-16 | Pain, painkiller use and dependence are implemented | `PARTIALLY_IMPLEMENTED` | 7C | P2 |
| SUR-17 | Inventory weight, load tiers and carrying capacity are implemented | `VERIFIED_COMPLETE` | — | — |
| SUR-18 | Crafting and recipe progression are implemented | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| SUR-19 | Resource gathering and node depletion are implemented | `VERIFIED_COMPLETE` | — | — |
| SUR-20 | Storage containers and base stockpile are implemented | `VERIFIED_COMPLETE` | — | — |
| SUR-21 | Environmental hazards and status effects are implemented | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| SUR-22 | Readable status feedback and survival HUD are implemented | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| SUR-23 | Difficulty modes and survival tuning are implemented | `NOT_IMPLEMENTED` | 9 | P1 |
| SUR-24 | Trade, barter and a working economy are implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| SUR-25 | Camp upgrades and shelter improvement are implemented | `NOT_IMPLEMENTED` | 7C | P2 |
| SUR-26 | Fast travel and route shortcuts are implemented | `NOT_IMPLEMENTED` | 7C | P2 |
| SUR-27 | Survival state survives save/load | `VERIFIED_COMPLETE` | — | — |
| SUR-28 | New-game and onboarding flow teaches survival systems | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| SUR-29 | Noise, light and scent affect stealth and wildlife | `NOT_IMPLEMENTED` | 7C | P1 |
| SUR-30 | Consumable and medical item set matches canon | `PARTIALLY_IMPLEMENTED` | 7A | P2 |

#### Evidence and disposition

**SUR-01 — Health, damage and injury model is implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `PlayerSurvival.cs` tracks health, pain, bleeding, infection, fracture, illness and exhaustion; `ApplyDamage` and hazard volumes feed it; EditMode/PlayMode survival tests pass.  

**SUR-02 — Hydration and calories are simulated**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `PlayerSurvival` drains hydration and calories, applies starvation damage and restores them through water/food items; save v2 captures both values.  

**SUR-03 — Warmth, wetness and cold exposure are simulated**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: EQP-01  
Evidence: Warmth drains with night/wetness and restores in shelter; `IslandWeather` supplies wetness. No clothing warmth values, no biome temperature, no heat illness.  
Gap: Clothing warmth, biome temperature and heat illness are absent.  
Acceptance: Warmth, wetness, clothing and biome exposure form a readable, testable system.  
Test: Cold/wet/hot exposure PlayMode test and HUD capture.  

**SUR-04 — Stamina, rest, sleep and exhaustion are simulated**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Stamina drains on sprint, regenerates, blocks sprint at exhaustion; `RestAtShelter` advances the clock and restores rest/health/stamina; PlayMode tests pass.  

**SUR-05 — Bleeding, infection, fracture and illness have treatment loops**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: SUR-01  
Evidence: Bandage, antiseptic, antibiotics, splint and painkillers exist; infection/fracture/illness states persist. No wound-cleaning interaction, doctor NPC or lasting consequence beyond stats.  
Gap: No wound-cleaning interaction, doctor NPC or lasting consequence.  
Acceptance: Every injury state has a treatment path and a consequence if untreated.  
Test: Injury/treatment matrix test and save round-trip.  

**SUR-06 — Death and recovery follow the canon failure rule**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: SUR-01,SUR-07  
Evidence: Death returns the player to the last shelter with injuries cleared and resources kept (`PlayerSurvival.BeginDeath`). No full-game failure screen, difficulty variants or mission-failure accounting.  
Gap: No full-game failure screen, difficulty variants or mission-failure accounting.  
Acceptance: Death and recovery follow the canon rule on every route.  
Test: Death/respawn route test and capture.  

**SUR-07 — Shelters, rest and safe-camp function are implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Dune shelter, `ShelterPoint`/`ShelterZone`, rest interaction, respawn anchor and save persistence; smoke and PlayMode tests pass.  

**SUR-08 — Fire lighting, fuel and heat are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: SUR-07  
Evidence: No fire interaction, fuel, heat radius or fire audio exists; torches are inventory items without a placed fire loop.  
Gap: No fire interaction, fuel, heat radius or fire audio.  
Acceptance: Fire can be lit, fuelled, used for warmth/cooking and extinguished.  
Test: Fire lighting/fuel/heat test.  

**SUR-09 — Cooking and food preparation are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: SUR-08  
Evidence: Food items restore calories directly; no cooking station, recipe, raw/cooked state or spoilage clock.  
Gap: No cooking station, recipe, raw/cooked state or spoilage clock.  
Acceptance: Food can be cooked with readable states and outcomes.  
Test: Cooking recipe test and capture.  

**SUR-10 — Water collection, boiling and purification are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: SUR-08,SUR-19  
Evidence: Untreated water carries an illness risk and a craftable `water_filter` exists; no collection node, boiling step, container fill or purification station.  
Gap: No collection node, boiling step, container fill or purification station.  
Acceptance: Water can be collected, boiled or filtered and carried safely.  
Test: Water collection/purification test.  

**SUR-11 — Foraging and plant identification are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: SUR-19  
Evidence: Resource nodes yield fruit, roots, shellfish, cloth, timber, charcoal, sand, cordage and scrap; no identification skill, seasonal availability or poison lookalike.  
Gap: No identification skill, seasonal availability or poison lookalike.  
Acceptance: Foraging requires identification and carries a real risk.  
Test: Forage/identify test.  

**SUR-12 — Fishing is implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: SUR-10,ENV-26  
Evidence: No fishing rod, cast, catch, fish species or water fishing interaction exists.  
Gap: No fishing rod, cast, catch, fish species or water interaction.  
Acceptance: Fishing is a viable food route with gear and skill.  
Test: Fishing PlayMode test.  

**SUR-13 — Trapping and snaring are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: SUR-11  
Evidence: No trap item, placement, catch or bait system exists.  
Gap: No trap item, placement, catch or bait system.  
Acceptance: Trapping is a viable, placeable food route.  
Test: Trap placement/catch test.  

**SUR-14 — Butchering and carcass harvest are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: WLD-10  
Evidence: No wildlife death, carcass, butcher interaction or meat item exists.  
Gap: No wildlife death, carcass, butcher interaction or meat item.  
Acceptance: Killed wildlife can be butchered into food and materials.  
Test: Hunt/butcher/loot test.  

**SUR-15 — Food spoilage and storage preservation are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: SUR-09,SUR-20  
Evidence: Shellfish has a 12% illness roll and untreated water 25%; no timed spoilage, cold storage, smoking or drying.  
Gap: No timed spoilage, cold storage, smoking or drying.  
Acceptance: Food spoils over time and can be preserved.  
Test: Spoilage/preservation test.  

**SUR-16 — Pain, painkiller use and dependence are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: SUR-01  
Evidence: Pain value, painkiller relief and a `painkillerHabit` flag at six uses exist; no withdrawal, dialogue or ending consequence.  
Gap: No withdrawal, dialogue or ending consequence for painkiller dependence.  
Acceptance: Painkiller use has a visible dependence arc and consequence.  
Test: Dependence arc test.  

**SUR-17 — Inventory weight, load tiers and carrying capacity are implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: 40 kg capacity, 12 pack + 4 belt slots, load tiers, drop/transfer and save persistence (`PlayerInventory.cs`; Phase 6 validation).  

**SUR-18 — Crafting and recipe progression are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: TUL-21  
Evidence: Three recipes (bandage, splint, water filter), camp bench and field kit; no recipe discovery, tool requirements, failure chance or broader canon crafting.  
Gap: Only three recipes; no discovery, tool requirements, failure chance or canon breadth.  
Acceptance: Crafting covers the canon recipe set with discovery and station requirements.  
Test: Recipe/station test and inventory capture.  

**SUR-19 — Resource gathering and node depletion are implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: 29 resource nodes, per-node yields, deactivation and save-state restore; Phase 6 validation and PlayMode tests pass.  

**SUR-20 — Storage containers and base stockpile are implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: 12-slot `StorageContainer` with deposit/withdraw and save persistence; Phase 6 tests pass.  

**SUR-21 — Environmental hazards and status effects are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: ENV-23,ENV-25  
Evidence: Two hazard volumes plus fall/water exposure; no poison plants, heat stroke, hypothermia stages, lightning strike or gas.  
Gap: No poison plants, heat stroke, hypothermia stages, lightning or gas.  
Acceptance: All canon environmental hazards have readable states and counterplay.  
Test: Hazard matrix test.  

**SUR-22 — Readable status feedback and survival HUD are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: UAC-04  
Evidence: `Phase6UI` shows status messages and survival values; no full HUD with condition icons, trend warnings or colour-independent states.  
Gap: No condition icons, trend warnings or colour-independent states.  
Acceptance: Survival state is readable at a glance and accessible.  
Test: HUD condition test and capture.  

**SUR-23 — Difficulty modes and survival tuning are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: UAC-03  
Evidence: No difficulty screen, combat/survival/puzzle separation or custom sliders.  
Gap: No difficulty screen or combat/survival/puzzle separation.  
Acceptance: Difficulty axes are independent and persist.  
Test: Difficulty effect test.  

**SUR-24 — Trade, barter and a working economy are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: STO-10,SUR-20  
Evidence: No currency, trader, price, trade UI or faction economy exists.  
Gap: No currency, trader, price, trade UI or faction economy.  
Acceptance: Trade and barter work with faction trust and persistent prices.  
Test: Trade transaction test.  

**SUR-25 — Camp upgrades and shelter improvement are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: SUR-07  
Evidence: Shelter roof repair is an M3 summary only; no upgrade state or built improvement.  
Gap: No upgrade state or built shelter improvement.  
Acceptance: Shelter can be repaired and upgraded with persistent benefits.  
Test: Shelter upgrade test.  

**SUR-26 — Fast travel and route shortcuts are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: ENV-31  
Evidence: No fast-travel node, route unlock or shortcut gate exists.  
Gap: No fast-travel node, route unlock or shortcut gate.  
Acceptance: Unlocked routes shorten travel without breaking pacing.  
Test: Route unlock/travel test.  

**SUR-27 — Survival state survives save/load**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Version-2 save stores health, hydration, calories, warmth, rest, stamina, pain, bleeding, infection, fracture, illness, painkiller uses and respawn point; save round-trip tests pass.  

**SUR-28 — New-game and onboarding flow teaches survival systems**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: UAC-29  
Evidence: Five intro cards and M1 objective prompts teach movement, wound treatment and shelter; no interactive tutorial for crafting, inventory weight or weather.  
Gap: No interactive tutorial for crafting, weight or weather.  
Acceptance: All core survival verbs are taught contextually.  
Test: New-player tutorial test.  

**SUR-29 — Noise, light and scent affect stealth and wildlife**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: ENM-07,WLD-11  
Evidence: No noise emission, light visibility or scent model exists; wildlife flee triggers are proximity-based.  
Gap: No noise, light or scent model; wildlife flee is proximity-based.  
Acceptance: Noise/light/scent affect stealth and wildlife legibly.  
Test: Noise propagation test.  

**SUR-30 — Consumable and medical item set matches canon**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: SUR-05  
Evidence: Bandage, antiseptic, painkillers, splint, antibiotics, space blanket, flare, water, food and filter exist; no Lantern Pages, full medkit tiers or canon-specific medicines.  
Gap: No Lantern Pages, full medkit tiers or canon-specific medicines.  
Acceptance: The consumable/medical set matches the canon item list.  
Test: Item inventory audit.  


### 5.9 Tools, props and equipment items

**26 requirements.** Verified 2; partial 10; missing 14; visual upgrade 0; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| TUL-01 | Multitool exists with pry/cut/screw functions and a first-person model | `PARTIALLY_IMPLEMENTED` | 7A | P1 |
| TUL-02 | Tidewatch exists as a map/scan/decode device | `PARTIALLY_IMPLEMENTED` | 7A | P0 |
| TUL-03 | Field Cutter exists with brush/Hum Zone cutting | `NOT_IMPLEMENTED` | 7A | P1 |
| TUL-04 | Lantern exists as a fuelled light source | `NOT_IMPLEMENTED` | 7A | P2 |
| TUL-05 | Tuning fork exists for resonance puzzles | `NOT_IMPLEMENTED` | 7A | P1 |
| TUL-06 | Splice kit exists for cable repair | `PARTIALLY_IMPLEMENTED` | 7A | P1 |
| TUL-07 | Components A–D exist as unique quest objects | `NOT_IMPLEMENTED` | 7B | P0 |
| TUL-08 | Six energy cells exist and can be transported | `NOT_IMPLEMENTED` | 7B | P0 |
| TUL-09 | Frame console and demand/charge/forecast interface exist | `NOT_IMPLEMENTED` | 7B | P0 |
| TUL-10 | Counterweight exists as a unique physical object | `NOT_IMPLEMENTED` | 7B | P0 |
| TUL-11 | Ledger Core exists as the central evidence object | `NOT_IMPLEMENTED` | 7B | P0 |
| TUL-12 | Radio equipment, relay tuning and burst decode are implemented | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| TUL-13 | Official wooden crate is used in gameplay | `PARTIALLY_IMPLEMENTED` | 7A | P0 |
| TUL-14 | Official power cable is used in gameplay | `PARTIALLY_IMPLEMENTED` | 7A | P0 |
| TUL-15 | Official bridge is used in gameplay | `PARTIALLY_IMPLEMENTED` | 7A | P0 |
| TUL-16 | Player weapons (knife, rifle) exist with damage and ammo | `NOT_IMPLEMENTED` | 7C | P0 |
| TUL-17 | Every tool and weapon has a first-person model | `NOT_IMPLEMENTED` | 7C | P0 |
| TUL-18 | Tools have visible condition/durability states | `NOT_IMPLEMENTED` | 7C | P1 |
| TUL-19 | Tools consume battery or fuel | `NOT_IMPLEMENTED` | 7C | P1 |
| TUL-20 | Quest items can be picked up, inspected and journal-linked | `VERIFIED_COMPLETE` | — | — |
| TUL-21 | Crafting stations are placed and usable | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| TUL-22 | Storage containers are placed and usable | `VERIFIED_COMPLETE` | — | — |
| TUL-23 | Official Military Radio is integrated as the hero radio | `NOT_IMPLEMENTED` | OWNER | P0 |
| TUL-24 | Props meet tier triangle/texture budgets and have collision proxies | `PARTIALLY_IMPLEMENTED` | 8A | P1 |
| TUL-25 | Hero props have first-person and third-person versions where needed | `NOT_IMPLEMENTED` | 8A | P2 |
| TUL-26 | Canon prop counts and placements are met | `PARTIALLY_IMPLEMENTED` | 7A | P2 |

#### Evidence and disposition

**TUL-01 — Multitool exists with pry/cut/screw functions and a first-person model**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: TUL-20  
Evidence: A `multitool` quest item is recoverable in M1; no first-person model, condition state or pry/cut/screw interaction.  
Gap: No first-person model, condition state or pry/cut/screw interaction.  
Acceptance: Multitool performs its canon functions with a visible model.  
Test: Tool interaction test and capture.  

**TUL-02 — Tidewatch exists as a map/scan/decode device**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: UAC-05  
Evidence: `tidewatch` is an M2 quest item and the map UI is separate; no device model, scan, decode, battery or pouch interaction.  
Gap: No device model, scan, decode, battery or pouch interaction.  
Acceptance: Tidewatch performs map, scan and decode as a physical device.  
Test: Device interaction test.  

**TUL-03 — Field Cutter exists with brush/Hum Zone cutting**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: MIS-07  
Evidence: No Field Cutter item, mesh, fuel, blade or brush-clearing interaction exists.  
Gap: No Field Cutter item, mesh, fuel, blade or brush-clearing interaction.  
Acceptance: Cutter clears Hum Zones and consumes fuel.  
Test: Cutter/fuel/Hum Zone test.  

**TUL-04 — Lantern exists as a fuelled light source**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: EQP-06  
Evidence: No lantern item, placed light, fuel or refill behaviour exists; the emergency flare is a separate one-shot light.  
Gap: No lantern item, placed light, fuel or refill behaviour.  
Acceptance: Lantern provides fuelled light with a readable fuel state.  
Test: Lantern/fuel test.  

**TUL-05 — Tuning fork exists for resonance puzzles**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: UAC-11  
Evidence: No tuning fork item, resonance target, audio cue or frame interaction exists.  
Gap: No tuning fork item, resonance target, audio cue or frame interaction.  
Acceptance: Tuning fork drives the canon resonance puzzles.  
Test: Resonance puzzle test.  

**TUL-06 — Splice kit exists for cable repair**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: TUL-14  
Evidence: A `Splice cable` prompt and cable repair interaction exist in the Phase 3 verification scene; no splice-kit consumable, repair condition or gameplay relay use.  
Gap: No splice-kit consumable, repair condition or gameplay relay use.  
Acceptance: Splice kit repairs cables with a consumable and condition cost.  
Test: Cable repair test.  

**TUL-07 — Components A–D exist as unique quest objects**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-09,MIS-13,MIS-18  
Evidence: No Component A–D item, mesh, placement or frame-console use exists.  
Gap: No Component A–D item, mesh, placement or frame-console use.  
Acceptance: All four components exist, can be carried and install in sequence.  
Test: Component custody/install test.  

**TUL-08 — Six energy cells exist and can be transported**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-25,MIS-30  
Evidence: No cell item, charge state, transport or installation exists.  
Gap: No cell item, charge state, transport or installation.  
Acceptance: Six cells can be transported, charged and installed.  
Test: Cell logistics test.  

**TUL-09 — Frame console and demand/charge/forecast interface exist**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-29  
Evidence: No frame console object, frame-engineering state or readable demand/charge/forecast display exists.  
Gap: No frame console object or frame-engineering state.  
Acceptance: Frame console reads demand/charge/forecast and accepts commands.  
Test: Frame console test.  

**TUL-10 — Counterweight exists as a unique physical object**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-31  
Evidence: No Counterweight mesh, carry state, installation or Throat-seal interaction exists.  
Gap: No Counterweight mesh, carry state, installation or Throat-seal interaction.  
Acceptance: Counterweight can be moved and installed at the Throat.  
Test: Counterweight carry/install test.  

**TUL-11 — Ledger Core exists as the central evidence object**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-28  
Evidence: No Ledger Core mesh, data state, Vault 9 placement or ending use exists.  
Gap: No Ledger Core mesh, data state, Vault 9 placement or ending use.  
Acceptance: Ledger Core can be recovered, read and used in the endings.  
Test: Ledger route test.  

**TUL-12 — Radio equipment, relay tuning and burst decode are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: UAC-10  
Evidence: Radio relay set dressing, a receiver prompt and a Phase 3 cable splice exist; no tuning, frequency, burst-decode or PSN contact loop.  
Gap: No tuning, frequency, burst-decode or PSN contact loop.  
Acceptance: Radio tuning and burst decode work as canon.  
Test: Radio decode test.  

**TUL-13 — Official wooden crate is used in gameplay**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: GOV-08  
Evidence: Hardened `PRP_Crate_Wooden_A` prefab and `Search crate` interaction exist only in `AssetVerification.unity`; no playable-scene placement.  
Gap: Prefab is not placed in a playable scene; only AssetVerification uses it.  
Acceptance: Crate is placed, searchable and save-aware in a playable scene.  
Test: Scene GUID check and search test.  

**TUL-14 — Official power cable is used in gameplay**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: GOV-08  
Evidence: Hardened `PRP_Cable_Power_A` prefab and `Splice cable` interaction exist only in `AssetVerification.unity`; no playable-scene placement.  
Gap: Prefab is not placed in a playable scene; only AssetVerification uses it.  
Acceptance: Cable is placed, spliced and save-aware in a playable scene.  
Test: Scene GUID check and splice test.  

**TUL-15 — Official bridge is used in gameplay**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: GOV-08  
Evidence: Hardened `STR_Bridge_Kakoyto_A` prefab exists only in `AssetVerification.unity`; no playable-scene placement or traversal test.  
Gap: Prefab is not placed in a playable scene; only AssetVerification uses it.  
Acceptance: Bridge is placed, traversable and weight-tested in a playable scene.  
Test: Traversal test and capture.  

**TUL-16 — Player weapons (knife, rifle) exist with damage and ammo**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: ENM-06  
Evidence: No weapon model, weapon data, ammo, damage or attack input exists.  
Gap: No weapon model, data, ammo, damage or attack input.  
Acceptance: Player knife and rifle work with damage, ammo and audio.  
Test: Weapon combat test.  

**TUL-17 — Every tool and weapon has a first-person model**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: TUL-01  
Evidence: The project is third-person only; no first-person arms, tool or weapon rig exists.  
Gap: Third-person only; no first-person arms, tool or weapon rig.  
Acceptance: Every tool/weapon has a first-person model and animation.  
Test: First-person model inventory and capture.  

**TUL-18 — Tools have visible condition/durability states**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: TUL-01  
Evidence: No durability value, wear stage or material swap exists for any tool.  
Gap: No durability, wear stage or material swap.  
Acceptance: Tools show condition and degrade with use.  
Test: Durability test.  

**TUL-19 — Tools consume battery or fuel**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: TUL-04,TUL-18  
Evidence: Battery and torch items exist, but no device drains, refuels or fails.  
Gap: No device drain, refuel or failure.  
Acceptance: Tools consume battery/fuel and can be recharged/refuelled.  
Test: Battery/fuel test.  

**TUL-20 — Quest items can be picked up, inspected and journal-linked**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Eight authored pickups plus quest/journey items; `LoreInspectable`, journal records and save persistence; Phase 6 tests pass.  

**TUL-21 — Crafting stations are placed and usable**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: SUR-18  
Evidence: Camp bench, field crafting kit and storage exist; only three recipes and one station type.  
Gap: Only a camp bench and field kit; one station type.  
Acceptance: All canon crafting stations are placed and usable.  
Test: Station interaction test.  

**TUL-22 — Storage containers are placed and usable**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Storage crate at Tideline with 12 slots, deposit/withdraw and save state; validated.  

**TUL-23 — Official Military Radio is integrated as the hero radio**  
Status: `NOT_IMPLEMENTED` · Phase: Owner Decision and Owner-Gated Queue · Priority: P0 · Dependencies: GOV-09  
Evidence: The official radio is `PAID_NOT_ACQUIRED`; the in-project radio is a Poly Haven CC0 prototype explicitly marked non-official.  
Gap: Official radio is not acquired; the prototype is explicitly non-official.  
Acceptance: The official radio is licensed, imported and used as the hero radio.  
Test: Licence/hash check and in-scene capture.  

**TUL-24 — Props meet tier triangle/texture budgets and have collision proxies**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: VIS-11  
Evidence: Official wrappers and many props have colliders; no full tier audit, and several placeholder props are primitive shapes. Hero props are far below the 8,000–20,000 tri tier.  
Gap: No full tier audit; placeholders are primitive; hero props are below tier.  
Acceptance: Every prop meets its tier budget and has a collision proxy.  
Test: Tier/collider audit.  

**TUL-25 — Hero props have first-person and third-person versions where needed**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P2 · Dependencies: TUL-17  
Evidence: No first-person prop versions exist.  
Gap: No first-person prop versions exist.  
Acceptance: Hero props have first- and third-person versions where needed.  
Test: Prop version inventory.  

**TUL-26 — Canon prop counts and placements are met**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P2 · Dependencies: ENV-30  
Evidence: A small prop set exists (crates, barrels, cable, bridge, relay, camp, Meridian fragments); canon counts such as 120 crates, 60 barrels and 18 radio sets are not met.  
Gap: Canon counts (120 crates, 60 barrels, 18 radio sets) are not met.  
Acceptance: Canon prop counts and placements are met or formally revised.  
Test: Placement count audit.  


### 5.10 Campaign missions M1–M30 and D12

**40 requirements.** Verified 1; partial 11; missing 28; visual upgrade 0; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| MIS-01 | M1 — DEAD AIR | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| MIS-02 | M2 — THE WATCH THAT WASHED ASHORE | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| MIS-03 | M3 — A PLACE TO BREATHE | `PARTIALLY_IMPLEMENTED` | 7B | P1 |
| MIS-04 | M4 — FOOTPRINTS IN THE SALT | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| MIS-05 | M5 — THE PEOPLE OF TIDELINE | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| MIS-06 | M6 — THE FIRST RELAY | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| MIS-07 | M7 — THE CUTTER | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-08 | M8 — GREEN ROOF | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-09 | M9 — THE SILVERFALL SPILLWAY | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-10 | M10 — THE HARD PULSE | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-11 | M11 — THE FLOODED WARD | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-12 | M12 — THE FARADAY POUCH | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-13 | M13 — VAULT 9 | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-14 | M14 — THE QUIET WARDENS | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-15 | M15 — THE LISTENERS' PATH | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-16 | M16 — THE CANTOR'S TERMS | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-17 | M17 — THE WATER UNDER STONE | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-18 | M18 — THE COUPLING NICHE | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-19 | M19 — THE DRY DOCK | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-20 | M20 — THE MANIFEST | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-21 | M21 — THE SECOND STASH | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-22 | M22 — THE DINNER | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-23 | M23 — THE WITHDRAWAL | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-24 | M24 — THE ASH TRAIL | `NOT_IMPLEMENTED` | 7B | P1 |
| MIS-25 | M25 — THE RIDGE LINE | `NOT_IMPLEMENTED` | 7B | P1 |
| MIS-26 | M26 — THE REUNION | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-27 | M27 — THE MAST HEAD | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-28 | M28 — THE LEDGER | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-29 | D12 — THE QUIET WINDOW | `NOT_IMPLEMENTED` | 7B | P1 |
| MIS-30 | M29 — THE LONG NIGHT | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-31 | M30 — ONE LAST CHANCE | `NOT_IMPLEMENTED` | 7B | P0 |
| MIS-32 | Mission content is data-driven, not hard-coded | `PARTIALLY_IMPLEMENTED` | 7A | P0 |
| MIS-33 | Objective tracking and persistence work across save/load | `VERIFIED_COMPLETE` | — | — |
| MIS-34 | Chapter select, replay and mission checkpointing exist | `NOT_IMPLEMENTED` | 9 | P1 |
| MIS-35 | Mission test coverage matches the authored matrix | `PARTIALLY_IMPLEMENTED` | 10 | P0 |
| MIS-36 | Mission dependency and unlock chain is implemented | `PARTIALLY_IMPLEMENTED` | 7B | P0 |
| MIS-37 | Mission failure, recovery and retry rules are implemented | `NOT_IMPLEMENTED` | 7B | P1 |
| MIS-38 | Per-mission save points and autosave cadence are implemented | `PARTIALLY_IMPLEMENTED` | 9 | P1 |
| MIS-39 | Mission markers and objective guidance are implemented | `PARTIALLY_IMPLEMENTED` | 7C | P2 |
| MIS-40 | Mission dialogue, cinematics and scripted events are hooked | `NOT_IMPLEMENTED` | 7B | P0 |

#### Evidence and disposition

**MIS-01 — M1 — DEAD AIR**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: STO-17,CHR-12,ENV-06  
Evidence: Playable in Phase 6: reach beach, treat wound, find shelter, optional flare/multitool/safety card; objective tracking and save pass. No C01, Maren body, Noor letter, voice or canon-scale beach.  
Gap: The loop works, but the mission is a slice-sized tutorial without its cinematic, characters or narrative payload.  
Acceptance: M1 is playable start-to-finish at canon scale with C01, Maren's body, the letter seed and full audio.  
Test: M1 PlayMode route test, cinematic skip test and built-player capture.  

**MIS-02 — M2 — THE WATCH THAT WASHED ASHORE**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-01,STO-08  
Evidence: Playable objectives: return to wreck, recover Tidewatch, recover flight log, open cargo pod; optional recorder, beacon, first-aid kit. Save and objective tests pass. No Noor letter, Maren recording, cargo manifest content, body or radio drama.  
Gap: The mechanical route exists; the evidence and personal mystery are missing.  
Acceptance: M2 delivers Tidewatch, the flight log, the cargo manifest, Noor's letter and Maren's recording as canon.  
Test: M2 PlayMode route test, document/journal capture and audio playback test.  

**MIS-03 — M3 — A PLACE TO BREATHE**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: MIS-02,SUR-08,SUR-10  
Evidence: Four primary objectives are authored in `MissionService` (water, food, roof, rest), but `IsPlayable` returns false and the journal shows the mission locked. No water/food/roof content exists.  
Gap: Authored placeholders only; not playable.  
Acceptance: M3 is playable with water, food, roof repair, rest and the first morning.  
Test: M3 PlayMode route test and shelter capture.  

**MIS-04 — M4 — FOOTPRINTS IN THE SALT**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-03,ENM-01  
Evidence: Summary text only in `MissionService`; no objectives, footprints, Warden patrol or Tideline approach content. Locked.  
Gap: No playable content.  
Acceptance: M4 is playable with the footprint trail, patrol avoidance and Tideline approach.  
Test: M4 PlayMode route test and stealth capture.  

**MIS-05 — M5 — THE PEOPLE OF TIDELINE**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-04,CHR-13,ENV-07  
Evidence: Summary text only; Tideline camp station exists as a small set, but no entry gate, water collector, Nuwan, trust or village content. Locked.  
Gap: No playable social hub.  
Acceptance: M5 is playable with entry, water collector repair, Nuwan's trust and the camp hub.  
Test: M5 PlayMode route test and dialogue capture.  

**MIS-06 — M6 — THE FIRST RELAY**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-05,TUL-12,ENV-04  
Evidence: Summary text only; a relay mast/receiver placeholder and cable splice prompt exist, but no climb, antenna alignment, Warden search or M6 objective chain. Locked.  
Gap: Relay set dressing only.  
Acceptance: M6 is playable with the climb, splice, alignment, first burst and Warden search.  
Test: M6 PlayMode route test and relay capture.  

**MIS-07 — M7 — THE CUTTER**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-06,TUL-03,WLD-01  
Evidence: No ranger station, cutter, battery, seized blade, Hum Zone, shortcut or Pell note exists; no M7 definition in `MissionService`.  
Gap: Mission absent.  
Acceptance: M7 is playable with cutter repair, three Hum Zones, shortcut and Quiet Limit unlock.  
Test: T-M07-01..04 plus PlayMode route test.  

**MIS-08 — M8 — GREEN ROOF**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-07,TUL-15,ENV-18  
Evidence: No basin crossing, bridge build, medicinal plant nodes, listening post or Pell recording exists; forest slice only.  
Gap: Mission absent.  
Acceptance: M8 is playable with basin traversal, bridge, plants, listening post and rim climb.  
Test: T-M08-01..04 plus PlayMode route test.  

**MIS-09 — M9 — THE SILVERFALL SPILLWAY**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-08,ENV-20,TUL-07,ENM-01  
Evidence: No dam, spillway, pressure puzzle, Component A or Warden fireteam exists.  
Gap: Mission absent.  
Acceptance: M9 is playable with drain, gate, Component A, installation and Wardens.  
Test: T-M09-01..04 plus PlayMode route test.  

**MIS-10 — M10 — THE HARD PULSE**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-09,STO-09  
Evidence: No annex, timing chart, cabinet, pulse clock, schedule or flight records exists; no Hard Pulse event.  
Gap: Mission absent.  
Acceptance: M10 is playable with the pulse set piece, schedule copy and flight records.  
Test: T-M10-01..04 plus pulse capture.  

**MIS-11 — M11 — THE FLOODED WARD**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-10,ENV-22,ENV-26  
Evidence: No flooded ward, emergency lighting, medicine cabinets, patient archive or transfer log exists.  
Gap: Mission absent.  
Acceptance: M11 is playable with flooding, lighting, medicine, archive and transfer log.  
Test: T-M11-01..04 plus PlayMode route test.  

**MIS-12 — M12 — THE FARADAY POUCH**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-11,EQP-07  
Evidence: No lab, shielded cabinet, pulse source, pouch test or lockdown escape exists; no Faraday pouch item.  
Gap: Mission absent.  
Acceptance: M12 is playable with the pouch acquisition, controlled pulse test and lockdown escape.  
Test: T-M12-01..04 plus pouch condition test.  

**MIS-13 — M13 — VAULT 9**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-12,TUL-07,CHR-14,ENV-22  
Evidence: No perimeter, power house, vault, Component B, Isha, skiff team or sea-cave exit exists.  
Gap: Mission absent.  
Acceptance: M13 is playable with infiltration, vault power, Component B and Isha's handover.  
Test: T-M13-01..04 plus custody test.  

**MIS-14 — M14 — THE QUIET WARDENS**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-13,ENM-01,TUL-15  
Evidence: No convoy, truck, route order, dog, patrol or Vask radio voice exists; no vehicle interaction.  
Gap: Mission absent.  
Acceptance: M14 is playable with convoy infiltration, order copy/steal, sabotage and escape.  
Test: T-M14-01..04 plus no-kill route test.  

**MIS-15 — M15 — THE LISTENERS' PATH**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-14,ENV-19,TUL-05  
Evidence: No cave mouth, Tide Keeper markers, resonant pockets, Choir challenge or tuning-fork answer exists.  
Gap: Mission absent.  
Acceptance: M15 is playable with the marker trail, sound puzzles and Choir challenge.  
Test: T-M15-01..04 plus acoustic capture.  

**MIS-16 — M16 — THE CANTOR'S TERMS**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-15,CHR-15,STO-10  
Evidence: No settlement, listening chamber, Cantor, stolen page or Counterweight reveal exists.  
Gap: Mission absent.  
Acceptance: M16 is playable with the Cantor's terms, marker repair, page and Counterweight flag.  
Test: T-M16-01..04 plus dialogue branch test.  

**MIS-17 — M17 — THE WATER UNDER STONE**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-16,ENV-19,TUL-15  
Evidence: No lower passage, collapsed span, rising water, Gallery Page or Rusk instrument exists.  
Gap: Mission absent.  
Acceptance: M17 is playable with span crossing, Page recovery and flood escape.  
Test: T-M17-01..04 plus flood hazard test.  

**MIS-18 — M18 — THE COUPLING NICHE**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-17,TUL-05  
Evidence: No niche, acoustic alignment puzzle, three pins, Lantern Page C or speaker exists.  
Gap: Mission absent.  
Acceptance: M18 is playable with the alignment puzzle, Component C custody and Lantern Page.  
Test: T-M18-01..04 plus alignment test.  

**MIS-19 — M19 — THE DRY DOCK**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-18,ENV-11,CHR-11  
Evidence: No harbor, dry dock, cell racks, Kestrel office, chandlery, drain or skiff exists.  
Gap: Mission absent.  
Acceptance: M19 is playable with the harbor route, Kestrel dialogue, cell recovery and faction fork.  
Test: T-M19-01..04 plus trust test.  

**MIS-20 — M20 — THE MANIFEST**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-19,TUL-11  
Evidence: No Harbor Office, manifest lockbox, customs desk, roof route or cart road exists.  
Gap: Mission absent.  
Acceptance: M20 is playable with the manifest heist, roof/drain routes and evidence.  
Test: T-M20-01..04 plus stealth route test.  

**MIS-21 — M21 — THE SECOND STASH**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-20,CHR-18,CHR-14  
Evidence: No cave-warehouse, shielded bays, drainage channel, supply crates or Miri/Isha argument exists.  
Gap: Mission absent.  
Acceptance: M21 is playable with stash custody, storage, dialogue and crafting.  
Test: T-M21-01..04 plus custody test.  

**MIS-22 — M22 — THE DINNER**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-21,CHR-09,STO-07  
Evidence: No safehouse table, kitchen, Warden escort, Ostrander field set or social puzzle exists.  
Gap: Mission absent.  
Acceptance: M22 is playable with the dinner, social puzzle, Operator Key and trust consequences.  
Test: T-M22-01..04 plus dialogue/social test.  

**MIS-23 — M23 — THE WITHDRAWAL**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-22,ENM-01,ENV-07  
Evidence: No stash road, Warden sweep, cart, skiff option or ambush positions exist.  
Gap: Mission absent.  
Acceptance: M23 is playable with the withdrawal, custody choices and Warden sweep.  
Test: T-M23-01..04 plus route test.  

**MIS-24 — M24 — THE ASH TRAIL**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: MIS-23,ENV-13,ENV-27  
Evidence: No Cinder Ridge, exposed ridge climb, survey cache, Ash Trail hut or wind VFX exists.  
Gap: Mission absent.  
Acceptance: M24 is playable with the ridge climb, Component D and wind/patrol pressure.  
Test: T-M24-01..04 plus climb/carry test.  

**MIS-25 — M25 — THE RIDGE LINE**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: MIS-24,ENV-13,TUL-08  
Evidence: No ridge road, Switchyard, breaker routes, cell carts or Tower road exists.  
Gap: Mission absent.  
Acceptance: M25 is playable with cell logistics, breaker routing and faction support.  
Test: T-M25-01..04 plus logistics test.  

**MIS-26 — M26 — THE REUNION**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-25,CHR-08,ENV-22  
Evidence: No funicular, dormitory, Resonance Lab, transmitter hall, coupling vault, bank room or Noor scene exists.  
Gap: Mission absent.  
Acceptance: M26 is playable with the Noor reunion, diagnostic loop and component integration.  
Test: T-M26-01..04 plus dialogue/installation test.  

**MIS-27 — M27 — THE MAST HEAD**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-26,ENV-05,ENV-27  
Evidence: No tower exterior, ladders, service platforms, mast head, wind zones or D socket exists.  
Gap: Mission absent.  
Acceptance: M27 is playable with the tower climb, D installation and seven feed indicators.  
Test: T-M27-01..04 plus climb/weather test.  

**MIS-28 — M28 — THE LEDGER**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-27,TUL-11,STO-09  
Evidence: No vault door, three partitions, Operations console, Wreck Accounting terminal or Retune Model exists.  
Gap: Mission absent.  
Acceptance: M28 is playable with the Ledger partitions, evidence choices and custody decision.  
Test: T-M28-01..04 plus evidence/decision test.  

**MIS-29 — D12 — THE QUIET WINDOW**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: MIS-28,TUL-09  
Evidence: No D12 definition, tuning room, seven feeds, bank meter, breaker, frame console or commitment board exists.  
Gap: Optional interlude absent.  
Acceptance: D12 is playable as a 12-minute commitment interlude between M28 and M29.  
Test: D12 PlayMode test and 12-minute timing capture.  

**MIS-30 — M29 — THE LONG NIGHT**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-28,ENM-06,ENM-08,TUL-08  
Evidence: No charger room, ridge defences, three defensive lines, thermal vents or assault exists.  
Gap: Mission absent.  
Acceptance: M29 is playable with the 28-minute defence, energy management and ally command.  
Test: T-M29-01..04 plus defence performance test.  

**MIS-31 — M30 — ONE LAST CHANCE**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-30,STO-04,TUL-10,TUL-11  
Evidence: No Throat Shaft, Gallery, Counterweight chamber, Lumen Core, operator desk, frame console or receipt printer exists.  
Gap: Mission absent.  
Acceptance: M30 is playable across all three parts and resolves into one of the four endings.  
Test: T-M30-01..04 plus full ending-route tests.  

**MIS-32 — Mission content is data-driven, not hard-coded**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: TEC-01  
Evidence: M1–M6 are built in `MissionService.BuildDefinitions()` C# code; only objectives are serialisable. No `Data/Missions` assets, dialogue assets or encounter data exist.  
Gap: Violates Production Bible §L.0 data-over-code principle; 25 missions have no definition at all.  
Acceptance: Missions, objectives, triggers, dialogue and rewards are data assets editable without code.  
Test: Data-asset schema validation and a mission authored without a code change.  

**MIS-33 — Objective tracking and persistence work across save/load**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `MissionSnapshot` stores active mission, completed/unlocked missions and completed objectives; save v2 round-trip and M1/M2 PlayMode tests pass.  

**MIS-34 — Chapter select, replay and mission checkpointing exist**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: MIS-33  
Evidence: No chapter select, replay, checkpoint menu or per-mission save point exists; only a single autosave slot.  
Gap: Cannot replay or recover a mission without a full save.  
Acceptance: Completed missions are replayable and checkpointed without corrupting campaign state.  
Test: Chapter-select test and checkpoint restore test.  

**MIS-35 — Mission test coverage matches the authored matrix**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 10 — Final Verification and Release · Priority: P0 · Dependencies: MIS-01  
Evidence: M1/M2 have PlayMode route coverage within 29/29 Phase 6 tests; the matrix's T-M07-01..T-M30-04 cases do not exist.  
Gap: Only 2 of 31 missions have any test.  
Acceptance: Every mission has its authored positive, failure and recovery tests.  
Test: Per-mission test report with traceability to the matrix.  

**MIS-36 — Mission dependency and unlock chain is implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-32  
Evidence: M1 completion unlocks M2; M3–M6 are permanently locked and no later dependency exists.  
Gap: The 30-mission chain and D12 gate are absent.  
Acceptance: Every mission unlocks only from its canon dependencies and the full chain is traversable.  
Test: Dependency graph test and full campaign route test.  

**MIS-37 — Mission failure, recovery and retry rules are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: MIS-32  
Evidence: No mission failure state, retry prompt, soft-fail or recovery branch exists; player death reloads the last save.  
Gap: Failure/recovery columns of the mission matrix are unimplemented.  
Acceptance: Each mission implements its authored failure and recovery rule without a dead end.  
Test: Failure-path tests for every mission.  

**MIS-38 — Per-mission save points and autosave cadence are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: MIS-33  
Evidence: A single version-2 autosave and manual save exist; save points are not tied to the mission matrix.  
Gap: No per-mission save points, chapter slots or quicksave.  
Acceptance: Save points exist at the matrix's authored beats and restore mission state exactly.  
Test: Save-point capture and restore test.  

**MIS-39 — Mission markers and objective guidance are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: MIS-33  
Evidence: 37 map marker records and `CurrentObjectiveMarker` drive a marker; M1/M2 route markers work. No dynamic path, distance or off-screen indicator.  
Gap: Guidance is minimal and not canon-complete.  
Acceptance: Objectives have readable markers, distance and off-screen direction without breaking immersion.  
Test: Marker/guidance PlayMode test.  

**MIS-40 — Mission dialogue, cinematics and scripted events are hooked**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: MIS-32,UAC-25  
Evidence: Missions have no dialogue, cinematic, scripted sequence, radio call or event scheduler; only notifications and objective text.  
Gap: Narrative presentation layer absent.  
Acceptance: Every mission triggers its authored dialogue, cinematics and scripted events.  
Test: Event-trace test and capture review.  


### 5.11 UI, audio and cinematics

**31 requirements.** Verified 3; partial 14; missing 12; visual upgrade 2; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| UAC-01 | Boot sequence and main menu are implemented | `PARTIALLY_IMPLEMENTED` | 9 | P1 |
| UAC-02 | Main menu layout, continue and new-game flow match §I.2 | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| UAC-03 | Difficulty and new-game options screen is implemented | `NOT_IMPLEMENTED` | 7C | P1 |
| UAC-04 | Gameplay HUD shows objective, region, compass, vitals and prompts | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| UAC-05 | Tidewatch interface provides map, scan, decode and tabs | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| UAC-06 | Inventory UI supports pack, belt, use, drop and storage | `VERIFIED_COMPLETE` | — | — |
| UAC-07 | Map UI represents regions, markers, fog and waypoints | `PARTIALLY_IMPLEMENTED` | 7B | P1 |
| UAC-08 | Objectives and journal UI are implemented | `PARTIALLY_IMPLEMENTED` | 7B | P1 |
| UAC-09 | Interaction prompts are implemented | `VERIFIED_COMPLETE` | — | — |
| UAC-10 | Radio interface, tuning and burst decode are implemented | `NOT_IMPLEMENTED` | 7B | P0 |
| UAC-11 | Dialogue interface with choices, speaker names and subtitles is implemented | `NOT_IMPLEMENTED` | 7A | P0 |
| UAC-12 | Frame console UI shows demand, charge and forecast | `NOT_IMPLEMENTED` | 7B | P0 |
| UAC-13 | Pause and save UI are implemented | `PARTIALLY_IMPLEMENTED` | 9 | P1 |
| UAC-14 | Settings screen exposes display, audio, controls and accessibility options | `PARTIALLY_IMPLEMENTED` | 9 | P0 |
| UAC-15 | UI states, feedback and error handling are implemented | `PARTIALLY_IMPLEMENTED` | 7C | P2 |
| UAC-16 | UI acceptance summary §I.17 is met | `PARTIALLY_IMPLEMENTED` | 9 | P0 |
| UAC-17 | Audio mixer with master/music/SFX/voice/UI buses is implemented | `NOT_IMPLEMENTED` | 9 | P0 |
| UAC-18 | Ambience and weather audio are implemented | `VERIFIED_COMPLETE` | — | — |
| UAC-19 | Music score and adaptive music are implemented | `NOT_IMPLEMENTED` | 8C | P1 |
| UAC-20 | Gameplay SFX coverage is implemented | `PARTIALLY_IMPLEMENTED` | 8C | P0 |
| UAC-21 | Voice acting and dialogue audio are implemented | `NOT_IMPLEMENTED` | 7B | P0 |
| UAC-22 | Spatial audio, occlusion and reverb zones are implemented | `PARTIALLY_IMPLEMENTED` | 8C | P1 |
| UAC-23 | Audio acceptance tests T-ACC-01..09 pass | `NOT_IMPLEMENTED` | 9 | P0 |
| UAC-24 | C01 The Fall cinematic is implemented | `NOT_IMPLEMENTED` | 7B | P0 |
| UAC-25 | Intro sequence delivers the premise without contradicting canon | `PARTIALLY_IMPLEMENTED` | 7B | P1 |
| UAC-26 | Cinematics C02–C18 are implemented | `NOT_IMPLEMENTED` | 7B | P0 |
| UAC-27 | Cinematic playback, skip, pause and subtitle system is implemented | `NOT_IMPLEMENTED` | 7B | P0 |
| UAC-28 | Credits, ending titles and post-credits presentation are implemented | `NOT_IMPLEMENTED` | 7B | P1 |
| UAC-29 | Tutorial and control prompts teach every core verb | `PARTIALLY_IMPLEMENTED` | 7C | P1 |
| UAC-30 | UI visual art meets the authored direction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8C | P1 |
| UAC-31 | Cinematic visual language meets the authored direction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8C | P1 |

#### Evidence and disposition

**UAC-01 — Boot sequence and main menu are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: UAC-02  
Evidence: `MainMenu.unity` and `MainMenuController` provide New Game, Continue, Settings and Quit. The menu header still reads `PHASE 5 · LIVING ISLAND` while loading `Island_Phase6`, so the build identity is wrong.  
Gap: Menu functions, but the phase label is stale and there is no canon C01 hand-off.  
Acceptance: Boot and menu present the correct build identity and flow into the canon opening.  
Test: Menu smoke test and screenshot review.  

**UAC-02 — Main menu layout, continue and new-game flow match §I.2**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: TEC-04  
Evidence: New Game, Continue and Settings work; no slot selection, no build/version stamp, no accessibility entry point, no credits.  
Gap: Core buttons exist; the authored layout and states are incomplete.  
Acceptance: Menu matches the §I.2 layout, states, focus order and version stamp.  
Test: UI acceptance test and capture.  

**UAC-03 — Difficulty and new-game options screen is implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: SUR-23  
Evidence: No difficulty screen, combat/survival/puzzle separation or custom settings exist.  
Gap: Difficulty layer absent.  
Acceptance: Difficulty is selectable and independently affects combat, survival and puzzle hints.  
Test: Difficulty UI test and gameplay effect test.  

**UAC-04 — Gameplay HUD shows objective, region, compass, vitals and prompts**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: UAC-21,ACC-03  
Evidence: `Phase6UI.BuildHud` creates objective, region, compass, six vitals, toast and prompt areas; values update at runtime. No condition icons, trend warnings, directional audio ring or colour-independent encoding.  
Gap: HUD exists but is a functional prototype, not the §I.4 acceptance layout.  
Acceptance: HUD meets §I.4 with readable vitals, conditions, compass and prompts at 1280×720.  
Test: HUD acceptance test and 720p capture.  

**UAC-05 — Tidewatch interface provides map, scan, decode and tabs**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: TUL-02,UAC-07  
Evidence: The map tab is labelled `TIDEWATCH SURVEY` and supports pan, filters, waypoints and objective tracking; no scan, decode, signal, battery or device frame.  
Gap: Only the map surface exists.  
Acceptance: Tidewatch has the canon tabs, scan/decode states and battery/pouch feedback.  
Test: Tidewatch interaction test and capture.  

**UAC-06 — Inventory UI supports pack, belt, use, drop and storage**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: 12 pack + 4 belt slots, item detail, use/drop/store/withdraw, weight and storage; Phase 6 UI and PlayMode tests pass.  

**UAC-07 — Map UI represents regions, markers, fog and waypoints**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: ENV-31  
Evidence: 7 compressed regions, 37 markers, fog, filters, pan/zoom and waypoints. It represents the 260 m slice, not the canon 10-region island.  
Gap: Map is functional but geographically compressed.  
Acceptance: Map matches canon geography and markers at true relative scale.  
Test: Map-to-world coordinate audit and capture.  

**UAC-08 — Objectives and journal UI are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: STO-15  
Evidence: Operations Log lists M1–M6 with complete/available/locked states; Journal lists lore entries and detail text. No canon document reader, page images or audio logs.  
Gap: Lists work; the authored journal content is thin.  
Acceptance: Journal contains every canon document, page and audio log with readable layout.  
Test: Journal coverage test and capture.  

**UAC-09 — Interaction prompts are implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: `PromptHud` and `InteractableBase` show context prompts; search, splice, gather, rest, storage and pickup prompts pass PlayMode tests.  

**UAC-10 — Radio interface, tuning and burst decode are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: TUL-12  
Evidence: No radio panel, frequency dial, tuning, signal meter, burst display or PSN contact exists.  
Gap: Radio layer absent.  
Acceptance: Radio UI supports tuning, signal, decode and contact as canon.  
Test: Radio interaction test and capture.  

**UAC-11 — Dialogue interface with choices, speaker names and subtitles is implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: CHR-22  
Evidence: No dialogue panel, choice list, speaker name, subtitle renderer or history exists; the `Subtitles` toggle has no consumer.  
Gap: Dialogue layer absent.  
Acceptance: Dialogue UI presents speaker, text, choices and accessible subtitles.  
Test: Dialogue UI test and subtitle capture.  

**UAC-12 — Frame console UI shows demand, charge and forecast**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: TUL-09,ACC-16  
Evidence: No frame console screen or gauge exists.  
Gap: Frame console absent.  
Acceptance: Frame console shows numeric and verbal demand/charge/forecast states.  
Test: Frame console test and accessibility check.  

**UAC-13 — Pause and save UI are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: UAC-14  
Evidence: Escape opens the Settings tab with Save Now and Return to Main Menu; there is no dedicated pause overlay, resume countdown or save-slot list.  
Gap: Pause/save exists but is fused into settings.  
Acceptance: Pause, resume, save, load and quit are separate, readable and safe.  
Test: Pause/save PlayMode test.  

**UAC-14 — Settings screen exposes display, audio, controls and accessibility options**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: ACC-01  
Evidence: Settings has sensitivity, volume, invert look, subtitles and fullscreen toggles; no key remap, audio buses, difficulty, colourblind, text scale, motion or screen reader.  
Gap: Only a minimal subset exists.  
Acceptance: Settings covers every §I.14 category with persisted values and defaults.  
Test: Settings persistence test and UI coverage audit.  

**UAC-15 — UI states, feedback and error handling are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P2 · Dependencies: UAC-04  
Evidence: Toasts, status messages, disabled buttons and objective updates exist; no loading, saving, error, conflict or empty-state designs beyond a few labels.  
Gap: Feedback is functional but incomplete.  
Acceptance: Every UI state has a designed, readable treatment.  
Test: UI state matrix review.  

**UAC-16 — UI acceptance summary §I.17 is met**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: ACC-08,UAC-04  
Evidence: Inventory, prompts, map and journal pass functional tests; layout, text scale, contrast, gamepad focus and accessibility acceptance are not met.  
Gap: Only part of §I.17 is satisfied.  
Acceptance: All §I.17 criteria pass at 1280×720 and 1920×1080.  
Test: §I.17 acceptance checklist and captures.  

**UAC-17 — Audio mixer with master/music/SFX/voice/UI buses is implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: TEC-18  
Evidence: No `AudioMixer` asset or bus routing exists; `SettingsService` explicitly notes volume is deferred until a mixer ships.  
Gap: Audio architecture absent.  
Acceptance: Five buses, mono downmix and dynamic-range compression work and persist.  
Test: Mixer routing test and audio capture.  

**UAC-18 — Ambience and weather audio are implemented**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Eight ambience loops (day/night jungle, coast wind, rain, stream, dread, frog/insect) play through scene audio; smoke test confirms audio present.  

**UAC-19 — Music score and adaptive music are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P1 · Dependencies: UAC-17  
Evidence: No music clip, composer asset, adaptive layer or music bus exists.  
Gap: Music absent.  
Acceptance: Music supports exploration, tension, combat and endings with adaptive layers.  
Test: Music cue sheet and playback test.  

**UAC-20 — Gameplay SFX coverage is implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P0 · Dependencies: UAC-17  
Evidence: 18 synthesized WAVs cover wildlife calls, water splash, butterfly wing, rain and ambience; no footsteps, gear, crafting, UI, damage, radio, weapon or cinematic SFX.  
Gap: SFX coverage is narrow.  
Acceptance: Every gameplay action has an authored, spatialised sound.  
Test: SFX event inventory and playback test.  

**UAC-21 — Voice acting and dialogue audio are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: CHR-22  
Evidence: No voice clip, lipsync track, barks or radio voice exists.  
Gap: Voice layer absent.  
Acceptance: All canon dialogue is voiced or intentionally text-only with a signed decision.  
Test: Voice inventory and playback test.  

**UAC-22 — Spatial audio, occlusion and reverb zones are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P1 · Dependencies: TEC-18  
Evidence: Wildlife one-shots use 3D AudioSources; no occlusion, reverb zone, mixer snapshot or distance filtering exists.  
Gap: Basic 3D audio only.  
Acceptance: Audio occludes, reverberates by space and mixes by state.  
Test: Spatial audio test and capture.  

**UAC-23 — Audio acceptance tests T-ACC-01..09 pass**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: ACC-01  
Evidence: No subtitle, cue-parity, colour-independence, motion, text-scale, remap, motor, mix or screen-reader test exists.  
Gap: Accessibility audio tests absent.  
Acceptance: All T-ACC tests pass with evidence.  
Test: T-ACC test report.  

**UAC-24 — C01 The Fall cinematic is implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: STO-17  
Evidence: No C01, crash sequence, cockpit hand-off or in-engine cinematic exists; only five intro text cards.  
Gap: Opening cinematic absent.  
Acceptance: C01 is in-engine, skippable after first view and hands control to M1.  
Test: C01 capture and skip/resume test.  

**UAC-25 — Intro sequence delivers the premise without contradicting canon**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: UAC-24  
Evidence: `IntroSequence` shows five canon-safe text cards and fades to gameplay.  
Gap: Placeholder presentation; no visuals, voice or cinematic language.  
Acceptance: The opening delivers the premise through the canon C01, not text cards.  
Test: Opening capture and narrative review.  

**UAC-26 — Cinematics C02–C18 are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: UAC-27  
Evidence: No Timeline asset, cinematic camera, letterbox, subtitle track or C02–C18 content exists.  
Gap: 17 of 18 cinematics absent.  
Acceptance: All 18 cinematics are in-engine, skippable and integrated at their mission beats.  
Test: Cinematic inventory and per-cue playback tests.  

**UAC-27 — Cinematic playback, skip, pause and subtitle system is implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: TEC-09,UAC-11  
Evidence: No cinematic director, Timeline, skip prompt, pause or subtitle track exists.  
Gap: Playback infrastructure absent.  
Acceptance: Cinematics play, skip, pause and subtitle correctly on all routes.  
Test: Playback/skip/pause test.  

**UAC-28 — Credits, ending titles and post-credits presentation are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P1 · Dependencies: STO-04  
Evidence: No credits, ending card, epilogue or post-credits scene exists.  
Gap: Ending presentation absent.  
Acceptance: Credits and four ending presentations are authored and skippable.  
Test: Ending capture and credits test.  

**UAC-29 — Tutorial and control prompts teach every core verb**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P1 · Dependencies: SUR-28  
Evidence: M1 prompts teach movement, interact, bandage and shelter; no tutorial for map, inventory weight, crafting, weather, stealth or combat.  
Gap: Tutorial coverage is partial.  
Acceptance: Every core verb is taught contextually and can be revisited.  
Test: Tutorial coverage matrix and new-player test.  

**UAC-30 — UI visual art meets the authored direction**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P1 · Dependencies: VIS-14  
Evidence: UGUI panels use flat colours, default fonts and simple rectangles; functional but not the production UI art direction.  
Gap: No icon set, texture, typographic system, motion or platform-safe layout.  
Acceptance: UI reads as a coherent, legible survival interface with authored icons and motion.  
Test: UI art review and 720p/1080p captures.  

**UAC-31 — Cinematic visual language meets the authored direction**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P1 · Dependencies: UAC-26  
Evidence: Only five text cards exist; no camera language, lighting, composition or sound design has been authored.  
Gap: No cinematic visual language to assess.  
Acceptance: Cinematics use authored framing, lighting, sound and pacing.  
Test: Cinematic review reel.  


### 5.12 Accessibility A-01–A-17

**17 requirements.** Verified 0; partial 3; missing 14; visual upgrade 0; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| ACC-01 | A-01 Subtitles for all voiced content, speaker names, three sizes and opacities | `PARTIALLY_IMPLEMENTED` | 9 | P0 |
| ACC-02 | A-02 Subtitle timing is readable and controllable | `NOT_IMPLEMENTED` | 9 | P0 |
| ACC-03 | A-03 Eight-sector directional audio cue ring | `NOT_IMPLEMENTED` | 9 | P0 |
| ACC-04 | A-04 Colour independence for every colour state | `PARTIALLY_IMPLEMENTED` | 9 | P0 |
| ACC-05 | A-05 Protan, deutan, tritan and custom colourblind presets | `NOT_IMPLEMENTED` | 9 | P0 |
| ACC-06 | A-06 Independent motion reduction for shake, sway, FOV, blend and bob | `NOT_IMPLEMENTED` | 9 | P1 |
| ACC-07 | A-07 Photosensitivity-safe flashes and burst | `NOT_IMPLEMENTED` | 9 | P0 |
| ACC-08 | A-08 Text scale 100–150% with reflow at 1280×720 | `NOT_IMPLEMENTED` | 9 | P0 |
| ACC-09 | A-09 High-contrast theme with 4.5:1 body text | `NOT_IMPLEMENTED` | 9 | P1 |
| ACC-10 | A-10 Full keyboard, mouse and gamepad remapping with conflict flags | `NOT_IMPLEMENTED` | 9 | P0 |
| ACC-11 | A-11 Hold/toggle for sprint, aim, interact, crouch, Listen and tune | `NOT_IMPLEMENTED` | 9 | P1 |
| ACC-12 | A-12 Motor tolerance: no more than two inputs/second and hold alternatives | `NOT_IMPLEMENTED` | 9 | P1 |
| ACC-13 | A-13 Independent combat, survival and puzzle-hint difficulty | `NOT_IMPLEMENTED` | 9 | P1 |
| ACC-14 | A-14 Separate master/music/SFX/voice/UI buses, mono downmix and compression | `NOT_IMPLEMENTED` | 9 | P0 |
| ACC-15 | A-15 Pause anywhere except the skippable C01 | `PARTIALLY_IMPLEMENTED` | 9 | P1 |
| ACC-16 | A-16 Readable frame console with numbers and words | `NOT_IMPLEMENTED` | 9 | P1 |
| ACC-17 | A-17 Platform screen reader for menus, settings and objectives | `NOT_IMPLEMENTED` | 9 | P1 |

#### Evidence and disposition

**ACC-01 — A-01 Subtitles for all voiced content, speaker names, three sizes and opacities**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: UAC-11  
Evidence: A persisted `Subtitles` toggle exists in menu/settings, but there is no subtitle renderer, no voiced content, no size or opacity control.  
Gap: Toggle only; the feature is absent.  
Acceptance: All voiced lines have subtitles with speaker names and three size/opacity options.  
Test: T-ACC-01 subtitle coverage test.  

**ACC-02 — A-02 Subtitle timing is readable and controllable**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: ACC-01  
Evidence: No subtitle timing, hold control or line-length rule exists.  
Gap: Feature absent.  
Acceptance: Lines last 2–6 s or hold, and never advance before readable.  
Test: T-ACC-01 timing test.  

**ACC-03 — A-03 Eight-sector directional audio cue ring**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: UAC-04  
Evidence: No directional audio ring or visual cue for gameplay-critical sound exists.  
Gap: Feature absent.  
Acceptance: Critical sounds show direction with colour plus shape.  
Test: T-ACC-02 cue-parity test.  

**ACC-04 — A-04 Colour independence for every colour state**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: ACC-05  
Evidence: Most UI states use text labels, but map markers, vitals and world states rely on colour without a systematic shape/icon alternative.  
Gap: No audited colour-independence pass.  
Acceptance: Every colour state carries a shape, icon or label.  
Test: T-ACC-03 colour-independence audit.  

**ACC-05 — A-05 Protan, deutan, tritan and custom colourblind presets**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: ACC-04  
Evidence: No colourblind preset or shader/LUT exists.  
Gap: Feature absent.  
Acceptance: Four presets apply to UI, Tidewatch, map and frame console.  
Test: T-ACC-03 preset capture.  

**ACC-06 — A-06 Independent motion reduction for shake, sway, FOV, blend and bob**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: UAC-14  
Evidence: No motion-reduction settings or camera layers exist.  
Gap: Feature absent.  
Acceptance: Each motion source scales to zero independently.  
Test: T-ACC-04 motion test.  

**ACC-07 — A-07 Photosensitivity-safe flashes and burst**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: VIS-12  
Evidence: No flash limiter, static burst or >3 Hz luminance guard exists.  
Gap: Feature absent.  
Acceptance: No full-screen luminance change above 3 Hz; burst is static.  
Test: T-ACC-04 flash test.  

**ACC-08 — A-08 Text scale 100–150% with reflow at 1280×720**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: UAC-16  
Evidence: UGUI text is fixed-size; no scale setting or reflow test exists.  
Gap: Feature absent.  
Acceptance: Text scales 100–150% without clipping at 1280×720.  
Test: T-ACC-05 text-scale capture.  

**ACC-09 — A-09 High-contrast theme with 4.5:1 body text**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: UAC-16  
Evidence: No high-contrast theme or measured contrast ratios exist.  
Gap: Feature absent.  
Acceptance: Body text meets 4.5:1 and prompts 3:1.  
Test: T-ACC-05 contrast measurement.  

**ACC-10 — A-10 Full keyboard, mouse and gamepad remapping with conflict flags**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: TEC-07  
Evidence: Input is legacy `Input.GetKey` with hard-coded keys; no remap screen, gamepad support or conflict detection.  
Gap: Feature absent.  
Acceptance: Every action remaps on all devices and conflicts are flagged.  
Test: T-ACC-06 remap test.  

**ACC-11 — A-11 Hold/toggle for sprint, aim, interact, crouch, Listen and tune**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: ACC-10  
Evidence: Sprint/crouch are hold-only; no toggle options exist.  
Gap: Feature absent.  
Acceptance: Each action supports hold or toggle.  
Test: T-ACC-06 input-mode test.  

**ACC-12 — A-12 Motor tolerance: no more than two inputs/second and hold alternatives**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: ACC-11  
Evidence: No motor-tolerance audit, rapid-repeat guard or hold alternative exists.  
Gap: Feature absent.  
Acceptance: No mandatory rapid repeat; timed actions have holds.  
Test: T-ACC-07 motor audit.  

**ACC-13 — A-13 Independent combat, survival and puzzle-hint difficulty**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: UAC-03  
Evidence: No difficulty settings at all.  
Gap: Feature absent.  
Acceptance: Three difficulty axes are independent and do not lock content.  
Test: T-ACC-07 difficulty test.  

**ACC-14 — A-14 Separate master/music/SFX/voice/UI buses, mono downmix and compression**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: UAC-17  
Evidence: No AudioMixer or bus routing exists.  
Gap: Feature absent.  
Acceptance: Five buses, mono downmix and DRC work.  
Test: T-ACC-08 mix test.  

**ACC-15 — A-15 Pause anywhere except the skippable C01**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: UAC-13,UAC-27  
Evidence: Escape opens Settings during gameplay; there are no cutscenes to test, and no pause guard exists for future cinematics.  
Gap: Partial and unverified for cinematics.  
Acceptance: Pause works in gameplay and every cutscene except C01.  
Test: T-ACC-08 pause test.  

**ACC-16 — A-16 Readable frame console with numbers and words**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: UAC-12  
Evidence: No frame console exists.  
Gap: Dependent feature absent.  
Acceptance: Demand, charge and forecast are shown as numbers and words.  
Test: T-ACC-03 frame-console review.  

**ACC-17 — A-17 Platform screen reader for menus, settings and objectives**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: UAC-14  
Evidence: No accessibility API, semantic labels or screen-reader bridge exists.  
Gap: Feature absent.  
Acceptance: Menu labels, settings and objectives are exposed to the platform screen reader.  
Test: T-ACC-09 screen-reader test.  


### 5.13 Technical architecture and performance

**30 requirements.** Verified 2; partial 14; missing 11; visual upgrade 0; functional verification 0; blocked 3; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| TEC-01 | Missions, dialogue, items, enemies and frames are data assets, not hard-coded classes | `PARTIALLY_IMPLEMENTED` | 7A | P0 |
| TEC-02 | A single typed event bus decouples systems | `PARTIALLY_IMPLEMENTED` | 7A | P1 |
| TEC-03 | Scenes are places, not features; region scenes load additively | `PARTIALLY_IMPLEMENTED` | 7A | P0 |
| TEC-04 | Save schema stores every choice that matters | `PARTIALLY_IMPLEMENTED` | 7A | P0 |
| TEC-05 | Automated validation and EditMode/PlayMode test suites exist | `VERIFIED_COMPLETE` | — | — |
| TEC-06 | Folder structure matches §L.1.1 | `PARTIALLY_IMPLEMENTED` | 7A | P1 |
| TEC-07 | Input System package, gamepad support and remapping are implemented | `PARTIALLY_IMPLEMENTED` | 9 | P0 |
| TEC-08 | Addressables and streaming manage assets by region | `NOT_IMPLEMENTED` | 9 | P1 |
| TEC-09 | Timeline and Cinemachine drive cinematics and cameras | `NOT_IMPLEMENTED` | 7B | P0 |
| TEC-10 | NavMesh and AI navigation support NPCs and enemies | `NOT_IMPLEMENTED` | 7C | P0 |
| TEC-11 | AudioMixer, snapshots and spatial audio architecture exist | `NOT_IMPLEMENTED` | 9 | P0 |
| TEC-12 | Unity 6 URP is configured with linear colour and the authored render pipeline | `VERIFIED_COMPLETE` | — | — |
| TEC-13 | Lighting is baked where appropriate and meets the lighting budget | `PARTIALLY_IMPLEMENTED` | 8B | P1 |
| TEC-14 | 1080p Medium 60 fps target is met | `PARTIALLY_IMPLEMENTED` | 9 | P0 |
| TEC-15 | Windows build runs and matches macOS behaviour | `BLOCKED` | 10 | P0 |
| TEC-16 | True 4K performance is verified | `BLOCKED` | 10 | P1 |
| TEC-17 | NPC and enemy AI architecture supports schedules, perception and squads | `NOT_IMPLEMENTED` | 7C | P0 |
| TEC-18 | Audio architecture supports buses, voice, music and spatialisation | `NOT_IMPLEMENTED` | 9 | P0 |
| TEC-19 | All player-facing text is externalised and localisable | `NOT_IMPLEMENTED` | 9 | P2 |
| TEC-20 | Build pipeline is reproducible and automated | `PARTIALLY_IMPLEMENTED` | 9 | P1 |
| TEC-21 | Memory and leak budgets are met | `PARTIALLY_IMPLEMENTED` | 9 | P1 |
| TEC-22 | Shader variants are measured and stripped | `NOT_IMPLEMENTED` | 9 | P2 |
| TEC-23 | Player builds are native to each target platform | `PARTIALLY_IMPLEMENTED` | 9 | P0 |
| TEC-24 | Physical controller support is verified | `BLOCKED` | 10 | P1 |
| TEC-25 | Region loading, streaming and transition budgets are implemented | `NOT_IMPLEMENTED` | 9 | P1 |
| TEC-26 | Crash, error and corrupted-save handling are implemented | `PARTIALLY_IMPLEMENTED` | 9 | P1 |
| TEC-27 | Assembly definitions and code boundaries are clean | `PARTIALLY_IMPLEMENTED` | 9 | P2 |
| TEC-28 | Profiler and frame-capture evidence exist for the performance claim | `NOT_IMPLEMENTED` | 9 | P0 |
| TEC-29 | Continuous integration runs validation and tests | `NOT_IMPLEMENTED` | 9 | P2 |
| TEC-30 | Technical documentation and traceability are current | `PARTIALLY_IMPLEMENTED` | 10 | P2 |

#### Evidence and disposition

**TEC-01 — Missions, dialogue, items, enemies and frames are data assets, not hard-coded classes**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: MIS-32  
Evidence: Items and recipes are `ScriptableObject` catalogs; missions M1–M6 are hard-coded in `MissionService`; no dialogue, enemy, encounter or frame data assets exist.  
Gap: Only part of the data-over-code principle is met.  
Acceptance: All content types are data assets with schemas and validation.  
Test: Data-asset schema test and content-authoring trial.  

**TEC-02 — A single typed event bus decouples systems**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: TEC-01  
Evidence: Systems expose C# events (`MissionService.Changed`, `PlayerInventory.ItemAdded`, etc.) and direct references; no central typed event bus exists.  
Gap: Eventing is ad hoc and coupled.  
Acceptance: A typed event bus carries cross-system events with tests.  
Test: Event-bus unit tests and dependency audit.  

**TEC-03 — Scenes are places, not features; region scenes load additively**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: ENV-01  
Evidence: Five authored scenes exist; `Island_Phase6` is one compressed slice with all systems, not region scenes; no additive loader or bootstrap scene.  
Gap: Scene architecture does not match §L.1.1.  
Acceptance: Bootstrap, menu and region scenes load additively with clean state boundaries.  
Test: Scene-load test and state-reset test.  

**TEC-04 — Save schema stores every choice that matters**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P0 · Dependencies: MIS-33  
Evidence: Version-2 save stores survival, inventory, missions M1/M2, world map, resources, storage, settings and position. No dialogue, faction trust, endings, NPC state or cinematic state.  
Gap: Save is broad for the slice but cannot represent the campaign.  
Acceptance: Every persistent choice, relationship, ending gate and world state is in the schema.  
Test: Save round-trip test for every schema field.  

**TEC-05 — Automated validation and EditMode/PlayMode test suites exist**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Phase 6: validation 154/154, EditMode 63/63, PlayMode 29/29, built-player smoke 69/69; regressions 44/44, 91/91, 224/224, 148/148 recorded.  

**TEC-06 — Folder structure matches §L.1.1**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 7A — Canon Foundation · Priority: P1 · Dependencies: TEC-01  
Evidence: `Assets/_Project` has Art, Audio, Data, Prefabs, Scenes, Scripts and Settings; missing Data/Missions, Dialogue, Enemies, Encounters, Frames, Weather, Difficulty and the region scene set.  
Gap: Structure is a slice subset.  
Acceptance: Folder tree and assembly boundaries match §L.1.1.  
Test: Folder audit.  

**TEC-07 — Input System package, gamepad support and remapping are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: ACC-10  
Evidence: `activeInputHandler: 0` (legacy input); keyboard/mouse works; no Input System package, gamepad bindings or remap UI.  
Gap: Only legacy keyboard/mouse input.  
Acceptance: Input System actions support keyboard, mouse and gamepad with remapping.  
Test: Input device test and remap test.  

**TEC-08 — Addressables and streaming manage assets by region**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: TEC-03  
Evidence: No Addressables package, groups, labels, async loader or region streaming exists.  
Gap: Single-scene direct references only.  
Acceptance: Region content streams through Addressables with memory budgets.  
Test: Streaming test and memory capture.  

**TEC-09 — Timeline and Cinemachine drive cinematics and cameras**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7B — Campaign, Narrative and Cinematics · Priority: P0 · Dependencies: UAC-27  
Evidence: No Timeline asset, PlayableDirector, Cinemachine package or virtual camera exists.  
Gap: Cinematic infrastructure absent.  
Acceptance: Timeline and Cinemachine author all 18 cinematics and gameplay cameras.  
Test: Timeline playback test.  

**TEC-10 — NavMesh and AI navigation support NPCs and enemies**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: ENM-01  
Evidence: No NavMesh data, NavMeshAgent, behaviour tree or utility AI exists.  
Gap: AI navigation absent.  
Acceptance: NavMesh/flow-field navigation supports patrols, schedules and combat.  
Test: Navigation test and patrol capture.  

**TEC-11 — AudioMixer, snapshots and spatial audio architecture exist**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: UAC-17  
Evidence: No mixer, snapshot, bus or spatial audio settings exist.  
Gap: Audio architecture absent.  
Acceptance: Mixer, snapshots and spatial settings meet §J.  
Test: Mixer test and capture.  

**TEC-12 — Unity 6 URP is configured with linear colour and the authored render pipeline**  
Status: `VERIFIED_COMPLETE` · Phase: — · Priority: — · Dependencies: —  
Evidence: Unity `6000.6.7f1`, URP 17.6.0, linear colour space; URP assets and renderers present and used by all scenes.  

**TEC-13 — Lighting is baked where appropriate and meets the lighting budget**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P1 · Dependencies: VIS-02  
Evidence: Realtime directional light, ambient and local URP Volumes; no lightmaps, light probes beyond basic setup or baked GI; no lighting budget measurement.  
Gap: Lighting is realtime-only and unmeasured.  
Acceptance: Baked/realtime lighting meets the §N budget and reads at all times of day.  
Test: Lighting capture and frame-time measurement.  

**TEC-14 — 1080p Medium 60 fps target is met**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: TEC-15  
Evidence: Phase 6 macOS x86_64 development player: 1080p Low 64.7, Medium 58.7, High 45.5, Ultra 34.1 FPS; 720p Ultra 34.4 FPS. Medium is 1.3 FPS short of the 60 fps target; High/Ultra are well below.  
Gap: Target missed at Medium and above; no profiler capture identifies the bottleneck.  
Acceptance: 1080p Medium holds 60 fps on the target envelope with frame-time evidence.  
Test: Profiler capture, per-pass GPU/CPU breakdown and 10-minute soak.  

**TEC-15 — Windows build runs and matches macOS behaviour**  
Status: `BLOCKED` · Phase: Phase 10 — Final Verification and Release · Priority: P0 · Dependencies: TEC-14  
Evidence: A Phase 4 Windows build exists (680,568,495 bytes) but was never executed; no Windows host or RTX 5050 is available. Phase 6 built macOS only (735,435,865 bytes).  
Gap: Platform parity is unverified; cannot be closed on this Mac.  
Acceptance: Windows build launches, completes the smoke suite and matches macOS results.  
Test: Windows smoke run and platform comparison.  

**TEC-16 — True 4K performance is verified**  
Status: `BLOCKED` · Phase: Phase 10 — Final Verification and Release · Priority: P1 · Dependencies: TEC-14  
Evidence: No 4K display, capture device or GPU with headroom is available; only 1080p and 720p were measured.  
Gap: 4K claim cannot be made.  
Acceptance: 4K target is measured on the competition envelope or explicitly descoped by the owner.  
Test: 4K capture and frame-time report.  

**TEC-17 — NPC and enemy AI architecture supports schedules, perception and squads**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 7C — Gameplay Systems · Priority: P0 · Dependencies: TEC-10  
Evidence: Wildlife has a simple state machine; no human AI, perception, schedule, squad, cover or command layer exists.  
Gap: Human AI architecture absent.  
Acceptance: AI supports schedules, perception, alert propagation, squads and commands.  
Test: AI behaviour tests.  

**TEC-18 — Audio architecture supports buses, voice, music and spatialisation**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: TEC-11  
Evidence: No mixer, voice limiter, music layer or spatial audio manager exists.  
Gap: Audio architecture absent.  
Acceptance: Audio architecture meets §J and supports all content types.  
Test: Audio architecture review.  

**TEC-19 — All player-facing text is externalised and localisable**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P2 · Dependencies: UAC-16  
Evidence: Strings are hard-coded in C# and scene text; no string table, locale or font fallback.  
Gap: Localisation readiness absent.  
Acceptance: All text is in string tables with locale switching and font coverage.  
Test: String-table audit and pseudo-localisation test.  

**TEC-20 — Build pipeline is reproducible and automated**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: TEC-05  
Evidence: Editor build scripts and validation menus exist; builds are run manually, with no CI, artifact manifest or deterministic version stamp.  
Gap: Manual build process.  
Acceptance: One command produces a versioned, hashed build for each platform.  
Test: Clean build from a fresh clone and artifact verification.  

**TEC-21 — Memory and leak budgets are met**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: TEC-14  
Evidence: Phase 6 shutdown reports ~831,160 bytes of allocations; no per-scene memory budget, leak trend or 10-minute soak.  
Gap: Memory is observed, not budgeted.  
Acceptance: Memory stays within budget across a 10-minute soak with no growth.  
Test: Memory profiler soak and leak report.  

**TEC-22 — Shader variants are measured and stripped**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P2 · Dependencies: TEC-14  
Evidence: No shader variant collection, stripping report or keyword audit exists.  
Gap: Variant control absent.  
Acceptance: Variant count is measured and stripped per platform.  
Test: Variant build report.  

**TEC-23 — Player builds are native to each target platform**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: TEC-20  
Evidence: macOS player is x86_64 only; Unity warns Intel macOS support is deprecated. No Apple Silicon or Windows IL2CPP build was produced.  
Gap: Architecture coverage is incomplete.  
Acceptance: macOS is universal/Apple Silicon and Windows is x86_64 IL2CPP.  
Test: Architecture inspection and launch test.  

**TEC-24 — Physical controller support is verified**  
Status: `BLOCKED` · Phase: Phase 10 — Final Verification and Release · Priority: P1 · Dependencies: TEC-07  
Evidence: No controller hardware is available; no gamepad input path exists to test.  
Gap: Cannot verify controller play.  
Acceptance: A physical controller completes the smoke route with correct prompts.  
Test: Controller smoke test.  

**TEC-25 — Region loading, streaming and transition budgets are implemented**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: TEC-08  
Evidence: One scene loads synchronously; no region transition, async load or 1.5 s budget measurement.  
Gap: Streaming absent.  
Acceptance: Region transitions meet the 1.5 s target and preserve state.  
Test: Transition timing test.  

**TEC-26 — Crash, error and corrupted-save handling are implemented**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P1 · Dependencies: TEC-04  
Evidence: `SaveGameService` validates version, backs up previous-good files and recovers from unreadable saves; no global error boundary, crash reporter or telemetry.  
Gap: Save resilience exists; general error handling does not.  
Acceptance: Corrupt saves, missing assets and runtime errors fail safely with a readable message.  
Test: Corruption injection test and error-path test.  

**TEC-27 — Assembly definitions and code boundaries are clean**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P2 · Dependencies: TEC-02  
Evidence: Runtime code is under `LastSignal.*` namespaces with some assembly definitions; no enforced layer boundaries or static analysis.  
Gap: Code structure is functional but not enforced.  
Acceptance: Assemblies enforce system boundaries and compile without cyclic references.  
Test: Assembly dependency graph and build.  

**TEC-28 — Profiler and frame-capture evidence exist for the performance claim**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P0 · Dependencies: TEC-14  
Evidence: No Unity Profiler capture, GPU trace or frame-time graph is stored; only FPS summaries in the smoke log.  
Gap: Bottleneck unknown.  
Acceptance: Profiler and GPU captures explain the frame time and support optimisation.  
Test: Profiler capture review.  

**TEC-29 — Continuous integration runs validation and tests**  
Status: `NOT_IMPLEMENTED` · Phase: Phase 9 — Technical, Performance and Accessibility · Priority: P2 · Dependencies: TEC-20  
Evidence: No CI configuration, automated test runner or nightly artifact exists.  
Gap: All gates are manual.  
Acceptance: CI runs validation, EditMode, PlayMode and build on every change.  
Test: CI pipeline run.  

**TEC-30 — Technical documentation and traceability are current**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 10 — Final Verification and Release · Priority: P2 · Dependencies: TEC-27  
Evidence: Phase reports, evidence indexes and this audit exist; no architecture decision records, API docs or up-to-date system diagrams.  
Gap: Documentation is phase-based, not architecture-based.  
Acceptance: Architecture, data schemas and decisions are documented and linked to tests.  
Test: Documentation review.  


### 5.14 Visual quality and art direction

**22 requirements.** Verified 0; partial 3; missing 0; visual upgrade 17; functional verification 2; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Status | Phase | Priority |
|---|---|---|---|---|
| VIS-01 | The game reads as realistic and performance-balanced, not stylised low-poly | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8A | P0 |
| VIS-02 | Lighting, atmosphere and time-of-day read realistically | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8B | P0 |
| VIS-03 | The material and shader library matches §G.10 | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8B | P0 |
| VIS-04 | Texture resolution and channel packing follow §G.11 | `PARTIALLY_IMPLEMENTED` | 8A | P1 |
| VIS-05 | Terrain, geology and coastline read as a volcanic island | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8B | P0 |
| VIS-06 | Ocean, shoreline and water read realistically | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8B | P0 |
| VIS-07 | Sky, weather and storm VFX read realistically | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8B | P1 |
| VIS-08 | Foliage density, variety and canopy read as a tropical jungle | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8B | P0 |
| VIS-09 | Character art reads as the canon cast at realistic fidelity | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8A | P0 |
| VIS-10 | Wildlife art reads as the real species | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8A | P1 |
| VIS-11 | Props and equipment read at the authored tier | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8A | P1 |
| VIS-12 | VFX library covers weather, combat, signal and interaction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8B | P1 |
| VIS-13 | Post-processing and colour grading create a authored look | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8B | P1 |
| VIS-14 | UI art and typography meet the production direction | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8C | P1 |
| VIS-15 | Cinematic framing, lighting and composition are authored | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8C | P0 |
| VIS-16 | Animation reads with weight, intention and emotion | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8C | P1 |
| VIS-17 | LODs, culling and transitions preserve silhouette and avoid popping | `PARTIALLY_IMPLEMENTED` | 8A | P2 |
| VIS-18 | Environmental storytelling detail density supports the island's history | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8B | P1 |
| VIS-19 | Visual cohesion across characters, wildlife, environment, props and UI | `REQUIRES_VISUAL_QUALITY_UPGRADE` | 8A | P0 |
| VIS-20 | The visual target is achievable within the 60 fps frame budget | `REQUIRES_FUNCTIONAL_VERIFICATION` | 8A | P0 |
| VIS-21 | Visual evidence covers every region, character and key asset | `PARTIALLY_IMPLEMENTED` | 10 | P1 |
| TEC-31 | Save corruption, migration and backup recovery are fault-injection tested | `REQUIRES_FUNCTIONAL_VERIFICATION` | 10 | P0 |

#### Evidence and disposition

**VIS-01 — The game reads as realistic and performance-balanced, not stylised low-poly**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P0 · Dependencies: CHR-01,WLD-15,ENV-33  
Evidence: Island overview, spawn coast, Rowan and wildlife renders are clearly low-poly and flat-shaded; terrain max 48 m; most materials are URP Lit with simple colours.  
Gap: The delivered art is a blockout/stylised interpretation. The Production Bible asks for realistic, performance-balanced art direction.  
Acceptance: The whole game reads as a believable southern-ocean island at gameplay and cinematic distance.  
Test: Blind art review against the Bible and reference board.  

**VIS-02 — Lighting, atmosphere and time-of-day read realistically**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P0 · Dependencies: TEC-13  
Evidence: Realtime directional sun/moon, ambient colour and fog exist; no baked GI, light probes, volumetric light, cloud shadows or authored exposure.  
Gap: Lighting is functional but flat and game-like.  
Acceptance: Lighting conveys time, weather, interior/exterior contrast and the island's mood.  
Test: Lighting study captures at dawn/day/dusk/night/storm.  

**VIS-03 — The material and shader library matches §G.10**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P0 · Dependencies: VIS-04  
Evidence: 131 materials, mostly URP Lit; custom foliage and water shaders exist; no basalt/limestone/sand/jungle-floor/metal-rust/concrete library with ORM packing and mobile variants.  
Gap: Material library is ad hoc, not the authored set.  
Acceptance: All §G.10 materials exist, share channel packing and compile on both platforms.  
Test: Material library audit and shader compile report.  

**VIS-04 — Texture resolution and channel packing follow §G.11**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: VIS-03  
Evidence: Textures: 63×1024², 42×2048², 34×512², 8×4096²; most Rowan maps are 1K, terrain 2K, radio 4K. No consistent BC7/ORM/mask packing audit.  
Gap: Resolution policy is partly followed; packing and compression are inconsistent.  
Acceptance: Every asset class meets its resolution, compression and channel-packing rule.  
Test: Texture audit and import-setting report.  

**VIS-05 — Terrain, geology and coastline read as a volcanic island**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P0 · Dependencies: ENV-01,ENV-02  
Evidence: 260 m height field with 48 m max height, simple beach ring and cliffs; no 780 m Mount Vessa, basalt columns, sea stacks, erosion or ridge geology.  
Gap: Terrain is a small game slice, not a volcanic island.  
Acceptance: Terrain has readable volcanic geology, elevation and coastal erosion at canon scale.  
Test: Geology/terrain art review and flythrough.  

**VIS-06 — Ocean, shoreline and water read realistically**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P0 · Dependencies: ENV-25,VIS-07  
Evidence: A flat ocean plane with a simple shader, shore foam and no refraction, depth absorption, waves, spray or underwater volume.  
Gap: Water is a placeholder surface.  
Acceptance: Ocean and shoreline have depth, scale, foam, spray and storm response.  
Test: Water study captures and performance check.  

**VIS-07 — Sky, weather and storm VFX read realistically**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P1 · Dependencies: VIS-06,VIS-12  
Evidence: Procedural skybox, rain particles and wind; no volumetric clouds, lightning bolts, storm wall, wet-surface response or weather transitions.  
Gap: Weather is functional, not cinematic.  
Acceptance: Sky and weather communicate the southern-ocean climate and storm danger.  
Test: Weather sequence captures.  

**VIS-08 — Foliage density, variety and canopy read as a tropical jungle**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P0 · Dependencies: ENV-18  
Evidence: 12 species and 1,666 planted instances; low uniform canopy; no emergent layer, lianas, epiphytes, ground litter or wind-driven density.  
Gap: Jungle is sparse and uniform.  
Acceptance: Jungle has layered canopy, variety, density and believable scale.  
Test: Canopy flythrough and density metrics.  

**VIS-09 — Character art reads as the canon cast at realistic fidelity**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P0 · Dependencies: CHR-01,CHR-08  
Evidence: Rowan is 4,812 tris, 15 materials, 1K maps, 0 blend shapes; renders show a stylised low-poly face and hands. All other named characters are absent.  
Gap: Character art is far below the 60,000-tri / 4-material / 40-blendshape target.  
Acceptance: Every named character reads as a specific, believable person in face, hair, hands and gear.  
Test: Character turntables and in-engine close-ups.  

**VIS-10 — Wildlife art reads as the real species**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: WLD-07,WLD-15  
Evidence: 8 stylised species at 40–1,084 tris with simple anatomy and 1K maps; boar/deer/crab renders are blocky.  
Gap: Wildlife is recognizable but not realistic.  
Acceptance: Wildlife has correct anatomy, fur/feather/shell detail and material response.  
Test: Species turnarounds and distance captures.  

**VIS-11 — Props and equipment read at the authored tier**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: TUL-24,VIS-03  
Evidence: Official crate/cable/bridge and generated props exist; hero props such as Tidewatch, radio and tools are placeholders or absent; many props are primitives.  
Gap: Prop art does not meet the hero/standard/set-dressing tier system.  
Acceptance: Every prop meets its tier and reads as a physical, used object.  
Test: Prop tier audit and close-up captures.  

**VIS-12 — VFX library covers weather, combat, signal and interaction**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P1 · Dependencies: VIS-07  
Evidence: Rain, wind and simple particles exist; no blood, muzzle flash, smoke, embers, signal burst, Hard Pulse, resonance shimmer, crystal glow or component spark.  
Gap: VFX coverage is minimal.  
Acceptance: All §G.12 effects exist, are pooled, culled and photosensitivity-reviewed.  
Test: VFX inventory and capture.  

**VIS-13 — Post-processing and colour grading create a authored look**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P1 · Dependencies: VIS-02  
Evidence: URP Volumes provide vignette, colour adjustments, grain and chromatic aberration in five dread zones; no global grade, bloom, depth of field, motion blur or per-region look.  
Gap: Post-processing is local and minimal.  
Acceptance: A global grade and per-region looks support the story and remain readable.  
Test: Grade comparison captures.  

**VIS-14 — UI art and typography meet the production direction**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P1 · Dependencies: UAC-30  
Evidence: Flat UGUI panels, default font and simple rectangles; no icon set, texture, motion or responsive layout.  
Gap: UI is a functional prototype.  
Acceptance: UI has authored iconography, type, texture, motion and responsive layout.  
Test: UI art review and 720p/1080p captures.  

**VIS-15 — Cinematic framing, lighting and composition are authored**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P0 · Dependencies: UAC-31  
Evidence: No cinematics exist; only five text cards.  
Gap: No cinematic visual language.  
Acceptance: Every cinematic has authored framing, lighting, composition and pacing.  
Test: Cinematic review reel.  

**VIS-16 — Animation reads with weight, intention and emotion**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P1 · Dependencies: CHR-07,WLD-08  
Evidence: Nine functional Rowan clips and simple wildlife actions; no facial layer, motion capture, additive layers or cinematic animation.  
Gap: Animation is functional but stiff.  
Acceptance: Locomotion, interactions and cinematics read naturally and emotionally.  
Test: Animation review reel and transition capture.  

**VIS-17 — LODs, culling and transitions preserve silhouette and avoid popping**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P2 · Dependencies: CHR-26  
Evidence: Rowan has 3 LODs; wildlife has 3 LODs; most props have none. No screen-size transition review or culling audit.  
Gap: LOD coverage is partial and untested visually.  
Acceptance: Every asset has appropriate LODs with no visible popping at gameplay distance.  
Test: LOD transition capture and frame-time check.  

**VIS-18 — Environmental storytelling detail density supports the island's history**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P1 · Dependencies: ENV-30  
Evidence: Wreck debris, dune shelter, camp props, lintel carving, relay and Meridian fragments exist; most landmarks, interiors and settlement detail are absent.  
Gap: Detail density is sparse and uneven.  
Acceptance: Every landmark tells its story through authored props, wear and layout.  
Test: Landmark walkthrough and detail capture.  

**VIS-19 — Visual cohesion across characters, wildlife, environment, props and UI**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P0 · Dependencies: VIS-01,VIS-03,VIS-09  
Evidence: Assets were authored in separate phases with different proportions, palette and material assumptions; the official PBR props sit beside low-poly generated assets.  
Gap: The game does not read as one art-directed world.  
Acceptance: All asset classes share scale, palette, material response and silhouette language.  
Test: Cohesion review across a mixed scene.  

**VIS-20 — The visual target is achievable within the 60 fps frame budget**  
Status: `REQUIRES_FUNCTIONAL_VERIFICATION` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P0 · Dependencies: TEC-14,VIS-01  
Evidence: Current art achieves 58.7 fps at Medium largely because it is low-detail; the cost of the realistic upgrade is unmeasured. No GPU profiler capture exists.  
Gap: The visual upgrade has no proven performance envelope.  
Acceptance: The upgraded art holds 1080p Medium 60 fps with measured headroom.  
Test: Before/after GPU capture and frame-time budget.  

**VIS-21 — Visual evidence covers every region, character and key asset**  
Status: `PARTIALLY_IMPLEMENTED` · Phase: Phase 10 — Final Verification and Release · Priority: P1 · Dependencies: VIS-19  
Evidence: Evidence folders contain Rowan face/full, boar/deer and island/spawn renders; there are no captures for most regions, all absent characters, UI states or cinematics.  
Gap: Evidence is partial and cannot support a visual sign-off.  
Acceptance: A complete capture set covers every region, character, enemy, prop tier, UI state and cinematic.  
Test: Evidence index completeness check.  

**TEC-31 — Save corruption, migration and backup recovery are fault-injection tested**  
Status: `REQUIRES_FUNCTIONAL_VERIFICATION` · Phase: Phase 10 — Final Verification and Release · Priority: P0 · Dependencies: TEC-04  
Evidence: `SaveGameService` implements version checks, `.bak` backup, migration from v1 to v2 and unreadable-file fallback. Phase 6 tested normal round-trips, not corrupted, truncated, future-version or interrupted-write files.  
Gap: The recovery code exists but has no adversarial test evidence; a failed recovery could lose a campaign.  
Acceptance: Corrupt, truncated, future-version and interrupted-write saves recover without data loss or crash.  
Test: Fault-injection test matrix and recovered-save diff.  


## 6. What is genuinely working

The audit is not a blanket negative. The following are real, tested and worth
preserving:

- The Phase 6 survival core: health, hydration, calories, warmth, rest, stamina,
  pain, bleeding, infection, fracture, illness, shelters, death/respawn and save
  round-trip.
- Inventory: 12 pack slots, 4 belt slots, 40 kg capacity, load tiers, storage,
  use/drop/transfer and persistence.
- Resource gathering: 29 nodes, depletion, save restore and three recipes.
- M1/M2 objective tracking, journal, map, prompts and mission persistence.
- Weather, day/night, foliage wind/wetness/push, terrain collision and five dread
  volumes.
- 8 authored wildlife species with 3 LODs, behaviour states, habitat, group
  alarm and 3D calls (regional additions, not the canon six).
- Rowan's nine functional actions, grip anchors and 3 LODs.
- 154/154 validation, 63/63 EditMode, 29/29 PlayMode and 69/69 built-player
  smoke checks, plus the recorded regressions.
- The official crate, cable and bridge wrapper prefabs are hardened, hashed and
  validated in `AssetVerification.unity`.

## 7. Owner decisions required

1. **Military Radio (GOV-09 / TUL-23).** Buy the USD 10.99 Professional licence or
   formally accept the non-official Poly Haven prototype and record the exception.
2. **§A.6.2 correction (GOV-10).** Approve the pending correction for v1.4 while
   preserving v1.3 byte-identically.
3. **Official Asset Register (GOV-11).** Reissue or supersede the register so it
   records three acquired assets and one blocked radio.
4. **Canon scale (GOV-13).** Decide whether Phase 7B builds the 214 km² island or
   formally revises the playable envelope. Without this, the world target is
   undefined.

## 8. Limitations of this audit

- No Windows host, RTX 5050, 4K display, capture device or physical controller
  was available. Windows/4K/controller requirements are marked `BLOCKED` or
  `REQUIRES_FUNCTIONAL_VERIFICATION`, not passed.
- No Unity Profiler or GPU trace was captured. The performance bottleneck is
  unknown.
- Phase 4/5/6 test results are preserved from their reports; they were not re-run
  in this read-only audit. This audit did not modify the project to create new
  test evidence.
- Visual judgments use the delivered renders and selected captures, not a
  complete capture set for every region, character, UI state and cinematic.
- Audio files were inventoried and their use in code/scenes checked; they were not
  auditioned in a treated listening environment.
- No external GAMORA 2026 organiser brief or judging rubric was present. The
  audit uses Production Bible §H and `GAMORA_Compliance_Checklist.md` as the
  available compliance proxy.
- The project is not under Git. All state is filesystem state; hashes are the
  chain of custody.
- "Realistic" art direction is a written target, not a numerical test. The visual
  audit states the measurable budgets and the observed captures, and flags the
  subjective remainder for owner/art-director sign-off.

## 9. Document control

| Field | Value |
|---|---|
| Prepared by | NEXUS FORGE audit pass |
| Audit date | 3 December 2026 |
| Requirements audited | 329 |
| Verified | 36 |
| Outstanding | 293 |
| Phase 6 verdict | `PARTIALLY COMPLETE` (preserved) |
| Phase 7 started | No |
| Project assets modified | None |
| New files | This audit and its evidence/register companions only |
