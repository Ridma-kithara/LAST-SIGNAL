using System;
using System.Collections;
using System.IO;
using LastSignal.Menu;
using UnityEngine;

namespace LastSignal.Diagnostics
{
    /// <summary>
    /// Development-build verification for the B1a startup sequence. Launch the
    /// player with <c>-verifyStartup</c> to watch the real boot path, assert that
    /// both idents resolve their art and play in order, that the main menu
    /// becomes visible afterwards, and to capture the actual player frames.
    /// Complements <see cref="PlayerSmokeTest"/>, which deliberately skips intros.
    /// </summary>
    public sealed class StartupVerification : MonoBehaviour
    {
        private const string DefaultEvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/D24";

        private int failures;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ForceIntrosForVerification()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-verifyStartup") < 0)
                return;
            SettingsService.Load();
            SettingsService.SetSkipIntrosSession(false);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-verifyStartup") < 0) return;
            var host = new GameObject("STARTUP_VERIFY_StartupVerification");
            DontDestroyOnLoad(host);
            host.AddComponent<StartupVerification>();
        }

        private IEnumerator Start()
        {
            Application.runInBackground = true;
            yield return null;

            Debug.Log("[STARTUP-VERIFY] start");

            var sequence = FindAnyObjectByType<StartupSequence>();
            Check(sequence != null, "StartupSequence present in boot scene");
            if (sequence == null)
            {
                Finish();
                yield break;
            }

            Check(sequence.IsPlaying, "startup sequence is playing (SkipIntros off)");
            Check(SettingsService.SkipIntros == false, "SkipIntros preference is off for this run");
            Check(StartupSequence.StageCount == 3,
                "startup sequence exposes RK, NEXUS and LAST SIGNAL stages");

            // First ident: wait through fade-in into the hold.
            yield return new WaitForSecondsRealtime(1.6f);
            Check(sequence.IdentIndex == 0, "first ident is RK VANTAGE GAMES");
            Check(sequence.MarkAvailable, "RK VANTAGE ident resolved");
            yield return Capture("D24_BUILT_STARTUP_RK");

            // Second ident.
            float waited = 0f;
            while (sequence.IdentIndex != 1 && waited < 12f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            Check(sequence.IdentIndex == 1, "second ident is NEXUS FORGE");
            yield return new WaitForSecondsRealtime(1.6f);
            Check(sequence.MarkAvailable, "NEXUS FORGE ident resolved");
            yield return Capture("D24_BUILT_STARTUP_NEXUS");

            // Third ident: the owner-supplied LAST SIGNAL game-name animation.
            waited = 0f;
            while (sequence.IdentIndex != 2 && waited < 12f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            Check(sequence.IdentIndex == 2, "third ident is the LAST SIGNAL game name");
            yield return new WaitForSecondsRealtime(1.2f);
            Check(sequence.MarkAvailable, "LAST SIGNAL game-name animation resolved");
            yield return Capture("D24_BUILT_STARTUP_LAST_SIGNAL");

            // Hand-off to the menu.
            waited = 0f;
            while (sequence.IsPlaying && waited < 16f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            Check(!sequence.IsPlaying, "startup sequence completed");
            yield return new WaitForSecondsRealtime(1.2f);

            var menu = FindAnyObjectByType<MainMenuController>();
            Check(menu != null, "main menu controller present after idents");
            Check(menu != null && menu.CanvasGroup != null && menu.CanvasGroup.alpha > 0.95f,
                "main menu canvas visible after idents");
            Check(menu != null && menu.Cinematic != null && menu.Cinematic.IsAnimated,
                "animated cinematic main menu is running");
            yield return Capture("D24_BUILT_STARTUP_MENU");

            Finish();
        }

        private IEnumerator Capture(string fileName)
        {
            Directory.CreateDirectory(DefaultEvidenceDir);
            string path = Path.Combine(DefaultEvidenceDir, fileName + ".png");
            ScreenCapture.CaptureScreenshot(path);
            yield return new WaitForSecondsRealtime(0.5f);
            Debug.Log("[STARTUP-VERIFY] captured " + path);
        }

        private void Check(bool condition, string label)
        {
            if (condition)
            {
                Debug.Log("[STARTUP-VERIFY] PASS " + label);
            }
            else
            {
                failures++;
                Debug.Log("[STARTUP-VERIFY] FAIL " + label);
            }
        }

        private void Finish()
        {
            int code = failures == 0 ? 0 : 1;
            Debug.Log("[STARTUP-VERIFY] COMPLETE failures=" + failures + " exit=" + code);
            Application.Quit(code);
        }
    }
}

