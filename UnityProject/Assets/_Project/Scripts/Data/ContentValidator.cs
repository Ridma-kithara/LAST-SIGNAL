using System;
using System.Collections.Generic;
using LastSignal.Survival;

namespace LastSignal.Data
{
    public sealed class ContentValidationIssue
    {
        public string category = "";
        public string id = "";
        public string message = "";
        public bool isError = true;

        public override string ToString()
        {
            return (isError ? "ERROR" : "WARN") + " [" + category + "] " + id + ": " + message;
        }
    }

    /// <summary>
    /// Runtime schema validation for the Phase 7A content set. The editor
    /// postprocessor and the CI build guard call the same code, so an asset
    /// cannot pass the authoring UI and fail the build for a different reason.
    /// </summary>
    public static class ContentValidator
    {
        public const int CanonRegionCount = 10;
        public const int FrameSymbols = 64;
        public const int FrameBits = 384;

        public static List<ContentValidationIssue> Validate(Phase7AContentCatalog catalog)
        {
            var issues = new List<ContentValidationIssue>();
            if (catalog == null)
            {
                Error(issues, "catalog", "", "Content catalogue is missing.");
                return issues;
            }

            if (catalog.regions == null)
            {
                Error(issues, "regions", "", "Region catalogue is missing.");
            }
            else
            {
                ValidateRegions(catalog.regions, issues);
            }

            ValidateItems(catalog.items, issues);

            var missionIds = BuildIdSet(catalog.missions, issues, "missions");
            var dialogueIds = BuildIdSet(catalog.dialogueGraphs, issues, "dialogue");
            var enemyIds = BuildIdSet(catalog.enemies, issues, "enemies");
            var encounterIds = BuildIdSet(catalog.encounters, issues, "encounters");
            var frameIds = BuildIdSet(catalog.frames, issues, "frames");

            if (catalog.missions == null || catalog.missions.Count == 0)
                Error(issues, "missions", "", "At least one mission asset is required.");
            if (catalog.dialogueGraphs == null || catalog.dialogueGraphs.Count == 0)
                Error(issues, "dialogue", "", "At least one dialogue graph asset is required.");
            if (catalog.enemies == null || catalog.enemies.Count == 0)
                Error(issues, "enemies", "", "At least one enemy asset is required.");
            if (catalog.encounters == null || catalog.encounters.Count == 0)
                Error(issues, "encounters", "", "At least one encounter asset is required.");
            if (catalog.frames == null || catalog.frames.Count == 0)
                Error(issues, "frames", "", "At least one frame asset is required.");

            var globalIds = new Dictionary<string, string>(StringComparer.Ordinal);
            AddGlobalIds(globalIds, missionIds, "mission", issues);
            AddGlobalIds(globalIds, dialogueIds, "dialogue", issues);
            AddGlobalIds(globalIds, enemyIds, "enemy", issues);
            AddGlobalIds(globalIds, encounterIds, "encounter", issues);
            AddGlobalIds(globalIds, frameIds, "frame", issues);

            if (catalog.missions != null)
            {
                for (int i = 0; i < catalog.missions.Count; i++)
                {
                    MissionDefinition mission = catalog.missions[i];
                    if (mission == null)
                    {
                        Error(issues, "missions", "index " + i, "Mission entry is null.");
                        continue;
                    }
                    ValidateMission(mission, catalog.regions, missionIds, catalog.items,
                        dialogueIds, globalIds, issues);
                }
            }

            if (catalog.dialogueGraphs != null)
            {
                for (int i = 0; i < catalog.dialogueGraphs.Count; i++)
                {
                    DialogueGraph graph = catalog.dialogueGraphs[i];
                    if (graph == null)
                    {
                        Error(issues, "dialogue", "index " + i, "Dialogue entry is null.");
                        continue;
                    }
                    ValidateDialogue(graph, issues);
                }
            }

            if (catalog.enemies != null)
            {
                for (int i = 0; i < catalog.enemies.Count; i++)
                {
                    EnemyDefinition enemy = catalog.enemies[i];
                    if (enemy == null)
                    {
                        Error(issues, "enemies", "index " + i, "Enemy entry is null.");
                        continue;
                    }
                    ValidateEnemy(enemy, catalog.items, issues);
                }
            }

            if (catalog.encounters != null)
            {
                for (int i = 0; i < catalog.encounters.Count; i++)
                {
                    EncounterDefinition encounter = catalog.encounters[i];
                    if (encounter == null)
                    {
                        Error(issues, "encounters", "index " + i, "Encounter entry is null.");
                        continue;
                    }
                    ValidateEncounter(encounter, catalog.regions, enemyIds, missionIds,
                        issues);
                }
            }

            if (catalog.frames != null)
            {
                for (int i = 0; i < catalog.frames.Count; i++)
                {
                    FrameDefinition frame = catalog.frames[i];
                    if (frame == null)
                    {
                        Error(issues, "frames", "index " + i, "Frame entry is null.");
                        continue;
                    }
                    ValidateFrame(frame, issues);
                }
            }

            if (string.IsNullOrEmpty(catalog.startupMissionId))
            {
                Error(issues, "catalog", "", "startupMissionId is empty.");
            }
            else if (!missionIds.Contains(catalog.startupMissionId))
            {
                Error(issues, "catalog", catalog.startupMissionId,
                    "startupMissionId does not resolve to a mission asset.");
            }
            else if (catalog.FindMission(catalog.startupMissionId) != null &&
                     !catalog.FindMission(catalog.startupMissionId).playable)
            {
                Error(issues, "catalog", catalog.startupMissionId,
                    "startupMissionId must reference a playable mission.");
            }

            return issues;
        }

        public static bool HasErrors(List<ContentValidationIssue> issues)
        {
            if (issues == null) return false;
            for (int i = 0; i < issues.Count; i++)
                if (issues[i] != null && issues[i].isError) return true;
            return false;
        }

        public static List<ContentValidationIssue> ValidateMission(
            MissionDefinition mission, RegionCatalog regions, ICollection<string> missionIds,
            Phase6ContentCatalog items, ICollection<string> dialogueIds,
            Dictionary<string, string> globalIds, List<ContentValidationIssue> issues)
        {
            if (mission == null)
            {
                Error(issues, "missions", "", "Mission is null.");
                return issues;
            }

            string id = mission.id;
            if (string.IsNullOrEmpty(id))
                Error(issues, "missions", "", "Mission id is empty.");
            if (string.IsNullOrEmpty(mission.title))
                Error(issues, "missions", id, "Mission title is empty.");
            if (mission.act <= 0)
                Error(issues, "missions", id, "Mission act must be positive.");
            if (mission.estimatedMinutes <= 0)
                Error(issues, "missions", id, "Mission duration must be present and positive.");
            if (string.IsNullOrEmpty(mission.regionId) ||
                (regions != null && !regions.Contains(mission.regionId)))
                Error(issues, "missions", id,
                    "Mission region does not resolve: " + mission.regionId);
            if (mission.objectives == null || mission.objectives.Count == 0)
                Error(issues, "missions", id, "Mission has no objectives.");
            if (mission.testCaseIds == null || mission.testCaseIds.Count == 0)
                Error(issues, "missions", id, "Mission has no test case ids.");
            if (mission.dependencies == null) mission.dependencies = new List<string>();
            for (int i = 0; i < mission.dependencies.Count; i++)
            {
                string dependency = mission.dependencies[i];
                if (string.IsNullOrEmpty(dependency))
                    Error(issues, "missions", id, "Mission has an empty dependency.");
                else if (dependency == id)
                    Error(issues, "missions", id, "Mission cannot depend on itself.");
                else if (!missionIds.Contains(dependency))
                    Error(issues, "missions", id,
                        "Dependency does not resolve: " + dependency);
            }

            if (!string.IsNullOrEmpty(mission.autoStartMissionId) &&
                !missionIds.Contains(mission.autoStartMissionId))
                Error(issues, "missions", id,
                    "autoStartMissionId does not resolve: " + mission.autoStartMissionId);
            if (mission.autoStartMissionId == id)
                Error(issues, "missions", id, "Mission cannot auto-start itself.");

            var objectiveIds = new HashSet<string>(StringComparer.Ordinal);
            if (mission.objectives != null)
            {
                int primaryCount = 0;
                for (int i = 0; i < mission.objectives.Count; i++)
                {
                    ObjectiveDefinition objective = mission.objectives[i];
                    if (objective == null)
                    {
                        Error(issues, "objectives", id, "Objective entry " + i + " is null.");
                        continue;
                    }
                    if (string.IsNullOrEmpty(objective.id))
                        Error(issues, "objectives", id, "Objective id is empty.");
                    else if (!objectiveIds.Add(objective.id))
                        Error(issues, "objectives", id,
                            "Duplicate objective id in mission: " + objective.id);
                    else
                        AddGlobal(globalIds, objective.id, "objective", issues);

                    if (string.IsNullOrEmpty(objective.text))
                        Error(issues, "objectives", objective.id, "Objective text is empty.");
                    if (string.IsNullOrEmpty(objective.target))
                        Error(issues, "objectives", objective.id,
                            "Objective target is empty for type " + objective.type + ".");
                    if (!objective.optional) primaryCount++;
                    if (!string.IsNullOrEmpty(objective.requiredTool) &&
                        (items == null || items.items == null ||
                         items.items.Find(item => item != null &&
                                                  item.id == objective.requiredTool) == null))
                        Error(issues, "objectives", objective.id,
                            "requiredTool does not resolve to an item: " +
                            objective.requiredTool);
                }
                if (primaryCount == 0)
                    Error(issues, "missions", id, "Mission has no primary objective.");
            }

            if (mission.savePoints != null)
            {
                var savePointIds = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < mission.savePoints.Count; i++)
                {
                    SavePointDefinition savePoint = mission.savePoints[i];
                    if (savePoint == null || string.IsNullOrEmpty(savePoint.id))
                    {
                        Error(issues, "missions", id, "Save point id is empty.");
                        continue;
                    }
                    if (!savePointIds.Add(savePoint.id))
                        Error(issues, "missions", id,
                            "Duplicate save point id: " + savePoint.id);
                }
            }

            if (mission.triggers != null)
            {
                var triggerIds = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < mission.triggers.Count; i++)
                {
                    MissionTriggerDefinition trigger = mission.triggers[i];
                    if (trigger == null || string.IsNullOrEmpty(trigger.id))
                    {
                        Error(issues, "triggers", id, "Trigger id is empty.");
                        continue;
                    }
                    if (!triggerIds.Add(trigger.id))
                        Error(issues, "triggers", id,
                            "Duplicate trigger id: " + trigger.id);
                    if (string.IsNullOrEmpty(trigger.target))
                        Error(issues, "triggers", trigger.id, "Trigger target is empty.");
                    if (trigger.type == MissionTriggerType.OnTimer &&
                        trigger.timerSeconds <= 0f)
                        Error(issues, "triggers", trigger.id,
                            "OnTimer trigger must have a positive timer.");
                    if (trigger.effect == MissionTriggerEffect.CompleteObjective &&
                        !objectiveIds.Contains(trigger.effectTarget))
                        Error(issues, "triggers", trigger.id,
                            "CompleteObjective effect does not resolve: " +
                            trigger.effectTarget);
                    if ((trigger.effect == MissionTriggerEffect.UnlockMission ||
                         trigger.effect == MissionTriggerEffect.StartMission) &&
                        !missionIds.Contains(trigger.effectTarget))
                        Error(issues, "triggers", trigger.id,
                            "Mission effect does not resolve: " + trigger.effectTarget);
                    if ((trigger.effect == MissionTriggerEffect.SetFlag ||
                         trigger.effect == MissionTriggerEffect.SaveCheckpoint) &&
                        string.IsNullOrEmpty(trigger.effectTarget))
                        Error(issues, "triggers", trigger.id,
                            "Trigger effect target is empty.");
                }
            }

            if (mission.rewards != null)
            {
                for (int i = 0; i < mission.rewards.Count; i++)
                {
                    MissionRewardDefinition reward = mission.rewards[i];
                    if (reward == null)
                    {
                        Error(issues, "rewards", id, "Reward entry is null.");
                        continue;
                    }
                    if (!string.IsNullOrEmpty(reward.itemId) &&
                        (items == null || items.items == null ||
                         items.items.Find(item => item != null &&
                                                  item.id == reward.itemId) == null))
                        Error(issues, "rewards", id,
                            "Reward item does not resolve: " + reward.itemId);
                    if (reward.amount <= 0)
                        Error(issues, "rewards", id, "Reward amount must be positive.");
                    if (!string.IsNullOrEmpty(reward.unlockMissionId) &&
                        !missionIds.Contains(reward.unlockMissionId))
                        Error(issues, "rewards", id,
                            "Reward unlock does not resolve: " + reward.unlockMissionId);
                    if (reward.trustDelta != 0 && string.IsNullOrEmpty(reward.factionId))
                        Error(issues, "rewards", id,
                            "Trust reward needs a faction id.");
                }
            }

            if (mission.dialogue != null)
            {
                if (string.IsNullOrEmpty(mission.dialogue.id))
                    Error(issues, "missions", id, "Mission dialogue has no id.");
                else if (!dialogueIds.Contains(mission.dialogue.id))
                    Error(issues, "missions", id,
                        "Mission dialogue does not resolve: " + mission.dialogue.id);
            }

            return issues;
        }

        public static void ValidateDialogue(DialogueGraph graph,
            List<ContentValidationIssue> issues)
        {
            if (graph == null) return;
            if (string.IsNullOrEmpty(graph.id))
                Error(issues, "dialogue", "", "Dialogue id is empty.");
            if (graph.nodes == null || graph.nodes.Count == 0)
            {
                Error(issues, "dialogue", graph.id, "Dialogue has no nodes.");
                return;
            }

            var nodeIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < graph.nodes.Count; i++)
            {
                DialogueNodeDefinition node = graph.nodes[i];
                if (node == null)
                {
                    Error(issues, "dialogue", graph.id, "Node entry " + i + " is null.");
                    continue;
                }
                if (string.IsNullOrEmpty(node.id))
                    Error(issues, "dialogue", graph.id, "Node id is empty.");
                else if (!nodeIds.Add(node.id))
                    Error(issues, "dialogue", graph.id, "Duplicate node id: " + node.id);
            }

            var choiceIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < graph.nodes.Count; i++)
            {
                DialogueNodeDefinition node = graph.nodes[i];
                if (node == null) continue;
                if (string.IsNullOrEmpty(node.speaker))
                    Error(issues, "dialogue", node.id, "Node speaker is empty.");
                if (string.IsNullOrEmpty(node.text))
                    Error(issues, "dialogue", node.id, "Node text is empty.");

                if (node.conditions != null)
                    for (int c = 0; c < node.conditions.Count; c++)
                        if (node.conditions[c] == null ||
                            string.IsNullOrEmpty(node.conditions[c].key))
                            Error(issues, "dialogue", node.id,
                                "Node condition key is empty.");
                if (node.effects != null)
                    for (int e = 0; e < node.effects.Count; e++)
                        if (node.effects[e] == null ||
                            string.IsNullOrEmpty(node.effects[e].key))
                            Error(issues, "dialogue", node.id,
                                "Node effect key is empty.");

                if (node.choices != null)
                {
                    for (int c = 0; c < node.choices.Count; c++)
                    {
                        DialogueChoiceDefinition choice = node.choices[c];
                        if (choice == null)
                        {
                            Error(issues, "dialogue", node.id,
                                "Choice entry " + c + " is null.");
                            continue;
                        }
                        if (string.IsNullOrEmpty(choice.id))
                            Error(issues, "dialogue", node.id, "Choice id is empty.");
                        else if (!choiceIds.Add(choice.id))
                            Error(issues, "dialogue", node.id,
                                "Duplicate choice id: " + choice.id);
                        if (string.IsNullOrEmpty(choice.text))
                            Error(issues, "dialogue", choice.id,
                                "Choice text is empty.");
                        if (!string.IsNullOrEmpty(choice.nextNodeId) &&
                            !nodeIds.Contains(choice.nextNodeId))
                            Error(issues, "dialogue", choice.id,
                                "Choice next node does not resolve: " +
                                choice.nextNodeId);
                        if (choice.conditions != null)
                            for (int k = 0; k < choice.conditions.Count; k++)
                                if (choice.conditions[k] == null ||
                                    string.IsNullOrEmpty(choice.conditions[k].key))
                                    Error(issues, "dialogue", choice.id,
                                        "Choice condition key is empty.");
                        if (choice.effects != null)
                            for (int k = 0; k < choice.effects.Count; k++)
                                if (choice.effects[k] == null ||
                                    string.IsNullOrEmpty(choice.effects[k].key))
                                    Error(issues, "dialogue", choice.id,
                                        "Choice effect key is empty.");
                    }
                }

                if (!string.IsNullOrEmpty(node.nextNodeId) &&
                    !nodeIds.Contains(node.nextNodeId))
                    Error(issues, "dialogue", node.id,
                        "Node next node does not resolve: " + node.nextNodeId);
            }
        }

        public static void ValidateEnemy(EnemyDefinition enemy,
            Phase6ContentCatalog items, List<ContentValidationIssue> issues)
        {
            if (enemy == null) return;
            if (string.IsNullOrEmpty(enemy.id))
                Error(issues, "enemies", "", "Enemy id is empty.");
            if (string.IsNullOrEmpty(enemy.displayName))
                Error(issues, "enemies", enemy.id, "Enemy display name is empty.");
            if (string.IsNullOrEmpty(enemy.factionId))
                Error(issues, "enemies", enemy.id, "Enemy faction id is empty.");
            if (enemy.stats == null)
                Error(issues, "enemies", enemy.id, "Enemy stats block is missing.");
            else
            {
                if (enemy.stats.maxHealth <= 0f)
                    Error(issues, "enemies", enemy.id, "Enemy max health must be positive.");
                if (enemy.stats.speed < 0f)
                    Error(issues, "enemies", enemy.id, "Enemy speed cannot be negative.");
            }
            if (enemy.perception == null)
                Error(issues, "enemies", enemy.id, "Enemy perception block is missing.");
            else
            {
                if (enemy.perception.sightRange < 0f ||
                    enemy.perception.hearingRange < 0f)
                    Error(issues, "enemies", enemy.id,
                        "Enemy perception ranges cannot be negative.");
                if (enemy.perception.fieldOfView < 0f ||
                    enemy.perception.fieldOfView > 360f)
                    Error(issues, "enemies", enemy.id,
                        "Enemy field of view must be 0-360.");
            }
            if (enemy.behaviour == null)
                Error(issues, "enemies", enemy.id, "Enemy behaviour block is missing.");
            else if (string.IsNullOrEmpty(enemy.behaviour.archetype) ||
                     string.IsNullOrEmpty(enemy.behaviour.combatStyle))
                Error(issues, "enemies", enemy.id,
                    "Enemy behaviour archetype and combat style are required.");

            if (enemy.loot != null)
            {
                for (int i = 0; i < enemy.loot.Count; i++)
                {
                    LootEntry loot = enemy.loot[i];
                    if (loot == null) continue;
                    if (!string.IsNullOrEmpty(loot.itemId) &&
                        (items == null || items.items == null ||
                         items.items.Find(item => item != null &&
                                                  item.id == loot.itemId) == null))
                        Error(issues, "enemies", enemy.id,
                            "Loot item does not resolve: " + loot.itemId);
                    if (loot.amount <= 0)
                        Error(issues, "enemies", enemy.id,
                            "Loot amount must be positive.");
                    if (loot.chance < 0f || loot.chance > 1f)
                        Error(issues, "enemies", enemy.id,
                            "Loot chance must be 0-1.");
                }
            }
        }

        public static void ValidateEncounter(EncounterDefinition encounter,
            RegionCatalog regions, ICollection<string> enemyIds,
            ICollection<string> missionIds, List<ContentValidationIssue> issues)
        {
            if (encounter == null) return;
            if (string.IsNullOrEmpty(encounter.id))
                Error(issues, "encounters", "", "Encounter id is empty.");
            if (string.IsNullOrEmpty(encounter.displayName))
                Error(issues, "encounters", encounter.id,
                    "Encounter display name is empty.");
            if (string.IsNullOrEmpty(encounter.regionId) ||
                (regions != null && !regions.Contains(encounter.regionId)))
                Error(issues, "encounters", encounter.id,
                    "Encounter region does not resolve: " + encounter.regionId);
            if (string.IsNullOrEmpty(encounter.exitCondition))
                Error(issues, "encounters", encounter.id,
                    "Encounter exit condition is empty.");
            if (encounter.spawns == null || encounter.spawns.Count == 0)
                Error(issues, "encounters", encounter.id, "Encounter has no spawns.");
            else
                ValidateSpawns(encounter.id, encounter.spawns, enemyIds, issues);

            if (encounter.waves != null)
            {
                var waveIds = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < encounter.waves.Count; i++)
                {
                    EncounterWave wave = encounter.waves[i];
                    if (wave == null || string.IsNullOrEmpty(wave.id))
                    {
                        Error(issues, "encounters", encounter.id,
                            "Encounter wave id is empty.");
                        continue;
                    }
                    if (!waveIds.Add(wave.id))
                        Error(issues, "encounters", encounter.id,
                            "Duplicate wave id: " + wave.id);
                    if (wave.spawns == null || wave.spawns.Count == 0)
                        Error(issues, "encounters", wave.id,
                            "Encounter wave has no spawns.");
                    else
                        ValidateSpawns(wave.id, wave.spawns, enemyIds, issues);
                }
            }

            if (encounter.triggers != null)
            {
                for (int i = 0; i < encounter.triggers.Count; i++)
                {
                    MissionTriggerDefinition trigger = encounter.triggers[i];
                    if (trigger == null || string.IsNullOrEmpty(trigger.id))
                        Error(issues, "encounters", encounter.id,
                            "Encounter trigger id is empty.");
                    else if (string.IsNullOrEmpty(trigger.target))
                        Error(issues, "encounters", trigger.id,
                            "Encounter trigger target is empty.");
                    else if ((trigger.effect == MissionTriggerEffect.UnlockMission ||
                              trigger.effect == MissionTriggerEffect.StartMission) &&
                             !missionIds.Contains(trigger.effectTarget))
                        Error(issues, "encounters", trigger.id,
                            "Encounter trigger mission does not resolve: " +
                            trigger.effectTarget);
                }
            }
        }

        public static void ValidateFrame(FrameDefinition frame,
            List<ContentValidationIssue> issues)
        {
            if (frame == null) return;
            if (string.IsNullOrEmpty(frame.id))
                Error(issues, "frames", "", "Frame id is empty.");
            if (string.IsNullOrEmpty(frame.displayName))
                Error(issues, "frames", frame.id, "Frame display name is empty.");
            if (string.IsNullOrEmpty(frame.frameTypeCode))
                Error(issues, "frames", frame.id, "Frame type code is empty.");
            if (frame.symbolCount != FrameSymbols)
                Error(issues, "frames", frame.id,
                    "Frame symbolCount must be " + FrameSymbols + ".");
            if (frame.bitCount != FrameBits)
                Error(issues, "frames", frame.id,
                    "Frame bitCount must be " + FrameBits + ".");
            if (frame.fields == null || frame.fields.Count == 0)
            {
                Error(issues, "frames", frame.id, "Frame has no field layout.");
            }
            else
            {
                var names = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < frame.fields.Count; i++)
                {
                    FrameField field = frame.fields[i];
                    if (field == null)
                    {
                        Error(issues, "frames", frame.id, "Frame field is null.");
                        continue;
                    }
                    if (string.IsNullOrEmpty(field.name))
                        Error(issues, "frames", frame.id, "Frame field name is empty.");
                    else if (!names.Add(field.name))
                        Error(issues, "frames", frame.id,
                            "Duplicate frame field name: " + field.name);
                    if (field.symbols <= 0 || field.bits <= 0)
                        Error(issues, "frames", frame.id,
                            "Frame field " + field.name + " must have symbols and bits.");
                }
                if (frame.SymbolTotal != FrameSymbols)
                    Error(issues, "frames", frame.id,
                        "Frame field symbols total " + frame.SymbolTotal +
                        " instead of " + FrameSymbols + ".");
                if (frame.BitTotal != FrameBits)
                    Error(issues, "frames", frame.id,
                        "Frame field bits total " + frame.BitTotal +
                        " instead of " + FrameBits + ".");
            }
            if (frame.demand <= 0)
                Error(issues, "frames", frame.id, "Frame demand must be positive.");
            if (frame.gates == null || frame.gates.Count == 0)
                Error(issues, "frames", frame.id, "Frame has no ending gates.");
            else
            {
                var gateIds = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < frame.gates.Count; i++)
                {
                    FrameGate gate = frame.gates[i];
                    if (gate == null || string.IsNullOrEmpty(gate.id))
                    {
                        Error(issues, "frames", frame.id, "Frame gate id is empty.");
                        continue;
                    }
                    if (!gateIds.Add(gate.id))
                        Error(issues, "frames", frame.id,
                            "Duplicate frame gate id: " + gate.id);
                    if (string.IsNullOrEmpty(gate.description) ||
                        string.IsNullOrEmpty(gate.condition))
                        Error(issues, "frames", gate.id,
                            "Frame gate description and condition are required.");
                }
            }
        }

        private static void ValidateRegions(RegionCatalog catalog,
            List<ContentValidationIssue> issues)
        {
            if (catalog.regions == null || catalog.regions.Count == 0)
            {
                Error(issues, "regions", "", "Region catalogue is empty.");
                return;
            }
            if (catalog.regions.Count != CanonRegionCount)
                Error(issues, "regions", "",
                    "Canon region count is " + CanonRegionCount + "; found " +
                    catalog.regions.Count + ".");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < catalog.regions.Count; i++)
            {
                RegionDefinition region = catalog.regions[i];
                if (region == null || string.IsNullOrEmpty(region.id))
                {
                    Error(issues, "regions", "", "Region id is empty.");
                    continue;
                }
                if (!ids.Add(region.id))
                    Error(issues, "regions", region.id, "Duplicate region id.");
                if (string.IsNullOrEmpty(region.displayName))
                    Error(issues, "regions", region.id, "Region display name is empty.");
            }
        }

        private static void ValidateItems(Phase6ContentCatalog items,
            List<ContentValidationIssue> issues)
        {
            if (items == null)
            {
                Error(issues, "items", "", "Item catalogue is missing.");
                return;
            }
            if (items.items == null || items.items.Count == 0)
            {
                Error(issues, "items", "", "Item catalogue is empty.");
                return;
            }
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < items.items.Count; i++)
            {
                ItemDefinition item = items.items[i];
                if (item == null)
                {
                    Error(issues, "items", "index " + i, "Item entry is null.");
                    continue;
                }
                if (string.IsNullOrEmpty(item.id))
                    Error(issues, "items", "", "Item id is empty.");
                else if (!ids.Add(item.id))
                    Error(issues, "items", item.id, "Duplicate item id.");
                if (string.IsNullOrEmpty(item.displayName) ||
                    string.IsNullOrEmpty(item.description))
                    Error(issues, "items", item.id,
                        "Item name and description are required.");
                if (item.maxStack <= 0)
                    Error(issues, "items", item.id, "Item stack cap must be positive.");
                if (item.weight < 0f)
                    Error(issues, "items", item.id, "Item weight cannot be negative.");
            }

            if (items.recipes != null)
            {
                var recipeIds = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < items.recipes.Count; i++)
                {
                    CraftingRecipe recipe = items.recipes[i];
                    if (recipe == null || string.IsNullOrEmpty(recipe.id))
                    {
                        Error(issues, "recipes", "", "Recipe id is empty.");
                        continue;
                    }
                    if (!recipeIds.Add(recipe.id))
                        Error(issues, "recipes", recipe.id, "Duplicate recipe id.");
                    if (!ids.Contains(recipe.outputItemId))
                        Error(issues, "recipes", recipe.id,
                            "Recipe output does not resolve: " + recipe.outputItemId);
                    if (recipe.ingredients == null || recipe.ingredients.Count == 0)
                        Error(issues, "recipes", recipe.id, "Recipe has no ingredients.");
                    else
                    {
                        for (int j = 0; j < recipe.ingredients.Count; j++)
                        {
                            RecipeIngredient ingredient = recipe.ingredients[j];
                            if (ingredient == null || !ids.Contains(ingredient.itemId))
                                Error(issues, "recipes", recipe.id,
                                    "Recipe ingredient does not resolve.");
                            else if (ingredient.amount <= 0)
                                Error(issues, "recipes", recipe.id,
                                    "Recipe ingredient amount must be positive.");
                        }
                    }
                }
            }
        }

        private static void ValidateSpawns(string ownerId, List<EncounterSpawn> spawns,
            ICollection<string> enemyIds, List<ContentValidationIssue> issues)
        {
            for (int i = 0; i < spawns.Count; i++)
            {
                EncounterSpawn spawn = spawns[i];
                if (spawn == null)
                {
                    Error(issues, "encounters", ownerId, "Spawn entry is null.");
                    continue;
                }
                if (!enemyIds.Contains(spawn.enemyId))
                    Error(issues, "encounters", ownerId,
                        "Spawn enemy does not resolve: " + spawn.enemyId);
                if (spawn.count <= 0)
                    Error(issues, "encounters", ownerId,
                        "Spawn count must be positive.");
            }
        }

        private static HashSet<string> BuildIdSet<T>(List<T> list,
            List<ContentValidationIssue> issues, string category) where T : UnityEngine.Object
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            if (list == null) return ids;
            for (int i = 0; i < list.Count; i++)
            {
                T asset = list[i];
                if (asset == null) continue;
                string id = null;
                if (asset is MissionDefinition mission) id = mission.id;
                else if (asset is DialogueGraph dialogue) id = dialogue.id;
                else if (asset is EnemyDefinition enemy) id = enemy.id;
                else if (asset is EncounterDefinition encounter) id = encounter.id;
                else if (asset is FrameDefinition frame) id = frame.id;
                if (string.IsNullOrEmpty(id))
                {
                    Error(issues, category, "index " + i, "Asset id is empty.");
                    continue;
                }
                if (!ids.Add(id))
                    Error(issues, category, id, "Duplicate id.");
            }
            return ids;
        }

        private static void AddGlobalIds(Dictionary<string, string> globalIds,
            HashSet<string> ids, string category, List<ContentValidationIssue> issues)
        {
            foreach (string id in ids)
                AddGlobal(globalIds, id, category, issues);
        }

        private static void AddGlobal(Dictionary<string, string> globalIds, string id,
            string category, List<ContentValidationIssue> issues)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (globalIds.TryGetValue(id, out string existing))
            {
                Error(issues, category, id,
                    "Id collides with " + existing + " content.");
                return;
            }
            globalIds[id] = category;
        }

        private static void Error(List<ContentValidationIssue> issues, string category,
            string id, string message)
        {
            issues.Add(new ContentValidationIssue
            {
                category = category,
                id = id,
                message = message,
                isError = true
            });
        }
    }
}
