using System;
using LastSignal.Survival;
using UnityEditor;
using UnityEngine;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Builds the first-person multitool prefab from the imported Blender FBX.
    /// The prefab is parented to the view camera at runtime, so the model is a
    /// held tool rather than a world pickup.
    /// </summary>
    public static class Phase7AToolBuilder
    {
        public const string ModelPath =
            "Assets/_Project/Art/Custom/Models/Tools/PROP_Multitool_A.fbx";
        public const string PrefabFolder = "Assets/_Project/Prefabs/Player";
        public const string PrefabPath = PrefabFolder + "/MultitoolView.prefab";

        [MenuItem("LAST SIGNAL/Phase 7A - Build Multitool Prefab")]
        public static void BuildPrefab()
        {
            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (modelAsset == null)
                throw new InvalidOperationException("Multitool FBX is missing: " + ModelPath);

            ConfigureImporter();

            if (!AssetDatabase.IsValidFolder(PrefabFolder))
            {
                EnsureFolder(PrefabFolder);
            }

            var root = new GameObject("MultitoolView");
            var view = root.AddComponent<MultitoolView>();
            GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
            model.name = "PROP_Multitool_A";
            model.transform.SetParent(root.transform, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;

            Transform conditionTransform = FindDeep(model.transform, "Multitool_ConditionLight");
            Renderer conditionLight = conditionTransform != null
                ? conditionTransform.GetComponent<Renderer>()
                : null;
            bool conditionLightWired = conditionLight != null;

            var serialized = new SerializedObject(view);
            serialized.FindProperty("modelRoot").objectReferenceValue = model;
            serialized.FindProperty("toolPivot").objectReferenceValue = model.transform;
            serialized.FindProperty("conditionLight").objectReferenceValue = conditionLight;
            SerializedProperty renderers = serialized.FindProperty("conditionRenderers");
            renderers.arraySize = conditionLight != null ? 1 : 0;
            if (conditionLight != null)
                renderers.GetArrayElementAtIndex(0).objectReferenceValue = conditionLight;
            serialized.FindProperty("restPosition").vector3Value =
                new Vector3(0.20f, -0.14f, 0.38f);
            serialized.FindProperty("restEuler").vector3Value =
                new Vector3(8f, -14f, -4f);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            UnityEngine.Object.DestroyImmediate(root);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[PHASE7A] Multitool prefab written to " + PrefabPath +
                      " (condition light: " + conditionLightWired + ").");
        }

        private static void ConfigureImporter()
        {
            var importer = AssetImporter.GetAtPath(ModelPath) as ModelImporter;
            if (importer == null) return;
            bool changed = false;
            if (!importer.isReadable)
            {
                importer.isReadable = true;
                changed = true;
            }
            if (changed) importer.SaveAndReimport();
        }

        private static Transform FindDeep(Transform parent, string name)
        {
            if (parent.name == name) return parent;
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform found = FindDeep(parent.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            EnsureFolder(path.Substring(0, slash));
            AssetDatabase.CreateFolder(path.Substring(0, slash),
                path.Substring(slash + 1));
        }
    }
}
