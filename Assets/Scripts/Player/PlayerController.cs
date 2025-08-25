using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
   Vector2 movement; // This is for directions
   Rigidbody rigidBody; // Create a rigid body i.e a body created for a player
   [SerializeField] float moveSpeed;
   [SerializeField] float xClamp = 3f;  // X Clamp
   [SerializeField] float zClamp = 3f;  // y Clmap
   
   [SerializeField] Animator animator;
   
    const string jumpString = "Jump";


   void Awake()
   {
      // Get the component of the rigid body from inspector
      rigidBody = GetComponent<Rigidbody>();
   }
   public void Move(InputAction.CallbackContext context)
   {
      movement = context.ReadValue<Vector2>();
      Debug.Log(movement);
   }

   private void FixedUpdate()
   {
      HandleMovement();
      Jump();
   }

   void HandleMovement()
   {
      
      Vector3 currentPosition = rigidBody.position; // transform.position can be used but we are using fixedupdate we might change
      Vector3 moveDirection = new Vector3(movement.x, 0f, movement.y); // Moves at x and y axis
      Vector3 newPosition = currentPosition + moveDirection * (moveSpeed * Time.fixedDeltaTime);
      newPosition.x = Mathf.Clamp(newPosition.x, -xClamp, xClamp); // Doesn't go the extreme ends left or right
      newPosition.z = Mathf.Clamp(newPosition.z, -zClamp, zClamp); // Doesn't go the extreme ends forward or backward
      rigidBody.MovePosition(newPosition);
   }

   void Jump()
   {
      if(Input.GetKey(KeyCode.Space))
      {
         animator.SetTrigger(jumpString);
      }
   }

}  

