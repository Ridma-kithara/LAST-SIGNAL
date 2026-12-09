using System.Collections.Generic;
using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.Data
{
    /// <summary>
    /// The Phase 7A content registry. Adding a mission, dialogue graph, enemy,
    /// encounter or frame is a data edit: create the asset, add it to this
    /// catalogue, and the runtime and validator see it without a code change.
    /// </summary>
    [CreateAssetMenu(menuName = "LAST SIGNAL/Data/Phase 7A Content Catalog",
        fileName = "Phase7AContentCatalog")]
    public sealed class Phase7AContentCatalog : ScriptableObject
    {
        public string startupMissionId = "";
        public RegionCatalog regions;
        public Phase6ContentCatalog items;
        public List<MissionDefinition> missions = new List<MissionDefinition>();
        public List<DialogueGraph> dialogueGraphs = new List<DialogueGraph>();
        public List<EnemyDefinition> enemies = new List<EnemyDefinition>();
        public List<EncounterDefinition> encounters = new List<EncounterDefinition>();
        public List<FrameDefinition> frames = new List<FrameDefinition>();

        public MissionDefinition FindMission(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < missions.Count; i++)
                if (missions[i] != null && missions[i].id == id) return missions[i];
            return null;
        }

        public DialogueGraph FindDialogue(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < dialogueGraphs.Count; i++)
                if (dialogueGraphs[i] != null && dialogueGraphs[i].id == id)
                    return dialogueGraphs[i];
            return null;
        }
    }
}
