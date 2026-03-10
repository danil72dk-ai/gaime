using System.Collections.Generic;
using UnityEngine;

namespace TaigaSurvival.World
{
    public class WorldGenerator : MonoBehaviour
    {
        [SerializeField] private int seed = 314159;
        [SerializeField] private int worldSizeMeters = 3200;
        [SerializeField] private int chunkSize = 128;
        [SerializeField] private float heightScale = 45f;
        [SerializeField] private float biomeFrequency = 0.0008f;

        public int WorldSizeMeters => worldSizeMeters;
        public int ChunkSize => chunkSize;

        private readonly Dictionary<Vector2Int, BiomeType> biomeCache = new();

        private void Awake()
        {
            Random.InitState(seed);
        }

        public float GetHeightAt(float x, float z)
        {
            float h1 = Mathf.PerlinNoise((x + seed) * 0.0015f, (z + seed) * 0.0015f);
            float h2 = Mathf.PerlinNoise((x - seed) * 0.004f, (z - seed) * 0.004f) * 0.4f;
            return (h1 + h2) * heightScale;
        }

        public BiomeType GetBiomeAt(float x, float z)
        {
            Vector2Int cell = new(Mathf.FloorToInt(x / chunkSize), Mathf.FloorToInt(z / chunkSize));
            if (biomeCache.TryGetValue(cell, out BiomeType cached))
            {
                return cached;
            }

            float n = Mathf.PerlinNoise((x + seed) * biomeFrequency, (z + seed) * biomeFrequency);
            BiomeType biome = n switch
            {
                < 0.12f => BiomeType.RiverLake,
                < 0.25f => BiomeType.Swamp,
                < 0.45f => BiomeType.DenseTaiga,
                < 0.62f => BiomeType.ConiferForest,
                < 0.77f => BiomeType.Mountains,
                < 0.88f => BiomeType.SnowField,
                < 0.95f => BiomeType.AbandonedVillage,
                _ => BiomeType.HunterBase
            };

            biomeCache[cell] = biome;
            return biome;
        }
    }
}
