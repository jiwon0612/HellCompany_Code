using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Works.Hee.Code
{
    public class EnemyManager : MonoBehaviour
    {
        public static EnemyManager instance;

        [SerializeField] GameObject rangedEnemy;
        [SerializeField] GameObject meleeEnemy;
        [SerializeField] List<Transform> spawnPoints;
        [SerializeField] private Transform spawnParent;
        [SerializeField] int spawnCount = 25;

        Dictionary<int, bool> occupied = new Dictionary<int, bool>();
        readonly List<GameObject> spawnedEnemies = new List<GameObject>();

        void Awake()
        {
            if (instance == null) instance = this;
        }

        void Start()
        {
            //Spawn();
        }

        public void Spawn()
        {
            for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
            {
                if (spawnedEnemies[i])
                    Destroy(spawnedEnemies[i]);
            }

            spawnedEnemies.Clear();
            occupied.Clear();

            int count = Mathf.Min(spawnCount, spawnPoints.Count);

            for (int i = 0; i < spawnPoints.Count; i++)
                occupied[i] = false;

            int spawned = 0;

            while (spawned < count)
            {
                int index = Random.Range(0, spawnPoints.Count);
                if (occupied[index])
                    continue;

                SpawnEnemyAt(index);
                spawned++;
            }
        }

        void SpawnEnemyAt(int index)
        {
            Transform point = spawnPoints[index];
            GameObject prefab = Random.Range(0, 2) == 0 ? rangedEnemy : meleeEnemy;
            GameObject enemy = Instantiate(prefab, point.position, Quaternion.identity);
            enemy.transform.SetParent(spawnParent);

            bool disabled = Random.Range(0, 3) == 0;
            BaseEnemy baseEnemy = enemy.GetComponent<BaseEnemy>();
            baseEnemy.SetDisabled(disabled);
            baseEnemy.SpawnIndex = index;

            spawnedEnemies.Add(enemy);
            occupied[index] = true;
        }

        public void OnEnemyDead(int spawnIndex)
        {
            occupied[spawnIndex] = false;
            StartCoroutine(RespawnCoroutine(spawnIndex));
        }

        IEnumerator RespawnCoroutine(int spawnIndex)
        {
            float delay = Random.Range(1f, 7f);
            yield return new WaitForSeconds(delay);

            if (occupied[spawnIndex])
                yield break;

            SpawnEnemyAt(spawnIndex);
        }
    }
}
