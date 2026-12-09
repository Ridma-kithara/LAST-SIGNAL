# POST-P01 Full-Game Production Continuation Plan v1.0

| Field | Value |
|---|---|
| Record date | 2026-12-05 |
| Status | **PLANNING ONLY — P01-VIS complete as evidenced — P02–P23 NOT authorized** |
| Authority | Requirement dataset v1.5; Story Bible v1.5; Production Bible v1.4 (§A.6.2) / v1.3 (all other text); roadmap v1.2; owner gate v1.2 |
| Scope | One dependency-aware continuation plan to a complete, playable single-player story-mode survival game |
| Canon preserved | 214 km² total; 70.3 km² playable; 143.7 km² scenic/HLOD; ≈22 × 14 km; Mount Vessa 780 m; Unity 6 URP; high-end realistic AAA target |
| Boundary | No P02–P23 implementation, no approval invented, no canon change, no paid asset purchase, no overwrite of `Documentation/Final` |

This document is a plan, not an authorization. It does not edit the dataset,
the Bibles, the registers, the roadmap, the owner gate or any delivered file.
Every implementation batch below still requires its own owner authorization.

---

## 1. Authoritative versions and hashes

Verified on 2026-12-05 with `shasum -a 256`.

| Document | Version | SHA-256 | Role |
|---|---|---|---|
| Story Bible Part 1 | v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | Narrative canon (M1–M30, D12, endings, §L scenes) |
| Production Bible Part 2 | v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | Production source cited by dataset v1.5 |
| Production Bible Part 2 | v1.4 | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` | Supersedes v1.3 **only** for §A.6.2; all other text carried from v1.3 |
| Official asset register | v1.1 | `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` | Asset provenance and licence |
| Requirement dataset | v1.5 JSON | `fa71a2a1aadab860dd563641e70533c5ac772ab744ca32251edb7fb4ad001b6a` | 329-row authority |
| Requirement dataset | v1.5 CSV | `80bb15a91d883ef5d81ea59e119df59ae20ecbe79f6ce0f817dea6680ff1dacb` | Flat mirror |
| Production roadmap | v1.2 | `5c1ed74b358f8cf18e01737c76ab3a957783b5eec4d2409e210b447911b77aea` | P01–P23 ledger and 329-row register |
| Consolidated owner gate | v1.2 | `feef168739c97fb28247cac46b6e672990ef7eb47ae71661005bc8bcb957c6ac` | Latest owner-approved authorization state |
| P01 evidence report | v1.1 | `12e1ce0e92f1d8c47ee19bcbb8bb5f30cfa9d2623cede57af84b1a633c6a1534` | P01-VIS baseline |
| P01 reissue record | v1.0 | `427f665306b4f6051bdcbfb70df0297bc4e95ee0ce26c79cdc7968583c209418` | Exact five-row reissue |
| P01 manifest | v1.1 JSON | `bd0245633b7fbaf8008f8a0f468e7c2b57b98358842d6229dbbdeb8a7fb6b38a` | 181 entries, all verified |
| P01 manifest | v1.1 TXT | `32811971756682d37419d68c2e63cd71cc9fb5452458623823a6fe6d9cb30f3f` | 181 entries, all verified |
| P01 owner authorization | v1.0 | `48cb16342f517c9ac7111a8b9fa743d729685cf67a5c490a51066feb3c2dd4ee` | OD-4 sequencing |
| Full-game delivery requirement | v1.0 | `e6d7104d4187a7e369e5e33ff5a21abf0f2dfe2fce68c698c6ff7ac8b7fb68c3` | Owner scope record |
| Phase 6 scene | — | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` | Protected regression baseline |
| Phase 5 scene | — | `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141` | Protected regression baseline |
| Main menu scene | — | `3c135f6c9a80ad116dbc82932264b6c22f85fb5d1b5baf19167317f5f0c708d2` | Current boot scene (265 lines) |

Final-delivery folder: `Documentation/Final` contains **38 files** and is
preserved. The ten PDF/DOCX volumes are unchanged by P01-VIS. Key hashes:

| Final file | SHA-256 |
|---|---|
| `LAST_SIGNAL_Part_1_Story_Bible.pdf` | `8df98c334c819aa0c9e3aeee55f4b1e0c21a34d9889e9e0980349a9be8c33954` |
| `LAST_SIGNAL_Part_2_Production_Bible.pdf` | `4c1d718653283c854ff9e639f532245125eeb71a73e0a4feacbce430a9822147` |
| `LAST_SIGNAL_Complete_Master_Document.pdf` | `b059678acd73e108129962689ea89a6de2e70537d50adad52ded5518c3eb4ab3` |
| `LAST_SIGNAL_Master_Audit.pdf` | `47d1af5127c7c0fccf8775881c95bb7c66393f7aaaee996f6692a16e6963a13e` |
| `LAST_SIGNAL_Registers_and_Compliance.pdf` | `cdcc0581cc9db90c0aafbac9e7a2a1b463e6a5423b87361f14664e351ff7f3a6` |

**v1.3 versus v1.4 resolution.** v1.4 is a targeted correction of §A.6.2
(asset-constraint rule), recorded as CH-005 and approved by D9. It is the
authoritative text for §A.6.2 only. The dataset v1.5 still cites v1.3 in
`GOV-02`. This is a governance-reference defect, not a canon conflict. It must
be corrected by a later owner-authorized documentation reissue; this plan does
not edit it.

Environment: Blender `4.5.17 LTS`; Unity `6000.6.7f1`; URP `17.6.0`;
macOS-only build host. Build settings currently include `MainMenu`,
`Island_Phase4`, `AssetVerification`, `Island_Phase5`, `Island_Phase6` — the two
development-only scenes must be removed from the release build in P22.

---

## 2. Confirmed P01-VIS state

Accepted exactly as evidenced. Do not redo.

| ID | Status | Verified evidence |
|---|---|---|
| CHR-02 | `VERIFIED_COMPLETE` | 180-bone Humanoid, 30 finger bones, 9 canonical clips, 6 hit volumes, retargeting; Phase 5 validation 160/0; EditMode 89/89; PlayMode 35/35; built-player smoke exit 0 |
| CHR-03 | `VERIFIED_COMPLETE` | 40 facial shapes (15 visemes + 25 expressions); `FacialRigController`, `AudioLipSync`; PlayMode facial/lip-sync/animator tests pass |
| CHR-01 | `PARTIALLY_IMPLEMENTED` | LOD0 59,282 / LOD1 32,478 / LOD2 13,786 / LOD3 6,000 tris; 1.7351 m; 4 materials; 4K head / 2K body / 1K gear / 2K hair PBR; 0 Blender failures; built-player smoke 117 PASS / 0 FAIL |
| CHR-24 | `REQUIRES_OWNER_APPROVAL` | Shared `LAST SIGNAL/Character Surface` shader with ForwardLit, ShadowCaster, DepthOnly, DepthNormals; `_HairSheen`, `_WetGloss`, `_WornContrast`, `_LS_Wetness`, `_LS_Dread`; tested, not owner-approved |
| CHR-26 | `PARTIALLY_IMPLEMENTED` | Rowan has 4 LOD levels at the authored budgets; named-NPC models, rigs and LOD sets absent |

Dataset v1.5 counts: 329 rows; verified 51; outstanding 278
(VC 51, PI 89, NI 157, RVQU 23, RFV 2, BLOCKED 4, ROA 2, SNA 1).
P01-VIS is complete and closed as an execution pass. The remaining P01 rows are
not execution gaps in the P01-VIS evidence; they are one owner art decision, one
owner shader decision and one scope split.

---

## 3. Remaining P01 dependencies and resolution options

### 3.1 CHR-01 — Rowan realistic visual acceptance

**Verified gap.** Every G.2.1 numeric budget is met. The result is a
project-owned procedural approximation: tubular shirt silhouette, card-based
hair, authored iris/pupil caps, simplified hands and cloth. The teal artifact is
gone (0 teal pixels in six engine views), but the asset is not photoreal AAA.

**Option A — accept the current asset as the honest P01 deliverable.** Keep
`PARTIALLY_IMPLEMENTED`, label it "budget-complete, stylised approximation," and
close the AAA claim as a target-not-met until P21. This is honest but leaves the
hero character below the stated visual target for the whole campaign.

**Option B — dedicated hero-art pass (recommended).** One owner-authorized
sculpt/retopo/groom/cloth pass before P05, with measurable acceptance:

| Criterion | Measurable acceptance |
|---|---|
| Silhouette | Shirt and jacket read as separate layered garments from 3 m and 30 m; no tubular torso line in profile |
| Hair | Replace card hair with groom or hair-card clusters at ≥ 8 layers; no visible card edge at LOD0; 2K–4K strand/alpha maps |
| Eyes | Cornea, iris depth and pupil parallax; no flat cap; catchlight responds to key light |
| Hands | Five separate fingers with authored knuckle creases; grip pose holds multitool without interpenetration |
| Cloth | At least 3 authored folds per major seam; wet response visible under `_LS_Wetness` |
| Skin | Pore-level 4K albedo/normal/roughness; no plastic uniform specular |
| In-engine proof | 6 comparable captures (front, 3/4, profile, close face, hands, full body) at 1080p and 4K, same lighting rig as P01-VIS |
| Regression | Phase 5 160/0; EditMode 89/89; PlayMode 35/35; built-player smoke 0 failures; LOD budgets within G.2.1 |
| Owner sign-off | Written art acceptance naming the build hash and capture set |

Do not claim photoreal until the owner signs that table. If Option B is not
funded, Option A must be recorded explicitly and the AAA claim removed from the
character row, not softened in prose.

### 3.2 CHR-24 — shared hair/cloth shader approval

**Verified state.** The shader exists and is regression-tested but not approved
as the shared hair/cloth shader. It implements wet/worn weather globals and four
URP passes.

**Owner decision required.** Approve as the shared shader, or require revision.
Recommended approval conditions:

1. Hair and gear use the shared shader; body and head may remain URP Lit.
2. Wetness and dread globals are driven only by `IslandWeather`; no per-material
   overrides.
3. ShadowCaster and DepthNormals passes remain present (needed by cinematics and
   SSAO).
4. A 3-material reference scene (hair, cloth, gear) is captured wet/dry/worn and
   signed.
5. Shader stripping and variant count are recorded for the P22 build.

If rejected, the fallback is URP Lit plus a dedicated hair shader; that is a new
scope item and must be authorized, not smuggled into P01.

### 3.3 CHR-26 — Rowan LODs versus named-NPC LODs

**Verified state.** Rowan's four levels meet budget. Named-NPC models, rigs and
LOD sets do not exist (CHR-08 to CHR-21 are `NOT_IMPLEMENTED`, assigned to P05).

**Resolution.** Split the row without pretending it is complete:

- `CHR-26a` Rowan LOD set — close on existing evidence after owner reissue.
- `CHR-26b` Named-NPC LOD sets — move to P05 and close only when CHR-08 to
  CHR-21 exist.

This requires a controlled dataset reissue (v1.6) if the owner accepts the split.
Until then `CHR-26` stays `PARTIALLY_IMPLEMENTED`. Do not mark it complete.

---

## 4. Logos inspection and proposed startup sequence

### 4.1 What exists

| Identity | Folder | Exports | Animation | Palette (dark / light) | Official owner mark |
|---|---|---|---|---|---|
| RK VANTAGE GAMES (studio) | `Logos/Studio_RK_Vantage` | 11 PNGs: 4K/1080p dark & light, 3200×1240 transparent, 1024 & 1400×1240 marks, 4K cinematic still | `RK_VANTAGE_LogoReveal.mp4` 1920×1080, 5.0 s; `.blend`; preview GIF | `#C8A24A` / `#F2EDE2`; `#A67C1E` / `#0B1A24` | **No** |
| NEXUS FORGE (team) | `Logos/Team_Nexus_Forge` | 11 PNGs, same set | `NEXUS_FORGE_LogoReveal.mp4` 1920×1080, 5.0 s; `.blend`; preview GIF | `#FF6B2C` / `#59C7D8`; `#D9501B` / `#137D92` | **No** |
| LAST SIGNAL (game) | `Logos/Game_LastSignal` | 15 PNGs including presentation, glyph, transparent, 4K/1080p; `.ico`, `.icns`, 9-size iconset | `LAST_SIGNAL_LogoReveal.mp4` 1920×1080, 3.2 s (96 f @ 30 fps); `.blend`; frames; GIF | Game mark | **No** |

`Logos/README.md` and `Logos/branding_manifest.json` state that all three are
original project-created stand-ins; no official RK/NEXUS mark has been supplied.
Font: `Logos/Fonts/LastSignalDisplay-Bold.ttf` with its licence.

**Findings**

1. The marks are high quality and sufficient for a professional startup, but
   they are **not official owner marks** and must never be described as such.
2. No logo audio exists anywhere under `Logos` — both idents are silent today.
3. Unity has only `LAST_SIGNAL` branding imported
   (`Resources/Branding/LAST_SIGNAL_Logo.png` etc.). RK and NEXUS sprites are not
   imported.
4. `LogoReveal.cs` is implemented and PlayMode-tested, but it is **not wired into
   the boot flow**. `MainMenuController` shows the LAST SIGNAL logo directly and
   never plays a studio or team ident.
5. The menu footer still says `PHASE 5 · LIVING ISLAND` while the default island
   scene is `Island_Phase6`; the boot scene also loads no ident sequence. Both are
   presentation defects, not canon defects.
6. Official marks are gated externally. The parameterised pipeline
   (`reveal_manifest.json`: "re-run with `--logo <path>`") means an official mark
   can replace a sprite without redesign.

### 4.2 Proposed sequence

| Time | Beat | Source | Motion / sound |
|---|---|---|---|
| 0.0–0.5 | Black, no UI | — | Silence except room tone |
| 0.5–5.5 | **RK VANTAGE GAMES** | `STUDIO_RK_VANTAGE_Logo_dark_4K.png` (contain) | 0.9 s fade-up, 1.06→1.00 settle, soft gold glow, 1.6 s hold, 0.7 s fade; original 2–3 s gold-tone sting |
| 5.5–5.9 | Dip to black | — | 0.4 s |
| 5.9–10.9 | **NEXUS FORGE** | `TEAM_NEXUS_FORGE_Logo_dark_4K.png` (contain) | Same timing curve, different motion accent (forge spark/orange-cyan), distinct sting |
| 10.9–11.4 | Fade into main menu | Main menu canvas | 0.5 s; menu ambience rises; LAST SIGNAL logo already present |

Total ≈ 11.4 s on first launch. The 5.0 s MP4s are delivery/marketing sources;
the runtime should use the 4K transparent/static PNG with `LogoReveal` so no
video decoder or new package is required before P16. If the owner later wants
the exact MP4 motion, adopt `VideoPlayer` in P16 under TEC-09 and keep the PNG
path as fallback.

**Rules**

1. Identities stay separate: different palettes, different backgrounds (navy vs
   charcoal), different stings, no shared lockup, no co-branded card, no
   cross-fade that implies one company.
2. Never crop a mark. Use contain within an 80% safe area at 16:9; pillarbox on
   16:10/21:9; 4K source on 4K displays; CanvasScaler match 0.5.
3. First launch plays the full sequence; later launches skip after 1.5 s unless
   Settings → "Show startup logos" is on. Respect existing
   `SettingsService.SkipIntros`.
4. Any input (mouse, keyboard, gamepad) skips; no skip lockout; skipping goes
   straight to the menu, never into gameplay.
5. No strobe, no rapid flashes; motion-reduction setting reduces scale travel and
   glow to a static fade.
6. The startup carries no dialogue, so no subtitles are required; captions are
   not applicable. The menu itself must remain fully navigable by keyboard and
   gamepad.
7. If official marks arrive, swap only the two sprites and their stings; do not
   redesign the sequence or rebrand the game.
8. Runtime assets go to `Resources/Branding/Studio/` and `Resources/Branding/Team/`
   with the `.blend`, `.mp4`, SVG and 4K PNGs retained as delivery sources.

**Acceptance.** Fresh build on macOS at 1080p and 4K: both idents play in order,
marks are sharp and uncropped, audio stings are present and level-matched, any
input skips to menu, second launch skips automatically, `SkipIntros` suppresses
both, and no GC spike or frame drop below 60 fps during the sequence.

**Requirement mapping.** This is `UAC-01` (boot sequence and main menu), batch
P17 in roadmap v1.2. Because it has no campaign dependency and materially
improves every build, it is proposed as an optional early slice `B1a` alongside
P01 closure, subject to explicit owner authorization. It is not a new
requirement row and does not authorize P17.

---

## 5. New Game opening plan

The opening must answer six questions without a text dump: who, what, where,
why, objective, how. Canon sources: Story Bible v1.5 M1 (`§G`, DEAD AIR) and
Production Bible v1.4 §K.2 (C01 The Fall).

### 5.1 Flow

`Launch → idents → main menu → NEW GAME → new-game/difficulty options (authoritative §B.14 set, no invented options) → C01 The Fall (2:10) → control handoff in the flooding cockpit → M1 DEAD AIR → C02 The Island (0:45) → M2`

No loading screen between C01 and M1: they share the cockpit set. One fade is
permitted at the underwater-to-beach cut; no fade should cover the handoff.

### 5.2 C01 beat sheet (canon §K.2.2)

| Shot | Time | Camera | Content | Production requirement |
|---|---|---|---|---|
| 1 | 0:20 | Exterior wide | Aircraft in squall, coast below | Aircraft hero prop; storm/cloud layer; coastline LOD; no dialogue exposition |
| 2 | 0:15 | Cockpit handheld | Rowan and Maren; instruments failing | Cockpit set; Rowan rig; Maren model/rig (CHR-12); instrument animation |
| 3 | 0:25 | Cockpit close | Maren's decision; Rowan's objection | Facial animation (CHR-03), Maren VO, subtitle |
| 4 | 0:20 | Exterior tracking | Descent through cloud | Camera rig; volumetric cloud; wing/engine damage |
| 5 | 0:30 | Interior chaos | Impact sequence, water | Scripted destruction; water rise; camera shake with motion-reduction option; no gore |
| 6 | 0:20 | Underwater slow | Rowan pulled free | Underwater post-process; Maren hand on frame; last shot hands control |

The 45 s first-person cockpit crash is shots 2, 3 and the cockpit portion of 5,
with no cutaways (canon M1). C01 is **real-time in-engine** per §K.2.4, using a
hero aircraft prop with a scripted destruction pass, URP water with a scripted
rise, and a separate cockpit set matched to the M1 playable cockpit by camera and
lighting. The existing 19 MB prologue teaser MP4 is marketing material and must
not be substituted for C01.

### 5.3 Control handoff and M1 tutorial ladder

| Beat | Player action | Mechanic taught | Guidance |
|---|---|---|---|
| 1 | Wake, look around | Look/aim; interactable faint glow | No HUD; diegetic glow only |
| 2 | Release harness | Interact | Context prompt when looked at |
| 3 | Surface, breathe | Move/swim | Audio cue; no timer |
| 4 | See Maren through canopy | Dialogue, subtitle | Maren VO; speaker name |
| 5 | Jammed door: wedge flotation seat, pull release | Physics-flavoured interact; no fail state | Slower solution only; hint after 20 s |
| 6 | Reach beach | Third-person movement, sprint, crouch | Camera swap tutorial at first safe ground |
| 7 | Treat forearm, stabilise ribs | Inventory → bandage → apply; pain vignette | One prompt; inventory opens contextually |
| 8 | Scavenge three wreck nodes | Search/inspect; multitool, flare, safety card (optional) | Node glow; card teaches inspection |
| 9 | Choose shelter: fuselage or dune hut | Survival choice; both viable | No "wrong" marker; tide warning if fuselage |
| 10 | Nightfall walk to high ground | Navigation by landmark/compass | Tower light is the landmark |
| 11 | Tower light blinks once; beacon static; Noor fragment (2.1 s) | Listen/inspect | Subtitle for fragment; Rowan: "That's not possible." |
| 12 | "Find shelter before dark" surfaces | Mission objective | Diegetic objective card at the nightfall beat (canon M1 ending) |

**Guidance rules**

1. Diegetic affordance first (glow, sound, NPC gesture); HUD second; modal text
   never, unless the player is stalled for a measured threshold.
2. Objectives name a place and a reason, not a bare waypoint: "Reach the beach —
   the tide is coming in," "Find shelter before dark."
3. Exploration stays open: the beach has at least two routes; the shelter choice
   is genuine; the safety card and optional nodes are never mandatory.
4. The first objective ("Escape the cockpit") is physical, immediate and
   unmissable; it teaches the interaction grammar before any map or menu.
5. Context-sensitive help is one line, dismissible, and never pauses the game
   except in the pause menu.
6. Accessibility parity from day one: every audio cue has a visual equivalent;
   every line has a subtitle; motion reduction covers shake and camera sway.

### 5.4 Missing narrative material and canon-consistent proposals

The Bible already supplies Maren's four lines, Rowan's two lines, the 2.1 s Noor
fragment and the tower-light beat. Missing for production:

1. Line-level dialogue for C01 shots 1, 2, 4 and 5. Proposed, **for Narrative
   Lead approval only**, all restating established facts:
   - Maren: "Squall's on us. Hold on." (storm, canon)
   - Rowan: "The beacon's not answering." (beacon dead, canon)
   - Maren: "Then we put down and I'll fix it." (his decision to return for it)
   - Maren: "On my count. Not yet." (canon line)
   - Rowan: "Maren — the door —" (canon door jam)
   These add no lore, no Array explanation and no Noor identification.
2. Maren voice casting and performance brief; he must sound competent, not
   disposable (canon K.2.3).
3. Maren body/rig and scene presence (`CHR-12`), P10.
4. Aircraft hero prop, cockpit set and destruction pass (P10 art/prop work).
5. No new narrative content is required for the opening. Do not invent the
   Array, the cause of the crash, or Noor's fate here.

### 5.5 Presentation, skip and accessibility

- **Real-time, not pre-rendered.** C01 is in-engine. Pre-rendered fallback only
  with owner approval if the target envelope cannot hold the destruction and
  water pass.
- **Skip:** C01 skippable only after first viewing (canon); skip jumps to the
  cockpit handoff, never past M1. Replay available from an Extras/Cinematics
  entry (ties to `UAC-28`), without changing story state.
- **Subtitles:** on by default for all VO, speaker-coloured, adjustable size and
  background; captions for non-speech cues (water, impact, static).
- **Accessibility:** no strobe; shake reduction; FOV and motion options; hold vs
  toggle; full remap; visual cues for the beacon and tide.
- **Performance:** C01 is the first frame-budget stress test; it must hold the
  §N 60 fps target on the competition envelope and degrade by quality tier, not
  by cutting story beats.

---

## 6. Story cinematics mapped to the campaign

Authoritative inventory: Production Bible §K.1. Total ≈ 21.6 min, ≈4.4% of the
486-minute campaign. All are in-engine. None is implemented in Unity today;
only the teaser, storyboard and placeholder text cards exist. `TEC-09`
(Timeline/Cinemachine) is `NOT_IMPLEMENTED`, so the cinematic pipeline is a P16
prerequisite for the later films, while C01 is built inside P10's mission set.

| ID | Title | Dur | Trigger | Purpose | Characters / environment | Required craft | Skip |
|---|---|---|---|---|---|---|---|
| C01 | The Fall | 2:10 | New game | Establish Rowan, Maren, crash, island; teach that not everything is explained | Rowan, Maren; aircraft, squall, cockpit, water | Hero aircraft + destruction, cockpit set, water rise, Maren rig/VO, Rowan facial | No first, yes after |
| C02 | The Island | 0:45 | M1 end | Scale reveal; the island as a place, not a level | Rowan; coast, ridge, tower | Wide terrain/HLOD, lighting, wind | Yes |
| C03 | Tideline | 0:50 | M5 entry | Show community and stakes | Rowan, Tideline cast | Crowd staging, props, ambience | Yes |
| C04 | The Pulse | 0:40 | M10 mid | Teach the Hard Pulse from inside; no cutaway | Rowan; interior | Lights, HUD death, silence mix, dust | **No** |
| C05 | The Choir | 0:55 | M16 entry | Introduce the Choir as people with ritual, not monsters | Choir, Cantor; Hollows | Lanterns, faces, mask, diegetic song | Yes |
| C06 | The Reunion | 1:40 | M26 entry | Pay off the emotional line | Rowan, key cast | Performance, close-ups, score | Yes |
| C07 | The Ledger | 1:20 | M28 mid | Reveal the record; hold faces | Rowan, antagonist | Dialogue, documents, lighting | Yes |
| C08 | The Window | 0:35 | D12 open | Transition into the endgame | Rowan; Tower | Tower interior, storm | Yes |
| C09 | The Long Night | 0:50 | M29 start | Calm before the final act | Rowan, allies | Night lighting, quiet | Yes |
| C10 | The Burst | 1:10 | M30 Part C | Climax; the signal fires | Rowan; Tower/array | VFX, destruction, sound | **No** |
| C11 | Clear Sky | 2:00 | Ending | Resolve the signal | Rowan, cast | Ending-specific staging | Yes |
| C12 | Black Box | 2:00 | Ending | Resolve the record | Rowan, cast | Ending-specific staging | Yes |
| C13 | Open Channel | 2:20 | Ending | Resolve the community | Rowan, cast | Ending-specific staging | Yes |
| C14 | Standing Watch | 2:20 | Ending | Resolve the vigil | Rowan, cast | Ending-specific staging | Yes |
| C15 | Act I transition | 0:30 | M6 end | Time and mood | Island; dawn, Tideline smoke | Wordless, equipment/injuries visible | Yes |
| C16 | Act II transition | 0:30 | M12 end | Time and mood | Dam, spillway, rain | Water, concrete hum | Yes |
| C17 | Act III transition | 0:30 | M18 end | Time and mood | Hollows, lanterns | Drip, low resonance | Yes |
| C18 | Act IV transition | 0:30 | M28 end | Time and mood | Tower at dusk, lights | Wind, cable hum | Yes |

**Rules that constrain the whole list**

1. No cinematic that could be a playable moment (§K.0). Prefer scripted events
   inside gameplay for the pulse, weather, radio tuning, wildlife encounters and
   environmental storytelling.
2. C04 and C10 are non-skippable by design; every other film is skippable.
3. Every film has subtitles, captions, a skip path and a replay path that does
   not alter state.
4. Act transitions contain no dialogue and no new information; the player's
   current equipment and injuries remain visible.
5. The endings write the ending flag before the film plays; skipping never loses
   the flag (`B18-AC-06`).

**Scripted-event opportunities that should not become cutscenes:** the beacon
tone and Noor fragment (M1), the first tower blink, the Hard Pulse outside C04,
storm and tide changes, radio tuning and carrier acquisition, the frame console
first power-on, the Choir song continuing into gameplay, the Warden patrol
sighting, and the final transmission. These belong in mission runtime, not §K.

---

## 7. Complete roadmap

Roadmap v1.2 has 23 prompts: P01–P22 implementation, P23 external verification.
278 dataset rows are outstanding.

| Phase | Outstanding | Notes |
|---|---|---|
| 7A | 34 | Cast, world species, tools, UI seam |
| 7B | 87 | World, missions, story, cinematics data |
| 7C | 64 | Equipment, enemies, survival, systems |
| 8A | 17 | Visual upgrades, owner approval, functional verification |
| 8B | 12 | Environment visual upgrades |
| 8C | 12 | Character/wildlife visual upgrades |
| 9 | 41 | UI, audio, technical, accessibility |
| 10 | 7 | Performance/platform, 3 external blockers |
| OWNER | 3 | Radio, scope, A-2 policy |
| EVIDENCE | 1 | Organiser brief unavailable |
| — | 0 | 36 verified system rows |

| Prompt | Title | Rows | P0/P1/P2 | Batch |
|---|---|---|---|---|
| P01 | Rowan and shared character foundation | 5 | 3/2/0 | B1 |
| P02 | Canon world scale, streaming and survey foundation | 8 | 4/3/1 | B2 |
| P03 | Coast, water and traversal seam | 3 | 0/3/0 | B2 |
| P04 | Survival, equipment and utility crafting core | 21 | 1/12/8 | B3 |
| P05 | Principal cast and enemy art block | 14 | 8/2/4 | B3 |
| P06 | AI navigation, Warden/Harrow/Choir actors | 6 | 3/3/0 | B3 |
| P07 | Combat, stealth, weapons and tool upgrades | 12 | 5/5/2 | B3 |
| P08 | Wildlife behaviour and yield program | 15 | 0/9/6 | B3 |
| P09 | Region terrain, landmarks and interiors block | 14 | 10/4/0 | B4 |
| P10 | Act I opening: Wreck Coast, Tideline, M1–M5 | 18 | 11/6/1 | B4 |
| P11 | Dialogue, voice, trust and social simulation seam | 13 | 6/4/3 | B4 |
| P12 | Act II: M6–M14, mission runtime and relay data | 17 | 15/2/0 | B5 |
| P13 | Act III: M15–M22 | 8 | 8/0/0 | B5 |
| P14 | Act IV: M23–M28 and the Ledger Core | 7 | 5/2/0 | B5 |
| P15 | Act V, D12, endings and campaign closure | 21 | 14/6/1 | B5 |
| P16 | Audio architecture and cinematics | 12 | 7/4/1 | B6 |
| P17 | UI/UX, HUD, journal, menus and difficulty | 22 | 6/14/2 | B6 |
| P18 | Accessibility A-01–A-17 and input remapping | 12 | 6/6/0 | B6 |
| P19 | Technical architecture, streaming, build and CI | 8 | 1/4/3 | B7 |
| P20 | Environment art, lighting, water and VFX | 13 | 7/6/0 | B7 |
| P21 | Character, wildlife, prop and animation polish | 15 | 4/10/1 | B7 |
| P22 | Performance measurement and release verification | 9 | 5/2/2 | B8 |
| P23 | External Windows/RTX/4K/controller verification | 3 | 1/2/0 | B8 |

**Hard constraints**

- **P12–P15 are one Campaign Program.** The 36-node cycle (M6–M31, D12, four
  endings, `TUL-03`, `TUL-07`–`TUL-11`, `STO-04/09/11`, `ENV-04`) closes only at
  the end of P15. Intermediate work is `IMPLEMENTED_PENDING_PROGRAM_CLOSURE`.
- **P22–P23 are one seam.** `TEC-14` and `TEC-15` are a 2-node SCC. P22 may
  record `IMPLEMENTED_PENDING_EXTERNAL_VERIFICATION`; only the P23 comparison
  can close them. `TEC-16` and `TEC-24` stay `BLOCKED` without external hosts.
- **GOV-09 / TUL-23** (official Fab Military Radio) is an owner purchase decision.
  The in-project radio is a CC0 prototype and must not be described as official.
- **GOV-13 / A-2** (canon world scale) needs the formal A-2 transcription and the
  corrected/waived inverted dependency row. P02 does not re-decide scale.
- **Realism and schedule warning.** A 214 km² photoreal island with a 30-mission
  campaign, full cast, 18 cinematics, full voice, 17 accessibility requirements
  and Windows/4K verification is a multi-year content effort at production
  density. The 24-week baseline cannot deliver it without a larger team/budget or
  a formally descoped envelope approved by the owner. The plan must not lower the
  AAA target silently; it must surface the choice.

---

## 8. Consolidated implementation batches

Eight batches, dependency-correct, each stopping for owner review.

| Batch | Roadmap prompts | Theme | Safe to group? | Entry condition |
|---|---|---|---|---|
| **B1** | P01 + optional B1a | Close character foundation; optional startup idents (UAC-01) | Yes, except CHR-01/CHR-24 owner decisions | Owner signs three P01 dispositions; optional B1a authorization |
| **B2** | P02–P03 | Canon world scale/streaming; coast, water, traversal | Yes — P03 depends on P02, no other branch | GOV-13 A-2 formally recorded; B1 exit signed |
| **B3** | P04–P08 | Survival/equipment/crafting; cast art; AI; combat/stealth; wildlife | Partly — P05 art can run with P04, but P06 needs P05 and P04; P07 needs P06 | B2 exit signed; cast art budget approved |
| **B4** | P09–P11 | Regions/landmarks; Act I opening (C01, M1–M5); dialogue/trust | Yes — P10 needs P09 terrain and P05 cast; P11 needs P10 | B3 exit signed; C01 cockpit/aircraft assets scheduled |
| **B5** | P12–P15 | Acts II–V, D12, four endings — one Campaign Program | Must group; cannot split | B4 exit; campaign content lock; one owner authorization for the program |
| **B6** | P16–P18 | Audio/cinematics (C02–C18); UI/startup/menus; accessibility | Yes — P17 depends on P16 for audio hooks; P18 depends on UI | B5 campaign closure; voice/audio budget approved |
| **B7** | P19–P21 | Tech architecture/streaming/build/CI; environment art/lighting/VFX; character/wildlife/prop polish | Partly — P19 can run alongside P20/P21; art polish needs B6 UI/audio stable | B6 exit; performance baseline from B5 |
| **B8** | P22–P23 + packaging | Performance/release candidate; external verification; final delivery package | Yes, as a release gate | B7 exit; Windows/RTX/4K/controller host available for P23 |

**B1a — startup ident (optional early slice).** Scope only `UAC-01`'s ident part:
import RK/NEXUS 4K sprites, wire the two-step `LogoReveal` sequence, add stings,
settings toggle and tests. It uses no campaign system and no new package. It does
not authorize the rest of P17. Recommended because every subsequent build then
has a professional first impression. If the owner prefers strict roadmap order,
defer to B6/P17 with no other change.

**What must not be grouped**

- CHR-01 visual acceptance with implementation work: the owner decision gates it.
- CHR-24 shader approval with a shader rewrite: approval and revision are
  different outcomes.
- P12–P15 with any other batch: the campaign is one seam.
- P23 with P22: external evidence cannot be produced on the Mac.
- A build or isolated PlayMode run with end-to-end verification: they are not
  evidence of a complete game.

---

## 9. Requirements, dependencies and approvals per batch

Exact row IDs from roadmap v1.2 B.3. Approvals are owner decisions, not
implementation.

### B1 — P01 closure (5 rows) + optional B1a

- Rows: `CHR-01`, `CHR-02`, `CHR-03`, `CHR-24`, `CHR-26`.
- Already closed: CHR-02, CHR-03.
- Open: CHR-01 (owner art), CHR-24 (owner shader), CHR-26 (scope split).
- Approvals: CHR-01 accept-or-rebuild; CHR-24 approve-or-revise; CHR-26 split
  reissue; optional B1a authorization.
- B1a rows: `UAC-01` (ident portion only), depends on `UAC-02` acceptance
  evidence, which exists in the working menu but is not signed.
- Exit: owner decision record + (if accepted) controlled dataset reissue v1.6
  for CHR-26 only; P01 evidence unchanged.

### B2 — P02–P03 (11 rows)

- P02: `ENV-01`, `ENV-02`, `ENV-03`, `ENV-13`, `ENV-31`, `SUR-26`, `UAC-07`,
  `TEC-03`.
- P03: `ENV-17`, `ENV-25`, `ENV-26`.
- Dependencies: `GOV-13`/A-2 recorded; `TEC-04` verified; current 260 m slice
  replaced by streaming world.
- Approvals: owner authorization for P02 and P03; formal A-2 transcription;
  corrected `GOV-13` dependency row.

### B3 — P04–P08 (68 rows)

- P04 (21): `EQP-01`–`EQP-04`, `EQP-10`, `SUR-03/05/06/08/09/10/11/12/13/15/16/18/21/25/30`, `TUL-21`.
- P05 (14): `CHR-08`–`CHR-11`, `CHR-13`–`CHR-21`, `ENM-12`.
- P06 (6): `ENM-01`, `ENM-02`, `ENM-03`, `ENM-10`, `TEC-10`, `TEC-17`.
- P07 (12): `CHR-25`, `EQP-06`, `EQP-07`, `ENM-06`–`ENM-08`, `TUL-04`, `TUL-16`–`TUL-19`, `TUL-25`.
- P08 (15): `WLD-01`–`WLD-11`, `WLD-15`, `ENM-14`, `SUR-14`, `SUR-29`.
- Dependencies: P05 cast needs P01 rig; P06 needs P05 + P04; P07 needs P06;
  P08 needs P07 tools and P02 world.
- Approvals: cast art budget; combat/stealth design lock; wildlife yield lock;
  `GOV-09`/`TUL-23` radio decision (owner purchase or prototype acceptance).

### B4 — P09–P11 (45 rows)

- P09 (14): `ENV-05`, `ENV-08`–`ENV-12`, `ENV-14`, `ENV-15`, `ENV-18`–`ENV-22`, `ENV-27`.
- P10 (18): `STO-01`, `STO-05`, `STO-08`, `STO-17`, `CHR-12`, `EQP-05`,
  `ENV-06`, `ENV-07`, `ENV-30`, `TUL-02`, `MIS-01`–`MIS-05`, `UAC-05`,
  `UAC-24`, `UAC-25`.
- P11 (13): `STO-06`, `STO-07`, `STO-10`, `CHR-22`, `CHR-23`, `ENM-04`,
  `ENM-13`, `ENM-15`, `SUR-24`, `TUL-05`, `TUL-26`, `UAC-11`, `UAC-21`.
- Dependencies: P10 needs P09 terrain, P05 cast (Maren CHR-12), P03 water;
  C01 needs aircraft prop, cockpit set, Rowan rig (ready), Maren rig.
- Approvals: C01 line-level dialogue (Narrative Lead); Maren casting; P10
  opening scope; B1a or P17 decision for idents.

### B5 — P12–P15 (53 rows) — Campaign Program

- P12 (17): `ENV-16`, `TUL-03`, `TUL-07`, `TUL-12`, `MIS-06`–`MIS-14`,
  `MIS-36`, `MIS-37`, `MIS-40`, `UAC-10`.
- P13 (8): `MIS-15`–`MIS-22`.
- P14 (7): `TUL-11`, `MIS-23`–`MIS-28`.
- P15 (21): `STO-02`–`STO-04`, `STO-09`, `STO-11`–`STO-13`, `STO-16`,
  `EQP-08`, `ENM-05`, `ENM-09`, `ENV-04`, `TUL-08`–`TUL-10`, `MIS-29`–`MIS-31`,
  `UAC-12`, `UAC-28`, `ACC-16`.
- Dependencies: all prior batches; campaign data lock; save schema frozen.
- Approvals: one owner authorization for the rolling program; ending design
  sign-off; `ACC-16` accessibility sign-off.

### B6 — P16–P18 (46 rows)

- P16 (12): `CHR-27`, `WLD-13`, `ENM-11`, `UAC-17`, `UAC-19`, `UAC-20`,
  `UAC-22`, `UAC-26`, `UAC-27`, `TEC-09`, `TEC-11`, `TEC-18`.
- P17 (22): `STO-15`, `SUR-22`, `SUR-23`, `SUR-28`, `MIS-34`, `MIS-38`,
  `MIS-39`, `UAC-01`–`UAC-04`, `UAC-08`, `UAC-13`–`UAC-16`, `UAC-29`,
  `ACC-01`–`ACC-03`, `ACC-06`, `ACC-08`.
- P18 (12): `UAC-23`, `ACC-04`, `ACC-05`, `ACC-09`–`ACC-15`, `ACC-17`, `TEC-07`.
- Dependencies: campaign present for C02–C18; audio/voice budget; Timeline,
  Cinemachine and Input System packages installed under TEC-09/TEC-07.
- Approvals: voice casting and 2,750-line budget; music budget; accessibility
  acceptance; startup ident final approval.

### B7 — P19–P21 (36 rows)

- P19 (8): `TEC-08`, `TEC-19`, `TEC-20`, `TEC-23`, `TEC-25`–`TEC-27`, `TEC-29`.
- P20 (13): `ENV-33`, `ACC-07`, `TEC-13`, `VIS-02`–`VIS-08`, `VIS-12`,
  `VIS-13`, `VIS-18`.
- P21 (15): `CHR-04`, `CHR-07`, `EQP-09`, `TUL-24`, `UAC-30`, `UAC-31`,
  `VIS-01`, `VIS-09`–`VIS-11`, `VIS-14`–`VIS-17`, `VIS-19`.
- Dependencies: B6 stable UI/audio; performance baseline; art direction lock.
- Approvals: final art direction sign-off; build/CI policy.

### B8 — P22–P23 (12 rows) + packaging

- P22 (9): `MIS-35`, `TEC-14`, `TEC-21`, `TEC-22`, `TEC-28`, `TEC-30`,
  `VIS-20`, `VIS-21`, `TEC-31`.
- P23 (3): `TEC-15`, `TEC-16`, `TEC-24`.
- Dependencies: P22 macOS evidence before P23; Windows/RTX/4K/controller host.
- Approvals: release candidate sign-off; external verification host; final
  delivery folder backup and manifest.

**Owner queue outside batches:** `GOV-09` (radio purchase), `TUL-23` (official
radio), `GOV-12` (organiser brief, unavailable), `GOV-13` (A-2 transcription and
dependency correction), and the Production Bible v1.3→v1.4 dataset reference
correction.

---

## 10. End-to-end verification plan

A build succeeding or a single PlayMode test passing is **not** evidence that the
game is complete. The final proof is a scripted end-to-end campaign run on the
packaged build, plus targeted system tests.

| Stage | Test | Pass criteria | Evidence |
|---|---|---|---|
| V0 | Build integrity | Clean macOS build from a clean Library; no errors; no unaudited warnings; dev scenes excluded | Build log, SHA-256, size |
| V1 | Launch and idents | RK → NEXUS → menu in order; sharp, uncropped, audible; skip works; second launch skips | 1080p + 4K capture, input log |
| V2 | Main menu | New, Continue (disabled without save), Load, Settings, Credits, Quit; keyboard/gamepad; persistence | Menu test log, screenshots |
| V3 | New Game + C01 | C01 plays 2:10; 6 shots; first-person crash; skip only after first view; handoff into cockpit | Capture, subtitle check |
| V4 | Gameplay entry + M1 | Escape cockpit, beach, treat, scavenge, shelter, tower light, Noor fragment; tutorials fire once; no soft-lock | M1 completion log |
| V5 | Campaign M1–M30 + D12 | Every mission startable, completable, no blocked objective; branch flags persist; 36-node seam closes | Full campaign log, save per act |
| V6 | Systems | Survival, inventory, crafting, tools, combat/stealth, AI, wildlife, weather, radio, frame console, map | System test matrix |
| V7 | Story events and C01–C18 | Each film triggers once, correct state, skippable per rules, C04/C10 non-skippable; transitions show equipment/injuries | Cinematic log |
| V8 | Save/exit/continue | Save at checkpoints, quit, relaunch, continue; no save during cinematic; ending flag written before film | Save/load matrix |
| V9 | Final mission and endings | All four endings reachable; flags correct; credits and post-credits; replay does not corrupt | Ending matrix |
| V10 | Performance, platform, accessibility | 1080p Medium 60 fps on envelope; 10-min soak; accessibility A-01–A-17; subtitles/captions; controller | Profiler, soak log, accessibility checklist |
| V11 | Packaging and manifest | Instructions, source, Blender sources, logo/cinematic sources, verification report, SHA-256 manifest | Delivery manifest |

**Evidence rules**

1. Every stage runs on the packaged build at least once, not just in the editor.
2. The full campaign run is one continuous session per act, with saves at act
   boundaries; a teleport/debug skip invalidates that act's evidence.
3. A failure blocks the claim for that stage; partial passes are recorded as
   partial, never rounded up.
4. Windows and 4K are only claimed when a real host produces the evidence.
5. The final report states exactly which stages passed, which were external and
   which remain blocked.

---

## 11. Final delivery assessment

**Current position.** The documentation set is delivered and internally
consistent. The Rowan character foundation is verified to its technical budgets,
with an honest visual caveat. The game is **not** complete.

| Area | State |
|---|---|
| Documentation | Five volumes, PDF + DOCX, hashes verified; 38 files in `Documentation/Final` |
| Character foundation | CHR-02/CHR-03 complete; CHR-01 partial; CHR-24 awaiting approval; CHR-26 Rowan LODs only |
| Playable content | M1/M2 playable; M3–M6 authored as data; 36 objectives total; no campaign beyond M6 |
| World | 260 m × 260 m slice, 48 m max height; canon 214 km² / 70.3 km² playable not built |
| Systems | Movement, camera, interaction, survival, inventory, crafting, save/load, radio, weather, time, wildlife data; **no combat, enemy AI, full audio, Timeline/Cinemachine, cinematics, full UI** |
| Logos | Original stand-ins; no official marks; not wired into boot; no idents audio |
| Cinematics | Teaser + storyboard only; C01–C18 not produced; placeholder text cards |
| Build | macOS slice builds and passes smoke; no Windows run; no 4K/RTX/controller verification |
| Canon | Preserved; no changes made |

**Eventual final deliverables (not yet produced):**

1. Playable macOS build and runtime files.
2. Windows build and verification when a host is available.
3. Unity 6 project source and dependency manifest.
4. Original Blender sources (character, props, logos, cinematics).
5. Player instructions and controls.
6. Story and production documentation (preserved set).
7. Logo animation source and runtime assets.
8. Cinematic source and runtime content.
9. End-to-end campaign verification report (V0–V11).
10. Final SHA-256 manifest of the delivery.

**Delivery rules.** Back up `Documentation/Final` before any packaging step. Do
not overwrite a delivered PDF/DOCX without a verified backup and an owner
decision. Do not present the documentation as the game. Do not mark the campaign
complete until V5, V8 and V9 pass on the packaged build.

**Honest risk statement.** The largest risks are not technical debt in the
current slice; they are content volume (canon-scale world, 30 missions, full
cast, 2,750 voice lines, 18 cinematics, four endings) and the visual gap between
the procedural hero asset and a photoreal AAA target. Both require owner
decisions on budget/schedule or a formal descope. Neither is solved by more
prompts.

---

## 12. Single recommended next owner decision

**Sign one P01 residual decision record (D17) and authorize B1 (plus optional
B1a).** Recommended dispositions:

1. **CHR-01 — authorize the hero-art pass (Option B)** with the measurable
   acceptance table in §3.1, rather than accepting a stylised hero as final. If
   the pass is not funded, record Option A explicitly and remove the AAA claim.
2. **CHR-24 — approve the shared `Character Surface` shader** subject to the five
   conditions in §3.2; do not reopen P01-VIS.
3. **CHR-26 — approve the split**: close Rowan's four LODs as `CHR-26a`, move
   named-NPC LODs to P05 as `CHR-26b`; issue controlled dataset reissue v1.6 only
   for that split.
4. **B1a — authorize the startup ident now** (RK VANTAGE → NEXUS FORGE → menu)
   using the existing original stand-ins, 4K sprites and new original stings;
   label the marks as stand-ins and swap sprites only when official marks arrive.

No P02–P23 work, no dataset edit, no final-folder overwrite and no canon change
may begin until that record is signed. After signature, B1 executes, produces
its evidence and change proposal, and stops for the next owner review.

---

*End of plan. Planning only. The signal is documented; the game is not yet
delivered.*
