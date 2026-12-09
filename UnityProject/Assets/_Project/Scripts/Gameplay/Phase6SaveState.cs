using System;
using System.Collections.Generic;

namespace LastSignal.Survival
{
    [Serializable]
    public sealed class ItemPickupState
    {
        public string id = "";
        public string itemId = "";
        public int amount = 1;
        public float x;
        public float y;
        public float z;
        public float yaw;
    }

    [Serializable]
    public sealed class Phase6SettingsSnapshot
    {
        public float masterVolume = 0.85f;
        public int quality = 2;
        public bool fullscreen = true;
        public int width = 1600;
        public int height = 900;
        public float lookSensitivity = 1f;
        public bool invertY;
        public bool subtitles = true;
        public float uiScale = 1f;
    }

    [Serializable]
    public sealed class Phase6WorldSnapshot
    {
        public float clockHour = 9.4f;
        public bool clockPaused;
        public float wetness;
        public float wind;
        public bool storm;
        public float playSeconds;
        public bool migratedFromVersion1;
        public bool migratedFromVersion2;
        public bool introSeen;
        public List<string> flags = new List<string>();
    }

    /// <summary>
    /// Version-2 save payload. Everything that changes in the Phase 6 slice is
    /// captured here: body state, pack and belt, each world container, journal,
    /// missions, survey fog and waypoints, harvested resource nodes, loose world
    /// pickups, clock and weather, and the player's settings. The payload is
    /// optional on a version-1 file, which is how Phase 4/5 saves migrate.
    /// </summary>
    [Serializable]
    public sealed class Phase6SaveState
    {
        public SurvivalSnapshot survival = new SurvivalSnapshot();
        public InventorySnapshot inventory = new InventorySnapshot();
        public List<StorageSnapshot> storages = new List<StorageSnapshot>();
        public JournalSnapshot journal = new JournalSnapshot();
        public MissionSnapshot missions = new MissionSnapshot();
        public CampaignSnapshot campaign = new CampaignSnapshot();
        public ToolSnapshot tools = new ToolSnapshot();
        public MapSnapshot map = new MapSnapshot();
        public List<ResourceNodeState> resources = new List<ResourceNodeState>();
        public List<ItemPickupState> pickups = new List<ItemPickupState>();
        public Phase6WorldSnapshot world = new Phase6WorldSnapshot();
        public Phase6SettingsSnapshot settings = new Phase6SettingsSnapshot();
    }
}
