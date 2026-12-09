using UnityEngine;

namespace LastSignal.World
{
    /// <summary>
    /// Cheap animated ocean: scrolls the surface maps, bobs the plane slightly
    /// and keeps the water centred on the camera so the horizon never ends.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OceanSurface : MonoBehaviour
    {
        [SerializeField] private Renderer surface;
        [SerializeField] private float scrollSpeed = 0.012f;
        [SerializeField] private float scrollSpeedSecondary = -0.008f;
        [SerializeField] private float waveHeight = 0.035f;
        [SerializeField] private float waveFrequency = 0.35f;
        [SerializeField] private bool followCamera = true;
        [SerializeField] private Vector2 followOffset = Vector2.zero;

        private MaterialPropertyBlock block;
        private float baseHeight;
        private Transform follow;

        private void Awake()
        {
            if (surface == null) surface = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
            baseHeight = transform.position.y;
            if (followCamera && Camera.main != null) follow = Camera.main.transform;
        }

        private void Update()
        {
            if (surface == null) return;

            float t = Time.time;
            Vector2 primary = new Vector2(t * scrollSpeed, t * scrollSpeed * 0.6f);
            Vector2 secondary = new Vector2(t * scrollSpeedSecondary, t * scrollSpeed * 0.35f);
            surface.GetPropertyBlock(block);
            block.SetVector("_BaseMap_ST", new Vector4(170f, 170f, primary.x, primary.y));
            block.SetVector("_NormalMap_ST", new Vector4(110f, 110f, secondary.x, secondary.y));
            block.SetVector("_BumpMap_ST", new Vector4(110f, 110f, secondary.x, secondary.y));
            surface.SetPropertyBlock(block);

            var position = transform.position;
            position.y = baseHeight + Mathf.Sin(t * waveFrequency) * waveHeight;
            if (follow != null)
            {
                position.x = follow.position.x + followOffset.x;
                position.z = follow.position.z + followOffset.y;
            }
            transform.position = position;
        }

        public void Configure(Renderer waterSurface, float height, bool follow)
        {
            surface = waterSurface;
            baseHeight = height;
            followCamera = follow;
            if (followCamera && Camera.main != null) follow = Camera.main.transform;
        }
    }
}
