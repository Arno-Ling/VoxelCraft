namespace VoxelCraft
{
    public interface ITerrainGenerator
    {
        int GetHeight(int x, int z, int seed);
        BlockType GetBlockAt(int x, int y, int z, int height);
    }
}
