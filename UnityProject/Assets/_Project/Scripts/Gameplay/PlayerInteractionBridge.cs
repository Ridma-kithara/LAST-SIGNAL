using System.Collections.Generic;
using LastSignal.Core;
using UnityEngine;

namespace LastSignal.Interaction
{
    /// <summary>
    /// Connects the input-agnostic <see cref="InteractionSensor"/> to the Phase 4
    /// player: reads interact/cycle keys, drives the prompt HUD and world marker,
    /// owns the carry anchor and reports feedback for every interaction.
    /// </summary>
    [RequireComponent(typeof(InteractionSensor))]
    [DisallowMultipleComponent]
    public sealed class PlayerInteractionBridge : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private InteractionSensor sensor;
        [SerializeField] private MonoBehaviour hudSource;
        [SerializeField] private InteractionMarker marker;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform carryAnchor;
        [SerializeField] private Transform sensorOrigin;

        [Header("Input")]
        [SerializeField] private bool readPlayerInput = true;
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private KeyCode cycleKey = KeyCode.Q;
        [SerializeField] private KeyCode cycleBackKey = KeyCode.Tab;

        [Header("Carry")]
        [SerializeField] private Vector3 carryAnchorLocal = new Vector3(0f, 1.02f, 0.68f);

        private readonly Dictionary<string, string> feedback = new Dictionary<string, string>
        {
            { "lift crate", "Crate lifted — carry it to a stack." },
            { "place crate", "Crate placed." },
            { "splice cable", "Cable spliced — the splice kit was consumed." },
        };

        public InteractionSensor Sensor => sensor;
        public IInteractionHud Hud => hudSource as IInteractionHud;
        public InteractionMarker Marker => marker;
        public Transform CameraTransform => cameraTransform;
        public Transform CarryAnchor => carryAnchor;
        public CarryableCrate CarriedCrate { get; private set; }
        public IInteractable Current => sensor != null ? sensor.Current : null;
        public string LastInteractedName { get; private set; } = string.Empty;

        /// <summary>Ray used to aim crate placement from the shoulder.</summary>
        public Ray PlacementRay
        {
            get
            {
                Transform reference = cameraTransform != null ? cameraTransform : transform;
                Vector3 origin = transform.position + Vector3.up * 1.45f;
                return new Ray(origin, reference.forward);
            }
        }

        private void Awake()
        {
            if (sensor == null) sensor = GetComponent<InteractionSensor>();
            if (hudSource == null)
            {
                MonoBehaviour[] local = GetComponentsInChildren<MonoBehaviour>(true);
                for (int i = 0; i < local.Length; i++)
                {
                    if (local[i] is IInteractionHud)
                    {
                        hudSource = local[i];
                        break;
                    }
                }
            }
            if (hudSource == null)
            {
                MonoBehaviour[] all = Object.FindObjectsByType<MonoBehaviour>();
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] is IInteractionHud)
                    {
                        hudSource = all[i];
                        break;
                    }
                }
            }
            if (marker == null) marker = GetComponentInChildren<InteractionMarker>(true);
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;

            if (carryAnchor == null)
            {
                var anchor = new GameObject("CarryAnchor");
                anchor.transform.SetParent(transform, false);
                anchor.transform.localPosition = carryAnchorLocal;
                carryAnchor = anchor.transform;
            }
            if (sensorOrigin == null) sensorOrigin = carryAnchor;
        }

        private void Update()
        {
            // Keep the sensing/carry frame aligned to where the camera looks, so
            // targeting and held props follow the view rather than the body.
            if (sensorOrigin != null && cameraTransform != null)
            {
                float yaw = cameraTransform.eulerAngles.y;
                sensorOrigin.rotation = Quaternion.Euler(0f, yaw, 0f);
            }

            IInteractionHud hud = Hud;
            if (hud != null && Current != null) hud.SetPrompt(Current.GetPrompt().Text, true);
            else if (hud != null) hud.SetPrompt(string.Empty, false);

            if (marker != null) marker.SetTarget(Current);

            if (!readPlayerInput) return;

            if (Input.GetKeyDown(cycleKey)) sensor.CycleTarget(1);
            if (Input.GetKeyDown(cycleBackKey)) sensor.CycleTarget(-1);
            if (Input.GetKeyDown(interactKey)) Interact();
        }

        /// <summary>Runs the current interaction and shows feedback.</summary>
        public bool Interact()
        {
            IInteractable target = Current;
            if (target == null)
            {
                Hud?.ShowToast("Nothing in reach.");
                AudioCue.Ui("Error");
                return false;
            }

            InteractionPrompt prompt = target.GetPrompt();
            string key = prompt.Text.ToLowerInvariant();
            bool succeeded = sensor.TryInteract(gameObject);
            if (!succeeded)
            {
                Hud?.ShowToast("Cannot use " + prompt.TargetName + " right now.");
                AudioCue.Ui("Error");
                return false;
            }

            string cue = key.Contains("crate") ? "Crate"
                : key.Contains("door") ? "Door"
                : key.Contains("station") || key.Contains("radio") ? "Station"
                : key.Contains("craft") || key.Contains("splice") ? "Craft"
                : key.Contains("lift") || key.Contains("pick") ||
                  key.Contains("take") ? "Pickup"
                : "Interact";
            AudioCue.Foley(cue, 0.65f);

            LastInteractedName = prompt.TargetName;
            string message = feedback.TryGetValue(key, out string custom) ? custom : prompt.Text;
            Hud?.ShowToast(message);
            Refresh();
            return true;
        }

        /// <summary>Re-scans immediately and updates HUD state after a change.</summary>
        public void Refresh()
        {
            if (sensor != null) sensor.Scan();
            IInteractionHud hud = Hud;
            if (hud != null)
                hud.SetPrompt(Current != null ? Current.GetPrompt().Text : string.Empty,
                    Current != null);
            if (marker != null) marker.SetTarget(Current);

            if (hud == null) return;
            if (CarriedCrate != null)
                hud.SetState("Carrying: " + CarriedCrate.TargetName +
                             "   |   E place   |   Shift sprint");
            else
                hud.SetState("Clearing the island relay   |   E interact   |   Q cycle");
        }

        /// <summary>Claims the single carry slot for a crate.</summary>
        public bool TryBeginCarry(CarryableCrate crate)
        {
            if (crate == null) return false;
            if (CarriedCrate != null && CarriedCrate != crate) return false;
            CarriedCrate = crate;
            crate.PickUp(this);
            Refresh();
            return true;
        }

        /// <summary>Frees the carry slot after a placement.</summary>
        public void ReleaseCarry(CarryableCrate crate)
        {
            if (crate != null && crate.IsCarried) crate.ReleaseFromCarry();
            if (CarriedCrate == crate) CarriedCrate = null;
            Refresh();
        }

        /// <summary>Configures the bridge from editor setup or tests.</summary>
        public void Configure(InteractionSensor newSensor, MonoBehaviour newHud,
            InteractionMarker newMarker, Transform camera, Transform anchor = null)
        {
            sensor = newSensor;
            hudSource = newHud;
            marker = newMarker;
            cameraTransform = camera;
            if (anchor != null)
            {
                carryAnchor = anchor;
                sensorOrigin = anchor;
            }
        }

        public bool ReadPlayerInput
        {
            get => readPlayerInput;
            set => readPlayerInput = value;
        }
    }
}
