# GAMORA ASSET ACQUISITION REPORT
## LAST SIGNAL — NEXUS FORGE

| Field | Value |
|---|---|
| Document ID | GAMORA-ACQ-001 |
| Version | 1.0 |
| Date | 2026-11-29 |
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Scope | Acquisition of four GAMORA-mandated Fab assets |
| Result | 0 of 4 downloaded; 4 of 4 verified accessible and free; all 4 login-gated |
| Purchase made | None |
| Access control bypassed | None |

---

## 1. Executive summary

All four official assets exist, are published, are reachable, and are **free at the Personal licence tier**. None requires payment. None is region-locked in the captured listing data. None has been withdrawn.

None has been downloaded, because Fab requires an authenticated Epic Games account to add an asset to a library and retrieve its files. The session used for this audit was anonymous. Downloading was therefore not possible without either credentials or a manual step by the project owner.

This is a **login gate, not a payment gate**. That distinction matters: the project does not need a budget to complete this task. It needs one authenticated browser session.

No attempt was made to bypass the gate. No scraping of protected download endpoints, no cookie reuse, no third-party mirror, no substitute model.

---

## 2. What was done

| # | Action | Outcome |
|---|---|---|
| 1 | Requested each of the four official listing URLs over HTTPS | HTTP 200 for all four |
| 2 | Captured the full listing HTML as evidence | 4 files, 491 KB–514 KB each |
| 3 | Parsed the embedded listing payload JSON | Title, publisher, licence tiers, prices, formats, descriptions extracted |
| 4 | Checked session state in the payload | `isAnonymous: true` — no Epic account session |
| 5 | Read the Fab EULA licence summary | Confirmed Personal and Professional grant identical rights |
| 6 | Searched the local machine for prior Fab downloads | No `.fbx`, `.blend` or asset `.zip` found in Downloads, Documents, Desktop or Epic support folders |
| 7 | Hashed all evidence files | Recorded in the register, Appendix A |
| 8 | Created the asset folder contract | `Assets/GAMORA_Official/` with per-asset `Original`, `Extracted`, `Unity_Ready` |
| 9 | Attempted download | Not attempted — would require authentication |

---

## 3. Per-asset acquisition outcome

### 3.1 Wooden Crate Low-poly PBR — Max3d

**Outcome: accessible, free, not downloaded.**

The listing is live. Both licence tiers are priced at 0.00 USD. FBX is the primary downloadable format. The page offers no anonymous download path.

- Blocker: Epic account login.
- Payment required: no.
- Manual action needed: yes — add to library and download the FBX package.

### 3.2 Power Cable — Quixel Megascans

**Outcome: accessible, free, not downloaded.**

The listing is live. Both tiers are 0.00 USD. FBX is available. Megascans assets are distributed through Fab and are subject to the same account gate.

- Blocker: Epic account login.
- Payment required: no.
- Manual action needed: yes.
- Additional note: the published physical size (0.32 × 0.58 × 0.09 m) identifies this as a plug-and-cord prop, not a cable run. This affects integration, not acquisition.

### 3.3 Bridge — TAK0YT0

**Outcome: accessible, free, not downloaded.**

The listing is live under CC-BY at 0.00 USD. FBX and OBJ are both offered. CC-BY does not remove the account gate; it changes the obligations after acquisition.

- Blocker: Epic account login.
- Payment required: no.
- Manual action needed: yes.
- Additional obligation: attribution.

### 3.4 Military Radio — DTry

**Outcome: accessible, free at Personal tier, not downloaded.**

This is the asset most likely to be assumed paid. It is not. The listing carries two tiers:

| Tier | Price | Rights |
|---|---|---|
| Personal | 0.00 USD | Full Fab Standard License scope |
| Professional | 10.99 USD | Identical scope |

The Fab EULA summary states: *"Both pricing tiers (Personal and Professional) grant you the same scope of rights."* The Professional tier is a support-the-publisher option, not a capability unlock.

- Blocker: Epic account login.
- Payment required: **no**, if the Personal tier is selected.
- Manual action needed: yes.

**UI note.** Unlike the other three listings, which display a plain "Free" label, the Military Radio page presents a licence selector with a cart and a "Buy now" control, because it carries two price tiers. Selecting **Personal (0.00 USD)** completes at zero cost. A checkout screen may still ask for account details and, depending on region, a billing address for tax purposes. No card is charged and no payment method is required for a 0.00 USD line item. Do not select Professional.

---

## 4. Why no download occurred

Fab's download flow is:

1. An authenticated Epic Games account.
2. The listing added to the account's library (a zero-value transaction for free assets).
3. Licence acceptance.
4. Retrieval of the package from the library, either in the browser or through the Epic Games Launcher / Fab integration.

Step 1 was absent. Steps 2–4 cannot occur without it. There is no public, unauthenticated file URL on a Fab listing page, and constructing one would be an access-control bypass. That was not attempted.

The audit environment also had no stored Epic session: the listing payload reported an anonymous user, and no Epic library directory containing Fab content was present on disk.

---

## 5. Manual acquisition instructions

These steps are for the project owner. They require no purchase.

### 5.1 One-time setup

1. Open a browser and go to `https://www.fab.com`.
2. Sign in with an Epic Games account, or create one. A free account is sufficient.
3. Accept the Fab terms if prompted.

### 5.2 For each of the four listings

1. Open the official URL from the table below.
2. Confirm the page title matches the expected asset name.
3. Select the **Personal** licence tier. Do not select Professional.
4. Use the listing's acquisition control to add the asset to your library. For a free asset this completes at 0.00 USD; no card is charged.
   - For the Military Radio the control is a licence selector plus cart. Choose **Personal (0.00 USD)**, not Professional (10.99 USD). The checkout total must read 0.00 before you confirm.
5. Accept the licence when prompted.
6. Open **My Library**, locate the asset, and choose **Download**.
7. In the download dialog, select **FBX** as the format where a choice is offered. For the Military Radio, FBX is included alongside Blender and Unreal Engine formats; download the package and use the FBX inside it.
8. Save the downloaded archive **unmodified** into the matching `Original/` folder using the exact filenames below.

### 5.3 Destination paths

| Asset | Official URL | Save archive to |
|---|---|---|
| Wooden Crate | https://www.fab.com/listings/22727fd0-7c3d-4a4b-9925-60fab76f7abb | `LAST_SIGNAL/Assets/GAMORA_Official/Wooden_Crate/Original/` |
| Power Cable | https://www.fab.com/listings/629d72bb-c265-44ee-be42-9b943465eaa7 | `LAST_SIGNAL/Assets/GAMORA_Official/Power_Cable/Original/` |
| Bridge | https://www.fab.com/listings/71b99663-eed6-40e0-9674-96b218efc974 | `LAST_SIGNAL/Assets/GAMORA_Official/Bridge/Original/` |
| Military Radio | https://www.fab.com/listings/3ede1715-cfb0-4645-9afa-0e3122e733ab | `LAST_SIGNAL/Assets/GAMORA_Official/Military_Radio/Original/` |

### 5.4 Naming convention for saved archives

Keep the filename Fab supplies. If Fab supplies a UUID-style name, prefix it for legibility without altering the file:

```
Wooden_Crate__<fab-filename>.zip
Power_Cable__<fab-filename>.zip
Bridge__<fab-filename>.zip
Military_Radio__<fab-filename>.zip
```

Renaming an archive is acceptable. Renaming files *inside* the archive is not, until they are copied to `Extracted/`.

### 5.5 After download

Tell the assistant that the four archives are in place. The next steps are:

1. Hash each archive and record it in the register.
2. Extract to `Extracted/` without modifying the originals.
3. Run the file-level technical audit.
4. Produce `Unity_Ready/` outputs and record the Unity import result.

---

## 6. Licence obligations to carry forward

| Asset | Licence | Attribution required | Redistribution limits |
|---|---|---|---|
| Wooden Crate | Fab Standard License (Personal) | No | May not resell or redistribute the asset standalone |
| Power Cable | Fab Standard License (Personal) | No | Same |
| Bridge | CC-BY | **Yes** | Governed by Creative Commons Attribution terms |
| Military Radio | Fab Standard License (Personal) | No | May not resell or redistribute the asset standalone |

### 6.1 Permitted under the Fab Standard License

- Use commercially or privately.
- Modify and adapt for the project.
- Distribute the finished project containing the assets.
- Use with any compatible tool, including Unity. The licence is not limited to Unreal Engine.
- Share with collaborators working on the project.

### 6.2 Not permitted

- Reselling or redistributing the asset on a standalone basis.
- Redistributing the raw asset files as an asset pack.
- Claiming authorship of the original asset.

### 6.3 Bridge attribution line

Until the downloaded package's licence file is read, use this credit:

> Bridge model by TAK0YT0, licensed under CC-BY, obtained via Fab.

If the package ships a CC0 deed instead, the credit becomes optional but should be retained. The listing payload contains conflicting flags (`isCc: true`, `isCc0: true`) against a licence named CC-BY; the package licence file is the tiebreaker.

### 6.4 What the project must not say

The project must not describe these assets as "created by NEXUS FORGE". They are third-party assets used under licence. Credits must reflect that.

---

## 7. Classification of the four assets

As requested, the four buckets:

### 7.1 Verified and downloaded

**None.**

No file exists on disk. No hash exists. Nothing in `Original/`, `Extracted/` or `Unity_Ready/` is populated.

### 7.2 Accessible but not downloaded

**All four.**

| Asset | Accessible | Free | FBX | Blocker |
|---|---|---|---|---|
| Wooden Crate | Yes | Yes | Yes | Epic login |
| Power Cable | Yes | Yes | Yes | Epic login |
| Bridge | Yes | Yes | Yes | Epic login |
| Military Radio | Yes | Yes (Personal) | Yes | Epic login |

### 7.3 Login or payment blocked

**Login-blocked: all four. Payment-blocked: none.**

This is the important finding. The task anticipated that the Military Radio might require payment. It does not, at the Personal tier. The only gate on any of the four is authentication.

### 7.4 Awaiting manual upload

**None yet.** Manual upload becomes the required path only if the project owner cannot authenticate in the audit environment. In that case, all four move to this bucket simultaneously.

---

## 8. Risk register

| ID | Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|---|
| A-01 | No Epic account available to the team | Low | Blocks all four assets | Create a free account; one account suffices for all four |
| A-02 | Fab UI changes and the Personal tier is not obvious | Medium | Delay | Select the 0.00 USD tier; the 10.99 USD tier is never required |
| A-03 | Asset delisted between audit and download | Low | Loss of official asset | Captured evidence preserves the record; download promptly |
| A-04 | Bridge licence ambiguity (CC-BY vs CC0 flag) | Medium | Attribution dispute | Read the package licence file; default to attribution |
| A-05 | Power Cable is mistaken for a long cable run | High | Rework of power puzzles | Recorded in register and technical audit; design around connector role |
| A-06 | 4K textures imported without downscale | High | Performance and memory cost | Enforce texture budget in the technical audit |
| A-07 | Radio imported with no LODs into dense set dressing | Medium | Draw call and triangle cost | LOD0 hero only; low-poly variant elsewhere |
| A-08 | Asset used as decoration only | Medium | Fails the GAMORA gameplay requirement | Integration matrix binds each asset to a mechanic and a mission |

---

## 9. Compliance statement

This acquisition process did not:

- Purchase anything.
- Enter payment details.
- Bypass a login, paywall, licence acceptance or regional restriction.
- Use a third-party mirror, torrent, rip or reupload.
- Generate a substitute model and present it as official.
- Modify or overwrite any original file, because no original file exists.

This acquisition process did:

- Verify all four listings directly.
- Record publisher, licence, price and format data from the live pages.
- Preserve timestamped evidence with hashes.
- Create the folder contract required for a clean pipeline.
- Identify the single blocker precisely.
- Provide exact, lawful manual steps.

---

## 10. Sign-off condition

This report can move from `BLOCKED — AUTHENTICATION` to `COMPLETE` only when all four of the following are true:

1. Four archives exist in the four `Original/` folders.
2. Each archive has a recorded SHA-256.
3. Each archive has been extracted to `Extracted/` with originals untouched.
4. The technical audit has file-level findings, not listing-level claims.

Until then, the correct status of this task is: **audit complete, acquisition pending authentication.**
