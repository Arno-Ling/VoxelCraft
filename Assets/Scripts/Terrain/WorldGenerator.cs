using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [Header("World Settings")]
    public int worldWidth = 128;
    public int worldHeight = 64;
    public int worldDepth = 128;
    public float noiseScale = 0.05f;
    public int terrainHeight = 20;

    [Header("Block Types")]
    public BlockType grassBlock;
    public BlockType dirtBlock;
    public BlockType stoneBlock;
    public BlockType airBlock;

    [Header("Chunk Settings")]
    public int chunkSize = 16;
    public GameObject chunkPrefab;

    private Dictionary<Vector3Int, BlockType> worldData;

    void Start()
    {
        GenerateWorld();
        BuildAllMeshes();
    }

    void GenerateWorld()
    {
        worldData = new Dictionary<Vector3Int, BlockType>();
        for (int x = 0; x < worldWidth; x++)
        {
            for (int z = 0; z < worldDepth; z++)
            {
                float noise = Mathf.PerlinNoise(x * noiseScale, z * noiseScale);
                int height = Mathf.FloorToInt(noise * terrainHeight + 5);

                for (int y = 0; y < worldHeight; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, z);
                    if (y < height - 3)
                        worldData[pos] = stoneBlock;
                    else if (y < height)
                        worldData[pos] = dirtBlock;
                    else if (y == height)
                        worldData[pos] = grassBlock;
                    else
                        worldData[pos] = airBlock;
                }
            }
        }
    }

    void BuildAllMeshes()
    {
        foreach (var kvp in worldData)
        {
            if (kvp.Value == airBlock || kvp.Value == null) continue;
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.transform.position = kvp.Key;
            cube.transform.parent = this.transform;

            Renderer rend = cube.GetComponent<Renderer>();
            if (kvp.Value == grassBlock)
                rend.material.color = Color.green;
            else if (kvp.Value == dirtBlock)
                rend.material.color = new Color(0.6f, 0.4f, 0.2f);
            else if (kvp.Value == stoneBlock)
                rend.material.color = Color.gray;
        }
    }
}