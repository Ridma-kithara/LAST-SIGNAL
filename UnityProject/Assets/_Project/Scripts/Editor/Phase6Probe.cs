using LastSignal.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastSignal.EditorTools
{
    public static class Phase6Probe
    {
        [MenuItem("LAST SIGNAL/Phase 6 - Probe Shelter")]
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Island_Phase6.unity",
                OpenSceneMode.Single);
            for (float z = -78f; z <= -66f; z += 2f)
            {
                var line = "z=" + z.ToString("F0") + " : ";
                for (float x = -19f; x <= -7f; x += 2f)
                    line += "(" + x.ToString("F0") + "," +
                            IslandLayout.Height(x, z).ToString("F2") + ") ";
                Debug.Log("[P6PROBE] " + line);
            }
            var shelter = GameObject.Find("P6_SHELTER_Dune");
            if (shelter != null)
            {
                Debug.Log("[P6PROBE] root=" + shelter.transform.position +
                          " rot=" + shelter.transform.eulerAngles);
                foreach (Transform child in shelter.transform)
                    Debug.Log("[P6PROBE] " + child.name + " world=" + child.position);
            }
            var camp = GameObject.Find("P6_CAMP_Station");
            if (camp != null)
                Debug.Log("[P6PROBE] camp=" + camp.transform.position);
            foreach (string name in new[]
                     {
                         "P6_CRAFT_Bench", "P6_CAMP_Station/StorageCrate",
                         "P6_RES_fruit_a", "P6_RES_fruit_b", "P6_RES_roots_a",
                         "P6_WRECK_Evidence/CargoPod"
                     })
            {
                var found = GameObject.Find(name);
                if (found != null)
                    Debug.Log("[P6PROBE] " + name + "=" + found.transform.position);
            }
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Island_Phase6.unity",
                OpenSceneMode.Single);
        }
    }
}
