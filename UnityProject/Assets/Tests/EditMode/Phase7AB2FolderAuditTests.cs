using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastSignal.Tests.EditMode
{
    /// <summary>
    /// TEC-06 acceptance: the on-disk folder tree and the assembly boundary
    /// table match Production Bible §L.1.1/§L.1.2. The audit deliberately reads
    /// the real project folders and asmdef JSON rather than trusting a report.
    /// </summary>
    public sealed class Phase7AB2FolderAuditTests
    {
        private const string Project = "Assets/_Project";

        private static readonly string[] RequiredFolders =
        {
            "Art",
            "Animations",
            "Audio",
            "Data/Missions",
            "Data/Objectives",
            "Data/Dialogue",
            "Data/Items",
            "Data/Enemies",
            "Data/Encounters",
            "Data/Frames",
            "Data/Weather",
            "Data/Difficulty",
            "Prefabs/Player",
            "Prefabs/AI",
            "Prefabs/Props",
            "Prefabs/Official",
            "Prefabs/UI",
            "Scenes",
            "Scripts/Core",
            "Scripts/Data",
            "Scripts/Gameplay",
            "Scripts/AI",
            "Scripts/UI",
            "Scripts/Audio",
            "Scripts/Editor",
            "Settings/URP",
            "Settings/Input",
            "Settings/Addressables",
            "UI"
        };

        private static readonly string[] RequiredAssemblies =
        {
            "Scripts/Core/NexusForge.Core.asmdef",
            "Scripts/Data/NexusForge.Data.asmdef",
            "Scripts/Gameplay/NexusForge.Gameplay.asmdef",
            "Scripts/AI/NexusForge.AI.asmdef",
            "Scripts/UI/NexusForge.UI.asmdef",
            "Scripts/Audio/NexusForge.Audio.asmdef",
            "Scripts/Editor/NexusForge.Editor.asmdef"
        };

        private sealed class AssemblyDefinition
        {
            public string name;
            public string[] references;
            public string[] includePlatforms;
        }

        [Test]
        public void FolderAudit_RequiredTreeExistsAndLegacyRootsAreGone()
        {
            for (int i = 0; i < RequiredFolders.Length; i++)
            {
                string path = Project + "/" + RequiredFolders[i];
                Assert.IsTrue(AssetDatabase.IsValidFolder(path),
                    "Required §L.1.1 folder is missing: " + path);
            }

            Assert.IsTrue(AssetDatabase.IsValidFolder("Assets/Tests/EditMode"),
                "Assets/Tests/EditMode is missing.");
            Assert.IsTrue(AssetDatabase.IsValidFolder("Assets/Tests/PlayMode"),
                "Assets/Tests/PlayMode is missing.");

            string[] removed =
            {
                "Assets/Scenes", "Assets/Settings", "Assets/Editor", "_Project/Tests",
                "_Project/Data/Phase5", "_Project/Data/Phase6", "_Project/Data/Phase7A"
            };
            for (int i = 0; i < removed.Length; i++)
            {
                string path = removed[i].StartsWith("Assets/")
                    ? removed[i]
                    : "Assets/" + removed[i];
                Assert.IsFalse(AssetDatabase.IsValidFolder(path),
                    "Legacy folder still exists outside §L.1.1: " + path);
            }
        }

        [Test]
        public void FolderAudit_AllRuntimeScriptsLiveInTheirAssemblyFolder()
        {
            string scripts = Project + "/Scripts";
            string[] roots = { "Core", "Data", "Gameplay", "AI", "UI", "Audio", "Editor" };
            string[] files = Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories);

            for (int i = 0; i < files.Length; i++)
            {
                string relative = files[i].Substring(scripts.Length + 1).Replace('\\', '/');
                bool placed = roots.Any(root => relative.StartsWith(root + "/",
                    StringComparison.Ordinal));
                Assert.IsTrue(placed,
                    "Runtime script is outside the seven §L.1.1 script folders: " + relative);
            }

            Assert.IsFalse(Directory.Exists("Assets/Editor"),
                "The old Assets/Editor root must not contain scripts.");
            Assert.IsFalse(Directory.Exists(Project + "/Tests"),
                "The old _Project/Tests root must not contain tests.");
        }

        [Test]
        public void FolderAudit_AssemblyDefinitionsMatchTheBoundaryTable()
        {
            var assemblies = new Dictionary<string, AssemblyDefinition>(StringComparer.Ordinal);
            for (int i = 0; i < RequiredAssemblies.Length; i++)
            {
                string path = Project + "/" + RequiredAssemblies[i];
                Assert.IsTrue(File.Exists(path), "Assembly definition missing: " + path);
                var definition = JsonUtility.FromJson<AssemblyDefinition>(
                    File.ReadAllText(path));
                Assert.IsNotNull(definition, "Cannot parse " + path);
                assemblies[definition.name] = definition;
            }

            Assert.AreEqual("NexusForge.Core", assemblies["NexusForge.Core"].name);
            AssertNoReferences(assemblies["NexusForge.Core"], "NexusForge.Data",
                "NexusForge.Gameplay", "NexusForge.AI", "NexusForge.UI",
                "NexusForge.Audio");

            AssertHasReferences(assemblies["NexusForge.Data"], "NexusForge.Core");
            AssertNoReferences(assemblies["NexusForge.Data"], "NexusForge.Gameplay",
                "NexusForge.AI", "NexusForge.UI", "NexusForge.Audio");

            AssemblyDefinition gameplay = assemblies["NexusForge.Gameplay"];
            AssertHasReferences(gameplay, "NexusForge.Core", "NexusForge.Data");
            AssertNoReferences(gameplay, "NexusForge.AI", "NexusForge.UI",
                "NexusForge.Audio");

            AssemblyDefinition ai = assemblies["NexusForge.AI"];
            AssertHasReferences(ai, "NexusForge.Core", "NexusForge.Data",
                "NexusForge.Gameplay");
            AssertNoReferences(ai, "NexusForge.UI", "NexusForge.Audio");

            AssemblyDefinition ui = assemblies["NexusForge.UI"];
            AssertHasReferences(ui, "NexusForge.Core", "NexusForge.Data",
                "NexusForge.Gameplay");
            AssertNoReferences(ui, "NexusForge.AI", "NexusForge.Audio");

            AssemblyDefinition audio = assemblies["NexusForge.Audio"];
            AssertHasReferences(audio, "NexusForge.Core", "NexusForge.Data");
            AssertNoReferences(audio, "NexusForge.Gameplay", "NexusForge.AI",
                "NexusForge.UI");

            AssertHasReferences(assemblies["NexusForge.Editor"], "NexusForge.Core",
                "NexusForge.Data", "NexusForge.Gameplay", "NexusForge.AI",
                "NexusForge.UI", "NexusForge.Audio");

            Assert.IsTrue(File.Exists("Assets/Tests/EditMode/NexusForge.Tests.asmdef"),
                "The NexusForge.Tests EditMode assembly definition is missing.");
            var tests = JsonUtility.FromJson<AssemblyDefinition>(
                File.ReadAllText("Assets/Tests/EditMode/NexusForge.Tests.asmdef"));
            AssertHasReferences(tests, "NexusForge.Core", "NexusForge.Data",
                "NexusForge.Gameplay", "NexusForge.AI", "NexusForge.UI",
                "NexusForge.Audio", "NexusForge.Editor");

            Assert.IsTrue(File.Exists(
                    "Assets/Tests/PlayMode/NexusForge.Tests.PlayMode.asmdef"),
                "The PlayMode test assembly definition is missing.");
            var playModeTests = JsonUtility.FromJson<AssemblyDefinition>(
                File.ReadAllText("Assets/Tests/PlayMode/NexusForge.Tests.PlayMode.asmdef"));
            AssertHasReferences(playModeTests, "NexusForge.Core", "NexusForge.Data",
                "NexusForge.Gameplay", "NexusForge.AI", "NexusForge.UI",
                "NexusForge.Audio");
        }

        [Test]
        public void FolderAudit_ContentTypesLiveInTheirTargetDataFolders()
        {
            AssertAssetFolder("t:MissionDefinition", "Data/Missions");
            AssertAssetFolder("t:ObjectiveDefinition", "Data/Objectives");
            AssertAssetFolder("t:DialogueGraph", "Data/Dialogue");
            AssertAssetFolder("t:EnemyDefinition", "Data/Enemies");
            AssertAssetFolder("t:EncounterDefinition", "Data/Encounters");
            AssertAssetFolder("t:FrameDefinition", "Data/Frames");
            AssertAssetFolder("t:RegionCatalog", "Data/Regions");
            AssertAssetFolder("t:Phase6ContentCatalog", "Data/Items");
            AssertAssetFolder("t:Phase7AContentCatalog", "Resources/Phase7A");

            string[] prefabs = AssetDatabase.FindAssets("t:Prefab",
                new[] { Project + "/Prefabs" });
            string[] prefabRoots =
            {
                Project + "/Prefabs/Player/", Project + "/Prefabs/AI/",
                Project + "/Prefabs/Props/", Project + "/Prefabs/Official/",
                Project + "/Prefabs/UI/"
            };
            for (int i = 0; i < prefabs.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(prefabs[i]);
                Assert.IsTrue(prefabRoots.Any(root => path.StartsWith(root,
                        StringComparison.Ordinal)),
                    "Prefab is outside the §L.1.1 prefab roots: " + path);
            }

            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
            {
                Assert.IsTrue(scenes[i].path.StartsWith(Project + "/Scenes/",
                        StringComparison.Ordinal),
                    "Build scene is outside §L.1.1 Scenes: " + scenes[i].path);
            }
        }

        private static void AssertAssetFolder(string filter, string relativeFolder)
        {
            string expected = Project + "/" + relativeFolder + "/";
            string[] guids = AssetDatabase.FindAssets(filter);
            Assert.That(guids.Length, Is.GreaterThan(0), "No assets found for " + filter);
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                Assert.IsTrue(path.StartsWith(expected, StringComparison.Ordinal),
                    path + " is not under " + expected);
            }
        }

        private static void AssertHasReferences(AssemblyDefinition definition,
            params string[] expected)
        {
            for (int i = 0; i < expected.Length; i++)
                Assert.IsTrue(HasReference(definition, expected[i]),
                    definition.name + " is missing reference " + expected[i]);
        }

        private static void AssertNoReferences(AssemblyDefinition definition,
            params string[] forbidden)
        {
            for (int i = 0; i < forbidden.Length; i++)
                Assert.IsFalse(HasReference(definition, forbidden[i]),
                    definition.name + " must not reference " + forbidden[i]);
        }

        private static bool HasReference(AssemblyDefinition definition, string name)
        {
            return definition.references != null &&
                   definition.references.Contains(name, StringComparer.Ordinal);
        }
    }
}
