using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{

    [SerializeField] GameObject[] obstaclePrefabs; // Create an array
    [SerializeField] float obstacleSpawnTime = 1f;
    [SerializeField] float minobstacleSpawnTime = .2f;
    [SerializeField] Transform obstacleParent;
    [SerializeField] float spawnWidth = 4f;
    

    void Start()
    {
        StartCoroutine(SpawnObstacleRoutine());    
    }
     
    public void DecreaseObstacleSpawnTime(float amount)
    {
        obstacleSpawnTime -= amount;
        if(obstacleSpawnTime <= minobstacleSpawnTime)
        {
            obstacleSpawnTime = minobstacleSpawnTime;
        }
    }

    IEnumerator SpawnObstacleRoutine()
    {
        // We'll be using while loop
        while (true)
        {
            // Store the array value into ObstaclePrefab
            GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0,obstaclePrefabs.Length)];
            // Note Vector3 = new Vector3
            Vector3 spawnPosition = new Vector3(Random.Range(-spawnWidth, spawnWidth), transform.position.y, transform.position.z);
            yield return new WaitForSeconds(obstacleSpawnTime);
            Instantiate(obstaclePrefab, spawnPosition, Random.rotation,obstacleParent);
        }
    }

}
