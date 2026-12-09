# LAST SIGNAL — PHASE 1 ASSET ACQUISITION REPORT

**Project:** LAST SIGNAL
**Team:** NEXUS FORGE
**Studio:** RK VANTAGE GAMES
**Competition:** GAMORA 2026
**Document ID:** GAMORA-P1-ACQ-001
**Version:** 1.0
**Date of record:** 30 November 2026
**Scope:** Official GAMORA Fab assets — acquisition, verification and status
**Staging root:** `LAST_SIGNAL/Assets_External/GAMORA_Official/`
**Manifest:** `LAST_SIGNAL/Assets/GAMORA_Official/_MANIFEST.csv`
**Evidence root:** `LAST_SIGNAL/Documentation/Assets/_evidence/phase1_20261130/`
**Phase 1 official result:** `INCOMPLETE — BLOCKED ON OWNER AUTHENTICATION`
**Official files acquired:** 0 of 3 free; 0 of 1 paid
**Prototype alternative acquired:** 1 (not an official asset)

> **Status update (30 November 2026):** The three free official assets have
> since been acquired, verified and imported into Unity 6 URP. The Military
> Radio remains `PAID_NOT_ACQUIRED`. This document is retained as the Phase 1
> listing/login evidence report; the current acquisition, licence, import and
> test-scene record is
> `Documentation/04_Audit/PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md`.

---

## 1. Executive summary

Phase 1 confirmed that the three free GAMORA Fab listings are live, unchanged in
identity, and priced at USD 0.00. It did not acquire them. Fab requires an
authenticated Epic Games account to add a listing to a library and retrieve its
files. The audit session was anonymous (`/i/users/me` → `isAnonymous: true`), and
no unauthenticated download path was available or attempted. No access control
was bypassed and no purchase was made.

The fourth asset, Military Radio, was not acquired. The storefront presents a
paid purchase flow (`Buy now`, `Add to cart`, `Select a license`) and no `Free`
label. The embedded listing data shows a USD 10.99 Professional tier and a USD
0.00 Personal tier. Per the Phase 1 instruction, no checkout was initiated and
the asset is recorded `PAID_NOT_ACQUIRED`. This is a project status decision, not
a claim that no zero-price tier exists; §5.2 states the evidence precisely.

Because official acquisition is login-gated, one legitimate CC0 model was
acquired as a prototype stand-in: **Vintage Radio Transceiver** by Mateusz Sadek,
published by Poly Haven. All nine files match the publisher's MD5 and byte size.
It is staged under `Military_Radio/Alternative_PolyHaven_Vintage_Radio_Transceiver/`
and marked `ALTERNATIVE_FOR_PROTOTYPE_ONLY`. It is not an official GAMORA asset,
does not satisfy the organiser-asset requirement, and must not be presented as a
copy of the Fab Military Radio.

**What this report does not claim.** No official asset file exists. No Fab
licence was accepted. No Unity project was created and nothing was imported. No
playtest, performance measurement, build or GAMORA sign-off exists. The
compliance verdict for requirement 7 is unchanged: `MET (PARTIAL)`.

---

## 2. Authority, inputs and rules

### 2.1 Authoritative inputs

| Input | Version / state | Use in this pass |
|---|---|---|
| `02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | v1.5, current | Asset role and mission binding |
| `03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | v1.3, current | Integration rules and asset mechanics |
| `04_Audit/Master_Audit_Report.md` | current | Audit status and open blockers |
| `04_Audit/FINAL_CORRECTION_AND_REAUDIT_REPORT.md` | 30 Nov 2026 | Prior completed correction pass |
| `Assets/GAMORA_Official_Asset_Register.md` | v1.0 | Listing facts and prior status |
| `Assets/GAMORA_Asset_Acquisition_Report.md` | v1.0 | Prior acquisition attempt and manual steps |
| `Assets/GAMORA_Asset_Technical_Audit.md` | v1.0 | Intended file-level audit method |
| `Assets/GAMORA_Asset_Integration_Matrix.md` | v1.0 | Intended mission usage |
| `Assets/GAMORA_Official/_MANIFEST.csv` | pre-Phase 1 | Manifest to update |

### 2.2 Rules applied

1. Free assets only. No purchase, no card, no paid tier.
2. Official Fab listings only. No mirrors, reuploads, rips or third-party copies
   of the four official assets.
3. No licence bypass, no cookie replay, no protected-endpoint scraping, no
   constructed download URL.
4. An EULA is accepted only through the normal authorised user flow. If that
   needs the owner, stop and hand over exact steps.
5. Downloads stay outside any Unity project.
6. `Original/` is never edited, renamed or overwritten.
7. A listing page is evidence of a listing, not of a file. No status may read
   `ACQUIRED_AND_VERIFIED` without a file on disk and a hash.
8. No substitute is recorded as an official asset.
9. Historical reports and approved documentation releases are not overwritten.
   This report is additive.

### 2.3 Status vocabulary

| Status | Meaning in this report |
|---|---|
| `ACQUIRED_AND_VERIFIED` | File on disk, hash recorded, contents inspected |
| `FREE_AVAILABLE_NOT_DOWNLOADED` | Listing live and free, but no file on disk |
| `PAID_NOT_ACQUIRED` | Paid listing, no transaction, no file |
| `ALTERNATIVE_FOR_PROTOTYPE_ONLY` | Legitimate non-official stand-in, clearly labelled |
| `UNVERIFIED` | Claim not tested |

---

## 3. Method

1. Read the current Story Bible, Production Bible, audit reports and v1.0 asset
   documents to fix the intended role of each asset and the prior status.
2. Search the machine for pre-existing Fab downloads before creating anything:
   `~/Downloads`, `~/Desktop`, `~/Documents`, `~/Library/Application Support/Epic`.
   No Fab archive was found; the Epic Games Launcher is not installed.
3. Fetch each official listing over HTTPS with a normal browser user agent.
   Record HTTP status, capture the full HTML, and extract the embedded
   `js-json-data-prefetched-data` JSON.
4. Parse title, seller, licence tiers, prices, formats and session state from the
   embedded JSON. Do not infer price from page prose alone.
5. Determine whether the download control is available to an anonymous session.
6. Create the external staging tree and leave the official `Original/` folders
   empty when no legitimate file exists.
7. For the paid asset, confirm the purchase flow and stop. Do not add to cart.
8. For the prototype alternative, use the publisher's public file API, download
   individual files, and verify every file against the published MD5 and size.
9. Record SHA-256 for every acquired file and for every evidence capture.
10. Update the manifest, write this report, and leave the v1.0 asset documents
    and the approved compliance checklist untouched.

---

## 4. Official listing verification

All four pages returned HTTP 200 on 2026-11-30 at approximately 04:01 UTC. Titles
and listing IDs matched the manifest. The session was anonymous on all four.

| Asset | Listing ID | Live title | Seller (live) | Tiers and price | Free label | Primary CTA | Formats stated |
|---|---|---|---|---|---|---|---|
| Wooden Crate | `22727fd0-7c3d-4a4b-9925-60fab76f7abb` | Wooden Crate Low-poly PBR | Max3d | Personal 0.00; Professional 0.00 | Yes | Add to My Library | FBX; converted GLB, glTF, USDZ |
| Power Cable | `629d72bb-c265-44ee-be42-9b943465eaa7` | Power Cable | Quixel Megascans | Personal 0.00; Professional 0.00 | Yes | Add to My Library | FBX; glTF; GLB; USDZ; ZBrush |
| Bridge | `71b99663-eed6-40e0-9674-96b218efc974` | Bridge | kakoyto | CC-BY; 0.00 | Yes | Add to My Library | FBX; OBJ; glTF; GLB; USDZ |
| Military Radio | `3ede1715-cfb0-4645-9afa-0e3122e733ab` | Military Radio | DTry | Personal 0.00; Professional 10.99 | No | Buy now / Add to cart / Select a license | FBX; Blender; Unreal Engine |

Two listing-level discrepancies are recorded rather than smoothed over:

- **Bridge seller name.** The live `sellerName` is `kakoyto`. The v1.0 register
  records `TAK0YT0`. The listing ID is unchanged, so this is the same listing
  with a changed display name. The manifest now records the live value and the
  prior value.
- **Military Radio price presentation.** The listing data contains a USD 0.00
  Personal tier and a USD 10.99 Professional tier, but the page presents a paid
  flow and no `Free` label. See §5.2.

The exact evidence files and their SHA-256 hashes are in Appendix B.

---

## 5. Acquisition results

### 5.1 The three free assets — `FREE_AVAILABLE_NOT_DOWNLOADED`

**Result: 0 of 3 downloaded.**

The gate is authentication, not payment. Each free listing offers `Add to My
Library`; the captured page also contains a single `Sign in` prompt. The embedded
session object reports `isAnonymous: true`. Fab does not expose a public file URL
on the listing page, and the library/download endpoints are account-scoped.
Constructing or replaying such a URL would be an access-control bypass, so none
was attempted.

What was verified without a file:

- the listing exists and is reachable;
- the listing ID and title match the manifest;
- the price is USD 0.00 at the offered tier(s);
- FBX is among the stated formats;
- the download control is present;
- the session is not authenticated.

What was **not** verified:

- the contents of any package;
- the actual polygon count, scale, pivot, UV layout or texture set;
- the package's own licence file (including the Bridge CC-BY deed);
- the download file names, sizes or hashes.

No file was placed in `Wooden_Crate/Original/`, `Power_Cable/Original/` or
`Bridge/Original/`. The folders are empty by design.

### 5.2 Military Radio — `PAID_NOT_ACQUIRED`

**Result: no transaction, no file.**

The storefront shows `Buy now`, `Add to cart` and `Select a license`, and no
`Free` label. The embedded licence array contains:

| Tier | Price | Storefront treatment |
|---|---|---|
| Personal | USD 0.00 | Listed in embedded data |
| Professional | USD 10.99 | Paid tier; drives the purchase CTA |

The v1.0 acquisition report treated the USD 0.00 Personal tier as sufficient and
described a zero-value checkout. The Phase 1 instruction is stricter: the asset
is treated as paid, no checkout is to be initiated, and the status is
`PAID_NOT_ACQUIRED`. This report follows that instruction.

The label therefore means: **no purchase was made and no file exists**. It does
not assert that Fab shows no zero-price tier. If the owner later decides to
acquire the Personal tier at USD 0.00, that is a new decision, must be recorded
as such, and must not be described as a Phase 1 free-asset acquisition.

No cart was created, no checkout was opened, no payment method was entered and no
EULA was accepted for this listing.

### 5.3 Prototype alternative — `ALTERNATIVE_FOR_PROTOTYPE_ONLY`

**Result: 1 model acquired and verified. Not an official asset.**

| Field | Value |
|---|---|
| Asset | Vintage Radio Transceiver |
| Author | Mateusz Sadek |
| Publisher | Poly Haven |
| Source | `https://polyhaven.com/a/vintage_radio_transceiver` |
| Licence | CC0 1.0 Universal (public domain dedication) |
| Licence evidence | `https://polyhaven.com/license`, captured 2026-11-30 |
| Retrieved | 2026-11-30T04:03:45Z |
| Files | 1 FBX + 8 textures (2k tier) |
| Total size | 63,542,366 bytes |
| FBX size | 1,530,908 bytes |
| Polycount | 42,350 triangles (publisher metadata) |
| Verification | All 9 files match publisher MD5 and byte size |
| Staged at | `Assets_External/GAMORA_Official/Military_Radio/Alternative_PolyHaven_Vintage_Radio_Transceiver/Original/` |

Why this model: it is a weathered olive-drab military radio transceiver with a
frequency dial, handset, antenna and Morse key — the same interaction silhouette
as the official prop — and it is CC0, so prototype use carries no attribution
obligation and no licence ambiguity. It was chosen over ripped or "free download"
mirrors of the official Fab model, which would have been illegitimate.

Known limitations, recorded so they are not discovered later as surprises:

- **Not official.** It cannot close the organiser-asset requirement and cannot
  appear in a compliance claim as the Military Radio.
- **Heavier than the official listing.** 42,350 triangles versus the official
  listing's stated 260–23,600 triangles across 11 meshes, no LODs. Prototype
  only; a shipping build would need decimation or LODs.
- **2k textures** versus the official listing's stated 2k–4k.
- **Texture paths do not resolve.** The FBX embeds authoring paths and some
  `.exr` references. The staged `.png`/`.jpg` set is complete for base colour,
  normal, roughness and metalness, but materials must be reassigned manually in
  Unity or Blender.
- **Scale and pivot unverified in engine.** Publisher dimensions are
  0.618 × 0.418 × 0.434 m; Unity import scale still needs checking.

The model was not imported into Unity. `Unity_Ready/` is empty.

---

## 6. Owner action required

The three free official assets can be acquired in one browser session. This is
the only remaining step for Phase 1 official acquisition. It needs the owner
because it requires an Epic Games sign-in and a licence acceptance.

### 6.1 One-time setup

1. Open a browser and go to `https://www.fab.com`.
2. Sign in with an Epic Games account, or create a free account.
3. Accept the Fab terms if prompted.

### 6.2 For each of the three free listings

| Asset | Official URL | Save the unmodified download to |
|---|---|---|
| Wooden Crate | `https://www.fab.com/listings/22727fd0-7c3d-4a4b-9925-60fab76f7abb` | `LAST_SIGNAL/Assets_External/GAMORA_Official/Wooden_Crate/Original/` |
| Power Cable | `https://www.fab.com/listings/629d72bb-c265-44ee-be42-9b943465eaa7` | `LAST_SIGNAL/Assets_External/GAMORA_Official/Power_Cable/Original/` |
| Bridge | `https://www.fab.com/listings/71b99663-eed6-40e0-9674-96b218efc974` | `LAST_SIGNAL/Assets_External/GAMORA_Official/Bridge/Original/` |

For each one:

1. Open the URL and confirm the page title matches the asset name.
2. Select the **Personal** licence tier. Do not select Professional.
3. Choose **Add to My Library**. A free asset completes at USD 0.00.
4. Accept the licence when prompted.
5. Open **My Library**, find the asset, and choose **Download**.
6. Select **FBX** as the format where a choice is offered. Keep the rest of the
   package as delivered.
7. Save the archive, unmodified, into the `Original/` folder in the table. Keep
   the filename Fab supplies. If it is a UUID-style name, prefix it for
   legibility without altering the file, e.g. `Wooden_Crate__<fab-name>.zip`.
8. Do not extract into `Original/`. Extraction, if needed, goes to `Extracted/`.

### 6.3 Military Radio

Do not purchase it as part of Phase 1. If the owner later decides to acquire the
Personal tier at USD 0.00, record that as a separate decision, confirm the
checkout total is USD 0.00 before confirming, and never select the USD 10.99
Professional tier. Until then the status stays `PAID_NOT_ACQUIRED`.

### 6.4 After the downloads

Tell the assistant that the archives are in place. The next pass will:

1. hash each archive and record SHA-256 in the manifest;
2. extract to `Extracted/` without modifying `Original/`;
3. inspect FBX/OBJ/glTF, textures, materials, scale, pivot and dependencies;
4. read the package licence files, including the Bridge CC-BY deed;
5. update the manifest to `ACQUIRED_AND_VERIFIED`;
6. only then consider `Unity_Ready/` outputs.

No Unity project should be created before that verification pass.

---

## 7. Verification record

### 7.1 What was verified

| Item | Method | Result |
|---|---|---|
| Listing reachability | HTTPS GET, browser user agent | All four HTTP 200 |
| Listing identity | Title and listing ID parsed from embedded JSON | All four match |
| Session state | `/i/users/me` → `isAnonymous` | `true` on all four |
| Free price | Licence array `price` values | 0.00 on all offered free tiers |
| Paid presentation | CTA and `Free` label counts | Radio has Buy now / cart, no Free label |
| Local pre-existing downloads | Filesystem search of standard locations | None found |
| Alternative file integrity | MD5 and byte size against Poly Haven API | 9 of 9 match |
| Alternative SHA-256 | Local `shasum -a 256` | Recorded in Appendix A |
| Alternative format | FBX binary header `Kaydara FBX Binary` | Valid FBX |
| Alternative licence | Poly Haven licence page captured | CC0 1.0 stated |

### 7.2 What was not verified

| Item | Reason |
|---|---|
| Official package contents | No download; authentication gate |
| Official file hashes | No file |
| Official polygon count, scale, pivot, UVs | No file |
| Fab EULA acceptance for these downloads | No download; no acceptance performed |
| Bridge package licence deed | Package not obtained; listing says CC-BY |
| Unity import behaviour | No Unity project created, by instruction |
| In-engine performance | No build, no playtest |

No statement in this report should be read as a licence verification of the
official assets beyond the listing-level tier names and prices recorded above.

---

## 8. Compliance impact

| Item | Before Phase 1 | After Phase 1 |
|---|---|---|
| Official assets on disk | 0 of 4 | 0 of 4 |
| Free official assets downloaded | 0 of 3 | 0 of 3 |
| Paid official asset purchased | No | No |
| Prototype alternative | None | 1, clearly non-official |
| Requirement 7 (organiser assets) | MET (PARTIAL) | MET (PARTIAL) — unchanged |
| Unity integration | None | None |

`Documentation/04_Audit/GAMORA_Compliance_Checklist.md` v1.1 is an approved
release and was **not** modified. Its requirement 7 verdict remains correct: the
documentation specifies meaningful use, but no official file exists locally. The
prototype alternative does not change that verdict and is not counted toward it.

The Phase 1 official acquisition is therefore **incomplete**, and the blocker is
external: one authenticated owner session.

---

## 9. Decisions and risks

| ID | Decision | Rationale |
|---|---|---|
| D-P1-01 | Do not bypass the Fab login gate | Access-control bypass is prohibited and would taint provenance |
| D-P1-02 | Record the radio as `PAID_NOT_ACQUIRED` | Phase 1 instruction; no checkout initiated |
| D-P1-03 | Stage outside Unity under `Assets_External/` | Keeps downloads out of any project and preserves originals |
| D-P1-04 | Use Poly Haven CC0 only as a prototype stand-in | Legitimate, verifiable, clearly non-official |
| D-P1-05 | Do not amend the v1.0 asset reports or the v1.1 checklist | Preserve approved releases; this report is additive |
| D-P1-06 | Record the live Bridge seller name `kakoyto` | Manifest must reflect the live listing, with the prior value noted |

| Risk | Severity | Mitigation |
|---|---|---|
| Official assets remain undownloaded | High | Owner completes §6; then verification pass |
| Alternative mistaken for official | High | Folder name, manifest class, source file, README and this report all label it non-official |
| Radio status misread as "no free tier exists" | Medium | §5.2 states the USD 0.00 Personal tier and the project decision explicitly |
| Bridge attribution missed | Medium | CC-BY credit retained until the package deed is read |
| Alternative too heavy for shipping | Medium | Prototype only; decimation/LOD pass required if retained |
| Texture paths break on import | Low | Manual material reassignment documented |

---

## 10. Records changed

| Path | Change |
|---|---|
| `Assets/GAMORA_Official/_MANIFEST.csv` | Rewritten with Phase 1 statuses, external paths, hashes and evidence notes; fifth row for the prototype alternative |
| `Assets/GAMORA_Official/README.md` | Rewritten to point at the external staging root and Phase 1 status |
| `Documentation/Assets/README.md` | Updated index: Phase 1 report pointer, external staging root, current status |
| `Assets_External/GAMORA_Official/README.md` | New staging-root status and folder contract |
| `Assets_External/.../Alternative_PolyHaven_Vintage_Radio_Transceiver/Original/SOURCE_AND_LICENSE.txt` | New provenance and licence record |
| `Assets_External/.../Alternative_PolyHaven_Vintage_Radio_Transceiver/Original/HASHES.sha256` | New per-file SHA-256 list |
| `Documentation/Assets/_evidence/phase1_20261130/` | New listing captures, Poly Haven captures, fetch log, evidence hashes |
| `Documentation/04_Audit/PHASE_1_ASSET_ACQUISITION_REPORT.md` | This report |

**Not changed:** Story Bible Part 1 v1.5, Production Bible Part 2 v1.3, Master
Audit Report, the four v1.0 asset documents (register, acquisition report,
technical audit, integration matrix), `GAMORA_Compliance_Checklist.md` v1.1, and
the five `Documentation/Final/` PDF/DOCX deliverables.

---

## 11. Phase 1 verdict

| Question | Answer |
|---|---|
| Are the three free official assets acquired? | **No — 0 of 3.** Login-gated. |
| Is the paid official asset acquired? | **No.** `PAID_NOT_ACQUIRED`. |
| Was any purchase made? | **No.** |
| Was any access control bypassed? | **No.** |
| Is there a legitimate prototype radio? | **Yes**, CC0, verified, non-official. |
| Can requirement 7 be marked MET? | **No.** Still `MET (PARTIAL)`. |
| What unblocks official acquisition? | One authenticated owner browser session, §6. |

**Phase 1 official acquisition status: `INCOMPLETE — BLOCKED ON OWNER
AUTHENTICATION`.** This is the honest result. The remaining work is a manual
sign-in and three downloads, followed by the verification pass in §6.4.

---

## Appendix A — Prototype alternative file inventory

Root:
`Assets_External/GAMORA_Official/Military_Radio/Alternative_PolyHaven_Vintage_Radio_Transceiver/Original/`

| File | Bytes | SHA-256 |
|---|---:|---|
| `vintage_radio_transceiver_2k.fbx` | 1,530,908 | `739abdfe223e8e7250b4f67ef70d23af04d929e274e17bd537adc2831069e9b4` |
| `textures/vintage_radio_transceiver_diff_2k.jpg` | 2,978,698 | `87f03f8ce4b48d78083609a91afc9172f09ffe572c622342c6352b04ab90356f` |
| `textures/vintage_radio_transceiver_nor_gl_2k.png` | 12,547,082 | `0964e306b007933644c6bfd8a7eb98488a88bfdab9555039d0babfd10c0fb494` |
| `textures/vintage_radio_transceiver_rough_2k.png` | 6,188,748 | `608b9d51e291d235ad3ca5467a86e71ec7d6c869d60815c443c2f335c0219ee4` |
| `textures/vintage_radio_transceiver_metal_2k.png` | 332,583 | `5041ddaeb4ca6103d8105a9b622f5fb3fbf28b4ad544c2297ba67ab31d37712e` |
| `textures/vintage_radio_transceiver_accessories_diff_2k.png` | 18,031,653 | `a40d33e2c520a1ed7ec718b82a61b3c42b76990a05371fe587893e4ad56c556f` |
| `textures/vintage_radio_transceiver_accessories_nor_gl_2k.png` | 12,970,593 | `7594a2f00b9391e331efaa682ba0afa7c3ccb163b6057a9532ec5f5eb2cf71aa` |
| `textures/vintage_radio_transceiver_accessories_rough_2k.png` | 8,058,268 | `080d61357f4b8fd83b0c9fdd74cc2a43816e39dcc279ba8e14e8ffe165aef4fe` |
| `textures/vintage_radio_transceiver_accessories_metal_2k.png` | 903,833 | `f65d3c79657acaffc86742f9c22eaae0826d8ce9a05ae872a72bf4a3195dc001` |
| **Total** | **63,542,366** | — |

Each file also matched the Poly Haven API MD5 and byte size at download time.
The MD5 list is retained in `Documentation/Assets/_evidence/phase1_20261130/polyhaven/vintage_radio_transceiver_files.json`.

---

## Appendix B — Evidence captures

Root: `Documentation/Assets/_evidence/phase1_20261130/`

| File | Bytes | SHA-256 |
|---|---:|---|
| `crate.html` | 491,977 | `089e50249ccbf6ba464d43a093a7bc2147353212b1711bd019c3b11fd4b9277f` |
| `cable.html` | 494,399 | `8ad7bb897f9dd2ba5c1fed529440a468cff955fb28d72093d6d77f40cced48f9` |
| `bridge.html` | 504,455 | `feded95da9df2ccfb15fb7341a1727fca2b2bd36d6452965bacf465dbf212160` |
| `radio.html` | 513,714 | `ddd5731f37c3a7315d5e56cc3a58b4c8991611db60a94af563921c222485eec3` |
| `fetch_log.tsv` | 305 | `ae96c3399ac6eafd32ebebc24f539c5ff33e2d45668a6b8ab86740d6d090a75e` |
| `captured_utc.txt` | 21 | `56c3c08b6a2b477090d54f59af6cf845ff523744a30b3073b0c4db7b4f1523a2` |
| `polyhaven/vintage_radio_transceiver.html` | 190,956 | `f4433684df3ef8ef4a411a83a4d5e4c1808fcc9845018b8efe6745b3ed2baab1` |
| `polyhaven/vintage_radio_transceiver_files.json` | 50,619 | `dd571113b2d9b14828d4ee8f46b96e27541809ac22ba38e7f79373a558af7bb7` |
| `polyhaven/vintage_radio_transceiver_info.json` | 1,155 | `c0df647dabd6329a2aeb069c81d29d0046f5d90c0a33cf0374ee2510f5b3992b` |
| `polyhaven/polyhaven_license.html` | 63,199 | `d6eb4c64b847ee38970cc6ae43923ef39449bd320d69ef647550a2d1c8398db7` |

The authoritative list is `EVIDENCE_SHA256.txt` in the same folder.

---

## Appendix C — Session and price evidence

The embedded listing JSON reports, for every page:

```json
"/i/users/me": {"isAnonymous": true, ...}
```

The licence arrays report:

| Asset | Licence entry | `price` | `discountedPrice` |
|---|---|---:|---|
| Wooden Crate | Personal | 0.0 | null |
| Wooden Crate | Professional | 0.0 | null |
| Power Cable | Personal | 0.0 | null |
| Power Cable | Professional | 0.0 | null |
| Bridge | CC-BY | 0.0 | null |
| Military Radio | Personal | 0.0 | null |
| Military Radio | Professional | 10.99 | null |

The page-level control counts are:

| Asset | `Free` label | `Add to My Library` | `Buy now` | `Add to cart` |
|---|---:|---:|---:|---:|
| Wooden Crate | 1 | 1 | 0 | 0 |
| Power Cable | 1 | 1 | 0 | 0 |
| Bridge | 1 | 1 | 0 | 0 |
| Military Radio | 0 | 0 | 1 | 1 |

These counts describe the captured HTML, not a visual screenshot. They are
sufficient to distinguish a free library-add flow from a paid purchase flow, and
they are not offered as a substitute for a screenshot.

---

## Appendix D — Paths that must stay empty until a legitimate file exists

```
Assets_External/GAMORA_Official/Wooden_Crate/Original/
Assets_External/GAMORA_Official/Power_Cable/Original/
Assets_External/GAMORA_Official/Bridge/Original/
Assets_External/GAMORA_Official/Military_Radio/Original/
```

Empty is a valid state. It means "no legitimate file", not "not started".
Do not fill these with substitutes, reuploads or recreated models.
