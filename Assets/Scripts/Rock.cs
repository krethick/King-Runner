using Unity.Cinemachine;
using UnityEngine;

public class Rock : MonoBehaviour
{
    [SerializeField] ParticleSystem collisionParticleSystem;
    [SerializeField] AudioSource boulderSmashAudioSource;
    [SerializeField] float shakeModifier = 8f;
    [SerializeField] float collisionCooldown = 1f;
    
    CinemachineImpulseSource cinemachineImpulseSource;

    float collisionTimer = 1f;

    void Awake() // Awake is used to initialize variables or states before the application starts
    {
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
    }

    void Update()
    {
        // Make it frame rate independent
        collisionTimer += Time.deltaTime;
    }

    void OnCollisionEnter(Collision other) {
        if(collisionTimer < collisionCooldown) return; // if 0<1 return it 

        FireImpulse();
        CollisionFX(other);
        collisionTimer = 0f; // make it collision timer 0f;
    }

    void FireImpulse()
    {
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        float shakeIntensity = (1f/distance) * shakeModifier;
        shakeIntensity = Mathf.Min(shakeIntensity,1f);
        cinemachineImpulseSource.GenerateImpulse(shakeIntensity);
    }

    void CollisionFX(Collision other)
    {
        ContactPoint contactPoint = other.contacts[0];
        collisionParticleSystem.transform.position = contactPoint.point;
        collisionParticleSystem.Play();
        boulderSmashAudioSource.Play();
    }
}
