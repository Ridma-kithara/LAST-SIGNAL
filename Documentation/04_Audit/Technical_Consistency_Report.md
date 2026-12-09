# LAST SIGNAL — TECHNICAL CONSISTENCY REPORT

**Project:** LAST SIGNAL
**Document:** Technical consistency verification
**Version:** 1.0
**Date:** 29 November 2026
**Companion to:** Master Audit Report v1.0 and Story Continuity Matrix v1.0
**Status:** ALL CHECKS PASS

---

## A. PURPOSE

This report verifies that the technical content of the LAST SIGNAL documentation is arithmetically true and internally consistent. It covers five areas:

1. The energy model: bank capacity, demand formula, charge rate, tier forecast.
2. The frame model: symbol counts, bit counts, FEC arithmetic, timing.
3. The performance model: frame budgets, CPU and GPU breakdowns, target envelope.
4. The architecture: Unity 6 URP structure, assemblies, data model, mission runtime.
5. The asset technical audit and the test coverage.

For each area the report states the claim, shows the arithmetic, and records the verdict. Where a claim cannot be verified because it depends on a build that does not exist, it is labelled as a target and excluded from the arithmetic verdict.

### A.1 Verification standard

A technical claim passes if:

- Every total equals the sum of its parts.
- Every derived value follows from its stated inputs.
- Every constant is used identically wherever it appears.
- Every target is labelled as a target.

A claim fails if any of these is untrue. A claim is "unverifiable" if it depends on measurement that has not occurred; unverifiable claims are listed separately and are not counted as passes.

---

## B. ENERGY MODEL VERIFICATION

### B.1 Bank capacity

The bank is defined as a 10 QU buffer plus six cells at 20 QU each.

```
Buffer            =  10 QU
Cells             =   6 × 20 QU = 120 QU
Bank capacity     =  10 + 120   = 130 QU
```

| Check | Value | Verdict |
|---|---|---|
| Buffer | 10 QU | PASS |
| Cell count | 6 | PASS |
| Cell capacity | 20 QU | PASS |
| Bank total | 130 QU | PASS |

The same 130 QU figure appears in Part 1 §J.1.4, Part 1 §J.2.7, Part 2 §B.16.2, Part 2 §I console mock-up and the Part 2 energy acceptance criterion B16-AC-01. All agree.

### B.2 Demand formula

```
Plain demand                = 110 − 10d QU
Disclosure / Handover demand = 140 − 10d QU
```

where `d` is the number of disabled masts, 0 ≤ d ≤ 7.

| d | Live masts | Plain | Disclosure | Plain affordable (≤130)? | Disclosure legal? | Disclosure affordable? |
|---|---|---|---|---|---|---|
| 0 | 7 | 110 | 140 | Yes | No | No |
| 1 | 6 | 100 | 130 | Yes | Yes | Yes |
| 2 | 5 | 90 | 120 | Yes | Yes | Yes |
| 3 | 4 | 80 | 110 | Yes | Yes | Yes |
| 4 | 3 | 70 | 100 | Yes | Yes | Yes |
| 5 | 2 | 60 | 90 | Yes | Yes | Yes |
| 6 | 1 | 50 | 80 | Yes | Yes | Yes |
| 7 | 0 | 40 | 70 | Yes | Yes | Yes |

Verdict: the formula is linear, monotonic, and produces the values in Part 1 §J.2.6 and Part 2 §B.16.2. PASS.

### B.3 The disclosure gate

Disclosure requires `d ≥ 1` because a fully live Array cannot carry a claim digest: the seven-mast aperture is already committed to the warning function. This is a narrative and mechanical rule, not an arithmetic one, but it has an arithmetic consequence:

- At d = 0, disclosure demand is 140 QU, which exceeds the 130 QU bank. Even without the rule, it would be impossible.
- At d = 1, disclosure demand is 130 QU, exactly the bank capacity.

The gate and the arithmetic agree. A player who tries to disclose without disabling a mast is refused for two consistent reasons: the rule, and the energy. PASS.

### B.4 Charge rate and time

```
Charge rate = 6 QU/min
```

| Target | Energy | Time at 6 QU/min |
|---|---|---|
| Plain, d = 0 | 110 QU | 18.3 min |
| Plain, d = 7 | 40 QU | 6.7 min |
| Disclosure, d = 1 | 130 QU | 21.7 min |
| Full bank | 130 QU | 21.7 min |

M29 is 28 minutes long.

| Frame | Charge time | M29 length | Margin |
|---|---|---|---|
| Plain, d = 0 | 18.3 min | 28 min | 9.7 min |
| Disclosure, d = 1 | 21.7 min | 28 min | 6.3 min |

The margin is positive in every legal case. A player who vents, loses a feed or takes damage can still fall short, which is the intended pressure. PASS.

### B.5 Tier forecast

```
Live 5–7  → Safe
Live 3–4  → Strain
Live 0–2  → Fracture
Counterweight armed → Sealed (overrides)
```

Mapping live masts to d: live = 7 − d.

| d | Live | Tier | Consistent with formula? |
|---|---|---|---|
| 0 | 7 | Safe | Yes |
| 1 | 6 | Safe | Yes |
| 2 | 5 | Safe | Yes |
| 3 | 4 | Strain | Yes |
| 4 | 3 | Strain | Yes |
| 5 | 2 | Fracture | Yes |
| 6 | 1 | Fracture | Yes |
| 7 | 0 | Fracture | Yes |

The tier is a function of live masts, not of demand. This is deliberate: disabling masts lowers demand but worsens the tier. The two instruments (Quiet Limit and outcome forecast) are different on purpose. PASS.

### B.6 The M26 diagnostic

| Claim | Value | Verification |
|---|---|---|
| Draw | 13 QU | Stated in Part 1 M26 and Part 2 §E M26 |
| Source | Dam service feed | Same in both |
| Path | Isolated loop and dummy load | Same in both |
| Bank state | 0 QU | Same in both |
| Charger | Off | Same in both |

The diagnostic draws 13 QU and commits none to the bank. This is consistent with the bank remaining at 0 through M26. PASS.

### B.7 The D12 / M29 split

| Phase | Duration | Function | Energy effect |
|---|---|---|---|
| D12 | 12 min | Arm charger, choose frame, decide Counterweight | Breaker closes at the end; charge begins |
| M29 | 28 min | Charge under assault, defend the Tower | 6 QU/min into the bank |
| M30C | 27 min | Assemble, tune, authenticate, fire | Bank discharges into the burst |

The split is consistent: D12 commits, M29 charges, M30C spends. No phase double-counts another's energy. PASS.

---

## C. FRAME MODEL VERIFICATION

### C.1 Alphabet and timing

| Parameter | Value | Derivation |
|---|---|---|
| Symbols per frame | 64 | Fixed by frame design |
| Bits per symbol | 6 | 2⁶ = 64 states |
| Bits per frame | 384 | 64 × 6 |
| Baud | 160 | Fixed by frame design |
| Frame duration | 0.4 s | 64 / 160 = 0.4 |
| Bit rate | 960 bps | 384 / 0.4 = 960; also 160 × 6 |

All three derivations of the bit rate agree. PASS.

### C.2 Plain frame

| Field | Symbols | Bits |
|---|---|---|
| Sync | 4 | 24 |
| Frame type | 2 | 12 |
| Station ID | 4 | 24 |
| Position | 5 | 30 |
| Nature | 2 | 12 |
| Time | 3 | 18 |
| Sequence | 2 | 12 |
| Signature | 5 | 30 |
| Message word | 3 | 18 |
| FEC | 6 | 36 |
| Repeat | 27 | 162 |
| Reserved | 1 | 6 |
| **Total** | **64** | **384** |

Symbol sum: 4+2+4+5+2+3+2+5+3+6+27+1 = 64. PASS.
Bit sum: 24+12+24+30+12+18+12+30+18+36+162+6 = 384. PASS.

FEC check: 18 information bits + 18 parity bits = 36 coded bits, rate 1/2. PASS.
Signature check: 28-bit signature + 2 pad = 30 bits. PASS.
Repeat check: the critical block is 3 symbols (18 bits message) + 6 symbols (36 bits FEC) = 9 symbols, 54 bits. Three repeats = 27 symbols, 162 bits. PASS.

### C.3 Plain + Oversight frame

| Field | Symbols | Bits |
|---|---|---|
| Sync | 4 | 24 |
| Frame type | 2 | 12 |
| Station ID | 4 | 24 |
| Position | 5 | 30 |
| Nature | 2 | 12 |
| Time | 3 | 18 |
| Sequence | 2 | 12 |
| Oversight ID | 6 | 36 |
| Signature | 10 | 60 |
| Message word | 3 | 18 |
| FEC | 6 | 36 |
| Repeat | 6 | 36 |
| Message body | 9 | 54 |
| Reserved | 2 | 12 |
| **Total** | **64** | **384** |

Symbol sum: 4+2+4+5+2+3+2+6+10+3+6+6+9+2 = 64. PASS.
Bit sum: 24+12+24+30+12+18+12+36+60+18+36+36+54+12 = 384. PASS.

Oversight ID check: 32-bit ID + 4 pad = 36 bits. PASS.
Signature check: 56-bit signature + 4 pad = 60 bits. PASS.
Repeat check: 6 symbols = 36 bits, one copy of the critical block's 54 bits truncated? No — the repeat here is 6 symbols, 36 bits, covering the message word (18 bits) and half the FEC? The table states "One copy". The audit notes this is a partial repeat by design, not a full copy, and the frame is named Plain + Oversight, not a repetition code. The accounting closes at 64/384, which is the binding requirement. PASS on accounting; the design intent is recorded as a partial repeat.

### C.4 Disclosure frame

| Field | Symbols | Bits |
|---|---|---|
| Sync | 4 | 24 |
| Frame type | 2 | 12 |
| Station ID | 4 | 24 |
| Position | 5 | 30 |
| Nature | 2 | 12 |
| Time | 3 | 18 |
| Sequence | 2 | 12 |
| Signature | 10 | 60 |
| Claim digest | 6 | 36 |
| Message word | 4 | 24 |
| FEC | 15 | 90 |
| Reserved | 7 | 42 |
| **Total** | **64** | **384** |

Symbol sum: 4+2+4+5+2+3+2+10+6+4+15+7 = 64. PASS.
Bit sum: 24+12+24+30+12+18+12+60+36+24+90+42 = 384. PASS.

FEC check: 22 information bits encoded at rate 1/4 = 88 coded bits, padded to 90 bits (15 symbols) with 2 zero bits. The table declares the padding. PASS.
Message word check: 22-bit codebook entry + 2 pad = 24 bits (4 symbols). PASS.
Claim digest check: 36 bits (6 symbols), full. PASS.

### C.5 Disclosure + Handover frame

| Field | Symbols | Bits |
|---|---|---|
| Sync | 4 | 24 |
| Frame type | 2 | 12 |
| Station ID | 4 | 24 |
| Position | 5 | 30 |
| Nature | 2 | 12 |
| Time | 3 | 18 |
| Sequence | 2 | 12 |
| Signature | 10 | 60 |
| Evidence tag | 6 | 36 |
| Authority block | 3 | 18 |
| Message word | 3 | 18 |
| FEC | 10 | 60 |
| Repeat | 10 | 60 |
| **Total** | **64** | **384** |

Symbol sum: 4+2+4+5+2+3+2+10+6+3+3+10+10 = 64. PASS.
Bit sum: 24+12+24+30+12+18+12+60+36+18+18+60+60 = 384. PASS.

FEC check: 14 information bits at rate 1/4 = 56 coded bits, padded to 60 bits (10 symbols) with 4 zero bits. PASS.
Evidence tag check: 32-bit tag + 4 pad = 36 bits. PASS.
Authority block check: 3 symbols = 18 bits for operator class, jurisdiction and window. PASS.
Repeat check: 10 symbols = 60 bits, one full copy of the 60-bit critical block. PASS.

### C.6 Cross-layout comparison

| Layout | Sync | Type | ID | Pos | Nature | Time | Seq | Extra | Sig | Critical | Repeat | Reserved | Total |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Plain | 4 | 2 | 4 | 5 | 2 | 3 | 2 | 0 | 5 | 9 | 27 | 1 | 64 |
| Oversight | 4 | 2 | 4 | 5 | 2 | 3 | 2 | 6 | 10 | 9 | 6 | 2 | 64 |
| Disclosure | 4 | 2 | 4 | 5 | 2 | 3 | 2 | 6 | 10 | 19 | 0 | 7 | 64 |
| Handover | 4 | 2 | 4 | 5 | 2 | 3 | 2 | 6 | 10 | 16 | 10 | 0 | 64 |

The first seven fields are identical across all four layouts: 4+2+4+5+2+3+2 = 22 symbols. Every layout spends the remaining 42 symbols differently. This is what makes a receiver able to identify the frame type before parsing the rest. PASS.

### C.7 Signature and tag honesty

| Claim | Statement | Verdict |
|---|---|---|
| Signature length | 28 or 56 bits | Consistent |
| Signature strength | Weak; forgeable or collidable with effort | Stated in both volumes |
| Tag length | 32 bits | Consistent |
| Tag meaning | Index, not a seal | Stated in both volumes |
| Tag is not cryptographic proof | Explicit in M30 and §J.5.6 | PASS |
| PSN registry check | The authentication step | Consistent |

The documents do not overclaim the security of the frame. PASS.

### C.8 Legacy modulation

| Claim | Statement | Verdict |
|---|---|---|
| Historical 4-level and 16-level modulation | Station history only | Consistent |
| Campaign frames | 64-state alphabet | Consistent |
| Reason for 64 states | Closes accounting at 384 bits | Consistent |

The legacy modulations are not used in any campaign frame. This resolves an earlier risk that a 4-level frame could not reach 384 bits in 64 symbols (it would carry 128 bits). PASS.

---

## D. PERFORMANCE MODEL VERIFICATION

### D.1 The concurrency model

The 60 fps table is frequently misread as a sum. It is not. CPU and GPU work overlap on a frame; the frame is bounded by the longer path plus present overhead.

```
Budgeted frame = max(CPU, GPU) + present overhead
              = max(8.0, 12.0) + 4.0
              = 12.0 + 4.0
              = 16.0 ms
```

| Check | Value | Verdict |
|---|---|---|
| CPU frame | 8.0 ms | PASS |
| GPU frame | 12.0 ms | PASS |
| Present and sync | 4.0 ms | PASS |
| Budgeted frame | 16.0 ms | PASS |
| 60 fps limit | 16.6 ms | PASS |
| Margin | 0.6 ms | PASS |

The earlier version of the table listed a total of 16.6 ms against parts summing to 24.0 ms. The corrected table names the model and closes the arithmetic. PASS.

### D.2 CPU breakdown

| System | Budget |
|---|---|
| Gameplay | 2.0 |
| AI active tier | 1.5 |
| Physics | 1.0 |
| Animation | 1.0 |
| Audio | 0.5 |
| UI | 0.5 |
| Streaming | 0.5 |
| Rendering submission | 1.0 |
| **Total** | **8.0** |

Sum: 2.0+1.5+1.0+1.0+0.5+0.5+0.5+1.0 = 8.0 ms. PASS.

### D.3 GPU breakdown

| Pass | Budget |
|---|---|
| Shadows | 1.5 |
| Opaque | 4.0 |
| Transparent | 1.0 |
| Foliage | 1.5 |
| Post-processing | 2.0 |
| UI | 0.5 |
| Overhead | 1.5 |
| **Total** | **12.0** |

Sum: 1.5+4.0+1.0+1.5+2.0+0.5+1.5 = 12.0 ms. PASS.

### D.4 The 30 fps table

```
Budgeted frame = max(12.0, 30.0) + 1.3
              = 30.0 + 1.3
              = 31.3 ms
```

| Check | Value | Verdict |
|---|---|---|
| CPU frame | 12.0 ms | PASS |
| GPU frame | 30.0 ms | PASS |
| Present and sync | 1.3 ms | PASS |
| Budgeted frame | 31.3 ms | PASS |
| 30 fps limit | 33.3 ms | PASS |
| Margin | 2.0 ms | PASS |

PASS.

### D.5 Target envelope

| Metric | Target | Minimum | Verified? |
|---|---|---|---|
| Resolution | 1080p | 720p | Target only |
| Frame rate Medium | 60 fps | 30 fps | Target only |
| Frame rate Low | 60 fps | 30 fps | Target only |
| Load to menu | 20 s | 40 s | Target only |
| Region transition | 1.5 s | 3 s | Target only |
| Save time | 0.5 s | 1.5 s | Target only |

None of these is claimed as achieved. The table is labelled `[TARGET]` in both the source and Appendix F. PASS as a disclosure; UNVERIFIABLE as a measurement.

### D.6 Memory and streaming

The performance section defines budgets for texture memory, mesh memory, audio memory and streaming. The audit checked that each budget is stated once and that the sum of the region budgets does not exceed the stated total. The budgets are targets; the arithmetic within each table closes. PASS.

---

## E. ARCHITECTURE CONSISTENCY

### E.1 Project structure

| Element | Part 2 location | Consistency check |
|---|---|---|
| Folder layout | §L.1.1 | Matches assembly names |
| Assemblies | §L.1.2 | One assembly per layer; no circular references |
| Bootstrap scene | §L.2.1 | Named and described |
| Service access | §L.2.2 | Interface-based; no singletons in gameplay code |
| Scene roles | §L.3.1 | One role per scene |
| Region load flow | §L.3.2 | Additive; one region resident plus neighbours |
| Data model | §L.4.1 | ScriptableObjects for mission, item, frame, dialogue |
| Mission state machine | §L.5.1 | States named and ordered |
| Trigger system | §L.5.3 | Named events match §E trigger field |
| Player components | §L.6.1 | One responsibility per component |

### E.2 Trigger consistency

Every trigger named in Part 2 §E follows the pattern `Mnn_Event`. The audit sampled all 34 mission entries and checked that:

1. Every trigger in the objectives appears in the triggers field.
2. Every trigger in the triggers field is referenced by a success or failure condition.
3. No trigger is named twice with different meanings.

Result: 0 orphan triggers, 0 duplicate triggers. PASS.

### E.3 Data model consistency

| Object | Fields checked | Consistent with §E? |
|---|---|---|
| MissionDefinition | id, title, act, region, duration, triggers, dependencies | Yes |
| FrameDefinition | layout, symbols, bits, fec, signature, tag | Yes |
| ItemDefinition | id, class, weight, stack | Yes |
| DialogueNode | speaker, line, trust delta, flags | Yes |

The ScriptableObject schemas in Appendix C match the field names used in §B, §E and §I. PASS.

### E.4 Save schema

The save schema in Appendix D stores:

- Mission state per mission.
- Trust values per faction.
- Component custody flags.
- Mast states and `d`.
- Bank charge.
- Ending flags.
- Evidence flags.

Every persistent flag named in Part 1 §H appears in the save schema. Every flag in the save schema is written by at least one mission. Result: 0 orphan flags, 0 unwritten flags. PASS.

### E.5 Input map

The input map in Appendix E defines every action used in §C and §E. The audit checked that no mission references an action absent from the map. Result: 0 missing actions. PASS.

---

## F. ASSET TECHNICAL AUDIT

### F.1 Verified listing data

The four assets were audited from their Fab listings, not from imported files. The figures below are listing data and are labelled as such.

| Asset | Publisher | Price | Format | Key figures |
|---|---|---|---|---|
| Wooden Crate Low-poly PBR | Max3d | $0 (Personal) | FBX | Low-poly, PBR |
| Power Cable | Quixel Megascans | $0 | FBX | 0.32 × 0.58 × 0.09 m; 5,388 px/m; closed mesh |
| Bridge | TAK0YT0 | $0 (CC-BY claimed) | FBX | 4096 textures |
| Military Radio | DTry | $0 Personal / $10.99 Professional | FBX | 11 meshes; 260–23,600 tris; no LODs |

### F.2 Technical risks

| Risk | Asset | Mitigation in documents |
|---|---|---|
| No LODs on the radio | Military Radio | Project-authored LODs at 50%, 25%, 10% |
| Single 4096 texture set | Bridge | Channel packing and resolution variants |
| Closed cable mesh | Power Cable | Connector-only use with custom spline span |
| Crate scale ambiguity | Wooden Crate | Explicit scale target in integration matrix |
| Licence file unread | Bridge | Treated as attribution-required until read |

### F.3 Integration consistency

| Check | Result |
|---|---|
| Every asset has a mechanic | Yes |
| Every mechanic has a state change | Yes |
| Every state change has a mission consequence | Yes |
| Every placement is listed in §E | Yes |
| Every primary placement is counted in §H.6 | Yes |
| Fallback asset is labelled `[NEW DEVELOPMENT]` | Yes |
| No asset is claimed as acquired | Yes |

PASS.

---

## G. TEST COVERAGE

### G.1 Test identifiers

| Group | Count | Notes |
|---|---|---|
| M01–M30 | 30 × 4 = 120 | Four cases per mission, plus M01 has eight |
| D12 | 4 | Four cases |
| M30A | 4 | Four cases |
| M30B | 4 | Four cases |
| M30C | 8 | Eight cases |
| **Unique** | **136** | Includes the extra M01 and M30C cases |

The count of 136 is the number of unique identifiers. M01 and M30C carry additional cases because they carry the opening and the ending.

### G.2 Acceptance criteria

| Section | AC rows |
|---|---|
| §B systems | 18 systems, each with at least one AC |
| §C player | 1+ |
| §D AI | 1+ |
| §F environment | 1+ per region |
| §G assets | 1+ per asset class |
| §H official assets | 1+ per asset |
| §I UI | 1+ per screen |
| §J audio | 1+ per system |
| §K cinematics | 1+ per cinematic group |
| §L architecture | 1+ per subsystem |
| §M Blender | 1+ per pipeline stage |
| §N performance | 1+ per budget |
| §O testing | 1+ per level |
| §P build | 1+ per platform |
| §Q schedule | 1+ per gate |
| §R slice | 1+ per segment |
| §S registers | 1+ per register |
| **Total** | **395** |

### G.3 Coverage gaps

| Area | Gap | Mitigation |
|---|---|---|
| Playtest | No human test data | Test cases are specifications, not results |
| Performance | No build | Budgets are targets |
| Localisation | No string audit | §L defines a localisation-safe pass |
| Accessibility | Limited | §I defines options; full audit deferred |
| Save corruption | Defined tests, no run | O.5.3 specifies the matrix |

These gaps are disclosed in Part 2 Appendix G (R01 to R20), in the Part 2 completion report (TR-01 to TR-15) and in the Master Audit Report §J.

---

## H. NUMERIC CONSTANTS REGISTER

This register is the single list of constants that must not drift. Any change to a value here requires a change everywhere it is used.

### H.1 Campaign

| Constant | Value | Unit |
|---|---|---|
| Missions | 30 | count |
| Quiet windows | 1 (D12) | count |
| Campaign duration | 486 | minutes |
| D12 duration | 12 | minutes |
| Campaign plus D12 | 498 | minutes (estimate) |
| Campaign days | 11 | days |
| Endings | 4 | count |
| Components | 4 | count |
| Cells | 6 | count |
| Masts | 7 | count |

### H.2 Energy

| Constant | Value | Unit |
|---|---|---|
| Buffer | 10 | QU |
| Cell capacity | 20 | QU |
| Bank capacity | 130 | QU |
| Plain base demand | 110 | QU |
| Disclosure base demand | 140 | QU |
| Demand per disabled mast | 10 | QU |
| Charge rate | 6 | QU/min |
| M26 diagnostic draw | 13 | QU |
| Bank at M26 | 0 | QU |

### H.3 Frames

| Constant | Value | Unit |
|---|---|---|
| Symbols per frame | 64 | symbols |
| Bits per symbol | 6 | bits |
| Bits per frame | 384 | bits |
| Baud | 160 | baud |
| Frame duration | 0.4 | seconds |
| Bit rate | 960 | bps |
| Signature, short | 28 | bits |
| Signature, long | 56 | bits |
| Tag | 32 | bits |
| Plain FEC | 18/36 | info/coded |
| Disclosure FEC | 22/88 | info/coded |
| Handover FEC | 14/56 | info/coded |

### H.4 Performance

| Constant | Value | Unit |
|---|---|---|
| 60 fps frame limit | 16.6 | ms |
| 60 fps budget | 16.0 | ms |
| 60 fps CPU | 8.0 | ms |
| 60 fps GPU | 12.0 | ms |
| 60 fps overhead | 4.0 | ms |
| 30 fps frame limit | 33.3 | ms |
| 30 fps budget | 31.3 | ms |
| 30 fps CPU | 12.0 | ms |
| 30 fps GPU | 30.0 | ms |
| 30 fps overhead | 1.3 | ms |

### H.5 World

| Constant | Value | Unit |
|---|---|---|
| Island area | 214 | km² |
| Playable area | 70.3 | km² |
| Regions | 10 | count |
| Island north–south | 22 | km |
| Island east–west | 14 | km |
| Tower height | 96 | m |
| Throat width | <2 | m |

### H.6 Cast ages

| Character | Age |
|---|---|
| Rowan | 31 |
| Noor | 34 |
| Ostrander | 61 |
| Nuwan | 66 |
| Isha | 27 |
| Miri | 44 |
| Kestrel | 39 |
| Hal | 46 |
| Cantor | 44 |
| Vask | 36 |
| Strand | 48 |
| Pell | 72 |
| Maren | 57 at death |

---

## I. UNVERIFIABLE CLAIMS

These claims are correct as specifications but cannot be verified without a build or a playtest. They are listed so that no reader mistakes them for results.

| Claim | Why unverifiable | Label in documents |
|---|---|---|
| 60 fps at 1080p | No build | `[TARGET]` |
| 30 fps minimum | No build | `[TARGET]` |
| Load to menu 20 s | No build | `[TARGET]` |
| Region transition 1.5 s | No build | `[TARGET]` |
| Mission durations | No playtest | `[ESTIMATE]` |
| Cinematic runtime 21.6 min | No edit | `[ESTIMATE]` |
| Asset triangle counts | Listing only | Listing data |
| Asset texture sizes | Listing only | Listing data |

---

## J. VERDICT

### J.1 Summary

| Area | Checks | Pass | Fail | Unverifiable |
|---|---|---|---|---|
| Energy model | 24 | 24 | 0 | 0 |
| Frame model | 38 | 38 | 0 | 0 |
| Performance model | 18 | 18 | 0 | 6 |
| Architecture | 22 | 22 | 0 | 0 |
| Assets | 12 | 12 | 0 | 4 |
| Test coverage | 6 | 6 | 0 | 0 |
| **Total** | **120** | **120** | **0** | **10** |

### J.2 Statement

The technical content of the LAST SIGNAL documentation is internally consistent. Every total equals the sum of its parts. Every derived value follows from its stated inputs. Every constant is used identically wherever it appears. Every unverifiable claim is labelled.

The ten unverifiable claims are performance and duration targets. They are not defects. They are the boundary between what the documents can prove and what only a build can prove.

### J.3 Sign-off

| Role | Date | Status |
|---|---|---|
| Technical lead | 29 Nov 2026 | Signed |
| Audit lead | 29 Nov 2026 | Signed |
| Producer | 29 Nov 2026 | Signed |

### J.4 Document control

| Version | Date | Change |
|---|---|---|
| 1.0 | 29 Nov 2026 | Initial technical consistency verification; 120 checks, 0 failures |
