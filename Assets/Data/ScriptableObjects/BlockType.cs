using UnityEngine;

[CreateAssetMenu(fileName = "NewBlockType", menuName = "Voxel/Block Type")]
public class BlockType : ScriptableObject
{
    public string blockName;
    public bool isSolid = true;
    public bool isTransparent = false;
    public int textureIndex;
}