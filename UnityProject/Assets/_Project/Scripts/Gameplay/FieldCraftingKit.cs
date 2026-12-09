using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// The portable field kit is always available in the pack. It exposes the
    /// Field recipes without requiring the player to stand at the camp bench.
    /// </summary>
    public sealed class FieldCraftingKit : MonoBehaviour
    {
        public bool TryCraft(CraftingRecipe recipe, PlayerInventory inventory)
        {
            if (recipe == null || inventory == null || recipe.station != CraftStation.Field)
                return false;
            for (int i = 0; i < recipe.ingredients.Count; i++)
                if (!inventory.Has(recipe.ingredients[i].itemId, recipe.ingredients[i].amount))
                    return false;
            for (int i = 0; i < recipe.ingredients.Count; i++)
                inventory.TryRemove(recipe.ingredients[i].itemId, recipe.ingredients[i].amount);
            if (!inventory.TryAdd(recipe.outputItemId, recipe.outputCount)) return false;
            ItemDefinition output = Phase6Content.GetItem(recipe.outputItemId);
            GameNotifications.Show("Crafted " + (output != null ? output.displayName : recipe.outputItemId) + ".");
            return true;
        }
    }
}
