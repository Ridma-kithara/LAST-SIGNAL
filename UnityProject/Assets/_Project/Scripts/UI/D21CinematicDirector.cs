using System;
using System.Collections;
using LastSignal.Data;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.SceneManagement;
using LastSignal.Core;

namespace LastSignal.UI
{
    /// <summary>
    /// Persistent D21 mission-to-cinematic director. It maps approved act beats
    /// to the canonical triggers (Production Bible §K.1): M1 end raises C02 "The
    /// Island"; M6 end raises C15 "Act I transition". Cinematics never auto-play
    /// in automated batch/QA runs; those runs exercise playback explicitly in the
    /// built-player verifier.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D21CinematicDirector : MonoBehaviour
    {
        public static D21CinematicDirector Instance { get; private set; }

        /// <summary>Set false to suppress automatic mission-triggered cinematics.</summary>
        public static bool AutoTriggerEnabled = true;

        private MissionService missions;
        private bool subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (FindAnyObjectByType<D21CinematicDirector>() != null) return;
            var host = new GameObject("SYSTEM_D21_CinematicDirector");
            DontDestroyOnLoad(host);
            host.AddComponent<D21CinematicDirector>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            Unsubscribe();
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (subscribed) return;
            missions = FindAnyObjectByType<MissionService>();
            if (missions == null) return;
            missions.MissionCompleted += OnMissionCompleted;
            missions.MissionStarted += OnMissionStarted;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (missions != null)
            {
                missions.MissionCompleted -= OnMissionCompleted;
                missions.MissionStarted -= OnMissionStarted;
            }
            missions = null;
            subscribed = false;
        }

        /// <summary>
        /// D25: entry beats (a cinematic that opens a mission) are raised when
        /// the mission becomes active. Only canon beats named in Production
        /// Bible §K.1 are mapped; no dialogue or outcome is added.
        /// </summary>
        private void OnMissionStarted(MissionDefinition mission)
        {
            if (mission == null) return;
            switch (mission.id)
            {
                case "M5": Request(D21CinematicLibrary.C03Id); break;
                case "M10": Request(D21CinematicLibrary.C04Id); break;
                case "M16": Request(D21CinematicLibrary.C05Id); break;
                case "M26": Request(D21CinematicLibrary.C06Id); break;
                case "M28": Request(D21CinematicLibrary.C07Id); break;
                case "D12": Request(D21CinematicLibrary.C08Id); break;
                case "M29": Request(D21CinematicLibrary.C09Id); break;
            }
        }

        private void OnMissionCompleted(MissionDefinition mission)
        {
            if (mission == null) return;
            switch (mission.id)
            {
                case "M1": Request(D21CinematicLibrary.C02Id); break;
                case "M6": Request(D21CinematicLibrary.C15Id); break;
                case "M12": Request(D21CinematicLibrary.C16Id); break;
                case "M18": Request(D21CinematicLibrary.C17Id); break;
                case "M28": Request(D21CinematicLibrary.C18Id); break;
            }
        }

        /// <summary>
        /// Requests a canon-safe cinematic. Returns true when playback actually
        /// started. All guards are deliberate: one cinematic at a time, never on
        /// a save load, never a repeat, never in a QA harness, never off-island.
        /// </summary>
        public bool Request(string cinematicId)
        {
            if (!AutoTriggerEnabled) return false;
            if (!ShouldAutoTrigger()) return false;
            if (!D21CinematicLibrary.IsKnown(cinematicId)) return false;
            if (D21CinematicPlayer.Instance != null) return false;
            if (CinematicGate.Active) return false;
            if (D20OpeningCinematic.Instance != null) return false;

            var campaign = FindAnyObjectByType<CampaignStateService>();
            if (campaign != null && campaign.HasSeenCinematic(cinematicId)) return false;

            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || scene.name == null || !scene.name.StartsWith("Island_"))
                return false;

            var clip = D21CinematicLibrary.Get(cinematicId);
            return D21CinematicPlayer.Play(clip) != null;
        }

        private static bool ShouldAutoTrigger()
        {
            if (!AutoTriggerEnabled) return false;
            if (Application.isBatchMode) return false;
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (a == "-smokeTest" || a == "-verifyStartup" ||
                    a == "-verifyCinematic" || a == "-verifyMissions" ||
                    a == "-verifyD23" || a == "-verifyD24" || a == "-verifyD25" ||
                    a == "-verifyPerf" || a == "-verifyWildlife" ||
                    a == "-runTests")
                    return false;
            }
            return true;
        }
    }
}
