using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// Authored Phase 6 item and recipe catalogue. The asset exists for
    /// inspection and provenance; the runtime registry rebuilds the same data
    /// if the asset is missing, so shipping never depends on a fragile link.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Phase 6/Content Catalog",
        fileName = "Phase6ContentCatalog")]
    public sealed class Phase6ContentCatalog : ScriptableObject
    {
        public List<ItemDefinition> items = new List<ItemDefinition>();
        public List<CraftingRecipe> recipes = new List<CraftingRecipe>();
    }
}
