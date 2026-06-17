namespace VoxelCraft
{
    public interface IRecipeMatcher
    {
        bool Match(int[,] grid, out ItemData output, out int count);
    }
}
