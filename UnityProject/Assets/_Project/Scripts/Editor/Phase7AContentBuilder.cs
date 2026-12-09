using System;
using System.Collections.Generic;
using LastSignal.Data;
using LastSignal.Survival;
using UnityEditor;
using UnityEngine;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Authors the Phase 7A B1 content set as ScriptableObject assets. Running
    /// this builder twice updates the existing assets in place, so GUIDs and
    /// scene references survive. The mission runtime only ever reads these
    /// assets; completion state lives in the save file.
    /// </summary>
    public static class Phase7AContentBuilder
    {
        public const string DataRoot = "Assets/_Project/Data";
        public const string ResourcesRoot = "Assets/_Project/Resources/Phase7A";
        public const string CatalogPath =
            "Assets/_Project/Resources/Phase7A/Phase7AContentCatalog.asset";
        private const string Phase6CatalogPath =
            "Assets/_Project/Data/Items/Phase6ContentCatalog.asset";

        [MenuItem("LAST SIGNAL/Data/Rebuild Phase 7A B1 Content")]
        public static void BuildAll()
        {
            EnsureFolder("Assets/_Project/Data");
            EnsureFolder(DataRoot);
            EnsureFolder(DataRoot + "/Regions");
            EnsureFolder(DataRoot + "/Missions");
            EnsureFolder(DataRoot + "/Objectives");
            EnsureFolder(DataRoot + "/Dialogue");
            EnsureFolder(DataRoot + "/Enemies");
            EnsureFolder(DataRoot + "/Encounters");
            EnsureFolder(DataRoot + "/Frames");
            EnsureFolder("Assets/_Project/Resources");
            EnsureFolder(ResourcesRoot);

            RegionCatalog regions = BuildRegions();
            List<DialogueGraph> dialogue = BuildDialogue();
            List<MissionDefinition> missions = BuildMissions(dialogue);
            EnemyDefinition enemy = BuildEnemy();
            EncounterDefinition encounter = BuildEncounter(enemy, missions);
            List<FrameDefinition> frames = BuildFrames();

            Phase7AContentCatalog catalog = LoadOrCreate<Phase7AContentCatalog>(CatalogPath);
            catalog.startupMissionId = "M1";
            catalog.regions = regions;
            catalog.items = AssetDatabase.LoadAssetAtPath<Phase6ContentCatalog>(
                Phase6CatalogPath);
            Replace(catalog.missions, missions);
            Replace(catalog.dialogueGraphs, dialogue);
            catalog.enemies = new List<EnemyDefinition> { enemy };
            catalog.encounters = new List<EncounterDefinition> { encounter };
            Replace(catalog.frames, frames);
            EditorUtility.SetDirty(catalog);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            List<ContentValidationIssue> issues = ContentValidator.Validate(catalog);
            for (int i = 0; i < issues.Count; i++)
            {
                if (issues[i].isError) Debug.LogError("[PHASE7A] " + issues[i]);
                else Debug.LogWarning("[PHASE7A] " + issues[i]);
            }
            if (ContentValidator.HasErrors(issues))
                throw new InvalidOperationException(
                    "Phase 7A content validation failed with " + issues.Count + " issue(s).");

            Debug.Log("[PHASE7A] Authored " + missions.Count + " missions, " +
                      dialogue.Count + " dialogue graphs, 1 enemy, 1 encounter and " +
                      frames.Count + " frames.");
        }

        private static RegionCatalog BuildRegions()
        {
            RegionCatalog catalog = LoadOrCreate<RegionCatalog>(
                DataRoot + "/Regions/RegionCatalog.asset");
            catalog.regions = new List<RegionDefinition>
            {
                Region("wreck_coast", "Wreck Coast"),
                Region("tideline_camp", "Tideline Camp"),
                Region("greenroof_jungle", "Greenroof Jungle"),
                Region("silverfall_dam", "Silverfall Dam"),
                Region("meridian_annex", "Meridian Annex"),
                Region("wreck_harbor", "Wreck Harbor"),
                Region("the_hollows", "The Hollows"),
                Region("cinder_ridge", "Cinder Ridge"),
                Region("lumen_station", "Lumen Station"),
                Region("cormorant_tower", "Cormorant Tower")
            };
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        private static RegionDefinition Region(string id, string displayName)
        {
            return new RegionDefinition
            {
                id = id,
                displayName = displayName,
                canonSource = "Story Bible v1.5 §C.12"
            };
        }

        private static List<MissionDefinition> BuildMissions(List<DialogueGraph> dialogue)
        {
            var missions = new List<MissionDefinition>();

            MissionDefinition m1 = Mission("M1", "DEAD AIR", 1, "wreck_coast", 12,
                "Wreck Coast",
                "Escape the cockpit, reach the beach, treat the forearm wound and find " +
                "shelter before nightfall.",
                true, true, "M2", "DLG_M1_WRECK", dialogue,
                "Missions_M1LeadsToM2AndLaterActsStayLocked",
                "Data_ContentCatalogValidates");
            AddObjective(m1, "reach_beach", "Reach the beach", ObjectiveType.Location,
                "beach", false, "wreck_debris");
            AddObjective(m1, "treat_wound", "Treat the forearm wound and stabilise the ribs",
                ObjectiveType.Event, "bandaged", false, "shelter_dune");
            AddObjective(m1, "find_shelter", "Find shelter before nightfall",
                ObjectiveType.Event, "shelter", false, "shelter_dune");
            AddObjective(m1, "recover_flare", "Recover the emergency flare",
                ObjectiveType.Item, "emergency_flare", true, "");
            AddObjective(m1, "recover_multitool",
                "Recover the multitool from the seat pocket", ObjectiveType.Item,
                "multitool", true, "");
            AddObjective(m1, "read_card", "Read the aircraft safety card",
                ObjectiveType.Event, "lore:safety_card", true, "");
            AddTrigger(m1, "m1_bandaged", MissionTriggerType.OnFlag, "bandaged",
                MissionTriggerEffect.SetFlag, "m1_wound_treated");
            AddTrigger(m1, "m1_multitool", MissionTriggerType.OnItem, "multitool",
                MissionTriggerEffect.SetFlag, "m1_multitool_recovered");
            AddSavePoint(m1, "SP_M1_WRECK", "Wreck Coast");
            AddRewardFlag(m1, "m1_complete");
            missions.Add(m1);

            MissionDefinition m2 = Mission("M2", "THE WATCH THAT WASHED ASHORE", 1,
                "wreck_coast", 10, "Wreck Coast",
                "Return to the wreck at dawn, recover Tidewatch and Maren's flight log, " +
                "and open the cargo pod.",
                true, false, "", "DLG_M2_TIDEWATCH", dialogue,
                "Missions_M1LeadsToM2AndLaterActsStayLocked",
                "Data_ContentCatalogValidates");
            m2.dependencies.Add("M1");
            AddObjective(m2, "return_wreck", "Return to the wreck", ObjectiveType.Location,
                "wreck", false, "wreck_debris");
            AddObjective(m2, "recover_tidewatch", "Recover Tidewatch", ObjectiveType.Item,
                "tidewatch", false, "wreck_debris");
            AddObjective(m2, "recover_flightlog", "Recover Maren's flight log",
                ObjectiveType.Item, "flight_log", false, "wreck_debris");
            AddObjective(m2, "open_cargo_pod", "Open the cargo pod",
                ObjectiveType.Event, "wreck:cargo", false, "wreck_debris");
            AddObjective(m2, "power_recorder", "Power the cockpit recorder",
                ObjectiveType.Event, "wreck:recorder", true, "wreck_debris");
            AddObjective(m2, "recover_beacon",
                "Recover the emergency beacon for spare parts", ObjectiveType.Item,
                "beacon", true, "wreck_debris");
            AddObjective(m2, "first_aid", "Recover the aircraft's first-aid kit",
                ObjectiveType.Item, "first_aid_kit", true, "wreck_debris");
            AddTrigger(m2, "m2_cargo", MissionTriggerType.OnInteract, "cargo_pod",
                MissionTriggerEffect.SetFlag, "cargo_pod_opened");
            AddTrigger(m2, "m2_tidewatch", MissionTriggerType.OnItem, "tidewatch",
                MissionTriggerEffect.SetFlag, "tidewatch_recovered");
            AddSavePoint(m2, "SP_M2_WRECK", "Wreck Coast");
            AddRewardFlag(m2, "m2_complete");
            missions.Add(m2);

            MissionDefinition m3 = Mission("M3", "A PLACE TO BREATHE", 1,
                "wreck_coast", 12, "Coastal shelter",
                "Secure water, food, repair the shelter roof and rest until morning.",
                false, false, "", "", dialogue,
                "Data_MissionsAreLockedUntilTheirContentExists");
            m3.dependencies.Add("M2");
            AddObjective(m3, "water", "Secure drinking water", ObjectiveType.Event,
                "water_secured", false, "shelter_dune");
            AddObjective(m3, "food", "Secure food", ObjectiveType.Event,
                "food_secured", false, "shelter_dune");
            AddObjective(m3, "roof", "Repair the shelter roof", ObjectiveType.Event,
                "shelter:roof", false, "shelter_dune");
            AddObjective(m3, "rest", "Rest until morning", ObjectiveType.Event,
                "shelter", false, "shelter_dune");
            AddTrigger(m3, "m3_water", MissionTriggerType.OnFlag, "water_secured",
                MissionTriggerEffect.SetFlag, "m3_water_secured");
            AddSavePoint(m3, "SP_M3_SHELTER", "Coastal shelter");
            missions.Add(m3);

            MissionDefinition m4 = Mission("M4", "FOOTPRINTS IN THE SALT", 1,
                "wreck_coast", 12, "Wreck Coast to Tideline approach",
                "Follow the footprints north, avoid the Warden patrol and reach the " +
                "Tideline approach.",
                false, false, "", "", dialogue,
                "Data_MissionsAreLockedUntilTheirContentExists");
            m4.dependencies.Add("M3");
            AddObjective(m4, "follow_footprints", "Follow the footprints",
                ObjectiveType.Location, "footprints", false, "");
            AddObjective(m4, "avoid_patrol", "Avoid the Warden patrol",
                ObjectiveType.Event, "warden_patrol_avoided", false, "");
            AddObjective(m4, "cross_bridge", "Cross the broken footbridge",
                ObjectiveType.Event, "footbridge", false, "");
            AddObjective(m4, "reach_tideline", "Reach the Tideline approach",
                ObjectiveType.Location, "tideline_approach", false, "");
            AddObjective(m4, "recover_pouch", "Recover the supply pouch",
                ObjectiveType.Item, "ration", true, "");
            AddObjective(m4, "listen_warning", "Listen to the full radio warning",
                ObjectiveType.Event, "radio_warning", true, "");
            AddTrigger(m4, "m4_patrol", MissionTriggerType.OnFlag,
                "warden_patrol_avoided", MissionTriggerEffect.SetFlag, "m4_patrol_avoided");
            AddSavePoint(m4, "SP_M4_APPROACH", "Tideline approach");
            missions.Add(m4);

            MissionDefinition m5 = Mission("M5", "THE PEOPLE OF TIDELINE", 1,
                "tideline_camp", 16, "Tideline Camp",
                "Earn entry to Tideline, repair the water collector and earn Nuwan's trust.",
                false, false, "", "DLG_M5_TIDELINE", dialogue,
                "Data_MissionsAreLockedUntilTheirContentExists");
            m5.dependencies.Add("M4");
            AddObjective(m5, "gain_entry", "Gain entry to the camp",
                ObjectiveType.Event, "tideline_entry", false, "");
            AddObjective(m5, "repair_collector", "Repair the water collector",
                ObjectiveType.Event, "water_collector_repaired", false, "");
            AddObjective(m5, "medical_supplies", "Bring medical supplies to Miri",
                ObjectiveType.Event, "medicine_delivered", false, "");
            AddObjective(m5, "earn_trust", "Earn Nuwan's trust",
                ObjectiveType.Event, "nuwan_trust", false, "");
            AddObjective(m5, "attend_meal", "Attend the communal meal",
                ObjectiveType.Event, "communal_meal", true, "");
            AddObjective(m5, "examine_wall", "Examine the missing wall",
                ObjectiveType.Event, "missing_wall", true, "");
            AddTrigger(m5, "m5_trust", MissionTriggerType.OnFlag, "nuwan_trust",
                MissionTriggerEffect.SetFlag, "m5_nuwan_trust");
            AddSavePoint(m5, "SP_M5_CAMP", "Tideline Camp");
            missions.Add(m5);

            MissionDefinition m6 = Mission("M6", "THE FIRST RELAY", 1,
                "tideline_camp", 14, "Tideline ridge",
                "Climb to the relay, splice the cable, align the antenna and survive " +
                "the Warden search.",
                false, false, "", "DLG_M6_RELAY", dialogue,
                "Data_MissionsAreLockedUntilTheirContentExists");
            m6.dependencies.Add("M5");
            AddObjective(m6, "climb_relay", "Climb to the relay", ObjectiveType.Location,
                "relay_ridge", false, "");
            AddObjective(m6, "repair_splice", "Repair the cable splice",
                ObjectiveType.Event, "cable_spliced", false, "");
            AddObjective(m6, "align_antenna", "Align the antenna", ObjectiveType.Event,
                "antenna_aligned", false, "");
            AddObjective(m6, "survive_search", "Survive the Warden search",
                ObjectiveType.Event, "warden_search_survived", false, "");
            AddObjective(m6, "decode_burst", "Decode the burst", ObjectiveType.Event,
                "burst_decoded", true, "");
            AddObjective(m6, "maintenance_log", "Recover the relay's maintenance log",
                ObjectiveType.Item, "flight_log", true, "");
            AddObjective(m6, "test_transmission", "Send a test transmission",
                ObjectiveType.Event, "test_transmission", true, "");
            AddTrigger(m6, "m6_search", MissionTriggerType.OnCombat, "warden_search",
                MissionTriggerEffect.CompleteObjective, "survive_search");
            AddSavePoint(m6, "SP_M6_RELAY", "Tideline ridge");
            missions.Add(m6);

            return missions;
        }

        private static MissionDefinition Mission(string id, string title, int act,
            string regionId, int minutes, string location, string summary, bool playable,
            bool startUnlocked, string autoStart, string dialogueId,
            List<DialogueGraph> dialogue, params string[] testCases)
        {
            MissionDefinition mission = LoadOrCreate<MissionDefinition>(
                DataRoot + "/Missions/MIS_" + id + ".asset");
            mission.id = id;
            mission.title = title;
            mission.act = act;
            mission.regionId = regionId;
            mission.estimatedMinutes = minutes;
            mission.summary = summary;
            mission.location = location;
            mission.canonSource = "Story Bible v1.5 §H.1 " + id;
            mission.playable = playable;
            mission.startUnlocked = startUnlocked;
            mission.autoStartMissionId = autoStart;
            mission.objectives = new List<ObjectiveDefinition>();
            mission.triggers = new List<MissionTriggerDefinition>();
            mission.dependencies = new List<string>();
            mission.savePoints = new List<SavePointDefinition>();
            mission.testCaseIds = new List<string>(testCases);
            mission.dialogue = FindDialogue(dialogue, dialogueId);
            mission.rewards = new List<MissionRewardDefinition>();
            mission.tags = new List<string> { "act-1", "vertical-slice" };
            EditorUtility.SetDirty(mission);
            return mission;
        }

        private static void AddObjective(MissionDefinition mission, string id, string text,
            ObjectiveType type, string target, bool optional, string markerId)
        {
            ObjectiveDefinition objective = LoadOrCreate<ObjectiveDefinition>(
                DataRoot + "/Objectives/OBJ_" + mission.id + "_" + id + ".asset");
            objective.id = id;
            objective.text = text;
            objective.type = type;
            objective.target = target;
            objective.optional = optional;
            objective.completion = type == ObjectiveType.Item ? "on-item" : "on-event";
            objective.markerId = markerId;
            objective.requiredTool = "";
            objective.canonSource = "Story Bible v1.5 §H.1 " + mission.id;
            EditorUtility.SetDirty(objective);
            mission.objectives.Add(objective);
        }

        private static void AddTrigger(MissionDefinition mission, string id,
            MissionTriggerType type, string target, MissionTriggerEffect effect,
            string effectTarget)
        {
            mission.triggers.Add(new MissionTriggerDefinition
            {
                id = id,
                type = type,
                target = target,
                effect = effect,
                effectTarget = effectTarget
            });
        }

        private static void AddSavePoint(MissionDefinition mission, string id, string label)
        {
            mission.savePoints.Add(new SavePointDefinition
            {
                id = id,
                label = label,
                autosave = true
            });
        }

        private static void AddRewardFlag(MissionDefinition mission, string flag)
        {
            mission.rewards.Add(new MissionRewardDefinition
            {
                flag = flag,
                amount = 1
            });
        }

        private static DialogueGraph FindDialogue(List<DialogueGraph> graphs, string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < graphs.Count; i++)
                if (graphs[i].id == id) return graphs[i];
            return null;
        }

        private static List<DialogueGraph> BuildDialogue()
        {
            var graphs = new List<DialogueGraph>();
            graphs.Add(Dialogue("DLG_M1_WRECK", "Maren", "Story Bible v1.5 §H.1 M1",
                Node("maren_01", "Maren",
                    "Rowan. Rowan, look at me. You're all right. Now I need you to get out. " +
                    "Not yet — on my count.", "maren_02"),
                Node("maren_02", "Rowan",
                    "The beacon's dead. Say that again. The beacon's dead.", "maren_03"),
                Node("maren_03", "Radio fragment",
                    "—can you hear me? Don't—", ""),
                Node("rowan_04", "Rowan", "That's not possible.", "")));
            graphs[0].nodes[2].effects.Add(Effect("radio_fragment_heard", "true"));
            graphs[0].nodes[2].choices.Add(Choice("m1_answer_radio", "Answer the fragment",
                "rowan_04", Effect("m1_answered_radio", "true")));
            graphs[0].nodes[2].choices.Add(Choice("m1_stay_silent", "Stay silent", "rowan_04",
                Effect("m1_answered_radio", "false")));

            DialogueGraph m2 = Dialogue("DLG_M2_TIDEWATCH", "Cockpit recorder",
                "Story Bible v1.5 §H.1 M2",
                Node("recorder_01", "Cockpit recorder",
                    "Northway Survey Seven. Final approach. Storm cell moving in fast. " +
                    "If anyone finds this, the beacon is under the port seat.", ""),
                Node("recorder_02", "Rowan", "Under the seat. Of course it is.", ""));
            m2.nodes[0].nextNodeId = "recorder_02";
            graphs.Add(m2);

            DialogueGraph m5 = Dialogue("DLG_M5_TIDELINE", "Nuwan",
                "Story Bible v1.5 §H.1 M5",
                Node("nuwan_01", "Nuwan",
                    "You want the map. Everyone wants the map. First you fix the water. " +
                    "Then we eat. Then we talk about maps.", "nuwan_02"),
                Node("nuwan_02", "Rowan",
                    "I'm looking for my sister. Noor Hale. She came here two years ago.",
                    "nuwan_03"),
                Node("nuwan_03", "Nuwan",
                    "I know who she was. I know what she was doing. That is why I am still " +
                    "deciding whether to help you.", ""),
                Node("miri_01", "Miri", "Sit. Drink. You're not useful to anyone dehydrated.",
                    ""));
            m5.nodes[1].choices.Add(Choice("m5_truth", "Tell Nuwan the truth", "nuwan_03",
                Effect("told_truth_m5", "true")));
            m5.nodes[1].choices.Add(Choice("m5_lie", "Repeat the survey-contract lie",
                "nuwan_03", Effect("told_truth_m5", "false")));
            graphs.Add(m5);

            graphs.Add(Dialogue("DLG_M6_RELAY", "Isha",
                "Story Bible v1.5 §H.1 M6",
                Node("isha_01", "Isha", "You see the cut? Clean or torn?", "rowan_01"),
                Node("rowan_01", "Rowan",
                    "Clean. Someone used cutters. This wasn't weather.", "isha_02"),
                Node("isha_02", "Isha", "Then they know we're listening.", ""),
                Node("warden_01", "Warden trooper", "Relay's live. Someone's been here.", ""),
                Node("warden_02", "Warden leader",
                    "Log it. Don't chase. We'll sweep at first light.", "")));
            return graphs;
        }

        private static DialogueGraph Dialogue(string id, string speaker, string source,
            params DialogueNodeDefinition[] nodes)
        {
            DialogueGraph graph = LoadOrCreate<DialogueGraph>(
                DataRoot + "/Dialogue/" + id + ".asset");
            graph.id = id;
            graph.speakerDefault = speaker;
            graph.canonSource = source;
            graph.nodes = new List<DialogueNodeDefinition>(nodes);
            EditorUtility.SetDirty(graph);
            return graph;
        }

        private static DialogueNodeDefinition Node(string id, string speaker, string text,
            string nextNodeId)
        {
            return new DialogueNodeDefinition
            {
                id = id,
                speaker = speaker,
                text = text,
                nextNodeId = nextNodeId,
                cinematicId = "",
                choices = new List<DialogueChoiceDefinition>(),
                conditions = new List<DialogueConditionDefinition>(),
                effects = new List<DialogueEffectDefinition>()
            };
        }

        private static DialogueChoiceDefinition Choice(string id, string text,
            string nextNodeId, params DialogueEffectDefinition[] effects)
        {
            var choice = new DialogueChoiceDefinition
            {
                id = id,
                text = text,
                nextNodeId = nextNodeId,
                conditions = new List<DialogueConditionDefinition>(),
                effects = new List<DialogueEffectDefinition>()
            };
            choice.effects.AddRange(effects);
            return choice;
        }

        private static DialogueEffectDefinition Effect(string key, string value)
        {
            return new DialogueEffectDefinition { key = key, value = value };
        }

        private static EnemyDefinition BuildEnemy()
        {
            EnemyDefinition enemy = LoadOrCreate<EnemyDefinition>(
                DataRoot + "/Enemies/ENM_WARDEN_PATROL.asset");
            enemy.id = "warden_patrol";
            enemy.displayName = "Warden patrol";
            enemy.factionId = "warden_corps";
            enemy.provisional = true;
            enemy.canonSource = "Story Bible v1.5 §H.1 M4/M6";
            enemy.stats = new EnemyStats
            {
                maxHealth = 120f,
                damage = 18f,
                speed = 3.2f,
                armor = 0.25f
            };
            enemy.perception = new EnemyPerception
            {
                sightRange = 42f,
                hearingRange = 22f,
                fieldOfView = 110f,
                alertMemorySeconds = 14f
            };
            enemy.behaviour = new EnemyBehaviour
            {
                archetype = "patrol",
                combatStyle = "rifle",
                patrols = true,
                canCallBackup = true
            };
            enemy.loot = new List<LootEntry>
            {
                new LootEntry { itemId = "scrap", amount = 1, chance = 0.5f }
            };
            EditorUtility.SetDirty(enemy);
            return enemy;
        }

        private static EncounterDefinition BuildEncounter(EnemyDefinition enemy,
            List<MissionDefinition> missions)
        {
            EncounterDefinition encounter = LoadOrCreate<EncounterDefinition>(
                DataRoot + "/Encounters/ENC_M6_WARDEN_SEARCH.asset");
            encounter.id = "ENC_M6_WARDEN_SEARCH";
            encounter.displayName = "Warden search";
            encounter.regionId = "tideline_camp";
            encounter.repeatable = false;
            encounter.exitCondition = "Relay repaired and the search line has passed";
            encounter.canonSource = "Story Bible v1.5 §H.1 M6";
            encounter.spawns = new List<EncounterSpawn>
            {
                new EncounterSpawn
                {
                    enemyId = enemy.id,
                    count = 2,
                    spawnPoint = "ridge_west"
                }
            };
            encounter.waves = new List<EncounterWave>
            {
                new EncounterWave
                {
                    id = "search_line",
                    delaySeconds = 0,
                    spawns = new List<EncounterSpawn>
                    {
                        new EncounterSpawn
                        {
                            enemyId = enemy.id,
                            count = 1,
                            spawnPoint = "ridge_east"
                        }
                    }
                }
            };
            encounter.triggers = new List<MissionTriggerDefinition>
            {
                new MissionTriggerDefinition
                {
                    id = "enc_search_start",
                    type = MissionTriggerType.OnEnter,
                    target = "relay_ridge",
                    effect = MissionTriggerEffect.SetFlag,
                    effectTarget = "warden_search_active"
                }
            };
            EditorUtility.SetDirty(encounter);
            return encounter;
        }

        private static List<FrameDefinition> BuildFrames()
        {
            var frames = new List<FrameDefinition>();
            frames.Add(Frame("FRM_PLAIN", "Plain", "0x01", 1,
                "Clear Sky ending; any unauthorised but intact distress transmission.",
                "clear_sky", "Clear Sky", "Plain frame transmitted without oversight",
                Field("Sync", 4, 24, "Correlator preamble"),
                Field("Frame type", 2, 12, "Plain = 0x01"),
                Field("Station ID", 4, 24, "16.7M stations"),
                Field("Position", 5, 30, "Lat/long at ~1 km resolution"),
                Field("Nature", 2, 12, "Distress class"),
                Field("Time", 3, 18, "Seconds since epoch, 3-day rollover"),
                Field("Sequence", 2, 12, "Frame counter"),
                Field("Signature", 5, 30, "28-bit signature + 2 pad"),
                Field("Critical block: message word", 3, 18, "Codebook entry"),
                Field("Critical block: FEC", 6, 36, "18 info + 18 parity, rate 1/2"),
                Field("Repeat of block 9-10", 27, 162, "Three copies"),
                Field("Reserved", 1, 6, "Zero fill")));

            frames.Add(Frame("FRM_OVERSIGHT", "Plain + Oversight", "0x02", 1,
                "Standing Watch ending; a plain transmission under Meridian or PSN oversight.",
                "standing_watch", "Standing Watch",
                "Oversight ID and signature present; transmission supervised",
                Field("Sync", 4, 24, ""),
                Field("Frame type", 2, 12, "Oversight = 0x02"),
                Field("Station ID", 4, 24, ""),
                Field("Position", 5, 30, ""),
                Field("Nature", 2, 12, ""),
                Field("Time", 3, 18, ""),
                Field("Sequence", 2, 12, ""),
                Field("Oversight ID", 6, 36, "32-bit ID + 4 pad"),
                Field("Signature", 10, 60, "56-bit signature + 4 pad"),
                Field("Critical block: message word", 3, 18, ""),
                Field("Critical block: FEC", 6, 36, "18 info + 18 parity"),
                Field("Repeat of block 10-11", 6, 36, "One copy"),
                Field("Message body", 9, 54, "Extended codebook and qualifiers"),
                Field("Reserved", 2, 12, "")));

            frames.Add(Frame("FRM_DISCLOSURE", "Disclosure", "0x03", 1,
                "Black Box ending; a full disclosure transmission without handover.",
                "black_box", "Black Box",
                "Full disclosure transmitted without handover authority",
                Field("Sync", 4, 24, ""),
                Field("Frame type", 2, 12, "Disclosure = 0x03"),
                Field("Station ID", 4, 24, ""),
                Field("Position", 5, 30, ""),
                Field("Nature", 2, 12, ""),
                Field("Time", 3, 18, ""),
                Field("Sequence", 2, 12, ""),
                Field("Signature", 10, 60, "56-bit signature + 4 pad"),
                Field("Claim digest", 6, 36, "36-bit digest of the disclosed claim"),
                Field("Critical block: message word", 4, 24, "22-bit codebook entry + 2 pad"),
                Field("Critical block: FEC", 15, 90,
                    "22 info + 66 parity, rate 1/4, 88 bits + 2 pad"),
                Field("Reserved", 7, 42, "Zero fill")));

            frames.Add(Frame("FRM_HANDOVER", "Disclosure + Handover", "0x04", 1,
                "Open Channel ending; a full disclosure transmission with evidence " +
                "handover authority.",
                "open_channel", "Open Channel",
                "Full Evidence + Disclosure + Handover + d >= 1",
                Field("Sync", 4, 24, ""),
                Field("Frame type", 2, 12, "Handover = 0x04"),
                Field("Station ID", 4, 24, ""),
                Field("Position", 5, 30, ""),
                Field("Nature", 2, 12, ""),
                Field("Time", 3, 18, ""),
                Field("Sequence", 2, 12, ""),
                Field("Signature", 10, 60, "56-bit signature + 4 pad"),
                Field("Evidence tag", 6, 36, "32-bit tag + 4 pad"),
                Field("Authority block", 3, 18, "Operator class, jurisdiction, window"),
                Field("Critical block: message word", 3, 18,
                    "14-bit codebook entry + 4 pad"),
                Field("Critical block: FEC", 10, 60,
                    "14 info + 42 parity, rate 1/4, 56 bits + 4 pad"),
                Field("Repeat of block 11-12", 10, 60, "One copy")));
            return frames;
        }

        private static FrameDefinition Frame(string id, string displayName,
            string typeCode, int demand, string source, string gateId, string gateName,
            string gateCondition, params FrameField[] fields)
        {
            FrameDefinition frame = LoadOrCreate<FrameDefinition>(
                DataRoot + "/Frames/" + id + ".asset");
            frame.id = id;
            frame.displayName = displayName;
            frame.frameTypeCode = typeCode;
            frame.symbolCount = 64;
            frame.bitCount = 384;
            frame.demand = demand;
            frame.canonSource = "Story Bible v1.5 §J.5 (" + source + ")";
            frame.fields = new List<FrameField>(fields);
            frame.gates = new List<FrameGate>
            {
                new FrameGate
                {
                    id = gateId,
                    description = gateName,
                    condition = gateCondition
                }
            };
            EditorUtility.SetDirty(frame);
            return frame;
        }

        private static FrameField Field(string name, int symbols, int bits, string notes)
        {
            return new FrameField
            {
                name = name,
                symbols = symbols,
                bits = bits,
                notes = notes
            };
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void Replace<T>(List<T> target, List<T> source)
        {
            target.Clear();
            target.AddRange(source);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            string parent = path.Substring(0, slash);
            string leaf = path.Substring(slash + 1);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
