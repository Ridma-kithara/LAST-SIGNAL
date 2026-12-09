# LAST SIGNAL — OFFICIAL ASSET REGISTER REVALIDATION

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-ASSET-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | COMPLETE — REGISTER v1.0 STALE; CONTROLLED REISSUE REQUIRED |
| Scope | Revalidation of the four GAMORA official Fab assets, their acquisition, licence, hash, import and scene-use evidence, and the status of the v1.0 register. |
| Authority | Evidence record and controlled-reissue proposal. Register v1.0 remains the historical document until v1.1 is approved; this file does not overwrite it. |
| Purpose | Establish exactly which official assets exist, what their licence and hash evidence is, where they are used, and what the register must correct. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only revalidation boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/`. Phase 7A has
> not been implemented.

## 1. Verdict

**Three of the four official GAMORA assets are acquired, verified and imported.
The fourth, the Military Radio, is not acquired.** The official register v1.0 is
stale: it records all four as `NOT ACQUIRED`, states that no file exists on disk,
and predates the 30 November acquisition. It must be reissued as v1.1, or
formally superseded, under `GOV-11`. It must not be overwritten in place.

No claim of “4/4 official assets” is supported. No claim that the Poly Haven
radio is official is supported. No purchase, cart, checkout, payment or licence
acceptance for the Military Radio has occurred.

## 2. Register identity

| Field | Value |
|---|---|
| Path | `Documentation/Assets/GAMORA_Official_Asset_Register.md` |
| Document ID | GAMORA-REG-001 |
| Version | 1.0 |
| Date of record | 2026-11-29 |
| SHA-256 | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` |
| Scope | The four GAMORA-mandated Fab assets only |
| Stated acquisition position | All four `NOT ACQUIRED` / `NOT IMPORTED` |
| Stated file position | “No asset file exists on disk” |
| Stated licence position | “No licence has been accepted” |
| Bridge publisher | `TAK0YT0` |
| Radio price | “Free at Personal tier”; Professional USD 10.99 |

The register was written before the 30 November 2026 acquisition window. It is
accurate as a pre-acquisition listing audit. It is not accurate as a current
acquisition record.

## 3. Evidence hierarchy

| Rank | Evidence | What it proves | Limitation |
|---:|---|---|---|
| 1 | Archive bytes and SHA-256 | The named archive exists and is the hashed file | Does not prove licence terms by itself |
| 1 | `Assets/GAMORA_Official/_MANIFEST.csv` | Recorded acquisition, size, hash, licence, import status | A project record, not a publisher artefact |
| 2 | Unity import path and wrapper prefab | The asset was imported and hardened for the project | Import success is not visual or gameplay quality |
| 2 | Prefab GUID and scene GUID check | Where the wrapper is referenced | A reference is not proof of gameplay use |
| 3 | Fab listing JSON/HTML | Listing title, publisher, formats, price data | A listing is not a file and not a licence deed |
| 3 | Phase 1 completion and Phase 3 reports | Acquisition, licence reading, import and test record | Project-authored evidence |
| 4 | Register v1.0 | Pre-acquisition listing audit | Superseded as a current status record |

The manifest hash is `316fb45ea8ebb44eb4977e106e563755ef5d7d802470e958d83fb711526a3e0e` (316fb45e…3e0e). The Phase 1 completion
report hash is `0ff2ec0dc9edbb013e38b608c070ca8e279f391f25e67494678374fa3425a2de`. The Phase 1 acquisition report hash is
`4a595fe1db5073e3d527beafc7aa41fc0bc3b180dd9284689338663463c58319`.

## 4. Acquisition facts

| Asset | Official listing | Publisher | Recorded licence | Archive | Bytes | Original SHA-256 | Status |
|---|---|---|---|---|---:|---|---|
| Wooden Crate Low-poly PBR | `22727fd0-7c3d-4a4b-9925-60fab76f7abb` | Max3d | Fab Standard License; free Standard download recorded | `wooden-crate-low-poly-pbr.zip` | 5,900,781 | `67ccbb4bf6212057d51728270794ee43a902d26246b255bec863dec5b91b4061` | `ACQUIRED_AND_VERIFIED` / `HARDENED_PREFAB_AND_TESTED` |
| Power Cable | `629d72bb-c265-44ee-be42-9b943465eaa7` | Quixel Megascans | Fab Standard License; free Standard download recorded | `power_cable_vgyiea1aw_mid.zip` | 9,406,069 | `ae2cd16d3dac8f0f388b263ee0131986911dd6de1b23d4f0d71f79f071cb2281` | `ACQUIRED_AND_VERIFIED` / `HARDENED_PREFAB_AND_TESTED` |
| Bridge | `71b99663-eed6-40e0-9674-96b218efc974` | `TAK0YT0` in listing capture; `kakoyto` in attribution/manifest | CC BY 4.0; attribution required | `bridge.zip`; separate `bridge.fbx` | 49,911,707; 595,580 | `b839323747d363b2d02eedf788a3113425358811bd613da9ab002126478ede4c`; `0d922c4239bfb212de126a9ea863ad80f6b9878c3e79d1885b034f6f4e0e49b8` | `ACQUIRED_AND_VERIFIED` / `HARDENED_PREFAB_AND_TESTED` |
| Military Radio | `3ede1715-cfb0-4645-9afa-0e3122e733ab` | DTry | Fab Standard License; not acquired | None | — | None | `PAID_NOT_ACQUIRED` / `NOT_IMPORTED` |

Exact local archive locations:

- `Assets_External/GAMORA_Official/Wooden_Crate/Original/wooden-crate-low-poly-pbr.zip`
- `Assets_External/GAMORA_Official/Power_Cable/Original/power_cable_vgyiea1aw_mid.zip`
- `Assets_External/GAMORA_Official/Bridge/Original/bridge.zip`
- `Assets_External/GAMORA_Official/Bridge/Original/bridge.fbx`

The bridge ZIP and the separate bridge FBX are both original downloads. The ZIP
contains `Bridge.blend` and the texture set; the FBX is a separate Fab format
download. The converted FBX contains a small diorama. The Earth and Water
environment meshes were excluded from the Unity prefab; the Bridge mesh itself is
intact. The original archive and textures remain unchanged.

## 5. Import and integration facts

| Asset | Unity import path | Wrapper prefab | Wrapper GUID | Mesh facts | Scene use |
|---|---|---|---|---|---|
| Wooden Crate | `UnityProject/Assets/ThirdParty/GAMORA_Official/Wooden_Crate` | `UnityProject/Assets/_Project/Prefabs/Official/PRP_Crate_Wooden_A.prefab` | `d4135ee3cadc2445d9c161a3a139a1f1` | 268 triangles; 0.600 m cube; BoxCollider; search interaction 1.2 s | Only `AssetVerification.unity` |
| Power Cable | `UnityProject/Assets/ThirdParty/GAMORA_Official/Power_Cable` | `UnityProject/Assets/_Project/Prefabs/Official/PRP_Cable_Power_A.prefab` | `6fcf5a5a5aa6d45a59d2085df9ddeabb` | 4,962 triangles; 0.584 × 0.093 × 0.321 m; three segmented BoxColliders; splice interaction 2.0 s | Only `AssetVerification.unity` |
| Bridge | `UnityProject/Assets/ThirdParty/GAMORA_Official/Bridge` | `UnityProject/Assets/_Project/Prefabs/Official/STR_Bridge_Kakoyto_A.prefab` | `80d4f3304ee0044a0aa834f701b5f6eb` | 5,036 triangles; non-convex deck MeshCollider; CC BY 4.0 attribution on provenance | Only `AssetVerification.unity` |
| Military Radio | None | None | None | No official mesh | None |

The scene check counted 12 GUID string occurrences per wrapper in
`AssetVerification.unity` and zero in `Island_Phase4.unity`, `Island_Phase5.unity`,
`Island_Phase6.unity`, `MainMenu.unity` and runtime scripts. The evidence is
`Documentation/04_Audit/Evidence/Master/OFFICIAL_ASSET_USAGE_CHECK.txt`.

**Consequence.** Acquisition and import are verified. Gameplay integration is
not. `GOV-08`, `TUL-13`, `TUL-14` and `TUL-15` remain partial until at least one
official prefab is placed in a playable scene, exercised, and captured in the
built player.

## 6. Licence and attribution findings

### 6.1 Wooden Crate and Power Cable

- The Fab listings record Personal and Professional tiers at USD 0.00 for both.
- The download modal exposed a single free `Standard License` download and did
  not expose a Personal/Professional selector in that flow.
- The acquisition is recorded under the Fab Standard License. No paid tier,
  cart, checkout or payment flow was opened.
- No attribution is required by the Fab Standard License.
- This revalidation does **not** claim that a “Personal” radio button was clicked;
  the evidence records a free Standard download.

### 6.2 Bridge

- The listing licence name is `CC-BY`; the captured licence link resolves to the
  Attribution 4.0 International deed. The package itself contains no licence
  deed. The conservative position is **CC BY 4.0, attribution required**.
- The listing payload contains both `isCc: true` and `isCc0: true`, which is
  internally inconsistent. The named licence and captured deed control; do not
  treat the asset as CC0.
- Required credit line, already recorded in
  `Assets_External/GAMORA_Official/Bridge/ATTRIBUTION.txt` and the Unity copy:
  `“Bridge” by kakoyto, licensed under CC BY 4.0
  (https://creativecommons.org/licenses/by/4.0/)`.
- The captured listing seller name is `TAK0YT0`; the attribution and manifest use
  `kakoyto`. This conflict is unresolved. Record both names and obtain an
  owner/legal attribution decision before final credits. Do not silently choose
  one.

### 6.3 Military Radio

- The official slot is empty: no archive, hash, provenance record or Unity import
  exists. `Assets_External/GAMORA_Official/Military_Radio/Original/` contains no
  official file.
- The embedded listing payload contains USD 0.00 Personal and USD 10.99
  Professional. The storefront showed `Buy now`, `Add to cart`, `Select a license`
  and no `Free` badge.
- Project status is `PAID_NOT_ACQUIRED`. This is a project decision, not proof
  that Fab has no zero-price tier.
- No cart, checkout, payment method or EULA acceptance was performed.
- The full decision is in `MILITARY_RADIO_ACQUISITION_DECISION.md`.

### 6.4 Prototype alternative and in-house prop

| Item | Licence | Facts | Status |
|---|---|---|---|
| Poly Haven Vintage Radio Transceiver | CC0 1.0 | 42,350 LOD0 triangles; 16 renderers; LODGroup with 2 levels; wrapper `PRP_Radio_Vintage_Prototype_A` GUID `4bdc8e1e34f594a30a0eaef9785902aa` | `ALTERNATIVE_FOR_PROTOTYPE_ONLY`; never official |
| In-house field receiver | Project-owned original | 9,224 LOD0 / 3,505 LOD1 / 1,291 LOD2 triangles; 8 materials; 4K maps | Not the official asset; label as in-house |

The Poly Haven wrapper is in `AssetVerification.unity` only. It is not the
official Fab Military Radio and does not satisfy `GOV-09` or GAMORA requirement 7.

## 7. Register defects

| ID | Defect in v1.0 | Evidence | Required correction |
|---|---|---|---|
| D-01 | All four assets are recorded `NOT ACQUIRED` / `NOT IMPORTED` | Three archives, hashes, imports and wrappers exist; Phase 1 completion report | Record 3 acquired + 1 not acquired in v1.1 |
| D-02 | “No asset file exists on disk” | The three archive paths above exist and hash correctly | Replace with per-asset file/hash fields |
| D-03 | Bridge publisher is `TAK0YT0` | Listing capture says `TAK0YT0`; attribution/manifest say `kakoyto` | Record both and mark the attribution unresolved |
| D-04 | Bridge licence handling does not record the `isCc`/`isCc0` conflict or the absent package deed | Listing payload; Phase 1 completion §4.3 | Record CC BY 4.0, attribution required, no package deed |
| D-05 | “No licence has been accepted” is a blanket current statement | Three assets are recorded under the Fab Standard License in the manifest/completion report; the exact click-through event is not logged | State the recorded licence per asset; do not invent an acceptance timestamp |
| D-06 | Version/date predate the acquisition | v1.0 dated 2026-11-29; acquisition 2026-11-30 | Reissue v1.1 with a change log |
| D-07 | Radio price is stated as flat “free at Personal” | Storefront paid flow; embedded USD 0.00 Personal / USD 10.99 Professional | State both the payload and the storefront, and the project status |

## 8. Controlled reissue proposal (v1.1)

Do not edit v1.0. Create v1.1, or a signed supersession note, containing:

| Field | v1.1 proposed content |
|---|---|
| Version / date | 1.1 / date of owner approval |
| Supersedes | v1.0, preserved unchanged |
| Summary | 3 acquired + 1 not acquired; 3 imported; 1 `PAID_NOT_ACQUIRED` |
| Per-asset acquisition | Archive filename, bytes, SHA-256, download date, listing ID |
| Per-asset licence | Fab Standard (crate/cable); CC BY 4.0 attribution-required (bridge); Fab Standard not acquired (radio) |
| Bridge publisher | `TAK0YT0` (listing capture) / `kakoyto` (attribution) — unresolved |
| Unity status | Import path, wrapper prefab, GUID, scene use |
| Radio | Empty slot; no file/hash; no purchase; no EULA; owner decision pending |
| Prototype | Poly Haven CC0, prototype only, not official |
| Evidence appendix | Manifest, Phase 1 completion, Phase 1 acquisition, archive hashes, scene check |
| Change log | One line per corrected field, with source |

The reissue is a reconciliation of evidence that already exists. It is not a new
acquisition claim and does not cure the missing radio.

## 9. What cannot be claimed

- “All four official assets are acquired.” False: the radio is not acquired.
- “The Military Radio is free and only authentication blocks it.” The payload and
  storefront conflict; this is an owner decision.
- “The Poly Haven radio is an official asset.” False.
- “The in-house field receiver is the official radio.” False.
- “The bridge publisher is resolved.” False: `TAK0YT0` and `kakoyto` conflict.
- “The official prefabs are integrated into gameplay.” False: they appear only in
  `AssetVerification.unity`.
- “A licence deed is inside the bridge package.” False: no deed was found; the
  captured CC BY 4.0 deed is the evidence.
- “A purchase or EULA acceptance occurred.” False for the radio.

## 10. Evidence index

| Evidence | Path | Hash / fact |
|---|---|---|
| Register v1.0 | `Documentation/Assets/GAMORA_Official_Asset_Register.md` | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` |
| Asset manifest | `Assets/GAMORA_Official/_MANIFEST.csv` | `316fb45ea8ebb44eb4977e106e563755ef5d7d802470e958d83fb711526a3e0e` |
| Phase 1 completion | `Documentation/04_Audit/PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md` | `0ff2ec0dc9edbb013e38b608c070ca8e279f391f25e67494678374fa3425a2de` |
| Phase 1 acquisition | `Documentation/04_Audit/PHASE_1_ASSET_ACQUISITION_REPORT.md` | `4a595fe1db5073e3d527beafc7aa41fc0bc3b180dd9284689338663463c58319` |
| Scene usage check | `Documentation/04_Audit/Evidence/Master/OFFICIAL_ASSET_USAGE_CHECK.txt` | 4 GUIDs; playable-scene count 0 |
| Bridge attribution | `Assets_External/GAMORA_Official/Bridge/ATTRIBUTION.txt` | CC BY 4.0; kakoyto |
| Radio listing capture | `Documentation/Assets/_evidence/radio.json` | DTry; USD 0.00 / 10.99 |
| Radio storefront capture | `Documentation/Assets/_evidence/radio.html` | `Buy now`; `Add to cart`; no `Free` badge |

## 11. Owner approval

| Role | Name | Decision | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Approve v1.1 ☐ Approve supersession ☐ Reject |  |
| Producer |  | ☐ Approve v1.1 ☐ Approve supersession ☐ Reject |  |
| Technical Art |  | ☐ Approve v1.1 ☐ Approve supersession ☐ Reject |  |

**Bridge attribution decision:** ______________________________________________

**Conditions / notes:** _______________________________________________________
