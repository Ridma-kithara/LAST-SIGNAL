using UnityEngine;

namespace LastSignal.Interaction
{
    /// <summary>
    /// Small world-space affordance drawn above the current interaction target.
    /// A looping line circle reads clearly against foliage and rock without any
    /// screen-space overlay work or custom shaders.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InteractionMarker : MonoBehaviour
    {
        [SerializeField] private Color color = new Color(0.96f, 0.76f, 0.38f, 0.95f);
        [SerializeField, Min(0.05f)] private float radius = 0.22f;
        [SerializeField] private float heightOffset = 0.32f;
        [SerializeField] private float spinDegreesPerSecond = 55f;
        [SerializeField] private int segments = 24;

        private LineRenderer line;

        public bool IsVisible => line != null && line.enabled;

        private void Awake() => EnsureLine();

        private void EnsureLine()
        {
            if (line != null) return;
            line = GetComponent<LineRenderer>();
            if (line == null) line = gameObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = Mathf.Max(8, segments);
            line.widthMultiplier = 0.022f;
            line.numCapVertices = 2;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.textureMode = LineTextureMode.Stretch;
            Material marker = CreateMaterial();
            line.material = marker;
            if (marker == null) line.enabled = false;
            line.startColor = color;
            line.endColor = color;

            for (int i = 0; i < line.positionCount; i++)
            {
                float angle = i / (float)line.positionCount * Mathf.PI * 2f;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius,
                    Mathf.Sin(angle) * radius * 0.35f, 0f));
            }

            line.enabled = false;
        }

        private static Material CreateMaterial()
        {
            // A shader asset in Resources is always shipped, whereas Shader.Find
            // can return null in a player build once URP variants are stripped.
            Shader shader = Resources.Load<Shader>("Shaders/InteractionMarker");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null)
            {
                Debug.LogWarning("[INTERACTION] Marker shader missing; ring disabled.");
                return null;
            }
            var material = new Material(shader) { name = "MAT_InteractionMarker" };
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", Color.white);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", Color.white);
            material.renderQueue = 3100;
            return material;
        }

        /// <summary>Points the marker at an interaction target, or hides it.</summary>
        public void SetTarget(IInteractable target)
        {
            EnsureLine();
            if (target == null || target.InteractionTransform == null)
            {
                line.enabled = false;
                return;
            }

            Transform anchor = target.InteractionTransform;
            line.enabled = true;
            transform.position = anchor.position + Vector3.up * heightOffset;

            // Make the ring face the active camera so it reads as a halo.
            Camera camera = Camera.main;
            if (camera != null)
                transform.rotation = Quaternion.LookRotation(
                    transform.position - camera.transform.position, Vector3.up);
            else
                transform.rotation = Quaternion.identity;
        }

        private void Update()
        {
            if (line != null && line.enabled)
                transform.Rotate(Vector3.forward, spinDegreesPerSecond * Time.deltaTime,
                    Space.Self);
        }
    }
}
