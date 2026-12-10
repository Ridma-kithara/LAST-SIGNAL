namespace LastSignal.Core
{
    /// <summary>
    /// Global gameplay-input gate. The loading screen raises it so a keypress
    /// during the asynchronous load cannot move the player or start combat
    /// before restoration completes. Cinematics keep their own control gate.
    /// </summary>
    public static class GameInput
    {
        public static bool Blocked { get; set; }
    }
}
