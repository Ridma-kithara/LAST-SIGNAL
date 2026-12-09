using UnityEngine;

namespace LastSignal.Player
{
    /// <summary>
    /// Returns the player to the beach if they fall into deep water or off the
    /// island. This is a controller safety net, not a mission or story rule.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerSafetyNet : MonoBehaviour
    {
        [SerializeField] private ThirdPersonController controller;
        [SerializeField] private Vector3 respawnPoint;
        [SerializeField] private float minimumHeight = -2.5f;
        [SerializeField, Min(0f)] private float cooldown = 0.5f;

        private float nextAllowedTime;

        public int RespawnCount { get; private set; }

        private void Awake()
        {
            if (controller == null) controller = GetComponent<ThirdPersonController>();
            if (respawnPoint == Vector3.zero) respawnPoint = transform.position + Vector3.up;
        }

        private void Update()
        {
            if (Time.time < nextAllowedTime) return;
            if (transform.position.y > minimumHeight) return;

            if (controller != null) controller.Teleport(respawnPoint, transform.rotation);
            else transform.position = respawnPoint;

            nextAllowedTime = Time.time + cooldown;
            RespawnCount++;
        }

        public void Configure(ThirdPersonController motor, Vector3 point, float floorHeight)
        {
            controller = motor;
            respawnPoint = point;
            minimumHeight = floorHeight;
        }
    }
}
