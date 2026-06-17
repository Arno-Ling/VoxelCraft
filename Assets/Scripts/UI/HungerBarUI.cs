using UnityEngine;
using UnityEngine.UI;

namespace VoxelCraft
{
    public class HungerBarUI : MonoBehaviour
    {
        public Image[] hungerIcons;

        void Start()
        {
            EventBus.Subscribe(GameEvent.OnHungerChanged, RefreshUI);
            RefreshUI();
        }

        void OnDestroy()
        {
            EventBus.Unsubscribe(GameEvent.OnHungerChanged, RefreshUI);
        }

        private void RefreshUI()
        {
            PlayerStatus ps = PlayerStatus.Instance;
            if (ps == null) return;

            float hunger = ps.Hunger;
            float maxHunger = ps.MaxHunger;
            float iconValue = maxHunger / hungerIcons.Length;

            for (int i = 0; i < hungerIcons.Length; i++)
            {
                float iconHunger = (i + 1) * iconValue;
                if (hunger >= iconHunger)
                    hungerIcons[i].color = new Color(0.8f, 0.6f, 0.2f);
                else if (hunger >= iconHunger - iconValue)
                    hungerIcons[i].color = Color.Lerp(Color.gray, new Color(0.8f, 0.6f, 0.2f), 0.5f);
                else
                    hungerIcons[i].color = Color.gray;
            }
        }
    }
}
