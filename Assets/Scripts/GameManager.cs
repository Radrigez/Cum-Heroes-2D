using UnityEngine;

public class GameManager : MonoBehaviour
{
    private float spawnRangeX = 5f;
    private float spawnRangeY = 3f;

    public int enemyCount;
    public int waveNumber = 1;

    public GameObject[] enemy = new GameObject[1];
    
    void Start()
    {
        SpawnEnemyWave(waveNumber);
    }
    void Update()
    {
        enemyCount =  FindObjectsOfType<Enemy>().Length;
        if(enemyCount == 0) 
        {
            waveNumber++;  
            SpawnEnemyWave(waveNumber);
        }
    }
    
    
    private void SpawnEnemyWave(int eminuesTOSpown)
    {
        for (int i = 0; i < eminuesTOSpown; i++ )
        {
            Instantiate(enemy[Random.Range(0,1)], GenerationSpawnPosition(),transform.rotation);
        }
    }
    
    private Vector3 GenerationSpawnPosition() 
    {
        float spawnPosX = Random.Range(-spawnRangeX, spawnRangeY);
        float spawnPosY = Random.Range(-4f, -2.5f);
        Vector3 spawnPosition = new Vector3(spawnPosX, spawnPosY, 0);
        return spawnPosition;
    }
}
