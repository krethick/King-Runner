using System.Collections.Generic;
using UnityEngine;


public class LevelGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] CameraController cameraController;
    // Let's create chunkPrefabs as an array
    [SerializeField] GameObject[] chunkPrefabs;
    [SerializeField] Transform chunkParent; // All clones will be stored in a single parent 
    [SerializeField] ScoreManager scoreManager;
    [SerializeField] GameObject checkpointChunkPrefab;

    [Header("Level Settings")]
    [Tooltip("The amount of chunks we start with")]
    [SerializeField] int startingChunksAmount = 12;
    [SerializeField] int checkpointChunkInterval = 8;
    [Tooltip("Do not change chunk length value unless chunk prefab size reflects change")]
    [SerializeField] float chunkLength = 10f; // Provides chunk of length 10(each)
    [SerializeField] float moveSpeed = 8f; // Used to move the chunks
    [SerializeField] float minMoveSpeed = 2f; // Minimum speed to move the chunks
    [SerializeField] float maxMoveSpeed = 20f; 
    [SerializeField] float minGravityZ = -22f; 
    [SerializeField] float maxGravityZ = -2f; 

    // This is a List
    List<GameObject> chunks = new List<GameObject>(); // Similar to array
    int chunkSpawned = 0;
    
    void Start() // Initialise the method
    {
        SpawnStartingChunks();
    }

    void Update() // Keeps on frame by frame
    {
        MoveChunk();
    }

    public void ChangeChunkMoveSpeed(float speedAmount)
    {
        float newMoveSpeed = moveSpeed + speedAmount;
        newMoveSpeed = Mathf.Clamp(newMoveSpeed, minMoveSpeed, maxMoveSpeed);
        
        if (newMoveSpeed != moveSpeed)
        { 
          moveSpeed = newMoveSpeed;
          float newGravityZ = Physics.gravity.z - speedAmount;
          newGravityZ = Mathf.Clamp(newGravityZ, minGravityZ, maxGravityZ);
          // If we a Positive value subtract the speed amount.
          // If we have a negative value add the speed amount(which affects the physics gravity).
         Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, newGravityZ);
         cameraController.ChangeCameraFOV(speedAmount);
        }
    }

    void SpawnStartingChunks()
    {
        for (int i = 0; i < startingChunksAmount; i++)
        {
            SpawnChunk();
        }
    }

    private void SpawnChunk()
    {
        float spawnPositionZ = CalculateSpawnPositionZ();
        // x,y position do not change but z position changes
        Vector3 chunkSpawnPos = new Vector3(transform.position.x, transform.position.y, spawnPositionZ);
        GameObject chunkToSpawn = ChooseChunkToSpawn();
        // Chunks will be generated
        GameObject newChunkGO = Instantiate(chunkToSpawn, chunkSpawnPos, Quaternion.identity, chunkParent);
        chunks.Add(newChunkGO);
        Chunk newchunk = newChunkGO.GetComponent<Chunk>();
        newchunk.Init(this,scoreManager);
        
        chunkSpawned++;
    }

 private GameObject ChooseChunkToSpawn()
 {
    GameObject chunkToSpawn;
    if(chunkSpawned%checkpointChunkInterval == 0 && chunkSpawned != 0)
    {
        chunkToSpawn = checkpointChunkPrefab;
    }
    else
    {
    // Randomly Generate Spawn Chunks
    chunkToSpawn = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];
    }
    return chunkToSpawn;
}

    float CalculateSpawnPositionZ()
    {
        float spawnPositionZ; // Generate each block in z axis  

        if (chunks.Count == 0)
        { 
            spawnPositionZ = transform.position.z; // Current Position
        }
        else
        {
            // chunks[chunks.Count -1] Access the last element of the chunk and spawns it
            spawnPositionZ = chunks[chunks.Count -1].transform.position.z + chunkLength;
        }

        return spawnPositionZ;
    }

    void MoveChunk()
    {
      for(int i=0;i<chunks.Count;i++)
      {
        GameObject chunk = chunks[i];
        chunk.transform.Translate(-transform.forward * moveSpeed * Time.deltaTime); // Chunks move in the negative direction  
        
        if(chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
        {
            chunks.Remove(chunk);
            Destroy(chunk);
            SpawnChunk();
        }
      }
    }
}
