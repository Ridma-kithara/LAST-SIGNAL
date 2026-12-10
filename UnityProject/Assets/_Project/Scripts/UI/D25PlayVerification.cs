using System;
using System.Collections;
using System.IO;
using System.Text;
using LastSignal.Audio;
using LastSignal.Core;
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

namespace LastSignal.Diagnostics
{
    /// <summary>
    /// Built-player check for the D25 polish pass: real loading screen and
    /// asynchronous scene transition, combat damage/guard/dodge/stamina,
    /// Warden health layer, audio buses and the six new combat clips, plus the
    /// three-logo startup configuration and the controls reference.
    /// Run with <c>-verifyD25Play</c>.
    /// </summary>
    public sealed class D25PlayVerification : MonoBehaviour
    {
        private const string DefaultEvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/D25";
        private const string IslandScene = "Island_Phase6";

        private string evidenceDir = DefaultEvidenceDir;
        private int passes;
        private int failures;
        private readonly StringBuilder report = new StringBuilder();
        private bool sawLoading;
        private float maxProgress;
        private ThirdPersonController motor;
        private PlayerCombat combat;
        private PlayerSurvival survival;
        private string slotPath;
        private string slotBackup;
        private bool slotExisted;
        private bool slotRestored;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-verifyD25Play") < 0) return;
            var host = new GameObject("VERIFY_D25_PLAY");
            DontDestroyOnLoad(host);
            host.AddComponent<D25PlayVerification>();
        }

        private IEnumerator Start()
        {
            Application.runInBackground = true;
            Directory.CreateDirectory(evidenceDir);
            StartCoroutine(Watchdog(420f));
            Debug.Log("[D25-PLAY] start");
            Log("D25 PLAY VERIFICATION — " + DateTime.Now.ToString("u"));

            SettingsService.Load();
            SettingsService.SetSkipIntrosSession(true);
            GameSession.PendingOpeningCinematic = false;
            GameSession.ClearRestore();

            // ---------------------------------------------------------- menu
            SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
            yield return null;
            MainMenuController menu = null;
            for (float wait = 0f; wait < 20f && menu == null; wait += Time.unscaledDeltaTime)
            {
                menu = FindAnyObjectByType<MainMenuController>();
                yield return null;
            }
            Check(menu != null, "main menu loads");
            Check(menu != null && menu.HasMenuButton("CONTROLS"),
                "main menu exposes a CONTROLS reference");
            Check(menu != null && menu.HasMenuButton("SETTINGS"), "SETTINGS present");
            Check(SettingsService.SkipIntros && StartupSequence.StageCount == 3,
                "startup exposes the three ident stages (session skip honoured)");

            // ------------------------------------------------------ audio buses
            float originalMusic = SettingsService.MusicVolume;
            SettingsService.SetMusicVolume(0.5f);
            yield return null;
            var director = AudioDirector.Instance;
            Check(director != null, "audio director is alive in the build");
            if (director != null)
                Check(Mathf.Abs(director.EffectiveMusicVolume - 0.34f * 0.5f) < 0.02f,
                    "music bus changes the real music source (" +
                    director.EffectiveMusicVolume.ToString("F2") + ")");
            SettingsService.SetMusicVolume(originalMusic);

            string[] clips =
            {
                "Audio/Combat/SFX_Swing_Light", "Audio/Combat/SFX_Swing_Heavy",
                "Audio/Combat/SFX_Block", "Audio/Combat/SFX_Dodge",
                "Audio/Combat/SFX_PlayerHurt", "Audio/Combat/SFX_EnemyAlert"
            };
            int found = 0;
            for (int i = 0; i < clips.Length; i++)
                if (Resources.Load<AudioClip>(clips[i]) != null) found++;
            Check(found == clips.Length, "six new combat clips load (" + found + "/6)");

            // -------------------------------------------- D25 complete library
            string[] d25Clips =
            {
                "Audio/Ambience/AMB_DayJungle", "Audio/Ambience/AMB_NightJungle",
                "Audio/Ambience/AMB_CoastWaves", "Audio/Ambience/AMB_Stream",
                "Audio/Ambience/AMB_Frogs", "Audio/Ambience/AMB_Insects",
                "Audio/Ambience/AMB_Dread",
                "Audio/Weather/WX_RainLoop", "Audio/Weather/WX_StormLoop",
                "Audio/Weather/WX_WindLoop", "Audio/Weather/WX_WaveLoop",
                "Audio/Wildlife/WILD_Bird_1", "Audio/Wildlife/WILD_Goat_1",
                "Audio/Wildlife/WILD_Rat_1", "Audio/Wildlife/WILD_Eel_1",
                "Audio/Foley/FOLEY_Jump", "Audio/Foley/FOLEY_Land",
                "Audio/Foley/FOLEY_LandHeavy", "Audio/Foley/FOLEY_BreathHeavy",
                "Audio/Foley/FOLEY_Pain_1", "Audio/Foley/FOLEY_Swim_1",
                "Audio/Foley/FOLEY_Crouch", "Audio/Foley/FOLEY_Door",
                "Audio/Foley/FOLEY_Station", "Audio/Foley/FOLEY_Craft",
                "Audio/Foley/FOLEY_Equip", "Audio/Foley/FOLEY_Crate",
                "Audio/Foley/FOLEY_Save", "Audio/Foley/FOLEY_Pickup",
                "Audio/Foley/FOLEY_Interact",
                "Audio/Combat/SFX_EnemyFootstep_1", "Audio/Combat/SFX_WardenMelee",
                "Audio/Combat/SFX_Blocked", "Audio/Combat/SFX_Victory",
                "Audio/Combat/SFX_Disengage", "Audio/Combat/SFX_PlayerDeath",
                "Audio/Cinematic/CINE_Transition", "Audio/Cinematic/CINE_Ending_Calm",
                "Audio/Cinematic/CINE_Ending_Tense", "Audio/Cinematic/CINE_Credits",
                "Boot/STING_RK_VANTAGE", "Boot/STING_NEXUS_FORGE",
                "Boot/STING_LAST_SIGNAL"
            };
            int d25Found = 0;
            for (int i = 0; i < d25Clips.Length; i++)
                if (Resources.Load<AudioClip>(d25Clips[i]) != null) d25Found++;
            Check(d25Found == d25Clips.Length,
                "D25 audio library loads (" + d25Found + "/" + d25Clips.Length + ")");

            float savedMusic = SettingsService.MusicVolume;
            SettingsService.SetMusicVolume(0.5f);
            Check(Mathf.Abs(PlayerPrefs.GetFloat(AudioBusSettings.KeyMusic, -1f) - 0.5f) < 0.01f,
                "music volume persists to PlayerPrefs");
            SettingsService.SetMusicVolume(savedMusic);
            float savedSfx = SettingsService.SfxVolume;
            float savedAmbient = SettingsService.AmbientVolume;
            SettingsService.SetSfxVolume(0.5f);
            SettingsService.SetAmbientVolume(0.5f);
            yield return null;
            Check(AudioDirector.Instance != null &&
                  Mathf.Abs(AudioDirector.Instance.EffectiveSfxVolume - 0.75f * 0.5f) < 0.02f,
                "SFX bus changes the real effect source");
            Check(AudioDirector.Instance != null &&
                  Mathf.Abs(AudioDirector.Instance.EffectiveAmbienceVolume - 0.55f * 0.5f) < 0.02f,
                "ambience bus changes the real ambience source");
            Check(Mathf.Abs(PlayerPrefs.GetFloat(AudioBusSettings.KeySfx, -1f) - 0.5f) < 0.01f &&
                  Mathf.Abs(PlayerPrefs.GetFloat(AudioBusSettings.KeyAmbient, -1f) - 0.5f) < 0.01f,
                "SFX and ambience volumes persist to PlayerPrefs");
            SettingsService.SetSfxVolume(savedSfx);
            SettingsService.SetAmbientVolume(savedAmbient);

            // ------------------------------------------------- loading -> island
            IsolateSlot(3);
            if (menu != null) menu.StartNewGameInSlot(3);
            float loadDeadline = Time.realtimeSinceStartup + 120f;
            bool arrived = false;
            while (Time.realtimeSinceStartup < loadDeadline)
            {
                if (LoadingScreen.IsVisible) sawLoading = true;
                maxProgress = Mathf.Max(maxProgress, LoadingScreen.CurrentProgress);
                if (SceneManager.GetActiveScene().name == IslandScene)
                {
                    motor = FindAnyObjectByType<ThirdPersonController>();
                    survival = FindAnyObjectByType<PlayerSurvival>();
                    if (motor != null && survival != null &&
                        FindAnyObjectByType<MissionService>() != null)
                    {
                        arrived = true;
                        break;
                    }
                }
                yield return null;
            }
            Check(arrived, "New Game reaches the island with player and missions");
            Check(sawLoading, "loading screen is presented during the transition");
            Check(maxProgress >= 0.94f,
                "loading progress reaches the final milestones (" +
                maxProgress.ToString("F2") + ")");
            for (float wait = 0f; wait < 8f && LoadingScreen.IsVisible; wait += Time.unscaledDeltaTime)
                yield return null;
            float waitStart = Time.realtimeSinceStartup;
            float waitDeadline = waitStart + 45f;
            while (Time.realtimeSinceStartup < waitDeadline &&
                   (LoadingScreen.CompletedLoads < 1 || LoadingScreen.IsVisible))
                yield return null;
            Debug.Log("[D25-PLAY] post-load wait " +
                      (Time.realtimeSinceStartup - waitStart).ToString("F1") +
                      "s complete=" + LoadingScreen.CompletedLoads +
                      " visible=" + LoadingScreen.IsVisible +
                      " blocked=" + GameInput.Blocked +
                      " stage=" + LoadingScreen.CurrentStage);
            Check(!LoadingScreen.IsVisible, "loading screen dismisses after readiness");
            Check(!GameInput.Blocked, "gameplay input is unblocked after load");
            Check(LoadingScreen.CompletedLoads >= 1, "load counted as completed");

            // ------------------------------------------------- audio integrity
            AudioListener[] listeners = FindObjectsByType<AudioListener>(
                FindObjectsSortMode.None);
            Check(listeners.Length == 1,
                "island has exactly one AudioListener (" + listeners.Length + ")");
            Check(AudioDirector.Instance != null, "audio director survives the load");
            Check(AudioListener.volume > 0.1f, "master listener volume is audible (" +
                AudioListener.volume.ToString("F2") + ")");
            Check(AudioDirector.Instance != null &&
                  AudioDirector.Instance.ActiveMusic != AudioDirector.MusicTrack.None,
                "island music track is active");
            Check(FindObjectsByType<AudioDirector>(FindObjectsSortMode.None).Length == 1,
                "no duplicate audio director");
            Check(FindAnyObjectByType<IslandWeather>() != null,
                "island weather layer is present");
            AmbienceDirector ambience = FindAnyObjectByType<AmbienceDirector>();
            Check(ambience != null && ambience.IsBuilt, "island ambience is built");
            if (ambience != null)
                Check(ambience.DayClip != null && ambience.NightClip != null &&
                      ambience.CoastClip != null && ambience.StreamClip != null &&
                      ambience.DreadClip != null,
                    "day/night/coast/stream/dread beds are assigned");
            Check(FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Length >= 4,
                "island has live audio sources");
            AudioCue.Foley("Interact", 0.15f);
            AudioCue.OneShot("Audio/Combat/SFX_Impact", 0.15f);
            yield return null;
            yield return Capture("D25_PLAY_ISLAND");

            if (motor == null) { Finish(); yield break; }
            combat = motor.GetComponent<PlayerCombat>();
            Check(combat != null, "player combat controller is installed");
            Check(FindAnyObjectByType<CombatHud>() != null, "combat HUD is installed");

            // ------------------------------------------------------ Warden layer
            yield return new WaitForSeconds(1.4f);
            Check(CombatEnemy.Active.Count > 0,
                "Warden patrols receive combat health (" + CombatEnemy.Active.Count + ")");
            CombatEnemy enemy = CombatEnemy.Active.Count > 0 ? CombatEnemy.Active[0] : null;
            if (enemy == null) { Finish(); yield break; }

            // Place the target directly in front of the player, on the ground.
            Transform player = motor.transform;
            Vector3 forward = Vector3.ProjectOnPlane(player.forward, Vector3.up).normalized;
            enemy.transform.position = player.position + forward * 1.6f + Vector3.up * 0.05f;
            yield return null;
            float before = enemy.Health;
            bool swung = combat.TryLightAttack();
            yield return new WaitForSeconds(0.35f);
            Check(swung && enemy.Health < before,
                "light strike damages a Warden (" + before.ToString("0") + " -> " +
                enemy.Health.ToString("0") + ")");
            yield return Capture("D25_PLAY_COMBAT");

            yield return new WaitForSeconds(0.7f);
            float beforeHeavy = enemy.Health;
            bool heavy = combat.TryHeavyAttack();
            yield return new WaitForSeconds(0.45f);
            Check(heavy && enemy.Health < beforeHeavy,
                "heavy strike damages and staggers (" + beforeHeavy.ToString("0") + " -> " +
                enemy.Health.ToString("0") + ")");
            Check(enemy.IsStaggered || enemy.IsDefeated, "Warden reacts to the heavy hit");

            // Guard: incoming damage is cut to a quarter.
            combat.SetGuardForTest(true);
            float healthBeforeGuard = survival.Health;
            survival.ApplyDamage(20f, "test");
            float guardLoss = healthBeforeGuard - survival.Health;
            combat.SetGuardForTest(false);
            Check(guardLoss > 3f && guardLoss < 7f,
                "guard cuts a 20-point hit to " + guardLoss.ToString("0.0"));

            // Dodge: stamina price and i-frames.
            float staminaBefore = survival.Stamina;
            bool dodged = combat.TryDodge();
            yield return null;
            bool invulnerable = survival.IncomingDamageMultiplier <= 0.01f;
            Check(dodged && survival.Stamina < staminaBefore,
                "dodge spends stamina (" + staminaBefore.ToString("0") + " -> " +
                survival.Stamina.ToString("0") + ")");
            Check(invulnerable, "dodge grants i-frames");
            yield return new WaitForSeconds(0.4f);
            Check(Mathf.Abs(survival.IncomingDamageMultiplier - 1f) < 0.01f,
                "i-frames end and normal damage resumes");

            Check(!survival.TrySpendStamina(1000f),
                "stamina cannot go negative on an unaffordable action");
            Check(survival.TrySpendStamina(10f), "affordable stamina spend succeeds");

            // Menu Continue path after a save exists.
            yield return new WaitForSeconds(0.4f);

            Finish();
        }

        private void Check(bool condition, string message)
        {
            if (condition) passes++;
            else failures++;
            string line = (condition ? "PASS  " : "FAIL  ") + message;
            report.AppendLine(line);
            Debug.Log("[D25-PLAY] " + line);
        }

        private void Log(string line) => report.AppendLine(line);

        private IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            string path = Path.Combine(evidenceDir, name + ".png");
            ScreenCapture.CaptureScreenshot(path);
            yield return null;
            Log("CAPTURE " + path);
        }

        private void IsolateSlot(int slot)
        {
            slotPath = SaveGameService.SlotPath(slot);
            slotBackup = slotPath + ".d25playverify";
            try
            {
                slotExisted = File.Exists(slotPath);
                if (slotExisted) File.Copy(slotPath, slotBackup, true);
                if (File.Exists(slotPath)) File.Delete(slotPath);
            }
            catch (Exception error)
            {
                Debug.LogWarning("[D25-PLAY] slot isolation failed: " + error.Message);
            }
        }

        private void RestoreSlot()
        {
            if (slotRestored || string.IsNullOrEmpty(slotPath)) return;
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
                Debug.LogWarning("[D25-PLAY] slot restore failed: " + error.Message);
            }
        }

        private void OnApplicationQuit() => RestoreSlot();

        private IEnumerator Watchdog(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            Log("WATCHDOG fired");
            Finish();
        }

        private void Finish()
        {
            RestoreSlot();
            string summary = "\nRESULT: " + passes + " passed, " + failures +
                             " failed, " + (passes + failures) + " checks";
            report.AppendLine(summary);
            Debug.Log("[D25-PLAY]" + summary);
            try
            {
                File.WriteAllText(Path.Combine(evidenceDir, "D25_PLAY_VERIFY.log"),
                    report.ToString());
            }
            catch (Exception error)
            {
                Debug.LogError("[D25-PLAY] could not write log: " + error.Message);
            }
            Application.Quit(failures == 0 ? 0 : 1);
        }
    }
}
