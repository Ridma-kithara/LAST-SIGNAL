using System;
using System.IO;
using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.Game
{
    /// <summary>Serialised progress for one slot.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public int version = 1;
        public int slot = 1;
        public string scene = "Island_Phase4";
        public Vector3 position;
        public float yaw;
        public string savedUtc = "";
        public float playSeconds;
        public Phase6SaveState phase6 = new Phase6SaveState();
    }

    /// <summary>
    /// Three-slot save storage on disk. The menu only enables Continue and Load
    /// for slots that really hold a readable, version-matched file, so no option
    /// is ever presented as working when it is not.
    /// </summary>
    public static class SaveGameService
    {
        public const int SlotCount = 3;
        public const int CurrentVersion = 3;
        public const int OldestSupportedVersion = 1;

        public static string SlotPath(int slot) =>
            Path.Combine(Application.persistentDataPath, "last_signal_slot_" + slot + ".json");

        public static bool Exists(int slot)
        {
            if (slot < 1 || slot > SlotCount) return false;
            try
            {
                return File.Exists(SlotPath(slot)) && TryRead(slot, out _);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Reads the newest readable copy of a slot. If the main file is
        /// unreadable or from a future version, the previous-good backup is
        /// tried. Version 1 files are migrated in memory and rewritten as
        /// version 2 on the next save.
        /// </summary>
        public static bool TryRead(int slot, out SaveData data)
        {
            data = null;
            if (slot < 1 || slot > SlotCount) return false;
            string path = SlotPath(slot);
            if (TryReadFile(path, slot, out data)) return true;
            string backup = path + ".bak";
            if (TryReadFile(backup, slot, out data))
            {
                Debug.LogWarning("[SAVE] Slot " + slot +
                    " was unreadable; recovered the previous-good backup.");
                return true;
            }
            return false;
        }

        private static bool TryReadFile(string path, int slot, out SaveData data)
        {
            data = null;
            if (!File.Exists(path)) return false;
            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json)) return false;
                var parsed = JsonUtility.FromJson<SaveData>(json);
                if (parsed == null) return false;
                if (parsed.version < OldestSupportedVersion || parsed.version > CurrentVersion)
                    return false;
                if (!float.IsFinite(parsed.position.x) || !float.IsFinite(parsed.position.y) ||
                    !float.IsFinite(parsed.position.z) || !float.IsFinite(parsed.yaw) ||
                    !float.IsFinite(parsed.playSeconds) || parsed.playSeconds < 0f)
                    return false;

                parsed.slot = slot;
                Migrate(parsed);
                data = parsed;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void Migrate(SaveData data)
        {
            if (data.version == 1)
            {
                data.version = 2;
                if (data.scene == "Island_Phase4" || data.scene == "Island_Phase5" ||
                    string.IsNullOrEmpty(data.scene))
                    data.scene = "Island_Phase6";
                if (data.phase6 == null) data.phase6 = new Phase6SaveState();
                data.phase6.world.migratedFromVersion1 = true;
            }
            if (data.version == 2)
            {
                data.version = 3;
                if (data.phase6 == null) data.phase6 = new Phase6SaveState();
                if (data.phase6.world == null)
                    data.phase6.world = new Phase6WorldSnapshot();
                data.phase6.world.migratedFromVersion2 = true;
            }
            if (data.version != CurrentVersion) data.version = CurrentVersion;
            if (data.phase6 == null) data.phase6 = new Phase6SaveState();
            if (data.phase6.world == null) data.phase6.world = new Phase6WorldSnapshot();
            if (data.phase6.settings == null) data.phase6.settings = new Phase6SettingsSnapshot();
            if (data.phase6.campaign == null)
                data.phase6.campaign = new CampaignSnapshot();
            if (data.phase6.tools == null)
                data.phase6.tools = new ToolSnapshot();
        }

        public static bool Write(SaveData data)
        {
            if (data == null || data.slot < 1 || data.slot > SlotCount) return false;
            try
            {
                data.version = CurrentVersion;
                if (data.phase6 == null) data.phase6 = new Phase6SaveState();
                data.savedUtc = DateTime.UtcNow.ToString("u");
                string path = SlotPath(data.slot);
                // Keep the previous good file. If a write is interrupted, or a
                // later build cannot parse the new payload, the slot still has a
                // readable recovery point instead of an empty menu entry.
                if (File.Exists(path)) File.Copy(path, path + ".bak", true);
                File.WriteAllText(path, JsonUtility.ToJson(data, true));
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[SAVE] Could not write slot " + data.slot + ": " + exception.Message);
                return false;
            }
        }

        public static void Delete(int slot)
        {
            try
            {
                string path = SlotPath(slot);
                if (File.Exists(path)) File.Delete(path);
                if (File.Exists(path + ".bak")) File.Delete(path + ".bak");
                if (File.Exists(path + ".tmp")) File.Delete(path + ".tmp");
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[SAVE] Could not delete slot " + slot + ": " + exception.Message);
            }
        }

        public static bool HasAny()
        {
            for (int slot = 1; slot <= SlotCount; slot++)
                if (Exists(slot)) return true;
            return false;
        }

        public static int NewestSlot()
        {
            int best = -1;
            DateTime bestStamp = DateTime.MinValue;
            for (int slot = 1; slot <= SlotCount; slot++)
            {
                if (!TryRead(slot, out SaveData data)) continue;
                if (DateTime.TryParse(data.savedUtc, out DateTime stamp) && stamp > bestStamp)
                {
                    bestStamp = stamp;
                    best = slot;
                }
            }
            if (best < 0)
                for (int slot = 1; slot <= SlotCount; slot++)
                    if (Exists(slot)) return slot;
            return best;
        }

        /// <summary>True when a file exists but neither it nor its backup is
        /// readable. Used to distinguish a corrupt record from an empty slot.</summary>
        public static bool IsCorrupt(int slot)
        {
            if (slot < 1 || slot > SlotCount) return false;
            try
            {
                return File.Exists(SlotPath(slot)) && !Exists(slot);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>Human-readable summary used by the slot buttons.</summary>
        public static string Describe(int slot)
        {
            if (!TryRead(slot, out SaveData data))
                return IsCorrupt(slot) ? "UNREADABLE RECORD" : "EMPTY SLOT";
            int minutes = Mathf.FloorToInt(data.playSeconds / 60f);
            string when = data.savedUtc;
            if (DateTime.TryParse(data.savedUtc, out DateTime stamp))
                when = stamp.ToLocalTime().ToString("dd MMM yyyy  HH:mm");
            return when + "   ·   " + minutes + " min on the island";
        }
    }

    /// <summary>Process-wide hand-off between the menu and the island scene.</summary>
    public static class GameSession
    {
        public static int CurrentSlot { get; set; } = 1;
        public static bool HasPendingRestore { get; private set; }
        public static Vector3 PendingPosition { get; private set; }
        public static float PendingYaw { get; private set; }
        public static float SessionSeconds { get; set; }

        /// <summary>
        /// Set by New Game before the island loads. The island consumes it once
        /// to play the opening cinematic, never on Continue or Load.
        /// </summary>
        public static bool PendingOpeningCinematic { get; set; }

        /// <summary>
        /// Set by Continue after a save has been validated. The island shows a
        /// short overview-to-record transition and then hands control back at
        /// the exact saved pose. It is deliberately separate from the restore
        /// request, which is consumed by the save controller before the
        /// transition starts.
        /// </summary>
        public static bool PendingContinueTransition { get; set; }
        public static Vector3 ContinuePosition { get; private set; }
        public static float ContinueYaw { get; private set; }
        public static int ContinueSlot { get; private set; }

        /// <summary>True while a cinematic owns the camera. Saves are deferred
        /// so a quit during an intro or transition cannot create a false
        /// Continue point.</summary>
        public static bool CinematicBlockingSave { get; set; }

        public static void RequestRestore(Vector3 position, float yaw)
        {
            PendingPosition = position;
            PendingYaw = yaw;
            HasPendingRestore = true;
        }

        public static void RequestContinue(Vector3 position, float yaw, int slot)
        {
            ContinuePosition = position;
            ContinueYaw = yaw;
            ContinueSlot = slot;
            PendingContinueTransition = true;
            RequestRestore(position, yaw);
        }

        public static void ClearContinueTransition() => PendingContinueTransition = false;

        public static void ClearRestore() => HasPendingRestore = false;
    }
}
