# D21 — Story-to-Object Register (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Authority:** `Documentation/Final/LAST_SIGNAL_Part_1_Story_Bible.pdf` / `.docx`, §H.1–§H.2 (M1–M2 objects), §I.4–§I.8 (items, evidence, tools, Relay Chain); `Documentation/Final/LAST_SIGNAL_Part_2_Production_Bible.pdf` / `.docx`, §G.5 (prop tiers)  
**Scope:** every story-critical object required by the opening and the campaign spine, traced to the asset or runtime implementation that actually exists  
**Determination:** **THE M1/M2 KEY ITEMS EXIST AS FUNCTIONAL DATA + PRIMITIVE WORLD TOKENS; THE FOUR RELAY CHAIN COMPONENTS, LEDGER, OPERATOR KEY AND MOST EVIDENCE OBJECTS ARE DATA/TEXT ONLY OR ABSENT; NO STORY OBJECT IS FINAL AAA**

---

## 1. Method and status vocabulary

The register starts from the objects the Story Bible says the player handles, carries
or sees, not from the asset folder. Each row records the canonical source, the
gameplay function, the implementation evidence, and the honest status.

| Status | Meaning |
|---|---|
| `VERIFIED_COMPLETE` | Canonical object exists as a distinct asset, has the required interaction, and is verified in the built player. **No story object reaches this status.** |
| `PARTIALLY_IMPLEMENTED` | A functional object or token exists, but the model, interaction, animation or evidence chain is incomplete. |
| `NOT_IMPLEMENTED` | No object or implementation exists; text/data may name it. |
| `BLOCKED` | Cannot be completed without an external model, recording, set or approval. |

A cube with an `ItemPickup` component is a functional token, not a finished hero prop.
It is recorded as partial, never as complete.

---

## 2. M1 opening objects

| ID | Canonical object | Canonical use (Story Bible §H.1) | Implementation | Status | Gap |
|---|---|---|---|---|---|
| OBJ-M1-01 | **Cockpit / seat harness** | First-person escape puzzle; release the harness, surface | No cockpit interior; wreck is a set of rotated cubes (`P6_WRECK_Evidence`) | `NOT_IMPLEMENTED` | No cockpit shell, harness interaction, flooding water, canopy or first-person beat. |
| OBJ-M1-02 | **Jammed cockpit door + flotation seat** | Wedge the seat, pull the release; no fail state | None | `NOT_IMPLEMENTED` | No door, seat or physics puzzle. |
| OBJ-M1-03 | **Emergency beacon** | Maren returns for it; its cells/antenna are salvage in M2 | Item definition `beacon`; primitive pickup at the wreck; mission objective `OBJ_M2_recover_beacon` | `PARTIALLY_IMPLEMENTED` | No distinct hero model, no M1 cockpit beat, no Maren hand-off. |
| OBJ-M1-04 | **Multitool** | Recover from seat pocket; pry/cut/screw; inspection tutorial | `PROP_Multitool_A.fbx`, `MultitoolView.prefab`, `MultitoolService`, pickup at wreck, three M1 tool targets | `PARTIALLY_IMPLEMENTED` | The tool has a real model and interaction; the pickup token is primitive, and no final first-person animation set exists. |
| OBJ-M1-05 | **Emergency flare** | Sub-objective; light and position marking | Item definition `emergency_flare`; primitive pickup; flare use kind | `PARTIALLY_IMPLEMENTED` | Primitive token; no final flare model, burn VFX or light balance pass. |
| OBJ-M1-06 | **Space blanket** | Ending beat; warmth/exposure | Item definition `space_blanket`; no world pickup found | `PARTIALLY_IMPLEMENTED` | Data + use effect only; no cloth model or carried visual. |
| OBJ-M1-07 | **Bandage / antiseptic / painkillers** | Treat laceration and ribs; pain management | Item definitions; wound/injury system; starting kit and loot | `PARTIALLY_IMPLEMENTED` | Functional treatment data; no authored application animation or final medical props. |
| OBJ-M1-08 | **Aircraft safety card** | Optional inspection tutorial | Item definition `safety_card`; primitive pickup in the wreck | `PARTIALLY_IMPLEMENTED` | Text + cube token only; no readable card art. |
| OBJ-M1-09 | **Water bottle / matches tin / two batteries** | Survival resources named in M1 | `water`, `battery` definitions; matches tin absent | `PARTIALLY_IMPLEMENTED` | Water and batteries exist as items; the matches tin and bottle hero props do not. |
| OBJ-M1-10 | **Dune fishing hut** | Canonical first rest point; shelter choice | Hut geometry in the Act I set; shelter/rest system | `PARTIALLY_IMPLEMENTED` | Functional shelter; primitive architecture and no final interior dressing. |
| OBJ-M1-11 | **Tower light** | First mystery; one blink on Cormorant Tower | Emissive tower light in `D20WorldVisuals` / C01/C02 shots | `PARTIALLY_IMPLEMENTED` | The light reads in the built cut; the tower is a proxy and the three-second held beat is not a performed shot. |
| OBJ-M1-12 | **Radio fragment (Noor's voice)** | 2.1-second unidentified voice in the static | None | `BLOCKED` | No Noor voice recording and no radio-fragment playback. |

---

## 3. M2 objects

| ID | Canonical object | Canonical use | Implementation | Status | Gap |
|---|---|---|---|---|---|
| OBJ-M2-01 | **Tidewatch** | Maren's rugged field terminal; map, scan, decode, evidence | Item definition `tidewatch`; primitive pickup; `Tidewatch` UI / map / scan hooks; mission objective | `PARTIALLY_IMPLEMENTED` | No hero model, no screen art, no final diegetic device animation. It is functional as a UI item. |
| OBJ-M2-02 | **Maren's flight log** | Two diversion requests; unlisted cargo pod | Item definition `flight_log`; primitive pickup; M2 objective | `PARTIALLY_IMPLEMENTED` | Text + cube token; no readable log pages. |
| OBJ-M2-03 | **Cargo pod** | Harrow Salvage markings; unlisted manifest | Primitive pod + `MissionEventInteractable` (`wreck:cargo`) | `PARTIALLY_IMPLEMENTED` | Functional interaction; no modelled latches, markings, interior or manifest prop. |
| OBJ-M2-04 | **Sealed packet / Noor's letter** | Emotional core; addressed in Noor's handwriting | Not found as an item or interaction | `NOT_IMPLEMENTED` | The pod text mentions a survey case, not the canonical letter. |
| OBJ-M2-05 | **Cockpit recorder** | Maren's last two minutes | Primitive recorder + `MissionEventInteractable` (`wreck:recorder`) | `PARTIALLY_IMPLEMENTED` | Interaction exists; no audio recording or performed playback. |
| OBJ-M2-06 | **Aircraft first-aid kit** | Optional recovery; M5 delivery to Miri | Item definition `first_aid_kit`; primitive pickup; M5 NPC requirement | `PARTIALLY_IMPLEMENTED` | Functional token; no hero case or contents. |
| OBJ-M2-07 | **Maren's body** | Quiet discovery beat | None | `NOT_IMPLEMENTED` | No body, no discovery staging. |
| OBJ-M2-08 | **Wreck / tail section / surf line** | Navigation and salvage set | Primitive fuselage, wing, tail, debris; terrain and ocean | `PARTIALLY_IMPLEMENTED` | Layout is functional; no final wreck art, water interaction or set dressing pass. |

---

## 4. Campaign-spine objects

| ID | Canonical object | Canonical role | Implementation | Status | Gap |
|---|---|---|---|---|---|
| OBJ-SP-01 | **Relay Chain Component A — Power Regulator** | Installed M9, Silverfall Dam | None | `NOT_IMPLEMENTED` | No model, carry system or installation. |
| OBJ-SP-02 | **Relay Chain Component B — Final-Amplifier Tetrode** | Carried by Isha; installed M26 | None | `NOT_IMPLEMENTED` | No model, custody state or installation. |
| OBJ-SP-03 | **Relay Chain Component C — Coupling Assembly** | Carried by Nuwan; installed M26 | None | `NOT_IMPLEMENTED` | No model, custody state or installation. |
| OBJ-SP-04 | **Relay Chain Component D — Mast Coupling Assembly** | Carried by Rowan; installed M27 | None | `NOT_IMPLEMENTED` | No model, damage state or installation. |
| OBJ-SP-05 | **Operator Key** | Ostrander's unique physical key; Open Mode | None | `NOT_IMPLEMENTED` | No model or key-gate interaction. |
| OBJ-SP-06 | **Ledger (three partitions)** | Meridian records system; evidence spine | Data/text references only | `NOT_IMPLEMENTED` | No readable Ledger object or partition UI. |
| OBJ-SP-07 | **Cargo manifest (original / scan / bonded copy)** | Partial vs Full Evidence | None | `NOT_IMPLEMENTED` | No manifest object or evidence grading. |
| OBJ-SP-08 | **Flight records** | Maren's route confirmed | None | `NOT_IMPLEMENTED` | No record object. |
| OBJ-SP-09 | **Patient transfer order / route order** | Noor at Lumen; Warden cover-up | None | `NOT_IMPLEMENTED` | No document object. |
| OBJ-SP-10 | **Gallery Page** | Choir alliance | None | `NOT_IMPLEMENTED` | No page object or alliance gate. |
| OBJ-SP-11 | **Retune Model** | Forecast / ending eligibility | None | `NOT_IMPLEMENTED` | No model or forecast UI. |
| OBJ-SP-12 | **Rusk's instrument** | Optional corroboration | None | `NOT_IMPLEMENTED` | No instrument object. |
| OBJ-SP-13 | **Faraday pouch** | Protects Tidewatch in Hard Pulse | None | `NOT_IMPLEMENTED` | No pouch item or pulse protection. |
| OBJ-SP-14 | **Field Cutter** | M7 Hum Zones, mast access, brush | None | `NOT_IMPLEMENTED` | No cutter item or traversal gate. |
| OBJ-SP-15 | **Lantern / tuning fork / coupling harness** | Hollows light, resonance puzzles, component carry | None | `NOT_IMPLEMENTED` | No models or functions. |

---

## 5. Tools and consumables that do exist

The Phase 6 content catalogue defines 32 items, including the M1/M2 set and the
survival/crafting loop. Their functional existence is real; their presentation is
not final.

| Group | Item IDs present | Status | Note |
|---|---|---|---|
| Tools / quest | `multitool`, `tidewatch`, `safety_card`, `tide_keeper_rubbing`, `camp_map`, `flight_log`, `beacon`, `first_aid_kit` | `PARTIALLY_IMPLEMENTED` | Data + interactions; mostly primitive tokens. |
| Medical | `bandage`, `antiseptic`, `painkillers`, `splint`, `antibiotics` | `PARTIALLY_IMPLEMENTED` | Treatment effects work; animations and hero props absent. |
| Survival | `space_blanket`, `emergency_flare`, `water`, `untreated_water`, `water_filter`, `torch` | `PARTIALLY_IMPLEMENTED` | Data and use effects; authored models/VFX incomplete. |
| Food / resource | `shellfish`, `edible_roots`, `fruit`, `ration`, `cloth`, `timber`, `charcoal`, `sand`, `cordage`, `scrap`, `container`, `battery`, `splice_kit` | `PARTIALLY_IMPLEMENTED` | Gathering/crafting loop exists; item visuals are primitive tokens. |

No item is recorded as `VERIFIED_COMPLETE` because none has a final hero model,
animation and built-player presentation review.

---

## 6. Production-bible prop tiers

§G.5 sets hero props at 8,000–20,000 triangles and standard props at 2,000–8,000.
D21 did not measure the current primitive tokens against those budgets because they
are not hero meshes. The only story prop with a real authored mesh is the multitool
(`PROP_Multitool_A`); its triangle count was not re-audited in D21 and is therefore
not claimed to meet the hero budget.

---

## 7. Coverage summary

| Category | Canonical objects registered | Functional in build | Data/text only | Absent / blocked |
|---|---:|---:|---:|---:|
| M1 opening objects | 12 | 9 | 0 | 3 |
| M2 objects | 8 | 6 | 0 | 2 |
| Campaign spine | 15 | 0 | 0 | 15 |
| Total key objects | 35 | 15 | 0 | 20 |

Every counted object is listed in §2–§4, so the columns sum to the registered total.
The table records existence, not quality: a functional primitive token is still not a
finished prop. The campaign spine is entirely absent: four
Relay Chain components, the Operator Key, the Ledger and every evidence document are
unbuilt. That is the largest object gap in the project and it is not hidden by the
working M1/M2 token set.

---

## 8. Determination

**PARTIALLY IMPLEMENTED.** The opening's functional item loop is real: the player can
pick up, carry and use the M1/M2 artefacts, read mission events and deliver the
first-aid kit. The objects are primitive tokens, not final props, and the entire
campaign-spine object set is absent. No object is claimed as complete or AAA.
