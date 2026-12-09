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
    /// Phase 7A B3 acceptance tests against the real playable island. They
    /// prove the official crate, cable and bridge carry the B3 behaviours,
    /// that the costs are paid, and that the state survives the Phase 6 save.
    /// </summary>
    public sealed class Phase7AB3PlayModeTests
    {
        private const string SceneName = "Island_Phase6";
        private const int TestSlot = 3;

        private GameObject player;
        private PlayerInventory inventory;
        private CampaignStateService campaign;
        private Phase6SaveController save;
        private ThirdPersonController motor;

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
            campaign = Object.FindAnyObjectByType<CampaignStateService>();
            save = Object.FindAnyObjectByType<Phase6SaveController>();
            motor = Object.FindAnyObjectByType<ThirdPersonController>();

            Assert.IsNotNull(player, "Phase 6 scene has no player.");
            Assert.IsNotNull(inventory, "Phase 6 scene has no inventory.");
            Assert.IsNotNull(campaign, "Phase 6 scene has no campaign state.");
            Assert.IsNotNull(save, "Phase 6 scene has no save controller.");
            Assert.IsNotNull(motor, "Phase 6 scene has no player motor.");
            motor.ReadPlayerInput = false;
        }

        [TearDown]
        public void CleanUp()
        {
            SaveGameService.Delete(TestSlot);
            GameSession.ClearRestore();
            GameSession.CurrentSlot = 1;
        }

        [UnityTest]
        public IEnumerator Scene_OfficialAssetsCarryRealB3Behaviours()
        {
            Physics.SyncTransforms();
            yield return null;

            var crateObject = GameObject.Find("OFFICIAL_Crate_Camp");
            Assert.IsNotNull(crateObject, "The official crate is missing.");
            var crate = crateObject.GetComponent<SearchableCrate>();
            Assert.IsNotNull(crate, "The official crate has no SearchableCrate.");
            Assert.IsNull(crateObject.GetComponent<SimpleInteractable>(),
                "The official crate still carries the event-only prompt.");
            Assert.That(crate.Loot.Any(entry => entry.itemId == "splice_kit"), Is.True,
                "The crate does not contain the splice kit that starts the repair loop.");

            string[] cableNames =
            {
                "OFFICIAL_Cable_Camp", "OFFICIAL_Cable_Relay_A", "OFFICIAL_Cable_Relay_B"
            };
            for (int i = 0; i < cableNames.Length; i++)
            {
                var cableObject = GameObject.Find(cableNames[i]);
                Assert.IsNotNull(cableObject, cableNames[i] + " is missing.");
                Assert.IsNotNull(cableObject.GetComponent<SpliceableCable>(),
                    cableNames[i] + " has no SpliceableCable.");
                Assert.IsNull(cableObject.GetComponent<SimpleInteractable>(),
                    cableNames[i] + " still carries the event-only prompt.");
            }

            var bridgeObject = GameObject.Find("STR_Bridge_Stream");
            Assert.IsNotNull(bridgeObject, "The official bridge is missing.");
            var bridge = bridgeObject.GetComponentInChildren<BridgeTraversal>(true);
            Assert.IsNotNull(bridge, "The official bridge has no BridgeTraversal.");
            Assert.IsNotNull(bridge.CrossingTrigger, "The bridge has no crossing trigger.");
            Assert.AreEqual(35f, bridge.MaximumLoad, 0.01f);
            Assert.That(bridge.CrossingTrigger.bounds.size.z, Is.GreaterThan(7f),
                "The crossing trigger does not span the bridge deck.");

            Assert.IsNotNull(GameObject.Find("P6_PICKUP_splice_kit_camp"),
                "The camp splice-kit pickup is missing.");
            Assert.IsNotNull(GameObject.Find("P6_PICKUP_splice_kit_relay"),
                "The relay splice-kit pickup is missing.");
            Assert.IsNotNull(Phase6Content.GetItem("splice_kit"),
                "The splice kit is missing from the content catalog.");
        }

        [UnityTest]
        public IEnumerator CrateCableAndBridge_StateSurvivesSaveAndReload()
        {
            var crate = GameObject.Find("OFFICIAL_Crate_Camp").GetComponent<SearchableCrate>();
            Assert.IsNotNull(crate);
            crate.Interact(player);
            yield return null;

            Assert.AreEqual(1, inventory.Count("splice_kit"),
                "Searching the crate did not yield a splice kit.");
            Assert.IsTrue(campaign.HasWorldFlag("b3.crate.camp.searched"),
                "The searched crate did not set its campaign flag.");
            Assert.IsTrue(crate.IsSearched);

            var tool = Object.FindAnyObjectByType<MultitoolService>();
            Assert.IsNotNull(tool, "The player has no multitool service.");
            tool.ConfigureForTests(true, 100f);

            var cable = GameObject.Find("OFFICIAL_Cable_Camp").GetComponent<SpliceableCable>();
            Assert.IsNotNull(cable);
            cable.Interact(player);
            yield return null;

            Assert.IsTrue(campaign.HasWorldFlag("b3.cable.camp.spliced"),
                "The spliced cable did not set its campaign flag.");
            Assert.AreEqual(0, inventory.Count("splice_kit"),
                "The splice kit was not consumed.");
            Assert.AreEqual(100f - cable.ConditionCost, tool.Condition, 0.01f,
                "The cable repair did not cost multitool condition.");

            var bridge = GameObject.Find("STR_Bridge_Stream")
                .GetComponentInChildren<BridgeTraversal>(true);
            Assert.IsNotNull(bridge);
            Assert.IsTrue(bridge.TryCross(inventory),
                "A normal starting load was refused by the bridge.");
            Assert.IsTrue(campaign.HasWorldFlag("b3.bridge.stream.crossed"));

            save.Save();
            Assert.IsTrue(SaveGameService.Exists(TestSlot),
                "The save controller did not write the B3 state.");

            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;
            yield return null;

            player = GameObject.Find("PLAYER_Island");
            Assert.IsNotNull(player);
            var reloadedCampaign = Object.FindAnyObjectByType<CampaignStateService>();
            Assert.IsNotNull(reloadedCampaign);
            Assert.IsTrue(reloadedCampaign.HasWorldFlag("b3.crate.camp.searched"),
                "The searched crate flag did not survive the save.");
            Assert.IsTrue(reloadedCampaign.HasWorldFlag("b3.cable.camp.spliced"),
                "The spliced cable flag did not survive the save.");
            Assert.IsTrue(reloadedCampaign.HasWorldFlag("b3.bridge.stream.crossed"),
                "The bridge-crossed flag did not survive the save.");

            var reloadedCrate = GameObject.Find("OFFICIAL_Crate_Camp")
                .GetComponent<SearchableCrate>();
            Assert.IsTrue(reloadedCrate.IsSearched);
            Assert.IsFalse(reloadedCrate.CanInteract(player),
                "The restored crate is searchable again.");

            var reloadedCable = GameObject.Find("OFFICIAL_Cable_Camp")
                .GetComponent<SpliceableCable>();
            Assert.IsTrue(reloadedCable.IsSpliced);
            Assert.IsFalse(reloadedCable.CanInteract(player),
                "The restored cable can be spliced again.");

            var reloadedTool = Object.FindAnyObjectByType<MultitoolService>();
            Assert.AreEqual(100f - reloadedCable.ConditionCost, reloadedTool.Condition, 0.01f,
                "The multitool condition did not survive the save.");
        }

        [UnityTest]
        public IEnumerator Bridge_PhysicalCrossingSetsTheCrossedFlag()
        {
            var bridge = GameObject.Find("STR_Bridge_Stream")
                .GetComponentInChildren<BridgeTraversal>(true);
            Assert.IsNotNull(bridge);
            Assert.IsFalse(bridge.HasCrossed, "The bridge started already crossed.");

            const float step = 1f / 60f;
            Vector3 south = new Vector3(0f, IslandLayout.BridgeCentre.y + 1.0f,
                IslandLayout.BridgeCentre.z - 9f);
            motor.Teleport(south, Quaternion.identity);
            for (int i = 0; i < 60; i++)
            {
                motor.SetMoveInput(Vector2.zero);
                motor.Tick(step);
                if (i % 20 == 0) yield return null;
            }
            yield return null;

            Transform cameraReference = motor.CameraTransform;
            for (int i = 0; i < 420; i++)
            {
                // Steer back to the bridge centreline so the deterministic walk
                // stays on the deck even when the camera has a slight yaw.
                Vector3 desired = new Vector3(-motor.transform.position.x, 0f, 1f);
                desired.Normalize();
                Vector3 referenceForward = cameraReference != null
                    ? cameraReference.forward
                    : motor.transform.forward;
                referenceForward.y = 0f;
                if (referenceForward.sqrMagnitude < 0.0001f) referenceForward = Vector3.forward;
                referenceForward.Normalize();
                Vector3 referenceRight = cameraReference != null
                    ? cameraReference.right
                    : motor.transform.right;
                referenceRight.y = 0f;
                if (referenceRight.sqrMagnitude < 0.0001f) referenceRight = Vector3.right;
                referenceRight.Normalize();

                motor.SetMoveInput(new Vector2(
                    Vector3.Dot(desired, referenceRight),
                    Vector3.Dot(desired, referenceForward)));
                motor.Tick(step);
                if (i % 15 == 0) yield return null;
            }
            yield return new WaitForFixedUpdate();
            yield return null;

            Assert.IsTrue(bridge.HasCrossed,
                "Walking the physical deck did not record a legal crossing.");
            Assert.That(bridge.Crossings, Is.GreaterThanOrEqualTo(1));
            Assert.That(bridge.LastCrossingWeight, Is.LessThanOrEqualTo(bridge.MaximumLoad));
        }
    }
}
