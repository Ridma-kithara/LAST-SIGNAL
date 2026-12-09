using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastSignal.World
{
    /// <summary>
    /// D20 chunk streamer. The preserved Phase 6 slice occupies the centre
    /// chunk and is never regenerated. Adjacent 260 m chunks are built around
    /// the player at three LODs, with colliders for the near ring and cheap
    /// meshes for scenic HLOD. Each chunk carries a deterministic terrain
    /// texture sampled from the canonical height field, so the streamed ground
    /// reads as sand, jungle, ash or rock rather than flat vertex colour.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D20TerrainStreamer : MonoBehaviour
    {
        public const float ChunkSize = 260f;
        public const float ChunkHalf = ChunkSize * 0.5f;
        public const int NearResolution = 33;
        public const int MidResolution = 17;
        public const int FarResolution = 9;

        public int viewRadius = 3;
        public int scenicRadius = 6;
        public int initialBurst = 24;
        public int chunksPerFrame = 2;

        private sealed class Chunk
        {
            public Vector2Int key;
            public GameObject gameObject;
            public int lod;
            public int resolution;
            public bool collider;
        }

        private readonly Dictionary<Vector2Int, Chunk> chunks =
            new Dictionary<Vector2Int, Chunk>();
        private readonly HashSet<Vector2Int> queued = new HashSet<Vector2Int>();
        private readonly List<Vector2Int> buildQueue = new List<Vector2Int>();

        private Transform player;
        private Transform root;
        private Vector2Int lastCenter = new Vector2Int(int.MinValue, int.MinValue);
        private float refreshTimer;
        private bool primed;
        private int generatedCount;
        private int unloadedCount;

        private Material rock;
        private Material bark;
        private Material leaf;
        private Material leafLight;
        private Material leafCool;
        private Material bush;
        private Material seabed;

        public int LoadedChunkCount => chunks.Count;
        public int QueuedChunkCount => buildQueue.Count;
        public int GeneratedChunkCount => generatedCount;
        public int UnloadedChunkCount => unloadedCount;
        public Transform Player => player;
        public int LastQueuedCount { get; private set; }
        public float LastChunkBuildMilliseconds { get; private set; }

        public static Vector2Int ChunkCoord(float x, float z)
        {
            return new Vector2Int(
                Mathf.FloorToInt((x + ChunkHalf) / ChunkSize),
                Mathf.FloorToInt((z + ChunkHalf) / ChunkSize));
        }

        public static Vector2 ChunkOrigin(Vector2Int key)
        {
            return new Vector2(
                -ChunkHalf + key.x * ChunkSize,
                -ChunkHalf + key.y * ChunkSize);
        }

        public static bool IsActISliceChunk(Vector2Int key)
        {
            return key.x == 0 && key.y == 0;
        }

        public static int LodFor(Vector2Int key, int nearRadius, int scenic)
        {
            int distance = Mathf.Max(Mathf.Abs(key.x), Mathf.Abs(key.y));
            if (distance <= nearRadius) return distance <= Mathf.Max(1, nearRadius - 1) ? 0 : 1;
            if (distance <= scenic) return 2;
            return -1;
        }

        public void Configure(Transform playerTransform)
        {
            player = playerTransform;
        }

        private void Awake()
        {
            root = new GameObject("D20_StreamedTerrain").transform;
            root.SetParent(transform, false);
            rock = Lit("D20_Rock", new Color(0.27f, 0.27f, 0.25f), 0.16f);
            bark = Lit("D20_Bark", new Color(0.23f, 0.16f, 0.10f), 0.08f);
            leaf = Lit("D20_Leaf", new Color(0.15f, 0.34f, 0.12f), 0.06f);
            leafLight = Lit("D20_LeafLight", new Color(0.24f, 0.42f, 0.14f), 0.07f);
            leafCool = Lit("D20_LeafCool", new Color(0.12f, 0.30f, 0.17f), 0.06f);
            bush = Lit("D20_Bush", new Color(0.18f, 0.33f, 0.13f), 0.05f);
            seabed = Lit("D20_Seabed", new Color(0.09f, 0.15f, 0.16f), 0.10f);
        }

        private void Start()
        {
            if (player == null)
            {
                var motor = FindAnyObjectByType<LastSignal.Player.ThirdPersonController>();
                if (motor != null) player = motor.transform;
            }
            Refresh(true);
        }

        private void Update()
        {
            if (player == null) return;

            refreshTimer -= Time.deltaTime;
            if (refreshTimer <= 0f)
            {
                refreshTimer = 0.35f;
                Refresh(false);
            }

            int budget = primed ? chunksPerFrame : initialBurst;
            PumpQueue(budget);
            if (!primed && buildQueue.Count == 0) primed = true;
        }

        /// <summary>Rebuilds the desired chunk set around the player.</summary>
        public void Refresh(bool immediate)
        {
            if (player == null) return;
            Vector2 point = new Vector2(player.position.x, player.position.z);
            Vector2Int center = ChunkCoord(point.x, point.y);
            if (!immediate && center == lastCenter) return;
            lastCenter = center;

            var desired = new HashSet<Vector2Int>();
            var ordered = new List<Vector2Int>();
            for (int dx = -scenicRadius; dx <= scenicRadius; dx++)
            {
                for (int dz = -scenicRadius; dz <= scenicRadius; dz++)
                {
                    var key = new Vector2Int(center.x + dx, center.y + dz);
                    if (IsActISliceChunk(key)) continue;
                    int lod = LodFor(new Vector2Int(dx, dz), viewRadius, scenicRadius);
                    if (lod < 0) continue;
                    desired.Add(key);
                    ordered.Add(key);
                }
            }

            ordered.Sort((a, b) =>
            {
                int da = Mathf.Max(Mathf.Abs(a.x - center.x), Mathf.Abs(a.y - center.y));
                int db = Mathf.Max(Mathf.Abs(b.x - center.x), Mathf.Abs(b.y - center.y));
                if (da != db) return da.CompareTo(db);
                return a.x == b.x ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x);
            });

            var remove = new List<Vector2Int>();
            foreach (var pair in chunks)
                if (!desired.Contains(pair.Key)) remove.Add(pair.Key);
            for (int i = 0; i < remove.Count; i++) Unload(remove[i]);

            buildQueue.Clear();
            queued.Clear();
            for (int i = 0; i < ordered.Count; i++)
            {
                Vector2Int key = ordered[i];
                if (chunks.ContainsKey(key)) continue;
                buildQueue.Add(key);
                queued.Add(key);
            }
            LastQueuedCount = buildQueue.Count;

            if (immediate) PumpQueue(initialBurst);
        }

        /// <summary>Builds all currently queued chunks. Used by tests and validation.</summary>
        public int PumpForTest(int maximum = 512)
        {
            Refresh(true);
            PumpQueue(maximum);
            return chunks.Count;
        }

        private void PumpQueue(int budget)
        {
            if (budget <= 0 || buildQueue.Count == 0) return;
            float start = Time.realtimeSinceStartup;
            int built = 0;
            while (buildQueue.Count > 0 && built < budget)
            {
                Vector2Int key = buildQueue[0];
                buildQueue.RemoveAt(0);
                queued.Remove(key);
                if (chunks.ContainsKey(key)) continue;
                BuildChunk(key);
                built++;
            }
            if (built > 0)
                LastChunkBuildMilliseconds = (Time.realtimeSinceStartup - start) * 1000f;
        }

        private void BuildChunk(Vector2Int key)
        {
            int lod = LodFor(new Vector2Int(key.x - lastCenter.x, key.y - lastCenter.y),
                viewRadius, scenicRadius);
            if (lod < 0) return;
            int resolution = lod == 0 ? NearResolution : lod == 1 ? MidResolution : FarResolution;
            bool collider = lod <= 1;
            Vector2 origin = ChunkOrigin(key);

            var go = new GameObject("D20_CHUNK_" + key.x + "_" + key.y);
            go.layer = 8; // Ground layer used by the existing character controller.
            go.transform.SetParent(root, false);

            Mesh mesh = BuildMesh(origin, resolution);
            var filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = BuildChunkMaterial(origin, lod);
            renderer.shadowCastingMode = lod == 0 ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.receiveShadows = lod <= 1;

            if (collider)
            {
                var meshCollider = go.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = mesh;
                meshCollider.cookingOptions = MeshColliderCookingOptions.CookForFasterSimulation;
            }

            if (lod == 0) BuildVegetation(go.transform, key, origin);

            chunks[key] = new Chunk
            {
                key = key,
                gameObject = go,
                lod = lod,
                resolution = resolution,
                collider = collider
            };
            generatedCount++;
        }

        private Mesh BuildMesh(Vector2 origin, int resolution)
        {
            int count = resolution * resolution;
            var vertices = new Vector3[count];
            var uvs = new Vector2[count];
            var triangles = new int[(resolution - 1) * (resolution - 1) * 6];
            float step = ChunkSize / (resolution - 1);

            for (int iz = 0; iz < resolution; iz++)
            {
                for (int ix = 0; ix < resolution; ix++)
                {
                    float wx = origin.x + ix * step;
                    float wz = origin.y + iz * step;
                    int index = iz * resolution + ix;
                    vertices[index] = new Vector3(ix * step, D20WorldLayout.Height(wx, wz),
                        iz * step);
                    uvs[index] = new Vector2(ix / (float)(resolution - 1),
                        iz / (float)(resolution - 1));
                }
            }

            int t = 0;
            for (int iz = 0; iz < resolution - 1; iz++)
            {
                for (int ix = 0; ix < resolution - 1; ix++)
                {
                    int i = iz * resolution + ix;
                    triangles[t++] = i;
                    triangles[t++] = i + resolution;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + resolution;
                    triangles[t++] = i + resolution + 1;
                }
            }

            var mesh = new Mesh { name = "D20_ChunkMesh" };
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private void Unload(Vector2Int key)
        {
            Chunk chunk;
            if (!chunks.TryGetValue(key, out chunk)) return;
            chunks.Remove(key);
            if (chunk.gameObject != null)
            {
                if (chunk.gameObject.TryGetComponent<MeshFilter>(out var filter) &&
                    filter.sharedMesh != null)
                    Destroy(filter.sharedMesh);
                if (chunk.gameObject.TryGetComponent<MeshRenderer>(out var renderer) &&
                    renderer.sharedMaterial != null)
                {
                    if (renderer.sharedMaterial.HasProperty("_BaseMap"))
                    {
                        var map = renderer.sharedMaterial.GetTexture("_BaseMap");
                        if (map != null && map is Texture2D texture &&
                            texture.name.StartsWith("D20_ChunkTex"))
                            Destroy(texture);
                    }
                    Destroy(renderer.sharedMaterial);
                }
                Destroy(chunk.gameObject);
            }
            unloadedCount++;
        }

        public bool IsLoadedAt(float x, float z)
        {
            return chunks.ContainsKey(ChunkCoord(x, z));
        }

        public bool IsActISlicePreserved()
        {
            return !chunks.ContainsKey(Vector2Int.zero);
        }

        public void ClearForTest()
        {
            var keys = new List<Vector2Int>(chunks.Keys);
            for (int i = 0; i < keys.Count; i++) Unload(keys[i]);
            buildQueue.Clear();
            queued.Clear();
        }

        // ------------------------------------------------------------ visuals

        private static Material Lit(string name, Color color, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        private Material BuildChunkMaterial(Vector2 origin, int lod)
        {
            int textureSize = lod == 0 ? 128 : lod == 1 ? 64 : 32;
            var texture = BuildChunkTexture(origin, textureSize);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader)
            {
                name = "D20_ChunkMat_" + origin.x + "_" + origin.y
            };
            material.SetTexture("_BaseMap", texture);
            material.SetTexture("_MainTex", texture);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.10f);
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0f);

            // D21: real surface relief instead of a flat painted texture. The
            // normal map is derived from the canonical height field, so rock
            // faces, dunes and riverbanks catch the sun at the right angle.
            var normal = BuildChunkNormalMap(origin, Mathf.Max(32, textureSize / 2));
            if (normal != null)
            {
                material.SetTexture("_BumpMap", normal);
                if (material.HasProperty("_BumpScale")) material.SetFloat("_BumpScale", 1.35f);
                material.EnableKeyword("_NORMALMAP");
            }
            return material;
        }

        private static Texture2D BuildChunkNormalMap(Vector2 origin, int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false, true)
            {
                name = "D20_ChunkNormal_" + Mathf.RoundToInt(origin.x) + "_" +
                       Mathf.RoundToInt(origin.y),
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            float step = ChunkSize / size;
            const float relief = 1.1f;
            for (int iz = 0; iz < size; iz++)
            {
                float z = origin.y + (iz + 0.5f) * step;
                for (int ix = 0; ix < size; ix++)
                {
                    float x = origin.x + (ix + 0.5f) * step;
                    float hx = D20WorldLayout.Height(x + step, z) -
                               D20WorldLayout.Height(x - step, z);
                    float hz = D20WorldLayout.Height(x, z + step) -
                               D20WorldLayout.Height(x, z - step);
                    Vector3 n = new Vector3(-hx * relief, 2f * step, -hz * relief).normalized;
                    pixels[iz * size + ix] = new Color32(
                        (byte)((n.x * 0.5f + 0.5f) * 255f),
                        (byte)((n.y * 0.5f + 0.5f) * 255f),
                        (byte)((n.z * 0.5f + 0.5f) * 255f), 255);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private static Texture2D BuildChunkTexture(Vector2 origin, int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false)
            {
                name = "D20_ChunkTex_" + Mathf.RoundToInt(origin.x) + "_" +
                       Mathf.RoundToInt(origin.y),
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int iz = 0; iz < size; iz++)
            {
                float z = origin.y + (iz + 0.5f) / size * ChunkSize;
                for (int ix = 0; ix < size; ix++)
                {
                    float x = origin.x + (ix + 0.5f) / size * ChunkSize;
                    float height = D20WorldLayout.Height(x, z);
                    float slope = D20WorldLayout.SlopeDegrees(x, z);
                    Color colour = GroundColour(height, slope, x, z);
                    float grain = Mathf.PerlinNoise(x * 0.09f + 4.1f, z * 0.09f + 8.7f);
                    colour *= 0.90f + grain * 0.18f;
                    pixels[iz * size + ix] = colour;
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private static Color GroundColour(float height, float slope, float x, float z)
        {
            D20WorldLayout.Region region = D20WorldLayout.RegionAt(x, z, true);
            string id = region != null ? region.id : "";

            if (height < -0.15f)
            {
                float depth = Mathf.Clamp01(-height / 6f);
                return Color.Lerp(new Color(0.16f, 0.29f, 0.28f),
                    new Color(0.035f, 0.10f, 0.13f), depth);
            }

            bool wreckCoast = id == "wreck_coast";
            if (height < 1.55f)
                return wreckCoast
                    ? new Color(0.19f, 0.18f, 0.16f)
                    : new Color(0.66f, 0.60f, 0.44f);
            if (height < 3.2f)
                return wreckCoast
                    ? new Color(0.23f, 0.22f, 0.20f)
                    : new Color(0.55f, 0.51f, 0.38f);

            if (slope > 40f || height > 610f)
                return Color.Lerp(new Color(0.28f, 0.27f, 0.25f),
                    new Color(0.44f, 0.43f, 0.41f), Mathf.Clamp01((height - 600f) / 180f));

            if (id == "cinder_ridge")
                return Color.Lerp(new Color(0.17f, 0.15f, 0.13f),
                    new Color(0.30f, 0.26f, 0.21f), Mathf.Clamp01(height / 320f));

            if (id == "greenroof")
                return Color.Lerp(new Color(0.10f, 0.25f, 0.10f),
                    new Color(0.18f, 0.36f, 0.14f), Mathf.Clamp01(height / 90f));

            if (id == "silverfall_dam")
                return new Color(0.22f, 0.30f, 0.19f);
            if (id == "meridian_annex" || id == "lumen")
                return new Color(0.34f, 0.39f, 0.24f);
            if (id == "wreck_harbor" || id == "tideline_camp")
                return new Color(0.35f, 0.38f, 0.24f);

            return Color.Lerp(new Color(0.25f, 0.36f, 0.19f),
                new Color(0.31f, 0.33f, 0.22f), Mathf.Clamp01(height / 220f));
        }

        private void BuildVegetation(Transform parent, Vector2Int key, Vector2 origin)
        {
            var random = new System.Random(key.x * 73856093 ^ key.y * 19349663 ^ 0x5D20);
            var trunkVerts = new List<Vector3>();
            var trunkTris = new List<int>();
            var leafVerts = new List<Vector3>();
            var leafTris = new List<int>();
            var rockVerts = new List<Vector3>();
            var rockTris = new List<int>();

            D20WorldLayout.Region region = D20WorldLayout.RegionAt(
                origin.x + ChunkHalf, origin.y + ChunkHalf, true);
            string id = region != null ? region.id : "";
            Material selectedLeaf = id == "greenroof" ? leafCool
                : id == "cinder_ridge" ? leafLight
                : (id == "wreck_coast" || id == "tideline_camp") ? leafLight : leaf;
            int trees = id == "greenroof" ? 30 + random.Next(0, 16)
                : id == "cinder_ridge" || id == "lumen" ? 3 + random.Next(0, 3)
                : 12 + random.Next(0, 10);

            for (int i = 0; i < trees; i++)
            {
                float x = origin.x + (float)random.NextDouble() * ChunkSize;
                float z = origin.y + (float)random.NextDouble() * ChunkSize;
                float h = D20WorldLayout.Height(x, z);
                if (h < 2.6f || h > 560f) continue;
                if (D20WorldLayout.SlopeDegrees(x, z) > 32f) continue;
                float height = 5.5f + (float)random.NextDouble() * 7.5f;
                float radius = 0.18f + (float)random.NextDouble() * 0.24f;
                AddTrunk(trunkVerts, trunkTris, new Vector3(x, h, z), radius, height);
                float canopy = 2.0f + (float)random.NextDouble() * 2.1f;
                AddCone(leafVerts, leafTris, new Vector3(x, h + height * 0.62f, z),
                    canopy, height * 0.58f, 9);
                AddCone(leafVerts, leafTris, new Vector3(x, h + height * 0.84f, z),
                    canopy * 0.78f, height * 0.46f, 9);
                AddCone(leafVerts, leafTris, new Vector3(x, h + height * 1.00f, z),
                    canopy * 0.52f, height * 0.34f, 8);
            }

            // D21 understory: bushes and ferns break the bare ground plane and
            // read as forest floor instead of painted green.
            int bushes = id == "greenroof" ? 16 + random.Next(0, 10) : 5 + random.Next(0, 5);
            for (int i = 0; i < bushes; i++)
            {
                float x = origin.x + (float)random.NextDouble() * ChunkSize;
                float z = origin.y + (float)random.NextDouble() * ChunkSize;
                float h = D20WorldLayout.Height(x, z);
                if (h < 2.2f || h > 540f) continue;
                if (D20WorldLayout.SlopeDegrees(x, z) > 38f) continue;
                float radius = 0.55f + (float)random.NextDouble() * 0.95f;
                AddCone(leafVerts, leafTris, new Vector3(x, h + 0.05f, z),
                    radius, 0.7f + (float)random.NextDouble() * 1.0f, 7);
            }

            int rocks = 2 + random.Next(0, 4);
            for (int i = 0; i < rocks; i++)
            {
                float x = origin.x + (float)random.NextDouble() * ChunkSize;
                float z = origin.y + (float)random.NextDouble() * ChunkSize;
                float h = D20WorldLayout.Height(x, z);
                if (h < 0.4f) continue;
                float radius = 0.5f + (float)random.NextDouble() * 1.8f;
                AddRock(rockVerts, rockTris, new Vector3(x, h, z), radius,
                    0.45f + (float)random.NextDouble() * 0.8f);
            }

            if (trunkTris.Count > 0)
                AddMeshObject(parent, "VEG_Trunks", trunkVerts, trunkTris, bark, true);
            if (leafTris.Count > 0)
                AddMeshObject(parent, "VEG_Canopy", leafVerts, leafTris, selectedLeaf, true);
            if (rockTris.Count > 0)
                AddMeshObject(parent, "VEG_Rocks", rockVerts, rockTris, rock, true);
        }

        private static void AddMeshObject(Transform parent, string name, List<Vector3> verts,
            List<int> tris, Material material, bool shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var mesh = new Mesh { name = name };
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.receiveShadows = true;
        }

        private static void AddTrunk(List<Vector3> verts, List<int> tris, Vector3 basePosition,
            float radius, float height)
        {
            const int sides = 6;
            int start = verts.Count;
            for (int ring = 0; ring < 2; ring++)
            {
                float y = basePosition.y + (ring == 0 ? 0f : height);
                float r = ring == 0 ? radius : radius * 0.62f;
                for (int i = 0; i < sides; i++)
                {
                    float angle = i / (float)sides * Mathf.PI * 2f;
                    verts.Add(new Vector3(basePosition.x + Mathf.Cos(angle) * r, y,
                        basePosition.z + Mathf.Sin(angle) * r));
                }
            }
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                tris.Add(start + i);
                tris.Add(start + sides + i);
                tris.Add(start + next);
                tris.Add(start + next);
                tris.Add(start + sides + i);
                tris.Add(start + sides + next);
            }
        }

        private static void AddCone(List<Vector3> verts, List<int> tris, Vector3 basePosition,
            float radius, float height, int sides)
        {
            int start = verts.Count;
            for (int i = 0; i < sides; i++)
            {
                float angle = i / (float)sides * Mathf.PI * 2f;
                verts.Add(new Vector3(basePosition.x + Mathf.Cos(angle) * radius,
                    basePosition.y, basePosition.z + Mathf.Sin(angle) * radius));
            }
            verts.Add(new Vector3(basePosition.x, basePosition.y + height, basePosition.z));
            int tip = start + sides;
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                tris.Add(start + i);
                tris.Add(tip);
                tris.Add(start + next);
            }
        }

        private static void AddRock(List<Vector3> verts, List<int> tris, Vector3 basePosition,
            float radius, float height)
        {
            const int sides = 7;
            int start = verts.Count;
            for (int i = 0; i < sides; i++)
            {
                float angle = i / (float)sides * Mathf.PI * 2f;
                float r = radius * (0.82f + (i % 3) * 0.09f);
                verts.Add(new Vector3(basePosition.x + Mathf.Cos(angle) * r,
                    basePosition.y, basePosition.z + Mathf.Sin(angle) * r));
            }
            verts.Add(new Vector3(basePosition.x, basePosition.y + height, basePosition.z));
            int tip = start + sides;
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                tris.Add(start + i);
                tris.Add(tip);
                tris.Add(start + next);
            }
        }
    }
}
