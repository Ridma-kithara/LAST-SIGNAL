# D23 — Asset and Licence Register (v1.0)

**Record date:** 7 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Asset tool:** Blender 4.5.17 LTS
**Unity target:** Unity 6 URP `6000.6.7f1`, URP 17.6.0
**Determination:** all 32 D23 runtime assets are original, project-owned Blender
assets. No purchased, downloaded, scanned or licence-incompatible asset entered the
D23 set. `GOV-09` remains blocked.

---

## A. Licence statement

| Item | Value |
|---|---|
| Origin | Original LAST SIGNAL procedural design |
| Author | Project production (Blender 4.5.17 LTS scripts in `UnityProject/Tools/D23`) |
| Licence | Project-owned; no third-party model, texture, scan or sound |
| Textures | Project-owned P01/P5 texture set, already in the repository |
| Reference material | Publicly documented technique and mood only; no *Alan Wake Remastered* asset |
| Purchases | None for D23 |
| External downloads | None for D23 |
| Redistribution constraint | None beyond the project's own terms |

Every record carries `provenance` naming its origin. Blender `.blend` sources,
FBX exports, Unity imports, prefabs, controllers, materials and provenance assets
are all retained. The raw FBX copy placed in `Resources/D23` by the generators was
deleted after prefab authoring; it was a transient staging file, not a distinct
asset. Registers record both `unity_source_model` (the retained import) and
`unity_prefab` (the shipped asset).

---

## B. Pipeline

| Stage | Location |
|---|---|
| Blender source | `Assets_Custom/Blender/D23/{Characters,Wildlife,Props}/*.blend` |
| FBX export | `Assets_Custom/Exports/D23/{Characters,Wildlife,Props}/*.fbx` |
| Unity import | `UnityProject/Assets/_Project/Art/D23/Models/{Character,Wildlife,Props}/` |
| Materials | `UnityProject/Assets/_Project/Art/D23/Materials/` |
| Animator controllers | `UnityProject/Assets/_Project/Animations/D23/` |
| Shipped prefab | `UnityProject/Assets/_Project/Resources/D23/{Characters,Wildlife,Props}/` |
| Provenance | `PROV23_<name>.asset` referenced by the prefab's `AssetProvenance` component |
| Manifest | `Documentation/04_Audit/Evidence/D23/D23_ASSET_PIPELINE_MANIFEST.json` |

Pipeline command:

```
Unity -batchmode -quit -projectPath UnityProject \
  -executeMethod LastSignal.EditorTools.D23AssetPipeline.BuildAll
```

Final import result: **characters=13, wildlife=4, props=15, failures=0**.

---

## C. Canonical cast (13)

Each character: 180-bone humanoid rig, five fingers per hand, 3 LODs,
nine actions (`Idle`, `Walk`, `Run`, `CrouchIdle`, `CrouchWalk`, `Jump`,
`Interact`, `Reach`, `LookAround`), four material slots (`Body`, `Head`, `Hair`,
`Gear`) and an animator controller.

| Asset | Character | Role | Age | Height (m) | Licence |
|---|---|---:|---:|---:|---|
| `CHR_Noor` | Noor Hale | Missing sibling, geophysicist | 34 | 1.694 | Project-owned |
| `CHR_Ostrander` | Marguerite Ostrander | Array Core director, antagonist | 58 | 1.716 | Project-owned |
| `CHR_Strand` | Captain Lucan Strand | Warden commander | 47 | 1.879 | Project-owned |
| `CHR_Kestrel` | Vanya "Kestrel" Rook | Harrow Salvage leader | 39 | 1.737 | Project-owned |
| `CHR_Maren` | Captain Idris Maren | Deceased pilot, family friend | 51 | 1.796 | Project-owned |
| `CHR_Nuwan` | Nuwan Karunaratne | Tideline elder | 63 | 1.674 | Project-owned |
| `CHR_Isha` | Isha Wren | Scout and skiff pilot | 29 | 1.653 | Project-owned |
| `CHR_Cantor` | Elan Ward / the Cantor | Hollow Choir leader | 55 | 1.756 | Project-owned |
| `CHR_Pell` | Old Pell | Optional mapmaker | 68 | 1.622 | Project-owned |
| `CHR_Vask` | Lieutenant Soren Vask | Warden XO, dissenter | 41 | 1.817 | Project-owned |
| `CHR_Miri` | Miri Tal | Driftward medic | 32 | 1.633 | Project-owned |
| `CHR_Hal` | Halden "Hal" Pike | Salvage engineer | 44 | 1.776 | Project-owned |
| `CHR_Rusk` | Dr. Emilia Rusk | Deceased resonance researcher | 57 | 1.685 | Project-owned |

**Honest limitation:** the cast shares the project-owned P01 head topology and
field-garment pattern with per-character proportions and tints. It is procedural
work, not a scanned or celebrity likeness. There are no facial blendshapes and no
approved voice/performance. The register records this per character.

---

## D. Canonical wildlife (4)

| Asset | Common name | Scientific name | Habitat | Bones | Tris |
|---|---|---|---|---:|---:|
| `ANI_FeralGoat_A` | Feral goat | *Capra hircus* | scrub, ridge grass, abandoned terraces | 19 | 696 |
| `ANI_Gull_A` | Island gull | *Larus* sp. | cliffs, harbour, tide line | 12 | 360 |
| `ANI_ShipRat_A` | Ship rat | *Rattus rattus* | stores, wrecks, drains, camp margins | 19 | 752 |
| `ANI_ReefEel_A` | Reef eel | *Gymnothorax* sp. | reef crevices, pilings, flooded tunnels | 9 | 400 |

Each animal has a generic rig, three LODs and species actions (4–9 clips). Runtime
placement covers all ten region anchors with ambient home-radius wander; it is not
a full behaviour tree.

---

## E. Story props and weapons (15)

| Asset | Title | Category | Purpose | Licence |
|---|---|---|---|---|
| `PROP_FieldCutter` | Field Cutter | Weapon / field tool | Primary cutting tool | Project-owned |
| `PROP_CutterBattery` | Cutter Battery | Quest component | Restored battery pack | Project-owned |
| `PROP_PowerRegulator` | Power Regulator | Quest component | Silverfall dam works | Project-owned |
| `PROP_FinalAmplifierTetrode` | Final Amplifier Tetrode | Quest component | Cormorant final stage | Project-owned |
| `PROP_CouplingAssembly` | Coupling Assembly | Quest component | Relay waveguide coupling | Project-owned |
| `PROP_MastCoupling` | Mast Coupling | Quest component | Replacement mast clamp | Project-owned |
| `PROP_BankCell` | Bank Cell | Quest component | Lumen Station storage | Project-owned |
| `PROP_FaradayPouch` | Faraday Pouch | Quest component | Shielded component carrier | Project-owned |
| `PROP_GalleryPage` | Gallery Page | Evidence | Meridian gallery log | Project-owned |
| `PROP_RetuneModel` | Retune Model | Evidence | Array retune mechanism | Project-owned |
| `PROP_WardenRouteOrder` | Warden Route Order | Evidence | Hollows patrol route | Project-owned |
| `PROP_OperatorKey` | Operator Key | Quest component | Cormorant operator panel | Project-owned |
| `PROP_LedgerCopy` | Ledger Copy | Evidence | Requisition ledger copy | Project-owned |
| `PROP_SolventCan` | Solvent | Quest component | Frees dam gate mechanism | Project-owned |
| `PROP_MilitaryRadio` | Military Radio | Set dressing / tool | In-house field receiver | Project-owned |

Each prop is a static mesh with authored LODs (3 levels, e.g. Field Cutter
708 / 318 / 127 triangles), UVs and PBR material partitions. The Field Cutter has
runtime equip/unequip and cutting presentation in Unity; the mesh itself is static.

**`GOV-09` status:** the in-house Military Radio is an original LAST SIGNAL design.
It does **not** satisfy the `GOV-09` acquisition item, which remains
`BLOCKED / PAID_NOT_ACQUIRED`.

---

## F. Audio, voice and performance

| Item | Status |
|---|---|
| Voice cast | Not supplied, not recorded |
| Score | Not supplied |
| Final mix | Not produced |
| Approved SFX library extension | None added in D23 |

No audio asset is claimed as approved or complete. Existing approved audio was not
modified.

---

## G. Redistribution and compliance

- No asset was purchased.
- No model, texture or scan was downloaded.
- No cracked or illegitimate software/reference content was used.
- No *Alan Wake Remastered* asset, text, audio or frame exists in the project.
- All D23 assets are original project work generated by project scripts or authored
  from project-owned topology/textures.

---

## H. Verification

| Check | Result |
|---|---|
| Blender character validation | 13 / 13 PASS |
| Blender wildlife validation | 4 / 4 PASS |
| Blender prop validation | 15 / 15 PASS |
| Unity asset import | 32 / 32, failures=0 |
| Built-player prefab checks | 13 cast + 4 wildlife + 15 props PASS |
| Provenance component on prefabs | Present (`PROV23_*`) |
