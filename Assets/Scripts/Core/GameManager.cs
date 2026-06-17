using UnityEngine;

namespace VoxelCraft
{
    public class GameManager : Singleton<GameManager>
    {
        [Header("Config")]
        public ConfigData configData;

        [Header("Player Reference")]
        public Transform playerTransform;

        private void Start()
        {
            Application.targetFrameRate = 60;
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;

            if (configData != null)
                Debug.Log("[GameManager] Config loaded: " + configData.configName);
            else
                Debug.LogWarning("[GameManager] No ConfigData assigned!");

            Debug.Log("[GameManager] VoxelCraft initialized.");
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5))
                EventBus.Publish(GameEvent.OnSave);

            if (Input.GetKeyDown(KeyCode.F9))
                EventBus.Publish(GameEvent.OnLoad);
        }
    }
}
