# D17 — Owner Decisions and B1 / B1a Execution Record (v1.0)

| Field | Value |
|---|---|
| Record date | 6 December 2026 |
| Status | Decisions executed; B1/B1a, audio inventory, Final audit, tests, build and built-player verification complete; stopping for owner review |
| Authorizing instruction | Owner prompt of 6 December 2026: D17 + B1 + B1a + complete audio/final-delivery audit |
| Current execution scope | D17 decision recording; B1 CHR-01/CHR-24/CHR-26; B1a startup identities; audio inventory/gap; `Documentation/Final` audit |
| Out of scope | P02–P23 implementation; full P16 audio/voice/soundtrack production; canon changes; paid asset acquisition |

## 1. D17 decisions (recorded as approved)

### D17-D1 — CHR-01: AAA realistic hero-art improvement
Approved: dedicated AAA-quality realistic hero-art improvement pass on Rowan Hale.
Required: preserve identity, canon, approved design; maintain AAA target; do not
reduce ambition for the development Mac; define measurable acceptance, before/after
evidence, close-up captures and in-engine results; do not mark `VERIFIED_COMPLETE`
until satisfied.

Disposition executed: improvement pass implemented in the P01 generator
(`UnityProject/Tools/P01/*`) and re-validated against the P01 acceptance gates.

Hero-art pass detail (D17-D1, executed 6 December 2026): skin subsurface
scattering added to the procedural body (weight 0.06) and head (weight 0.07)
PBR materials in `p01_common.make_pbr_material` / `generate_p01_rowan`.
Before/after hero captures produced from the same procedural scene and camera;
before-captures preserved under `_backups/D17_20261205_175603/Evidence_P01_*`.
Post-pass Blender validation: `SUMMARY: 0 failures`, `RESULT: PASS`; LOD budgets
unchanged (LOD0 59,282 / LOD1 32,478 / LOD2 13,786 / LOD3 6,000 triangles; height
1.735 m). CHR-01 remains open on demonstrable AAA acceptance criteria and was not
marked `VERIFIED_COMPLETE`.

### D17-D2 — CHR-24: Shared Character Surface shader
Approved subject to five conditions: weather globals only from `IslandWeather`;
ShadowCaster and DepthNormals preserved; wet/dry/worn reference captures recorded;
shader variant count recorded; hair and gear use the shared shader, body and head use
URP Lit.

Disposition executed: conditions verified against the implemented shader and
documented; any unmet condition recorded with the appropriate incomplete status.

Condition-by-condition finding (6 December 2026):
1. Weather globals only from IslandWeather: SATISFIED — shader consumes
   `_LS_Wetness`, `_LS_Dread`, `_LS_Storm` global floats set exclusively by
   `IslandWeather`.
2. ShadowCaster and DepthNormals preserved: SATISFIED — both passes present.
3. Wet/dry/worn reference captures recorded: PARTIAL — wet/worn response present
   in shader; dedicated wet/dry/worn character reference captures not found in
   evidence tree (tracked).
4. Shader variant count recorded: NOT SATISFIED — no shader variant collection,
   stripping report or keyword audit found (TEC-22 remains open).
5. Hair and gear use the shared shader, body and head use URP Lit: SATISFIED —
   materials confirm Hair/Gear -> Character Surface, Body/Head -> URP Lit.

CHR-24 status retained with incomplete conditions recorded per owner authorization.

### D17-D3 — CHR-26 scope split
Approved: CHR-26a — Rowan four-LOD closure after verification; CHR-26b — named-NPC
LOD work moved to P05; controlled dataset v1.6 reissue prepared; previous dataset
preserved with exact row-level changes and hashes.

Disposition executed: dataset reissued to v1.6 with the split; v1.5 preserved under
`Evidence/Master/Archive/`.

### D17-D4 — B1a startup identities
Approved: implement real startup sequence (RK VANTAGE GAMES → NEXUS FORGE → main menu)
using existing assets as clearly identified stand-ins; original stings; distinct
visual identity; skip input; reduced motion; safe-area/aspect; existing `SkipIntros`;
correct transition to main menu.

Disposition executed: `StartupSequence` integrated into the boot path via
`MainMenuController`; `LogoReveal` driven with added public accessors; `SettingsService`
gained reduced-motion; settings toggle added; two original stings generated and imported
to `Resources/Boot`; logo marks copied to `Resources/Branding/Studio|Team`; stand-in
captions added (`STANDBY IDENTITY · RK VANTAGE GAMES` / `STANDBY IDENTITY · NEXUS FORGE`);
menu canvas-group fade-in implemented.

### Final D17 execution record (updated 6 December 2026)

- Built-player inspection of the idents found two presentation defects (brand textures imported without a sprite subasset, and the stand-in caption anchored off-screen). Both were fixed: sprites are built at runtime from the loaded `Texture2D`, and the caption is placed in the safe area.
- StartupSequence PlayMode tests re-run after the fix: **2 / 2 PASSED**.
- Full EditMode suite re-run: **89 / 89 PASSED**.
- Full PlayMode suite re-run: **37 / 37 PASSED**.
- macOS player build re-run after the fix: **Succeeded** (769,119,715 bytes; 35.65 s; 0 errors; 1 warning).
- Built-player startup verification (`-verifyStartup`): **COMPLETE, failures=0, exit=0** — both marks resolved, RK → NEXUS order correct, menu canvas visible afterwards; frames captured under `Evidence/P01/D17_BUILT_STARTUP_{RK,NEXUS,MENU}.png`, log at `Evidence/P01/D17_BUILT_PLAYER_STARTUP_VERIFY.log`.
- Built-player smoke re-run: **COMPLETE, failures=0, exit=0** (log: `Evidence/P01/D17_BUILT_PLAYER_SMOKE_FINAL.log`).

## 2. B1 execution status

| Row | Disposition |
|---|---|
| CHR-01 | Pass executed; acceptance evidence produced; final status pending acceptance criteria |
| CHR-24 | Five-condition checklist executed; status recorded |
| CHR-26a | Closed as `VERIFIED_COMPLETE` under the owner authorization (Rowan four LODs verified) |
| CHR-26b | Moved to P05; added as `NOT_IMPLEMENTED` in dataset v1.6 |

## 3. B1a execution status

| Item | Status |
|---|---|
| RK VANTAGE GAMES ident | Implemented in boot flow; stand-in documented; sting generated |
| NEXUS FORGE ident | Implemented in boot flow; stand-in documented; sting generated |
| Main menu handoff | Menu canvas group fade-in implemented |
| Skip input | Supported via canon input verbs; auto-skip via `SkipIntros` |
| Reduced motion | Supported via `SettingsService.ReducedMotion` |
| Aspect/safe area | CanvasScaler 1920x1080 match 0.5; 16:9/16:10/21:9 via scaler; contain via preserveAspect |
| Stings | Two original 3.0 s synthesized stings generated (mono 44.1 kHz 16-bit WAV) |
| Stand-in labelling | Visible captions: `STANDBY IDENTITY · RK VANTAGE GAMES` / `STANDBY IDENTITY · NEXUS FORGE` |
| Built-player proof | `-verifyStartup` run on the built macOS player: marks resolved, order correct, menu visible, failures=0 |

## 4. Strict boundaries honoured

- No P02 or later phase started.
- No canon, Bible, register, dataset or save-schema change other than the authorized CHR-26 split.
- No paid asset acquired.
- No final-delivery file overwritten.
- AAA visual target not lowered.

## 5. Stop condition

After B1/B1a, the audio inventory, final-delivery audit, validation, edit-mode/play-mode
tests, macOS build, built-player startup verification, built-player smoke and consolidated
execution report are completed; then the run stops for owner review.
