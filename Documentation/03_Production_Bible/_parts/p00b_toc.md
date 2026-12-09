# LAST SIGNAL — PART 2

## TABLE OF CONTENTS

| Section | Title | Primary reader | Page-weight |
|---|---|---|---|
| §A | Production Overview | Producer, all leads | Medium |
| §B | Game Design | Design lead, gameplay engineers | Heavy |
| §C | Player Character | Gameplay engineer, animator | Heavy |
| §D | Enemy and AI | Gameplay engineer, level designer | Heavy |
| §E | Mission Implementation Matrix M1–M30 | Design, engineering, QA | Very heavy |
| §F | Environment Production | Environment artist, level designer | Heavy |
| §G | Asset Bible | Art, technical art, audio | Heavy |
| §H | Official GAMORA Asset Integration | Technical art, design | Medium |
| §I | UI and UX | UI designer, engineer | Heavy |
| §J | Audio | Audio lead, engineer | Medium |
| §K | Cinematics | Narrative lead, animator | Medium |
| §L | Unity 6 URP Architecture | Engineering | Very heavy |
| §M | Blender Pipeline | Art, technical art | Heavy |
| §N | Performance | Technical art, engineering | Medium |
| §O | Testing | QA lead, all | Heavy |
| §P | Build and Release | Producer, engineering | Medium |
| §Q | Production Schedule | Producer | Medium |
| §R | Competition Vertical Slice | Producer, creative director | Medium |
| §S | Implementation Registers | All | Heavy |
| App. A | Priority definitions | All | Light |
| App. B | Naming conventions | All | Light |
| App. C | ScriptableObject schemas | Engineering | Medium |
| App. D | Save schema | Engineering | Medium |
| App. E | Input map | Engineering, UI | Medium |
| App. F | Performance budget tables | Technical art | Medium |
| App. G | Risk register | Producer | Medium |
| App. H | Glossary | All | Light |

---

## Section dependency map

Part 2 is not a linear read. The dependencies below show which sections must be stable before others can be finished. An arrow means "informs".

```
§A Production overview
 ├─► §Q Schedule
 ├─► §R Vertical slice
 └─► §S Registers

§B Game design
 ├─► §C Player
 ├─► §D AI
 ├─► §E Missions
 ├─► §I UI
 └─► §O Testing

§E Missions
 ├─► §F Environment
 ├─► §G Assets
 ├─► §H Official assets
 ├─► §K Cinematics
 └─► §S Registers

§L Architecture
 ├─► §M Blender pipeline
 ├─► §N Performance
 ├─► §O Testing
 └─► §P Build
```

**Rule.** No section may be marked complete while a section it depends on is still changing in a way that alters its inputs. The registers in §S are the only place where this rule is enforced mechanically.

---

## How the sections were sized

Part 2 is larger than Part 1 because it carries the mission matrix and the implementation registers, both of which are per-item rather than per-topic. The page-weight column is a planning estimate, not a page count: Light means a section a reader can hold in their head, Heavy means a section that is consulted rather than read.

---

*End of table of contents*
