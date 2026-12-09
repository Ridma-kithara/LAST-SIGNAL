# LAST SIGNAL — `GOV-10` / `GOV-11` PUBLICATION REISSUE RECOMMENDATION

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-PUBS-REC-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Authority | Owner request for a separate review, 4 December 2026; D15 authorizes recommendation only, not a status change |
| Scope | `GOV-10` Production Bible v1.4 correction; `GOV-11` official asset register v1.1 |
| Status | **DISPOSITION RECORDED — BOTH ROWS REISSUED `VERIFIED_COMPLETE` UNDER D16 (v1.4)** |
| Classification | Internal competition record |

> **Disposition (4 December 2026).** This recommendation is superseded as a
> live action item by owner decision **D16**, recorded in
> `PHASE_7A_OWNER_DECISION_RECORD_v1.4_D16.md`. The owner authorized the
> controlled reissue of `GOV-10` and `GOV-11`; both evidence gates were
> re-verified independently and both rows were reissued as `VERIFIED_COMPLETE`
> in dataset **v1.4**. The original recommendation text below is retained
> unchanged as the pre-decision record. Overall `VERIFIED_COMPLETE` is now
> **49/329**; Phase 7A remains **11/45** because both rows are phase `OWNER`.
> Full detail: `PHASE_7A_GOV_10_GOV_11_REISSUE_REPORT.md`.

## 1. Question

D9 and D10 are recorded as executed publications. The owner asked for a separate
evidence-based recommendation on whether `GOV-10` and `GOV-11` now qualify for a
controlled dataset reissue.

This document answers that question. It does **not** change either row, does not
assign a decision identifier, and does not treat publication as automatic owner
acceptance. A separate explicit owner decision is required before any status
change.

## 2. Evidence inspected

| Evidence | Verified value / content |
|---|---|
| D9 decision | `PHASE_7A_OWNER_DECISION_RECORD_v1.2_D9-D14.md` §D9: approve and publish the §A.6.2 correction as v1.4; v1.3 must remain byte-identical |
| D10 decision | Same record §D10: reissue the official asset register as v1.1; record 3 acquired, radio paid/not acquired, Poly Haven prototype non-official; preserve v1.0 |
| Publication report | `PHASE_7A_B3_ENTRY_GATE_AND_PUBLICATION_REPORT.md`: records both publications and protected-source checks |
| Production Bible v1.4 | §A.6.2 carries the corrected acquisition state; §A.10.3 carries CH-005; hash `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` |
| Production Bible v1.3 | Preserved byte-for-byte; hash `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` |
| Official asset register v1.1 | 3 assets `ACQUIRED_AND_VERIFIED`; Military Radio `PAID_NOT_ACQUIRED` / `NOT_IMPORTED`; Poly Haven prototype explicitly non-official; hash `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` |
| Official asset register v1.0 | Preserved byte-for-byte; hash `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` |
| Acquisition manifest | `Assets/GAMORA_Official/_MANIFEST.csv`: three official assets `ACQUIRED_AND_VERIFIED`, radio `PAID_NOT_ACQUIRED`, prototype `PROTOTYPE_ALTERNATIVE_NOT_OFFICIAL` |
| Provenance assets | `PROV_Wooden_Crate`, `PROV_Power_Cable`, `PROV_Bridge`: `acquisitionStatus: ACQUIRED_AND_VERIFIED`; licences and source URLs match the register |
| Publication diff | `PHASE_7A_B3_PB_V1.4_DIFF.txt`: version/status/§A.6.2/CH-005 only |

## 3. Assessment against the recorded acceptance criteria

### 3.1 `GOV-10`

**Recorded acceptance criterion:** “Owner signs the correction; v1.4 carries the
approved paragraph and a change-log entry; v1.3 remains byte-identical.”

| Element | Evidence | Result |
|---|---|---|
| Owner approval | D9 records the owner's approval of the replacement text | **Satisfied** |
| Approved paragraph in v1.4 | §A.6.2 states 3 acquired/imported, radio `PAID_NOT_ACQUIRED` / `NOT_IMPORTED`, field radio original in-house and never an official substitute | **Satisfied** |
| Change-log entry | CH-005 in §A.10.3 records the correction and scope | **Satisfied** |
| v1.3 byte-identical | Hash matches the preserved v1.3 value | **Satisfied** |
| No unrelated change | Diff evidence limits changes to version/status/§A.6.2/CH-005 | **Satisfied** |

**Finding:** `GOV-10` is supported by the actual D9 publication evidence and
would qualify for reissue to `VERIFIED_COMPLETE` if the owner separately
authorizes it.

### 3.2 `GOV-11`

**Recorded acceptance criterion:** “Register is reissued with 3 acquired + 1
blocked, or a signed supersession note is added; hashes and licence rows
reconcile.”

| Element | Evidence | Result |
|---|---|---|
| Reissued register | v1.1 published under D10 | **Satisfied** |
| 3 acquired + 1 blocked/open | Summary table: three `ACQUIRED_AND_VERIFIED`; radio `PAID_NOT_ACQUIRED` / `NOT_IMPORTED` | **Satisfied** |
| Supersession | v1.1 explicitly supersedes v1.0 and preserves v1.0 byte-for-byte | **Satisfied** |
| Non-official prototype | Poly Haven field radio labelled prototype only; “does not satisfy the official radio slot” | **Satisfied** |
| Hashes reconcile | Register archive/extracted hashes match `_MANIFEST.csv`; wrapper GUIDs and provenance records present | **Satisfied** |
| Licence rows reconcile | Crate/Cable Fab Standard License; Bridge CC BY 4.0 with attribution; radio paid/not licensed; prototype CC0 non-official | **Satisfied** |
| No purchase or licence acceptance | Register and D10 record no purchase, cart, checkout, payment or paid licence acceptance | **Satisfied** |

**Finding:** `GOV-11` is supported by the actual D10 publication evidence and
would qualify for reissue to `VERIFIED_COMPLETE` if the owner separately
authorizes it.

## 4. Recommendation

1. **Both rows qualify on the evidence.** The publications satisfy their
   recorded acceptance criteria. This is an evidence finding, not an owner
   acceptance.
2. **Do not change either status in this operation.** Both remain
   `REQUIRES_OWNER_APPROVAL` until a separate explicit owner decision is recorded.
3. **Decide both together if possible.** `GOV-08` declares `GOV-11` as a
   dependency. Reissuing `GOV-11` would resolve that open dependency; reissuing
   only `GOV-10` would leave it open. A joint two-row decision is the cleaner
   governance path.
4. **A future two-row reissue would produce 49/329 overall
   `VERIFIED_COMPLETE`.** The `REQUIRES_OWNER_APPROVAL` count would fall from 3 to
   1. Phase 7A would remain **11/45**, because both rows are phase `OWNER`, not
   phase `7A`. Phase 7A would still be incomplete.
5. **`GOV-11` completion would not close `GOV-09`.** The official Fab asset set
   remains 3/4 and the Military Radio remains `PAID_NOT_ACQUIRED` /
   `NOT_IMPORTED`. `GOV-09` is a separate official-asset-chain requirement.
6. **No publication is automatic acceptance.** The owner must record the separate
   decision, and the dataset reissue must follow the same controlled procedure as
   D15 (archive, five-field change discipline, parity, protected-source and
   manifest checks).

## 5. No-change statement

This recommendation has not changed the dataset. The authoritative dataset is
v1.3 with:

| File | SHA-256 |
|---|---|
| `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` | `6256c0ed1b044f71a58eb62886769ec4e90cac2522191cf9517b46568bff0356` |
| `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.csv` | `bd2fb69afe38b73138f8770973ab1752c283dff572ca6193059f2a4df3cb01a2` |

`GOV-10` and `GOV-11` remain `REQUIRES_OWNER_APPROVAL`. No other row is
authorized to change by this recommendation.

## 6. Decision requested (separate from D15)

| Decision | Options | Recorded choice |
|---|---|---|
| `GOV-10` / `GOV-11` controlled reissue | Authorize both / Authorize `GOV-10` only / Authorize `GOV-11` only / Hold | __________________ |
| Decision identifier and date | — | __________________ |
| Signature | — | __________________ |

Until this block is completed and a separate reissue is executed, both rows
remain `REQUIRES_OWNER_APPROVAL`.
