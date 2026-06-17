using System.Collections.Generic;
using UnityEngine;

namespace VoxelCraft
{
    public class ChunkManager : Singleton<ChunkManager>
    {
        [Header("Chunk Settings")]
        public int viewRadius = 3;
        public GameObject chunkPrefab;

        private Dictionary<Vector3Int, Chunk> activeChunks = new Dictionary<Vector3Int, Chunk>();
        private Transform playerTransform;

        private Vector3Int lastPlayerChunkCoord;
        private Queue<Chunk> rebuildQueue = new Queue<Chunk>();

        private WorldGenerator worldGenerator;

        protected override void Awake()
        {
            base.Awake();
            worldGenerator = new WorldGenerator();
        }

        private void Start()
        {
            playerTransform = GameManager.Instance.playerTransform;
            if (playerTransform == null)
            {
                Debug.LogError("[ChunkManager] No player transform assigned in GameManager!");
                return;
            }
            lastPlayerChunkCoord = GetChunkCoord(playerTransform.position);
            UpdateChunks();
        }

        private void Update()
        {
            if (playerTransform == null) return;
            Vector3Int currentCoord = GetChunkCoord(playerTransform.position);
            if (currentCoord != lastPlayerChunkCoord)
            {
                lastPlayerChunkCoord = currentCoord;
                UpdateChunks();
            }
            ProcessRebuildQueue();
        }

        private Vector3Int GetChunkCoord(Vector3 worldPos)
        {
            int x = Mathf.FloorToInt(worldPos.x / Chunk.CHUNK_WIDTH);
            int z = Mathf.FloorToInt(worldPos.z / Chunk.CHUNK_DEPTH);
            return new Vector3Int(x, 0, z);
        }

        private void UpdateChunks()
        {
            HashSet<Vector3Int> shouldExist = new HashSet<Vector3Int>();

            for (int x = -viewRadius; x <= viewRadius; x++)
            {
                for (int z = -viewRadius; z <= viewRadius; z++)
                {
                    Vector3Int coord = new Vector3Int(lastPlayerChunkCoord.x + x, 0, lastPlayerChunkCoord.z + z);
                    shouldExist.Add(coord);

                    if (!activeChunks.ContainsKey(coord))
                        CreateChunk(coord);
                }
            }

            List<Vector3Int> toRemove = new List<Vector3Int>();
            foreach (var kvp in activeChunks)
            {
                if (!shouldExist.Contains(kvp.Key))
                    toRemove.Add(kvp.Key);
            }
            foreach (var coord in toRemove)
                UnloadChunk(coord);
        }

        private void CreateChunk(Vector3Int coord)
        {
            GameObject go = Instantiate(chunkPrefab, transform);
            Chunk chunk = go.GetComponent<Chunk>();
            chunk.Initialize(coord);

            worldGenerator.GenerateChunkData(chunk);
            chunk.IsDirty = true;
            rebuildQueue.Enqueue(chunk);

            activeChunks[coord] = chunk;
        }

        private void UnloadChunk(Vector3Int coord)
        {
            if (activeChunks.TryGetValue(coord, out Chunk chunk))
            {
                activeChunks.Remove(coord);
                Destroy(chunk.gameObject);
            }
        }

        private void ProcessRebuildQueue()
        {
            int processed = 0;
            while (rebuildQueue.Count > 0 && processed < 3)
            {
                Chunk chunk = rebuildQueue.Dequeue();
                if (chunk != null)
                    chunk.RebuildMesh();
                processed++;
            }
        }

        public Chunk GetChunkAt(Vector3 worldPos)
        {
            Vector3Int coord = GetChunkCoord(worldPos);
            activeChunks.TryGetValue(coord, out Chunk chunk);
            return chunk;
        }

        public Chunk GetChunkByCoord(Vector3Int coord)
        {
            Vector3Int key = new Vector3Int(coord.x, 0, coord.z);
            activeChunks.TryGetValue(key, out Chunk chunk);
            return chunk;
        }

        public void SetBlock(Vector3 worldPos, BlockType type)
        {
            Chunk chunk = GetChunkAt(worldPos);
            if (chunk == null) return;

            Vector3 localPos = worldPos - chunk.transform.position;
            Vector3Int blockPos = new Vector3Int(
                Mathf.FloorToInt(localPos.x),
                Mathf.FloorToInt(localPos.y),
                Mathf.FloorToInt(localPos.z)
            );

            if (blockPos.x < 0 || blockPos.x >= Chunk.CHUNK_WIDTH ||
                blockPos.y < 0 || blockPos.y >= Chunk.CHUNK_HEIGHT ||
                blockPos.z < 0 || blockPos.z >= Chunk.CHUNK_DEPTH)
                return;

            chunk.SetBlock(blockPos, type);
            chunk.RebuildMesh();
        }

        public BlockType GetBlock(Vector3 worldPos)
        {
            Chunk chunk = GetChunkAt(worldPos);
            if (chunk == null) return BlockDatabase.Instance.Air;

            Vector3 localPos = worldPos - chunk.transform.position;
            Vector3Int blockPos = new Vector3Int(
                Mathf.FloorToInt(localPos.x),
                Mathf.FloorToInt(localPos.y),
                Mathf.FloorToInt(localPos.z)
            );

            BlockType result = chunk.GetBlock(blockPos);
            return result ?? BlockDatabase.Instance.Air;
        }

        public bool HasBlock(Vector3 worldPos, out BlockType type)
        {
            Chunk chunk = GetChunkAt(worldPos);
            if (chunk == null) { type = null; return false; }

            Vector3 localPos = worldPos - chunk.transform.position;
            Vector3Int blockPos = new Vector3Int(
                Mathf.FloorToInt(localPos.x),
                Mathf.FloorToInt(localPos.y),
                Mathf.FloorToInt(localPos.z)
            );

            return chunk.IsBlockAt(blockPos, out type);
        }

        public Vector3Int WorldToBlockPos(Vector3 worldPos)
        {
            return new Vector3Int(
                Mathf.FloorToInt(worldPos.x),
                Mathf.FloorToInt(worldPos.y),
                Mathf.FloorToInt(worldPos.z)
            );
        }

        public int ActiveChunkCount => activeChunks.Count;
    }
}
