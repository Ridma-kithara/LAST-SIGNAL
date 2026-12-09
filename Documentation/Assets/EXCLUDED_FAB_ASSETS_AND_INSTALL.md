# Excluded Fab assets — licence and lawful installation

Two GAMORA-mandated assets are **not** included in the public repository or its history.
Both are free at the Fab Personal tier, but the Fab Standard License (Personal) does not
permit redistribution of the asset files on a standalone basis.

| Asset | Publisher | Fab listing | Licence |
|---|---|---|---|
| Wooden Crate Low-poly PBR | Max3d | https://www.fab.com/listings/22727fd0-7c3d-4a4b-9925-60fab76f7abb | Fab Standard License (Personal) |
| Power Cable | Quixel Megascans | https://www.fab.com/listings/629d72bb-c265-44ee-be42-9b943465eaa7 | Fab Standard License (Personal) |

No purchase occurred and no paid tier is required. Do not redistribute these files.

## Installation for rebuilding from source

1. Sign in to Fab with an Epic Games account and add both free assets to your library.
2. Download the FBX packages from Fab.
3. Import them into Unity at the paths the project expects:
   - `UnityProject/Assets/ThirdParty/GAMORA_Official/Wooden_Crate/`
   - `UnityProject/Assets/ThirdParty/GAMORA_Official/Power_Cable/`
4. Keep the filenames supplied by the project where possible. The project-owned wrapper
   prefabs (`Assets/_Project/Prefabs/Official/PRP_Crate_Wooden_A.prefab`,
   `PRP_Cable_Power_A.prefab`) and the scene instances remain in the repository, so
   replacing the source meshes/textures restores the props.
5. Do **not** commit the downloaded files to a public fork. Keep them local, or use a
   private branch you do not publish.

The shipped D25 game packages already contain these props as part of the finished
product, which the licence permits; only the editable source files are excluded.

## Military Radio (GOV-09)

The official DTry Military Radio was never purchased and is not present. The in-world
radio is an original in-house prop and the Poly Haven Vintage Radio Transceiver is a
CC0 prototyping stand-in. GOV-09 therefore remains **BLOCKED**, not satisfied.
