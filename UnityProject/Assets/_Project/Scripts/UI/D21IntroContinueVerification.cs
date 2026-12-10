#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using LastSignal.Game;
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
    /// Development-build verification for the D21 New Game opening and the
    /// Continue transition. Launch the player with <c>-verifyIntroContinue</c>.
    /// It drives the real menu, the real C01 restore path and the real Phase 6
    /// save controller, captures built-player frames, corrupts and restores a
    /// test slot, and exits with a process code. It does not substitute for a
    /// human viewing or for the still-missing C01-A character performance.
    /// </summary>
    public sealed class D21IntroContinueVerification : MonoBehaviour
    {
        private const string DefaultEvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/D21";
        private const string MenuScene = "MainMenu";
        private const string IslandScene = "Island_Phase6";
        private const int TestSlot = 3;

        private string evidenceDir = DefaultEvidenceDir;
        private int failures;
        private readonly string[] backups = new string[SaveGameService.SlotCount + 1];
        private bool hadSeenFlag;
        private int seenFlag;
        private bool originalSkipIntros;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-verifyIntroContinue") < 0)
                return;
            var host = new GameObject("INTRO_CONTINUE_VERIFY_D21");
            DontDestroyOnLoad(host);
            host.AddComponent<D21IntroContinueVerification>();
        }

        private IEnumerator Start()
        {
            Application.runInBackground = true;
            ApplyEvidenceDirOverride();
            ApplyRequestedResolution();
            Directory.CreateDirectory(evidenceDir);
            Debug.Log("[INTRO-CONTINUE-VERIFY] start");

            BackupSlots();
            originalSkipIntros = SettingsService.SkipIntros;
            SettingsService.SetSkipIntrosSession(false);
            hadSeenFlag = PlayerPrefs.HasKey("last_signal_c01_seen_v1");
            seenFlag = PlayerPrefs.GetInt("last_signal_c01_seen_v1", 0);
            D20OpeningCinematic.ClearSeenFlagForTest();
            DeleteSlots();

            yield return WaitForScene(MenuScene, 25f);
            var menu = FindAnyObjectByType<MainMenuController>();
            Check(menu != null, "menu controller present");

            // ---------------------------------------------------------- NEW GAME
            if (menu != null)
            {
                menu.StartNewGameInSlot(TestSlot);
                IntroSequence intro = null;
                for (float wait = 0f; wait < 8f; wait += Time.unscaledDeltaTime)
                {
                    intro = FindAnyObjectByType<IntroSequence>();
                    if (intro != null && intro.IsPlaying) break;
                    yield return null;
                }
                Check(intro != null && intro.IsPlaying,
                    "New Game starts the canon context sequence before the island");
                Check(IntroSequence.CardCount == 4,
                    "context sequence carries the four approved M1 cards");
                yield return Capture("D21_NEWGAME_CONTEXT");

                if (intro != null) intro.Skip();
                yield return WaitForScene(IslandScene, 30f);

                D20OpeningCinematic opening = null;
                for (float wait = 0f; wait < 15f; wait += Time.unscaledDeltaTime)
                {
                    opening = FindAnyObjectByType<D20OpeningCinematic>();
                    if (opening != null && opening.IsPlaying) break;
                    yield return null;
                }
                Check(opening != null && opening.IsPlaying,
                    "C01 plays after the context sequence");
                Check(opening != null && opening.ShotCount == 10,
                    "C01 carries the approved storm/wreck prelude and environment cut");
                Check(opening != null && !opening.CanSkip,
                    "the first C01 viewing is not skippable");

                var motor = FindAnyObjectByType<ThirdPersonController>();
                var ui = FindAnyObjectByType<Phase6UI>();
                Check(motor != null && !motor.ControlEnabled,
                    "player control is locked during C01");
                Check(ui != null && ui.CinematicMode, "HUD is hidden during C01");
                Check(opening != null && !string.IsNullOrEmpty(opening.CurrentSubtitle),
                    "C01 subtitle surface exists");

                if (opening != null)
                {
                    opening.SeekForTest(3f);
                    Check(opening.CurrentSubtitle.Contains("Rowan. Rowan, look at me"),
                        "C01 opens with Maren's approved M1 line");
                    yield return Capture("D21_C01_MAREN");
                    opening.SeekForTest(10f);
                    Check(opening.CurrentSubtitle.Contains("The beacon's dead"),
                        "C01 carries Rowan's approved M1 line");
                    yield return Capture("D21_C01_ROWAN");
                    opening.SeekForTest(117.6f);
                    yield return Capture("D21_C01_TOWER");
                    opening.CompleteForTest();
                }

                for (int i = 0; i < 1500; i++)
                {
                    yield return null;
                    if (FindAnyObjectByType<D20OpeningCinematic>() == null) break;
                }
                yield return new WaitForSecondsRealtime(0.4f);

                Check(FindAnyObjectByType<D20OpeningCinematic>() == null,
                    "C01 cleaned itself up");
                Check(motor != null && motor.ControlEnabled,
                    "control returned after C01");
                Check(ui != null && !ui.CinematicMode, "HUD returned after C01");
                var campaign = FindAnyObjectByType<CampaignStateService>();
                Check(campaign != null &&
                      campaign.HasSeenCinematic(D20OpeningCinematic.CinematicId),
                    "C01 marked as seen in campaign state");
                Check(!GameSession.PendingOpeningCinematic,
                    "opening request consumed exactly once");
                var missions = FindAnyObjectByType<MissionService>();
                Check(missions != null && missions.ActiveMissionId == "M1",
                    "first playable mission M1 is active after the opening");
                Check(SaveGameService.Exists(TestSlot),
                    "the first save is written only after C01 hands over control");
                Check(PlayerPrefs.GetInt("last_signal_c01_seen_v1", 0) == 1,
                    "first-view flag persists for later sessions");
                yield return Capture("D21_NEWGAME_PLAY");

                // Save a distinctive pose after the body has settled on the
                // ground, so the record represents a real in-game save rather
                // than an artificial airborne point.
                Vector3 saved = new Vector3(12f, IslandLayout.Height(12f, -64f) + 1.2f, -64f);
                motor.Teleport(saved, Quaternion.Euler(0f, 137f, 0f));
                yield return new WaitForSecondsRealtime(1f);
                saved = motor.transform.position;
                var bag = FindAnyObjectByType<PlayerInventory>();
                int bandages = bag != null ? bag.Count("bandage") : -1;
                var saveController = FindAnyObjectByType<Phase6SaveController>();
                Check(saveController != null, "save controller present");
                if (saveController != null) saveController.Save();
                Check(SaveGameService.TryRead(TestSlot, out SaveData written) &&
                      Vector3.Distance(written.position, saved) < 0.01f,
                    "distinctive Continue pose written to disk");

                // -------------------------------------------------------- CONTINUE
                SceneManager.LoadScene(MenuScene, LoadSceneMode.Single);
                yield return WaitForScene(MenuScene, 25f);
                yield return new WaitForSecondsRealtime(0.5f);
                menu = FindAnyObjectByType<MainMenuController>();
                Check(menu != null && menu.IsButtonEnabled("CONTINUE"),
                    "CONTINUE enabled for the readable record");
                if (menu != null) menu.ContinueGame();
                yield return WaitForScene(IslandScene, 30f);

                D21CinematicPlayer transition = null;
                for (float wait = 0f; wait < 10f; wait += Time.unscaledDeltaTime)
                {
                    transition = D21CinematicPlayer.Instance;
                    if (transition != null && transition.IsPlaying) break;
                    yield return null;
                }
                Check(transition != null && transition.IsPlaying,
                    "Continue raises the island-to-record transition");
                Check(transition != null && transition.ClipId == D21ContinueTransition.TransitionId,
                    "Continue uses the system transition clip");
                Check(transition != null && !transition.CurrentSubtitle.Contains("C0"),
                    "Continue transition is not presented as a story cinematic");
                motor = FindAnyObjectByType<ThirdPersonController>();
                ui = FindAnyObjectByType<Phase6UI>();
                Check(motor != null && !motor.ControlEnabled,
                    "player control is locked during the Continue transition");
                Check(ui != null && ui.CinematicMode,
                    "HUD is hidden during the Continue transition");
                Check(FindAnyObjectByType<D20OpeningCinematic>() == null,
                    "Continue never replays C01");

                if (transition != null)
                {
                    transition.SeekForTest(1.8f);
                    yield return Capture("D21_CONTINUE_OVERVIEW");
                    transition.SeekForTest(6f);
                    yield return Capture("D21_CONTINUE_ARRIVAL");
                    transition.CompleteForTest();
                }
                for (int i = 0; i < 1200; i++)
                {
                    yield return null;
                    if (D21CinematicPlayer.Instance == null) break;
                }
                yield return new WaitForSecondsRealtime(0.4f);

                Check(motor != null && motor.ControlEnabled,
                    "control returned after the Continue transition");
                Check(ui != null && !ui.CinematicMode, "HUD returned after Continue");
                Check(motor != null && Vector3.Distance(motor.transform.position, saved) < 0.05f,
                    "Continue restored the exact saved position (saved=" + saved +
                    " actual=" + (motor != null ? motor.transform.position.ToString() : "none") + ")");
                Check(motor != null &&
                      Mathf.Abs(Mathf.DeltaAngle(motor.transform.eulerAngles.y, 137f)) < 1f,
                    "Continue restored the exact saved facing");
                bag = FindAnyObjectByType<PlayerInventory>();
                Check(bag != null && bag.Count("bandage") == bandages,
                    "Continue restored the pack contents");
                missions = FindAnyObjectByType<MissionService>();
                Check(missions != null && missions.ActiveMissionId == "M1",
                    "Continue restored the active mission");
                Check(!GameSession.PendingContinueTransition,
                    "Continue request consumed exactly once");
                yield return Capture("D21_CONTINUE_RESTORED");

                // -------------------------------------------------- SAVE FAILURE
                string path = SaveGameService.SlotPath(TestSlot);
                // Two writes at the restored pose make both the primary and the
                // previous-good backup represent this save. Without this, an
                // autosave during the Continue transition can leave a stale
                // backup from a different pose and the recovery check compares
                // against the wrong frame.
                var recoveryWriter = FindAnyObjectByType<Phase6SaveController>();
                if (recoveryWriter != null)
                {
                    recoveryWriter.Save();
                    recoveryWriter.Save();
                }
                Vector3 recoveryExpected = motor != null ? motor.transform.position : saved;
                File.WriteAllText(path, "{not a signal log");
                Check(SaveGameService.TryRead(TestSlot, out SaveData recovered),
                    "an unreadable primary record recovers from the previous-good backup");
                Check(recovered != null &&
                      Vector3.Distance(recovered.position, recoveryExpected) < 0.05f,
                    "backup recovery keeps the saved position");

                File.WriteAllText(path + ".bak", "{also not a signal log");
                Check(!SaveGameService.Exists(TestSlot),
                    "a slot with no readable copy is not offered");
                Check(SaveGameService.IsCorrupt(TestSlot),
                    "the unreadable slot is distinguished from an empty slot");

                SceneManager.LoadScene(MenuScene, LoadSceneMode.Single);
                yield return WaitForScene(MenuScene, 25f);
                yield return new WaitForSecondsRealtime(0.4f);
                menu = FindAnyObjectByType<MainMenuController>();
                Check(menu != null && !menu.IsButtonEnabled("CONTINUE"),
                    "CONTINUE is disabled for an unreadable record");
                bool rejected = menu == null || !menu.LoadSlot(TestSlot);
                Check(rejected, "LoadSlot rejects an unreadable record");
                Check(menu != null && menu.StatusText.Contains("UNREADABLE"),
                    "the menu explains that the record is unreadable");
                Check(SceneManager.GetActiveScene().name == MenuScene,
                    "an unreadable record never loads the island as a new game");
                yield return Capture("D21_SAVE_REJECTED");
            }

            Finish();
        }

        private IEnumerator WaitForScene(string name, float timeout)
        {
            float deadline = Time.realtimeSinceStartup + timeout;
            while (SceneManager.GetActiveScene().name != name &&
                   Time.realtimeSinceStartup < deadline)
                yield return null;
            yield return null;
        }

        private IEnumerator Capture(string label)
        {
            Directory.CreateDirectory(evidenceDir);
            string path = Path.Combine(evidenceDir, label + ".png");
            yield return null;
            yield return null;
            ScreenCapture.CaptureScreenshot(path);
            yield return new WaitForEndOfFrame();
            yield return new WaitForSecondsRealtime(0.35f);
            Check(File.Exists(path), "screenshot " + label);
        }

        private void Check(bool condition, string message)
        {
            if (condition)
            {
                Debug.Log("[INTRO-CONTINUE-VERIFY] PASS " + message);
                return;
            }
            failures++;
            Debug.LogError("[INTRO-CONTINUE-VERIFY] FAIL " + message);
        }

        private void Finish()
        {
            RestoreSlots();
            if (hadSeenFlag)
                PlayerPrefs.SetInt("last_signal_c01_seen_v1", seenFlag);
            else
                PlayerPrefs.DeleteKey("last_signal_c01_seen_v1");
            SettingsService.SetSkipIntrosSession(originalSkipIntros);
            PlayerPrefs.Save();
            Debug.Log("[INTRO-CONTINUE-VERIFY] COMPLETE failures=" + failures +
                      " exit=" + (failures == 0 ? 0 : 1));
            Application.Quit(failures == 0 ? 0 : 1);
        }

        private void BackupSlots()
        {
            for (int slot = 1; slot <= SaveGameService.SlotCount; slot++)
            {
                string path = SaveGameService.SlotPath(slot);
                string backup = path + ".verifybak";
                backups[slot] = File.Exists(path) || File.Exists(path + ".bak") ? backup : null;
                if (backups[slot] == null) continue;
                if (File.Exists(path)) File.Copy(path, backup, true);
                if (File.Exists(path + ".bak")) File.Copy(path + ".bak", backup + ".bak", true);
            }
        }

        private void RestoreSlots()
        {
            for (int slot = 1; slot <= SaveGameService.SlotCount; slot++)
            {
                string path = SaveGameService.SlotPath(slot);
                string backup = backups[slot];
                try
                {
                    if (File.Exists(path)) File.Delete(path);
                    if (File.Exists(path + ".bak")) File.Delete(path + ".bak");
                    if (backup != null)
                    {
                        if (File.Exists(backup)) File.Copy(backup, path, true);
                        if (File.Exists(backup + ".bak")) File.Copy(backup + ".bak", path + ".bak", true);
                    }
                    if (File.Exists(backup)) File.Delete(backup);
                    if (File.Exists(backup + ".bak")) File.Delete(backup + ".bak");
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[INTRO-CONTINUE-VERIFY] restore slot " + slot +
                                     " failed: " + exception.Message);
                }
            }
        }

        private void DeleteSlots()
        {
            for (int slot = 1; slot <= SaveGameService.SlotCount; slot++)
                SaveGameService.Delete(slot);
        }

        private void ApplyEvidenceDirOverride()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] != "-evidenceDir") continue;
                if (!string.IsNullOrWhiteSpace(args[i + 1]))
                    evidenceDir = args[i + 1];
                return;
            }
        }

        private static void ApplyRequestedResolution()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] != "-verifyRes") continue;
                string[] parts = args[i + 1].Split('x', 'X');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int width) &&
                    int.TryParse(parts[1], out int height))
                    Screen.SetResolution(width, height, false);
                return;
            }
        }
    }
}
#endif
