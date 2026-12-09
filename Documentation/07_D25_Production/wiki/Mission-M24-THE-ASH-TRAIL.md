# M24 — THE ASH TRAIL

> **Act IV — Who Controls the Signal** · Canonical mission

## Purpose

Recover the final component and hand C to someone else. Make the chain depend on other hands for the first time, which is the lived form of Noor's Rule.

## Summary

D sits in a sealed survey cache at the Ash Trail hut: a mast coupling assembly, the part that ties the Tower to the seven masts. Rowan climbs the exposed ridge, opens the cache, and carries D down to the trailhead. There Nuwan waits with porters to take C onward to the Tower. The handoff is short and awkward. Rowan keeps D because it is the part she understands; C goes with Nuwan because the plan requires two carriers moving on two routes.

### Opening image

> The ridge at first light, wind bending the scrub, the survey hut a dark square on the spine.

### Closing image

> Nuwan's line disappears down the far slope with C. Rowan stands at the trailhead with D in a sling. The chain is nearly complete.

## Objectives

- Primary: Climb the Ash Trail.
- Primary: Open the survey cache.
- Primary: Recover Component D.
- Primary: Hand C to Nuwan.
- Sub-objective: Avoid the observation post.
- Sub-objective: Secure D for the descent.
- Optional: Read the survey log.
- Optional: Mark the safe route for the porters.
- Optional: Disable the Ridge Mast.

## Locations

Ash Trail, observation post, survey hut, trailhead, ridge descent.

## Characters

Rowan; Nuwan; three porters; two Warden observers.

## Items

Component D; coupling harness; survey log; route markers; C (handed over).

## Puzzles and systems

The cache lock is a physical combination with a worn tell. The descent with D requires the player to manage balance; sprinting causes a stumble and a damage roll.

## Threats

Two observers with a spotting scope and a radio. They can be avoided entirely; a fight brings a patrol within four minutes.

## Choices

Carry D personally or rest and carry it in stages. Hand C over cleanly or make Nuwan repeat the route back to you before he goes. Mark the safe route (slower, safer for porters) or push on.

## State changes

```text
ComponentD_Recovered = true. C_Custody = Nuwan. PorterRouteMarked = true | false. d += 1 if the Ridge Mast is disabled. WardenAlert +15 if the observers report.
```

## Gameplay beats

- Ascent: switchbacks, wind gusts, loose rock.
- Observation post: a Warden position with a clear view; stealth or timing.
- Survey hut: a locked cache, a survey log, a broken stove.
- D recovery: unbolt the coupling, lift with a two-person harness.
- Descent: weight shifts the centre of mass; the player must move deliberately.
- Handoff: Nuwan takes C; the player keeps D.

## Cinematic beats

- The cache opening on a coupling wrapped in oiled cloth.
- The handoff: two pairs of hands on the same shock frame, then one pair.
- Nuwan's line going over the ridge and out of sight.

## Continuity that must not break

D is the Mast Coupling Assembly and is installed at the mast head in M27. C travels with Nuwan and arrives at the Tower before M26. D is not installed until M27. The survey log states the coupling's function.

## Production status in D25

Authored in the campaign data and part of the 31/31 chain (M1–M30 + D12) that `-verifyD23` drives to completion. Not individually play-tested with a human in D25; mission variety is delivered through stations, items, events and dialogue rather than bespoke level geometry per mission.

Full mission record: [D24 Mission and Campaign Report](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md).

---

Previous: [M23 — The Withdrawal](Mission-M23-THE-WITHDRAWAL)
 · Next: [M25 — The Ridge Line](Mission-M25-THE-RIDGE-LINE)
