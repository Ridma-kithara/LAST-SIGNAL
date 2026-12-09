using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Survival
{
    public enum ItemCategory
    {
        Tool,
        Medical,
        Water,
        Food,
        Resource,
        Quest,
        Light
    }

    public enum ItemUseKind
    {
        None,
        Bandage,
        Antiseptic,
        Painkiller,
        Splint,
        Antibiotic,
        Blanket,
        Water,
        Food,
        Flare
    }

    /// <summary>
    /// One authored item in the Phase 6 survival layer. Values are deliberately
    /// small and legible: the game models a route constraint, not a spreadsheet.
    /// Item ids are stable because they are written into the save file.
    /// </summary>
    [Serializable]
    public sealed class ItemDefinition
    {
        public string id = "";
        public string displayName = "";
        public string description = "";
        public ItemCategory category = ItemCategory.Resource;
        public ItemUseKind useKind = ItemUseKind.None;
        public int maxStack = 1;
        public float weight = 1f;
        public int health;
        public int hydration;
        public int calories;
        public int warmth;
        public int rest;
        public int painRelief;
        public int stamina;
        public bool stopsBleeding;
        public bool curesInfection;
        public bool curesIllness;
        public bool beltEligible;
        public bool droppable = true;
        public bool questItem;
        public Color iconColor = Color.white;
        public string glyph = "?";

        public bool IsConsumable => useKind != ItemUseKind.None;
        public bool IsMedical => category == ItemCategory.Medical;
    }

    [Serializable]
    public sealed class RecipeIngredient
    {
        public string itemId = "";
        public int amount = 1;
    }

    public enum CraftStation
    {
        Field,
        CampBench
    }

    /// <summary>
    /// A canon-approved recipe. The Phase 6 slice implements the three recipes
    /// from Story Bible §I.6 that have all their inputs in the playable slice:
    /// bandage, splint and water filter. Torch is also a field-kit recipe in
    /// canon but needs fat, which is not authored here. Cable splice, cell
    /// cradle, Faraday repair and frame tool are absent because their mission
    /// components and stations are not in this map.
    /// </summary>
    [Serializable]
    public sealed class CraftingRecipe
    {
        public string id = "";
        public string displayName = "";
        public string description = "";
        public CraftStation station = CraftStation.Field;
        public string outputItemId = "";
        public int outputCount = 1;
        public List<RecipeIngredient> ingredients = new List<RecipeIngredient>();
    }

    /// <summary>
    /// Runtime item and recipe registry. The scene references a catalog asset for
    /// inspection and provenance; if that reference is missing (for example in a
    /// unit test or a stripped build) the same authored data is constructed in
    /// code so gameplay never depends on a fragile asset reference.
    /// </summary>
    public static class Phase6Content
    {
        private static Phase6ContentCatalog fallback;
        private static readonly Dictionary<string, ItemDefinition> itemLookup =
            new Dictionary<string, ItemDefinition>(StringComparer.Ordinal);
        private static readonly List<CraftingRecipe> recipes = new List<CraftingRecipe>();

        public static Phase6ContentCatalog Catalog { get; private set; }
        public static IReadOnlyList<CraftingRecipe> Recipes => recipes;
        public static int ItemCount => Catalog != null ? Catalog.items.Count : 0;

        public static void Configure(Phase6ContentCatalog catalog)
        {
            Catalog = catalog != null && catalog.items != null && catalog.items.Count > 0
                ? catalog
                : null;
            if (Catalog == null)
            {
                if (fallback == null) fallback = CreateFallbackCatalog();
                Catalog = fallback;
            }

            itemLookup.Clear();
            foreach (ItemDefinition item in Catalog.items)
            {
                if (item == null || string.IsNullOrEmpty(item.id)) continue;
                itemLookup[item.id] = item;
            }

            recipes.Clear();
            if (Catalog.recipes != null) recipes.AddRange(Catalog.recipes);
        }

        public static ItemDefinition GetItem(string id)
        {
            if (Catalog == null) Configure(null);
            if (string.IsNullOrEmpty(id)) return null;
            itemLookup.TryGetValue(id, out ItemDefinition item);
            return item;
        }

        public static IReadOnlyList<ItemDefinition> Items
        {
            get
            {
                if (Catalog == null) Configure(null);
                return Catalog.items;
            }
        }

        public static CraftingRecipe GetRecipe(string id)
        {
            if (Catalog == null) Configure(null);
            for (int i = 0; i < recipes.Count; i++)
                if (recipes[i].id == id) return recipes[i];
            return null;
        }

        /// <summary>
        /// Builds the authored catalogue. This method is also used by the editor
        /// pipeline, so the asset and the runtime fallback cannot drift apart.
        /// </summary>
        public static Phase6ContentCatalog CreateFallbackCatalog()
        {
            var catalog = ScriptableObject.CreateInstance<Phase6ContentCatalog>();
            catalog.name = "Phase6ContentCatalog";
            catalog.items = BuildItems();
            catalog.recipes = BuildRecipes();
            return catalog;
        }

        public static List<ItemDefinition> BuildItems()
        {
            var items = new List<ItemDefinition>();

            Add(items, "multitool", "Multitool", ItemCategory.Tool,
                "Folding pry bar, screwdriver and wire cutters. The Phase 6 slice uses it for inspection and salvage, not combat.",
                ItemUseKind.None, 1, 2f, Color.gray, "MT", belt: true, quest: true);
            Add(items, "tidewatch", "Tidewatch", ItemCategory.Quest,
                "Maren's rugged field terminal. Survives the crash; its first scan points inland.",
                ItemUseKind.None, 1, 1f, new Color(0.50f, 0.76f, 0.70f), "TW", belt: true, droppable: false, quest: true);
            Add(items, "bandage", "Bandage", ItemCategory.Medical,
                "Clean cloth dressing. Stops a laceration bleeding and restores a little health.",
                ItemUseKind.Bandage, 5, 0.2f, new Color(0.88f, 0.86f, 0.78f), "BD", belt: true,
                health: 8, stopsBleeding: true);
            Add(items, "antiseptic", "Antiseptic", ItemCategory.Medical,
                "Stings on application. Prevents infection in an open wound.",
                ItemUseKind.Antiseptic, 3, 0.2f, new Color(0.62f, 0.86f, 0.80f), "AS", belt: true,
                health: 2, curesInfection: true);
            Add(items, "painkillers", "Painkillers", ItemCategory.Medical,
                "Reduces pain and restores a little stamina. Repeated use builds a habit flag in the save.",
                ItemUseKind.Painkiller, 5, 0.1f, new Color(0.90f, 0.82f, 0.54f), "PK", belt: true,
                painRelief: 35, stamina: 10);
            Add(items, "splint", "Splint", ItemCategory.Medical,
                "Timber and cloth brace for a fracture. Requires two free hands to apply.",
                ItemUseKind.Splint, 2, 0.5f, new Color(0.68f, 0.53f, 0.33f), "SP", belt: true);
            Add(items, "antibiotics", "Antibiotics", ItemCategory.Medical,
                "Finite course for infection. Does not replace cleaning a wound.",
                ItemUseKind.Antibiotic, 2, 0.1f, new Color(0.78f, 0.88f, 0.96f), "AB", belt: true,
                curesInfection: true);
            Add(items, "space_blanket", "Space blanket", ItemCategory.Tool,
                "Foil sheet from the survival kit. Restores warmth and slows exposure.",
                ItemUseKind.Blanket, 1, 0.3f, new Color(0.80f, 0.84f, 0.90f), "SB", belt: true,
                warmth: 30);
            Add(items, "emergency_flare", "Emergency flare", ItemCategory.Light,
                "Red handheld flare. Lights the immediate area and marks a position at night.",
                ItemUseKind.Flare, 2, 0.3f, new Color(0.96f, 0.34f, 0.22f), "FL", belt: true);
            Add(items, "water", "Fresh water", ItemCategory.Water,
                "Clean drinking water. Restores hydration without illness risk.",
                ItemUseKind.Water, 3, 0.5f, new Color(0.46f, 0.74f, 0.92f), "WA", belt: true,
                hydration: 35);
            Add(items, "untreated_water", "Untreated water", ItemCategory.Water,
                "Stream water. Restores hydration but carries an illness risk until filtered or boiled.",
                ItemUseKind.Water, 3, 0.5f, new Color(0.53f, 0.64f, 0.55f), "UW", belt: true,
                hydration: 25);
            Add(items, "water_filter", "Water filter", ItemCategory.Tool,
                "Sand, charcoal and cloth in a sealed container. Makes stream water safe.",
                ItemUseKind.None, 1, 0.8f, new Color(0.66f, 0.58f, 0.40f), "WF", belt: true);
            Add(items, "splice_kit", "Splice kit", ItemCategory.Tool,
                "Insulated connector, sealing tape and spare wire. Consumed when a power cable is spliced; the multitool loses condition.",
                ItemUseKind.None, 3, 0.3f, new Color(0.86f, 0.72f, 0.30f), "SK", belt: true);
            Add(items, "shellfish", "Shellfish", ItemCategory.Food,
                "Tide-pool shellfish. Calories, with a spoilage risk if carried warm.",
                ItemUseKind.Food, 4, 0.3f, new Color(0.78f, 0.62f, 0.48f), "SH",
                calories: 15);
            Add(items, "edible_roots", "Edible roots", ItemCategory.Food,
                "Identified roots. Filling, earthy and safe when prepared.",
                ItemUseKind.Food, 4, 0.3f, new Color(0.64f, 0.50f, 0.30f), "RT",
                calories: 20);
            Add(items, "fruit", "Jungle fruit", ItemCategory.Food,
                "Small forest fruit. Safe and light.",
                ItemUseKind.Food, 5, 0.2f, new Color(0.88f, 0.55f, 0.26f), "FR",
                calories: 10, hydration: 4);
            Add(items, "ration", "Warden ration", ItemCategory.Food,
                "Sealed field ration. Dense, bland and finite.",
                ItemUseKind.Food, 3, 0.3f, new Color(0.58f, 0.60f, 0.42f), "RA",
                calories: 40);
            Add(items, "cloth", "Cloth", ItemCategory.Resource,
                "Salvaged fabric. Used for bandages and splints.",
                ItemUseKind.None, 10, 0.2f, new Color(0.76f, 0.72f, 0.64f), "CL");
            Add(items, "timber", "Timber", ItemCategory.Resource,
                "Dry driftwood and cut branches. Used for splints and repairs.",
                ItemUseKind.None, 10, 0.6f, new Color(0.52f, 0.38f, 0.24f), "TB");
            Add(items, "charcoal", "Charcoal", ItemCategory.Resource,
                "Camp-fire charcoal. Used in filters and for treating illness.",
                ItemUseKind.None, 10, 0.2f, new Color(0.20f, 0.20f, 0.20f), "CH",
                curesIllness: true);
            Add(items, "sand", "Sand", ItemCategory.Resource,
                "Clean sand for a layered water filter.",
                ItemUseKind.None, 10, 0.4f, new Color(0.78f, 0.70f, 0.52f), "SD");
            Add(items, "cordage", "Cordage", ItemCategory.Resource,
                "Twisted fibre. Used for lashings and repairs.",
                ItemUseKind.None, 10, 0.2f, new Color(0.66f, 0.58f, 0.38f), "CD");
            Add(items, "scrap", "Scrap metal", ItemCategory.Resource,
                "Salvage-grade metal. Used for tools and repairs.",
                ItemUseKind.None, 10, 0.5f, new Color(0.52f, 0.55f, 0.56f), "SC");
            Add(items, "container", "Filter container", ItemCategory.Resource,
                "A clean salvaged container with a lid. The fourth part of a water filter.",
                ItemUseKind.None, 2, 0.5f, new Color(0.45f, 0.62f, 0.64f), "CT");
            Add(items, "battery", "Spare battery", ItemCategory.Resource,
                "Sealed lantern battery. Useful for the relay and for light.",
                ItemUseKind.None, 4, 0.4f, new Color(0.42f, 0.50f, 0.32f), "BT");
            Add(items, "torch", "Torch", ItemCategory.Light,
                "Cloth-wrapped timber torch. Light and warmth, at the cost of fuel.",
                ItemUseKind.None, 1, 0.5f, new Color(0.95f, 0.63f, 0.28f), "TO", belt: true);
            Add(items, "safety_card", "Aircraft safety card", ItemCategory.Quest,
                "Laminated evacuation card from the crash. The inspection tutorial.",
                ItemUseKind.None, 1, 0.05f, new Color(0.84f, 0.78f, 0.58f), "AC",
                droppable: false, quest: true);
            Add(items, "tide_keeper_rubbing", "Tide Keeper rubbing", ItemCategory.Quest,
                "Charcoal rubbing of the wave and three lines carved into the shelter lintel.",
                ItemUseKind.None, 1, 0.05f, new Color(0.70f, 0.62f, 0.44f), "TK",
                droppable: false, quest: true);
            Add(items, "camp_map", "Tideline camp map", ItemCategory.Quest,
                "Nuwan's pencil map of the west coast, Greenroof, Silverfall and the ridge relay.",
                ItemUseKind.None, 1, 0.1f, new Color(0.80f, 0.72f, 0.54f), "MP",
                droppable: false, quest: true);
            Add(items, "flight_log", "Maren's flight log", ItemCategory.Quest,
                "Water-stained cockpit log with two diversion requests and an unlisted cargo pod.",
                ItemUseKind.None, 1, 0.15f, new Color(0.62f, 0.58f, 0.48f), "LG",
                droppable: false, quest: true);
            Add(items, "beacon", "Emergency beacon", ItemCategory.Quest,
                "Collapsed beacon casing. No channel, but the cells and antenna are salvage.",
                ItemUseKind.None, 1, 0.9f, new Color(0.80f, 0.50f, 0.24f), "BC",
                droppable: false, quest: true);
            Add(items, "first_aid_kit", "Aircraft first-aid kit", ItemCategory.Quest,
                "Shock-case first-aid kit from the rear cabin. Bandages, antiseptic and a cold pack.",
                ItemUseKind.None, 1, 0.8f, new Color(0.86f, 0.84f, 0.76f), "FA",
                droppable: false, quest: true);

            // D23 campaign items (Story Bible §H.2-§H.6 and §I). These are the
            // physical objects the Act II-V missions recover, carry and install;
            // they live in the same inventory as the Phase 6 survival items.
            Add(items, "field_cutter", "Field Cutter", ItemCategory.Tool,
                "Ranger-station cutting tool. Opens Hum Zones and vine-blocked routes; the blade must be cleaned before it is powered.",
                ItemUseKind.None, 1, 1.4f, new Color(0.72f, 0.42f, 0.18f), "FC",
                belt: true, droppable: false, quest: true);
            Add(items, "cutter_battery", "Cutter battery", ItemCategory.Resource,
                "Rebuilt cell pack for the Field Cutter. Polarity matters.",
                ItemUseKind.None, 1, 0.3f, new Color(0.42f, 0.50f, 0.32f), "CB",
                droppable: false, quest: true);
            Add(items, "solvent", "Cleaning solvent", ItemCategory.Resource,
                "Ranger-station solvent. Frees a seized blade without stripping the motor.",
                ItemUseKind.None, 2, 0.2f, new Color(0.62f, 0.78f, 0.74f), "SV");
            Add(items, "power_regulator", "Component A — Power Regulator", ItemCategory.Quest,
                "Silverfall spillway regulator. The first of four burst components.",
                ItemUseKind.None, 1, 2.4f, new Color(0.58f, 0.64f, 0.70f), "CA",
                droppable: false, quest: true);
            Add(items, "final_amplifier_tetrode", "Component B — Final-Amplifier Tetrode",
                ItemCategory.Quest,
                "Vault 9 tetrode, carried by Isha and installed in the Lumen transmitter hall.",
                ItemUseKind.None, 1, 1.1f, new Color(0.72f, 0.58f, 0.30f), "CB",
                droppable: false, quest: true);
            Add(items, "coupling_assembly", "Component C — Coupling Assembly",
                ItemCategory.Quest,
                "Hollows coupling assembly. Must not be carried beside another component.",
                ItemUseKind.None, 1, 2.0f, new Color(0.46f, 0.52f, 0.56f), "CC",
                droppable: false, quest: true);
            Add(items, "mast_coupling", "Component D — Mast Coupling",
                ItemCategory.Quest,
                "Cinder Ridge mast coupling. Installed at the Cormorant Tower mast head.",
                ItemUseKind.None, 1, 2.6f, new Color(0.40f, 0.44f, 0.48f), "CD",
                droppable: false, quest: true);
            Add(items, "bank_cell", "Bank cell", ItemCategory.Resource,
                "One of six sealed Warden bank cells. Keep it dry and upright.",
                ItemUseKind.None, 6, 1.6f, new Color(0.36f, 0.48f, 0.44f), "BC",
                droppable: false, quest: true);
            Add(items, "faraday_pouch", "Faraday pouch", ItemCategory.Tool,
                "Shielded pouch from the Meridian laboratory. Carries a component through a hard pulse.",
                ItemUseKind.None, 1, 0.5f, new Color(0.48f, 0.46f, 0.42f), "FP",
                belt: true, droppable: false, quest: true);
            Add(items, "gallery_page", "Lantern Gallery Page", ItemCategory.Quest,
                "Carved Tide Keeper record. The Hollow Choir wants it returned to the Gallery.",
                ItemUseKind.None, 1, 0.2f, new Color(0.78f, 0.68f, 0.46f), "GP",
                droppable: false, quest: true);
            Add(items, "warden_route_order", "Warden route order", ItemCategory.Quest,
                "Annex service-road patrol schedule and the Hollows approach.",
                ItemUseKind.None, 1, 0.05f, new Color(0.82f, 0.80f, 0.68f), "RO",
                droppable: false, quest: true);
            Add(items, "operator_key", "Operator Key", ItemCategory.Quest,
                "Ostrander's custody key for the Array Core. Inspected at the Tideline dinner.",
                ItemUseKind.None, 1, 0.3f, new Color(0.86f, 0.74f, 0.34f), "OK",
                droppable: false, quest: true);
            Add(items, "retune_model", "Retune Model copy", ItemCategory.Quest,
                "The wreck-pattern model Noor hid in the Lumen records vault.",
                ItemUseKind.None, 1, 0.05f, new Color(0.60f, 0.76f, 0.86f), "RM",
                droppable: false, quest: true);
            Add(items, "ledger_copy", "Ledger partition copy", ItemCategory.Quest,
                "One of three Lumen Ledger partitions. Evidence of the organised wreck pattern.",
                ItemUseKind.None, 3, 0.05f, new Color(0.74f, 0.70f, 0.58f), "LC",
                droppable: false, quest: true);

            return items;
        }

        private static void Add(List<ItemDefinition> items, string id, string name,
            ItemCategory category, string description, ItemUseKind useKind, int stack,
            float weight, Color color, string glyph, bool belt = false,
            int health = 0, int hydration = 0, int calories = 0, int warmth = 0,
            int rest = 0, int painRelief = 0, int stamina = 0,
            bool stopsBleeding = false, bool curesInfection = false,
            bool curesIllness = false, bool droppable = true, bool quest = false)
        {
            items.Add(new ItemDefinition
            {
                id = id,
                displayName = name,
                description = description,
                category = category,
                useKind = useKind,
                maxStack = Mathf.Max(1, stack),
                weight = Mathf.Max(0f, weight),
                iconColor = color,
                glyph = glyph,
                beltEligible = belt,
                health = health,
                hydration = hydration,
                calories = calories,
                warmth = warmth,
                rest = rest,
                painRelief = painRelief,
                stamina = stamina,
                stopsBleeding = stopsBleeding,
                curesInfection = curesInfection,
                curesIllness = curesIllness,
                droppable = droppable,
                questItem = quest
            });
        }

        public static List<CraftingRecipe> BuildRecipes()
        {
            var list = new List<CraftingRecipe>
            {
                Recipe("bandage", "Bandage", "Clean and fold salvaged cloth.",
                    CraftStation.Field, "bandage", 2, ("cloth", 2)),
                Recipe("splint", "Splint", "Brace a fracture with timber and cloth.",
                    CraftStation.Field, "splint", 1, ("timber", 1), ("cloth", 1)),
                Recipe("water_filter", "Water filter", "Layer sand, charcoal and cloth in a sealed container.",
                    CraftStation.CampBench, "water_filter", 1,
                    ("sand", 1), ("charcoal", 1), ("cloth", 1), ("container", 1))
            };
            return list;
        }

        private static CraftingRecipe Recipe(string id, string name, string description,
            CraftStation station, string output, int count,
            params (string item, int amount)[] ingredients)
        {
            var recipe = new CraftingRecipe
            {
                id = id,
                displayName = name,
                description = description,
                station = station,
                outputItemId = output,
                outputCount = count
            };
            foreach ((string item, int amount) in ingredients)
                recipe.ingredients.Add(new RecipeIngredient { itemId = item, amount = amount });
            return recipe;
        }
    }
}
