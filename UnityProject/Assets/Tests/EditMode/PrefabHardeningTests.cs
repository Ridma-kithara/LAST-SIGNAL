using System.Linq;
using LastSignal.Interaction;
using LastSignal.Provenance;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastSignal.Tests.EditMode
{
    public sealed class PrefabHardeningTests
    {
        const string WrapperDir = "Assets/_Project/Prefabs/Official";
        const string GeneratedDir = "Assets/_Project/Art/Textures/Generated";

        const string Crate = WrapperDir + "/PRP_Crate_Wooden_A.prefab";
        const string Cable = WrapperDir + "/PRP_Cable_Power_A.prefab";
        const string Bridge = WrapperDir + "/STR_Bridge_Kakoyto_A.prefab";
        const string Radio = WrapperDir + "/PRP_Radio_Vintage_Prototype_A.prefab";

        static GameObject Load(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.IsNotNull(prefab, "Missing prefab: " + path);
            return prefab;
        }

        [TestCase(Crate)]
        [TestCase(Cable)]
        [TestCase(Bridge)]
        [TestCase(Radio)]
        public void WrapperHasCompleteProvenance(string path)
        {
            var prefab = Load(path);
            var provenance = prefab.GetComponent<AssetProvenance>();
            Assert.IsNotNull(provenance, "No AssetProvenance on " + path);
            Assert.IsTrue(provenance.HasRecord, "No provenance record on " + path);

            var record = provenance.Record;
            Assert.IsFalse(string.IsNullOrEmpty(record.assetKey));
            Assert.IsFalse(string.IsNullOrEmpty(record.displayName));
            Assert.IsFalse(string.IsNullOrEmpty(record.publisher));
            Assert.IsFalse(string.IsNullOrEmpty(record.licence));
            Assert.IsFalse(string.IsNullOrEmpty(record.originalArchive));
            Assert.IsFalse(string.IsNullOrEmpty(record.originalSha256));
        }

        [Test]
        public void CrateIsHalfMetreTallForStacking()
        {
            var prefab = Load(Crate);
            var bounds = BoundsOf(prefab);
            float max = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            Assert.That(max, Is.EqualTo(0.6f).Within(0.03f),
                "Two crates must make the 1.2 m step in Production Bible H.2.3.");
        }

        [Test]
        public void CableMatchesDocumentedDimensions()
        {
            var prefab = Load(Cable);
            var bounds = BoundsOf(prefab);
            var measured = new[] { bounds.size.x, bounds.size.y, bounds.size.z };
            var documented = new[] { 0.58f, 0.32f, 0.09f };
            System.Array.Sort(measured);
            System.Array.Sort(documented);
            for (int i = 0; i < 3; i++)
            {
                Assert.That(measured[i], Is.EqualTo(documented[i]).Within(documented[i] * 0.05f),
                    "Cable axis " + i + " differs by more than 5%.");
            }
        }

        [Test]
        public void CrateUsesBoxCollider()
        {
            var prefab = Load(Crate);
            Assert.IsTrue(prefab.GetComponentsInChildren<Collider>(true).Any(c => c is BoxCollider));
        }

        [Test]
        public void CableUsesSegmentedBoxColliders()
        {
            var prefab = Load(Cable);
            var colliders = prefab.GetComponentsInChildren<Collider>(true);
            Assert.GreaterOrEqual(colliders.Count(c => c is BoxCollider), 2,
                "Cable should use segmented boxes, not a convex hull over the 256-polygon limit.");
            Assert.IsFalse(colliders.Any(c => c is MeshCollider),
                "Cable should not use a MeshCollider.");
        }

        [Test]
        public void BridgeUsesNonConvexMeshColliderAndIsStatic()
        {
            var prefab = Load(Bridge);
            Assert.IsTrue(prefab.GetComponentsInChildren<Collider>(true)
                .Any(c => c is MeshCollider mesh && !mesh.convex));
            Assert.IsTrue(GameObjectUtility.GetStaticEditorFlags(prefab)
                .HasFlag(StaticEditorFlags.BatchingStatic), "Bridge should be static-batched.");
        }

        [Test]
        public void RadioHasTwoLodLevels()
        {
            var prefab = Load(Radio);
            var group = prefab.GetComponent<LODGroup>();
            Assert.IsNotNull(group, "Radio needs a LODGroup.");
            var lods = group.GetLODs();
            Assert.AreEqual(2, lods.Length);
            Assert.Greater(lods[0].renderers.Length, 1, "LOD0 should keep the full model.");
            Assert.AreEqual(1, lods[1].renderers.Length, "LOD1 should be one proxy renderer.");
        }

        [Test]
        public void SmallPropsDoNotCarryPointlessLods()
        {
            Assert.IsNull(Load(Crate).GetComponent<LODGroup>());
            Assert.IsNull(Load(Cable).GetComponent<LODGroup>());
            Assert.IsNull(Load(Bridge).GetComponent<LODGroup>());
        }

        [TestCase(Crate)]
        [TestCase(Cable)]
        [TestCase(Bridge)]
        [TestCase(Radio)]
        public void NoMissingScripts(string path)
        {
            var prefab = Load(path);
            foreach (var transform in prefab.GetComponentsInChildren<Transform>(true))
            {
                foreach (var component in transform.GetComponents<Component>())
                    Assert.IsNotNull(component, "Missing script on " + transform.name);
            }
        }

        [TestCase(Crate)]
        [TestCase(Cable)]
        [TestCase(Bridge)]
        [TestCase(Radio)]
        public void MaterialsAreUrpLitWithBaseMap(string path)
        {
            var prefab = Load(path);
            foreach (var renderer in prefab.GetComponentsInChildren<Renderer>(true))
            {
                foreach (var material in renderer.sharedMaterials)
                {
                    Assert.IsNotNull(material, "Missing material on " + renderer.name);
                    Assert.IsTrue(material.shader.name.Contains("Universal Render Pipeline/Lit"),
                        "Wrong shader on " + material.name);
                    Assert.IsNotNull(material.GetTexture("_BaseMap"),
                        "Missing base map on " + material.name);
                }
            }
        }

        [Test]
        public void CrateCableBucketAndRadioUsePackedMetallicGloss()
        {
            foreach (var name in new[]
                     {
                         "M_Crate", "M_PowerCable", "M_Bucket",
                         "M_Radio_Prototype", "M_Radio_Accessories"
                     })
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(
                    "Assets/ThirdParty/GAMORA_Official/Materials/" + name + ".mat");
                Assert.IsNotNull(material, "Missing material " + name);
                Assert.IsNotNull(material.GetTexture("_MetallicGlossMap"),
                    name + " should have a packed metallic-gloss map.");
                Assert.IsTrue(material.IsKeywordEnabled("_METALLICSPECGLOSSMAP"),
                    name + " should enable _METALLICSPECGLOSSMAP.");
                Assert.AreEqual(1f, material.GetFloat("_Smoothness"), 0.001f);
            }
        }

        [Test]
        public void GeneratedMapsAreLinear()
        {
            foreach (var file in new[]
                     {
                         "TEX_Crate_MetallicGloss_512.png",
                         "TEX_Cable_Power_MetallicGloss_2K.png",
                         "TEX_Bucket_Metal_MetallicGloss_2K.png",
                         "TEX_Radio_Vintage_MetallicGloss_2K.png",
                         "TEX_Radio_Accessories_MetallicGloss_2K.png"
                     })
            {
                var importer = AssetImporter.GetAtPath(GeneratedDir + "/" + file) as TextureImporter;
                Assert.IsNotNull(importer, "Missing generated texture " + file);
                Assert.IsFalse(importer.sRGBTexture, file + " must be linear.");
                Assert.IsTrue(importer.mipmapEnabled, file + " must have mipmaps.");
            }
        }

        [Test]
        public void BridgeAttributionIsRecorded()
        {
            var record = AssetDatabase.LoadAssetAtPath<AssetProvenanceRecord>(
                "Assets/_Project/Data/Provenance/PROV_Bridge.asset");
            Assert.IsNotNull(record);
            StringAssert.Contains("CC BY 4.0", record.attribution);
            StringAssert.Contains("kakoyto", record.attribution);
            Assert.AreEqual("CC BY 4.0", record.licence);
        }

        [Test]
        public void RadioIsStillPrototypeOnly()
        {
            var record = AssetDatabase.LoadAssetAtPath<AssetProvenanceRecord>(
                "Assets/_Project/Data/Provenance/PROV_Radio_Prototype.asset");
            Assert.IsNotNull(record);
            Assert.IsFalse(record.isOfficialGamoraAsset);
            Assert.AreEqual("ALTERNATIVE_FOR_PROTOTYPE_ONLY", record.acquisitionStatus);
            StringAssert.Contains("NOT an official GAMORA asset", record.notes);
        }

        [Test]
        public void CrateAndCableExposeCanonicalPrompts()
        {
            var crate = Load(Crate).GetComponent<SimpleInteractable>();
            var cable = Load(Cable).GetComponent<SimpleInteractable>();
            Assert.IsNotNull(crate);
            Assert.IsNotNull(cable);
            Assert.AreEqual("Search crate", crate.GetPrompt().Text);
            Assert.AreEqual("Splice cable", cable.GetPrompt().Text);
            Assert.That(crate.GetPrompt().HoldDuration, Is.EqualTo(1.2f).Within(0.001f));
            Assert.That(cable.GetPrompt().HoldDuration, Is.EqualTo(2.0f).Within(0.001f));
        }

        static Bounds BoundsOf(GameObject prefab)
        {
            var renderers = prefab.GetComponentsInChildren<Renderer>(true);
            Assert.IsNotEmpty(renderers, "No renderers on " + prefab.name);
            var bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }
    }
}
