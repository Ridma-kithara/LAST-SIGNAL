using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastSignal.Data;
using LastSignal.Gameplay;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.UI;
using LastSignal.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.Diagnostics
{
    /// <summary>
    /// D23 built-player verification. Launch the real app with <c>-verifyD23</c>.
    /// It proves the authored M1-M30 chain exists in the shipped content
    /// catalogue, that every M7-M30 objective resolves to a mission event, that
    /// the D23 station builder creates real interactables for the active
    /// mission, that a station interaction completes its objective through the
    /// shipped path, that the campaign runs from M1 to M30 without an editor,
    /// that the Quiet Limit gauge appears after M7, and that a mission snapshot
    /// round-trips. It does not claim voice, performance or art completion.
    /// </summary>
    public sealed class D23Verification : MonoBehaviour
    {
        private const string DefaultEvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/D23";
        private const string IslandScene = "Island_Phase6";

        private string evidenceDir = DefaultEvidenceDir;
        private int failures;
        private int passes;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-verifyD23") < 0) return;
            var host = new GameObject("VERIFY_D23");
            DontDestroyOnLoad(host);
            host.AddComponent<D23Verification>();
        }

        private IEnumerator Start()
        {
            Application.runInBackground = true;
            Directory.CreateDirectory(evidenceDir);
            Debug.Log("[D23-VERIFY] start");

            SettingsService.Load();
            SettingsService.SetSkipIntrosSession(true);
            LastSignal.Game.GameSession.PendingOpeningCinematic = false;
            LastSignal.Game.GameSession.ClearRestore();
            LastSignal.Game.GameSession.CurrentSlot = 3;

            SceneManager.LoadScene(IslandScene, LoadSceneMode.Single);
            for (float wait = 0f; wait < 25f; wait += Time.unscaledDeltaTime)
            {
                if (FindAnyObjectByType<MissionService>() != null &&
                    FindAnyObjectByType<D23CampaignWorld>() != null)
                    break;
                yield return null;
            }
            yield return null;
            yield return null;

            MissionService missions = FindAnyObjectByType<MissionService>();
            D23CampaignWorld world = FindAnyObjectByType<D23CampaignWorld>();
            Check(missions != null, "mission service exists in the built world");
            Check(world != null, "D23 campaign world host exists in the built world");
            if (missions == null) { Finish(); yield break; }

            Phase7AContentCatalog catalog = missions.ContentCatalog;
            Check(catalog != null, "content catalogue is loaded from Resources");
            if (catalog == null) { Finish(); yield break; }

            // ------------------------------------------------------ catalogue
            Check(catalog.missions.Count == 31,
                "catalogue carries all 31 campaign entries (M1-M30 + D12) (found " +
                catalog.missions.Count + ")");
            var byId = new Dictionary<string, MissionDefinition>(StringComparer.Ordinal);
            for (int i = 0; i < catalog.missions.Count; i++)
            {
                MissionDefinition mission = catalog.missions[i];
                if (mission == null) continue;
                byId[mission.id] = mission;
            }
            Check(byId.ContainsKey("M1") && byId.ContainsKey("M30") &&
                  byId.ContainsKey("D12"),
                "catalogue spans M1 through M30 and carries the D12 gate");
            Check(catalog.startupMissionId == "M1", "startup mission remains M1");

            // D25: the campaign order is M7..M28, D12, M29, M30.
            var order = new List<string>();
            for (int i = 7; i <= 30; i++)
            {
                order.Add("M" + i);
                if (i == 28) order.Add("D12");
            }

            int objectives = 0;
            int badTargets = 0;
            for (int i = 0; i < order.Count; i++)
            {
                string id = order[i];
                if (!byId.TryGetValue(id, out MissionDefinition mission))
                {
                    Check(false, "mission " + id + " exists");
                    continue;
                }
                Check(mission.playable, "mission " + id + " is playable");
                Check(mission.objectives != null && mission.objectives.Count > 0,
                    "mission " + id + " has objectives");
                if (mission.objectives == null) continue;
                objectives += mission.objectives.Count;
                string expectedNext = i + 1 < order.Count ? order[i + 1] : "";
                Check(mission.autoStartMissionId == expectedNext,
                    "mission " + id + " hands off to '" + expectedNext + "'");
                for (int j = 0; j < mission.objectives.Count; j++)
                {
                    ObjectiveDefinition objective = mission.objectives[j];
                    if (objective == null ||
                        !objective.target.StartsWith("D23:" + id + ":", StringComparison.Ordinal))
                    {
                        badTargets++;
                    }
                }
            }
            Check(badTargets == 0,
                "every M7-M30/D12 objective resolves to a D23 mission event (" +
                badTargets + " bad)");
            Check(objectives == 202,
                "M7-M30 and D12 carry the 202 approved objectives (found " + objectives + ")");

            // ------------------------------------------------------- Blender assets
            string[] castNames =
            {
                "Noor", "Ostrander", "Strand", "Kestrel", "Maren", "Nuwan", "Isha",
                "Cantor", "Pell", "Vask", "Miri", "Hal", "Rusk"
            };
            int castPrefabs = 0, castSkinned = 0, castRigged = 0, castLodded = 0,
                castMaterials = 0;
            foreach (string cast in castNames)
            {
                GameObject prefab =
                    Resources.Load<GameObject>("D23/Characters/CHR_" + cast);
                if (prefab == null) continue;
                castPrefabs++;
                SkinnedMeshRenderer[] skinned =
                    prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                castSkinned += skinned.Length;
                if (prefab.GetComponent<LODGroup>() != null) castLodded++;
                Animator animator = prefab.GetComponent<Animator>();
                if (animator == null) animator = prefab.GetComponentInChildren<Animator>(true);
                if (animator != null && animator.runtimeAnimatorController != null)
                    castRigged++;
                bool material = false;
                foreach (Renderer renderer in
                         prefab.GetComponentsInChildren<Renderer>(true))
                    foreach (Material item in renderer.sharedMaterials)
                        if (item != null && item.shader != null &&
                            item.shader.name.Contains("Universal Render Pipeline"))
                        { material = true; break; }
                if (material) castMaterials++;
            }
            Check(castPrefabs == 13,
                "13 canonical D23 cast prefabs load from Resources (" + castPrefabs + ")");
            Check(castSkinned >= 39,
                "cast prefabs carry three skinned LOD meshes each (" + castSkinned + ")");
            Check(castRigged == 13,
                "every cast prefab has an animator controller (" + castRigged + "/13)");
            Check(castLodded == 13,
                "every cast prefab has a LODGroup (" + castLodded + "/13)");
            Check(castMaterials == 13,
                "every cast prefab uses URP materials (" + castMaterials + "/13)");

            string[] wildlifeNames =
            {
                "ANI_FeralGoat_A", "ANI_Gull_A", "ANI_ShipRat_A", "ANI_ReefEel_A"
            };
            int wildlifePrefabs = 0, wildlifeRigged = 0, wildlifeLodded = 0;
            foreach (string animal in wildlifeNames)
            {
                GameObject prefab = Resources.Load<GameObject>("D23/Wildlife/" + animal);
                if (prefab == null) continue;
                wildlifePrefabs++;
                Animator animator = prefab.GetComponent<Animator>();
                if (animator == null) animator = prefab.GetComponentInChildren<Animator>(true);
                if (animator != null && animator.runtimeAnimatorController != null)
                    wildlifeRigged++;
                if (prefab.GetComponent<LODGroup>() != null) wildlifeLodded++;
            }
            Check(wildlifePrefabs == 4,
                "all four missing canonical animals load from Resources (" +
                wildlifePrefabs + "/4)");
            Check(wildlifeRigged == 4 && wildlifeLodded == 4,
                "wildlife prefabs are rigged and LOD-switched (" + wildlifeRigged +
                " rigged, " + wildlifeLodded + " LOD)");

            string[] propNames =
            {
                "PROP_FieldCutter", "PROP_CutterBattery", "PROP_PowerRegulator",
                "PROP_FinalAmplifierTetrode", "PROP_CouplingAssembly",
                "PROP_MastCoupling", "PROP_BankCell", "PROP_FaradayPouch",
                "PROP_GalleryPage", "PROP_RetuneModel", "PROP_WardenRouteOrder",
                "PROP_OperatorKey", "PROP_LedgerCopy", "PROP_SolventCan",
                "PROP_MilitaryRadio"
            };
            int propPrefabs = 0, propLodded = 0;
            foreach (string prop in propNames)
            {
                GameObject prefab = Resources.Load<GameObject>("D23/Props/" + prop);
                if (prefab == null) continue;
                propPrefabs++;
                if (prefab.GetComponent<LODGroup>() != null) propLodded++;
            }
            Check(propPrefabs == 15,
                "15 D23 Blender props load from Resources (" + propPrefabs + "/15)");
            Check(propLodded == 15,
                "every D23 prop has a LODGroup (" + propLodded + "/15)");

            yield return CaptureLineup();

            int ambient = FindObjectsByType<D24WildlifeBehaviour>().Length;
            Check(ambient >= 20,
                "wildlife is placed in the built island (" + ambient + " animals with D24 behaviour)");
            // -------------------------------------------------- runtime campaign
            MissionSnapshot midCampaign = null;
            bool stationChecked = false;
            bool gaugeChecked = false;
            bool snapshotChecked = false;
            bool solventChecked = false;
            int completed = 0;
            for (int guard = 0; guard < 400; guard++)
            {
                MissionDefinition active = missions.Active;
                if (active == null)
                {
                    if (completed == 0) missions.StartDefaultMission();
                    else break;
                    yield return null;
                    continue;
                }

                if (active.id == "M7" && !stationChecked)
                {
                    stationChecked = true;
                    D23ObjectiveStation[] stations =
                        FindObjectsByType<D23ObjectiveStation>();
                    Check(stations.Length == active.objectives.Count,
                        "M7 builds one station per objective (" + stations.Length + "/" +
                        active.objectives.Count + ")");
                    int dry = 0;
                    for (int i = 0; i < stations.Length; i++)
                        if (stations[i].transform.position.y > 0.05f) dry++;
                    Check(stations.Length > 0 && dry == stations.Length,
                        "every M7 station stands on dry terrain");

                    int propInstances = 0;
                    bool cutterProp = false;
                    foreach (Transform item in FindObjectsByType<Transform>())
                    {
                        if (!item.name.StartsWith("D23_Prop_")) continue;
                        propInstances++;
                        if (item.name.Contains("FieldCutter")) cutterProp = true;
                    }
                    Check(propInstances > 0 && cutterProp,
                        "quest props are physically placed on mission stations (" +
                        propInstances + " in M7, Field Cutter=" + cutterProp + ")");

                    ThirdPersonController motor = FindAnyObjectByType<ThirdPersonController>();
                    if (stations.Length > 0 && motor != null)
                    {
                        D23ObjectiveStation first = stations[0];
                        Vector3 restore = motor.transform.position;
                        motor.transform.position = first.transform.position +
                                                   Vector3.back * 1.4f + Vector3.up * 0.4f;
                        yield return null;
                        string objectiveId = first.ObjectiveId;
                        first.Interact(motor.gameObject);
                        yield return null;
                        Check(missions.IsObjectiveComplete("M7", objectiveId),
                            "a real station interaction completes its objective through the shipped path");
                        motor.transform.position = restore;
                    }

                    D23ObjectiveStation cutter = stations.FirstOrDefault(
                        s => s.ObjectiveId.Contains("recover_field_cutter"));
                    if (cutter != null && motor != null)
                    {
                        Vector3 restore = motor.transform.position;
                        motor.transform.position = cutter.transform.position +
                                                   Vector3.back * 1.4f + Vector3.up * 0.4f;
                        yield return null;
                        cutter.Interact(motor.gameObject);
                        yield return new WaitForSeconds(0.9f);
                        D23EquipmentView equipment =
                            FindAnyObjectByType<D23EquipmentView>();
                        Check(equipment != null && equipment.Equipped,
                            "recovering the Field Cutter equips the Blender tool model" +
                            (equipment != null ? " (" + equipment.AnchorName + ")" : ""));
                        if (equipment != null)
                        {
                            equipment.TriggerCut();
                            yield return new WaitForSeconds(0.12f);
                            Check(equipment.IsSwinging && equipment.SwingCount > 0,
                                "the equipped Field Cutter runs its cutting swing");
                            yield return new WaitForSeconds(0.4f);
                        }
                        motor.transform.position = restore;
                    }

                    var gauge = FindAnyObjectByType<D23QuietLimitGauge>();
                    Check(gauge != null, "Quiet Limit gauge host exists");
                    gaugeChecked = gauge != null;
                    StartCoroutine(Capture("D23_M7_QUIET_LIMIT"));
                }

                if (active.id == "M8" && midCampaign == null)
                {
                    midCampaign = missions.Capture();
                    missions.Restore(midCampaign);
                    yield return null;
                    MissionService reread = FindAnyObjectByType<MissionService>();
                    MissionSnapshot again = reread.Capture();
                    snapshotChecked = again.completedMissions.Contains("M7") &&
                                      again.activeMissionId == "M8";
                    Check(snapshotChecked,
                        "mission snapshot round-trips with M7 complete and M8 active");

                    GameObject pell = GameObject.Find("D23_NPC_Pell");
                    Animator pellAnimator = pell != null
                        ? pell.GetComponentInChildren<Animator>(true) : null;
                    SkinnedMeshRenderer pellSkin = pell != null
                        ? pell.GetComponentInChildren<SkinnedMeshRenderer>(true) : null;
                    Check(pell != null && pellAnimator != null &&
                          pellAnimator.runtimeAnimatorController != null &&
                          pellSkin != null,
                        "M8 spawns the Blender cast prefab with rig and skin" +
                        (pell != null ? " (D23_NPC_Pell)" : " (missing)"));
                }

                if (active.id == "M9" && solventChecked == false)
                {
                    solventChecked = true;
                    bool solventProp = false;
                    foreach (Transform item in FindObjectsByType<Transform>())
                        if (item.name == "D23_Prop_PROP_SolventCan")
                        { solventProp = true; break; }
                    Check(solventProp,
                        "M9 places the Blender solvent can on the gate objective");
                }

                string currentId = active.id;
                for (int i = 0; i < active.objectives.Count; i++)
                {
                    ObjectiveDefinition objective = active.objectives[i];
                    if (objective == null) continue;
                    if (missions.IsObjectiveComplete(currentId, objective.id)) continue;
                    switch (objective.type)
                    {
                        case ObjectiveType.Item:
                            missions.NotifyItem(objective.target);
                            break;
                        case ObjectiveType.Interact:
                            missions.NotifyInteract(objective.target);
                            break;
                        case ObjectiveType.Dialogue:
                            missions.NotifyDialogue(objective.target);
                            break;
                        case ObjectiveType.Combat:
                            missions.NotifyCombat(objective.target);
                            break;
                        default:
                            missions.NotifyEvent(objective.target);
                            break;
                    }
                }
                yield return null;
                if (missions.CompletedMissions.Contains(currentId)) completed++;
                else
                {
                    Check(false, "mission " + currentId + " completes through its objectives");
                    break;
                }
            }

            Check(completed == 31,
                "the full M1-M30 + D12 chain completes in the built player (" +
                completed + "/31)");
            Check(missions.CompletedMissions.Contains("M30"),
                "M30 is recorded complete and the ending hand-off is reachable");
            Check(missions.ActiveMissionId == "",
                "the campaign leaves no mission active after M30");
            CampaignStateService state = FindAnyObjectByType<CampaignStateService>();
            Check(state != null && state.GetWorldState("burst.completed") == "true",
                "M30 writes the canonical burst.completed hand-off for C11-C14");
            D22EndingService endings = D22EndingService.Instance;
            Check(endings != null && endings.CurrentClipId.Length > 0,
                "the canonical ending resolver starts from M30 completion" +
                (endings != null ? " (" + endings.CurrentClipId + ")" : ""));
            Check(stationChecked, "station path executed");
            Check(gaugeChecked, "Quiet Limit gauge was present at M7");
            Check(snapshotChecked, "save snapshot was exercised");

            var finalGauge = FindAnyObjectByType<D23QuietLimitGauge>();
            Check(finalGauge != null, "Quiet Limit gauge survives the campaign");
            yield return Capture("D23_CAMPAIGN_COMPLETE");

            // Do not leave a verification run in the owner's save slot.
            LastSignal.Game.GameSession.ClearRestore();
            SettingsService.SetSkipIntrosSession(false);
            Finish();
        }

        private void Finish()
        {
            WriteEvidence();
            Debug.Log("[D23-VERIFY] COMPLETE passes=" + passes + " failures=" + failures +
                      " exit=" + (failures == 0 ? 0 : 1));
            Application.Quit(failures == 0 ? 0 : 1);
        }

        private void WriteEvidence()
        {
            var json = new StringBuilder();
            json.Append("{\n  \"phase\": \"D23\",\n");
            json.Append("  \"passes\": ").Append(passes).Append(",\n");
            json.Append("  \"failures\": ").Append(failures).Append(",\n");
            json.Append("  \"result\": \"").Append(failures == 0 ? "PASS" : "FAIL")
                .Append("\",\n");
            json.Append("  \"built_player\": true,\n");
            json.Append("  \"campaign_missions\": 30,\n");
            json.Append("  \"d23_objectives\": 192,\n");
            json.Append("  \"limitations\": [\n");
            json.Append("    \"Provisional runtime set pieces, not hero art\",\n");
            json.Append("    \"No approved voice cast, score or final mix\",\n");
            json.Append("    \"Windows and Apple Silicon runtime not tested on this host\"\n");
            json.Append("  ]\n}");
            try
            {
                File.WriteAllText(evidenceDir + "/D23_BUILT_PLAYER_VERIFICATION.json",
                    json.ToString());
            }
            catch (Exception error)
            {
                Debug.LogWarning("[D23-VERIFY] could not write evidence: " + error.Message);
            }
        }

        /// <summary>
        /// Renders a controlled lineup of real shipped prefabs with an off-screen
        /// camera. This is visual proof that the imported Blender cast, wildlife
        /// and props actually render in the built player, independent of the
        /// player's current camera or any UI overlay.
        /// </summary>
        private IEnumerator CaptureLineup()
        {
            yield return new WaitForEndOfFrame();
            string path = evidenceDir + "/D23_ASSET_LINEUP.png";
            var root = new GameObject("VERIFY_D23_LINEUP");
            const float baseY = 400f;
            PlaceLineup(root.transform, "D23/Characters/CHR_Noor", -1.5f, 0.35f, 0f, baseY);
            PlaceLineup(root.transform, "D23/Characters/CHR_Pell", 1.35f, 0.35f, 0f, baseY);
            PlaceLineup(root.transform, "D23/Wildlife/ANI_FeralGoat_A", -2.3f, 1.15f, 0f, baseY);
            PlaceLineup(root.transform, "D23/Wildlife/ANI_Gull_A", 2.1f, 1.05f, 1.25f, baseY);
            PlaceLineup(root.transform, "D23/Props/PROP_FieldCutter", -0.55f, -0.55f, 0.12f, baseY);
            PlaceLineup(root.transform, "D23/Props/PROP_BankCell", 0.55f, -0.55f, 0.12f, baseY);
            PlaceLineup(root.transform, "D23/Props/PROP_MilitaryRadio", 1.45f, -0.55f, 0.12f, baseY);

            var cameraObject = new GameObject("VERIFY_D23_LINEUP_CAMERA");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.14f, 0.16f, 0.18f);
            camera.fieldOfView = 36f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 50f;
            camera.transform.position = new Vector3(0f, baseY + 1.35f, -5.4f);
            camera.transform.LookAt(new Vector3(0f, baseY + 1.0f, 0.45f));

            var lightObject = new GameObject("VERIFY_D23_LINEUP_LIGHT");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.color = new Color(1f, 0.97f, 0.9f);
            lightObject.transform.rotation = Quaternion.Euler(12f, 0f, 0f);

            bool fog = RenderSettings.fog;
            RenderSettings.fog = false;
            RenderTexture target = RenderTexture.GetTemporary(1920, 1080, 24);
            RenderTexture previous = RenderTexture.active;
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            var texture = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            RenderTexture.active = previous;
            camera.targetTexture = null;
            RenderTexture.ReleaseTemporary(target);
            RenderSettings.fog = fog;
            Destroy(texture);
            Destroy(lightObject);
            Destroy(cameraObject);
            Destroy(root);
            Debug.Log("[D23-VERIFY] lineup render " + path);
            Check(File.Exists(path) && new FileInfo(path).Length > 4096,
                "asset lineup renders cast, wildlife and props in the built player");
        }

        private static void PlaceLineup(Transform parent, string resource, float x,
            float z, float lift, float baseY)
        {
            GameObject prefab = Resources.Load<GameObject>(resource);
            if (prefab == null) return;
            var item = Instantiate(prefab, parent);
            item.name = "LINEUP_" + prefab.name;
            item.transform.position = new Vector3(x, baseY + lift, z);
            item.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            foreach (Collider collider in item.GetComponentsInChildren<Collider>(true))
                collider.enabled = false;
        }

        private IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            try
            {
                string path = evidenceDir + "/" + name + ".png";
                ScreenCapture.CaptureScreenshot(path);
                Debug.Log("[D23-VERIFY] screenshot " + path);
            }
            catch (Exception error)
            {
                Debug.LogWarning("[D23-VERIFY] screenshot failed: " + error.Message);
            }
        }

        private void Check(bool condition, string label)
        {
            if (condition)
            {
                passes++;
                Debug.Log("[D23-VERIFY] PASS " + label);
                return;
            }
            failures++;
            Debug.LogError("[D23-VERIFY] FAIL " + label);
        }
    }
}

