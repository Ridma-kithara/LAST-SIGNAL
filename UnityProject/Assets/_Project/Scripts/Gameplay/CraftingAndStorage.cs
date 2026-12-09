using System;
using System.Collections.Generic;
using LastSignal.Core;
using LastSignal.Interaction;
using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// A fixed storage container. The camp crate keeps twelve slots, matching
    /// the pack, and persists every stack. Transfer is explicit; the UI never
    /// silently moves evidence or quest items.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StorageContainer : InteractableBase
    {
        public const int SlotCount = 12;

        [SerializeField] private string storageId = "camp_storage";
        [SerializeField] private List<InventorySlot> slots = new List<InventorySlot>();

        public string StorageId => storageId;
        public IReadOnlyList<InventorySlot> Slots => slots;

        private void Awake()
        {
            EnsureSlots();
        }

        private void EnsureSlots()
        {
            if (slots == null) slots = new List<InventorySlot>();
            while (slots.Count < SlotCount) slots.Add(new InventorySlot());
            if (slots.Count > SlotCount) slots.RemoveRange(SlotCount, slots.Count - SlotCount);
        }

        protected override void OnInteract(GameObject interactor)
        {
            if (GameEventBus.HandlerCount<OpenStorageEvent>() > 0)
            {
                GameEventBus.Publish(new OpenStorageEvent(storageId));
                return;
            }
            GameNotifications.Show("Storage opened. (UI unavailable in this test scene.)");
        }

        public bool CanStore(string itemId, int amount = 1)
        {
            ItemDefinition item = Phase6Content.GetItem(itemId);
            if (item == null || amount <= 0) return false;
            int remaining = amount;
            for (int i = 0; i < slots.Count && remaining > 0; i++)
            {
                InventorySlot slot = slots[i];
                if (slot.IsEmpty) remaining -= item.maxStack;
                else if (slot.itemId == item.id && slot.count < item.maxStack)
                    remaining -= item.maxStack - slot.count;
            }
            return remaining <= 0;
        }

        public bool Deposit(PlayerInventory inventory, string itemId, int amount = 1)
        {
            if (inventory == null || !inventory.Has(itemId, amount) || !CanStore(itemId, amount))
                return false;
            ItemDefinition item = Phase6Content.GetItem(itemId);
            if (item == null) return false;
            if (!inventory.TryRemove(itemId, amount)) return false;

            int remaining = amount;
            for (int i = 0; i < slots.Count && remaining > 0; i++)
            {
                InventorySlot slot = slots[i];
                if (slot.IsEmpty)
                {
                    slot.itemId = itemId;
                    slot.count = Mathf.Min(item.maxStack, remaining);
                    remaining -= slot.count;
                }
                else if (slot.itemId == itemId && slot.count < item.maxStack)
                {
                    int add = Mathf.Min(item.maxStack - slot.count, remaining);
                    slot.count += add;
                    remaining -= add;
                }
            }
            GameNotifications.Show("Stored " + item.displayName + ".");
            return true;
        }

        public bool Withdraw(PlayerInventory inventory, int slotIndex, int amount = 1)
        {
            if (inventory == null || slotIndex < 0 || slotIndex >= slots.Count) return false;
            InventorySlot slot = slots[slotIndex];
            if (slot.IsEmpty) return false;
            string itemId = slot.itemId;
            ItemDefinition item = Phase6Content.GetItem(itemId);
            int take = Mathf.Clamp(amount, 1, slot.count);
            if (!inventory.TryAdd(itemId, take)) return false;
            slot.count -= take;
            if (slot.count <= 0) slot.Clear();
            GameNotifications.Show("Withdrew " + (item != null ? item.displayName : "item") + ".");
            return true;
        }

        public StorageSnapshot Capture()
        {
            var snapshot = new StorageSnapshot { id = storageId };
            for (int i = 0; i < slots.Count; i++)
            {
                snapshot.slots.Add(new InventorySlot
                {
                    itemId = slots[i].itemId,
                    count = slots[i].count
                });
            }
            return snapshot;
        }

        public void Restore(StorageSnapshot snapshot)
        {
            slots.Clear();
            if (snapshot != null && snapshot.slots != null) slots.AddRange(snapshot.slots);
            EnsureSlots();
        }

        public void ConfigureStorage(string id)
        {
            storageId = string.IsNullOrEmpty(id) ? "camp_storage" : id;
            Configure("camp storage", "Open", 2.6f, 0f, 2);
            EnsureSlots();
        }
    }
}
