using UnityEngine;

namespace LastSignal.Interaction
{
    /// <summary>
    /// Reusable base for interactable components. Subclasses implement only the
    /// effect; prompt data, range, priority and availability live here.
    /// </summary>
    public abstract class InteractableBase : MonoBehaviour, IInteractable
    {
        [Header("Prompt")]
        [SerializeField] private string targetName = "object";
        [SerializeField] private string verb = "Inspect";
        [SerializeField, Min(0f)] private float holdDuration;

        [Header("Range")]
        [SerializeField, Min(0.1f)] private float interactionRange = 2.5f;

        [Header("Selection")]
        [SerializeField] private int priority;
        [SerializeField] private bool available = true;

        public string TargetName => targetName;
        public string Verb => verb;
        public float HoldDuration => holdDuration;
        public float InteractionRange => interactionRange;
        public int Priority => priority;
        public bool Available
        {
            get => available;
            set => available = value;
        }

        public Transform InteractionTransform => transform;

        public virtual InteractionPrompt GetPrompt()
        {
            return new InteractionPrompt(targetName, verb, holdDuration);
        }

        public virtual bool CanInteract(GameObject interactor)
        {
            return isActiveAndEnabled && available;
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            OnInteract(interactor);
        }

        /// <summary>Runs the interaction effect. Only called after CanInteract passes.</summary>
        protected abstract void OnInteract(GameObject interactor);

        /// <summary>
        /// Configures the component from code. Useful for prefab setup, tests and
        /// future mission scripts without exposing serialized fields publicly.
        /// </summary>
        public void Configure(string newTargetName, string newVerb, float newRange,
            float newHoldDuration = 0f, int newPriority = 0)
        {
            targetName = string.IsNullOrWhiteSpace(newTargetName) ? "object" : newTargetName.Trim();
            verb = string.IsNullOrWhiteSpace(newVerb) ? "Inspect" : newVerb.Trim();
            interactionRange = Mathf.Max(0.1f, newRange);
            holdDuration = Mathf.Max(0f, newHoldDuration);
            priority = newPriority;
        }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(targetName)) targetName = "object";
            if (string.IsNullOrWhiteSpace(verb)) verb = "Inspect";
            interactionRange = Mathf.Max(0.1f, interactionRange);
            holdDuration = Mathf.Max(0f, holdDuration);
        }
#endif
    }
}
