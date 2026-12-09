using System.Collections.Generic;
using LastSignal.Interaction;
using LastSignal.Survival;
using NUnit.Framework;
using UnityEngine;

namespace LastSignal.Tests.EditMode
{
    /// <summary>
    /// Phase 7A B3 acceptance tests for the official crate, cable and bridge
    /// behaviours. They exercise the real components and prove the costs and
    /// persistent campaign flags without opening the large playable scene; the
    /// PlayMode suite proves the same components are wired into the scene.
    /// </summary>
    public sealed class Phase7AB3Tests
    {
        private readonly List<GameObject> spawned = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            Phase6Content.Configure(Phase6Content.CreateFallbackCatalog());
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < spawned.Count; i++)
                if (spawned[i] != null) Object.DestroyImmediate(spawned[i]);
            spawned.Clear();
        }

        private GameObject Host(string name)
        {
            var go = new GameObject(name);
            spawned.Add(go);
            return go;
        }

        private GameObject MakePlayer(out PlayerInventory inventory,
            out MultitoolService tool, out CampaignStateService campaign,
            bool withTool = true, float condition = 100f)
        {
            GameObject player = Host("player");
            inventory = player.AddComponent<PlayerInventory>();
            inventory.Configure(Phase6Content.Catalog);

            tool = null;
            if (withTool)
            {
                tool = player.AddComponent<MultitoolService>();
                tool.ConfigureForTests(true, condition);
            }

            campaign = Host("campaign").AddComponent<CampaignStateService>();
            return player;
        }

        [Test]
        public void Content_SpliceKitIsAnAuthoredConsumableToolItem()
        {
            ItemDefinition kit = Phase6Content.GetItem("splice_kit");
            Assert.IsNotNull(kit, "splice_kit is missing from the authored content.");
            Assert.AreEqual("Splice kit", kit.displayName);
            Assert.AreEqual(ItemCategory.Tool, kit.category);
            Assert.That(kit.maxStack, Is.GreaterThanOrEqualTo(1));
            Assert.That(kit.weight, Is.GreaterThan(0f), "A consumable kit must have weight.");
            Assert.IsTrue(kit.beltEligible, "The kit should be reachable from the belt.");
            Assert.IsTrue(kit.droppable);
        }

        [Test]
        public void Crate_SearchGrantsTheWholeHaulSetsTheFlagAndRefusesASecondSearch()
        {
            GameObject player = MakePlayer(out PlayerInventory inventory,
                out _, out CampaignStateService campaign);

            var crate = Host("crate").AddComponent<SearchableCrate>();
            crate.ConfigureForTests("test_crate", "b3.test.crate", "splice_kit", "cloth");

            Assert.IsTrue(crate.CanInteract(player));
            Assert.AreEqual("Search crate", crate.GetPrompt().Text);

            crate.Interact(player);

            Assert.AreEqual(1, inventory.Count("splice_kit"),
                "Searching the crate did not grant the splice kit.");
            Assert.AreEqual(1, inventory.Count("cloth"),
                "Searching the crate did not grant the cloth.");
            Assert.IsTrue(campaign.HasWorldFlag("b3.test.crate"),
                "The searched state was not written to the campaign flags.");
            Assert.IsTrue(crate.IsSearched);
            Assert.IsFalse(crate.CanInteract(player),
                "A searched crate must not be searchable again.");
            Assert.AreEqual("Searched crate", crate.GetPrompt().Text);

            crate.Interact(player);
            Assert.AreEqual(1, inventory.Count("splice_kit"),
                "A second search duplicated the loot.");
        }

        [Test]
        public void Crate_FullPackIsRefusedWithoutMarkingTheCrateSearched()
        {
            GameObject player = MakePlayer(out PlayerInventory inventory,
                out _, out CampaignStateService campaign);

            // Fill the pack with sand and the belt with bandages so no slot is
            // left for the crate's haul.
            int guard = 0;
            while (inventory.TryAdd("sand", 10) && guard++ < 50) { }
            guard = 0;
            while (inventory.TryAdd("bandage", 5) && guard++ < 50) { }
            Assert.IsFalse(inventory.CanAdd("splice_kit", 1),
                "The test pack was not actually full.");

            var crate = Host("crate").AddComponent<SearchableCrate>();
            crate.ConfigureForTests("test_crate", "b3.test.crate", "splice_kit");

            crate.Interact(player);

            Assert.IsFalse(crate.IsSearched,
                "A refused search must leave the crate searchable.");
            Assert.IsFalse(campaign.HasWorldFlag("b3.test.crate"));
            Assert.AreEqual(0, inventory.Count("splice_kit"));
        }

        [Test]
        public void Cable_SplicePaysTheKitAndConditionCostOnlyOnce()
        {
            GameObject player = MakePlayer(out PlayerInventory inventory,
                out MultitoolService tool, out CampaignStateService campaign);
            Assert.IsTrue(inventory.TryAdd("splice_kit", 2));

            var cable = Host("cable").AddComponent<SpliceableCable>();
            cable.ConfigureForTests("test_cable", "b3.test.cable", 8f);

            Assert.IsTrue(cable.CanInteract(player));
            Assert.AreEqual("Splice cable", cable.GetPrompt().Text);

            cable.Interact(player);

            Assert.AreEqual(1, inventory.Count("splice_kit"),
                "Splicing did not consume exactly one splice kit.");
            Assert.AreEqual(92f, tool.Condition, 0.001f,
                "Splicing did not apply the cable-repair condition cost.");
            Assert.IsTrue(campaign.HasWorldFlag("b3.test.cable"));
            Assert.IsTrue(cable.IsSpliced);
            Assert.IsFalse(cable.CanInteract(player));

            cable.Interact(player);
            Assert.AreEqual(1, inventory.Count("splice_kit"),
                "A spliced cable consumed a second kit.");
            Assert.AreEqual(92f, tool.Condition, 0.001f,
                "A spliced cable wore the tool a second time.");
        }

        [Test]
        public void Cable_MissingKitOrBrokenToolRefusesWithoutPayingAnyCost()
        {
            GameObject player = MakePlayer(out PlayerInventory inventory,
                out MultitoolService tool, out CampaignStateService campaign);

            var cable = Host("cable").AddComponent<SpliceableCable>();
            cable.ConfigureForTests("test_cable", "b3.test.cable", 8f);

            // No kit: refuse, no flag, no wear.
            cable.Interact(player);
            Assert.IsFalse(cable.IsSpliced);
            Assert.IsFalse(campaign.HasWorldFlag("b3.test.cable"));
            Assert.AreEqual(100f, tool.Condition, 0.001f);
            Assert.IsNotEmpty(cable.LastRefusal);

            // Kit present but the tool is broken: refuse and do not consume.
            Assert.IsTrue(inventory.TryAdd("splice_kit", 1));
            tool.ConfigureForTests(true, 0f);
            cable.Interact(player);
            Assert.IsFalse(cable.IsSpliced);
            Assert.IsFalse(campaign.HasWorldFlag("b3.test.cable"));
            Assert.AreEqual(1, inventory.Count("splice_kit"),
                "A broken tool consumed a splice kit.");
        }

        [Test]
        public void Bridge_WeightLimitAllowsALightLoadAndRefusesAnOverweightOne()
        {
            GameObject player = MakePlayer(out PlayerInventory inventory,
                out _, out CampaignStateService campaign);
            var bridge = Host("bridge").AddComponent<BridgeTraversal>();
            bridge.ConfigureForTests("test_bridge", "b3.test.bridge", 35f);

            Assert.IsTrue(bridge.TryCross(inventory), "An empty pack was refused.");
            Assert.AreEqual(1, bridge.Crossings);
            Assert.IsTrue(campaign.HasWorldFlag("b3.test.bridge"));
            Assert.That(bridge.LastCrossingWeight, Is.LessThanOrEqualTo(35f));

            int guard = 0;
            while (inventory.Weight <= 35f && inventory.TryAdd("sand", 10) && guard++ < 50) { }
            Assert.That(inventory.Weight, Is.GreaterThan(35f),
                "The test pack did not exceed the bridge limit.");

            Assert.IsFalse(bridge.TryCross(inventory),
                "An overweight pack was allowed across.");
            Assert.AreEqual(1, bridge.Refusals);
            Assert.AreEqual(1, bridge.Crossings,
                "A refused crossing must not count as a crossing.");
            Assert.That(bridge.LastRefusalWeight, Is.GreaterThan(35f));
        }

        [Test]
        public void Flags_SurviveACampaignSnapshotRoundTrip()
        {
            var source = Host("source").AddComponent<CampaignStateService>();
            source.SetWorldFlag("b3.crate.camp.searched");
            source.SetWorldFlag("b3.cable.camp.spliced");
            source.SetWorldFlag("b3.bridge.stream.crossed");

            CampaignSnapshot snapshot = source.Capture();
            var restored = Host("restored").AddComponent<CampaignStateService>();
            restored.Restore(snapshot);

            Assert.IsTrue(restored.HasWorldFlag("b3.crate.camp.searched"));
            Assert.IsTrue(restored.HasWorldFlag("b3.cable.camp.spliced"));
            Assert.IsTrue(restored.HasWorldFlag("b3.bridge.stream.crossed"));
        }
    }
}
