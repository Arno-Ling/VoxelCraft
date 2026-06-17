using System.Collections;
using UnityEngine;

namespace VoxelCraft
{
    public class SimpleCameraFollow : MonoBehaviour
    {
        public Transform target;
        public float height = 15f;
        public float distance = 10f;

        private int currentAngleIndex = 0;
        private float targetAngle;
        private float currentAngle;
        private Coroutine rotateCoroutine;

        private ConfigData config;

        void Start()
        {
            config = GameManager.Instance.configData;
            if (config != null)
            {
                height = config.cameraHeight;
                distance = config.cameraDistance;
            }
            currentAngle = targetAngle = -45f;
            UpdatePosition();
        }

        void LateUpdate()
        {
            if (target == null) return;

            currentAngle = Mathf.LerpAngle(currentAngle, targetAngle, 0.1f);
            UpdatePosition();

            if (Input.GetMouseButtonDown(2))
                Rotate90();
        }

        private void UpdatePosition()
        {
            float rad = currentAngle * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad)).normalized;
            transform.position = target.position + dir * distance + Vector3.up * height;
            transform.LookAt(target.position + Vector3.up * 1.5f);
        }

        public void Rotate90()
        {
            if (rotateCoroutine != null)
                StopCoroutine(rotateCoroutine);
            rotateCoroutine = StartCoroutine(SmoothRotate());
        }

        private IEnumerator SmoothRotate()
        {
            float startAngle = targetAngle;
            float endAngle = targetAngle + 90f;
            targetAngle = endAngle;
            float duration = 0.2f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                currentAngle = Mathf.LerpAngle(startAngle, endAngle, t);
                UpdatePosition();
                yield return null;
            }
            currentAngle = endAngle;
            UpdatePosition();
        }
    }
}
