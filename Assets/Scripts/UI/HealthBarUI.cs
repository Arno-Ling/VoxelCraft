using UnityEngine;
using UnityEngine.UI;

namespace VoxelCraft
{
    public class HealthBarUI : MonoBehaviour
    {
        public Image[] heartImages;

        void Start()
        {
            EventBus.Subscribe(GameEvent.OnHealthChanged, RefreshUI);
            RefreshUI();
        }

        void OnDestroy()
        {
            EventBus.Unsubscribe(GameEvent.OnHealthChanged, RefreshUI);
        }

        private void RefreshUI()
        {
            PlayerStatus ps = PlayerStatus.Instance;
            if (ps == null) return;

            float health = ps.Health;
            float maxHealth = ps.MaxHealth;
            float heartValue = maxHealth / heartImages.Length;

            for (int i = 0; i < heartImages.Length; i++)
            {
                float heartHealth = (i + 1) * heartValue;
                if (health >= heartHealth)
                    heartImages[i].color = Color.red;
                else if (health >= heartHealth - heartValue)
                    heartImages[i].color = Color.Lerp(Color.gray, Color.red, 0.5f);
                else
                    heartImages[i].color = Color.gray;
            }
        }
    }
}
