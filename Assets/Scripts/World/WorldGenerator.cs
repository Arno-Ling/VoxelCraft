using UnityEngine;

namespace VoxelCraft
{
    public class WorldGenerator
    {
        private BlockDatabase db;

        public WorldGenerator()
        {
            db = BlockDatabase.Instance;
        }

        public void GenerateChunkData(Chunk chunk)
        {
            Vector3Int coord = chunk.ChunkCoord;
            int seed = 0;

            for (int x = 0; x < Chunk.CHUNK_WIDTH; x++)
            {
                for (int z = 0; z < Chunk.CHUNK_DEPTH; z++)
                {
                    int worldX = coord.x * Chunk.CHUNK_WIDTH + x;
                    int worldZ = coord.z * Chunk.CHUNK_DEPTH + z;

                    int height = GetHeight(worldX, worldZ, seed);
                    height = Mathf.Clamp(height, 1, Chunk.CHUNK_HEIGHT - 1);

                    for (int y = 0; y < Chunk.CHUNK_HEIGHT; y++)
                    {
                        Vector3Int pos = new Vector3Int(x, y, z);

                        if (y > height)
                            continue;
                        else if (y == height)
                            chunk.SetBlock(pos, db.Grass);
                        else if (y > height - 3)
                            chunk.SetBlock(pos, db.Dirt);
                        else
                            chunk.SetBlock(pos, db.Stone);
                    }
                }
            }
        }

        public int GetHeight(int x, int z, int seed)
        {
            float noise = Mathf.PerlinNoise((x + seed) * 0.05f, (z + seed) * 0.05f);
            return Mathf.FloorToInt(noise * 20f + 10f);
        }
    }
}
