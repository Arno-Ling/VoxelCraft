using UnityEngine;
using UnityEngine.UI;

namespace VoxelCraft
{
    public class CrosshairController : MonoBehaviour
    {
        [Header("UI References")]
        public Image crosshairImage;
        public Sprite defaultSprite;
        public Sprite validSprite;

        private PlayerInteraction interaction;

        void Start()
        {
            interaction = FindObjectOfType<PlayerInteraction>();
            if (crosshairImage == null)
            {
                GameObject go = new GameObject("Crosshair");
                go.transform.SetParent(FindObjectOfType<Canvas>().transform);
                crosshairImage = go.AddComponent<Image>();
                crosshairImage.rectTransform.sizeDelta = new Vector2(20, 20);
                crosshairImage.color = Color.gray;
            }
        }

        void Update()
        {
            if (interaction == null || crosshairImage == null) return;

            bool inRange = interaction.IsInRange;
            bool hasTarget = interaction.HighlightedBlockPos.HasValue;

            if (inRange && hasTarget)
            {
                crosshairImage.color = Color.green;
                crosshairImage.sprite = validSprite;
            }
            else
            {
                crosshairImage.color = Color.gray;
                crosshairImage.sprite = defaultSprite;
            }

            crosshairImage.transform.position = Input.mousePosition;
        }
    }
}
