using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LastSignal.Interaction;
using LastSignal.Survival;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Phase 7A B3 scene wiring. It replaces the event-only Phase 3 prompts on
    /// the official crate and cables with the real B3 behaviours, adds the
    /// weight-tested bridge trigger and places the two authored splice-kit
    /// pickups. The same method runs at the end of the Phase 6 builder so a
    /// scarf rebuild cannot lose B3.
    /// </summary>
    public static class Phase7AB3Wiring
    {
        public const string ScenePath = "Assets/_Project/Scenes/Island_Phase6.unity";
        public const string CatalogPath =
            "Assets/_Project/Data/Items/Phase6ContentCatalog.asset";
        private const string MaterialFolder = "Assets/_Project/Art/Phase6/Materials";
        private const string ProjectRoot =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL";
        private const string LogPath =
            "Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_WIRING.txt";

        [MenuItem("LAST SIGNAL/Phase 7A B3 - Wire Official Assets")]
        public static void Run()
        {
            var log = new StringBuilder();
            log.AppendLine("LAST SIGNAL - PHASE 7A B3 SCENE WIRING");
            log.AppendLine("Generated UTC: " + DateTime.UtcNow.ToString("u"));
            log.AppendLine("Unity: " + Application.unityVersion);
            log.AppendLine("Scene: " + ScenePath);
            log.AppendLine();

            try
            {
                RefreshCatalog(log);
                Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                Apply(log);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                log.AppendLine();
                log.AppendLine("RESULT: PASS");
                Write(log);
                Debug.Log("[PHASE7A-B3] Wiring written to " + ScenePath);
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                log.AppendLine();
                log.AppendLine("RESULT: FAIL");
                log.AppendLine(exception.ToString());
                Write(log);
                Debug.LogError("[PHASE7A-B3] Wiring failed: " + exception);
                if (Application.isBatchMode) EditorApplication.Exit(1);
                else throw;
            }
        }

        /// <summary>
        /// Applies the B3 wiring to the currently open Phase 6 scene. Safe to
        /// call more than once: behaviours are reconfigured and the authored
        /// pickups are replaced by name rather than duplicated.
        /// </summary>
        public static void Apply(StringBuilder log = null)
        {
            if (log == null) log = new StringBuilder();

            GameObject crate = Require("OFFICIAL_Crate_Camp");
            Strip<SimpleInteractable>(crate);
            SearchableCrate searchable = GetOrAdd<SearchableCrate>(crate);
            searchable.ConfigureCrate("camp_crate", "crate", "b3.crate.camp.searched",
                2.5f, new List<CrateLootEntry>
                {
                    new CrateLootEntry { itemId = "splice_kit", amount = 1 },
                    new CrateLootEntry { itemId = "cloth", amount = 2 },
                    new CrateLootEntry { itemId = "bandage", amount = 1 }
                });
            log.AppendLine("crate: OFFICIAL_Crate_Camp -> SearchableCrate (splice_kit x1, cloth x2, bandage x1)");

            WireCable("OFFICIAL_Cable_Camp", "camp_cable", "b3.cable.camp.spliced", 6f, log);
            WireCable("OFFICIAL_Cable_Relay_A", "relay_cable_a", "b3.cable.relay_a.spliced", 8f, log);
            WireCable("OFFICIAL_Cable_Relay_B", "relay_cable_b", "b3.cable.relay_b.spliced", 8f, log);

            GameObject bridge = Require("STR_Bridge_Stream");
            Transform existingTrigger = bridge.transform.Find("B3_BridgeTrigger");
            GameObject triggerObject = existingTrigger != null
                ? existingTrigger.gameObject
                : new GameObject("B3_BridgeTrigger");
            if (existingTrigger == null) triggerObject.transform.SetParent(bridge.transform, false);
            // The asset's walkable surface sits about 0.9 m above the bank at
            // its crown, so the trigger spans the full walking height rather
            // than only the nominal deck line.
            triggerObject.transform.localPosition = new Vector3(0f, 2.8f, 0f);
            triggerObject.transform.localRotation = Quaternion.identity;
            var trigger = GetOrAdd<BoxCollider>(triggerObject);
            trigger.isTrigger = true;
            trigger.center = Vector3.zero;
            trigger.size = new Vector3(1.9f, 2.0f, 8.0f);

            // A kinematic body makes trigger callbacks reliable for the
            // CharacterController, which drives the player capsule.
            var triggerBody = GetOrAdd<Rigidbody>(triggerObject);
            triggerBody.isKinematic = true;
            triggerBody.useGravity = false;

            // Trigger messages are delivered to the collider's GameObject, so
            // the traversal component lives on the trigger child. A component
            // left on the bridge root by an earlier wiring pass is removed.
            Strip<BridgeTraversal>(bridge);
            BridgeTraversal traversal = GetOrAdd<BridgeTraversal>(triggerObject);
            traversal.ConfigureBridge("stream_bridge", "b3.bridge.stream.crossed", 35f, trigger);
            log.AppendLine("bridge: STR_Bridge_Stream/B3_BridgeTrigger -> BridgeTraversal (35 kg limit, 1.9 x 2.0 x 8.0 m deck volume)");

            Transform bench = Require("P6_CRAFT_Bench").transform;
            Vector3 campKit = bench.position + bench.up * 0.98f +
                              bench.right * 0.65f - bench.forward * 0.15f;
            CreateSpliceKit("P6_PICKUP_splice_kit_camp", campKit, 22f, log);
            CreateSpliceKit("P6_PICKUP_splice_kit_relay",
                new Vector3(23.1f, 9.14f, -13.9f), -34f, log);
        }

        private static void RefreshCatalog(StringBuilder log)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<Phase6ContentCatalog>(CatalogPath);
            if (catalog == null)
                throw new InvalidOperationException("Phase 6 content catalog missing: " + CatalogPath);

            catalog.items = Phase6Content.BuildItems();
            catalog.recipes = Phase6Content.BuildRecipes();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();

            ItemDefinition spliceKit = Phase6Content.GetItem("splice_kit");
            if (spliceKit == null)
                throw new InvalidOperationException("splice_kit did not validate in the content catalog.");
            log.AppendLine("catalog: splice_kit present (" + spliceKit.displayName +
                           ", stack " + spliceKit.maxStack + ", " + spliceKit.weight + " kg)");
        }

        private static void WireCable(string objectName, string id, string flag, float cost,
            StringBuilder log)
        {
            GameObject cable = Require(objectName);
            Strip<SimpleInteractable>(cable);
            SpliceableCable spliceable = GetOrAdd<SpliceableCable>(cable);
            spliceable.ConfigureCable(id, "cable", flag, 2.5f, cost);
            log.AppendLine("cable: " + objectName + " -> SpliceableCable (" + id +
                           ", -" + cost.ToString("F0") + " condition, splice_kit)");
        }

        private static void CreateSpliceKit(string name, Vector3 position, float yaw,
            StringBuilder log)
        {
            GameObject existing = GameObject.Find(name);
            if (existing != null) Object.DestroyImmediate(existing);

            var root = new GameObject(name);
            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.16f, 0f);
            collider.size = new Vector3(0.56f, 0.4f, 0.56f);
            collider.isTrigger = true;

            var pickup = root.AddComponent<ItemPickup>();
            pickup.ConfigurePickup("splice_kit", 1);
            BuildSpliceKitVisual(root.transform);

            log.AppendLine("pickup: " + name + " at " + position.ToString("F3"));
        }

        private static void BuildSpliceKitVisual(Transform root)
        {
            Material metal = Mat("P6_Metal");
            Material rust = Mat("P6_RustMetal");
            Material cloth = Mat("P6_Cloth");

            var visual = new GameObject("Visual").transform;
            visual.SetParent(root, false);

            Part(visual, "Case", PrimitiveType.Cube, new Vector3(0f, 0.07f, 0f),
                new Vector3(0.34f, 0.12f, 0.24f), metal);
            Part(visual, "Lid", PrimitiveType.Cube, new Vector3(0f, 0.135f, 0f),
                new Vector3(0.35f, 0.02f, 0.25f), rust);
            Part(visual, "Tape", PrimitiveType.Cylinder, new Vector3(0.08f, 0.09f, -0.17f),
                new Vector3(0.12f, 0.035f, 0.12f), cloth, Quaternion.Euler(0f, 0f, 90f));
            Part(visual, "Wire", PrimitiveType.Cube, new Vector3(-0.09f, 0.16f, 0.14f),
                new Vector3(0.2f, 0.02f, 0.02f), rust);
        }

        private static GameObject Part(Transform parent, string name, PrimitiveType type,
            Vector3 localPosition, Vector3 localScale, Material material,
            Quaternion? rotation = null)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            if (rotation.HasValue) part.transform.localRotation = rotation.Value;
            var collider = part.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
            var renderer = part.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }
            return part;
        }

        private static Material Mat(string name)
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(
                MaterialFolder + "/" + name + ".mat");
            if (material == null)
                throw new InvalidOperationException("Missing Phase 6 material: " + name);
            return material;
        }

        private static GameObject Require(string name)
        {
            GameObject found = GameObject.Find(name);
            if (found == null)
                throw new InvalidOperationException("Required scene object missing: " + name);
            return found;
        }

        private static void Strip<T>(GameObject gameObject) where T : Component
        {
            T[] components = gameObject.GetComponents<T>();
            for (int i = 0; i < components.Length; i++)
                if (components[i] != null) Object.DestroyImmediate(components[i]);
        }

        private static T GetOrAdd<T>(GameObject gameObject) where T : Component
        {
            T component = gameObject.GetComponent<T>();
            return component != null ? component : gameObject.AddComponent<T>();
        }

        private static void Write(StringBuilder log)
        {
            string absolute = Path.Combine(ProjectRoot, LogPath);
            Directory.CreateDirectory(Path.GetDirectoryName(absolute) ?? ProjectRoot);
            File.WriteAllText(absolute, log.ToString());
        }
    }
}
