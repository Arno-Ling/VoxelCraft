namespace VoxelCraft
{
    public interface IFurnace
    {
        float BurnProgress { get; }
        void AddInput(ItemData item);
        void AddFuel(ItemData fuel);
        ItemData GetOutput();
    }
}
