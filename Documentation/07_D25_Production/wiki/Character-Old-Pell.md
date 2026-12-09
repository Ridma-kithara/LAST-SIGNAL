# Old Pell

> Optional mapmaker

| | |
|---|---|
| **Canon status** | living — optional, appears in world at M8 |
| **Age** | 68 |
| **Height** | 1.622 m |
| **D24 asset** | `CHR_Pell` (prefab in `Resources/D24/Characters`) |
| **Built-player check** | PASS `-verifyD24` |

## Biography

Pell was a Meridian cartographer. He mapped the Hollows, the service tunnels and the ridge lines in the 1980s. When Meridian left, he stayed because he had drawn every path on the island and did not want to live anywhere he could not find his way.

He lives in a converted survey hut on the Greenroof rim. He trades maps for tea, batteries and news. He is the only person who knows all of the old routes, including the ones the Warden Corps has forgotten.

## Psychology

Pell is wry, indirect and lonely. He tells stories in circles because he has not had a new listener in years. He is not a hermit by temperament; he is a hermit by circumstance. He tests people by seeing whether they can tolerate a long answer.

## Motivation

Immediate: company and supplies. Deep: pass on the maps before he dies. Final: see the island used by people who know its names.

## Arc

Optional. If found early, he provides shortcuts, caches and Tide Keeper lore. If found late, he provides the Gallery route and the Counterweight's history. He never becomes a combat ally.

## Behaviour in play

- Offers tea immediately.
- Draws while talking.
- Answers a question with a story that seems irrelevant until the last sentence.
- Refuses to be hurried.
- Gives Rowan a map and refuses payment.

<details>
<summary><strong>Spoiler — the secret</strong></summary>

Pell knows the Counterweight's location and purpose. He drew the Gallery in 1986. He has never told the Choir because he is afraid of what they would do with the knowledge. He will tell Rowan if she earns his trust.

</details>

## Voice

Wry, slow, digressive. A cartographer's precision underneath the rambling.

Sample: "You want the quick way to Silverfall. There is one. It goes through a bog I mapped in 1984 and a Warden post I mapped in 2019. The bog is more reliable."

## How this character exists in D25

Rebuilt in Blender 4.5.17 LTS as `CHR_Pell` and imported into Unity 6000.6.7f1 with an Animator, a runtime controller, a `LODGroup` with three skinned LOD meshes, eleven URP PBR materials and four facial shape keys (Blink, JawOpen, Smile, BrowRaise). Verified in the built player by `-verifyD24` (13/13 cast prefabs).

**Honest limit.** The D24 cast shares one P01 head and body topology. Identity comes from per-character face proportion profiles, garment builds, hair construction, colour and silhouette — not from unique sculpts, scanned likeness or licensed likeness rights. No voice performance or lip-sync take exists; dialogue is subtitle-led.

Source: `Assets_Custom/Blender/D24/Characters/Pell.blend` · export: `Assets_Custom/Exports/D24/Characters/Pell.fbx` · render: `Documentation/04_Audit/Evidence/D24/Characters/CHR_Pell_three_quarter.png`

---

See also: [Canonical cast](Canonical-Cast) · [Character production status](Character-Production-Status)
