using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    public GameObject directionalPrefab;
    public GameObject splitterPrefab;
    public GameObject goodSpiritPrefab;
    public Transform[] spawnPoints;
    public float startSpawnRate = 2f;
    public float minSpawnRate = 0.5f;
    
    private float currentSpawnRate;
    
    void Start()
    {
        Debug.Log("SPAWNER STARTED");
        currentSpawnRate = startSpawnRate;
        StartCoroutine(SpawnLoop());
    }
    
    IEnumerator SpawnLoop()
    {
        yield return new WaitForSecondsRealtime(2f);
        
        while (true)
        {
            SpawnEnemy();
            currentSpawnRate = Mathf.Max(minSpawnRate, currentSpawnRate - 0.02f);
            yield return new WaitForSecondsRealtime(currentSpawnRate);
        }
    }
    
    void SpawnEnemy()
    {
        float rand = Random.value;
        GameObject prefab = null;
        Vector2 weakDir = Vector2.up;
        
        if (rand < 0.4f)
        {
            prefab = directionalPrefab;
            Vector2[] dirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
            weakDir = dirs[Random.Range(0, dirs.Length)];
        }
        else if (rand < 0.7f)
        {
            prefab = splitterPrefab;
        }
        else
        {
            prefab = goodSpiritPrefab;
        }
        
        if (prefab == null)
        {
            Debug.LogError("Prefab is NULL!");
            return;
        }
        
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("SpawnPoints are EMPTY!");
            return;
        }
        
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject enemy = Instantiate(prefab, point.position, Quaternion.identity);
        
        Enemy script = enemy.GetComponent<Enemy>();
        if (script != null)
        {
            script.targetPosition = Vector3.zero;
            script.weakPointDirection = weakDir;
            Debug.Log("Spawned: " + enemy.name + " at " + point.position + " target: " + script.targetPosition);
        }
        else
        {
            Debug.LogError("NO ENEMY SCRIPT on " + enemy.name);
        }
    }
}