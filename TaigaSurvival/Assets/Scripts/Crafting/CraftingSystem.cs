using System.Collections;
using UnityEngine;
using TaigaSurvival.Data;
using TaigaSurvival.Inventory;

namespace TaigaSurvival.Crafting
{
    public class CraftingSystem : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;

        public bool CanCraft(CraftRecipe recipe)
        {
            if (recipe == null || inventory == null) return false;

            foreach (var ingredient in recipe.ingredients)
            {
                if (ingredient.item == null || inventory.Count(ingredient.item) < ingredient.amount)
                    return false;
            }

            return true;
        }

        public void Craft(CraftRecipe recipe)
        {
            if (!CanCraft(recipe)) return;
            StartCoroutine(CraftRoutine(recipe));
        }

        private IEnumerator CraftRoutine(CraftRecipe recipe)
        {
            yield return new WaitForSeconds(recipe.craftTime);

            foreach (var ingredient in recipe.ingredients)
                inventory.Consume(ingredient.item, ingredient.amount);

            inventory.AddItem(recipe.output, recipe.outputAmount);
        }
    }
}
