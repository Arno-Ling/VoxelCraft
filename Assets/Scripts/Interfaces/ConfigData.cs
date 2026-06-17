using UnityEngine;

namespace VoxelCraft
{
    [CreateAssetMenu(fileName = "ConfigData", menuName = "VoxelCraft/Game Config")]
    public class ConfigData : ScriptableObject
    {
        public string configName = "Default Config";

        [Header("Player")]
        public float walkSpeed = 5f;
        public float runSpeed = 8f;
        public float jumpForce = 8f;
        public float gravity = -20f;
        public float maxHealth = 20f;
        public float maxHunger = 20f;
        public float hungerDrainInterval = 60f;
        public float hungerDrainSprintMultiplier = 1.5f;
        public float hungerJumpCost = 0.2f;
        public float starvationDamage = 1f;
        public float starvationInterval = 4f;
        public float naturalRegenHungerThreshold = 18f;
        public float naturalRegenAmount = 1f;
        public float naturalRegenInterval = 4f;

        [Header("Interaction")]
        public float reachRange = 5f;
        public int interactRadius = 1;
        public float eatTime = 1.6f;

        [Header("World")]
        public int viewRadius = 3;
        public int chunkWidth = 16;
        public int chunkHeight = 64;
        public int chunkDepth = 16;

        [Header("Day Night")]
        public float dayLengthInMinutes = 15f;
        public float dayTimeRatio = 0.6f;

        [Header("Monsters")]
        public int maxMonsters = 20;
        public float spawnInterval = 5f;
        public float minSpawnDistance = 24f;
        public float maxSpawnDistance = 48f;
        public int maxLightForSpawn = 7;

        [Header("Camera")]
        public float cameraHeight = 15f;
        public float cameraDistance = 10f;
        public float cameraRotationSpeed = 0.2f;
    }
}
