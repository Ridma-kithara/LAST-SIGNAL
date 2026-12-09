# GAMORA OFFICIAL ASSET REGISTER
## LAST SIGNAL — NEXUS FORGE

| Field | Value |
|---|---|
| Document ID | GAMORA-REG-001 |
| Version | 1.1 |
| Date of record | 4 December 2026 |
| Supersedes | v1.0 dated 2026-11-29, retained byte-for-byte at `Documentation/Assets/GAMORA_Official_Asset_Register.md` |
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Engine | Unity 6 URP |
| 3D pipeline | Blender → Unity |
| Register owner | NEXUS FORGE technical art |
| Scope | The four GAMORA-mandated Fab assets and the non-official field-radio prototype |
| Authority | Owner decision D10, 4 December 2026 (Phase 7A B3 controlled run); see `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD_v1.2_D9-D14.md` |
| Evidence root | `LAST_SIGNAL/Documentation/Assets/_evidence/`; `LAST_SIGNAL/Assets/GAMORA_Official/_MANIFEST.csv`; `LAST_SIGNAL/UnityProject/Assets/_Project/Data/Provenance/` |

---

## 1. Purpose and authority

This register is the authoritative record of the four official GAMORA assets and
the project's non-official field-radio prototype. It records what the listings
say, what was actually obtained, what was imported into Unity, and what remains
unacquired. It does not record intent as fact.

Three rules govern every entry:

1. **A listing page is evidence of a listing, not of a file.** Price, format and
   licence data come from the captured listing pages. They are not evidence that
   a file was downloaded.
2. **No asset is marked owned, licensed, downloaded or integrated without a file
   on disk and a hash.** The three acquired assets each have an original archive
   hash, an extracted-file hash manifest and a Unity import record.
3. **No substitute is an official asset.** The Poly Haven field radio is a
   prototype only. It is not the Fab Military Radio and does not satisfy the
   official radio slot.

This register supersedes v1.0. v1.0 was written before the three free assets were
acquired and therefore records the pre-acquisition state. It is retained intact
as historical evidence. Where v1.0 and this version conflict, this version wins
for the acquisition, licence and integration fields only.

The register is the parent document for:

- `GAMORA_Asset_Acquisition_Report.md` — the original listing/login record.
- `PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md` — acquisition, archive
  hashes, licence and import verification.
- `GAMORA_Asset_Technical_Audit.md` — file-level condition.
- `GAMORA_Asset_Integration_Matrix.md` — gameplay use.
- `Assets/GAMORA_Official/_MANIFEST.csv` — machine-readable acquisition manifest.
- `UnityProject/Assets/_Project/Data/Provenance/PROV_*.asset` — in-project
  provenance records.

---

## 2. What changed from v1.0

| Field | v1.0 (2026-11-29) | v1.1 (2026-12-04) |
|---|---|---|
| Wooden Crate | `NOT ACQUIRED` / `NOT IMPORTED` | `ACQUIRED_AND_VERIFIED` / `HARDENED_PREFAB_AND_TESTED` |
| Power Cable | `NOT ACQUIRED` / `NOT IMPORTED` | `ACQUIRED_AND_VERIFIED` / `HARDENED_PREFAB_AND_TESTED` |
| Bridge | `NOT ACQUIRED` / `NOT IMPORTED` | `ACQUIRED_AND_VERIFIED` / `HARDENED_PREFAB_AND_TESTED` |
| Military Radio | `NOT ACQUIRED` / `NOT IMPORTED` | `PAID_NOT_ACQUIRED` / `NOT_IMPORTED` (unchanged in substance) |
| Field radio | Not distinguished | Explicitly recorded as the non-official Poly Haven CC0 prototype |
| Licence statement | “All four are free at the Personal tier” conflated listing price with acquisition | Three Fab Standard/CC-BY acquisitions recorded separately; the radio's paid storefront treatment and the missing purchase are recorded explicitly |
| Official set | Implied 0/4 acquired | **3/4 acquired; 1/4 paid/not acquired** |

The v1.0 contradictions — “all four not acquired” alongside “all four free at
Personal” — are resolved here in favour of the verified files and the owner
decision. No purchase, cart, checkout, payment method or paid licence acceptance
occurred at any point.

---

## 3. Verification method

| Step | Method | Result |
|---|---|---|
| Fab listing identity | Captured listing HTML/JSON for all four assets | All four listing IDs, publishers and URLs match the original brief |
| Acquisition | Authenticated My Library download of the three free assets | Three archives present on disk |
| Archive integrity | `unzip -t` on each archive | All three passed |
| Archive hashes | SHA-256 of the original archives | Recorded in §5 and in `_MANIFEST.csv` |
| Extracted-file hashes | Per-asset `HASHES.sha256` manifests under `Assets_External/GAMORA_Official/*/Extracted/` | Present and verified |
| Licence | Fab Standard License for Crate/Cable; CC BY 4.0 for Bridge | Recorded; Bridge attribution retained |
| Unity import | FBX imported into Unity 6 URP; URP materials authored | Three prefabs present |
| Hardening | Phase 3 wrapper prefabs, colliders, provenance, interaction stubs | 91/91 Phase 3 checks passed |
| Integration | Official wrappers placed in the playable Phase 6 scene and exercised by B3 gameplay | Recorded in the Phase 7A B3 report |
| Radio | Storefront capture and project decision | `PAID_NOT_ACQUIRED`; no licensed file, hash or import |

The Phase 1 completion report is the authoritative source for the archive names,
byte sizes and SHA-256 values reproduced below. The original Phase 1 acquisition
report remains the record of the earlier anonymous-session login block; it is not
the current acquisition record.

---

## 4. Summary table

| # | Asset | Publisher | Licence | Price (USD) | Acquisition | Unity status | Official? |
|---|---|---|---|---|---|---|---|
| 1 | Wooden Crate Low-poly PBR | Max3d | Fab Standard License (Personal) | 0.00 | **ACQUIRED_AND_VERIFIED** | **IMPORTED / HARDENED / INTEGRATED** | Yes |
| 2 | Power Cable | Quixel Megascans | Fab Standard License (Personal) | 0.00 | **ACQUIRED_AND_VERIFIED** | **IMPORTED / HARDENED / INTEGRATED** | Yes |
| 3 | Bridge | kakoyto (listing previously recorded as TAK0YT0) | CC BY 4.0 | 0.00 | **ACQUIRED_AND_VERIFIED** | **IMPORTED / HARDENED / INTEGRATED** | Yes |
| 4 | Military Radio | DTry | Fab Standard License (Personal / Professional) | 0.00 Personal / 10.99 Professional | **PAID_NOT_ACQUIRED** | **NOT_IMPORTED** | Yes, but slot open |
| — | Vintage Radio Transceiver (prototype) | Poly Haven (Mateusz Sadek) | CC0 1.0 | 0.00 | `ALTERNATIVE_FOR_PROTOTYPE_ONLY` | **IMPORTED_AS_PROTOTYPE_ONLY** | **No** |

**Official set: 3 of 4 acquired.** The Military Radio is the only open official
slot. The in-project field radio is not a substitute for it.

---

## 5. Asset records

### 5.1 Wooden Crate Low-poly PBR

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/22727fd0-7c3d-4a4b-9925-60fab76f7abb |
| **Fab listing ID** | `22727fd0-7c3d-4a4b-9925-60fab76f7abb` |
| **Exact asset name** | Wooden Crate Low-poly PBR |
| **Publisher** | Max3d |
| **Licence** | Fab Standard License (Personal); attribution not required |
| **Price** | USD 0.00 at Personal and Professional |
| **Download formats** | FBX; GLB; glTF; USDZ |
| **Acquisition status** | `ACQUIRED_AND_VERIFIED` |
| **Downloaded archive** | `wooden-crate-low-poly-pbr.zip` (5,900,781 bytes) |
| **Original SHA-256** | `67ccbb4bf6212057d51728270794ee43a902d26246b255bec863dec5b91b4061` |
| **Extracted source** | `Crate/Crate.fbx` (40,400 bytes), SHA-256 `15875c66acbd91cb7b717bf118f37960cb31c9baac6306137a4a8fdc59962f2e` |
| **Unity import** | `UnityProject/Assets/ThirdParty/GAMORA_Official/Wooden_Crate` |
| **Hardened wrapper** | `Assets/_Project/Prefabs/Official/PRP_Crate_Wooden_A.prefab`; GUID `d4135ee3cadc2445d9c161a3a139a1f1` |
| **Provenance** | `Assets/_Project/Data/Provenance/PROV_Wooden_Crate.asset` |
| **Measured result** | 268 triangles; 0.600 m cube; BoxCollider; no LOD (trivial mesh) |
| **Integration** | Placed in `Island_Phase6.unity` as `OFFICIAL_Crate_Camp` and carryable crates; searchable in B3 |
| **Gameplay use** | Searchable supply crate; carryable stack step; camp storage dressing |
| **Status** | `IMPORTED / HARDENED / INTEGRATED` |

**Notes.** The wrapper is scaled to a 0.6 m cube so two crates make the 1.2 m
step described in Production Bible H.2.3. The Phase 3 validator checks the
collider, provenance and prompt. B3 adds the search behaviour and save state.

---

### 5.2 Power Cable

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/629d72bb-c265-44ee-be42-9b943465eaa7 |
| **Fab listing ID** | `629d72bb-c265-44ee-be42-9b943465eaa7` |
| **Exact asset name** | Power Cable |
| **Publisher** | Quixel Megascans |
| **Licence** | Fab Standard License (Personal); attribution not required |
| **Price** | USD 0.00 at Personal and Professional |
| **Download formats** | FBX; glTF; GLB; USDZ; ZBrush |
| **Acquisition status** | `ACQUIRED_AND_VERIFIED` |
| **Downloaded archive** | `power_cable_vgyiea1aw_mid.zip` (9,406,069 bytes) |
| **Original SHA-256** | `ae2cd16d3dac8f0f388b263ee0131986911dd6de1b23d4f0d71f79f071cb2281` |
| **Extracted source** | `Power_Cable_vgyiea1aw_Mid.fbx` (167,488 bytes), SHA-256 `b00c1ec347a9442f407c3901f13e7ccdd406d5fe49917e14a6b982fbd9a2c07f` |
| **Unity import** | `UnityProject/Assets/ThirdParty/GAMORA_Official/Power_Cable` |
| **Hardened wrapper** | `Assets/_Project/Prefabs/Official/PRP_Cable_Power_A.prefab`; GUID `6fcf5a5a5aa6d45a59d2085df9ddeabb` |
| **Provenance** | `Assets/_Project/Data/Provenance/PROV_Power_Cable.asset` |
| **Measured result** | 4,962 triangles; 0.584 × 0.093 × 0.321 m; three segmented BoxColliders; no LOD |
| **Integration** | Placed in `Island_Phase6.unity` as `OFFICIAL_Cable_Camp`, `OFFICIAL_Cable_Relay_A`, `OFFICIAL_Cable_Relay_B`; spliceable in B3 |
| **Gameplay use** | Camp/relay power connector; splice repair with a consumable kit |
| **Status** | `IMPORTED / HARDENED / INTEGRATED` |

**Critical scale note.** The asset is a short plug-and-cord prop, not a
multi-metre cable run. It is used as the connector at the camp and relay, with
the generated environment supplying the run. The published 0.58 m dimension was
confirmed on import within 5%.

---

### 5.3 Bridge

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/71b99663-eed6-40e0-9674-96b218efc974 |
| **Fab listing ID** | `71b99663-eed6-40e0-9674-96b218efc974` |
| **Exact asset name** | Bridge |
| **Publisher** | kakoyto (canon historically recorded as TAK0YT0) |
| **Licence** | CC BY 4.0; attribution required |
| **Price** | USD 0.00 |
| **Download formats** | FBX; OBJ; glTF; GLB; USDZ |
| **Acquisition status** | `ACQUIRED_AND_VERIFIED` |
| **Downloaded archives** | `bridge.zip` (49,911,707 bytes) plus separate `bridge.fbx` (595,580 bytes) |
| **Original SHA-256** | `b839323747d363b2d02eedf788a3113425358811bd613da9ab002126478ede4c` (`bridge.zip`); `0d922c4239bfb212de126a9ea863ad80f6b9878c3e79d1885b034f6f4e0e49b8` (`bridge.fbx`) |
| **Unity import** | `UnityProject/Assets/ThirdParty/GAMORA_Official/Bridge` |
| **Hardened wrapper** | `Assets/_Project/Prefabs/Official/STR_Bridge_Kakoyto_A.prefab`; GUID `80d4f3304ee0044a0aa834f701b5f6eb` |
| **Provenance** | `Assets/_Project/Data/Provenance/PROV_Bridge.asset` |
| **Measured result** | 5,036 triangles; 1.988 × 2.190 × 8.597 m; non-convex MeshCollider on the deck; BoxCollider on the bucket; static flags; no LOD |
| **Attribution** | “Bridge” by kakoyto, licensed under CC BY 4.0; recorded in `Bridge/ATTRIBUTION.txt` and `PROV_Bridge.asset` |
| **Integration** | Placed in `Island_Phase6.unity` as `STR_Bridge_Stream` across the stream; traversable and weight-tested in B3 |
| **Gameplay use** | Stream crossing; route unlock; load-limited traversal |
| **Status** | `IMPORTED / HARDENED / INTEGRATED` |

**Licence note.** CC BY 4.0 requires attribution. The listing payload's
conflicting `isCc0` flag does not override the named licence. The credit line is
retained in the project credits and provenance. Earth and Water diorama meshes
from the source FBX were excluded from the prefab; the originals remain untouched.

---

### 5.4 Military Radio (official slot — open)

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/3ede1715-cfb0-4645-9afa-0e3122e733ab |
| **Fab listing ID** | `3ede1715-cfb0-4645-9afa-0e3122e733ab` |
| **Exact asset name** | Military Radio |
| **Publisher** | DTry |
| **Licence options** | Fab Standard License (Personal 0.00 / Professional 10.99) |
| **Storefront treatment** | `Buy now`, `Add to cart`, `Select a license`; no `Free` badge |
| **Acquisition status** | **`PAID_NOT_ACQUIRED`** |
| **Downloaded file** | None |
| **SHA-256** | None — no file |
| **Unity status** | **`NOT_IMPORTED`** |
| **Official slot** | **OPEN** |
| **Decision** | D5: original Blender custom Military Radio replacement selected; no Fab purchase; a custom asset does not satisfy this slot |

**Notes.** The embedded listing payload contains a USD 0.00 Personal tier, but the
storefront presented a paid purchase flow. The project therefore records the item
as paid/not acquired. No cart, checkout, payment method or EULA acceptance was
performed. If the owner later elects to acquire the Personal tier at USD 0.00,
that is a new decision and must be recorded as such. It must not be described as
a free Phase 1 acquisition.

---

### 5.5 In-project field radio (non-official prototype)

| Field | Record |
|---|---|
| **Asset** | Vintage Radio Transceiver |
| **Publisher** | Poly Haven (Mateusz Sadek) |
| **Licence** | CC0 1.0 |
| **Source** | https://polyhaven.com/a/vintage_radio_transceiver |
| **Original file** | `vintage_radio_transceiver_2k.fbx` (1,530,908 bytes) |
| **SHA-256** | `739abdfe223e8e7250b4f67ef70d23af04d929e274e17bd537adc2831069e9b4` |
| **Unity prefab** | `Assets/ThirdParty/GAMORA_Official/Prefabs/Prototype_Vintage_Radio.prefab` |
| **Provenance** | `Assets/_Project/Data/Provenance/PROV_Radio_Prototype.asset` |
| **Status** | `ALTERNATIVE_FOR_PROTOTYPE_ONLY` / `IMPORTED_AS_PROTOTYPE_ONLY` |
| **Official?** | **No** |

This prototype is labelled as non-official. It is not a copy of the Fab Military
Radio and does not satisfy `GOV-09`. The official radio slot remains open until a
licensed file exists, has been hashed and is confirmed imported.

---

## 6. Custom-versus-official rule

| Category | Official GAMORA set | Project-created / prototype |
|---|---|---|
| Examples | Wooden Crate, Power Cable, Bridge, Military Radio | Multitool, field radio prototype, environment kit |
| May be labelled “official” | Yes, only with a recorded file, hash and licence | **No** |
| Counts toward the 4-asset GAMORA requirement | Yes | **No** |
| May replace an unacquired official slot | No | **No** |

The original Blender field radio is a legitimate custom asset and is used as
such. It is not counted in the official set and does not close the radio slot.

---

## 7. Cross-asset status matrix

| Check | Crate | Cable | Bridge | Radio |
|---|---|---|---|---|
| Listing reachable | Yes | Yes | Yes | Yes |
| Metadata captured | Yes | Yes | Yes | Yes |
| Official file on disk | Yes | Yes | Yes | **No** |
| Original archive hashed | Yes | Yes | Yes | **No** |
| Extracted-file manifest verified | Yes | Yes | Yes | **No** |
| Licence recorded | Yes | Yes | Yes | Listing only; not accepted |
| Unity import | Yes | Yes | Yes | **No** |
| Hardened wrapper | Yes | Yes | Yes | **No** |
| Placed in playable scene | Yes | Yes | Yes | No (prototype only) |
| Exercised by gameplay | Yes (B3 search) | Yes (B3 splice) | Yes (B3 traversal) | No |
| Official status | **Acquired** | **Acquired** | **Acquired** | **Paid / not acquired** |

---

## 8. Ownership and licence status statement

The three acquired assets are licensed to the project under the Fab Standard
License (Crate, Cable) and CC BY 4.0 (Bridge). The Bridge attribution is retained.
The Military Radio is **not** owned, licensed, downloaded or imported. No purchase
or paid licence acceptance has occurred.

The following statements are **not** made anywhere in this documentation and must
not be inferred:

- That the Military Radio is acquired, licensed, imported or integrated.
- That the Poly Haven field radio is an official GAMORA asset.
- That a custom asset closes the official radio requirement.
- That the official set is complete.

---

## 9. Change control

| Version | Date | Change | Author |
|---|---|---|---|
| 1.0 | 2026-11-29 | Initial register; four listings verified; no files acquired | NEXUS FORGE |
| 1.1 | 2026-12-04 | Controlled reissue under D10: three assets recorded as acquired, verified, imported and integrated; radio recorded `PAID_NOT_ACQUIRED`; custom prototype distinguished; v1.0 preserved byte-for-byte | NEXUS FORGE |

Any future entry that changes an acquisition field must attach the file hash and
the download timestamp. A register entry without a hash is not an acquisition.

---

## Appendix A — Evidence inventory

| Evidence | Path / value |
|---|---|
| Machine-readable manifest | `Assets/GAMORA_Official/_MANIFEST.csv` |
| Phase 1 completion report | `Documentation/04_Audit/PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md` |
| Phase 1 acquisition report | `Documentation/04_Audit/PHASE_1_ASSET_ACQUISITION_REPORT.md` (historical login evidence) |
| Crate archive hash manifest | `Assets_External/GAMORA_Official/Wooden_Crate/Extracted/HASHES.sha256` |
| Cable archive hash manifest | `Assets_External/GAMORA_Official/Power_Cable/Extracted/HASHES.sha256` |
| Bridge archive hash manifest | `Assets_External/GAMORA_Official/Bridge/Extracted/HASHES.sha256` |
| Bridge attribution | `Assets_External/GAMORA_Official/Bridge/ATTRIBUTION.txt`; `UnityProject/Assets/ThirdParty/GAMORA_Official/Bridge/ATTRIBUTION.txt` |
| Crate provenance | `UnityProject/Assets/_Project/Data/Provenance/PROV_Wooden_Crate.asset` |
| Cable provenance | `UnityProject/Assets/_Project/Data/Provenance/PROV_Power_Cable.asset` |
| Bridge provenance | `UnityProject/Assets/_Project/Data/Provenance/PROV_Bridge.asset` |
| Prototype provenance | `UnityProject/Assets/_Project/Data/Provenance/PROV_Radio_Prototype.asset` |
| Listing captures | `Documentation/Assets/_evidence/` (crate, cable, bridge, radio, EULA) |
| B3 gameplay evidence | `Documentation/04_Audit/PHASE_7A_B3_IMPLEMENTATION_AND_GATE_REPORT.md` |

---

*End of register v1.1.*
