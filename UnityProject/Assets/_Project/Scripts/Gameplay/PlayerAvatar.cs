using UnityEngine;

namespace LastSignal.Player
{
    /// <summary>
    /// Lightweight procedural avatar for the Phase 4 controller: swings the
    /// limb proxies and bobs the torso from the controller's measured speed.
    /// This is a gameplay proxy, not a final character; the character pipeline
    /// (rig, skin, animation) is outside Phase 4.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerAvatar : MonoBehaviour
    {
        [SerializeField] private ThirdPersonController controller;
        [SerializeField] private Transform torso;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;
        [SerializeField, Min(0f)] private float swingDegrees = 38f;
        [SerializeField, Min(0f)] private float swingFrequency = 2.1f;
        [SerializeField, Min(0f)] private float bobHeight = 0.035f;

        private float phase;
        private Vector3 torsoBase;

        public float Phase => phase;

        private void Awake()
        {
            if (controller == null) controller = GetComponentInParent<ThirdPersonController>();
            if (torso != null) torsoBase = torso.localPosition;
        }

        private void Update()
        {
            if (controller == null) return;

            float speed = controller.CurrentSpeed;
            float normalized = Mathf.Clamp01(speed / 5.4f);
            phase += Time.deltaTime * (1.6f + normalized * swingFrequency * 2f);

            float swing = Mathf.Sin(phase) * swingDegrees * normalized;
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(-swing * 0.75f, 0f, 0f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(swing * 0.75f, 0f, 0f);

            if (torso != null)
            {
                float bob = Mathf.Abs(Mathf.Sin(phase)) * bobHeight * normalized;
                torso.localPosition = torsoBase + new Vector3(0f, bob, 0f);
                torso.localRotation = Quaternion.Euler(0f, 0f,
                    Mathf.Sin(phase * 0.5f) * 2.2f * normalized);
            }
        }

        public void Configure(ThirdPersonController owner, Transform torsoTransform,
            Transform leftArmTransform, Transform rightArmTransform,
            Transform leftLegTransform, Transform rightLegTransform)
        {
            controller = owner;
            torso = torsoTransform;
            leftArm = leftArmTransform;
            rightArm = rightArmTransform;
            leftLeg = leftLegTransform;
            rightLeg = rightLegTransform;
            if (torso != null) torsoBase = torso.localPosition;
        }
    }
}
