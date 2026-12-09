# D20 — Canonical World and Region Report (v1.0)

**Record date:** 6 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Build host:** macOS x86_64, Intel i9-9980HK / 64 GB / Radeon Pro 5500M 8 GB  
**Authority:** Story Bible v1.5 §C, §F and Production Bible v1.4 §A.6.2  
**Determination:** **CANONICAL WORLD LAYOUT IMPLEMENTED; ART QUALITY PROVISIONAL**

---

## 1. Canon constants

| Constant | Value | Source |
|---|---:|---|
| Island area | 214.0 km² | Story Bible v1.5 §C.1 |
| Playable envelope | 70.3 km² | Story Bible v1.5 §C.2 |
| Scenic / HLOD area | 143.7 km² | Story Bible v1.5 §C.2 |
| Footprint | ~22 km N–S × 14 km E–W | Story Bible v1.5 §C.1 |
| Mount Vessa | 780 m | Story Bible v1.5 §C.1 |
| Cormorant Tower | 96 m | Story Bible v1.5 §C/F.10.3 |
| Act I preserved slice | 260 × 260 m | Phase 4/5/6 build contract |

No value above was changed by D20. The D20 layout normalises a designed coastline to exactly 214.0 km² and selects ten region ellipses whose declared areas sum to exactly 70.3 km².

---

## 2. Region contract

Coordinates are world metres, +Z north. The ten canonical regions are:

| ID | Display name | Centre (x, z) | Radius X × Z (m) | Declared km² | Layer | Canon missions | Source |
|---|---|---|---:|---:|---|---|---|
| `wreck_coast` | Wreck Coast | (−2400, 200) | 2800 × 704.9 | 6.2 | Surface | M1–M4 | §F.1 |
| `tideline_camp` | Tideline Camp | (−5000, 3200) | 800 × 557.0 | 1.4 | Surface | M5, M21, M22 | §F.2 |
| `greenroof` | Greenroof Jungle | (−2200, 7200) | 3800 × 2345.1 | 28.0 | Surface | M7, M8 | §F.3 |
| `silverfall_dam` | Silverfall Dam | (−1300, 11000) | 1900 × 804.2 | 4.8 | Surface | M9, M10 | §F.4 |
| `meridian_annex` | Meridian Annex | (3800, 12400) | 1700 × 674.1 | 3.6 | Surface | M11–M14 | §F.5 |
| `wreck_harbor` | Wreck Harbor | (4200, 5000) | 1700 × 543.0 | 2.9 | Surface | M19, M20 | §F.6 |
| `hollows` | The Hollows | (500, 9200) | 3000 × 965.7 | 9.1 | Underground | M15–M18, M30A | §F.7 |
| `cinder_ridge` | Cinder Ridge | (1500, 14600) | 3400 × 1067.1 | 11.4 | Surface | M24, M25, M29 | §F.8 |
| `lumen` | Lumen Station | (2900, 18200) | 1300 × 514.2 | 2.1 | Surface | M26, M28, M30B | §F.9 |
| `cormorant` | Cormorant Tower | (2900, 19800) | 800 × 318.3 | 0.8 | Surface | M26, M27, M30C | §F.10 |

**Sum:** 6.2 + 1.4 + 28.0 + 4.8 + 3.6 + 2.9 + 9.1 + 11.4 + 2.1 + 0.8 = **70.3 km²**.

The Hollows is a mapped underground envelope and is excluded from surface region lookup. Its area is still part of the 70.3 km² playable envelope.

---

## 3. Landmark contract

Fifteen canonical landmarks are placed by `D20WorldLayout.Landmarks` and built by `D20WorldVisuals`:

| ID | Display name | Position (x, z) | Kind |
|---|---|---:|---|
| `wreck` | The wreck | (0, −84) | Wreck |
| `dune_shelter` | The dune shelter | (−13, −72) | Structure |
| `tideline_village` | Tideline village | (−5000, 3200) | Settlement |
| `ranger_station` | Greenroof ranger station | (−2600, 7400) | Structure |
| `listening_tree` | The listening tree | (−1800, 6900) | Natural |
| `greenroof_sinkhole` | The sinkhole | (−3200, 7800) | Cave |
| `silverfall_dam` | Silverfall dam wall | (−1300, 11000) | Structure |
| `meridian_annex` | Meridian Annex | (3800, 12400) | Structure |
| `hollows_east_mouth` | Hollows east mouth | (2000, 11000) | Cave |
| `wreck_harbor_dock` | Wreck Harbor dry dock | (4200, 5000) | Industrial |
| `cinder_switchyard` | Cinder Ridge switchyard | (1500, 14600) | Industrial |
| `cinder_ash_hut` | Ash Trail survey hut | (700, 13600) | Structure |
| `lumen_station` | Lumen Station | (2900, 18200) | Structure |
| `cormorant_tower` | Cormorant Tower | (2900, 19800) | Structure |
| `mount_vessa_summit` | Mount Vessa summit | (0, 15900) | Summit |

The Act I mission marker IDs (`wreck_debris`, `camp`, `bridge`, `relay`, etc.) are retained on the canonical map so existing missions and waypoints do not break.

---

## 4. Act I preservation

The 260 × 260 m Phase 6 southern slice is preserved byte-for-byte in the scene and in `IslandLayout`. D20 does not rewrite it. The canonical world blends around it through:

- an apron at the slice edge;
- a stepped causeway from the Act I beach at z ≈ 94 m to z ≈ 214 m;
- the canonical terrain streamer, which uses the slice height field inside the 260 m box and the canonical height field outside it.

The D19 slice `Tideline Camp` at z ≈ −58 remains a **shore outpost**. The canonical `Tideline Camp` village is at (−5000, 3200). The two are deliberately distinct; D20 does not silently retcon the slice into the canon village.

---

## 5. Cormorant Tower correction

Story Bible §C/F.10.3 gives Cormorant Tower a height of **96 m**. Before D20 the procedural tower was 64 m. D20 rebuilt the geometry as:

- a 70 m lattice section;
- a 26 m mast section;
- a 1.2 m emitter cube at ≈ 94 m;
- the beacon marker at **ground + 96.2 m**.

PlayMode test `D20_CormorantTowerMatchesCanonHeight` asserts the beacon is `ground + 96.2 m` within 0.2 m. The built-player C01 tower shot captures the real tower and the single blink.

---

## 6. Map projection

`WorldMapService.EnableCanonicalMap()` switches the survey map from the Act I slice domain to the canonical domain:

- `CanonicalDomain` covers the full `WorldMin`/`WorldMax` bounds;
- `WorldToUv` and `UvToWorld` round-trip canonical coordinates;
- the survey texture is 512²;
- ten region ellipses, 15 landmarks and Act I mission markers are projected through the same transform;
- fog and charted-percent are computed against the canonical domain.

The map colours were brightened in D20 so land, sea, coast and region identity read at 1920×1080. The built-player capture is `D20_BUILT_MAP_CANONICAL.png`.

---

## 7. Verification

| Check | Result | Evidence |
|---|---|---|
| Compile clean | 0 errors | `D20_COMPILE22.log` |
| EditMode suite | **116/116 passed** | `D20_EDITMODE_FULL_RESULTS.xml` |
| PlayMode suite | **59/59 passed** | `D20_PLAYMODE_FULL_RESULTS.xml` |
| D20 world tests | 7/7 (six world + tower height) | `D20WorldPlayModeTests` |
| macOS development build | Succeeded, 0 errors, 1 audited warning, 773,392,967 bytes | `D20_BUILD_REPORT.json`, `D20_BUILD.log` |
| Built startup | failures=0, exit=0 | `D20_BUILT_STARTUP.log` |
| Built smoke | failures=0, exit=0, 132 checks | `D20_BUILT_SMOKE.log` |
| Canonical world log | `landmarks=15 ocean=True scenic=True` | built logs |
| Built screenshots | 1920×1080 gameplay and canonical map | `D20_BUILT_GAMEPLAY.png`, `D20_BUILT_MAP_CANONICAL.png` |

These checks prove layout, projection, streaming, collision and the built player's ability to run the world. They do **not** prove final art quality, human traversal of the full 70.3 km², 4K rendering or Windows/RTX parity.

---

## 8. Known visual limits

1. The world is built from procedural meshes and primitive props. It reads as a stylised low-poly island, not the realistic AAA target.
2. Aerial views expose water/land seams, floating-looking distant trees and flat canopy cards.
3. The ocean is a simple procedural surface with no shoreline foam, refraction or storm interaction.
4. The scenic HLOD is a colour-mapped shell, not a photogrammetric or hand-authored environment.
5. No final vegetation wind, volumetric weather, water volume or post-processing grade exists.
6. Cormorant Tower is a readable lattice silhouette, but the beacon is a primitive emissive sphere, not a final beacon fixture.

These are recorded as open visual defects, not silently accepted as final art.
