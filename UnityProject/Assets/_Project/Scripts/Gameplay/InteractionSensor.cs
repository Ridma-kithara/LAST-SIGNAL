using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Interaction
{
    /// <summary>
    /// Player-side sensor. Finds nearby IInteractable components, filters by
    /// range, facing and availability, orders by priority then distance, and
    /// exposes the current target plus a cycle operation (C.5.3).
    ///
    /// The sensor is input-agnostic: a future player controller calls Scan,
    /// CycleTarget and TryInteract. It does not hard-code story events.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InteractionSensor : MonoBehaviour
    {
        [SerializeField] private Transform origin;
        [SerializeField, Min(0.1f)] private float sensorRange = 2.5f;
        [SerializeField] private LayerMask candidateMask = ~0;
        [SerializeField] private bool requireFacing = true;
        [SerializeField, Range(-1f, 1f)] private float minimumFacingDot = 0.35f;
        [SerializeField, Min(0.01f)] private float scanInterval = 0.1f;

        private readonly Collider[] overlapBuffer = new Collider[32];
        private readonly List<IInteractable> candidates = new List<IInteractable>(16);
        private readonly List<IInteractable> ordered = new List<IInteractable>(16);
        private int selectedIndex;
        private float nextScanTime;

        public IInteractable Current
        {
            get
            {
                if (ordered.Count == 0) return null;
                selectedIndex = Mathf.Clamp(selectedIndex, 0, ordered.Count - 1);
                return ordered[selectedIndex];
            }
        }

        public IReadOnlyList<IInteractable> Candidates => ordered;

        /// <summary>Raised when the current target changes after a scan or cycle.</summary>
        public event Action<IInteractable> CurrentChanged;

        private Transform Origin => origin != null ? origin : transform;

        private void Reset()
        {
            origin = transform;
        }

        private void Awake()
        {
            if (origin == null) origin = transform;
        }

        private void Update()
        {
            if (Time.time < nextScanTime) return;
            nextScanTime = Time.time + scanInterval;
            Scan();
        }

        /// <summary>Re-evaluates candidates and returns the selected target.</summary>
        public IInteractable Scan()
        {
            IInteractable previous = Current;

            candidates.Clear();
            ordered.Clear();

            int count = Physics.OverlapSphereNonAlloc(
                Origin.position, sensorRange, overlapBuffer, candidateMask,
                QueryTriggerInteraction.Collide);

            for (int i = 0; i < count; i++)
            {
                Collider collider = overlapBuffer[i];
                if (collider == null) continue;

                IInteractable interactable = collider.GetComponentInParent<IInteractable>();
                if (interactable == null || candidates.Contains(interactable)) continue;
                if (!IsEligible(interactable)) continue;

                candidates.Add(interactable);
            }

            ordered.AddRange(candidates);
            ordered.Sort(Compare);
            selectedIndex = 0;

            IInteractable current = Current;
            if (!ReferenceEquals(previous, current)) CurrentChanged?.Invoke(current);
            return current;
        }

        /// <summary>Cycles to the next (or previous) overlapping target.</summary>
        public bool CycleTarget(int direction = 1)
        {
            if (ordered.Count <= 1) return false;
            int step = direction >= 0 ? 1 : -1;
            selectedIndex = (selectedIndex + step + ordered.Count) % ordered.Count;
            CurrentChanged?.Invoke(Current);
            return true;
        }

        /// <summary>Runs the current interaction if it is still possible.</summary>
        public bool TryInteract(GameObject interactor)
        {
            IInteractable current = Current;
            if (current == null || !current.CanInteract(interactor)) return false;
            current.Interact(interactor);
            return true;
        }

        /// <summary>Configures the sensor from code (tests, future player rig).</summary>
        public void Configure(Transform originTransform, float range, bool facing = true,
            float facingDot = 0.35f)
        {
            origin = originTransform != null ? originTransform : transform;
            sensorRange = Mathf.Max(0.1f, range);
            requireFacing = facing;
            minimumFacingDot = Mathf.Clamp(facingDot, -1f, 1f);
        }

        private bool IsEligible(IInteractable interactable)
        {
            if (interactable == null || interactable.InteractionTransform == null) return false;

            Vector3 targetPosition = interactable.InteractionTransform.position;
            float distance = Vector3.Distance(Origin.position, targetPosition);
            if (distance > sensorRange) return false;
            if (distance > interactable.InteractionRange) return false;

            if (requireFacing)
            {
                Vector3 toTarget = targetPosition - Origin.position;
                toTarget.y = 0f;
                Vector3 forward = Origin.forward;
                forward.y = 0f;

                if (toTarget.sqrMagnitude > 0.0001f && forward.sqrMagnitude > 0.0001f)
                {
                    if (Vector3.Dot(forward.normalized, toTarget.normalized) < minimumFacingDot)
                        return false;
                }
            }

            return interactable.CanInteract(gameObject);
        }

        private int Compare(IInteractable a, IInteractable b)
        {
            int byPriority = b.Priority.CompareTo(a.Priority);
            if (byPriority != 0) return byPriority;

            float distanceA = (a.InteractionTransform.position - Origin.position).sqrMagnitude;
            float distanceB = (b.InteractionTransform.position - Origin.position).sqrMagnitude;
            return distanceA.CompareTo(distanceB);
        }
    }
}
