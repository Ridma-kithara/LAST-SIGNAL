using LastSignal.Survival;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.UI
{
    /// <summary>
    /// Shows the D23 Field Cutter on the player rig once the item is in the
    /// inventory. Equip and unequip use an animated scale/offset transition, so
    /// the tool has a real presentation path even though the Blender asset is a
    /// static mesh. If the hand anchor is unavailable the view attaches to the
    /// active camera rather than disappearing.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D23EquipmentView : MonoBehaviour
    {
        public const string ItemId = "field_cutter";
        public const string PrefabPath = "D23/Props/PROP_FieldCutter";

        public bool Equipped { get; private set; }
        public bool IsSwinging => swingTime >= 0f;
        public int SwingCount { get; private set; }
        public GameObject Model => model;
        public string AnchorName => anchor != null ? anchor.name : "";

        private PlayerInventory inventory;
        private Transform anchor;
        private GameObject model;
        private float blend;
        private bool wants;
        private float nextSearch;
        private Vector3 restPosition;
        private Quaternion restRotation = Quaternion.identity;
        private float swingTime = -1f;

        /// <summary>Starts a real cutting swing on the equipped tool. The
        /// built-player test calls this hook; gameplay input calls it too.</summary>
        public void TriggerCut()
        {
            if (!Equipped) return;
            swingTime = 0f;
            SwingCount++;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            var host = new GameObject("SYSTEM_D23_Equipment");
            DontDestroyOnLoad(host);
            host.AddComponent<D23EquipmentView>();
        }

        private void Update()
        {
            if (!SceneManager.GetActiveScene().name.StartsWith("Island_"))
            {
                if (model != null) model.SetActive(false);
                return;
            }

            if (inventory == null) inventory = FindAnyObjectByType<PlayerInventory>();
            if (inventory == null) return;
            wants = inventory.Has(ItemId);

            if (model == null && wants) Create();
            if (model == null) return;

            if (anchor == null && Time.time >= nextSearch)
            {
                nextSearch = Time.time + 0.5f;
                ResolveAnchor();
            }
            if (anchor != null && model.transform.parent != anchor)
            {
                model.transform.SetParent(anchor, false);
                ApplyPose();
            }

            float speed = 4.2f;
            blend = Mathf.MoveTowards(blend, wants ? 1f : 0f,
                Time.deltaTime * speed);
            bool visible = blend > 0.001f;
            if (model.activeSelf != visible) model.SetActive(visible);
            float scale = Mathf.SmoothStep(0.001f, 1f, blend) * 0.92f;
            model.transform.localScale = Vector3.one * scale;
            Equipped = wants && blend > 0.85f;

            if (Equipped && Input.GetButtonDown("Fire1")) TriggerCut();
            Animate();
        }

        private void Animate()
        {
            if (model == null) return;
            if (swingTime >= 0f)
            {
                swingTime += Time.deltaTime;
                float t = Mathf.Clamp01(swingTime / 0.38f);
                float angle = Mathf.Sin(t * Mathf.PI) * 44f;
                model.transform.localRotation = restRotation *
                    Quaternion.Euler(angle, 0f, -angle * 0.4f);
                model.transform.localPosition = restPosition +
                    new Vector3(0f, -Mathf.Sin(t * Mathf.PI) * 0.04f, 0f);
                if (t >= 1f)
                {
                    swingTime = -1f;
                    model.transform.localRotation = restRotation;
                    model.transform.localPosition = restPosition;
                }
            }
            else if (Equipped)
            {
                float sway = Mathf.Sin(Time.time * 1.7f) * 0.8f;
                model.transform.localRotation = restRotation *
                    Quaternion.Euler(sway, 0f, sway * 0.6f);
            }
        }

        private void Create()
        {
            GameObject prefab = Resources.Load<GameObject>(PrefabPath);
            if (prefab == null)
            {
                Debug.LogWarning("[D23] Field Cutter prefab missing at " + PrefabPath);
                return;
            }
            model = Instantiate(prefab);
            model.name = "D23_Equipped_FieldCutter";
            foreach (Collider collider in model.GetComponentsInChildren<Collider>(true))
                collider.enabled = false;
            ResolveAnchor();
            if (anchor != null) model.transform.SetParent(anchor, false);
            ApplyPose();
            model.transform.localScale = Vector3.one * 0.001f;
            blend = 0f;
        }

        private void ResolveAnchor()
        {
            Transform hand = null;
            foreach (Transform candidate in
                     FindObjectsByType<Transform>())
            {
                if (candidate.name == "GRIP_RightHand" ||
                    candidate.name == "HandR")
                {
                    hand = candidate;
                    break;
                }
            }
            if (hand != null) anchor = hand;
            else if (Camera.main != null) anchor = Camera.main.transform;
        }

        private void ApplyPose()
        {
            if (model == null || anchor == null) return;
            restPosition = anchor.name.StartsWith("GRIP")
                ? new Vector3(0f, 0f, 0.03f)
                : new Vector3(0.26f, -0.22f, 0.46f);
            restRotation = anchor.name.StartsWith("GRIP")
                ? Quaternion.Euler(-8f, 88f, 0f)
                : Quaternion.Euler(6f, -22f, -8f);
            model.transform.localPosition = restPosition;
            model.transform.localRotation = restRotation;
        }
    }
}
