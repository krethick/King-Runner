using UnityEngine;

public class Apple : Pickup
{
    [SerializeField] float adjustChangeMoveSpeedAmount = 3f;

    // Create a reference for level generator 
    LevelGenerator levelGenerator;
    
    // Also we'll be not using FindFirstObjectOfType Method
    public void Init(LevelGenerator levelGenerator) // This method I've used in c++
    {
       this.levelGenerator = levelGenerator;
    }

    protected override void OnPickup()
    {
        levelGenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
    }
}
