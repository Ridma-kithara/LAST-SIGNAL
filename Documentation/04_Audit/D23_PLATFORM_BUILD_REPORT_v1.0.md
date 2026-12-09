# D23 — Platform Build Report (v1.0)

**Record date:** 7 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Engine:** Unity `6000.6.7f1`, URP 17.6.0
**Build host:** macOS x86_64 (Intel i9-9980HK, 64 GB, Radeon Pro 5500M 8 GB)

---

## A. Result

| Platform | Architecture | Backend | Result | Size | Warnings | Runtime tested |
|---|---|---|---|---:|---:|---|
| macOS Intel | x86_64 | Mono2x | **SUCCESS** | 817,374,992 B | 1 | **Yes — 110/110** |
| macOS Apple Silicon | arm64 | IL2CPP | Not built | — | — | No host |
| Windows x64 | x86_64 | Mono2x | Not built | — | — | No host |

Build method: `LastSignal.EditorTools.D23Build.BuildMacIntel` in batchmode.

Output:
`/Users/ridma/Games/LAST_SIGNAL_BUILDS/D23/macOS/Intel/LAST_SIGNAL_D23_macOS_Intel.app`

Evidence:
`Documentation/04_Audit/Evidence/D23/D23_BUILD_macOS_Intel.json` and `.log`.

---

## B. Build content

The build includes the D23 imported assets and runtime campaign:

- 30-mission shipped catalogue (M1–M30) with 228 total objectives, of which 192 are
  the D23 middle campaign;
- 13 cast prefabs, 4 wildlife prefabs, 15 prop prefabs under `Resources/D23`;
- D23 animator controllers, URP materials and `PROV23_*` provenance records;
- `D23CampaignWorld`, stations, quiet-limit gauge and equipment view;
- the unchanged D22 ending resolver, library and C11–C14 presentations.

The raw staging FBX copies were removed from `Resources/D23`, leaving one prefab per
asset name and no duplicate `Resources.Load` path.

---

## C. Warnings

One warning, non-fatal:

- the Unity Intel macOS deprecation notice.

D23 code was cleaned of obsolete `FindObjectsSortMode` calls so the only
remaining build warning is the platform deprecation notice. No compiler errors
and no failed imports.

---

## D. Runtime verification

`-verifyD23` on the built Intel app:

- **110 passed, 0 failed**, exit code 0;
- full M1–M30 chain completes 30/30;
- 13 cast prefabs / 156 skinned LOD meshes / 13 controllers / 13 LODGroups;
- 4 wildlife prefabs rigged and LOD-switched, 51 animals placed;
- 15 props with LODGroups, quest props on M7 stations, solvent can on M9;
- Field Cutter equips on `GRIP_RightHand`;
- Quiet Limit gauge at M7 and after campaign;
- snapshot round-trip M7 complete / M8 active;
- M8 cast prefab rig/skin check;
- M30 writes `burst.completed` and starts canonical C11;
- an off-screen line-up render proves the cast, wildlife and props draw in the
  built player (`D23_ASSET_LINEUP.png`).

Screenshots and the line-up render require a graphics device; a headless
`-nographics` run still passes the functional checks but produces blank images.

Log: `Evidence/D23/D23_BUILT_VERIFY.log`.

---

## E. Untested platforms

Apple Silicon and Windows were not built or run in D23 because no host was
available. This is recorded as blocked, not passed. The D22 Apple Silicon and
Windows builds remain preserved; D23 does not claim they contain D23 assets.

---

## F. Reproduction

```
Unity -batchmode -quit -projectPath UnityProject \
  -executeMethod LastSignal.EditorTools.D23AssetPipeline.BuildAll

Unity -batchmode -quit -projectPath UnityProject \
  -executeMethod LastSignal.EditorTools.D23Build.BuildMacIntel

"LAST_SIGNAL_D23_macOS_Intel.app/Contents/MacOS/LAST SIGNAL" \
  -verifyD23 -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 \
  -logFile D23_BUILT_VERIFY.log
```

The asset pipeline is idempotent: existing FBX imports are reused, prefabs are
rebuilt, and the staging resource FBX is removed each run.
