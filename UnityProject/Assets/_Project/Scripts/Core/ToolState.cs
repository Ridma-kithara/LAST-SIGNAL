using System;
using System.Collections.Generic;

namespace LastSignal.Survival
{
    /// <summary>
    /// Persistent condition of a carried tool. Condition is gameplay state, not
    /// an asset field: the multitool asset describes what the tool can do, while
    /// this snapshot records how worn the player's instance is.
    /// </summary>
    [Serializable]
    public sealed class ToolState
    {
        public string toolId = "";
        public float condition = 100f;
        public bool equipped;
        public string selectedFunction = "";
    }

    [Serializable]
    public sealed class ToolSnapshot
    {
        public List<ToolState> tools = new List<ToolState>();
    }
}
