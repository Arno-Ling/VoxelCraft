using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelCraft
{
    public class MonsterSpawner : MonoBehaviour
    {
        [Header("Prefabs")]
        public GameObject zombiePrefab;
        public GameObject skeletonPrefab;
        public GameObject slimePrefab;

        [Header("Settings")]
        public int maxMonsters = 20;
        public float spawnInterval = 5f;
        public float minSpawnDistance = 24f;
        public float maxSpawnDistance = 48f;

        private List<Monster> activeMonsters = new List<Monster>();
        private DayNightCycle dayNight;

        void Start()
        {
            dayNight = FindObjectOfType<DayNightCycle>();
            ConfigData config = GameManager.Instance.configData;
            if (config != null)
            {
                maxMonsters = config.maxMonsters;
                spawnInterval = config.spawnInterval;
                minSpawnDistance = config.minSpawnDistance;
                maxSpawnDistance = config.maxSpawnDistance;
            }
            StartCoroutine(SpawnRoutine());
        }

        private IEnumerator SpawnRoutine()
        {
            yield return new WaitForSeconds(3f);
            while (true)
            {
                yield return new WaitForSeconds(spawnInterval);
                TrySpawn();
            }
        }

        private void TrySpawn()
        {
            if (activeMonsters.Count >= maxMonsters) return;

            Transform player = GameManager.Instance.playerTransform;
            if (player == null) return;

            bool isNight = dayNight != null && dayNight.IsNighttime;

            Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(minSpawnDistance, maxSpawnDistance);
            Vector3 spawnPos = player.position + new Vector3(randomCircle.x, 0, randomCircle.y);

            spawnPos.y = GetGroundHeight(spawnPos);
            if (spawnPos.y < 0) return;

            if (isNight)
            {
                if (Random.value < 0.5f)
                    SpawnMonster(zombiePrefab, spawnPos);
                else
                    SpawnMonster(skeletonPrefab, spawnPos);
            }
            else
            {
                SpawnMonster(slimePrefab, spawnPos);
            }
        }

        private float GetGroundHeight(Vector3 pos)
        {
            RaycastHit hit;
            if (Physics.Raycast(pos + Vector3.up * 100, Vector3.down, out hit, 200))
                return hit.point.y;
            return -1f;
        }

        private void SpawnMonster(GameObject prefab, Vector3 position)
        {
            if (prefab == null) return;
            GameObject go = Instantiate(prefab, position, Quaternion.identity);
            Monster monster = go.GetComponent<Monster>();
            if (monster != null)
                activeMonsters.Add(monster);
        }

        public void RegisterMonster(Monster monster)
        {
            if (!activeMonsters.Contains(monster))
                activeMonsters.Add(monster);
        }

        public void UnregisterMonster(Monster monster)
        {
            activeMonsters.Remove(monster);
        }
    }
}
