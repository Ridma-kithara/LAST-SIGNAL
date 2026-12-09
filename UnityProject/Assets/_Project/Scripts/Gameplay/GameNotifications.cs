using LastSignal.Core;
using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// Compatibility facade over the typed event bus. Gameplay code calls
    /// <see cref="Show"/>; the UI subscribes to <see cref="NotificationEvent"/>.
    /// No UI type is referenced from this assembly.
    /// </summary>
    public static class GameNotifications
    {
        public static void Show(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            GameEventBus.Publish(new NotificationEvent(text));
        }
    }
}
