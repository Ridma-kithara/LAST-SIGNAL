using System.Collections.Generic;
using LastSignal.Player;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastSignal.World
{
    /// <summary>
    /// Builds the visible D20 world around the preserved Act I slice: a
    /// long-range ocean, one scenic HLOD island shell, the Act I causeway and
    /// geometry for every canonical landmark in Story Bible §F. The meshes are
    /// generated from the same height field the streamer uses, so structures
    /// sit on the ground instead of floating.
    ///
    /// These are production-integrated procedural assets, not final sculpted
    /// art. The report records them as IMPLEMENTED_UNVERIFIED until a human
    /// visual review and final art pass.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D20WorldVisuals : MonoBehaviour
    {
        public const int DistantResolutionX = 112;
        public const int DistantResolutionZ = 176;

        private Transform root;
        private Material concrete;
        private Material concreteDark;
        private Material metal;
        private Material rust;
        private Material red;
        private Material white;
        private Material glass;
        private Material timber;
        private Material roof;
        private Material asphalt;
        private Material water;
        private Material beacon;

        private readonly List<GameObject> landmarkRoots = new List<GameObject>();

        public int LandmarkCount => landmarkRoots.Count;
        public GameObject Ocean { get; private set; }
        public GameObject DistantIsland { get; private set; }
        public GameObject Causeway { get; private set; }

        public void Build(Transform player)
        {
            if (root != null) return;
            root = new GameObject("D20_WorldVisuals").transform;
            root.SetParent(transform, false);

            CreateMaterials();
            BuildOcean();
            BuildDistantIsland();
            BuildDistantForest();
            BuildCauseway();
            BuildLandmarks();
            ConfigureAtmosphere(player);
        }

        // ------------------------------------------------------------ materials

        private void CreateMaterials()
        {
            concrete = Lit("D20_Concrete", new Color(0.52f, 0.51f, 0.48f), 0.10f);
            concreteDark = Lit("D20_ConcreteDark", new Color(0.30f, 0.30f, 0.29f), 0.08f);
            metal = Lit("D20_Metal", new Color(0.34f, 0.36f, 0.38f), 0.55f);
            rust = Lit("D20_Rust", new Color(0.38f, 0.20f, 0.11f), 0.12f);
            red = Lit("D20_Red", new Color(0.52f, 0.10f, 0.08f), 0.18f);
            white = Lit("D20_White", new Color(0.80f, 0.80f, 0.78f), 0.20f);
            timber = Lit("D20_Timber", new Color(0.29f, 0.21f, 0.13f), 0.06f);
            roof = Lit("D20_Roof", new Color(0.18f, 0.20f, 0.19f), 0.15f);
            asphalt = Lit("D20_Asphalt", new Color(0.14f, 0.14f, 0.14f), 0.10f);
            glass = Lit("D20_Glass", new Color(0.08f, 0.12f, 0.14f), 0.85f);
            beacon = Lit("D20_Beacon", new Color(0.9f, 0.18f, 0.10f), 0.40f);
            beacon.EnableKeyword("_EMISSION");
            beacon.SetColor("_EmissionColor", new Color(1.35f, 0.30f, 0.14f));
            beacon.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }

        private static Material Lit(string name, Color colour, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", colour);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0f);
            return material;
        }

        // ----------------------------------------------------------------- ocean

        private void BuildOcean()
        {
            Material material = null;
            var existing = FindObjectsByType<OceanSurface>();
            for (int i = 0; i < existing.Length; i++)
            {
                var ocean = existing[i];
                if (ocean == null) continue;
                if (material == null && ocean.TryGetComponent<Renderer>(out var renderer))
                    material = renderer.sharedMaterial;
                if (ocean.TryGetComponent<Renderer>(out var existingRenderer))
                    existingRenderer.enabled = false;
                ocean.enabled = false;
            }

            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader) { name = "D20_Ocean" };
                if (material.HasProperty("_BaseColor"))
                    material.SetColor("_BaseColor", new Color(0.06f, 0.26f, 0.32f, 0.94f));
                if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.90f);
                // D21: a scrolling procedural normal map gives the ocean a real
                // wave surface instead of a flat translucent slab.
                var normal = BuildOceanNormalMap(128);
                if (normal != null)
                {
                    material.SetTexture("_BumpMap", normal);
                    material.SetTexture("_NormalMap", normal);
                    if (material.HasProperty("_BumpScale")) material.SetFloat("_BumpScale", 0.9f);
                    material.EnableKeyword("_NORMALMAP");
                }
                if (material.HasProperty("_Surface"))
                {
                    material.SetFloat("_Surface", 1f);
                    material.SetFloat("_Blend", 0f);
                    material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                    material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                    material.SetFloat("_ZWrite", 0f);
                    material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                }
                material.renderQueue = (int)RenderQueue.Transparent;
            }

            Ocean = new GameObject("D20_OCEAN");
            Ocean.transform.SetParent(root, false);
            var filter = Ocean.AddComponent<MeshFilter>();
            filter.sharedMesh = BuildPlane(44000f, 8, 0f);
            var oceanRenderer = Ocean.AddComponent<MeshRenderer>();
            oceanRenderer.sharedMaterial = material;
            oceanRenderer.shadowCastingMode = ShadowCastingMode.Off;
            oceanRenderer.receiveShadows = false;

            var surface = Ocean.AddComponent<OceanSurface>();
            surface.Configure(oceanRenderer, 0f, true);
        }

        private static Mesh BuildPlane(float size, int segments, float height)
        {
            var vertices = new Vector3[(segments + 1) * (segments + 1)];
            var uvs = new Vector2[vertices.Length];
            var triangles = new int[segments * segments * 6];
            float step = size / segments;
            float half = size * 0.5f;
            for (int z = 0; z <= segments; z++)
            {
                for (int x = 0; x <= segments; x++)
                {
                    int index = z * (segments + 1) + x;
                    vertices[index] = new Vector3(-half + x * step, height, -half + z * step);
                    uvs[index] = new Vector2(x / (float)segments, z / (float)segments);
                }
            }
            int t = 0;
            for (int z = 0; z < segments; z++)
            {
                for (int x = 0; x < segments; x++)
                {
                    int i = z * (segments + 1) + x;
                    triangles[t++] = i;
                    triangles[t++] = i + segments + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + segments + 1;
                    triangles[t++] = i + segments + 2;
                }
            }
            var mesh = new Mesh { name = "D20_OceanPlane" };
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Texture2D BuildOceanNormalMap(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false, true)
            {
                name = "D20_OceanNormal",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float v = y / (float)size;
                    float hx = Mathf.PerlinNoise(u * 8f + 0.3f, v * 8f + 1.7f) -
                               Mathf.PerlinNoise(u * 8f - 0.3f, v * 8f + 1.7f);
                    float hz = Mathf.PerlinNoise(u * 8f + 1.7f, v * 8f + 0.3f) -
                               Mathf.PerlinNoise(u * 8f + 1.7f, v * 8f - 0.3f);
                    Vector3 n = new Vector3(-hx * 6f, 1f, -hz * 6f).normalized;
                    pixels[y * size + x] = new Color32(
                        (byte)((n.x * 0.5f + 0.5f) * 255f),
                        (byte)((n.y * 0.5f + 0.5f) * 255f),
                        (byte)((n.z * 0.5f + 0.5f) * 255f), 255);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        // ------------------------------------------------------- scenic HLOD

        private void BuildDistantIsland()
        {
            int nx = DistantResolutionX;
            int nz = DistantResolutionZ;
            var vertices = new Vector3[nx * nz];
            var uvs = new Vector2[nx * nz];
            var triangles = new List<int>((nx - 1) * (nz - 1) * 6);

            for (int iz = 0; iz < nz; iz++)
            {
                float z = Mathf.Lerp(D20WorldLayout.WorldMin.y, D20WorldLayout.WorldMax.y,
                    iz / (float)(nz - 1));
                for (int ix = 0; ix < nx; ix++)
                {
                    float x = Mathf.Lerp(D20WorldLayout.WorldMin.x, D20WorldLayout.WorldMax.x,
                        ix / (float)(nx - 1));
                    float height = D20WorldLayout.CanonicalHeight(x, z);
                    // Lower the shell slightly so loaded chunks and the slice
                    // always win the depth test.
                    vertices[iz * nx + ix] = new Vector3(x, height - 7f, z);
                    uvs[iz * nx + ix] = new Vector2(ix / (float)(nx - 1),
                        iz / (float)(nz - 1));
                }
            }

            for (int iz = 0; iz < nz - 1; iz++)
            {
                for (int ix = 0; ix < nx - 1; ix++)
                {
                    float cx = Mathf.Lerp(D20WorldLayout.WorldMin.x, D20WorldLayout.WorldMax.x,
                        (ix + 0.5f) / (nx - 1));
                    float cz = Mathf.Lerp(D20WorldLayout.WorldMin.y, D20WorldLayout.WorldMax.y,
                        (iz + 0.5f) / (nz - 1));
                    if (cx * cx + cz * cz < 400f * 400f) continue;

                    int i = iz * nx + ix;
                    triangles.Add(i);
                    triangles.Add(i + nx);
                    triangles.Add(i + 1);
                    triangles.Add(i + 1);
                    triangles.Add(i + nx);
                    triangles.Add(i + nx + 1);
                }
            }

            var mesh = new Mesh { name = "D20_ScenicIslandShell" };
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            DistantIsland = new GameObject("D20_SCENIC_HLOD_Island");
            DistantIsland.transform.SetParent(root, false);
            DistantIsland.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = DistantIsland.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = BuildScenicMaterial();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private void BuildDistantForest()
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            const float step = 90f;
            float minX = D20WorldLayout.WorldMin.x, maxX = D20WorldLayout.WorldMax.x;
            float minZ = D20WorldLayout.WorldMin.y, maxZ = D20WorldLayout.WorldMax.y;

            for (float z = minZ; z < maxZ; z += step)
            {
                for (float x = minX; x < maxX; x += step)
                {
                    float jx = x + (Hash(x, z) - 0.5f) * step * 0.7f;
                    float jz = z + (Hash(z, x) - 0.5f) * step * 0.7f;
                    // The streamer owns the near ring; the HLOD fills the rest.
                    if (jx * jx + jz * jz < 520f * 520f) continue;
                    float height = D20WorldLayout.CanonicalHeight(jx, jz);
                    if (height < 2.5f || height > 660f) continue;
                    if (D20WorldLayout.SlopeDegrees(jx, jz) > 32f) continue;

                    D20WorldLayout.Region region =
                        D20WorldLayout.RegionAt(jx, jz, true);
                    string id = region != null ? region.id : "";
                    if (id == "cinder_ridge" && Hash(jz, jx) < 0.80f) continue;
                    if (id == "lumen" && Hash(jx, jz) < 0.62f) continue;

                    // D21: a three-tier close-packed cluster. A wide low canopy
                    // fills the gaps between a taller spire and shoulder, so the
                    // island reads as continuous forest rather than thin cones.
                    float size = 9f + Hash(jx, jz) * 9f;
                    float radius = 5.0f + Hash(jz, jx) * 3.5f;
                    AddDistantCone(vertices, triangles,
                        new Vector3(jx, height + size * 0.5f, jz), radius, size);
                    AddDistantCone(vertices, triangles,
                        new Vector3(jx + radius * 0.35f, height + size * 0.22f, jz),
                        radius * 1.55f, size * 0.48f);

                    float ox = (Hash(jx + 3.7f, jz + 9.1f) - 0.5f) * step * 0.9f;
                    float oz = (Hash(jz + 5.3f, jx + 1.9f) - 0.5f) * step * 0.9f;
                    float sh = D20WorldLayout.CanonicalHeight(jx + ox, jz + oz);
                    if (sh > 2.5f && sh < 660f &&
                        D20WorldLayout.SlopeDegrees(jx + ox, jz + oz) <= 34f)
                    {
                        float s2 = size * (0.55f + Hash(jx + ox, jz + oz) * 0.35f);
                        float r2 = radius * (1.15f + Hash(jz + oz, jx + ox) * 0.5f);
                        AddDistantCone(vertices, triangles,
                            new Vector3(jx + ox, sh + s2 * 0.5f, jz + oz), r2, s2);
                    }
                }
            }

            if (triangles.Count == 0) return;
            var mesh = new Mesh { name = "D20_ScenicForestMesh" };
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var go = new GameObject("D20_SCENIC_HLOD_Forest");
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Lit("D20_ScenicForest",
                new Color(0.19f, 0.35f, 0.17f), 0.03f);
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private static float Hash(float x, float z)
        {
            float v = Mathf.Sin(x * 12.9898f + z * 78.233f) * 43758.5453f;
            return v - Mathf.Floor(v);
        }

        private static void AddDistantCone(List<Vector3> verts, List<int> tris,
            Vector3 centre, float radius, float height)
        {
            int start = verts.Count;
            const int sides = 6;
            verts.Add(centre + new Vector3(0f, height * 0.5f, 0f));
            for (int i = 0; i < sides; i++)
            {
                float a = i / (float)sides * Mathf.PI * 2f;
                verts.Add(centre + new Vector3(Mathf.Cos(a) * radius,
                    -height * 0.5f, Mathf.Sin(a) * radius));
            }
            for (int i = 0; i < sides; i++)
            {
                tris.Add(start);
                tris.Add(start + 1 + i);
                tris.Add(start + 1 + ((i + 1) % sides));
            }
        }

        private Material BuildScenicMaterial()
        {
            // D21: a 1024 px scenic map with slope shading and macro mottling.
            // From 300 m the far island now reads as relief and vegetation
            // instead of a single blurred green wash.
            const int size = 1024;
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false)
            {
                name = "D20_ScenicIslandMap",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var albedo = new Color32[size * size];
            var normalPixels = new Color32[size * size];
            float cellX = (D20WorldLayout.WorldMax.x - D20WorldLayout.WorldMin.x) / size;
            float cellZ = (D20WorldLayout.WorldMax.y - D20WorldLayout.WorldMin.y) / size;
            for (int iz = 0; iz < size; iz++)
            {
                float z = Mathf.Lerp(D20WorldLayout.WorldMin.y, D20WorldLayout.WorldMax.y,
                    (iz + 0.5f) / size);
                for (int ix = 0; ix < size; ix++)
                {
                    float x = Mathf.Lerp(D20WorldLayout.WorldMin.x, D20WorldLayout.WorldMax.x,
                        (ix + 0.5f) / size);
                    float height = D20WorldLayout.CanonicalHeight(x, z);
                    Color colour = ScenicColour(x, z, height);

                    // Slope shading: faces turned away from the prevailing light
                    // darken, so ridges and valleys are legible at distance.
                    float hx = D20WorldLayout.CanonicalHeight(x + cellX, z) -
                               D20WorldLayout.CanonicalHeight(x - cellX, z);
                    float hz = D20WorldLayout.CanonicalHeight(x, z + cellZ) -
                               D20WorldLayout.CanonicalHeight(x, z - cellZ);
                    Vector3 n = new Vector3(-hx, 2f * cellX, -hz).normalized;
                    float slopeLight = Mathf.Clamp01(Vector3.Dot(n,
                        new Vector3(-0.38f, 0.82f, -0.42f).normalized) * 0.5f + 0.5f);
                    colour *= Mathf.Lerp(0.62f, 1.18f, slopeLight);

                    float mottle = Mathf.PerlinNoise(x * 0.0016f, z * 0.0016f) * 0.18f +
                                   Mathf.PerlinNoise(x * 0.0075f + 4.1f, z * 0.0075f + 2.3f) * 0.10f;
                    colour *= 1f - 0.10f + mottle;

                    albedo[iz * size + ix] = colour;
                    normalPixels[iz * size + ix] = new Color32(
                        (byte)((n.x * 0.5f + 0.5f) * 255f),
                        (byte)((n.y * 0.5f + 0.5f) * 255f),
                        (byte)((n.z * 0.5f + 0.5f) * 255f), 255);
                }
            }
            texture.SetPixels32(albedo);
            texture.Apply(false, false);

            var normal = new Texture2D(size, size, TextureFormat.RGB24, false, true)
            {
                name = "D20_ScenicIslandNormal",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            normal.SetPixels32(normalPixels);
            normal.Apply(false, false);

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { name = "D20_ScenicIsland" };
            material.SetTexture("_BaseMap", texture);
            material.SetTexture("_MainTex", texture);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.04f);
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0f);
            material.SetTexture("_BumpMap", normal);
            if (material.HasProperty("_BumpScale")) material.SetFloat("_BumpScale", 1.6f);
            material.EnableKeyword("_NORMALMAP");
            return material;
        }

        private static Color ScenicColour(float x, float z, float height)
        {
            if (height < -0.1f)
                return Color.Lerp(new Color(0.07f, 0.20f, 0.23f),
                    new Color(0.03f, 0.09f, 0.12f), Mathf.Clamp01(-height / 40f));
            D20WorldLayout.Region region = D20WorldLayout.RegionAt(x, z, true);
            string id = region != null ? region.id : "";
            if (height < 2.2f) return new Color(0.46f, 0.45f, 0.34f);
            if (height > 640f)
                return Color.Lerp(new Color(0.33f, 0.32f, 0.30f),
                    new Color(0.62f, 0.61f, 0.58f), Mathf.Clamp01((height - 640f) / 130f));
            float shade = Mathf.PerlinNoise(x * 0.0043f + 11.2f, z * 0.0043f + 7.7f);
            if (id == "greenroof")
                return Color.Lerp(new Color(0.09f, 0.25f, 0.10f),
                    new Color(0.14f, 0.32f, 0.13f), shade);
            if (id == "cinder_ridge")
                return Color.Lerp(new Color(0.18f, 0.16f, 0.14f),
                    new Color(0.25f, 0.22f, 0.18f), shade);
            if (id == "silverfall_dam")
                return Color.Lerp(new Color(0.18f, 0.28f, 0.17f),
                    new Color(0.25f, 0.35f, 0.22f), shade);
            if (id == "meridian_annex" || id == "lumen")
                return Color.Lerp(new Color(0.29f, 0.34f, 0.21f),
                    new Color(0.36f, 0.41f, 0.26f), shade);
            return Color.Lerp(new Color(0.20f, 0.31f, 0.16f),
                new Color(0.27f, 0.38f, 0.20f), shade);
        }

        // ------------------------------------------------------------ causeway

        private void BuildCauseway()
        {
            const float deckY = 1.45f;
            var deck = new D20MeshBuilder.Builder();
            var rails = new D20MeshBuilder.Builder();

            // Stepped south ramp from the Act I beach up onto the deck.
            for (int i = 0; i < 4; i++)
            {
                float z = 94f + i * 3f;
                float y = 0.35f + i * 0.275f;
                deck.AddBox(new Vector3(0f, y, z + 1.5f), new Vector3(8f, 0.30f, 3.1f));
            }

            for (float z = 106f; z < 214f; z += 6f)
                deck.AddBox(new Vector3(0f, deckY, z + 3f), new Vector3(8f, 0.34f, 6.05f));

            for (float z = 100f; z <= 212f; z += 9f)
            {
                float ground = Mathf.Min(0.4f, D20WorldLayout.Height(0f, z));
                float top = deckY - 0.18f;
                float height = Mathf.Max(0.6f, top - ground);
                deck.AddBox(new Vector3(-3.2f, ground + height * 0.5f, z),
                    new Vector3(0.42f, height, 0.42f));
                deck.AddBox(new Vector3(3.2f, ground + height * 0.5f, z),
                    new Vector3(0.42f, height, 0.42f));
            }

            for (float z = 96f; z <= 214f; z += 2.4f)
            {
                rails.AddBox(new Vector3(-4.2f, deckY + 0.85f, z),
                    new Vector3(0.16f, 1.55f, 0.16f));
                rails.AddBox(new Vector3(4.2f, deckY + 0.85f, z),
                    new Vector3(0.16f, 1.55f, 0.16f));
            }
            for (float z = 100f; z <= 214f; z += 6f)
            {
                rails.AddBox(new Vector3(-4.2f, deckY + 1.50f, z),
                    new Vector3(0.12f, 0.12f, 6.1f));
                rails.AddBox(new Vector3(4.2f, deckY + 1.50f, z),
                    new Vector3(0.12f, 0.12f, 6.1f));
            }

            Causeway = new GameObject("D20_CAUSEWAY_ActI");
            Causeway.transform.SetParent(root, false);
            AddMesh(Causeway.transform, "CAUSEWAY_Deck", deck, timber, true, true);
            AddMesh(Causeway.transform, "CAUSEWAY_Rails", rails, timber, false, true);
        }

        // ------------------------------------------------------------ landmarks

        private void BuildLandmarks()
        {
            for (int i = 0; i < D20WorldLayout.Landmarks.Length; i++)
            {
                D20WorldLayout.Landmark landmark = D20WorldLayout.Landmarks[i];
                var host = new GameObject("D20_LM_" + landmark.id);
                host.transform.SetParent(root, false);
                float ground = D20WorldLayout.Height(landmark.position.x, landmark.position.y);

                switch (landmark.id)
                {
                    case "cormorant_tower":
                        BuildCormorantTower(host.transform, landmark.position, ground);
                        break;
                    case "lumen_station":
                        BuildLumenStation(host.transform, landmark.position, ground);
                        break;
                    case "silverfall_dam":
                        BuildSilverfallDam(host.transform, landmark.position, ground);
                        break;
                    case "meridian_annex":
                        BuildMeridianAnnex(host.transform, landmark.position, ground);
                        break;
                    case "wreck_harbor_dock":
                        BuildWreckHarbor(host.transform, landmark.position, ground);
                        break;
                    case "ranger_station":
                        BuildRangerStation(host.transform, landmark.position, ground);
                        break;
                    case "listening_tree":
                        BuildListeningTree(host.transform, landmark.position, ground);
                        break;
                    case "greenroof_sinkhole":
                        BuildSinkhole(host.transform, landmark.position, ground);
                        break;
                    case "hollows_east_mouth":
                        BuildCaveMouth(host.transform, landmark.position, ground);
                        break;
                    case "cinder_switchyard":
                        BuildSwitchyard(host.transform, landmark.position, ground);
                        break;
                    case "cinder_ash_hut":
                        BuildAshHut(host.transform, landmark.position, ground);
                        break;
                    case "tideline_village":
                        BuildTidelineVillage(host.transform, landmark.position, ground);
                        break;
                    case "mount_vessa_summit":
                        BuildSummit(host.transform, landmark.position, ground);
                        break;
                }
                landmarkRoots.Add(host);
            }
        }

        private void BuildCormorantTower(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            var rocks = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);

            rocks.AddRock(basePosition + new Vector3(-14f, -1f, 6f), 13f, 9f, 11);
            rocks.AddRock(basePosition + new Vector3(12f, -1.5f, 10f), 11f, 8f, 12);
            rocks.AddRock(basePosition + new Vector3(0f, -2f, -13f), 15f, 10f, 13);

            b.AddBox(basePosition + Vector3.up * 1.1f, new Vector3(15f, 1.6f, 15f));
            // Story Bible §C/F: Cormorant Tower is a 96 m lattice tower.
            b.AddLatticeTower(basePosition, 10f, 3.4f, 70f, 8);
            b.AddCylinder(basePosition + Vector3.up * 70f, 0.75f, 0.30f, 26f, 8);
            b.AddBox(basePosition + new Vector3(0f, 94f, 0f), new Vector3(1.2f, 1.2f, 1.2f));
            b.AddBox(basePosition + new Vector3(11f, 2.2f, -6f), new Vector3(9f, 4.4f, 7f));
            b.AddBox(basePosition + new Vector3(11f, 4.6f, -6f), new Vector3(10f, 0.5f, 8f));
            b.AddBeam(basePosition + new Vector3(0f, 68f, 0f),
                basePosition + new Vector3(-24f, 0f, 14f), 0.14f);
            b.AddBeam(basePosition + new Vector3(0f, 68f, 0f),
                basePosition + new Vector3(24f, 0f, 16f), 0.14f);
            b.AddBeam(basePosition + new Vector3(0f, 68f, 0f),
                basePosition + new Vector3(0f, 0f, -27f), 0.14f);

            AddMesh(parent, "CORMORANT_Tower", b, metal, true, true);
            AddMesh(parent, "CORMORANT_Headland", rocks, concreteDark, true, true);
            var light = new GameObject("CORMORANT_Beacon");
            light.transform.SetParent(parent, false);
            light.transform.position = basePosition + new Vector3(0f, 96.2f, 0f);
            var marker = light.AddComponent<MeshFilter>();
            marker.sharedMesh = BuildSphere(0.95f, 12, 8);
            var renderer = light.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = beacon;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        private void BuildLumenStation(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            var windows = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);

            b.AddBox(basePosition + new Vector3(0f, 0.5f, 0f), new Vector3(150f, 0.8f, 100f),
                0f, 0.1f);
            b.AddBox(basePosition + new Vector3(-18f, 5.6f, 0f), new Vector3(38f, 10f, 15f));
            b.AddBox(basePosition + new Vector3(-18f, 11f, 0f), new Vector3(40f, 0.7f, 17f));
            b.AddBox(basePosition + new Vector3(16f, 4.6f, -8f), new Vector3(24f, 8f, 12f));
            b.AddBox(basePosition + new Vector3(16f, 10.4f, 12f), new Vector3(14f, 3f, 10f));
            b.AddBox(basePosition + new Vector3(34f, 6.5f, 22f), new Vector3(10f, 12f, 10f));

            // Three dish antennas on concrete pedestals.
            for (int i = 0; i < 3; i++)
            {
                Vector3 dish = basePosition + new Vector3(-34f + i * 15f, 3f, 38f);
                b.AddCylinder(dish, 1.4f, 1.1f, 4.5f, 8);
                b.AddCylinder(dish + Vector3.up * 4.5f, 0.9f, 7.5f + i, 1.4f, 18);
            }

            // Solar rows.
            for (int i = 0; i < 5; i++)
                b.AddBox(basePosition + new Vector3(6f, 1.3f, -34f + i * 7f),
                    new Vector3(22f, 0.9f, 4f), 0f, 0.4f);

            // Perimeter fence posts and rails.
            for (int i = 0; i < 22; i++)
            {
                float t = i / 21f;
                AddFencePost(b, basePosition + new Vector3(-70f + t * 140f, 1.6f, -45f));
                AddFencePost(b, basePosition + new Vector3(-70f + t * 140f, 1.6f, 45f));
            }
            for (int i = 0; i < 14; i++)
            {
                float t = i / 13f;
                AddFencePost(b, basePosition + new Vector3(-70f, 1.6f, -45f + t * 90f));
                AddFencePost(b, basePosition + new Vector3(70f, 1.6f, -45f + t * 90f));
            }

            for (int i = 0; i < 12; i++)
                windows.AddBox(basePosition + new Vector3(-34f + i * 2.7f, 6.5f, 7.6f),
                    new Vector3(1.5f, 1.1f, 0.16f));
            for (int i = 0; i < 7; i++)
                windows.AddBox(basePosition + new Vector3(6f + i * 2.7f, 5.4f, -14.1f),
                    new Vector3(1.5f, 1f, 0.16f));

            AddMesh(parent, "LUMEN_Buildings", b, concrete, true, true);
            AddMesh(parent, "LUMEN_Windows", windows, glass, false, false);
        }

        private void BuildSilverfallDam(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            var pipes = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);

            float floor = Mathf.Min(D20WorldLayout.Height(point.x - 60f, point.y),
                D20WorldLayout.Height(point.x + 60f, point.y));
            floor = Mathf.Min(floor, ground);
            float crest = Mathf.Max(ground, floor) + 34f;

            b.AddBox(new Vector3(point.x, floor + 17f, point.y),
                new Vector3(150f, 34f, 10f), 0f, 0.25f);
            b.AddBox(new Vector3(point.x, crest + 0.4f, point.y),
                new Vector3(154f, 0.8f, 5f));
            b.AddCylinder(new Vector3(point.x - 38f, crest, point.y), 4.5f, 4.1f, 17f, 12);
            b.AddCylinder(new Vector3(point.x + 38f, crest, point.y), 4.5f, 4.1f, 17f, 12);
            b.AddBox(new Vector3(point.x - 38f, crest + 17.8f, point.y),
                new Vector3(11f, 0.7f, 11f));
            b.AddBox(new Vector3(point.x + 38f, crest + 17.8f, point.y),
                new Vector3(11f, 0.7f, 11f));

            // Spillway channel on the east abutment.
            for (int i = 0; i < 6; i++)
                b.AddBox(new Vector3(point.x + 82f, crest - 1.2f - i * 0.7f,
                    point.y + 3f + i * 6f), new Vector3(16f, 0.5f, 6.2f));

            // Crest railing.
            for (int i = 0; i < 26; i++)
            {
                float x = point.x - 75f + i * 6f;
                b.AddBox(new Vector3(x, crest + 1.4f, point.y - 2.2f),
                    new Vector3(0.16f, 1.6f, 0.16f));
                b.AddBox(new Vector3(x, crest + 1.4f, point.y + 2.2f),
                    new Vector3(0.16f, 1.6f, 0.16f));
            }

            for (int i = 0; i < 3; i++)
            {
                pipes.AddCylinder(new Vector3(point.x - 14f + i * 14f, floor, point.y - 6f),
                    1.5f, 1.5f, 30f, 10);
            }

            AddMesh(parent, "SILVERFALL_DamWall", b, concrete, true, true);
            AddMesh(parent, "SILVERFALL_Penstocks", pipes, rust, false, true);
        }

        private void BuildMeridianAnnex(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            var windows = new D20MeshBuilder.Builder();
            var fence = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);

            b.AddBox(basePosition + new Vector3(0f, 0.4f, 0f), new Vector3(130f, 0.8f, 90f),
                0f, 0.08f);
            b.AddBox(basePosition + new Vector3(-16f, 5f, 0f), new Vector3(34f, 9f, 13f));
            b.AddBox(basePosition + new Vector3(-16f, 9.8f, 0f), new Vector3(36f, 0.6f, 15f));
            b.AddBox(basePosition + new Vector3(20f, 4f, -16f), new Vector3(26f, 7f, 11f));
            b.AddBox(basePosition + new Vector3(24f, 3.6f, 17f), new Vector3(18f, 6f, 9f));

            // Rooftop water tank on four legs.
            Vector3 tank = basePosition + new Vector3(44f, 0f, -2f);
            for (int i = 0; i < 4; i++)
            {
                float dx = i % 2 == 0 ? -3f : 3f;
                float dz = i < 2 ? -3f : 3f;
                b.AddBox(tank + new Vector3(dx, 5.5f, dz), new Vector3(0.5f, 11f, 0.5f));
            }
            b.AddCylinder(tank + Vector3.up * 11f, 4.5f, 4.5f, 8f, 14);

            // Lattice communications mast.
            b.AddLatticeTower(basePosition + new Vector3(-48f, 0f, 20f), 5f, 1.2f, 20f, 5);

            for (int i = 0; i < 15; i++)
                windows.AddBox(basePosition + new Vector3(-31f + i * 2.2f, 5.6f, 6.7f),
                    new Vector3(1.3f, 1f, 0.16f));

            for (int i = 0; i < 18; i++)
            {
                float t = i / 17f;
                AddFencePost(fence, basePosition + new Vector3(-64f + t * 128f, 1.5f, -44f));
                AddFencePost(fence, basePosition + new Vector3(-64f + t * 128f, 1.5f, 44f));
            }

            AddMesh(parent, "ANNEX_Buildings", b, concrete, true, true);
            AddMesh(parent, "ANNEX_Windows", windows, glass, false, false);
            AddMesh(parent, "ANNEX_Fence", fence, metal, false, true);
        }

        private void BuildWreckHarbor(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            var hulls = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);

            b.AddBox(basePosition + new Vector3(0f, 0.5f, 0f), new Vector3(170f, 1.2f, 70f),
                0f, 0.06f);
            b.AddBox(basePosition + new Vector3(-8f, 5f, 22f), new Vector3(42f, 9f, 18f));
            b.AddBox(basePosition + new Vector3(-8f, 10f, 22f), new Vector3(44f, 0.6f, 20f));
            b.AddBox(basePosition + new Vector3(30f, 3.5f, -14f), new Vector3(20f, 7f, 12f));

            // Two lattice cranes with jibs.
            for (int i = 0; i < 2; i++)
            {
                Vector3 crane = basePosition + new Vector3(-38f + i * 54f, 0f, -22f);
                b.AddLatticeTower(crane, 6f, 3f, 20f, 4, i * 90f);
                b.AddBox(crane + new Vector3(0f, 20.5f, 0f), new Vector3(4f, 1f, 26f),
                    i * 90f);
                b.AddBeam(crane + new Vector3(0f, 20f, -12f),
                    crane + new Vector3(0f, 8f, -12f), 0.22f);
            }

            // Containers in stacks. Colours are material variants, not lore.
            for (int i = 0; i < 9; i++)
            {
                float x = basePosition.x - 60f + (i % 3) * 13f;
                float z = basePosition.z + 2f + (i / 3) * 10f;
                float y = ground + 1.6f + (i % 2) * 2.7f;
                b.AddBox(new Vector3(x, y, z), new Vector3(12f, 2.6f, 4.6f));
            }

            // Grounded salvage hulls, half-buried.
            for (int i = 0; i < 3; i++)
            {
                Vector3 hull = basePosition + new Vector3(58f, 1.4f + i * 0.4f,
                    -18f + i * 22f);
                hulls.AddBox(hull, new Vector3(7f, 3.2f, 24f), 18f * i);
                hulls.AddCone(hull + new Vector3(0f, 1.6f, -12f), 3.4f, 5f, 5);
            }

            // Jetty and timber walkway.
            for (int i = 0; i < 10; i++)
            {
                b.AddBox(basePosition + new Vector3(88f + i * 5f, 1.2f, 6f),
                    new Vector3(5.2f, 0.4f, 6f));
                b.AddBox(basePosition + new Vector3(88f + i * 5f, -1.2f, 3.3f),
                    new Vector3(0.4f, 4.8f, 0.4f));
                b.AddBox(basePosition + new Vector3(88f + i * 5f, -1.2f, 8.7f),
                    new Vector3(0.4f, 4.8f, 0.4f));
            }

            AddMesh(parent, "HARBOR_Yard", b, concreteDark, true, true);
            AddMesh(parent, "HARBOR_Hulls", hulls, rust, true, true);
        }

        private void BuildRangerStation(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);
            b.AddBox(basePosition + new Vector3(0f, 2.1f, 0f), new Vector3(14f, 4.2f, 8f));
            b.AddBox(basePosition + new Vector3(-2f, 4.5f, 0f), new Vector3(9f, 0.35f, 8.4f),
                8f);
            b.AddBox(basePosition + new Vector3(5f, 4.15f, 0f), new Vector3(5f, 0.3f, 4f), -14f);
            b.AddBox(basePosition + new Vector3(0f, 0.3f, 4.6f), new Vector3(4f, 0.4f, 2.4f));
            b.AddBox(basePosition + new Vector3(-7.2f, 1.8f, 0f), new Vector3(0.3f, 3.6f, 3f));
            b.AddCylinder(basePosition + new Vector3(8f, 0f, 5f), 0.25f, 0.2f, 6f, 6);
            AddMesh(parent, "GREENROOF_RangerStation", b, timber, true, true);
        }

        private void BuildListeningTree(Transform parent, Vector2 point, float ground)
        {
            var trunk = new D20MeshBuilder.Builder();
            var canopy = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);
            trunk.AddCylinder(basePosition, 3.4f, 1.8f, 22f, 12, false, true);
            for (int i = 0; i < 5; i++)
            {
                float angle = i / 5f * Mathf.PI * 2f;
                trunk.AddBeam(basePosition + new Vector3(0f, 5f, 0f),
                    basePosition + new Vector3(Mathf.Cos(angle) * 9f, 0f,
                        Mathf.Sin(angle) * 9f), 0.9f);
            }
            canopy.AddCone(basePosition + new Vector3(0f, 18f, 0f), 15f, 12f, 12);
            canopy.AddCone(basePosition + new Vector3(0f, 24f, 0f), 11f, 10f, 12);
            canopy.AddCone(basePosition + new Vector3(0f, 29f, 0f), 7f, 8f, 12);
            AddMesh(parent, "GREENROOF_ListeningTree", trunk, timber, true, true);
            AddMesh(parent, "GREENROOF_Canopy", canopy, Lit("D20_TreeCanopy",
                new Color(0.10f, 0.30f, 0.11f), 0.05f), false, true);
        }

        private void BuildSinkhole(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            var dark = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);
            for (int i = 0; i < 10; i++)
            {
                float angle = i / 10f * Mathf.PI * 2f;
                b.AddRock(basePosition + new Vector3(Mathf.Cos(angle) * 11f, 0.2f,
                    Mathf.Sin(angle) * 11f), 4.5f, 3.2f, i + 40);
            }
            dark.AddCylinder(basePosition + Vector3.up * 0.1f, 9f, 7.5f, 0.4f, 16);
            AddMesh(parent, "GREENROOF_SinkholeRing", b, concreteDark, false, true);
            AddMesh(parent, "GREENROOF_SinkholeVoid", dark, asphalt, false, false);
        }

        private void BuildCaveMouth(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            var voidMesh = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);
            b.AddRock(basePosition + new Vector3(-9f, 1f, 0f), 8f, 10f, 71);
            b.AddRock(basePosition + new Vector3(9f, 1f, 0f), 8f, 10f, 72);
            b.AddBox(basePosition + new Vector3(0f, 12f, 0f), new Vector3(18f, 4f, 7f), 6f);
            b.AddBox(basePosition + new Vector3(-14f, 1.6f, 12f), new Vector3(0.3f, 3.2f, 0.3f));
            b.AddBox(basePosition + new Vector3(14f, 1.6f, 12f), new Vector3(0.3f, 3.2f, 0.3f));
            b.AddBox(basePosition + new Vector3(0f, 3f, 12f), new Vector3(10f, 0.7f, 0.25f));
            voidMesh.AddBox(basePosition + new Vector3(0f, 4f, -3f),
                new Vector3(11f, 8f, 0.5f));
            AddMesh(parent, "HOLLOWS_EastMouth", b, concreteDark, true, true);
            AddMesh(parent, "HOLLOWS_Void", voidMesh, asphalt, false, false);
        }

        private void BuildSwitchyard(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            var fence = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);

            b.AddBox(basePosition + new Vector3(0f, 0.35f, 0f), new Vector3(90f, 0.7f, 60f),
                0f, 0.08f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 transformer = basePosition + new Vector3(-28f + i * 18f, 2.6f, 0f);
                b.AddBox(transformer, new Vector3(6.5f, 4.6f, 5f));
                for (int fin = 0; fin < 4; fin++)
                    b.AddBox(transformer + new Vector3(-2.2f + fin * 1.5f, 0f, 2.8f),
                        new Vector3(0.25f, 3.6f, 0.9f));
                b.AddCylinder(transformer + new Vector3(0f, 2.3f, 0f), 0.4f, 0.3f, 4f, 6);
            }
            b.AddLatticeTower(basePosition + new Vector3(32f, 0f, -12f), 5f, 1.5f, 16f, 4);

            for (int i = 0; i < 15; i++)
            {
                float t = i / 14f;
                AddFencePost(fence, basePosition + new Vector3(-45f + t * 90f, 1.5f, -30f));
                AddFencePost(fence, basePosition + new Vector3(-45f + t * 90f, 1.5f, 30f));
            }
            for (int i = 0; i < 10; i++)
            {
                float t = i / 9f;
                AddFencePost(fence, basePosition + new Vector3(-45f, 1.5f, -30f + t * 60f));
                AddFencePost(fence, basePosition + new Vector3(45f, 1.5f, -30f + t * 60f));
            }

            AddMesh(parent, "CINDER_Switchyard", b, concreteDark, true, true);
            AddMesh(parent, "CINDER_Fence", fence, metal, false, true);

            // Conduit pylons marching north along the ridge line.
            var line = new D20MeshBuilder.Builder();
            for (int i = 1; i <= 6; i++)
            {
                float z = point.y + i * 190f;
                float x = point.x + Mathf.Sin(i * 0.8f) * 90f;
                float h = D20WorldLayout.Height(x, z);
                Vector3 pylon = new Vector3(x, h, z);
                line.AddLatticeTower(pylon, 3.5f, 1.4f, 13f, 3);
                line.AddBox(pylon + new Vector3(0f, 13f, 0f), new Vector3(8f, 0.5f, 0.7f));
                line.AddBox(pylon + new Vector3(-3.4f, 11.5f, 0f), new Vector3(0.5f, 2f, 0.5f));
                line.AddBox(pylon + new Vector3(3.4f, 11.5f, 0f), new Vector3(0.5f, 2f, 0.5f));
            }
            AddMesh(parent, "CINDER_ConduitLine", line, metal, false, true);
        }

        private void BuildAshHut(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);
            b.AddBox(basePosition + new Vector3(0f, 1.9f, 0f), new Vector3(9f, 3.8f, 6f));
            b.AddBox(basePosition + new Vector3(0f, 4.1f, 0f), new Vector3(10.5f, 0.4f, 7.5f),
                12f);
            b.AddCylinder(basePosition + new Vector3(5f, 0f, 4f), 0.3f, 0.24f, 5f, 6);
            b.AddBox(basePosition + new Vector3(-3f, 0.3f, 3.2f), new Vector3(2f, 0.4f, 1.4f));
            AddMesh(parent, "CINDER_AshHut", b, timber, true, true);
        }

        private void BuildTidelineVillage(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            var windows = new D20MeshBuilder.Builder();
            var jetty = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);

            for (int i = 0; i < 8; i++)
            {
                float angle = i / 8f * Mathf.PI * 2f;
                float radius = 24f + (i % 3) * 7f;
                Vector3 hut = basePosition + new Vector3(Mathf.Cos(angle) * radius, 0f,
                    Mathf.Sin(angle) * radius * 0.7f);
                float rotation = angle * Mathf.Rad2Deg;
                b.AddBox(hut + new Vector3(0f, 1.5f, 0f), new Vector3(7.5f, 3f, 6f), rotation);
                b.AddBox(hut + new Vector3(0f, 3.4f, 0f), new Vector3(8.4f, 0.5f, 6.8f),
                    rotation);
                for (int leg = 0; leg < 4; leg++)
                {
                    float dx = leg % 2 == 0 ? -3.1f : 3.1f;
                    float dz = leg < 2 ? -2.4f : 2.4f;
                    b.AddBox(hut + new Vector3(dx, 0.45f, dz), new Vector3(0.3f, 0.9f, 0.3f),
                        rotation);
                }
                Quaternion rot = Quaternion.Euler(0f, rotation, 0f);
                windows.AddBox(hut + rot * new Vector3(0f, 1.8f, 3.05f),
                    new Vector3(1.2f, 0.9f, 0.14f), rotation);
            }

            // Kitchen longhouse and clinic.
            b.AddBox(basePosition + new Vector3(-18f, 2.2f, -20f), new Vector3(16f, 4.4f, 8f), 12f);
            b.AddBox(basePosition + new Vector3(-18f, 4.7f, -20f), new Vector3(17f, 0.5f, 9f), 12f);
            b.AddBox(basePosition + new Vector3(22f, 2f, -18f), new Vector3(12f, 4f, 7f), -8f);
            b.AddBox(basePosition + new Vector3(22f, 4.3f, -18f), new Vector3(13f, 0.4f, 8f), -8f);

            // Water tower.
            Vector3 tower = basePosition + new Vector3(0f, 0f, -42f);
            for (int i = 0; i < 4; i++)
            {
                float dx = i % 2 == 0 ? -3f : 3f;
                float dz = i < 2 ? -3f : 3f;
                b.AddBox(tower + new Vector3(dx, 5f, dz), new Vector3(0.4f, 10f, 0.4f));
            }
            b.AddCylinder(tower + Vector3.up * 10f, 4f, 4f, 6f, 12);

            // Jetty out over the water to the west.
            for (int i = 0; i < 12; i++)
            {
                Vector3 deck = basePosition + new Vector3(-42f - i * 5f, -1.2f, 8f);
                jetty.AddBox(deck, new Vector3(5.2f, 0.4f, 5.2f));
                float seaBed = D20WorldLayout.Height(deck.x, deck.z);
                float postHeight = Mathf.Max(1f, deck.y - seaBed + 0.5f);
                jetty.AddBox(new Vector3(deck.x, deck.y - postHeight * 0.5f, deck.z - 2f),
                    new Vector3(0.35f, postHeight, 0.35f));
                jetty.AddBox(new Vector3(deck.x, deck.y - postHeight * 0.5f, deck.z + 2f),
                    new Vector3(0.35f, postHeight, 0.35f));
            }

            AddMesh(parent, "TIDELINE_Village", b, timber, true, true);
            AddMesh(parent, "TIDELINE_Windows", windows, glass, false, false);
            AddMesh(parent, "TIDELINE_Jetty", jetty, timber, false, true);
        }

        private void BuildSummit(Transform parent, Vector2 point, float ground)
        {
            var b = new D20MeshBuilder.Builder();
            Vector3 basePosition = new Vector3(point.x, ground, point.y);
            b.AddRock(basePosition + new Vector3(-2.2f, 0f, 1.4f), 2.4f, 2.6f, 91);
            b.AddRock(basePosition + new Vector3(1.8f, 0f, -1.6f), 2.1f, 2.2f, 92);
            b.AddRock(basePosition + new Vector3(0.6f, 2.4f, 0.4f), 1.5f, 1.7f, 93);
            b.AddCylinder(basePosition + new Vector3(3.6f, 0f, 2.4f), 0.18f, 0.12f, 4.2f, 6);
            b.AddBox(basePosition + new Vector3(3.6f, 4.2f, 2.4f),
                new Vector3(0.6f, 0.5f, 0.6f));
            b.AddBox(basePosition + new Vector3(3.6f, 3.1f, 2.4f),
                new Vector3(0.7f, 0.35f, 0.7f));
            AddMesh(parent, "VESSA_SummitCairn", b, concreteDark, false, true);
        }

        // --------------------------------------------------------- atmosphere

        private void ConfigureAtmosphere(Transform player)
        {
            var cameras = FindObjectsByType<Camera>();
            for (int i = 0; i < cameras.Length; i++)
            {
                if (cameras[i] == null) continue;
                cameras[i].farClipPlane = Mathf.Max(cameras[i].farClipPlane, 42000f);
            }

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.62f, 0.63f, 0.62f);
            RenderSettings.fogDensity = 0.000065f;
            RenderSettings.ambientIntensity = 1.20f;
            QualitySettings.shadowDistance = Mathf.Max(QualitySettings.shadowDistance, 320f);
        }

        // ------------------------------------------------------------- helpers

        private static void AddFencePost(D20MeshBuilder.Builder builder, Vector3 position)
        {
            builder.AddBox(position, new Vector3(0.14f, 3f, 0.14f));
        }

        private void AddMesh(Transform parent, string name, D20MeshBuilder.Builder builder,
            Material material, bool collider, bool shadows)
        {
            if (builder.Triangles.Count == 0) return;
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var mesh = builder.ToMesh(name);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            if (collider)
            {
                var meshCollider = go.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = mesh;
            }
        }

        private static Mesh BuildSphere(float radius, int longitude, int latitude)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int y = 0; y <= latitude; y++)
            {
                float v = y / (float)latitude;
                float phi = v * Mathf.PI;
                for (int x = 0; x <= longitude; x++)
                {
                    float u = x / (float)longitude;
                    float theta = u * Mathf.PI * 2f;
                    vertices.Add(new Vector3(
                        radius * Mathf.Sin(phi) * Mathf.Cos(theta),
                        radius * Mathf.Cos(phi),
                        radius * Mathf.Sin(phi) * Mathf.Sin(theta)));
                }
            }
            for (int y = 0; y < latitude; y++)
            {
                for (int x = 0; x < longitude; x++)
                {
                    int a = y * (longitude + 1) + x;
                    int b = a + longitude + 1;
                    triangles.Add(a);
                    triangles.Add(a + 1);
                    triangles.Add(b);
                    triangles.Add(a + 1);
                    triangles.Add(b + 1);
                    triangles.Add(b);
                }
            }
            var mesh = new Mesh { name = "D20_BeaconSphere" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
