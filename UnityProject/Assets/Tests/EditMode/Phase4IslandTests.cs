using LastSignal.Interaction;
using LastSignal.Player;
using LastSignal.World;
using NUnit.Framework;
using UnityEngine;

namespace LastSignal.Tests.EditMode
{
    /// <summary>
    /// Phase 4 unit tests for the island layout, the third-person camera rig and
    /// the crate carry arithmetic. Physics-dependent behaviour lives in the
    /// PlayMode suite.
    /// </summary>
    public sealed class IslandLayoutTests
    {
        [Test]
        public void SpawnAndCampAreAboveSeaLevel()
        {
            Assert.That(IslandLayout.Height(IslandLayout.Spawn.x, IslandLayout.Spawn.z),
                Is.GreaterThan(IslandLayout.SeaLevel + 0.5f));
            Assert.That(IslandLayout.Height(IslandLayout.Camp.x, IslandLayout.Camp.z),
                Is.GreaterThan(IslandLayout.SeaLevel + 0.5f));
        }

        [Test]
        public void CoastFallsBelowSeaLevelAtTheMapEdge()
        {
            Assert.That(IslandLayout.Height(0f, -128f), Is.LessThan(IslandLayout.SeaLevel));
            Assert.That(IslandLayout.Height(-128f, 0f), Is.LessThan(IslandLayout.SeaLevel));
            Assert.That(IslandLayout.Height(0f, 128f), Is.LessThan(IslandLayout.SeaLevel));
            Assert.That(IslandLayout.Height(128f, 0f), Is.LessThan(IslandLayout.SeaLevel));
        }

        [Test]
        public void HeightIsDeterministic()
        {
            for (int i = 0; i < 50; i++)
            {
                float x = i * 3.7f - 90f;
                float z = i * -2.9f + 60f;
                Assert.AreEqual(IslandLayout.Height(x, z), IslandLayout.Height(x, z));
            }
        }

        [Test]
        public void RelayPlateauIsFlatAndHigh()
        {
            var plateau = IslandLayout.RelayPlateau;
            float centre = IslandLayout.Height(plateau.x, plateau.z);
            Assert.That(centre, Is.EqualTo(
                IslandLayout.PadHeights[IslandLayout.PadHeights.Length - 1]).Within(0.3f));

            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI / 4f;
                float x = plateau.x + Mathf.Cos(angle) * 4f;
                float z = plateau.z + Mathf.Sin(angle) * 4f;
                Assert.That(IslandLayout.Height(x, z), Is.EqualTo(centre).Within(0.45f));
            }
        }

        [Test]
        public void TrailClearsVegetation()
        {
            foreach (var point in IslandLayout.Trail)
                Assert.That(IslandLayout.IsClearing(point.x, point.y), Is.True,
                    "Trail point " + point + " is not kept clear");
        }

        [Test]
        public void NormalisedHeightIsMonotonicAndBounded()
        {
            Assert.AreEqual(0f, IslandLayout.NormalisedHeight(IslandLayout.TerrainBase), 0.0001f);
            Assert.AreEqual(1f, IslandLayout.NormalisedHeight(IslandLayout.MaxHeight), 0.0001f);
            Assert.That(IslandLayout.NormalisedHeight(IslandLayout.SeaLevel),
                Is.GreaterThan(0f).And.LessThan(0.25f));
        }

        [Test]
        public void SlopeOfSeaFloorIsGentleButCliffsAreSteep()
        {
            // A calm point inland should be walkable.
            float inland = IslandLayout.SlopeDegrees(0f, 20f);
            Assert.That(inland, Is.LessThan(30f));

            // The east rise produces slopes steeper than flat ground somewhere.
            float steepest = 0f;
            for (int i = 0; i < 40; i++)
            {
                float x = 40f + i * 1.5f;
                steepest = Mathf.Max(steepest, IslandLayout.SlopeDegrees(x, 20f));
            }
            Assert.That(steepest, Is.GreaterThan(inland));
        }
    }

    public sealed class ThirdPersonCameraRigTests
    {
        GameObject cameraObject;
        GameObject targetObject;

        [SetUp]
        public void SetUp()
        {
            cameraObject = new GameObject("Camera");
            targetObject = new GameObject("Target");
            targetObject.transform.position = new Vector3(0f, 1f, 0f);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(cameraObject);
            Object.DestroyImmediate(targetObject);
        }

        [Test]
        public void LookInputRotatesYawAndClampsPitch()
        {
            var rig = cameraObject.AddComponent<ThirdPersonCameraRig>();
            rig.Configure(targetObject.transform, ~0, 4f, 1.6f);
            rig.ReadPlayerInput = false;
            rig.SetLookInput(new Vector2(1f, 5f));
            rig.ApplyTransform();

            float pitch = rig.Pitch;
            Assert.That(pitch, Is.GreaterThan(-40f).And.LessThan(70f));

            for (int i = 0; i < 40; i++)
            {
                rig.SetLookInput(new Vector2(0f, 5f));
                rig.ApplyTransform();
            }
            Assert.That(rig.Pitch, Is.LessThanOrEqualTo(70f));
        }

        [Test]
        public void CameraSitsBehindAndAboveThePivot()
        {
            var rig = cameraObject.AddComponent<ThirdPersonCameraRig>();
            rig.Configure(targetObject.transform, ~0, 4f, 1.6f);
            rig.ReadPlayerInput = false;
            rig.SnapBehind(0f);
            rig.ApplyTransform();

            Vector3 offset = cameraObject.transform.position - rig.Pivot;
            Assert.That(offset.magnitude, Is.GreaterThan(2f));
            Assert.That(cameraObject.transform.position.y, Is.GreaterThan(targetObject.transform.position.y));
        }

        [Test]
        public void CompetingColliderShortensCameraDistance()
        {
            var rig = cameraObject.AddComponent<ThirdPersonCameraRig>();
            rig.Configure(targetObject.transform, ~0, 4.5f, 1.6f);
            rig.ReadPlayerInput = false;
            rig.SnapBehind(0f);

            // Wall directly behind the camera.
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position = new Vector3(0f, 1.6f, 2.2f);
            wall.transform.localScale = new Vector3(4f, 3f, 0.2f);
            Physics.SyncTransforms();

            rig.ApplyTransform();
            Assert.That(rig.Distance, Is.LessThan(4.5f));

            Object.DestroyImmediate(wall);
        }
    }

    public sealed class CarryableCrateTests
    {
        GameObject host;
        GameObject bridgeObject;
        CarryableCrate crate;
        PlayerInteractionBridge bridge;

        [SetUp]
        public void SetUp()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(20f, 1f, 20f);
            floor.layer = 8;

            host = new GameObject("Player");
            host.transform.position = new Vector3(0f, 0f, 0f);
            bridge = host.AddComponent<PlayerInteractionBridge>();

            crate = new GameObject("Crate").AddComponent<CarryableCrate>();
            crate.transform.position = new Vector3(0f, 0f, 1.5f);

            var box = crate.gameObject.AddComponent<BoxCollider>();
            box.size = Vector3.one * 0.6f;
            crate.Configure("crate", "Lift", 2.6f, ~0, 3.2f);
            Physics.SyncTransforms();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            Object.DestroyImmediate(crate.gameObject);
            var floor = GameObject.Find("Floor");
            if (floor != null) Object.DestroyImmediate(floor);
        }

        [Test]
        public void CrateStartsFreeWithLiftPrompt()
        {
            Assert.IsFalse(crate.IsCarried);
            Assert.AreEqual("Lift", crate.GetPrompt().Verb);
            Assert.AreEqual("crate", crate.GetPrompt().TargetName);
        }

        [Test]
        public void CarryingAttachesCrateAndBlocksSecondPickup()
        {
            var other = new GameObject("OtherCrate").AddComponent<CarryableCrate>();
            other.Configure("crate", "Lift", 2.6f, ~0, 3.2f);
            try
            {
                Assert.IsTrue(bridge.TryBeginCarry(crate));
                Assert.IsTrue(crate.IsCarried);
                Assert.AreSame(crate, bridge.CarriedCrate);

                // The single carry slot must reject a different crate while the
                // hands are full, and accept the same crate idempotently.
                Assert.IsFalse(bridge.TryBeginCarry(other),
                    "A second crate must not be carried at the same time.");
                Assert.IsTrue(bridge.TryBeginCarry(crate));
                Assert.IsFalse(other.IsCarried);

                bridge.ReleaseCarry(crate);
                Assert.IsFalse(crate.IsCarried);
                Assert.IsNull(bridge.CarriedCrate);
            }
            finally
            {
                Object.DestroyImmediate(other.gameObject);
            }
        }

        [Test]
        public void PlacingOnTopOfAnotherCrateStacks()
        {
            var lower = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lower.name = "LowerCrate";
            lower.transform.position = new Vector3(0f, 0.3f, 3f);
            lower.transform.localScale = Vector3.one * 0.6f;
            lower.layer = 8;
            Physics.SyncTransforms();

            bridge.TryBeginCarry(crate);
            bool placed = crate.TryPlaceAt(new Vector3(0f, 0.62f, 3f), out Vector3 position);
            Assert.IsTrue(placed, "Placement on a supporting collider failed.");
            Assert.That(position.y, Is.GreaterThan(0.5f),
                "Placed crate should rest on top of the lower crate.");

            Object.DestroyImmediate(lower);
        }

        [Test]
        public void PlacingOverNothingIsRefused()
        {
            bridge.TryBeginCarry(crate);
            bool placed = crate.TryPlaceAt(new Vector3(50f, 0.6f, 50f), out _);
            Assert.IsFalse(placed, "Crate must not be placed over empty space.");
            Assert.IsTrue(crate.IsCarried);
        }
    }
}
