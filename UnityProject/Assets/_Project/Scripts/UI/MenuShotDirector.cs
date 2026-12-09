using UnityEngine;

namespace LastSignal.Menu
{
    /// <summary>
    /// D24 main-menu camera choreography. Six authored shots orbit the menu
    /// diorama in one continuous direction, each with its own radius, height,
    /// lens and look height, so the menu alternates between a low waterline
    /// silhouette, mid-height ridge glides, a close pass and a high reveal
    /// instead of one slow circular drift.
    ///
    /// Shots are joined by a dolly blend rather than a hard cut: the camera
    /// flies from the previous shot's end pose to the next shot's start pose
    /// over <see cref="BlendSeconds"/>. Because the orbit angle is unwrapped
    /// across cycles, the loop from the final descent back to the opening
    /// waterline shot is also a blend, not a cut, and never crosses the island.
    ///
    /// The director only produces a pose. It owns no camera and no render
    /// resources, which keeps it cheap and testable.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MenuShotDirector : MonoBehaviour
    {
        private const float BlendSeconds = 2.0f;
        // Yaw offset so the island composes to the right of the menu column
        // instead of sitting under the buttons.
        private const float CompositionBias = -9f;

        private struct Shot
        {
            public string name;
            public float startAngle, endAngle;
            public float startRadius, endRadius;
            public float startHeight, endHeight;
            public float startLook, endLook;
            public float startFov, endFov;
            public float duration;
        }

        private static readonly Shot[] Shots =
        {
            new Shot
            {
                name = "Waterline approach",
                startAngle = -155f, endAngle = -118f,
                startRadius = 292f, endRadius = 268f,
                startHeight = 12f, endHeight = 15f,
                startLook = 30f, endLook = 30f,
                startFov = 43f, endFov = 41f, duration = 11f
            },
            new Shot
            {
                name = "Ridge glide",
                startAngle = -118f, endAngle = -70f,
                startRadius = 312f, endRadius = 288f,
                startHeight = 42f, endHeight = 37f,
                startLook = 34f, endLook = 34f,
                startFov = 39f, endFov = 37f, duration = 10f
            },
            new Shot
            {
                name = "Close pass",
                startAngle = -70f, endAngle = -22f,
                startRadius = 262f, endRadius = 242f,
                startHeight = 26f, endHeight = 31f,
                startLook = 36f, endLook = 38f,
                startFov = 41f, endFov = 39f, duration = 9f
            },
            new Shot
            {
                name = "Island reveal",
                startAngle = -22f, endAngle = 40f,
                startRadius = 205f, endRadius = 250f,
                startHeight = 34f, endHeight = 62f,
                startLook = 22f, endLook = 24f,
                startFov = 41f, endFov = 38f, duration = 12f
            },
            new Shot
            {
                name = "High drift",
                startAngle = 40f, endAngle = 105f,
                startRadius = 410f, endRadius = 370f,
                startHeight = 130f, endHeight = 90f,
                startLook = 26f, endLook = 28f,
                startFov = 36f, endFov = 35f, duration = 10f
            },
            new Shot
            {
                name = "Descent",
                startAngle = 105f, endAngle = 160f,
                startRadius = 330f, endRadius = 285f,
                startHeight = 70f, endHeight = 20f,
                startLook = 30f, endLook = 28f,
                startFov = 38f, endFov = 41f, duration = 7f
            },
        };

        private float origin;
        private float cycleLength;
        private bool started;
        private int reportedShot = -1;

        public int ShotCount => Shots.Length;
        public int CurrentShot { get; private set; }
        public string CurrentShotName =>
            Shots[Mathf.Clamp(CurrentShot, 0, Shots.Length - 1)].name;
        public float ShotProgress { get; private set; }
        public float Elapsed { get; private set; }
        /// <summary>0..1 rain energy used by the diorama weather.</summary>
        public float Gust { get; private set; }
        /// <summary>Relative sun strength for the current shot height.</summary>
        public float KeyLight { get; private set; }
        public bool HasEvaluated { get; private set; }
        public event System.Action<int> ShotStarted;

        public void Begin()
        {
            float total = 0f;
            for (int i = 0; i < Shots.Length; i++) total += Shots[i].duration;
            cycleLength = total;
            origin = Time.unscaledTime;
            started = true;
            reportedShot = -1;
            HasEvaluated = false;
        }

        public void Evaluate(float time)
        {
            if (!started) Begin();
            Elapsed = Mathf.Max(0f, time - origin);
            float cycle = Mathf.Floor(Elapsed / cycleLength);
            float local = Mathf.Repeat(Elapsed, cycleLength);

            int index = Shots.Length - 1;
            float shotStart = 0f;
            float cursor = 0f;
            for (int i = 0; i < Shots.Length; i++)
            {
                if (local < cursor + Shots[i].duration)
                {
                    index = i;
                    shotStart = cursor;
                    break;
                }
                cursor += Shots[i].duration;
            }

            Shot current = Shots[index];
            float shotLocal = local - shotStart;
            float progress = Mathf.Clamp01(shotLocal / current.duration);

            Pose(index, progress, cycle, out Vector3 position, out Vector3 look,
                out float fov);

            // Dolly blend from the previous shot's end pose. On the first
            // frame of the first cycle there is no previous pose to blend from.
            if (shotLocal < BlendSeconds && !(index == 0 && cycle <= 0f))
            {
                int previousIndex = index == 0 ? Shots.Length - 1 : index - 1;
                float previousCycle = index == 0 ? cycle - 1f : cycle;
                Pose(previousIndex, 1f, previousCycle, out Vector3 previousPos,
                    out Vector3 previousLook, out float previousFov);
                float k = Mathf.SmoothStep(0f, 1f, shotLocal / BlendSeconds);
                position = Vector3.Lerp(previousPos, position, k);
                look = Vector3.Lerp(previousLook, look, k);
                fov = Mathf.Lerp(previousFov, fov, k);
            }

            // Low-amplitude handheld drift so the move never feels mechanical.
            float hand = Elapsed * 0.11f;
            position += new Vector3(
                (Mathf.PerlinNoise(hand, 3.1f) - 0.5f) * 0.55f,
                (Mathf.PerlinNoise(hand, 7.7f) - 0.5f) * 0.40f,
                (Mathf.PerlinNoise(hand, 12.3f) - 0.5f) * 0.55f);
            fov += (Mathf.PerlinNoise(hand * 0.7f, 2.4f) - 0.5f) * 0.30f;

            LastPosition = position;
            LastLook = look;
            LastFov = fov;
            HasEvaluated = true;

            CurrentShot = index;
            ShotProgress = progress;
            if (index != reportedShot)
            {
                reportedShot = index;
                ShotStarted?.Invoke(index);
            }

            float energy = 0.46f + 0.20f * Mathf.Sin(Elapsed * 0.19f) +
                           0.16f * Mathf.Sin(Elapsed * 0.47f + 1.7f);
            energy += 0.30f * Mathf.Exp(-shotLocal * 0.55f);
            Gust = Mathf.Clamp01(energy);
            KeyLight = Mathf.Lerp(0.55f, 1.12f,
                Mathf.InverseLerp(14f, 190f, position.y));
        }

        public Vector3 LastPosition { get; private set; }
        public Vector3 LastLook { get; private set; }
        public float LastFov { get; private set; } = 38f;

        private static void Pose(int index, float t, float cycle,
            out Vector3 position, out Vector3 look, out float fov)
        {
            Shot shot = Shots[index];
            float angle = Mathf.Lerp(shot.startAngle, shot.endAngle, t) +
                          360f * cycle;
            float radius = Mathf.Lerp(shot.startRadius, shot.endRadius, t);
            float height = Mathf.Lerp(shot.startHeight, shot.endHeight, t);
            float lookHeight = Mathf.Lerp(shot.startLook, shot.endLook, t);
            fov = Mathf.Lerp(shot.startFov, shot.endFov, t);

            float rad = angle * Mathf.Deg2Rad;
            position = new Vector3(Mathf.Cos(rad) * radius, height,
                Mathf.Sin(rad) * radius);
            look = new Vector3(0f, lookHeight, 0f);
        }
    }
}
