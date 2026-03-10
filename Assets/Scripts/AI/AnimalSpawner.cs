using System.Collections.Generic;
using UnityEngine;

namespace TaigaSurvival.AI
{
    public class AnimalSpawner : MonoBehaviour
    {
        [System.Serializable]
        public class SpawnEntry
        {
            public AnimalType type;
            public GameObject prefab;
            public int count;
            public float radius;
        }

        [SerializeField] private Transform player;
        [SerializeField] private List<SpawnEntry> entries = new();

        private readonly List<GameObject> spawned = new();

        private void Start()
        {
            foreach (var entry in entries)
            {
                Spawn(entry);
            }
        }

        private void Spawn(SpawnEntry entry)
        {
            if (entry.prefab == null)
            {
                return;
            }

            for (int i = 0; i < entry.count; i++)
            {
                Vector2 offset = Random.insideUnitCircle * entry.radius;
                Vector3 pos = transform.position + new Vector3(offset.x, 0f, offset.y);
                GameObject go = Instantiate(entry.prefab, pos, Quaternion.identity);

                AnimalAI ai = go.GetComponent<AnimalAI>();
                if (ai != null)
                {
                    ai.SetPlayer(player);
                }

                spawned.Add(go);
            }
        }
    }
}
