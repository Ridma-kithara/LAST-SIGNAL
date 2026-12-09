# LAST SIGNAL — MILITARY RADIO ACQUISITION DECISION

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-RADIO-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | AWAITING OWNER AUTHORIZATION — NO PURCHASE |
| Scope | The lawful options for the fourth official GAMORA asset: acquire the Fab Military Radio or use a clearly labelled alternative. |
| Authority | Decision support only. No purchase, cart, checkout, subscription, payment or licence acceptance has been or may be performed under this document. |
| Purpose | Give the owner an exact, lawful choice with costs, evidence, consequences and an authorization block. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only revalidation boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/`. Phase 7A has
> not been implemented.

## 1. Decision required

`GOV-09` requires the official Fab Military Radio to be acquired and imported, or
a lawful alternative to be formally chosen and the competition consequence
accepted. The official slot is currently empty.

**No purchase, cart, checkout, subscription, payment or licence acceptance has
been performed. This document authorises none of those actions by itself.**

## 2. Current position

| Field | Value |
|---|---|
| Requirement | `GOV-09` — Official Fab Military Radio is acquired and imported |
| Official listing | `https://www.fab.com/listings/3ede1715-cfb0-4645-9afa-0e3122e733ab` |
| Listing ID | `3ede1715-cfb0-4645-9afa-0e3122e733ab` |
| Publisher | DTry |
| Title | Military Radio |
| Formats | FBX; Blender; Unreal Engine |
| Embedded price | USD 0.00 Personal; USD 10.99 Professional |
| Storefront observed | `Buy now`, `Add to cart`, `Select a license`; no `Free` badge |
| Project status | `PAID_NOT_ACQUIRED` / `NOT_IMPORTED` |
| Official file | None |
| Official hash | None |
| Official Unity import | None |
| Official wrapper prefab | None |
| Current radio in project | In-house field receiver; not official |
| Poly Haven alternative | CC0 1.0; `ALTERNATIVE_FOR_PROTOTYPE_ONLY`; not official |
| Purchase / cart / checkout / payment / EULA | None |

## 3. Evidence

| Evidence | Path | Finding |
|---|---|---|
| Listing JSON | `Documentation/Assets/_evidence/radio.json` | DTry; Personal USD 0.00; Professional USD 10.99 |
| Listing HTML | `Documentation/Assets/_evidence/radio.html` | Paid storefront treatment; no `Free` badge |
| Manifest | `Assets/GAMORA_Official/_MANIFEST.csv` | `PAID_NOT_ACQUIRED`; `NOT_IMPORTED`; no filename or hash |
| Phase 1 acquisition report | `Documentation/04_Audit/PHASE_1_ASSET_ACQUISITION_REPORT.md` §5.2 | No transaction, no file |
| Phase 1 completion report | `Documentation/04_Audit/PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md` §4.4 | No checkout, cart, payment or EULA |
| Asset register | `Documentation/Assets/GAMORA_Official_Asset_Register.md` | Pre-acquisition; all four `NOT ACQUIRED` |
| Official directory | `Assets_External/GAMORA_Official/Military_Radio/Original/` | No official archive |

## 4. What is certain

1. The official radio is not in the project. There is no file, hash, provenance
   record or Unity import.
2. The in-house field receiver is an original project asset, not the Fab item.
3. The Poly Haven Vintage Radio Transceiver is CC0 and is labelled
   `ALTERNATIVE_FOR_PROTOTYPE_ONLY`. It is not the official asset and cannot
   satisfy `GOV-09`.
4. No purchase, cart, checkout, payment or EULA acceptance has occurred.
5. Three of the four official assets are acquired and imported; the radio is the
   only missing one.

## 5. What is uncertain

| Question | Evidence position | Consequence |
|---|---|---|
| Does the Personal tier check out at USD 0.00? | Embedded payload says yes; storefront shows a paid flow | Cannot assume; checkout must be observed by the owner |
| Does the storefront require the USD 10.99 Professional tier? | Professional price is displayed; Personal is in payload | Owner must decide whether to authorise USD 10.99 |
| What exactly does the Fab Standard License require at checkout? | Fab EULA captured; no radio-specific acceptance record | Owner must accept in their own account; team must not click through |
| Is the listing still live and unchanged? | Captured 2026-11-30 | Re-check before any authorised acquisition |

## 6. Option A — acquire the official radio

### 6.1 What the owner must do

1. Sign in to the owner's Fab account.
2. Open the listing and select the licence tier.
3. If the checkout confirms **USD 0.00 Personal**, complete the lawful free
   acquisition and download.
4. If the checkout requires **USD 10.99 Professional**, stop unless the owner has
   separately authorised that amount.
5. Accept the Fab licence/EULA personally, if acceptance is required.
6. Provide the downloaded archive to the team with the order/receipt evidence.

### 6.2 What the team does after a lawful acquisition

1. Record the archive filename, byte size and SHA-256.
2. Confirm the licence tier and price actually paid.
3. Extract and inspect the FBX/Blender/Unreal files; record mesh, material and
   texture facts.
4. Import into Unity 6 URP under `Assets/ThirdParty/GAMORA_Official/Military_Radio`.
5. Build a self-contained wrapper prefab with provenance, collider and the canon
   radio interaction.
6. Place it in a playable scene, exercise the interaction, capture the built
   player, and update the register to v1.1.
7. Add the required credit if the licence requires it.

### 6.3 Consequences

| Area | Consequence |
|---|---|
| Compliance | Moves the official position from 3/4 to 4/4 if the file, licence, hash and import are all verified |
| Gameplay | Enables the canon fixed-station/vehicle radio role and the 18 radio-set prop count |
| Schedule | Adds acquisition, inspection, import, wrapper, interaction, test and capture work |
| Cost | USD 0.00 only if the Personal checkout confirms it; otherwise USD 10.99 requires separate authorisation |
| Risk | Storefront/price change; licence terms; import quality; no guarantee the asset matches the art target |
| Evidence | Must retain order/receipt, licence record, archive hash and Unity test results |

## 7. Option B — lawful alternative

Option B means the official radio is **not** acquired. It must be declared
honestly. There are three lawful variants:

### B1 — Poly Haven CC0 prototype

- Licence: CC0 1.0; no attribution required.
- Status: `ALTERNATIVE_FOR_PROTOTYPE_ONLY`.
- Facts: 42,350 LOD0 triangles; 16 renderers; LODGroup 2 levels; wrapper GUID
  `4bdc8e1e34f594a30a0eaef9785902aa`.
- Consequence: visually usable prototype, but not the organiser asset. The
  submission must say 3/4 official assets and must not label it official.

### B2 — in-house field receiver

- Licence: project-owned original.
- Facts: 9,224 LOD0 / 3,505 LOD1 / 1,291 LOD2 triangles; 8 materials; 4K maps.
- Consequence: fully controlled and art-directable, but still not the organiser
  asset. Same 3/4 disclosure.

### B3 — commission a new original radio

- Licence: project-owned or commissioned, depending on the contract.
- Consequence: can meet the art target, but adds cost/time and still does not
  satisfy the official-asset requirement. Same 3/4 disclosure.

### 7.1 Consequences of Option B

| Area | Consequence |
|---|---|
| Compliance | Official asset requirement remains partial; GAMORA requirement 7 remains at risk |
| Gameplay | A radio can still function, but it is not the organiser-provided item |
| Schedule | Lower acquisition risk, but art/commission work remains |
| Cost | CC0 is free; in-house is internal cost; commission is a new cost |
| Honesty | Must declare 3/4 in the submission and credits; no official claim |
| Owner action | A formal descope/acceptance decision is still required |

## 8. Comparison

| Criterion | A — official acquisition | B — lawful alternative |
|---|---|---|
| Official asset count | 4/4 if verified | 3/4 |
| GAMORA requirement 7 | Strongest position | Partial; must be declared |
| Cost | USD 0.00 if Personal confirms; else USD 10.99 | CC0 free; in-house/commission cost |
| Owner involvement | Account login, tier selection, licence acceptance | Formal descope/acceptance |
| Legal risk | Licence/EULA must be read and accepted by owner | Lower, but commissioned rights need a contract |
| Schedule | Acquisition + import + tests | Art/commission + tests |
| Reversibility | Once acquired, the official file exists | Can still acquire later, but the submission date may not wait |

## 9. Recommendation

**Option A, Personal tier, only if the owner observes a USD 0.00 checkout.** If
the checkout requires USD 10.99, the owner must separately authorise that amount;
the team must not pay or accept the EULA on the owner's behalf. If the owner
declines both, **Option B1 or B2** is the honest fallback, with an explicit 3/4
official-asset declaration.

No recommendation here overrides the no-purchase instruction. The owner must
sign the authorization block before any acquisition step.

## 10. Owner authorization

| Role | Name | Decision | Amount authorised | Date |
|---|---|---|---:|---|
| Owner / Creative Director |  | ☐ A Personal ☐ A Professional ☐ B1 ☐ B2 ☐ B3 ☐ Defer | USD  |  |
| Producer |  | ☐ A Personal ☐ A Professional ☐ B1 ☐ B2 ☐ B3 ☐ Defer | USD  |  |

**Licence acceptance:** ☐ I will accept the Fab licence in my own account.

**Conditions / notes:** _______________________________________________________

## 11. Explicit no-action statement

As of this document:

- no cart was created;
- no checkout was opened;
- no payment method was entered;
- no subscription was started;
- no licence or EULA was accepted;
- no radio file was downloaded;
- no official radio claim was added to any project document.

## 12. Evidence index

| Evidence | Path | Hash / fact |
|---|---|---|
| Radio listing JSON | `Documentation/Assets/_evidence/radio.json` | DTry; 0.00 / 10.99 |
| Radio listing HTML | `Documentation/Assets/_evidence/radio.html` | Paid storefront; no Free badge |
| Asset manifest | `Assets/GAMORA_Official/_MANIFEST.csv` | `316fb45ea8ebb44eb4977e106e563755ef5d7d802470e958d83fb711526a3e0e` |
| Phase 1 acquisition | `Documentation/04_Audit/PHASE_1_ASSET_ACQUISITION_REPORT.md` | `4a595fe1db5073e3d527beafc7aa41fc0bc3b180dd9284689338663463c58319` |
| Phase 1 completion | `Documentation/04_Audit/PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md` | `0ff2ec0dc9edbb013e38b608c070ca8e279f391f25e67494678374fa3425a2de` |
| Official directory | `Assets_External/GAMORA_Official/Military_Radio/Original/` | No official file |
