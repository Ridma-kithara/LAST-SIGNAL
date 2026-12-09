using System;
using UnityEngine;
using UnityEngine.Events;

namespace LastSignal.Interaction
{
    [Serializable]
    public sealed class InteractionEvent : UnityEvent<GameObject>
    {
    }

    /// <summary>
    /// Minimal concrete interactable used for verification and for props whose
    /// behaviour is currently event-driven. No story events are hard-coded.
    /// </summary>
    public sealed class SimpleInteractable : InteractableBase
    {
        [SerializeField] private InteractionEvent onInteracted = new InteractionEvent();
        [SerializeField] private bool oneShot;

        private int interactionCount;

        public InteractionEvent OnInteracted => onInteracted;
        public int InteractionCount => interactionCount;
        public bool OneShot
        {
            get => oneShot;
            set => oneShot = value;
        }

        protected override void OnInteract(GameObject interactor)
        {
            interactionCount++;
            onInteracted?.Invoke(interactor);
            if (oneShot) Available = false;
        }
    }
}
