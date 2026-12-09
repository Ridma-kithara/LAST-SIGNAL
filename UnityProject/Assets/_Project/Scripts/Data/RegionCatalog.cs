using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Data
{
    [Serializable]
    public sealed class RegionDefinition
    {
        public string id = "";
        public string displayName = "";
        public string canonSource = "";
    }

    /// <summary>
    /// The ten canon regions from Story Bible §C.12. Mission and encounter
    /// assets resolve their regionId against this catalogue so a missing scene
    /// or a typo cannot silently pass validation.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Data/Region Catalog", fileName = "RegionCatalog")]
    public sealed class RegionCatalog : ScriptableObject
    {
        public List<RegionDefinition> regions = new List<RegionDefinition>();

        public bool Contains(string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            for (int i = 0; i < regions.Count; i++)
                if (regions[i] != null && regions[i].id == id) return true;
            return false;
        }

        public RegionDefinition Find(string id)
        {
            for (int i = 0; i < regions.Count; i++)
                if (regions[i] != null && regions[i].id == id) return regions[i];
            return null;
        }
    }
}
