using System;
using System.Collections.Generic;
using LastSignal.Interaction;
using UnityEngine;

namespace LastSignal.Survival
{
    [Serializable]
    public sealed class ResourceNodeState
    {
        public string id = "";
        public int yieldsRemaining;
    }

    /// <summary>
    /// A gatherable world node. Nodes have finite yields, a stable id and a
    /// persisted state, so a harvested beach does not refill when the player
    /// reloads. Water nodes use the crafted filter automatically when it is in
    /// the pack: stream water becomes safe, otherwise it is untreated.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ResourceNode : InteractableBase
    {
        private static readonly List<ResourceNode> Active = new List<ResourceNode>();

        [SerializeField] private string nodeId = "";
        [SerializeField] private string itemId = "timber";
        [SerializeField, Min(1)] private int amountPerGather = 1;
        [SerializeField, Min(1)] private int maxYields = 3;
        [SerializeField] private int yieldsRemaining = 3;
        [SerializeField] private bool deactivateWhenEmpty = true;
        [SerializeField] private Renderer visual;

        private bool registered;

        public string NodeId => nodeId;
        public string ItemId => itemId;
        public int AmountPerGather => amountPerGather;
        public int YieldsRemaining => yieldsRemaining;
        public int MaxYields => maxYields;
        public bool IsHarvested => yieldsRemaining <= 0;

        private void Awake()
        {
            if (string.IsNullOrEmpty(nodeId))
                nodeId = "RES_" + Mathf.RoundToInt(transform.position.x * 10f) + "_" +
                         Mathf.RoundToInt(transform.position.z * 10f) + "_" + itemId;
            if (visual == null) visual = GetComponentInChildren<Renderer>();
        }

        private void OnEnable()
        {
            if (!Active.Contains(this)) Active.Add(this);
            registered = true;
            RefreshAvailability();
        }

        private void OnDisable()
        {
            if (registered) Active.Remove(this);
            registered = false;
        }

        protected override void OnInteract(GameObject interactor)
        {
            if (yieldsRemaining <= 0)
            {
                GameNotifications.Show("Nothing left here.");
                return;
            }

            PlayerInventory inventory = interactor.GetComponent<PlayerInventory>();
            if (inventory == null) inventory = interactor.GetComponentInParent<PlayerInventory>();
            if (inventory == null) return;

            string gathered = itemId;
            int count = amountPerGather;
            if (itemId == "untreated_water" && inventory.Has("water_filter"))
            {
                gathered = "water";
                GameNotifications.Show("Water filtered through the pack filter.");
            }

            if (!inventory.TryAdd(gathered, count))
            {
                GameNotifications.Show("Pack is full.");
                return;
            }

            yieldsRemaining = Mathf.Max(0, yieldsRemaining - 1);
            ItemDefinition item = Phase6Content.GetItem(gathered);
            GameNotifications.Show("Gathered " + (item != null ? item.displayName : gathered) +
                                   (count > 1 ? " x" + count : "") + ".");
            RefreshAvailability();
        }

        private void RefreshAvailability()
        {
            Available = yieldsRemaining > 0;
            if (visual != null) visual.enabled = yieldsRemaining > 0 || !deactivateWhenEmpty;
            if (yieldsRemaining <= 0 && deactivateWhenEmpty)
            {
                // Keep the object and its state alive so a save can record the
                // depleted node; only its interaction availability changes.
                Available = false;
            }
        }

        public void ConfigureNode(string id, string resourceItem, int perGather, int yields,
            string displayName, string verb = "Gather")
        {
            nodeId = id;
            itemId = resourceItem;
            amountPerGather = Mathf.Max(1, perGather);
            maxYields = Mathf.Max(1, yields);
            yieldsRemaining = maxYields;
            Configure(displayName, verb, 2.5f, 0f, 1);
            RefreshAvailability();
        }

        public void SetState(int remaining)
        {
            yieldsRemaining = Mathf.Clamp(remaining, 0, maxYields);
            RefreshAvailability();
        }

        /// <summary>Persisted state for every live node in the scene.</summary>
        public static List<ResourceNodeState> CaptureAll()
        {
            var states = new List<ResourceNodeState>();
            for (int i = 0; i < Active.Count; i++)
            {
                ResourceNode node = Active[i];
                if (node == null) continue;
                states.Add(new ResourceNodeState
                {
                    id = node.nodeId,
                    yieldsRemaining = node.yieldsRemaining
                });
            }
            return states;
        }

        public static void RestoreAll(List<ResourceNodeState> states)
        {
            if (states == null) return;
            for (int i = 0; i < Active.Count; i++)
            {
                ResourceNode node = Active[i];
                if (node == null) continue;
                ResourceNodeState state = states.Find(s => s != null && s.id == node.nodeId);
                if (state != null) node.SetState(state.yieldsRemaining);
            }
        }

        public static ResourceNode Find(string id)
        {
            for (int i = 0; i < Active.Count; i++)
                if (Active[i] != null && Active[i].nodeId == id) return Active[i];
            return null;
        }
    }
}
