using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.UI
{
    /// <summary>
    /// D19 campaign-content host. The Phase 6 island scene is a binary authored
    /// scene, so the Act I set pieces are installed at load time by this manager
    /// instead of by rewriting the scene asset. It only runs on the Phase 6
    /// island and rebuilds the set pieces after every reload, reading persisted
    /// campaign flags so repairs and pickups do not reset.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D19CampaignBootstrap : MonoBehaviour
    {
        private const string IslandScene = "Island_Phase6";

        public static D19CampaignBootstrap Instance { get; private set; }
        public D19CampaignWorld World { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_D19Campaign");
            DontDestroyOnLoad(host);
            host.AddComponent<D19CampaignBootstrap>();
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
            EnsureWorld();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (Instance == this) Instance = null;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureWorld();
        }

        private void EnsureWorld()
        {
            if (SceneManager.GetActiveScene().name != IslandScene)
            {
                if (World != null) Destroy(World.gameObject);
                World = null;
                return;
            }

            if (World != null) return;
            var host = new GameObject("D19_CampaignWorld");
            World = host.AddComponent<D19CampaignWorld>();
        }
    }
}
