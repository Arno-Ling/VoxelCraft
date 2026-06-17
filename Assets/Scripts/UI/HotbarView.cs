using UnityEngine;
using UnityEngine.UI;

namespace VoxelCraft
{
    public class HotbarView : MonoBehaviour
    {
        public Transform hotbarGrid;
        public GameObject slotPrefab;
        public Image selectionImage;

        private Image[] slotImages;
        private Text[] slotTexts;

        void Start()
        {
            CreateHotbarSlots();
            EventBus.Subscribe(GameEvent.OnInventoryChanged, RefreshHotbar);
            EventBus.Subscribe(GameEvent.OnHotbarSelectionChanged, UpdateSelection);
            RefreshHotbar();
        }

        void OnDestroy()
        {
            EventBus.Unsubscribe(GameEvent.OnInventoryChanged, RefreshHotbar);
            EventBus.Unsubscribe(GameEvent.OnHotbarSelectionChanged, UpdateSelection);
        }

        private void CreateHotbarSlots()
        {
            int size = InventoryManager.HOTBAR_SIZE;
            slotImages = new Image[size];
            slotTexts = new Text[size];

            for (int i = 0; i < size; i++)
            {
                GameObject slot = Instantiate(slotPrefab, hotbarGrid);
                slotImages[i] = slot.GetComponent<Image>();
                slotTexts[i] = slot.GetComponentInChildren<Text>();
            }
        }

        private void RefreshHotbar()
        {
            InventoryManager inv = InventoryManager.Instance;
            for (int i = 0; i < InventoryManager.HOTBAR_SIZE; i++)
            {
                var slot = inv.GetSlot(i);
                if (slot != null && !slot.IsEmpty)
                {
                    slotImages[i].color = Color.white;
                    if (slotTexts[i] != null)
                        slotTexts[i].text = slot.amount > 1 ? slot.amount.ToString() : "";
                }
                else
                {
                    slotImages[i].color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
                    if (slotTexts[i] != null)
                        slotTexts[i].text = "";
                }
            }
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            if (selectionImage == null) return;
            int index = InventoryManager.Instance.SelectedHotbarIndex;
            selectionImage.transform.SetParent(hotbarGrid.GetChild(index));
            selectionImage.transform.localPosition = Vector3.zero;
        }
    }
}
