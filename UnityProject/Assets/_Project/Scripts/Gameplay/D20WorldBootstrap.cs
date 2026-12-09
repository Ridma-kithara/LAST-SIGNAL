using LastSignal.Player;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.World
{
    /// <summary>
    /// Installs the canonical D20 world whenever an island scene loads. The
    /// Phase 6 Act I scene is binary-authored and is never rewritten, so the
    /// canonical terrain streamer, ocean, scenic shell, causeway and landmark
    /// geometry are added at runtime around the preserved slice.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D20WorldBootstrap : MonoBehaviour
    {
        public static D20WorldBootstrap Instance { get; private set; }

        /// <summary>Set false before a test or capture if the canonical layer is unwanted.</summary>
        public static bool Enabled = true;

        public D20TerrainStreamer Streamer { get; private set; }
        public D20WorldVisuals Visuals { get; private set; }
        public GameObject WorldRoot { get; private set; }
        public bool Active => WorldRoot != null;
        public Scene BuiltScene { get; private set; }
        public bool HasBuiltScene { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_D20World");
            DontDestroyOnLoad(host);
            host.AddComponent<D20WorldBootstrap>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            TryBuild(SceneManager.GetActiveScene());
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryBuild(scene);
        }

        public static bool IsWorldScene(Scene scene)
        {
            return scene.IsValid() && scene.name != null && scene.name.StartsWith("Island_");
        }

        public void TryBuild(Scene scene)
        {
            if (!Enabled || !IsWorldScene(scene))
            {
                if (WorldRoot != null) Cleanup();
                HasBuiltScene = false;
                return;
            }
            if (WorldRoot != null && HasBuiltScene && BuiltScene == scene) return;
            BuildWorld(scene);
        }

        public void BuildWorld(Scene scene)
        {
            Cleanup();
            BuiltScene = scene;
            HasBuiltScene = true;

            ThirdPersonController motor = FindAnyObjectByType<ThirdPersonController>();
            Transform player = motor != null ? motor.transform : null;

            WorldRoot = new GameObject("D20_CANONICAL_WORLD");

            Streamer = WorldRoot.AddComponent<D20TerrainStreamer>();
            Streamer.Configure(player);

            Visuals = WorldRoot.AddComponent<D20WorldVisuals>();
            Visuals.Build(player);

            D21VisualQuality.Install(WorldRoot.transform);

            WorldMapService survey = FindAnyObjectByType<WorldMapService>();
            if (survey != null) survey.EnableCanonicalMap();

            Debug.Log("[D20] Canonical world built for scene '" + scene.name +
                      "' player=" + (player != null ? player.name : "none") +
                      " landmarks=" + Visuals.LandmarkCount +
                      " ocean=" + (Visuals.Ocean != null) +
                      " scenic=" + (Visuals.DistantIsland != null));
        }

        public void Cleanup()
        {
            if (WorldRoot != null)
            {
                Destroy(WorldRoot);
                WorldRoot = null;
            }
            Streamer = null;
            Visuals = null;
        }

        /// <summary>
        /// Test hook: force a build without relying on scene load timing.
        /// </summary>
        public void BuildNowForTest(Scene scene = default)
        {
            if (!scene.IsValid()) scene = SceneManager.GetActiveScene();
            BuildWorld(scene);
        }
    }
}
