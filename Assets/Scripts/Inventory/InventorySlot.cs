using System;

namespace VoxelCraft
{
    [Serializable]
    public class InventorySlot
    {
        public ItemData item;
        public int amount;

        public InventorySlot()
        {
            item = null;
            amount = 0;
        }

        public InventorySlot(ItemData item, int amount)
        {
            this.item = item;
            this.amount = amount;
        }

        public bool IsEmpty => item == null || amount <= 0;
        public bool CanStack(ItemData other) => item != null && other != null && item.id == other.id && amount < item.maxStack;
        public int RemainingSpace => item != null ? item.maxStack - amount : 0;
    }
}
