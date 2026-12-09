# D23 — Wildlife and Animal Register (v1.0)

**Record date:** 7 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Assets:** 4 canonical wildlife species, Blender 4.5.17 LTS → Unity 6 URP
**Determination:** all four D22-missing canonical animals are modelled, rigged,
LOD-switched and placed in the built player. Behaviour is ambient wander, not a
full behaviour tree.

---

## A. Shared specification

| Property | Value |
|---|---|
| Rig | Generic, 9–19 bones |
| LODs | 3 combined LODs |
| Shader | Universal Render Pipeline/Lit |
| Textures | Project-owned P5 creature albedo/normal sets, tinted per species |
| Controller | `Assets/_Project/Animations/D23/ANI_<Name>.controller` |
| Prefab | `Assets/_Project/Resources/D23/Wildlife/ANI_<Name>.prefab` |
| Source | `Assets_Custom/Blender/D23/Wildlife/ANI_<Name>.blend` |
| FBX | `Assets_Custom/Exports/D23/Wildlife/ANI_<Name>.fbx` |
| Provenance | `PROV23_ANI_<Name>` on the prefab |

Runtime placement: `D23CampaignWorld.BuildWildlife` spawns 2–3 instances of each
site species around the ten region anchors (51 animals total), each with
`D23WildlifeAmbient` for home-radius wander. Land animals sample terrain height;
the reef eel stays at sea level.

---

## B. Species register

### B.1 Feral goat — `ANI_FeralGoat_A`

| Field | Value |
|---|---|
| Scientific name | *Capra hircus* |
| Common names | Feral goat |
| Canon origin | Domesticated stock; feral island population |
| Habitat | Scrub, ridge grass, abandoned terraces |
| Size | 0.475 × 1.355 × 1.015 m |
| Rig / LODs | 19 bones / 3 |
| Triangles | 696 → 516 → 432 |
| Actions | Eat, Flee, Graze, Idle, Look, Run, Walk |
| Placed | Greenroof Jungle, Silverfall Dam, Hollows, Cinder Ridge |

### B.2 Island gull — `ANI_Gull_A`

| Field | Value |
|---|---|
| Scientific name | *Larus* sp. |
| Common names | Island gull |
| Canon origin | Coastal and harbour population |
| Habitat | Cliff faces, harbour and tide line |
| Rig / LODs | 12 bones / 3 |
| Triangles | 360 → 344 → 336 |
| Actions | Call, Flap, Fly, Idle, Look, Peck, PerchIdle, Run, Walk |
| Placed | Wreck Coast, Tideline Camp, Meridian Annex, Wreck Harbor, Cormorant Tower |

### B.3 Ship rat — `ANI_ShipRat_A`

| Field | Value |
|---|---|
| Scientific name | *Rattus rattus* |
| Common names | Ship rat, black rat |
| Canon origin | Introduced ship stock |
| Habitat | Stores, wrecks, drains and camp margins |
| Rig / LODs | 19 bones / 3 |
| Triangles | 752 → 572 → 488 |
| Actions | Eat, Flee, Graze, Idle, Look, Run, Walk |
| Placed | Wreck Coast, Tideline Camp, Greenroof Jungle, Meridian Annex, Wreck Harbor, Hollows, Lumen Station |

### B.4 Reef eel — `ANI_ReefEel_A`

| Field | Value |
|---|---|
| Scientific name | *Gymnothorax* sp. |
| Common names | Reef eel, moray |
| Canon origin | Reef and flooded-tunnel population |
| Habitat | Reef crevices, harbour pilings and flooded tunnels |
| Rig / LODs | 9 bones / 3 |
| Triangles | 400 → 328 → 280 |
| Actions | Flee, Idle, Look, Swim |
| Placed | Wreck Harbor (sea level) |

---

## C. Built-player evidence

| Check | Result |
|---|---|
| Blender validation | 4 animals, 0 failures |
| Prefabs load from `Resources` | 4 / 4 |
| Rigged and LOD-switched | 4 rigged, 4 LOD |
| Animals placed in built island | 51 |
| Land/sea height handling | reef eel at 0.12 m; land animals follow terrain |

Previews: `Documentation/04_Audit/Evidence/D23/Wildlife/*.png`.

---

## D. Known limits

1. Ambient home-radius wander only; no flee/graze/attack behaviour tree in runtime.
2. Procedural interpretation on project-owned topology; not scanned specimens.
3. The gull does not have a dedicated flight controller; `Fly`/`Flap` are
   animations, not a navigation mode.
4. Population density is fixed at 51 animals and does not simulate ecology.
