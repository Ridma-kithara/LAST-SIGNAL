# LAST SIGNAL — PHASE 7A B1 EVIDENCE INDEX

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Document ID | GAMORA-7A-B1-EVID-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | EVIDENCE FROZEN |
| Scope | B1 acceptance evidence and regression evidence |
| Classification | Internal competition record |

## 1. Evidence root

All B1 evidence is under:

`Documentation/04_Audit/Evidence/Phase7A/`

The authoritative SHA-256 list is:

`Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B1_SHA256_MANIFEST.txt`

Manifest SHA-256:
`a253d2933dc91c20072544d2d3be618945186e977cf6a38d416ca19f48e785f3`

The manifest covers the authority sources, 53 data assets, the runtime
catalogue, the schemas/runtime/editor code, the B1 test sources and
built-player harness, the tool asset, the shipped scene, the build, the test
results, the captures and the rollback archive.

## 2. Authority sources (unchanged)

| Source | SHA-256 |
|---|---|
| Phase 7A handover | `6f7d78fa139cba2e42ee6728f65964ca255d7a50e04bd9cef390316166c60a34` |
| O-06 dependency proposal | `42360be8628b8a13c241ebee017c188f754ad3fba4f74b2a1e9884d29767cbe4` |
| Requirement dataset | `fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59` |
| Story Bible v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| Production Bible v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` |
| Future-phase register | `383612d5d4fe022fadb7cc57832a0d48245ea4d6c1e2e73d725e10322f3c9d6c` |

These hashes match the O-06 record. No Bible, register, dataset, dossier or
prior audit document was edited by B1.

## 3. B1 data evidence

### 3.1 Content assets

| Content | Path | Count | Evidence |
|---|---|---:|---|
| Missions | `UnityProject/Assets/_Project/Data/Phase7A/Missions/` | 6 | Asset files; hashes in manifest; `Data_ContentCatalogValidatesAndEveryContentTypeIsAnAsset` |
| Objectives | `UnityProject/Assets/_Project/Data/Phase7A/Objectives/` | 36 | Separate assets; path assertions in test; hashes in manifest |
| Dialogue | `UnityProject/Assets/_Project/Data/Phase7A/Dialogue/` | 4 | Assets; validator; hashes |
| Enemies | `UnityProject/Assets/_Project/Data/Phase7A/Enemies/` | 1 | Asset; validator; hash |
| Encounters | `UnityProject/Assets/_Project/Data/Phase7A/Encounters/` | 1 | Asset; validator; hash |
| Frames | `UnityProject/Assets/_Project/Data/Phase7A/Frames/` | 4 | 64 symbols/384 bits/gates; hashes |
| Regions | `UnityProject/Assets/_Project/Data/Phase7A/Regions/RegionCatalog.asset` | 1 catalogue / 10 regions | Asset; test count; hash |

**Total data assets:** 53.

### 3.2 Runtime catalogue

| Item | Value |
|---|---|
| Path | `UnityProject/Assets/_Project/Resources/Phase7A/Phase7AContentCatalog.asset` |
| GUID | `3a86909506dc244dab11f14a8dacb63c` |
| SHA-256 | `c4a705c79710fa5ca67ca8dfb63609f6128907c742d518cae7e198cdcbf4b07f` |
| Load path | `Resources.Load("Phase7A/Phase7AContentCatalog")` |
| Evidence | Catalog test; builder output; hash |

### 3.3 Schemas and validator

| File | SHA-256 |
|---|---|
| `Scripts/Data/ContentValidator.cs` | `aeccf7ff1d0db020d270c78bdd639153c134582c4e289f51b24e34462b4eaf6b` |
| `Scripts/Phase6/MissionService.cs` | `a65648fc60a07ecfc7bfe0eef69f86af83c50885f97ab600037a56d1c07b754c` |
| `Scripts/Phase6/CampaignStateService.cs` | `baa1b3d9c90f9951cafac54778e0c68e9e58a67c727d6b6256f57c9b324f3f01` |
| `Scripts/Phase6/MultitoolService.cs` | `c9a0ce9c1ae6c5cbb2c71b0825261865a6025f68d5b53e3fa72ef177b32f6d3a` |
| `Scripts/Phase6/MultitoolView.cs` | `dbc8e2584d1ae1900751797d346f67f41c876aa5bba0be0d8db250fc79052ca8` |
| `Scripts/Phase6/ToolState.cs` | `dd31eb6e6cca818a66ba613de400450cf954e0a15a1f496039521e16dcff3532` |
| `Scripts/Phase6/Phase6SaveState.cs` | `b4715478070e6c7c75837956b7842abd87007c87d724e8c390acd9801a6c5c50` |
| `Scripts/Game/SaveGameService.cs` | `f2a91862e6c4d6dce0b25018128dc79451448a4ca20b93bb00ac6821d4018676` |

The full manifest also lists every other schema, runtime and editor file.

**GUIDs:**

| Asset | GUID |
|---|---|
| Runtime catalogue | `3a86909506dc244dab11f14a8dacb63c` |
| Multitool prefab | `5d2fb978bc12d4af780875e2acbb9b58` |
| Phase 6 scene | `08c812a5cdea347e881733bd12a5e396` |
| Multitool FBX | `f77d25019b0be48aa9885cb544efdb9f` |
| `MultitoolService.cs` | `d28e0d145d2d54bd7812247b89ee4dbb` |
| `MultitoolView.cs` | `bbf5e0413a66b4140b60a9e7264a1a48` |
| `ContentValidator.cs` | `1a9ffd8bd1fa54fbeb6ed14eb775d636` |

The complete GUID record is `Evidence/Phase7A/PHASE_7A_B1_UNITY_GUIDS.txt`.

## 4. Tool evidence (`TUL-01`)

| Artifact | Path | SHA-256 / value |
|---|---|---|
| Blender source | `Assets_Custom/Blender/Tools/PROP_Multitool_A.blend` | `ae7a79ad8d4389bbd269dcbcbcd3a2001f80634d64025a14ac1a219a9c88cfab` |
| Exported FBX | `Assets_Custom/Exports/Tools/PROP_Multitool_A.fbx` | `feffdc715863ff63b80d029ef91280bbe8edb865f5192a2c25005ad4ff4b4780` |
| Unity FBX | `UnityProject/Assets/_Project/Art/Custom/Models/Tools/PROP_Multitool_A.fbx` | `feffdc715863ff63b80d029ef91280bbe8edb865f5192a2c25005ad4ff4b4780` |
| Prefab | `UnityProject/Assets/_Project/Prefabs/Phase7A/MultitoolView.prefab` | `010302377d786cb1d7748ca83ce189d6ed7404b940afd473c6a111f0ffc26a8f` |
| Preview | `Assets_Custom/Previews/PROP_Multitool_A.png` | `70d99ec1603b4331f5815a27ba07d4422fcb45ce41db45751e1dfcb8fece1d44` |
| Asset record | `Assets_Custom/Blender/Tools/PROP_Multitool_A_record.json` | 836 triangles; 2,500 budget; `PROJECT_CREATED` |
| Imported mesh test | `Multitool_CanonModelAndPrefabExistWithinBudget` | Pass; triangles ≤ 2,500 |
| Prefab components | `MultitoolView` + FBX child + condition light | EditMode test resolves `conditionLight` to the `Multitool_ConditionLight` MeshRenderer and asserts the renderer array contains it |

The tool is original project work. It is not the GAMORA Fab Military Radio and
is not a purchased asset.

## 5. Test evidence

| Artifact | Path | SHA-256 |
|---|---|---|
| EditMode results | `Evidence/Phase7A/PHASE_7A_B1_EDITMODE_TEST_RESULTS.xml` | `af26810b12cc2994e6896cc196531940c39372f5def87bf317c51837459e6449` |
| PlayMode results | `Evidence/Phase7A/PHASE_7A_B1_PLAYMODE_TEST_RESULTS.xml` | `b5142927ffdacd3ae28d5ba6bbb34defb051c4d34d6972c422e69f4ef1140101` |
| Built-player smoke log | `Evidence/Phase7A/PHASE_7A_B1_BUILT_PLAYER_SMOKE.log` | `058d5eb0a115868d88c14f7c07d700de87b33d6eb3e6c24c6668556134f72403` |
| Content builder log | `Evidence/Phase7A/PHASE_7A_B1_CONTENT_BUILDER.log` | `89f3aa9bfa308b67a176dc13f65435cbeb44ca43b50d5c503d3c23ec70724d38` |
| Phase 6 validation report | `Evidence/Phase7A/PHASE_7A_B1_PHASE6_VALIDATION_REPORT.txt` | `ed9b001f22d87067245feca9ee1d1104322cb127e78f9cb7abfd1489ac843dd7` |
| macOS build report | `Evidence/Phase7A/PHASE_7A_B1_MACOS_BUILD_REPORT.json` | `1e9bf79fa23a9284b2cf6b51a7e385faa3945682521c86049e022d7c68b67dc3` |

### 5.1 Result counts

| Suite | Result |
|---|---|
| EditMode | 70/70 passed |
| PlayMode | 30/30 passed |
| Built-player smoke | 97/97 passed, 0 failed |
| Phase 6 validation | 156/156 passed, 0 failed |

### 5.2 Captures

| Capture | Path | Size | SHA-256 |
|---|---|---:|---|
| Editor PlayMode tool interaction | `Evidence/Phase7A/tul01_multitool_interaction.png` | 1,566,501 B | `be87ddb8bf24c0c3de6e68ed616e0c6503eea6a9aee4f33107313b654c20c08f` |
| Built-player tool interaction | `Evidence/Phase7A/tul01_multitool_built_player.png` | 1,913,798 B | `bd6f9557d0998ff27db95ea05baa0b7b520e7a9b95dabff0bffcebb1529bbe55` |

The built-player capture shows the HUD, the first-person multitool and the
sheet-metal refusal message. The editor capture shows the unobstructed view
model at the wreck.

## 6. Build evidence

| Item | Value |
|---|---|
| Build report | `Evidence/Phase7A/PHASE_7A_B1_MACOS_BUILD_REPORT.json` |
| Result | Succeeded |
| Target | macOS x86_64 development player |
| Build time | 61.59 s; 0 errors; 1 audited warning |
| Output | `Builds/Phase6/macOS/LAST SIGNAL.app` |
| Scene | `Assets/Scenes/Island_Phase6.unity` |
| Scene SHA-256 | `d32feab53082a889fef43f6d52aa175449286978360d59782280db4bd27632d2` |
| Player executable SHA-256 | listed in manifest |
| Smoke log | `Evidence/Phase7A/PHASE_7A_B1_BUILT_PLAYER_SMOKE.log` |
| Smoke result | 97 passed / 0 failed; tool condition 85 → 85 |

The build report file name retains the Phase 6 shell name because the build
script reuses the Phase 6 development-player path. It is the B1 rebuilt player;
the report records the final scene hash and build result.

## 7. Regression evidence

| Check | Evidence |
|---|---|
| Frozen Phase 4 scene hash unchanged | Phase 6 validation report, “Frozen Phase 4 and Phase 5 baseline” |
| Frozen Phase 5 scene hash unchanged | Same report |
| Phase 4/5 verdicts remain `PARTIALLY COMPLETE` | Same report |
| Phase 6 scene exists and is distinct | Same report |
| Phase 6 items/recipes/pack | Same report |
| Phase 6 save v3 campaign/tool blocks | Same report |
| Phase 6 verdict remains `PARTIALLY COMPLETE` | Same report |
| Built-player Phase 6 checks | Smoke log (69 of the 97 checks) |

## 8. Rollback evidence

| Item | Value |
|---|---|
| Archive | `_backups/phase7a_b1_pre_20261203_165116.tar.gz` |
| Size | 159 MB |
| Entries | 771 |
| SHA-256 | `1c9d140d4d75a1f4cb6a50ad5cfdbbccb589a5060f9f4166c117140af14c293e` |
| Pre-B1 macOS app | `_backups/phase6_macos_pre_p7a.app` |
| Pre-B1 app executable SHA-256 | `5770422556188b172844dfd3c215fa2c8c65f5c1852ccd7fdf2e35ddc453eba6` |
| Pre-B1 `MissionService.cs` | `bc5d155a42d10731753054ed783a3ac79b0808661e1f91940ea8c52a8a0e531a` |
| Current `MissionService.cs` | `a65648fc60a07ecfc7bfe0eef69f86af83c50885f97ab600037a56d1c07b754c` |
| Pre-B1 Phase 6 scene | `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc` |
| Current Phase 6 scene | `d32feab53082a889fef43f6d52aa175449286978360d59782280db4bd27632d2` |

See `PHASE_7A_B1_ROLLBACK_RECORD.md` for the restore procedure.

## 9. What this evidence proves — and what it does not

**Proves:**

- the four B1 rows have implemented, executable acceptance evidence;
- the content is data-authored and validated;
- the save schema covers the campaign and tool state and migrates older files;
- the multitool has a visible model and performs all three functions;
- the metal-plate refusal is explicit and does not consume condition;
- the B1 state survives a built-player save/reload;
- the Phase 6 regression and frozen Phase 4/5 hashes still pass.

**Does not prove:**

- Phase 7A completion or 45/45 closure;
- B2–B6 readiness or authorization;
- M3–M30/D12 content;
- a human playthrough, fun/readability or balance;
- Windows, RTX 5050, true-4K or platform performance;
- that the O-05 organiser rules are resolved;
- that `GOV-09` or the official asset chain is closed;
- that the Military Radio is acquired;
- that the canon C-02 conflict is resolved.
