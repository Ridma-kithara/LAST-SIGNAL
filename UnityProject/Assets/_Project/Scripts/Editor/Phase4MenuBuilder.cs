using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Builds the Phase 4 boot scene. MainMenu is deliberately almost empty:
    /// the controller constructs its uGUI at runtime, so the menu can never
    /// drift between the authored scene, a build and a PlayMode test.
    /// </summary>
    public static class Phase4MenuBuilder
    {
        public const string MenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        public const string IslandScenePath = "Assets/_Project/Scenes/Island_Phase4.unity";

        [MenuItem("LAST SIGNAL/Phase 4/Build Main Menu Scene")]
        public static void BuildMainMenu()
        {
            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("MENU_Camera", typeof(Camera),
                typeof(AudioListener));
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.012f, 0.026f, 0.034f, 1f);
            camera.orthographic = true;
            cameraObject.transform.position = new Vector3(0f, 1f, -10f);
            cameraObject.tag = "MainCamera";

            var boot = new GameObject("[BOOT] Main Menu");
            boot.AddComponent<LastSignal.Menu.MainMenuController>();

            Directory.CreateDirectory(Path.GetDirectoryName(MenuScenePath));
            EditorSceneManager.SaveScene(scene, MenuScenePath);
            AssetDatabase.Refresh();

            ApplyBuildSettings();
            BrandingPlayerSettings.Apply();
            Debug.Log("[MENU] built " + MenuScenePath);
        }

        [MenuItem("LAST SIGNAL/Phase 4/Apply Build Settings")]
        public static void ApplyBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(MenuScenePath, true),
                new EditorBuildSettingsScene(IslandScenePath, true)
            };

            foreach (var existing in EditorBuildSettings.scenes)
            {
                bool already = false;
                foreach (var added in scenes)
                    if (added.path == existing.path) already = true;
                if (!already) scenes.Add(existing);
            }

            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("[MENU] build scenes: " + string.Join(", ",
                scenes.ConvertAll(s => s.path + (s.enabled ? "" : " (off)"))));
        }
    }
}
