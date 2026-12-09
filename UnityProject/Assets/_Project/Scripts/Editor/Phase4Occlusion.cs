using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastSignal.EditorTools
{
    /// <summary>
    /// Bakes Umbra occlusion data for the authored island. The scene is marked
    /// with BatchingStatic / OccluderStatic / OccludeeStatic when it is built;
    /// this step turns those flags into actual runtime culling data.
    /// </summary>
    public static class Phase4Occlusion
    {
        public static void Bake()
        {
            var scene = EditorSceneManager.OpenScene(Phase4IslandBuilder.ScenePath,
                OpenSceneMode.Single);
            StaticOcclusionCulling.Clear();
            StaticOcclusionCulling.Compute();
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[PHASE4] Occlusion culling baked; umbra data bytes = " +
                      StaticOcclusionCulling.umbraDataSize);
        }
    }
}
