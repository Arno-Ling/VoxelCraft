using System.Collections;
using UnityEngine;

namespace VoxelCraft
{
    public class PlantGrowth : MonoBehaviour
    {
        private DayNightCycle dayNight;
        private bool isPlanted = false;
        private float growthTime = 60f;
        private float currentGrowth = 0f;

        void Start()
        {
            dayNight = FindObjectOfType<DayNightCycle>();
            EventBus.Subscribe(GameEvent.OnDawn, OnNewDay);
        }

        void OnDestroy()
        {
            EventBus.Unsubscribe(GameEvent.OnDawn, OnNewDay);
        }

        private void OnNewDay()
        {
            if (isPlanted)
                currentGrowth += 30f;
            if (currentGrowth >= growthTime)
                OnFullyGrown();
        }

        private void OnFullyGrown()
        {
            Debug.Log("[Plant] Fully grown!");
        }

        public void Plant()
        {
            isPlanted = true;
        }
    }
}
