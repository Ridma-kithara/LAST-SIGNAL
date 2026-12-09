using System.Collections.Generic;
using System.Linq;
using LastSignal.Player;
using LastSignal.World;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace LastSignal.Tests.EditMode
{
    /// <summary>
    /// Phase 5 asset-level acceptance tests. These inspect the authored prefabs
    /// and species profiles directly, so a broken import, missing clip or
    /// detached hand anchor fails before any scene is loaded.
    /// </summary>
    public sealed class Phase5AssetTests
    {
        const string PrefabRoot = "Assets/_Project/Prefabs/Props/Phase5";

        static IEnumerable<GameObject> Prefabs()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab",
                         new[] { PrefabRoot }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                    AssetDatabase.GUIDToAssetPath(guid));
                if (prefab != null) yield return prefab;
            }
        }

        [Test]
        public void VegetationLibraryHasTwelveDistinctSpecies()
        {
            var plants = Prefabs().Where(p => p.GetComponent<VegetationSpecies>() != null)
                .ToList();
            Assert.That(plants.Count, Is.EqualTo(12), "Vegetation prefab count");
            Assert.That(plants.Select(p => p.GetComponent<VegetationSpecies>().ScientificName)
                .Distinct().Count(), Is.EqualTo(12), "Unique scientific names");

            var triangles = new HashSet<int>();
            foreach (GameObject plant in plants)
            {
                var group = plant.GetComponent<LODGroup>();
                Assert.IsNotNull(group, plant.name + " has no LODGroup");
                Assert.That(group.lodCount, Is.EqualTo(3), plant.name + " LOD count");
                LOD[] lods = group.GetLODs();
                Assert.That(lods[0].screenRelativeTransitionHeight,
                    Is.GreaterThan(lods[1].screenRelativeTransitionHeight));
                Assert.That(lods[1].screenRelativeTransitionHeight,
                    Is.GreaterThan(lods[2].screenRelativeTransitionHeight));
                int t0 = Triangles(lods[0]);
                int t1 = Triangles(lods[1]);
                int t2 = Triangles(lods[2]);
                Assert.That(t0, Is.GreaterThan(t1), plant.name + " LOD0/LOD1 triangles");
                Assert.That(t1, Is.GreaterThan(t2), plant.name + " LOD1/LOD2 triangles");
                triangles.Add(t0);

                foreach (Renderer renderer in plant.GetComponentsInChildren<Renderer>(true))
                foreach (Material material in renderer.sharedMaterials)
                {
                    Assert.IsNotNull(material, plant.name + " has a null material");
                    Assert.IsTrue(material.shader.name.StartsWith("Universal Render Pipeline") ||
                                  material.shader.name.StartsWith("LAST SIGNAL/"),
                        plant.name + " uses " + material.shader.name);
                }
            }
            Assert.That(triangles.Count, Is.EqualTo(12), "Distinct vegetation meshes");
        }

        [Test]
        public void WildlifeLibraryHasEightSpeciesWithClips()
        {
            var animals = Prefabs().Where(p => p.GetComponent<WildlifeAgent>() != null)
                .ToList();
            Assert.That(animals.Count, Is.EqualTo(8), "Wildlife prefab count");
            Assert.That(animals.Select(p => p.GetComponent<WildlifeAgent>().Profile)
                .Where(p => p != null)
                .Select(p => p.scientificName).Distinct().Count(), Is.EqualTo(8));

            foreach (GameObject animal in animals)
            {
                var agent = animal.GetComponent<WildlifeAgent>();
                Assert.IsNotNull(agent.Profile, animal.name + " profile");
                Animator animator = animal.GetComponentInChildren<Animator>(true);
                Assert.IsNotNull(animator, animal.name + " animator");
                Assert.IsNotNull(animator.avatar, animal.name + " avatar");
                var controller = animator.runtimeAnimatorController as AnimatorController;
                Assert.IsNotNull(controller, animal.name + " controller");
                var states = controller.layers[0].stateMachine.states
                    .Select(s => s.state.name).ToHashSet();
                SpeciesProfile profile = agent.Profile;
                foreach (string clip in new[]
                         {
                             profile.idleClip, profile.walkClip, profile.runClip,
                             profile.eatClip, profile.fleeClip, profile.lookClip,
                             profile.callClip, profile.specialClip,
                         })
                {
                    if (string.IsNullOrEmpty(clip)) continue;
                    Assert.That(states.Contains(clip), Is.True,
                        animal.name + " is missing clip " + clip);
                }

                Assert.IsNotNull(animal.GetComponent<AudioSource>(),
                    animal.name + " audio source");
                if (animal.name.Contains("Butterfly"))
                    Assert.IsNull(animal.GetComponent<Collider>(),
                        "Butterfly should not have a body collider");
                else
                    Assert.IsNotNull(animal.GetComponent<Collider>(),
                        animal.name + " body collider");

                var group = animal.GetComponent<LODGroup>();
                Assert.IsNotNull(group, animal.name + " LODGroup");
                Assert.That(group.lodCount, Is.EqualTo(3), animal.name + " LOD count");
            }
        }

        [Test]
        public void RowanRigHasHandAnchorsOnSkeleton()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                PrefabRoot + "/CHR_Rowan_Phase5.prefab");
            Assert.IsNotNull(prefab);
            var rig = prefab.GetComponent<CharacterRigController>();
            Assert.IsNotNull(rig);
            Assert.IsTrue(rig.HasHandAnchors);
            Assert.That(rig.RightHandAnchorError(), Is.LessThan(0.02f));
            Assert.That(rig.LeftHandAnchorError(), Is.LessThan(0.02f));
            Transform rootBone = rig.FindBone("Root") ?? rig.FindBone("Hips");
            Assert.That(rootBone.GetComponentsInChildren<Transform>(true)
                .Count(t => !t.name.StartsWith("GRIP_") &&
                        !t.name.StartsWith("HIT_")), Is.EqualTo(180));

            int fingers = rig.Animator.GetComponentsInChildren<Transform>(true)
                .Count(t => t.name.StartsWith("Thumb") || t.name.StartsWith("Index") ||
                            t.name.StartsWith("Middle") || t.name.StartsWith("Ring") ||
                            t.name.StartsWith("Pinky"));
            Assert.That(fingers, Is.EqualTo(30));

            Assert.IsNotNull(rig.Animator.avatar);
            Assert.IsTrue(rig.Animator.avatar.isHuman, "Avatar is Humanoid");
            Assert.IsTrue(rig.Animator.avatar.isValid, "Humanoid avatar is valid");

            var controller = rig.Animator.runtimeAnimatorController as AnimatorController;
            Assert.IsNotNull(controller);
            var states = controller.layers[0].stateMachine.states
                .Select(s => s.state.name).ToHashSet();
            foreach (string clip in CharacterRigController.RequiredClips)
                Assert.That(states.Contains(clip), Is.True, "Missing Rowan clip " + clip);
        }

        [Test]
        public void RowanMeetsP01CharacterBudget()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                PrefabRoot + "/CHR_Rowan_Phase5.prefab");
            Assert.IsNotNull(prefab);

            var group = prefab.GetComponent<LODGroup>();
            Assert.IsNotNull(group, "Rowan LODGroup");
            Assert.That(group.lodCount, Is.EqualTo(4), "Rowan LOD count");
            LOD[] lods = group.GetLODs();
            int lod0 = Triangles(lods[0]);
            Assert.That(lod0, Is.LessThanOrEqualTo(60000), "LOD0 budget");
            Assert.That(lod0, Is.GreaterThanOrEqualTo(50000), "LOD0 realistic class");
            Assert.That(Triangles(lods[3]), Is.LessThanOrEqualTo(6200), "LOD3 budget");
            for (int i = 1; i < lods.Length; i++)
                Assert.That(Triangles(lods[i]), Is.LessThan(Triangles(lods[i - 1])),
                    "LOD" + i + " must be lighter than LOD" + (i - 1));

            var facial = prefab.GetComponent<FacialRigController>();
            Assert.IsNotNull(facial, "FacialRigController");
            Assert.That(facial.ShapeCount, Is.EqualTo(40), "Facial blend shapes");
            foreach (string viseme in FacialRigController.Visemes)
                Assert.IsTrue(facial.HasShape(viseme), "Missing viseme " + viseme);
            foreach (string expression in FacialRigController.Expressions)
                Assert.IsTrue(facial.HasShape(expression), "Missing expression " + expression);
            Assert.IsNotNull(prefab.GetComponent<AudioLipSync>(), "Lip sync driver");

            var hitVolumes = prefab.GetComponentsInChildren<Collider>(true)
                .Where(c => c.gameObject.name.StartsWith("HIT_")).ToList();
            Assert.That(hitVolumes.Count, Is.EqualTo(6), "Six hit volumes");

            var materials = prefab.GetComponentsInChildren<Renderer>(true)
                .SelectMany(r => r.sharedMaterials).Where(m => m != null)
                .Select(m => m.name).Distinct().ToList();
            Assert.That(materials.Count, Is.EqualTo(4), "Four character materials");
        }

        [Test]
        public void SharedCharacterSurfaceShaderIsUsedByHairAndGear()
        {
            Shader shader = Shader.Find("LAST SIGNAL/Character Surface");
            Assert.IsNotNull(shader, "Shared character shader");
            var names = new HashSet<string>();
            for (int i = 0; i < shader.GetPropertyCount(); i++)
                names.Add(shader.GetPropertyName(i));
            Assert.IsTrue(names.Contains("_HairSheen"));
            Assert.IsTrue(names.Contains("_WornContrast"));
            Assert.IsTrue(names.Contains("_WetGloss"));

            string source = System.IO.File.ReadAllText(
                "Assets/_Project/Art/Shaders/CharacterSurface.shader");
            Assert.IsTrue(source.Contains("_LS_Wetness"));
            Assert.IsTrue(source.Contains("_LS_Dread"));

            var hair = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/_Project/Art/Phase5/Materials/P01_MAT_Rowan_Hair.mat");
            var gear = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/_Project/Art/Phase5/Materials/P01_MAT_Rowan_Gear.mat");
            Assert.IsNotNull(hair, "Hair material");
            Assert.IsNotNull(gear, "Gear material");
            Assert.That(hair.shader, Is.EqualTo(shader), "Hair uses shared shader");
            Assert.That(gear.shader, Is.EqualTo(shader), "Gear uses shared shader");
        }

        [Test]
        public void RowanHumanoidRetargetsPose()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                PrefabRoot + "/CHR_Rowan_Phase5.prefab");
            Assert.IsNotNull(prefab);
            var rig = prefab.GetComponent<CharacterRigController>();
            Assert.IsNotNull(rig);
            Avatar avatar = rig.Animator.avatar;
            Assert.IsNotNull(avatar);
            Assert.IsTrue(avatar.isHuman && avatar.isValid);
            using (var handler = new HumanPoseHandler(avatar, rig.Animator.transform))
            {
                var pose = new HumanPose();
                handler.GetHumanPose(ref pose);
                Assert.That(pose.muscles, Is.Not.Null);
                Assert.That(pose.muscles.Length, Is.GreaterThan(0),
                    "Humanoid avatar exposes a retargetable muscle pose");
            }
        }

        [Test]
        public void FoliageShaderExposesPhase5InteractionGlobals()
        {
            Shader shader = Shader.Find("LAST SIGNAL/Foliage");
            Assert.IsNotNull(shader);
            var names = new HashSet<string>();
            for (int i = 0; i < shader.GetPropertyCount(); i++)
                names.Add(shader.GetPropertyName(i));
            Assert.IsTrue(names.Contains("_WindStrength"));
            Assert.IsTrue(names.Contains("_WindSpeed"));
            Assert.IsTrue(names.Contains("_Translucency"));

            string source = System.IO.File.ReadAllText(
                "Assets/_Project/Art/Shaders/Foliage.shader");
            Assert.IsTrue(source.Contains("_LS_WindMultiplier"));
            Assert.IsTrue(source.Contains("_LS_Wetness"));
            Assert.IsTrue(source.Contains("_LS_Dread"));
            Assert.IsTrue(source.Contains("_LS_PlayerPush"));
        }

        static int Triangles(LOD lod)
        {
            int total = 0;
            foreach (Renderer renderer in lod.renderers)
            {
                if (renderer is SkinnedMeshRenderer skinned && skinned.sharedMesh != null)
                    total += skinned.sharedMesh.triangles.Length / 3;
                else if (renderer != null &&
                         renderer.TryGetComponent(out MeshFilter filter) &&
                         filter.sharedMesh != null)
                    total += filter.sharedMesh.triangles.Length / 3;
            }
            return total;
        }
    }
}
