using UnityEngine;

namespace LastSignal.Provenance
{
    /// <summary>
    /// Attaches an AssetProvenanceRecord to a wrapper prefab so every instance
    /// carries its source, licence, hash and status at runtime.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AssetProvenance : MonoBehaviour
    {
        [SerializeField] private AssetProvenanceRecord record;

        public AssetProvenanceRecord Record => record;
        public bool HasRecord => record != null;

        public void Configure(AssetProvenanceRecord value)
        {
            record = value;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (record == null)
                Debug.LogWarning("[LAST_SIGNAL] AssetProvenance has no record on " + name, this);
        }
#endif
    }
}
