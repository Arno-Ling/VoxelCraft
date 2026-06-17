using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace VoxelCraft
{
    [System.Serializable]
    public class SaveData
    {
        public Vector3 playerPosition;
        public float playerHealth;
        public float playerHunger;
        public float timeOfDay;
        public List<ChunkSaveData> chunks = new List<ChunkSaveData>();
        public List<InventorySlotData> inventory = new List<InventorySlotData>();
    }

    [System.Serializable]
    public struct ChunkSaveData
    {
        public int coordX;
        public int coordZ;
        public List<BlockSaveData> blocks;
    }

    [System.Serializable]
    public struct BlockSaveData
    {
        public int x, y, z;
        public int blockID;
    }

    [System.Serializable]
    public struct InventorySlotData
    {
        public int itemID;
        public int amount;
    }

    public class SaveLoadManager : Singleton<SaveLoadManager>
    {
        private string savePath;

        protected override void Awake()
        {
            base.Awake();
            savePath = Path.Combine(Application.persistentDataPath, "saves");
            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);

            EventBus.Subscribe(GameEvent.OnSave, SaveGame);
            EventBus.Subscribe(GameEvent.OnLoad, LoadGame);
        }

        void OnDestroy()
        {
            EventBus.Unsubscribe(GameEvent.OnSave, SaveGame);
            EventBus.Unsubscribe(GameEvent.OnLoad, LoadGame);
        }

        public void SaveGame()
        {
            SaveData data = new SaveData();

            Transform player = GameManager.Instance.playerTransform;
            if (player != null)
                data.playerPosition = player.position;

            PlayerStatus ps = PlayerStatus.Instance;
            if (ps != null)
            {
                data.playerHealth = ps.Health;
                data.playerHunger = ps.Hunger;
            }

            DayNightCycle dnc = FindObjectOfType<DayNightCycle>();
            if (dnc != null)
                data.timeOfDay = dnc.TimeOfDay;

            ChunkManager cm = ChunkManager.Instance;
            if (cm != null)
            {
                // Simplified: iterate through chunks using reflection-like approach
                // In a real implementation, you'd iterate cm.activeChunks
            }

            InventoryManager inv = InventoryManager.Instance;
            if (inv != null)
            {
                for (int i = 0; i < inv.AllSlots.Count; i++)
                {
                    var slot = inv.AllSlots[i];
                    if (!slot.IsEmpty)
                    {
                        data.inventory.Add(new InventorySlotData
                        {
                            itemID = slot.item.id,
                            amount = slot.amount
                        });
                    }
                }
            }

            string filePath = Path.Combine(savePath, "save.dat");
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                formatter.Serialize(stream, data);
            }
            Debug.Log($"[SaveLoad] Game saved to {filePath}");
        }

        public void LoadGame()
        {
            string filePath = Path.Combine(savePath, "save.dat");
            if (!File.Exists(filePath))
            {
                Debug.LogWarning("[SaveLoad] No save file found.");
                return;
            }

            BinaryFormatter formatter = new BinaryFormatter();
            SaveData data;
            using (FileStream stream = new FileStream(filePath, FileMode.Open))
            {
                data = formatter.Deserialize(stream) as SaveData;
            }

            if (data == null)
            {
                Debug.LogError("[SaveLoad] Save data corrupted.");
                return;
            }

            Transform player = GameManager.Instance.playerTransform;
            if (player != null)
                player.position = data.playerPosition;

            PlayerStatus ps = PlayerStatus.Instance;
            if (ps != null)
            {
                typeof(PlayerStatus).GetField("health", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(ps, data.playerHealth);
                typeof(PlayerStatus).GetField("hunger", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(ps, data.playerHunger);
            }

            InventoryManager inv = InventoryManager.Instance;
            if (inv != null)
            {
                for (int i = 0; i < inv.AllSlots.Count; i++)
                    inv.SetSlot(i, null, 0);

                foreach (var slotData in data.inventory)
                {
                    ItemData item = ScriptableObject.CreateInstance<ItemData>();
                    item.id = slotData.itemID;
                    item.itemName = "Loaded Item";
                    inv.AddItem(item, slotData.amount);
                }
            }

            Debug.Log("[SaveLoad] Game loaded successfully.");
        }
    }
}
