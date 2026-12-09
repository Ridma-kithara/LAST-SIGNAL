# GAMORA OFFICIAL ASSET REGISTER
## LAST SIGNAL — NEXUS FORGE

| Field | Value |
|---|---|
| Document ID | GAMORA-REG-001 |
| Version | 1.0 |
| Date of record | 2026-11-29 |
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Engine | Unity 6 URP |
| 3D pipeline | Blender → Unity |
| Register owner | NEXUS FORGE technical art |
| Scope | The four GAMORA-mandated Fab assets only |
| Evidence location | `LAST_SIGNAL/Documentation/Assets/_evidence/` |

---

## 1. Purpose and authority

This register is the authoritative record of the four official GAMORA assets. It records what the listings actually say, what was actually obtained, and what remains unverified. It does not record intent as fact.

Three rules govern every entry:

1. **A listing page is evidence of a listing, not of a file.** Price, format and licence data below come from the live listing pages captured on 2026-11-29. They are not evidence that a file was downloaded.
2. **No asset is marked owned, licensed, downloaded or integrated without a file on disk and a hash.** At the time of this version, no asset file exists on disk. Every acquisition field therefore reads `NOT ACQUIRED`.
3. **No substitute is an official asset.** Nothing generated, modelled or downloaded from elsewhere may be placed in `Assets/GAMORA_Official/` and labelled official.

The register is the parent document for:

- `GAMORA_Asset_Acquisition_Report.md` — what happened during acquisition and why.
- `GAMORA_Asset_Technical_Audit.md` — file-level condition, once files exist.
- `GAMORA_Asset_Integration_Matrix.md` — how each asset is used in gameplay.

---

## 2. Verification method

| Step | Method | Result |
|---|---|---|
| Listing reachable | HTTPS GET of each official URL, HTTP 200 | All four reachable |
| Listing metadata | Embedded `js-json-data-prefetched-data` JSON parsed from each page | All four parsed |
| Session state | Listing payload reports `/i/users/me` → `isAnonymous: true` | Not authenticated |
| Licence terms | `https://www.fab.com/eula` fetched and read | Fab Standard License summary captured |
| Local library | Search of `~/Library/Application Support/Epic`, `~/Downloads`, `~/Documents`, `~/Desktop` for `.fbx`, `.blend`, `.zip` | No Fab asset archives found |
| Download attempt | None performed | Would require authentication; deliberately not attempted |

Evidence files and their SHA-256 hashes are listed in Appendix A.

---

## 3. Summary table

| # | Asset | Publisher | Licence tiers | Price (USD) | Download formats | Acquisition | Unity status |
|---|---|---|---|---|---|---|---|
| 1 | Wooden Crate Low-poly PBR | Max3d | Personal, Professional | 0.00 / 0.00 | FBX, GLB, glTF, USDZ | NOT ACQUIRED | NOT IMPORTED |
| 2 | Power Cable | Quixel Megascans | Personal, Professional | 0.00 / 0.00 | FBX, glTF, GLB, USDZ, ZBrush | NOT ACQUIRED | NOT IMPORTED |
| 3 | Bridge | TAK0YT0 | CC-BY | 0.00 | FBX, OBJ, glTF, GLB, USDZ | NOT ACQUIRED | NOT IMPORTED |
| 4 | Military Radio | DTry | Personal, Professional | 0.00 / 10.99 | FBX, Blender, Unreal Engine | NOT ACQUIRED | NOT IMPORTED |

**All four are free at the Personal tier.** No purchase is required for any of the four. The Military Radio's 10.99 USD figure applies only to the Professional tier, which grants the same rights as Personal under the Fab Standard License and is not required for this project.

---

## 4. Asset records

### 4.1 Wooden Crate Low-poly PBR

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/22727fd0-7c3d-4a4b-9925-60fab76f7abb |
| **Fab listing ID** | `22727fd0-7c3d-4a4b-9925-60fab76f7abb` |
| **Exact asset name** | Wooden Crate Low-poly PBR |
| **Publisher** | Max3d |
| **Listing type** | 3D model |
| **First published** | 2024-10-03 |
| **Licence options** | Personal (0.00 USD), Professional (0.00 USD) |
| **Licence family** | Fab Standard License |
| **CC variant** | No (`isCc: false`, `isCc0: false`) |
| **Price** | Free at both tiers |
| **Download formats offered** | FBX; converted GLB, glTF, USDZ |
| **Source formats in package** | 3ds Max, Blender, Cinema 4D, Maya, ZBrush, FBX, OBJ, GLB, glTF, USD, USDZ, Unity, Unreal Engine, UEFN source and reference, additional files |
| **FBX available** | Yes — FBX is the primary downloadable format |
| **Acquisition status** | ACCESSIBLE, NOT DOWNLOADED — Epic account login required |
| **Downloaded filename** | None |
| **File format on disk** | None |
| **File size** | Not published on listing; not determinable before download |
| **SHA-256 of original** | None — no file |
| **Technical condition** | Not assessed at file level. Listing claims: low-poly, PNG textures, PBR metalness workflow, one texture set, "optimized for mobile games". Polygon count, scale, pivot and UV layout are unpublished and unverified. |
| **Processing requirements** | URP material conversion; collider generation; LOD decision; pivot and scale verification; texture import settings |
| **Gameplay use** | Searchable supply container; resource cache; camp storage; salvage crate |
| **Relevant missions** | M1, M2, M5, M11, M19, M20, M21, M22, M26, M29, M30 |
| **Unity integration status** | NOT IMPORTED |

**Notes.** The listing description is four short lines and publishes no dimensions, triangle count or LOD information. Because it is described as mobile-optimised, the likely triangle budget is low enough for a hero-adjacent prop, but this must be confirmed from the FBX. The "PBR metalness" note implies separate metallic and roughness maps rather than a Unity-packed mask; the URP conversion step is therefore mandatory, not optional.

---

### 4.2 Power Cable

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/629d72bb-c265-44ee-be42-9b943465eaa7 |
| **Fab listing ID** | `629d72bb-c265-44ee-be42-9b943465eaa7` |
| **Exact asset name** | Power Cable |
| **Publisher** | Quixel Megascans |
| **Listing type** | 3D model |
| **First published** | 2026-11-06 |
| **Licence options** | Personal (0.00 USD), Professional (0.00 USD) |
| **Licence family** | Fab Standard License (Megascans terms via Fab) |
| **CC variant** | No (`isCc: false`, `isCc0: false`) |
| **Price** | Free at both tiers |
| **Download formats offered** | FBX; glTF; GLB; USDZ; ZBrush |
| **Source formats in package** | ZBrush, FBX, glTF, GLB, USDZ |
| **FBX available** | Yes |
| **Acquisition status** | ACCESSIBLE, NOT DOWNLOADED — Epic account login required |
| **Downloaded filename** | None |
| **File format on disk** | None |
| **File size** | Not published on listing; not determinable before download |
| **SHA-256 of original** | None — no file |
| **Technical condition** | Not assessed at file level. Listing publishes: texel density 5388 px/m; physical size 0.32 m × 0.58 m × 0.09 m; closed mesh; maps AO, Displacement (high tier only), Specular, Basecolor, Bump, Cavity, Gloss, Normal, Roughness. |
| **Processing requirements** | URP conversion from Megascans map set; LOD generation; collider simplification; **scale reinterpretation — see note** |
| **Gameplay use** | Power-routing connector; relay splice; generator repair; radio restoration; electrical puzzle |
| **Relevant missions** | M6, M9, M12, M14, M26, M29, M30 |
| **Unity integration status** | NOT IMPORTED |

**Critical technical note — the asset is a plug, not a cable run.** The published physical size is 0.32 m × 0.58 m × 0.09 m. That is a short cord with a plug, consistent with the listing tags (`plug`, `adapter`, `cord`, `office`). It is **not** a multi-metre cable span. Any integration plan that assumes a long cable will fail at first import.

Two viable responses, both documented in the integration matrix:

1. Use the asset as the **connector prop** at each end of a run, with a custom tiled cable spline between them. This preserves the official asset in the role it was authored for.
2. Use the asset as a **short jumper lead** in tight spaces (cabinet, truck, relay hut) where 0.58 m is the correct scale.

The 0.58 m dimension must be confirmed in Blender before any prefab is authored. If the FBX imports at a different unit scale, the dimension check is the first validation gate.

---

### 4.3 Bridge

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/71b99663-eed6-40e0-9674-96b218efc974 |
| **Fab listing ID** | `71b99663-eed6-40e0-9674-96b218efc974` |
| **Exact asset name** | Bridge |
| **Publisher** | TAK0YT0 |
| **Listing type** | 3D model |
| **First published** | 2026-07-08 |
| **Licence options** | CC-BY (0.00 USD) |
| **Licence family** | Creative Commons Attribution |
| **CC variant** | Yes (`isCc: true`). The listing payload also sets `isCc0: true`, which conflicts with the licence name CC-BY. |
| **Price** | Free |
| **Download formats offered** | FBX; OBJ; glTF; GLB; USDZ |
| **Source formats in package** | FBX, OBJ, glTF, GLB, USDZ |
| **FBX available** | Yes |
| **Acquisition status** | ACCESSIBLE, NOT DOWNLOADED — Epic account login required |
| **Downloaded filename** | None |
| **File format on disk** | None |
| **File size** | Not published on listing; not determinable before download |
| **SHA-256 of original** | None — no file |
| **Technical condition** | Not assessed at file level. Listing publishes: full PBR texture set at 4096 × 4096. Triangle count, span dimensions, modularity and collision structure are unpublished. |
| **Processing requirements** | Attribution record; 4K → 2K/1K texture downscale; URP conversion; LOD generation; collider construction; span measurement; modular split if single mesh |
| **Gameplay use** | Ravine and river traversal; route unlock; mission progression gate; component transport route |
| **Relevant missions** | M4, M8, M17, M24, M25, M30 |
| **Unity integration status** | NOT IMPORTED |

**Licence note.** CC-BY requires attribution. The conflicting `isCc0` flag in the listing payload does not override the named licence. Until the downloaded package's `LICENSE` file is read, treat this asset as **attribution-required** and record the credit line in the project credits and in `GAMORA_Asset_Acquisition_Report.md` §6.

**Technical note.** A 4096 × 4096 texture set is disproportionate for a bridge viewed at 10–80 m in a performance-balanced game. Downscaling to 2048 for the hero bridge and 1024 for background instances is expected. The asset may be a single non-modular mesh; if so, it cannot be stretched to arbitrary ravine widths and must be used at its authored span, or split in Blender on copies.

---

### 4.4 Military Radio

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/3ede1715-cfb0-4645-9afa-0e3122e733ab |
| **Fab listing ID** | `3ede1715-cfb0-4645-9afa-0e3122e733ab` |
| **Exact asset name** | Military Radio |
| **Publisher** | DTry |
| **Listing type** | 3D model |
| **First published** | 2026-05-07 |
| **Licence options** | Personal (0.00 USD), Professional (10.99 USD) |
| **Licence family** | Fab Standard License |
| **CC variant** | No (`isCc: false`, `isCc0: false`) |
| **Price** | **Free at Personal tier.** Professional is 10.99 USD and grants identical rights. |
| **Download formats offered** | FBX; Blender; Unreal Engine |
| **Source formats in package** | FBX, `.blend`, Unreal Engine assets |
| **FBX available** | Yes |
| **Acquisition status** | ACCESSIBLE, NOT DOWNLOADED — Epic account login required. **Not payment-blocked at the Personal tier.** |
| **Downloaded filename** | None |
| **File format on disk** | None |
| **File size** | Not published on listing; not determinable before download |
| **SHA-256 of original** | None — no file |
| **Technical condition** | Not assessed at file level. Listing publishes: 2K–4K textures, no UDIMs, 11 meshes, triangulated, polycount 260–23,600 triangles, no LODs. |
| **Processing requirements** | LOD generation (none supplied); collider setup; interactive part separation; URP conversion; texture downscale for 4K maps; prefab assembly |
| **Gameplay use** | Fixed-station and vehicle radio; relay receiver; Warden radio; signal restoration and tuning interaction |
| **Relevant missions** | M2, M4, M6, M14, M22, M26, M28, M30 |
| **Unity integration status** | NOT IMPORTED |

**Licence note.** The Personal tier is free and, per the Fab Standard License summary, grants the same scope of rights as Professional: commercial use, modification, distribution inside a project, use with any compatible tool, and no credit obligation. The 10.99 USD Professional tier is therefore **not required**. Choosing Personal is a legitimate, non-bypassing path, not a workaround.

**Technical note.** Eleven meshes is a useful structure: knobs, handset, antenna and casing can be separated for interaction without cutting geometry. The absence of LODs is the main optimisation debt. A 23,600-triangle hero prop is acceptable for a single interactive radio; it is not acceptable for repeated set dressing, which should use the low-poly end of the 260-triangle range or an LOD1.

**Preview note.** The publisher's description links a Sketchfab viewer (`sketchfab.com/3d-models/rs-military-radio-e47a8919a7ae432eb91cc744a287e9f8`) for 3D inspection. That link is a preview, not an acquisition route. The official download remains the Fab listing above.

---

## 5. Cross-asset status matrix

| Check | Crate | Cable | Bridge | Radio |
|---|---|---|---|---|
| Listing reachable | Yes | Yes | Yes | Yes |
| Metadata captured | Yes | Yes | Yes | Yes |
| Free at Personal | Yes | Yes | Yes | Yes |
| FBX offered | Yes | Yes | Yes | Yes |
| Login required to download | Yes | Yes | Yes | Yes |
| Payment required | No | No | No | No (Personal) |
| File downloaded | No | No | No | No |
| File hashed | No | No | No | No |
| Mesh inspected | No | No | No | No |
| Imported into Unity | No | No | No | No |
| Used in a scene | No | No | No | No |

---

## 6. Ownership and licence status statement

No asset in this register is owned by NEXUS FORGE. No licence has been accepted. No file has been downloaded. What exists is a verified record of four public listings that are free to acquire at the Personal tier, and a documented, non-bypassing path to acquire them.

The following statements are **not** made anywhere in this documentation and must not be inferred:

- That the assets are downloaded.
- That the assets are licensed to the project.
- That the assets are imported.
- That the assets are integrated.
- That the assets are optimised.
- That the assets have been tested in Unity 6 URP.

---

## 7. Change control

| Version | Date | Change | Author |
|---|---|---|---|
| 1.0 | 2026-11-29 | Initial register; four listings verified; no files acquired | NEXUS FORGE |

Any future entry that changes an acquisition field must attach the file hash and the download timestamp. A register entry without a hash is not an acquisition.

---

## Appendix A — Evidence inventory

| File | Contents | SHA-256 |
|---|---|---|
| `_evidence/crate.html` | Captured listing page, Wooden Crate | `fe34c2aa867075f4eb6fc3581fe1d30b37babfcb72f09e0baa2720bfba65089b` |
| `_evidence/cable.html` | Captured listing page, Power Cable | `a5f55ec021af038568d64e6fd6f973a592845e63ff5098e1b4c32a08af725874` |
| `_evidence/bridge.html` | Captured listing page, Bridge | `c2c6ab78ad71840b02b0ebd9f66edf9d3b28efc7edd2018b9aa32d7b39d4602c` |
| `_evidence/radio.html` | Captured listing page, Military Radio | `94cf4704da3381d5953710be2b1ee600525da5b37e2e0f5cb54ddb94b06f31ff` |
| `_evidence/eula.html` | Captured Fab EULA and licence summary | `ff3c1def07c03416617f3f2353ec83621464fdcb9615fcd35ac6df6bddd75a32` |
| `_evidence/crate.json` | Parsed listing payload, Wooden Crate | `59e1b0d199d63abdd6454412abcc792789c7299a9ec684c9ffd6c93241536928` |
| `_evidence/cable.json` | Parsed listing payload, Power Cable | `4c29a717a61b896d43eae0f8360c54dc8aa8f7c3bc7ff66932be483c6705a999` |
| `_evidence/bridge.json` | Parsed listing payload, Bridge | `8383ba672f61516ae2cd545083baae4374fc707389b4154ba39cb6e6caa4e625` |
| `_evidence/radio.json` | Parsed listing payload, Military Radio | `5f943b6a1278d1530cc07e0fa64bf68f56ed62a296be7710b9fc32d128a95afe` |

Captures were taken on 2026-11-29. Listing content can change; re-verify before any future download.
