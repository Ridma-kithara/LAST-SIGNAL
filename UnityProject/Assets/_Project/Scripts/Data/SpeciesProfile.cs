using UnityEngine;

namespace LastSignal.World
{
    public enum WildlifeActivity
    {
        Diurnal,
        Nocturnal,
        Crepuscular
    }

    public enum WildlifeRole
    {
        Grazer,
        Browser,
        Forager,
        Scavenger,
        Insectivore,
        Frugivore,
        Carnivore,
        Omnivore
    }

    /// <summary>
    /// Species data for one Phase 5 animal. Values are authored from the
    /// species register and the cited field behaviour, not guessed per instance,
    /// so every agent of a species shares the same detection, movement and
    /// activity rules. The scientific name is the identity key used by the
    /// validation suite.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Phase 5/Species Profile",
        fileName = "SPEC_NewSpecies")]
    public sealed class SpeciesProfile : ScriptableObject
    {
        [Header("Identity")]
        public string speciesId = "SPEC_NewSpecies";
        public string displayName = "New species";
        public string scientificName = "Genus species";
        public string commonNames = "";
        public string origin = "Sri Lanka";
        public string habitat = "";
        public string diet = "";
        public string conservationStatus = "";
        public WildlifeActivity activity = WildlifeActivity.Diurnal;
        public WildlifeRole role = WildlifeRole.Forager;

        [Header("Body")]
        [Min(0.01f)] public float bodyLength = 1f;
        [Min(0.01f)] public float bodyHeight = 1f;
        [Min(0.01f)] public float massKg = 1f;
        [Min(0.1f)] public float scaleMin = 0.9f;
        [Min(0.1f)] public float scaleMax = 1.1f;

        [Header("Locomotion")]
        [Min(0f)] public float walkSpeed = 1f;
        [Min(0f)] public float runSpeed = 3f;
        [Min(0f)] public float fleeSpeed = 4f;
        [Min(10f)] public float turnSpeed = 220f;
        public bool canFly;
        public bool canSwim;
        public bool perches;
        [Min(0f)] public float flightHeight = 0f;

        [Header("Senses")]
        [Min(0f)] public float sightRange = 18f;
        [Range(10f, 360f)] public float sightAngle = 120f;
        [Min(0f)] public float hearingRange = 14f;
        [Min(0f)] public float fleeDistance = 9f;
        [Min(0f)] public float defendDistance = 2.2f;
        [Range(0f, 1f)] public float aggression = 0.1f;

        [Header("Social")]
        [Min(1)] public int groupMin = 1;
        [Min(1)] public int groupMax = 4;
        [Min(1f)] public float groupRadius = 14f;
        [Min(4f)] public float territoryRadius = 36f;
        [Range(0f, 1f)] public float groupCohesion = 0.5f;

        [Header("Habitat")]
        public float habitatMinHeight = 0.2f;
        public float habitatMaxHeight = 32f;
        [Range(0f, 60f)] public float maxSlope = 28f;
        [Range(0f, 1f)] public float forestAffinity = 0.5f;
        [Range(0f, 1f)] public float coastAffinity = 0f;
        [Range(0f, 1f)] public float waterAffinity = 0f;

        [Header("Animation and audio")]
        public string idleClip = "Idle";
        public string walkClip = "Walk";
        public string runClip = "Run";
        public string eatClip = "Graze";
        public string fleeClip = "Flee";
        public string lookClip = "Look";
        public string callClip = "";
        public string specialClip = "";
        public AudioClip callSfx;
        public AudioClip fleeSfx;
        [Min(1f)] public float callIntervalMin = 8f;
        [Min(1f)] public float callIntervalMax = 22f;

        [Header("Presentation")]
        public Color uiTint = Color.white;
        [TextArea(2, 5)] public string provenance = "";

        public bool IsActiveAt(float hour)
        {
            switch (activity)
            {
                case WildlifeActivity.Nocturnal:
                    return hour >= 18.5f || hour < 6.0f;
                case WildlifeActivity.Crepuscular:
                    return hour >= 16.5f && hour < 20.5f || hour >= 5.0f && hour < 8.5f;
                default:
                    return hour >= 6.0f && hour < 18.5f;
            }
        }

        public string SelectFleeClip()
        {
            return string.IsNullOrEmpty(fleeClip) ? runClip : fleeClip;
        }

        public string SelectIdleClip()
        {
            return string.IsNullOrEmpty(idleClip) ? "Idle" : idleClip;
        }

        public string SelectEatClip()
        {
            return string.IsNullOrEmpty(eatClip) ? SelectIdleClip() : eatClip;
        }

        public string SelectCallClip()
        {
            return string.IsNullOrEmpty(callClip) ? SelectIdleClip() : callClip;
        }
    }
}
