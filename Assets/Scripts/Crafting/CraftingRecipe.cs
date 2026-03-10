using System.Collections.Generic;
using TaigaSurvival.Inventory;
using UnityEngine;

namespace TaigaSurvival.Crafting
{
    [System.Serializable]
    public struct RecipeIngredient
    {
        public ItemData item;
        public int amount;
    }

    [CreateAssetMenu(menuName = "Taiga/Crafting/Recipe")]
    public class CraftingRecipe : ScriptableObject
    {
        public string recipeId;
        public string displayName;
        public List<RecipeIngredient> ingredients = new();
        public RecipeIngredient output;
        public float craftTime = 2f;
        public int requiredLevel;
        public bool requiresCampfire;
    }
}
