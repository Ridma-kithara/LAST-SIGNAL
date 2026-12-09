# LAST SIGNAL — PHASE 7A B3 ENTRY GATE AND CONTROLLED PUBLICATION REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Document ID | GAMORA-7A-B3-GATE-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **B3 ENTRY GATE PASSED; PB v1.4 AND REGISTER v1.1 PUBLISHED** |
| Authority | Owner decisions D9, D10 and D11, 4 December 2026 (`PHASE_7A_OWNER_DECISION_RECORD_v1.2_D9-D14.md`) |
| Scope | B3 entry gate, Production Bible v1.4, official asset register v1.1, protected-source preservation |
| Classification | Internal competition record |

## 1. Gate result

| Gate item | Required | Result |
|---|---|---|
| B3 implementation authorized | Explicit owner decision | **PASS** — D11 authorizes `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` only |
| Production Bible §A.6.2 correction approved | Owner decision | **PASS** — D9 approves the replacement text |
| Production Bible v1.4 published | New version; v1.3 preserved | **PASS** — v1.4 created; v1.3 hash unchanged |
| Official asset register v1.1 published | New version; v1.0 preserved | **PASS** — v1.1 created; v1.0 hash unchanged |
| Official asset state verified | 3 acquired; radio paid/not acquired | **PASS** — provenance and Phase 1 completion report agree |
| No purchase/licence acceptance | None performed | **PASS** |
| No canon edit | Story Bible and C-02 untouched | **PASS** — Story Bible v1.5 hash unchanged |
| No dataset reissue | v1.2 remains authoritative | **PASS** — D14 withholds reissue |

**Gate decision:** B3 may proceed. B4/B5 may only be assessed, not implemented.

## 2. Controlled publication — Production Bible v1.4

### 2.1 Files and hashes

| Document | Path | SHA-256 | State |
|---|---|---|---|
| Production Bible v1.3 | `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | **Unchanged; preserved byte-for-byte** |
| Production Bible v1.4 | `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md` | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` | **Published; authoritative for §A.6.2 only** |
| §A.6.2 diff evidence | `Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_PB_V1.4_DIFF.txt` | `39ca4a19a733227a00a135da72df385837397db1e44157bec6fa6e4b52143709` | Records the exact change |

### 2.2 Change control

v1.4 contains exactly four changes from v1.3:

1. The version marker changes from 1.3 to 1.4.
2. The document-status line records the limited supersession and adds the
   revision date.
3. §A.6.2 is replaced with the approved text.
4. Change-log row CH-005 is added.

No story, mission, system, budget, schedule or canon rule changed. The full diff
is 62 lines and is recorded in the evidence file above.

### 2.3 §A.6.2 result

The published paragraph now records:

- Wooden Crate, Power Cable and Bridge as acquired, verified and imported;
- Military Radio as `PAID_NOT_ACQUIRED` / `NOT_IMPORTED`;
- the in-project field radio as an original in-house asset, not a Fab copy;
- that authentication is no longer described as the only blocker;
- that an unacquired asset must not be treated as present.

This satisfies the `GOV-10` acceptance criteria at the evidence level. The
dataset row is **not** reissued under D14; a proposed status change is recorded in
`PHASE_7A_B3_DATASET_STATUS_CHANGE_PROPOSAL.md`.

## 3. Controlled publication — official asset register v1.1

### 3.1 Files and hashes

| Document | Path | SHA-256 | State |
|---|---|---|---|
| Official asset register v1.0 | `Documentation/Assets/GAMORA_Official_Asset_Register.md` | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` | **Unchanged; preserved byte-for-byte** |
| Official asset register v1.1 | `Documentation/Assets/GAMORA_Official_Asset_Register_v1.1.md` | `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` | **Published; supersedes v1.0** |

### 3.2 Register-to-provenance cross-check

| Asset | Register v1.1 | Provenance asset | Phase 1 archive hash | Unity wrapper |
|---|---|---|---|---|
| Wooden Crate | `ACQUIRED_AND_VERIFIED` / imported / integrated | `PROV_Wooden_Crate.asset` | `67ccbb4b…b4061` | `PRP_Crate_Wooden_A.prefab` GUID `d4135ee3cadc2445d9c161a3a139a1f1` |
| Power Cable | `ACQUIRED_AND_VERIFIED` / imported / integrated | `PROV_Power_Cable.asset` | `ae2cd16d…cb2281` | `PRP_Cable_Power_A.prefab` GUID `6fcf5a5a5aa6d45a59d2085df9ddeabb` |
| Bridge | `ACQUIRED_AND_VERIFIED` / imported / integrated | `PROV_Bridge.asset` | `b8393237…de4c`; separate FBX `0d922c42…e49b8` | `STR_Bridge_Kakoyto_A.prefab` GUID `80d4f3304ee0044a0aa834f701b5f6eb` |
| Military Radio | `PAID_NOT_ACQUIRED` / `NOT_IMPORTED` | No official provenance file | None | None |
| Field radio prototype | Non-official prototype | `PROV_Radio_Prototype.asset` | `739abdfe…e9b4` | Marked `isOfficialGamoraAsset: 0` |

The cross-check passes. v1.1 correctly records **3 acquired + 1 paid/not
acquired** and does not present the Poly Haven prototype as official.

### 3.3 Stale v1.0 statements superseded

The v1.0 register stated that no asset was acquired and that all four were free
at the Personal tier. Those statements are now superseded for the acquisition
and licence fields. v1.0 remains intact as the historical pre-acquisition record.

## 4. Protected-source preservation

| Protected source | Expected SHA-256 | Observed | Result |
|---|---|---|---|
| Story Bible v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | same | **PASS** |
| Production Bible v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | same | **PASS** |
| Official asset register v1.0 | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` | same | **PASS** |
| Dataset v1.2 JSON | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` | same | **PASS** |
| Dataset v1.2 CSV | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` | same | **PASS** |

No Story Bible, canon, Production Bible v1.3 or register v1.0 byte changed. No
dataset row was reissued.

## 5. Official asset and radio status at the gate

| Item | State |
|---|---|
| Official set | **3 of 4** |
| Crate / Cable / Bridge | Acquired, verified, imported and hardened; B3 placement follows this gate |
| Military Radio | `PAID_NOT_ACQUIRED`; `NOT_IMPORTED`; slot open |
| Custom radio | Original Blender/field prototype path recorded under D5; does not close `GOV-09` |
| Purchase/cart/checkout/payment/licence acceptance | **None** |
| `GOV-09` | **Blocked** |

## 6. Gate note on B3 scope

B3 is authorized to touch the Phase 6 playable scene, add the five B3 runtime
components/tests and generate evidence. It is **not** authorized to:

- reissue the dataset;
- change B1/B2 authority rows or prior manifests;
- implement B4/B5 or any 7B/7C/8A/8B/8C/9/10 work;
- purchase or acquire the radio;
- edit canon, the Story Bible or Production Bible v1.3/register v1.0.

## 7. Sign-off

| Role | Name | Decision | Date |
|---|---|---|---|
| Owner | RK VANTAGE GAMES | D9/D10/D11 recorded | 4 December 2026 |
| Controller | NEXUS FORGE Phase 7A master controller | Publication and gate checks executed | 4 December 2026 |
