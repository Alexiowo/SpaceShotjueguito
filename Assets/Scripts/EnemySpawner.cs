using UnityEngine;
using System.Collections;
public class EnemySpawner : MonoBehaviour
{
    [Header("Configuración de Spawn")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float minSpawnInterval = 0.4f;
    [SerializeField] private float difficultyIncreaseRate = 0.05f;
    [Header("Oleadas")]
    [SerializeField] private int enemiesPerWave = 5;
    [SerializeField] private int extraEnemiesPerWave = 2;
    [SerializeField] private float timeBetweenWaves = 3f;
    [SerializeField] private GameObject enemy2Prefab;
    private float xMin, xMax;
    private int currentWave = 0;
    void Start()
    {
        Camera cam = Camera.main;
        xMin = cam.ViewportToWorldPoint(Vector3.zero).x + 0.5f;
        xMax = cam.ViewportToWorldPoint(Vector3.one).x - 0.5f;
        StartCoroutine(SpawnWaves());
     
    }
    IEnumerator SpawnWaves()
    {
        // Esperar 2 segundos antes de la primera oleada
        yield return new WaitForSeconds(2f);
        while (true) // Oleadas infinitas
        {
            currentWave++;
            int enemiesToSpawn = enemiesPerWave + (currentWave - 1) *
           extraEnemiesPerWave;
            // Calcular intervalo actual (más rápido cada oleada)
            float currentInterval = Mathf.Max(
            spawnInterval - (currentWave - 1) * difficultyIncreaseRate,
            minSpawnInterval
            );
            Debug.Log($"=== Oleada {currentWave}: {enemiesToSpawn} enemigos ===");
            for (int i = 0; i < enemiesToSpawn; i++)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(currentInterval);
            }
            // Pausa entre oleadas
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }
    void SpawnEnemy()
    {
        float randomX = Random.Range(xMin, xMax);
        Vector3 spawnPos = new Vector3(randomX, transform.position.y, 0f);

        // Desde oleada 3 aparece Enemy2
        if (currentWave >= 3 && Random.value < 0.3f)
        {
            Instantiate(enemy2Prefab, spawnPos, Quaternion.identity);
        }
        else
        {
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
    }
    

}