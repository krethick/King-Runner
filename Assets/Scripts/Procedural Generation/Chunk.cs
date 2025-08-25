using System.Collections.Generic;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] float appleSpawnChance = .3f; // Spawn chance is kept for 30%
    [SerializeField] float coinSpawnChance = .5f; // Spawn chance is kept for 50% 
    [SerializeField] float coinSeperationLength = 2f; // Seperate the coins with lengths
    [SerializeField] float[] lanes = { -2.5f, 0f, 2.5f }; // These are lists where the spawn fence can decide
    List<int> availableLane = new List<int> { 0, 1, 2 };

    void Start()
    {
        // Displays the fence and apple before the first frame
        SpawnFences();
        SpawnApple();
        SpawnCoin();
    }
    
    LevelGenerator levelGenerator;
    ScoreManager scoreManager;

    public void Init(LevelGenerator levelGenerator,ScoreManager scoreManager)
    {
        this.levelGenerator = levelGenerator;
        this.scoreManager = scoreManager;
    }


    void SpawnFences()
    {
        int fencesToSpawn = Random.Range(0, lanes.Length);

        for (int i = 0; i < fencesToSpawn; i++)
        {
            if (availableLane.Count <= 0) break;

            int selectedLane = SelectLane();

            // The lanes will be in x-axis
            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, spawnPosition, Quaternion.identity, this.transform);
        }
    }
    
    // Spawn Apple
    void SpawnApple()
    {
       // The condition will be false and directly goes outside and the below code will work
       if (Random.value > appleSpawnChance || availableLane.Count <= 0) return; 
       int selectedLane = SelectLane();
       // The apples will be in x-axis
       Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
       Apple newApple = Instantiate(applePrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Apple>();
       newApple.Init(levelGenerator);
    }
    
     // Spawn Coin
     void SpawnCoin()
    {
       // The condition will be false and directly goes outside and the below code will work
       if (Random.value > coinSpawnChance || availableLane.Count <= 0) return; 

       int selectedLane = SelectLane();

       int maxCoinsToSpawn = 6;
       int coinsToSpawn = Random.Range(1,maxCoinsToSpawn);

       float topOfChunkZPos = transform.position.z + (coinSeperationLength * 2f);

        for (int i = 0; i < coinsToSpawn; i++)
        {
            float spawnPositionZ = topOfChunkZPos - (i * coinSeperationLength);
            // The coins will be in x-axis
            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, spawnPositionZ);
            Coin newCoin = Instantiate(coinPrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Coin>();
            newCoin.Init(scoreManager);
        }
   
    }
     
    // Apple selection
    private int SelectLane()
    {
        int randomLaneIndex = Random.Range(0, availableLane.Count);
        int selectedLane = availableLane[randomLaneIndex];
        availableLane.RemoveAt(randomLaneIndex);
        return selectedLane;
    }

}
