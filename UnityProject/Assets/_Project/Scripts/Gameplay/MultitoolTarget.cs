using LastSignal.Interaction;
using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// A world object that needs one specific multitool function. It is an
    /// interactable, so the existing sensor and prompt HUD drive it. The target
    /// owns its completion flag in the scene, never in a mission asset.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MultitoolTarget : InteractableBase
    {
        [SerializeField] private string targetId = "";
        [SerializeField] private MultitoolFunction requiredFunction = MultitoolFunction.Pry;
        [SerializeField] private ToolTargetMaterial material = ToolTargetMaterial.Wood;
        [SerializeField, Min(0f)] private float wearCost = 5f;
        [SerializeField] private string eventKey = "";
        [SerializeField] private string successMessage = "";
        [SerializeField] private bool oneShot = true;
        [SerializeField] private bool complete;

        public string TargetId => targetId;
        public MultitoolFunction RequiredFunction => requiredFunction;
        public ToolTargetMaterial Material => material;
        public float WearCost => wearCost;
        public bool Complete => complete;
        public MultitoolFunction LastUsedFunction { get; private set; }
        public string LastRefusal { get; private set; } = "";

        public override InteractionPrompt GetPrompt()
        {
            string verb = requiredFunction == MultitoolFunction.Pry ? "Pry" :
                requiredFunction == MultitoolFunction.Cut ? "Cut" : "Unscrew";
            return new InteractionPrompt(TargetName, verb, HoldDuration);
        }

        public override bool CanInteract(GameObject interactor)
        {
            if (!base.CanInteract(interactor)) return false;
            if (oneShot && complete) return false;
            return true;
        }

        protected override void OnInteract(GameObject interactor)
        {
            MultitoolService tool = interactor != null
                ? interactor.GetComponentInParent<MultitoolService>()
                : null;
            if (tool == null)
            {
                LastRefusal = "A multitool is required.";
                GameNotifications.Show(LastRefusal);
                return;
            }
            if (!tool.Use(requiredFunction, this))
            {
                LastRefusal = string.IsNullOrEmpty(tool.LastRefusal)
                    ? "The multitool could not be used here."
                    : tool.LastRefusal;
                return;
            }
        }

        /// <summary>Called by MultitoolService only after every validation passes.</summary>
        public void Apply(MultitoolFunction function)
        {
            LastUsedFunction = function;
            complete = true;
            if (!string.IsNullOrEmpty(successMessage))
                GameNotifications.Show(successMessage);
            MissionService missions = UnityEngine.Object.FindAnyObjectByType<MissionService>();
            if (missions != null && !string.IsNullOrEmpty(eventKey))
                missions.NotifyEvent(eventKey);
        }

        public void ConfigureForTests(string id, MultitoolFunction function,
            ToolTargetMaterial targetMaterial, float wear, string key = "",
            bool singleUse = true)
        {
            targetId = id;
            requiredFunction = function;
            material = targetMaterial;
            wearCost = Mathf.Max(0f, wear);
            eventKey = key ?? "";
            oneShot = singleUse;
            complete = false;
            LastRefusal = "";
            Configure(string.IsNullOrEmpty(id) ? "target" : id, "Use", 2.5f);
        }

        public void ConfigureTarget(string id, string displayName,
            MultitoolFunction function, ToolTargetMaterial targetMaterial, float wear,
            string key, string message)
        {
            targetId = id;
            requiredFunction = function;
            material = targetMaterial;
            wearCost = Mathf.Max(0f, wear);
            eventKey = key ?? "";
            successMessage = message ?? "";
            oneShot = true;
            complete = false;
            LastRefusal = "";
            string verb = function == MultitoolFunction.Pry ? "Pry" :
                function == MultitoolFunction.Cut ? "Cut" : "Unscrew";
            Configure(displayName, verb, 2.6f, 0f, 3);
        }
    }
}
