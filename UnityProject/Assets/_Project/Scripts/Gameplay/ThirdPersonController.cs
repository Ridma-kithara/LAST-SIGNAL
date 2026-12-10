using UnityEngine;

namespace LastSignal.Player
{
    /// <summary>
    /// Camera-relative third-person character controller for the Phase 4 island.
    ///
    /// Movement is driven by a CharacterController so slopes, steps and the
    /// bridge deck are handled by the physics solver. Ground detection combines
    /// <see cref="CharacterController.isGrounded"/> with a feet sphere cast so
    /// coyote-time jumping and slope snapping stay stable on terrain.
    ///
    /// Input is read from the legacy Input Manager by default, but every axis
    /// can be injected with <see cref="SetMoveInput"/> and stepped with
    /// <see cref="Tick"/> (used by PlayMode tests and any future netcode).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public sealed class ThirdPersonController : MonoBehaviour
    {
        [Header("Speeds (m/s)")]
        [SerializeField, Min(0f)] private float walkSpeed = 2.7f;
        [SerializeField, Min(0f)] private float runSpeed = 5.4f;
        [SerializeField, Min(0f)] private float acceleration = 22f;
        [SerializeField, Min(0f)] private float deceleration = 28f;
        [SerializeField, Min(0f)] private float turnSpeedDegrees = 620f;

        [Header("Air")]
        [SerializeField] private float gravity = -24f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.05f;
        [SerializeField, Min(0f)] private float coyoteTime = 0.12f;
        [SerializeField, Min(0f)] private float jumpBuffer = 0.12f;
        [SerializeField, Min(0f)] private float terminalVelocity = -40f;

        [Header("Grounding")]
        [SerializeField] private Transform groundProbe;
        [SerializeField, Min(0.02f)] private float groundProbeRadius = 0.26f;
        [SerializeField, Min(0.0f)] private float groundProbeDistance = 0.18f;
        [SerializeField] private LayerMask groundMask = ~0;
        [SerializeField, Min(0f)] private float groundSnapSpeed = 3f;

        [Header("Input")]
        [SerializeField] private bool readPlayerInput = true;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private string horizontalAxis = "Horizontal";
        [SerializeField] private string verticalAxis = "Vertical";
        [SerializeField] private KeyCode sprintKey = KeyCode.LeftShift;
        [SerializeField] private KeyCode jumpKey = KeyCode.Space;

        private CharacterController controller;
        private Vector2 moveInput;
        private Vector2 smoothedPlanarVelocity;
        private float verticalVelocity;
        private float lastGroundedTime = -999f;
        private float jumpRequestedAt = -999f;
        private bool jumpHeld;
        private bool wasGrounded = true;
        private float airTime;
        private float fallSpeed;
        private bool sprintHeld;
        private bool grounded;

        /// <summary>
        /// Optional external multiplier for survival, injury, load and scripted
        /// states. Default 1 keeps the Phase 4 controller byte-for-byte
        /// behaviour for existing scenes.
        /// </summary>
        public float SpeedMultiplier { get; set; } = 1f;

        /// <summary>When false the controller still moves but cannot sprint.</summary>
        public bool SprintAllowed { get; set; } = true;

        /// <summary>When false player input is ignored (death, menus, cutscene).</summary>
        public bool ControlEnabled { get; set; } = true;

        /// <summary>Desired planar speed for the current frame (m/s).</summary>
        public float CurrentSpeed => smoothedPlanarVelocity.magnitude;

        /// <summary>Tuned walk speed in m/s (read-only view for tests and validation).</summary>
        public float WalkSpeed => walkSpeed;

        /// <summary>Tuned run speed in m/s (read-only view for tests and validation).</summary>
        public float RunSpeed => runSpeed;

        /// <summary>Layers treated as walkable ground.</summary>
        public LayerMask GroundMask => groundMask;

        public bool IsGrounded => grounded;
        public bool IsSprinting => sprintHeld && SprintAllowed;
        public float VerticalVelocity => verticalVelocity;
        public Vector2 MoveInput => moveInput;
        public Vector3 PlanarVelocity =>
            new Vector3(smoothedPlanarVelocity.x, 0f, smoothedPlanarVelocity.y);

        public Transform CameraTransform
        {
            get => cameraTransform;
            set => cameraTransform = value;
        }

        public bool ReadPlayerInput
        {
            get => readPlayerInput;
            set => readPlayerInput = value;
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (groundProbe == null)
            {
                var probe = new GameObject("GroundProbe");
                probe.transform.SetParent(transform, false);
                probe.transform.localPosition =
                    new Vector3(0f, controller.radius + controller.skinWidth + 0.02f, 0f);
                groundProbe = probe.transform;
            }
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (LastSignal.Core.GameInput.Blocked)
            {
                moveInput = Vector2.zero;
                jumpHeld = false;
                sprintHeld = false;
            }
            else if (readPlayerInput && ControlEnabled)
            {
                moveInput = new Vector2(
                    Input.GetAxisRaw(horizontalAxis),
                    Input.GetAxisRaw(verticalAxis));
                sprintHeld = Input.GetKey(sprintKey);

                if (Input.GetKeyDown(jumpKey))
                    RequestJump();
                jumpHeld = Input.GetKey(jumpKey);
            }
            else if (!ControlEnabled)
            {
                moveInput = Vector2.zero;
                sprintHeld = false;
                jumpHeld = false;
            }

            Tick(Time.deltaTime);
        }

        /// <summary>Sets the planar input without the keyboard (tests, cutscenes).</summary>
        public void SetMoveInput(Vector2 input, bool sprint = false)
        {
            if (!ControlEnabled)
            {
                moveInput = Vector2.zero;
                sprintHeld = false;
                return;
            }
            moveInput = Vector2.ClampMagnitude(input, 1f);
            sprintHeld = sprint;
        }

        /// <summary>Queues a jump for the next grounded frame.</summary>
        public void RequestJump()
        {
            jumpRequestedAt = Time.time;
        }

        /// <summary>Deterministic simulation step used by tests and replay.</summary>
        public void Tick(float deltaTime)
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            if (deltaTime <= 0f) return;

            UpdateGrounding();

            Vector3 direction = CameraRelativeDirection(moveInput);
            float inputMagnitude = Mathf.Clamp01(moveInput.magnitude);
            float speedMultiplier = Mathf.Clamp(SpeedMultiplier, 0.2f, 1.5f);
            float targetSpeed = inputMagnitude < 0.02f
                ? 0f
                : (sprintHeld && SprintAllowed ? runSpeed : walkSpeed) *
                  inputMagnitude * speedMultiplier;

            Vector2 targetPlanar = new Vector2(direction.x, direction.z) * targetSpeed;
            float rate = targetSpeed > 0.01f ? acceleration : deceleration;
            smoothedPlanarVelocity = Vector2.MoveTowards(
                smoothedPlanarVelocity, targetPlanar, rate * deltaTime);

            if (direction.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, targetRotation, turnSpeedDegrees * deltaTime);
            }

            bool canJump = Time.time - lastGroundedTime <= coyoteTime;
            bool wantsJump = Time.time - jumpRequestedAt <= jumpBuffer;
            if (grounded && verticalVelocity < 0f) verticalVelocity = -2f;

            if (canJump && wantsJump)
            {
                verticalVelocity = Mathf.Sqrt(2f * jumpHeight * -gravity);
                jumpRequestedAt = -999f;
                grounded = false;
                LastSignal.Core.AudioCue.Foley("Jump", 0.55f);
            }

            if (!grounded)
            {
                verticalVelocity = Mathf.Max(verticalVelocity + gravity * deltaTime,
                    terminalVelocity);
                airTime += deltaTime;
                fallSpeed = Mathf.Max(fallSpeed, -verticalVelocity);
            }
            else
            {
                if (!wasGrounded && airTime > 0.12f)
                {
                    LastSignal.Core.AudioCue.Foley(
                        fallSpeed > 8f ? "LandHeavy" : "Land", 0.55f);
                    if (fallSpeed > 7f)
                        LastSignal.Core.AudioCue.Foley("Gear", 0.28f);
                }
                airTime = 0f;
                fallSpeed = 0f;
            }
            wasGrounded = grounded;

            Vector3 motion = new Vector3(
                smoothedPlanarVelocity.x, verticalVelocity, smoothedPlanarVelocity.y) * deltaTime;

            // Stick to descending slopes so the character does not bounce on the
            // terrain triangulation.
            if (grounded && verticalVelocity <= 0f && !jumpHeld)
            {
                if (Physics.Raycast(groundProbe.position + Vector3.up * 0.2f,
                        Vector3.down, out RaycastHit hit, 0.6f, groundMask,
                        QueryTriggerInteraction.Ignore))
                {
                    float gap = hit.distance - 0.2f;
                    if (gap > 0f && gap < groundProbeDistance + 0.3f)
                        motion.y += Mathf.Min(gap, groundSnapSpeed * deltaTime) * 0.5f;
                }
            }

            controller.Move(motion);
            UpdateGrounding();
        }

        private void UpdateGrounding()
        {
            bool wasGrounded = grounded;
            grounded = controller.isGrounded;
            if (!grounded && groundProbe != null)
            {
                grounded = Physics.CheckSphere(groundProbe.position, groundProbeRadius,
                    groundMask, QueryTriggerInteraction.Ignore);
            }

            if (grounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (grounded)
            {
                lastGroundedTime = Time.time;
                if (!wasGrounded) verticalVelocity = Mathf.Max(verticalVelocity, -2f);
            }
        }

        private Vector3 CameraRelativeDirection(Vector2 input)
        {
            Transform reference = cameraTransform != null ? cameraTransform : transform;
            Vector3 forward = reference.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward;
            forward.Normalize();

            Vector3 right = reference.right;
            right.y = 0f;
            if (right.sqrMagnitude < 0.0001f) right = Vector3.right;
            right.Normalize();

            Vector3 direction = forward * input.y + right * input.x;
            return direction.sqrMagnitude > 1f ? direction.normalized : direction;
        }

        /// <summary>Moves the character without fighting the controller solver.</summary>
        public void Teleport(Vector3 position, Quaternion? rotation = null)
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            bool wasEnabled = controller.enabled;
            controller.enabled = false;
            transform.position = position;
            if (rotation.HasValue) transform.rotation = rotation.Value;
            controller.enabled = wasEnabled;
            smoothedPlanarVelocity = Vector2.zero;
            verticalVelocity = -2f;
        }

        /// <summary>Configures the controller from editor setup or tests.</summary>
        public void Configure(Transform cameraReference, LayerMask mask, float walk = 2.7f,
            float run = 5.4f, float jump = 1.05f)
        {
            cameraTransform = cameraReference;
            groundMask = mask;
            walkSpeed = Mathf.Max(0f, walk);
            runSpeed = Mathf.Max(walkSpeed, run);
            jumpHeight = Mathf.Max(0f, jump);
        }

        private void OnDrawGizmosSelected()
        {
            if (groundProbe == null) return;
            Gizmos.color = grounded ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(groundProbe.position, groundProbeRadius);
        }
    }
}
