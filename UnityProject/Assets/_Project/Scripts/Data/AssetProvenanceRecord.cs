using UnityEngine;

namespace LastSignal.Provenance
{
    /// <summary>
    /// Authoritative provenance record for one external asset. Stored as a
    /// ScriptableObject so a wrapper prefab references the same record that the
    /// audit and manifest use.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Asset Provenance Record", fileName = "PROV_Asset")]
    public sealed class AssetProvenanceRecord : ScriptableObject
    {
        [Header("Identity")]
        public string assetKey;
        public string displayName;
        public string publisher;

        [Header("Licence")]
        public string licence;
        public string licenceUrl;
        public string sourceUrl;
        public string attribution;

        [Header("Original file")]
        public string originalArchive;
        public string originalSha256;

        [Header("Status")]
        public string acquisitionStatus;
        public string integrationStatus;
        public bool isOfficialGamoraAsset;

        [Header("Notes")]
        [TextArea(3, 8)] public string notes;
    }
}
