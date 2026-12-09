using System.Collections;
using System.IO;
using LastSignal.Interaction;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    public sealed class AssetVerificationPlayModeTests
    {
        const string SceneName = "AssetVerification";
        const string AuditDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit";

        [UnityTest]
        public IEnumerator SceneLoads_InteractionWorks_NoMissingScripts_AndScreenshot()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;

            var crate = GameObject.Find("OFFICIAL_Crate");
            Assert.IsNotNull(crate, "OFFICIAL_Crate is missing from the scene.");
            var sensor = Object.FindFirstObjectByType<InteractionSensor>();
            Assert.IsNotNull(sensor, "InteractionSensor is missing from the scene.");

            var interactable = crate.GetComponentInChildren<SimpleInteractable>(true);
            Assert.IsNotNull(interactable, "Crate has no SimpleInteractable.");

            // Move the probe to the crate's left side so the higher-priority
            // cable is outside the 2.5 m sensor range.
            var sensorTransform = sensor.transform;
            sensorTransform.position = crate.transform.position + new Vector3(-1.0f, 0.9f, 0f);
            sensorTransform.rotation = Quaternion.LookRotation(
                (crate.transform.position - sensorTransform.position).normalized, Vector3.up);
            sensor.Configure(sensorTransform, 2.5f, true, 0.35f);
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
            yield return null;

            var current = sensor.Scan();
            Assert.AreSame(interactable, current, "Sensor did not select the crate.");
            Assert.AreEqual("Search crate", current.GetPrompt().Text);

            int before = interactable.InteractionCount;
            Assert.IsTrue(sensor.TryInteract(sensor.gameObject), "TryInteract returned false.");
            Assert.AreEqual(before + 1, interactable.InteractionCount);

            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                AssertNoMissingScripts(root);

            // Frame timing sample. This is an editor batchmode observation, not a
            // device performance benchmark.
            const int frames = 60;
            float total = 0f;
            for (int i = 0; i < frames; i++)
            {
                yield return null;
                total += Time.unscaledDeltaTime;
            }
            Debug.Log(string.Format(
                "[PHASE3] Batchmode editor frame interval over {0} frames: {1:F2} ms",
                frames, total / frames * 1000f));

            var camera = Camera.main;
            Assert.IsNotNull(camera, "Main Camera is missing.");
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
            var path = Path.Combine(AuditDir, "phase3_playmode_scene.png");
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Debug.Log("[PHASE3] PlayMode screenshot: " + path);

            Object.Destroy(texture);
            renderTexture.Release();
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
