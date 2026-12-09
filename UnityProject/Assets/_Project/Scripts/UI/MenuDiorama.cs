using System.Collections.Generic;
using LastSignal.World;
using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.Menu
{
    /// <summary>
    /// D24 realtime 3D main-menu backdrop. Builds a low-cost diorama of the
    /// canonical island height field with ocean, forest, storm fog, a moving
    /// camera, drifting gulls and rain, renders it through a dedicated camera
    /// into a RenderTexture, and presents that texture behind the menu UI.
    ///
    /// The camera is driven by <see cref="MenuShotDirector"/>, which moves
    /// through six authored establishing shots. Every change is a dolly blend
    /// rather than a cut, so the menu move is one continuous cinematic path.
    ///
    /// Everything is generated from the project's own IslandLayout height
    /// field, project-owned shaders/materials and project-owned textures. It is
    /// not a copy of any third-party scene and it does not stream the full
    /// gameplay island.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MenuDiorama : MonoBehaviour
    {
        private const int Grid = 128;
        private const float IslandSize = 250f;
        private const float SeaLevel = 0.06f;
        // Menu-only vertical exaggeration so the ridge silhouette reads from
        // the menu camera. Gameplay heights are untouched.
        private const float Relief = 2.4f;
        private const float SkyRadius = 900f;
        private const float SkyBottom = -120f;
        private const float SkyTop = 1400f;

        private Camera camera;
        private RenderTexture target;
        private RawImage plate;
        private Image fallback;
        private Light sunLight;
        private Transform sun;
        private Transform sky;
        private Transform[] gulls = new Transform[6];
        private ParticleSystem rain;
        private MenuShotDirector director;
        private float phaseOffset;
        private bool ready;
        private int treeCount;

        public bool IsReady => ready && target != null && camera != null;
        public int GullCount => gulls.Length;
        public int TreeCount => treeCount;
        public MenuShotDirector Director => director;
        public float CameraFieldOfView => camera != null ? camera.fieldOfView : 0f;

        public void Build(Transform canvasTransform, Image menuFallback)
        {
            fallback = menuFallback;
            phaseOffset = Random.Range(0f, 100f);

            var root = new GameObject("MENU_Diorama");
            root.transform.SetParent(transform, false);
            root.layer = 31;

            BuildIsland(root.transform);
            BuildVegetation(root.transform);
            BuildOcean(root.transform);
            BuildGulls(root.transform);
            BuildRain(root.transform);
            BuildLighting(root.transform);

            var cameraObject = new GameObject("MENU_DioramaCamera");
            cameraObject.transform.SetParent(root.transform, false);
            cameraObject.layer = 31;
            camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.075f, 0.115f, 0.155f);
            camera.fieldOfView = 41f;
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 2400f;
            camera.cullingMask = 1 << 31;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            camera.enabled = false;

            BuildSky(root.transform);
            RenderSettings.fog = false;
            RenderSettings.ambientLight = new Color(0.10f, 0.13f, 0.17f);

            target = new RenderTexture(1600, 900, 16, RenderTextureFormat.ARGB32);
            target.name = "MENU_DioramaTarget";
            target.Create();
            camera.targetTexture = target;

            var plateGo = new GameObject("MENU_DioramaPlate", typeof(RectTransform),
                typeof(RawImage));
            plateGo.transform.SetParent(canvasTransform, false);
            plate = plateGo.GetComponent<RawImage>();
            plate.texture = target;
            plate.color = Color.white;
            plate.raycastTarget = false;
            var rect = plate.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            plateGo.transform.SetSiblingIndex(0);

            if (fallback != null)
            {
                fallback.enabled = false;
                fallback.raycastTarget = false;
            }

            ready = true;
            director = gameObject.AddComponent<MenuShotDirector>();
            director.Begin();
            UpdateCamera(0f);
            camera.Render();
        }

        private void Update()
        {
            if (!ready) return;
            UpdateCamera(Time.unscaledTime + phaseOffset);
            camera.Render();
        }

        private void OnDestroy()
        {
            if (camera != null) camera.targetTexture = null;
            if (target != null)
            {
                target.Release();
                Destroy(target);
            }
        }

        private void UpdateCamera(float time)
        {
            if (director == null)
            {
                director = gameObject.AddComponent<MenuShotDirector>();
                director.Begin();
            }
            director.Evaluate(time);

            Vector3 position = director.LastPosition;
            Vector3 look = director.LastLook;
            camera.transform.position = position;
            // Turn slightly away from the island centre so the composition
            // leaves the left third of the frame clear for the menu column.
            Vector3 direction = Quaternion.Euler(0f, -9f, 0f) *
                                (look - position).normalized;
            camera.transform.rotation = Quaternion.LookRotation(direction,
                Vector3.up);
            camera.fieldOfView = director.LastFov;

            // Sky is a world-aligned cylinder, so the haze band stays on the
            // true horizon while the camera pitches through its shots.
            if (sky != null)
            {
                sky.position = Vector3.zero;
                sky.rotation = Quaternion.identity;
            }

            if (sun != null)
                sun.rotation = Quaternion.Euler(18f + Mathf.Sin(time * 0.02f) * 3f,
                    -34f + time * 0.4f, 0f);
            if (sunLight != null)
            {
                sunLight.intensity = director.KeyLight * 1.25f;
                sunLight.color = Color.Lerp(new Color(0.92f, 0.74f, 0.62f),
                    new Color(0.80f, 0.85f, 0.92f), Mathf.InverseLerp(0.5f, 1.1f,
                        director.KeyLight));
            }

            if (rain != null)
            {
                // Keep the rain volume on the camera so every shot is wet.
                Vector3 rainPosition = rain.transform.position;
                rainPosition.x = position.x;
                rainPosition.z = position.z;
                rain.transform.position = rainPosition;
                var emission = rain.emission;
                emission.rateOverTime = 80f + director.Gust * 520f;
            }

            for (int i = 0; i < gulls.Length; i++)
            {
                if (gulls[i] == null) continue;
                float a = time * (0.055f + i * 0.004f) + i * 1.7f;
                float r = 46f + i * 9f;
                gulls[i].position = new Vector3(Mathf.Cos(a) * r,
                    26f + Mathf.Sin(time * 0.6f + i) * 4f + i * 2f,
                    Mathf.Sin(a) * r);
                gulls[i].rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg + 90f,
                    Mathf.Sin(time * 2.2f + i) * 10f);
            }
        }

        private void BuildSky(Transform parent)
        {
            const int segments = 64;
            const int rows = 8;
            var go = new GameObject("MENU_SkyCylinder", typeof(MeshFilter),
                typeof(MeshRenderer));
            go.layer = 31;
            go.transform.SetParent(parent, false);
            var mesh = new Mesh { name = "MENU_SkyMesh" };
            var vertices = new Vector3[(segments + 1) * (rows + 1)];
            var uv = new Vector2[vertices.Length];
            var triangles = new int[segments * rows * 6];
            for (int r = 0; r <= rows; r++)
            {
                float v = r / (float)rows;
                float y = Mathf.Lerp(SkyBottom, SkyTop, v);
                for (int s = 0; s <= segments; s++)
                {
                    float u = s / (float)segments;
                    float angle = u * Mathf.PI * 2f;
                    int i = r * (segments + 1) + s;
                    vertices[i] = new Vector3(Mathf.Cos(angle) * SkyRadius, y,
                        Mathf.Sin(angle) * SkyRadius);
                    uv[i] = new Vector2(u, v);
                }
            }
            int t = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int s = 0; s < segments; s++)
                {
                    int i = r * (segments + 1) + s;
                    triangles[t++] = i;
                    triangles[t++] = i + segments + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + segments + 1;
                    triangles[t++] = i + segments + 2;
                }
            }
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            go.GetComponent<MeshFilter>().sharedMesh = mesh;

            const int skyWidth = 256;
            var texture = new Texture2D(skyWidth, 512, TextureFormat.RGBA32,
                false);
            texture.wrapModeU = TextureWrapMode.Repeat;
            texture.wrapModeV = TextureWrapMode.Clamp;
            var pixels = new Color[skyWidth * 512];
            for (int y = 0; y < 512; y++)
            {
                float v = y / 511f;
                float worldY = Mathf.Lerp(SkyBottom, SkyTop, v);
                Color baseColour = SkyColour(worldY);
                // Storm ceiling: two octaves of cylindrical noise so the
                // clouds wrap seamlessly and never show a seam where the
                // cylinder closes.
                float cloudFade = Mathf.SmoothStep(0f, 1f,
                    Mathf.InverseLerp(0.30f, 0.55f, v)) *
                    (1f - Mathf.SmoothStep(0f, 1f,
                        Mathf.InverseLerp(0.80f, 1f, v)));
                for (int x = 0; x < skyWidth; x++)
                {
                    float theta = x / (float)(skyWidth - 1) * Mathf.PI * 2f;
                    float cx = Mathf.Cos(theta) * 1.9f;
                    float cz = Mathf.Sin(theta) * 1.9f;
                    float a = Mathf.PerlinNoise(cx + 7.3f, cz + 3.1f + v * 5.2f);
                    float b = Mathf.PerlinNoise(cx * 2.7f + 21.2f,
                                               cz * 2.7f + 11.5f + v * 9.0f);
                    float cloud = Mathf.Clamp01((a * 0.65f + b * 0.35f - 0.42f)
                                                * 2.2f) * cloudFade;
                    Color colour = Color.Lerp(baseColour,
                        new Color(0.26f, 0.29f, 0.32f), cloud * 0.55f);
                    colour *= 1f - cloud * 0.18f;
                    pixels[y * skyWidth + x] = colour;
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null) unlit = Shader.Find("Sprites/Default");
            var material = new Material(unlit) { name = "MENU_SkyMaterial" };
            material.SetTexture("_BaseMap", texture);
            material.SetTexture("_MainTex", texture);
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Cull", 0f);
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            sky = go.transform;
        }

        /// <summary>
        /// Sky gradient as a function of world height, so the assembled
        /// cylinder keeps the haze band on the waterline at every camera angle.
        /// </summary>
        private static Color SkyColour(float worldY)
        {
            Color deep = new Color(0.035f, 0.062f, 0.078f);
            Color seaHaze = new Color(0.30f, 0.37f, 0.41f);
            Color break4 = new Color(0.13f, 0.18f, 0.23f);
            Color storm = new Color(0.045f, 0.068f, 0.095f);
            Color zenith = new Color(0.015f, 0.026f, 0.038f);
            if (worldY < 6f)
                return Color.Lerp(deep, seaHaze,
                    Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-2f, 6f, worldY)));
            if (worldY < 26f)
                return Color.Lerp(seaHaze, break4,
                    Mathf.InverseLerp(6f, 26f, worldY));
            if (worldY < 90f)
                return Color.Lerp(break4, storm,
                    Mathf.InverseLerp(26f, 90f, worldY));
            return Color.Lerp(storm, zenith,
                Mathf.InverseLerp(90f, SkyTop, worldY));
        }

        private void BuildIsland(Transform parent)
        {
            var mesh = new Mesh { name = "MENU_IslandMesh" };
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            int side = Grid + 1;
            var vertices = new Vector3[side * side];
            var uv = new Vector2[side * side];
            var colors = new Color[side * side];
            var triangles = new int[Grid * Grid * 6];
            for (int z = 0; z <= Grid; z++)
            {
                for (int x = 0; x <= Grid; x++)
                {
                    float fx = x / (float)Grid - 0.5f;
                    float fz = z / (float)Grid - 0.5f;
                    float wx = fx * IslandSize;
                    float wz = fz * IslandSize;
                    float h = Mathf.Max(IslandLayout.Height(wx, wz), -2.5f);
                    // Menu-only relief lift so the island silhouette reads
                    // from the distant menu camera; gameplay heights unchanged.
                    h = SeaLevel + (h - SeaLevel) * Relief;
                    int i = z * side + x;
                    vertices[i] = new Vector3(wx, h, wz);
                    uv[i] = new Vector2(
                        Mathf.InverseLerp(-2.5f, 78f, h), 0.5f);
                    // Slope and patch noise stop the interior reading as one
                    // flat lit dome: steep faces break to scree, pastures vary.
                    float gx = IslandLayout.Height(wx + 2.5f, wz) -
                               IslandLayout.Height(wx - 2.5f, wz);
                    float gz = IslandLayout.Height(wx, wz + 2.5f) -
                               IslandLayout.Height(wx, wz - 2.5f);
                    float slope = Mathf.Clamp01(Mathf.Sqrt(gx * gx + gz * gz) * 0.9f);
                    float patch = Mathf.PerlinNoise(wx * 0.045f + 4.1f,
                                                    wz * 0.045f + 7.3f);
                    Color baseColour = ColourForHeight(h);
                    Color rock = new Color(0.30f, 0.29f, 0.27f);
                    baseColour = Color.Lerp(baseColour, rock,
                        slope * Mathf.Lerp(0.12f, 0.45f, patch));
                    float grain = Mathf.Lerp(0.84f, 1.14f,
                        Mathf.PerlinNoise(wx * 0.085f + 9.7f,
                                          wz * 0.085f + 3.1f));
                    colors[i] = SrgbToLinear(baseColour * grain);
                }
            }

            int t = 0;
            for (int z = 0; z < Grid; z++)
            {
                for (int x = 0; x < Grid; x++)
                {
                    int i = z * side + x;
                    triangles[t++] = i;
                    triangles[t++] = i + side;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + side;
                    triangles[t++] = i + side + 1;
                }
            }
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.colors = colors;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var go = new GameObject("MENU_Island", typeof(MeshFilter),
                typeof(MeshRenderer));
            go.layer = 31;
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            // Load through Resources so the shader is guaranteed to be
            // included in the player; Shader.Find alone would be stripped.
            var material = Resources.Load<Material>("Menu/MENU_Terrain");
            if (material == null)
            {
                Shader terrain = Shader.Find("LAST SIGNAL/MenuTerrain");
                if (terrain == null) terrain = Shader.Find("Universal Render Pipeline/Unlit");
                material = new Material(terrain);
            }
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static Texture2D BuildHeightRamp()
        {
            const int steps = 256;
            var texture = new Texture2D(steps, 4, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            var pixels = new Color[steps * 4];
            for (int x = 0; x < steps; x++)
            {
                float height = Mathf.Lerp(-2.5f, 78f, x / (float)(steps - 1));
                Color colour = ColourForHeight(height);
                for (int y = 0; y < 4; y++)
                    pixels[y * steps + x] = colour;
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static Color ColourForHeight(float h)
        {
            // Smooth ramp: hard thresholds read as contour rings on a low
            // island, so each band blends into the next.
            if (h < 0.9f)
                return Color.Lerp(new Color(0.40f, 0.37f, 0.29f),
                    new Color(0.52f, 0.48f, 0.36f),
                    Mathf.InverseLerp(-4f, 0.9f, h));
            if (h < 3f)
                return Color.Lerp(new Color(0.52f, 0.48f, 0.36f),
                    new Color(0.36f, 0.38f, 0.24f),
                    Mathf.InverseLerp(0.9f, 3f, h));
            if (h < 8f)
                return Color.Lerp(new Color(0.36f, 0.38f, 0.24f),
                    new Color(0.26f, 0.33f, 0.21f),
                    Mathf.InverseLerp(3f, 8f, h));
            if (h < 22f)
                return Color.Lerp(new Color(0.26f, 0.33f, 0.21f),
                    new Color(0.17f, 0.26f, 0.17f),
                    Mathf.InverseLerp(8f, 22f, h));
            if (h < 40f)
                return Color.Lerp(new Color(0.17f, 0.26f, 0.17f),
                    new Color(0.13f, 0.21f, 0.14f),
                    Mathf.InverseLerp(22f, 40f, h));
            if (h < 58f)
                return Color.Lerp(new Color(0.13f, 0.21f, 0.14f),
                    new Color(0.25f, 0.26f, 0.22f),
                    Mathf.InverseLerp(40f, 58f, h));
            if (h < 80f)
                return Color.Lerp(new Color(0.25f, 0.26f, 0.22f),
                    new Color(0.36f, 0.37f, 0.35f),
                    Mathf.InverseLerp(58f, 80f, h));
            return Color.Lerp(new Color(0.36f, 0.37f, 0.35f),
                new Color(0.46f, 0.47f, 0.45f),
                Mathf.InverseLerp(80f, 110f, h));
        }

        /// <summary>
        /// Vertex colours are consumed as linear values, so authored sRGB
        /// swatches are converted once at mesh build time.
        /// </summary>
        private static Color SrgbToLinear(Color colour)
        {
            return new Color(Mathf.Pow(colour.r, 2.2f), Mathf.Pow(colour.g, 2.2f),
                Mathf.Pow(colour.b, 2.2f), colour.a);
        }

        private void BuildVegetation(Transform parent)
        {
            var vertices = new List<Vector3>(14000);
            var colors = new List<Color>(14000);
            var triangles = new List<int>(28000);
            var random = new System.Random(2401);
            Color trunk = new Color(0.09f, 0.13f, 0.08f);
            Color tip = new Color(0.16f, 0.24f, 0.12f);
            Color scrubLow = new Color(0.15f, 0.16f, 0.09f);
            Color scrubHigh = new Color(0.22f, 0.23f, 0.13f);
            int trees = 0;
            int shrubs = 0;
            for (int attempt = 0; attempt < 14000 && trees < 2300; attempt++)
            {
                float x = (float)(random.NextDouble() * 2.0 - 1.0) * 119f;
                float z = (float)(random.NextDouble() * 2.0 - 1.0) * 119f;
                float ground = IslandLayout.Height(x, z);
                float surface = SeaLevel + (ground - SeaLevel) * Relief;
                bool woody = surface > 3.2f && surface < 88f;
                bool scrub = surface > 1.4f && surface <= 3.2f;
                if (!woody && !scrub) continue;

                float slope = Mathf.Abs(IslandLayout.Height(x + 3f, z) -
                                        IslandLayout.Height(x - 3f, z)) +
                              Mathf.Abs(IslandLayout.Height(x, z + 3f) -
                                        IslandLayout.Height(x, z - 3f));
                if (slope > (woody ? 13.0f : 4.5f)) continue;
                // Keep the authored trail and camp clearing readable from the
                // menu camera instead of burying them in forest.
                if (IslandLayout.TrailWeight(x, z) > 0.02f) continue;
                if (Mathf.Abs(x) < 13f && Mathf.Abs(z + 58f) < 13f) continue;

                if (woody)
                {
                    float height = 4.2f + (float)random.NextDouble() * 7.4f;
                    float radius = 1.0f + (float)random.NextDouble() * 1.35f;
                    float tint = (float)random.NextDouble();
                    AddConifer(vertices, colors, triangles,
                        new Vector3(x, surface - 0.35f, z), radius, height,
                        Color.Lerp(trunk, tip, tint));
                    trees++;
                }
                else
                {
                    float height = 0.8f + (float)random.NextDouble() * 1.1f;
                    float radius = 0.5f + (float)random.NextDouble() * 0.6f;
                    AddConifer(vertices, colors, triangles,
                        new Vector3(x, surface - 0.10f, z), radius, height,
                        Color.Lerp(scrubLow, scrubHigh,
                            (float)random.NextDouble()));
                    shrubs++;
                }
            }



            // Dedicated ring pass dresses the coastal flank. The square
            // scatter alone leaves the steep rim bare, which read as a green
            // wall between the beach and the treeline.
            int flank = 0;
            for (int attempt = 0; attempt < 9000 && flank < 850; attempt++)
            {
                float angle = (float)(random.NextDouble() * Mathf.PI * 2.0);
                float radius = 72f + (float)random.NextDouble() * 40f;
                float x = Mathf.Cos(angle) * radius;
                float z = Mathf.Sin(angle) * radius;
                float ground = IslandLayout.Height(x, z);
                float surface = SeaLevel + (ground - SeaLevel) * Relief;
                if (surface < 1.6f || surface > 52f) continue;
                float slope = Mathf.Abs(IslandLayout.Height(x + 3f, z) -
                                        IslandLayout.Height(x - 3f, z)) +
                              Mathf.Abs(IslandLayout.Height(x, z + 3f) -
                                        IslandLayout.Height(x, z - 3f));
                if (slope > 20f) continue;
                if (IslandLayout.TrailWeight(x, z) > 0.02f) continue;
                float height = 4.6f + (float)random.NextDouble() * 5.2f;
                float treeRadius = 1.0f + (float)random.NextDouble() * 1.2f;
                AddConifer(vertices, colors, triangles,
                    new Vector3(x, surface - 0.3f, z), treeRadius, height,
                    Color.Lerp(trunk, tip, (float)random.NextDouble()));
                flank++;
                trees++;
            }

            // Interior pass: fills the central bowl so the canopy reads as
            // continuous cover rather than a ring around an empty dome.
            int inner = 0;
            for (int attempt = 0; attempt < 7000 && inner < 1300; attempt++)
            {
                float x = (float)(random.NextDouble() * 2.0 - 1.0) * 86f;
                float z = (float)(random.NextDouble() * 2.0 - 1.0) * 86f;
                float ground = IslandLayout.Height(x, z);
                float surface = SeaLevel + (ground - SeaLevel) * Relief;
                if (surface < 1.5f) continue;
                float slope = Mathf.Abs(IslandLayout.Height(x + 3f, z) -
                                        IslandLayout.Height(x - 3f, z)) +
                              Mathf.Abs(IslandLayout.Height(x, z + 3f) -
                                        IslandLayout.Height(x, z - 3f));
                if (slope > 24f) continue;
                if (IslandLayout.TrailWeight(x, z) > 0.02f) continue;
                if (Mathf.Abs(x) < 13f && Mathf.Abs(z + 58f) < 13f) continue;
                float height = surface > 3f
                    ? 4.4f + (float)random.NextDouble() * 5.6f
                    : 0.9f + (float)random.NextDouble() * 1.2f;
                float treeRadius = surface > 3f
                    ? 1.0f + (float)random.NextDouble() * 1.15f
                    : 0.5f + (float)random.NextDouble() * 0.5f;
                AddConifer(vertices, colors, triangles,
                    new Vector3(x, surface - 0.3f, z), treeRadius, height,
                    Color.Lerp(trunk, tip, (float)random.NextDouble()));
                inner++;
                trees++;
            }

            var mesh = new Mesh { name = "MENU_VegetationMesh" };
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var go = new GameObject("MENU_Vegetation", typeof(MeshFilter),
                typeof(MeshRenderer));
            go.layer = 31;
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            Material source = Resources.Load<Material>("Menu/MENU_Terrain");
            Material material = source != null
                ? new Material(source)
                : new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.name = "MENU_VegetationMaterial";
            material.SetColor("_Color", Color.white);
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            treeCount = trees;
        }

        private static void AddConifer(List<Vector3> vertices,
            List<Color> colors, List<int> triangles, Vector3 basePosition,
            float radius, float height, Color colour)
        {
            // Two stacked open cones read as a conifer at menu distance, use
            // ten triangles and need no texture.
            AddCone(vertices, colors, triangles, basePosition, radius,
                height * 0.68f, colour, 5);
            AddCone(vertices, colors, triangles,
                basePosition + Vector3.up * (height * 0.42f), radius * 0.62f,
                height * 0.66f, Color.Lerp(colour, Color.white * 0.9f, 0.12f),
                5);
        }

        private static void AddCone(List<Vector3> vertices, List<Color> colors,
            List<int> triangles, Vector3 basePosition, float radius,
            float height, Color colour, int sides)
        {
            Color linear = SrgbToLinear(colour);
            Color tip = SrgbToLinear(Color.Lerp(colour,
                new Color(0.55f, 0.62f, 0.45f), 0.22f));
            int apex = vertices.Count;
            vertices.Add(basePosition + Vector3.up * height);
            colors.Add(tip);
            for (int i = 0; i < sides; i++)
            {
                float angle = i / (float)sides * Mathf.PI * 2f;
                vertices.Add(basePosition + new Vector3(
                    Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
                colors.Add(linear);
            }
            for (int i = 0; i < sides; i++)
            {
                int a = apex + 1 + i;
                int b = apex + 1 + (i + 1) % sides;
                triangles.Add(apex); triangles.Add(b); triangles.Add(a);
                // Double-sided: menu vegetation is unlit and thin, so a single
                // winding would disappear from half the orbit.
                triangles.Add(apex); triangles.Add(a); triangles.Add(b);
            }
        }

        private void BuildOcean(Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Plane);
            go.name = "MENU_Ocean";
            go.layer = 31;
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, SeaLevel, 0f);
            go.transform.localScale = new Vector3(240f, 1f, 240f);
            Destroy(go.GetComponent<Collider>());
            Material source = Resources.Load<Material>("Menu/MENU_Water");
            Material material;
            if (source != null)
            {
                material = new Material(source) { name = "MENU_OceanMaterial" };
            }
            else
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                material = new Material(shader) { name = "MENU_OceanMaterial" };
                material.SetColor("_BaseColor", new Color(0.016f, 0.036f, 0.048f));
            }
            material.SetTexture("_BumpMap", BuildWaterNormals(128));
            material.SetFloat("_WaveTiling", 210f);
            material.SetFloat("_BumpScale", 0.42f);
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        /// <summary>
        /// Tileable tangent-space normal map built from four crossed sines. The
        /// ocean scrolls it every frame, which is enough movement to read as
        /// swell from the menu camera without a water simulation.
        /// </summary>
        private static Texture2D BuildWaterNormals(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, true,
                true)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                name = "MENU_WaterNormals"
            };
            var pixels = new Color[size * size];
            // (frequency x, frequency y, amplitude, phase)
            float[,] waves =
            {
                { 2f, 1f, 0.55f, 0.0f },
                { -1f, 3f, 0.35f, 1.7f },
                { 4f, -2f, 0.22f, 3.1f },
                { -3f, -3f, 0.14f, 4.6f }
            };
            for (int y = 0; y < size; y++)
            {
                float fy = y / (float)(size - 1);
                for (int x = 0; x < size; x++)
                {
                    float fx = x / (float)(size - 1);
                    float dx = 0f, dy = 0f;
                    for (int w = 0; w < waves.GetLength(0); w++)
                    {
                        float phase = Mathf.PI * 2f *
                            (waves[w, 0] * fx + waves[w, 1] * fy) + waves[w, 3];
                        float amplitude = waves[w, 2] * Mathf.PI * 2f;
                        dx += Mathf.Cos(phase) * amplitude * waves[w, 0];
                        dy += Mathf.Cos(phase) * amplitude * waves[w, 1];
                    }
                    Vector3 n = new Vector3(-dx, -dy, 3.2f).normalized;
                    pixels[y * size + x] = new Color(n.x * 0.5f + 0.5f,
                        n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private void BuildGulls(Transform parent)
        {
            var texture = new Texture2D(64, 32, TextureFormat.RGBA32, false);
            var pixels = new Color[64 * 32];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = new Color(1f, 1f, 1f, 0f);
            for (int x = 3; x < 61; x++)
            {
                float t = Mathf.Abs(x / 63f - 0.5f) * 2f;
                int y = Mathf.Clamp(Mathf.RoundToInt(22f - t * 13f), 1, 30);
                pixels[y * 64 + x] = new Color(0.06f, 0.07f, 0.08f, 1f);
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            var material = new Material(Shader.Find("Sprites/Default")) { mainTexture = texture };

            for (int i = 0; i < gulls.Length; i++)
            {
                var go = new GameObject("MENU_Gull3D", typeof(MeshFilter),
                    typeof(MeshRenderer));
                go.layer = 31;
                go.transform.SetParent(parent, false);
                var mesh = new Mesh();
                mesh.vertices = new[]
                {
                    new Vector3(-2.2f, 0f, 0f), new Vector3(0f, 0.5f, 0f),
                    new Vector3(2.2f, 0f, 0f), new Vector3(0f, -0.35f, 0f)
                };
                mesh.uv = new[]
                {
                    new Vector2(0f, 0.5f), new Vector2(0.5f, 1f),
                    new Vector2(1f, 0.5f), new Vector2(0.5f, 0f)
                };
                mesh.triangles = new[] { 0, 1, 3, 1, 2, 3 };
                mesh.RecalculateNormals();
                go.GetComponent<MeshFilter>().sharedMesh = mesh;
                go.GetComponent<MeshRenderer>().sharedMaterial = material;
                gulls[i] = go.transform;
            }
        }

        private void BuildRain(Transform parent)
        {
            var go = new GameObject("MENU_Rain3D");
            go.layer = 31;
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, 40f, 0f);
            rain = go.AddComponent<ParticleSystem>();
            var main = rain.main;
            main.startLifetime = 2.2f;
            main.startSpeed = 26f;
            main.startSize = 0.06f;
            main.maxParticles = 900;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = new Color(0.7f, 0.8f, 0.85f, 0.28f);
            var emission = rain.emission;
            emission.rateOverTime = 260f;
            var shape = rain.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(240f, 1f, 240f);
            var velocity = rain.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.y = -18f;
            velocity.x = 2.2f;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            var rainMaterial = new Material(Shader.Find("Sprites/Default"));
            var dot = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var dotPixels = new Color[16];
            for (int i = 0; i < dotPixels.Length; i++) dotPixels[i] = Color.white;
            dot.SetPixels(dotPixels);
            dot.Apply(false, true);
            rainMaterial.mainTexture = dot;
            renderer.material = rainMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 7f;
            renderer.velocityScale = 0.06f;
        }

        private void BuildLighting(Transform parent)
        {
            var go = new GameObject("MENU_DioramaSun");
            go.layer = 31;
            go.transform.SetParent(parent, false);
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.86f, 0.82f, 0.72f);
            light.intensity = 1.15f;
            light.shadows = LightShadows.None;
            light.cullingMask = 1 << 31;
            sun = go.transform;
            sunLight = light;
        }
    }
}
