using UnityEngine;

namespace VoxelCraft
{
    [CreateAssetMenu(fileName = "NewBlockType", menuName = "VoxelCraft/Block Type")]
    public class BlockType : ScriptableObject
    {
        public int blockID;
        public string blockName;
        public bool isSolid = true;
        public bool isTransparent = false;
        public bool isEmissive = false;
        public float hardness = 2f;

        [Header("Texture Atlas UV (slots 0-15)")]
        public int topTextureSlot;
        public int bottomTextureSlot;
        public int sideTextureSlot;

        public Vector4 GetUVs(int slot)
        {
            float atlasSize = 16f;
            float uvSize = 1f / atlasSize;
            int x = slot % 4;
            int y = slot / 4;
            return new Vector4(x * uvSize, y * uvSize, uvSize, uvSize);
        }
    }
}
