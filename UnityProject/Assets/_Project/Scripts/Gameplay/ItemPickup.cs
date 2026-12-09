using System;
using System.Collections.Generic;
using LastSignal.Interaction;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastSignal.Survival
{
    /// <summary>
    /// A world item that can be collected with the existing interaction sensor.
    /// Dropped items use the same component, so pickup, save state and prompt
    /// behaviour are identical for authored and player-created items.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ItemPickup : InteractableBase
    {
        private static readonly Dictionary<string, Material> materials =
            new Dictionary<string, Material>(StringComparer.Ordinal);

        [SerializeField] private string pickupId = "";
        [SerializeField] private string itemId = "";
        [SerializeField, Min(1)] private int amount = 1;
        [SerializeField] private bool spin = true;
        [SerializeField] private Transform visual;

        private Vector3 basePosition;
        private float phase;

        public string PickupId => pickupId;
        public string ItemId => itemId;
        public int Amount => amount;

        private void Awake()
        {
            if (string.IsNullOrEmpty(pickupId)) pickupId = BuildId(itemId, transform.position);
            basePosition = transform.position;
            phase = Mathf.Abs(transform.position.x * 0.7f + transform.position.z * 0.3f);
            if (visual == null && transform.childCount == 0) spin = false;
            if (visual == null && transform.childCount > 0) visual = transform.GetChild(0);
        }

        private void Update()
        {
            if (!spin || visual == null) return;
            visual.Rotate(Vector3.up, 34f * Time.deltaTime, Space.World);
            visual.localPosition = new Vector3(visual.localPosition.x,
                Mathf.Sin(Time.time * 2.1f + phase) * 0.035f, visual.localPosition.z);
        }

        protected override void OnInteract(GameObject interactor)
        {
            PlayerInventory inventory = interactor.GetComponent<PlayerInventory>();
            if (inventory == null) inventory = interactor.GetComponentInParent<PlayerInventory>();
            if (inventory == null || !inventory.TryAdd(itemId, amount))
            {
                GameNotifications.Show("Pack is full.");
                return;
            }

            ItemDefinition item = Phase6Content.GetItem(itemId);
            GameNotifications.Show("Recovered " + (item != null ? item.displayName : itemId) +
                                   (amount > 1 ? " x" + amount : "") + ".");

            // Evidence items are readable on pickup. This is what completes the
            // M1 "read the aircraft safety card" optional beat without adding a
            // second, duplicate card object.
            if (item != null && item.questItem && !string.IsNullOrEmpty(item.description))
            {
                JournalService journal = UnityEngine.Object.FindAnyObjectByType<JournalService>();
                if (journal != null)
                    journal.DiscoverLore(itemId, item.displayName, item.description);
                MissionService missions = UnityEngine.Object.FindAnyObjectByType<MissionService>();
                if (missions != null) missions.NotifyEvent("lore:" + itemId);
            }

            Available = false;
            Destroy(gameObject);
            Phase6SaveController save = UnityEngine.Object.FindAnyObjectByType<Phase6SaveController>();
            if (save != null) save.RequestAutoSave();
        }

        /// <summary>Creates a collectable at runtime (drop, quest placement, test).</summary>
        public static ItemPickup Spawn(string id, int count, Vector3 position,
            Transform parent = null, bool runtimeVisual = true)
        {
            var go = new GameObject("PICKUP_" + id);
            go.transform.SetParent(parent, false);
            go.transform.position = position;

            // The interaction sensor discovers targets through colliders. The
            // pickup trigger is deliberately small so it never blocks walking.
            var collider = go.AddComponent<SphereCollider>();
            collider.center = new Vector3(0f, 0.22f, 0f);
            collider.radius = 0.48f;
            collider.isTrigger = true;

            var pickup = go.AddComponent<ItemPickup>();
            pickup.pickupId = BuildId(id, position);
            pickup.itemId = id;
            pickup.amount = Mathf.Max(1, count);
            ItemDefinition item = Phase6Content.GetItem(id);
            pickup.Configure(item != null ? item.displayName : id, "Recover", 2.4f, 0f, 3);

            if (runtimeVisual) BuildVisual(go.transform, item);
            return pickup;
        }

        private static string BuildId(string id, Vector3 position)
        {
            return "PU_" + (string.IsNullOrEmpty(id) ? "item" : id) + "_" +
                   Mathf.RoundToInt(position.x * 10f) + "_" +
                   Mathf.RoundToInt(position.y * 10f) + "_" +
                   Mathf.RoundToInt(position.z * 10f);
        }

        /// <summary>Builds a compact, readable world token for an item.</summary>
        private static void BuildVisual(Transform root, ItemDefinition item)
        {
            var group = new GameObject("Visual").transform;
            group.SetParent(root, false);
            group.localPosition = Vector3.zero;

            Color color = item != null ? item.iconColor : new Color(0.9f, 0.75f, 0.35f);
            if (item == null)
            {
                AddPart(group, PrimitiveType.Cube, new Vector3(0.26f, 0.18f, 0.34f),
                    new Vector3(0f, 0.16f, 0f), color);
                return;
            }

            switch (item.category)
            {
                case ItemCategory.Medical:
                    AddPart(group, PrimitiveType.Cube, new Vector3(0.34f, 0.16f, 0.24f),
                        new Vector3(0f, 0.14f, 0f), color);
                    AddPart(group, PrimitiveType.Cube, new Vector3(0.20f, 0.02f, 0.055f),
                        new Vector3(0f, 0.225f, 0f), new Color(0.75f, 0.10f, 0.08f));
                    AddPart(group, PrimitiveType.Cube, new Vector3(0.055f, 0.02f, 0.16f),
                        new Vector3(0f, 0.225f, 0f), new Color(0.75f, 0.10f, 0.08f));
                    break;
                case ItemCategory.Water:
                    AddPart(group, PrimitiveType.Cylinder, new Vector3(0.16f, 0.18f, 0.16f),
                        new Vector3(0f, 0.18f, 0f), color);
                    AddPart(group, PrimitiveType.Cylinder, new Vector3(0.07f, 0.035f, 0.07f),
                        new Vector3(0f, 0.37f, 0f), new Color(0.35f, 0.37f, 0.36f));
                    break;
                case ItemCategory.Food:
                    AddPart(group, PrimitiveType.Sphere, new Vector3(0.22f, 0.18f, 0.22f),
                        new Vector3(0f, 0.13f, 0f), color);
                    break;
                case ItemCategory.Light:
                    AddPart(group, PrimitiveType.Cylinder, new Vector3(0.10f, 0.20f, 0.10f),
                        new Vector3(0f, 0.16f, 0f), color);
                    AddPart(group, PrimitiveType.Cylinder, new Vector3(0.13f, 0.03f, 0.13f),
                        new Vector3(0f, 0.38f, 0f), new Color(0.2f, 0.2f, 0.2f));
                    break;
                case ItemCategory.Tool:
                    AddPart(group, PrimitiveType.Cube, new Vector3(0.36f, 0.09f, 0.16f),
                        new Vector3(0f, 0.12f, 0f), color);
                    AddPart(group, PrimitiveType.Cube, new Vector3(0.08f, 0.20f, 0.08f),
                        new Vector3(0.12f, 0.20f, 0f), color);
                    break;
                case ItemCategory.Quest:
                    AddPart(group, PrimitiveType.Cube, new Vector3(0.30f, 0.07f, 0.40f),
                        new Vector3(0f, 0.15f, 0f), color, emissive: true);
                    break;
                default:
                    if (item.id == "timber")
                    {
                        AddPart(group, PrimitiveType.Cylinder, new Vector3(0.10f, 0.30f, 0.10f),
                            new Vector3(-0.06f, 0.16f, 0f), color, rotation: Quaternion.Euler(0f, 0f, 78f));
                        AddPart(group, PrimitiveType.Cylinder, new Vector3(0.08f, 0.28f, 0.08f),
                            new Vector3(0.06f, 0.15f, 0.04f), color, rotation: Quaternion.Euler(0f, 0f, 102f));
                    }
                    else if (item.id == "cloth" || item.id == "cordage")
                    {
                        AddPart(group, PrimitiveType.Cube, new Vector3(0.30f, 0.10f, 0.26f),
                            new Vector3(0f, 0.12f, 0f), color);
                        AddPart(group, PrimitiveType.Cube, new Vector3(0.27f, 0.08f, 0.23f),
                            new Vector3(0.02f, 0.20f, 0.01f), color * 1.08f);
                    }
                    else if (item.id == "charcoal" || item.id == "sand" ||
                             item.id == "container")
                    {
                        AddPart(group, PrimitiveType.Cube, new Vector3(0.30f, 0.22f, 0.30f),
                            new Vector3(0f, 0.16f, 0f), color);
                        AddPart(group, PrimitiveType.Cube, new Vector3(0.32f, 0.04f, 0.32f),
                            new Vector3(0f, 0.29f, 0f), color * 0.78f);
                    }
                    else
                    {
                        AddPart(group, PrimitiveType.Cube, new Vector3(0.30f, 0.14f, 0.24f),
                            new Vector3(0f, 0.12f, 0f), color);
                    }
                    break;
            }

            if (item.id == "tidewatch" || item.id == "camp_map" ||
                item.id == "safety_card" || item.id == "flight_log")
            {
                var glow = group.gameObject.AddComponent<Light>();
                glow.type = LightType.Point;
                glow.color = color;
                glow.range = 2.2f;
                glow.intensity = 0.35f;
                glow.shadows = LightShadows.None;
            }
        }

        private static void AddPart(Transform parent, PrimitiveType type, Vector3 scale,
            Vector3 position, Color color, bool emissive = false,
            Quaternion? rotation = null)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = "Part";
            part.transform.SetParent(parent, false);
            part.transform.localScale = scale;
            part.transform.localPosition = position;
            if (rotation.HasValue) part.transform.localRotation = rotation.Value;
            var collider = part.GetComponent<Collider>();
            if (collider != null) UnityEngine.Object.Destroy(collider);

            string key = type + "_" + ColorUtility.ToHtmlStringRGB(color) +
                         (emissive ? "_E" : "");
            if (!materials.TryGetValue(key, out Material material) || material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader) { name = "MAT_PickupPart" };
                material.color = color;
                material.SetFloat("_Smoothness", 0.36f);
                if (emissive)
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", color * 0.8f);
                }
                materials[key] = material;
            }
            var renderer = part.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.On;
            renderer.receiveShadows = true;
        }

        public void ConfigurePickup(string id, int count)
        {
            itemId = id;
            amount = Mathf.Max(1, count);
            ItemDefinition item = Phase6Content.GetItem(id);
            Configure(item != null ? item.displayName : id, "Recover", 2.4f, 0f, 3);
        }

        // ------------------------------------------------------------- save state

        public static List<ItemPickupState> CaptureAll()
        {
            var states = new List<ItemPickupState>();
            ItemPickup[] pickups = UnityEngine.Object.FindObjectsByType<ItemPickup>();
            for (int i = 0; i < pickups.Length; i++)
            {
                ItemPickup pickup = pickups[i];
                if (pickup == null || !pickup.Available || !pickup.gameObject.activeInHierarchy)
                    continue;
                Vector3 position = pickup.transform.position;
                states.Add(new ItemPickupState
                {
                    id = pickup.pickupId,
                    itemId = pickup.itemId,
                    amount = pickup.amount,
                    x = position.x,
                    y = position.y,
                    z = position.z,
                    yaw = pickup.transform.eulerAngles.y
                });
            }
            return states;
        }

        /// <summary>
        /// Replaces the authored and dropped pickups with the saved set. Called
        /// after scene Awake so the builder's authored pickups exist first.
        /// </summary>
        public static void RestoreAll(List<ItemPickupState> states)
        {
            ItemPickup[] existing = UnityEngine.Object.FindObjectsByType<ItemPickup>();
            for (int i = 0; i < existing.Length; i++)
                if (existing[i] != null) UnityEngine.Object.Destroy(existing[i].gameObject);
            if (states == null) return;

            for (int i = 0; i < states.Count; i++)
            {
                ItemPickupState state = states[i];
                if (state == null || string.IsNullOrEmpty(state.itemId)) continue;
                ItemPickup pickup = Spawn(state.itemId, Mathf.Max(1, state.amount),
                    new Vector3(state.x, state.y, state.z));
                if (!string.IsNullOrEmpty(state.id)) pickup.pickupId = state.id;
                pickup.transform.rotation = Quaternion.Euler(0f, state.yaw, 0f);
            }
        }
    }
}
