using System;
using System.Collections.Generic;
using LastSignal.World;
using UnityEngine;

namespace LastSignal.Survival
{
    [Serializable]
    public sealed class JournalEntry
    {
        public string id = "";
        public string kind = "lore";
        public string title = "";
        public string detail = "";
    }

    [Serializable]
    public sealed class JournalSnapshot
    {
        public List<JournalEntry> entries = new List<JournalEntry>();
    }

    /// <summary>
    /// The Phase 6 journal: observed wildlife, identified flora and canon lore.
    /// Entries are stored by identity with their display text, so a save remains
    /// readable even if a prefab is later renamed. Observation is a real act:
    /// the player must look at an animal without flushing it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class JournalService : MonoBehaviour
    {
        [SerializeField] private List<JournalEntry> entries = new List<JournalEntry>();
        private readonly Dictionary<string, JournalEntry> lookup =
            new Dictionary<string, JournalEntry>(StringComparer.Ordinal);

        public event Action Changed;
        public IReadOnlyList<JournalEntry> Entries => entries;
        public int Count => entries.Count;
        public int WildlifeCount => CountKind("wildlife");
        public int FloraCount => CountKind("flora");
        public int LoreCount => CountKind("lore");

        private int CountKind(string kind)
        {
            int count = 0;
            for (int i = 0; i < entries.Count; i++)
                if (entries[i].kind == kind) count++;
            return count;
        }

        private void Awake()
        {
            RebuildLookup();
        }

        private void RebuildLookup()
        {
            lookup.Clear();
            for (int i = 0; i < entries.Count; i++)
            {
                JournalEntry entry = entries[i];
                if (entry != null && !string.IsNullOrEmpty(entry.id)) lookup[entry.id] = entry;
            }
        }

        public bool Has(string id) => lookup.ContainsKey(id);

        public bool DiscoverWildlife(SpeciesProfile profile)
        {
            if (profile == null) return false;
            string id = "wildlife:" + profile.speciesId;
            if (Has(id)) return false;
            string detail = profile.displayName + " (" + profile.scientificName + "). " +
                            profile.habitat + " " + profile.activity + " " +
                            (string.IsNullOrEmpty(profile.diet) ? "" : "Diet: " + profile.diet + ".");
            Add(id, "wildlife", profile.displayName, detail.Trim());
            return true;
        }

        public bool DiscoverFlora(VegetationSpecies plant)
        {
            if (plant == null) return false;
            string id = "flora:" + plant.SpeciesId;
            if (Has(id)) return false;
            string detail = plant.CommonName + " (" + plant.ScientificName + "). " +
                            plant.Layer + " layer, " + plant.Habitat + ". Mature height " +
                            plant.MatureHeight.ToString("0.0") + " m.";
            Add(id, "flora", plant.CommonName, detail);
            return true;
        }

        public bool DiscoverLore(string id, string title, string detail)
        {
            if (string.IsNullOrEmpty(id)) return false;
            if (Has(id)) return false;
            Add(id, "lore", title, detail);
            return true;
        }

        private void Add(string id, string kind, string title, string detail)
        {
            var entry = new JournalEntry
            {
                id = id,
                kind = kind,
                title = string.IsNullOrEmpty(title) ? id : title,
                detail = detail ?? ""
            };
            entries.Add(entry);
            lookup[id] = entry;
            GameNotifications.Show("Journal updated: " + entry.title + ".");
            Changed?.Invoke();
        }

        public JournalSnapshot Capture()
        {
            var snapshot = new JournalSnapshot();
            for (int i = 0; i < entries.Count; i++)
            {
                JournalEntry source = entries[i];
                snapshot.entries.Add(new JournalEntry
                {
                    id = source.id,
                    kind = source.kind,
                    title = source.title,
                    detail = source.detail
                });
            }
            return snapshot;
        }

        public void Restore(JournalSnapshot snapshot)
        {
            entries.Clear();
            if (snapshot != null && snapshot.entries != null)
            {
                for (int i = 0; i < snapshot.entries.Count; i++)
                {
                    JournalEntry entry = snapshot.entries[i];
                    if (entry == null || string.IsNullOrEmpty(entry.id)) continue;
                    entries.Add(entry);
                }
            }
            RebuildLookup();
            Changed?.Invoke();
        }
    }
}
