namespace LastSignal.Core
{
    /// <summary>
    /// Small contract implemented by the UI HUD. Gameplay depends on this
    /// interface, never on the UI assembly or a concrete HUD component.
    /// </summary>
    public interface IInteractionHud
    {
        void SetPrompt(string text, bool visible);
        void SetTargetAvailable(bool available);
        void ShowToast(string message, float seconds = 2.2f);
        void SetState(string message);
    }
}
