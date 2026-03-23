using UnityEngine;
using TaigaSurvival.World;

namespace TaigaSurvival.Data
{
    [CreateAssetMenu(menuName = "TaigaSurvival/Biome Definition")]
    public class BiomeDefinition : ScriptableObject
    {
        public BiomeType biomeType;
        public float minHeight;
        public float maxHeight;
        [Range(0f, 1f)] public float moisture;
        public GameObject[] vegetationPrefabs;
        public GameObject[] pointOfInterestPrefabs;
    }
}
