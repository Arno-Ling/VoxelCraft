using System.Collections;
using UnityEngine;

namespace VoxelCraft
{
    public class ItemPickup : MonoBehaviour
    {
        private ItemData itemData;
        private int amount = 1;
        private Rigidbody rb;
        private Collider col;
        private bool canPickup = false;
        private Transform player;

        void Awake()
        {
            rb = gameObject.AddComponent<Rigidbody>();
            col = GetComponent<Collider>();
        }

        void Start()
        {
            player = GameManager.Instance.playerTransform;
            rb.AddForce(Random.insideUnitSphere * 2f, ForceMode.Impulse);
            StartCoroutine(EnablePickup());
            StartCoroutine(AutoCollect());
        }

        private IEnumerator EnablePickup()
        {
            yield return new WaitForSeconds(1.5f);
            canPickup = true;
        }

        private IEnumerator AutoCollect()
        {
            yield return new WaitForSeconds(1.5f);
            if (player == null) yield break;

            float duration = 0.5f;
            float elapsed = 0f;
            Vector3 startPos = transform.position;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.position = Vector3.Lerp(startPos, player.position + Vector3.up, t);
                yield return null;
            }

            if (InventoryManager.Instance.AddItem(itemData, amount))
                Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!canPickup) return;
            if (other.CompareTag("Player"))
            {
                if (InventoryManager.Instance.AddItem(itemData, amount))
                    Destroy(gameObject);
            }
        }

        public void Initialize(ItemData item, int count = 1)
        {
            itemData = item;
            amount = count;
        }
    }
}
