using System.Collections.Generic;
using UnityEngine;

public class CheckPointSpawn : MonoBehaviour
{
    [System.Serializable]
    public class Checkpoint
    {
        public Transform point;
        public GameObject[] enemyPrefabs;
        public int enemiesToSpawn = 3;
        public float spawnRadius = 5f;
    }

    public Transform player;
    public List<Checkpoint> checkpoints = new List<Checkpoint>();
    public float checkpointActivationDistance = 10f;
    public float moveSpeed = 5f;

    private int currentCheckpointIndex = 0;
    private List<GameObject> activeEnemies = new List<GameObject>();
    public bool combatPhase = false;
    
    private UpSystem upSystem; 

    void Start()
    {
        
    }
    void Update()
    {
        StartCheckPoint();

    }

    public void StartCheckPoint()
    { 
        // Постоянное движение вперед
        if (!combatPhase)
        {
            player.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        }

        // Проверка чекпоинтов
        if (currentCheckpointIndex < checkpoints.Count)
        {
            float distanceToCheckpoint = Vector3.Distance(
                player.position, 
                checkpoints[currentCheckpointIndex].point.position);

            // Активация чекпоинта
            if (distanceToCheckpoint < checkpointActivationDistance)
            {
                StartCombatPhase(currentCheckpointIndex);
                currentCheckpointIndex++;
                UpSystem upSystem = GetComponent<UpSystem>();
                upSystem.Victory();

            }
        }

        // Проверка на победу над врагами
        if (combatPhase && activeEnemies.Count == 0)
        {
            combatPhase = false;
        }
    }
    void StartCombatPhase(int checkpointIndex)
    {
        combatPhase = true;
        Checkpoint cp = checkpoints[checkpointIndex];
    
        // Спавн врагов
        for (int i = 0; i < cp.enemiesToSpawn; i++)
        {
            Vector3 spawnPos = cp.point.position + new Vector3(Random.Range(-cp.spawnRadius, cp.spawnRadius), 0, Random.Range(-cp.spawnRadius, cp.spawnRadius));

            GameObject enemy = Instantiate(
                cp.enemyPrefabs[Random.Range(0, cp.enemyPrefabs.Length)],
                spawnPos,
                Quaternion.identity);
            activeEnemies.Add(enemy);
            // Добавляем обработчик смерти врага
            HPSystem hpSystem = GetComponent<HPSystem>();
           // EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (hpSystem != null)
            {
               // hpSystem.OnDeath += () => RemoveEnemy(enemy);
            }
        }
    }

    void RemoveEnemy(GameObject enemy)
    {
        activeEnemies.Remove(enemy);
        Destroy(enemy);
    }
}

public class EnemyHealth : MonoBehaviour
{
    public System.Action OnDeath;

    public void TakeDamage(int damage)
    {
        // Логика получения урона
        OnDeath?.Invoke();
    }
}
