using LastSignal.World;
using UnityEngine;

namespace LastSignal.UI
{
    /// <summary>One shot in a D21 scripted cinematic.</summary>
    public struct D21Shot
    {
        public float start;
        public float length;
        public Vector3 from;
        public Vector3 to;
        public Vector3 lookFrom;
        public Vector3 lookTo;
        public float fov;
        public string subtitle;
        public string title;

        public D21Shot(float start, float length, Vector3 from, Vector3 to,
            Vector3 lookFrom, Vector3 lookTo, float fov, string subtitle,
            string title = "")
        {
            this.start = start;
            this.length = length;
            this.from = from;
            this.to = to;
            this.lookFrom = lookFrom;
            this.lookTo = lookTo;
            this.fov = fov;
            this.subtitle = subtitle;
            this.title = title;
        }
    }

    /// <summary>A complete cinematic clip: id, duration, shots and skip policy.</summary>
    public sealed class D21CinematicClip
    {
        public string id;
        public string title;
        public float duration;
        public D21Shot[] shots;
        /// <summary>False for system transitions that must not be recorded as
        /// story cinematics in the campaign state.</summary>
        public bool recordAsSeen;

        public D21CinematicClip(string id, string title, float duration, D21Shot[] shots,
            bool recordAsSeen = true)
        {
            this.id = id;
            this.title = title;
            this.duration = duration;
            this.shots = shots ?? new D21Shot[0];
            this.recordAsSeen = recordAsSeen;
        }

        public int ShotCount => shots != null ? shots.Length : 0;
    }

    /// <summary>
    /// D21 cinematic data. These clips are canon-safe environment presentations
    /// derived only from the approved Story Bible locations; they carry no
    /// invented character performance, dialogue or outcome. C02 and C15 are the
    /// two act-level beats whose canon description is purely environmental.
    /// </summary>
    public static class D21CinematicLibrary
    {
        public const string C02Id = "C02";
        public const string C15Id = "C15";

        /// <summary>
        /// Anchors a point to the canonical terrain height plus a clearance, so
        /// cinematic cameras can never be authored below the ground they fly over.
        /// </summary>
        private static Vector3 A(float x, float z, float up)
        {
            return new Vector3(x, D20WorldLayout.Height(x, z) + up, z);
        }

        public static readonly D21CinematicClip C02 = new D21CinematicClip(
            C02Id, "The Island", 45f, new[]
            {
                new D21Shot(0f, 12f,
                    A(-2600f, -1100f, 340f), A(-1500f, -400f, 280f),
                    A(200f, 900f, 60f), A(700f, 1800f, 140f),
                    60f,
                    "Vessa Island. Sixty kilometres from the nearest shipping lane.",
                    "THE ISLAND"),

                new D21Shot(12f, 12f,
                    A(-3400f, 6400f, 230f), A(-2800f, 6900f, 175f),
                    A(-2200f, 7200f, 35f), A(-1800f, 7600f, 30f),
                    55f,
                    "Lowland rainforest and karst, broken by survey roads.",
                    "GREENROOF JUNGLE"),

                new D21Shot(24f, 12f,
                    A(-4700f, 13000f, 320f), A(-4300f, 13600f, 300f),
                    A(0f, 15900f, 5f), A(0f, 15900f, 20f),
                    40f,
                    "Seven hundred and eighty metres. The island's high point.",
                    "MOUNT VESSA"),

                new D21Shot(36f, 9f,
                    A(2300f, 19200f, 130f), A(2550f, 19500f, 110f),
                    A(2900f, 19800f, 45f), A(2900f, 19800f, 65f),
                    46f,
                    "At the north cape, a single mast against the sea.",
                    "CORMORANT TOWER"),
            });

        public static readonly D21CinematicClip C15 = new D21CinematicClip(
            C15Id, "Act I Transition", 30f, new[]
            {
                new D21Shot(0f, 16f,
                    A(-40f, 110f, 45f), A(-20f, 150f, 60f),
                    A(60f, 240f, 12f), A(40f, 320f, 10f),
                52f,
                    "DAWN\nThe ridge above Tideline. Smoke rises from the village.", ""),

                new D21Shot(16f, 14f,
                    A(-10f, 180f, 65f), A(0f, 220f, 85f),
                    A(0f, 900f, 120f), A(0f, 1200f, 180f),
                56f,
                    "The island is awake. Somewhere north, the tower is not."),
            });

        public static D21CinematicClip Get(string id)
        {
            if (id == C02Id) return C02;
            if (id == C15Id) return C15;
            return null;
        }

        public static bool IsKnown(string id)
        {
            return id == C02Id || id == C15Id;
        }
    }
}
