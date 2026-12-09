# Lucan Strand

> Warden commander

| | |
|---|---|
| **Canon status** | living |
| **Age** | 47 |
| **Height** | 1.879 m |
| **D24 asset** | `CHR_Strand` (prefab in `Resources/D24/Characters`) |
| **Built-player check** | PASS `-verifyD24` |

## Biography

Lucan Strand spent eighteen years in naval security before he took a private contract on Vessa. He was good at logistics, bad at politics, and grateful for a job that asked him to keep a perimeter and not to think about why. He has commanded the Warden Corps for nine years.

He knows the official story: the station is a decommissioned research site, the masts are hazardous, the salvage operators are trespassers, and the islanders are squatters. He has believed it for most of that time. He has also kept a private list of wrecks that do not match the official story. He has never shown it to anyone.

## Psychology

Strand is not cruel. He is procedural. He believes that order is the only thing between people and chaos, and that his own judgment is less important than the chain of command. This makes him capable of ordering a man to fire on a trespasser and then filing the paperwork correctly.

His flaw is obedience. He has outsourced his conscience to Ostrander. The game asks whether he can take it back.

## Motivation

Immediate: contain the intruder and protect the Array. Deep: keep his people alive and his command legitimate. Final: decide whether the chain of command still deserves his loyalty.

## Behaviour in play

- Speaks in clipped sentences under stress.
- Uses radio procedure even in conversation: "Copy," "Stand by," "Say again."
- Never threatens; states consequences.
- Hesitates before giving a lethal order, then gives it.
- In the Open Mode ending, he salutes Ostrander, not Rowan.

<details>
<summary><strong>Spoiler — the secret</strong></summary>

Strand has been quietly investigating the wrecks for two years. He has a notebook with dates, vessel names and quiet-window overlaps. He has not acted because he cannot prove it and because acting would destroy the only structure he has. Vask knows about the notebook and has been feeding it information.

</details>

## Voice

Formal, low, slightly hoarse. No contractions when he is angry. He calls Rowan "the intruder" until M29, then her name.

Sample: "You are trespassing on a restricted installation. Put the tool down and you will be detained, not shot. Those are the only two outcomes I am authorised to offer."

## How this character exists in D24

Rebuilt in Blender 4.5.17 LTS as `CHR_Strand` and imported into Unity 6000.6.7f1 with an Animator, a runtime controller, a `LODGroup` with three skinned LOD meshes, eleven URP PBR materials and four facial shape keys (Blink, JawOpen, Smile, BrowRaise). Verified in the built player by `-verifyD24` (13/13 cast prefabs).

**Honest limit.** The D24 cast shares one P01 head and body topology. Identity comes from per-character face proportion profiles, garment builds, hair construction, colour and silhouette — not from unique sculpts, scanned likeness or licensed likeness rights. No voice performance or lip-sync take exists; dialogue is subtitle-led.

Source: `Assets_Custom/Blender/D24/Characters/Strand.blend` · export: `Assets_Custom/Exports/D24/Characters/Strand.fbx` · render: `Documentation/04_Audit/Evidence/D24/Characters/CHR_Strand_three_quarter.png`

---

See also: [Canonical cast](Canonical-Cast) · [Character production status](Character-Production-Status)
