using System.Collections.Generic;
using System.IO;
using LastSignal.Data;
using LastSignal.Game;
using LastSignal.Survival;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastSignal.Tests.EditMode
{
    /// <summary>
    /// Phase 7A B1 acceptance tests. They prove the four B1 rows against the
    /// authored assets: MIS-32/TEC-01 schema and authoring, TEC-04 save fields,
    /// and TUL-01 multitool functions, condition, view model and budget.
    /// </summary>
    public sealed class Phase7AB1Tests
    {
        private const string CatalogPath =
            "Assets/_Project/Resources/Phase7A/Phase7AContentCatalog.asset";
        private const string ToolModelPath =
            "Assets/_Project/Art/Custom/Models/Tools/PROP_Multitool_A.fbx";
        private const string ToolPrefabPath =
            "Assets/_Project/Prefabs/Player/MultitoolView.prefab";

        private readonly List<GameObject> spawned = new List<GameObject>();
        private readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < spawned.Count; i++)
                if (spawned[i] != null) Object.DestroyImmediate(spawned[i]);
            spawned.Clear();
            for (int i = 0; i < created.Count; i++)
                if (created[i] != null) Object.DestroyImmediate(created[i]);
            created.Clear();
            SaveGameService.Delete(2);
        }

        private GameObject Host(string name)
        {
            var go = new GameObject(name);
            spawned.Add(go);
            return go;
        }

        private Phase7AContentCatalog Catalog()
        {
            Phase7AContentCatalog catalog =
                AssetDatabase.LoadAssetAtPath<Phase7AContentCatalog>(CatalogPath);
            Assert.IsNotNull(catalog, "Phase 7A content catalog asset is missing.");
            return catalog;
        }

        [Test]
        public void Data_ContentCatalogValidatesAndEveryContentTypeIsAnAsset()
        {
            Phase7AContentCatalog catalog = Catalog();
            List<ContentValidationIssue> issues = ContentValidator.Validate(catalog);
            for (int i = 0; i < issues.Count; i++)
                Assert.IsFalse(issues[i].isError, issues[i].ToString());

            Assert.AreEqual(10, catalog.regions.regions.Count,
                "The ten canon regions must be present in the region catalogue.");
            Assert.AreEqual(6, catalog.missions.Count, "M1-M6 must all be authored.");
            Assert.That(catalog.dialogueGraphs.Count, Is.GreaterThanOrEqualTo(4));
            Assert.That(catalog.enemies.Count, Is.GreaterThanOrEqualTo(1));
            Assert.That(catalog.encounters.Count, Is.GreaterThanOrEqualTo(1));
            Assert.AreEqual(4, catalog.frames.Count, "Four canon frame layouts are required.");

            for (int i = 0; i < catalog.missions.Count; i++)
            {
                MissionDefinition mission = catalog.missions[i];
                Assert.IsFalse(string.IsNullOrEmpty(AssetDatabase.GetAssetPath(mission)),
                    "Mission " + mission.id + " is not a persisted asset.");
                Assert.That(mission.objectives.Count, Is.GreaterThan(0),
                    "Mission " + mission.id + " has no objectives.");
                for (int j = 0; j < mission.objectives.Count; j++)
                {
                    ObjectiveDefinition objective = mission.objectives[j];
                    Assert.IsNotNull(objective);
                    Assert.IsTrue(AssetDatabase.GetAssetPath(objective)
                            .StartsWith("Assets/_Project/Data/Objectives/"),
                        "Objective " + objective.id + " is not a separate data asset.");
                }
            }

            MissionDefinition m1 = catalog.FindMission("M1");
            Assert.AreEqual("DEAD AIR", m1.title);
            Assert.AreEqual(3, PrimaryCount(m1));
            Assert.IsTrue(m1.playable);
            Assert.AreEqual("M2", m1.autoStartMissionId);
            Assert.IsTrue(catalog.FindMission("M3").playable,
                "D19 authored the shelter set piece; M3 is playable.");
            Assert.IsTrue(catalog.FindMission("M6").playable,
                "D19 authored the relay set piece; M6 is playable.");
            Assert.AreEqual("M4", catalog.FindMission("M3").autoStartMissionId);
            Assert.AreEqual("M5", catalog.FindMission("M4").autoStartMissionId);
            Assert.AreEqual("M6", catalog.FindMission("M5").autoStartMissionId);
            Assert.AreEqual("A PLACE TO BREATHE", catalog.FindMission("M3").title);
            Assert.AreEqual("THE FIRST RELAY", catalog.FindMission("M6").title);

            for (int i = 0; i < catalog.frames.Count; i++)
            {
                FrameDefinition frame = catalog.frames[i];
                Assert.AreEqual(64, frame.SymbolTotal,
                    frame.id + " symbols do not close at 64.");
                Assert.AreEqual(384, frame.BitTotal,
                    frame.id + " bits do not close at 384.");
                Assert.That(frame.gates.Count, Is.GreaterThan(0),
                    frame.id + " has no ending gate.");
            }
        }

        [Test]
        public void Data_AuthoredMissionValidatesWithoutACodeChange()
        {
            Phase7AContentCatalog source = Catalog();
            var catalog = ScriptableObject.CreateInstance<Phase7AContentCatalog>();
            created.Add(catalog);
            catalog.startupMissionId = source.startupMissionId;
            catalog.regions = source.regions;
            catalog.items = source.items;
            catalog.missions = new List<MissionDefinition>(source.missions);
            catalog.dialogueGraphs = new List<DialogueGraph>(source.dialogueGraphs);
            catalog.enemies = new List<EnemyDefinition>(source.enemies);
            catalog.encounters = new List<EncounterDefinition>(source.encounters);
            catalog.frames = new List<FrameDefinition>(source.frames);

            var mission = ScriptableObject.CreateInstance<MissionDefinition>();
            created.Add(mission);
            mission.id = "TEST_AUTHORED";
            mission.title = "AUTHORED WITHOUT CODE";
            mission.act = 7;
            mission.regionId = "wreck_coast";
            mission.estimatedMinutes = 3;
            mission.summary = "Test-only mission created through the data schema.";
            mission.playable = true;
            mission.testCaseIds.Add("Data_AuthoredMissionValidatesWithoutACodeChange");

            var objective = ScriptableObject.CreateInstance<ObjectiveDefinition>();
            created.Add(objective);
            objective.id = "authored_event";
            objective.text = "Report the authored event";
            objective.type = ObjectiveType.Event;
            objective.target = "authored_event";
            mission.objectives.Add(objective);
            catalog.missions.Add(mission);

            List<ContentValidationIssue> issues = ContentValidator.Validate(catalog);
            for (int i = 0; i < issues.Count; i++)
                Assert.IsFalse(issues[i].isError, issues[i].ToString());
        }

        [Test]
        public void Save_VersionThreeRoundTripsEveryCampaignAndToolField()
        {
            var campaignGo = Host("campaign");
            var campaign = campaignGo.AddComponent<CampaignStateService>();
            campaign.ConfigureForTests();
            campaign.SetWorldFlag("relay_powered");
            campaign.SetTrust("driftward", 12);
            campaign.SetRelationship("nuwan", 8, "trusted");
            campaign.RecordChoice("DLG_M5_TIDELINE", "nuwan_02", "m5_truth", "true");
            campaign.MarkDialogueNodeSeen("DLG_M5_TIDELINE", "nuwan_03");
            campaign.SetNpcState("nuwan", "ally", "tideline_camp");
            campaign.UnlockEnding("open_channel", "full-evidence");
            campaign.MarkCinematicSeen("C01");
            campaign.SetWorldState("shelter_quality", "good");
            CampaignSnapshot snapshot = campaign.Capture();

            var tool = new ToolState
            {
                toolId = MultitoolService.ToolId,
                condition = 63.5f,
                equipped = true,
                selectedFunction = MultitoolFunction.Screw.ToString()
            };

            var record = new SaveData
            {
                slot = 2,
                scene = "Island_Phase6",
                position = new Vector3(3f, 2f, -71f),
                yaw = 33f,
                playSeconds = 321f
            };
            record.phase6.world.introSeen = true;
            record.phase6.campaign = snapshot;
            record.phase6.tools.tools.Add(tool);
            Assert.IsTrue(SaveGameService.Write(record));
            Assert.IsTrue(SaveGameService.TryRead(2, out SaveData loaded),
                "Version 3 save was rejected.");

            Assert.AreEqual(SaveGameService.CurrentVersion, loaded.version);
            CampaignSnapshot c = loaded.phase6.campaign;
            Assert.IsNotNull(c);
            CollectionAssert.Contains(c.worldFlags, "relay_powered");
            Assert.AreEqual(1, c.trust.Count);
            Assert.AreEqual("driftward", c.trust[0].factionId);
            Assert.AreEqual(12, c.trust[0].value);
            Assert.AreEqual(1, c.relationships.Count);
            Assert.AreEqual(8, c.relationships[0].value);
            Assert.AreEqual("trusted", c.relationships[0].state);
            Assert.AreEqual(1, c.dialogueChoices.Count);
            Assert.AreEqual("DLG_M5_TIDELINE", c.dialogueChoices[0].dialogueId);
            Assert.AreEqual("nuwan_02", c.dialogueChoices[0].nodeId);
            Assert.AreEqual("m5_truth", c.dialogueChoices[0].choiceId);
            Assert.AreEqual("true", c.dialogueChoices[0].value);
            CollectionAssert.Contains(c.seenDialogueNodes, "DLG_M5_TIDELINE:nuwan_03");
            Assert.AreEqual(1, c.npcs.Count);
            Assert.AreEqual("ally", c.npcs[0].state);
            Assert.AreEqual("tideline_camp", c.npcs[0].locationId);
            Assert.AreEqual(1, c.endingGates.Count);
            Assert.IsTrue(c.endingGates[0].unlocked);
            Assert.AreEqual("full-evidence", c.endingGates[0].evidence);
            CollectionAssert.Contains(c.cinematics, "C01");
            Assert.AreEqual(1, c.worldState.Count);
            Assert.AreEqual("good", c.worldState[0].value);

            Assert.AreEqual(1, loaded.phase6.tools.tools.Count);
            ToolState loadedTool = loaded.phase6.tools.tools[0];
            Assert.AreEqual(MultitoolService.ToolId, loadedTool.toolId);
            Assert.AreEqual(63.5f, loadedTool.condition, 0.001f);
            Assert.IsTrue(loadedTool.equipped);
            Assert.AreEqual("Screw", loadedTool.selectedFunction);
        }

        [Test]
        public void Save_VersionTwoMigratesToVersionThree()
        {
            const int slot = 2;
            SaveGameService.Delete(slot);
            string v2 =
                "{\"version\":2,\"slot\":2,\"scene\":\"Island_Phase6\",\"position\":" +
                "{\"x\":1.0,\"y\":2.0,\"z\":-70.0},\"yaw\":10.0,\"savedUtc\":\"\"," +
                "\"playSeconds\":44.0,\"phase6\":{\"world\":{\"introSeen\":true}}}";
            File.WriteAllText(SaveGameService.SlotPath(slot), v2);

            Assert.IsTrue(SaveGameService.TryRead(slot, out SaveData migrated));
            Assert.AreEqual(3, migrated.version);
            Assert.IsTrue(migrated.phase6.world.migratedFromVersion2);
            Assert.IsNotNull(migrated.phase6.campaign);
            Assert.IsNotNull(migrated.phase6.tools);
        }

        [Test]
        public void Multitool_PryCutScrewAndMetalPlateRefusalAreReal()
        {
            var go = Host("tool");
            var tool = go.AddComponent<MultitoolService>();
            tool.ConfigureForTests(true, 100f);
            Assert.IsTrue(tool.Equip(true));

            var pryTarget = Host("pry").AddComponent<MultitoolTarget>();
            pryTarget.ConfigureForTests("jammed_panel", MultitoolFunction.Pry,
                ToolTargetMaterial.Wood, 5f);
            tool.SelectFunction(MultitoolFunction.Pry);
            Assert.IsTrue(tool.Use(MultitoolFunction.Pry, pryTarget));
            Assert.IsTrue(pryTarget.Complete);
            Assert.AreEqual(MultitoolFunction.Pry, pryTarget.LastUsedFunction);
            Assert.AreEqual(95f, tool.Condition, 0.001f);

            var cutTarget = Host("cut").AddComponent<MultitoolTarget>();
            cutTarget.ConfigureForTests("cable", MultitoolFunction.Cut,
                ToolTargetMaterial.Cable, 5f);
            tool.SelectFunction(MultitoolFunction.Cut);
            Assert.IsTrue(tool.Use(MultitoolFunction.Cut, cutTarget));
            Assert.AreEqual(90f, tool.Condition, 0.001f);

            var screwTarget = Host("screw").AddComponent<MultitoolTarget>();
            screwTarget.ConfigureForTests("access_panel", MultitoolFunction.Screw,
                ToolTargetMaterial.Fastener, 4f);
            tool.SelectFunction(MultitoolFunction.Screw);
            Assert.IsTrue(tool.Use(MultitoolFunction.Screw, screwTarget));
            Assert.AreEqual(86f, tool.Condition, 0.001f);

            var plate = Host("plate").AddComponent<MultitoolTarget>();
            plate.ConfigureForTests("hull_plate", MultitoolFunction.Cut,
                ToolTargetMaterial.MetalPlate, 5f);
            tool.SelectFunction(MultitoolFunction.Cut);
            float beforePlate = tool.Condition;
            Assert.IsFalse(tool.Use(MultitoolFunction.Cut, plate),
                "The multitool must refuse sheet metal.");
            plate.Interact(go);
            Assert.IsFalse(plate.Complete);
            Assert.AreEqual(beforePlate, tool.Condition, 0.001f);
            StringAssert.Contains("metal", plate.LastRefusal.ToLowerInvariant());

            tool.SelectFunction(MultitoolFunction.Cut);
            Assert.IsFalse(tool.Use(MultitoolFunction.Pry, pryTarget),
                "A completed target and a mismatched function must both refuse.");

            tool.AddWear(100f);
            Assert.AreEqual(ToolConditionBand.Broken, tool.ConditionBand);
            Assert.IsFalse(tool.Use(MultitoolFunction.Cut, cutTarget));
        }

        [Test]
        public void Multitool_ConditionBandsAndViewStateAreVisible()
        {
            var model = new GameObject("Model");
            model.transform.SetParent(Host("view").transform, false);
            var indicator = model.AddComponent<MeshRenderer>();
            var view = model.transform.parent.gameObject.AddComponent<MultitoolView>();
            view.ConfigureForTests(model, model.transform, indicator);

            var toolGo = Host("tool");
            var tool = toolGo.AddComponent<MultitoolService>();
            tool.ConfigureForTests(true, 100f);
            tool.Configure(null, view);
            tool.Equip(false);
            Assert.IsFalse(view.Visible, "The first-person model must hide when holstered.");
            tool.Equip(true);
            Assert.IsTrue(view.Visible, "The first-person model must show when equipped.");

            Assert.AreEqual(ToolConditionBand.Serviceable, tool.ConditionBand);
            view.SetCondition(20f);
            Assert.Greater(view.ConditionColor.r, view.ConditionColor.g,
                "A failing tool must not read as serviceable green.");

            var target = Host("cut").AddComponent<MultitoolTarget>();
            target.ConfigureForTests("cable", MultitoolFunction.Cut,
                ToolTargetMaterial.Cable, 70f);
            tool.SelectFunction(MultitoolFunction.Cut);
            Assert.IsTrue(tool.Use(MultitoolFunction.Cut, target));
            Assert.AreEqual(ToolConditionBand.Failing, tool.ConditionBand);
            Assert.AreEqual(MultitoolFunction.Cut, view.LastPlayedFunction);
            Assert.IsTrue(view.IsAnimating);
        }

        [Test]
        public void Multitool_CanonModelAndPrefabExistWithinBudget()
        {
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(ToolModelPath);
            Assert.IsNotNull(model, "The canon multitool model is missing.");
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(ToolModelPath);
            int triangles = 0;
            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is Mesh mesh)
                    triangles += mesh.triangles.Length / 3;
            }
            Assert.That(triangles, Is.GreaterThan(0), "The model contains no mesh.");
            Assert.That(triangles, Is.LessThanOrEqualTo(2500),
                "The multitool exceeds the 2,500-triangle canon budget.");

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ToolPrefabPath);
            Assert.IsNotNull(prefab, "The first-person multitool prefab is missing.");
            var view = prefab.GetComponent<MultitoolView>();
            Assert.IsNotNull(view, "The prefab has no MultitoolView component.");

            var serializedView = new SerializedObject(view);
            SerializedProperty lamp = serializedView.FindProperty("conditionLight");
            Assert.IsNotNull(lamp, "The prefab has no conditionLight field.");
            var lampRenderer = lamp.objectReferenceValue as Renderer;
            Assert.IsNotNull(lampRenderer,
                "The multitool prefab's condition lamp is not wired.");
            Assert.AreEqual("Multitool_ConditionLight", lampRenderer.gameObject.name,
                "The condition lamp points at the wrong model object.");
            SerializedProperty lampRenderers = serializedView.FindProperty("conditionRenderers");
            Assert.IsNotNull(lampRenderers, "The prefab has no conditionRenderers field.");
            Assert.AreEqual(1, lampRenderers.arraySize,
                "The condition lamp array must contain the lamp renderer.");
            Assert.AreSame(lampRenderer,
                lampRenderers.GetArrayElementAtIndex(0).objectReferenceValue,
                "The condition renderer array must contain the condition lamp.");
        }

        private static int PrimaryCount(MissionDefinition mission)
        {
            int count = 0;
            for (int i = 0; i < mission.objectives.Count; i++)
                if (!mission.objectives[i].optional) count++;
            return count;
        }
    }
}
