using System.Collections.Generic;
using UnityEngine;

namespace VoxelCraft
{
    [System.Serializable]
    public class ObjectPool
    {
        private GameObject prefab;
        private Queue<GameObject> pool = new Queue<GameObject>();
        private Transform parent;

        public ObjectPool(GameObject prefab, int initialSize, Transform parent = null)
        {
            this.prefab = prefab;
            this.parent = parent;
            for (int i = 0; i < initialSize; i++)
            {
                GameObject obj = Object.Instantiate(prefab, parent);
                obj.SetActive(false);
                pool.Enqueue(obj);
            }
        }

        public GameObject Get()
        {
            if (pool.Count > 0)
            {
                GameObject obj = pool.Dequeue();
                obj.SetActive(true);
                return obj;
            }
            GameObject newObj = Object.Instantiate(prefab, parent);
            return newObj;
        }

        public void Return(GameObject obj)
        {
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }
}
