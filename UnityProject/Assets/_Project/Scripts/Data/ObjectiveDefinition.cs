using UnityEngine;

namespace LastSignal.Data
{
    public enum ObjectiveType
    {
        Event,
        Item,
        Interact,
        Location,
        Dialogue,
        Combat,
        Timer,
        Flag
    }

    /// <summary>
    /// Production Bible §L.4.1 objective asset. The objective carries the
    /// completion contract; MissionService keeps the per-playthrough state in
    /// the save file, never on the asset.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Data/Objective", fileName = "OBJ_")]
    public sealed class ObjectiveDefinition : ScriptableObject
    {
        public string id = "";
        [TextArea(2, 4)] public string text = "";
        public ObjectiveType type = ObjectiveType.Event;
        public string target = "";
        public bool optional;
        public string completion = "manual";
        public string markerId = "";
        public string requiredTool = "";
        public string canonSource = "";
    }
}
