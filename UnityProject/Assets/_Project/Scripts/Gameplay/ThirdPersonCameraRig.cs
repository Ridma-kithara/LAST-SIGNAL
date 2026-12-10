using UnityEngine;

namespace LastSignal.Player
{
    /// <summary>
    /// Orbit camera for the Phase 4 third-person rig. It follows a target with
    /// exponential smoothing, yaws and pitches from mouse input, and pulls in
    /// when geometry occludes the view. All state can be driven from code for
    /// deterministic tests.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ThirdPersonCameraRig : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private float pivotHeight = 1.55f;
        [SerializeField] private float lookAhead = 0.0f;
        [SerializeField] private float positionSharpness = 14f;

        [Header("Orbit")]
        [SerializeField] private float distance = 4.4f;
        [SerializeField, Min(0.2f)] private float minimumDistance = 0.9f;
        [SerializeField] private float shoulderOffset = 0.42f;
        [SerializeField] private float minPitch = -35f;
        [SerializeField] private float maxPitch = 68f;
        [SerializeField] private float startPitch = 14f;
        [SerializeField] private float mouseSensitivity = 3.2f;
        [SerializeField] private bool invertY;

        [Header("Collision")]
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField, Min(0.05f)] private float collisionRadius = 0.28f;
        [SerializeField, Min(0f)] private float collisionPadding = 0.06f;
        [SerializeField] private bool ignoreTargetColliders = true;

        [Header("Input")]
        [SerializeField] private bool readPlayerInput = true;
        [SerializeField] private string mouseXAxis = "Mouse X";
        [SerializeField] private string mouseYAxis = "Mouse Y";

        private float yaw;
        private float pitch;
        private float autoFrameYaw;
        private float autoFrameUntil;
        private float autoFrameRate = 300f;
        private Vector3 smoothedPivot;
        private Vector3 lookInput;

        public float Yaw => yaw;
        public float Pitch => pitch;
        public float Distance => distance;
        public Vector3 Pivot => smoothedPivot;
        public Transform Target => target;

        private void Awake()
        {
            pitch = startPitch;
            if (target != null) smoothedPivot = PivotFor(target);
            else smoothedPivot = transform.position;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            if (readPlayerInput)
            {
                lookInput = new Vector2(
                    Input.GetAxisRaw(mouseXAxis),
                    Input.GetAxisRaw(mouseYAxis));
            }

            if (lookInput.sqrMagnitude > 0.000001f)
            {
                // A deliberate look always wins over the combat assist.
                autoFrameUntil = 0f;
                AddLook(lookInput * mouseSensitivity);
                lookInput = Vector2.zero;
            }

            // Combat awareness: when a Warden strikes from outside the frame,
            // swing the camera onto it so the player can answer. Mouse input
            // cancels this immediately, so it never fights the player.
            if (Time.time < autoFrameUntil)
            {
                yaw = Mathf.MoveTowardsAngle(yaw, autoFrameYaw,
                    autoFrameRate * Time.deltaTime);
            }

            float dt = Time.deltaTime;
            Vector3 desiredPivot = PivotFor(target);
            smoothedPivot = Vector3.Lerp(smoothedPivot, desiredPivot,
                1f - Mathf.Exp(-positionSharpness * dt));

            ApplyTransform();
        }

        /// <summary>Adds yaw/pitch degrees, clamped to the configured pitch range.</summary>
        public void AddLook(Vector2 delta)
        {
            yaw += delta.x;
            if (yaw > 360f) yaw -= 360f;
            if (yaw < -360f) yaw += 360f;
            pitch += invertY ? delta.y : -delta.y;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        /// <summary>
        /// Turns the orbit toward a world point for a short window. Used when
        /// the player is hit by an off-screen attacker.
        /// </summary>
        public void FramePoint(Vector3 worldPoint, float holdSeconds = 0.7f,
            float rate = 300f)
        {
            if (target == null) return;
            Vector3 to = worldPoint - target.position;
            to.y = 0f;
            if (to.sqrMagnitude < 0.01f) return;
            autoFrameYaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            autoFrameRate = Mathf.Max(30f, rate);
            autoFrameUntil = Time.time + Mathf.Max(0.1f, holdSeconds);
        }

        public bool AutoFraming => Time.time < autoFrameUntil;

        /// <summary>Immediately places the camera behind the target at the given yaw.</summary>
        public void SnapBehind(float newYaw = 0f)
        {
            yaw = newYaw;
            pitch = startPitch;
            if (target != null) smoothedPivot = PivotFor(target);
            ApplyTransform();
        }

        /// <summary>Computes the unobstructed camera pose and applies it.</summary>
        public void ApplyTransform()
        {
            if (target == null) return;

            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = smoothedPivot;
            Vector3 back = orbit * Vector3.back;
            Vector3 right = orbit * Vector3.right;
            Vector3 desired = focus + back * distance + right * shoulderOffset;

            Vector3 resolved = ResolveCollision(focus, desired, out float appliedDistance);
            transform.position = resolved;
            transform.rotation = Quaternion.LookRotation(focus - resolved, Vector3.up);
            distance = Mathf.Max(minimumDistance, appliedDistance);
        }

        private Vector3 ResolveCollision(Vector3 focus, Vector3 desired, out float appliedDistance)
        {
            Vector3 offset = desired - focus;
            float wanted = offset.magnitude;
            appliedDistance = wanted;
            if (wanted < 0.0001f) return desired;

            RaycastHit[] hits = Physics.SphereCastAll(focus, collisionRadius,
                offset.normalized, wanted, collisionMask, QueryTriggerInteraction.Ignore);

            float closest = wanted;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider collider = hits[i].collider;
                if (collider == null) continue;
                if (ignoreTargetColliders && collider.transform.IsChildOf(target)) continue;
                if (hits[i].distance <= 0f) continue;
                if (hits[i].distance < closest) closest = hits[i].distance;
            }

            appliedDistance = Mathf.Clamp(closest - collisionPadding,
                minimumDistance, wanted);
            return focus + offset.normalized * appliedDistance;
        }

        private Vector3 PivotFor(Transform follow)
        {
            return follow.position + Vector3.up * pivotHeight + follow.forward * lookAhead;
        }

        /// <summary>Configures the rig from editor setup or tests.</summary>
        public void Configure(Transform follow, LayerMask mask, float followDistance = 4.4f,
            float height = 1.55f)
        {
            target = follow;
            collisionMask = mask;
            distance = Mathf.Max(minimumDistance, followDistance);
            pivotHeight = height;
            if (follow != null) smoothedPivot = PivotFor(follow);
        }

        public void SetLookInput(Vector2 input)
        {
            lookInput = input;
        }

        /// <summary>Applies the player's look options from the settings menu.</summary>
        public void SetLookSettings(float sensitivity, bool invert)
        {
            mouseSensitivity = Mathf.Clamp(sensitivity, 0.2f, 2.5f);
            invertY = invert;
        }

        public float MouseSensitivity => mouseSensitivity;
        public bool InvertY => invertY;

        public bool ReadPlayerInput
        {
            get => readPlayerInput;
            set => readPlayerInput = value;
        }
    }
}
