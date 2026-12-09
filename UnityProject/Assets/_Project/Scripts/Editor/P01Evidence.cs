using System.IO;
using LastSignal.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// P01 in-engine character captures. These are editor-rendered evidence
    /// frames of the imported Rowan prefab inside the canonical Phase 6 scene,
    /// used for the P01 face/hands/hair/gear and LOD review. They are not
    /// gameplay captures; the built-player smoke test owns that evidence.
    /// </summary>
    public static class P01Evidence
    {
        const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        const string ScenePath = "Assets/_Project/Scenes/Island_Phase6.unity";
        const string EvidenceRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/" +
            "Documentation/04_Audit/Evidence/P01/engine";

        [MenuItem("LAST SIGNAL/P01 - Capture Character Evidence")]
        public static void CaptureCharacterViews()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Directory.CreateDirectory(EvidenceRoot);

            var rig = Object.FindAnyObjectByType<CharacterRigController>();
            if (rig == null)
                throw new System.InvalidOperationException(
                    "Island_Phase6 has no CharacterRigController.");
            Transform player = rig.transform;
            while (player.parent != null) player = player.parent;

            // Force LOD0: an editor camera.Render does not service the
            // LODGroup selection the way the game camera does, so leaving the
            // higher LODs enabled would stack meshes in the evidence frame.
            var lodGroup = rig.GetComponentInChildren<LODGroup>(true);
            if (lodGroup != null) lodGroup.ForceLOD(0);

            Animator animator = rig.Animator;
            Transform headBone = animator != null
                ? animator.GetBoneTransform(HumanBodyBones.Head)
                : null;
            Transform chestBone = animator != null
                ? animator.GetBoneTransform(HumanBodyBones.Chest)
                : null;
            Vector3 head = headBone != null
                ? headBone.position
                : player.position + Vector3.up * 1.625f;
            Vector3 chest = chestBone != null
                ? chestBone.position
                : player.position + Vector3.up * 1.20f;
            head += Vector3.up * 0.055f;
            Vector3 forward = player.forward;
            Vector3 right = player.right;

            var fillObject = new GameObject("P01CAPTURE_RowanFill");
            var fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = new Color(1f, 0.94f, 0.86f);
            fill.intensity = 2.0f;
            fill.range = 4.5f;
            fillObject.transform.position = chest + forward * 1.4f +
                                            right * 0.55f + Vector3.up * 0.35f;

            // Warm up texture upload and shader variants before the real frames.
            CaptureView("00_warmup", head + forward * 1.2f + right * 0.12f,
                head, 30f);
            File.Delete(Path.Combine(EvidenceRoot, "00_warmup.png"));

            CaptureView("P01_ENGINE_face_front",
                head + forward * 0.62f, head, 26f, 1400, 1400);
            CaptureView("P01_ENGINE_face_three_quarter",
                head + forward * 0.60f + right * 0.34f, head, 28f, 1400, 1400);
            CaptureView("P01_ENGINE_upper_body",
                chest + forward * 1.35f + right * 0.30f, chest, 32f, 1400, 1600);
            CaptureView("P01_ENGINE_full_body",
                chest + forward * 3.1f + right * 0.45f, chest, 34f, 1200, 1800);
            CaptureView("P01_ENGINE_back",
                chest - forward * 2.6f + right * 0.45f, chest, 34f, 1200, 1600);

            if (rig.RightHandAnchor != null)
            {
                Vector3 hand = rig.RightHandAnchor.position;
                fillObject.transform.position = hand + forward * 0.45f +
                                                right * 0.18f + Vector3.up * 0.15f;
                fill.intensity = 1.5f;
                fill.range = 1.6f;
                CaptureView("P01_ENGINE_right_hand",
                    hand + forward * 0.40f + right * 0.16f + Vector3.up * 0.08f,
                    hand, 28f, 1200, 1200);
            }

            Object.DestroyImmediate(fillObject);
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("[P01] In-engine character evidence written to " + EvidenceRoot);
        }

        private static void CaptureView(string name, Vector3 position, Vector3 target,
            float fov, int width = 1600, int height = 900)
        {
            var cameraObject = new GameObject("P01CAPTURE_" + name);
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.03f;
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
            Debug.Log("[P01] Captured " + path + " (" + width + "x" + height + ")");

            Object.DestroyImmediate(texture);
            renderTexture.Release();
            Object.DestroyImmediate(renderTexture);
            Object.DestroyImmediate(cameraObject);
        }
    }
}
