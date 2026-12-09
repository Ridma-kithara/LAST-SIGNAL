using System.Collections.Generic;
using LastSignal.Player;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastSignal.World
{
    /// <summary>
    /// A authored pocket of dread around a real island landmark. Standing inside
    /// raises a local post-process volume, thickens the fog through the shared
    /// dread value, and lets the ambience director duck the natural bed. The
    /// zone never changes the time of day, so it cannot make the island
    /// permanently dark.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HorrorAtmosphereZone : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private string zoneName = "DREAD_NewZone";
        [SerializeField] private string canonLocation = "";
        [SerializeField] private string designNote = "";

        [Header("Shape")]
        [SerializeField, Min(1f)] private float radius = 22f;
        [SerializeField, Range(0f, 1f)] private float dread = 0.65f;
        [SerializeField, Min(0f)] private float blendSeconds = 1.6f;

        [Header("References")]
        [SerializeField] private Volume localVolume;
        [SerializeField] private Transform player;

        private static readonly HashSet<HorrorAtmosphereZone> Zones =
            new HashSet<HorrorAtmosphereZone>();

        private float weight;
        private bool wasInside;

        public string ZoneName => zoneName;
        public string CanonLocation => canonLocation;
        public string DesignNote => designNote;
        public float Radius => radius;
        public float Dread => dread;
        public float Weight => weight;
        public bool IsPlayerInside => wasInside;
        public Volume LocalVolume => localVolume;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Zones.Clear();
            IslandTimeOfDay.GlobalDread = 0f;
        }

        private void Awake()
        {
            if (player == null)
            {
                ThirdPersonController motor = FindAnyObjectByType<ThirdPersonController>();
                if (motor != null) player = motor.transform;
            }
            Register();
            if (localVolume != null) localVolume.weight = 0f;
        }

        /// <summary>Adds this zone to the global dread set. Safe to call twice.</summary>
        public void Register()
        {
            Zones.Add(this);
        }

        private void OnDisable()
        {
            Zones.Remove(this);
            RecalculateGlobalDread();
        }

        private void OnDestroy()
        {
            Zones.Remove(this);
            RecalculateGlobalDread();
        }

        private void Update()
        {
            if (player == null)
            {
                ThirdPersonController motor = FindAnyObjectByType<ThirdPersonController>();
                if (motor != null) player = motor.transform;
            }
            if (player == null) return;

            Evaluate(player.position, Time.deltaTime);
        }

        /// <summary>Testable evaluation entry point.</summary>
        public void Evaluate(Vector3 playerPosition, float deltaTime)
        {
            float distance = Vector3.Distance(playerPosition, transform.position);
            wasInside = distance <= radius;
            float target = wasInside ? Mathf.Lerp(0.35f, 1f,
                Mathf.Clamp01(1f - distance / Mathf.Max(radius, 0.001f))) : 0f;
            float rate = blendSeconds <= 0.001f ? 999f : 1f / blendSeconds;
            weight = Mathf.MoveTowards(weight, target * dread, rate * deltaTime);
            if (localVolume != null) localVolume.weight = weight;
            RecalculateGlobalDread();
        }

        private static void RecalculateGlobalDread()
        {
            float max = 0f;
            foreach (HorrorAtmosphereZone zone in Zones)
            {
                if (zone == null) continue;
                max = Mathf.Max(max, zone.weight);
            }
            IslandTimeOfDay.GlobalDread = max;
        }

        /// <summary>Read-only global dread; validation and tests use this.</summary>
        public static float CurrentGlobalDread => IslandTimeOfDay.GlobalDread;

        public void Configure(string name, string canon, string note, float zoneRadius,
            float zoneDread, Volume volume, Transform playerTransform)
        {
            zoneName = name;
            canonLocation = canon;
            designNote = note;
            radius = Mathf.Max(1f, zoneRadius);
            dread = Mathf.Clamp01(zoneDread);
            localVolume = volume;
            player = playerTransform;
            if (localVolume != null) localVolume.weight = 0f;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.55f, 0.05f, 0.10f, 0.24f);
            Gizmos.DrawSphere(transform.position, radius);
            Gizmos.color = new Color(0.95f, 0.20f, 0.18f, 0.9f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
