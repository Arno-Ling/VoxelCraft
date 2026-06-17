using System.Collections.Generic;
using UnityEngine;

namespace VoxelCraft
{
    public class RecipeManager : Singleton<RecipeManager>
    {
        [SerializeField] private RecipeData[] recipes;

        private List<RecipeData> recipeList = new List<RecipeData>();

        protected override void Awake()
        {
            base.Awake();
            if (recipes != null)
                recipeList.AddRange(recipes);
            Debug.Log($"[RecipeManager] Loaded {recipeList.Count} recipes.");
        }

        public bool TryCraft(ItemData[,] grid, int width, int height, out ItemData result, out int count)
        {
            result = null;
            count = 0;

            foreach (var recipe in recipeList)
            {
                if (MatchRecipe(grid, width, height, recipe))
                {
                    result = recipe.output;
                    count = recipe.outputCount;
                    return true;
                }
            }
            return false;
        }

        private bool MatchRecipe(ItemData[,] grid, int width, int height, RecipeData recipe)
        {
            if (width != recipe.gridWidth || height != recipe.gridHeight)
                return false;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    ItemData input = (x < recipe.inputs.Length) ? recipe.inputs[y * width + x] : null;
                    ItemData slot = grid[x, y];

                    if (input == null && slot != null) return false;
                    if (input != null && (slot == null || slot.id != input.id)) return false;
                }
            }
            return true;
        }

        public bool HasItem(int itemID)
        {
            foreach (var recipe in recipeList)
            {
                if (recipe.output != null && recipe.output.id == itemID)
                    return true;
            }
            return false;
        }
    }
}
