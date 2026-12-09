using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Data
{
    [Serializable]
    public sealed class DialogueConditionDefinition
    {
        public string key = "";
        public string comparison = "equals";
        public string value = "";
    }

    [Serializable]
    public sealed class DialogueEffectDefinition
    {
        public string key = "";
        public string value = "";
    }

    [Serializable]
    public sealed class DialogueChoiceDefinition
    {
        public string id = "";
        public string text = "";
        public string nextNodeId = "";
        public List<DialogueConditionDefinition> conditions =
            new List<DialogueConditionDefinition>();
        public List<DialogueEffectDefinition> effects =
            new List<DialogueEffectDefinition>();
    }

    [Serializable]
    public sealed class DialogueNodeDefinition
    {
        public string id = "";
        public string speaker = "";
        [TextArea(2, 6)] public string text = "";
        public string nextNodeId = "";
        public string cinematicId = "";
        public List<DialogueChoiceDefinition> choices =
            new List<DialogueChoiceDefinition>();
        public List<DialogueConditionDefinition> conditions =
            new List<DialogueConditionDefinition>();
        public List<DialogueEffectDefinition> effects =
            new List<DialogueEffectDefinition>();
    }

    /// <summary>
    /// Production Bible §L.4.1 dialogue asset. B1 defines and validates the
    /// graph schema; the dialogue runner and UI are the later CHR-22/UAC-11
    /// seam and are not claimed by this batch.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Data/Dialogue Graph", fileName = "DLG_")]
    public sealed class DialogueGraph : ScriptableObject
    {
        public string id = "";
        public string speakerDefault = "";
        public string canonSource = "";
        public List<DialogueNodeDefinition> nodes = new List<DialogueNodeDefinition>();
    }
}
