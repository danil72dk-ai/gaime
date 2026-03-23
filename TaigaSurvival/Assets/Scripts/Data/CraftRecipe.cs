using UnityEngine;

namespace TaigaSurvival.Data
{
    [CreateAssetMenu(menuName = "TaigaSurvival/Craft Recipe")]
    public class CraftRecipe : ScriptableObject
    {
        [System.Serializable]
        public struct Ingredient
        {
            public ItemDefinition item;
            public int amount;
        }

        public string recipeId;
        public string displayName;
        public Ingredient[] ingredients;
        public ItemDefinition output;
        public int outputAmount = 1;
        public float craftTime = 2f;
        public int requiredLevel;
    }
}
