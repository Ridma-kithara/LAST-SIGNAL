using LastSignal.Core;
using LastSignal.Interaction;
using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// A crafting bench or portable field kit. The station only advertises the
    /// recipes that canon permits there; the UI asks this component to craft so
    /// a test can verify the exact ingredient removal without going through UI.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CraftingStation : InteractableBase
    {
        [SerializeField] private CraftStation station = CraftStation.CampBench;

        public CraftStation Station => station;

        protected override void OnInteract(GameObject interactor)
        {
            if (GameEventBus.HandlerCount<OpenCraftingEvent>() > 0)
            {
                GameEventBus.Publish(new OpenCraftingEvent(station.ToString()));
                return;
            }
            GameNotifications.Show("Crafting station ready. (UI unavailable in this test scene.)");
        }

        public void ConfigureStation(CraftStation kind, string displayName = null)
        {
            station = kind;
            Configure(string.IsNullOrEmpty(displayName) ? kind.ToString() : displayName,
                "Use", 2.6f, 0f, 1);
        }

        /// <summary>Crafts one recipe if the station and ingredients permit it.</summary>
        public bool TryCraft(CraftingRecipe recipe, PlayerInventory inventory)
        {
            if (recipe == null || inventory == null) return false;
            if (recipe.station != station) return false;
            for (int i = 0; i < recipe.ingredients.Count; i++)
            {
                RecipeIngredient ingredient = recipe.ingredients[i];
                if (!inventory.Has(ingredient.itemId, ingredient.amount)) return false;
            }
            for (int i = 0; i < recipe.ingredients.Count; i++)
            {
                RecipeIngredient ingredient = recipe.ingredients[i];
                if (!inventory.TryRemove(ingredient.itemId, ingredient.amount)) return false;
            }
            if (!inventory.TryAdd(recipe.outputItemId, recipe.outputCount))
            {
                // Should be unreachable because the UI checks capacity, but put
                // the ingredients back if the output cannot fit.
                for (int i = 0; i < recipe.ingredients.Count; i++)
                    inventory.TryAdd(recipe.ingredients[i].itemId, recipe.ingredients[i].amount);
                return false;
            }
            ItemDefinition output = Phase6Content.GetItem(recipe.outputItemId);
            GameNotifications.Show("Crafted " + (output != null ? output.displayName : recipe.outputItemId) + ".");
            return true;
        }
    }
}
