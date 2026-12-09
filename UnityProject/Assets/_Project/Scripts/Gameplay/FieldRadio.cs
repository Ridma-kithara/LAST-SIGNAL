using UnityEngine;

namespace LastSignal.Interaction
{
    /// <summary>
    /// Original field receiver used as relay-station set dressing. Interaction is
    /// limited to toggling standby power; it does not invent story events,
    /// transmissions or radio-standard behaviour. The display uses a per-renderer
    /// property block so shared materials are never mutated.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FieldRadio : InteractableBase
    {
        [SerializeField] private bool powered = true;
        [SerializeField] private Renderer[] displayRenderers;

        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private MaterialPropertyBlock block;

        public bool Powered => powered;

        private void Awake()
        {
            Cache();
            ApplyDisplay();
        }

        private void Cache()
        {
            if (block == null) block = new MaterialPropertyBlock();
            if (displayRenderers != null && displayRenderers.Length > 0) return;

            var found = new System.Collections.Generic.List<Renderer>();
            foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true))
            {
                foreach (Material material in renderer.sharedMaterials)
                {
                    if (material != null && material.name.Contains("DisplayInk"))
                    {
                        found.Add(renderer);
                        break;
                    }
                }
            }
            displayRenderers = found.ToArray();
        }

        protected override void OnInteract(GameObject interactor)
        {
            powered = !powered;
            ApplyDisplay();

            var bridge = interactor.GetComponent<PlayerInteractionBridge>();
            if (bridge == null) bridge = interactor.GetComponentInParent<PlayerInteractionBridge>();
            bridge?.Hud?.ShowToast(powered
                ? "Relay receiver powered. Carrier static only."
                : "Relay receiver on standby.");
        }

        private void ApplyDisplay()
        {
            if (displayRenderers == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            Color on = new Color(0.42f, 1f, 0.58f) * 8f;
            Color off = new Color(0.02f, 0.05f, 0.03f);
            foreach (Renderer renderer in displayRenderers)
            {
                if (renderer == null) continue;
                renderer.GetPropertyBlock(block);
                block.SetColor(EmissionColor, powered ? on : off);
                renderer.SetPropertyBlock(block);
            }
        }

        public void SetPowered(bool value)
        {
            powered = value;
            ApplyDisplay();
        }
    }
}
