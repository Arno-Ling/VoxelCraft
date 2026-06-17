namespace VoxelCraft
{
    public interface IWorkstation
    {
        int GridWidth { get; }
        int GridHeight { get; }
        void Open();
        void Close();
    }
}
