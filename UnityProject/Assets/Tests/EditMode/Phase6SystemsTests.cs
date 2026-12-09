using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastSignal.Game;
using LastSignal.Survival;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.Tests.EditMode
{
    /// <summary>
    /// EditMode rules tests for the Phase 6 survival layer. They exercise the
    /// data, inventory, body and save contracts without loading the island, so
    /// a failure points at a rule rather than at scene wiring.
    /// </summary>
    public sealed class Phase6SystemsTests
    {
        private readonly List<GameObject> spawned = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < spawned.Count; i++)
                if (spawned[i] != null) Object.DestroyImmediate(spawned[i]);
            spawned.Clear();
            GameSession.ClearRestore();
            GameSession.CurrentSlot = 1;
        }

        private GameObject Host(string name)
        {
            var go = new GameObject(name);
            spawned.Add(go);
            return go;
        }

        // -------------------------------------------------------------- content

        [Test]
        public void Content_ItemsAndRecipesMatchTheApprovedSlice()
        {
            Phase6Content.Configure(Phase6Content.CreateFallbackCatalog());
            Assert.AreEqual(32, Phase6Content.Items.Count, "Unexpected item count.");

            var ids = new HashSet<string>();
            foreach (ItemDefinition item in Phase6Content.Items)
            {
                Assert.IsFalse(string.IsNullOrEmpty(item.id), "Item with no id.");
                Assert.IsTrue(ids.Add(item.id), "Duplicate item id: " + item.id);
                Assert.That(item.maxStack, Is.GreaterThan(0));
                Assert.That(item.weight, Is.GreaterThanOrEqualTo(0f));
                Assert.IsFalse(string.IsNullOrEmpty(item.displayName));
                Assert.IsFalse(string.IsNullOrEmpty(item.description));
            }

            Assert.AreEqual("Bandage", Phase6Content.GetItem("bandage").displayName);
            Assert.AreEqual(ItemCategory.Quest, Phase6Content.GetItem("tidewatch").category);
            Assert.IsFalse(Phase6Content.GetItem("tidewatch").droppable);
            Assert.AreEqual(ItemCategory.Tool, Phase6Content.GetItem("splice_kit").category);
            Assert.IsTrue(Phase6Content.GetItem("bandage").stopsBleeding);

            Assert.AreEqual(3, Phase6Content.Recipes.Count,
                "Only the three fully-supported canon recipes are approved.");
            CraftingRecipe filter = Phase6Content.GetRecipe("water_filter");
            Assert.IsNotNull(filter);
            Assert.AreEqual(CraftStation.CampBench, filter.station);
            Assert.AreEqual(4, filter.ingredients.Count);
            Assert.AreEqual("sand", filter.ingredients[0].itemId);
            Assert.AreEqual("charcoal", filter.ingredients[1].itemId);
            Assert.AreEqual("cloth", filter.ingredients[2].itemId);
            Assert.AreEqual("container", filter.ingredients[3].itemId);
            Assert.IsNull(Phase6Content.GetRecipe("torch"),
                "A torch recipe needs fat from a hunt, which is outside this slice.");
        }

        [Test]
        public void Content_AssetAndSceneArePresent()
        {
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<Phase6ContentCatalog>(
                "Assets/_Project/Data/Items/Phase6ContentCatalog.asset"),
                "Phase 6 content catalog asset is missing.");
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(
                "Assets/_Project/Scenes/Island_Phase6.unity"),
                "Phase 6 scene is missing.");
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(
                "Assets/_Project/Scenes/Island_Phase5.unity"),
                "Phase 5 scene must remain present and frozen.");
        }

        // ------------------------------------------------------------- inventory

        [Test]
        public void Inventory_StartingKitAndStackingAreReal()
        {
            Phase6Content.Configure(Phase6Content.CreateFallbackCatalog());
            var go = Host("inventory");
            var inventory = go.AddComponent<PlayerInventory>();
            inventory.Configure(Phase6Content.Catalog);

            inventory.GrantStartingKit();
            Assert.AreEqual(12, inventory.PackCount);
            Assert.AreEqual(4, inventory.BeltCount);
            Assert.AreEqual(2, inventory.Count("bandage"));
            Assert.AreEqual(1, inventory.Count("water"));
            Assert.AreEqual(0, inventory.Count("multitool"),
                "The multitool must be recovered from the wreck.");
            Assert.AreEqual(0, inventory.Count("emergency_flare"),
                "The flare must be recovered from the wreck.");

            Assert.IsTrue(inventory.TryAdd("timber", 7));
            Assert.AreEqual(7, inventory.Count("timber"));
            Assert.IsTrue(inventory.TryAdd("timber", 3));
            Assert.AreEqual(10, inventory.Count("timber"));
            Assert.IsTrue(inventory.TryAdd("timber", 1),
                "A full stack must spill into the next slot, not vanish.");
            Assert.AreEqual(11, inventory.Count("timber"));
            int usedTimberSlots = 0;
            foreach (InventorySlot slot in inventory.Pack)
                if (slot.itemId == "timber") usedTimberSlots++;
            Assert.AreEqual(2, usedTimberSlots, "Timber did not split across two slots.");
            foreach (InventorySlot slot in inventory.Pack)
                Assert.That(slot.count, Is.LessThanOrEqualTo(10),
                    "A slot exceeded the timber stack cap.");
            Assert.IsTrue(inventory.TryRemove("timber", 4));
            Assert.AreEqual(7, inventory.Count("timber"));

            float before = inventory.Weight;
            Assert.IsTrue(inventory.TryAdd("scrap", 2));
            Assert.That(inventory.Weight, Is.GreaterThan(before));

            var fullBag = Host("full-bag").AddComponent<PlayerInventory>();
            fullBag.Configure(Phase6Content.Catalog);
            int filled = 0;
            while (fullBag.TryAdd("sand", 1)) filled++;
            Assert.That(filled, Is.GreaterThanOrEqualTo(100),
                "The pack should accept its authored slot capacity.");
            Assert.AreEqual(filled, fullBag.Count("sand"));
            Assert.IsFalse(fullBag.TryAdd("sand", 1),
                "A pack must reject overflow beyond its slot capacity.");
        }

        // -------------------------------------------------------------- survival

        [Test]
        public void Survival_NewGameBleedsAndATourniquetStopsIt()
        {
            Phase6Content.Configure(Phase6Content.CreateFallbackCatalog());
            var go = Host("survival");
            var body = go.AddComponent<PlayerSurvival>();
            body.ConfigureForTests(1f);
            body.ApplyNewGameState();

            Assert.IsTrue(body.IsBleeding, "The crash laceration is missing.");
            float startHealth = body.Health;
            body.Tick(5f, 12f, 0f, false, false, false);
            Assert.That(body.Health, Is.LessThan(startHealth),
                "Bleeding must cost health.");
            Assert.That(body.Hydration, Is.LessThan(100f),
                "Hydration must drain over time.");

            Assert.IsTrue(body.TryUse(Phase6Content.GetItem("bandage")),
                "A bandage could not be applied.");
            Assert.IsFalse(body.IsBleeding, "The bandage did not stop the bleeding.");

            float hydrated = body.Hydration;
            Assert.IsTrue(body.TryUse(Phase6Content.GetItem("water")));
            Assert.That(body.Hydration, Is.GreaterThan(hydrated));

            body.SetInfected(true);
            Assert.IsTrue(body.IsInfected);
            Assert.IsTrue(body.TryUse(Phase6Content.GetItem("antiseptic")));
            Assert.IsFalse(body.IsInfected);
        }

        [Test]
        public void Survival_ShelterRestAndHazardFlagsWork()
        {
            var go = Host("shelter");
            var body = go.AddComponent<PlayerSurvival>();
            body.ConfigureForTests(1f);
            body.SetRespawnPoint(new Vector3(-13f, 0.3f, -72f));

            Assert.IsTrue(body.RestAtShelter(6));
            Assert.AreEqual(100f, body.Rest, 0.01f);
            Assert.That(body.Health, Is.GreaterThan(0f));

            body.AddHazard(SurvivalHazard.ColdWater);
            body.AddHazard(SurvivalHazard.ColdWater);
            Assert.AreEqual(1, body.ActiveHazards.Count,
                "Hazards are flags, not duplicated collider counters.");
            body.RemoveHazard(SurvivalHazard.ColdWater);
            Assert.AreEqual(0, body.ActiveHazards.Count);

            body.SetSheltered(true);
            Assert.IsTrue(body.IsSheltered);
            body.SetSheltered(false);
            Assert.IsFalse(body.IsSheltered);
        }

        // --------------------------------------------------------------- missions

        [Test]
        public void Missions_M1LeadsToM2AndLaterActsStayLocked()
        {
            Phase6Content.Configure(Phase6Content.CreateFallbackCatalog());
            var go = Host("missions");
            var inventory = go.AddComponent<PlayerInventory>();
            inventory.Configure(Phase6Content.Catalog);
            var body = go.AddComponent<PlayerSurvival>();
            var missions = go.AddComponent<MissionService>();
            missions.Configure(inventory, body);

            Assert.IsTrue(missions.StartMission("M1"));
            Assert.AreEqual("DEAD AIR", missions.Active.title);
            Assert.AreEqual(3, missions.PrimaryCount);

            inventory.TryAdd("emergency_flare", 1);
            missions.NotifyItem("emergency_flare");
            Assert.IsTrue(missions.IsObjectiveComplete("M1", "recover_flare"),
                "Recovered flare did not tick the optional objective.");
            missions.NotifyEvent("bandaged");
            missions.NotifyEvent("beach");
            missions.NotifyEvent("shelter:the dune shelter");

            Assert.IsTrue(missions.IsM1Complete, "M1 did not complete.");
            Assert.IsNotNull(missions.Active);
            Assert.AreEqual("M2", missions.Active.id,
                "M2 must follow M1 automatically because its wreck content exists.");

            missions.NotifyEvent("wreck:cargo");
            missions.NotifyItem("tidewatch");
            missions.NotifyItem("flight_log");
            Assert.IsTrue(missions.CompletedMissions.Contains("M2"));
            Assert.IsNotNull(missions.Active);
            Assert.AreEqual("M3", missions.Active.id,
                "M3 has authored D19 shelter content and must follow M2 automatically.");
            Assert.IsTrue(missions.IsUnlocked("M3"),
                "D19 authored M3 set pieces, so M3 must unlock after M2.");

            // Drive the D19 Act I chain through the data-level event path. This
            // proves every mission from M2 to M6 has a completion path; real
            // player playthrough is separate evidence in the D19 report.
            missions.NotifyEvent("water_secured");
            missions.NotifyEvent("food_secured");
            missions.NotifyEvent("shelter:roof");
            missions.NotifyEvent("shelter:the dune shelter");
            Assert.IsTrue(missions.CompletedMissions.Contains("M3"), "M3 did not complete.");
            Assert.AreEqual("M4", missions.Active.id);

            missions.NotifyEvent("warden_patrol_avoided");
            missions.NotifyEvent("footbridge");
            missions.NotifyEvent("footprints");
            missions.NotifyEvent("tideline_approach");
            Assert.IsTrue(missions.CompletedMissions.Contains("M4"), "M4 did not complete.");
            Assert.AreEqual("M5", missions.Active.id);

            missions.NotifyEvent("tideline_entry");
            missions.NotifyEvent("water_collector_repaired");
            missions.NotifyEvent("medicine_delivered");
            missions.NotifyEvent("nuwan_trust");
            Assert.IsTrue(missions.CompletedMissions.Contains("M5"), "M5 did not complete.");
            Assert.AreEqual("M6", missions.Active.id);

            missions.NotifyEvent("relay_ridge");
            missions.NotifyEvent("cable_spliced");
            missions.NotifyEvent("antenna_aligned");
            missions.NotifyCombat("warden_search");
            Assert.IsTrue(missions.CompletedMissions.Contains("M6"), "M6 did not complete.");
            Assert.IsNull(missions.Active, "M6 is the end of the D19 Act I chain.");
        }

        // ------------------------------------------------------------------ save

        [Test]
        public void Save_VersionOneMigratesAndBackupRecovers()
        {
            const int slot = 3;
            SaveGameService.Delete(slot);
            string path = SaveGameService.SlotPath(slot);
            string v1 =
                "{\"version\":1,\"slot\":3,\"scene\":\"Island_Phase5\",\"position\":" +
                "{\"x\":2.5,\"y\":1.4,\"z\":-61.0},\"yaw\":42.0,\"savedUtc\":\"\"," +
                "\"playSeconds\":125.0}";
            File.WriteAllText(path, v1);

            Assert.IsTrue(SaveGameService.TryRead(slot, out SaveData migrated),
                "Version 1 save was rejected.");
            Assert.AreEqual(SaveGameService.CurrentVersion, migrated.version);
            Assert.AreEqual("Island_Phase6", migrated.scene);
            Assert.AreEqual(2.5f, migrated.position.x, 0.001f);
            Assert.AreEqual(125f, migrated.playSeconds, 0.001f);
            Assert.IsNotNull(migrated.phase6);
            Assert.IsTrue(migrated.phase6.world.migratedFromVersion1,
                "The migration flag is missing.");

            var record = new SaveData
            {
                slot = slot,
                scene = "Island_Phase6",
                position = new Vector3(1f, 1.2f, -80f),
                yaw = 15f,
                playSeconds = 60f
            };
            record.phase6.world.introSeen = true;
            Assert.IsTrue(SaveGameService.Write(record));
            Assert.IsTrue(SaveGameService.Write(record),
                "The second write should create the previous-good backup.");

            File.WriteAllText(path, "{ this is not json");
            Assert.IsTrue(SaveGameService.TryRead(slot, out SaveData recovered),
                "A corrupt main file did not fall back to the backup.");
            Assert.AreEqual("Island_Phase6", recovered.scene);
            SaveGameService.Delete(slot);
        }
    }
}
