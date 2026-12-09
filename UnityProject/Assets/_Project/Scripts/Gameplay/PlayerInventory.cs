using System;
using System.Collections.Generic;
using LastSignal.Core;
using UnityEngine;

namespace LastSignal.Survival
{
    [Serializable]
    public sealed class InventorySlot
    {
        public string itemId = "";
        public int count;

        public bool IsEmpty => string.IsNullOrEmpty(itemId) || count <= 0;

        public void Clear()
        {
            itemId = "";
            count = 0;
        }
    }

    [Serializable]
    public sealed class InventorySnapshot
    {
        public List<InventorySlot> pack = new List<InventorySlot>();
        public List<InventorySlot> belt = new List<InventorySlot>();
    }

    [Serializable]
    public sealed class StorageSnapshot
    {
        public string id = "";
        public List<InventorySlot> slots = new List<InventorySlot>();
    }

    public enum LoadTier
    {
        Light,
        Loaded,
        Heavy,
        Overloaded
    }

    /// <summary>
    /// The player's pack and belt. Twelve pack slots and four belt slots follow
    /// Story Bible §I.3.2. Stacking and item identities are data-driven; the
    /// component owns only counts and slots, which keeps inventory testable
    /// without a scene or a UI.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInventory : MonoBehaviour
    {
        public const int PackSlots = 12;
        public const int BeltSlots = 4;
        public const float WeightCapacity = 40f;

        [SerializeField] private Phase6ContentCatalog contentCatalog;
        [SerializeField] private List<InventorySlot> pack = new List<InventorySlot>();
        [SerializeField] private List<InventorySlot> belt = new List<InventorySlot>();

        public event Action Changed;
        public event Action<string, int> ItemAdded;
        public event Action<string, int> ItemRemoved;

        public IReadOnlyList<InventorySlot> Pack => pack;
        public IReadOnlyList<InventorySlot> Belt => belt;
        public int PackCount => pack.Count;
        public int BeltCount => belt.Count;

        public float Weight
        {
            get
            {
                float total = 0f;
                CountWeight(pack, ref total);
                CountWeight(belt, ref total);
                return total;
            }
        }

        public float WeightFraction => Mathf.Clamp01(Weight / WeightCapacity);

        public LoadTier LoadTier
        {
            get
            {
                float fraction = WeightFraction;
                if (fraction >= 1f) return LoadTier.Overloaded;
                if (fraction > 0.8f) return LoadTier.Heavy;
                if (fraction > 0.5f) return LoadTier.Loaded;
                return LoadTier.Light;
            }
        }

        public float SpeedMultiplier
        {
            get
            {
                switch (LoadTier)
                {
                    case LoadTier.Loaded: return 0.9f;
                    case LoadTier.Heavy: return 0.75f;
                    case LoadTier.Overloaded: return 0.55f;
                    default: return 1f;
                }
            }
        }

        private void Awake()
        {
            Phase6Content.Configure(contentCatalog);
            EnsureSlots();
        }

        private void Reset()
        {
            contentCatalog = null;
            EnsureSlots();
        }

        private void EnsureSlots()
        {
            while (pack.Count < PackSlots) pack.Add(new InventorySlot());
            while (belt.Count < BeltSlots) belt.Add(new InventorySlot());
            if (pack.Count > PackSlots) pack.RemoveRange(PackSlots, pack.Count - PackSlots);
            if (belt.Count > BeltSlots) belt.RemoveRange(BeltSlots, belt.Count - BeltSlots);
        }

        private static void CountWeight(List<InventorySlot> slots, ref float total)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                InventorySlot slot = slots[i];
                if (slot == null || slot.IsEmpty) continue;
                ItemDefinition item = Phase6Content.GetItem(slot.itemId);
                if (item != null) total += item.weight * slot.count;
            }
        }

        public int Count(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return 0;
            int total = 0;
            for (int i = 0; i < pack.Count; i++)
                if (pack[i].itemId == itemId) total += pack[i].count;
            for (int i = 0; i < belt.Count; i++)
                if (belt[i].itemId == itemId) total += belt[i].count;
            return total;
        }

        public bool Has(string itemId, int amount = 1) => Count(itemId) >= amount;

        public bool CanAdd(string itemId, int amount = 1)
        {
            ItemDefinition item = Phase6Content.GetItem(itemId);
            if (item == null || amount <= 0) return false;
            int remaining = amount;
            remaining = RemainingCapacity(belt, item, remaining);
            remaining = RemainingCapacity(pack, item, remaining);
            return remaining <= 0;
        }

        private static int RemainingCapacity(List<InventorySlot> slots, ItemDefinition item,
            int remaining)
        {
            for (int i = 0; i < slots.Count && remaining > 0; i++)
            {
                InventorySlot slot = slots[i];
                if (slot.IsEmpty) remaining -= item.maxStack;
                else if (slot.itemId == item.id && slot.count < item.maxStack)
                    remaining -= item.maxStack - slot.count;
            }
            return remaining;
        }

        /// <summary>Adds items, belt first for belt-eligible categories.</summary>
        public bool TryAdd(string itemId, int amount = 1)
        {
            ItemDefinition item = Phase6Content.GetItem(itemId);
            if (item == null || amount <= 0) return false;
            if (!CanAdd(itemId, amount)) return false;

            int remaining = amount;
            if (item.beltEligible)
                remaining = AddToSlots(belt, item, remaining);
            remaining = AddToSlots(pack, item, remaining);
            if (remaining < amount)
            {
                int added = amount - remaining;
                ItemAdded?.Invoke(itemId, added);
                GameEventBus.Publish(new ItemAddedEvent(itemId, added));
                NotifyChanged();
            }
            return remaining == 0;
        }

        /// <summary>Adds directly to the pack, used by storage transfers.</summary>
        public bool TryAddToPack(string itemId, int amount = 1)
        {
            ItemDefinition item = Phase6Content.GetItem(itemId);
            if (item == null || amount <= 0) return false;
            int remaining = AddToSlots(pack, item, amount);
            if (remaining < amount)
            {
                int added = amount - remaining;
                ItemAdded?.Invoke(itemId, added);
                GameEventBus.Publish(new ItemAddedEvent(itemId, added));
                NotifyChanged();
            }
            return remaining == 0;
        }

        private static int AddToSlots(List<InventorySlot> slots, ItemDefinition item, int remaining)
        {
            for (int i = 0; i < slots.Count && remaining > 0; i++)
            {
                InventorySlot slot = slots[i];
                if (slot.IsEmpty)
                {
                    slot.itemId = item.id;
                    slot.count = Mathf.Min(item.maxStack, remaining);
                    remaining -= slot.count;
                }
                else if (slot.itemId == item.id && slot.count < item.maxStack)
                {
                    int add = Mathf.Min(item.maxStack - slot.count, remaining);
                    slot.count += add;
                    remaining -= add;
                }
            }
            return remaining;
        }

        public bool TryRemove(string itemId, int amount = 1)
        {
            if (string.IsNullOrEmpty(itemId) || amount <= 0 || Count(itemId) < amount)
                return false;
            int remaining = amount;
            remaining = RemoveFromSlots(pack, itemId, remaining);
            remaining = RemoveFromSlots(belt, itemId, remaining);
            int removed = amount - remaining;
            if (removed > 0)
            {
                ItemRemoved?.Invoke(itemId, removed);
                GameEventBus.Publish(new ItemRemovedEvent(itemId, removed));
                NotifyChanged();
            }
            return remaining == 0;
        }

        public bool RemoveFromBelt(string itemId, int amount = 1)
        {
            if (Count(itemId) < amount) return false;
            int remaining = RemoveFromSlots(belt, itemId, amount);
            if (remaining > 0) remaining = RemoveFromSlots(pack, itemId, remaining);
            int removed = amount - remaining;
            if (removed > 0)
            {
                ItemRemoved?.Invoke(itemId, removed);
                GameEventBus.Publish(new ItemRemovedEvent(itemId, removed));
                NotifyChanged();
            }
            return remaining == 0;
        }

        private static int RemoveFromSlots(List<InventorySlot> slots, string itemId, int remaining)
        {
            for (int i = 0; i < slots.Count && remaining > 0; i++)
            {
                InventorySlot slot = slots[i];
                if (slot.itemId != itemId) continue;
                int take = Mathf.Min(slot.count, remaining);
                slot.count -= take;
                remaining -= take;
                if (slot.count <= 0) slot.Clear();
            }
            return remaining;
        }

        public InventorySlot GetPackSlot(int index)
        {
            if (index < 0 || index >= pack.Count) return null;
            return pack[index];
        }

        public InventorySlot GetBeltSlot(int index)
        {
            if (index < 0 || index >= belt.Count) return null;
            return belt[index];
        }

        /// <summary>Consumes one item through the survival component.</summary>
        public bool Use(string itemId)
        {
            ItemDefinition item = Phase6Content.GetItem(itemId);
            if (item == null || !Has(itemId)) return false;
            PlayerSurvival survival = GetComponent<PlayerSurvival>();
            if (survival == null) return false;
            if (!survival.TryUse(item)) return false;
            TryRemove(itemId, 1);
            return true;
        }

        /// <summary>Drops one item at the player's feet as a world pickup.</summary>
        public bool Drop(string itemId, int amount = 1)
        {
            ItemDefinition item = Phase6Content.GetItem(itemId);
            if (item == null || item.questItem || !item.droppable) return false;
            if (!TryRemove(itemId, amount)) return false;

            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
            Vector3 position = transform.position + forward.normalized * 1.15f +
                               Vector3.up * 0.25f;
            ItemPickup.Spawn(itemId, amount, position);
            return true;
        }

        public void Clear()
        {
            for (int i = 0; i < pack.Count; i++) pack[i].Clear();
            for (int i = 0; i < belt.Count; i++) belt[i].Clear();
            NotifyChanged();
        }

        private void NotifyChanged()
        {
            Changed?.Invoke();
            GameEventBus.Publish(new InventoryChangedEvent(pack.Count, belt.Count));
        }

        public InventorySnapshot Capture()
        {
            var snapshot = new InventorySnapshot();
            CopySlots(pack, snapshot.pack);
            CopySlots(belt, snapshot.belt);
            return snapshot;
        }

        private static void CopySlots(List<InventorySlot> source, List<InventorySlot> target)
        {
            target.Clear();
            for (int i = 0; i < source.Count; i++)
            {
                var copy = new InventorySlot
                {
                    itemId = source[i].itemId,
                    count = source[i].count
                };
                target.Add(copy);
            }
        }

        public void Restore(InventorySnapshot snapshot)
        {
            pack.Clear();
            belt.Clear();
            if (snapshot != null)
            {
                if (snapshot.pack != null) pack.AddRange(snapshot.pack);
                if (snapshot.belt != null) belt.AddRange(snapshot.belt);
            }
            EnsureSlots();
            NotifyChanged();
        }

        /// <summary>Restores the M1 starting kit if a new game begins.</summary>
        public void GrantStartingKit()
        {
            Clear();

            // The multitool and flare are recovered from the wreck during M1,
            // so they are deliberately not part of the escape kit. This keeps
            // the optional recovery objectives meaningful.
            TryAdd("bandage", 2);
            TryAdd("painkillers", 1);
            TryAdd("water", 1);
            TryAdd("space_blanket", 1);
        }

        /// <summary>Configures the catalogue from the editor pipeline or a test.</summary>
        public void Configure(Phase6ContentCatalog catalog)
        {
            contentCatalog = catalog;
            Phase6Content.Configure(catalog);
            EnsureSlots();
        }
    }
}
