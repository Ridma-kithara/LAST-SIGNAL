# D21 — Asset and Licence Register (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Scope:** assets and licences relevant to the D21 visual foundation and cinematic batch  
**Parent documents:** `Documentation/Assets/GAMORA_Official_Asset_Register_v1.1.md`; `Documentation/04_Audit/D20_ASSET_AND_LICENCE_SUPPLEMENT_v1.0.md`  
**Determination:** **NO NEW EXTERNAL ASSET ADDED IN D21; NO PAID OR NONCOMMERCIAL ASSET USED; THE MILITARY RADIO SLOT REMAINS OPEN**

---

## 1. Rules

1. A listing is evidence of a listing, not of a file.
2. No asset is recorded as owned, licensed, downloaded or integrated without a file
   on disk and a SHA-256.
3. No NonCommercial asset is used and no paid asset is acquired.
4. No prototype is recorded as an official asset.
5. Ambiguous licences are read strictly and the ambiguity is recorded.

---

## 2. Official GAMORA Fab set (unchanged)

| # | Asset | Publisher | Licence | Acquisition | Unity | Official |
|---|---|---|---|---|---|---|
| 1 | Wooden Crate Low-poly PBR | Max3d | Fab Standard License (Personal) | ACQUIRED_AND_VERIFIED | IMPORTED / HARDENED / INTEGRATED | Yes |
| 2 | Power Cable | Quixel Megascans | Fab Standard License (Personal) | ACQUIRED_AND_VERIFIED | IMPORTED / HARDENED / INTEGRATED | Yes |
| 3 | Bridge | kakoyto | CC BY 4.0 (attribution required) | ACQUIRED_AND_VERIFIED | IMPORTED / HARDENED / INTEGRATED | Yes |
| 4 | Military Radio | DTry | Fab Standard License | PAID_NOT_ACQUIRED | NOT_IMPORTED | Slot open |
| — | Vintage Radio Transceiver | Poly Haven (Mateusz Sadek) | CC0 1.0 | PROTOTYPE_ONLY | IMPORTED_AS_PROTOTYPE_ONLY | No |

**Official set: 3 of 4 acquired.** The Military Radio is USD 10.99 at the
Professional tier and was not purchased, carted or checked out. GOV-09 remains
open. The CC0 Poly Haven radio is a prototype and is not a substitute.

---

## 3. D21 content is project-authored

D21 added **no third-party asset**. All D21 visuals and cinematics are generated
from project code at runtime or build time:

| Content | File | Nature | Licence |
|---|---|---|---|
| URP post-processing grade | `Scripts/Gameplay/D21VisualQuality.cs` | Project-authored | Project-owned |
| Terrain albedo + derived normal maps | `Scripts/Gameplay/D20TerrainStreamer.cs` | Project-authored procedural | Project-owned |
| Forest understory and layered canopies | `Scripts/Gameplay/D20TerrainStreamer.cs` | Project-authored procedural | Project-owned |
| Ocean normal map and material | `Scripts/Gameplay/D20WorldVisuals.cs`, `OceanSurface.cs` | Project-authored procedural | Project-owned |
| Reusable cinematic runtime and C02/C15 data | `Scripts/UI/D21CinematicPlayer.cs`, `D21CinematicLibrary.cs`, `D21CinematicDirector.cs` | Project-authored | Project-owned |
| New Game context cards and Continue transition | `Scripts/UI/IntroSequence.cs`, `D21ContinueTransition.cs`, `D21IntroContinueVerification.cs` | Project-authored | Project-owned |

No new texture, HDRI, mesh, font, sound or stock media was downloaded for D21.
The D21 visual result therefore adds no licence obligation and, equally, does not
close the realistic AAA art gap.

---

## 4. Rejected / not used

| Category | Reason |
|---|---|
| NonCommercial licences | Prohibited. |
| Paid assets, including the Military Radio | No purchase authorised. |
| Unrelated stock video/photography | Prohibited; canon traceability. |
| Stylised low-poly packs as final characters/wildlife | Quality substitution prohibited. |
| Unverified downloads | No file ⇒ no claim. |

---

## 5. Open asset gaps (unchanged by D21)

| Gap | Effect | Owner action |
|---|---|---|
| Military Radio (GOV-09) | Official slot open | Approved acquisition or documented waiver. |
| Realistic character models/rigs/faces | C01-A and character cinematics blocked; only Rowan has a real rig | Source/commission under commercial licence. |
| Background cast / additional islanders | Only primitive box proxies with written roles | Source/commission; verify licence. |
| Realistic wildlife models (goat, eel, rat, gull) | WLD-01/03/04/05 open | Source/commission; verify licence. |
| Cockpit interior, water volume, canopy | C01-A blocked | Build or source. |
| Score and final mix | No music | Commission approved composer. |
| Approved voice performances | Dialogue is subtitles only | Cast and record under approved terms. |

---

## 6. Determination

D21 introduced no licensed dependency. The official set remains 3 of 4; the
Military Radio remains unpaid and unacquired. No paid, NonCommercial or
unverified asset was used, and the realistic AAA asset target is still open.
