using UnityEngine;

namespace VoxelCraft
{
    [CreateAssetMenu(fileName = "NewRecipe", menuName = "VoxelCraft/Recipe")]
    public class RecipeData : ScriptableObject
    {
        public string recipeName;

        [Header("Input Grid (2x2 or 3x3)")]
        public int gridWidth = 2;
        public int gridHeight = 2;
        public ItemData[] inputs;

        [Header("Output")]
        public ItemData output;
        public int outputCount = 1;
    }
}
