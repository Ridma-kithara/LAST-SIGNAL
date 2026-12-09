using System.IO;
using LastSignal.Survival;
using LastSignal.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Captures editor renders of the Phase 6 additions: the canon dune shelter,
    /// the camp workbench and storage, the wreck evidence set, resource nodes,
    /// the stream hazard and an island overview. These are composition evidence,
    /// not gameplay or performance captures; the built-player smoke test owns
    /// the runtime HUD/panel captures.
    /// </summary>
    public static class Phase6Evidence
    {
        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        private const string ScenePath = "Assets/_Project/Scenes/Island_Phase6.unity";
        private const string EvidenceRoot = ProjectRoot +
            "/Documentation/04_Audit/Evidence/Phase6/scene";

        [MenuItem("LAST SIGNAL/Phase 6 - Capture Scene Evidence")]
        public static void CaptureSceneViews()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Directory.CreateDirectory(EvidenceRoot);

            // Mid-morning light keeps the interior readable; the scene's default
            // time of day is late afternoon and leaves the shelter in shadow.
            var clock = Object.FindAnyObjectByType<IslandTimeOfDay>();
            if (clock != null) clock.SetHour(9.4f);

            CaptureView("00_warmup", new Vector3(-6f, 4.5f, -79f),
                new Vector3(-13f, 1.5f, -72f), 55f);
            File.Delete(Path.Combine(EvidenceRoot, "00_warmup.png"));

            CaptureView("01_dune_shelter_exterior", At(-7.4f, -66.2f, 2.4f),
                new Vector3(-13f, IslandLayout.Height(-13f, -72f) + 1.5f, -72f), 54f);
            AddFill("P6CAPTURE_ShelterFill", At(-13f, -71.8f, 1.7f),
                new Color(1f, 0.82f, 0.60f), 3.0f, 7f);
            AddFill("P6CAPTURE_ShelterDoorFill", At(-12.6f, -69.2f, 1.9f),
                new Color(1f, 0.88f, 0.70f), 1.8f, 5f);
            CaptureView("02_dune_shelter_interior", At(-11.9f, -70.3f, 1.55f),
                new Vector3(-14.2f, IslandLayout.Height(-13f, -72f) + 0.55f, -73.1f), 64f);
            CaptureView("03_tide_keeper_lintel", At(-12.5f, -67.2f, 1.65f),
                new Vector3(-12.53f, IslandLayout.Height(-13f, -72f) + 1.82f, -70.0f), 40f);
            AddFill("P6CAPTURE_BenchFill", At(0.4f, -55.4f, 2.0f),
                new Color(1f, 0.86f, 0.66f), 2.4f, 7f);
            CaptureView("04_camp_workbench", At(4.8f, -50.4f, 1.65f),
                new Vector3(2.49f, IslandLayout.Height(2.49f, -53.47f) + 0.78f, -53.47f), 46f);
            CaptureView("05_camp_storage", At(-0.2f, -53.8f, 1.6f),
                new Vector3(-2.4f, IslandLayout.Height(-2.4f, -55.9f) + 0.42f, -55.9f), 42f);
            CaptureView("06_wreck_evidence", At(5.8f, -78.8f, 3.0f),
                new Vector3(-1.8f, IslandLayout.Height(-1.8f, -84.2f) + 1.2f, -84.2f), 50f);
            CaptureView("07_cargo_pod", At(7.2f, -80.7f, 1.6f),
                new Vector3(2.6f, 1.3f, -82.1f), 40f);
            AddFill("P6CAPTURE_ForestFill", At(-36f, -12f, 1.4f),
                new Color(1f, 0.90f, 0.68f), 3.2f, 6f);
            CaptureView("08_forest_resources", At(-33.9f, -14.7f, 1.7f),
                new Vector3(-36f, IslandLayout.Height(-36f, -12f) + 0.45f, -12f), 40f);
            CaptureView("09_stream_hazard", At(6.4f, -40.0f, 2.4f),
                new Vector3(0.2f, 1.0f, -46.2f), 50f);

            CaptureView("10_island_overview", new Vector3(72f, 48f, -132f),
                new Vector3(0f, 8f, -42f), 52f);
            CaptureView("11_coastal_resources", At(3.0f, -70.0f, 1.9f),
                new Vector3(10.5f, IslandLayout.Height(10.5f, -77.5f) + 0.7f, -77.5f), 50f);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("[PHASE6] Scene evidence written to " + EvidenceRoot);
        }

        private static Vector3 At(float x, float z, float height)
        {
            return new Vector3(x, IslandLayout.Height(x, z) + height, z);
        }

        private static void AddFill(string name, Vector3 position, Color color,
            float intensity, float range)
        {
            var go = new GameObject(name);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            go.transform.position = position;
        }

        private static void CaptureView(string name, Vector3 position, Vector3 target,
            float fov, int width = 1600, int height = 900)
        {
            var cameraObject = new GameObject("P6CAPTURE_" + name);
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 20000f;
            camera.allowHDR = true;
            camera.allowMSAA = true;
            var cameraData = cameraObject.GetComponent<UniversalAdditionalCameraData>();
            if (cameraData == null)
                cameraData = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            cameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            cameraData.antialiasingQuality = AntialiasingQuality.High;
            cameraData.requiresDepthTexture = true;
            cameraData.requiresColorTexture = true;
            cameraObject.transform.position = position;
            cameraObject.transform.rotation = Quaternion.LookRotation(
                target - position, Vector3.up);

            var renderTexture = new RenderTexture(width, height, 24,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            camera.targetTexture = renderTexture;
            camera.Render();
            RenderTexture.active = renderTexture;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            RenderTexture.active = null;
            camera.targetTexture = null;

            string path = Path.Combine(EvidenceRoot, name + ".png");
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Debug.Log("[PHASE6] Captured " + path + " (" + width + "x" + height + ")");

            Object.DestroyImmediate(texture);
            renderTexture.Release();
            Object.DestroyImmediate(renderTexture);
            Object.DestroyImmediate(cameraObject);
        }
    }
}
