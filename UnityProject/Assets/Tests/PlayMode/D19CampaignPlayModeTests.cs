using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LastSignal.Data;
using LastSignal.Game;
using LastSignal.Survival;
using LastSignal.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    /// <summary>
    /// D19 Act I integration tests. They load the real Phase 6 scene, wait for
    /// the D19 bootstrap to install the set pieces, and then drive the shipped
    /// interactables, trigger volumes, dialogue runner and mission service.
    /// These are automated play-mode checks, not a claim of a recorded player
    /// playthrough; the D19 report keeps that distinction explicit.
    /// </summary>
    public sealed class D19CampaignPlayModeTests
    {
        const string SceneName = "Island_Phase6";
        const int TestSlot = 8;

        GameObject player;
        PlayerInventory inventory;
        MissionService missions;
        D19CampaignWorld world;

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
            yield return null;

            player = GameObject.Find("PLAYER_Island");
            inventory = Object.FindAnyObjectByType<PlayerInventory>();
            missions = Object.FindAnyObjectByType<MissionService>();
            world = Object.FindAnyObjectByType<D19CampaignWorld>();

            Assert.IsNotNull(player, "Phase 6 scene has no player.");
            Assert.IsNotNull(inventory, "Phase 6 scene has no inventory.");
            Assert.IsNotNull(missions, "Phase 6 scene has no mission service.");
            Assert.IsNotNull(world, "D19 campaign world did not install.");
        }

        [TearDown]
        public void CleanUp()
        {
            SaveGameService.Delete(TestSlot);
            GameSession.ClearRestore();
            GameSession.CurrentSlot = 1;
        }

        [UnityTest]
        public IEnumerator D19_WorldContainsActISetPiecesAndPlayableMissions()
        {
            yield return null;

            Assert.IsNotNull(GameObject.Find("D19_RoofRepair"), "No shelter roof repair.");
            Assert.IsNotNull(GameObject.Find("D19_Carving"), "No Tide Keeper carving.");
            Assert.IsNotNull(GameObject.Find("D19_WaterCollector"), "No water collector.");
            Assert.IsNotNull(GameObject.Find("D19_NPC_Nuwan"), "No Nuwan.");
            Assert.IsNotNull(GameObject.Find("D19_NPC_Miri"), "No Miri.");
            Assert.IsNotNull(GameObject.Find("D19_MissingWall"), "No missing wall.");
            Assert.IsNotNull(GameObject.Find("D19_MealTable"), "No communal meal.");
            Assert.IsNotNull(GameObject.Find("D19_CableSplice"), "No relay cable splice.");
            Assert.IsNotNull(GameObject.Find("D19_AntennaAlign"), "No antenna clamp.");
            Assert.IsNotNull(GameObject.Find("D19_Decoder"), "No burst decoder.");
            Assert.IsNotNull(GameObject.Find("D19_Transmitter"), "No test transmission key.");
            Assert.That(Object.FindObjectsByType<WardenPatrolAgent>(FindObjectsSortMode.None).Length,
                Is.GreaterThanOrEqualTo(1), "No Warden patrol agent exists.");
            Assert.IsNotNull(Object.FindAnyObjectByType<MissionSupplyObserver>(),
                "No supply observer for M3 water/food.");

            for (int i = 3; i <= 6; i++)
            {
                MissionDefinition mission = missions.Definitions.FirstOrDefault(m => m.id == "M" + i);
                Assert.IsNotNull(mission, "M" + i + " is missing.");
                Assert.IsTrue(mission.playable, "M" + i + " must be playable in D19.");
            }
        }

        [UnityTest]
        public IEnumerator D19_M3ShelterRoofWaterFoodAndRestComplete()
        {
            CompleteM1AndM2();
            Assert.AreEqual("M3", missions.ActiveMissionId);

            Assert.IsTrue(inventory.TryAdd("water", 1));
            Assert.IsTrue(inventory.TryAdd("shellfish", 1));
            yield return null;
            Assert.IsTrue(missions.IsObjectiveComplete("M3", "water"),
                "Gathered water did not satisfy the supply observer.");
            Assert.IsTrue(missions.IsObjectiveComplete("M3", "food"),
                "Gathered food did not satisfy the supply observer.");

            var roof = GameObject.Find("D19_RoofRepair")
                .GetComponent<MissionRepairInteractable>();
            Assert.IsTrue(inventory.TryAdd("timber", 2));
            Assert.IsTrue(inventory.TryAdd("cloth", 1));
            roof.Interact(player);
            Assert.IsTrue(roof.IsRepaired, "Roof repair did not run.");
            Assert.IsTrue(missions.IsObjectiveComplete("M3", "roof"),
                "Roof repair did not report shelter:roof.");

            var shelter = Object.FindAnyObjectByType<ShelterPoint>();
            Assert.IsNotNull(shelter, "No shelter point in the scene.");
            shelter.Interact(player);
            Assert.IsTrue(missions.IsObjectiveComplete("M3", "rest"),
                "Resting did not satisfy the M3 rest objective.");

            Assert.IsTrue(missions.CompletedMissions.Contains("M3"));
            Assert.AreEqual("M4", missions.ActiveMissionId);
        }

        [UnityTest]
        public IEnumerator D19_M4FootprintsBridgeApproachAndPatrolComplete()
        {
            CompleteM1AndM2();
            CompleteM3();
            Assert.AreEqual("M4", missions.ActiveMissionId);

            FireTrigger("D19_Footprints");
            FireTrigger("D19_Footbridge");
            FireTrigger("D19_TidelineApproach");

            var monitor = Object.FindAnyObjectByType<D19PatrolPassMonitor>();
            Assert.IsNotNull(monitor, "No M4 patrol monitor.");
            monitor.ReportForTest();

            Assert.IsTrue(missions.CompletedMissions.Contains("M4"), "M4 did not complete.");
            Assert.AreEqual("M5", missions.ActiveMissionId);
            yield return null;
        }

        [UnityTest]
        public IEnumerator D19_M5CampEntryCollectorMedicineAndTrustComplete()
        {
            CompleteM1AndM2();
            CompleteM3();
            CompleteM4();
            Assert.AreEqual("M5", missions.ActiveMissionId);

            FireTrigger("D19_TidelineEntry");
            Assert.IsTrue(missions.IsObjectiveComplete("M5", "gain_entry"));

            var collector = GameObject.Find("D19_WaterCollector")
                .GetComponent<MissionRepairInteractable>();
            collector.Interact(player);
            Assert.IsFalse(collector.IsRepaired, "Collector repaired without parts.");
            Assert.IsTrue(inventory.TryAdd("scrap", 2));
            Assert.IsTrue(inventory.TryAdd("container", 1));
            collector.Interact(player);
            Assert.IsTrue(collector.IsRepaired, "Collector repair did not run.");
            Assert.IsTrue(missions.IsObjectiveComplete("M5", "repair_collector"));

            Assert.IsTrue(inventory.TryAdd("first_aid_kit", 1));
            var miri = GameObject.Find("D19_NPC_Miri").GetComponent<MissionNpc>();
            miri.Interact(player);
            DriveDialogueToEnd();
            Assert.IsTrue(missions.IsObjectiveComplete("M5", "medical_supplies"),
                "Miri did not accept the medical supplies.");

            var nuwan = GameObject.Find("D19_NPC_Nuwan").GetComponent<MissionNpc>();
            nuwan.Interact(player);
            DriveNuwanDialogue();
            Assert.IsTrue(missions.IsObjectiveComplete("M5", "earn_trust"),
                "Nuwan trust did not complete through the truth choice.");

            Assert.IsTrue(missions.CompletedMissions.Contains("M5"), "M5 did not complete.");
            Assert.AreEqual("M6", missions.ActiveMissionId);
            yield return null;
        }

        [UnityTest]
        public IEnumerator D19_M6RelaySpliceAlignmentSearchAndBurstComplete()
        {
            CompleteM1AndM2();
            CompleteM3();
            CompleteM4();
            CompleteM5();
            Assert.AreEqual("M6", missions.ActiveMissionId);

            FireTrigger("D19_RelayRidge");
            Assert.IsTrue(missions.IsObjectiveComplete("M6", "climb_relay"));

            var splice = GameObject.Find("D19_CableSplice")
                .GetComponent<MissionRepairInteractable>();
            Assert.IsTrue(inventory.TryAdd("splice_kit", 1));
            Assert.IsTrue(inventory.TryAdd("scrap", 2));
            splice.Interact(player);
            Assert.IsTrue(splice.IsRepaired, "Splice repair did not run.");
            Assert.IsTrue(missions.IsObjectiveComplete("M6", "repair_splice"));

            var align = GameObject.Find("D19_AntennaAlign")
                .GetComponent<MissionRepairInteractable>();
            align.Interact(player);
            Assert.IsTrue(align.IsRepaired, "Antenna alignment did not run.");
            Assert.IsTrue(missions.IsObjectiveComplete("M6", "align_antenna"));

            yield return new WaitForSeconds(0.8f);
            var search = Object.FindAnyObjectByType<WardenSearchController>();
            Assert.IsNotNull(search, "No Warden search controller.");
            Assert.IsTrue(search.IsRunning, "Antenna alignment did not start the search.");

            var decoder = GameObject.Find("D19_Decoder")
                .GetComponent<MissionEventInteractable>();
            decoder.Interact(player);
            Assert.IsTrue(missions.IsObjectiveComplete("M6", "decode_burst"));

            search.CompleteForTest();
            Assert.IsTrue(missions.CompletedMissions.Contains("M6"), "M6 did not complete.");
            Assert.IsNull(missions.Active, "M6 must end the D19 Act I chain.");
        }

        [UnityTest]
        public IEnumerator D19_EarlyInteractionsDoNotConsumeMissionBeats()
        {
            Assert.AreEqual("M1", missions.ActiveMissionId);

            var roof = GameObject.Find("D19_RoofRepair")
                .GetComponent<MissionRepairInteractable>();
            Assert.IsTrue(inventory.TryAdd("timber", 2));
            Assert.IsTrue(inventory.TryAdd("cloth", 1));
            roof.Interact(player);
            Assert.IsFalse(roof.IsRepaired,
                "Roof repaired before M3 became active.");
            Assert.AreEqual(2, inventory.Count("timber"),
                "Early roof attempt consumed timber.");
            Assert.AreEqual(1, inventory.Count("cloth"),
                "Early roof attempt consumed cloth.");
            Assert.IsFalse(missions.IsObjectiveComplete("M3", "roof"));

            var footprints = GameObject.Find("D19_Footprints")
                .GetComponent<MissionTriggerVolume>();
            footprints.TriggerForTest();
            Assert.IsFalse(footprints.HasFired,
                "Early footprint crossing consumed the M4 beat.");
            Assert.IsFalse(missions.IsObjectiveComplete("M4", "follow_footprints"));

            CompleteM1AndM2();
            Assert.AreEqual("M3", missions.ActiveMissionId);

            roof.Interact(player);
            Assert.IsTrue(roof.IsRepaired,
                "Roof did not repair once M3 was active.");
            Assert.IsTrue(missions.IsObjectiveComplete("M3", "roof"));
            Assert.AreEqual(0, inventory.Count("timber"));
            Assert.AreEqual(0, inventory.Count("cloth"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator D19_SuppliesGatheredBeforeM3SatisfyWaterAndFood()
        {
            CompleteM1Only();
            Assert.AreEqual("M2", missions.ActiveMissionId);

            // Gather before M3 begins; MissionSupplyObserver must rescan the pack
            // when M3 starts, not only listen for future ItemAddedEvents.
            Assert.IsTrue(inventory.TryAdd("water", 1));
            Assert.IsTrue(inventory.TryAdd("shellfish", 1));

            missions.NotifyEvent("wreck:cargo");
            missions.NotifyItem("tidewatch");
            missions.NotifyItem("flight_log");
            Assert.IsTrue(missions.CompletedMissions.Contains("M2"), "M2 did not complete.");
            Assert.AreEqual("M3", missions.ActiveMissionId);

            Assert.IsTrue(missions.IsObjectiveComplete("M3", "water"),
                "Water gathered before M3 did not satisfy the mission.");
            Assert.IsTrue(missions.IsObjectiveComplete("M3", "food"),
                "Food gathered before M3 did not satisfy the mission.");
            yield return null;
        }

        // --------------------------------------------------------------- helpers

        private void CompleteM1Only()
        {
            if (missions.Active == null) missions.StartMission("M1");
            missions.NotifyEvent("bandaged");
            missions.NotifyEvent("beach");
            missions.NotifyEvent("shelter:the dune shelter");
            Assert.IsTrue(missions.CompletedMissions.Contains("M1"), "M1 did not complete.");
        }

        private void CompleteM1AndM2()
        {
            if (missions.Active == null) missions.StartMission("M1");
            missions.NotifyEvent("bandaged");
            missions.NotifyEvent("beach");
            missions.NotifyEvent("shelter:the dune shelter");
            if (missions.ActiveMissionId == "M2")
            {
                missions.NotifyEvent("wreck:cargo");
                missions.NotifyItem("tidewatch");
                missions.NotifyItem("flight_log");
            }
            Assert.IsTrue(missions.CompletedMissions.Contains("M1"), "M1 did not complete.");
            Assert.IsTrue(missions.CompletedMissions.Contains("M2"), "M2 did not complete.");
        }

        private void CompleteM3()
        {
            Assert.AreEqual("M3", missions.ActiveMissionId);
            inventory.TryAdd("water", 1);
            inventory.TryAdd("shellfish", 1);
            inventory.TryAdd("timber", 2);
            inventory.TryAdd("cloth", 1);
            GameObject.Find("D19_RoofRepair").GetComponent<MissionRepairInteractable>()
                .Interact(player);
            Object.FindAnyObjectByType<ShelterPoint>().Interact(player);
            Assert.IsTrue(missions.CompletedMissions.Contains("M3"), "M3 setup failed.");
        }

        private void CompleteM4()
        {
            Assert.AreEqual("M4", missions.ActiveMissionId);
            FireTrigger("D19_Footprints");
            FireTrigger("D19_Footbridge");
            FireTrigger("D19_TidelineApproach");
            Object.FindAnyObjectByType<D19PatrolPassMonitor>().ReportForTest();
            Assert.IsTrue(missions.CompletedMissions.Contains("M4"), "M4 setup failed.");
        }

        private void CompleteM5()
        {
            Assert.AreEqual("M5", missions.ActiveMissionId);
            FireTrigger("D19_TidelineEntry");
            inventory.TryAdd("scrap", 2);
            inventory.TryAdd("container", 1);
            GameObject.Find("D19_WaterCollector").GetComponent<MissionRepairInteractable>()
                .Interact(player);
            inventory.TryAdd("first_aid_kit", 1);
            GameObject.Find("D19_NPC_Miri").GetComponent<MissionNpc>().Interact(player);
            DriveDialogueToEnd();
            GameObject.Find("D19_NPC_Nuwan").GetComponent<MissionNpc>().Interact(player);
            DriveNuwanDialogue();
            Assert.IsTrue(missions.CompletedMissions.Contains("M5"), "M5 setup failed.");
        }

        private void FireTrigger(string name)
        {
            GameObject go = GameObject.Find(name);
            Assert.IsNotNull(go, "Missing trigger volume: " + name);
            go.GetComponent<MissionTriggerVolume>().TriggerForTest();
        }

        private void DriveDialogueToEnd()
        {
            DialogueRunner runner = Object.FindAnyObjectByType<DialogueRunner>();
            for (int i = 0; i < 16 && runner != null && runner.IsActive; i++)
            {
                if (runner.VisibleChoiceCount > 0) break;
                runner.Advance();
            }
        }

        private void DriveNuwanDialogue()
        {
            DialogueRunner runner = Object.FindAnyObjectByType<DialogueRunner>();
            if (runner == null || !runner.IsActive) return;
            for (int i = 0; i < 8 && runner.IsActive && runner.VisibleChoiceCount == 0; i++)
                runner.Advance();
            if (runner.VisibleChoiceCount > 0) runner.Choose(0);
            for (int i = 0; i < 8 && runner.IsActive; i++) runner.Advance();
        }
    }
}
