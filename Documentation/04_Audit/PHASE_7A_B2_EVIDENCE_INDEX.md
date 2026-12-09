# LAST SIGNAL — PHASE 7A B2 EVIDENCE INDEX

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B2-EVID-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | EVIDENCE FROZEN |
| Scope | B2 acceptance evidence and B1/Phase 6 regression evidence |
| Classification | Internal competition record |

## 1. Evidence root

All B2 evidence is under:

`Documentation/04_Audit/Evidence/Phase7A/`

The authoritative SHA-256 list is:

`Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B2_SHA256_MANIFEST.txt`

The manifest covers the B2 audit deliverables, the evidence files, the changed
source/test sources, the dataset, the protected documents, the scene/material
state and both rollback archives. It does not cover itself; its own SHA-256 is
reported in the controller's final response and can be recomputed with
`shasum -a 256`.

B1 evidence remains governed by the frozen B1 manifest:

`Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B1_SHA256_MANIFEST.txt`

B1 manifest SHA-256:
`a253d2933dc91c20072544d2d3be618945186e977cf6a38d416ca19f48e785f3`

## 2. B2 audit deliverables

| # | Deliverable | Path |
|---:|---|---|
| 1 | Gate report | `Documentation/04_Audit/PHASE_7A_B2_GATE_REPORT.md` |
| 2 | Implementation report | `Documentation/04_Audit/PHASE_7A_B2_IMPLEMENTATION_REPORT.md` |
| 3 | Traceability | `Documentation/04_Audit/PHASE_7A_B2_TRACEABILITY.md` |
| 4 | Test matrix and results | `Documentation/04_Audit/PHASE_7A_B2_TEST_MATRIX_AND_RESULTS.md` |
| 5 | Dataset and protected-source record | `Documentation/04_Audit/PHASE_7A_B2_DATASET_AND_PROTECTED_SOURCE_RECORD.md` |
| 6 | Evidence index (this document) | `Documentation/04_Audit/PHASE_7A_B2_EVIDENCE_INDEX.md` |
| 7 | Blockers and risks | `Documentation/04_Audit/PHASE_7A_B2_BLOCKERS_AND_RISKS.md` |
| 8 | Rollback record | `Documentation/04_Audit/PHASE_7A_B2_ROLLBACK_RECORD.md` |
| 9 | Gate status | `Documentation/04_Audit/PHASE_7A_GATE_STATUS.md` |
| 10 | Progress summary | `Documentation/04_Audit/PHASE_7A_PROGRESS_SUMMARY.md` |
| 11 | Owner review stop notice | `Documentation/04_Audit/PHASE_7A_OWNER_REVIEW_STOP.md` |

B1 authority:

| Document | Path |
|---|---|
| Owner decision record | `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD.md` |
| B1 acceptance and reissue report | `Documentation/04_Audit/PHASE_7A_B1_ACCEPTANCE_AND_REISSUE_REPORT.md` |
| B1 reissue traceability | `Documentation/04_Audit/PHASE_7A_B1_REISSUE_TRACEABILITY.md` |
| Dataset version and hash record | `Documentation/04_Audit/PHASE_7A_DATASET_VERSION_AND_HASH_RECORD.md` |

## 3. Authoritative final evidence

| Artifact | What it proves | SHA-256 |
|---|---|---|
| `PHASE_7A_B2_EDITMODE_TEST_RESULTS.xml` | 79/79 EditMode tests passed; 9 B2 tests included | `bafe665cea2220cdbd8eb6ad19b19ded750f75f1901bf30872bf0b02d4a2f2c4` |
| `PHASE_7A_B2_EDITMODE_TEST.log` | Executed EditMode run completed with exit 0 | `76dc0a3f81fef205cb49d3f5f89f8ca061b92b305ecbf660aa4d9e37e4845820` |
| `PHASE_7A_B2_PLAYMODE_TEST_RESULTS.xml` | 30/30 PlayMode tests passed with rendering enabled | `be48688cc9cbd5a2db1e09ef4394bbd92e34f48e70d66fdba0eb49a508ca4a7c` |
| `PHASE_7A_B2_PLAYMODE_TEST.log` | Executed PlayMode run completed with exit 0 | `e0b2795fd5e4edbee624e9a99ded49d315c8ffa675d1c224669161fa440288e0` |
| `PHASE_7A_B2_PHASE6_VALIDATION_REPORT.txt` | 156/156 Phase 6 checks passed, 0 failed | `669420639874bb08691c063483a407a39d92168fe5ae57b03623746848ca9b36` |
| `PHASE_7A_B2_PHASE6_VALIDATION.log` | Executed Phase 6 validation run | `e4c17497e06848a8d9e65548128973c1368c068973e5bf418bfcd2e83cd69f44` |
| `PHASE_7A_B2_MACOS_BUILD_REPORT.json` | Build succeeded; 0 errors, 1 warning; scene hash | `14a31467886fcf7544f287f44a86bc7470643c48fa9a6bb28eb6dc70ac9ef50e` |
| `PHASE_7A_B2_MACOS_BUILD_WARNINGS.txt` | The one warning is the audited Intel macOS deprecation | `ae3e36df293d85d1aa86d221043284d7c8e2e4034626d5fb6e711906cca385d9` |
| `PHASE_7A_B2_MACOS_BUILD.log` | Executed build log | `99fbbd3e8a13e1d9ebb8c0463984a301c82b964440b1c058eb9d7c87fdaa8ceb` |
| `PHASE_7A_B2_BUILT_PLAYER_SMOKE.log` | Built player: 97/97 checks passed, 0 failed, exit 0 | `a6c8e18a6cf83bd594b0f65af4ab6a3cd4286285b55e64c801f229a5f86da14d` |
| `PHASE_7A_B2_DIAGNOSTICS.txt` | Zero missing scripts in all five scenes | `6794f3a572840a9959531bc30da7e8983db0ed940149ef613c5c8997b336891a` |
| `PHASE_7A_B2_DIAGNOSTICS.log` | Executed missing-script diagnostic | `bcda2c87eae8c37ca21a237f7b8d251287c6daa2908949b612594fcedc126838` |
| `PHASE_7A_B2_DEEP_DIAGNOSTICS.txt` | 4/4 targets valid; 5 live + 5 serialized components each | `7162395b9445fb9119af05fb636367115a6bc28a6a0a22a2239434a7fbefa1bb` |
| `PHASE_7A_B2_DEEP_DIAGNOSTICS.log` | Executed deep target diagnostic | `0c56683cc1c031961c36f28e081ad66dfc1f252c111548e085c12f91a820b9e7` |
| `PHASE_7A_B2_SCENE_REPAIR_DIFF.txt` | 116,333 non-target objects identical; four targets repaired | `2784a5b519d8e32598f216adf81d90c17987130c5d67653d23f3d2842f6d59dc` |
| `PHASE_7A_B2_SCENE_REPAIR_DIFF.log` | Executed scene content diff | `01b9f0828d4f7563ab87137bce0c6396878851c2847cecd3f4137e30121fbc53` |
| `PHASE_7A_B2_PROTECTED_SOURCE_VERIFICATION.txt` | Protected hashes, GUID preservation and content diff | `0b14e1e09336ca57eb1d28d79413567da1f1c7afff68cf9775491bc02addbebc` |
| `PHASE_7A_B2_MULTITOOL_INTERACTION.png` | B2 PlayMode multitool interaction capture | `5dc42e16ab76048673997227b51df39c8703856da2fba49c027bf39a3e5bcb4b` |
| `tul01_multitool_interaction.png` | B1 capture restored to its original bytes | `be87ddb8bf24c0c3de6e68ed616e0c6503eea6a9aee4f33107313b654c20c08f` |
| `../Master/REQUIREMENT_DATASET.json` | Dataset v1.1; 329 rows; 45 Phase 7A rows | `52af6583c28aad7811d53a12fe76a7e749bc0bc4c74831246002951fb649dc2b` |
| `../Master/REQUIREMENT_DATASET.csv` | CSV export of dataset v1.1 | `47f9fc9f36baaab0a055803d4ab32e24a5675c3fb634c403d5e155f7c56dccf8` |

## 4. Rollback evidence

| Artifact | What it proves | SHA-256 |
|---|---|---|
| `_backups/phase7a_b2_pre_20261203_180529.tar.gz` | Verified pre-B2 rollback point; 2,351 entries; 1.18 GB | `aefac541e55e2e24f1dba2a4a7b4761b4465e2d9717a5d7cc3e60a1d05a88553` |
| `_backups/phase7a_b1_pre_20261203_165116.tar.gz` | Preserved pre-B1 rollback point; 771 entries; 159 MB | `1c9d140d4d75a1f4cb6a50ad5cfdbbccb589a5060f9f4166c117140af14c293e` |

## 5. Superseded and supporting evidence

| Artifact | Role | SHA-256 |
|---|---|---|
| `PHASE_7A_B2_PLAYMODE_TEST_RESULTS_25of30_PRE_REPAIR.xml` | Preserved pre-repair failure result; superseded | `2f403d780801617904395138c0ebc131a7e0f5cdb123173ea59e2d14e0a05d18` |
| `PHASE_7A_B2_PLAYMODE_TEST_PRE_REPAIR.log` | Preserved pre-repair PlayMode log | `c331675817df809a6fdcb9a55004eef604863415bbc76d4430ea7859405f9acd` |
| `PHASE_7A_B2_FOCUSED_TEST_RESULTS.xml` | Intermediate focused test result | `bc87534fa0b25aab68bd2b20abbad2479e907c6a45a24076aa4c9c6a2ac14993` |
| `PHASE_7A_B2_FOCUSED_TEST.log` | Intermediate focused test log | `ef242ba3feb35c46a29372203960b95009f7d273e2b40614c4309b32f66ec647` |
| `PHASE_7A_B2_FOCUSED_PLAYMODE_RESULTS.xml` | Intermediate focused PlayMode result | `3919662e8a2cd1e4ea3d3183fc6abe9998a7437aeaf0238bf8fc0ce92d3c6e30` |
| `PHASE_7A_B2_FOCUSED_PLAYMODE.log` | Intermediate focused PlayMode log | `b6b560d404aaf8ac2e06ad74eea948330a585d7beadb36daabf0b3c7d372d0f4` |
| `PHASE_7A_B2_ASSEMBLY_COMPILE.log` | Assembly migration compile iteration 1 | `011edc82bd79d99c51b2b8649677db21caf4e4d3f63ef41ef98c5ded65409b91` |
| `PHASE_7A_B2_ASSEMBLY_COMPILE_2.log` | Assembly migration compile iteration 2 | `0a924291a25e5f99f7367a874e246d237fede75cbfe9bef16a6b1b6bc8bdf07e` |
| `PHASE_7A_B2_ASSEMBLY_COMPILE_3.log` | Assembly migration compile iteration 3 | `237eea6de9a0cb09c51d26646c4a3e920f2ec11efa887336d8b5a3d1c9748038` |
| `PHASE_7A_B2_COMPILE_CHECK.log` | Initial B2 compile check | `07afdd3e8eaee25a9775ddda730b17fbcb7319af4c434de3b6bd531c7aee1615` |
| `PHASE_7A_B2_TOOL_TARGET_REBUILD.log` | Target rebuild iteration | `20bd19812cd9ab7c3e15c66330d0797e2ef4cd79f09bf4f0e5160772c5a0d4db` |
| `PHASE_7A_B2_TOOL_TARGET_REPAIR.log` | Target repair iteration | `c0e770f6015f62dbf983bbb81c6237da422c25ced0e99446d954997394599c67` |

The 25/30 result is retained to show the failure and the repair; it is not a
final acceptance result. The focused and compile logs are supporting working
evidence, not final acceptance evidence.

## 6. What the evidence does not prove

| Not proven | Reason |
|---|---|
| Windows or RTX 5050 behaviour | Not executed |
| True-4K or high-end performance | Not executed |
| Human playthrough, fun, readability or balance | Not performed |
| B3–B7 or Phase 7B/7C/8A/8B/8C/9/10 readiness | Not started |
| `TEC-02`/`TEC-06` authoritative completion | Reissue not authorized (D7/D8 open) |
| Organiser-rule compliance beyond S-04 | O-05 clarification absent |
| `GOV-09` official asset closure | Official set 3/4; radio `PAID_NOT_ACQUIRED` |
| C-02 canon correction | Deferred by D6; 780 m preserved |

## 7. Verification commands

Run from the `LAST_SIGNAL` root:

```sh
shasum -a 256 Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B2_SHA256_MANIFEST.txt
shasum -a 256 -c Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B2_SHA256_MANIFEST.txt
gzip -t _backups/phase7a_b2_pre_20261203_180529.tar.gz
gzip -t _backups/phase7a_b1_pre_20261203_165116.tar.gz
```

`shasum -c` verifies every manifest entry. The B1 manifest remains the
authoritative hash list for B1 evidence.

## 8. Evidence status

| Item | State |
|---|---|
| B2 final results | Frozen |
| B2 audit deliverables | Written |
| B2 manifest | Generated after the deliverable freeze |
| B1 manifest | Unchanged |
| B1 capture | Restored and hashed |
| Dataset | v1.1, unchanged by B2 |
| Rollback archives | Verified, not exercised |
| Owner decisions D7/D8 | Open |
