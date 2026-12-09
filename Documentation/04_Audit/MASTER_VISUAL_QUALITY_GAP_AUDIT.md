# LAST SIGNAL — MASTER VISUAL QUALITY GAP AUDIT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MASTER-VIS-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | COMPLETE — VISUAL GAP IDENTIFIED; NO VISUAL WORK STARTED |
| Scope | All 24 requirements whose primary gap is visual quality, plus the visual-adjacent partial requirements that constrain them. |
| Authority | This document is an audit/planning record. It does not edit the Story Bible v1.5, Production Bible v1.3, frozen Phase 4/5 assets or the Phase 6 completion report/verdict. |
| Purpose | State the delivered visual quality against the Production Bible's realistic, performance-balanced direction, with measurable current/target values and acceptance gates. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only audit boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/` and
> `Documentation/05_Production/`. Phase 7 work has not started.

## 1. Verdict

**The delivered game does not meet the Production Bible's visual direction.**
The project is a functional, readable low-poly blockout. It is not a realistic,
performance-balanced PC game. This is not a polish gap that can be closed with a
post-process pass: the character, wildlife, environment, props, lighting, water,
foliage, UI and cinematics all need authored art.

The audit records **24 visual-quality requirements** with status
`REQUIRES_VISUAL_QUALITY_UPGRADE`. A further six requirements are visually
constrained but are counted under `PARTIALLY_IMPLEMENTED` in the master register
(`VIS-04`, `VIS-17`, `VIS-21`, `CHR-26`, `WLD-07`, `ENV-18`); they are listed in
§6 so the visual plan does not lose them.

The Production Bible does not ask for photoreal AAA parity. It lists "Be
photoreal" as a non-goal and asks for **realistic, performance-balanced** art:
"Realistic and performance-balanced. Art direction beats pixel count."
The delivered art is below both the written direction and the numerical budgets.
No claim of AAA, photoreal or 4K parity is made anywhere in this audit.

## 2. What the target actually requires

| Target | Authored requirement | Source |
|---|---|---|
| Overall direction | Realistic, performance-balanced; in-engine cinematics | Production Bible §A, §C |
| Player character | 60,000 LOD0 triangles, 4 materials, 40 facial blend shapes, 180 bones, 4 LODs, 4K head / 2K body | §G.2.1 |
| Named characters | Same realistic budget, distinct silhouettes and gear | §G.2.2 |
| Enemies | Modular faction kits at the §G.3 budgets | §G.3 |
| Wildlife | 1,200–12,000 triangles per species, 3 LODs, shared creature shader | §G.4 |
| Props | Hero 8,000–20,000 / 2K; Standard 2,000–8,000 / 1K; Set 300–2,000 / 512 | §G.5 |
| Materials | §G.10 library, URP Lit/custom lit, max 4 samplers, mobile-safe variants | §G.10 |
| Textures | 4K head, 2K body, 2K hero prop, 2K terrain, 2K foliage, BC7/ORM packing | §G.11 |
| VFX | 16 authored effects with pooled limits and photosensitivity review | §G.12 |
| Cinematics | 18 in-engine cinematics, C01–C18 | §K.1 |
| UI | §I.17 acceptance, readable at 1280×720 and 1920×1080 | §I.17 |

## 3. Observed visual state

The following captures and facts were reviewed:

- `Documentation/04_Audit/Evidence/Phase5/` — Rowan face/full renders, boar,
  deer, macaque, hornbill, crab and vegetation renders.
- Phase 6 island overview and spawn-coast captures.
- `Assets_Custom/Exports/PHASE5_CHARACTER_REGISTER.json` — 4,812 LOD0
  triangles, 15 materials, 53 bones, 0 shape keys, 3 LODs, 1 UV map.
- `Assets_Custom/Exports/PHASE5_WILDLIFE_REGISTER.json` — 40–1,084 triangles,
  3 LODs, 12–25 bones.
- `IslandLayout.cs` — 260 m × 260 m, 48 m maximum height.
- Texture inventory — 63×1024², 42×2048², 34×512², 8×4096², plus small atlases.
- Scene review — flat lighting, simple water, uniform low canopy, primitive
  placeholder props, flat UGUI panels.

The result reads as a coherent prototype, not as a believable southern-ocean
island. The strongest visual asset is Rowan's readable silhouette and colour
blocking; the weakest are the terrain/water/foliage combination and the absence
of the canon cast.

## 4. Visual quality register

**24 requirements.** Verified 0; partial 0; missing 0; visual upgrade 24; functional verification 0; blocked 0; owner approval 0; source unavailable 0.

| ID | Requirement | Current | Target | Severity | Phase |
|---|---|---|---|---|---|
| CHR-01 | Rowan Hale playable character model meets the realistic character target | 4,812 tris; 15 mats; 53 bones; 0 shapes; 3 LODs; 1K skin/hair | 60,000 tris; 4 mats; 180 bones; 40 shapes; 4 LODs; 4K head/2K body | Critical | 8A |
| CHR-04 | Rowan clothing and equipment read at the authored detail target | 15 flat materials; 1K maps; simple silhouette | 4 materials; 4K head/2K body/1K gear; worn/clean states | High | 8A |
| CHR-07 | Rowan animation quality meets the realistic target | 9 functional clips; procedural/simple motion | Realistic, weighted, blended motion with facial layer | High | 8C |
| WLD-15 | Wildlife visual fidelity meets the realistic direction | 40–1,084 tris; low-poly anatomy; 1K maps | 1,200–12,000 tris; realistic anatomy and materials | High | 8A |
| ENV-33 | Environment art meets the realistic, performance-balanced direction | 260 m slice; 48 m max; low-poly; flat lighting | 214 km² island; 780 m Mount Vessa; realistic materials and lighting | Critical | 8B |
| UAC-30 | UI visual art meets the authored direction | flat UGUI prototype | authored iconography, type and motion | High | 8C |
| UAC-31 | Cinematic visual language meets the authored direction | text cards only | in-engine cinematic language | Critical | 8C |
| VIS-01 | The game reads as realistic and performance-balanced, not stylised low-poly | low-poly stylised blockout | realistic, performance-balanced | Critical | 8A |
| VIS-02 | Lighting, atmosphere and time-of-day read realistically | realtime only; flat | authored lighting and atmosphere | Critical | 8B |
| VIS-03 | The material and shader library matches §G.10 | ad hoc URP Lit set | §G.10 library with ORM and variants | High | 8B |
| VIS-05 | Terrain, geology and coastline read as a volcanic island | 260 m / 48 m height field | 214 km² / 780 m volcanic island | Critical | 8B |
| VIS-06 | Ocean, shoreline and water read realistically | flat plane + simple shader | depth, waves, foam, spray | High | 8B |
| VIS-07 | Sky, weather and storm VFX read realistically | procedural sky + rain | volumetric sky and storm language | High | 8B |
| VIS-08 | Foliage density, variety and canopy read as a tropical jungle | 12 species / 1,666 instances | layered tropical canopy | Critical | 8B |
| VIS-09 | Character art reads as the canon cast at realistic fidelity | 4,812 tris / 15 mats / 0 shapes | 60,000 tris / 4 mats / 40 shapes | Critical | 8A |
| VIS-10 | Wildlife art reads as the real species | 40–1,084 tris | 1,200–12,000 tris realistic | High | 8A |
| VIS-11 | Props and equipment read at the authored tier | primitive/placeholder props | §G.5 tiered props | High | 8A |
| VIS-12 | VFX library covers weather, combat, signal and interaction | rain/wind only | §G.12 full effect library | High | 8B |
| VIS-13 | Post-processing and colour grading create a authored look | local dread volumes only | authored global/per-region grade | High | 8B |
| VIS-14 | UI art and typography meet the production direction | flat UGUI prototype | authored production UI | High | 8C |
| VIS-15 | Cinematic framing, lighting and composition are authored | text cards | 18 in-engine cinematics | Critical | 8C |
| VIS-16 | Animation reads with weight, intention and emotion | 9 simple clips | weighted, blended, emotional motion | High | 8C |
| VIS-18 | Environmental storytelling detail density supports the island's history | small prop set | full landmark detail | High | 8B |
| VIS-19 | Visual cohesion across characters, wildlife, environment, props and UI | mixed phase styles | one coherent art direction | Critical | 8A |

## 5. Evidence and disposition

**CHR-01 — Rowan Hale playable character model meets the realistic character target**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P0 · Dependencies: CHR-02,CHR-03  
Evidence: `Assets_Custom/Exports/PHASE5_CHARACTER_REGISTER.json`: 4,812 LOD0 triangles, 15 materials, 53 bones, 0 blend shapes, 3 LODs, 1 UV map; skin/hair textures 1K; renders `CHR_Rowan_Phase5_face.png` and `_full.png` show a stylised low-poly interpretation.  
Gap: Target is 60,000 LOD0 triangles, 4 materials, 180 bones, 40 facial blend shapes, 4 LODs, 4K head / 2K body textures; delivered asset is far below and visibly stylised.  
Acceptance: Rowan meets the G.2.1 realistic budget and reads as the canon character in face, hands, hair and gear.  
Test: Art review against G.2.1, before/after turnarounds, in-engine close-up and performance check.  

**CHR-04 — Rowan clothing and equipment read at the authored detail target**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: CHR-01,EQP-01  
Evidence: 15 materials include shirt, trousers, boots, pack, brace, Tidewatch, eyes, hair and lips; textures are 1K; geometry is simple and flat-shaded in renders.  
Gap: No cloth/hair shader, no worn/dirty states, no garment layering; detail is below the realistic target.  
Acceptance: Garments and gear meet the G.2/G.7 material and silhouette targets with worn/clean states.  
Test: Material/texture review, turnaround capture and cloth/hair shader check.  

**CHR-07 — Rowan animation quality meets the realistic target**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8C — Animation, Audio and Cinematic Polish · Priority: P1 · Dependencies: CHR-06  
Evidence: Nine clips exist and pass functional tests; no frame-by-frame quality review, no motion-capture/retarget polish, no facial layer.  
Gap: Clips are functional but not assessed as realistic; locomotion, transitions and interaction weight need art direction.  
Acceptance: Locomotion, transitions and interactions read naturally at gameplay and cinematic distance.  
Test: Animation review reel, transition capture and motion-quality sign-off.  

**WLD-15 — Wildlife visual fidelity meets the realistic direction**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8A — Character, Wildlife and Prop Art · Priority: P1 · Dependencies: WLD-07  
Evidence: Renders of boar, deer, macaque, hornbill and crab show low-poly, flat-shaded, stylised anatomy; 40–1,084 triangles; 1K albedo/normal maps.  
Gap: Anatomy, fur/feather/shell detail and materials are below the realistic G.4 target.  
Acceptance: Wildlife reads as the real species at gameplay distance with correct anatomy and material response.  
Test: Art review, turnarounds and in-engine distance captures.  

**ENV-33 — Environment art meets the realistic, performance-balanced direction**  
Status: `REQUIRES_VISUAL_QUALITY_UPGRADE` · Phase: Phase 8B — Environment, Lighting and VFX · Priority: P0 · Dependencies: ENV-01,ENV-18,VIS-08  
Evidence: Overview and gameplay renders show a small, low-poly island with flat lighting, simple water and uniform foliage; terrain max 48 m; textures mostly 1K/2K.  
Gap: The environment reads as a stylised blockout, not the realistic island the Bible directs.  
Acceptance: The island reads as a believable southern-ocean volcano with realistic terrain, water, foliage and light.  
Test: Art review, before/after captures and performance check.  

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


## 6. Visually constrained requirements counted as partial

These are not in the 24 visual-status count, but they must be closed by the same
art plan. Leaving them out would let the visual audit pass while the game still
looks unfinished.

| ID | Requirement | Status | Why it is visually constrained |
|---|---|---|---|
| CHR-26 | Character LODs meet the four-level target | `PARTIALLY_IMPLEMENTED` | One LOD level short; NPC LODs absent. |
| WLD-07 | Shared creature shader, three LODs and authored triangle budgets | `PARTIALLY_IMPLEMENTED` | LOD count is met, but the geometry is low-detail and does not use the authored budget; no shared creature shader. |
| ENV-18 | Jungle and forest canopy are authored | `PARTIALLY_IMPLEMENTED` | Forest slice, not the canon jungle. |
| VIS-04 | Texture resolution and channel packing follow §G.11 | `PARTIALLY_IMPLEMENTED` | Resolution policy is partly followed; packing and compression are inconsistent. |
| VIS-17 | LODs, culling and transitions preserve silhouette and avoid popping | `PARTIALLY_IMPLEMENTED` | LOD coverage is partial and untested visually. |
| VIS-21 | Visual evidence covers every region, character and key asset | `PARTIALLY_IMPLEMENTED` | Evidence is partial and cannot support a visual sign-off. |

## 7. Category analysis

### 7.1 Human characters

Rowan has a readable silhouette, a 1.72 m frame, 4,812 LOD0 triangles and 15
materials. The face is flat-shaded and mask-like; hands are simplified; there are
no facial blend shapes, no hair/cloth shader, no worn/clean states and no 4K head
texture. The target is 60,000 triangles, 4 materials, 180 bones, 40 facial shapes,
4 LODs, 4K head / 2K body. Thirteen named characters and four supporting cast are
absent, so the cast cannot be visually assessed at all. This is the single largest
visual gap in the project.

### 7.2 Wildlife

The eight regional species are recognizable at distance but not realistic. Boar is
958 triangles, deer 720, crab 418, macaque 1,084; the target budget starts at
1,200 and reaches 12,000. Anatomy is blocky, fur/feather/shell response is simple,
and the canon six species are not the delivered set. The visual plan must first
resolve the roster (canon six plus approved regional additions), then rebuild the
species at the §G.4 budgets.

### 7.3 Environment, terrain and water

The 260 m slice has a 48 m maximum height. There is no Mount Vessa, no 214 km²
island, no 70.3 km² playable envelope, no Silverfall Dam, Wreck Harbor, Cinder
Ridge or Cormorant Tower geometry. Terrain is a simple height field with a beach
ring; water is a flat plane with a basic shader; foliage is 12 species and 1,666
instances with a low, uniform canopy. The visual target cannot be reached by
retexturing this slice. It needs the canon-scale world (or an owner-approved
scope revision), authored geology, coastline, water and layered jungle.

### 7.4 Lighting, weather and VFX

Lighting is realtime-only: directional sun/moon, ambient colour, fog and five
local dread volumes. There is no baked GI, light probe volume, volumetric light,
cloud shadow or authored exposure. Weather is rain particles and wind. The 16
authored VFX (storm spray, lightning, dust, embers, blood, muzzle flash, smoke,
signal burst, Hard Pulse, resonance shimmer, crystal glow, component spark, radio
static) are absent. Night is dark but not authored; storms are wet but not
frightening.

### 7.5 Props, materials and textures

The official crate, cable and bridge are PBR and read better than the generated
props, but they are only in the verification scene. The hero props (Tidewatch,
radio, Field Cutter, Lantern, tuning fork, components, cells, frame console,
Counterweight, Ledger Core) are absent or primitive. The material library is 131
ad-hoc URP Lit materials, not the §G.10 library. Texture resolution is mixed: most
Rowan maps are 1K, terrain 2K, radio 4K, with inconsistent channel packing.

### 7.6 UI, animation and cinematics

UI is flat UGUI: default font, simple rectangles, no icon set, no texture, no
motion, fixed text size. Animation is nine functional Rowan clips and simple
wildlife actions; there is no facial layer, additive layer, motion capture or
cinematic animation. There are no in-engine cinematics — only five intro text
cards and a separate 28-second marketing teaser built from island footage. The
visual language of the game's most important moments does not exist yet.

### 7.7 Cohesion and performance

The assets were authored in separate phases with different proportions, palettes
and material assumptions. The official PBR props sit beside low-poly generated
assets. There is no single art direction. The current low-detail art reaches 58.7
fps at 1080p Medium largely because it is low-detail; the cost of the realistic
upgrade is unmeasured and has no GPU profiler capture. The visual plan must carry
a performance budget, not just a triangle budget.

## 8. Visual acceptance gates

| Gate | Criterion | Evidence required |
|---|---|---|
| VQ-1 Character | Rowan and every named/supporting character meet §G.2 budgets and read as specific, believable people | Turntables, in-engine close-ups, blend-shape/viseme inventory |
| VQ-2 Wildlife | Canon six plus approved regional species meet §G.4 budgets and read as real species | Species turnarounds and distance captures |
| VQ-3 World | Canon geography or owner-approved scope; terrain, coast, caves and interiors read as a volcanic island | Flythrough, map overlay, landmark captures |
| VQ-4 Lighting/water/weather | Authored time-of-day, storm, water and interior/exterior contrast | Dawn/day/dusk/night/storm capture set |
| VQ-5 Props/materials/textures | §G.5/G.10/G.11 tiers, library, packing and resolution | Tier audit, material library audit, texture report |
| VQ-6 UI/cinematics | §I.17 UI and 18 in-engine cinematics with authored framing and sound | UI state captures, cinematic review reel |
| VQ-7 Cohesion | All asset classes share scale, palette, material response and silhouette language | Mixed-scene review by an art director |
| VQ-8 Performance | Upgraded art holds 1080p Medium 60 fps with measured headroom | Unity Profiler / GPU trace and 10-minute soak |
| VQ-9 Evidence | Complete capture set for every region, character, enemy, prop tier, UI state and cinematic | Evidence index with no gaps |
| VQ-10 Sign-off | Owner/art director signs the visual direction and the final captures | Signed visual acceptance record |

## 9. What must not be claimed

- Do not claim the game is photoreal, AAA or 4K-ready.
- Do not claim the canon island is built.
- Do not claim the canon cast is modelled.
- Do not claim the visual target is achievable at 60 fps until the upgraded art is measured.
- Do not use the official crate/cable/bridge verification scene as evidence of
  gameplay visual integration.

## 10. Limitations

Visual quality is partly subjective. This audit uses the written direction, the
numerical asset budgets and the available captures. It does not have a complete
capture set, a reference board, a colour-managed review display or an art-director
sign-off. The 24 visual-status rows are therefore a **minimum** gap list, not a
complete art production plan. The future register allocates them to Phases 8A–8C
and Phase 10 evidence.
