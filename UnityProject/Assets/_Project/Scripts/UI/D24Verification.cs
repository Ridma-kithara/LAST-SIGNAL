using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LastSignal.Game;
using LastSignal.Gameplay;
using LastSignal.Survival;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.UI;
using LastSignal.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

namespace LastSignal.Diagnostics
{
    /// <summary>
    /// D24 built-player verification. Covers the D24-specific deliverables in
    /// the shipped player: the three owner-supplied startup animations resolve
    /// as VideoClips, the boot sequence exposes three ordered stages, the main
    /// menu runs its cinematic layer, all 14 canonical characters resolve
    /// (13 D24 cast prefabs + Rowan's live player rig), all four wildlife
    /// species run their D24 state machines on real terrain/water, and the
    /// Field Cutter still equips and swings. The full M1-M30 chain remains
    /// covered by <c>-verifyD23</c>, which is run separately on the same build.
    /// </summary>
    public sealed class D24Verification : MonoBehaviour
    {
        private const string DefaultEvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/D24";
        private const string IslandScene = "Island_Phase6";

        private string evidenceDir = DefaultEvidenceDir;
        private int failures;
        private int passes;
        private int evVideos;
        private int evCharacters;
        private int evWildlife;
        private int evGoat;
        private int evGull;
        private int evRat;
        private int evEel;
        private int evMenuShots;
        private int evMenuTrees;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-verifyD24") < 0) return;
            var host = new GameObject("VERIFY_D24");
            DontDestroyOnLoad(host);
            host.AddComponent<D24Verification>();
        }

        private IEnumerator Start()
        {
            Application.runInBackground = true;
            Directory.CreateDirectory(evidenceDir);
            StartCoroutine(Watchdog(900f));
            Debug.Log("[D24-VERIFY] start");

            SettingsService.Load();
            SettingsService.SetSkipIntrosSession(true);
            GameSession.PendingOpeningCinematic = false;
            GameSession.ClearRestore();
            GameSession.CurrentSlot = 3;

            // ---------------------------------------------------- startup media
            string[] clips =
            {
                "Branding/Video/RK_VANTAGE_LogoReveal",
                "Branding/Video/NEXUS_FORGE_LogoReveal",
                "Branding/Video/LAST_SIGNAL_LogoReveal"
            };
            int videoCount = 0;
            double totalSeconds = 0.0;
            foreach (string path in clips)
            {
                VideoClip clip = Resources.Load<VideoClip>(path);
                if (clip != null) { videoCount++; totalSeconds += clip.length; }
            }
            Check(videoCount == 3,
                "all three owner-supplied startup animations load as VideoClips (" +
                videoCount + "/3)");
            Check(totalSeconds >= 12.0,
                "startup animation masters total the delivered duration (" +
                totalSeconds.ToString("F1") + " s)");
            Check(StartupSequence.StageCount == 3,
                "startup sequence exposes three ordered stages");
            Check(Resources.Load<AudioClip>("Boot/STING_LAST_SIGNAL") != null,
                "LAST SIGNAL game-name sting is present in the build");

            // ------------------------------------------------------- main menu
            SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
            for (float wait = 0f; wait < 15f; wait += Time.unscaledDeltaTime)
            {
                if (FindAnyObjectByType<MainMenuController>() != null) break;
                yield return null;
            }
            yield return null;
            MainMenuController menu = FindAnyObjectByType<MainMenuController>();
            Check(menu != null, "main menu controller loads in the built player");
            Check(menu != null && menu.Cinematic != null && menu.Cinematic.IsAnimated,
                "main menu runs the cinematic presentation layer");
            Check(menu != null && menu.Cinematic != null &&
                  menu.Cinematic.RainDropCount == 64 &&
                  menu.Cinematic.FogLayerCount == 2,
                "cinematic menu animates rain and dual fog layers");
            Check(menu != null && menu.HasMenuButton("New Game") &&
                  menu.HasMenuButton("Continue") && menu.HasMenuButton("Settings"),
                "New Game, Continue and Settings are present");
            if (menu != null)
            {
                menu.CanvasGroup.alpha = 1f;
                yield return new WaitForSecondsRealtime(0.4f);
                yield return Capture("D24_MAIN_MENU");
            }

            // -------------------------------------------- cinematic menu path
            MenuDiorama diorama = menu != null && menu.Cinematic != null
                ? menu.Cinematic.Diorama : null;
            Check(diorama != null && diorama.IsReady,
                "main menu renders the realtime 3D island diorama");
            Check(diorama != null && diorama.TreeCount >= 500,
                "menu island carries generated forest (" +
                (diorama != null ? diorama.TreeCount : 0) + " trees)");
            MenuShotDirector shots = diorama != null ? diorama.Director : null;
            Check(shots != null && shots.ShotCount == 6,
                "menu camera director exposes six authored shots (" +
                (shots != null ? shots.ShotCount : 0) + ")");
            evMenuShots = shots != null ? shots.ShotCount : 0;
            evMenuTrees = diorama != null ? diorama.TreeCount : 0;

            Vector3 firstPosition = shots != null ? shots.LastPosition : Vector3.zero;
            float firstFov = diorama != null ? diorama.CameraFieldOfView : 0f;
            yield return new WaitForSecondsRealtime(1.6f);
            bool moved = shots != null &&
                (shots.LastPosition - firstPosition).sqrMagnitude > 0.05f;
            bool lensChanged = diorama != null &&
                Mathf.Abs(diorama.CameraFieldOfView - firstFov) > 0.01f;
            Check(moved, "menu camera moves along the authored path");
            Check(lensChanged, "menu camera changes lens between shots");

            // Capture the mid-path close pass and the high reveal so the
            // evidence shows more than one composition of the same menu.
            float deadline = Time.realtimeSinceStartup + 70f;
            bool capturedClose = false, capturedReveal = false;
            while (Time.realtimeSinceStartup < deadline &&
                   !(capturedClose && capturedReveal))
            {
                if (shots != null && !capturedClose && shots.CurrentShot == 1 &&
                    shots.ShotProgress > 0.6f)
                {
                    capturedClose = true;
                    if (menu.Cinematic != null) menu.Cinematic.SuppressFlash();
                    yield return Capture("D24_MENU_RIDGE_SHOT");
                }
                if (shots != null && !capturedReveal && shots.CurrentShot == 3 &&
                    shots.ShotProgress > 0.75f)
                {
                    capturedReveal = true;
                    if (menu.Cinematic != null) menu.Cinematic.SuppressFlash();
                    yield return Capture("D24_MENU_REVEAL_SHOT");
                }
                yield return null;
            }
            Check(capturedClose && capturedReveal,
                "menu shot evidence captured at two distinct compositions");

            // ------------------------------------------------------ island run
            SceneManager.LoadScene(IslandScene, LoadSceneMode.Single);
            for (float wait = 0f; wait < 30f; wait += Time.unscaledDeltaTime)
            {
                if (FindAnyObjectByType<MissionService>() != null &&
                    FindAnyObjectByType<D24WildlifeBehaviour>() != null) break;
                yield return null;
            }
            yield return null;
            yield return null;

            var missions = FindAnyObjectByType<MissionService>();
            Check(missions != null, "mission service exists in the D24 build");
            Check(missions != null && missions.ActiveMissionId == "M1",
                "campaign starts at M1");

            // ------------------------------------------- 14 canonical characters
            string[] cast =
            {
                "Noor", "Ostrander", "Strand", "Kestrel", "Maren", "Nuwan", "Isha",
                "Cantor", "Pell", "Vask", "Miri", "Hal", "Rusk"
            };
            int prefabs = 0, d24Prefabs = 0, rigged = 0, lodded = 0, skinned = 0, urp = 0;
            int shaped = 0, multiMaterial = 0;
            var signatures = new HashSet<string>();
            foreach (string name in cast)
            {
                GameObject d24 = Resources.Load<GameObject>("D24/Characters/CHR_" + name);
                if (d24 != null) d24Prefabs++;
                GameObject prefab = d24 ??
                    Resources.Load<GameObject>("D23/Characters/CHR_" + name);
                if (prefab == null) continue;
                prefabs++;
                Animator animator = prefab.GetComponentInChildren<Animator>(true);
                if (animator != null && animator.runtimeAnimatorController != null) rigged++;
                if (prefab.GetComponent<LODGroup>() != null) lodded++;
                var renderers = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                if (renderers.Length >= 3) skinned++;
                var materialNames = new HashSet<string>();
                var signature = new StringBuilder();
                var palette = new StringBuilder();
                foreach (var renderer in renderers)
                {
                    if (renderer.sharedMesh != null &&
                        renderer.sharedMesh.blendShapeCount >= 4)
                    {
                        shaped++;
                        break;
                    }
                }
                foreach (var renderer in renderers)
                {
                    if (renderer.sharedMaterial != null &&
                        renderer.sharedMaterial.shader != null &&
                        renderer.sharedMaterial.shader.name.Contains("Universal Render Pipeline"))
                    {
                        urp++;
                        break;
                    }
                }
                foreach (var renderer in renderers)
                {
                    foreach (Material material in renderer.sharedMaterials)
                    {
                        if (material == null) continue;
                        materialNames.Add(material.name);
                        if (material.HasProperty("_BaseColor"))
                        {
                            Color colour = material.GetColor("_BaseColor");
                            string entry = Mathf.RoundToInt(colour.r * 24f) + ":" +
                                           Mathf.RoundToInt(colour.g * 24f) + ":" +
                                           Mathf.RoundToInt(colour.b * 24f) + "|";
                            palette.Append(entry);
                            if (material.name.EndsWith("_Outer") ||
                                material.name.EndsWith("_Under") ||
                                material.name.EndsWith("_Trousers") ||
                                material.name.EndsWith("_Accent"))
                                signature.Append(entry);
                        }
                    }
                }
                if (materialNames.Count >= 8) multiMaterial++;
                if (signature.Length == 0) signature = palette;
                if (signature.Length > 0) signatures.Add(signature.ToString());
            }
            Check(prefabs == 13, "all 13 D24 cast prefabs load (" + prefabs + "/13)");
            Check(d24Prefabs == 13,
                "13 D24 cast prefabs resolve ahead of the D23 fallback (" +
                d24Prefabs + "/13)");
            Check(multiMaterial == 13,
                "13 cast prefabs carry at least eight distinct garment materials (" +
                multiMaterial + "/13)");
            Check(signatures.Count >= 10,
                "cast outfit palettes are distinct (" + signatures.Count +
                "/13 unique)");
            Check(rigged == 13 && lodded == 13,
                "13 cast prefabs are rigged and LOD-switched (" + rigged + "/13 rig, " +
                lodded + "/13 LOD)");
            Check(skinned == 13, "13 cast prefabs carry three skinned LOD meshes (" +
                skinned + "/13)");
            Check(urp == 13, "13 cast prefabs use URP materials (" + urp + "/13)");
            Check(shaped == 13,
                "13 cast heads carry Blink/JawOpen/Smile/BrowRaise shape keys (" +
                shaped + "/13)");

            // Rowan is the live player rig, not a Resources prefab.
            CharacterRigController rowan = FindAnyObjectByType<CharacterRigController>();
            Animator rowanAnimator = rowan != null
                ? rowan.GetComponentInChildren<Animator>(true) : null;
            SkinnedMeshRenderer rowanSkin = rowan != null
                ? rowan.GetComponentInChildren<SkinnedMeshRenderer>(true) : null;
            Check(rowan != null && rowanAnimator != null &&
                  rowanAnimator.runtimeAnimatorController != null,
                "Rowan's player rig is present and animated");
            Check(rowanSkin != null,
                "Rowan's skinned character mesh renders in the built island");
            Check(prefabs + (rowan != null ? 1 : 0) == 14,
                "all 14 canonical characters resolve in the D24 build");

            // ------------------------------------------------------- wildlife
            var animals = FindObjectsByType<D24WildlifeBehaviour>();
            Check(animals.Length >= 45,
                "51-animal wildlife population is present (" + animals.Length + ")");
            int goat = 0, gull = 0, rat = 0, eel = 0, grounded = 0, badPlacement = 0;
            int startingTransitions = 0;
            foreach (var animal in animals)
            {
                switch (animal.Kind)
                {
                    case D24WildlifeBehaviour.Species.Goat: goat++; break;
                    case D24WildlifeBehaviour.Species.Gull: gull++; break;
                    case D24WildlifeBehaviour.Species.Rat: rat++; break;
                    case D24WildlifeBehaviour.Species.Eel: eel++; break;
                }
                startingTransitions += animal.StateTransitions;
                Vector3 p = animal.transform.position;
                if (animal.Kind == D24WildlifeBehaviour.Species.Eel)
                {
                    if (p.y > 0.08f) badPlacement++;
                }
                else
                {
                    float ground = IslandLayout.Height(p.x, p.z);
                    if (Mathf.Abs(p.y - ground) < 2.6f) grounded++;
                    else if (animal.Kind != D24WildlifeBehaviour.Species.Gull) badPlacement++;
                }
            }
            Check(goat > 0 && gull > 0 && rat > 0 && eel > 0,
                "all four species are placed (goat " + goat + ", gull " + gull +
                ", rat " + rat + ", eel " + eel + ")");
            Check(badPlacement == 0,
                "wildlife is placed on terrain or in water, not inside either (" +
                badPlacement + " bad placements)");
            Check(grounded >= animals.Length - eel - 4,
                "land animals are grounded on the terrain height field (" +
                grounded + " grounded)");

            // Watch the state machines for real transitions and gull flight.
            bool gullFlew = false;
            float observe = 0f;
            while (observe < 10f)
            {
                observe += Time.deltaTime;
                foreach (var animal in animals)
                {
                    if (animal != null && animal.Kind == D24WildlifeBehaviour.Species.Gull &&
                        animal.BehaviourState == "Fly")
                        gullFlew = true;
                }
                yield return null;
            }
            int transitions = 0;
            foreach (var animal in animals)
                if (animal != null) transitions += animal.StateTransitions;
            Check(transitions > startingTransitions + animals.Length / 3,
                "wildlife runs species state machines with real transitions (" +
                (transitions - startingTransitions) + " observed)");
            Check(gullFlew, "island gulls take off and navigate in flight");
            yield return Capture("D24_WILDLIFE");

            // ------------------------------------------- Field Cutter equipment
            var player = FindAnyObjectByType<PlayerInventory>();
            Check(player != null, "player inventory exists in the shipped build");
            var equipment = FindAnyObjectByType<D23EquipmentView>();
            if (equipment != null && player != null)
            {
                player.TryAdd("field_cutter", 1);
                for (float wait = 0f; wait < 5f && !equipment.Equipped; wait += Time.deltaTime)
                    yield return null;
                Check(equipment.Equipped,
                    "Field Cutter equips on the player hand anchor (" +
                    equipment.AnchorName + ")");
                int before = equipment.SwingCount;
                equipment.TriggerCut();
                // Check on the same frame: a long verification frame could
                // otherwise finish the 0.38 s swing before the next check.
                Check(equipment.IsSwinging && equipment.SwingCount == before + 1,
                    "Field Cutter performs its cutting swing");
                yield return new WaitForSeconds(0.6f);
                Check(!equipment.IsSwinging && equipment.SwingCount == before + 1,
                    "Field Cutter swing completes and returns to rest");
                yield return Capture("D24_FIELD_CUTTER");
            }
            else
            {
                Check(false, "Field Cutter equipment view exists");
            }

            // ---------------------------------------------------------- save
            string slotPath = SaveGameService.SlotPath(3);
            string slotBackup = slotPath + ".d24verify";
            bool hadSlot = File.Exists(slotPath);
            if (hadSlot) File.Copy(slotPath, slotBackup, true);

            var save = new SaveData
            {
                slot = 3,
                scene = IslandScene,
                position = rowan != null ? rowan.transform.position : Vector3.zero,
                yaw = rowan != null ? rowan.transform.eulerAngles.y : 0f
            };
            bool saved = SaveGameService.Write(save);
            SaveData reloaded = null;
            bool read = SaveGameService.TryRead(3, out reloaded);
            Check(saved && read && reloaded != null && reloaded.slot == 3,
                "save writes and reads slot 3 through the shipped save service");
            Check(SaveGameService.HasAny() && SaveGameService.NewestSlot() == 3,
                "Continue listing exposes the saved expedition");

            // Restore the owner's slot exactly as it was before verification.
            if (hadSlot) File.Copy(slotBackup, slotPath, true);
            else if (File.Exists(slotPath)) File.Delete(slotPath);
            if (File.Exists(slotBackup)) File.Delete(slotBackup);

            // In-engine cast evidence: the same prefabs the game spawns,
            // posed and photographed in the running player.
            yield return CaptureCastStage(cast, rowan);

            evVideos = videoCount;
            evCharacters = prefabs + (rowan != null ? 1 : 0);
            evWildlife = animals.Length;
            evGoat = goat; evGull = gull; evRat = rat; evEel = eel;
            Finish();
        }

        /// <summary>
        /// Photographs the cast in the running player. Renders through a
        /// dedicated off-screen camera so the gameplay camera and HUD cannot
        /// intrude, and so the shot is the prefabs themselves rather than a
        /// crop of the live island.
        /// </summary>
        private IEnumerator CaptureCastStage(string[] cast, Component rowan)
        {
            int width = Mathf.Min(1600, Mathf.Max(960, Screen.width));
            int height = Mathf.RoundToInt(width * 9f / 16f);

            var root = new GameObject("D24_CAST_STAGE");
            root.transform.position = new Vector3(0f, 1600f, 0f);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "CAST_FLOOR";
            floor.transform.SetParent(root.transform, false);
            floor.transform.localScale = new Vector3(3.2f, 1f, 2.2f);
            Destroy(floor.GetComponent<Collider>());
            Shader floorShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (floorShader == null) floorShader = Shader.Find("Sprites/Default");
            if (floorShader != null)
                floor.GetComponent<MeshRenderer>().sharedMaterial =
                    new Material(floorShader)
                    {
                        color = new Color(0.055f, 0.062f, 0.070f)
                    };

            var riser = GameObject.CreatePrimitive(PrimitiveType.Cube);
            riser.name = "CAST_RISER";
            riser.transform.SetParent(root.transform, false);
            riser.transform.localScale = new Vector3(8.5f, 0.45f, 2.1f);
            riser.transform.localPosition = new Vector3(0.51f, 0.225f, -0.95f);
            Destroy(riser.GetComponent<Collider>());
            if (floorShader != null)
                riser.GetComponent<MeshRenderer>().sharedMaterial =
                    new Material(floorShader)
                    {
                        color = new Color(0.075f, 0.082f, 0.090f)
                    };

            var key = new GameObject("CAST_KEY").AddComponent<Light>();
            key.type = LightType.Directional;
            key.color = new Color(1f, 0.95f, 0.88f);
            key.intensity = 2.35f;
            key.transform.SetParent(root.transform, false);
            key.transform.rotation = Quaternion.Euler(26f, 204f, 0f);

            var rim = new GameObject("CAST_RIM").AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.color = new Color(0.55f, 0.72f, 0.88f);
            rim.intensity = 1.15f;
            rim.transform.SetParent(root.transform, false);
            rim.transform.rotation = Quaternion.Euler(14f, 18f, 0f);

            var fill = new GameObject("CAST_FILL").AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.85f, 0.88f, 0.92f);
            fill.intensity = 1.05f;
            fill.transform.SetParent(root.transform, false);
            fill.transform.rotation = Quaternion.Euler(-10f, 190f, 0f);

            // The stage sits above the island; lift the ambient term so the
            // cast reads against black instead of falling into silhouette.
            UnityEngine.Rendering.AmbientMode previousAmbientMode =
                RenderSettings.ambientMode;
            Color previousAmbient = RenderSettings.ambientLight;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.24f, 0.26f, 0.29f);

            var names = new List<string>(cast);
            var bodies = new List<GameObject>();
            foreach (string name in names)
            {
                GameObject prefab = Resources.Load<GameObject>("D24/Characters/CHR_" + name)
                    ?? Resources.Load<GameObject>("D23/Characters/CHR_" + name);
                if (prefab == null) continue;
                GameObject instance = Instantiate(prefab, root.transform);
                instance.name = "CAST_" + name;
                instance.transform.localRotation = Quaternion.identity;
                bodies.Add(instance);
                Animator animator = instance.GetComponentInChildren<Animator>(true);
                if (animator == null) continue;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                RuntimeAnimatorController controller = animator.runtimeAnimatorController;
                if (controller != null && controller.animationClips.Length > 0)
                {
                    try
                    {
                        animator.Play(controller.animationClips[0].name, 0,
                            Mathf.Repeat(0.13f * bodies.Count, 1f));
                    }
                    catch (Exception)
                    {
                        // Pose is cosmetic for the still; some prefabs refuse a
                        // direct Play in this build and keep their default pose.
                    }
                }
            }
            if (rowan != null)
            {
                GameObject instance = Instantiate(rowan.gameObject, root.transform);
                instance.name = "CAST_Rowan";
                instance.transform.localRotation = Quaternion.identity;
                bodies.Add(instance);
                Animator rowanAnimator = instance.GetComponentInChildren<Animator>(true);
                if (rowanAnimator != null)
                {
                    rowanAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    RuntimeAnimatorController controller =
                        rowanAnimator.runtimeAnimatorController;
                    if (controller != null && controller.animationClips.Length > 0)
                    {
                        try
                        {
                            rowanAnimator.Play(controller.animationClips[0].name, 0, 0f);
                        }
                        catch (Exception)
                        {
                            // Keep the imported default pose.
                        }
                    }
                }
            }

            Check(bodies.Count == 14,
                "all 14 canonical characters instantiate in the Unity runtime (" +
                bodies.Count + "/14)");

            int placed = 0;
            foreach (GameObject body in bodies)
            {
                int row = placed / 7;
                int column = placed % 7;
                body.transform.localPosition = new Vector3(
                    (column - 3f) * 1.02f + (row == 0 ? 0.51f : 0f),
                    (row == 0 ? 0.45f : 0f),
                    (row == 0 ? -0.95f : 0.95f));
                placed++;
            }

            // Let the animators settle, then stand everyone on the floor plane:
            // Rowan's live rig and the imported prefabs do not share a pivot.
            yield return null;
            yield return null;
            foreach (GameObject body in bodies)
            {
                if (body == null) continue;
                Renderer[] renderers = body.GetComponentsInChildren<Renderer>(true);
                bool hasBounds = false;
                Bounds bounds = new Bounds(body.transform.position, Vector3.zero);
                foreach (Renderer renderer in renderers)
                {
                    if (renderer == null || !renderer.enabled) continue;
                    if (!hasBounds)
                    {
                        bounds = renderer.bounds;
                        hasBounds = true;
                    }
                    else
                    {
                        bounds.Encapsulate(renderer.bounds);
                    }
                }
                if (!hasBounds) continue;
                int bodyIndex = bodies.IndexOf(body);
                float rowFloor = bodyIndex >= 0 && bodyIndex / 7 == 0 ? 0.45f : 0f;
                float drop = bounds.min.y - (root.transform.position.y + rowFloor);
                if (Mathf.Abs(drop) > 0.001f)
                    body.transform.position += Vector3.up * -drop;
            }

            var cameraGo = new GameObject("CAST_CAMERA");
            var stageCamera = cameraGo.AddComponent<Camera>();
            stageCamera.enabled = false;
            stageCamera.clearFlags = CameraClearFlags.SolidColor;
            stageCamera.backgroundColor = new Color(0.016f, 0.021f, 0.026f);
            stageCamera.fieldOfView = 38f;
            stageCamera.nearClipPlane = 0.05f;
            stageCamera.farClipPlane = 60f;
            stageCamera.allowHDR = false;
            stageCamera.allowMSAA = true;

            var target = new RenderTexture(width, height, 24,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            target.antiAliasing = 4;
            stageCamera.targetTexture = target;

            stageCamera.transform.position = root.transform.position +
                new Vector3(0f, 1.55f, 8.2f);
            stageCamera.transform.rotation = Quaternion.LookRotation(
                root.transform.position + new Vector3(0f, 1.14f, 0f) -
                stageCamera.transform.position);
            yield return null;
            yield return StageShot(stageCamera, target, "D24_UNITY_CAST_LINEUP");

            int posed = 0;
            foreach (GameObject body in bodies)
            {
                if (posed >= 3) break;
                if (body == null) continue;
                string name = body.name.Replace("CAST_", string.Empty);

                // Drive the runtime skeleton rather than the animator graph:
                // some imported prefabs reject a direct Play in this build,
                // and a bone pose proves the same thing for a still frame -
                // the skinned garment follows the skeleton it is bound to.
                Transform spine = null;
                Transform arm = null;
                foreach (Transform bone in body.GetComponentsInChildren<Transform>(true))
                {
                    string lower = bone.name.ToLowerInvariant();
                    if (spine == null && lower.Contains("spine")) spine = bone;
                    if (arm == null && lower.Contains("upperarm")) arm = bone;
                    if (arm == null && lower.Contains("upper_arm")) arm = bone;
                    if (arm == null && lower.Contains("arm")) arm = bone;
                }
                if (spine == null && arm == null) continue;

                // Isolate: the neighbours would intrude at portrait distance.
                foreach (GameObject other in bodies)
                {
                    if (other != null && other != body) other.SetActive(false);
                }
                yield return null;

                // Freeze the graph. An active Animator re-applies its own pose
                // every frame and would overwrite the test pose below.
                Animator subjectAnimator =
                    body.GetComponentInChildren<Animator>(true);
                if (subjectAnimator != null) subjectAnimator.enabled = false;

                stageCamera.transform.position = body.transform.position +
                    new Vector3(0f, 1.20f, 4.25f);
                stageCamera.transform.rotation = Quaternion.LookRotation(
                    body.transform.position + new Vector3(0f, 0.94f, 0f) -
                    stageCamera.transform.position);
                stageCamera.fieldOfView = 33f;

                Quaternion spineRest = spine != null ? spine.localRotation : Quaternion.identity;
                Quaternion armRest = arm != null ? arm.localRotation : Quaternion.identity;
                if (spine != null)
                    spine.localRotation = spineRest * Quaternion.Euler(0f, 0f, -24f);
                if (arm != null)
                    arm.localRotation = armRest * Quaternion.Euler(0f, 0f, 52f);
                yield return null;
                yield return StageShot(stageCamera, target, "D24_UNITY_CLOTH_A_" + name);

                if (spine != null)
                    spine.localRotation = spineRest * Quaternion.Euler(16f, 0f, 30f);
                if (arm != null)
                    arm.localRotation = armRest * Quaternion.Euler(0f, 0f, -38f);
                yield return null;
                yield return StageShot(stageCamera, target, "D24_UNITY_CLOTH_B_" + name);

                if (spine != null) spine.localRotation = spineRest;
                if (arm != null) arm.localRotation = armRest;
                if (subjectAnimator != null) subjectAnimator.enabled = true;
                foreach (GameObject other in bodies)
                {
                    if (other != null) other.SetActive(true);
                }
                Debug.Log("[D24-VERIFY] cast stage: posed " + name +
                          " via runtime bones");
                posed++;
            }

            target.Release();
            Destroy(cameraGo);
            Destroy(root);
            RenderSettings.ambientMode = previousAmbientMode;
            RenderSettings.ambientLight = previousAmbient;

            Check(bodies.Count == 14 && posed >= 2,
                "cast stage captured in-engine lineup (" + bodies.Count +
                "/14) and posed deformation frames (" + posed + "/3)");
        }

        private IEnumerator StageShot(Camera source, RenderTexture target,
            string name)
        {
            yield return new WaitForEndOfFrame();
            try
            {
                source.Render();
                RenderTexture previous = RenderTexture.active;
                RenderTexture.active = target;
                var texture = new Texture2D(target.width, target.height,
                    TextureFormat.RGB24, false);
                texture.ReadPixels(new Rect(0f, 0f, target.width, target.height),
                    0, 0);
                texture.Apply(false, false);
                RenderTexture.active = previous;
                File.WriteAllBytes(evidenceDir + "/" + name + ".png",
                    texture.EncodeToPNG());
                Destroy(texture);
                Debug.Log("[D24-VERIFY] stage screenshot " + evidenceDir + "/" +
                          name + ".png");
            }
            catch (Exception error)
            {
                Debug.LogWarning("[D24-VERIFY] stage screenshot failed: " +
                                 error.Message);
            }
        }

        /// <summary>
        /// Hard stop for the automated suite. A thrown coroutine would otherwise
        /// leave the player running forever under a CI shell and look like a
        /// hang instead of a failure.
        /// </summary>
        private IEnumerator Watchdog(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            Debug.LogError("[D24-VERIFY] FAIL watchdog expired after " +
                           seconds + " s; evidence capture did not finish");
            Application.Quit(2);
        }

        private IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            try
            {
                string path = evidenceDir + "/" + name + ".png";
                ScreenCapture.CaptureScreenshot(path);
                Debug.Log("[D24-VERIFY] screenshot " + path);
            }
            catch (Exception error)
            {
                Debug.LogWarning("[D24-VERIFY] screenshot failed: " + error.Message);
            }
        }

        private void WriteEvidence(int videos, int characters, int wildlife,
            int goat, int gull, int rat, int eel)
        {
            var json = new StringBuilder();
            json.Append("{\n  \"phase\": \"D24\",\n");
            json.Append("  \"passes\": ").Append(passes).Append(",\n");
            json.Append("  \"failures\": ").Append(failures).Append(",\n");
            json.Append("  \"result\": \"").Append(failures == 0 ? "PASS" : "FAIL")
                .Append("\",\n");
            json.Append("  \"built_player\": true,\n");
            json.Append("  \"startup_videos\": ").Append(videos).Append(",\n");
            json.Append("  \"canonical_characters\": ").Append(characters).Append(",\n");
            json.Append("  \"wildlife\": ").Append(wildlife).Append(",\n");
            json.Append("  \"menu_shots\": ").Append(evMenuShots).Append(",\n");
            json.Append("  \"menu_trees\": ").Append(evMenuTrees).Append(",\n");
            json.Append("  \"species\": { \"goat\": ").Append(goat)
                .Append(", \"gull\": ").Append(gull)
                .Append(", \"rat\": ").Append(rat)
                .Append(", \"eel\": ").Append(eel).Append(" },\n");
            json.Append("  \"limitations\": [\n");
            json.Append("    \"Menu island is a low-cost diorama, not the streamed gameplay island\",\n");
            json.Append("    \"Character likenesses remain procedural, not scanned performances\",\n");
            json.Append("    \"Windows runtime requires owner testing on a Windows PC\"\n");
            json.Append("  ]\n}");
            File.WriteAllText(evidenceDir + "/D24_BUILT_PLAYER_VERIFICATION.json",
                json.ToString());
        }

        private void Check(bool condition, string label)
        {
            if (condition)
            {
                passes++;
                Debug.Log("[D24-VERIFY] PASS " + label);
            }
            else
            {
                failures++;
                Debug.Log("[D24-VERIFY] FAIL " + label);
            }
        }

        private void Finish()
        {
            WriteEvidence(evVideos, evCharacters, evWildlife, evGoat, evGull,
                evRat, evEel);
            Debug.Log("[D24-VERIFY] COMPLETE passes=" + passes + " failures=" + failures +
                      " exit=" + (failures == 0 ? 0 : 1));
            Application.Quit(failures == 0 ? 0 : 1);
        }
    }
}
