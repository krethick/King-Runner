using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float collisionCooldown = 1f;
    [SerializeField] float adjustChangeMoveSpeedAmount = -2f;
    const string hitString = "Hit";
   

    float cooldownTimer = 0f;

    // Let's create a reference for the Level Generator
    LevelGenerator levelGenerator;

    void Start()
    {
        // Access the methods form the level geneerator class
        levelGenerator = FindAnyObjectByType<LevelGenerator>();
    }
    void Update() 
    {
        // Time.deltaTime is a frame rate independent and ensures smooth transition
        cooldownTimer += Time.deltaTime;
    }
     // Player when collides with an object
     void OnCollisionEnter(Collision other)
    {
        if (cooldownTimer < collisionCooldown) return;
        levelGenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
        animator.SetTrigger(hitString);
        cooldownTimer = 0f;
    }


}
