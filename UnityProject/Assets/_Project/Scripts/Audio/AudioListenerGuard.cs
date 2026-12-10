using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.Audio
{
    /// <summary>
    /// Guarantees every playable scene has exactly one AudioListener. The menu
    /// scene owns the only authored listener; the island scenes were built
    /// without one, so unloading the menu left the world with no listener at
    /// all and every island sound was silent. The guard installs a listener on
    /// the active camera after each load and removes accidental duplicates.
    /// </summary>
    public static class AudioListenerGuard
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            EnsureListener();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureListener();
        }

        /// <summary>Adds a listener when none exists and keeps only one.</summary>
        public static void EnsureListener()
        {
            AudioListener[] listeners = Object.FindObjectsByType<AudioListener>(
                FindObjectsSortMode.None);
            if (listeners.Length == 0)
            {
                Camera camera = Camera.main;
                if (camera == null)
                {
                    Camera[] cameras = Object.FindObjectsByType<Camera>(
                        FindObjectsSortMode.None);
                    for (int i = 0; i < cameras.Length; i++)
                    {
                        if (cameras[i] != null && cameras[i].isActiveAndEnabled)
                        {
                            camera = cameras[i];
                            break;
                        }
                    }
                }
                if (camera == null) return;
                camera.gameObject.AddComponent<AudioListener>();
                return;
            }

            if (listeners.Length < 2) return;

            // Keep the listener on the active main camera; retire the rest so
            // the mix is never doubled or attenuated twice.
            AudioListener keep = null;
            Camera main = Camera.main;
            if (main != null)
                keep = main.GetComponent<AudioListener>();
            for (int i = 0; i < listeners.Length && keep == null; i++)
            {
                if (listeners[i] != null && listeners[i].isActiveAndEnabled)
                    keep = listeners[i];
            }
            if (keep == null) keep = listeners[0];
            for (int i = 0; i < listeners.Length; i++)
            {
                if (listeners[i] != null && listeners[i] != keep)
                    Object.Destroy(listeners[i]);
            }
        }
    }
}
