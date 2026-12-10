using LastSignal.Core;
using LastSignal.Player;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.UI
{
    /// <summary>
    /// Surface-aware footsteps and light equipment Foley for the island player.
    /// It reads the existing controller's planar speed and ground mask, so it
    /// stays in step with movement instead of running its own timer. Clips are
    /// the original D18 procedural Foley set loaded by the audio director, which
    /// consumes these cues from the Core event bus.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ThirdPersonController))]
    public sealed class PlayerFootstepAudio : MonoBehaviour
    {
        private ThirdPersonController motor;
        private float stepTimer;
        private int stepCount;
        private float gearTimer;
        private float breathTimer;
        private PlayerSurvival survival;

        private void Awake()
        {
            motor = GetComponent<ThirdPersonController>();
            survival = GetComponent<PlayerSurvival>();
        }

        private void Update()
        {
            if (motor == null) return;
            float speed = motor.CurrentSpeed;
            if (!motor.IsGrounded || speed < 0.35f || motor.ControlEnabled == false)
            {
                stepTimer = 0f;
                return;
            }

            float cadence = speed > motor.RunSpeed * 0.92f ? 0.31f
                : speed > motor.WalkSpeed * 1.15f ? 0.40f
                : 0.56f;
            stepTimer += Time.deltaTime;
            if (stepTimer < cadence) return;
            stepTimer = 0f;
            stepCount++;

            string surface = DetectSurface();
            bool crouched = speed < motor.WalkSpeed * 0.6f;
            AudioCue.Footstep(surface, crouched ? 0.45f : 1f);

            gearTimer += cadence;
            if (stepCount % 6 == 0 || gearTimer > 3.4f)
            {
                gearTimer = 0f;
                AudioCue.Foley("Gear", 0.22f);
            }

            if (survival != null)
            {
                breathTimer += Time.deltaTime;
                bool winded = survival.Stamina < 35f || survival.Health < 40f;
                float interval = winded ? 2.8f : 7.5f;
                if (breathTimer >= interval)
                {
                    breathTimer = 0f;
                    AudioCue.Foley("BreathHeavy", winded ? 0.42f : 0.16f);
                }
            }
        }

        private string DetectSurface()
        {
            Vector3 origin = transform.position + Vector3.up * 0.35f;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 2.2f,
                motor.GroundMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider is TerrainCollider) return "Grass";
                Renderer renderer = hit.collider.GetComponent<Renderer>();
                if (renderer != null && renderer.sharedMaterial != null)
                {
                    string material = renderer.sharedMaterial.name.ToLowerInvariant();
                    if (material.Contains("sand")) return "Dirt";
                    if (material.Contains("rock") || material.Contains("basalt") ||
                        material.Contains("cliff")) return "Rock";
                    if (material.Contains("wood") || material.Contains("timber") ||
                        material.Contains("deck")) return "Wood";
                    if (material.Contains("water")) return "Water";
                    if (material.Contains("dirt") || material.Contains("mud") ||
                        material.Contains("path") || material.Contains("ground"))
                        return "Dirt";
                }
                string collider = hit.collider.name.ToLowerInvariant();
                if (collider.Contains("water")) return "Water";
                if (collider.Contains("wood") || collider.Contains("bridge") ||
                    collider.Contains("deck")) return "Wood";
                if (collider.Contains("rock")) return "Rock";
                if (collider.Contains("sand") || collider.Contains("dirt"))
                    return "Dirt";
            }
            return "Grass";
        }
    }

    /// <summary>Attaches surface Foley to every island player once the scene loads.</summary>
    public static class PlayerAudioBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Island_Phase6" && scene.name != "Island_Phase5")
                return;
            ThirdPersonController motor = Object.FindAnyObjectByType<ThirdPersonController>();
            if (motor != null && motor.GetComponent<PlayerFootstepAudio>() == null)
                motor.gameObject.AddComponent<PlayerFootstepAudio>();
        }
    }
}
