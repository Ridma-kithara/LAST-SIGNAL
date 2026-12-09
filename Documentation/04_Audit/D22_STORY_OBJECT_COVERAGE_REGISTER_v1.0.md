# D22 — Story Object Coverage Register (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Authority:** Story Bible v1.5 §H.1–§H.5, §J.2 (frame), §K.1; Production Bible §G.5  
**Change from D21:** none of the 35 key objects gained a final hero asset. D22 adds the
canonical ending presentation, which depends on the frame console and PSN
acknowledgement as data, not on new props.  
**Determination:** **15 OF 35 KEY OBJECTS ARE FUNCTIONAL BUT PRIMITIVE; 20 ARE ABSENT.
NO OBJECT IS VERIFIED COMPLETE. THE ENTIRE CAMPAIGN-SPINE SET REMAINS UNBUILT.**

---

## 1. Status vocabulary

| Status | Meaning |
|---|---|
| `VERIFIED_COMPLETE` | Final hero mesh at §G.5 budget, animation/VFX, readable content and built-player review all present. |
| `PARTIALLY_IMPLEMENTED` | A functional token, item definition or interaction exists; presentation is primitive or incomplete. |
| `NOT_IMPLEMENTED` | No asset or interaction. |
| `BLOCKED` | Requires an external asset or an unimplemented mission/set. |

---

## 2. M1 opening objects (12)

| ID | Object | Canon use | Implementation | Status |
|---|---|---|---|---|
| OBJ-M1-01 | Cockpit / seat harness | Escape puzzle; release harness and surface | No cockpit; rotated-cube wreck | `NOT_IMPLEMENTED` |
| OBJ-M1-02 | Jammed cockpit door + flotation seat | Wedge, pull, no fail state | None | `NOT_IMPLEMENTED` |
| OBJ-M1-03 | Emergency beacon | Maren returns for it; salvaged in M2 | `beacon` item; primitive pickup; M2 objective | `PARTIALLY_IMPLEMENTED` |
| OBJ-M1-04 | Multitool | Recover, pry/cut/screw; inspection tutorial | `PROP_Multitool_A`, view prefab, service, three M1 targets | `PARTIALLY_IMPLEMENTED` |
| OBJ-M1-05 | Emergency flare | Light and position marking | `emergency_flare` item; primitive token; flare use kind | `PARTIALLY_IMPLEMENTED` |
| OBJ-M1-06 | Space blanket | Ending beat; warmth | `space_blanket` item; use effect only | `PARTIALLY_IMPLEMENTED` |
| OBJ-M1-07 | Bandage / antiseptic / painkillers | Treat laceration and ribs | Item definitions + injury system | `PARTIALLY_IMPLEMENTED` |
| OBJ-M1-08 | Aircraft safety card | Optional tutorial | `safety_card` item; cube token | `PARTIALLY_IMPLEMENTED` |
| OBJ-M1-09 | Water bottle / matches tin / batteries | Survival resources | `water`, `battery`; matches tin absent | `PARTIALLY_IMPLEMENTED` |
| OBJ-M1-10 | Dune fishing hut | First rest point | Functional shelter geometry | `PARTIALLY_IMPLEMENTED` |
| OBJ-M1-11 | Tower light | First mystery; one blink | Emissive light in D20 visuals and C01/C02 | `PARTIALLY_IMPLEMENTED` |
| OBJ-M1-12 | Radio fragment (Noor's voice) | 2.1-second unidentified voice | None | `BLOCKED` |

---

## 3. M2 objects (8)

| ID | Object | Canon use | Implementation | Status |
|---|---|---|---|---|
| OBJ-M2-01 | Tidewatch | Field terminal: map, scan, decode | `tidewatch` item; UI/map/scan hooks; M2 objective | `PARTIALLY_IMPLEMENTED` |
| OBJ-M2-02 | Maren's flight log | Diversion requests; cargo pod | `flight_log` item; text token | `PARTIALLY_IMPLEMENTED` |
| OBJ-M2-03 | Cargo pod | Harrow markings; unlisted manifest | Primitive pod + interaction | `PARTIALLY_IMPLEMENTED` |
| OBJ-M2-04 | Sealed packet / Noor's letter | Emotional core; handwriting | None | `NOT_IMPLEMENTED` |
| OBJ-M2-05 | Cockpit recorder | Maren's last two minutes | Primitive recorder + interaction | `PARTIALLY_IMPLEMENTED` |
| OBJ-M2-06 | Aircraft first-aid kit | M5 delivery to Miri | `first_aid_kit` item + pickup + NPC requirement | `PARTIALLY_IMPLEMENTED` |
| OBJ-M2-07 | Maren's body | Quiet discovery beat | None | `NOT_IMPLEMENTED` |
| OBJ-M2-08 | Wreck / tail / surf line | Navigation and salvage set | Primitive fuselage, wing, tail, debris | `PARTIALLY_IMPLEMENTED` |

---

## 4. Campaign-spine objects (15)

| ID | Object | Canon role | Status |
|---|---|---|---|
| OBJ-SP-01 | Relay Component A — Power Regulator | Install M9 | `NOT_IMPLEMENTED` |
| OBJ-SP-02 | Relay Component B — Final-Amplifier Tetrode | Isha custody; install M26 | `NOT_IMPLEMENTED` |
| OBJ-SP-03 | Relay Component C — Coupling Assembly | Nuwan custody; install M26 | `NOT_IMPLEMENTED` |
| OBJ-SP-04 | Relay Component D — Mast Coupling | Rowan carry; install M27 | `NOT_IMPLEMENTED` |
| OBJ-SP-05 | Operator Key | Ostrander's unique key; Open Mode | `NOT_IMPLEMENTED` |
| OBJ-SP-06 | Ledger (three partitions) | Meridian records; evidence spine | `NOT_IMPLEMENTED` |
| OBJ-SP-07 | Cargo manifest (original/scan/bonded) | Partial vs Full Evidence | `NOT_IMPLEMENTED` |
| OBJ-SP-08 | Flight records | Maren's route confirmed | `NOT_IMPLEMENTED` |
| OBJ-SP-09 | Patient transfer / route order | Noor at Lumen; cover-up | `NOT_IMPLEMENTED` |
| OBJ-SP-10 | Gallery Page | Choir alliance | `NOT_IMPLEMENTED` |
| OBJ-SP-11 | Retune Model | Forecast and ending eligibility | `NOT_IMPLEMENTED` |
| OBJ-SP-12 | Rusk's instrument | Optional corroboration | `NOT_IMPLEMENTED` |
| OBJ-SP-13 | Faraday pouch | Protects Tidewatch in Hard Pulse | `NOT_IMPLEMENTED` |
| OBJ-SP-14 | Field Cutter | M7 Hum Zones; mast access | `NOT_IMPLEMENTED` |
| OBJ-SP-15 | Lantern / tuning fork / coupling harness | Hollows light, resonance, carry | `NOT_IMPLEMENTED` |

---

## 5. The frame console and ending objects

| Element | Canon | D22 implementation | Status |
|---|---|---|---|
| Frame console | M30 Part C: choose Plain/Disclosure/Handover, commit | `FrameConsole` UI writes `frame.kind`, `masts.disabled`, `frame.demand`, `frame.tier`, `frame.committed`; no physical console prop, no M30 burst scene | `PARTIALLY_IMPLEMENTED` |
| PSN acknowledgement | Each ending's beat 2 | Text only in the C11–C14 subtitle; no screen prop or transmission VFX | `PARTIALLY_IMPLEMENTED` |
| PSN receipt code | C11 beat 2 | Subtitle line | `PARTIALLY_IMPLEMENTED` |
| Evidence sealed / oversight block | C12/C14 beat 1 | Subtitle line; evidence state is data | `PARTIALLY_IMPLEMENTED` |
| Counterweight / Throat | C13 beat 1 | Subtitle line; no Counterweight asset or closing-Throat VFX | `NOT_IMPLEMENTED` |
| Title card | All endings beat 5 | In-engine title card on the final shot | `PARTIALLY_IMPLEMENTED` |
| Credits | All endings, after title | Automatic credit roll on the end screen | `PARTIALLY_IMPLEMENTED` |

The ending titles and structure are real and verified; the physical objects the text
describes are not modelled. The sequence does not fake them with an unrelated prop.

---

## 6. Items that exist

The Phase 6 catalogue defines 32 items (tools, medical, survival, food/resources).
They are functional but primitive. No item has a final hero model and animation, so
none is `VERIFIED_COMPLETE`. `PROP_Multitool_A` is the only story prop with a real
authored mesh; its triangle count was not re-audited and is not claimed to meet §G.5.

---

## 7. Coverage summary

| Category | Registered | Functional/partial | Data or text only | Absent/blocked |
|---|---:|---:|---:|---:|
| M1 opening objects | 12 | 11 | 0 | 1 |
| M2 objects | 8 | 6 | 0 | 2 |
| Campaign spine | 15 | 0 | 0 | 15 |
| **Total key objects** | **35** | **17** | **0** | **18** |

The count differs from D21 by two because the frame console and ending title/credits
are now functional presentation objects. They are not physical props and are not
claimed as finished models.

---

## 8. Determination

**PARTIALLY IMPLEMENTED.** The M1/M2 interaction loop works with primitive tokens. The
frame console writes real canonical state. The ending sequences use real titles and
text. But no object is a final prop, and the 15 campaign-spine objects are entirely
absent. This is recorded as an open gap, not hidden behind the working token set.
