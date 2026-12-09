# LAST SIGNAL — PHASE 7A B3 EVIDENCE INDEX

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B3-EVIDENCE-001 |
| Version | 1.1 |
| Date of record | 4 December 2026 |
| Status | **B3 EVIDENCE SET RETAINED — D15 ADDENDUM; SUPERSEDED FOR CURRENT STATE BY D16** |
| Scope | B3 implementation, tests, build, smoke, scene audit, publications, D15 acceptance/reissue and close-out records |
| Classification | Internal competition record |

> **D16 supersession note (4 December 2026).** This index is the historical
> D15/B3 evidence record. Current dataset and reissue state is governed by
> `PHASE_7A_GOV_10_GOV_11_REISSUE_REPORT.md` and
> `Evidence/Phase7A/PHASE_7A_GOV_10_GOV_11_REISSUE_EVIDENCE_INDEX.md`. Under
> D16, `GOV-10` and `GOV-11` are now `VERIFIED_COMPLETE` and dataset **v1.4** is
> authoritative (49/329 overall; Phase 7A still 11/45). The D15 artifact hashes
> in section 11 remain valid for their own pre-D16 versions and must not be
> cited as current.

**Revision note (v1.1, 4 December 2026).** Sections 1–8 remain the B3
implementation-time evidence record. D15 accepted B3 and reissued exactly five
rows as dataset v1.3. Section 11 is the current D15 reissue addendum and controls
the dataset, manifest and owner-decision references. The B3 implementation
manifest is now a historical pre-reissue snapshot.

## 1. Authoritative executed results

| # | Check | Result | Artifact | SHA-256 |
|---:|---|---:|---|---|
| 1 | EditMode suite | **86 / 86 passed, 0 failed** | `Evidence/Phase7A/PHASE_7A_B3_EDITMODE_TEST_RESULTS.xml` | `ed4cab9d01aaa8781a881b168a8deb2a1d776cad3e4887b4119575aac77558f6` |
| 2 | EditMode log | Executed | `Evidence/Phase7A/PHASE_7A_B3_EDITMODE_TEST.log` | `44bac10f261314aaa3ffb59af4908824be2eabc1137979caa0d3938194b723a2` |
| 3 | PlayMode suite, rendering enabled | **33 / 33 passed, 0 failed** | `Evidence/Phase7A/PHASE_7A_B3_PLAYMODE_TEST_RESULTS.xml` | `0f28a3438fa6bceacf790c6ecf41ebed55b6851ccea784a31bba04972b978b31` |
| 4 | PlayMode log | Executed | `Evidence/Phase7A/PHASE_7A_B3_PLAYMODE_TEST.log` | `8af8b45fd756d9b743e60d6f767b9f8e0aa40ae7bd7ae243b7219fc95f31f2ec` |
| 5 | Focused B3 PlayMode | **3 / 3 passed, 0 failed** | `Evidence/Phase7A/PHASE_7A_B3_FOCUSED_PLAYMODE_RESULTS.xml` | `8a37b85a8e95f619176d7d0fcd49abc06abad183510a215326861bfbf648c6bb` |
| 6 | Focused B3 PlayMode log | Executed | `Evidence/Phase7A/PHASE_7A_B3_FOCUSED_PLAYMODE.log` | `e27f7bbad94a62559b26606411d17c36a497c5d0b4a06f25bb6fbe666f533b4a` |
| 7 | Phase 6 validation | **167 / 167 passed, 0 failed** | `Evidence/Phase7A/PHASE_7A_B3_PHASE6_VALIDATION_REPORT.txt` | `a8db5d3c18da5b1b5340c8c40bef49e4667d296a4f5efb07d1eb19d37a320ae7` |
| 8 | Phase 6 validation log | Executed | `Evidence/Phase7A/PHASE_7A_B3_PHASE6_VALIDATION.log` | `6176c8524e0f0daa6d324ebc75afb52e52ade37b53db7333de8aeb571e4855c6` |
| 9 | macOS development build | **Succeeded; 0 errors, 1 audited warning** | `Evidence/Phase7A/PHASE_7A_B3_BUILD_REPORT.json` | `2d128ddc44e755cf7ae2a3f5dfa54bf1bdfb7234be94d90a81f545facd1ff039` |
| 10 | Build warning audit | 1 audited warning | `Evidence/Phase7A/PHASE_7A_B3_BUILD_WARNINGS.txt` | `221385389a2f8271b42b46fdb74282d0833861a90547447d85185fc9225194ab` |
| 11 | Build log | Executed | `Evidence/Phase7A/PHASE_7A_B3_BUILD.log` | `14c05a307e09c4da623466c3226aa2bd6ff86cf2d5e9993849dc2f31db940e6c` |
| 12 | Built-player smoke | **117 / 117 passed, 0 failed, exit 0** | `Evidence/Phase7A/PHASE_7A_B3_BUILT_PLAYER_SMOKE.log` | `b488bdf2d5520dd57b098507abf8ed5ba39139a1f546f07ab3aadbb3467467a0` |
| 13 | B3 scene audit | **PASS** | `Evidence/Phase7A/PHASE_7A_B3_SCENE_AUDIT.txt` | `32f305a6b9805b92684c7717f4fe147def807e06570911bffbd9469301ea6e8f` |
| 14 | B3 wiring | **RESULT: PASS** | `Evidence/Phase7A/PHASE_7A_B3_WIRING.txt` | `640ef51d34fa073729fa1c8b4bf5459f272ef4b4f12aa51f64176137c625521d` |
| 15 | B3 change set against the B2 manifest | 518 unchanged / 15 differing / 0 missing | `Evidence/Phase7A/PHASE_7A_B3_CHANGE_SET.txt` | Recorded in the final B3 manifest |
| 16 | B4/B5 prerequisite search | Raw evidence, 236 lines | `Evidence/Phase7A/PHASE_7A_B4_B5_PREREQUISITE_GREP.txt` | `52078ed7c8f029ee563330cd6658458cbf3a658db76985eced5f9cc33ad3a0e3` |

The final result in each row is the executed result in the named file. No row is
inferred from a summary.

## 2. Scene, build and captures

| Artifact | Value / SHA-256 |
|---|---|
| Playable scene | `UnityProject/Assets/_Project/Scenes/Island_Phase6.unity` |
| Scene SHA-256 after B3 | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` |
| Content catalogue | `UnityProject/Assets/_Project/Data/Items/Phase6ContentCatalog.asset` |
| Catalogue SHA-256 | `4ce2220f64a21d2177c8d9f9d93d02eeeb5029b50cbd2b6bad918161715e821e` |
| Sky material | `UnityProject/Assets/_Project/Art/Custom/Materials/Phase4_Sky.mat` |
| Sky material SHA-256 (canonical) | `dafe266986f33534fd397895d373f55caab7c4d50b4f0396eddc8fc614f57a65` |
| Build output | `Builds/Phase6/macOS/LAST SIGNAL.app` |
| Build size | 735,828,244 bytes |
| Build time | 62.81 s |
| B3 crate capture | `Evidence/Phase7A/PHASE_7A_B3_CRATE.png` — `d2528e1d961cb0354cd00834d6ffe7d57a2d2423f6a8393417c0b9bbce1ec2e9` |
| B3 cable capture | `Evidence/Phase7A/PHASE_7A_B3_CABLE.png` — `57cc573322ee43b2cdb009e672036d778bf137c9c96c0db6072902d6b8a9237e` |
| B3 bridge capture | `Evidence/Phase7A/PHASE_7A_B3_BRIDGE.png` — `707489362575237bbaec83a3fe232ad5041439565b5166c71ef9633f640d812d` |
| Restored B2 capture | `Evidence/Phase7A/PHASE_7A_B2_MULTITOOL_INTERACTION.png` — `5dc42e16ab76048673997227b51df39c8703856da2fba49c027bf39a3e5bcb4b` |
| B1 capture | `Evidence/Phase7A/tul01_multitool_interaction.png` — `be87ddb8bf24c0c3de6e68ed616e0c6503eea6a9aee4f33107313b654c20c08f` |

The B3 captures were produced by the built-player smoke, not by an editor
screenshot. The B2 capture and sky material were restored from verified archives
before the final build and smoke; their post-smoke hashes match the values above.

## 3. B3 source and change set

### 3.1 New B3 sources

| File | SHA-256 |
|---|---|
| `UnityProject/Assets/_Project/Scripts/Gameplay/SearchableCrate.cs` | `8e9b9196d4d98cf81b2e43f80fd5a86a0f86d8f4a725679c762ca1eb5e77640b` |
| `UnityProject/Assets/_Project/Scripts/Gameplay/SpliceableCable.cs` | `06ccb0107b188663daab5c56ba5e9d13b40665497cd4950c30a6898923a42e48` |
| `UnityProject/Assets/_Project/Scripts/Gameplay/BridgeTraversal.cs` | `ebaab3c9a0a6c1dff0cf1f4eff200d2318ed1eefdfe463494bd66b12604fdf5e` |
| `UnityProject/Assets/_Project/Scripts/Editor/Phase7AB3Wiring.cs` | `b002e20621fd4997bb6d9bc8c089751d89f43d43b0992b8b7bc99fb26aaad766` |
| `UnityProject/Assets/_Project/Scripts/Editor/Phase7AB3SceneAudit.cs` | `dec5e6699996b1b0dd05542525c8743940d186b90192216e72ca404ce7a87e74` |
| `UnityProject/Assets/Tests/EditMode/Phase7AB3Tests.cs` | `4ef38fc5f6a667406cfaf1f4d871780c9ce43aaa711f8fe430408bb65d64a76c` |
| `UnityProject/Assets/Tests/PlayMode/Phase7AB3PlayModeTests.cs` | `c8df56d109b3e980edd8b79085611351712883d6f65abc7c4643574744f0bb7f` |

### 3.2 Modified files

| File | SHA-256 |
|---|---|
| `UnityProject/Assets/_Project/Scripts/Data/Phase6Content.cs` | `0f680423fa0046d073b5523cea9cf1e3549269b902ce8f52bc5594a0ed2e61c9` |
| `UnityProject/Assets/_Project/Scripts/Editor/Phase6IslandBuilder.cs` | `2ec8d038ab8e4ab099ac0085b0eb04166214c3a7832b312122a2f4510a0c716f` |
| `UnityProject/Assets/_Project/Scripts/Editor/Phase6Validation.cs` | `2a1f7b1bbb6c437379fe096e86688395c9023ee282c2ba1199688b8478ef9d8a` |
| `UnityProject/Assets/_Project/Scripts/Gameplay/PlayerInteractionBridge.cs` | `fda37e6b473ee2c8b92974600477df48ce264d75a1667491983ea09759e61244` |
| `UnityProject/Assets/_Project/Scripts/UI/PlayerSmokeTest.cs` | `2ade8a32e26d54475352b6bea7b6c613f64d71868506bf172f6a855d0ca08379` |
| `UnityProject/Assets/Tests/EditMode/Phase6SystemsTests.cs` | `f7b70e184b8e9a85aa778c85e30a1d0cba666072fbeb8c51507f2f6fe12a3056` |
| `UnityProject/Assets/_Project/Data/Items/Phase6ContentCatalog.asset` | `4ce2220f64a21d2177c8d9f9d93d02eeeb5029b50cbd2b6bad918161715e821e` |
| `UnityProject/Assets/_Project/Scenes/Island_Phase6.unity` | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` |

The complete comparison against the B2 manifest is
`Evidence/Phase7A/PHASE_7A_B3_CHANGE_SET.txt`. The B2 manifest remains a
historical pre-B3 snapshot; it is not a current-state manifest.

## 4. Controlled publications and authority

| Document | SHA-256 | State |
|---|---|---|
| Production Bible v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | **Preserved byte-for-byte** |
| Production Bible v1.4 | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` | Published under D9 |
| Official asset register v1.0 | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` | **Preserved byte-for-byte** |
| Official asset register v1.1 | `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` | Published under D10 |
| Owner decision record D9–D14 | `87dfa76ebc9801789c2aaba003d9c0c2ca673704b935bccda557e2d8d0bff74a` | Signed authority for B3 implementation |
| Owner decision record D15 | `99ee115a1e7d2a3323ecf5730abb5d6c900c569282594691ff22e514ca9d6e30` | Signed authority for B3 acceptance and five-row reissue |
| Story Bible v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | Protected; unchanged |
| Requirement dataset v1.2 JSON | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` | Historical; preserved byte-for-byte in the v1.2 archive |
| Requirement dataset v1.2 CSV | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` | Historical; preserved byte-for-byte in the v1.2 archive |
| Requirement dataset v1.3 JSON | `6256c0ed1b044f71a58eb62886769ec4e90cac2522191cf9517b46568bff0356` | **Current authoritative dataset (D15)** |
| Requirement dataset v1.3 CSV | `bd2fb69afe38b73138f8770973ab1752c283dff572ca6193059f2a4df3cb01a2` | **Current authoritative dataset (D15)** |

The PB v1.4 diff evidence is
`Evidence/Phase7A/PHASE_7A_B3_PB_V1.4_DIFF.txt`
(`39ca4a19a733227a00a135da72df385837397db1e44157bec6fa6e4b52143709`).

## 5. B3 close-out documents

| Document | SHA-256 |
|---|---|
| `Documentation/04_Audit/PHASE_7A_B3_ENTRY_GATE_AND_PUBLICATION_REPORT.md` | `a5e7c4ad30e8de9a9e34ccb7b71d40f4a9bc79f1e47417aada6c38dd3e5d811c` |
| `Documentation/04_Audit/PHASE_7A_B3_IMPLEMENTATION_REPORT.md` | `c995297527d04a29e1d5896f964d926f2fe363b7730a532b6b4a820c86da270e` |
| `Documentation/04_Audit/PHASE_7A_B3_TEST_MATRIX_AND_RESULTS.md` | `bc87977dd39dba746d2b175c68c08a1a7da08a251706233380632652aed360a6` |
| `Documentation/04_Audit/PHASE_7A_B3_TRACEABILITY.md` | `b2b75e4e79b2cbd8bfd18d7e694a51c2a14590de61279d4e1743d183f8f9ece5` |
| `Documentation/04_Audit/PHASE_7A_B3_DATASET_AND_PROTECTED_SOURCE_RECORD.md` | `3d858deccb663afc639d0f2289be3113b586d4d60bc48ddcce9485e7b032efd7` |
| `Documentation/04_Audit/PHASE_7A_B3_ROLLBACK_RECORD.md` | `7e956a61d716ce2472ff1d6d834b7fb1e3aca77ddcb925acb8175e0c52da0ed3` |
| `Documentation/04_Audit/PHASE_7A_B3_BLOCKERS_AND_RISKS.md` | `a24bfb5a59f8d5daf64b3c0ffc2158ccd4b651f6c24a7db5c5dbacd26d070ac2` |
| `Documentation/04_Audit/PHASE_7A_B4_B5_PREREQUISITE_ASSESSMENT.md` | `2e1ab5c21ace718c9d0fd6ebfbdbe935c55fc05852cc707723a7b4e48916f467` |
| `Documentation/04_Audit/PHASE_7A_B3_DATASET_STATUS_CHANGE_PROPOSAL.md` | `e96d4af217b36fdb7efb90606785551995ab02447ff132ce5c797955fa3bd774` |
| `Documentation/04_Audit/PHASE_7A_B3_REISSUE_REPORT.md` | `b2fb53b9c75ffda74b8ba5450522fa7a58a5bdf4c558675a467e50cbe4968cdc` |
| `Documentation/04_Audit/PHASE_7A_GOV_10_GOV_11_PUBLICATION_RECOMMENDATION.md` | `9cbb454c89d37d8992970259b6dc05e1b23b5c25317a7a537928a912adc14a56` |
| `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD_v1.3_D15.md` | `99ee115a1e7d2a3323ecf5730abb5d6c900c569282594691ff22e514ca9d6e30` |
| `Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_REISSUE_VALIDATION.txt` | `a7bcfe09d13ae5d072bc89b2ec9b164414a52a1aec0c77ceef7e69a8a9f6d964` |
| `Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_REISSUE_PROTECTED_SOURCE_VERIFICATION.txt` | `b17814afcf30e35fe7a9bb1bea18fc06aa48416bd7a1925a99fac062c7e8ea6f` |
| `Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_REISSUE_CHANGE_REPORT.json` | `cb491b40cceb453612976e8f2ff350e7451f23ea84ecfadae7049494aae46cf9` |
| `Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_REISSUE_DOCUMENTATION_DIFF.txt` | `4a78612886f8b5315447028602fa7abd6cb8518c16b11d90533f6bb8bee19b87` |
| `Documentation/04_Audit/PHASE_7A_DATASET_VERSION_AND_HASH_RECORD.md` | `b05499aafbf1e012772942230aacff14918c13e8227314d34d352c1be12dad75` |
| `Documentation/04_Audit/PHASE_7A_GATE_STATUS.md` (v1.4) | `c0a9e583e118294a6b89e8dc31a01ce7dd101b84fff5315686eb510771bc65f2` |
| `Documentation/04_Audit/PHASE_7A_PROGRESS_SUMMARY.md` (v1.4) | `872d56abad98eb1b022c5ad316f10ae7c19d2aa148fd4a7771bf23afb5b07e5e` |
| `Documentation/04_Audit/PHASE_7A_OWNER_REVIEW_STOP.md` (v1.4) | `acafb676b65b774d2fe7d9aecba0036caef4249e1f890eb174803a82cf16c87e` |
| `Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_CHANGE_SET.txt` | Recorded in the historical B3 manifest |
| This evidence index | Listed in the D15 reissue manifest |

## 6. Non-authoritative diagnostics

| Artifact | State |
|---|---|
| `Evidence/Phase7A/_diagnostics/PHASE_7A_B3_BRIDGE_DIAG.log` | Intermediate diagnostic; not acceptance evidence |
| `Evidence/Phase7A/_diagnostics/PHASE_7A_B3_BRIDGE_DIAG_RESULTS.xml` | Intermediate diagnostic; not acceptance evidence |
| `Evidence/Phase7A/_diagnostics/PHASE_7A_B3_BRIDGE_DIAG2.log` | Intermediate diagnostic; not acceptance evidence |
| `Evidence/Phase7A/_diagnostics/PHASE_7A_B3_BRIDGE_DIAG2_RESULTS.xml` | Intermediate diagnostic; not acceptance evidence |
| `Evidence/Phase7A/_diagnostics/README.md` | Explains the exclusion |

The diagnostics were moved out of the authoritative evidence root and are
excluded from every pass claim.

## 7. Historical manifests

| Manifest | SHA-256 | Status |
|---|---|---|
| B1 manifest | `a253d2933dc91c20072544d2d3be618945186e977cf6a38d416ca19f48e785f3` | Historical; valid for B1 |
| B2 implementation manifest | `937bd3cee8fa1db008e2030cf63864be416ac9eacd18728fe92c7f72e803de1d` | Historical pre-B3 snapshot; not current-state |
| B2 reissue manifest | `25663318ce849f8665c423b5839240d1d11e46730ee967f4539c496d0b989c02` | Historical; valid for the B2 reissue |
| B3 implementation manifest | `04263476e7323e6e83fc0a586c7f473863c1bc9d3c8a0f844af8041df5b17260` | Historical pre-D15 snapshot; not current-state |

The B2 manifest's 533 entries compare to the current tree as 518 unchanged, 15
differing and 0 missing. The comparison is cumulative since the B2 manifest
snapshot; it includes intentional B3 and D15 changes and any post-manifest B2
reissue updates. The B2 manifest must not be cited as proof that the differing
scene, catalogue, scripts or dataset are still at their B2 values.

The B3 implementation manifest is retained byte-for-byte as the B3-time snapshot.
Its dataset entries and the entries for the documents changed by D15 no longer
match the current tree by design. The D15 reissue manifest is the current-state
list.

## 8. Recovery archive

| Item | Value |
|---|---|
| Archive | `_backups/phase7a_b3_post_20261204_143414.tar.gz` |
| Size | 1,196,466,240 bytes |
| Entries | 2,574 |
| SHA-256 | `bee56ef00b93a026a16894d0a8c61bfaccfc1f42296000906c9bea052cf256af` |
| Gzip integrity | Passed |
| Contains B3 scene/catalogue/sky/dataset/PB v1.4/register v1.1 | Yes, hashes matched on extraction |
| Pre-B3 byte-identical scene | **Absent** — see `PHASE_7A_B3_ROLLBACK_RECORD.md` |
| D15 pre-reissue archive | `_backups/phase7a_b3_reissue_pre_20261204_153114.tar.gz` — 341 entries; 160,544,522 bytes; SHA-256 `c41a07999037ffae485deaf93b73561a38bb888ac8bd5dc6d421e2349849510d`; `gzip -t` passed |

## 9. Verification procedure

To recompute the evidence hashes:

```sh
cd "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
shasum -a 256 Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_*
shasum -a 256 Documentation/04_Audit/PHASE_7A_B3_*.md
shasum -a 256 Documentation/04_Audit/PHASE_7A_B4_B5_PREREQUISITE_ASSESSMENT.md
```

The current-state manifest is
`Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_REISSUE_SHA256_MANIFEST.txt`.
The B3 implementation manifest
`Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_SHA256_MANIFEST.txt` is a
historical pre-D15 snapshot. The current manifest's own SHA-256 is reported in
the controller's final response.

## 10. Integrity notes

1. The final results are the executed XML/log files, not the narrative summary.
2. The intermediate smoke failures were harness defects; the final 117/117 log is
   the only smoke result reported as passed.
3. The intermediate bridge diagnostics are non-authoritative and excluded.
4. The B3 scene audit is post-B3. The pre-B3 audit output was overwritten; the
   pre-B3 state is documented by the B2 evidence and the B3 wiring log.
5. The B2 capture and sky material were restored from verified archives after the
   B3 PlayMode run drifted them. The final build and smoke were executed after the
   restore.
6. No hash in this index is inferred. Each was produced with `shasum -a 256`.
7. No untested item is reported as passed.

## 11. D15 controlled reissue addendum (current)

D15 accepted the B3 implementation and evidence and authorized exactly five row
changes. The reissue was executed as dataset v1.3; the publication rows
`GOV-10`/`GOV-11` were **not** changed.

| Artifact | Path | SHA-256 |
|---|---|---|
| Owner decision D15 | `Documentation/04_Audit/PHASE_7A_OWNER_DECISION_RECORD_v1.3_D15.md` | `99ee115a1e7d2a3323ecf5730abb5d6c900c569282594691ff22e514ca9d6e30` |
| Reissue report | `Documentation/04_Audit/PHASE_7A_B3_REISSUE_REPORT.md` | `b2fb53b9c75ffda74b8ba5450522fa7a58a5bdf4c558675a467e50cbe4968cdc` |
| Dataset version record | `Documentation/04_Audit/PHASE_7A_DATASET_VERSION_AND_HASH_RECORD.md` | `b05499aafbf1e012772942230aacff14918c13e8227314d34d352c1be12dad75` |
| Reissue validation | `Evidence/Phase7A/PHASE_7A_B3_REISSUE_VALIDATION.txt` | `a7bcfe09d13ae5d072bc89b2ec9b164414a52a1aec0c77ceef7e69a8a9f6d964` |
| Protected-source verification | `Evidence/Phase7A/PHASE_7A_B3_REISSUE_PROTECTED_SOURCE_VERIFICATION.txt` | `b17814afcf30e35fe7a9bb1bea18fc06aa48416bd7a1925a99fac062c7e8ea6f` |
| Change report (machine-readable) | `Evidence/Phase7A/PHASE_7A_B3_REISSUE_CHANGE_REPORT.json` | `cb491b40cceb453612976e8f2ff350e7451f23ea84ecfadae7049494aae46cf9` |
| v1.3 JSON | `Evidence/Master/REQUIREMENT_DATASET.json` | `6256c0ed1b044f71a58eb62886769ec4e90cac2522191cf9517b46568bff0356` |
| v1.3 CSV | `Evidence/Master/REQUIREMENT_DATASET.csv` | `bd2fb69afe38b73138f8770973ab1752c283dff572ca6193059f2a4df3cb01a2` |
| v1.2 JSON archive | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.2_20261204.json` | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` |
| v1.2 CSV archive | `Evidence/Master/Archive/REQUIREMENT_DATASET_v1.2_20261204.csv` | `86ab815af9c9e703a939c4c8a32f4e1405e11b73343c4e09c99f13ac17fdb627` |
| `GOV-10`/`GOV-11` recommendation | `Documentation/04_Audit/PHASE_7A_GOV_10_GOV_11_PUBLICATION_RECOMMENDATION.md` | `9cbb454c89d37d8992970259b6dc05e1b23b5c25317a7a537928a912adc14a56` |
| Pre-reissue archive | `_backups/phase7a_b3_reissue_pre_20261204_153114.tar.gz` | `c41a07999037ffae485deaf93b73561a38bb888ac8bd5dc6d421e2349849510d` |
| D15 current-state manifest | `Evidence/Phase7A/PHASE_7A_B3_REISSUE_SHA256_MANIFEST.txt` | Reported externally; excludes itself |

| Result | State |
|---|---|
| Rows changed | Exactly `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` |
| Rows unchanged | 324 of 329 |
| Overall `VERIFIED_COMPLETE` | 47/329 |
| Phase 7A | **11/45 — INCOMPLETE** |
| `GOV-10`/`GOV-11` | Both remain `REQUIRES_OWNER_APPROVAL` |
| Gameplay/scene/asset changes | None |
| B4/B5 | Not started; remain closed |
| B6 | Deferred |
| B7 | Not complete |
| Stop state | **STOP FOR OWNER REVIEW** |

The B3 implementation manifest and change set are historical pre-D15 records and
must not be cited as current-state hashes.
