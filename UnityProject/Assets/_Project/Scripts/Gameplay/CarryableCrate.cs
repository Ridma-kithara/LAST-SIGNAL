using UnityEngine;

namespace LastSignal.Interaction
{
    /// <summary>
    /// Crate that can be lifted, carried and placed. Placement snaps to the
    /// surface under the aim point, so a crate placed on another crate makes the
    /// 1.2 m step described in Production Bible H.2.3. The Phase 3 crate wrapper
    /// supplies the visual and collider; this component replaces its
    /// SimpleInteractable on Phase 4 instances.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CarryableCrate : InteractableBase
    {
        [Header("Carry")]
        [SerializeField] private string placeVerb = "Place";
        [SerializeField] private Vector3 carryLocalOffset = new Vector3(0f, 0f, 0.62f);
        [SerializeField] private float carryBobAmplitude = 0.012f;
        [SerializeField] private float carryBobSpeed = 2.2f;

        [Header("Placement")]
        [SerializeField, Min(0.5f)] private float maxPlaceDistance = 3.2f;
        [SerializeField] private LayerMask supportMask = ~0;
        [SerializeField, Min(0.02f)] private float snapGrid = 0.05f;
        [SerializeField] private float rotationStepDegrees = 15f;

        private readonly Collider[] overlapBuffer = new Collider[16];
        private Collider body;
        private Renderer visual;
        private PlayerInteractionBridge owner;
        private Vector3 carriedBase;
        private float height = 0.6f;

        public bool IsCarried { get; private set; }
        public float Height => height;
        public PlayerInteractionBridge Owner => owner;
        public LayerMask SupportMask => supportMask;

        private void Awake() => Cache();

        private void Cache()
        {
            if (body == null) body = GetComponent<Collider>();
            if (visual == null) visual = GetComponentInChildren<Renderer>();
            if (visual != null)
            {
                Bounds bounds = visual.bounds;
                if (bounds.size.y > 0.05f) height = bounds.size.y;
            }
        }

        public override InteractionPrompt GetPrompt()
        {
            return IsCarried
                ? new InteractionPrompt(TargetName, placeVerb, 0f)
                : new InteractionPrompt(TargetName, Verb, 0f);
        }

        public override bool CanInteract(GameObject interactor)
        {
            if (!base.CanInteract(interactor)) return false;
            if (IsCarried) return owner != null && owner.gameObject == interactor;
            return true;
        }

        protected override void OnInteract(GameObject interactor)
        {
            var bridge = interactor.GetComponent<PlayerInteractionBridge>();
            if (bridge == null) bridge = interactor.GetComponentInParent<PlayerInteractionBridge>();
            if (bridge == null) return;

            if (IsCarried)
            {
                if (!TryPlace(bridge, out Vector3 placed))
                {
                    bridge.Hud?.ShowToast("No clear space to set the crate down.");
                    return;
                }
                bridge.Hud?.ShowToast("Crate set down.");
                bridge.Refresh();
            }
            else
            {
                if (!bridge.TryBeginCarry(this))
                {
                    bridge.Hud?.ShowToast("Hands are full.");
                    return;
                }
                bridge.Hud?.ShowToast("Crate lifted — aim and press E to place.");
                bridge.Refresh();
            }
        }

        /// <summary>Attaches the crate to the player's carry anchor.</summary>
        public void PickUp(PlayerInteractionBridge bridge)
        {
            Cache();
            owner = bridge;
            IsCarried = true;
            if (body != null) body.isTrigger = true;
            transform.SetParent(bridge.CarryAnchor, false);
            transform.localRotation = Quaternion.identity;
            transform.localPosition = carryLocalOffset;
            carriedBase = carryLocalOffset;
        }

        /// <summary>
        /// Detaches the crate when the carry slot is released without placing it,
        /// leaving it at its current world position.
        /// </summary>
        public void ReleaseFromCarry()
        {
            IsCarried = false;
            owner = null;
            if (body != null) body.isTrigger = false;
            transform.SetParent(null, true);
        }

        /// <summary>Aims from the player's camera and places the crate.</summary>
        public bool TryPlace(PlayerInteractionBridge bridge, out Vector3 placed)
        {
            placed = transform.position;
            Ray ray = bridge.PlacementRay;
            if (!Physics.Raycast(ray, out RaycastHit hit, maxPlaceDistance + 4f,
                    supportMask, QueryTriggerInteraction.Ignore))
                return false;

            Vector3 aim = hit.point;
            Vector3 flat = aim - bridge.transform.position;
            flat.y = 0f;
            if (flat.magnitude > maxPlaceDistance)
            {
                flat = flat.normalized * maxPlaceDistance;
                aim = bridge.transform.position + flat + Vector3.up * (aim.y - bridge.transform.position.y);
            }

            return TryPlaceAt(aim, out placed);
        }

        /// <summary>Places the crate above a world point, stacking on any support.</summary>
        public bool TryPlaceAt(Vector3 aimPoint, out Vector3 placed)
        {
            placed = transform.position;
            Cache();
            // A crate may only be set down on a real surface; aiming at empty
            // air must not leave it hovering in space.
            if (!Physics.Raycast(aimPoint + Vector3.up * 1.25f, Vector3.down,
                    out RaycastHit support, 4.5f, supportMask, QueryTriggerInteraction.Ignore))
                return false;
            float supportY = support.point.y;

            float x = Mathf.Round(aimPoint.x / snapGrid) * snapGrid;
            float z = Mathf.Round(aimPoint.z / snapGrid) * snapGrid;
            var target = new Vector3(x, supportY + height * 0.5f + 0.005f, z);

            Vector3 halfExtents = new Vector3(0.292f, Mathf.Max(0.05f, height * 0.5f - 0.012f), 0.292f);
            int count = Physics.OverlapBoxNonAlloc(target, halfExtents, overlapBuffer,
                Quaternion.identity, supportMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider other = overlapBuffer[i];
                if (other == null || other == body) continue;
                if (other.transform.IsChildOf(transform)) continue;
                if (owner != null && other.transform.IsChildOf(owner.transform)) continue;
                // Another crate that is the support surface itself is allowed;
                // anything intruding into the volume is not.
                float otherTop = other.bounds.max.y;
                if (otherTop > target.y - halfExtents.y + 0.02f)
                    return false;
            }

            placed = target;
            transform.SetParent(null, true);
            transform.SetPositionAndRotation(target,
                Quaternion.Euler(0f,
                    Mathf.Round(transform.eulerAngles.y / rotationStepDegrees) * rotationStepDegrees,
                    0f));
            IsCarried = false;
            if (body != null) body.isTrigger = false;
            if (owner != null)
            {
                owner.ReleaseCarry(this);
                owner = null;
            }
            return true;
        }

        private void LateUpdate()
        {
            if (!IsCarried || owner == null) return;
            float bob = Mathf.Sin(Time.time * carryBobSpeed) * carryBobAmplitude;
            transform.localPosition = carriedBase + new Vector3(0f, bob, 0f);
        }

        /// <summary>Configures a Phase 4 crate instance from the editor.</summary>
        public void Configure(string newTargetName, string liftVerb, float range,
            LayerMask mask, float placeDistance = 3.2f)
        {
            Configure(newTargetName, liftVerb, range, 0f, 5);
            supportMask = mask;
            maxPlaceDistance = Mathf.Max(0.5f, placeDistance);
            Cache();
        }
    }
}
