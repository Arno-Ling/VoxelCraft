using UnityEngine;

namespace VoxelCraft
{
    public interface IBlockBehavior
    {
        void OnBlockUpdate(Vector3Int pos);
    }
}
