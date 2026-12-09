# LAST SIGNAL — MASTER SOURCE REVALIDATION EVIDENCE INDEX

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-EVID-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | COMPLETE — READ-ONLY EVIDENCE MAP |
| Scope | The exact source, prior-audit, implementation, asset, visual and competition evidence used by the revalidation, with SHA-256 values and limits. |
| Authority | Evidence index. It records where each fact came from and what it can prove; it does not replace the source documents. |
| Purpose | Make every claim in the revalidation set traceable to a file, a hash and a stated limitation. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only revalidation boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/`. Phase 7A has
> not been implemented.

## 1. How to use this index

Each row names one evidence source, its role, its measured hash or fact, and the
limit of what it proves. A listing is not a file. An import is not a quality
result. A project report is not an organiser rule. Where the evidence is absent,
the gap is recorded, not filled.

All hashes are SHA-256. Paths are relative to the project root
`/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL` unless an absolute
path is shown.

## 2. Authority hierarchy

| Rank | Source class | Authority | Limit |
|---:|---|---|---|
| 1 | Frozen Story Bible v1.5 Markdown | Narrative canon | Subordinate to no project document on story |
| 1 | Frozen Production Bible v1.3 Markdown | Implementation detail and production rules | Subordinate to the Story Bible on story; must be internally consistent |
| 2 | `Documentation/Final` PDF/DOCX renders | Rendered editions of the same canon | Renders, not independent sources |
| 3 | Registers and compliance set | Consolidated reference tables | Must be checked against the Bibles |
| 4 | Prior master audit and dataset | Requirement decomposition and status | Derived, not canon; preserved unchanged |
| 5 | Project implementation evidence | What actually exists, imports and runs | Import/build success is not visual or gameplay quality |
| 6 | Fab/Poly Haven listings and licences | Asset identity, publisher and licence claims | A listing or captured deed is not the asset file |
| 7 | GAMORA organiser briefs | Competition requirements | No rubric, deadline or submission rules found |

## 3. Canon sources

| Evidence | Role | Pages / version | Bytes | SHA-256 |
|---|---|---|---|---:|
| `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | Frozen Story Bible v1.5 source | v1.5 | 434,880 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | Frozen Production Bible v1.3 source | v1.3 | 383,608 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` |
| `Documentation/Final/_build/part1.md` | Generated full text of Story Bible v1.5 | v1.5 | 434,880 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| `Documentation/Final/_build/part2.md` | Generated full text of Production Bible v1.3 | v1.3 | 383,608 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` |
| `Documentation/Final/LAST_SIGNAL_Part_1_Story_Bible.pdf` | Rendered Story Bible | 163 pages | 5,097,191 | `8df98c334c819aa0c9e3aeee55f4b1e0c21a34d9889e9e0980349a9be8c33954` |
| `Documentation/Final/LAST_SIGNAL_Part_1_Story_Bible.docx` | Rendered Story Bible | v1.5 | 262,652 | `532e404e76e5b0fc20614950c4a5f43fb1d6663153a1ffd1ff8da8be79f9ec9c` |
| `Documentation/Final/LAST_SIGNAL_Part_2_Production_Bible.pdf` | Rendered Production Bible | 196 pages | 6,742,425 | `4c1d718653283c854ff9e639f532245125eeb71a73e0a4feacbce430a9822147` |
| `Documentation/Final/LAST_SIGNAL_Part_2_Production_Bible.docx` | Rendered Production Bible | v1.3 | 277,072 | `f0275368d870fd8bbf02456c0da74f0ef06e1948aaaf179ea399357c50472580` |
| `Documentation/Final/LAST_SIGNAL_Complete_Master_Document.pdf` | Combined canon render | 360 pages | 11,573,345 | `b059678acd73e108129962689ea89a6de2e70537d50adad52ded5518c3eb4ab3` |
| `Documentation/Final/LAST_SIGNAL_Complete_Master_Document.docx` | Combined canon render | combined | 501,288 | `8a05158c9140a8b9a77faa9af0a7b89eaac1e52ac2d374bba4bc846d92ee2dc6` |
| `Documentation/Final/LAST_SIGNAL_Registers_and_Compliance.pdf` | Registers and compliance render | 53 pages | 2,164,032 | `cdcc0581cc9db90c0aafbac9e7a2a1b463e6a5423b87361f14664e351ff7f3a6` |
| `Documentation/Final/LAST_SIGNAL_Registers_and_Compliance.docx` | Registers and compliance render | registers | 117,505 | `24b5671e3857b3b9f7c017d9bd02a2d98bea53a6d195f010058d3b9a2f345635` |
| `Documentation/Final/LAST_SIGNAL_Master_Audit.pdf` | Master audit render | 58 pages | 2,691,238 | `47d1af5127c7c0fccf8775881c95bb7c66393f7aaaee996f6692a16e6963a13e` |
| `Documentation/Final/LAST_SIGNAL_Master_Audit.docx` | Master audit render | audit | 125,917 | `a9204c5b623ebc47f2daa39968572228d1f9bfa682870ac2f5f60dc55e88eabb` |
| `Documentation/Final/FINAL_DELIVERY_REPORT.md` | Delivery report | stale; describes v1.4/v1.2 and older page counts | 17,946 | `4e5466b76141e2c69614ab8a6f79428eb85f40c0604999dad93fc5aec5a72c9f` |

The rendered PDFs and DOCX files are outputs of the same canon. They are not
used as independent authority when they disagree with the Markdown source. The
delivery report is preserved unchanged and is not a current version statement.

## 4. Prior audit and requirement evidence

| Evidence | Role | Fact | SHA-256 |
|---|---|---|---|
| `Documentation/04_Audit/MASTER_CANON_IMPLEMENTATION_GAP_AUDIT.md` | Prior master audit | 329 requirements; 36 verified; 293 outstanding | `dcabdca3b7e8329324e1f44fd84d945da0ac983e1a00456a961c8d75074ac0aa` |
| `Documentation/04_Audit/MASTER_VISUAL_QUALITY_GAP_AUDIT.md` | Prior visual audit | 24 visual-quality upgrades; asset budget gaps | `79946bb48b6a00dd74227c754211443551113cf54ab0f42e6003f4c7caf9040a` |
| `Documentation/05_Production/MASTER_FUTURE_PHASE_REQUIREMENTS_REGISTER.md` | Outstanding requirement register | 293 rows; phase allocation 45/87/64/19/12/12/41/7/5/1 | `383612d5d4fe022fadb7cc57832a0d48245ea4d6c1e2e73d725e10322f3c9d6c` |
| `Documentation/04_Audit/MASTER_AUDIT_EVIDENCE_INDEX.md` | Prior evidence index | Evidence map for the master audit | `92dda9dee7e8abc9dcff2b09c7423cfd47963cae504a5f0aee0a250f02de5ecb` |
| `Documentation/04_Audit/MASTER_CANON_IMPLEMENTATION_GAP_AUDIT_COMPLETION_REPORT.md` | Prior completion report | Prior audit verdict and limitations | `2bfc24b26c56a347132d711b1cef33a66982f8726b08075b23b1933029531754` |
| `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` | Requirement dataset | 329 rows with status, phase, priority, deps, AC, test | `fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59` |
| `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.csv` | Requirement dataset export | CSV equivalent | `8e65edc1cebbcf47272068aad4460812004ebd0fbe7c1f5754a927c30f5c1b40` |
| `Documentation/04_Audit/Evidence/Master/SHA256_MANIFEST.txt` | Prior evidence manifest | Hashes of prior audit evidence | `f5f5145f154d154d2b40935c98737d7182143feb9aaaa5459ef6df7715240f98` |
| `Documentation/04_Audit/MASTER_AUDIT_DOCUMENT_HASHES.txt` | Prior audit hash sidecar | Hashes recorded at prior audit completion | `3d392a37a1d0322574d98e91540ec6ac6583ab1b2f66b3d1ab6a36660bc74819` |

## 5. Project implementation evidence

| Evidence | Role | Fact | SHA-256 |
|---|---|---|---|
| `UnityProject/Assets/_Project/Scripts/World/IslandLayout.cs` | Current world constants | `Size = 260f`, `MaxHeight = 48f`, heightmap 1025² | `e1875740ed0bc1ce7643dcd96bc383e5c8b9d72681fc91cc6b6f759b18331b94` |
| `UnityProject/Assets/Scenes/Island_Phase4.unity` | Frozen Phase 4 scene | Phase 4 build state | `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b` |
| `UnityProject/Assets/Scenes/Island_Phase5.unity` | Frozen Phase 5 scene | Phase 5 build state | `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141` |
| `UnityProject/Assets/Scenes/Island_Phase6.unity` | Frozen Phase 6 scene | Phase 6 build state | `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc` |
| `UnityProject/Assets/Scenes/AssetVerification.unity` | Official-asset verification scene | Holds all four wrapper GUIDs; not a gameplay scene | `5aa1ae111748ed4d163e848573626ac6796ba3aa23938d66c35cc14dc6a0ec5d` |
| `Documentation/04_Audit/PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md` | Acquisition, licence, import record | 3 acquired + 1 not acquired; 44/44 checks | `0ff2ec0dc9edbb013e38b608c070ca8e279f391f25e67494678374fa3425a2de` |
| `Documentation/04_Audit/PHASE_1_ASSET_ACQUISITION_REPORT.md` | Pre-acquisition listing and login record | Radio `PAID_NOT_ACQUIRED`; no checkout | `4a595fe1db5073e3d527beafc7aa41fc0bc3b180dd9284689338663463c58319` |
| `Documentation/04_Audit/PHASE_3_ASSET_PRODUCTION_REPORT.md` | Hardening report | Wrapper prefabs, colliders, tests | `86cf1baf6887e7d54d843211af56ed46280653f1dba92740dede0124829e4821` |
| `Documentation/04_Audit/PHASE_5_COMPLETION_REPORT.md` | Phase 5 art report | Rowan, vegetation, wildlife, 12 species | `45bd3842636b7163414bce71d3a52eef572eb34cfd4591aac08c60afd1f1bfb0` |
| `Documentation/04_Audit/PHASE_6_COMPLETION_REPORT.md` | Frozen Phase 6 verdict | M1/M2 playable; M3–M6 locked; 34.1 FPS macOS Ultra | `97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678` |
| `Documentation/04_Audit/PHASE_6_BUILD_REPORT.json` | Phase 6 build record | macOS build output | `13f5f5e5b7a83c8ce8029869c5aa451e8815ce22cb6ba041b51c067052b11c49` |
| `Documentation/04_Audit/PHASE_6_BUILD_WARNINGS.txt` | Phase 6 build warnings | Build warning record | `ef0b721e6117e4856eb3e90f68382ba9b540ce7e087e4c4edd92ae7310aea725` |

## 6. Official asset evidence

| Evidence | Role | Fact | SHA-256 / value |
|---|---|---|---|
| `Assets/GAMORA_Official/_MANIFEST.csv` | Authoritative asset manifest | 3 acquired + 1 radio `PAID_NOT_ACQUIRED`; licence, size, hash, import status | `316fb45ea8ebb44eb4977e106e563755ef5d7d802470e958d83fb711526a3e0e` |
| `Documentation/Assets/GAMORA_Official_Asset_Register.md` | v1.0 register | Stale pre-acquisition record; all four `NOT ACQUIRED` | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` |
| `Assets_External/GAMORA_Official/Wooden_Crate/Original/wooden-crate-low-poly-pbr.zip` | Crate archive | 5,900,781 B | `67ccbb4bf6212057d51728270794ee43a902d26246b255bec863dec5b91b4061` |
| `Assets_External/GAMORA_Official/Power_Cable/Original/power_cable_vgyiea1aw_mid.zip` | Cable archive | 9,406,069 B | `ae2cd16d3dac8f0f388b263ee0131986911dd6de1b23d4f0d71f79f071cb2281` |
| `Assets_External/GAMORA_Official/Bridge/Original/bridge.zip` | Bridge archive | 49,911,707 B | `b839323747d363b2d02eedf788a3113425358811bd613da9ab002126478ede4c` |
| `Assets_External/GAMORA_Official/Bridge/Original/bridge.fbx` | Separate bridge FBX | 595,580 B | `0d922c4239bfb212de126a9ea863ad80f6b9878c3e79d1885b034f6f4e0e49b8` |
| `Assets_External/GAMORA_Official/Bridge/ATTRIBUTION.txt` | Bridge credit notice | `kakoyto`, CC BY 4.0 | File present; text inspected |
| `Documentation/Assets/_evidence/radio.json` | Radio listing payload | DTry; Personal USD 0.00; Professional USD 10.99 | File inspected; no hash needed for the claim |
| `Documentation/Assets/_evidence/radio.html` | Radio storefront capture | `Buy now`; `Add to cart`; `Select a license`; no `Free` badge | File inspected |
| `Documentation/04_Audit/Evidence/Master/OFFICIAL_ASSET_USAGE_CHECK.txt` | Prefab scene check | Each wrapper GUID: 12 occurrences in `AssetVerification.unity`, 0 elsewhere | File inspected |

The wrapper prefab GUIDs are `d4135ee3cadc2445d9c161a3a139a1f1` (crate),
`6fcf5a5a5aa6d45a59d2085df9ddeabb` (cable),
`80d4f3304ee0044a0aa834f701b5f6eb` (bridge) and
`4bdc8e1e34f594a30a0eaef9785902aa` (Poly Haven radio prototype). The last is
not official.

## 7. Visual-quality evidence

| Evidence | Role | Fact | SHA-256 |
|---|---|---|---|
| `Assets_Custom/Blender/Phase5/Character/CHR_Rowan_Phase5.blend` | Rowan source | 10,942 tris across 3 LODs; LOD0 4,812; 53 bones; 0 shape keys; 15 materials; 1K textures | `5bc03612c59db2eab51f60f9d2560c2baf4ce535e518c02277ba70bf71f608b2` |
| `Assets_Custom/Exports/PHASE5_WILDLIFE_REGISTER.json` | Wildlife measurements | 8 species; LOD0 40–1,084 tris; 6–25 bones; 2–9 actions | `5e36a518a8b9e0ee031f447be6b5f0df12d34596c9693c6e3c1a681ba9e1219b` |
| `Assets_Custom/Exports/PHASE5_WILDLIFE_VALIDATION.txt` | Wildlife validation | Per-species checks | `33c6cb042d4d2eb9f3e5ec11002128a1b9ed16623a07ed5bbe925819ad8cc077` |
| `Documentation/04_Audit/Evidence/Phase5/scene/contact_sheet.png` | Phase 5 visual contact sheet | 15 scene captures | `fa07f43b3e6f2e791520eb88278e9e9fffd769d8d1fcad4735593261945a0bae` |
| `Documentation/04_Audit/Evidence/Phase5/character/CHR_Rowan_Phase5_full.png` | Rowan full-body render | Visual check | `4afa1398268e30d4bab3ff9a76f18e106df3fd138ff7b9807a35caf8cbfd3a48` |
| `Assets_Custom/Blender/Communication/PROP_Radio_FieldReceiver_A.blend` | In-house radio source | 9,224 LOD0 tris; 8 materials; 4K textures | `4f2c4b6f67e0a5d35e272dba04dc7eb34647636d94906201ba5bf0859e41a577` |
| `Assets_Custom/Blender/Phase5/Wildlife/ANI_WildBoar_A.blend` | Canon wildlife source | 7 actions; LOD0 1,084 tris; 25 bones | `ff76f7696b9cdb9c218b1a6b835dd63a1a05b2ff6165945048139598e16c731b` |

The Blender files were opened directly. The renders and contact sheet were
reviewed as images. Import success was not accepted as quality proof.

## 8. GAMORA competition evidence

| Evidence | Role | Fact | SHA-256 |
|---|---|---|---|
| `/Users/ridma/Downloads/GAMORA Official Game Topic.pdf` | Original organiser brief S-04 | 6 pages; 2,979,862 B; seven core requirements on page 4 | `94a1ebf9667fcdcb94e4face4e7412ea3d244a57ae1b41bf45091262c75fac30` |
| `/Users/ridma/Downloads/GAMORA Official Game Topic-Amended.pdf` | Amended organiser brief S-05 | 5 pages; 1,521,528 B; core-requirements page omitted | `6f6776c26833edf353be5b661c97b1271d2be1203a5e770e117e183918ea4259` |
| `Documentation/_extracted/GAMORA Official Game Topic.txt` | Extracted S-04 text | Seven requirements searchable | `a28cdf55d5cb42accec3770c82eda5eb74641ff5d7b256aa33faaed774b5e58c` |
| `Documentation/_extracted/GAMORA Official Game Topic-Amended.txt` | Extracted S-05 text | No core-requirements section | `f3c20c3ba7b5c58bcacf29f804f4f945afb9c0120bb2e7dcf7a604b43b3133da` |
| `Documentation/01_Phase1/Source_Recovery_Register.md` | Source register | Records S-04, S-05 and conflict C-01 | `1fe701da490a269684334d583a49585e47d8ea782a002f953fa657b41bbe233e` |
| `Documentation/04_Audit/GAMORA_Compliance_Checklist.md` | Project checklist | Stale design-level self-assessment; no build at time of writing | `9f18b99b4b2bb82ac5235f9cf36498048724be9560995b5c5a65f9a69eff9a7a` |
| `Documentation/Assets/GAMORA_Asset_Acquisition_Report.md` | Stale asset report | “Not downloaded”; no file exists | `3373bd7220d4c416596c53b5ed91aaecb9a68a0f3985b108366c970ad294538e` |
| `Documentation/Assets/GAMORA_Asset_Integration_Matrix.md` | Stale integration matrix | “Design only — no asset imported” | `3df280dc7b6eb9f9d702f120556c5b3769545fd353496b19c1fcfc0f4354a985` |
| `Documentation/Assets/GAMORA_Asset_Technical_Audit.md` | Stale technical audit | “No files acquired” | `2809b84dc5e43c590c60e0b340dc6e6dcd62db85d76574d2c766a957a41d6e98` |

## 9. What the evidence does not prove

| Gap | Why it matters | Status |
|---|---|---|
| Original source ZIP | The extracted `Documentation/Final` tree is confirmed, but the archive that produced it is not located | Unavailable |
| GAMORA judging rubric, deadline, size limits, engine rules, rating/violence rules, credits rules, presentation format, team size | Compliance cannot be certified | Unavailable |
| Radio archive, licence event, hash and import | Official asset set is 3/4 | Absent by owner decision |
| Bridge licence deed inside the package | The listing and captured deed are the controlling evidence | Absent |
| Bridge publisher identity | `TAK0YT0` (listing) and `kakoyto` (attribution) conflict | Unresolved |
| Windows/RTX 5050, native 4K, physical controller evidence | Mac is development hardware only | Unavailable; Phase 11 optional |
| Provenance of every visual capture | Some images are screenshots, not calibrated comparisons | Reviewed as evidence, not measurement |
| Licence click-through timestamp for crate/cable | Manifest records the free Standard download, not a click event | Not logged |

## 10. Evidence-to-document map

| New document | Primary evidence |
|---|---|
| `MASTER_SOURCE_REVALIDATION_REPORT.md` | Canon hashes; dataset; prior audit; implementation reports |
| `OWNER_DECISION_DOSSIER.md` | GOV-13, GOV-10, GOV-11, GOV-09, GOV-12; Phase 7A dependencies |
| `GOV_13_ISLAND_SCALE_DECISION_ANALYSIS.md` | Story §C.1/§M.2.2; Production §F.1–F.3; `IslandLayout.cs` |
| `PRODUCTION_BIBLE_A6_2_CONTROLLED_CORRECTION_PROPOSAL.md` | Production §A.6.2; Phase 1 reports; provenance |
| `OFFICIAL_ASSET_REGISTER_REVALIDATION.md` | Manifest; register v1.0; archives; provenance; scene check |
| `MILITARY_RADIO_ACQUISITION_DECISION.md` | Radio listing JSON/HTML; manifest; Phase 1 reports |
| `GAMORA_COMPETITION_EVIDENCE_STATUS.md` | S-04/S-05; source recovery; stale project reports |
| `PHASE_7A_IMPLEMENTATION_HANDOVER.md` | Dataset 329; future register; scene/project facts |
| `MASTER_SOURCE_REVALIDATION_EVIDENCE_INDEX.md` | This index |
| `MASTER_SOURCE_REVALIDATION_COMPLETION_REPORT.md` | All of the above |

## 11. Verification commands

```bash
cd "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL"
shasum -a 256 Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md
shasum -a 256 Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md
shasum -a 256 Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json
shasum -a 256 Assets_External/GAMORA_Official/Wooden_Crate/Original/wooden-crate-low-poly-pbr.zip
shasum -a 256 Assets_External/GAMORA_Official/Power_Cable/Original/power_cable_vgyiea1aw_mid.zip
shasum -a 256 Assets_External/GAMORA_Official/Bridge/Original/bridge.zip
```

The dataset count check used:

```python
import json
rows = json.load(open("Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json"))["rows"]
assert len(rows) == 329
assert len(set(r["id"] for r in rows)) == 329
assert sum(1 for r in rows if r["status"] == "VERIFIED_COMPLETE") == 36
assert sum(1 for r in rows if r["status"] != "VERIFIED_COMPLETE") == 293
assert sum(1 for r in rows if r["phase"] == "7A") == 45
```

## 12. Integrity statement

No source document, Bible, Unity scene, asset, prior audit document or frozen
report was modified. This index records evidence; it does not create it. The
hash values above were measured on 3 December 2026.
