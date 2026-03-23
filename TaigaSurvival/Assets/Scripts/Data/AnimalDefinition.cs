using UnityEngine;

namespace TaigaSurvival.Data
{
    public enum AnimalBehaviorType { PackPredator, TerritorialPredator, Herbivore, Fish }

    [CreateAssetMenu(menuName = "TaigaSurvival/Animal Definition")]
    public class AnimalDefinition : ScriptableObject
    {
        public string animalId;
        public string displayName;
        public AnimalBehaviorType behaviorType;
        public float moveSpeed = 3.5f;
        public float detectionRange = 20f;
        public float attackDamage = 10f;
        public float territoryRadius = 35f;
        public int groupSize = 1;
        public GameObject prefab;
    }
}
