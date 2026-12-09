using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastSignal.Interaction;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.Provenance;
using LastSignal.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Phase 4 verification. Opens the island scene, inspects the built world and
    /// the imported custom library, and writes a PASS/FAIL report. Checks are
    /// deliberately behavioural where possible: terrain samples are compared to
    /// the canonical height field, the bridge deck is measured against the pad
    /// height, and interactables are queried through their public prompt API.
    /// </summary>
    public static class Phase4Validation
    {
        public const string IslandScene = "Assets/_Project/Scenes/Island_Phase4.unity";
        public const string VerificationScene = "Assets/_Project/Scenes/AssetVerification.unity";
        public const string ReportPath = "Documentation/04_Audit/PHASE_4_VALIDATION_REPORT.txt";

        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";

        private static readonly StringBuilder Results = new StringBuilder();
        private static int failures;
        private static int passes;

        [MenuItem("LAST SIGNAL/Phase 4 - Validate")]
        public static void ValidateAll()
        {
            Results.Clear();
            failures = 0;
            passes = 0;

            Results.AppendLine("LAST SIGNAL - PHASE 4 VALIDATION");
            Results.AppendLine("Generated UTC: " + DateTime.UtcNow.ToString("u"));
            Results.AppendLine("Unity: " + Application.unityVersion);
            Results.AppendLine("Scene: " + IslandScene);
            Results.AppendLine();

            CheckProjectConfiguration();

            Scene scene = EditorSceneManager.OpenScene(IslandScene, OpenSceneMode.Single);
            CheckScene(scene);

            CheckTerrain();
            CheckOceanAndAtmosphere();
            CheckPlayerRig();
            CheckInteractionLayout();
            CheckVegetationAndBackdrop();
            CheckAssetLibrary();
            CheckBrandingAndMenu();

            // Leave the island scene open for anyone inspecting the project.
            EditorSceneManager.OpenScene(IslandScene, OpenSceneMode.Single);

            Results.AppendLine();
            Results.AppendLine("SUMMARY: " + passes + " passed, " + failures + " failed, " +
                               (passes + failures) + " total");
            Results.AppendLine(failures == 0 ? "RESULT: PHASE 4 VALIDATION PASSED" :
                "RESULT: PHASE 4 VALIDATION FAILED");

            string absolute = Path.Combine(ProjectRoot, ReportPath);
            Directory.CreateDirectory(Path.GetDirectoryName(absolute) ?? ProjectRoot);
            File.WriteAllText(absolute, Results.ToString());
            Debug.Log("[PHASE4] Validation wrote " + absolute + " (" + passes + " pass / " +
                      failures + " fail)");
            if (Application.isBatchMode && failures > 0) EditorApplication.Exit(1);
        }

        // ------------------------------------------------------------------ checks

        private static void CheckBrandingAndMenu()
        {
            Section("Branding and menu");

            string logos = Path.Combine(ProjectRoot, "Logos");
            string game = Path.Combine(logos, "Game_LastSignal");
            Check(File.Exists(Path.Combine(game, "Source", "LAST_SIGNAL_Branding.blend")),
                "Editable LAST SIGNAL logo source exists");
            Check(File.Exists(Path.Combine(game, "Exports",
                    "LAST_SIGNAL_Logo_Transparent.png")),
                "Transparent title logo exported");
            Check(File.Exists(Path.Combine(game, "Exports",
                    "LAST_SIGNAL_Logo_Presentation.png")),
                "Presentation title logo exported");
            Check(File.Exists(Path.Combine(game, "Exports",
                    "LAST_SIGNAL_Glyph_Transparent.png")),
                "Icon glyph render exported");

            string iconFolder = Path.Combine(game, "Application_Icon");
            Check(File.Exists(Path.Combine(iconFolder, "LAST_SIGNAL.ico")),
                "Windows .ico exported");
            Check(File.Exists(Path.Combine(iconFolder, "LAST_SIGNAL.icns")),
                "macOS .icns exported");
            int iconPngs = Directory.GetFiles(iconFolder, "LAST_SIGNAL_Icon_*.png").Length;
            Check(iconPngs >= 9, "Multi-size PNG icon set exported (" + iconPngs + ")");
            Check(File.Exists(Path.Combine(iconFolder,
                    "LAST_SIGNAL_Icon_Transparent_2048.png")),
                "Transparent icon variant exported");

            Check(File.Exists(Path.Combine(game, "Animations",
                    "LAST_SIGNAL_LogoReveal.blend")),
                "Editable logo animation project exists");
            Check(File.Exists(Path.Combine(game, "Animations",
                    "LAST_SIGNAL_LogoReveal", "reveal_manifest.json")),
                "Logo animation manifest exists");
            int revealFrames = Directory.Exists(Path.Combine(game, "Animations",
                "LAST_SIGNAL_LogoReveal", "frames"))
                ? Directory.GetFiles(Path.Combine(game, "Animations",
                    "LAST_SIGNAL_LogoReveal", "frames"), "*.png").Length
                : 0;
            Check(revealFrames >= 60, "Logo reveal frame sequence exported (" +
                                      revealFrames + " frames)");

            Check(File.Exists(Path.Combine(logos, "README.md")),
                "Branding README records sources, exports and blockers");

            Check(File.Exists(Path.Combine(game, "Source",
                    "LAST_SIGNAL_Logo_dark.svg")) &&
                  File.ReadAllText(Path.Combine(game, "Source",
                      "LAST_SIGNAL_Logo_dark.svg")).Contains("<path"),
                "LAST SIGNAL vector logo source exists");
            Check(File.Exists(Path.Combine(game, "Exports",
                    "LAST_SIGNAL_Logo_dark_Transparent.png")),
                "LAST SIGNAL dark transparent logo exported");
            Check(File.Exists(Path.Combine(game, "Exports",
                    "LAST_SIGNAL_Logo_light_4K.png")),
                "LAST SIGNAL light 4K presentation plate exported");
            string gameVideo = Path.Combine(game, "Animations",
                "LAST_SIGNAL_LogoReveal.mp4");
            Check(File.Exists(gameVideo) && new FileInfo(gameVideo).Length > 300000,
                "LAST SIGNAL reveal MP4 rendered (1080p H.264)");
            Check(File.Exists(Path.Combine(game, "identity_manifest.json")) &&
                  File.ReadAllText(Path.Combine(game, "identity_manifest.json"))
                      .Contains("sha256"),
                "LAST SIGNAL identity manifest records SHA-256 hashes");

            string studio = Path.Combine(logos, "Studio_RK_Vantage");
            Check(File.Exists(Path.Combine(studio, "Source",
                    "STUDIO_RK_VANTAGE_Logo_dark.svg")),
                "RK VANTAGE vector logo source exists");
            Check(File.Exists(Path.Combine(studio, "Exports",
                    "STUDIO_RK_VANTAGE_Logo_dark_Transparent.png")),
                "RK VANTAGE transparent logo exported");
            Check(File.Exists(Path.Combine(studio, "Exports",
                    "STUDIO_RK_VANTAGE_Logo_dark_4K.png")),
                "RK VANTAGE 4K presentation plate exported");
            Check(File.Exists(Path.Combine(studio, "Exports",
                    "STUDIO_RK_VANTAGE_Logo_light_1080p.png")),
                "RK VANTAGE light 1080p presentation plate exported");
            Check(File.Exists(Path.Combine(studio, "Exports",
                    "STUDIO_RK_VANTAGE_Mark_dark_1024.png")),
                "RK VANTAGE square mark plate exported");
            Check(File.Exists(Path.Combine(studio, "Animations",
                    "RK_VANTAGE_LogoReveal.blend")),
                "RK VANTAGE animation source exists");
            Check(File.Exists(Path.Combine(studio, "Animations",
                    "RK_VANTAGE_LogoReveal.mp4")),
                "RK VANTAGE final video export exists");
            Check(File.Exists(Path.Combine(studio, "Animations",
                    "RK_VANTAGE_LogoReveal_preview.gif")),
                "RK VANTAGE GIF preview exists");
            Check(File.Exists(Path.Combine(studio, "identity_manifest.json")),
                "RK VANTAGE identity manifest exists");

            string nexus = Path.Combine(logos, "Team_Nexus_Forge");
            Check(File.Exists(Path.Combine(nexus, "Source",
                    "TEAM_NEXUS_FORGE_Logo_dark.svg")),
                "NEXUS FORGE vector logo source exists");
            Check(File.Exists(Path.Combine(nexus, "Exports",
                    "TEAM_NEXUS_FORGE_Logo_dark_Transparent.png")),
                "NEXUS FORGE transparent logo exported");
            Check(File.Exists(Path.Combine(nexus, "Exports",
                    "TEAM_NEXUS_FORGE_Logo_dark_4K.png")),
                "NEXUS FORGE 4K presentation plate exported");
            Check(File.Exists(Path.Combine(nexus, "Exports",
                    "TEAM_NEXUS_FORGE_Logo_light_1080p.png")),
                "NEXUS FORGE light 1080p presentation plate exported");
            Check(File.Exists(Path.Combine(nexus, "Exports",
                    "TEAM_NEXUS_FORGE_Mark_dark_1024.png")),
                "NEXUS FORGE square mark plate exported");
            Check(File.Exists(Path.Combine(nexus, "Animations",
                    "NEXUS_FORGE_LogoReveal.blend")),
                "NEXUS FORGE animation source exists");
            Check(File.Exists(Path.Combine(nexus, "Animations",
                    "NEXUS_FORGE_LogoReveal.mp4")),
                "NEXUS FORGE final video export exists");
            Check(File.Exists(Path.Combine(nexus, "Animations",
                    "NEXUS_FORGE_LogoReveal_preview.gif")),
                "NEXUS FORGE GIF preview exists");
            Check(File.Exists(Path.Combine(nexus, "identity_manifest.json")),
                "NEXUS FORGE identity manifest exists");

            Check(File.Exists(Path.Combine(ProjectRoot, "UnityProject",
                    "Assets/_Project/Resources/Branding/LAST_SIGNAL_Logo.png")),
                "Unity menu logo resource exists");
            Check(File.Exists(Path.Combine(ProjectRoot, "UnityProject",
                    "Assets/_Project/Resources/Branding/LAST_SIGNAL_Menu_Background.jpg")),
                "Unity menu background resource exists");

            Check(File.Exists(Path.Combine(ProjectRoot, "UnityProject",
                    Phase4MenuBuilder.MenuScenePath)),
                "Main menu scene exists");
            Check(EditorBuildSettings.scenes.Length >= 2 &&
                  EditorBuildSettings.scenes[0].path == Phase4MenuBuilder.MenuScenePath,
                "Main menu is the first enabled build scene");

            Scene menuScene = EditorSceneManager.OpenScene(Phase4MenuBuilder.MenuScenePath,
                OpenSceneMode.Single);
            var menu = UnityEngine.Object.FindAnyObjectByType<MainMenuController>();
            Check(menu != null, "Main menu controller present in boot scene");
            Check(menuScene.GetRootGameObjects().Any(go => go.GetComponent<Camera>() != null),
                "Boot scene contains a camera");

            Check(PlayerSettings.productName == "LAST SIGNAL",
                "Player product name configured (" + PlayerSettings.productName + ")");
            Texture2D[] icons = PlayerSettings.GetIconsForTargetGroup(
                BuildTargetGroup.Standalone, IconKind.Application);
            int filled = icons.Count(icon => icon != null);
            Check(filled > 0, "Player application icons configured (" + filled + " slots)");

            string readme = Path.Combine(logos, "README.md");
            Check(File.Exists(readme) &&
                  File.ReadAllText(readme).Contains("owner-supplied"),
                "Branding README records the owner-supplied mark status");
            Check(File.Exists(Path.Combine(logos, "branding_manifest.json")),
                "Top-level branding manifest exists");

            // The three identities must be visually and structurally distinct.
            string rkLogo = Path.Combine(studio, "Exports",
                "STUDIO_RK_VANTAGE_Logo_dark_Transparent.png");
            string nxLogo = Path.Combine(nexus, "Exports",
                "TEAM_NEXUS_FORGE_Logo_dark_Transparent.png");
            Check(File.Exists(rkLogo) && File.Exists(nxLogo) &&
                  Phase4AssetPipeline.HashFile(rkLogo) !=
                  Phase4AssetPipeline.HashFile(nxLogo),
                "Studio and team logo artwork are distinct files");
            Check(File.Exists(Path.Combine(studio, "identity_manifest.json")) &&
                  File.ReadAllText(Path.Combine(studio, "identity_manifest.json"))
                      .Contains("sha256"),
                "Studio manifest records SHA-256 hashes");
            Check(File.Exists(Path.Combine(nexus, "identity_manifest.json")) &&
                  File.ReadAllText(Path.Combine(nexus, "identity_manifest.json"))
                      .Contains("sha256"),
                "Team manifest records SHA-256 hashes");

            // Cinematic follow-up: storyboard, teaser video, poster and audio.
            string cinematic = Path.Combine(ProjectRoot,
                "Documentation/03_Production/Cinematic");
            string storyboard = Path.Combine(cinematic,
                "PHASE4_FOLLOWUP_STORYBOARD.md");
            Check(File.Exists(storyboard) &&
                  File.ReadAllText(storyboard).Contains("C01"),
                "Cinematic storyboard records the approved C01 structure");
            string teaser = Path.Combine(cinematic, "Exports",
                "LAST_SIGNAL_Prologue_Teaser_1080p.mp4");
            Check(File.Exists(teaser) && new FileInfo(teaser).Length > 1024 * 1024,
                "Prologue teaser video rendered (1080p MP4)");
            Check(File.Exists(Path.Combine(cinematic, "Exports",
                    "LAST_SIGNAL_Prologue_Teaser_Poster.png")),
                "Prologue teaser poster rendered");
            Check(File.Exists(Path.Combine(cinematic, "Audio",
                    "PROLOGUE_AMBIENCE.wav")),
                "Original prologue ambience audio generated");
        }

        private static void Check(bool condition, string message)
        {
            if (condition) passes++;
            else failures++;
            Results.AppendLine((condition ? "PASS  " : "FAIL  ") + message);
        }

        private static void Section(string title)
        {
            Results.AppendLine();
            Results.AppendLine("-- " + title + " " + new string('-', Math.Max(4, 58 - title.Length)));
        }

        private static void CheckProjectConfiguration()
        {
            Section("Project configuration");

            Check(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset,
                "GraphicsSettings default render pipeline is a URP asset");
            Check(QualitySettings.renderPipeline is UniversalRenderPipelineAsset,
                "QualitySettings render pipeline is a URP asset");
            Check(PlayerSettings.colorSpace == ColorSpace.Linear, "Colour space is Linear");
            Check(File.Exists(Path.Combine(ProjectRoot, "UnityProject", VerificationScene)),
                "Phase 2 AssetVerification scene preserved");

            var scenes = EditorBuildSettings.scenes;
            Check(scenes.Any(s => s.path == IslandScene && s.enabled),
                "Island scene is enabled in Build Settings");
            Check(scenes.Any(s => s.path == VerificationScene),
                "AssetVerification scene still in Build Settings");
            Check(AssetDatabase.LoadAssetAtPath<SceneAsset>(IslandScene) != null,
                "Island scene asset loads");

            int ground = LayerMask.NameToLayer("Ground");
            int player = LayerMask.NameToLayer("Player");
            int interactable = LayerMask.NameToLayer("Interactable");
            Check(ground >= 0 && player >= 0 && interactable >= 0,
                "Layers Ground/Player/Interactable are defined");
        }

        private static void CheckScene(Scene scene)
        {
            Section("Scene composition");

            var roots = scene.GetRootGameObjects();
            Check(roots.Length > 0, "Scene contains root objects (" + roots.Length + ")");

            Check(roots.Any(r => r.name == "SUN_Directional"), "Directional sun present");
            Check(roots.Any(r => r.GetComponent<Terrain>() != null), "Terrain present");
            Check(roots.Any(r => r.name == "WATER_Ocean"), "Ocean surface present");
            Check(roots.Any(r => r.name == "PLAYER_Island"), "Player rig present");
            Check(roots.Any(r => r.name.StartsWith("CAMERA_")), "Third-person camera present");
            Check(roots.Any(r => r.name == "HUD_Island"), "Prompt HUD present");
            Check(roots.Any(r => r.name == "POST_GlobalVolume"), "Global post-processing volume present");

            var missingScripts = new List<string>();
            var missingMaterials = new List<string>();
            foreach (var root in roots)
            {
                foreach (var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
                    if (behaviour == null) missingScripts.Add(root.name);

                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var material in renderer.sharedMaterials)
                        if (material == null) missingMaterials.Add(renderer.name);
                }
            }
            Check(missingScripts.Count == 0,
                "No missing MonoBehaviour scripts (" + missingScripts.Distinct().Count() + ")");
            Check(missingMaterials.Count == 0,
                "No missing material slots (" + missingMaterials.Distinct().Count() + ")");

            var scenePath = scene.path;
            Check(scenePath == IslandScene, "Opened scene is the Phase 4 island scene");
        }

        private static void CheckTerrain()
        {
            Section("Terrain and coast");

            Terrain terrain = UnityEngine.Object.FindAnyObjectByType<Terrain>();
            Check(terrain != null, "Terrain component found");
            if (terrain == null) return;

            TerrainData data = terrain.terrainData;
            Check(Mathf.Approximately(data.size.x, IslandLayout.Size) &&
                  Mathf.Approximately(data.size.z, IslandLayout.Size),
                "Terrain footprint is " + IslandLayout.Size + " m square");
            Check(Mathf.Approximately(terrain.transform.position.y, IslandLayout.TerrainBase),
                "Terrain volume starts at " + IslandLayout.TerrainBase + " m");
            Check(data.heightmapResolution == IslandLayout.HeightmapResolution,
                "Heightmap resolution is " + IslandLayout.HeightmapResolution);
            Check(data.terrainLayers != null && data.terrainLayers.Length == 8,
                "Eight terrain layers assigned");

            if (data.terrainLayers != null)
            {
                foreach (var layer in data.terrainLayers)
                {
                    Check(layer != null && layer.diffuseTexture != null,
                        "Terrain layer has a diffuse texture: " +
                        (layer != null ? layer.name : "<null>"));
                }
                Check(data.terrainLayers.All(l => l != null && l.normalMapTexture != null),
                    "Every terrain layer has a normal map");
            }

            // Height field agreement: sample 5x5 world positions.
            int res = data.heightmapResolution;
            float worldMin = float.MaxValue, worldMax = float.MinValue;
            float worstDelta = 0f;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    float x = Mathf.Lerp(-110f, 110f, i / 4f);
                    float z = Mathf.Lerp(-110f, 110f, j / 4f);
                    float stored = terrain.SampleHeight(new Vector3(x, 0f, z)) +
                                   terrain.transform.position.y;
                    float expected = IslandLayout.Height(x, z);
                    worstDelta = Mathf.Max(worstDelta, Mathf.Abs(stored - expected));
                }
            }
            Check(worstDelta < 1.2f,
                "Terrain heights match IslandLayout.Height (worst delta " +
                worstDelta.ToString("F2") + " m)");

            float[,] heights = data.GetHeights(0, 0, res, res);
            for (int i = 0; i < res; i += 8)
                for (int j = 0; j < res; j += 8)
                {
                    float h = heights[i, j] * data.size.y + terrain.transform.position.y;
                    if (h < worldMin) worldMin = h;
                    if (h > worldMax) worldMax = h;
                }
            Check(worldMin < IslandLayout.SeaLevel - 1f,
                "Seabed sits below sea level (min " + worldMin.ToString("F2") + " m)");
            Check(worldMax > 9f, "Island rises above the relay plateau (max " +
                                 worldMax.ToString("F2") + " m)");

            // Splatmap integrity.
            var maps = data.GetAlphamaps(0, 0, 8, 8);
            bool sumsToOne = true;
            for (int i = 0; i < 8; i++)
                for (int j = 0; j < 8; j++)
                {
                    float sum = maps[i, j, 0] + maps[i, j, 1] + maps[i, j, 2] + maps[i, j, 3];
                    if (Mathf.Abs(sum - 1f) > 0.02f) sumsToOne = false;
                }
            Check(sumsToOne, "Splatmap weights sum to 1");

            // Walkable trail: no point may be underwater or steeper than the
            // controller's slope limit.
            float worstSlope = 0f;
            float lowestTrail = float.MaxValue;
            for (int i = 0; i < IslandLayout.Trail.Length - 1; i++)
            {
                Vector2 a = IslandLayout.Trail[i];
                Vector2 b = IslandLayout.Trail[i + 1];
                for (int step = 0; step <= 6; step++)
                {
                    Vector2 p = Vector2.Lerp(a, b, step / 6f);
                    // The stream span is crossed on the bridge deck, not on the
                    // terrain, so it is excluded from the ground walkability test.
                    bool bridged = Mathf.Abs(p.y - IslandLayout.BridgeCentre.z) < 9f;
                    if (bridged) continue;
                    lowestTrail = Mathf.Min(lowestTrail, IslandLayout.Height(p.x, p.y));
                    worstSlope = Mathf.Max(worstSlope,
                        IslandLayout.SlopeDegrees(p.x, p.y));
                }
            }
            Check(lowestTrail > IslandLayout.SeaLevel + 0.4f,
                "Trail never drops into the sea (lowest " + lowestTrail.ToString("F2") + " m)");
            Check(worstSlope < 42f,
                "Trail gradient stays walkable (max " + worstSlope.ToString("F1") + " deg)");

            var terrainCollider = terrain.GetComponent<TerrainCollider>();
            Check(terrainCollider != null && terrainCollider.enabled,
                "Terrain has an enabled TerrainCollider");
            Check(terrain.gameObject.layer == LayerMask.NameToLayer("Ground"),
                "Terrain is on the Ground layer");
        }

        private static void CheckOceanAndAtmosphere()
        {
            Section("Ocean, sky and atmosphere");

            var ocean = GameObject.Find("WATER_Ocean");
            Check(ocean != null, "Ocean object exists");
            if (ocean != null)
            {
                Check(Mathf.Abs(ocean.transform.position.y - IslandLayout.SeaLevel) < 0.12f,
                    "Ocean sits at sea level");
                Check(ocean.GetComponent<OceanSurface>() != null, "Ocean has OceanSurface driver");
                var renderer = ocean.GetComponent<Renderer>();
                Check(renderer != null && renderer.sharedMaterial != null,
                    "Ocean has a material");
                var filter = ocean.GetComponent<MeshFilter>();
                Check(filter != null && filter.sharedMesh != null &&
                      filter.sharedMesh.vertexCount > 65535 &&
                      filter.sharedMesh.indexFormat == UnityEngine.Rendering.IndexFormat.UInt32,
                    "Ocean mesh uses 32-bit indices for its vertex count");
                if (renderer != null && renderer.sharedMaterial != null)
                {
                    Check(renderer.sharedMaterial.GetTexture("_NormalMap") != null,
                        "Ocean material has a wave normal map");
                    Check(renderer.sharedMaterial.shader != null &&
                          renderer.sharedMaterial.shader.name == "LAST SIGNAL/Water",
                        "Ocean uses the custom water shader");
                    Check(renderer.sharedMaterial.renderQueue ==
                          (int)UnityEngine.Rendering.RenderQueue.Transparent,
                        "Ocean draws in the transparent queue");
                }
                Check(IslandLayout.Height(0f, -102f) <= 0.05f,
                    "Southern waterline reaches sea level");
                Check(IslandLayout.Height(0f, -94f) > 0.25f,
                    "Southern beach has a dry sand shelf");
                Check(IslandLayout.Height(0f, -112f) < -0.5f,
                    "Seabed grades below sea level");
            }

            var sun = GameObject.Find("SUN_Directional");
            var light = sun != null ? sun.GetComponent<Light>() : null;
            Check(light != null && light.type == LightType.Directional, "Sun is directional");
            Check(light != null && light.shadows != LightShadows.None, "Sun casts shadows");
            Check(RenderSettings.sun != null, "RenderSettings.sun points at the sun");
            Check(RenderSettings.skybox != null, "Skybox material assigned");
            Check(RenderSettings.fog, "Distance fog enabled");
            Check(GameObject.Find("SUN_Fill") != null, "Cool fill light present");
            Check(GameObject.Find("SYSTEM_Quality") != null,
                "Hardware quality tier controller present");

            var volume = UnityEngine.Object.FindAnyObjectByType<Volume>();
            Check(volume != null && volume.sharedProfile != null,
                "Global volume has a profile");
            if (volume != null && volume.sharedProfile != null)
            {
                Check(volume.sharedProfile.TryGet(out Bloom _), "Volume has Bloom");
                Check(volume.sharedProfile.TryGet(out Tonemapping _), "Volume has Tonemapping");
                Check(volume.sharedProfile.TryGet(out ColorAdjustments _),
                    "Volume has Colour Adjustments");
                Check(volume.sharedProfile.TryGet(out FilmGrain _),
                    "Volume has film grain");
                Check(volume.sharedProfile.TryGet(out WhiteBalance _),
                    "Volume has white balance");
            }

            var pipeline = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            if (pipeline != null)
            {
                var serialized = new SerializedObject(pipeline);
                var distance = serialized.FindProperty("m_ShadowDistance");
                Check(distance == null || distance.floatValue >= 80f,
                    "Shadow distance covers the playable island");
            }
        }

        private static void CheckPlayerRig()
        {
            Section("Third-person controller");

            var player = GameObject.Find("PLAYER_Island");
            Check(player != null, "Player object exists");
            if (player == null) return;

            Check(player.layer == LayerMask.NameToLayer("Player"), "Player on Player layer");

            var character = player.GetComponent<CharacterController>();
            Check(character != null, "Player has a CharacterController");
            if (character != null)
            {
                Check(character.height >= 1.6f && character.height <= 2.1f,
                    "Character height is human scale (" + character.height.ToString("F2") + " m)");
                Check(character.radius > 0.2f && character.radius < 0.6f,
                    "Character radius is sane (" + character.radius.ToString("F2") + " m)");
                Check(character.stepOffset > 0.2f, "Character can step onto low obstacles");
            }

            var motor = player.GetComponent<ThirdPersonController>();
            Check(motor != null, "ThirdPersonController attached");
            if (motor != null)
            {
                Check(motor.GroundMask.value == (1 << LayerMask.NameToLayer("Ground")) ||
                      (motor.GroundMask.value & (1 << LayerMask.NameToLayer("Ground"))) != 0,
                    "Controller ground mask includes the Ground layer");
                Check(motor.CameraTransform != null, "Controller has a camera reference");
                Check(motor.WalkSpeed * 6f > 9f, "Walk speed produces a usable traverse time");
            }

            var cameraRoot = GameObject.FindWithTag("MainCamera");
            Check(cameraRoot != null, "Camera tagged MainCamera exists");
            if (cameraRoot != null)
            {
                var camera = cameraRoot.GetComponent<Camera>();
                Check(camera != null && camera.fieldOfView > 40f && camera.fieldOfView < 80f,
                    "Camera FOV is in a third-person range");
                Check(camera != null && camera.farClipPlane > 500f, "Camera far plane reaches the horizon");
                var rig = cameraRoot.GetComponent<ThirdPersonCameraRig>();
                Check(rig != null && rig.Target == player.transform,
                    "Camera rig follows the player");
                Check(rig != null && rig.Distance > 2.5f, "Camera orbits at a usable distance");
            }

            var sensor = player.GetComponent<InteractionSensor>();
            Check(sensor != null, "Phase 3 InteractionSensor preserved on the player");

            var bridge = player.GetComponent<PlayerInteractionBridge>();
            Check(bridge != null, "PlayerInteractionBridge wires sensor to HUD and marker");
            if (bridge != null)
            {
                Check(bridge.Hud != null, "Bridge has a PromptHud");
                Check(bridge.Marker != null, "Bridge has an InteractionMarker");
                Check(bridge.CarryAnchor != null, "Bridge exposes a carry anchor");
            }

            Check(player.GetComponent<PlayerAvatar>() != null ||
                  player.GetComponentInChildren<PlayerAvatar>(true) != null,
                "Player has a visible avatar proxy");
            Check(player.GetComponent<PlayerSafetyNet>() != null, "Player has a fall-safety net");

            Check(IslandLayout.Height(IslandLayout.Spawn.x, IslandLayout.Spawn.z) >
                  IslandLayout.SeaLevel + 0.5f,
                "Spawn point is on dry land");
        }

        private static void CheckInteractionLayout()
        {
            Section("Interaction, crates and bridge");

            var bridge = GameObject.Find("STR_Bridge_Stream");
            Check(bridge != null, "Official bridge instance present");
            if (bridge != null)
            {
                var collider = bridge.GetComponentInChildren<MeshCollider>();
                Check(collider != null && !collider.convex,
                    "Bridge uses a non-convex MeshCollider");
                if (collider != null)
                {
                    // The collider bounds include the handrails. Measure the
                    // walking deck by subtracting the authored rail height;
                    // the old check was accidentally validating the rail top.
                    float deckTop = collider.bounds.max.y -
                                    Phase4IslandBuilder.BridgeRailHeight;
                    Check(Mathf.Abs(deckTop - IslandLayout.BridgeCentre.y) < 0.25f,
                        "Bridge deck top aligns with the pad height (" +
                        deckTop.ToString("F2") + " m vs " + IslandLayout.BridgeCentre.y + " m)");
                    var stream = GameObject.Find("WATER_Stream");
                    Check(stream != null, "Stream water ribbon present under the bridge");
                    if (stream != null)
                    {
                        var streamRenderer = stream.GetComponent<Renderer>();
                        Check(streamRenderer != null && streamRenderer.sharedMaterial != null,
                            "Stream has a water material");
                        var filter = stream.GetComponent<MeshFilter>();
                        var mesh = filter != null ? filter.sharedMesh : null;
                        Check(mesh != null && mesh.vertexCount >= 3,
                            "Stream water ribbon has a mesh");
                        if (mesh != null && mesh.vertexCount >= 3)
                        {
                            Vector3 a = mesh.vertices[0];
                            Vector3 b = mesh.vertices[1];
                            Vector3 c = mesh.vertices[2];
                            Vector3 up = Vector3.Cross(b - a, c - a);
                            Check(up.y > 0f,
                                "Stream water triangles face upward (visible from above)");
                            Check(Mathf.Abs(mesh.bounds.center.y - 2.3f) < 0.2f,
                                "Stream surface sits at the authored water level");
                        }
                    }
                }
                Check(bridge.GetComponentsInChildren<SimpleInteractable>(true).Length == 0,
                    "Bridge intentionally has no interactable (Phase 3 decision)");
            }

            // Cable prompts.
            var cables = new List<SimpleInteractable>();
            foreach (var instance in GameObject.FindObjectsByType<SimpleInteractable>())
                if (instance.TargetName == "cable") cables.Add(instance);
            Check(cables.Count >= 2, "Cable instances with prompts present (" + cables.Count + ")");
            Check(cables.All(c => c.GetPrompt().Text == "Splice cable"),
                "Cable prompt reads 'Splice cable'");

            // Static crate.
            var crate = GameObject.Find("OFFICIAL_Crate_Camp");
            Check(crate != null, "Static official crate present");
            if (crate != null)
            {
                var interactable = crate.GetComponentInChildren<SimpleInteractable>(true);
                Check(interactable != null, "Static crate has an interactable");
                Check(interactable != null && interactable.GetPrompt().Text == "Search crate",
                    "Static crate prompt reads 'Search crate'");
            }

            // Carryable crates.
            var carryables = GameObject.FindObjectsByType<CarryableCrate>();
            Check(carryables.Length >= 4, "Carryable crates present (" + carryables.Length + ")");
            foreach (var carryable in carryables)
            {
                Check(carryable.GetComponent<Collider>() != null ||
                      carryable.GetComponentInChildren<Collider>() != null,
                    carryable.name + ": crate is a solid collider");
                Check(carryable.GetPrompt().Verb == "Lift",
                    carryable.name + ": prompt offers 'Lift'");
                Check(carryable.GetComponent<SimpleInteractable>() == null,
                    carryable.name + ": no duplicate SimpleInteractable on the crate");
            }

            float step = 0f;
            if (carryables.Length >= 2)
                step = carryables[0].Height;
            Check(step > 0f && step <= 1.0f,
                "Crate size supports stacking into a step (" + step.ToString("F2") + " m)");

            // Original field radio: interactive, powered display, solid collider.
            var radio = GameObject.Find("PROP_Radio_Relay");
            Check(radio != null, "Original field radio placed at the relay station");
            if (radio != null)
            {
                var field = radio.GetComponent<FieldRadio>();
                Check(field != null, "Field radio has a FieldRadio interaction");
                if (field != null)
                {
                    Check(field.GetPrompt().Text == "Toggle relay receiver",
                        "Field radio prompt reads 'Toggle relay receiver'");
                    bool before = field.Powered;
                    var dummy = new GameObject("VALIDATION_INTERACTOR");
                    field.Interact(dummy);
                    Check(field.Powered != before, "Field radio toggles power state");
                    field.Interact(dummy);
                    Check(field.Powered == before, "Field radio returns to its original state");
                    UnityEngine.Object.DestroyImmediate(dummy);
                }
                Check(radio.GetComponentInChildren<Collider>(true) != null,
                    "Field radio has a collider");
                var lod = radio.GetComponent<LODGroup>();
                Check(lod != null && lod.lodCount >= 3,
                    "Field radio has three LOD levels");
            }

            // Trail pads must be flat enough to stand on and high enough to stay dry.
            for (int i = 0; i < IslandLayout.Pads.Length; i++)
            {
                Vector2 pad = IslandLayout.Pads[i];
                Check(Mathf.Abs(IslandLayout.Height(pad.x, pad.y) - IslandLayout.PadHeights[i]) < 0.35f,
                    "Pad " + i + " height matches the documented value");
            }
        }

        private static void CheckVegetationAndBackdrop()
        {
            Section("Vegetation, props and backdrop");

            int palms = CountSceneObjects("VEG_Palm_");
            int ferns = CountSceneObjects("VEG_Fern");
            int rocks = CountSceneObjects("ROCK_");
            int bushes = CountSceneObjects("VEG_Bush");
            int grass = CountSceneObjects("VEG_GrassClump");
            int total = CountSceneObjects("VEG_") + CountSceneObjects("PROP_") + rocks;

            Check(palms >= 20, "Palms scattered (" + palms + ")");
            Check(ferns >= 30, "Ferns scattered (" + ferns + ")");
            Check(bushes >= 20, "Bushes scattered (" + bushes + ")");
            Check(grass >= 40, "Grass clumps scattered (" + grass + ")");
            Check(rocks >= 20, "Rocks scattered (" + rocks + ")");
            Check(total >= 200, "Total decorative instances (" + total + ")");
            Check(CountSceneObjects("BACKDROP_Ridge_") >= 3,
                "Distant ridge silhouettes present");
            Check(CountSceneObjects("COM_") >= 4, "Communication props placed");

            int terrained = 0;
            var tall = SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(r => r.GetComponentsInChildren<Transform>(true))
                .Where(t => t.name.StartsWith("VEG_Palm_") || t.name.StartsWith("VEG_Banyan_"))
                .ToArray();
            foreach (var tree in tall)
                if (tree.position.y > IslandLayout.SeaLevel + 0.5f) terrained++;
            Check(tall.Length == 0 || terrained == tall.Length,
                "Every tree stands above sea level (" + terrained + "/" + tall.Length + ")");
        }

        private static int CountSceneObjects(string prefix)
        {
            // Walking the loaded root objects is reliable in batch mode, where
            // FindObjectsByType can return an empty set for the open scene.
            int count = 0;
            var scene = SceneManager.GetActiveScene();
            foreach (var root in scene.GetRootGameObjects())
                foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                {
                    if (!transform.name.StartsWith(prefix)) continue;
                    if (transform.parent != null && transform.parent.name == "LOD1") continue;
                    count++;
                }
            return count;
        }

        private static void CheckAssetLibrary()
        {
            Section("Custom Blender asset library");

            var register = Phase4AssetPipeline.LoadRegister();
            Check(register.assets.Length == 35, "Register lists 35 custom assets");
            Check(!string.IsNullOrEmpty(register.blender), "Register records the Blender version");

            int missingPrefab = 0, missingModel = 0, missingProvenance = 0,
                missingCollider = 0, missingLod = 0, badHeight = 0;
            int totalTriangles = 0;

            foreach (var entry in register.assets)
            {
                totalTriangles += entry.triangles;
                string prefabPath = Phase4AssetPipeline.PrefabRoot + "/" + entry.name + ".prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null)
                {
                    missingPrefab++;
                    continue;
                }

                if (AssetDatabase.LoadAssetAtPath<GameObject>(
                        Phase4AssetPipeline.ModelRoot + "/" + entry.category + "/" +
                        entry.name + ".fbx") == null) missingModel++;

                var provenance = prefab.GetComponent<AssetProvenance>();
                if (provenance == null || !provenance.HasRecord) missingProvenance++;

                // Ground cover is deliberately walk-through; everything solid
                // must expose a collider.
                bool groundCover = entry.name.Contains("Fern") ||
                                   entry.name.Contains("Bush") ||
                                   entry.name.Contains("Grass");
                if (prefab.GetComponentInChildren<Collider>(true) == null &&
                    entry.category != "Environment" && !groundCover) missingCollider++;

                if (!string.IsNullOrEmpty(entry.lod1_fbx) &&
                    prefab.GetComponent<LODGroup>() == null) missingLod++;

                Bounds bounds = Phase4AssetPipeline.CalculateBounds(prefab);
                float ratio = bounds.size.y / Mathf.Max(entry.height_m, 0.01f);
                if (ratio < 0.95f || ratio > 1.05f) badHeight++;
            }

            var external = Phase4AssetPipeline.LoadExternalRegister();
            Check(external.assets.Length == 3,
                "External CC0 register lists 3 scanned assets");
            int extMissingPrefab = 0, extMissingModel = 0, extMissingProvenance = 0,
                extMissingLod = 0, extBadHeight = 0, extTriangles = 0;
            int cc0Records = 0;
            foreach (var entry in external.assets)
            {
                extTriangles += entry.triangles;
                string prefabPath = Phase4AssetPipeline.PrefabRoot + "/" + entry.name + ".prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null) { extMissingPrefab++; continue; }
                if (AssetDatabase.LoadAssetAtPath<GameObject>(
                        Phase4AssetPipeline.ModelRoot + "/" + entry.category + "/" +
                        entry.name + ".fbx") == null) extMissingModel++;
                var provenance = prefab.GetComponent<AssetProvenance>();
                if (provenance == null || !provenance.HasRecord) extMissingProvenance++;
                else if (provenance.Record.publisher == "Poly Haven" &&
                         provenance.Record.licence.Contains("CC0")) cc0Records++;
                if (!string.IsNullOrEmpty(entry.lod1_fbx) &&
                    prefab.GetComponent<LODGroup>() == null) extMissingLod++;
                Bounds bounds = Phase4AssetPipeline.CalculateBounds(prefab);
                float ratio = bounds.size.y / Mathf.Max(entry.height_m, 0.01f);
                if (ratio < 0.95f || ratio > 1.05f) extBadHeight++;
            }
            Check(extMissingPrefab == 0,
                "All 3 external prefabs built (" + extMissingPrefab + " missing)");
            Check(extMissingModel == 0,
                "All external FBX models imported (" + extMissingModel + " missing)");
            Check(extMissingProvenance == 0,
                "Every external prefab carries provenance (" + extMissingProvenance + " missing)");
            Check(cc0Records == 3,
                "External provenance records CC0 Poly Haven source (" + cc0Records + "/3)");
            Check(extMissingLod == 0,
                "External LOD groups built (" + extMissingLod + " missing)");
            Check(extBadHeight == 0,
                "External heights match source within 5% (" + extBadHeight + " mismatched)");
            Check(extTriangles > 20000 && extTriangles < 80000,
                "External scan triangle budget is reasonable (" + extTriangles + ")");

            Check(missingPrefab == 0, "All 35 prefabs built (" + missingPrefab + " missing)");
            Check(missingModel == 0, "All FBX models imported (" + missingModel + " missing)");
            Check(missingProvenance == 0,
                "Every prefab carries a provenance record (" + missingProvenance + " missing)");
            Check(missingCollider == 0,
                "Every solid asset has a collider (" + missingCollider + " missing)");
            Check(missingLod == 0,
                "Every LOD1 export produced a LODGroup (" + missingLod + " missing)");
            Check(badHeight == 0,
                "Prefab heights match Blender within 5% (" + badHeight + " mismatched)");
            Check(totalTriangles > 8000 && totalTriangles < 80000,
                "Total library triangle budget is reasonable (" + totalTriangles + ")");

            int textureCount = Directory.GetFiles(
                Path.Combine(ProjectRoot, "UnityProject",
                    Phase4AssetPipeline.TextureRoot), "*.png").Length;
            Check(textureCount >= 26, "Custom texture library present (" + textureCount + " files)");

            int missingNormal = 0;
            foreach (var file in Directory.GetFiles(
                         Path.Combine(ProjectRoot, "UnityProject",
                             Phase4AssetPipeline.TextureRoot), "*.png"))
            {
                string name = Path.GetFileNameWithoutExtension(file);
                if (name.EndsWith("_N")) continue;
                // Foliage cards are alpha-tested diffuse sheets shaded with a
                // constant normal in LAST SIGNAL/Foliage; a tangent-space normal
                // map would add noise, not form, at card scale.
                if (name.Contains("_Foliage_")) continue;
                // Water depth/normal fields and rock/foliage masks are data
                // textures, not albedo; they do not need a paired normal map.
                if (name.Contains("Depth") || name.Contains("_Mask") ||
                    name.Contains("_Normal")) continue;
                if (!File.Exists(file.Replace(".png", "_N.png"))) missingNormal++;
            }
            Check(missingNormal == 0, "Every base texture has a normal map");

            var materials = AssetDatabase.FindAssets("t:Material",
                new[] { Phase4AssetPipeline.MaterialRoot });
            Check(materials.Length >= 13, "Shared URP material set created (" +
                                          materials.Length + ")");

            int wrongShader = 0;
            foreach (var guid in materials)
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(
                    AssetDatabase.GUIDToAssetPath(guid));
                if (material == null || material.shader == null ||
                    !(material.shader.name.StartsWith("Universal Render Pipeline") ||
                      material.shader.name.StartsWith("LAST SIGNAL/")))
                    wrongShader++;
            }
            Check(wrongShader == 0, "All custom materials use URP shaders");

            var terrainLayers = AssetDatabase.FindAssets("t:TerrainLayer",
                new[] { Phase4AssetPipeline.TerrainLayerRoot });
            Check(terrainLayers.Length == 8, "Eight TerrainLayer assets created");

            // Original field radio: source, exports, 4K textures, LODs, provenance.
            string radioBlend = Path.Combine(ProjectRoot,
                "Assets_Custom/Blender/Communication/PROP_Radio_FieldReceiver_A.blend");
            string radioFbx = Path.Combine(ProjectRoot,
                "Assets_Custom/Exports/Communication/PROP_Radio_FieldReceiver_A.fbx");
            Check(File.Exists(radioBlend), "Field radio editable .blend source exists");
            Check(File.Exists(radioFbx), "Field radio FBX export exists");
            Check(File.Exists(radioFbx.Replace(".fbx", "_LOD1.fbx")),
                "Field radio LOD1 FBX exists");
            Check(File.Exists(radioFbx.Replace(".fbx", "_LOD2.fbx")),
                "Field radio LOD2 FBX exists");
            var radioPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                Phase4AssetPipeline.PrefabRoot + "/PROP_Radio_FieldReceiver_A.prefab");
            Check(radioPrefab != null, "Field radio prefab built");
            if (radioPrefab != null)
            {
                var radioLod = radioPrefab.GetComponent<LODGroup>();
                Check(radioLod != null && radioLod.lodCount == 3,
                    "Field radio prefab has LOD0/1/2");
                var radioCollider = radioPrefab.GetComponentInChildren<Collider>(true);
                Check(radioCollider != null, "Field radio prefab has a collider");
                var radioProv = radioPrefab.GetComponent<AssetProvenance>();
                Check(radioProv != null && radioProv.HasRecord &&
                      !radioProv.Record.isOfficialGamoraAsset &&
                      radioProv.Record.notes.Contains("PAID_NOT_ACQUIRED"),
                    "Field radio provenance states it is original, not the official Fab asset");
                bool found4K = false;
                foreach (var renderer in radioPrefab.GetComponentsInChildren<Renderer>(true))
                    foreach (var material in renderer.sharedMaterials)
                        if (material != null && material.name.Contains("_4K")) found4K = true;
                Check(found4K, "Field radio prefab uses the 4K hero material set");
            }
            var paintImporter = AssetImporter.GetAtPath(
                Phase4AssetPipeline.TextureRoot + "/TEX_Radio_Paint_4K.png") as TextureImporter;
            Check(paintImporter != null && paintImporter.maxTextureSize == 4096,
                "Field radio paint map imports at 4096");
            var paintLow = AssetImporter.GetAtPath(
                Phase4AssetPipeline.TextureRoot + "/TEX_Radio_Paint_1K.png") as TextureImporter;
            Check(paintLow != null && paintLow.maxTextureSize == 1024,
                "Field radio LOD texture imports at 1024");
        }
    }
}
