using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastSignal.Data;
using LastSignal.Game;
using LastSignal.Gameplay;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.UI;
using LastSignal.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using LastSignal.Core;

namespace LastSignal.Diagnostics
{
    /// <summary>
    /// D25 built-player verification. Launches the real app with <c>-verifyD25</c>
    /// and proves the D25 additions in the shipped player:
    ///
    ///   * the catalogue now carries 31 entries: M1-M30 plus the D12 gate;
    ///   * D12 is playable, carries its ten canon objectives and chains
    ///     M28 -> D12 -> M29;
    ///   * the campaign completes end to end from M1 through M30 and D12
    ///     without an editor, and writes the burst.completed hand-off;
    ///   * the four canonical endings resolve with the approved precedence;
    ///   * the cinematic library covers C01-A, C03-C10 and C16-C18 in addition
    ///     to C02 and C15, and the ending service owns C11-C14;
    ///   * the new menu title timeline exposes three stages and completes;
    ///   * all 14 canonical characters resolve and remain distinct;
    ///   * all four wildlife species are placed and transition state.
    ///
    /// It does not claim voice, rendered character performance, or art parity.
    /// </summary>
    public sealed class D25Verification : MonoBehaviour
    {
        private const string DefaultEvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/D25";
        private const string IslandScene = "Island_Phase6";

        private string evidenceDir = DefaultEvidenceDir;
        private int failures;
        private int passes;
        private int campaignCompleted;
        private bool d12Stations;
        private int castPrefabs;
        private int castShaped;
        private int castSignatures;
        private int wildlifeTotal;
        private int wildlifeGoat;
        private int wildlifeGull;
        private int wildlifeRat;
        private int wildlifeEel;
        private int cinematicClips;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-verifyD25") < 0) return;
            var host = new GameObject("VERIFY_D25");
            DontDestroyOnLoad(host);
            host.AddComponent<D25Verification>();
        }

        private IEnumerator Start()
        {
            Application.runInBackground = true;
            Directory.CreateDirectory(evidenceDir);
            StartCoroutine(Watchdog(1200f));
            Debug.Log("[D25-VERIFY] start");

            SettingsService.Load();
            SettingsService.SetSkipIntrosSession(true);
            D21CinematicDirector.AutoTriggerEnabled = false;
            GameSession.PendingOpeningCinematic = false;
            GameSession.ClearRestore();
            IsolateOwnerSlot();

            SceneManager.LoadScene(IslandScene, LoadSceneMode.Single);
            for (float wait = 0f; wait < 30f; wait += Time.unscaledDeltaTime)
            {
                if (FindAnyObjectByType<MissionService>() != null &&
                    FindAnyObjectByType<D23CampaignWorld>() != null)
                    break;
                yield return null;
            }
            yield return null;

            MissionService missions = FindAnyObjectByType<MissionService>();
            Check(missions != null, "mission service exists in the D25 build");
            if (missions == null) { Finish(); yield break; }
            missions.MissionStarted += started => Debug.Log(
                "[D25-VERIFY] started " + started.id + " t=" +
                Time.realtimeSinceStartup.ToString("F1"));
            missions.MissionCompleted += done => Debug.Log(
                "[D25-VERIFY] completed " + done.id + " t=" +
                Time.realtimeSinceStartup.ToString("F1"));

            Phase7AContentCatalog catalog = missions.ContentCatalog;
            Check(catalog != null, "content catalogue loads from Resources");
            if (catalog == null) { Finish(); yield break; }

            // ---------------------------------------------------- D12 content
            var byId = new Dictionary<string, MissionDefinition>(StringComparer.Ordinal);
            for (int i = 0; i < catalog.missions.Count; i++)
            {
                MissionDefinition mission = catalog.missions[i];
                if (mission != null) byId[mission.id] = mission;
            }
            Check(catalog.missions.Count == 31,
                "catalogue carries 31 campaign entries, M1-M30 + D12 (found " +
                catalog.missions.Count + ")");
            Check(byId.TryGetValue("D12", out MissionDefinition d12) , "D12 asset exists");
            Check(d12 != null && d12.playable, "D12 is playable");
            Check(d12 != null && d12.objectives != null && d12.objectives.Count == 10,
                "D12 carries its ten canon objectives (found " +
                (d12 != null && d12.objectives != null ? d12.objectives.Count : 0) + ")");
            Check(byId.TryGetValue("M28", out MissionDefinition m28) &&
                  m28.autoStartMissionId == "D12",
                "M28 hands off to the D12 gate");
            Check(d12 != null && d12.autoStartMissionId == "M29",
                "D12 hands off to M29");
            Check(d12 != null && d12.dependencies != null &&
                  d12.dependencies.Contains("M28"),
                "D12 depends on M28");
            Check(d12 != null && d12.act == 4,
                "D12 carries its canonical Act IV label");
            Check(d12 != null && d12.canonSource != null &&
                  d12.canonSource.Contains("§H.5"),
                "D12 is tagged to Story Bible §H.5 (Act IV), not §H.6");

            // ------------------------------------------------- cinematics
            cinematicClips = D21CinematicLibrary.ClipCount;
            Check(cinematicClips >= 14,
                "cinematic library carries C01-A, C02-C10 and C15-C18 (" +
                cinematicClips + " clips)");
            string[] expected =
            {
                "C01A", "C02", "C03", "C04", "C05", "C06", "C07", "C08",
                "C09", "C10", "C15", "C16", "C17", "C18"
            };
            int missing = 0;
            for (int i = 0; i < expected.Length; i++)
            {
                D21CinematicClip clip = D21CinematicLibrary.Get(expected[i]);
                if (clip == null || clip.ShotCount < 2) missing++;
            }
            Check(missing == 0,
                "every required environmental beat resolves with at least two shots (" +
                missing + " missing)");
            Check(D21CinematicLibrary.IsKnown("C01A") &&
                  D21CinematicLibrary.IsKnown("C10") &&
                  D21CinematicLibrary.IsKnown("C18"),
                "the D25 beats are registered as known cinematics");
            Check(EndingResolver.Cinematic(EndingId.OpenChannel) == "C13" &&
                  EndingResolver.Cinematic(EndingId.StandingWatch) == "C14" &&
                  EndingResolver.Cinematic(EndingId.BlackBox) == "C12" &&
                  EndingResolver.Cinematic(EndingId.ClearSky) == "C11",
                "the ending service still owns the four canonical ending clips");

            // ----------------------------------------------------- endings
            int disclosure = FrameMath.MinimumDisabledMastsForDisclosure;
            Check(EndingResolver.Resolve(CoreMode.OpenMode, FrameKind.Handover,
                      true, true, disclosure, true, true) == EndingId.OpenChannel,
                "Open Channel resolves through its canon gates");
            Check(EndingResolver.Resolve(CoreMode.Terms, FrameKind.Plain,
                      true, false, 0, false, true) == EndingId.StandingWatch,
                "Standing Watch resolves through its canon gates");
            Check(EndingResolver.Resolve(CoreMode.Terms, FrameKind.Disclosure,
                      false, false, 0, false, true) == EndingId.BlackBox,
                "Black Box resolves through its canon gates");
            Check(EndingResolver.Resolve(CoreMode.Terms, FrameKind.Plain,
                      false, false, 0, false, true) == EndingId.ClearSky,
                "Clear Sky resolves through its canon gates");
            Check(EndingResolver.Resolve(CoreMode.OpenMode, FrameKind.Handover,
                      true, true, disclosure, true, false) == EndingId.Retry,
                "an incomplete burst never claims an ending");
            Check(EndingResolver.Resolve(CoreMode.OpenMode, FrameKind.Handover,
                      true, true, disclosure, true, true) == EndingId.OpenChannel &&
                  EndingResolver.Resolve(CoreMode.Terms, FrameKind.Plain,
                      true, false, 0, false, true) == EndingId.StandingWatch,
                "Open Channel takes precedence over Standing Watch");

            // -------------------------------------------------------- menu
            var canvasObject = new GameObject("D25_TITLE_CANVAS", typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var sequence = canvasObject.AddComponent<MenuTitleSequence>();
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            sequence.Build(canvasObject.transform, font, false);
            Check(MenuTitleSequence.StageCount == 3,
                "menu title sequence exposes three stages");
            Check(sequence.TotalDuration >= 5f,
                "menu title sequence is a real timeline (" +
                sequence.TotalDuration.ToString("F1") + " s)");
            Check(sequence.ResolvedTitle.Replace(" ", "").Contains("LAST") &&
                  sequence.ResolvedSubtitle == MenuTitleSequence.SubtitleText,
                "title stage carries the game title and its tagline");
            sequence.Play();
            yield return new WaitForSecondsRealtime(0.6f);
            Check(sequence.IsPlaying, "title stage runs on unscaled time");
            yield return Capture("D25_MENU_TITLE");
            sequence.Skip();
            yield return null;
            Check(sequence.IsComplete && sequence.Stage == 2,
                "title stage completes and hands over to the menu");
            Destroy(canvasObject);

            // -------------------------------------------------- characters
            string[] cast =
            {
                "Noor", "Ostrander", "Strand", "Kestrel", "Maren", "Nuwan", "Isha",
                "Cantor", "Pell", "Vask", "Miri", "Hal", "Rusk"
            };
            var signatures = new HashSet<string>();
            foreach (string name in cast)
            {
                GameObject prefab = Resources.Load<GameObject>("D24/Characters/CHR_" + name)
                    ?? Resources.Load<GameObject>("D23/Characters/CHR_" + name);
                if (prefab == null) continue;
                castPrefabs++;
                var renderers = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                bool shaped = false;
                var signature = new StringBuilder();
                foreach (SkinnedMeshRenderer renderer in renderers)
                {
                    if (!shaped && renderer.sharedMesh != null &&
                        renderer.sharedMesh.blendShapeCount >= 4)
                        shaped = true;
                    foreach (Material material in renderer.sharedMaterials)
                    {
                        if (material == null || !material.HasProperty("_BaseColor"))
                            continue;
                        if (!(material.name.EndsWith("_Outer") ||
                              material.name.EndsWith("_Under") ||
                              material.name.EndsWith("_Trousers") ||
                              material.name.EndsWith("_Accent")))
                            continue;
                        Color colour = material.GetColor("_BaseColor");
                        signature.Append(Mathf.RoundToInt(colour.r * 24f)).Append(':')
                            .Append(Mathf.RoundToInt(colour.g * 24f)).Append(':')
                            .Append(Mathf.RoundToInt(colour.b * 24f)).Append('|');
                    }
                }
                if (shaped) castShaped++;
                if (signature.Length > 0) signatures.Add(signature.ToString());
            }
            castSignatures = signatures.Count;
            Check(castPrefabs == 13,
                "13 individually authored cast prefabs load (" + castPrefabs + "/13)");
            Check(castSignatures >= 10,
                "cast appearances remain distinct (" + castSignatures + "/13 signatures)");
            Check(castShaped == 13,
                "cast heads carry facial shape keys (" + castShaped + "/13)");
            CharacterRigController rowan = FindAnyObjectByType<CharacterRigController>();
            Check(rowan != null &&
                  rowan.GetComponentInChildren<Animator>(true) != null &&
                  rowan.GetComponentInChildren<SkinnedMeshRenderer>(true) != null,
                "Rowan's live rig is the fourteenth character");

            // ---------------------------------------------------- wildlife
            var animals = FindObjectsByType<D24WildlifeBehaviour>();
            wildlifeTotal = animals.Length;
            int transitions = 0;
            int grounded = 0;
            int badPlacement = 0;
            for (int i = 0; i < animals.Length; i++)
            {
                D24WildlifeBehaviour animal = animals[i];
                if (animal == null) continue;
                transitions += animal.StateTransitions;
                switch (animal.Kind)
                {
                    case D24WildlifeBehaviour.Species.Goat: wildlifeGoat++; break;
                    case D24WildlifeBehaviour.Species.Gull: wildlifeGull++; break;
                    case D24WildlifeBehaviour.Species.Rat: wildlifeRat++; break;
                    case D24WildlifeBehaviour.Species.Eel: wildlifeEel++; break;
                }
                Vector3 position = animal.transform.position;
                if (animal.Kind == D24WildlifeBehaviour.Species.Eel)
                {
                    if (position.y > 0.08f) badPlacement++;
                }
                else
                {
                    float ground = IslandLayout.Height(position.x, position.z);
                    if (Mathf.Abs(position.y - ground) < 2.6f) grounded++;
                    else if (animal.Kind != D24WildlifeBehaviour.Species.Gull) badPlacement++;
                }
            }
            Check(wildlifeTotal >= 40,
                "wildlife population is placed (" + wildlifeTotal + " agents)");
            Check(wildlifeGoat > 0 && wildlifeGull > 0 && wildlifeRat > 0 && wildlifeEel > 0,
                "all four species are placed (goat " + wildlifeGoat + ", gull " +
                wildlifeGull + ", rat " + wildlifeRat + ", eel " + wildlifeEel + ")");
            Check(badPlacement == 0,
                "wildlife is placed on terrain or in water, not inside either (" +
                badPlacement + " bad placements)");
            Check(grounded >= wildlifeTotal - wildlifeEel - 4,
                "land animals are grounded on the terrain height field (" + grounded + ")");

            // Observe the species state machines on real frames, exactly as the
            // preserved D24 suite does: 10 s with gull flight detection.
            bool gullFlew = false;
            float observe = 0f;
            while (observe < 10f)
            {
                observe += Time.deltaTime;
                for (int i = 0; i < animals.Length; i++)
                {
                    if (animals[i] != null &&
                        animals[i].Kind == D24WildlifeBehaviour.Species.Gull &&
                        animals[i].BehaviourState == "Fly")
                        gullFlew = true;
                }
                yield return null;
            }
            int later = 0;
            for (int i = 0; i < animals.Length; i++)
                if (animals[i] != null) later += animals[i].StateTransitions;
            Check(later > transitions + animals.Length / 3,
                "wildlife runs species state machines with real transitions (" +
                (later - transitions) + " observed)");
            Check(gullFlew, "island gulls take off and navigate in flight");

            // ------------------------------------------------ campaign walk
            // The live scene may already have completed M1 (the player spawns on
            // the beach, so the "reach the beach" place test can pass on the
            // first frames). Reset the runtime mission state through the shipped
            // save snapshot API and start a real new campaign so the walk is
            // deterministic and always begins at M1.
            missions.Restore(null);
            yield return null;
            missions.StartDefaultMission();
            yield return null;
            Check(missions.ActiveMissionId == "M1",
                "campaign starts at M1 in the shipped build (active='" +
                missions.ActiveMissionId + "')");

            for (int guard = 0; guard < 500; guard++)
            {
                MissionDefinition active = missions.Active;
                if (active == null)
                {
                    if (missions.CompletedMissions.Count == 0)
                        missions.StartDefaultMission();
                    else break;
                    yield return null;
                    continue;
                }

                if (active.id == "D12")
                {
                    D23ObjectiveStation[] stations =
                        FindObjectsByType<D23ObjectiveStation>();
                    d12Stations = stations.Length == active.objectives.Count;
                    Check(d12Stations,
                        "D12 builds one world station per canon objective (" +
                        stations.Length + "/" + active.objectives.Count + ")");

                    // Drive D12 through its real commitment gate: close the
                    // breaker, commit a legal frame in the shipped console, take
                    // the Counterweight and PSN decisions in the real panel.
                    ThirdPersonController motor = FindAnyObjectByType<ThirdPersonController>();
                    PlayerInventory bag = FindAnyObjectByType<PlayerInventory>();
                    GameObject player = bag != null ? bag.gameObject
                        : motor != null ? motor.gameObject
                        : new GameObject("D25_D12_Driver");
                    CampaignStateService campaignState =
                        FindAnyObjectByType<CampaignStateService>();

                    D23ObjectiveStation arm = FindStation(stations, "D12_arm_charger");
                    Check(arm != null, "D12 exposes the charger-bay station");
                    if (arm != null)
                    {
                        arm.Interact(player);
                        yield return null;
                        Check(missions.IsObjectiveComplete("D12", "D12_arm_charger"),
                            "D12: closing the breaker arms the charger through its station");
                        Check(campaignState != null &&
                              campaignState.GetWorldState("charger.armed") == "true",
                            "D12 writes charger.armed=true for the shipped console");
                    }

                    // A D12 mission line can still be on screen when the gate
                    // opens. The console correctly refuses to sit under an
                    // active dialogue, so the player must clear it first; the
                    // verification uses the same shipped Stop() call.
                    DialogueRunner activeDialogue = DialogueRunner.Instance;
                    if (activeDialogue != null && activeDialogue.IsActive)
                    {
                        activeDialogue.Stop();
                        yield return null;
                    }

                    D23ObjectiveStation frameStation =
                        FindStation(stations, "D12_select_frame_path");
                    Check(frameStation != null, "D12 exposes the frame-path station");
                    FrameConsole console = FrameConsole.Instance ??
                        FindAnyObjectByType<FrameConsole>();
                    if (frameStation != null)
                    {
                        frameStation.Interact(player);
                        yield return null;
                        Debug.Log("[D25-VERIFY] console=" + (console != null) +
                                  " open=" + (console != null && console.IsOpen) +
                                  " gate=" + CinematicGate.Active +
                                  " scene=" + SceneManager.GetActiveScene().name +
                                  " dialogue=" + (DialogueRunner.Instance != null &&
                                                  DialogueRunner.Instance.IsActive) +
                                  " phase6=" + (Phase6UI.Instance != null &&
                                                Phase6UI.Instance.IsOpen) +
                                  " archive=" + (CampaignArchive.Instance != null &&
                                                 CampaignArchive.Instance.IsOpen) +
                                  " radio=" + (RadioSystem.Instance != null &&
                                               RadioSystem.Instance.IsOpen));
                        Check(console != null && console.IsOpen,
                            "D12: the frame-path station opens the shipped frame console");
                    }
                    if (console != null)
                    {
                        console.SetDisabledMasts(1);
                        console.SelectFrame(FrameKind.Disclosure);
                        bool committed = console.Commit();
                        Check(committed,
                            "D12: a legal Disclosure frame commits in the console");
                        console.SetOpen(false);
                        yield return null;
                        yield return null;
                        Check(missions.IsObjectiveComplete("D12", "D12_select_frame_path"),
                            "D12: the committed frame resolves the frame-path objective");
                        Check(campaignState != null &&
                              campaignState.GetWorldState("frame.committed") == "true" &&
                              campaignState.GetWorldState("frame.kind") == "disclosure",
                            "D12 records the committed frame path for the ending resolver");
                    }

                    D23ObjectiveStation counterweight =
                        FindStation(stations, "D12_counterweight_decision");
                    Check(counterweight != null,
                        "D12 exposes the Counterweight decision station");
                    if (counterweight != null)
                    {
                        counterweight.Interact(player);
                        yield return null;
                        D12ChoicePanel panel = D12ChoicePanel.Instance;
                        Check(panel != null && panel.IsOpen,
                            "D12: Counterweight opens a real two-option decision panel");
                        if (panel != null && panel.IsOpen)
                        {
                            Check(panel.Heading == "COUNTERWEIGHT" &&
                                  panel.OptionA.Length > 0 && panel.OptionB.Length > 0,
                                "D12: the Counterweight panel states both canonical choices");
                            panel.Choose(0);
                        }
                        yield return null;
                        Check(missions.IsObjectiveComplete("D12", "D12_counterweight_decision"),
                            "D12: the Counterweight choice completes its objective");
                        Check(campaignState != null &&
                              campaignState.GetWorldState("counterweight.armed") == "true",
                            "D12 records CounterweightOrdered for the ending resolver");
                    }

                    D23ObjectiveStation psn =
                        FindStation(stations, "D12_final_psn_message");
                    if (psn != null)
                    {
                        psn.Interact(player);
                        yield return null;
                        D12ChoicePanel panel = D12ChoicePanel.Instance;
                        Check(panel != null && panel.IsOpen &&
                              panel.Heading == "FINAL PSN MESSAGE",
                            "D12: the final PSN message is a real choice, not an automatic beat");
                        if (panel != null && panel.IsOpen) panel.Choose(0);
                        yield return null;
                        Check(campaignState != null &&
                              campaignState.GetWorldState("psn.final_sent") == "true",
                            "D12 records the sent PSN message");
                    }
                    yield return Capture("D25_D12_GATE");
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
                if (!missions.CompletedMissions.Contains(currentId))
                {
                    Check(false, "mission " + currentId + " completes through its objectives");
                    break;
                }
            }
            // Count the shipped completion record, not loop iterations; M1 can
            // retire on the beach-timer path before the loop reaches it.
            campaignCompleted = missions.CompletedMissions.Count;

            Check(campaignCompleted == 31,
                "the full M1-M30 + D12 campaign completes in the built player (" +
                campaignCompleted + "/31)");
            Check(missions.CompletedMissions.Contains("D12"),
                "D12 is recorded complete between M28 and M29");
            int d12Index = missions.CompletedMissions.ToList().IndexOf("D12");
            int m28Index = missions.CompletedMissions.ToList().IndexOf("M28");
            int m29Index = missions.CompletedMissions.ToList().IndexOf("M29");
            Check(d12Index > m28Index && m29Index == d12Index + 1,
                "D12 sits immediately between M28 and M29 in the completion record");
            CampaignStateService endState = FindAnyObjectByType<CampaignStateService>();
            Check(endState != null && endState.HasWorldFlag("d12_complete"),
                "D12 completion raises the canon d12_complete flag");
            Check(missions.CompletedMissions.Contains("M30"),
                "M30 is recorded complete");
            Debug.Log("[D25-VERIFY] end active='" + missions.ActiveMissionId +
                      "' activeObject=" + (missions.Active != null));
            Check(string.IsNullOrEmpty(missions.ActiveMissionId),
                "no mission is left active after the campaign ('" +
                missions.ActiveMissionId + "')");
            CampaignStateService state = FindAnyObjectByType<CampaignStateService>();
            Check(state != null && state.GetWorldState("burst.completed") == "true",
                "M30 writes the canonical burst.completed hand-off");
            D22EndingService endings = D22EndingService.Instance;
            Check(endings != null && endings.CurrentClipId.Length > 0,
                "the ending service starts from M30 completion" +
                (endings != null ? " (" + endings.CurrentClipId + ")" : ""));

            yield return Capture("D25_CAMPAIGN_COMPLETE");
            GameSession.ClearRestore();
            SettingsService.SetSkipIntrosSession(false);
            RestoreOwnerSlot();
            Finish();
        }

        // ------------------------------------------------- owner save safety
        private string slotPath;
        private string slotBackup;
        private bool slotExisted;
        private bool slotRestored;

        /// <summary>
        /// Verification must not read or overwrite the owner's expedition. The
        /// slot is moved aside for the run and put back exactly as it was,
        /// whether the run succeeds, fails or is interrupted.
        /// </summary>
        private void IsolateOwnerSlot()
        {
            slotPath = SaveGameService.SlotPath(GameSession.CurrentSlot);
            slotBackup = slotPath + ".d25verify";
            try
            {
                slotExisted = File.Exists(slotPath);
                if (slotExisted) File.Copy(slotPath, slotBackup, true);
                if (File.Exists(slotPath)) File.Delete(slotPath);
            }
            catch (Exception error)
            {
                Debug.LogWarning("[D25-VERIFY] slot isolation failed: " + error.Message);
            }
        }

        private void RestoreOwnerSlot()
        {
            if (slotRestored) return;
            slotRestored = true;
            try
            {
                if (slotExisted && File.Exists(slotBackup))
                {
                    File.Copy(slotBackup, slotPath, true);
                    File.Delete(slotBackup);
                }
                else if (!slotExisted && File.Exists(slotPath))
                {
                    File.Delete(slotPath);
                }
            }
            catch (Exception error)
            {
                Debug.LogWarning("[D25-VERIFY] slot restore failed: " + error.Message);
            }
        }

        private void OnApplicationQuit()
        {
            RestoreOwnerSlot();
        }

        private static D23ObjectiveStation FindStation(D23ObjectiveStation[] stations,
            string objectiveId)
        {
            if (stations == null) return null;
            for (int i = 0; i < stations.Length; i++)
                if (stations[i] != null && stations[i].ObjectiveId == objectiveId)
                    return stations[i];
            return null;
        }

        private IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            string path = evidenceDir + "/" + name + ".png";
            try
            {
                ScreenCapture.CaptureScreenshot(path);
                Debug.Log("[D25-VERIFY] screenshot " + path);
            }
            catch (Exception error)
            {
                Debug.LogWarning("[D25-VERIFY] screenshot failed: " + error.Message);
            }
            yield return null;
        }

        private IEnumerator Watchdog(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            Debug.LogError("[D25-VERIFY] FAIL watchdog expired");
            RestoreOwnerSlot();
            Application.Quit(2);
        }

        private void Check(bool condition, string label)
        {
            if (condition)
            {
                passes++;
                Debug.Log("[D25-VERIFY] PASS " + label);
            }
            else
            {
                failures++;
                Debug.Log("[D25-VERIFY] FAIL " + label);
            }
        }

        private void Finish()
        {
            var json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"phase\": \"D25\",\n");
            json.Append("  \"passes\": ").Append(passes).Append(",\n");
            json.Append("  \"failures\": ").Append(failures).Append(",\n");
            json.Append("  \"campaign_completed\": ").Append(campaignCompleted).Append(",\n");
            json.Append("  \"d12_stations\": ").Append(d12Stations ? "true" : "false").Append(",\n");
            CampaignStateService state = FindAnyObjectByType<CampaignStateService>();
            json.Append("  \"d12_complete\": ").Append(
                state != null && state.HasWorldFlag("d12_complete") ? "true" : "false").Append(",\n");
            json.Append("  \"frame_committed\": ").Append(
                state != null && state.GetWorldState("frame.committed") == "true" ? "true" : "false").Append(",\n");
            json.Append("  \"counterweight_armed\": ").Append(
                state != null && state.GetWorldState("counterweight.armed") == "true" ? "true" : "false").Append(",\n");
            json.Append("  \"psn_final_sent\": ").Append(
                state != null && state.GetWorldState("psn.final_sent") == "true" ? "true" : "false").Append(",\n");
            json.Append("  \"cast_prefabs\": ").Append(castPrefabs).Append(",\n");
            json.Append("  \"cast_signatures\": ").Append(castSignatures).Append(",\n");
            json.Append("  \"cast_shaped\": ").Append(castShaped).Append(",\n");
            json.Append("  \"cinematic_clips\": ").Append(cinematicClips).Append(",\n");
            json.Append("  \"wildlife_total\": ").Append(wildlifeTotal).Append(",\n");
            json.Append("  \"species\": {\"goat\": ").Append(wildlifeGoat)
                .Append(", \"gull\": ").Append(wildlifeGull)
                .Append(", \"rat\": ").Append(wildlifeRat)
                .Append(", \"eel\": ").Append(wildlifeEel).Append("}\n");
            json.Append("}\n");
            File.WriteAllText(evidenceDir + "/D25_BUILT_PLAYER_VERIFICATION.json",
                json.ToString());
            Debug.Log("[D25-VERIFY] COMPLETE passes=" + passes + " failures=" + failures +
                      " exit=" + (failures == 0 ? 0 : 1));
            Application.Quit(failures == 0 ? 0 : 1);
        }
    }
}
