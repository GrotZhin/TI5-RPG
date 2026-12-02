using UnityEngine;
using Random = UnityEngine.Random;
public class EnemyAgentManagerCa : MonoBehaviour
{
        public GameObject enemyPrefab;
        public int quantidade = 5;

        public Transform[] spawnPoints;
        void Start()
        {
            SpawnEnemy();
        }

        public void SpawnEnemy()
        {
            if (enemyPrefab == null)
            {
                Debug.LogError("Nenhum prefab definido!");
                return;
            }

            if (spawnPoints.Length == 0)
            {
                Debug.LogError("Nenhum Spawnpoint definido!");
                return;
            }

            for (int i = 0; i < quantidade; i++)
            {
                Transform spawnPoint = spawnPoints[i % spawnPoints.Length];

                GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position + Random.insideUnitSphere, spawnPoint.rotation);

                EnemyAgentCa agent = enemy.GetComponent<EnemyAgentCa>();

                if (agent != null)
                {
                    Config(agent);
                }
                else
                {
                    Debug.LogError("O prefab não possui EnemyAgent!");
                }
            }
        }

        public void Config(EnemyAgentCa enemy)
        {
            enemy.vida = 30f;
            Vector3 dirI = Random.insideUnitSphere;
            dirI.y = 0;
            enemy.transform.forward = dirI;
        }
}
