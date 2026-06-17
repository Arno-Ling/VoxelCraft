using UnityEngine;
using UnityEngine.UI;

namespace VoxelCraft
{
    public class InventoryView : MonoBehaviour
    {
        public GameObject inventoryPanel;
        public Transform slotGrid;
        public GameObject slotPrefab;
        public Image selectedHighlight;

        private Image[] slotImages;
        private Text[] slotTexts;
        private bool isInitialized = false;

        void Start()
        {
            inventoryPanel.SetActive(false);
            EventBus.Subscribe(GameEvent.OnInventoryChanged, RefreshUI);
            EventBus.Subscribe(GameEvent.OnHotbarSelectionChanged, RefreshHighlight);
            InitializeSlots();
        }

        void OnDestroy()
        {
            EventBus.Unsubscribe(GameEvent.OnInventoryChanged, RefreshUI);
            EventBus.Unsubscribe(GameEvent.OnHotbarSelectionChanged, RefreshHighlight);
        }

        private void InitializeSlots()
        {
            if (isInitialized) return;
            InventoryManager inv = InventoryManager.Instance;
            int count = inv.AllSlots.Count;

            slotImages = new Image[count];
            slotTexts = new Text[count];

            for (int i = 0; i < count; i++)
            {
                GameObject slot = Instantiate(slotPrefab, slotGrid);
                slotImages[i] = slot.GetComponent<Image>();
                slotTexts[i] = slot.GetComponentInChildren<Text>();
            }
            isInitialized = true;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.B))
                inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        }

        private void RefreshUI()
        {
            if (!isInitialized) return;
            InventoryManager inv = InventoryManager.Instance;
            for (int i = 0; i < inv.AllSlots.Count && i < slotImages.Length; i++)
            {
                var slot = inv.AllSlots[i];
                if (!slot.IsEmpty)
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
            RefreshHighlight();
        }

        private void RefreshHighlight()
        {
            if (selectedHighlight == null) return;
            InventoryManager inv = InventoryManager.Instance;
            selectedHighlight.transform.SetParent(slotGrid.GetChild(inv.SelectedHotbarIndex));
            selectedHighlight.transform.localPosition = Vector3.zero;
        }
    }
}
