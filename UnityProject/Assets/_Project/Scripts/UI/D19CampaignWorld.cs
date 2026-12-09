using System.Collections.Generic;
using LastSignal.Core;
using LastSignal.Interaction;
using LastSignal.Survival;
using LastSignal.World;
using UnityEngine;

namespace LastSignal.UI
{
    /// <summary>
    /// Builds the D19 Act I set pieces inside the existing Phase 6 southern
    /// slice: the shelter roof and carving, the footprint trail and camp
    /// approach, the Tideline water collector, clinic, kitchen and missing wall,
    /// and the ridge relay with its splice, antenna, decoder and Warden search.
    ///
    /// Everything is provisional runtime geometry built from primitives. It is
    /// real playable content wired to the shipped MissionService, but it is not
    /// hero art, final animation or a voice performance; the D19 report records
    /// that limitation explicitly.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D19CampaignWorld : MonoBehaviour
    {
        private static readonly Color Wood = new Color(0.36f, 0.27f, 0.18f);
        private static readonly Color WetWood = new Color(0.24f, 0.19f, 0.14f);
        private static readonly Color Tarp = new Color(0.31f, 0.42f, 0.33f);
        private static readonly Color Stone = new Color(0.45f, 0.44f, 0.41f);
        private static readonly Color Concrete = new Color(0.52f, 0.52f, 0.50f);
        private static readonly Color Rust = new Color(0.46f, 0.27f, 0.16f);
        private static readonly Color Metal = new Color(0.36f, 0.38f, 0.40f);
        private static readonly Color CanvasColor = new Color(0.62f, 0.57f, 0.45f);
        private static readonly Color Dark = new Color(0.12f, 0.13f, 0.14f);

        private readonly List<GameObject> built = new List<GameObject>();
        private WardenSearchController search;
        private D19RelaySearchWatcher watcher;

        private void Start()
        {
            BuildShelterSet();
            BuildTrailSet();
            BuildCampSet();
            BuildRelaySet();
            BuildObservers();
        }

        private void OnDestroy()
        {
            for (int i = 0; i < built.Count; i++)
                if (built[i] != null) Destroy(built[i]);
            built.Clear();
        }

        // ------------------------------------------------------------- shelter

        private void BuildShelterSet()
        {
            Transform root = Group("D19_M3_Shelter", new Vector3(-13f, 0f, -72f));

            // Fallen roof section beside the shelter door. The player repairs it
            // with canonical timber and cloth; the fixed state is a tied tarp.
            var repairRoot = InteractableRoot("D19_RoofRepair",
                new Vector3(-11.4f, Ground(-11.4f, -73.4f), -73.4f), 1.5f);
            repairRoot.transform.SetParent(root, true);

            GameObject broken = new GameObject("BrokenRoof");
            broken.transform.SetParent(repairRoot.transform, false);
            D19Visuals.Box(broken.transform, "PlankA", new Vector3(0f, 0.12f, 0f),
                new Vector3(2.2f, 0.12f, 0.36f), WetWood);
            D19Visuals.Box(broken.transform, "PlankB", new Vector3(0.25f, 0.05f, 0.3f),
                new Vector3(2.0f, 0.1f, 0.3f), Wood);
            D19Visuals.Box(broken.transform, "TornTarp", new Vector3(-0.3f, 0.18f, -0.25f),
                new Vector3(1.1f, 0.04f, 0.9f), Tarp);

            GameObject fixedState = new GameObject("RepairedRoof");
            fixedState.transform.SetParent(repairRoot.transform, false);
            D19Visuals.Box(fixedState.transform, "Beam", new Vector3(0f, 0.9f, 0f),
                new Vector3(2.4f, 0.14f, 0.18f), Wood);
            D19Visuals.Box(fixedState.transform, "Tarp", new Vector3(0f, 1.25f, 0f),
                new Vector3(2.5f, 0.05f, 1.8f), Tarp);
            D19Visuals.Cylinder(fixedState.transform, "PostA", new Vector3(-1.1f, 0.45f, 0f),
                new Vector3(0.12f, 0.9f, 0.12f), Wood);
            D19Visuals.Cylinder(fixedState.transform, "PostB", new Vector3(1.1f, 0.45f, 0f),
                new Vector3(0.12f, 0.9f, 0.12f), Wood);
            fixedState.SetActive(false);

            var repair = repairRoot.AddComponent<MissionRepairInteractable>();
            repair.ConfigureRepair("shelter roof", "Repair",
                "shelter:roof", "d19.shelter_roof_repaired", broken, fixedState);
            repair.Require("timber", 2);
            repair.Require("cloth", 1);
            repair.RequireMission("M3");

            // Tide Keeper carving in the lintel: wave and three lines.
            var carvingRoot = InteractableRoot("D19_Carving",
                new Vector3(-12.2f, Ground(-12.2f, -71.2f) + 1.55f, -71.2f), 0.9f);
            carvingRoot.transform.SetParent(root, true);
            D19Visuals.Box(carvingRoot.transform, "Slab", Vector3.zero,
                new Vector3(0.9f, 0.7f, 0.12f), Stone);
            D19Visuals.Box(carvingRoot.transform, "Wave", new Vector3(0f, 0.16f, 0.07f),
                new Vector3(0.5f, 0.06f, 0.02f), new Color(0.24f, 0.48f, 0.44f));
            for (int i = 0; i < 3; i++)
                D19Visuals.Box(carvingRoot.transform, "Line" + i,
                    new Vector3(-0.12f + i * 0.12f, 0.0f, 0.07f),
                    new Vector3(0.05f, 0.22f, 0.02f), new Color(0.24f, 0.48f, 0.44f));
            var carving = carvingRoot.AddComponent<MissionLoreObject>();
            carving.ConfigureLore("carving_dune_shelter", "Tide Keeper carving",
                "A wave and three short lines cut into the lintel. A route marker, older " +
                "than the camp. The same symbol is on the tidewatch casing.", "lore:carving");
            carving.RequireMission("M3");
        }

        // --------------------------------------------------------------- trail

        private void BuildTrailSet()
        {
            Transform root = Group("D19_M4_Trail", new Vector3(0f, 0f, -42f));

            // Boot prints climbing from the stream toward the camp approach.
            for (int i = 0; i < 9; i++)
            {
                float t = i / 8f;
                float x = Mathf.Lerp(0.4f, 4.2f, t);
                float z = Mathf.Lerp(-48f, -35f, t);
                var print = D19Visuals.Box(root, "Footprint" + i,
                    new Vector3(x, Ground(x, z) + 0.03f, z),
                    new Vector3(0.34f, 0.02f, 0.5f), new Color(0.17f, 0.15f, 0.13f));
                print.transform.rotation = Quaternion.Euler(0f, -18f + i * 3f, 0f);
            }

            Trigger(root, "D19_Footprints", new Vector3(3.2f, Ground(3.2f, -37f), -37f),
                5.5f, "footprints", "M4");
            Trigger(root, "D19_Footbridge", new Vector3(0f, 3.4f, -46f), 4f, "footbridge", "M4");
            Trigger(root, "D19_TidelineApproach",
                new Vector3(0f, Ground(0f, -52f), -52f), 5f, "tideline_approach", "M4");

            // Warden patrol on the coast road east of the trail. Avoiding its
            // sight cone completes the M4 patrol objective; being seen does not.
            var patrolRoot = Group("D19_M4_Patrol", new Vector3(14f, 0f, -66f));
            var agent = PatrolAgent(patrolRoot, "coast_patrol", new[]
            {
                new Vector3(13f, 0f, -68f),
                new Vector3(22f, 0f, -62f),
                new Vector3(18f, 0f, -54f),
                new Vector3(10f, 0f, -60f)
            });
            var monitor = patrolRoot.gameObject.AddComponent<D19PatrolPassMonitor>();
            monitor.Configure(agent, 26f, "warden_patrol_avoided");

            // Warden supply pouch dropped on the coast road (M4 optional).
            var pouchRoot = InteractableRoot("D19_SupplyPouch",
                new Vector3(18.5f, Ground(18.5f, -72.5f) + 0.05f, -72.5f), 0.8f);
            pouchRoot.transform.SetParent(root, true);
            D19Visuals.Box(pouchRoot.transform, "Pouch", new Vector3(0f, 0.1f, 0f),
                new Vector3(0.42f, 0.2f, 0.3f), new Color(0.28f, 0.31f, 0.24f));
            D19Visuals.Box(pouchRoot.transform, "Flap", new Vector3(0f, 0.21f, 0.06f),
                new Vector3(0.36f, 0.03f, 0.2f), new Color(0.20f, 0.22f, 0.18f));
            var ration = pouchRoot.AddComponent<ItemPickup>();
            ration.ConfigurePickup("ration", 1);
        }

        // ---------------------------------------------------------------- camp

        private void BuildCampSet()
        {
            Transform root = Group("D19_M5_Camp", new Vector3(0f, 0f, -60f));

            Trigger(root, "D19_TidelineEntry",
                new Vector3(0f, Ground(0f, -59f), -59f), 5.5f, "tideline_entry", "M5");

            // Water collector tower at the west edge of the camp.
            float cx = -6.2f, cz = -61.8f;
            var collectorRoot = InteractableRoot("D19_WaterCollector",
                new Vector3(cx, Ground(cx, cz), cz), 1.6f);
            collectorRoot.transform.SetParent(root, true);
            D19Visuals.Cylinder(collectorRoot.transform, "Tank", new Vector3(0f, 1.55f, 0f),
                new Vector3(0.85f, 1.5f, 0.85f), Rust);
            D19Visuals.Cylinder(collectorRoot.transform, "Stand", new Vector3(0f, 0.35f, 0f),
                new Vector3(0.55f, 0.7f, 0.55f), Metal);
            D19Visuals.Box(collectorRoot.transform, "Valve", new Vector3(0.75f, 1.0f, 0f),
                new Vector3(0.3f, 0.3f, 0.3f), new Color(0.55f, 0.18f, 0.12f));
            D19Visuals.Box(collectorRoot.transform, "FilterMesh", new Vector3(0f, 1.05f, 0.7f),
                new Vector3(0.35f, 0.5f, 0.08f), new Color(0.32f, 0.30f, 0.26f));

            GameObject collectorBroken = new GameObject("CollectorBroken");
            collectorBroken.transform.SetParent(collectorRoot.transform, false);
            D19Visuals.Box(collectorBroken.transform, "Leak", new Vector3(0.4f, 0.3f, 0f),
                new Vector3(0.9f, 0.06f, 0.6f), new Color(0.20f, 0.34f, 0.38f));

            GameObject collectorFixed = new GameObject("CollectorFixed");
            collectorFixed.transform.SetParent(collectorRoot.transform, false);
            D19Visuals.Box(collectorFixed.transform, "Seal", new Vector3(0.75f, 1.0f, 0f),
                new Vector3(0.34f, 0.34f, 0.34f), new Color(0.30f, 0.40f, 0.34f));
            D19Visuals.Cylinder(collectorFixed.transform, "Spout", new Vector3(0.4f, 0.9f, 0.4f),
                new Vector3(0.08f, 0.4f, 0.08f), Metal);
            collectorFixed.SetActive(false);

            var collectorRepair = collectorRoot.AddComponent<MissionRepairInteractable>();
            collectorRepair.ConfigureRepair("water collector", "Repair",
                "water_collector_repaired", "d19.collector_repaired",
                collectorBroken, collectorFixed);
            collectorRepair.Require("scrap", 2);
            collectorRepair.Require("container", 1);
            collectorRepair.RequireMission("M5");

            // Clinic: Miri accepts the aircraft first-aid kit.
            var miriRoot = InteractableRoot("D19_NPC_Miri",
                new Vector3(6.4f, Ground(6.4f, -61.4f), -61.4f), 1.2f);
            miriRoot.transform.SetParent(root, true);
            BuildPerson(miriRoot.transform, new Color(0.53f, 0.44f, 0.42f));
            var miri = miriRoot.AddComponent<MissionNpc>();
            miri.ConfigureNpc("miri", "Miri", "Talk");
            miri.RequireItem("first_aid_kit", false, "medicine_delivered", "m5_helped_miri");
            miri.RequireMission("M5");

            var ishaRoot = InteractableRoot("D19_NPC_Isha",
                new Vector3(3.1f, Ground(3.1f, -59.6f), -59.6f), 1.2f);
            ishaRoot.transform.SetParent(root, true);
            BuildPerson(ishaRoot.transform, new Color(0.29f, 0.36f, 0.31f));
            var isha = ishaRoot.AddComponent<MissionNpc>();
            isha.ConfigureNpc("isha", "Isha", "Talk");
            isha.RequireMission("M5");

            var nuwanRoot = InteractableRoot("D19_NPC_Nuwan",
                new Vector3(-2.8f, Ground(-2.8f, -62.6f), -62.6f), 1.2f);
            nuwanRoot.transform.SetParent(root, true);
            BuildPerson(nuwanRoot.transform, new Color(0.34f, 0.31f, 0.27f));
            var nuwan = nuwanRoot.AddComponent<MissionNpc>();
            nuwan.ConfigureNpc("nuwan", "Nuwan", "Talk");
            nuwan.RequireItem("", false, "nuwan_trust", "m5_nuwan_trust");
            nuwan.RequireMission("M5");

            var bramRoot = InteractableRoot("D19_NPC_Bram",
                new Vector3(1.6f, Ground(1.6f, -64.2f), -64.2f), 1.2f);
            bramRoot.transform.SetParent(root, true);
            BuildPerson(bramRoot.transform, new Color(0.40f, 0.37f, 0.30f));
            var bram = bramRoot.AddComponent<MissionNpc>();
            bram.ConfigureNpc("bram", "Bram", "Talk");
            bram.RequireMission("M5");

            // Missing wall: photographs of the disappeared, Noor fourth from left.
            var wallRoot = InteractableRoot("D19_MissingWall",
                new Vector3(-0.6f, Ground(-0.6f, -64.8f), -64.8f), 1.2f);
            wallRoot.transform.SetParent(root, true);
            D19Visuals.Box(wallRoot.transform, "Board", new Vector3(0f, 1.3f, 0f),
                new Vector3(2.4f, 1.5f, 0.08f), new Color(0.30f, 0.25f, 0.20f));
            for (int i = 0; i < 7; i++)
                D19Visuals.Box(wallRoot.transform, "Photo" + i,
                    new Vector3(-0.96f + i * 0.32f, 1.42f + (i % 2) * 0.18f, 0.06f),
                    new Vector3(0.22f, 0.27f, 0.02f),
                    i == 3 ? new Color(0.78f, 0.72f, 0.55f) : new Color(0.62f, 0.58f, 0.48f));
            var wall = wallRoot.AddComponent<MissionLoreObject>();
            wall.ConfigureLore("missing_wall", "Tideline missing wall",
                "Photographs, names and dates. Noor Hale is fourth from the left. The date " +
                "under her photograph is two years old.", "missing_wall");
            wall.RequireMission("M5");

            // Communal meal table.
            var tableRoot = InteractableRoot("D19_MealTable",
                new Vector3(-0.4f, Ground(-0.4f, -60.4f), -60.4f), 1.4f);
            tableRoot.transform.SetParent(root, true);
            D19Visuals.Box(tableRoot.transform, "Top", new Vector3(0f, 0.75f, 0f),
                new Vector3(2.0f, 0.1f, 0.9f), Wood);
            D19Visuals.Cylinder(tableRoot.transform, "LegA", new Vector3(-0.8f, 0.37f, -0.3f),
                new Vector3(0.1f, 0.75f, 0.1f), Wood);
            D19Visuals.Cylinder(tableRoot.transform, "LegB", new Vector3(0.8f, 0.37f, -0.3f),
                new Vector3(0.1f, 0.75f, 0.1f), Wood);
            D19Visuals.Cylinder(tableRoot.transform, "LegC", new Vector3(-0.8f, 0.37f, 0.3f),
                new Vector3(0.1f, 0.75f, 0.1f), Wood);
            D19Visuals.Cylinder(tableRoot.transform, "LegD", new Vector3(0.8f, 0.37f, 0.3f),
                new Vector3(0.1f, 0.75f, 0.1f), Wood);
            D19Visuals.Cylinder(tableRoot.transform, "Pot", new Vector3(0f, 0.9f, 0f),
                new Vector3(0.4f, 0.2f, 0.4f), Dark);
            for (int i = 0; i < 4; i++)
                D19Visuals.Cylinder(tableRoot.transform, "Bowl" + i,
                    new Vector3(-0.6f + i * 0.4f, 0.84f, 0.25f),
                    new Vector3(0.16f, 0.04f, 0.16f), CanvasColor);
            var meal = tableRoot.AddComponent<MissionEventInteractable>();
            meal.ConfigureEvent("communal_meal", "communal meal", "Join",
                "meal_tideline", "Communal meal",
                "Fish, roots and weak tea. The camp talks around the things it will not say.");
            meal.RequireMission("M5");

            // Splice kit on the workbench for the M6 relay repair.
            var spliceRoot = InteractableRoot("D19_SpliceKitPickup",
                new Vector3(-1.2f, Ground(-1.2f, -56.6f) + 0.05f, -56.6f), 0.8f);
            spliceRoot.transform.SetParent(root, true);
            D19Visuals.Box(spliceRoot.transform, "Case", new Vector3(0f, 0.08f, 0f),
                new Vector3(0.5f, 0.16f, 0.38f), new Color(0.22f, 0.26f, 0.30f));
            D19Visuals.Box(spliceRoot.transform, "Tape", new Vector3(0.12f, 0.17f, 0f),
                new Vector3(0.16f, 0.06f, 0.16f), new Color(0.72f, 0.62f, 0.24f));
            var splicePickup = spliceRoot.AddComponent<ItemPickup>();
            splicePickup.ConfigurePickup("splice_kit", 1);
        }

        // --------------------------------------------------------------- relay

        private void BuildRelaySet()
        {
            float rx = 22f, rz = -14f;
            Transform root = Group("D19_M6_Relay", new Vector3(rx, 0f, rz));

            Trigger(root, "D19_RelayRidge",
                new Vector3(rx - 1f, Ground(rx - 1f, rz - 4f), rz - 4f), 6f, "relay_ridge", "M6");

            // Relay hut.
            D19Visuals.Box(root, "Hut", new Vector3(0f, 1.4f, 0f),
                new Vector3(3.2f, 2.8f, 3.0f), Concrete, true);
            D19Visuals.Box(root, "HutDark", new Vector3(0f, 1.25f, 1.52f),
                new Vector3(0.9f, 1.8f, 0.06f), Dark);
            D19Visuals.Box(root, "Roof", new Vector3(0f, 2.9f, 0f),
                new Vector3(3.5f, 0.2f, 3.3f), Metal);

            // Bent antenna mast and boom.
            D19Visuals.Cylinder(root, "Mast", new Vector3(0f, 4.6f, -1.7f),
                new Vector3(0.18f, 2.8f, 0.18f), Metal, true);
            GameObject bentBoom = D19Visuals.Cylinder(root, "BentBoom",
                new Vector3(0.55f, 6.6f, -1.7f), new Vector3(0.1f, 1.6f, 0.1f), Metal);
            bentBoom.transform.rotation = Quaternion.Euler(0f, 0f, -38f);
            GameObject fixedBoom = D19Visuals.Cylinder(root, "FixedBoom",
                new Vector3(1.1f, 7.4f, -1.7f), new Vector3(0.1f, 1.7f, 0.1f), Metal);
            fixedBoom.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            fixedBoom.SetActive(false);

            // Cable splice at the hut wall.
            var spliceRoot = InteractableRoot("D19_CableSplice",
                new Vector3(rx + 1.75f, Ground(rx + 1.75f, rz + 0.2f) + 0.5f, rz + 0.2f), 1.2f);
            spliceRoot.transform.SetParent(root, true);
            GameObject cutCable = new GameObject("CutCable");
            cutCable.transform.SetParent(spliceRoot.transform, false);
            D19Visuals.Box(cutCable.transform, "CableA", new Vector3(-0.5f, 0f, 0f),
                new Vector3(0.8f, 0.08f, 0.08f), Dark);
            D19Visuals.Box(cutCable.transform, "CableB", new Vector3(0.5f, 0.05f, 0f),
                new Vector3(0.8f, 0.08f, 0.08f), Dark);
            GameObject splicedCable = new GameObject("SplicedCable");
            splicedCable.transform.SetParent(spliceRoot.transform, false);
            D19Visuals.Box(splicedCable.transform, "Join", Vector3.zero,
                new Vector3(1.8f, 0.09f, 0.09f), new Color(0.58f, 0.36f, 0.16f));
            D19Visuals.Box(splicedCable.transform, "Tape", new Vector3(0.25f, 0.02f, 0f),
                new Vector3(0.4f, 0.13f, 0.13f), new Color(0.72f, 0.62f, 0.24f));
            splicedCable.SetActive(false);

            var splice = spliceRoot.AddComponent<MissionRepairInteractable>();
            splice.ConfigureRepair("cable splice", "Splice",
                "cable_spliced", "d19.cable_spliced", cutCable, splicedCable);
            splice.Require("splice_kit", 1);
            splice.Require("scrap", 2);
            splice.RequireMission("M6");

            // Antenna alignment is only available after the splice is repaired.
            var antennaRoot = InteractableRoot("D19_AntennaAlign",
                new Vector3(rx, Ground(rx, rz - 1.7f) + 0.2f, rz - 1.7f), 1.5f);
            antennaRoot.transform.SetParent(root, true);
            D19Visuals.Box(antennaRoot.transform, "Clamp", new Vector3(0f, 0.4f, 0f),
                new Vector3(0.4f, 0.3f, 0.4f), Metal);
            D19Visuals.Box(antennaRoot.transform, "Mark", new Vector3(0.3f, 0.62f, 0.2f),
                new Vector3(0.04f, 0.5f, 0.04f), new Color(0.70f, 0.58f, 0.22f));
            var align = antennaRoot.AddComponent<MissionRepairInteractable>();
            align.ConfigureRepair("antenna clamp", "Align",
                "antenna_aligned", "d19.antenna_aligned", null, fixedBoom);
            align.RequireWorldFlag("d19.cable_spliced");
            align.RequireMission("M6");

            // Decoder panel inside the hut door.
            var decoderRoot = InteractableRoot("D19_Decoder",
                new Vector3(rx - 0.2f, Ground(rx - 0.2f, rz + 1.85f) + 1.1f, rz + 1.85f), 0.9f);
            decoderRoot.transform.SetParent(root, true);
            D19Visuals.Box(decoderRoot.transform, "Case", Vector3.zero,
                new Vector3(0.7f, 0.5f, 0.2f), new Color(0.18f, 0.20f, 0.22f));
            D19Visuals.Box(decoderRoot.transform, "Screen", new Vector3(0f, 0.02f, 0.11f),
                new Vector3(0.5f, 0.28f, 0.02f), new Color(0.30f, 0.68f, 0.62f));
            var decoder = decoderRoot.AddComponent<MissionEventInteractable>();
            decoder.ConfigureEvent("burst_decoded", "signal decoder", "Decode",
                "relay_burst", "Burst decoded",
                "QUIET WINDOW 04:10-07:40. A schedule, not weather.");
            decoder.RequireMission("M6");

            // Test transmission key.
            var transmitterRoot = InteractableRoot("D19_Transmitter",
                new Vector3(rx + 0.6f, Ground(rx + 0.6f, rz + 1.85f) + 1.0f, rz + 1.85f), 0.8f);
            transmitterRoot.transform.SetParent(root, true);
            D19Visuals.Box(transmitterRoot.transform, "Key", Vector3.zero,
                new Vector3(0.28f, 0.14f, 0.3f), new Color(0.20f, 0.22f, 0.24f));
            D19Visuals.Cylinder(transmitterRoot.transform, "Lamp", new Vector3(0.14f, 0.12f, 0f),
                new Vector3(0.05f, 0.06f, 0.05f), new Color(0.70f, 0.54f, 0.18f));
            var transmitter = transmitterRoot.AddComponent<MissionEventInteractable>();
            transmitter.ConfigureEvent("test_transmission", "test transmission", "Transmit",
                "relay_test", "Test transmission",
                "A short carrier pulse. Somewhere north, a receiver logs it.");
            transmitter.RequireMission("M6");

            var searchHost = new GameObject("D19_WardenSearch");
            searchHost.transform.SetParent(transform, false);
            searchHost.transform.position = new Vector3(rx, Ground(rx, rz), rz);
            search = searchHost.AddComponent<WardenSearchController>();
            watcher = searchHost.AddComponent<D19RelaySearchWatcher>();
            watcher.Configure(search, "d19.antenna_aligned");
        }

        private void BuildObservers()
        {
            var observer = new GameObject("D19_SupplyObserver");
            observer.transform.SetParent(transform, false);
            observer.AddComponent<MissionSupplyObserver>();
        }

        // ------------------------------------------------------------- helpers

        private Transform Group(string name, Vector3 position)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(position.x, Ground(position.x, position.z),
                position.z);
            built.Add(go);
            return go.transform;
        }

        private GameObject InteractableRoot(string name, Vector3 position, float radius)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            var collider = go.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.90f, 0f);
            collider.size = new Vector3(radius * 2f, 1.8f, radius * 2f);
            collider.isTrigger = true;
            return go;
        }

        private void Trigger(Transform parent, string name, Vector3 position, float radius,
            string eventKey, string missionId)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, true);
            go.transform.position = position;
            var volume = go.AddComponent<MissionTriggerVolume>();
            volume.Configure(eventKey, radius);
            volume.RequireMission(missionId);
        }

        private WardenPatrolAgent PatrolAgent(Transform parent, string id, Vector3[] points)
        {
            var host = new GameObject("D19_WARDEN_" + id);
            host.transform.SetParent(parent, false);
            host.transform.position = points[0];
            var agent = host.AddComponent<WardenPatrolAgent>();
            for (int i = 0; i < points.Length; i++)
                points[i] = new Vector3(points[i].x, Ground(points[i].x, points[i].z), points[i].z);
            agent.Configure(id, points);
            return agent;
        }

        private static void BuildPerson(Transform parent, Color clothing)
        {
            D19Visuals.Box(parent, "Body", new Vector3(0f, 1.02f, 0f),
                new Vector3(0.46f, 0.72f, 0.28f), clothing);
            D19Visuals.Sphere(parent, "Head", new Vector3(0f, 1.54f, 0f),
                new Vector3(0.26f, 0.28f, 0.26f), new Color(0.62f, 0.48f, 0.37f));
            D19Visuals.Box(parent, "Hair", new Vector3(0f, 1.68f, -0.02f),
                new Vector3(0.29f, 0.10f, 0.29f), new Color(0.13f, 0.11f, 0.09f));
            D19Visuals.Box(parent, "LegL", new Vector3(-0.13f, 0.42f, 0f),
                new Vector3(0.18f, 0.7f, 0.2f), new Color(0.25f, 0.24f, 0.22f));
            D19Visuals.Box(parent, "LegR", new Vector3(0.13f, 0.42f, 0f),
                new Vector3(0.18f, 0.7f, 0.2f), new Color(0.25f, 0.24f, 0.22f));
        }

        private static float Ground(float x, float z)
        {
            return IslandLayout.Height(x, z);
        }
    }

    /// <summary>
    /// Reports the M4 patrol objective after a full sweep in which the patrol
    /// never saw the player. A sighting restarts the window instead of failing
    /// the mission, so the objective stays achievable.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D19PatrolPassMonitor : MonoBehaviour
    {
        private WardenPatrolAgent agent;
        private string eventKey = "warden_patrol_avoided";
        private float window = 26f;
        private float nextCheck;
        private bool reported;

        public bool HasReported => reported;

        public void Configure(WardenPatrolAgent watched, float seconds, string key)
        {
            agent = watched;
            window = Mathf.Max(8f, seconds);
            eventKey = string.IsNullOrEmpty(key) ? eventKey : key;
            nextCheck = Time.time + window;
        }

        private void Update()
        {
            if (reported || Time.time < nextCheck) return;
            if (agent != null && agent.IsAlerted)
            {
                nextCheck = Time.time + 10f;
                return;
            }
            Report();
        }

        private void Report()
        {
            if (reported) return;
            if (agent != null && agent.IsAlerted) return;
            reported = true;
            MissionService missions = FindAnyObjectByType<MissionService>();
            missions?.NotifyEvent(eventKey);
        }

        /// <summary>Test hook: reports the avoid beat through the shipped path.</summary>
        public void ReportForTest()
        {
            Report();
        }
    }

    /// <summary>Starts the M6 Warden search when the antenna alignment completes.</summary>
    [DisallowMultipleComponent]
    public sealed class D19RelaySearchWatcher : MonoBehaviour
    {
        private WardenSearchController controller;
        private string flag = "d19.antenna_aligned";
        private bool started;
        private float nextPoll;

        public void Configure(WardenSearchController search, string watchFlag)
        {
            controller = search;
            if (!string.IsNullOrEmpty(watchFlag)) flag = watchFlag;
        }

        private void Update()
        {
            if (started || controller == null || Time.time < nextPoll) return;
            nextPoll = Time.time + 0.5f;
            CampaignStateService campaign = FindAnyObjectByType<CampaignStateService>();
            if (campaign == null || !campaign.HasWorldFlag(flag)) return;
            started = true;
            controller.Begin();
        }
    }
}
