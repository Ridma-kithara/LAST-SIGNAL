using System.Collections;
using LastSignal.Game;
using LastSignal.Player;
using LastSignal.UI;
using LastSignal.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using LastSignal.Core;

namespace LastSignal.UI
{
    /// <summary>
    /// Short Continue transition: a real island overview that descends to the
    /// exact saved position before gameplay resumes. It never writes or moves
    /// the player; the Phase 6 save controller has already restored the body,
    /// inventory, mission and world state. This runtime only owns the camera
    /// for the hand-off, then returns control through D21CinematicPlayer's one
    /// restore path. It is deliberately not recorded as a story cinematic.
    /// </summary>
    public static class D21ContinueTransition
    {
        public const string TransitionId = "SYS_CONTINUE";
        public const float Duration = 8.5f;

        /// <summary>Builds the three-shot overview using the canonical region
        /// lookup for the saved coordinates, not a guessed location.</summary>
        public static D21CinematicClip BuildClip(Vector3 saved, float yaw, int slot)
        {
            Quaternion orbit = Quaternion.Euler(0f, yaw, 0f);
            Vector3 back = orbit * Vector3.back;
            Vector3 focus = saved + Vector3.up * 1.55f;
            Vector3 finalPosition = saved + back * 4.4f + Vector3.up * 2.6f;
            string region = D20WorldLayout.RegionNameAt(saved.x, saved.z);
            int minutes = Mathf.FloorToInt(GameSession.SessionSeconds / 60f);

            return new D21CinematicClip(TransitionId, "Continue", Duration, new[]
            {
                new D21Shot(0f, 3.2f,
                    saved + new Vector3(-760f, 540f, -940f),
                    saved + new Vector3(-260f, 250f, -360f),
                    new Vector3(0f, 110f, 900f),
                    saved + new Vector3(0f, 55f, 150f),
                    58f,
                    "Signal log recovered · Slot " + slot + " · " + minutes +
                    " min on the island.",
                    "VESSA ISLAND · SOUTH-WEST COAST"),

                new D21Shot(3.2f, 3f,
                    saved + new Vector3(-210f, 300f, -420f),
                    saved + new Vector3(-50f, 78f, -100f),
                    saved + new Vector3(0f, 16f, 0f),
                    saved + new Vector3(0f, 4f, 0f),
                    52f,
                    "Returning to the last recorded position.",
                    region.ToUpperInvariant()),

                new D21Shot(6.2f, 2.3f,
                    saved + back * 34f + Vector3.up * 20f,
                    finalPosition,
                    saved + Vector3.up * 6f,
                    focus,
                    48f,
                    "Position restored. You are back where the last signal log ended."),
            }, recordAsSeen: false);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Object.FindAnyObjectByType<D21ContinueTransitionInstaller>() != null) return;
            var host = new GameObject("SYSTEM_D21ContinueTransitionInstaller");
            Object.DontDestroyOnLoad(host);
            host.AddComponent<D21ContinueTransitionInstaller>();
        }
    }

    /// <summary>Raises the Continue transition once per validated load.</summary>
    internal sealed class D21ContinueTransitionInstaller : MonoBehaviour
    {
        private void Awake()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryCreate(SceneManager.GetActiveScene());
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryCreate(scene);
        }

        private static void TryCreate(Scene scene)
        {
            if (!GameSession.PendingContinueTransition) return;
            if (!scene.IsValid() || string.IsNullOrEmpty(scene.name) ||
                !scene.name.StartsWith("Island_"))
            {
                Debug.LogWarning("[D21] Continue transition deferred: active scene '" +
                    (scene.IsValid() ? scene.name : "invalid") + "' is not an island scene.");
                return;
            }
            if (Object.FindAnyObjectByType<D21ContinueTransitionRunner>() != null)
            {
                Debug.LogWarning("[D21] Continue transition request had an existing runner.");
                return;
            }
            Debug.Log("[D21] Continue transition requested for slot " +
                GameSession.ContinueSlot + ".");
            var host = new GameObject("SYSTEM_D21_ContinueTransition");
            host.AddComponent<D21ContinueTransitionRunner>();
        }
    }

    /// <summary>Consumes the request and hands the camera to the shared player.</summary>
    internal sealed class D21ContinueTransitionRunner : MonoBehaviour
    {
        private IEnumerator Start()
        {
            // Consume exactly once. The save controller has already read the
            // restore position; these separate fields survive that hand-off.
            GameSession.ClearContinueTransition();
            Vector3 saved = GameSession.ContinuePosition;
            float yaw = GameSession.ContinueYaw;
            int slot = GameSession.ContinueSlot;

            for (int frame = 0; frame < 12; frame++)
            {
                if (FindAnyObjectByType<ThirdPersonController>() != null &&
                    FindAnyObjectByType<ThirdPersonCameraRig>() != null)
                    break;
                yield return null;
            }

            // A cinematic that was already finishing when the island loaded can
            // hold the gate for a few frames. Wait for it instead of silently
            // dropping the Continue transition; give up only after a timeout so
            // a genuinely stuck gate is reported rather than hidden.
            if (CinematicGate.Active)
            {
                var holder = FindAnyObjectByType<D21CinematicPlayer>();
                var opening = FindAnyObjectByType<D20OpeningCinematic>();
                Debug.Log("[D21] Continue transition waiting for the gate (player=" +
                    (holder != null ? holder.ClipId : "none") + ", opening=" +
                    (opening != null ? "yes" : "no") + ").");
            }
            for (float wait = 0f; wait < 8f; wait += Time.unscaledDeltaTime)
            {
                if (!CinematicGate.Active) break;
                yield return null;
            }

            if (!CinematicGate.Active)
            {
                D21CinematicPlayer player =
                    D21CinematicPlayer.Play(D21ContinueTransition.BuildClip(saved, yaw, slot));
                if (player == null)
                {
                    Debug.LogWarning("[D21] Continue transition could not start: gate busy.");
                }
                else
                {
                    // The body is simulated while the camera flies. Re-apply the
                    // exact record at the hand-off so gravity or a ground probe
                    // cannot move the player away from the saved pose.
                    for (int frame = 0; frame < 2400 && player != null; frame++)
                        yield return null;
                    var motor = FindAnyObjectByType<ThirdPersonController>();
                    if (motor != null)
                        motor.Teleport(saved, Quaternion.Euler(0f, yaw, 0f));
                    var rig = FindAnyObjectByType<ThirdPersonCameraRig>();
                    if (rig != null)
                    {
                        rig.SnapBehind(yaw);
                        rig.ApplyTransform();
                    }
                }
            }
            else
            {
                Debug.LogWarning("[D21] Continue transition skipped: cinematic gate held for 8s.");
            }

            Destroy(gameObject);
        }
    }
}
