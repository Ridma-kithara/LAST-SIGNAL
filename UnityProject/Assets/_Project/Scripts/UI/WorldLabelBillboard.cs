using UnityEngine;

namespace LastSignal.UI
{
    /// <summary>
    /// Keeps a world-space TextMesh label readable from any approach angle.
    /// Station and save-point labels were fixed at a single 180° rotation, so
    /// half the approaches read the text mirrored. This turns the plaque to
    /// face the active camera without changing any gameplay data.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldLabelBillboard : MonoBehaviour
    {
        private Camera view;

        private void LateUpdate()
        {
            if (view == null) view = Camera.main;
            if (view == null) return;
            Vector3 toCamera = view.transform.position - transform.position;
            toCamera.y = 0f;
            if (toCamera.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.LookRotation(-toCamera.normalized, Vector3.up);
        }
    }
}
