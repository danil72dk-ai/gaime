using System.Collections.Generic;
using UnityEngine;

namespace TaigaSurvival.World
{
    public class ChunkStreamer : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private WorldGenerator worldGenerator;
        [SerializeField] private int activeRadius = 3;
        [SerializeField] private GameObject chunkPrefab;

        private readonly Dictionary<Vector2Int, GameObject> loaded = new();

        private void Update()
        {
            if (player == null || worldGenerator == null || chunkPrefab == null)
            {
                return;
            }

            Vector2Int center = new(
                Mathf.FloorToInt(player.position.x / worldGenerator.ChunkSize),
                Mathf.FloorToInt(player.position.z / worldGenerator.ChunkSize));

            HashSet<Vector2Int> needed = new();
            for (int x = -activeRadius; x <= activeRadius; x++)
            {
                for (int z = -activeRadius; z <= activeRadius; z++)
                {
                    needed.Add(center + new Vector2Int(x, z));
                }
            }

            foreach (var coord in needed)
            {
                if (!loaded.ContainsKey(coord))
                {
                    LoadChunk(coord);
                }
            }

            List<Vector2Int> toUnload = new();
            foreach (var kv in loaded)
            {
                if (!needed.Contains(kv.Key))
                {
                    toUnload.Add(kv.Key);
                }
            }

            foreach (var coord in toUnload)
            {
                Destroy(loaded[coord]);
                loaded.Remove(coord);
            }
        }

        private void LoadChunk(Vector2Int coord)
        {
            Vector3 pos = new(coord.x * worldGenerator.ChunkSize, 0f, coord.y * worldGenerator.ChunkSize);
            GameObject chunk = Instantiate(chunkPrefab, pos, Quaternion.identity, transform);
            chunk.name = $"Chunk_{coord.x}_{coord.y}";
            loaded[coord] = chunk;
        }
    }
}
