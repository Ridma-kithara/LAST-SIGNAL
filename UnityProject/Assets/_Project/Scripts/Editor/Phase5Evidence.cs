using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastSignal.Player;
using LastSignal.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Captures editor renders of the authored Phase 5 scene. These are
    /// composition and asset evidence, not gameplay captures or performance
    /// profiles: the camera is placed by the editor and the frame is rendered
    /// once. Runtime behaviour is covered by the PlayMode suite.
    /// </summary>
    public static class Phase5Evidence
    {
        const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        const string ScenePath = "Assets/_Project/Scenes/Island_Phase5.unity";
        const string EvidenceRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/" +
            "Documentation/04_Audit/Evidence/Phase5/scene";

        [MenuItem("LAST SIGNAL/Phase 5 - Capture Scene Evidence")]
        public static void CaptureSceneViews()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Directory.CreateDirectory(EvidenceRoot);

            // Warm up texture upload so the first evidence frame is representative.
            CaptureView("00_warmup", new Vector3(-6f, 4.4f, -92f),
                new Vector3(2f, 2.2f, -64f), 55f);
            File.Delete(Path.Combine(EvidenceRoot, "00_warmup.png"));

            CaptureView("01_spawn_coast", new Vector3(-10f, 4.2f, -100f),
                new Vector3(2f, 3.2f, -74f), 55f);
            CaptureView("02_forest_understory", new Vector3(-36f, 5.2f, -78f),
                new Vector3(-58f, 3.0f, -58f), 58f);
            CaptureView("03_emergent_canopy", new Vector3(-48f, 3.0f, -54f),
                new Vector3(-64f, 22f, -42f), 62f);
            CaptureView("04_horror_throat", new Vector3(10.5f, 7.4f, -55.8f),
                new Vector3(0f, 2.6f, -46f), 50f);
            CaptureView("05_island_overview", new Vector3(82f, 56f, -150f),
                new Vector3(2f, 9f, -26f), 52f);

            CaptureRowan();
            CaptureWildlife("ANI_AxisDeer_A", "06_wildlife_deer");
            CaptureWildlife("ANI_WildBoar_A", "07_wildlife_boar");
            CaptureWildlife("ANI_ToqueMacaque_A", "08_wildlife_macaque");
            CaptureWildlife("ANI_GreyHornbill_A", "09_wildlife_hornbill");
            CaptureWildlife("ANI_LandCrab_A", "10_wildlife_crab");

            var clock = Object.FindAnyObjectByType<IslandTimeOfDay>();
            if (clock != null)
            {
                clock.SetHour(21f);
                CaptureView("11_night_forest", new Vector3(-34f, 5.0f, -80f),
                    new Vector3(-54f, 4.0f, -58f), 58f);
                CaptureView("12_night_coast", new Vector3(-14f, 3.4f, -98f),
                    new Vector3(6f, 2.4f, -74f), 55f);
                clock.SetHour(9.4f);
            }

            // Force the authored Hollows zone to evaluate from the capture
            // camera so the local volume grading is visible in the evidence.
            var zones = Object.FindObjectsByType<HorrorAtmosphereZone>();
            var hollows = zones.FirstOrDefault(z => z.CanonLocation == "The Hollows");
            if (hollows != null)
            {
                foreach (var zone in zones) zone.Register();
                Vector3 eye = hollows.transform.position + new Vector3(6f, 0.6f, 6f);
                hollows.Evaluate(eye, 5f);
                CaptureView("15_horror_hollows_dread", eye,
                    hollows.transform.position + Vector3.up * 0.2f, 58f);
                hollows.Evaluate(Vector3.zero, 10f);
            }

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("[PHASE5] Scene evidence written to " + EvidenceRoot);
        }

        private static void CaptureRowan()
        {
            var rig = Object.FindAnyObjectByType<CharacterRigController>();
            if (rig == null) return;
            Transform player = rig.transform;
            while (player.parent != null) player = player.parent;

            Vector3 chest = player.position + Vector3.up * 1.15f;

            // The spawn faces the sea, so the sun is behind Rowan in this view.
            // A soft evidence fill keeps the face, clothing and hands readable;
            // this is an editor capture light, not part of the scene.
            var fillObject = new GameObject("P5CAPTURE_RowanFill");
            var fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = new Color(1f, 0.93f, 0.84f);
            fill.intensity = 2.4f;
            fill.range = 5f;
            fillObject.transform.position = chest + player.forward * 1.3f +
                                            player.right * 0.7f + Vector3.up * 0.25f;

            CaptureView("13_rowan_front", chest + player.forward * 2.3f +
                        player.right * 0.25f, chest, 34f, 1200, 1600);

            if (rig.RightHandAnchor != null)
            {
                Vector3 hand = rig.RightHandAnchor.position;
                fillObject.transform.position = hand + player.forward * 0.45f +
                                                player.right * 0.22f + Vector3.up * 0.18f;
                fill.intensity = 1.6f;
                fill.range = 1.8f;
                CaptureView("14_rowan_right_hand", hand + player.forward * 0.42f +
                            player.right * 0.18f + Vector3.up * 0.10f,
                    hand, 30f, 1200, 1200);
            }

            Object.DestroyImmediate(fillObject);
        }

        private static void CaptureWildlife(string prefabName, string fileName)
        {
            var agents = Object.FindObjectsByType<WildlifeAgent>();
            WildlifeAgent agent = agents.FirstOrDefault(a =>
                a.Profile != null && a.Profile.speciesId ==
                "SPEC_" + prefabName.Replace("ANI_", ""));
            if (agent == null) return;

            Renderer[] renderers = agent.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return;
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer renderer in renderers) bounds.Encapsulate(renderer.bounds);
            Vector3 centre = bounds.center;
            float size = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            float distance = Mathf.Clamp(size * 3.0f, 1.6f, 5.5f);
            float height = Mathf.Clamp(size * 1.1f, 0.55f, 1.4f);
            Vector3 direction = new Vector3(0.72f, 0f, 0.69f).normalized;

            // Ground cover is taller than most of the animals. Hide only the
            // renderers close to the subject so the capture shows the animal
            // in habitat rather than a screen of grass; restore them after.
            float radius = Mathf.Clamp(size * 4f, 3.5f, 8f);
            var hidden = new List<Renderer>();
            foreach (Renderer renderer in Object.FindObjectsByType<Renderer>())
            {
                if (!renderer.enabled) continue;
                if (renderer.transform.IsChildOf(agent.transform)) continue;
                if (Vector3.Distance(renderer.bounds.center, centre) >
                    radius + renderer.bounds.extents.magnitude) continue;
                renderer.enabled = false;
                hidden.Add(renderer);
            }

            var fillObject = new GameObject("P5CAPTURE_WildlifeFill");
            var fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = new Color(1f, 0.94f, 0.84f);
            fill.intensity = 2.2f;
            fill.range = Mathf.Max(4f, size * 5f);
            fillObject.transform.position = centre + direction * distance +
                                            Vector3.up * (height + 0.5f);

            CaptureView(fileName, centre + direction * distance +
                        Vector3.up * height, centre + Vector3.up * 0.08f,
                40f, 1400, 1000);

            Object.DestroyImmediate(fillObject);
            foreach (Renderer renderer in hidden)
                if (renderer != null) renderer.enabled = true;
        }

        private static void CaptureView(string name, Vector3 position, Vector3 target,
            float fov, int width = 1600, int height = 900)
        {
            var cameraObject = new GameObject("P5CAPTURE_" + name);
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
            Debug.Log("[PHASE5] Captured " + path + " (" + width + "x" + height + ")");

            Object.DestroyImmediate(texture);
            renderTexture.Release();
            Object.DestroyImmediate(renderTexture);
            Object.DestroyImmediate(cameraObject);
        }
    }
}
