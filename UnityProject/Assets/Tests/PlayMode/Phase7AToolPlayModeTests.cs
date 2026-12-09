using System.Collections;
using System.IO;
using System.Linq;
using LastSignal.Game;
using LastSignal.Interaction;
using LastSignal.Player;
using LastSignal.Survival;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    /// <summary>
    /// TUL-01 play-mode acceptance: recover the multitool in the shipped scene,
    /// show the first-person model, use its pry function on a real world target
    /// and capture the interaction as evidence.
    /// </summary>
    public sealed class Phase7AToolPlayModeTests
    {
        private const string SceneName = "Island_Phase6";
        private const int TestSlot = 3;
        private const string EvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/Phase7A";

        [UnityTest]
        public IEnumerator Multitool_EquipsShowsModelAndPriesARealTarget()
        {
            SaveGameService.Delete(TestSlot);
            GameSession.CurrentSlot = TestSlot;
            GameSession.ClearRestore();
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;
            yield return null;

            GameObject player = GameObject.Find("PLAYER_Island");
            Assert.IsNotNull(player, "Phase 6 player is missing.");
            PlayerInventory inventory = Object.FindAnyObjectByType<PlayerInventory>();
            MultitoolService tool = Object.FindAnyObjectByType<MultitoolService>();
            MultitoolView view = Object.FindAnyObjectByType<MultitoolView>();
            ThirdPersonCameraRig rig = Object.FindAnyObjectByType<ThirdPersonCameraRig>();
            Assert.IsNotNull(inventory);
            Assert.IsNotNull(tool, "The scene has no MultitoolService.");
            Assert.IsNotNull(view, "The first-person multitool view is missing from the camera.");
            Assert.IsNotNull(rig);

            Assert.IsFalse(tool.Owned, "The multitool must start as a wreck pickup.");
            Assert.IsTrue(inventory.TryAdd("multitool", 1));
            yield return null;
            Assert.IsTrue(tool.Owned, "Adding the multitool did not grant it.");
            Assert.IsTrue(tool.Equipped, "The recovered multitool should be in hand.");
            Assert.IsTrue(view.Visible, "The first-person model is not visible.");

            MultitoolTarget target = Object.FindObjectsByType<MultitoolTarget>(FindObjectsSortMode.None)
                .FirstOrDefault(t => t.Material == ToolTargetMaterial.Wood &&
                                     t.RequiredFunction == MultitoolFunction.Pry);
            Assert.IsNotNull(target, "The wreck has no pry target.");
            MultitoolTarget cable = Object.FindObjectsByType<MultitoolTarget>(FindObjectsSortMode.None)
                .FirstOrDefault(t => t.Material == ToolTargetMaterial.Cable &&
                                     t.RequiredFunction == MultitoolFunction.Cut);
            Assert.IsNotNull(cable, "The wreck has no cut target.");
            MultitoolTarget fastener = Object.FindObjectsByType<MultitoolTarget>(FindObjectsSortMode.None)
                .FirstOrDefault(t => t.Material == ToolTargetMaterial.Fastener &&
                                     t.RequiredFunction == MultitoolFunction.Screw);
            Assert.IsNotNull(fastener, "The wreck has no screw target.");

            ThirdPersonController motor = player.GetComponent<ThirdPersonController>();
            if (motor != null) motor.enabled = false;
            InteractionSensor sensor = player.GetComponent<InteractionSensor>();
            if (sensor != null) sensor.Configure(player.transform, 4f, false, 0f);

            Vector3 focus = target.transform.position;
            player.transform.position = focus + new Vector3(0f, -1.2f, -0.9f);
            if (rig != null)
            {
                rig.ReadPlayerInput = false;
                rig.enabled = false;
            }
            Camera camera = Camera.main;
            Assert.IsNotNull(camera);
            Vector3 cameraPosition = focus + new Vector3(0.45f, 0.15f, -0.85f);
            camera.transform.position = cameraPosition;
            camera.transform.rotation = Quaternion.LookRotation(
                focus - cameraPosition, Vector3.up);
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();

            float before = tool.Condition;
            tool.SelectFunction(MultitoolFunction.Pry);
            Assert.IsTrue(target.CanInteract(player), "The pry target is not available.");
            target.Interact(player);
            yield return null;

            Assert.IsTrue(target.Complete, "The pry interaction did not complete.");
            Assert.AreEqual(MultitoolFunction.Pry, target.LastUsedFunction);
            Assert.That(tool.Condition, Is.LessThan(before),
                "The interaction did not consume condition.");
            Assert.IsTrue(view.Visible);
            Assert.AreEqual(MultitoolFunction.Pry, view.LastPlayedFunction);

            float beforeCut = tool.Condition;
            tool.SelectFunction(MultitoolFunction.Cut);
            Assert.IsTrue(cable.CanInteract(player), "The cut target is not available.");
            cable.Interact(player);
            yield return null;
            Assert.IsTrue(cable.Complete, "The cut interaction did not complete.");
            Assert.AreEqual(MultitoolFunction.Cut, cable.LastUsedFunction);
            Assert.That(tool.Condition, Is.LessThan(beforeCut),
                "Cutting did not consume condition.");

            float beforeScrew = tool.Condition;
            tool.SelectFunction(MultitoolFunction.Screw);
            Assert.IsTrue(fastener.CanInteract(player), "The screw target is not available.");
            fastener.Interact(player);
            yield return null;
            Assert.IsTrue(fastener.Complete, "The screw interaction did not complete.");
            Assert.AreEqual(MultitoolFunction.Screw, fastener.LastUsedFunction);
            Assert.That(tool.Condition, Is.LessThan(beforeScrew),
                "Screwing did not consume condition.");
            tool.SelectFunction(MultitoolFunction.Pry);

            // The interaction happened at the wreck. Step back for the evidence
            // frame so the first-person model is not clipped by the fuselage the
            // player was standing beside.
            Vector3 open = new Vector3(2.6f, 2.0f, -79.6f);
            player.transform.position = new Vector3(-0.8f, 0f, -82.9f);
            camera.transform.position = open;
            camera.transform.rotation = Quaternion.LookRotation(
                new Vector3(-1.2f, 1.1f, -84.4f) - open, Vector3.up);
            Physics.SyncTransforms();
            yield return null;

            yield return Capture(camera, "PHASE_7A_B2_MULTITOOL_INTERACTION");
        }

        private static IEnumerator Capture(Camera camera, string name)
        {
            Directory.CreateDirectory(EvidenceDir);
            string path = Path.Combine(EvidenceDir, name + ".png");
            if (File.Exists(path)) File.Delete(path);

            const int width = 1600;
            const int height = 900;
            var renderTexture = new RenderTexture(width, height, 24);
            camera.targetTexture = renderTexture;
            camera.Render();
            RenderTexture.active = renderTexture;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            RenderTexture.active = null;
            camera.targetTexture = null;

            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.Destroy(texture);
            renderTexture.Release();
            Object.Destroy(renderTexture);
            yield return null;

            Assert.IsTrue(File.Exists(path) && new FileInfo(path).Length > 1000,
                "Multitool screenshot was not written: " + path);
            Debug.Log("[PHASE7A] Multitool capture: " + path);
        }
    }
}
