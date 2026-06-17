using UnityEngine;

namespace VoxelCraft
{
    public class DayNightCycle : MonoBehaviour
    {
        [Header("References")]
        public Light sunLight;
        public Light moonLight;

        [Header("Settings")]
        public float dayLengthInMinutes = 15f;
        [Range(0f, 1f)] public float timeOfDay = 0.25f;

        [Header("Colors")]
        public Gradient sunColor;
        public Gradient ambientColor;
        public Color nightColor = new Color(0.1f, 0.1f, 0.3f);

        private float dayLength;
        private float sunAngle;

        private float dawnThreshold = 0.23f;
        private float duskThreshold = 0.73f;
        private bool hasTriggeredDawn = false;
        private bool hasTriggeredDusk = false;
        private int lastHour = -1;

        void Start()
        {
            dayLength = dayLengthInMinutes * 60f;
            ConfigData config = GameManager.Instance.configData;
            if (config != null)
                dayLength = config.dayLengthInMinutes * 60f;
        }

        void Update()
        {
            timeOfDay += Time.deltaTime / dayLength;
            if (timeOfDay >= 1f)
                timeOfDay -= 1f;

            sunAngle = timeOfDay * 360f;
            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(sunAngle - 90f, 0, 0);
                sunLight.color = sunColor.Evaluate(timeOfDay);
                sunLight.intensity = IsDaytime ? 1f : 0.1f;
            }

            RenderSettings.ambientLight = IsDaytime
                ? ambientColor.Evaluate(timeOfDay)
                : nightColor;

            RenderSettings.ambientIntensity = IsDaytime ? 1f : 0.3f;

            CheckEvents();
        }

        private void CheckEvents()
        {
            if (timeOfDay >= dawnThreshold && !hasTriggeredDawn)
            {
                hasTriggeredDawn = true;
                hasTriggeredDusk = false;
                EventBus.Publish(GameEvent.OnDawn);
                EventBus.Publish(GameEvent.OnDayStart);
                Debug.Log("[DayNight] Dawn arrived.");
            }

            if (timeOfDay >= duskThreshold && !hasTriggeredDusk)
            {
                hasTriggeredDusk = true;
                hasTriggeredDawn = false;
                EventBus.Publish(GameEvent.OnDusk);
                EventBus.Publish(GameEvent.OnNightStart);
                Debug.Log("[DayNight] Night fell.");
            }

            int currentHour = Mathf.FloorToInt(timeOfDay * 24f);
            if (currentHour != lastHour)
            {
                lastHour = currentHour;
                EventBus.Publish(GameEvent.OnHourChanged);
            }
        }

        public bool IsDaytime => timeOfDay > dawnThreshold && timeOfDay < duskThreshold;
        public bool IsNighttime => !IsDaytime;
        public float TimeOfDay => timeOfDay;
    }
}
