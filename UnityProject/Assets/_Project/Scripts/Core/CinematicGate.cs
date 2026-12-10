namespace LastSignal.Core
{
    /// <summary>
    /// Global presentation gate for in-engine cinematics. Gameplay survives
    /// underneath, but narrative, radio, archive, frame and HUD input must not
    /// draw or accept keys while a cinematic owns the screen. The gate is
    /// cleared on every cinematic exit path so a skip cannot leave the game
    /// with invisible UI.
    /// </summary>
    public static class CinematicGate
    {
        public static bool Active { get; set; }
    }
}
