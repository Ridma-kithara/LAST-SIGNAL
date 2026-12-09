using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LastSignal.Data;
using LastSignal.Survival;
using UnityEditor;
using UnityEngine;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// D23 campaign authoring. Reads the generated D23MissionTable (which is
    /// itself parsed from the approved Story Bible §H.2-§H.6) and writes real
    /// MissionDefinition and ObjectiveDefinition assets for M7-M30, then wires
    /// the complete M1-M30 chain into the Phase 7A catalogue.
    ///
    /// The table is canon data; this builder only adds runtime plumbing: a
    /// globally unique objective id, an event key, save point, reward flag and
    /// dependency. Wording, titles, locations and durations are not invented.
    /// </summary>
    public static class D23ContentBuilder
    {
        public const string DataRoot = "Assets/_Project/Data";
        public const string CatalogPath =
            "Assets/_Project/Resources/Phase7A/Phase7AContentCatalog.asset";
        public const string Phase6CatalogPath =
            "Assets/_Project/Data/Items/Phase6ContentCatalog.asset";
        public const string EvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/" +
            "Documentation/04_Audit/Evidence/D23";

        [MenuItem("LAST SIGNAL/D23 - Author Campaign Content")]
        public static void BuildAll()
        {
            EnsureFolder(DataRoot + "/Missions");
            EnsureFolder(DataRoot + "/Objectives");
            Directory.CreateDirectory(EvidenceDir);

            Phase6ContentCatalog items = RefreshItems();
            Phase7AContentCatalog catalog = AssetDatabase.LoadAssetAtPath<Phase7AContentCatalog>(
                CatalogPath);
            if (catalog == null)
                throw new InvalidOperationException("Phase 7A content catalogue is missing.");

            var missions = new List<MissionDefinition>();
            for (int i = 1; i <= 6; i++)
            {
                MissionDefinition legacy = AssetDatabase.LoadAssetAtPath<MissionDefinition>(
                    DataRoot + "/Missions/MIS_M" + i + ".asset");
                if (legacy == null)
                    throw new InvalidOperationException("M" + i + " mission is missing.");
                missions.Add(legacy);
            }

            for (int i = 0; i < D23MissionTable.Missions.Count; i++)
                missions.Add(BuildMission(D23MissionTable.Missions[i], i));

            // Chain M1 -> ... -> M30. M1 stays the startup mission; every other
            // mission becomes playable and auto-starts when its predecessor ends.
            for (int i = 0; i < missions.Count; i++)
            {
                MissionDefinition mission = missions[i];
                mission.playable = true;
                mission.startUnlocked = i == 0;
                string next = i + 1 < missions.Count ? missions[i + 1].id : "";
                mission.autoStartMissionId = next;
                if (mission.dependencies == null)
                    mission.dependencies = new List<string>();
                if (i > 0 && !mission.dependencies.Contains(missions[i - 1].id))
                    mission.dependencies.Insert(0, missions[i - 1].id);
                if (mission.tags == null) mission.tags = new List<string>();
                if (!mission.tags.Contains("d23-campaign"))
                    mission.tags.Add("d23-campaign");
                EditorUtility.SetDirty(mission);
            }

            catalog.startupMissionId = "M1";
            catalog.items = items;
            catalog.missions = missions;
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            List<ContentValidationIssue> issues = ContentValidator.Validate(catalog);
            int errors = 0;
            for (int i = 0; i < issues.Count; i++)
            {
                if (issues[i].isError)
                {
                    errors++;
                    Debug.LogError("[D23] " + issues[i]);
                }
                else
                {
                    Debug.LogWarning("[D23] " + issues[i]);
                }
            }

            int objectives = 0;
            for (int i = 0; i < missions.Count; i++)
                objectives += missions[i].objectives != null ? missions[i].objectives.Count : 0;

            WriteManifest(missions, objectives, issues.Count, errors);
            Debug.Log("[D23] Authored " + missions.Count + " playable missions and " +
                      objectives + " objectives; validation errors=" + errors + ".");
            if (errors > 0)
                throw new InvalidOperationException(
                    "D23 content validation failed with " + errors + " error(s).");
        }

        private static MissionDefinition BuildMission(D23MissionTable.MissionRow row,
            int index)
        {
            MissionDefinition mission = LoadOrCreate<MissionDefinition>(
                DataRoot + "/Missions/MIS_" + row.id + ".asset");
            mission.id = row.id;
            mission.title = row.title;
            mission.act = row.act;
            mission.regionId = row.regionId;
            mission.estimatedMinutes = row.minutes;
            mission.summary = row.summary;
            mission.location = row.location;
            mission.canonSource = "Story Bible v1.5 §H." + (row.act) + " " + row.id;
            mission.playable = true;
            mission.startUnlocked = false;
            mission.objectives = new List<ObjectiveDefinition>();
            mission.triggers = new List<MissionTriggerDefinition>();
            mission.dependencies = new List<string>();
            mission.savePoints = new List<SavePointDefinition>
            {
                new SavePointDefinition
                {
                    id = "SP_" + row.id,
                    label = row.location,
                    autosave = true
                }
            };
            mission.testCaseIds = new List<string>
            {
                "D23_Mission_" + row.id + "_Playable",
                "D23_Mission_" + row.id + "_SaveLoad"
            };
            mission.dialogue = null;
            mission.rewards = new List<MissionRewardDefinition>
            {
                new MissionRewardDefinition
                {
                    flag = "d23." + row.id.ToLowerInvariant() + ".complete",
                    amount = 1
                }
            };
            mission.tags = new List<string>
            {
                "act-" + row.act,
                "d23-campaign"
            };

            for (int i = 0; i < row.objectives.Count; i++)
            {
                D23MissionTable.ObjectiveRow definition = row.objectives[i];
                string objectiveId = row.id + "_" + definition.id;
                ObjectiveDefinition objective = LoadOrCreate<ObjectiveDefinition>(
                    DataRoot + "/Objectives/OBJ_" + objectiveId + ".asset");
                objective.id = objectiveId;
                objective.text = definition.text;
                objective.type = ObjectiveType.Event;
                objective.target = EventKey(row.id, definition.id);
                objective.optional = definition.optional;
                objective.completion = "on-event";
                objective.markerId = "";
                objective.requiredTool = "";
                objective.canonSource = "Story Bible v1.5 §H." + row.act + " " + row.id;
                EditorUtility.SetDirty(objective);
                mission.objectives.Add(objective);
            }

            // One objective-completion trigger per objective keeps the mission
            // asset self-describing: the runtime can also be driven from the
            // content catalogue without the world scene.
            for (int i = 0; i < row.objectives.Count; i++)
            {
                D23MissionTable.ObjectiveRow definition = row.objectives[i];
                string objectiveId = row.id + "_" + definition.id;
                mission.triggers.Add(new MissionTriggerDefinition
                {
                    id = "TR_" + objectiveId,
                    type = MissionTriggerType.OnFlag,
                    target = EventKey(row.id, definition.id),
                    effect = MissionTriggerEffect.CompleteObjective,
                    effectTarget = objectiveId,
                    repeatable = false
                });
            }

            EditorUtility.SetDirty(mission);
            return mission;
        }

        public static string EventKey(string missionId, string objectiveRowId)
        {
            return "D23:" + missionId + ":" + objectiveRowId;
        }

        private static Phase6ContentCatalog RefreshItems()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<Phase6ContentCatalog>(
                Phase6CatalogPath);
            if (catalog == null)
                throw new InvalidOperationException(
                    "Phase 6 item catalogue is missing at " + Phase6CatalogPath);
            catalog.items = Phase6Content.BuildItems();
            if (catalog.recipes == null || catalog.recipes.Count == 0)
                catalog.recipes = Phase6Content.BuildRecipes();
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        private static void WriteManifest(List<MissionDefinition> missions,
            int objectives, int issues, int errors)
        {
            var json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"phase\": \"D23\",\n");
            json.Append("  \"source\": \"Story Bible v1.5 §H.2-§H.6\",\n");
            json.Append("  \"missions\": ").Append(missions.Count).Append(",\n");
            json.Append("  \"objectives\": ").Append(objectives).Append(",\n");
            json.Append("  \"validation_issues\": ").Append(issues).Append(",\n");
            json.Append("  \"validation_errors\": ").Append(errors).Append(",\n");
            json.Append("  \"mission_rows\": [\n");
            for (int i = 0; i < missions.Count; i++)
            {
                MissionDefinition mission = missions[i];
                json.Append("    {\"id\":\"").Append(mission.id)
                    .Append("\",\"title\":\"").Append(Escape(mission.title))
                    .Append("\",\"act\":").Append(mission.act)
                    .Append(",\"region\":\"").Append(mission.regionId)
                    .Append("\",\"minutes\":").Append(mission.estimatedMinutes)
                    .Append(",\"objectives\":")
                    .Append(mission.objectives != null ? mission.objectives.Count : 0)
                    .Append(",\"autoStart\":\"").Append(mission.autoStartMissionId)
                    .Append("\",\"playable\":").Append(mission.playable ? "true" : "false")
                    .Append("}").Append(i + 1 < missions.Count ? "," : "").Append("\n");
            }
            json.Append("  ]\n}");
            File.WriteAllText(EvidenceDir + "/D23_CAMPAIGN_CONTENT_MANIFEST.json",
                json.ToString());
        }

        private static string Escape(string value)
        {
            return (value ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            string leaf = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
