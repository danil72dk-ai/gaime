using System.Collections.Generic;
using UnityEngine;
using TaigaSurvival.Data;

namespace TaigaSurvival.World
{
    public class WorldGenerator : MonoBehaviour
    {
        [Header("World Size")]
        [SerializeField] private int worldSizeKm = 10;
        [SerializeField] private int chunkSize = 128;
        [SerializeField] private int activeRadiusInChunks = 3;
        [SerializeField] private Transform player;

        [Header("Biome Data")]
        [SerializeField] private BiomeDefinition[] biomes;
        [SerializeField] private Material terrainMaterial;

        private readonly Dictionary<Vector2Int, GameObject> loadedChunks = new();

        private void Start() => UpdateChunks();

        private void Update() => UpdateChunks();

        private void UpdateChunks()
        {
            if (player == null) return;

            Vector2Int center = new(Mathf.FloorToInt(player.position.x / chunkSize), Mathf.FloorToInt(player.position.z / chunkSize));
            HashSet<Vector2Int> required = new();

            for (int x = -activeRadiusInChunks; x <= activeRadiusInChunks; x++)
            {
                for (int z = -activeRadiusInChunks; z <= activeRadiusInChunks; z++)
                {
                    Vector2Int coord = new(center.x + x, center.y + z);
                    required.Add(coord);
                    if (!loadedChunks.ContainsKey(coord))
                        loadedChunks.Add(coord, CreateChunk(coord));
                }
            }

            List<Vector2Int> toUnload = new();
            foreach (var kv in loadedChunks)
            {
                if (!required.Contains(kv.Key))
                    toUnload.Add(kv.Key);
            }

            foreach (var coord in toUnload)
            {
                Destroy(loadedChunks[coord]);
                loadedChunks.Remove(coord);
            }
        }

        private GameObject CreateChunk(Vector2Int coord)
        {
            GameObject chunk = GameObject.CreatePrimitive(PrimitiveType.Plane);
            chunk.name = $"Chunk_{coord.x}_{coord.y}";
            chunk.transform.SetParent(transform);
            chunk.transform.position = new Vector3(coord.x * chunkSize, 0f, coord.y * chunkSize);
            chunk.transform.localScale = Vector3.one * (chunkSize / 10f);

            var renderer = chunk.GetComponent<MeshRenderer>();
            if (renderer != null && terrainMaterial != null)
                renderer.sharedMaterial = terrainMaterial;

            PopulateChunk(chunk.transform, coord);
            return chunk;
        }

        private void PopulateChunk(Transform parent, Vector2Int coord)
        {
            const int spawnAttempts = 40;
            for (int i = 0; i < spawnAttempts; i++)
            {
                float worldX = coord.x * chunkSize + Random.Range(0f, chunkSize);
                float worldZ = coord.y * chunkSize + Random.Range(0f, chunkSize);
                float heightNoise = Mathf.PerlinNoise(worldX * 0.0017f, worldZ * 0.0017f);
                BiomeDefinition biome = ResolveBiome(heightNoise);

                if (biome == null || biome.vegetationPrefabs == null || biome.vegetationPrefabs.Length == 0)
                    continue;

                if (Random.value > 0.3f) continue;

                GameObject prefab = biome.vegetationPrefabs[Random.Range(0, biome.vegetationPrefabs.Length)];
                if (prefab == null) continue;
                Vector3 pos = new(worldX, 0f, worldZ);
                Instantiate(prefab, pos, Quaternion.Euler(0f, Random.Range(0, 360f), 0f), parent);
            }
        }

        private BiomeDefinition ResolveBiome(float heightNoise)
        {
            foreach (var biome in biomes)
            {
                if (heightNoise >= biome.minHeight && heightNoise < biome.maxHeight)
                    return biome;
            }
            return biomes.Length > 0 ? biomes[0] : null;
        }
    }
}
