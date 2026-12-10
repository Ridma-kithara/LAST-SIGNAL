namespace LastSignal.Core
{
    /// <summary>
    /// Cross-system event payloads. Each payload is a small immutable value so
    /// the bus never carries a live reference to the publisher's state.
    /// </summary>
    public readonly struct ItemAddedEvent
    {
        public readonly string ItemId;
        public readonly int Amount;

        public ItemAddedEvent(string itemId, int amount)
        {
            ItemId = itemId ?? string.Empty;
            Amount = amount;
        }
    }

    public readonly struct ItemRemovedEvent
    {
        public readonly string ItemId;
        public readonly int Amount;

        public ItemRemovedEvent(string itemId, int amount)
        {
            ItemId = itemId ?? string.Empty;
            Amount = amount;
        }
    }

    public readonly struct InventoryChangedEvent
    {
        public readonly int PackCount;
        public readonly int BeltCount;

        public InventoryChangedEvent(int packCount, int beltCount)
        {
            PackCount = packCount;
            BeltCount = beltCount;
        }
    }

    public readonly struct MissionStartedEvent
    {
        public readonly string MissionId;
        public readonly string Title;

        public MissionStartedEvent(string missionId, string title)
        {
            MissionId = missionId ?? string.Empty;
            Title = title ?? string.Empty;
        }
    }

    public readonly struct MissionCompletedEvent
    {
        public readonly string MissionId;
        public readonly string Title;

        public MissionCompletedEvent(string missionId, string title)
        {
            MissionId = missionId ?? string.Empty;
            Title = title ?? string.Empty;
        }
    }

    public readonly struct ObjectiveCompletedEvent
    {
        public readonly string MissionId;
        public readonly string ObjectiveId;
        public readonly bool Optional;

        public ObjectiveCompletedEvent(string missionId, string objectiveId, bool optional)
        {
            MissionId = missionId ?? string.Empty;
            ObjectiveId = objectiveId ?? string.Empty;
            Optional = optional;
        }
    }

    public readonly struct MissionFailedEvent
    {
        public readonly string MissionId;

        public MissionFailedEvent(string missionId)
        {
            MissionId = missionId ?? string.Empty;
        }
    }

    public readonly struct NotificationEvent
    {
        public readonly string Message;

        public NotificationEvent(string message)
        {
            Message = message ?? string.Empty;
        }
    }

    public readonly struct ToolAcquiredEvent
    {
        public readonly string ToolId;

        public ToolAcquiredEvent(string toolId)
        {
            ToolId = toolId ?? string.Empty;
        }
    }

    public readonly struct ToolConditionChangedEvent
    {
        public readonly string ToolId;
        public readonly float Condition;
        public readonly string Band;

        public ToolConditionChangedEvent(string toolId, float condition, string band)
        {
            ToolId = toolId ?? string.Empty;
            Condition = condition;
            Band = band ?? string.Empty;
        }
    }

    public readonly struct ToolEquippedChangedEvent
    {
        public readonly string ToolId;
        public readonly bool Equipped;

        public ToolEquippedChangedEvent(string toolId, bool equipped)
        {
            ToolId = toolId ?? string.Empty;
            Equipped = equipped;
        }
    }

    public readonly struct ToolFunctionChangedEvent
    {
        public readonly string ToolId;
        public readonly string Function;

        public ToolFunctionChangedEvent(string toolId, string function)
        {
            ToolId = toolId ?? string.Empty;
            Function = function ?? string.Empty;
        }
    }

    public readonly struct PlayerDiedEvent
    {
    }

    public readonly struct PlayerRespawnedEvent
    {
    }

    public readonly struct PlayerBandagedEvent
    {
    }

    public readonly struct ShelterReachedEvent
    {
        public readonly string ShelterName;

        public ShelterReachedEvent(string shelterName)
        {
            ShelterName = shelterName ?? string.Empty;
        }
    }

    public readonly struct SettingsChangedEvent
    {
        public readonly string Key;

        public SettingsChangedEvent(string key)
        {
            Key = key ?? string.Empty;
        }
    }

    public readonly struct OpenCraftingEvent
    {
        public readonly string Station;

        public OpenCraftingEvent(string station)
        {
            Station = station ?? string.Empty;
        }
    }

    public readonly struct OpenStorageEvent
    {
        public readonly string StorageId;

        public OpenStorageEvent(string storageId)
        {
            StorageId = storageId ?? string.Empty;
        }
    }

    public readonly struct WorldFlagChangedEvent
    {
        public readonly string Key;

        public WorldFlagChangedEvent(string key)
        {
            Key = key ?? string.Empty;
        }
    }

    public readonly struct TrustChangedEvent
    {
        public readonly string FactionId;
        public readonly int Value;

        public TrustChangedEvent(string factionId, int value)
        {
            FactionId = factionId ?? string.Empty;
            Value = value;
        }
    }

    public readonly struct RelationshipChangedEvent
    {
        public readonly string CharacterId;
        public readonly int Value;
        public readonly string State;

        public RelationshipChangedEvent(string characterId, int value, string state)
        {
            CharacterId = characterId ?? string.Empty;
            Value = value;
            State = state ?? string.Empty;
        }
    }

    public readonly struct DialogueChoiceRecordedEvent
    {
        public readonly string DialogueId;
        public readonly string NodeId;
        public readonly string ChoiceId;
        public readonly string Value;

        public DialogueChoiceRecordedEvent(string dialogueId, string nodeId,
            string choiceId, string value)
        {
            DialogueId = dialogueId ?? string.Empty;
            NodeId = nodeId ?? string.Empty;
            ChoiceId = choiceId ?? string.Empty;
            Value = value ?? string.Empty;
        }
    }

    public readonly struct NpcStateChangedEvent
    {
        public readonly string NpcId;
        public readonly string State;
        public readonly string LocationId;

        public NpcStateChangedEvent(string npcId, string state, string locationId)
        {
            NpcId = npcId ?? string.Empty;
            State = state ?? string.Empty;
            LocationId = locationId ?? string.Empty;
        }
    }

    public readonly struct EndingUnlockedEvent
    {
        public readonly string EndingId;
        public readonly string Evidence;

        public EndingUnlockedEvent(string endingId, string evidence)
        {
            EndingId = endingId ?? string.Empty;
            Evidence = evidence ?? string.Empty;
        }
    }

    public readonly struct CinematicSeenEvent
    {
        public readonly string CinematicId;

        public CinematicSeenEvent(string cinematicId)
        {
            CinematicId = cinematicId ?? string.Empty;
        }
    }

    public readonly struct WorldStateChangedEvent
    {
        public readonly string Key;
        public readonly string Value;

        public WorldStateChangedEvent(string key, string value)
        {
            Key = key ?? string.Empty;
            Value = value ?? string.Empty;
        }
    }
}

namespace LastSignal.Core
{
    /// <summary>
    /// Cross-assembly audio request. The UI and gameplay assemblies are not
    /// allowed to reference the Audio assembly (Production Bible boundary), so
    /// they publish a cue and the audio owner consumes it.
    /// </summary>
    public readonly struct AudioCueEvent
    {
        public readonly string Channel;
        public readonly string Cue;
        public readonly float Volume;

        public AudioCueEvent(string channel, string cue, float volume)
        {
            Channel = channel ?? string.Empty;
            Cue = cue ?? string.Empty;
            Volume = volume;
        }
    }

    /// <summary>Typed helpers for the audio cue channels.</summary>
    public static class AudioCue
    {
        public const string ChannelUi = "ui";
        public const string ChannelFoley = "foley";
        public const string ChannelFootstep = "footstep";
        public const string ChannelRadio = "radio";
        public const string ChannelOneShot = "oneshot";

        public static void Ui(string cue, float volume = 1f)
        {
            GameEventBus.Publish(new AudioCueEvent(ChannelUi, cue, volume));
        }

        public static void Foley(string name, float volume = 1f)
        {
            GameEventBus.Publish(new AudioCueEvent(ChannelFoley, name, volume));
        }

        public static void Footstep(string surface) => Footstep(surface, 1f);

        public static void Footstep(string surface, float volume)
        {
            float clamped = volume < 0f ? 0f : volume > 1f ? 1f : volume;
            GameEventBus.Publish(new AudioCueEvent(ChannelFootstep, surface, clamped));
        }

        public static void Radio(string clipName, float volume = 1f)
        {
            GameEventBus.Publish(new AudioCueEvent(ChannelRadio, clipName, volume));
        }

        public static void OneShot(string resourcePath, float volume = 1f)
        {
            GameEventBus.Publish(new AudioCueEvent(ChannelOneShot, resourcePath, volume));
        }
    }
}
