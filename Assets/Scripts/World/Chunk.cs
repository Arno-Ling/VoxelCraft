using System.Collections.Generic;
using UnityEngine;

namespace VoxelCraft
{
    public class ChunkData
    {
        public Vector3Int chunkPosition;
        public Dictionary<Vector3Int, int> blockData;
    }

    public class Chunk : MonoBehaviour
    {
        public const int CHUNK_WIDTH = 16;
        public const int CHUNK_HEIGHT = 64;
        public const int CHUNK_DEPTH = 16;

        public Vector3Int ChunkCoord { get; private set; }

        private Dictionary<Vector3Int, BlockType> blocks = new Dictionary<Vector3Int, BlockType>();
        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;
        private MeshCollider meshCollider;
        private bool isDirty = false;

        void Awake()
        {
            meshFilter = gameObject.AddComponent<MeshFilter>();
            meshRenderer = gameObject.AddComponent<MeshRenderer>();
            meshCollider = gameObject.AddComponent<MeshCollider>();
        }

        public void Initialize(Vector3Int coord)
        {
            ChunkCoord = coord;
            transform.position = new Vector3(coord.x * CHUNK_WIDTH, 0, coord.z * CHUNK_DEPTH);
            gameObject.name = $"Chunk [{coord.x},{coord.z}]";
        }

        public void SetBlock(Vector3Int localPos, BlockType type)
        {
            if (type == null || type.blockID == 0)
                blocks.Remove(localPos);
            else
                blocks[localPos] = type;
            isDirty = true;
        }

        public BlockType GetBlock(Vector3Int localPos)
        {
            blocks.TryGetValue(localPos, out BlockType result);
            return result;
        }

        public bool IsBlockAt(Vector3Int localPos, out BlockType type)
        {
            return blocks.TryGetValue(localPos, out type);
        }

        public bool HasBlocks()
        {
            return blocks.Count > 0;
        }

        public void RebuildMesh()
        {
            if (!isDirty && meshFilter.sharedMesh != null) return;

            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            List<Vector2> uvs = new List<Vector2>();
            List<Vector3> normals = new List<Vector3>();
            int vertCount = 0;

            Vector3Int pos;
            for (int x = 0; x < CHUNK_WIDTH; x++)
            {
                for (int y = 0; y < CHUNK_HEIGHT; y++)
                {
                    for (int z = 0; z < CHUNK_DEPTH; z++)
                    {
                        pos = new Vector3Int(x, y, z);
                        if (!blocks.TryGetValue(pos, out BlockType block))
                            continue;
                        if (block == null || block.isTransparent)
                            continue;

                        AddMeshData(pos, block, vertices, triangles, uvs, normals, ref vertCount);
                    }
                }
            }

            Mesh mesh = new Mesh();
            mesh.vertices = vertices.ToArray();
            mesh.triangles = triangles.ToArray();
            mesh.uv = uvs.ToArray();
            mesh.normals = normals.ToArray();
            mesh.RecalculateBounds();

            meshFilter.sharedMesh = mesh;
            meshCollider.sharedMesh = mesh;
            isDirty = false;
        }

        private void AddMeshData(Vector3Int pos, BlockType block,
            List<Vector3> verts, List<int> tris, List<Vector2> uvs, List<Vector3> normals,
            ref int vertCount)
        {
            Vector3 blockPos = new Vector3(pos.x, pos.y, pos.z);

            if (IsFaceExposed(pos, Vector3Int.up))
                AddFace(blockPos, Vector3Int.up, block.topTextureSlot, verts, tris, uvs, normals, ref vertCount);
            if (IsFaceExposed(pos, Vector3Int.down))
                AddFace(blockPos, Vector3Int.down, block.bottomTextureSlot, verts, tris, uvs, normals, ref vertCount);
            if (IsFaceExposed(pos, Vector3Int.left))
                AddFace(blockPos, Vector3Int.left, block.sideTextureSlot, verts, tris, uvs, normals, ref vertCount);
            if (IsFaceExposed(pos, Vector3Int.right))
                AddFace(blockPos, Vector3Int.right, block.sideTextureSlot, verts, tris, uvs, normals, ref vertCount);
            if (IsFaceExposed(pos, Vector3Int.forward))
                AddFace(blockPos, Vector3Int.forward, block.sideTextureSlot, verts, tris, uvs, normals, ref vertCount);
            if (IsFaceExposed(pos, Vector3Int.back))
                AddFace(blockPos, Vector3Int.back, block.sideTextureSlot, verts, tris, uvs, normals, ref vertCount);
        }

        private bool IsFaceExposed(Vector3Int blockPos, Vector3Int direction)
        {
            Vector3Int neighbor = blockPos + direction;
            if (neighbor.x < 0 || neighbor.x >= CHUNK_WIDTH ||
                neighbor.y < 0 || neighbor.y >= CHUNK_HEIGHT ||
                neighbor.z < 0 || neighbor.z >= CHUNK_DEPTH)
                return true;
            BlockType neighborBlock;
            if (!blocks.TryGetValue(neighbor, out neighborBlock))
                return true;
            return neighborBlock == null || neighborBlock.isTransparent;
        }

        private void AddFace(Vector3Int pos, Vector3Int normal, int texSlot,
            List<Vector3> verts, List<int> tris, List<Vector2> uvs, List<Vector3> normals,
            ref int vertCount)
        {
            Vector3 center = new Vector3(pos.x + 0.5f, pos.y + 0.5f, pos.z + 0.5f);
            Vector3 right = Vector3.zero, up = Vector3.zero;

            if (normal == Vector3Int.up) { right = Vector3.right; up = Vector3.forward; }
            else if (normal == Vector3Int.down) { right = Vector3.right; up = Vector3.back; }
            else if (normal == Vector3Int.left) { right = Vector3.back; up = Vector3.up; }
            else if (normal == Vector3Int.right) { right = Vector3.forward; up = Vector3.up; }
            else if (normal == Vector3Int.forward) { right = Vector3.right; up = Vector3.up; }
            else if (normal == Vector3Int.back) { right = Vector3.left; up = Vector3.up; }

            Vector3 halfRight = right * 0.5f;
            Vector3 halfUp = up * 0.5f;

            verts.Add(center - halfRight - halfUp);
            verts.Add(center + halfRight - halfUp);
            verts.Add(center + halfRight + halfUp);
            verts.Add(center - halfRight + halfUp);

            tris.Add(vertCount);
            tris.Add(vertCount + 1);
            tris.Add(vertCount + 2);
            tris.Add(vertCount);
            tris.Add(vertCount + 2);
            tris.Add(vertCount + 3);

            Vector4 uvData = block.GetUVs(texSlot);
            uvs.Add(new Vector2(uvData.x, uvData.y));
            uvs.Add(new Vector2(uvData.x + uvData.z, uvData.y));
            uvs.Add(new Vector2(uvData.x + uvData.z, uvData.y + uvData.w));
            uvs.Add(new Vector2(uvData.x, uvData.y + uvData.w));

            normals.Add(normal);
            normals.Add(normal);
            normals.Add(normal);
            normals.Add(normal);

            vertCount += 4;
        }

        public Dictionary<Vector3Int, BlockType> GetAllBlocks()
        {
            return blocks;
        }

        public void SetAllBlocks(Dictionary<Vector3Int, BlockType> data)
        {
            blocks = data;
            isDirty = true;
        }

        public bool IsDirty
        {
            get { return isDirty; }
            set { isDirty = value; }
        }
    }
}
