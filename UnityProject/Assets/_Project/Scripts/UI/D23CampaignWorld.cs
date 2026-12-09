using System.Collections.Generic;
using System.Linq;
using LastSignal.Core;
using LastSignal.Data;
using LastSignal.Gameplay;
using LastSignal.Survival;
using LastSignal.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.UI
{
    /// <summary>
    /// D23 campaign host. The Phase 6 island scene is a binary authored scene, so
    /// the Act II-V mission set pieces are installed at load time instead of by
    /// rewriting the scene. Stations are created for the active mission only and
    /// removed when it ends, so the island never carries 190 simultaneous
    /// interactables.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D23CampaignBootstrap : MonoBehaviour
    {
        private const string IslandScene = "Island_Phase6";

        public static D23CampaignBootstrap Instance { get; private set; }
        public D23CampaignWorld World { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_D23Campaign");
            DontDestroyOnLoad(host);
            host.AddComponent<D23CampaignBootstrap>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
            EnsureWorld();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (Instance == this) Instance = null;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureWorld();
        }

        private void EnsureWorld()
        {
            if (SceneManager.GetActiveScene().name != IslandScene)
            {
                if (World != null) Destroy(World.gameObject);
                World = null;
                return;
            }
            if (World != null) return;
            var host = new GameObject("D23_CampaignWorld");
            World = host.AddComponent<D23CampaignWorld>();
        }
    }

    [DisallowMultipleComponent]
    public sealed class D23CampaignWorld : MonoBehaviour
    {
        private static readonly Color ActTwo = new Color(0.32f, 0.62f, 0.42f);
        private static readonly Color ActThree = new Color(0.34f, 0.54f, 0.72f);
        private static readonly Color ActFour = new Color(0.66f, 0.48f, 0.26f);
        private static readonly Color ActFive = new Color(0.74f, 0.30f, 0.28f);

        // Canonical region anchors inside the 260 m playable slice. Every site
        // is sampled onto IslandLayout.Height at build time.
        private static readonly Dictionary<string, Vector2> Anchors =
            new Dictionary<string, Vector2>
            {
                { "wreck_coast", new Vector2(0f, -82f) },
                { "tideline_camp", new Vector2(0f, -58f) },
                { "greenroof_jungle", new Vector2(-72f, 6f) },
                { "silverfall_dam", new Vector2(70f, 26f) },
                { "meridian_annex", new Vector2(52f, -34f) },
                { "wreck_harbor", new Vector2(-58f, -44f) },
                { "the_hollows", new Vector2(-44f, 54f) },
                { "cinder_ridge", new Vector2(54f, 54f) },
                { "lumen_station", new Vector2(4f, 50f) },
                { "cormorant_tower", new Vector2(0f, 78f) }
            };

        private static readonly Dictionary<string, string> ItemProp =
            new Dictionary<string, string>
            {
                { "field_cutter", "PROP_FieldCutter" },
                { "cutter_battery", "PROP_CutterBattery" },
                { "solvent", "PROP_SolventCan" },
                { "power_regulator", "PROP_PowerRegulator" },
                { "final_amplifier_tetrode", "PROP_FinalAmplifierTetrode" },
                { "coupling_assembly", "PROP_CouplingAssembly" },
                { "mast_coupling", "PROP_MastCoupling" },
                { "bank_cell", "PROP_BankCell" },
                { "faraday_pouch", "PROP_FaradayPouch" },
                { "gallery_page", "PROP_GalleryPage" },
                { "warden_route_order", "PROP_WardenRouteOrder" },
                { "operator_key", "PROP_OperatorKey" },
                { "retune_model", "PROP_RetuneModel" },
                { "ledger_copy", "PROP_LedgerCopy" }
            };

        private static readonly Dictionary<string, string[]> SiteWildlife =
            new Dictionary<string, string[]>
            {
                { "wreck_coast", new[] { "ANI_Gull_A", "ANI_ShipRat_A" } },
                { "tideline_camp", new[] { "ANI_Gull_A", "ANI_ShipRat_A" } },
                { "greenroof_jungle", new[] { "ANI_FeralGoat_A", "ANI_ShipRat_A" } },
                { "silverfall_dam", new[] { "ANI_FeralGoat_A" } },
                { "meridian_annex", new[] { "ANI_ShipRat_A", "ANI_Gull_A" } },
                { "wreck_harbor", new[] { "ANI_Gull_A", "ANI_ReefEel_A",
                                            "ANI_ShipRat_A" } },
                { "the_hollows", new[] { "ANI_ShipRat_A", "ANI_FeralGoat_A" } },
                { "cinder_ridge", new[] { "ANI_FeralGoat_A" } },
                { "lumen_station", new[] { "ANI_ShipRat_A" } },
                { "cormorant_tower", new[] { "ANI_Gull_A" } }
            };

        private static readonly Dictionary<string, string[]> MissionCast =
            new Dictionary<string, string[]>
            {
                { "M8", new[] { "Pell" } },
                { "M13", new[] { "Isha" } },
                { "M15", new[] { "Cantor" } },
                { "M16", new[] { "Cantor" } },
                { "M19", new[] { "Kestrel", "Hal" } },
                { "M20", new[] { "Kestrel", "Hal" } },
                { "M21", new[] { "Miri", "Isha" } },
                { "M22", new[] { "Ostrander", "Nuwan", "Miri", "Isha", "Vask" } },
                { "M23", new[] { "Isha", "Miri" } },
                { "M24", new[] { "Nuwan" } },
                { "M25", new[] { "Isha", "Nuwan" } },
                { "M26", new[] { "Noor" } },
                { "M28", new[] { "Noor", "Vask" } },
                { "D12", new[] { "Noor", "Vask" } },
                { "M29", new[] { "Noor", "Vask", "Strand" } },
                { "M30", new[] { "Noor", "Ostrander", "Cantor", "Vask" } }
            };

        private MissionService missions;
        private readonly List<GameObject> built = new List<GameObject>();
        private GameObject stationRoot;
        private GameObject castRoot;
        private string builtMissionId = "";
        private bool sitesBuilt;
        private float nextBind;

        private void OnEnable()
        {
            Bind();
        }

        private void Start()
        {
            Bind();
            BuildSites();
            BuildSetDressing();
            BuildWildlife();
            RebuildForActiveMission();
            if (FindAnyObjectByType<D23QuietLimitGauge>() == null)
            {
                var host = new GameObject("D23_QuietLimit");
                host.transform.SetParent(transform, false);
                host.AddComponent<D23QuietLimitGauge>();
            }
        }

        private void OnDisable()
        {
            if (missions == null) return;
            missions.MissionStarted -= OnMissionStarted;
            missions.MissionCompleted -= OnMissionCompleted;
        }

        private void Bind()
        {
            if (missions != null) return;
            missions = FindAnyObjectByType<MissionService>();
            if (missions == null) return;
            missions.MissionStarted += OnMissionStarted;
            missions.MissionCompleted += OnMissionCompleted;
        }

        private void Update()
        {
            if (missions != null) return;
            if (Time.time < nextBind) return;
            nextBind = Time.time + 1f;
            Bind();
            if (missions != null)
            {
                BuildSites();
                RebuildForActiveMission();
            }
        }

        private void OnMissionStarted(MissionDefinition mission)
        {
            RebuildForActiveMission();
        }

        private void OnMissionCompleted(MissionDefinition mission)
        {
            if (mission != null && mission.id == "M30")
                CompleteCampaign();
            if (mission != null && mission.id == builtMissionId)
                RebuildForActiveMission();
        }

        /// <summary>
        /// M30 is the canonical burst. Completion writes the same campaign world
        /// state the D22 ending resolver already reads; no ending is invented and
        /// the C11-C14 resolver keeps sole ownership of the outcome.
        /// </summary>
        private void CompleteCampaign()
        {
            CampaignStateService campaign = FindAnyObjectByType<CampaignStateService>();
            if (campaign == null) return;
            campaign.SetWorldState("burst.completed", "true");
            campaign.SetWorldState("masts.disabled", "7");
            if (string.IsNullOrEmpty(campaign.GetWorldState("frame.kind")))
                campaign.SetWorldState("frame.kind", "plain");
            if (string.IsNullOrEmpty(campaign.GetWorldState("core.mode")))
                campaign.SetWorldState("core.mode", "terms");
            if (string.IsNullOrEmpty(campaign.GetWorldState("psn.oversight")))
                campaign.SetWorldState("psn.oversight", "false");
            D22EndingService endings = D22EndingService.Instance;
            if (endings != null) endings.ResolveAndPlay(campaign);
        }

        public void RebuildForActiveMission()
        {
            DestroyRoot(ref stationRoot);
            DestroyRoot(ref castRoot);
            builtMissionId = "";
            if (missions == null) return;
            MissionDefinition active = missions.Active;
            if (active == null) return;
            D23MissionTable.MissionRow row = D23MissionTable.Find(active.id);
            if (row == null)
                row = SynthesizeRow(active);
            if (row == null) return; // M1-M6 are built by D19CampaignWorld.

            builtMissionId = active.id;
            stationRoot = new GameObject("D23_Stations_" + active.id);
            stationRoot.transform.SetParent(transform, false);
            castRoot = new GameObject("D23_Cast_" + active.id);
            castRoot.transform.SetParent(transform, false);

            Vector2 anchor = new Vector2(row.anchorX, row.anchorZ);
            if (Anchors.TryGetValue(row.regionId, out Vector2 siteAnchor))
                anchor = siteAnchor;

            BuildStations(active, anchor);
            BuildCast(active, anchor);

            // D25: D12's decision stations need the frame console and the
            // counterweight/PSN choice panels before they can resolve.
            if (active.id == D12GateController.MissionId)
            {
                var gate = stationRoot.AddComponent<D12GateController>();
                gate.Bind(missions);
            }
        }

        /// <summary>
        /// D25: missions authored after the generated D23 table (currently D12)
        /// still get a world representation. The row only supplies the region
        /// anchor and fallback point; objectives come from the mission asset.
        /// M1-M6 stay with D19CampaignWorld and return null here.
        /// </summary>
        private static D23MissionTable.MissionRow SynthesizeRow(MissionDefinition mission)
        {
            if (mission == null || string.IsNullOrEmpty(mission.id)) return null;
            if (mission.id.Length > 1 && mission.id[0] == 'M' &&
                int.TryParse(mission.id.Substring(1), out int number) && number <= 6)
                return null;
            Vector2 anchor = Anchors.TryGetValue(mission.regionId, out Vector2 found)
                ? found
                : Vector2.zero;
            return new D23MissionTable.MissionRow(mission.id, mission.title,
                Mathf.Max(1, mission.act), mission.regionId,
                Mathf.Max(1, mission.estimatedMinutes), mission.location,
                mission.summary, anchor.x, anchor.y);
        }

        private void BuildStations(MissionDefinition mission, Vector2 anchor)
        {
            Color accent = ActColor(mission.act);
            float missionPhase = (mission.id.GetHashCode() & 0xFFFF) / 65535f * Mathf.PI * 2f;
            for (int i = 0; i < mission.objectives.Count; i++)
            {
                ObjectiveDefinition objective = mission.objectives[i];
                if (objective == null) continue;
                if (missions.IsObjectiveComplete(mission.id, objective.id)) continue;

                float angle = missionPhase + i * 2.39996323f;
                float radius = 7f + 3.2f * Mathf.Sqrt(i);
                Vector2 point = anchor + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                // Stay on the walkable island shelf.
                float length = point.magnitude;
                if (length > 78f) point *= 78f / length;

                var root = new GameObject("D23_" + mission.id + "_" + objective.id);
                root.transform.SetParent(stationRoot.transform, false);
                float ground = IslandLayout.Height(point.x, point.y);
                root.transform.position = new Vector3(point.x, ground, point.y);

                var collider = root.AddComponent<BoxCollider>();
                collider.center = new Vector3(0f, 0.9f, 0f);
                collider.size = new Vector3(2.4f, 1.8f, 2.4f);
                collider.isTrigger = true;

                var station = root.AddComponent<D23ObjectiveStation>();
                string verb = VerbFor(objective.text);
                ResolveGrant(objective.text, out string itemId, out int amount);
                station.ConfigureStation(mission.id, objective.id, objective.target,
                    Short(objective.text, 36), verb, itemId, amount);
                if (verb == "Read")
                    station.ConfigureLore("d23." + mission.id.ToLowerInvariant() + "." +
                                          objective.id.ToLowerInvariant(),
                        objective.text, mission.summary);

                BuildStationVisual(root.transform, accent, objective.optional, i);
                if (!string.IsNullOrEmpty(itemId) &&
                    ItemProp.TryGetValue(itemId, out string propName))
                    AttachProp(root.transform, propName, i);
            }
        }

        private void BuildStationVisual(Transform root, Color accent, bool optional, int index)
        {
            D19Visuals.Cylinder(root, "Plinth", new Vector3(0f, 0.22f, 0f),
                new Vector3(1.5f, 0.22f, 1.5f), new Color(0.36f, 0.35f, 0.32f));
            D19Visuals.Box(root, "Case", new Vector3(0f, 0.72f, 0f),
                new Vector3(0.72f, 0.42f, 0.52f), optional
                    ? new Color(0.56f, 0.54f, 0.42f)
                    : new Color(0.48f, 0.44f, 0.34f));
            D19Visuals.Cylinder(root, "Beacon", new Vector3(0f, 1.9f, 0f),
                new Vector3(0.07f, 1.15f, 0.07f), accent);
            D19Visuals.Sphere(root, "Lamp", new Vector3(0f, 3.1f, 0f),
                new Vector3(0.28f, 0.28f, 0.28f), accent);
            if (index % 2 == 0)
                D19Visuals.PointLight(root, "Glow", new Vector3(0f, 3.1f, 0f),
                    accent, 7f, 0.8f);
        }

        private void BuildCast(MissionDefinition mission, Vector2 anchor)
        {
            if (!MissionCast.TryGetValue(mission.id, out string[] cast)) return;
            for (int i = 0; i < cast.Length; i++)
            {
                GameObject prefab = Resources.Load<GameObject>("D24/Characters/CHR_" + cast[i])
                    ?? Resources.Load<GameObject>("D23/Characters/CHR_" + cast[i]);
                if (prefab == null) continue;
                float angle = i * 1.7f + 0.6f;
                Vector2 point = anchor + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) *
                               (4f + i * 1.4f);
                var npc = Instantiate(prefab, castRoot.transform);
                npc.name = "D23_NPC_" + cast[i];
                npc.transform.position = new Vector3(point.x, IslandLayout.Height(point.x, point.y),
                    point.y);
                npc.transform.rotation = Quaternion.Euler(0f, 180f + i * 37f, 0f);
                var marker = npc.AddComponent<D23CastMarker>();
                marker.Configure(cast[i], mission.id);
            }
        }

        private void BuildSites()
        {
            if (sitesBuilt) return;
            sitesBuilt = true;
            foreach (KeyValuePair<string, Vector2> pair in Anchors)
            {
                Vector2 p = pair.Value;
                var root = new GameObject("D23_Site_" + pair.Key);
                root.transform.SetParent(transform, false);
                root.transform.position = new Vector3(p.x, IslandLayout.Height(p.x, p.y), p.y);
                built.Add(root);

                D19Visuals.Cylinder(root.transform, "Pad", new Vector3(0f, 0.06f, 0f),
                    new Vector3(3.2f, 0.06f, 3.2f), new Color(0.30f, 0.30f, 0.28f));
                D19Visuals.Box(root.transform, "Sign", new Vector3(0f, 1.15f, 0f),
                    new Vector3(1.5f, 0.5f, 0.08f), new Color(0.46f, 0.42f, 0.33f));
                D19Visuals.Cylinder(root.transform, "Post", new Vector3(0f, 0.72f, 0f),
                    new Vector3(0.06f, 0.72f, 0.06f), new Color(0.34f, 0.28f, 0.20f));
                var label = new GameObject("Label");
                label.transform.SetParent(root.transform, false);
                label.transform.localPosition = new Vector3(0f, 1.55f, 0f);
                label.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                var text = label.AddComponent<TextMesh>();
                text.text = pair.Key.Replace('_', ' ').ToUpperInvariant();
                text.fontSize = 48;
                text.characterSize = 0.055f;
                text.anchor = TextAnchor.MiddleCenter;
                text.color = new Color(0.94f, 0.92f, 0.84f);
            }
        }

        /// <summary>Places the actual Blender prop model on the objective it
        /// represents, so a quest item is a visible world object as well as an
        /// inventory grant.</summary>
        private void AttachProp(Transform station, string propName, int index)
        {
            GameObject prefab = Resources.Load<GameObject>("D23/Props/" + propName);
            if (prefab == null) return;
            var prop = Instantiate(prefab, station);
            prop.name = "D23_Prop_" + propName;
            prop.transform.localPosition = new Vector3(0f, 0.80f, 0f);
            prop.transform.localRotation = Quaternion.Euler(0f, 28f + index * 31f, 0f);
            prop.transform.localScale = Vector3.one * 0.9f;
            foreach (Collider collider in prop.GetComponentsInChildren<Collider>(true))
                collider.enabled = false;
            built.Add(prop);
        }

        /// <summary>Static story dressing that is not an inventory item: the
        /// in-house military radio sits in the harbor office and the Lumen
        /// station so it is a real world prop in the shipped island.</summary>
        private void BuildSetDressing()
        {
            GameObject radio = Resources.Load<GameObject>(
                "D23/Props/PROP_MilitaryRadio");
            if (radio == null) return;
            string[] sites = { "wreck_harbor", "lumen_station" };
            for (int i = 0; i < sites.Length; i++)
            {
                if (!Anchors.TryGetValue(sites[i], out Vector2 anchor)) continue;
                Vector2 point = anchor + new Vector2(3.2f + i, 1.8f);
                var prop = Instantiate(radio, transform);
                prop.name = "D23_Prop_PROP_MilitaryRadio";
                prop.transform.position = new Vector3(point.x,
                    IslandLayout.Height(point.x, point.y), point.y);
                prop.transform.rotation = Quaternion.Euler(0f, 118f + i * 64f, 0f);
                foreach (Collider collider in prop.GetComponentsInChildren<Collider>(true))
                    collider.enabled = false;
                built.Add(prop);
            }
        }

        private void BuildWildlife()
        {
            int spawned = 0;
            foreach (KeyValuePair<string, Vector2> site in Anchors)
            {
                if (!SiteWildlife.TryGetValue(site.Key, out string[] species)) continue;
                for (int s = 0; s < species.Length; s++)
                {
                    GameObject prefab = Resources.Load<GameObject>(
                        "D23/Wildlife/" + species[s]);
                    if (prefab == null) continue;
                    for (int i = 0; i < 3; i++)
                    {
                        bool marine = species[s] == "ANI_ReefEel_A";
                        Vector2 point = FindHabitat(site.Value, s, i, marine);
                        float y = marine ? 0.05f : IslandLayout.Height(point.x, point.y);
                        var animal = Instantiate(prefab, transform);
                        animal.name = "D24_WILD_" + species[s] + "_" + site.Key + "_" + i;
                        animal.transform.position = new Vector3(point.x, y, point.y);
                        animal.transform.rotation = Quaternion.Euler(
                            0f, Mathf.Atan2(point.x, point.y) * Mathf.Rad2Deg, 0f);
                        var behaviour = animal.AddComponent<D24WildlifeBehaviour>();
                        behaviour.Configure(species[s], site.Value,
                            5.5f + i * 2.3f + s * 1.1f, marine);
                        built.Add(animal);
                        spawned++;
                    }
                }
            }
            Debug.Log("[D23] wildlife spawned=" + spawned);
        }

        /// <summary>Finds a spawn point that is on walkable land (or in water for
        /// the reef eel) instead of inside a slope, the site pad or the sea.</summary>
        private static Vector2 FindHabitat(Vector2 site, int speciesIndex, int index,
            bool marine)
        {
            float baseAngle = (speciesIndex * 2.1f + index * 2.094f + site.x * 0.01f);
            float baseRadius = 6.5f + index * 2.6f + speciesIndex * 1.2f;
            Vector2 fallback = site;
            for (int attempt = 0; attempt < 24; attempt++)
            {
                float angle = baseAngle + attempt * 0.61f;
                float radius = baseRadius + (attempt % 5) * 1.4f;
                Vector2 p = site + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                if (p.magnitude > 122f) continue;
                float h = IslandLayout.Height(p.x, p.y);
                if (marine)
                {
                    if (h <= 0.05f) return p;
                    continue;
                }
                if (h < 0.6f || h > 70f) continue;
                float dx = Mathf.Abs(IslandLayout.Height(p.x + 1.4f, p.y) - h);
                float dz = Mathf.Abs(IslandLayout.Height(p.x, p.y + 1.4f) - h);
                if (dx + dz > 1.7f) continue; // too steep to stand on
                if (Vector2.Distance(p, site) < 4.2f) continue;
                return p;
            }
            return marine ? site : new Vector2(site.x + 4.5f, site.y + 2.5f);
        }

        private static Color ActColor(int act)
        {
            switch (act)
            {
                case 2: return ActTwo;
                case 3: return ActThree;
                case 4: return ActFour;
                default: return ActFive;
            }
        }

        private static string VerbFor(string text)
        {
            string lower = (text ?? "").ToLowerInvariant();
            if (lower.StartsWith("recover") || lower.StartsWith("collect") ||
                lower.StartsWith("gather") || lower.StartsWith("secure") ||
                lower.StartsWith("save")) return "Recover";
            if (lower.StartsWith("read") || lower.StartsWith("inspect") ||
                lower.StartsWith("copy") || lower.StartsWith("scan") ||
                lower.StartsWith("examine") || lower.StartsWith("access") ||
                lower.StartsWith("open") || lower.StartsWith("decode"))
                return "Read";
            if (lower.StartsWith("talk") || lower.StartsWith("speak") ||
                lower.StartsWith("meet") || lower.StartsWith("hear") ||
                lower.StartsWith("ask") || lower.StartsWith("confront") ||
                lower.StartsWith("question") || lower.StartsWith("observe"))
                return "Talk";
            return "Use";
        }

        private static void ResolveGrant(string text, out string itemId, out int amount)
        {
            itemId = "";
            amount = 1;
            string lower = (text ?? "").ToLowerInvariant();
            if (lower.Contains("six cells") || lower.Contains("bank cell"))
            {
                itemId = "bank_cell"; amount = 6;
            }
            else if (lower.Contains("field cutter")) itemId = "field_cutter";
            else if (lower.Contains("cutter's battery")) itemId = "cutter_battery";
            else if (lower.Contains("solvent") || lower.Contains("gallery gate") ||
                     lower.Contains("gate mechanism")) itemId = "solvent";
            else if (lower.Contains("component a")) itemId = "power_regulator";
            else if (lower.Contains("component b")) itemId = "final_amplifier_tetrode";
            else if (lower.Contains("component c")) itemId = "coupling_assembly";
            else if (lower.Contains("component d")) itemId = "mast_coupling";
            else if (lower.Contains("faraday pouch")) itemId = "faraday_pouch";
            else if (lower.Contains("gallery page")) itemId = "gallery_page";
            else if (lower.Contains("route order")) itemId = "warden_route_order";
            else if (lower.Contains("operator key")) itemId = "operator_key";
            else if (lower.Contains("retune model")) itemId = "retune_model";
            else if (lower.Contains("ledger")) itemId = "ledger_copy";
            else if (lower.Contains("medicinal plants") || lower.Contains("medical cache") ||
                     lower.Contains("medicine")) { itemId = "bandage"; amount = 2; }
        }

        private static string Short(string text, int length)
        {
            if (string.IsNullOrEmpty(text)) return "mission beat";
            return text.Length <= length ? text : text.Substring(0, length - 1) + "…";
        }

        private static void DestroyRoot(ref GameObject root)
        {
            if (root != null) Destroy(root);
            root = null;
        }
    }

    /// <summary>Tags a cast member placed for a mission. No behaviour yet.</summary>
    [DisallowMultipleComponent]
    public sealed class D23CastMarker : MonoBehaviour
    {
        public string CharacterName { get; private set; } = "";
        public string MissionId { get; private set; } = "";

        public void Configure(string characterName, string missionId)
        {
            CharacterName = characterName ?? "";
            MissionId = missionId ?? "";
        }
    }

    /// <summary>
    /// Gentle ambient wander for the D23 wildlife prefabs. It keeps each animal
    /// inside a small home radius, follows terrain height on land and holds sea
    /// level for the reef eel. It does not claim a full behaviour tree.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D23WildlifeAmbient : MonoBehaviour
    {
        private Vector2 home;
        private float radius = 4f;
        private float speed = 0.3f;
        private float phase;
        private bool marine;

        public void Configure(Vector2 homePoint, float homeRadius, float wanderSpeed,
            bool marineAnimal)
        {
            home = homePoint;
            radius = Mathf.Max(1f, homeRadius);
            speed = Mathf.Max(0.05f, wanderSpeed);
            marine = marineAnimal;
            phase = (homePoint.x + homePoint.y) * 0.13f;
        }

        private void Update()
        {
            phase += Time.deltaTime * speed * 0.35f;
            var offset = new Vector2(Mathf.Cos(phase), Mathf.Sin(phase)) * radius;
            float y = marine ? 0.12f : IslandLayout.Height(home.x + offset.x,
                home.y + offset.y);
            var target = new Vector3(home.x + offset.x, y, home.y + offset.y);
            Vector3 previous = transform.position;
            transform.position = Vector3.Lerp(previous, target,
                Mathf.Clamp01(Time.deltaTime * speed));
            Vector3 direction = transform.position - previous;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0005f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(direction.normalized, Vector3.up),
                    Time.deltaTime * 2f);
        }
    }

    /// <summary>
    /// D23 Quiet Limit gauge. Canon introduces the gauge at the end of M7 as an
    /// estimate of the final burst's energy demand against the bank's capacity.
    /// It appears once M7 is complete and reports the number of campaign masts
    /// still to be disabled.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D23QuietLimitGauge : MonoBehaviour
    {
        private MissionService missions;
        private GUIStyle label;
        private GUIStyle caption;

        private void Update()
        {
            if (missions == null) missions = FindAnyObjectByType<MissionService>();
        }

        private bool Visible
        {
            get
            {
                if (missions == null) return false;
                return missions.CompletedMissions.Contains("M7") ||
                       (missions.ActiveMissionId.Length > 1 &&
                        missions.ActiveMissionId[0] == 'M' &&
                        int.TryParse(missions.ActiveMissionId.Substring(1), out int number) &&
                        number >= 7);
            }
        }

        private void OnGUI()
        {
            if (!Visible) return;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleLeft
                };
                label.normal.textColor = new Color(0.88f, 0.94f, 0.90f);
                caption = new GUIStyle(label)
                {
                    fontSize = 10,
                    fontStyle = FontStyle.Normal
                };
                caption.normal.textColor = new Color(0.66f, 0.78f, 0.72f);
            }

            const int total = 24; // M7-M30
            int completed = 0;
            for (int i = 7; i <= 30; i++)
                if (missions.CompletedMissions.Contains("M" + i)) completed++;
            int demand = Mathf.Clamp(Mathf.RoundToInt(completed / (float)total * 100f), 0, 100);
            int tier = demand < 25 ? 1 : demand < 55 ? 2 : demand < 80 ? 3 : 4;

            var rect = new Rect(Screen.width - 234f, 18f, 216f, 58f);
            GUI.color = new Color(0.05f, 0.08f, 0.07f, 0.72f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(rect.x + 10f, rect.y + 6f, 200f, 20f),
                "QUIET LIMIT — 7 MASTS", label);
            GUI.Label(new Rect(rect.x + 10f, rect.y + 26f, 200f, 16f),
                "DEMAND " + demand + "%  ·  TIER " + tier, caption);
            GUI.Label(new Rect(rect.x + 10f, rect.y + 40f, 200f, 16f),
                (total - completed) + " campaign stages remaining", caption);
        }
    }
}
