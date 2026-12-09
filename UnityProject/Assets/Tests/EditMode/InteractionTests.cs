using System.Collections.Generic;
using LastSignal.Interaction;
using NUnit.Framework;
using UnityEngine;

namespace LastSignal.Tests.EditMode
{
    public sealed class InteractionTests
    {
        readonly List<GameObject> created = new List<GameObject>();

        GameObject Create(string name)
        {
            var go = new GameObject(name);
            created.Add(go);
            return go;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var go in created)
                if (go != null) Object.DestroyImmediate(go);
            created.Clear();
        }

        [Test]
        public void PromptNamesObjectAndVerb()
        {
            var go = Create("Crate");
            var interactable = go.AddComponent<SimpleInteractable>();
            interactable.Configure("crate", "Search", 2.5f, 1.2f, 10);

            var prompt = interactable.GetPrompt();
            Assert.AreEqual("Search crate", prompt.Text);
            Assert.IsFalse(prompt.Text.ToLowerInvariant().Contains("use"));
            Assert.IsFalse(prompt.IsInstant);
            Assert.That(prompt.HoldDuration, Is.EqualTo(1.2f).Within(0.001f));
        }

        [Test]
        public void OneShotDisablesAfterInteraction()
        {
            var go = Create("Crate");
            var interactable = go.AddComponent<SimpleInteractable>();
            interactable.Configure("crate", "Search", 2.5f, 1.2f, 10);
            interactable.OneShot = true;

            Assert.IsTrue(interactable.CanInteract(null));
            interactable.Interact(null);
            Assert.AreEqual(1, interactable.InteractionCount);
            Assert.IsFalse(interactable.CanInteract(null));
        }

        [Test]
        public void SensorFindsTargetInRange()
        {
            var target = CreateTarget("Crate", new Vector3(0f, 0f, 2f), 5f, 0);
            var sensor = CreateSensor(new Vector3(0f, 0f, 0f), 5f, false);

            var current = sensor.Scan();
            Assert.AreSame(target, current);
            Assert.AreEqual("Search crate", current.GetPrompt().Text);
        }

        [Test]
        public void SensorRejectsTargetOutOfRange()
        {
            CreateTarget("Crate", new Vector3(0f, 0f, 10f), 5f, 0);
            var sensor = CreateSensor(Vector3.zero, 5f, false);
            Assert.IsNull(sensor.Scan());
        }

        [Test]
        public void SensorPrefersHigherPriority()
        {
            var low = CreateTarget("Low", new Vector3(0f, 0f, 1f), 5f, 0);
            var high = CreateTarget("High", new Vector3(0f, 0f, 3f), 5f, 100);
            var sensor = CreateSensor(Vector3.zero, 5f, false);

            sensor.Scan();
            Assert.AreSame(high, sensor.Current);
            Assert.AreNotSame(low, sensor.Current);
        }

        [Test]
        public void SensorCyclesOverlappingTargets()
        {
            CreateTarget("A", new Vector3(0f, 0f, 1f), 5f, 0);
            CreateTarget("B", new Vector3(0f, 0f, 2f), 5f, 0);
            var sensor = CreateSensor(Vector3.zero, 5f, false);

            var first = sensor.Scan();
            Assert.IsNotNull(first);
            Assert.IsTrue(sensor.CycleTarget());
            Assert.AreNotSame(first, sensor.Current);
            Assert.IsTrue(sensor.CycleTarget());
            Assert.AreSame(first, sensor.Current);
        }

        [Test]
        public void SensorRunsInteraction()
        {
            var target = CreateTarget("Crate", new Vector3(0f, 0f, 1.5f), 5f, 0);
            var sensor = CreateSensor(Vector3.zero, 5f, false);
            sensor.Scan();

            Assert.IsTrue(sensor.TryInteract(sensor.gameObject));
            Assert.AreEqual(1, target.InteractionCount);
        }

        SimpleInteractable CreateTarget(string name, Vector3 position, float range, int priority)
        {
            var go = Create(name);
            go.transform.position = position;
            var collider = go.AddComponent<BoxCollider>();
            collider.size = Vector3.one;
            var interactable = go.AddComponent<SimpleInteractable>();
            interactable.Configure(name.ToLowerInvariant(), "Search", range, 1f, priority);
            Physics.SyncTransforms();
            return interactable;
        }

        InteractionSensor CreateSensor(Vector3 position, float range, bool facing)
        {
            var go = Create("Sensor");
            go.transform.position = position;
            var sensor = go.AddComponent<InteractionSensor>();
            sensor.Configure(go.transform, range, facing, -1f);
            Physics.SyncTransforms();
            return sensor;
        }
    }
}
