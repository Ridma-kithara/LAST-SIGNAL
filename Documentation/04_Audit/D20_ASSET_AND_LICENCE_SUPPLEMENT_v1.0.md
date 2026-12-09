# D20 — Asset and Licence Supplement (v1.0)

**Record date:** 6 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Scope:** asset and licence status relevant to D20 (canonical world, canonical map, opening cinematic C01)  
**Parent documents:** `Documentation/Assets/GAMORA_Official_Asset_Register_v1.1.md`; `Documentation/Assets/GAMORA_Asset_Integration_Matrix.md`  
**Determination:** **NO PAID OR NONCOMMERCIAL ASSET USED; ALL D20 WORLD AND CINEMATIC GEOMETRY IS PROJECT-AUTHORED PROCEDURAL CONTENT; THREE OF FOUR OFFICIAL FAB ASSETS ACQUIRED, MILITARY RADIO STILL OPEN**

---

## 1. Rules this supplement obeys

1. A listing is evidence of a listing, not of a file.
2. No asset is recorded as owned, licensed, downloaded or integrated without a
   file on disk and a hash.
3. No NonCommercial asset is used and no paid asset is acquired.
4. No substitute is recorded as an official asset.
5. Where an asset's licence is ambiguous, the stricter reading is used and the
   ambiguity is recorded.

---

## 2. Official GAMORA Fab assets

| # | Asset | Publisher | Licence | Acquisition | Unity | Official |
|---|---|---|---|---|---|---|
| 1 | Wooden Crate Low-poly PBR | Max3d | Fab Standard License (Personal) | ACQUIRED_AND_VERIFIED | IMPORTED / HARDENED / INTEGRATED | Yes |
| 2 | Power Cable | Quixel Megascans | Fab Standard License (Personal) | ACQUIRED_AND_VERIFIED | IMPORTED / HARDENED / INTEGRATED | Yes |
| 3 | Bridge | kakoyto | CC BY 4.0 (attribution required) | ACQUIRED_AND_VERIFIED | IMPORTED / HARDENED / INTEGRATED | Yes |
| 4 | Military Radio | DTry | Fab Standard License | PAID_NOT_ACQUIRED | NOT_IMPORTED | Slot open |
| — | Vintage Radio Transceiver | Poly Haven (Mateusz Sadek) | CC0 1.0 | ALTERNATIVE_FOR_PROTOTYPE_ONLY | IMPORTED_AS_PROTOTYPE_ONLY | No |

**Official set: 3 of 4 acquired.** The Military Radio is USD 10.99 at the
Professional tier and was never purchased, carted or checked out; it remains
`GOV-09` blocked. The Poly Haven field radio is a CC0 prototype and is **not** a
substitute for the official slot. Attribution for the Bridge is retained in
`Bridge/ATTRIBUTION.txt` and `PROV_Bridge.asset`.

These four assets are the only externally sourced 3D assets in the official set.
Full URLs, listing IDs, archive hashes, extracted-file hashes and measured
triangle/dimension data are in the parent register.

---

## 3. D20 procedural content

Everything D20 added to the world and the opening cinematic is **project-authored
procedural geometry and materials**, generated at runtime or build time from C#:

| Content | File | Nature | Licence |
|---|---|---|---|
| Canonical terrain height field and coastline | `D20WorldLayout.cs` | Project-authored procedural | Project-owned |
| Chunk streamer, LODs, vegetation | `D20TerrainStreamer.cs` | Project-authored procedural | Project-owned |
| Ocean, scenic HLOD, causeway, landmarks, 96 m tower | `D20WorldVisuals.cs` | Project-authored procedural | Project-owned |
| Survey map texture (512²) | `WorldMapService.cs` | Project-authored procedural | Project-owned |
| C01 nine-shot camera cut and overlay | `D20OpeningCinematic.cs` | Project-authored | Project-owned |

No third-party mesh, texture, skybox, HDRI, sound or font was added to build the
D20 world or the C01 environment cut. The D20 visuals are therefore free of new
licence obligations, and equally **not** a substitute for the realistic AAA art
target — see `D20_DEFECT_REGISTER_v1.0.md` (D20-V01…V07).

---

## 4. Existing project audio and media

| Asset | File | Nature | Licence / status |
|---|---|---|---|
| Prologue teaser | `Exports/LAST_SIGNAL_Prologue_Teaser_1080p.mp4` | Project-authored 28 s 1080p24 teaser | Project-owned; explicitly not final C01 |
| Prologue ambience | `Audio/PROLOGUE_AMBIENCE.wav` | Project-authored ambience | Project-owned |
| Rowan and wildlife clips | `UnityProject/Assets/_Project/Animations/*` | Project-authored/proxy | Project-owned |

No music score, final mix, or approved voice performance exists. No voice was
fabricated for C01; the cut is captioned, not voiced.

---

## 5. Assets explicitly rejected or not used

| Category | Reason |
|---|---|
| NonCommercial licences (CC BY-NC, Fab NC tiers) | Prohibited by the brief. |
| Paid Fab/Asset Store bundles | No purchase authorised; Military Radio remains open. |
| Unrelated stock video or photography | Prohibited; canon must trace to approved sources. |
| Stylised/low-poly substitute packs used as final characters or wildlife | Prohibited as a quality substitution; proxies remain marked as proxies. |
| Unverified "free" downloads with unclear provenance | No file on disk ⇒ no claim. |

---

## 6. Open asset gaps

| Gap | Effect | Owner action |
|---|---|---|
| Military Radio (GOV-09) | One official slot open | Acquire approved asset or record waiver. |
| Realistic character models/rigs/faces (Rowan final, Maren, Noor, Ostrander, cast) | Cinematics and performance blocked | Source/commission under commercial licence, record provenance. |
| Realistic wildlife models (goat, eel, rat, gull) | WLD-01/03/04/05 open | Source/commission; verify licence. |
| Cockpit interior, water volume, canopy | C01-A blocked | Build or source; record licence. |
| Score and final mix | No music | Commission approved composer. |
| Approved voice performances | No dialogue audio | Cast and record under approved terms. |

---

## 7. Determination

D20 introduced **no new licensed dependency**: its world and cinematic are
project-authored procedural content. The only externally sourced official assets
remain the three verified Fab acquisitions; the fourth (Military Radio) is still
unacquired and unpaid. Nothing in this supplement claims a paid, NonCommercial or
unverified asset was used, and nothing here claims the realistic AAA asset target
is met.
