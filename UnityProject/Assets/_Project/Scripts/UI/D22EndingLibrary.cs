using LastSignal.World;
using UnityEngine;

namespace LastSignal.UI
{
    /// <summary>
    /// D22 ending cinematic data. The four endings follow Production Bible
    /// §K.11 exactly: the same five-beat structure (tuning room, acknowledgement,
    /// island from above, one character's outcome, title card), with only the
    /// canon-specified content changed per ending. No fifth ending and no
    /// invented fate are present.
    ///
    /// The beats are staged on the real canonical island. Character outcome
    /// beats are framed on the canonical location and carried by subtitles
    /// because the cast models and approved performances do not exist; the
    /// D22 reports record that limitation rather than claiming final footage.
    /// </summary>
    public static class D22EndingLibrary
    {
        public const string C11Id = "C11";
        public const string C12Id = "C12";
        public const string C13Id = "C13";
        public const string C14Id = "C14";

        private static Vector3 A(float x, float z, float up)
        {
            return new Vector3(x, D20WorldLayout.Height(x, z) + up, z);
        }

        /// <summary>Absolute world position for true aerial framing.</summary>
        private static Vector3 V(float x, float y, float z)
        {
            return new Vector3(x, y, z);
        }

        /// <summary>
        /// Canonical ending builder. The shared five-beat structure is
        /// 20/30/30/30/10 (2:00). The two 2:20 endings extend the
        /// acknowledgement and outcome beats by ten seconds each, keeping the
        /// same five beats and the same title-card final frame.
        /// </summary>
        private static D21CinematicClip Build(string id, string title, float duration,
            string beat1, string beat2, string beat3, string beat4,
            Vector3 islandFrom, Vector3 islandTo, Vector3 islandLookFrom,
            Vector3 islandLookTo,
            Vector3 outcomeFrom, Vector3 outcomeTo,
            Vector3 outcomeLookFrom, Vector3 outcomeLookTo)
        {
            float beat2Length = duration > 125f ? 40f : 30f;
            float beat4Length = duration > 125f ? 40f : 30f;
            float beat3Start = 20f + beat2Length;
            float beat4Start = beat3Start + 30f;
            float beat5Start = beat4Start + beat4Length;

            return new D21CinematicClip(id, title, duration, new[]
            {
                new D21Shot(0f, 20f,
                    A(22.5f, -8.0f, 2.2f), A(22.2f, -10.5f, 1.9f),
                    A(22.0f, -14.2f, 1.4f), A(22.0f, -14.2f, 1.4f),
                    50f, beat1, ""),

                new D21Shot(20f, beat2Length,
                    A(22.6f, -10.9f, 1.7f), A(22.2f, -11.7f, 1.55f),
                    A(21.8f, -12.15f, 1.1f), A(21.8f, -12.15f, 1.1f),
                    34f, beat2, ""),

                new D21Shot(beat3Start, 30f,
                    islandFrom, islandTo, islandLookFrom, islandLookTo,
                    52f, beat3, ""),

                new D21Shot(beat4Start, beat4Length,
                    outcomeFrom, outcomeTo, outcomeLookFrom, outcomeLookTo,
                    50f, beat4, ""),

                new D21Shot(beat5Start, 10f,
                    A(-2600f, -1100f, 360f), A(-2500f, -1000f, 380f),
                    A(0f, 4000f, 300f), A(0f, 4000f, 300f),
                    50f, "", title),
            });
        }

        public static readonly D21CinematicClip C11 = Build(
            C11Id, "CLEAR SKY", 120f,
            "The tuning room, after. Rowan is alone on the floor.",
            "The PSN returns a receipt code.",
            "The island, unchanged.",
            "In Tideline, a resident looks at the sky.",
            A(-2600f, -1100f, 340f), A(-1500f, -400f, 280f),
            A(200f, 900f, 60f), A(700f, 1800f, 140f),
            A(-4980f, 3120f, 3.2f), A(-4960f, 3160f, 3.0f),
            A(-4900f, 3260f, 180f), A(-4890f, 3270f, 185f));
        public static readonly D21CinematicClip C12 = Build(
            C12Id, "BLACK BOX", 120f,
            "Rowan at the console. The evidence is sealed.",
            "The PSN acknowledgement, slower.",
            "The island, with the Throat visible.",
            "Ostrander in custody, or absent.",
            A(2600f, -1100f, 300f), A(2000f, -700f, 260f),
            A(400f, 300f, 40f), A(300f, 600f, 60f),
            A(30f, -9f, 3.2f), A(28f, -10f, 3.0f),
            A(22f, -14f, 1.2f), A(22f, -14f, 1.2f));

        public static readonly D21CinematicClip C13 = Build(
            C13Id, "OPEN CHANNEL", 140f,
            "The Counterweight is engaged. The Throat is closing.",
            "The PSN receives the handover.",
            "The island, sealed.",
            "Noor transmits the archive.",
            A(-4500f, -900f, 300f), A(-3900f, -500f, 270f),
            A(-500f, 2200f, 70f), A(-300f, 2600f, 90f),
            A(15f, -6f, 4.5f), A(16f, -8f, 4.8f),
            A(22f, -16f, 6f), A(22f, -16f, 6f));

        public static readonly D21CinematicClip C14 = Build(
            C14Id, "STANDING WATCH", 140f,
            "The oversight block is written.",
            "The PSN acknowledgement carries an inspector's code.",
            "The island. The masts are live.",
            "Ostrander signs. Or Vask.",
            A(2300f, 19200f, 130f), A(2550f, 19500f, 110f),
            A(2900f, 19800f, 45f), A(2900f, 19800f, 65f),
            A(18f, -9f, 2.5f), A(19f, -10f, 2.6f),
            A(22f, -13f, 1.8f), A(22f, -13f, 1.8f));

        /// <summary>
        /// Cinematic identifiers are fixed by Production Bible §K.1 and must
        /// match <see cref="EndingResolver.Cinematic"/>.
        /// </summary>
        public static D21CinematicClip Get(string id)
        {
            switch (id)
            {
                case C11Id: return C11;
                case C12Id: return C12;
                case C13Id: return C13;
                case C14Id: return C14;
                default: return null;
            }
        }

        public static D21CinematicClip For(EndingId ending)
        {
            return Get(EndingResolver.Cinematic(ending));
        }

        public static bool IsKnown(string id)
        {
            return id == C11Id || id == C12Id || id == C13Id || id == C14Id;
        }

        public static int Count => 4;

        public static string[] Ids => new[] { C11Id, C12Id, C13Id, C14Id };
    }
}
