namespace LastSignal.Core
{
    /// <summary>
    /// True while a dialogue or bark owns the lower third. Gameplay and the
    /// Warden patrols read this so nobody swings, fires or dies while the
    /// player is reading a line. Set by <c>DialogueRunner</c>.
    /// </summary>
    public static class DialogueGate
    {
        public static bool Active { get; set; }
    }
}
