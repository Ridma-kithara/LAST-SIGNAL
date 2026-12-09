using System.Linq;
using LastSignal.Player;
using LastSignal.World;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastSignal.EditorTools
{
    public static class Phase5Diagnostics
    {
        public static void DumpModel()
        {
            DumpPrefab("Assets/_Project/Prefabs/Props/Phase5/VEG_Hora_A.prefab");
            DumpPrefab("Assets/_Project/Prefabs/Props/Phase5/ANI_WildBoar_A.prefab");
            DumpPrefab("Assets/_Project/Prefabs/Props/Phase5/CHR_Rowan_Phase5.prefab");
        }

        public static void DumpScene()
        {
            var scene = EditorSceneManager.OpenScene(
                "Assets/_Project/Scenes/Island_Phase5.unity", OpenSceneMode.Single);
            var roots = scene.GetRootGameObjects();
            Debug.Log("[P5DIAG] scene roots=" + roots.Length);
            foreach (var group in roots.GroupBy(r => r.name.Split('_')[0])
                         .OrderByDescending(g => g.Count()))
                Debug.Log("[P5DIAG] group " + group.Key + " count=" + group.Count());

            var agents = Object.FindObjectsByType<WildlifeAgent>();
            Debug.Log("[P5DIAG] agents=" + agents.Length + " species=" +
                      string.Join(",", agents.GroupBy(a => a.Profile == null
                              ? "NULL" : a.Profile.speciesId)
                          .Select(g => g.Key + ":" + g.Count())));
            int noController = 0;
            int noProfile = 0;
            int noCollider = 0;
            foreach (var agent in agents)
            {
                Animator animator = agent.GetComponentInChildren<Animator>(true);
                if (animator == null || animator.runtimeAnimatorController == null)
                    noController++;
                if (agent.Profile == null) noProfile++;
                if (agent.GetComponent<Collider>() == null) noCollider++;
            }
            Debug.Log("[P5DIAG] agents noController=" + noController + " noProfile=" +
                      noProfile + " noCollider=" + noCollider);

            var plants = Object.FindObjectsByType<VegetationSpecies>();
            Debug.Log("[P5DIAG] vegetation=" + plants.Length + " species=" +
                      plants.Select(p => p.SpeciesId).Distinct().Count());
            foreach (var group in plants.GroupBy(p => p.SpeciesId).OrderBy(g => g.Key))
            {
                string ids = string.Join(",", group.Select(p => p.ScientificName)
                    .Distinct());
                int lod = group.Count(p => p.GetComponent<LODGroup>() != null);
                int coll = group.Count(p => p.GetComponent<Collider>() != null);
                Debug.Log("[P5DIAG] plant " + group.Key + " n=" + group.Count() +
                          " lod=" + lod + " col=" + coll + " sci=" + ids);
            }

            var player = GameObject.Find("PLAYER_Island");
            if (player != null)
            {
                var rig = player.GetComponentInChildren<CharacterRigController>(true);
                var animator = player.GetComponentInChildren<Animator>(true);
                var controller = animator != null
                    ? animator.runtimeAnimatorController as AnimatorController
                    : null;
                Debug.Log("[P5DIAG] player rig=" + (rig != null) + " animator=" +
                          (animator != null) + " avatar=" +
                          (animator != null && animator.avatar != null) + " states=" +
                          (controller != null
                              ? string.Join(",", controller.layers[0].stateMachine.states
                                  .Select(s => s.state.name))
                              : "NULL"));
                if (rig != null)
                    Debug.Log("[P5DIAG] grips L=" + (rig.LeftHandAnchor != null) +
                              " R=" + (rig.RightHandAnchor != null) +
                              " two=" + (rig.TwoHandAnchor != null) +
                              " rightErr=" + rig.RightHandAnchorError().ToString("F4") +
                              " leftErr=" + rig.LeftHandAnchorError().ToString("F4"));
                var cam = Object.FindAnyObjectByType<ThirdPersonCameraRig>();
                Debug.Log("[P5DIAG] camera=" + (cam != null));
            }

            Debug.Log("[P5DIAG] clock=" +
                      (Object.FindAnyObjectByType<IslandTimeOfDay>() != null) +
                      " weather=" +
                      (Object.FindAnyObjectByType<IslandWeather>() != null) +
                      " ambience=" +
                      (Object.FindAnyObjectByType<AmbienceDirector>() != null) +
                      " horror=" +
                      Object.FindObjectsByType<HorrorAtmosphereZone>().Length +
                      " manager=" +
                      (Object.FindAnyObjectByType<WildlifeManager>() != null));

            int missingScripts = 0;
            int missingMaterials = 0;
            int missingMeshes = 0;
            foreach (var root in roots)
            foreach (var component in root.GetComponentsInChildren<Component>(true))
            {
                if (component == null)
                {
                    missingScripts++;
                    continue;
                }
                if (component is MeshRenderer || component is SkinnedMeshRenderer)
                {
                    var renderer = (Renderer)component;
                    foreach (var material in renderer.sharedMaterials)
                        if (material == null) missingMaterials++;
                    if (component is MeshRenderer mesh && mesh.GetComponent<MeshFilter>() != null &&
                        mesh.GetComponent<MeshFilter>().sharedMesh == null)
                        missingMeshes++;
                }
            }
            Debug.Log("[P5DIAG] missing scripts=" + missingScripts + " materials=" +
                      missingMaterials + " meshes=" + missingMeshes);
        }

        private static void DumpPrefab(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Debug.Log("[P5DIAG] ==== " + path + " " + (prefab != null));
            if (prefab == null) return;

            var group = prefab.GetComponent<LODGroup>();
            if (group != null)
            {
                foreach (var lod in group.GetLODs())
                {
                    Debug.Log("[P5DIAG] LOD h=" + lod.screenRelativeTransitionHeight + " " +
                              string.Join(",", lod.renderers.Select(r => r == null
                                  ? "NULL" : r.name + ":" + string.Join("/",
                                      r.sharedMaterials.Select(m => m == null ? "NULL" : m.name)))));
                }
            }

            foreach (var renderer in prefab.GetComponentsInChildren<Renderer>(true))
            {
                Debug.Log("[P5DIAG] R " + renderer.name + " mats=" +
                          string.Join(",", renderer.sharedMaterials.Select(m =>
                              m == null ? "NULL" : m.name)));
            }

            var agent = prefab.GetComponent<WildlifeAgent>();
            if (agent != null)
            {
                Debug.Log("[P5DIAG] agent profile=" +
                          (agent.Profile == null ? "NULL" : agent.Profile.speciesId));
            }

            var rig = prefab.GetComponent<CharacterRigController>();
            if (rig != null)
            {
                Debug.Log("[P5DIAG] rig anchors L=" + (rig.LeftHandAnchor != null) +
                          " R=" + (rig.RightHandAnchor != null) +
                          " two=" + (rig.TwoHandAnchor != null) +
                          " rightErr=" + rig.RightHandAnchorError().ToString("F4") +
                          " leftErr=" + rig.LeftHandAnchorError().ToString("F4"));
            }

            var animator = prefab.GetComponent<Animator>() ??
                           prefab.GetComponentInChildren<Animator>(true);
            if (animator != null)
            {
                Debug.Log("[P5DIAG] animator avatar=" + (animator.avatar != null) +
                          " controller=" + (animator.runtimeAnimatorController != null
                              ? animator.runtimeAnimatorController.name : "NULL"));
                var controller = animator.runtimeAnimatorController as AnimatorController;
                if (controller != null)
                {
                    Debug.Log("[P5DIAG] states=" + string.Join(",",
                        controller.layers[0].stateMachine.states.Select(s => s.state.name)));
                }
            }
        }
    }
}
