using UnityEngine;

namespace VoxelCraft
{
    public class CraftingSystem : MonoBehaviour
    {
        private ItemData[,] craftGrid = new ItemData[2, 2];

        public void SetItem(int x, int y, ItemData item)
        {
            if (x >= 0 && x < 2 && y >= 0 && y < 2)
                craftGrid[x, y] = item;
        }

        public ItemData GetItem(int x, int y)
        {
            if (x >= 0 && x < 2 && y >= 0 && y < 2)
                return craftGrid[x, y];
            return null;
        }

        public bool Craft()
        {
            if (RecipeManager.Instance.TryCraft(craftGrid, 2, 2, out ItemData result, out int count))
            {
                foreach (var input in craftGrid)
                {
                    if (input != null)
                        InventoryManager.Instance.RemoveItem(input, 1);
                }
                InventoryManager.Instance.AddItem(result, count);
                ClearGrid();
                EventBus.Publish(GameEvent.OnCraftingResult);
                return true;
            }
            return false;
        }

        public void ClearGrid()
        {
            for (int x = 0; x < 2; x++)
                for (int y = 0; y < 2; y++)
                    craftGrid[x, y] = null;
        }
    }
}
