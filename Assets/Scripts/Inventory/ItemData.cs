using UnityEngine;

namespace VoxelCraft
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "VoxelCraft/Item")]
    public class ItemData : ScriptableObject
    {
        public int id;
        public string itemName;
        public int maxStack = 64;
        public bool isFood = false;
        public float hungerRestore = 0f;
        public GameObject worldPrefab;

        public static ItemData Create(int id, string name, int maxStack = 64)
        {
            ItemData item = ScriptableObject.CreateInstance<ItemData>();
            item.id = id;
            item.itemName = name;
            item.maxStack = maxStack;
            return item;
        }
    }
}
