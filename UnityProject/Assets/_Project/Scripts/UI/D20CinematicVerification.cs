#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using LastSignal.Game;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.Diagnostics
{
    /// <summary>
    /// Development-build verification for the D20 opening cinematic. Launch
    /// the player with <c>-verifyCinematic</c>; it loads the real island through
    /// the real new-game flag, proves the cinematic owns the camera/HUD, captures
    /// the built-player frame, completes it, and proves control and C01 state
    /// were restored. It is not a substitute for a human viewing or final C01.
    /// </summary>
    public sealed class D20CinematicVerification : MonoBehaviour
    {
        private const string DefaultEvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/P01";
        private const string IslandScene = "Island_Phase6";

        private string evidenceDir = DefaultEvidenceDir;
        private int failures;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-verifyCinematic") < 0) return;
            var host = new GameObject("CINEMATIC_VERIFY_D20");
            DontDestroyOnLoad(host);
            host.AddComponent<D20CinematicVerification>();
        }

        private IEnumerator Start()
        {
            Application.runInBackground = true;
            ApplyEvidenceDirOverride();
            ApplyRequestedResolution();
            Directory.CreateDirectory(evidenceDir);
            Debug.Log("[CINEMATIC-VERIFY] start");

            SettingsService.SetSkipIntrosSession(true);
            GameSession.PendingOpeningCinematic = true;
            GameSession.ClearRestore();
            GameSession.CurrentSlot = 11;
            SceneManager.LoadScene(IslandScene, LoadSceneMode.Single);

            D20OpeningCinematic cinematic = null;
            for (float wait = 0f; wait < 15f; wait += Time.unscaledDeltaTime)
            {
                cinematic = FindAnyObjectByType<D20OpeningCinematic>();
                if (cinematic != null && cinematic.IsPlaying) break;
                yield return null;
            }

            Check(cinematic != null, "opening cinematic installed");
            Check(cinematic != null && cinematic.IsPlaying, "opening cinematic is playing");
            var motor = FindAnyObjectByType<ThirdPersonController>();
            var ui = FindAnyObjectByType<Phase6UI>();
            Check(motor != null && !motor.ControlEnabled,
                "player input is locked during the opening cinematic");
            Check(ui != null && ui.CinematicMode,
                "gameplay HUD is hidden during the opening cinematic");

            Check(cinematic != null && cinematic.ShotCount == 10,
                "opening cinematic carries the ten-shot C01 prelude and environment cut");
            Check(Mathf.Approximately(D20OpeningCinematic.Duration, 130f),
                "opening cinematic runs the approved 2:10 duration");

            // Capture the real built-player frames at each story beat. Seek
            // uses the production Sample path, so these are the frames the
            // cinematic shows, not a separate debug composition.
            yield return CaptureAt(cinematic, 3f, "D20_OPENING_CINEMATIC");
            yield return CaptureAt(cinematic, 25f, "D20_OPENING_WRECK_COAST");
            yield return CaptureAt(cinematic, 43f, "D20_OPENING_WRECK");
            yield return CaptureAt(cinematic, 76f, "D20_OPENING_TRAIL");
            yield return CaptureAt(cinematic, 92f, "D20_OPENING_HIGH_GROUND");
            yield return CaptureAt(cinematic, 111f, "D20_OPENING_TOWER_APPROACH");
            yield return CaptureAt(cinematic, 117.6f, "D20_OPENING_TOWER_LIGHT");
            yield return CaptureAt(cinematic, 126f, "D20_OPENING_BEACON");
            Check(cinematic != null && !string.IsNullOrEmpty(cinematic.CurrentSubtitle),
                "cinematic subtitle is present on the captured frame");

            if (cinematic != null) cinematic.CompleteForTest();
            for (int i = 0; i < 1200 && cinematic != null; i++)
            {
                yield return null;
                cinematic = FindAnyObjectByType<D20OpeningCinematic>();
            }
            yield return null;
            yield return null;

            Check(cinematic == null, "cinematic cleaned itself up");
            Check(motor != null && motor.ControlEnabled,
                "control returned to the player after the cinematic");
            Check(ui != null && !ui.CinematicMode, "gameplay HUD restored");
            var campaign = FindAnyObjectByType<CampaignStateService>();
            Check(campaign != null &&
                  campaign.HasSeenCinematic(D20OpeningCinematic.CinematicId),
                "C01 marked as seen");
            Check(!GameSession.PendingOpeningCinematic,
                "opening request consumed exactly once");
            yield return Capture("D20_OPENING_AFTERMATH");

            // D21: prove the reusable cinematic pipeline and the visual grade in
            // the same built player, not only in the editor.
            var quality = FindAnyObjectByType<LastSignal.World.D21VisualQuality>();
            Check(quality != null && quality.HasCoreEffects(),
                "D21 post-processing profile is installed in the built player");

            var clip = D21CinematicLibrary.C02;
            Check(clip != null && clip.ShotCount == 4 &&
                  Mathf.Approximately(clip.duration, 45f),
                "C02 clip data is four shots over 0:45");
            var island = D21CinematicPlayer.Play(clip);
            for (int i = 0; i < 600 && (island == null || !island.IsPlaying); i++)
            {
                yield return null;
                if (island == null) island = FindAnyObjectByType<D21CinematicPlayer>();
            }
            Check(island != null && island.IsPlaying, "C02 cinematic is playing");
            Check(motor != null && !motor.ControlEnabled,
                "player input is locked during C02");
            yield return CaptureAt(island, 4f, "D21_C02_ISLAND");
            yield return CaptureAt(island, 18f, "D21_C02_GREENROOF");
            yield return CaptureAt(island, 30f, "D21_C02_VESSA");
            yield return CaptureAt(island, 40f, "D21_C02_CORMORANT");
            Check(island != null && !string.IsNullOrEmpty(island.CurrentSubtitle),
                "C02 subtitle is present on the captured frame");
            if (island != null) island.CompleteForTest();
            for (int i = 0; i < 900 && island != null; i++)
            {
                yield return null;
                island = FindAnyObjectByType<D21CinematicPlayer>();
            }
            yield return null;
            Check(island == null, "C02 cleaned itself up");
            Check(motor != null && motor.ControlEnabled, "control returned after C02");
            Check(campaign != null && campaign.HasSeenCinematic(D21CinematicLibrary.C02Id),
                "C02 marked as seen");
            yield return Capture("D21_C02_AFTERMATH");

            SettingsService.SetSkipIntrosSession(false);
            Debug.Log("[CINEMATIC-VERIFY] COMPLETE failures=" + failures +
                      " exit=" + (failures == 0 ? 0 : 1));
            Application.Quit(failures == 0 ? 0 : 1);
        }

        private void Check(bool condition, string label)
        {
            if (condition)
            {
                Debug.Log("[CINEMATIC-VERIFY] PASS " + label);
                return;
            }
            failures++;
            Debug.LogError("[CINEMATIC-VERIFY] FAIL " + label);
        }

        private static void ApplyRequestedResolution()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++)
            {
                if (args[i] != "-cinematicRes") continue;
                string[] parts = args[i + 1].Split('x', 'X');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int width) &&
                    int.TryParse(parts[1], out int height) &&
                    width >= 320 && height >= 240)
                {
                    Screen.SetResolution(width, height, false);
                }
                return;
            }
        }

        private void ApplyEvidenceDirOverride()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++)
            {
                if (args[i] != "-evidenceDir") continue;
                evidenceDir = args[i + 1];
                return;
            }
        }

        private IEnumerator CaptureAt(D20OpeningCinematic cinematic, float seconds,
            string label)
        {
            if (cinematic == null) yield break;
            cinematic.SeekForTest(seconds);
            yield return null;
            yield return null;
            yield return Capture(label);
        }

        private IEnumerator CaptureAt(D21CinematicPlayer cinematic, float seconds,
            string label)
        {
            if (cinematic == null) yield break;
            cinematic.SeekForTest(seconds);
            yield return null;
            yield return null;
            yield return Capture(label);
        }

        private IEnumerator Capture(string label)
        {
            string path = Path.Combine(evidenceDir, label + ".png");
            if (File.Exists(path)) File.Delete(path);
            ScreenCapture.CaptureScreenshot(path);
            for (int i = 0; i < 30 && !File.Exists(path); i++) yield return null;
            Check(File.Exists(path), "screenshot " + label);
        }
    }
}
#endif
