using LastSignal.Interaction;
using LastSignal.World;
using NUnit.Framework;
using UnityEngine;

namespace LastSignal.Tests.EditMode
{
    /// <summary>
    /// The original field radio only toggles standby power and display emission.
    /// These tests pin that narrow contract so no story event or invented
    /// transmission behaviour can creep into the component.
    /// </summary>
    public sealed class FieldRadioTests
    {
        GameObject host;
        FieldRadio radio;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("Radio");
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(host.transform, false);
            radio = host.AddComponent<FieldRadio>();
            radio.Configure("relay receiver", "Toggle", 2.4f, 0f, 4);
            radio.SetPowered(true);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
        }

        [Test]
        public void PromptIsVerbPlusTarget()
        {
            Assert.AreEqual("Toggle relay receiver", radio.GetPrompt().Text);
            Assert.IsTrue(radio.GetPrompt().IsValid);
        }

        [Test]
        public void InteractFlipsPowerBothWays()
        {
            var interactor = new GameObject("Interactor");
            try
            {
                bool start = radio.Powered;
                radio.Interact(interactor);
                Assert.AreNotEqual(start, radio.Powered);
                radio.Interact(interactor);
                Assert.AreEqual(start, radio.Powered);
            }
            finally
            {
                Object.DestroyImmediate(interactor);
            }
        }

        [Test]
        public void SetPoweredIsIdempotent()
        {
            radio.SetPowered(false);
            Assert.IsFalse(radio.Powered);
            radio.SetPowered(false);
            Assert.IsFalse(radio.Powered);
            radio.SetPowered(true);
            Assert.IsTrue(radio.Powered);
        }

        [Test]
        public void RadioHasNoStoryOrTransmissionApi()
        {
            foreach (var method in typeof(FieldRadio).GetMethods(
                         System.Reflection.BindingFlags.Public |
                         System.Reflection.BindingFlags.Instance |
                         System.Reflection.BindingFlags.DeclaredOnly))
            {
                string name = method.Name.ToLowerInvariant();
                Assert.That(name, Does.Not.Contain("transmit"),
                    "Field radio must not expose transmission behaviour.");
                Assert.That(name, Does.Not.Contain("broadcast"),
                    "Field radio must not expose broadcast behaviour.");
                Assert.That(name, Does.Not.Contain("story"),
                    "Field radio must not trigger story events.");
            }
        }
    }

    public sealed class QualityTierControllerTests
    {
        [Test]
        public void ApplyClampsTierToSupportedRange()
        {
            var go = new GameObject("Quality");
            var controller = go.AddComponent<QualityTierController>();
            try
            {
                controller.Apply(99);
                Assert.AreEqual(3, controller.ActiveTier);
                controller.Apply(-5);
                Assert.AreEqual(0, controller.ActiveTier);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TiersOrderCostMonotonically()
        {
            var go = new GameObject("Quality");
            var controller = go.AddComponent<QualityTierController>();
            try
            {
                controller.Apply(0);
                float lowShadow = QualitySettings.shadowDistance;
                int lowMip = QualitySettings.globalTextureMipmapLimit;
                controller.Apply(2);
                float highShadow = QualitySettings.shadowDistance;
                int highMip = QualitySettings.globalTextureMipmapLimit;

                Assert.That(highShadow, Is.GreaterThan(lowShadow));
                Assert.That(highMip, Is.LessThanOrEqualTo(lowMip));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TierNamesAreHumanReadable()
        {
            Assert.AreEqual("Low", QualityTierController.TierName(0));
            Assert.AreEqual("Medium", QualityTierController.TierName(1));
            Assert.AreEqual("High", QualityTierController.TierName(2));
            Assert.AreEqual("Ultra", QualityTierController.TierName(3));
        }
    }
}
