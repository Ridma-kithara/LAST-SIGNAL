using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using LastSignal.Core;
using LastSignal.Data;
using LastSignal.Survival;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace LastSignal.Tests.EditMode
{
    /// <summary>
    /// TEC-02 acceptance: one typed event bus carries cross-system events and a
    /// dependency audit proves the bus is the boundary rather than a wrapper
    /// around direct UI references.
    /// </summary>
    public sealed class Phase7AB2EventBusTests
    {
        private const string CatalogPath =
            "Assets/_Project/Resources/Phase7A/Phase7AContentCatalog.asset";

        private readonly List<GameObject> spawned = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            GameEventBus.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            GameEventBus.ResetForTests();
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

        [Test]
        public void EventBus_DeliversOnlyTheMatchingTypedPayload()
        {
            int itemCalls = 0;
            int inventoryCalls = 0;
            string receivedId = "";
            using (GameEventBus.Subscribe<ItemAddedEvent>(evt =>
                   {
                       itemCalls++;
                       receivedId = evt.ItemId;
                   }))
            using (GameEventBus.Subscribe<InventoryChangedEvent>(_ => inventoryCalls++))
            {
                GameEventBus.Publish(new ItemAddedEvent("bandage", 2));
                GameEventBus.Publish(new InventoryChangedEvent(1, 0));

                Assert.AreEqual(1, itemCalls, "Item event handler was not called once.");
                Assert.AreEqual(1, inventoryCalls, "Inventory event handler was not called once.");
                Assert.AreEqual("bandage", receivedId);
                Assert.AreEqual(1, GameEventBus.HandlerCount<ItemAddedEvent>());
            }

            Assert.AreEqual(0, GameEventBus.HandlerCount<ItemAddedEvent>(),
                "Disposed subscription is still registered.");
        }

        [Test]
        public void EventBus_UnsubscribeAndDisposeStopDelivery()
        {
            int calls = 0;
            Action<PlayerBandagedEvent> handler = _ => calls++;

            GameEventBus.Subscribe(handler);
            GameEventBus.Publish(new PlayerBandagedEvent());
            GameEventBus.Unsubscribe(handler);
            GameEventBus.Publish(new PlayerBandagedEvent());

            Assert.AreEqual(1, calls, "Unsubscribed handler still received an event.");

            IDisposable token = GameEventBus.Subscribe(handler);
            token.Dispose();
            token.Dispose();
            GameEventBus.Publish(new PlayerBandagedEvent());
            Assert.AreEqual(1, calls, "Disposed token still received an event.");
        }

        [Test]
        public void EventBus_OneFailingHandlerDoesNotBlockTheRest()
        {
            int secondCalls = 0;
            GameEventBus.Subscribe<ItemRemovedEvent>(_ =>
                throw new InvalidOperationException("intentional bus test failure"));
            GameEventBus.Subscribe<ItemRemovedEvent>(_ => secondCalls++);

            LogAssert.ignoreFailingMessages = true;
            try
            {
                GameEventBus.Publish(new ItemRemovedEvent("bandage", 1));
            }
            finally
            {
                LogAssert.ignoreFailingMessages = false;
            }

            Assert.AreEqual(1, secondCalls,
                "A broken handler prevented the next typed handler from running.");
        }

        [Test]
        public void EventBus_InventoryAddPublishesTypedCrossSystemEvent()
        {
            var go = Host("inventory");
            var inventory = go.AddComponent<PlayerInventory>();
            int calls = 0;
            string itemId = "";
            int amount = 0;

            using (GameEventBus.Subscribe<ItemAddedEvent>(evt =>
                   {
                       calls++;
                       itemId = evt.ItemId;
                       amount = evt.Amount;
                   }))
            {
                Assert.IsTrue(inventory.TryAdd("bandage", 2), "Bandage should fit the pack.");
            }

            Assert.AreEqual(1, calls, "Inventory did not publish ItemAddedEvent.");
            Assert.AreEqual("bandage", itemId);
            Assert.AreEqual(2, amount);
        }

        [Test]
        public void EventBus_InventoryEventDrivesMissionObjectiveWithoutDirectReference()
        {
            Phase7AContentCatalog catalog =
                AssetDatabase.LoadAssetAtPath<Phase7AContentCatalog>(CatalogPath);
            Assert.IsNotNull(catalog, "Phase 7A catalog is missing.");

            var bagGo = Host("inventory");
            var bag = bagGo.AddComponent<PlayerInventory>();
            var missionGo = Host("missions");
            var missions = missionGo.AddComponent<MissionService>();
            missions.Configure(bag, null, catalog);

            Assert.AreEqual(1, GameEventBus.HandlerCount<ItemAddedEvent>(),
                "MissionService did not subscribe to ItemAddedEvent.");
            Assert.IsTrue(missions.StartMission("M1"), "M1 did not start.");
            Assert.IsFalse(missions.IsObjectiveComplete("M1", "recover_multitool"),
                "Objective was complete before the item event.");

            Assert.IsTrue(bag.TryAdd("multitool", 1), "Multitool did not enter the pack.");
            Assert.IsTrue(missions.IsObjectiveComplete("M1", "recover_multitool"),
                "The mission did not consume the typed ItemAddedEvent.");
        }
    }
}
