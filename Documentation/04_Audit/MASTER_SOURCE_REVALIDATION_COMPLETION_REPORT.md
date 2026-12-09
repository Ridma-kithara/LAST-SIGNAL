# LAST SIGNAL — MASTER SOURCE REVALIDATION COMPLETION REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-COMP-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | COMPLETE — OWNER DECISIONS REQUIRED |
| Scope | The result, method, findings, document register and integrity evidence of the read-only source and audit revalidation. |
| Authority | Completion record. It does not implement Phase 7A, amend canon, acquire assets or overwrite any prior document. |
| Purpose | Close the revalidation honestly, record what changed and what did not, and state the exact owner decisions still required. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only revalidation boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/`. Phase 7A has
> not been implemented.

## 1. Executive result

The authoritative source set and the previous 329-requirement audit were
revalidated read-only. The canon Markdown hashes are unchanged, the prior audit
counts and phase allocations reconcile exactly, the ten new audit documents are
complete, and no project asset or frozen document was modified.

The revalidation also found material issues that no amount of re-reading can
close:

- the island scale is canonically **214 km² total / 70.3 km² playable / 780 m
  Mount Vessa**, while the playable build is a **260 m × 260 m** southern slice;
- the Production Bible contradicts the Story Bible on the peak height and
  contains an inconsistent terrain-tiling scheme;
- the official asset set is **3/4**: crate, cable and bridge are acquired and
  imported; the Military Radio is not acquired;
- all official prefabs are used only in `AssetVerification.unity`, not in
  playable content;
- visual quality is prototype-level and does not meet the Production Bible
  budgets;
- the amended GAMORA brief omits the seven core requirements, and the organiser
  judging/submission rules are unavailable;
- Phase 7A is dependency-inverted: 33/45 depend on non-7A work, 43/45 have at
  least one open dependency, and six cycles touch 7A.

**Verdict: MASTER REVALIDATION COMPLETE — OWNER DECISIONS REQUIRED.**

## 2. Scope and method

| Item | Result |
|---|---|
| Source inspection | `Documentation/Final` read recursively; 38 files including `.DS_Store`; 12 top-level files and 26 `_build` artifacts |
| Original-source authority | Frozen Story/Production Markdown and rendered PDF/DOCX compared |
| Prior audit | 329-row dataset, 293-row future register and prior audit documents re-read |
| Asset evidence | Archives re-hashed; manifest, provenance, prefabs and scene references checked |
| Visual evidence | Blender files opened; renders and Phase 5/6 captures reviewed |
| GAMORA evidence | S-04 and S-05 located, hashed, page-counted and text-extracted |
| Phase 7A | 45 IDs extracted; dependencies, cycles and owner gates computed |
| Modifications | None to source, canon, Unity, Blender, assets, prior audit or frozen reports |
| New documents | Exactly 10, all under `Documentation/04_Audit/` |

No purchase, cart, checkout, subscription, payment or licence acceptance was
performed. No Phase 7A, 7B, 7C, 8, 9 or 10 implementation work was started.

## 3. Authority and source conclusions

| Question | Conclusion | Basis |
|---|---|---|
| Which text is authoritative? | Story Bible v1.5 Markdown and Production Bible v1.3 Markdown | Hashes match the frozen approved sources |
| Are the PDFs/DOCX independent? | No; they are renders of the same canon | Text comparison and page structure |
| Is the delivery report current? | No; it describes older versions and page counts | `FINAL_DELIVERY_REPORT.md` vs actual files |
| Is the amended GAMORA brief a complete replacement? | No; it omits the core-requirements page with no changelog | S-04 vs S-05 page count and text |
| Did the prior audit remain valid? | Yes; 329/36/293 and all allocations reconcile | Dataset and register reconciliation |
| Is the source ZIP present? | Not located; only the extracted tree is confirmed | Filesystem check |

## 4. Audit reconciliation

### 4.1 Status

| Status | Count |
|---|---:|
| `VERIFIED_COMPLETE` | 36 |
| `PARTIALLY_IMPLEMENTED` | 100 |
| `NOT_IMPLEMENTED` | 159 |
| `REQUIRES_VISUAL_QUALITY_UPGRADE` | 24 |
| `REQUIRES_FUNCTIONAL_VERIFICATION` | 2 |
| `BLOCKED` | 4 |
| `REQUIRES_OWNER_APPROVAL` | 3 |
| `SOURCE_NOT_AVAILABLE` | 1 |
| **Total** | **329** |
| **Outstanding** | **293** |

### 4.2 Allocation

| Phase | Count |
|---|---:|
| 7A | 45 |
| 7B | 87 |
| 7C | 64 |
| 8A | 19 |
| 8B | 12 |
| 8C | 12 |
| 9 | 41 |
| 10 | 7 |
| Owner | 5 |
| Evidence | 1 |
| **Total outstanding** | **293** |

### 4.3 Priority

| Priority | Count |
|---|---:|
| P0 | 142 |
| P1 | 116 |
| P2 | 35 |
| **Total** | **293** |

### 4.4 Register reconciliation

| Check | Result |
|---|---|
| Register table rows with an ID in the first cell | 303 |
| Unique IDs | 293 |
| Intentional repeated IDs | 10 repeats across 9 IDs |
| Dataset rows absent from the register | 36, all `VERIFIED_COMPLETE` |
| Register IDs absent from the dataset | 0 |
| Phase counts | 45/87/64/19/12/12/41/7/5/1, matching the dataset |

No requirement was added, removed, re-labelled or reallocated by this
revalidation. The prior audit remains the historical record.

## 5. Findings

### 5.1 Island scale and canon conflicts

Canon: **214 km²** total land, **~22 km × 14 km**, **780 m Mount Vessa**,
**70.3 km²** playable across ten regions, **143.7 km²** non-playable. Current
build: **260 m × 260 m = 0.0676 km²**, **48 m** maximum. The slice is
1/3,166th of the canon land area and 1/1,040th of the playable envelope.

| ID | Conflict | Effect |
|---|---|---|
| C-02 | Story Bible says Mount Vessa 780 m; Production Bible region table tops out at 480 m and terrain at 520 m; no Mount Vessa row | Canon silhouette versus production terrain data |
| C-03 | 512 m terrain tile vs 1024² at 1 m playable tile; 4096² at 4 m covers only 16.384 km, less than the 22 km N–S extent | No single coherent tiling scheme |
| C-01 | S-05 amended brief omits the seven core requirements present in S-04 | Original brief remains binding until written organiser clarification |

`GOV_13_ISLAND_SCALE_DECISION_ANALYSIS.md` gives the full option A/B analysis.
The recommendation is **Option A, implemented as A-2**: 70.3 km² playable at
production density plus a 780 m scenic/HLOD mass for the 143.7 km²
non-playable land. This is a recommendation, not an approved change.

### 5.2 Production Bible §A.6.2

The exact text is at `Documentation/Final/_build/part2.md` lines **330–332**
(page 9). It says all four assets are free at Personal, the radio Professional
tier is not required, and authentication is the only blocker. That is stale.
Three assets are acquired; the radio is not. The controlled replacement text is
in `PRODUCTION_BIBLE_A6_2_CONTROLLED_CORRECTION_PROPOSAL.md`. v1.3 is unchanged;
the correction requires owner approval for v1.4 under `GOV-10`.

### 5.3 Official assets and Military Radio

| Asset | Position | Evidence |
|---|---|---|
| Wooden Crate | Acquired, verified, imported; wrapper GUID `d4135ee3cadc2445d9c161a3a139a1f1` | Archive hash, manifest, provenance, prefab |
| Power Cable | Acquired, verified, imported; wrapper GUID `6fcf5a5a5aa6d45a59d2085df9ddeabb` | Archive hash, manifest, provenance, prefab |
| Bridge | Acquired, verified, imported; wrapper GUID `80d4f3304ee0044a0aa834f701b5f6eb` | Archive hash, manifest, provenance, prefab |
| Military Radio | `PAID_NOT_ACQUIRED`; no file, hash or import | Manifest, listing capture, empty official slot |

The register v1.0 is stale and must be reissued as v1.1 or formally superseded
under `GOV-11`. The bridge publisher conflict (`TAK0YT0` in the listing capture,
`kakoyto` in the attribution) is unresolved. No licence fact was invented.

The Poly Haven Vintage Radio Transceiver is CC0 and is labelled
`ALTERNATIVE_FOR_PROTOTYPE_ONLY`. The in-house field receiver is original. Neither
is the official Fab Military Radio, and neither may be presented as official.

### 5.4 Visual quality

The Blender files were opened; import success was not treated as quality proof.

| Asset | Measured | Production Bible target | Gap |
|---|---|---|---|
| Rowan | LOD0 4,812 tris; 53 bones; 0 shapes; 15 materials; 1K textures | 60,000 tris; 180 bones; 40 shapes; 4 materials; 4K/2K/1K | Prototype, not final |
| Wildlife | 8 species; LOD0 40–1,084 tris; 6–25 bones; 2–9 actions | 1,200–12,000 tris | Prototype, not final |
| In-house radio | 9,224 LOD0 tris; 8 materials; 4K | Prop budget only | Usable, but not official |

Four canon wildlife species are absent (feral goat, reef eel, rat, gull) and six
non-canon species exist (Axis deer, birdwing butterfly, grey hornbill,
junglefowl, monitor lizard, toque macaque). Wild boar and land crab are the two
canon species present.

The Phase 6 macOS result is **34.1 FPS at 1920×1080 Ultra**. The Mac is
development hardware only; Ultra remains the visual reference. The target was
not lowered to fit the Mac. Windows/RTX, native-4K and physical-controller
evidence remain unavailable and are optional Phase 11 verification.

### 5.5 GAMORA competition evidence

S-04 remains the compliance source. S-05 is newer but structurally incomplete.
The seven core requirements remain binding under `C-01` until the organiser
confirms otherwise in writing. The judging rubric, deadline, file-size limits,
engine restrictions, rating/violence rules, asset licensing and credits rules,
presentation format and team-size rules are unavailable. Requirement 7 is not
met in playable content because no official prefab is used outside
`AssetVerification.unity` and the radio is missing.

### 5.6 Phase 7A dependency reality

| Metric | Value |
|---|---:|
| Phase 7A requirements | 45 |
| `VERIFIED_COMPLETE` | 0 |
| `PARTIALLY_IMPLEMENTED` | 19 |
| `NOT_IMPLEMENTED` | 26 |
| P0 / P1 / P2 | 23 / 11 / 11 |
| Direct non-7A dependency | 33 |
| — open forward/owner | 31 |
| — only on verified items | 2 (`TUL-01`, `TEC-04`) |
| Only in-phase dependencies | 12 |
| Dependency-free | 0 |
| At least one open dependency of any kind | 43 |
| Cycles touching 7A | 6 |
| 7A IDs in cycles | 9 |

The six cycles are `TUL-02 ↔ UAC-05`, `CHR-12 ↔ MIS-02` (five-node cycle),
`STO-05 ↔ ENV-07`, `MIS-32 ↔ TEC-01`, `CHR-22 ↔ UAC-11` (with `STO-07` and
`STO-10`) and `TUL-03 ↔ MIS-07` (36-node mission cycle). Phase 7A cannot be
declared ready as a whole without the owner's sequencing decision `O-06`.

## 6. Documents produced

Exactly ten new documents were created under `Documentation/04_Audit/`. None
overwrites a prior document.

| # | Document | Document ID | Bytes | SHA-256 |
|---:|---|---|---:|---|
| 1 | `MASTER_SOURCE_REVALIDATION_REPORT.md` | GAMORA-MSR-REVAL-001 | 27,754 | `c47472a582c8a042ae8901b28fe5fb1e796d9fb3f1204ad2a8ff25787a3be60b` |
| 2 | `OWNER_DECISION_DOSSIER.md` | GAMORA-MSR-OWN-001 | 15,367 | `5a4018f942cf6930a3f1e80c2aaae8a5ead926166cbc86686cfdf8443f2e153b` |
| 3 | `GOV_13_ISLAND_SCALE_DECISION_ANALYSIS.md` | GAMORA-MSR-GOV13-001 | 12,521 | `dfe0f93a04c97e7bb767fc193ddaa7b0d79344f213196603ca80149633a02bba` |
| 4 | `PRODUCTION_BIBLE_A6_2_CONTROLLED_CORRECTION_PROPOSAL.md` | GAMORA-MSR-A62-001 | 7,026 | `e6f8ade15b88eb353fc66b0fd6a54102653e09777759066a1cba7303afeb36b4` |
| 5 | `OFFICIAL_ASSET_REGISTER_REVALIDATION.md` | GAMORA-MSR-ASSET-001 | 15,544 | `37638226ddb6a2c440eabab99100e51130ad207ac1292ec172da3c87a351cce8` |
| 6 | `MILITARY_RADIO_ACQUISITION_DECISION.md` | GAMORA-MSR-RADIO-001 | 10,948 | `6de027ac78746a454ed4ee0bea476f2a23c83957b42caf5e67cea316fb793113` |
| 7 | `GAMORA_COMPETITION_EVIDENCE_STATUS.md` | GAMORA-MSR-GAMORA-001 | 11,016 | `62619a2ac246af724aa1139420c0ebfd4217a443d65615252bbf9332601e19bd` |
| 8 | `PHASE_7A_IMPLEMENTATION_HANDOVER.md` | GAMORA-MSR-7A-001 | 36,343 | `6f7d78fa139cba2e42ee6728f65964ca255d7a50e04bd9cef390316166c60a34` |
| 9 | `MASTER_SOURCE_REVALIDATION_EVIDENCE_INDEX.md` | GAMORA-MSR-EVID-001 | 19,289 | `e76dfeadaa927210b401faed7852eb66ae5ba180276cc2259f3209ee6d0a3ce0` |
| 10 | `MASTER_SOURCE_REVALIDATION_COMPLETION_REPORT.md` | GAMORA-MSR-COMP-001 | see note | see note |

**Note on the tenth hash.** A file cannot contain its own final SHA-256 without
changing that hash. The completion report's hash is therefore reported in the
delivery response after the last write and can be verified with
`shasum -a 256 Documentation/04_Audit/MASTER_SOURCE_REVALIDATION_COMPLETION_REPORT.md`.
No separate hash-sidecar file was created. The nine hashes above are the hashes
of the files as delivered.

## 7. Integrity verification

All frozen and prior-audit hashes below were recomputed live while this report
was built; a mismatch aborts the build. Every row is `MATCH`.

| Object | Path | SHA-256 | Result |
|---|---|---|---|
| Story Bible v1.5 Markdown | `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | MATCH |
| Production Bible v1.3 Markdown | `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` | MATCH |
| Story Bible PDF | `Documentation/Final/LAST_SIGNAL_Part_1_Story_Bible.pdf` | `8df98c334c819aa0c9e3aeee55f4b1e0c21a34d9889e9e0980349a9be8c33954` | MATCH |
| Production Bible PDF | `Documentation/Final/LAST_SIGNAL_Part_2_Production_Bible.pdf` | `4c1d718653283c854ff9e639f532245125eeb71a73e0a4feacbce430a9822147` | MATCH |
| Master document PDF | `Documentation/Final/LAST_SIGNAL_Complete_Master_Document.pdf` | `b059678acd73e108129962689ea89a6de2e70537d50adad52ded5518c3eb4ab3` | MATCH |
| Registers and compliance PDF | `Documentation/Final/LAST_SIGNAL_Registers_and_Compliance.pdf` | `cdcc0581cc9db90c0aafbac9e7a2a1b463e6a5423b87361f14664e351ff7f3a6` | MATCH |
| Master audit PDF | `Documentation/Final/LAST_SIGNAL_Master_Audit.pdf` | `47d1af5127c7c0fccf8775881c95bb7c66393f7aaaee996f6692a16e6963a13e` | MATCH |
| Phase 4 scene | `UnityProject/Assets/Scenes/Island_Phase4.unity` | `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b` | MATCH |
| Phase 5 scene | `UnityProject/Assets/Scenes/Island_Phase5.unity` | `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141` | MATCH |
| Phase 6 scene | `UnityProject/Assets/Scenes/Island_Phase6.unity` | `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc` | MATCH |
| Phase 6 completion report | `Documentation/04_Audit/PHASE_6_COMPLETION_REPORT.md` | `97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678` | MATCH |
| Asset register v1.0 | `Documentation/Assets/GAMORA_Official_Asset_Register.md` | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` | MATCH |
| Requirement dataset | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` | `fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59` | MATCH |
| Future-phase register | `Documentation/05_Production/MASTER_FUTURE_PHASE_REQUIREMENTS_REGISTER.md` | `383612d5d4fe022fadb7cc57832a0d48245ea4d6c1e2e73d725e10322f3c9d6c` | MATCH |
| Master gap audit | `Documentation/04_Audit/MASTER_CANON_IMPLEMENTATION_GAP_AUDIT.md` | `dcabdca3b7e8329324e1f44fd84d945da0ac983e1a00456a961c8d75074ac0aa` | MATCH |
| Visual quality audit | `Documentation/04_Audit/MASTER_VISUAL_QUALITY_GAP_AUDIT.md` | `79946bb48b6a00dd74227c754211443551113cf54ab0f42e6003f4c7caf9040a` | MATCH |
| Master audit evidence index | `Documentation/04_Audit/MASTER_AUDIT_EVIDENCE_INDEX.md` | `92dda9dee7e8abc9dcff2b09c7423cfd47963cae504a5f0aee0a250f02de5ecb` | MATCH |
| Master audit completion report | `Documentation/04_Audit/MASTER_CANON_IMPLEMENTATION_GAP_AUDIT_COMPLETION_REPORT.md` | `2bfc24b26c56a347132d711b1cef33a66982f8726b08075b23b1933029531754` | MATCH |

Additional checks:

- Story/Production PDF page counts: 163 / 196; sizes 5,097,191 / 6,742,425 B.
- Master PDF 360 pages / 11,573,345 B; Registers 53 pages / 2,164,032 B; Master
  Audit 58 pages / 2,691,238 B.
- `Documentation/Final` contains 38 files including `.DS_Store`; 12 top-level
  files and 26 `_build` artifacts.
- The three official archives hash exactly as listed in
  `OFFICIAL_ASSET_REGISTER_REVALIDATION.md`.
- The four wrapper GUIDs appear only in `AssetVerification.unity`; zero
  occurrences in `Island_Phase4/5/6`, `MainMenu` and runtime scripts.
- No purchase, cart, checkout, payment, subscription or EULA acceptance exists.
- No Unity scene, script, prefab, material, texture or Blender file was modified.

## 8. Limitations

| Limitation | Consequence |
|---|---|
| Original source ZIP not located | The extracted tree is validated, but archive-to-extraction provenance is incomplete |
| Organiser rules unavailable | Compliance cannot be certified beyond the seven core requirements |
| Radio not acquired | Official asset set is 3/4; requirement 7 remains at risk |
| No licence click-through log for crate/cable | The recorded licence is from the manifest/download flow, not a timestamped event |
| Bridge publisher conflict | Final credits need an owner/legal decision |
| Visual evidence is prototype-level | 24 requirements remain `REQUIRES_VISUAL_QUALITY_UPGRADE` |
| Mac-only performance evidence | Windows/RTX, native 4K and controller verification are Phase 11 optional |
| Phase 7A dependency inversion | A strict sequential start is impossible without `O-06` |

## 9. Owner decisions required

| ID | Decision | Required before |
|---|---|---|
| O-01 | Preserve canon scale (A-1 or A-2) or formally revise it | 7B world work; `TEC-03` scale assumptions |
| O-02 | Approve §A.6.2 replacement for Production Bible v1.4 | Register reissue and documentation closure |
| O-03 | Approve asset register v1.1 or a signed supersession | `GOV-08`, `TUL-13/14/15/06` |
| O-04 | Acquire the official radio or approve a lawful alternative | Official 4/4 and requirement 7 |
| O-05 | Send the GAMORA clarification and keep S-04 binding | Final compliance certainty |
| O-06 | Approve a dependency-aware Phase 7A order, reallocate, or hold | Any Phase 7A start |

## 10. Stop state

Phase 7A has **not** been started. No Phase 7B, 7C, 8, 9 or 10 work has been
started. The next action is an owner decision, not an implementation ticket.
The handover is complete and exact; it is not permission to implement.

## 11. Verdict

**MASTER REVALIDATION COMPLETE — OWNER DECISIONS REQUIRED.**

The source set and prior audit are revalidated, the ten documents are complete
and the integrity checks pass. The project is not complete: canon scale, the
official radio, the register reissue, the §A.6.2 correction, the GAMORA
clarification and the Phase 7A sequencing decision remain open.

## 12. Sign-off

| Role | Name | Acceptance | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Accept revalidation ☐ Reject |  |
| Producer |  | ☐ Accept revalidation ☐ Reject |  |
| Technical Director |  | ☐ Accept revalidation ☐ Reject |  |

**Conditions / notes:** _______________________________________________________
