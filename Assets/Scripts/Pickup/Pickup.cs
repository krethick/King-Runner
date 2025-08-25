using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100f;
    const string playerString = "Player";

    // Update is called once per frame
    void Update()
    {
        // For acheiving rotation we should use transform
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
    // When the object gets collided by the player
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerString))
        {
            OnPickup();
            Destroy(gameObject);
        }
    }
  protected abstract void OnPickup();
}
