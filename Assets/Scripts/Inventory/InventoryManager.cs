using System.Collections.Generic;
using UnityEngine;

namespace VoxelCraft
{
    public class InventoryManager : Singleton<InventoryManager>
    {
        public const int HOTBAR_SIZE = 9;
        public const int INVENTORY_SIZE = 36;

        private List<InventorySlot> slots = new List<InventorySlot>();
        private int selectedHotbarIndex = 0;

        public bool IsOpen { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            for (int i = 0; i < INVENTORY_SIZE; i++)
                slots.Add(new InventorySlot());
        }

        void Update()
        {
            for (int i = 0; i < HOTBAR_SIZE; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    selectedHotbarIndex = i;
                    EventBus.Publish(GameEvent.OnHotbarSelectionChanged);
                }
            }

            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0)
            {
                selectedHotbarIndex = (selectedHotbarIndex - (int)Mathf.Sign(scroll) + HOTBAR_SIZE) % HOTBAR_SIZE;
                EventBus.Publish(GameEvent.OnHotbarSelectionChanged);
            }

            if (Input.GetKeyDown(KeyCode.B))
            {
                IsOpen = !IsOpen;
                EventBus.Publish(GameEvent.OnInventoryChanged);
            }
        }

        public bool AddItem(ItemData item, int count = 1)
        {
            int remaining = count;

            foreach (var slot in slots)
            {
                if (!slot.IsEmpty && slot.item.id == item.id && slot.amount < slot.item.maxStack)
                {
                    int canAdd = Mathf.Min(remaining, slot.RemainingSpace);
                    slot.amount += canAdd;
                    remaining -= canAdd;
                    if (remaining <= 0)
                    {
                        EventBus.Publish(GameEvent.OnInventoryChanged);
                        return true;
                    }
                }
            }

            foreach (var slot in slots)
            {
                if (slot.IsEmpty)
                {
                    int toAdd = Mathf.Min(remaining, item.maxStack);
                    slot.item = item;
                    slot.amount = toAdd;
                    remaining -= toAdd;
                    if (remaining <= 0)
                    {
                        EventBus.Publish(GameEvent.OnInventoryChanged);
                        return true;
                    }
                }
            }

            if (remaining > 0)
            {
                Debug.LogWarning("[Inventory] Not enough space!");
                EventBus.Publish(GameEvent.OnInventoryChanged);
                return false;
            }
            return true;
        }

        public void RemoveItem(ItemData item, int count = 1)
        {
            int remaining = count;
            for (int i = slots.Count - 1; i >= 0; i--)
            {
                if (!slots[i].IsEmpty && slots[i].item.id == item.id)
                {
                    int toRemove = Mathf.Min(remaining, slots[i].amount);
                    slots[i].amount -= toRemove;
                    remaining -= toRemove;
                    if (slots[i].amount <= 0)
                        slots[i].item = null;
                    if (remaining <= 0) break;
                }
            }
            EventBus.Publish(GameEvent.OnInventoryChanged);
        }

        public bool HasItem(ItemData item, int count = 1)
        {
            int total = 0;
            foreach (var slot in slots)
            {
                if (!slot.IsEmpty && slot.item.id == item.id)
                    total += slot.amount;
            }
            return total >= count;
        }

        public int GetItemCount(int itemID)
        {
            int total = 0;
            foreach (var slot in slots)
            {
                if (!slot.IsEmpty && slot.item.id == itemID)
                    total += slot.amount;
            }
            return total;
        }

        public ItemData GetSelectedItem()
        {
            return slots[selectedHotbarIndex].item;
        }

        public InventorySlot GetSlot(int index)
        {
            if (index >= 0 && index < slots.Count)
                return slots[index];
            return null;
        }

        public int SelectedHotbarIndex => selectedHotbarIndex;
        public List<InventorySlot> AllSlots => slots;

        public void SetSlot(int index, ItemData item, int amount)
        {
            if (index >= 0 && index < slots.Count)
            {
                slots[index].item = item;
                slots[index].amount = amount;
            }
        }
    }
}
