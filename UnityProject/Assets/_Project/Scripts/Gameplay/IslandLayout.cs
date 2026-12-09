using UnityEngine;

namespace LastSignal.World
{
    /// <summary>
    /// Deterministic description of the Phase 4 island slice. The same height
    /// field is used to author the TerrainData, to place props, to paint the
    /// splatmap and to validate walkability, so the scene and the tests cannot
    /// disagree about where the ground is.
    ///
    /// Layout (world metres, sea level = 0):
    ///   south beach / spawn  z = -82
    ///   camp clearing        z = -58
    ///   stream + bridge      z = -46, deck height 3.20
    ///   relay plateau        x = 22, z = -14, height 9.0
    ///   forest               west of x = -30
    ///   rocky rise           east of x = 60
    /// </summary>
    public static class IslandLayout
    {
        public const float Size = 260f;
        public const float HalfSize = 130f;
        public const float MaxHeight = 48f;
        public const float SeaLevel = 0f;

        /// <summary>
        /// World Y of the terrain object. Unity heightmaps clamp to 0..1, so the
        /// terrain volume starts below sea level and the seabed can be authored
        /// at IslandLayout.Height = -3 without flattening onto the water plane.
        /// </summary>
        public const float TerrainBase = -6f;

        /// <summary>Vertical size of the terrain volume in metres.</summary>
        public const float TerrainHeight = MaxHeight - TerrainBase;
        public const int HeightmapResolution = 1025;

        public static readonly Vector3 Spawn = new Vector3(0f, 1.15f, -82f);
        public static readonly Vector3 Camp = new Vector3(0f, 2.05f, -58f);
        public static readonly Vector3 BridgeCentre = new Vector3(0f, 3.20f, -46f);
        public static readonly Vector3 RelayPlateau = new Vector3(22f, 9f, -14f);
        public static readonly Vector3 EastRise = new Vector3(72f, 0f, 26f);
        public static readonly Vector3 Forest = new Vector3(-78f, 0f, 6f);
        public static readonly Vector3 Lagoon = new Vector3(0f, 0f, -118f);

        /// <summary>Walkable route used for painting, clearing and validation.</summary>
        public static readonly Vector2[] Trail =
        {
            new Vector2(0f, -88f),
            new Vector2(0f, -58f),
            new Vector2(0f, -50.4f),
            new Vector2(0f, -41.6f),
            new Vector2(7f, -34f),
            new Vector2(14f, -24f),
            new Vector2(22f, -14f),
        };

        public static readonly Vector2[] Pads =
        {
            new Vector2(0f, -82f),
            new Vector2(0f, -58f),
            // South bridge approach: a four-metre ramp from the camp height
            // (2.05 m) up to the deck/bank height (3.20 m). Without it the
            // 1.6 m bridge pad created a 1.2 m step that the player could not
            // climb from the camp side.
            new Vector2(0f, -54f),
            new Vector2(0f, -50.4f),
            new Vector2(0f, -41.6f),
            new Vector2(22f, -14f),
        };

        public static readonly float[] PadRadii = { 13f, 9f, 4f, 1.6f, 1.6f, 16f };
        public static readonly float[] PadHeights = { 1.15f, 2.05f, 3.20f, 3.20f, 3.20f, 9f };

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

        private static float Pad(float height, float x, float z, float cx, float cz,
            float radius, float target)
        {
            float distance = Mathf.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            float weight = 1f - Smooth(radius * 0.45f, radius, distance);
            return Mathf.Lerp(height, target, weight);
        }

        /// <summary>Terrain height in metres at a world position.</summary>
        public static float Height(float x, float z)
        {
            float inland = Smooth(-104f, -48f, z);

            float h = 0.55f + 3.15f * inland;
            h += 1.1f * Mathf.Sin(x * 0.045f + 1.3f) * Mathf.Cos(z * 0.038f) * inland;
            h += 0.35f * Mathf.Sin(x * 0.23f + 0.4f) * Mathf.Cos(z * 0.19f + 1.7f);
            h += 0.16f * Mathf.Sin(x * 0.51f) * Mathf.Sin(z * 0.47f + 2.1f);

            // Broad erosion detail: two low-frequency octaves and a fine
            // break-up. The trail corridor and pads stay smooth so the authored
            // route remains walkable.
            float trailMask = 1f - TrailWeight(x, z);
            float detailMask = trailMask * Mathf.Clamp01((h - 0.8f) / 2.0f);
            float broad = Mathf.PerlinNoise(x * 0.021f + 13.7f, z * 0.021f + 4.9f) - 0.5f;
            float mid = Mathf.PerlinNoise(x * 0.068f + 31.1f, z * 0.068f + 17.3f) - 0.5f;
            float fine = Mathf.PerlinNoise(x * 0.19f + 55.5f, z * 0.19f + 8.2f) - 0.5f;
            h += (broad * 2.1f + mid * 0.55f + fine * 0.13f) * detailMask;

            // Rocky east rise and forested west rise.
            h += 11f * Gaussian(x - EastRise.x, z - EastRise.z, 40f);
            h += 7.5f * Gaussian(x - Forest.x, z - Forest.z, 38f);

            // Southern lagoon, pushed offshore so the spawn beach keeps a
            // walkable dry shelf instead of being cut away by the bay.
            h -= 3.4f * Gaussian(x - Lagoon.x, z - Lagoon.z, 22f);
            h -= 1.5f * Gaussian(x - 42f, z + 106f, 22f);
            h += 0.55f * Mathf.Sin(x * 0.075f + 0.8f) * (1f - inland);

            // Stream cutting east-west, bridged at x = 0. Wide banks keep the
            // trench walkable-looking rather than a vertical canal.
            float stream = 1f - Smooth(4.0f, 9.0f, Mathf.Abs(z + 46f));
            h -= 2.8f * stream;

            // Northern backdrop shoulder.
            h += 4.5f * Smooth(55f, 115f, z) * Gaussian(x - 8f, z - 104f, 64f);

            for (int i = 0; i < Pads.Length; i++)
                h = Pad(h, x, z, Pads[i].x, Pads[i].y, PadRadii[i], PadHeights[i]);

            // Coast on every side: a genuine beach shelf instead of a 1:3
            // cliff. The radial profile is:
            //   r <= 86          inland height, untouched
            //   86 .. 102        dry beach, linear ramp down to sea level
            //   102 .. 124       shallow shelf, 0 to -6 m
            //   beyond 124       deep seabed / outside the heightfield
            // Two noise octaves bend the waterline into bays and points so the
            // island does not read as a perfect disc.
            float coastNoise = Mathf.PerlinNoise(x * 0.017f + 7.3f, z * 0.017f + 2.1f);
            float coastFine = Mathf.PerlinNoise(x * 0.061f + 3.7f, z * 0.061f + 9.1f);
            float radius = Mathf.Sqrt(x * x + z * z) +
                           (coastNoise - 0.5f) * 17f +
                           (coastFine - 0.5f) * 6f;

            const float BeachStart = 86f;
            const float Waterline = 102f;
            const float ShelfEnd = 124f;
            if (radius <= BeachStart) return h;

            if (radius <= Waterline)
            {
                // A fixed 1.35 m ramp keeps the beach dry across the southern
                // bay instead of letting the lagoon carve the sand underwater.
                // The extra 15 cm preserves a dry shelf at z = -94 after the
                // coast-noise offset; the ramp blends into the inland height
                // over 12 m so the higher northern shore reads as a bank.
                float t = Mathf.Clamp01(
                    (radius - BeachStart) / (Waterline - BeachStart));
                float ramp = 1.35f * (1f - t);
                float blend = Smooth(BeachStart - 12f, BeachStart, radius);
                return Mathf.Lerp(h, ramp, blend);
            }

            float shelf = Smooth(Waterline, ShelfEnd, radius);
            return Mathf.Lerp(0f, -6.0f, shelf);
        }

        /// <summary>Approximate slope in degrees from a central difference.</summary>
        public static float SlopeDegrees(float x, float z)
        {
            const float d = 0.6f;
            float dx = (Height(x + d, z) - Height(x - d, z)) / (2f * d);
            float dz = (Height(x, z + d) - Height(x, z - d)) / (2f * d);
            return Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz)) * Mathf.Rad2Deg;
        }

        public static bool IsUnderwater(float x, float z)
        {
            return Height(x, z) < SeaLevel - 0.05f;
        }

        /// <summary>0 outside the trail, 1 on its centre line.</summary>
        public static float TrailWeight(float x, float z)
        {
            float best = float.MaxValue;
            for (int i = 0; i < Trail.Length - 1; i++)
            {
                Vector2 a = Trail[i];
                Vector2 b = Trail[i + 1];
                Vector2 p = new Vector2(x, z);
                Vector2 ab = b - a;
                float lengthSq = ab.sqrMagnitude;
                float t = lengthSq < 0.0001f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / lengthSq);
                Vector2 closest = a + ab * t;
                best = Mathf.Min(best, Vector2.Distance(p, closest));
            }
            return 1f - Smooth(1.1f, 2.6f, best);
        }

        /// <summary>True when a prop should not be planted here.</summary>
        public static bool IsClearing(float x, float z)
        {
            if (TrailWeight(x, z) > 0.12f) return true;
            for (int i = 0; i < Pads.Length; i++)
            {
                float radius = PadRadii[i] * 0.92f;
                float dx = x - Pads[i].x;
                float dz = z - Pads[i].y;
                if (dx * dx + dz * dz < radius * radius) return true;
            }
            // Keep the bridge corridor and its approaches clear.
            if (Mathf.Abs(x) < 4f && z > -54f && z < -38f) return true;
            return false;
        }

        /// <summary>World position for a heightmap texel index.</summary>
        public static Vector3 TexelToWorld(int ix, int iz, int resolution)
        {
            float u = ix / (float)(resolution - 1);
            float v = iz / (float)(resolution - 1);
            return new Vector3(-HalfSize + u * Size, 0f, -HalfSize + v * Size);
        }

        /// <summary>Normalised heightmap value for a world height.</summary>
        public static float NormalisedHeight(float height)
        {
            return Mathf.Clamp01((height - TerrainBase) / TerrainHeight);
        }
    }
}
