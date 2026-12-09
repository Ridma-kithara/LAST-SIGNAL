using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastSignal.Interaction;
using LastSignal.Survival;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Read-only Phase 7A B3 scene audit. It records exactly what is present in
    /// the playable Phase 6 scene before the B3 integration edits, including the
    /// official wrapper instances, their interaction components, the bridge
    /// collider/deck geometry and any B3-specific behaviour components.
    /// </summary>
    public static class Phase7AB3SceneAudit
    {
        public const string ScenePath = "Assets/_Project/Scenes/Island_Phase6.unity";
        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        private const string OutputPath =
            "Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_SCENE_AUDIT.txt";

        private static readonly string[] KnownNames =
        {
            "STR_Bridge_Stream",
            "OFFICIAL_Crate_Camp",
            "OFFICIAL_Cable_Camp",
            "OFFICIAL_Cable_Relay_A",
            "OFFICIAL_Cable_Relay_B",
            "CRATE_Carry_A",
            "CRATE_Carry_B",
            "CRATE_Carry_C",
            "CRATE_Carry_Relay"
        };

        [MenuItem("LAST SIGNAL/Phase 7A B3 - Scene Audit")]
        public static void Run()
        {
            var report = new StringBuilder();
            report.AppendLine("LAST SIGNAL - PHASE 7A B3 SCENE AUDIT");
            report.AppendLine("Generated UTC: " + DateTime.UtcNow.ToString("u"));
            report.AppendLine("Unity: " + Application.unityVersion);
            report.AppendLine("Scene: " + ScenePath);
            report.AppendLine("Mode: read-only");
            report.AppendLine();

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                report.AppendLine("ERROR: scene asset missing.");
                Write(report);
                Fail();
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            report.AppendLine("Scene root count: " + scene.rootCount);
            report.AppendLine();

            report.AppendLine("== Known B3 objects ==");
            var all = Object.FindObjectsByType<Transform>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (string known in KnownNames)
            {
                Transform[] matches = all.Where(t => t != null && t.name == known).ToArray();
                report.AppendLine(known + ": " + matches.Length);
                foreach (Transform match in matches)
                    DumpTransform(report, match, "  ");
            }

            report.AppendLine();
            report.AppendLine("== Wrapper-name matches ==");
            string[] wrapperNames =
            {
                "PRP_Crate_Wooden_A", "PRP_Cable_Power_A", "STR_Bridge_Kakoyto_A"
            };
            foreach (string wrapper in wrapperNames)
            {
                Transform[] matches = all.Where(t => t != null &&
                    (t.name == wrapper || t.name.StartsWith(wrapper + " ("))).ToArray();
                report.AppendLine(wrapper + ": " + matches.Length);
                foreach (Transform match in matches)
                    DumpTransform(report, match, "  ");
            }

            report.AppendLine();
            report.AppendLine("== All interaction prompts (target name / verb / component) ==");
            var interactables = Object.FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include, FindObjectsSortMode.None)
                .OfType<IInteractable>()
                .ToArray();
            report.AppendLine("Interactable count: " + interactables.Length);
            foreach (IInteractable interactable in interactables)
            {
                var behaviour = interactable as MonoBehaviour;
                if (behaviour == null) continue;
                InteractionPrompt prompt = interactable.GetPrompt();
                report.AppendLine("  " + behaviour.gameObject.name + " [" +
                    behaviour.GetType().Name + "] target='" + prompt.TargetName +
                    "' verb='" + prompt.Verb + "' text='" + prompt.Text + "'");
            }

            report.AppendLine();
            report.AppendLine("== Official crate behaviour ==");
            DumpBehaviour<SimpleInteractable>(report, "OFFICIAL_Crate_Camp");
            DumpBehaviour<CarryableCrate>(report, "OFFICIAL_Crate_Camp");
            report.AppendLine("SpliceableCable on OFFICIAL_Cable_Camp: " +
                HasComponentNamed("OFFICIAL_Cable_Camp", "SpliceableCable"));

            report.AppendLine();
            report.AppendLine("== Bridge geometry ==");
            GameObject bridge = all.Where(t => t != null && t.name == "STR_Bridge_Stream")
                .Select(t => t.gameObject).FirstOrDefault();
            if (bridge == null)
            {
                report.AppendLine("STR_Bridge_Stream: MISSING");
            }
            else
            {
                report.AppendLine("STR_Bridge_Stream position: " +
                    bridge.transform.position.ToString("F3"));
                report.AppendLine("Prefab instance status: " +
                    PrefabUtility.GetPrefabInstanceStatus(bridge));
                var source = PrefabUtility.GetCorrespondingObjectFromSource(bridge);
                report.AppendLine("Corresponding source: " +
                    (source != null ? AssetDatabase.GetAssetPath(source) : "<none>"));
                MeshCollider[] meshColliders = bridge.GetComponentsInChildren<MeshCollider>(true);
                report.AppendLine("MeshCollider count: " + meshColliders.Length);
                foreach (MeshCollider collider in meshColliders)
                {
                    Bounds bounds = collider.bounds;
                    report.AppendLine("  " + collider.name + " convex=" + collider.convex +
                        " bounds center=" + bounds.center.ToString("F3") +
                        " size=" + bounds.size.ToString("F3") +
                        " maxY=" + bounds.max.y.ToString("F3"));
                }
                Collider[] colliders = bridge.GetComponentsInChildren<Collider>(true);
                report.AppendLine("All collider count: " + colliders.Length);
            }

            report.AppendLine();
            report.AppendLine("== B3 evidence hooks ==");
            report.AppendLine("SimpleInteractable on official crate: " +
                (FindBehaviour<SimpleInteractable>("OFFICIAL_Crate_Camp") != null));
            report.AppendLine("CarryableCrate on official crate: " +
                (FindBehaviour<CarryableCrate>("OFFICIAL_Crate_Camp") != null));
            report.AppendLine("SimpleInteractable on official cable: " +
                (FindBehaviour<SimpleInteractable>("OFFICIAL_Cable_Camp") != null));
            report.AppendLine("SpliceableCable on official cable: " +
                HasComponentNamed("OFFICIAL_Cable_Camp", "SpliceableCable"));
            report.AppendLine("BridgeTraversal on official bridge: " +
                HasComponentNamed("STR_Bridge_Stream", "BridgeTraversal"));
            report.AppendLine("Splice kit item: " +
                (Phase6Content.GetItem("splice_kit") != null));

            report.AppendLine();
            report.AppendLine("== Scene roots ==");
            foreach (GameObject root in scene.GetRootGameObjects())
                report.AppendLine("  " + root.name + " active=" + root.activeSelf);

            Write(report);
            Debug.Log("[PHASE7A-B3] Scene audit wrote " + OutputPath);
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        private static void DumpTransform(StringBuilder report, Transform transform, string indent)
        {
            report.AppendLine(indent + "path=" + Path(transform) +
                " active=" + transform.gameObject.activeInHierarchy +
                " pos=" + transform.position.ToString("F3") +
                " prefab=" + PrefabUtility.GetPrefabInstanceStatus(transform.gameObject));
            var source = PrefabUtility.GetCorrespondingObjectFromSource(transform.gameObject);
            report.AppendLine(indent + "source=" +
                (source != null ? AssetDatabase.GetAssetPath(source) : "<none>"));
            Component[] components = transform.GetComponents<Component>();
            report.AppendLine(indent + "components=" +
                string.Join(", ", components.Select(c => c == null ? "<MISSING>" : c.GetType().Name)));
        }

        private static void DumpBehaviour<T>(StringBuilder report, string objectName)
            where T : Component
        {
            T behaviour = FindBehaviour<T>(objectName);
            report.AppendLine(typeof(T).Name + " on " + objectName + ": " +
                (behaviour != null ? "PRESENT" : "ABSENT"));
        }

        private static T FindBehaviour<T>(string objectName) where T : Component
        {
            var all = Object.FindObjectsByType<Transform>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            Transform match = all.FirstOrDefault(t => t != null && t.name == objectName);
            return match != null ? match.GetComponent<T>() : null;
        }

        private static bool HasComponentNamed(string objectName, string typeName)
        {
            var all = Object.FindObjectsByType<Transform>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            Transform match = all.FirstOrDefault(t => t != null && t.name == objectName);
            if (match == null) return false;
            return match.GetComponentsInChildren<MonoBehaviour>(true)
                .Any(component => component != null && component.GetType().Name == typeName);
        }

        private static string Path(Transform transform)
        {
            var parts = new List<string>();
            Transform current = transform;
            while (current != null)
            {
                parts.Add(current.name);
                current = current.parent;
            }
            parts.Reverse();
            return string.Join("/", parts);
        }

        private static void Write(StringBuilder report)
        {
            string absolute = System.IO.Path.Combine(ProjectRoot, OutputPath);
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(absolute) ?? ProjectRoot);
            File.WriteAllText(absolute, report.ToString());
        }

        private static void Fail()
        {
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
