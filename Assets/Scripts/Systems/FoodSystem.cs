using System.Collections;
using UnityEngine;

namespace VoxelCraft
{
    public class FoodSystem : MonoBehaviour
    {
        private bool isEating = false;

        void Update()
        {
            if (Input.GetMouseButton(1) && !isEating)
            {
                ItemData held = InventoryManager.Instance.GetSelectedItem();
                if (held != null && held.isFood)
                    StartCoroutine(EatRoutine(held));
            }
        }

        private IEnumerator EatRoutine(ItemData food)
        {
            isEating = true;
            float eatTime = GameManager.Instance.configData.eatTime;
            float timer = 0f;

            while (timer < eatTime && Input.GetMouseButton(1))
            {
                timer += Time.deltaTime;
                yield return null;
            }

            if (timer >= eatTime)
            {
                InventoryManager.Instance.RemoveItem(food, 1);
                PlayerStatus.Instance.Eat(food.hungerRestore);
                EventBus.Publish(GameEvent.OnHungerChanged);
                Debug.Log($"[Food] Ate {food.itemName}, restored {food.hungerRestore} hunger.");
            }

            isEating = false;
        }
    }
}
