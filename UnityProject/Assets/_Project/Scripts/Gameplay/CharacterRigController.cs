using UnityEngine;

namespace LastSignal.Player
{
    /// <summary>
    /// Drives the authored Rowan rig from the Phase 4 third-person controller.
    /// Locomotion, crouch, jump and one-shot interactions map onto the nine
    /// canonical clips. Hand anchors are real transforms under the rig's finger
    /// root, so carried or installed objects align to the hand rather than the
    /// character origin.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CharacterRigController : MonoBehaviour
    {
        public static readonly string[] RequiredClips =
        {
            "Idle", "Walk", "Run", "CrouchIdle", "CrouchWalk", "Jump",
            "Interact", "Reach", "LookAround"
        };

        [SerializeField] private ThirdPersonController controller;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform leftHandAnchor;
        [SerializeField] private Transform rightHandAnchor;
        [SerializeField] private Transform twoHandAnchor;
        [SerializeField] private KeyCode crouchKey = KeyCode.LeftControl;
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private KeyCode reachKey = KeyCode.Q;
        [SerializeField] private KeyCode lookKey = KeyCode.Tab;
        [SerializeField, Min(0f)] private float runThreshold = 3.55f;

        private string currentClip = "";
        private float actionTimer;
        private GameObject attachedObject;
        private bool actionLocked;

        public ThirdPersonController Controller => controller;
        public Animator Animator => animator;
        public Transform LeftHandAnchor => leftHandAnchor;
        public Transform RightHandAnchor => rightHandAnchor;
        public Transform TwoHandAnchor => twoHandAnchor;
        public string CurrentClip => currentClip;
        public bool IsActionPlaying => actionTimer > 0f;
        public GameObject AttachedObject => attachedObject;
        public bool HasHandAnchors => leftHandAnchor != null && rightHandAnchor != null;

        private void Awake()
        {
            Cache();
        }

        private void Start()
        {
            Cache();
        }

        private void Cache()
        {
            if (controller == null) controller = GetComponentInParent<ThirdPersonController>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (animator != null)
            {
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            }
        }

        private void Update()
        {
            if (controller == null || animator == null) return;
            if (actionTimer > 0f)
            {
                actionTimer -= Time.deltaTime;
                return;
            }

            if (Input.GetKeyDown(interactKey) && !actionLocked)
                PlayAction("Interact", 1.1f);
            else if (Input.GetKeyDown(reachKey) && !actionLocked)
                PlayAction("Reach", 0.9f);
            else if (Input.GetKeyDown(lookKey) && !actionLocked)
                PlayAction("LookAround", 1.8f);
            else
                PlayLocomotion();
        }

        private void PlayLocomotion()
        {
            if (controller == null || animator == null) return;
            float speed = controller.CurrentSpeed;
            bool crouching = Input.GetKey(crouchKey);
            bool jumping = !controller.IsGrounded && controller.VerticalVelocity > 1.0f;

            string clip;
            if (jumping) clip = "Jump";
            else if (crouching) clip = speed > 0.15f ? "CrouchWalk" : "CrouchIdle";
            else if (speed > runThreshold) clip = "Run";
            else if (speed > 0.15f) clip = "Walk";
            else clip = "Idle";

            PlayClip(clip, 0.16f);
        }

        /// <summary>Plays one authored action and temporarily suppresses locomotion.</summary>
        public void PlayAction(string clip, float duration)
        {
            actionTimer = Mathf.Max(0.05f, duration);
            PlayClip(clip, 0.10f);
        }

        /// <summary>Locks locomotion for cutscenes or scripted inspection.</summary>
        public void SetActionLocked(bool locked)
        {
            actionLocked = locked;
            if (locked) PlayClip("Idle", 0.15f);
        }

        public void PlayClip(string clip, float fade = 0.15f)
        {
            if (animator == null || string.IsNullOrEmpty(clip) || clip == currentClip) return;
            if (animator.runtimeAnimatorController == null) return;
            int hash = Animator.StringToHash(clip);
            if (!animator.HasState(0, hash)) return;
            animator.CrossFadeInFixedTime(hash, fade, 0, 0f);
            currentClip = clip;
        }

        public void Configure(ThirdPersonController motor, Animator targetAnimator,
            Transform left, Transform right, Transform twoHanded)
        {
            controller = motor;
            animator = targetAnimator;
            leftHandAnchor = left;
            rightHandAnchor = right;
            twoHandAnchor = twoHanded;
            if (animator != null)
            {
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            }
        }

        /// <summary>Parents an object to the right palm anchor.</summary>
        public void AttachToRightHand(GameObject target, Vector3 localOffset,
            Quaternion localRotation)
        {
            if (target == null || rightHandAnchor == null) return;
            attachedObject = target;
            target.transform.SetParent(rightHandAnchor, false);
            target.transform.localPosition = localOffset;
            target.transform.localRotation = localRotation;
        }

        /// <summary>Parents an object to the two-handed chest-level anchor.</summary>
        public void AttachTwoHanded(GameObject target, Vector3 localOffset,
            Quaternion localRotation)
        {
            if (target == null || twoHandAnchor == null) return;
            attachedObject = target;
            target.transform.SetParent(twoHandAnchor, false);
            target.transform.localPosition = localOffset;
            target.transform.localRotation = localRotation;
        }

        public void ReleaseAttachment()
        {
            if (attachedObject == null) return;
            attachedObject.transform.SetParent(null, true);
            attachedObject = null;
        }

        /// <summary>
        /// Distance from the right-hand anchor to the authored HandR bone. The
        /// pipeline and tests use this to prove the grip is on the skeleton.
        /// </summary>
        public float RightHandAnchorError()
        {
            if (rightHandAnchor == null) return float.MaxValue;
            Transform hand = FindBone("HandR");
            if (hand == null) return float.MaxValue;
            Transform finger = FindBone("MiddleR1");
            Vector3 palm = finger != null
                ? Vector3.Lerp(hand.position, finger.position, 0.55f)
                : hand.position;
            return Vector3.Distance(rightHandAnchor.position, palm);
        }

        /// <summary>Distance from the left grip anchor to the left palm centre.</summary>
        public float LeftHandAnchorError()
        {
            if (leftHandAnchor == null) return float.MaxValue;
            Transform hand = FindBone("HandL");
            if (hand == null) return float.MaxValue;
            Transform finger = FindBone("MiddleL1");
            Vector3 palm = finger != null
                ? Vector3.Lerp(hand.position, finger.position, 0.55f)
                : hand.position;
            return Vector3.Distance(leftHandAnchor.position, palm);
        }

        public Transform FindBone(string boneName)
        {
            if (animator == null) return null;
            foreach (Transform child in animator.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == boneName) return child;
            }
            return null;
        }
    }
}
