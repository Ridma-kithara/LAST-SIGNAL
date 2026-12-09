using UnityEngine;

namespace LastSignal.Interaction
{
    /// <summary>
    /// Contract for anything the player can target with the interaction sensor.
    /// Implementations describe their prompt, range, priority and availability.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Prompt data shown when this object is the current target.</summary>
        InteractionPrompt GetPrompt();

        /// <summary>True when the interaction is possible for the supplied interactor.</summary>
        bool CanInteract(GameObject interactor);

        /// <summary>Runs the interaction. Callers should check CanInteract first.</summary>
        void Interact(GameObject interactor);

        /// <summary>Maximum distance from the interactor at which this can be used.</summary>
        float InteractionRange { get; }

        /// <summary>Transform used for distance and facing checks.</summary>
        Transform InteractionTransform { get; }

        /// <summary>Higher values win when several interactables overlap (C.5.3).</summary>
        int Priority { get; }
    }
}
