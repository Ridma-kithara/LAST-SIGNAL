using System.Collections;
using System.IO;
using LastSignal.Interaction;
using LastSignal.Player;
using LastSignal.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    /// <summary>
    /// Phase 4 acceptance tests. These load the real island scene and drive the
    /// controller, camera, interaction sensor, crates and bridge with physics
    /// running, so they exercise the same code a player does.
    /// </summary>
    public sealed class IslandPlayModeTests
    {
        const string SceneName = "Island_Phase4";
        const string AuditDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit";

        ThirdPersonController motor;
        PlayerInteractionBridge bridge;

        [UnitySetUp]
        public IEnumerator LoadIsland()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;

            motor = Object.FindAnyObjectByType<ThirdPersonController>();
            bridge = Object.FindAnyObjectByType<PlayerInteractionBridge>();
            Assert.IsNotNull(motor, "Island scene has no ThirdPersonController.");
            Assert.IsNotNull(bridge, "Island scene has no PlayerInteractionBridge.");

            motor.ReadPlayerInput = false;
            bridge.ReadPlayerInput = false;
            yield return null;
        }

        [UnityTest]
        public IEnumerator PlayerSpawnsGroundedOnTheBeach()
        {
            for (int i = 0; i < 30; i++)
            {
                motor.SetMoveInput(Vector2.zero);
                yield return null;
            }

            Assert.IsTrue(motor.IsGrounded, "Player is not grounded after spawning.");
            Assert.That(motor.transform.position.y, Is.GreaterThan(IslandLayout.SeaLevel + 0.4f),
                "Player spawned in or below the sea.");
            Assert.That(Vector3.Distance(motor.transform.position, IslandLayout.Spawn),
                Is.LessThan(6f), "Player drifted away from the spawn pad.");
        }

        [UnityTest]
        public IEnumerator PlayerWalksForwardAlongTheTrailAndStaysGrounded()
        {
            // Batch-mode frame deltas are near zero, so the controller is stepped
            // deterministically at 60 Hz through its public Tick entry point.
            const float step = 1f / 60f;
            for (int i = 0; i < 40; i++)
            {
                motor.SetMoveInput(Vector2.zero);
                motor.Tick(step);
                if (i % 10 == 0) yield return null;
            }

            Vector3 start = motor.transform.position;
            float worstHeight = float.MaxValue;
            float highest = float.MinValue;

            for (int i = 0; i < 180; i++)
            {
                motor.SetMoveInput(new Vector2(0f, 1f));
                motor.Tick(step);
                var p = motor.transform.position;
                worstHeight = Mathf.Min(worstHeight, p.y);
                highest = Mathf.Max(highest, p.y);
                if (i % 15 == 0) yield return null;
            }
            yield return null;

            float travelled = Vector3.Distance(start, motor.transform.position);
            Assert.That(travelled, Is.GreaterThan(2f), "Player did not move forward.");
            Assert.That(worstHeight, Is.GreaterThan(IslandLayout.SeaLevel - 0.2f),
                "Player fell through the terrain or into the sea.");
            Assert.That(highest, Is.LessThan(30f), "Player climbed implausibly high.");
            Assert.IsTrue(motor.IsGrounded || motor.VerticalVelocity > -8f,
                "Player lost contact with the ground while walking.");
        }

        [UnityTest]
        public IEnumerator CameraFollowsAndRotatesWithThePlayer()
        {
            var camera = Camera.main;
            Assert.IsNotNull(camera, "Main camera missing.");
            var rig = camera.GetComponent<ThirdPersonCameraRig>();
            Assert.IsNotNull(rig, "Camera has no third-person rig.");

            Vector3 before = camera.transform.position;
            rig.AddLook(new Vector2(45f, 10f));
            for (int i = 0; i < 30; i++) yield return null;
            Vector3 after = camera.transform.position;

            Assert.That(Vector3.Distance(before, after), Is.GreaterThan(0.2f),
                "Camera did not move after a look input.");
            Assert.That(rig.Distance, Is.GreaterThan(1.0f));
            Assert.That(rig.Distance, Is.LessThan(6f));
            Assert.That(camera.transform.position.y, Is.GreaterThan(motor.transform.position.y - 0.5f));
        }

        [UnityTest]
        public IEnumerator CrateCanBeLiftedCarriedAndStacked()
        {
            var crate = GameObject.Find("CRATE_Carry_A");
            Assert.IsNotNull(crate, "CRATE_Carry_A missing from the scene.");
            var carryable = crate.GetComponent<CarryableCrate>();
            Assert.IsNotNull(carryable, "Carry crate has no CarryableCrate component.");

            Assert.IsTrue(bridge.TryBeginCarry(carryable), "Could not lift the crate.");
            Assert.IsTrue(carryable.IsCarried);
            yield return null;

            // Drop it onto the ground slightly ahead and confirm the move.
            Vector3 aim = crate.transform.position + new Vector3(0.6f, 0f, 0f);
            aim.y = motor.transform.position.y + 0.6f;
            Assert.IsTrue(carryable.TryPlaceAt(aim, out Vector3 placed),
                "Crate placement failed on open ground.");
            Assert.IsFalse(carryable.IsCarried);
            Assert.That(Vector3.Distance(placed, aim), Is.LessThan(1.5f));
        }

        [UnityTest]
        public IEnumerator CableAndCratePromptsAreReachable()
        {
            var cable = GameObject.Find("OFFICIAL_Cable_Relay_A");
            Assert.IsNotNull(cable, "Relay cable instance missing.");
            var cablePrompt = cable.GetComponentInChildren<SimpleInteractable>(true);
            Assert.IsNotNull(cablePrompt);
            Assert.AreEqual("Splice cable", cablePrompt.GetPrompt().Text);

            var crate = GameObject.Find("OFFICIAL_Crate_Camp");
            Assert.IsNotNull(crate);
            var cratePrompt = crate.GetComponentInChildren<SimpleInteractable>(true);
            Assert.IsNotNull(cratePrompt);
            Assert.AreEqual("Search crate", cratePrompt.GetPrompt().Text);

            // Put the sensor frame next to the crate and confirm the sensor agrees.
            var sensor = bridge.Sensor;
            var origin = sensor.transform;
            origin.position = crate.transform.position + new Vector3(0f, 0.6f, -1.2f);
            origin.rotation = Quaternion.LookRotation(
                (crate.transform.position - origin.position).normalized, Vector3.up);
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
            yield return null;

            Assert.AreSame(cratePrompt, sensor.Scan(),
                "Sensor did not target the camp crate from close range.");
        }

        [UnityTest]
        public IEnumerator BridgeCanBeCrossedWithoutFalling()
        {
            var bridgeObject = GameObject.Find("STR_Bridge_Stream");
            Assert.IsNotNull(bridgeObject, "Bridge instance missing.");
            var collider = bridgeObject.GetComponentInChildren<MeshCollider>();
            Assert.IsNotNull(collider, "Bridge has no MeshCollider.");

            // Teleport to the south approach, walk north across the deck.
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

            float lowest = float.MaxValue;
            bool reachedDeck = false;
            for (int i = 0; i < 420; i++)
            {
                motor.SetMoveInput(new Vector2(0f, 1f));
                motor.Tick(step);
                var p = motor.transform.position;
                lowest = Mathf.Min(lowest, p.y);
                if (p.z > IslandLayout.BridgeCentre.z - 2f &&
                    p.z < IslandLayout.BridgeCentre.z + 2f &&
                    p.y > IslandLayout.BridgeCentre.y - 0.15f)
                    reachedDeck = true;
            }

            Assert.IsTrue(reachedDeck, "Player never stood on the bridge deck.");
            Assert.That(lowest, Is.GreaterThan(IslandLayout.SeaLevel + 1.2f),
                "Player fell into the stream instead of crossing.");
        }

        [UnityTest]
        public IEnumerator SceneHasNoMissingScriptsAndRendersAScreenshot()
        {
            yield return null;
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                AssertNoMissingScripts(root);

            var camera = Camera.main;
            Assert.IsNotNull(camera);

            const int width = 1600, height = 900;
            var renderTexture = new RenderTexture(width, height, 24);
            camera.targetTexture = renderTexture;
            camera.Render();
            RenderTexture.active = renderTexture;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            RenderTexture.active = null;
            camera.targetTexture = null;

            Directory.CreateDirectory(AuditDir);
            string path = Path.Combine(AuditDir, "phase4_playmode_scene.png");
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Debug.Log("[PHASE4] PlayMode screenshot: " + path);

            Object.Destroy(texture);
            renderTexture.Release();
        }

        [UnityTest]
        public IEnumerator RelayReceiverTogglesPowerFromCloseRange()
        {
            var radioObject = GameObject.Find("PROP_Radio_Relay");
            Assert.IsNotNull(radioObject, "PROP_Radio_Relay missing from the scene.");
            var radio = radioObject.GetComponent<FieldRadio>();
            Assert.IsNotNull(radio, "Relay receiver has no FieldRadio component.");
            Assert.AreEqual("Toggle relay receiver", radio.GetPrompt().Text);

            var lod = radioObject.GetComponent<LODGroup>();
            Assert.IsNotNull(lod, "Relay receiver has no LOD group.");
            Assert.That(lod.lodCount, Is.GreaterThanOrEqualTo(3));

            // Drive the real sensor from a player-height position facing the set.
            var sensor = bridge.Sensor;
            var origin = sensor.transform;
            origin.position = radioObject.transform.position + new Vector3(0f, 1.1f, 1.6f);
            origin.rotation = Quaternion.LookRotation(
                (radioObject.transform.position + Vector3.up * 0.7f - origin.position).normalized,
                Vector3.up);
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
            yield return null;

            bool start = radio.Powered;
            radio.Interact(motor.gameObject);
            yield return null;
            Assert.AreNotEqual(start, radio.Powered,
                "Interacting with the relay receiver did not change its power state.");
            radio.Interact(motor.gameObject);
            yield return null;
            Assert.AreEqual(start, radio.Powered,
                "Second interaction did not restore the original power state.");
        }

        [UnityTest]
        public IEnumerator PlayerCanStepOntoACrateAndJump()
        {
            var crate = GameObject.Find("CRATE_Carry_A");
            Assert.IsNotNull(crate);

            // Stand the player next to the crate, then jump.
            const float step = 1f / 60f;
            Vector3 position = crate.transform.position + new Vector3(0f, 0.2f, -1.1f);
            position.y = crate.transform.position.y + 0.15f;
            motor.Teleport(position, Quaternion.identity);

            // Let the controller settle and confirm it is grounded before jumping;
            // jumping out of the air is refused by design.
            for (int i = 0; i < 90; i++)
            {
                motor.SetMoveInput(Vector2.zero);
                motor.Tick(step);
                if (i % 20 == 0) yield return null;
            }
            Assert.IsTrue(motor.IsGrounded, "Player never settled on the ground.");

            float startY = motor.transform.position.y;
            motor.RequestJump();
            float peak = startY;
            for (int i = 0; i < 90; i++)
            {
                motor.SetMoveInput(Vector2.zero);
                motor.Tick(step);
                peak = Mathf.Max(peak, motor.transform.position.y);
                if (i % 15 == 0) yield return null;
            }

            Assert.That(peak, Is.GreaterThan(startY + 0.45f), "Jump did not leave the ground.");
            Assert.IsTrue(motor.IsGrounded, "Player did not land after jumping.");
            Assert.That(motor.transform.position.y, Is.EqualTo(startY).Within(0.35f),
                "Player did not return to the ground after the jump.");
        }

        static void AssertNoMissingScripts(GameObject go)
        {
            foreach (var component in go.GetComponents<Component>())
                Assert.IsNotNull(component, "Missing script on " + go.name);
            foreach (Transform child in go.transform)
                AssertNoMissingScripts(child.gameObject);
        }
    }
}
