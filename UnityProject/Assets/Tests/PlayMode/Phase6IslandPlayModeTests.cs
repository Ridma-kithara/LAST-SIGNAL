using System.Collections;
using System.Linq;
using LastSignal.Game;
using LastSignal.Interaction;
using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    /// <summary>
    /// Phase 6 island acceptance tests. Every check loads the real Phase 6
    /// scene and drives the shipped components: pickups, gathering, crafting,
    /// storage, shelter, survey and the version-2 save round trip.
    /// </summary>
    public sealed class Phase6IslandPlayModeTests
    {
        const string SceneName = "Island_Phase6";
        const int TestSlot = 3;

        GameObject player;
        PlayerInventory inventory;
        PlayerSurvival survival;
        MissionService missions;
        JournalService journal;
        WorldMapService map;
        Phase6SaveController save;
        Phase6UI ui;

        [UnitySetUp]
        public IEnumerator LoadIsland()
        {
            SaveGameService.Delete(TestSlot);
            GameSession.CurrentSlot = TestSlot;
            GameSession.ClearRestore();
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;
            yield return null;

            player = GameObject.Find("PLAYER_Island");
            inventory = Object.FindAnyObjectByType<PlayerInventory>();
            survival = Object.FindAnyObjectByType<PlayerSurvival>();
            missions = Object.FindAnyObjectByType<MissionService>();
            journal = Object.FindAnyObjectByType<JournalService>();
            map = Object.FindAnyObjectByType<WorldMapService>();
            save = Object.FindAnyObjectByType<Phase6SaveController>();
            ui = Object.FindAnyObjectByType<Phase6UI>();

            Assert.IsNotNull(player, "Phase 6 scene has no player.");
            Assert.IsNotNull(inventory, "Phase 6 scene has no inventory.");
            Assert.IsNotNull(survival, "Phase 6 scene has no survival body.");
            Assert.IsNotNull(missions, "Phase 6 scene has no mission service.");
            Assert.IsNotNull(journal, "Phase 6 scene has no journal.");
            Assert.IsNotNull(map, "Phase 6 scene has no survey map.");
            Assert.IsNotNull(save, "Phase 6 scene has no save controller.");
            Assert.IsNotNull(ui, "Phase 6 scene has no UI.");
        }

        [TearDown]
        public void CleanUp()
        {
            SaveGameService.Delete(TestSlot);
            GameSession.ClearRestore();
            GameSession.CurrentSlot = 1;
        }

        [UnityTest]
        public IEnumerator Island_ContainsTheWholePhase6Layer()
        {
            yield return null;

            Assert.AreEqual(12, inventory.PackCount);
            Assert.AreEqual(4, inventory.BeltCount);
            Assert.IsTrue(inventory.Has("bandage"), "Starting kit is missing a bandage.");
            Assert.IsTrue(survival.IsBleeding, "The M1 crash wound is not active.");
            Assert.IsNotNull(missions.Active);
            Assert.AreEqual("M1", missions.Active.id);

            Assert.IsNotNull(map.MapTexture, "Survey texture missing.");
            Assert.IsNotNull(map.FogTexture, "Fog texture missing.");
            Assert.That(map.Regions.Count, Is.GreaterThanOrEqualTo(7));
            Assert.That(map.Markers.Count, Is.GreaterThanOrEqualTo(25));
            Assert.That(map.RevealPercent, Is.GreaterThan(0f),
                "Standing at spawn should reveal some ground.");

            Assert.That(Object.FindObjectsByType<ResourceNode>().Length,
                Is.GreaterThanOrEqualTo(25));
            Assert.That(Object.FindObjectsByType<ItemPickup>().Length,
                Is.GreaterThanOrEqualTo(8));
            Assert.IsNotNull(Object.FindAnyObjectByType<ShelterPoint>());
            Assert.IsNotNull(Object.FindAnyObjectByType<ShelterZone>());
            Assert.IsNotNull(Object.FindAnyObjectByType<StorageContainer>());
            Assert.IsNotNull(Object.FindAnyObjectByType<CraftingStation>());
            Assert.That(Object.FindObjectsByType<SurvivalHazardVolume>().Length,
                Is.GreaterThanOrEqualTo(2));
            Assert.IsNotNull(Object.FindAnyObjectByType<WildlifePlayerLink>());
            Assert.That(Object.FindObjectsByType<WildlifeAgent>().Length,
                Is.GreaterThanOrEqualTo(130));
            yield return null;
        }

        [UnityTest]
        public IEnumerator WreckEvidence_GatherCraftAndStoreAreRealActions()
        {
            var pickup = Object.FindObjectsByType<ItemPickup>()
                .FirstOrDefault(p => p.ItemId == "safety_card");
            Assert.IsNotNull(pickup, "The wreck safety card is missing.");
            pickup.Interact(player);
            yield return null;

            Assert.IsTrue(inventory.Has("safety_card"), "Picking up the card did not add it.");
            Assert.IsTrue(journal.Has("safety_card"),
                "Picking up the card did not record its journal entry.");
            Assert.IsTrue(missions.IsObjectiveComplete("M1", "read_card"),
                "Reading the safety card did not tick the optional objective.");

            var node = Object.FindObjectsByType<ResourceNode>()
                .FirstOrDefault(n => n.ItemId == "timber");
            Assert.IsNotNull(node, "No timber node exists.");
            int before = inventory.Count("timber");
            int yields = node.YieldsRemaining;
            int gathered = node.AmountPerGather;
            node.Interact(player);
            yield return null;
            Assert.AreEqual(before + gathered, inventory.Count("timber"),
                "Gathering did not add the node's authored yield.");
            Assert.AreEqual(yields - 1, node.YieldsRemaining,
                "The node did not lose a yield.");

            // Crafting: field bandage from two cloth, then the bench water filter.
            inventory.TryAdd("cloth", 2);
            var kit = player.AddComponent<FieldCraftingKit>();
            int bandages = inventory.Count("bandage");
            Assert.IsTrue(kit.TryCraft(Phase6Content.GetRecipe("bandage"), inventory),
                "Field bandage recipe failed.");
            Assert.AreEqual(bandages + 2, inventory.Count("bandage"));

            inventory.TryAdd("sand", 1);
            inventory.TryAdd("charcoal", 1);
            inventory.TryAdd("cloth", 1);
            inventory.TryAdd("container", 1);
            var bench = Object.FindAnyObjectByType<CraftingStation>();
            Assert.IsTrue(bench.TryCraft(Phase6Content.GetRecipe("water_filter"), inventory),
                "Camp water-filter recipe failed.");
            Assert.IsTrue(inventory.Has("water_filter"));

            var storage = Object.FindAnyObjectByType<StorageContainer>();
            Assert.IsTrue(inventory.TryAdd("ration", 2));
            int rations = inventory.Count("ration");
            Assert.IsTrue(storage.Deposit(inventory, "ration", 1));
            Assert.AreEqual(rations - 1, inventory.Count("ration"));
            int stored = storage.Slots.Count(s => !s.IsEmpty && s.itemId == "ration");
            Assert.AreEqual(1, stored, "Storage did not retain the deposit.");
            int storedIndex = storage.Slots.ToList().FindIndex(s => s.itemId == "ration");
            Assert.IsTrue(storage.Withdraw(inventory, storedIndex, 1));
            Assert.AreEqual(rations, inventory.Count("ration"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator ShelterAndSurvey_SupportRestAndNavigation()
        {
            var shelter = Object.FindAnyObjectByType<ShelterPoint>();
            Assert.IsNotNull(shelter);
            shelter.Interact(player);
            yield return null;
            Assert.AreEqual(100f, survival.Rest, 0.1f, "Shelter rest did not restore rest.");
            Assert.That(survival.Health, Is.GreaterThan(0f));

            Vector3 point = player.transform.position;
            map.DiscoverAt(point, 30f);
            Assert.IsTrue(map.IsDiscovered(point), "The player's own ground stayed under fog.");
            Assert.IsTrue(map.SetWaypoint(point, "Test mark"),
                "A waypoint could not be set on charted ground.");
            Assert.AreEqual(1, map.Waypoints.Count);
            Assert.That(map.DistanceToWaypoint, Is.LessThan(0.5f));
            Assert.That(map.BearingToWaypoint, Is.InRange(0f, 360f));
            Assert.IsTrue(map.TrackCurrentObjective(),
                "The M1 wreck marker should be charted from spawn.");
            Assert.That(map.Waypoints.Count, Is.GreaterThanOrEqualTo(1));
            map.ClearWaypoints();
            Assert.AreEqual(0, map.Waypoints.Count);

            ui.OpenTab(Phase6UI.Tab.Map);
            yield return null;
            Assert.That(Time.timeScale, Is.EqualTo(0f),
                "Opening the survey should pause play.");
            ui.Close();
            yield return null;
            Assert.That(Time.timeScale, Is.EqualTo(1f),
                "Closing the survey should resume play.");
        }

        [UnityTest]
        public IEnumerator VersionTwoSave_RestoresPackSurveyAndWorld()
        {
            inventory.TryAdd("timber", 4);
            inventory.TryAdd("scrap", 2);
            map.DiscoverAt(player.transform.position, 30f);
            map.DiscoverAt(new Vector3(-13f, 0f, -72f), 24f);
            Assert.IsTrue(map.SetWaypoint(new Vector3(-13f, 0f, -72f), "Dune shelter"));
            string nodeId = "P6_timber_wreck";
            var node = ResourceNode.Find(nodeId);
            Assert.IsNotNull(node, "The authored timber node is missing.");
            int beforeYields = node.YieldsRemaining;
            node.Interact(player);
            yield return null;

            int timber = inventory.Count("timber");
            int packed = inventory.Count("scrap");
            save.Save();
            Assert.IsTrue(SaveGameService.Exists(TestSlot), "The controller did not write a save.");

            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;
            yield return null;

            var reloadedInventory = Object.FindAnyObjectByType<PlayerInventory>();
            var reloadedMap = Object.FindAnyObjectByType<WorldMapService>();
            var reloadedSurvival = Object.FindAnyObjectByType<PlayerSurvival>();
            var reloadedMissions = Object.FindAnyObjectByType<MissionService>();
            var reloadedNode = ResourceNode.Find(nodeId);
            Assert.IsNotNull(reloadedInventory);
            Assert.AreEqual(timber, reloadedInventory.Count("timber"),
                "Timber did not survive the save.");
            Assert.AreEqual(packed, reloadedInventory.Count("scrap"),
                "Scrap did not survive the save.");
            Assert.AreEqual(1, reloadedMap.Waypoints.Count,
                "Waypoint did not survive the save.");
            Assert.AreEqual("Dune shelter", reloadedMap.Waypoints[0].name);
            Assert.IsTrue(reloadedMap.IsDiscovered(new Vector3(-13f, 0f, -72f)),
                "Charted fog did not survive the save.");
            Assert.IsTrue(reloadedSurvival.IsBleeding,
                "The saved laceration did not survive the save.");
            Assert.IsNotNull(reloadedMissions.Active);
            Assert.AreEqual("M1", reloadedMissions.Active.id);
            Assert.IsNotNull(reloadedNode);
            Assert.AreEqual(beforeYields - 1, reloadedNode.YieldsRemaining,
                "Harvested node state did not survive the save.");
        }
    }
}
