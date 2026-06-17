using System.Collections.Generic;
using UnityEngine;

namespace VoxelCraft
{
    public class BlockDatabase : Singleton<BlockDatabase>
    {
        private Dictionary<int, BlockType> blockRegistry = new Dictionary<int, BlockType>();

        [SerializeField] private BlockType[] allBlockTypes;

        protected override void Awake()
        {
            base.Awake();
            RegisterAll();
        }

        private void RegisterAll()
        {
            blockRegistry.Clear();
            foreach (var block in allBlockTypes)
            {
                if (block != null && !blockRegistry.ContainsKey(block.blockID))
                    blockRegistry.Add(block.blockID, block);
            }
            Debug.Log($"[BlockDatabase] Registered {blockRegistry.Count} block types.");
        }

        public BlockType GetBlock(int id)
        {
            blockRegistry.TryGetValue(id, out BlockType result);
            return result;
        }

        public int GetBlockID(BlockType type)
        {
            if (type == null) return 0;
            return type.blockID;
        }

        public BlockType Air => GetBlock(0);
        public BlockType Grass => GetBlock(1);
        public BlockType Dirt => GetBlock(2);
        public BlockType Stone => GetBlock(3);
        public BlockType Wood => GetBlock(4);
        public BlockType Torch => GetBlock(5);
    }
}
