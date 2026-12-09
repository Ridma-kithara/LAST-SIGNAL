using LastSignal.Menu;
using LastSignal.Player;
using UnityEngine;

namespace LastSignal.Game
{
    /// <summary>
    /// Restores a saved position on scene entry and keeps the active slot in
    /// step while the player explores. Autosave is intentionally cheap: one
    /// small JSON file every twenty seconds and on application quit.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ThirdPersonController))]
    public sealed class PlayerAutoSave : MonoBehaviour
    {
        [SerializeField, Min(5f)] private float autosaveInterval = 20f;
        [SerializeField] private ThirdPersonCameraRig cameraRig;

        private ThirdPersonController motor;
        private float nextSave;
        private float sessionStart;
        private float carriedSeconds;

        /// <summary>Seconds played across every session in this slot.</summary>
        public float TotalSeconds => carriedSeconds + Mathf.Max(0f, Time.unscaledTime - sessionStart);

        private void Awake()
        {
            motor = GetComponent<ThirdPersonController>();
            SettingsService.Load();
            if (cameraRig == null) cameraRig = FindAnyObjectByType<ThirdPersonCameraRig>();
            ApplyLookSettings();
            SettingsService.Changed += ApplyLookSettings;
        }

        private void OnDestroy()
        {
            SettingsService.Changed -= ApplyLookSettings;
        }

        private void ApplyLookSettings()
        {
            if (cameraRig != null)
                cameraRig.SetLookSettings(SettingsService.LookSensitivity,
                    SettingsService.InvertY);
        }

        private void Start()
        {
            sessionStart = Time.unscaledTime;
            if (SaveGameService.TryRead(GameSession.CurrentSlot, out SaveData existing))
                carriedSeconds = Mathf.Max(0f, existing.playSeconds);

            if (GameSession.HasPendingRestore)
            {
                motor.Teleport(GameSession.PendingPosition,
                    Quaternion.Euler(0f, GameSession.PendingYaw, 0f));
                GameSession.ClearRestore();
            }

            if (carriedSeconds <= 0f) Save();
            nextSave = Time.unscaledTime + autosaveInterval;
        }

        private void Update()
        {
            if (Time.unscaledTime < nextSave) return;
            nextSave = Time.unscaledTime + autosaveInterval;
            Save();
        }

        private void OnApplicationQuit() => Save();

        /// <summary>Writes the current state into the active slot.</summary>
        public void Save()
        {
            if (motor == null) motor = GetComponent<ThirdPersonController>();
            var data = new SaveData
            {
                slot = GameSession.CurrentSlot,
                scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
                position = motor != null ? motor.transform.position : transform.position,
                yaw = motor != null ? motor.transform.eulerAngles.y : transform.eulerAngles.y,
                playSeconds = TotalSeconds
            };
            SaveGameService.Write(data);
        }
    }
}
