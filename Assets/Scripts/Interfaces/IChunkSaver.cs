namespace VoxelCraft
{
    public interface IChunkSaver
    {
        void Save(Chunk chunk, string path);
        ChunkData Load(string path);
    }
}
