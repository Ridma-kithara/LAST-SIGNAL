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
    /// D21/D25 cinematic data. These clips are canon-safe environment
    /// presentations derived only from the approved Story Bible locations; they
    /// carry no invented character performance, dialogue or outcome.
    ///
    /// D21 shipped C02 and C15. D25 adds the remaining canon beats named in the
    /// D24 gap list — C01-A, C03–C10 and C16–C18 — as scripted camera
    /// presentations. Character performance inside those beats (faces, lips,
    /// body acting) is still a documented gap: the clips stage the canonical
    /// place and time, not a performance that has not been produced.
    /// </summary>
    public static class D21CinematicLibrary
    {
        public const string C01AId = "C01A";
        public const string C02Id = "C02";
        public const string C03Id = "C03";
        public const string C04Id = "C04";
        public const string C05Id = "C05";
        public const string C06Id = "C06";
        public const string C07Id = "C07";
        public const string C08Id = "C08";
        public const string C09Id = "C09";
        public const string C10Id = "C10";
        public const string C15Id = "C15";
        public const string C16Id = "C16";
        public const string C17Id = "C17";
        public const string C18Id = "C18";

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

        // ---------------------------------------------------------------- D25

        public static readonly D21CinematicClip C01A = new D21CinematicClip(
            C01AId, "The Fall", 45f, new[]
            {
                new D21Shot(0f, 15f,
                    A(-60f, -160f, 6f), A(-40f, -110f, 4f),
                    A(20f, -40f, 2f), A(60f, 10f, 3f),
                    48f,
                    "The cockpit. Sea where the horizon should be.",
                    "THE FALL"),
                new D21Shot(15f, 15f,
                    A(-120f, -180f, 18f), A(-60f, -140f, 9f),
                    A(0f, -60f, 2f), A(30f, 0f, 2f),
                    52f,
                    "One wing, then the water. The Bright Mercy is down."),
                new D21Shot(30f, 15f,
                    A(-20f, -78f, 3f), A(0f, -70f, 2f),
                    A(0f, -140f, 2f), A(0f, -240f, 4f),
                    58f,
                    "Wreck Coast. The first breath of the island."),
            });

        public static readonly D21CinematicClip C03 = new D21CinematicClip(
            C03Id, "Tideline", 50f, new[]
            {
                new D21Shot(0f, 18f,
                    A(-30f, 60f, 24f), A(-10f, 120f, 16f),
                    A(20f, 180f, 6f), A(30f, 220f, 5f),
                    50f,
                    "Tideline. Nets, smoke, and a village that watches the water.",
                    "TIDELINE"),
                new D21Shot(18f, 16f,
                    A(40f, 200f, 10f), A(20f, 260f, 12f),
                    A(-10f, 320f, 4f), A(-20f, 360f, 3f),
                    54f,
                    "Every roof is pitched against the wind."),
                new D21Shot(34f, 16f,
                    A(0f, 300f, 40f), A(0f, 420f, 60f),
                    A(0f, 900f, 90f), A(0f, 1200f, 140f),
                    56f,
                    "South, the coast the Mercy came in on."),
            });

        public static readonly D21CinematicClip C04 = new D21CinematicClip(
            C04Id, "The Pulse", 40f, new[]
            {
                new D21Shot(0f, 20f,
                    A(900f, 2600f, 90f), A(1100f, 2800f, 80f),
                    A(1500f, 3200f, 40f), A(1500f, 3200f, 60f),
                    46f,
                    "The Hard Pulse. The array does not ask permission.",
                    "THE PULSE"),
                new D21Shot(20f, 20f,
                    A(1200f, 2900f, 120f), A(1300f, 3050f, 100f),
                    A(1700f, 3400f, 30f), A(1700f, 3400f, 45f),
                    42f,
                    "Then silence, and the count before the next one."),
            });

        public static readonly D21CinematicClip C05 = new D21CinematicClip(
            C05Id, "The Choir", 55f, new[]
            {
                new D21Shot(0f, 18f,
                    A(-900f, 9200f, 28f), A(-850f, 9400f, 22f),
                    A(-700f, 9800f, 8f), A(-650f, 9900f, 9f),
                    50f,
                    "The Hollows. Stone that carries a voice further than it should.",
                    "THE CHOIR"),
                new D21Shot(18f, 19f,
                    A(-700f, 9900f, 10f), A(-650f, 10050f, 8f),
                    A(-600f, 10200f, 5f), A(-580f, 10300f, 6f),
                    56f,
                    "Lantern light, low and steady."),
                new D21Shot(37f, 18f,
                    A(-600f, 10300f, 26f), A(-560f, 10500f, 40f),
                    A(-500f, 10800f, 10f), A(-480f, 10900f, 12f),
                    52f,
                    "The Choir is already singing when you arrive."),
            });

        public static readonly D21CinematicClip C06 = new D21CinematicClip(
            C06Id, "The Reunion", 100f, new[]
            {
                new D21Shot(0f, 26f,
                    A(0f, -60f, 10f), A(0f, -30f, 7f),
                    A(0f, 40f, 4f), A(0f, 80f, 3f),
                    48f,
                    "Tideline Camp. The fire is the only warm thing on the coast.",
                    "THE REUNION"),
                new D21Shot(26f, 26f,
                    A(0f, 80f, 8f), A(10f, 120f, 10f),
                    A(20f, 180f, 2f), A(20f, 200f, 3f),
                    52f,
                    "Noor's lantern on the table, where she left it."),
                new D21Shot(52f, 24f,
                    A(20f, 200f, 14f), A(20f, 240f, 18f),
                    A(30f, 320f, 2f), A(30f, 360f, 2f),
                    54f,
                    "The road north is open. Nobody has walked it yet."),
                new D21Shot(76f, 24f,
                    A(0f, 260f, 30f), A(0f, 340f, 44f),
                    A(0f, 900f, 60f), A(0f, 1200f, 100f),
                    56f,
                    "Dusk. The island settles, and waits."),
            });

        public static readonly D21CinematicClip C07 = new D21CinematicClip(
            C07Id, "The Ledger", 80f, new[]
            {
                new D21Shot(0f, 20f,
                    A(0f, 4980f, 22f), A(0f, 5000f, 18f),
                    A(0f, 5060f, 8f), A(0f, 5100f, 8f),
                    46f,
                    "Lumen. The records vault is colder than the storm outside.",
                    "THE LEDGER"),
                new D21Shot(20f, 22f,
                    A(0f, 5100f, 8f), A(2f, 5120f, 7f),
                    A(6f, 5180f, 4f), A(6f, 5200f, 4f),
                    54f,
                    "Three partitions. Every wreck, every name, every forecast."),
                new D21Shot(42f, 19f,
                    A(6f, 5200f, 10f), A(4f, 5240f, 12f),
                    A(0f, 5300f, 6f), A(0f, 5320f, 6f),
                    52f,
                    "The accounting is complete. Someone has been keeping it."),
                new D21Shot(61f, 19f,
                    A(0f, 5300f, 26f), A(0f, 5360f, 38f),
                    A(0f, 5600f, 40f), A(0f, 5800f, 60f),
                    54f,
                    "Through the window, the afternoon is already turning gold."),
            });

        public static readonly D21CinematicClip C08 = new D21CinematicClip(
            C08Id, "The Window", 35f, new[]
            {
                new D21Shot(0f, 17f,
                    A(600f, 4700f, 60f), A(700f, 4780f, 52f),
                    A(1200f, 5000f, 30f), A(1200f, 5000f, 36f),
                    44f,
                    "The quiet window. Twelve minutes without the Pulse.",
                    "THE WINDOW"),
                new D21Shot(17f, 18f,
                    A(900f, 4900f, 80f), A(950f, 4960f, 70f),
                    A(1500f, 5200f, 40f), A(1500f, 5200f, 46f),
                    40f,
                    "The masts hold. The band is clear. It will not stay clear."),
            });

        public static readonly D21CinematicClip C09 = new D21CinematicClip(
            C09Id, "The Long Night", 50f, new[]
            {
                new D21Shot(0f, 18f,
                    A(0f, 6000f, 70f), A(0f, 6200f, 60f),
                    A(0f, 6600f, 30f), A(0f, 6800f, 34f),
                    46f,
                    "Dusk on Cinder Ridge. The storm arrives with the dark.",
                    "THE LONG NIGHT"),
                new D21Shot(18f, 16f,
                    A(0f, 6800f, 30f), A(0f, 7000f, 26f),
                    A(0f, 7400f, 12f), A(0f, 7600f, 12f),
                    52f,
                    "Cormorant Tower stands in the rain."),
                new D21Shot(34f, 16f,
                    A(0f, 7600f, 40f), A(0f, 7800f, 60f),
                    A(0f, 8200f, 80f), A(0f, 8400f, 120f),
                    56f,
                    "Seven hundred and eighty metres of weather, and one light on."),
            });

        public static readonly D21CinematicClip C10 = new D21CinematicClip(
            C10Id, "The Burst", 70f, new[]
            {
                new D21Shot(0f, 24f,
                    A(0f, 7900f, 24f), A(0f, 7920f, 20f),
                    A(0f, 7980f, 8f), A(0f, 8000f, 9f),
                    48f,
                    "Inside the emitter gallery. The bank is charged.",
                    "THE BURST"),
                new D21Shot(24f, 23f,
                    A(0f, 8000f, 9f), A(2f, 8020f, 8f),
                    A(6f, 8060f, 10f), A(6f, 8080f, 12f),
                    54f,
                    "The frame takes the load. The console holds."),
                new D21Shot(47f, 23f,
                    A(0f, 8040f, 30f), A(0f, 8080f, 44f),
                    A(0f, 8400f, 70f), A(0f, 8800f, 110f),
                    56f,
                    "Then the sky answers."),
            });

        public static readonly D21CinematicClip C16 = new D21CinematicClip(
            C16Id, "Act II Transition", 30f, new[]
            {
                new D21Shot(0f, 15f,
                    A(-1600f, 4200f, 90f), A(-1400f, 4600f, 80f),
                    A(-900f, 5200f, 40f), A(-800f, 5400f, 50f),
                54f,
                    "Greenroof gives way to the dam road.", ""),
                new D21Shot(15f, 15f,
                    A(-800f, 5400f, 70f), A(-600f, 5800f, 90f),
                    A(0f, 6400f, 80f), A(0f, 6800f, 120f),
                56f,
                    "Act II. The island's machinery comes into view."),
            });

        public static readonly D21CinematicClip C17 = new D21CinematicClip(
            C17Id, "Act III Transition", 30f, new[]
            {
                new D21Shot(0f, 15f,
                    A(-400f, 8600f, 40f), A(-300f, 8800f, 36f),
                    A(-100f, 9200f, 18f), A(-60f, 9400f, 18f),
                50f,
                    "The quarry road, wet from the ridge rain.", ""),
                new D21Shot(15f, 15f,
                    A(-60f, 9400f, 28f), A(0f, 9600f, 40f),
                    A(0f, 10000f, 20f), A(0f, 10200f, 24f),
                54f,
                    "Act III. The Hollows are close enough to hear."),
            });

        public static readonly D21CinematicClip C18 = new D21CinematicClip(
            C18Id, "Act IV Transition", 30f, new[]
            {
                new D21Shot(0f, 15f,
                    A(200f, 4900f, 30f), A(200f, 5000f, 26f),
                    A(200f, 5200f, 10f), A(200f, 5240f, 10f),
                50f,
                    "Lumen, after the Ledger. The afternoon goes gold.", ""),
                new D21Shot(15f, 15f,
                    A(200f, 5240f, 36f), A(200f, 5300f, 50f),
                    A(0f, 5600f, 60f), A(0f, 6000f, 90f),
                54f,
                    "Act IV. The storm is already on the horizon."),
            });

        /// <summary>Every canon beat the library can present.</summary>
        public static readonly D21CinematicClip[] All =
        {
            C01A, C02, C03, C04, C05, C06, C07, C08, C09, C10,
            C15, C16, C17, C18
        };

        public static readonly string[] RequiredIds =
        {
            C01AId, C02Id, C03Id, C04Id, C05Id, C06Id, C07Id, C08Id, C09Id,
            C10Id, "C11", "C12", "C13", "C14", C15Id, C16Id, C17Id, C18Id
        };

        public static D21CinematicClip Get(string id)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].id == id) return All[i];
            return null;
        }

        public static bool IsKnown(string id)
        {
            return Get(id) != null;
        }

        /// <summary>Number of library clips (C11-C14 are owned by the ending service).</summary>
        public static int ClipCount => All.Length;
    }
}
