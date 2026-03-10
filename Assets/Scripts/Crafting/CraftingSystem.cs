using System.Collections.Generic;
using TaigaSurvival.Inventory;
using TaigaSurvival.Progression;
using UnityEngine;

namespace TaigaSurvival.Crafting
{
    public class CraftingSystem : MonoBehaviour
    {
        [SerializeField] private InventorySystem inventory;
        [SerializeField] private ProgressionSystem progression;
        [SerializeField] private List<CraftingRecipe> allRecipes = new();

        public IEnumerable<CraftingRecipe> GetAvailableRecipes(bool nearCampfire)
        {
            foreach (var recipe in allRecipes)
            {
                if (progression.CurrentLevel < recipe.requiredLevel)
                {
                    continue;
                }

                if (recipe.requiresCampfire && !nearCampfire)
                {
                    continue;
                }

                yield return recipe;
            }
        }

        public bool CanCraft(CraftingRecipe recipe)
        {
            foreach (var ingredient in recipe.ingredients)
            {
                if (!inventory.HasItems(ingredient.item, ingredient.amount))
                {
                    return false;
                }
            }

            return true;
        }

        public bool TryCraft(CraftingRecipe recipe)
        {
            if (!CanCraft(recipe))
            {
                return false;
            }

            foreach (var ingredient in recipe.ingredients)
            {
                inventory.Remove(ingredient.item, ingredient.amount);
            }

            bool added = inventory.TryAdd(recipe.output.item, recipe.output.amount);
            if (added)
            {
                progression.AddExperience(15);
            }

            return added;
        }
    }
}
