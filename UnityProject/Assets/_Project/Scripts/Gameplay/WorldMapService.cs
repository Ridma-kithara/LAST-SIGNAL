using System;
using System.Collections.Generic;
using LastSignal.Player;
using LastSignal.World;
using UnityEngine;

namespace LastSignal.Survival
{
    public enum MapMarkerKind
    {
        Landmark,
        Shelter,
        Resource,
        Mission
    }

    [Serializable]
    public sealed class MapRegion
    {
        public string id = "";
        public string name = "";
        public float centerX;
        public float centerZ;
        public float radius = 20f;
        public bool discovered;
    }

    [Serializable]
    public sealed class MapMarker
    {
        public string id = "";
        public string name = "";
        public MapMarkerKind kind = MapMarkerKind.Landmark;
        public float x;
        public float z;
        public bool discovered;
        [TextArea(1, 3)] public string description = "";
    }

    [Serializable]
    public sealed class MapWaypoint
    {
        public string id = "";
        public string name = "";
        public float x;
        public float z;
    }

    [Serializable]
    public sealed class MapSnapshot
    {
        public string fogPngBase64 = "";
        public int maskSize = 128;
        public List<string> discoveredRegions = new List<string>();
        public List<string> discoveredMarkers = new List<string>();
        public List<MapWaypoint> waypoints = new List<MapWaypoint>();
    }

    /// <summary>
    /// Survey state for the playable southern slice. The base map is generated
    /// from the same deterministic height field that builds the terrain, so the
    /// coastline, stream, forest, camp, bridge and relay on the map match the
    /// ground the player can walk. Fog of war is a real 128² mask persisted as a
    /// PNG in the save. No fast-travel network is offered because no canon route
    /// is authored in this slice.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldMapService : MonoBehaviour
    {
        public const int MaskSize = 128;
        public const int MapTextureSize = 320;

        [SerializeField] private Transform player;
        [SerializeField] private ThirdPersonController motor;
        [SerializeField] private MissionService missions;
        [SerializeField] private List<MapRegion> regions = new List<MapRegion>();
        [SerializeField] private List<MapMarker> markers = new List<MapMarker>();
        [SerializeField] private List<MapWaypoint> waypoints = new List<MapWaypoint>();

        private Texture2D mapTexture;
        private Texture2D fogTexture;
        private Color32[] fogPixels;
        private Vector3 lastRevealPoint = new Vector3(9999f, 0f, 9999f);
        private float revealTimer;
        private int discoveredRegionCount;
        private int discoveredMarkerCount;

        /// <summary>
        /// True once the D20 canonical world has asked the survey to cover the
        /// whole 214 km² island instead of the 260 m Act I slice. The map
        /// texture, regions, marker projection and fog mask all switch to the
        /// canonical domain in one call so they can never disagree.
        /// </summary>
        public static bool CanonicalDomain { get; private set; }

        public event Action Changed;

        public Texture2D MapTexture => mapTexture;
        public Texture2D FogTexture => fogTexture;
        public IReadOnlyList<MapRegion> Regions => regions;
        public IReadOnlyList<MapMarker> Markers => markers;
        public IReadOnlyList<MapWaypoint> Waypoints => waypoints;
        public int DiscoveredRegionCount => discoveredRegionCount;
        public int DiscoveredMarkerCount => discoveredMarkerCount;
        public Transform Player => player;
        public MissionService Missions => missions;

        public float RevealPercent
        {
            get
            {
                if (fogPixels == null || fogPixels.Length == 0) return 0f;
                int clear = 0;
                for (int i = 0; i < fogPixels.Length; i++)
                    if (fogPixels[i].a < 64) clear++;
                return clear / (float)fogPixels.Length;
            }
        }

        public string CurrentRegionName
        {
            get
            {
                if (player == null) return "Unknown";
                Vector3 point = player.position;
                if (CanonicalDomain)
                {
                    D20WorldLayout.Region region = D20WorldLayout.RegionAt(
                        point.x, point.z);
                    if (region != null) return region.displayName;
                    return "Open water";
                }
                for (int i = 0; i < regions.Count; i++)
                {
                    MapRegion region = regions[i];
                    float dx = point.x - region.centerX;
                    float dz = point.z - region.centerZ;
                    if (dx * dx + dz * dz <= region.radius * region.radius)
                        return region.name;
                }
                return "Wreck Coast";
            }
        }

        private void Awake()
        {
            if (player == null)
            {
                ThirdPersonController controller = FindAnyObjectByType<ThirdPersonController>();
                if (controller != null)
                {
                    player = controller.transform;
                    motor = controller;
                }
            }
            if (motor == null && player != null) motor = player.GetComponent<ThirdPersonController>();
            if (missions == null) missions = FindAnyObjectByType<MissionService>();

            BuildRegions();
            BuildMarkers();
            if (CanonicalDomain)
            {
                BuildCanonicalRegions();
                BuildCanonicalMarkers();
            }
            BuildMapTexture();
            BuildFog();
        }

        private void Start()
        {
            RevealAt(player != null ? player.position : IslandLayout.Spawn, 30f);
            DiscoverAround(player != null ? player.position : IslandLayout.Spawn);
            Changed?.Invoke();
        }

        private void Update()
        {
            if (player == null) return;
            revealTimer -= Time.deltaTime;
            if (revealTimer > 0f) return;
            revealTimer = 0.35f;
            Vector3 point = player.position;
            if ((point - lastRevealPoint).sqrMagnitude < 4f && RevealPercent > 0.001f)
                return;
            RevealAt(point, 26f);
            DiscoverAround(point);
        }

        private void BuildRegions()
        {
            regions = new List<MapRegion>
            {
                Region("wreck_coast", "Wreck Coast", 0f, -86f, 34f),
                Region("tideline_camp", "Tideline Camp", 0f, -58f, 17f),
                Region("greenroof", "Greenroof Jungle", -62f, 0f, 54f),
                Region("lumen", "Lumen Station", 22f, -14f, 19f),
                Region("meridian", "Meridian Annex", 70f, 24f, 30f),
                Region("throat", "The Throat", 0f, -46f, 12f),
                Region("cormorant", "Cormorant Tower", 82f, 18f, 18f)
            };
        }

        private static MapRegion Region(string id, string name, float x, float z, float radius)
        {
            return new MapRegion
            {
                id = id,
                name = name,
                centerX = x,
                centerZ = z,
                radius = radius
            };
        }

        private void BuildMarkers()
        {
            markers = new List<MapMarker>
            {
                Marker("wreck_debris", "Wreck debris", MapMarkerKind.Mission, -1.5f, -84f,
                    "The aircraft's beach debris: cockpit recorder, cargo pod and the tail section."),
                Marker("shelter_dune", "Dune shelter", MapMarkerKind.Shelter, -13f, -72f,
                    "Half-buried fishing hut. A safe rest point and the Tide Keeper lintel."),
                Marker("camp", "Tideline Camp", MapMarkerKind.Shelter, 0f, -58f,
                    "Driftward's working camp: kitchen, clinic, water tower and storage."),
                Marker("bridge", "Stream bridge", MapMarkerKind.Landmark, 0f, -46f,
                    "The only dry crossing between the coast and the relay trail."),
                Marker("relay", "Lumen Station relay", MapMarkerKind.Landmark, 21f, -13f,
                    "The working relay plateau on the old Meridian line."),
                Marker("hollows", "The Hollows", MapMarkerKind.Landmark, -42f, -52f,
                    "Forest depression west of the trail. The island sounds wrong here."),
                Marker("meridian_annex", "Meridian Annex", MapMarkerKind.Landmark, 72f, 26f,
                    "High eastern plateau and administration route."),
                Marker("cormorant_tower", "Cormorant Tower", MapMarkerKind.Landmark, 78f, 18f,
                    "Coastal cliff approach; a long drop and salt wind.")
            };

            ResourceNode[] nodes = FindObjectsByType<ResourceNode>();
            for (int i = 0; i < nodes.Length; i++)
            {
                ResourceNode node = nodes[i];
                if (node == null) continue;
                ItemDefinition item = Phase6Content.GetItem(node.ItemId);
                string name = item != null ? item.displayName : node.ItemId;
                markers.Add(Marker("resource_" + node.NodeId, name, MapMarkerKind.Resource,
                    node.transform.position.x, node.transform.position.z,
                    "Gatherable node."));
            }
        }

        private static MapMarker Marker(string id, string name, MapMarkerKind kind,
            float x, float z, string description)
        {
            return new MapMarker
            {
                id = id,
                name = name,
                kind = kind,
                x = x,
                z = z,
                description = description
            };
        }

        // ---------------------------------------------------- canonical survey

        /// <summary>
        /// Switches the survey from the 260 m Act I slice to the full canonical
        /// island. Called by the D20 world bootstrap after the canonical terrain
        /// exists, so map projection and the world streamer share one domain.
        /// </summary>
        public void EnableCanonicalMap()
        {
            if (CanonicalDomain)
            {
                BuildMapTexture();
                return;
            }

            CanonicalDomain = true;
            BuildCanonicalRegions();
            BuildCanonicalMarkers();

            if (mapTexture != null) Destroy(mapTexture);
            mapTexture = BuildCanonicalSurveyTexture(512);

            // The fog mask is stored in normalised UV, so it remains valid; it
            // is rebuilt only to guarantee a clean chart when the domain
            // switches during a session.
            BuildFog();
            Vector3 origin = player != null ? player.position : Vector3.zero;
            RevealAt(origin, 30f);
            DiscoverAround(origin);
            Changed?.Invoke();
        }

        private void BuildCanonicalRegions()
        {
            regions = new List<MapRegion>();
            for (int i = 0; i < D20WorldLayout.Regions.Length; i++)
            {
                D20WorldLayout.Region region = D20WorldLayout.Regions[i];
                regions.Add(new MapRegion
                {
                    id = region.id,
                    name = region.displayName,
                    centerX = region.centre.x,
                    centerZ = region.centre.y,
                    // Labels use a circular footprint; use the larger ellipse
                    // semiaxis so a discovered label never hides the region.
                    radius = Mathf.Max(region.radiusX, region.radiusZ)
                });
            }
        }

        private void BuildCanonicalMarkers()
        {
            markers = new List<MapMarker>
            {
                // Act I mission markers keep their ids because mission objectives
                // reference them directly.
                Marker("wreck_debris", "Wreck debris", MapMarkerKind.Mission, 0f, -84f,
                    "The aircraft's beach debris: cockpit recorder, cargo pod and the tail section."),
                Marker("shelter_dune", "Dune shelter", MapMarkerKind.Shelter, -13f, -72f,
                    "Half-buried fishing hut. A safe rest point and the Tide Keeper lintel."),
                Marker("camp", "Tideline Camp (shore outpost)", MapMarkerKind.Shelter, 0f, -58f,
                    "Driftward's temporary shore outpost. The canonical Tideline village is on the west coast."),
                Marker("bridge", "Stream bridge", MapMarkerKind.Landmark, 0f, -46f,
                    "The only dry crossing between the coast and the relay trail."),
                Marker("relay", "Lumen relay", MapMarkerKind.Landmark, 21f, -13f,
                    "The working relay plateau on the old Meridian line."),
                Marker("throat", "The Throat", MapMarkerKind.Landmark, 0f, -46f,
                    "Narrow channel north of the shore outpost."),
            };

            for (int i = 0; i < D20WorldLayout.Landmarks.Length; i++)
            {
                D20WorldLayout.Landmark landmark = D20WorldLayout.Landmarks[i];
                bool duplicate = false;
                for (int j = 0; j < markers.Count; j++)
                {
                    float dx = markers[j].x - landmark.position.x;
                    float dz = markers[j].z - landmark.position.y;
                    if (dx * dx + dz * dz < 40f * 40f)
                    {
                        duplicate = true;
                        break;
                    }
                }
                if (duplicate) continue;

                markers.Add(Marker("d20_" + landmark.id, landmark.displayName,
                    MapMarkerKind.Landmark,
                    landmark.position.x, landmark.position.y,
                    "Canonical landmark " + landmark.canonSource + "."));
            }

            ResourceNode[] nodes = FindObjectsByType<ResourceNode>();
            for (int i = 0; i < nodes.Length; i++)
            {
                ResourceNode node = nodes[i];
                if (node == null) continue;
                ItemDefinition item = Phase6Content.GetItem(node.ItemId);
                string name = item != null ? item.displayName : node.ItemId;
                markers.Add(Marker("resource_" + node.NodeId, name, MapMarkerKind.Resource,
                    node.transform.position.x, node.transform.position.z,
                    "Gatherable node."));
            }
        }

        /// <summary>
        /// Renders the canonical survey chart: the whole 214 km² silhouette,
        /// regional tint, hillshade, coastline and the 780 m Vessa crown.
        /// </summary>
        public static Texture2D BuildCanonicalSurveyTexture(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false)
            {
                name = "D20_CanonicalSurveyMap",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            float minX = D20WorldLayout.WorldMin.x;
            float maxX = D20WorldLayout.WorldMax.x;
            float minZ = D20WorldLayout.WorldMin.y;
            float maxZ = D20WorldLayout.WorldMax.y;

            for (int y = 0; y < size; y++)
            {
                float z = Mathf.Lerp(minZ, maxZ, y / (float)(size - 1));
                for (int x = 0; x < size; x++)
                {
                    float wx = Mathf.Lerp(minX, maxX, x / (float)(size - 1));
                    float height = D20WorldLayout.CanonicalHeight(wx, z);
                    Color colour = CanonicalSurveyColour(wx, z, height);

                    if (height > 0.4f)
                    {
                        float step = (maxX - minX) / (size - 1);
                        float dhx = D20WorldLayout.CanonicalHeight(wx + step, z) - height;
                        float dhz = D20WorldLayout.CanonicalHeight(wx, z + step) - height;
                        float shade = Mathf.Clamp(1f + (dhx + dhz) * 0.22f, 0.66f, 1.25f);
                        colour *= shade;
                    }

                    if (height > 740f)
                        colour = Color.Lerp(colour, new Color(0.88f, 0.87f, 0.83f), 0.55f);

                    pixels[y * size + x] = colour;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private static Color CanonicalSurveyColour(float x, float z, float height)
        {
            if (height < -0.2f)
            {
                float depth = Mathf.Clamp01(-height / 60f);
                return Color.Lerp(new Color(0.16f, 0.42f, 0.48f),
                    new Color(0.05f, 0.17f, 0.24f), depth);
            }

            D20WorldLayout.Region region = D20WorldLayout.RegionAt(x, z);
            string id = region != null ? region.id : "";
            Color land;
            if (height < 2.5f)
                land = new Color(0.78f, 0.72f, 0.55f);
            else if (height > 620f)
                land = new Color(0.58f, 0.57f, 0.53f);
            else if (id == "greenroof")
                land = new Color(0.22f, 0.46f, 0.22f);
            else if (id == "silverfall_dam")
                land = new Color(0.32f, 0.47f, 0.30f);
            else if (id == "cinder_ridge")
                land = new Color(0.47f, 0.42f, 0.33f);
            else if (id == "meridian_annex" || id == "lumen")
                land = new Color(0.52f, 0.55f, 0.38f);
            else if (id == "hollows")
                land = new Color(0.30f, 0.43f, 0.28f);
            else
                land = new Color(0.42f, 0.54f, 0.35f);

            return land;
        }

        private void BuildFog()
        {
            fogTexture = new Texture2D(MaskSize, MaskSize, TextureFormat.RGBA32, false)
            {
                name = "Phase6_FogOfWar",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            fogPixels = new Color32[MaskSize * MaskSize];
            var hidden = new Color32(4, 7, 8, 235);
            for (int i = 0; i < fogPixels.Length; i++) fogPixels[i] = hidden;
            fogTexture.SetPixels32(fogPixels);
            fogTexture.Apply(false, false);
        }

        private void BuildMapTexture()
        {
            if (mapTexture != null) return;
            mapTexture = CanonicalDomain
                ? BuildCanonicalSurveyTexture(512)
                : BuildSurveyTexture(MapTextureSize);
        }

        /// <summary>Generates the survey image from the playable height field.</summary>
        public static Texture2D BuildSurveyTexture(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false)
            {
                name = "Phase6_SurveyMap",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float z = -IslandLayout.HalfSize + (y / (float)(size - 1)) * IslandLayout.Size;
                for (int x = 0; x < size; x++)
                {
                    float worldX = -IslandLayout.HalfSize +
                                   (x / (float)(size - 1)) * IslandLayout.Size;
                    float height = IslandLayout.Height(worldX, z);
                    float slope = IslandLayout.SlopeDegrees(worldX, z);
                    Color color = SurveyColour(height, slope, worldX, z);

                    // Hillshade from the north-west, then a light contour every
                    // four metres. This makes the map read as terrain rather
                    // than a flat minimap.
                    float dhx = IslandLayout.Height(worldX + 1.4f, z) - height;
                    float dhz = IslandLayout.Height(worldX, z + 1.4f) - height;
                    float shade = Mathf.Clamp(1f + (dhx + dhz) * 0.55f, 0.68f, 1.22f);
                    if (height > 0.2f && Mathf.Abs(Mathf.Repeat(height, 4f) - 2f) < 0.10f)
                        shade *= 0.90f;
                    color *= shade;

                    if (IslandLayout.TrailWeight(worldX, z) > 0.55f && height > 0.5f)
                        color = Color.Lerp(color, new Color(0.68f, 0.60f, 0.43f), 0.55f);

                    if (Mathf.Abs(z + 46f) < 2.6f && Mathf.Abs(worldX) < 34f && height < 1.8f)
                        color = new Color(0.15f, 0.38f, 0.42f);

                    pixels[y * size + x] = color;
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private static Color SurveyColour(float height, float slope, float x, float z)
        {
            if (height < -0.2f)
            {
                float depth = Mathf.Clamp01(-height / 5f);
                return Color.Lerp(new Color(0.15f, 0.38f, 0.42f),
                    new Color(0.035f, 0.12f, 0.17f), depth);
            }
            if (height < 0.35f)
                return new Color(0.18f, 0.42f, 0.44f);
            if (height < 1.55f)
                return new Color(0.74f, 0.68f, 0.52f);
            if (slope > 35f)
                return new Color(0.36f, 0.35f, 0.31f);
            float forest = Mathf.Clamp01((x + 20f) / -90f);
            if (height < 9f)
                return Color.Lerp(new Color(0.28f, 0.39f, 0.25f),
                    new Color(0.11f, 0.24f, 0.13f), forest * 0.85f);
            if (height < 18f)
                return new Color(0.31f, 0.36f, 0.26f);
            return new Color(0.43f, 0.43f, 0.39f);
        }

        /// <summary>World to normalised map coordinate (0..1).</summary>
        public static Vector2 WorldToUv(Vector3 world)
        {
            if (CanonicalDomain)
            {
                return new Vector2(
                    Mathf.InverseLerp(D20WorldLayout.WorldMin.x,
                        D20WorldLayout.WorldMax.x, world.x),
                    Mathf.InverseLerp(D20WorldLayout.WorldMin.y,
                        D20WorldLayout.WorldMax.y, world.z));
            }
            return new Vector2(
                Mathf.InverseLerp(-IslandLayout.HalfSize, IslandLayout.HalfSize, world.x),
                Mathf.InverseLerp(-IslandLayout.HalfSize, IslandLayout.HalfSize, world.z));
        }

        public static Vector3 UvToWorld(Vector2 uv)
        {
            if (CanonicalDomain)
            {
                return new Vector3(
                    Mathf.Lerp(D20WorldLayout.WorldMin.x, D20WorldLayout.WorldMax.x,
                        Mathf.Clamp01(uv.x)),
                    0f,
                    Mathf.Lerp(D20WorldLayout.WorldMin.y, D20WorldLayout.WorldMax.y,
                        Mathf.Clamp01(uv.y)));
            }
            return new Vector3(
                Mathf.Lerp(-IslandLayout.HalfSize, IslandLayout.HalfSize, Mathf.Clamp01(uv.x)),
                0f,
                Mathf.Lerp(-IslandLayout.HalfSize, IslandLayout.HalfSize, Mathf.Clamp01(uv.y)));
        }

        /// <summary>Reveals fog and charts region/marker discovery in one call.</summary>
        public void DiscoverAt(Vector3 world, float radiusMetres)
        {
            RevealAt(world, radiusMetres);
            DiscoverAround(world);
            Changed?.Invoke();
        }

        public void RevealAt(Vector3 world, float radiusMetres)
        {
            if (fogPixels == null) return;
            Vector2 uv = WorldToUv(world);
            int cx = Mathf.RoundToInt(uv.x * (MaskSize - 1));
            int cy = Mathf.RoundToInt(uv.y * (MaskSize - 1));
            float domainWidth = CanonicalDomain
                ? D20WorldLayout.WorldMax.x - D20WorldLayout.WorldMin.x
                : IslandLayout.Size;
            float domainHeight = CanonicalDomain
                ? D20WorldLayout.WorldMax.y - D20WorldLayout.WorldMin.y
                : IslandLayout.Size;
            float radiusPixelsX = Mathf.Max(1f, radiusMetres / domainWidth * MaskSize);
            float radiusPixelsY = Mathf.Max(1f, radiusMetres / domainHeight * MaskSize);
            int minX = Mathf.Max(0, Mathf.FloorToInt(cx - radiusPixelsX));
            int maxX = Mathf.Min(MaskSize - 1, Mathf.CeilToInt(cx + radiusPixelsX));
            int minY = Mathf.Max(0, Mathf.FloorToInt(cy - radiusPixelsY));
            int maxY = Mathf.Min(MaskSize - 1, Mathf.CeilToInt(cy + radiusPixelsY));
            float radiusX2 = radiusPixelsX * radiusPixelsX;
            float radiusY2 = radiusPixelsY * radiusPixelsY;
            bool dirty = false;
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    float distance = dx * dx / radiusX2 + dy * dy / radiusY2;
                    if (distance > 1f) continue;
                    int index = y * MaskSize + x;
                    if (fogPixels[index].a <= 8) continue;
                    float edge = 1f - Mathf.Clamp01(distance);
                    byte alpha = (byte)Mathf.Lerp(0f, 28f, 1f - edge);
                    fogPixels[index] = new Color32(4, 7, 8, alpha);
                    dirty = true;
                }
            }
            if (!dirty) return;
            fogTexture.SetPixels32(fogPixels);
            fogTexture.Apply(false, false);
            lastRevealPoint = world;
            Changed?.Invoke();
        }

        private void DiscoverAround(Vector3 point)
        {
            bool dirty = false;
            for (int i = 0; i < regions.Count; i++)
            {
                MapRegion region = regions[i];
                if (region.discovered) continue;
                float dx = point.x - region.centerX;
                float dz = point.z - region.centerZ;
                if (dx * dx + dz * dz > region.radius * region.radius) continue;
                region.discovered = true;
                discoveredRegionCount++;
                GameNotifications.Show("Region charted: " + region.name + ".");
                JournalService journal = FindAnyObjectByType<JournalService>();
                if (journal != null)
                    journal.DiscoverLore("region:" + region.id, region.name,
                        "Region charted on the Tidewatch survey map.");
                dirty = true;
            }

            for (int i = 0; i < markers.Count; i++)
            {
                MapMarker marker = markers[i];
                if (marker.discovered) continue;
                float dx = point.x - marker.x;
                float dz = point.z - marker.z;
                if (dx * dx + dz * dz > 22f * 22f) continue;
                marker.discovered = true;
                discoveredMarkerCount++;
                dirty = true;
            }
            if (dirty) Changed?.Invoke();
        }

        public bool IsDiscovered(Vector3 world)
        {
            if (fogPixels == null) return false;
            Vector2 uv = WorldToUv(world);
            int x = Mathf.Clamp(Mathf.RoundToInt(uv.x * (MaskSize - 1)), 0, MaskSize - 1);
            int y = Mathf.Clamp(Mathf.RoundToInt(uv.y * (MaskSize - 1)), 0, MaskSize - 1);
            return fogPixels[y * MaskSize + x].a < 100;
        }

        public float DistanceToWaypoint
        {
            get
            {
                if (player == null || waypoints.Count == 0) return 0f;
                MapWaypoint waypoint = waypoints[0];
                float dx = waypoint.x - player.position.x;
                float dz = waypoint.z - player.position.z;
                return Mathf.Sqrt(dx * dx + dz * dz);
            }
        }

        public float BearingToWaypoint
        {
            get
            {
                if (player == null || waypoints.Count == 0) return 0f;
                MapWaypoint waypoint = waypoints[0];
                return BearingTo(new Vector3(waypoint.x, 0f, waypoint.z));
            }
        }

        public float BearingTo(Vector3 world)
        {
            if (player == null) return 0f;
            Vector3 delta = world - player.position;
            return Mathf.Repeat(Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg, 360f);
        }

        public float PlayerHeading
        {
            get
            {
                if (motor != null) return Mathf.Repeat(motor.transform.eulerAngles.y, 360f);
                if (player != null) return Mathf.Repeat(player.eulerAngles.y, 360f);
                return 0f;
            }
        }

        public bool SetWaypoint(Vector3 world, string name)
        {
            if (!IsDiscovered(world)) return false;
            if (waypoints.Count >= 6) waypoints.RemoveAt(waypoints.Count - 1);
            waypoints.Insert(0, new MapWaypoint
            {
                id = "wp_" + Mathf.RoundToInt(world.x) + "_" + Mathf.RoundToInt(world.z),
                name = string.IsNullOrEmpty(name) ? "Waypoint" : name,
                x = world.x,
                z = world.z
            });
            GameNotifications.Show("Waypoint set: " + waypoints[0].name + ".");
            Changed?.Invoke();
            return true;
        }

        public bool TrackMarker(string markerId)
        {
            for (int i = 0; i < markers.Count; i++)
            {
                MapMarker marker = markers[i];
                if (marker.id != markerId || !marker.discovered) continue;
                return SetWaypoint(new Vector3(marker.x, 0f, marker.z), marker.name);
            }
            return false;
        }

        public bool TrackCurrentObjective()
        {
            if (missions == null) return false;
            string markerId = missions.CurrentObjectiveMarker;
            if (string.IsNullOrEmpty(markerId)) return false;
            return TrackMarker(markerId);
        }

        public void RemoveWaypoint(int index)
        {
            if (index < 0 || index >= waypoints.Count) return;
            waypoints.RemoveAt(index);
            Changed?.Invoke();
        }

        public void ClearWaypoints()
        {
            if (waypoints.Count == 0) return;
            waypoints.Clear();
            Changed?.Invoke();
        }

        public MapMarker FindMarker(string id)
        {
            for (int i = 0; i < markers.Count; i++)
                if (markers[i].id == id) return markers[i];
            return null;
        }

        public MapSnapshot Capture()
        {
            var snapshot = new MapSnapshot
            {
                maskSize = MaskSize,
                fogPngBase64 = fogTexture != null
                    ? Convert.ToBase64String(fogTexture.EncodeToPNG())
                    : ""
            };
            for (int i = 0; i < regions.Count; i++)
                if (regions[i].discovered) snapshot.discoveredRegions.Add(regions[i].id);
            for (int i = 0; i < markers.Count; i++)
                if (markers[i].discovered) snapshot.discoveredMarkers.Add(markers[i].id);
            for (int i = 0; i < waypoints.Count; i++)
            {
                snapshot.waypoints.Add(new MapWaypoint
                {
                    id = waypoints[i].id,
                    name = waypoints[i].name,
                    x = waypoints[i].x,
                    z = waypoints[i].z
                });
            }
            return snapshot;
        }

        public void Restore(MapSnapshot snapshot)
        {
            if (snapshot == null) return;
            if (!string.IsNullOrEmpty(snapshot.fogPngBase64))
            {
                try
                {
                    byte[] png = Convert.FromBase64String(snapshot.fogPngBase64);
                    var loaded = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (loaded.LoadImage(png))
                    {
                        // reinitialize/Resize would discard the decoded pixels, so a
                        // mismatched payload is resampled by hand into the mask size.
                        if (loaded.width != MaskSize || loaded.height != MaskSize)
                        {
                            var scaled = new Texture2D(MaskSize, MaskSize,
                                TextureFormat.RGBA32, false);
                            var pixels = new Color32[MaskSize * MaskSize];
                            for (int y = 0; y < MaskSize; y++)
                            {
                                float v = (y + 0.5f) / MaskSize;
                                for (int x = 0; x < MaskSize; x++)
                                {
                                    float u = (x + 0.5f) / MaskSize;
                                    pixels[y * MaskSize + x] =
                                        loaded.GetPixelBilinear(u, v);
                                }
                            }
                            scaled.SetPixels32(pixels);
                            scaled.Apply(false, false);
                            UnityEngine.Object.Destroy(loaded);
                            loaded = scaled;
                        }
                        fogPixels = loaded.GetPixels32();
                        if (fogTexture == null) BuildFog();
                        fogTexture.SetPixels32(fogPixels);
                        fogTexture.Apply(false, false);
                    }
                    UnityEngine.Object.Destroy(loaded);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[MAP] Fog restore failed: " + exception.Message);
                }
            }

            for (int i = 0; i < regions.Count; i++)
                regions[i].discovered = snapshot.discoveredRegions != null &&
                                         snapshot.discoveredRegions.Contains(regions[i].id);
            for (int i = 0; i < markers.Count; i++)
                markers[i].discovered = snapshot.discoveredMarkers != null &&
                                        snapshot.discoveredMarkers.Contains(markers[i].id);
            discoveredRegionCount = 0;
            discoveredMarkerCount = 0;
            for (int i = 0; i < regions.Count; i++) if (regions[i].discovered) discoveredRegionCount++;
            for (int i = 0; i < markers.Count; i++) if (markers[i].discovered) discoveredMarkerCount++;
            waypoints.Clear();
            if (snapshot.waypoints != null) waypoints.AddRange(snapshot.waypoints);
            Changed?.Invoke();
        }

        public void Configure(Transform playerTransform, MissionService missionService)
        {
            player = playerTransform;
            motor = playerTransform != null ? playerTransform.GetComponent<ThirdPersonController>() : null;
            missions = missionService;
        }
    }
}
