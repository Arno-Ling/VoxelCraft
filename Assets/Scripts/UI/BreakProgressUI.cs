using UnityEngine;
using UnityEngine.UI;

namespace VoxelCraft
{
    public class BreakProgressUI : MonoBehaviour
    {
        public Image progressImage;
        private PlayerInteraction interaction;

        void Start()
        {
            interaction = FindObjectOfType<PlayerInteraction>();
            if (progressImage == null)
            {
                GameObject go = new GameObject("BreakProgress");
                go.transform.SetParent(FindObjectOfType<Canvas>().transform);
                progressImage = go.AddComponent<Image>();
                progressImage.rectTransform.sizeDelta = new Vector2(40, 40);
                progressImage.color = new Color(1, 1, 1, 0.5f);
                progressImage.fillMethod = Image.FillMethod.Radial360;
                progressImage.fillOrigin = (int)Image.Origin360.Top;
                progressImage.fillClockwise = false;
            }
            progressImage.gameObject.SetActive(false);
            EventBus.Subscribe(GameEvent.OnBreakProgress, UpdateProgress);
        }

        void OnDestroy()
        {
            EventBus.Unsubscribe(GameEvent.OnBreakProgress, UpdateProgress);
        }

        private void UpdateProgress()
        {
            if (interaction == null) return;
            float progress = interaction.GetBreakProgress();

            if (progress > 0 && progress < 1f)
            {
                progressImage.gameObject.SetActive(true);
                progressImage.fillAmount = progress;
                progressImage.transform.position = Input.mousePosition;
            }
            else
            {
                progressImage.gameObject.SetActive(false);
            }
        }
    }
}
