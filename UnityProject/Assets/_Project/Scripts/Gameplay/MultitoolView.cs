using UnityEngine;

namespace LastSignal.Survival
{
    /// <summary>
    /// First-person multitool presentation. The prefab is parented to the view
    /// camera, so the model is visible in the player's hand and never rendered
    /// as a world pickup. Condition is shown by tinting the tool's condition
    /// indicator and by the service's condition band.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MultitoolView : MonoBehaviour
    {
        [Header("Model")]
        [SerializeField] private GameObject modelRoot;
        [SerializeField] private Transform toolPivot;
        [SerializeField] private Renderer[] conditionRenderers;
        [SerializeField] private Renderer conditionLight;

        [Header("Pose")]
        [SerializeField] private Vector3 restPosition = new Vector3(0.30f, -0.24f, 0.46f);
        [SerializeField] private Vector3 restEuler = new Vector3(4f, -18f, -6f);
        [SerializeField] private float animationSeconds = 0.22f;

        private float animationTime;
        private MultitoolFunction lastPlayed;
        private MultitoolFunction selectedFunction;
        private Color conditionColor = Color.green;
        private MaterialPropertyBlock propertyBlock;

        public bool Visible => modelRoot != null && modelRoot.activeSelf;
        public MultitoolFunction LastPlayedFunction => lastPlayed;
        public MultitoolFunction SelectedFunction => selectedFunction;
        public bool IsAnimating => animationTime > 0f;
        public Color ConditionColor => conditionColor;

        private void Awake()
        {
            if (modelRoot == null) modelRoot = gameObject;
            if (toolPivot == null) toolPivot = transform;
            propertyBlock = new MaterialPropertyBlock();
            ApplyPose(0f);
        }

        private void Update()
        {
            if (animationTime <= 0f) return;
            animationTime = Mathf.Max(0f, animationTime - Time.deltaTime);
            float t = animationSeconds > 0f ? 1f - animationTime / animationSeconds : 1f;
            ApplyPose(Mathf.Sin(t * Mathf.PI));
            if (animationTime <= 0f) ApplyPose(0f);
        }

        public void SetVisible(bool visible)
        {
            if (modelRoot != null) modelRoot.SetActive(visible);
        }

        public void SetCondition(float condition)
        {
            float fraction = Mathf.Clamp01(condition / MultitoolService.MaximumCondition);
            if (fraction <= 0f) conditionColor = new Color(0.72f, 0.16f, 0.12f);
            else if (fraction <= 0.35f) conditionColor = new Color(0.92f, 0.35f, 0.18f);
            else if (fraction <= 0.70f) conditionColor = new Color(0.93f, 0.72f, 0.36f);
            else conditionColor = new Color(0.45f, 0.78f, 0.48f);

            if (propertyBlock == null) propertyBlock = new MaterialPropertyBlock();
            if (conditionLight != null)
            {
                conditionLight.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor("_BaseColor", conditionColor);
                propertyBlock.SetColor("_Color", conditionColor);
                conditionLight.SetPropertyBlock(propertyBlock);
            }
            if (conditionRenderers != null)
            {
                for (int i = 0; i < conditionRenderers.Length; i++)
                {
                    Renderer renderer = conditionRenderers[i];
                    if (renderer == null) continue;
                    renderer.GetPropertyBlock(propertyBlock);
                    propertyBlock.SetColor("_BaseColor", conditionColor);
                    propertyBlock.SetColor("_Color", conditionColor);
                    renderer.SetPropertyBlock(propertyBlock);
                }
            }
        }

        public void SetSelectedFunction(MultitoolFunction function)
        {
            selectedFunction = function;
            if (toolPivot == null) return;
            float roll = function == MultitoolFunction.Pry ? -6f :
                function == MultitoolFunction.Cut ? 0f : 6f;
            Vector3 euler = restEuler;
            euler.z += roll;
            toolPivot.localRotation = Quaternion.Euler(euler);
        }

        public void Play(MultitoolFunction function)
        {
            lastPlayed = function;
            animationTime = animationSeconds;
            ApplyPose(0f);
        }

        public void ConfigureForTests(GameObject root, Transform pivot,
            Renderer indicator = null)
        {
            modelRoot = root;
            toolPivot = pivot != null ? pivot : transform;
            conditionLight = indicator;
            propertyBlock = new MaterialPropertyBlock();
            ApplyPose(0f);
        }

        private void ApplyPose(float phase)
        {
            if (toolPivot == null) return;
            float swing = phase * (lastPlayed == MultitoolFunction.Pry ? 34f :
                lastPlayed == MultitoolFunction.Cut ? 22f : 16f);
            toolPivot.localPosition = restPosition + new Vector3(0f, 0f, -swing * 0.0015f);
            toolPivot.localRotation = Quaternion.Euler(restEuler + new Vector3(swing, 0f, 0f));
        }
    }
}
