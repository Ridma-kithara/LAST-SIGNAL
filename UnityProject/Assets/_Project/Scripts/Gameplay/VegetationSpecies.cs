using UnityEngine;

namespace LastSignal.World
{
    /// <summary>
    /// Identity and provenance for one authored vegetation species. The mesh,
    /// LOD group and collider give the plant its physical behaviour; this
    /// component carries the botanical identity so the scene can be audited
    /// species by species.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VegetationSpecies : MonoBehaviour
    {
        [SerializeField] private string speciesId;
        [SerializeField] private string commonName;
        [SerializeField] private string scientificName;
        [SerializeField] private string origin;
        [SerializeField] private string habitat;
        [SerializeField] private string layer;
        [SerializeField] private float matureHeight;
        [SerializeField] private string leafAtlas;
        [SerializeField] private string provenance;

        public string SpeciesId => speciesId;
        public string CommonName => commonName;
        public string ScientificName => scientificName;
        public string Origin => origin;
        public string Habitat => habitat;
        public string Layer => layer;
        public float MatureHeight => matureHeight;
        public string LeafAtlas => leafAtlas;
        public string Provenance => provenance;

        public void Configure(string id, string common, string scientific, string source,
            string biome, string vegetationLayer, float height, string atlas, string note)
        {
            speciesId = id;
            commonName = common;
            scientificName = scientific;
            origin = source;
            habitat = biome;
            layer = vegetationLayer;
            matureHeight = height;
            leafAtlas = atlas;
            provenance = note;
        }
    }
}
