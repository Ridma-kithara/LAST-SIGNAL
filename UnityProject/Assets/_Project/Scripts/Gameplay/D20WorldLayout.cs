using System;
using UnityEngine;

namespace LastSignal.World
{
    /// <summary>
    /// Canonical Vessa Island description for D20.
    ///
    /// Source: Story Bible v1.5 §C and §F. The island is 214 km², roughly
    /// 22 km north-south by 14 km east-west, with a 70.3 km² playable envelope,
    /// 143.7 km² of scenic/HLOD terrain and Mount Vessa at 780 m.
    ///
    /// The Phase 6 Act I slice is preserved unchanged at the origin. D20 treats
    /// that 260 m slice as the Wreck Coast headland and streams the canonical
    /// world around it. World Z increases north. The coastline is a designed
    /// polygon whose area is normalised to exactly 214.0 km² at first use.
    /// </summary>
    public static class D20WorldLayout
    {
        public const string Source = "Story Bible v1.5 §C.1, §C.2, §C.12, §F";

        public const float IslandAreaKm2 = 214f;
        public const float PlayableAreaKm2 = 70.3f;
        public const float ScenicAreaKm2 = 143.7f;

        public const float IslandWidthMetres = 14000f;   // east-west footprint
        public const float IslandLengthMetres = 22000f;  // north-south footprint
        public const float IslandHalfWidth = IslandWidthMetres * 0.5f;

        public const float MountVessaHeight = 780f;
        public static readonly Vector2 MountVessaPosition = new Vector2(0f, 15900f);

        /// <summary>South-west Act I anchor. The Phase 6 slice lives here.</summary>
        public static readonly Vector2 ActIOrigin = Vector2.zero;
        public const float ActISliceSize = 260f;
        public const float ActISliceHalf = ActISliceSize * 0.5f;

        /// <summary>Full island bounds used by the map and streaming systems.</summary>
        public static readonly Vector2 WorldMin = new Vector2(-7000f, -1500f);
        public static readonly Vector2 WorldMax = new Vector2(7000f, 21000f);
        public static readonly Vector2 WorldSize =
            new Vector2(IslandWidthMetres, IslandLengthMetres);

        public static readonly Vector2 IslandCentre = new Vector2(0f, 10000f);

        public enum RegionLayer
        {
            Surface,
            Underground
        }

        public enum LandmarkKind
        {
            Wreck,
            Settlement,
            Structure,
            Natural,
            Cave,
            Industrial,
            Summit
        }

        [Serializable]
        public sealed class Region
        {
            public string id = "";
            public string displayName = "";
            public float areaKm2;
            public Vector2 centre;
            public float radiusX;
            public float radiusZ;
            public RegionLayer layer = RegionLayer.Surface;
            public string owner = "";
            public string missions = "";
            public string biome = "";
            public string canonSource = "";

            public bool Contains(float x, float z)
            {
                float nx = (x - centre.x) / Mathf.Max(1f, radiusX);
                float nz = (z - centre.y) / Mathf.Max(1f, radiusZ);
                return nx * nx + nz * nz <= 1f;
            }

            public float DeclaredAreaKm2 =>
                Mathf.PI * (radiusX / 1000f) * (radiusZ / 1000f);
        }

        [Serializable]
        public sealed class Landmark
        {
            public string id = "";
            public string displayName = "";
            public string regionId = "";
            public LandmarkKind kind = LandmarkKind.Structure;
            public Vector2 position;
            public string canonSource = "";
        }

        /// <summary>
        /// Ten canonical regions from Story Bible §F. Radii are chosen so the
        /// declared ellipse areas sum to exactly 70.3 km². Hollows is a mapped
        /// underground envelope and is excluded from surface region lookup.
        /// </summary>
        public static readonly Region[] Regions =
        {
            new Region
            {
                id = "wreck_coast", displayName = "Wreck Coast", areaKm2 = 6.2f,
                centre = new Vector2(-2400f, 200f), radiusX = 2800f, radiusZ = 704.9f,
                owner = "None", missions = "M1, M2, M3, M4", biome = "black sand / basalt reef",
                canonSource = "Story Bible v1.5 §F.1"
            },
            new Region
            {
                id = "tideline_camp", displayName = "Tideline Camp", areaKm2 = 1.4f,
                centre = new Vector2(-5000f, 3200f), radiusX = 800f, radiusZ = 557.0f,
                owner = "Driftward", missions = "M5, M21, M22", biome = "working coastal village",
                canonSource = "Story Bible v1.5 §F.2"
            },
            new Region
            {
                id = "greenroof", displayName = "Greenroof Jungle", areaKm2 = 28f,
                centre = new Vector2(-2200f, 7200f), radiusX = 3800f, radiusZ = 2345.1f,
                owner = "None", missions = "M7, M8", biome = "lowland rainforest / karst",
                canonSource = "Story Bible v1.5 §F.3"
            },
            new Region
            {
                id = "silverfall_dam", displayName = "Silverfall Dam", areaKm2 = 4.8f,
                centre = new Vector2(-1300f, 11000f), radiusX = 1900f, radiusZ = 804.2f,
                owner = "Warden Corps", missions = "M9, M10", biome = "dam gorge / reservoir",
                canonSource = "Story Bible v1.5 §F.4"
            },
            new Region
            {
                id = "meridian_annex", displayName = "Meridian Annex", areaKm2 = 3.6f,
                centre = new Vector2(3800f, 12400f), radiusX = 1700f, radiusZ = 674.1f,
                owner = "Warden Corps", missions = "M11, M12, M13, M14",
                biome = "east plateau / research annex", canonSource = "Story Bible v1.5 §F.5"
            },
            new Region
            {
                id = "wreck_harbor", displayName = "Wreck Harbor", areaKm2 = 2.9f,
                centre = new Vector2(4200f, 5000f), radiusX = 1700f, radiusZ = 543.0f,
                owner = "Harrow Salvage", missions = "M19, M20", biome = "salvage harbour / cliffs",
                canonSource = "Story Bible v1.5 §F.6"
            },
            new Region
            {
                id = "hollows", displayName = "The Hollows", areaKm2 = 9.1f,
                centre = new Vector2(500f, 9200f), radiusX = 3000f, radiusZ = 965.7f,
                layer = RegionLayer.Underground,
                owner = "Hollow Choir", missions = "M15, M16, M17, M18, M30 Part A",
                biome = "limestone cave network", canonSource = "Story Bible v1.5 §F.7"
            },
            new Region
            {
                id = "cinder_ridge", displayName = "Cinder Ridge", areaKm2 = 11.4f,
                centre = new Vector2(1500f, 14600f), radiusX = 3400f, radiusZ = 1067.1f,
                owner = "Warden Corps (patrolled)", missions = "M24, M25, M29",
                biome = "volcanic spine / exposed ridge", canonSource = "Story Bible v1.5 §F.8"
            },
            new Region
            {
                id = "lumen", displayName = "Lumen Station", areaKm2 = 2.1f,
                centre = new Vector2(2900f, 18200f), radiusX = 1300f, radiusZ = 514.2f,
                owner = "Meridian Remnants / Warden Corps", missions = "M26, M28, M30 Part B",
                biome = "northeast research plateau", canonSource = "Story Bible v1.5 §F.9"
            },
            new Region
            {
                id = "cormorant", displayName = "Cormorant Tower", areaKm2 = 0.8f,
                centre = new Vector2(2900f, 19800f), radiusX = 800f, radiusZ = 318.3f,
                owner = "Warden Corps", missions = "M26, M27, M30 Part C",
                biome = "north cape granite headland", canonSource = "Story Bible v1.5 §F.10"
            }
        };

        /// <summary>
        /// Canon landmarks from §F.1.3–§F.10.3 and §F.11. These coordinates are
        /// the placement contract used by the world visuals and by validation.
        /// </summary>
        public static readonly Landmark[] Landmarks =
        {
            L("wreck", "The wreck", "wreck_coast", LandmarkKind.Wreck, 0f, -84f, "§F.1.3"),
            L("dune_shelter", "The dune shelter", "wreck_coast", LandmarkKind.Structure, -13f, -72f, "§F.1.3"),
            L("tideline_village", "Tideline village", "tideline_camp", LandmarkKind.Settlement, -5000f, 3200f, "§F.2.3"),
            L("ranger_station", "Greenroof ranger station", "greenroof", LandmarkKind.Structure, -2600f, 7400f, "§F.3.3"),
            L("listening_tree", "The listening tree", "greenroof", LandmarkKind.Natural, -1800f, 6900f, "§F.3.3"),
            L("greenroof_sinkhole", "The sinkhole", "greenroof", LandmarkKind.Cave, -3200f, 7800f, "§F.3.3"),
            L("silverfall_dam", "Silverfall dam wall", "silverfall_dam", LandmarkKind.Structure, -1300f, 11000f, "§F.4.3"),
            L("meridian_annex", "Meridian Annex", "meridian_annex", LandmarkKind.Structure, 3800f, 12400f, "§F.5.3"),
            L("hollows_east_mouth", "Hollows east mouth", "hollows", LandmarkKind.Cave, 2000f, 11000f, "§F.7.3"),
            L("wreck_harbor_dock", "Wreck Harbor dry dock", "wreck_harbor", LandmarkKind.Industrial, 4200f, 5000f, "§F.6.3"),
            L("cinder_switchyard", "Cinder Ridge switchyard", "cinder_ridge", LandmarkKind.Industrial, 1500f, 14600f, "§F.8.3"),
            L("cinder_ash_hut", "Ash Trail survey hut", "cinder_ridge", LandmarkKind.Structure, 700f, 13600f, "§F.8.3"),
            L("lumen_station", "Lumen Station", "lumen", LandmarkKind.Structure, 2900f, 18200f, "§F.9.3"),
            L("cormorant_tower", "Cormorant Tower", "cormorant", LandmarkKind.Structure, 2900f, 19800f, "§F.10.3"),
            L("mount_vessa_summit", "Mount Vessa summit", "", LandmarkKind.Summit, 0f, 15900f, "§C.1")
        };

        private static Landmark L(string id, string name, string region, LandmarkKind kind,
            float x, float z, string source)
        {
            return new Landmark
            {
                id = id,
                displayName = name,
                regionId = region,
                kind = kind,
                position = new Vector2(x, z),
                canonSource = source
            };
        }

        // ------------------------------------------------------------- coast

        /// <summary>
        /// Designed coastline before area normalisation. Clockwise from the
        /// north cape. The southern coast is broad to hold Wreck Coast and
        /// Wreck Harbor; the north narrows to the Cormorant headland.
        /// </summary>
        private static readonly Vector2[] CoastDesign =
        {
            new Vector2(3600f, 21000f),
            new Vector2(1200f, 20300f),
            new Vector2(-1200f, 19300f),
            new Vector2(-3200f, 17800f),
            new Vector2(-4600f, 15500f),
            new Vector2(-5600f, 12500f),
            new Vector2(-6400f, 9000f),
            new Vector2(-6500f, 5500f),
            new Vector2(-5800f, 2500f),
            new Vector2(-4500f, 500f),
            new Vector2(-2600f, -800f),
            new Vector2(300f, -1100f),
            new Vector2(3200f, -600f),
            new Vector2(5000f, 900f),
            new Vector2(6200f, 3500f),
            new Vector2(6800f, 6500f),
            new Vector2(6700f, 10000f),
            new Vector2(5600f, 14000f),
            new Vector2(4900f, 17000f),
            new Vector2(4300f, 19400f)
        };

        /// <summary>Area-normalised coastline, exactly 214.0 km².</summary>
        public static readonly Vector2[] Coastline;

        static D20WorldLayout()
        {
            float rawArea = PolygonArea(CoastDesign) / 1e6f;
            float scale = Mathf.Sqrt(IslandAreaKm2 / rawArea);
            Coastline = new Vector2[CoastDesign.Length];
            for (int i = 0; i < CoastDesign.Length; i++)
                Coastline[i] = CoastDesign[i] * scale;
        }

        public static Region FindRegion(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < Regions.Length; i++)
                if (Regions[i].id == id) return Regions[i];
            return null;
        }

        public static Landmark FindLandmark(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < Landmarks.Length; i++)
                if (Landmarks[i].id == id) return Landmarks[i];
            return null;
        }

        public static Region RegionAt(float x, float z, bool includeUnderground = false)
        {
            for (int i = 0; i < Regions.Length; i++)
            {
                Region region = Regions[i];
                if (!includeUnderground && region.layer == RegionLayer.Underground) continue;
                if (region.Contains(x, z)) return region;
            }
            return null;
        }

        public static float DeclaredRegionAreaKm2()
        {
            float total = 0f;
            for (int i = 0; i < Regions.Length; i++) total += Regions[i].DeclaredAreaKm2;
            return total;
        }

        // ------------------------------------------------------------- height

        public static float Smooth(float edge0, float edge1, float value)
        {
            if (Mathf.Approximately(edge0, edge1)) return value < edge0 ? 0f : 1f;
            float t = Mathf.Clamp01((value - edge0) / (edge1 - edge0));
            return t * t * (3f - 2f * t);
        }

        public static float Gaussian(float dx, float dz, float radius)
        {
            return Mathf.Exp(-(dx * dx + dz * dz) / (2f * radius * radius));
        }

        private static float PolygonArea(Vector2[] polygon)
        {
            float area = 0f;
            for (int i = 0; i < polygon.Length; i++)
            {
                Vector2 a = polygon[i];
                Vector2 b = polygon[(i + 1) % polygon.Length];
                area += a.x * b.y - b.x * a.y;
            }
            return Mathf.Abs(area) * 0.5f;
        }

        /// <summary>
        /// Signed distance from the coast in metres: positive inland, negative
        /// offshore. The nearest coastline segment provides the distance.
        /// </summary>
        public static float CoastSignedDistance(float x, float z)
        {
            bool inside = PointInPolygon(x, z);
            float best = float.MaxValue;
            for (int i = 0; i < Coastline.Length; i++)
            {
                Vector2 a = Coastline[i];
                Vector2 b = Coastline[(i + 1) % Coastline.Length];
                float distance = DistanceToSegment(x, z, a, b);
                if (distance < best) best = distance;
            }
            return inside ? best : -best;
        }

        private static float DistanceToSegment(float x, float z, Vector2 a, Vector2 b)
        {
            float abx = b.x - a.x;
            float abz = b.y - a.y;
            float lengthSq = abx * abx + abz * abz;
            float t = lengthSq < 0.0001f
                ? 0f
                : Mathf.Clamp01(((x - a.x) * abx + (z - a.y) * abz) / lengthSq);
            float px = a.x + abx * t;
            float pz = a.y + abz * t;
            float dx = x - px;
            float dz = z - pz;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        public static bool PointInPolygon(float x, float z)
        {
            bool inside = false;
            for (int i = 0, j = Coastline.Length - 1; i < Coastline.Length; j = i++)
            {
                Vector2 a = Coastline[i];
                Vector2 b = Coastline[j];
                if ((a.y > z) != (b.y > z) &&
                    x < (b.x - a.x) * (z - a.y) / (b.y - a.y) + a.x)
                    inside = !inside;
            }
            return inside;
        }

        /// <summary>
        /// Deterministic canonical terrain outside the Phase 6 slice. Sea level
        /// is zero. The summit is forced to exactly 780.0 m at the canonical
        /// Mount Vessa coordinate.
        /// </summary>
        public static float CanonicalHeight(float x, float z)
        {
            float coast = CoastSignedDistance(x, z);
            if (coast < 0f)
            {
                // Offshore shelf: -6 m at the coast down to abyssal -44 m.
                float depth = Mathf.Clamp(coast, -1900f, 0f) / 1900f;
                return -6f + depth * 38f;
            }

            float inland = Smooth(0f, 620f, coast);
            float h = 0.9f + 26f * Mathf.Pow(inland, 1.55f);
            h += (Mathf.PerlinNoise(x * 0.00028f + 3.1f, z * 0.00028f + 9.4f) - 0.5f)
                 * 22f * inland;
            h += (Mathf.PerlinNoise(x * 0.0012f + 1.7f, z * 0.0012f + 4.2f) - 0.5f)
                 * 6.5f * inland;
            h += (Mathf.PerlinNoise(x * 0.0045f + 7.7f, z * 0.0045f + 2.6f) - 0.5f)
                 * 1.8f * inland;

            // Canon regional massing.
            h += Gaussian(x - 2900f, z - 18200f, 2000f) * 95f;  // Lumen plateau
            h += Gaussian(x - 3800f, z - 12400f, 1600f) * 55f;  // Meridian plateau
            h += Gaussian(x - 1500f, z - 14600f, 2600f) * 75f;  // Cinder Ridge
            h += Gaussian(x - 2900f, z - 19800f, 1000f) * 42f;  // Cormorant headland
            h -= Gaussian(x + 2200f, z - 7200f, 3400f) * 18f;   // Greenroof basin
            h -= Gaussian(x + 1300f, z - 11000f, 1000f) * 28f;  // Silverfall gorge

            // Central ridge running NNE from the interior to the north cape.
            float ridgeZ = Smooth(4200f, 7600f, z) *
                           (1f - Smooth(18800f, 20800f, z));
            float ridgeX = Mathf.Exp(-(x * x) / (2f * 2200f * 2200f));
            h += 610f * ridgeZ * ridgeX;

            // Exact canonical summit. The blend keeps a broad mountain rather
            // than a spike, while the centre is pinned to 780.0 m.
            float dx = x - MountVessaPosition.x;
            float dz = z - MountVessaPosition.y;
            float summitDistance = Mathf.Sqrt(dx * dx + dz * dz);
            float summit = Mathf.Exp(-(summitDistance * summitDistance) /
                                     (2f * 1000f * 1000f));
            h = Mathf.Lerp(h, MountVessaHeight, summit);

            // Tidal inlet: the preserved Act I slice sits on a headland at the
            // mouth of a narrow channel, so its 260 m heightfield reads as a
            // coastal pocket rather than an island on dry land.
            float channel = 1f - Smooth(50f, 145f, Mathf.Abs(x));
            float channelAlong = Smooth(-1300f, -1050f, z) * (1f - Smooth(-150f, -80f, z));
            h = Mathf.Lerp(h, -3.4f, channel * channelAlong * 0.96f);

            // Low pads keep the southern coast and the canonical Tideline
            // approach walkable. The Act I slice is preserved separately.
            h = Flatten(h, x, z, -5000f, 3200f, 700f, 3.4f);
            h = Flatten(h, x, z, 0f, 250f, 320f, 1.9f);

            // Beach shelf: flatten the last part of the coastal profile.
            h = Mathf.Lerp(0.72f, h, Smooth(18f, 165f, coast));

            h = Mathf.Min(h, MountVessaHeight - 0.6f);
            if (summitDistance < 0.01f) h = MountVessaHeight;
            return h;
        }

        private static float Flatten(float height, float x, float z, float cx, float cz,
            float radius, float target)
        {
            float dx = x - cx;
            float dz = z - cz;
            float distance = Mathf.Sqrt(dx * dx + dz * dz);
            float weight = 1f - Smooth(radius * 0.55f, radius, distance);
            return Mathf.Lerp(height, target, weight * 0.9f);
        }

        /// <summary>
        /// World height used by streaming. Inside the preserved Phase 6 slice
        /// the original height field is returned byte-for-byte. Outside, the
        /// slice's shelf rises through a short apron to the canonical island so
        /// the Act I headland joins the mainland at the causeway.
        /// </summary>
        public static float Height(float x, float z)
        {
            // The authored slice is a 260 m square, so preserve the full
            // square rather than a 130 m radius: the corners are just as much
            // part of the Phase 6 terrain as the centre.
            float edge = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z));
            if (edge <= ActISliceHalf) return IslandLayout.Height(x, z);

            float seam = IslandLayout.Height(x, z);
            float apron = Mathf.Lerp(seam, 1.2f, Smooth(ActISliceHalf, 200f, edge));
            float canonical = CanonicalHeight(x, z);
            return Mathf.Lerp(apron, canonical, Smooth(200f, 520f, edge));
        }

        public static float SlopeDegrees(float x, float z)
        {
            const float d = 4f;
            float dx = (Height(x + d, z) - Height(x - d, z)) / (2f * d);
            float dz = (Height(x, z + d) - Height(x, z - d)) / (2f * d);
            return Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz)) * Mathf.Rad2Deg;
        }

        public static bool IsUnderwater(float x, float z) => Height(x, z) < -0.05f;

        public static bool IsInsideIsland(float x, float z) => PointInPolygon(x, z);

        public static float DistanceToCoast(float x, float z) => CoastSignedDistance(x, z);

        // --------------------------------------------------------------- area

        /// <summary>Numerically measured land area of the island silhouette.</summary>
        public static float MeasureIslandAreaKm2(int samples = 360)
        {
            int xSamples = Mathf.Max(32, samples);
            int zSamples = Mathf.Max(32, Mathf.RoundToInt(samples * 1.571f));
            float cellKm2 = ((WorldMax.x - WorldMin.x) / 1000f / xSamples) *
                            ((WorldMax.y - WorldMin.y) / 1000f / zSamples);
            int inside = 0;
            for (int ix = 0; ix < xSamples; ix++)
            {
                float x = Mathf.Lerp(WorldMin.x, WorldMax.x, (ix + 0.5f) / xSamples);
                for (int iz = 0; iz < zSamples; iz++)
                {
                    float z = Mathf.Lerp(WorldMin.y, WorldMax.y, (iz + 0.5f) / zSamples);
                    if (PointInPolygon(x, z)) inside++;
                }
            }
            return inside * cellKm2;
        }

        /// <summary>Numerically measured area of one declared region ellipse.</summary>
        public static float MeasureRegionAreaKm2(string id, int samples = 96)
        {
            Region region = FindRegion(id);
            if (region == null) return 0f;
            int inside = 0;
            for (int ix = 0; ix < samples; ix++)
            {
                float x = region.centre.x + Mathf.Lerp(-region.radiusX, region.radiusX,
                    (ix + 0.5f) / samples);
                for (int iz = 0; iz < samples; iz++)
                {
                    float z = region.centre.y + Mathf.Lerp(-region.radiusZ, region.radiusZ,
                        (iz + 0.5f) / samples);
                    if (region.Contains(x, z)) inside++;
                }
            }
            float cellKm2 = (2f * region.radiusX / 1000f / samples) *
                            (2f * region.radiusZ / 1000f / samples);
            return inside * cellKm2;
        }

        public static float MeasurePlayableAreaKm2(int samples = 64)
        {
            float total = 0f;
            for (int i = 0; i < Regions.Length; i++)
                total += MeasureRegionAreaKm2(Regions[i].id, samples);
            return total;
        }

        /// <summary>Area of each region that actually falls on dry land.</summary>
        public static float MeasureRegionLandAreaKm2(string id, int samples = 64)
        {
            Region region = FindRegion(id);
            if (region == null) return 0f;
            int inside = 0;
            for (int ix = 0; ix < samples; ix++)
            {
                float x = region.centre.x + Mathf.Lerp(-region.radiusX, region.radiusX,
                    (ix + 0.5f) / samples);
                for (int iz = 0; iz < samples; iz++)
                {
                    float z = region.centre.y + Mathf.Lerp(-region.radiusZ, region.radiusZ,
                        (iz + 0.5f) / samples);
                    if (region.Contains(x, z) && PointInPolygon(x, z) &&
                        CanonicalHeight(x, z) > 0.2f) inside++;
                }
            }
            float cellKm2 = (2f * region.radiusX / 1000f / samples) *
                            (2f * region.radiusZ / 1000f / samples);
            return inside * cellKm2;
        }

        // ---------------------------------------------------------------- map

        public static Vector2 WorldToMap01(float x, float z)
        {
            return new Vector2(
                Mathf.InverseLerp(WorldMin.x, WorldMax.x, x),
                Mathf.InverseLerp(WorldMin.y, WorldMax.y, z));
        }

        public static Vector2 Map01ToWorld(float u, float v)
        {
            return new Vector2(
                Mathf.Lerp(WorldMin.x, WorldMax.x, Mathf.Clamp01(u)),
                Mathf.Lerp(WorldMin.y, WorldMax.y, Mathf.Clamp01(v)));
        }

        public static string RegionNameAt(float x, float z)
        {
            Region region = RegionAt(x, z, true);
            return region != null ? region.displayName : "Open water";
        }

        // -------------------------------------------------------------- routes

        /// <summary>Straight-line distances between canonical anchors.</summary>
        public static float RouteDistanceMetres(string fromLandmark, string toLandmark)
        {
            Landmark a = FindLandmark(fromLandmark);
            Landmark b = FindLandmark(toLandmark);
            if (a == null || b == null) return -1f;
            return Vector2.Distance(a.position, b.position);
        }
    }
}
