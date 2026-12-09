# D21 — Visual Foundation Report (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Authority:** Production Bible v1.4 §G (visual direction) and §F (island); Story Bible v1.5 geography  
**Build host:** macOS x86_64, Intel i9-9980HK / 64 GB / Radeon Pro 5500M 8 GB  
**Determination:** **D21 IMPROVES THE BUILT-PLAYER IMAGE WITH A REAL GLOBAL GRADE, TERRAIN/SCENIC NORMALS, DENSER CANOPY AND OCEAN NORMALS; THE REALISTIC AAA TARGET IS STILL NOT MET**

---

## 1. What changed

D21 is a visual foundation pass, not a final art pass. Every change runs in the
built player; none depends on editor-only authoring.

| Area | Change | File |
|---|---|---|
| Colour grade | Global URP volume: ACES tonemapping, bloom, colour adjustments, white balance, vignette, film grain; cameras set to SMAA + post-processing. | `Scripts/Gameplay/D21VisualQuality.cs` |
| Atmosphere | Fog rebalanced to a cooler, lower-density aerial perspective; trilight ambient; shadow distance 360 m. | `D21VisualQuality.cs` |
| Terrain | Per-chunk albedo raised in resolution and paired with a height-derived normal map (`_NORMALMAP`). | `Scripts/Gameplay/D20TerrainStreamer.cs` |
| Vegetation | Layered three-cone canopies, three region foliage palettes and understory bushes in streamed chunks. | `D20TerrainStreamer.cs` |
| Distant island | 1024 px scenic albedo with slope shading and macro mottling, plus a derived normal map. | `Scripts/Gameplay/D20WorldVisuals.cs` |
| Distant forest | Three-tier close-packed cone HLOD at 90 m spacing, two clusters per cell, to close canopy from the air. | `D20WorldVisuals.cs` |
| Ocean | Procedural scrolling normal map on `_BumpMap` with `_BumpMap_ST` scroll and higher smoothness. | `D20WorldVisuals.cs`, `Scripts/Gameplay/OceanSurface.cs` |

---

## 2. Evidence

All frames are 1920×1080 captures from the D21 development build, produced by
`LAST SIGNAL.app -verifyCinematic`. They are the actual built-player images, not
editor screenshots.

| Capture | Shows |
|---|---|
| `Evidence/D21/D21_C02_ISLAND.png` | Dense canopy over the south-west coast, ocean at right, global grade. |
| `Evidence/D21/D21_C02_GREENROOF.png` | Greenroof hillside with layered canopy and haze. |
| `Evidence/D21/D21_C02_VESSA.png` | Mount Vessa summit silhouette, reframed from the west at low altitude (D21-V09 reduced, not closed). |
| `Evidence/D21/D21_C02_CORMORANT.png` | Cormorant Tower on the north cape with forest and sea. |
| `Evidence/D21/D20_OPENING_*.png` | C01 environment cut under the new grade. |
| `Evidence/D21/D21_CONTINUE_OVERVIEW.png` | Continue island overview under the same grade. |
| `Evidence/D21/D21_CONTINUE_ARRIVAL.png` | Continue descent to the saved location. |

The built verifier also asserts the global profile is installed (`HasCoreEffects`)
and that C02 plays, locks input, shows a subtitle, cleans up and returns control. The
Continue transition was captured under the same grade after the rebuild.

The Vessa before/after pair is retained: the earlier frame is in
`Evidence/D21_BEFORE/D21_C02_VESSA.png`; the final frame is
`Evidence/D21/D21_C02_VESSA.png`. The final frame silhouettes the 780 m summit against
the sky instead of filling the frame with the near slope. It is better framed, not
finished art.

---

## 3. Honest assessment

D21 moves the image from "flat ungraded vertex colour" to "graded, lit, normal-mapped
and densely vegetated", but it is **still visibly stylised**:

- Trees are procedural cones, not modelled foliage.
- Terrain is a baked colour/normal map, not scanned PBR.
- Characters and props remain proxies.
- Aerial haze and the scenic-mesh coastline edge are still visible.
- Mount Vessa is better framed but still a low-detail slope; Cormorant Tower still
  needs a stronger scale read.

Those items are recorded as D21-V07…V10 in the defect register. No claim of
photorealistic quality, 4K or RTX parity is made; the host is a macOS Intel machine
with a Radeon Pro 5500M.

---

## 4. Performance note

Automated PlayMode runs skip the global post stack (`IsAutomatedRun`) so the suite
stays practical; the built player always receives the full grade. The closer canopy
HLOD adds roughly 0.4–0.5 M static triangles. No 60 fps claim is made on this host
(D20-B08, VIS-20 remain open).

---

## 5. Determination

The visual foundation is implemented and verified in the built player. It is an
improvement batch, not the realistic AAA deliverable, and the remaining visual gaps
are explicitly logged rather than presented as complete.
