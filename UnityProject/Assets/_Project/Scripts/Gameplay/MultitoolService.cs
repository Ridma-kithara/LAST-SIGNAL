using System;
using System.Collections.Generic;
using LastSignal.Core;
using LastSignal.Interaction;
using LastSignal.Player;
using UnityEngine;

namespace LastSignal.Survival
{
    public enum MultitoolFunction
    {
        Pry,
        Cut,
        Screw
    }

    public enum ToolConditionBand
    {
        Serviceable,
        Worn,
        Failing,
        Broken
    }

    public enum ToolTargetMaterial
    {
        Wood,
        Cable,
        Fastener,
        MetalPlate,
        Other
    }

    /// <summary>
    /// Canon multitool (Story Bible §I.7): prying, cutting and screwdriving, a
    /// durable first-person tool with a visible condition state. It is a quest
    /// item recovered in M1 and is never purchasable. Condition is per-playthrough
    /// state and is captured by the save schema.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MultitoolService : MonoBehaviour
    {
        public const string ToolId = "multitool";
        public const float MaximumCondition = 100f;

        [Header("Wiring")]
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private MultitoolView view;
        [SerializeField] private Camera viewCamera;

        [Header("State")]
        [SerializeField] private bool owned;
        [SerializeField] private bool equipped;
        [SerializeField] private float condition = MaximumCondition;
        [SerializeField] private MultitoolFunction selectedFunction = MultitoolFunction.Pry;

        [Header("Input")]
        [SerializeField] private bool readPlayerInput = true;
        [SerializeField] private KeyCode equipKey = KeyCode.Alpha4;
        [SerializeField] private KeyCode pryKey = KeyCode.Alpha1;
        [SerializeField] private KeyCode cutKey = KeyCode.Alpha2;
        [SerializeField] private KeyCode screwKey = KeyCode.Alpha3;

        public event Action Changed;
        public event Action<float> ConditionChanged;
        public event Action<bool> EquippedChanged;
        public event Action<MultitoolFunction> FunctionChanged;

        public bool Owned => owned;
        public bool Equipped => equipped;
        public float Condition => condition;
        public float ConditionFraction => Mathf.Clamp01(condition / MaximumCondition);
        public MultitoolFunction SelectedFunction => selectedFunction;
        public MultitoolView View => view;
        public string LastRefusal { get; private set; } = "";

        public ToolConditionBand ConditionBand
        {
            get
            {
                if (condition <= 0f) return ToolConditionBand.Broken;
                if (condition <= 35f) return ToolConditionBand.Failing;
                if (condition <= 70f) return ToolConditionBand.Worn;
                return ToolConditionBand.Serviceable;
            }
        }

        private void Awake()
        {
            if (inventory == null) inventory = GetComponent<PlayerInventory>();
            if (view == null) view = GetComponentInChildren<MultitoolView>(true);
            if (viewCamera == null && Camera.main != null) viewCamera = Camera.main;
            if (inventory != null && inventory.Has(ToolId)) Acquire(false);
            RefreshView();
        }

        private void OnEnable()
        {
            GameEventBus.Subscribe<ItemAddedEvent>(OnItemAdded);
        }

        private void OnDisable()
        {
            GameEventBus.Unsubscribe<ItemAddedEvent>(OnItemAdded);
        }

        private void Update()
        {
            if (!readPlayerInput || !owned) return;
            if (Input.GetKeyDown(equipKey)) Equip(!equipped);
            if (!equipped) return;
            if (Input.GetKeyDown(pryKey)) SelectFunction(MultitoolFunction.Pry);
            else if (Input.GetKeyDown(cutKey)) SelectFunction(MultitoolFunction.Cut);
            else if (Input.GetKeyDown(screwKey)) SelectFunction(MultitoolFunction.Screw);
        }

        private void OnItemAdded(ItemAddedEvent evt)
        {
            if (evt.ItemId == ToolId) Acquire(true);
        }

        /// <summary>Grants the quest item. The pickup path may pass silent=false.</summary>
        public void Acquire(bool announce = true)
        {
            if (owned) return;
            owned = true;
            equipped = true;
            condition = MaximumCondition;
            if (announce)
                GameNotifications.Show("Multitool recovered. Pry, cut and screw functions available.");
            RefreshView();
            EquippedChanged?.Invoke(equipped);
            GameEventBus.Publish(new ToolAcquiredEvent(ToolId));
            GameEventBus.Publish(new ToolEquippedChangedEvent(ToolId, equipped));
            NotifyConditionChanged();
            Changed?.Invoke();
        }

        public bool Equip(bool shouldEquip)
        {
            if (!owned) return false;
            if (equipped == shouldEquip)
            {
                RefreshView();
                return true;
            }
            equipped = shouldEquip;
            RefreshView();
            EquippedChanged?.Invoke(equipped);
            GameEventBus.Publish(new ToolEquippedChangedEvent(ToolId, equipped));
            Changed?.Invoke();
            return true;
        }

        public void SelectFunction(MultitoolFunction function)
        {
            if (!owned) return;
            selectedFunction = function;
            RefreshView();
            FunctionChanged?.Invoke(function);
            GameEventBus.Publish(new ToolFunctionChangedEvent(ToolId, function.ToString()));
            Changed?.Invoke();
        }

        public bool Use(MultitoolFunction function, MultitoolTarget target)
        {
            if (!owned || !equipped || target == null)
            {
                return Refuse("The multitool is not ready.");
            }
            if (target.Complete)
            {
                return Refuse("Already done.");
            }
            if (target.Material == ToolTargetMaterial.MetalPlate)
            {
                return Refuse("The multitool cannot cut sheet metal. Find another way.");
            }
            if (selectedFunction != function)
            {
                return Refuse("Select the " + function.ToString().ToLowerInvariant() +
                              " function first.");
            }
            if (condition <= 0f)
            {
                return Refuse("The multitool is broken. Repair it first.");
            }

            LastRefusal = "";
            float wear = Mathf.Max(0f, target.WearCost);
            condition = Mathf.Max(0f, condition - wear);
            target.Apply(function);
            view?.Play(function);
            view?.SetCondition(condition);
            ConditionChanged?.Invoke(condition);
            GameEventBus.Publish(new ToolConditionChangedEvent(ToolId, condition,
                ConditionBand.ToString()));
            Changed?.Invoke();
            return true;
        }

        public bool TryUseSelected(MultitoolTarget target)
        {
            return Use(selectedFunction, target);
        }

        public void AddWear(float amount)
        {
            if (amount <= 0f) return;
            condition = Mathf.Max(0f, condition - amount);
            view?.SetCondition(condition);
            ConditionChanged?.Invoke(condition);
            GameEventBus.Publish(new ToolConditionChangedEvent(ToolId, condition,
                ConditionBand.ToString()));
            Changed?.Invoke();
        }

        public void Repair(float amount)
        {
            if (amount <= 0f) return;
            condition = Mathf.Min(MaximumCondition, condition + amount);
            view?.SetCondition(condition);
            ConditionChanged?.Invoke(condition);
            GameEventBus.Publish(new ToolConditionChangedEvent(ToolId, condition,
                ConditionBand.ToString()));
            Changed?.Invoke();
        }

        public ToolState Capture()
        {
            return new ToolState
            {
                toolId = ToolId,
                condition = condition,
                equipped = equipped,
                selectedFunction = selectedFunction.ToString()
            };
        }

        public void Restore(ToolState state)
        {
            if (state == null || state.toolId != ToolId) return;
            owned = true;
            condition = Mathf.Clamp(state.condition, 0f, MaximumCondition);
            equipped = state.equipped;
            if (Enum.TryParse(state.selectedFunction, out MultitoolFunction parsed))
                selectedFunction = parsed;
            RefreshView();
            Changed?.Invoke();
        }

        public void Configure(PlayerInventory bag, MultitoolView firstPersonView = null,
            Camera camera = null)
        {
            inventory = bag;
            view = firstPersonView;
            viewCamera = camera;
            if (inventory != null && inventory.Has(ToolId)) Acquire(false);
            RefreshView();
        }

        public void ConfigureForTests(bool startOwned = true, float startCondition = 100f)
        {
            owned = startOwned;
            equipped = false;
            condition = Mathf.Clamp(startCondition, 0f, MaximumCondition);
            selectedFunction = MultitoolFunction.Pry;
            RefreshView();
        }

        public void SetReadPlayerInput(bool read)
        {
            readPlayerInput = read;
        }

        private bool Refuse(string message)
        {
            LastRefusal = message;
            GameNotifications.Show(message);
            return false;
        }

        private void NotifyConditionChanged()
        {
            ConditionChanged?.Invoke(condition);
            GameEventBus.Publish(new ToolConditionChangedEvent(ToolId, condition,
                ConditionBand.ToString()));
        }

        private void RefreshView()
        {
            if (view == null) return;
            view.SetVisible(owned && equipped);
            view.SetCondition(condition);
            view.SetSelectedFunction(selectedFunction);
        }
    }
}
