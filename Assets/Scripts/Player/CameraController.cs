using Unity.Cinemachine;
using UnityEngine;
using System.Collections;

public class CameraController : MonoBehaviour
{
    [SerializeField] ParticleSystem speedupParticleSystem;
    [SerializeField] float minFOV = 20f;
    [SerializeField] float maxFOV = 120f;
    [SerializeField] float zoomDuration = 1f;
    [SerializeField] float zoomSpeedModifier = 5f;

   // Accessing Cinemachine Camera
   CinemachineCamera cinemachineCamera;
   
   // Sets up initial game state and is called once during the lifetime 
   void Awake()
   {
     // Store this in a variable
     cinemachineCamera = GetComponent<CinemachineCamera>();
   }

   public void ChangeCameraFOV(float speedAmount) // FOV - Field of View
   {
       StopAllCoroutines();
       StartCoroutine(ChangeFOVRoutine(speedAmount));
  
      // Play the particle
       if(speedAmount > 0 )
       {
         speedupParticleSystem.Play();
       }
   }

   IEnumerator ChangeFOVRoutine(float speedAmount)
   {
      /* 
       Lerp - Linear Interpolation

       A Mathematical function used in programming to smoothly transition between two values or points
     */
      
      // Lerping between two points code
      float startFOV = cinemachineCamera.Lens.FieldOfView;
      float targetFOV = Mathf.Clamp(startFOV + speedAmount * zoomSpeedModifier,minFOV,maxFOV);
      
      float elapsedTime = 0f;
      while(elapsedTime<zoomDuration)
      {
           float t = elapsedTime/zoomDuration; 
           elapsedTime += Time.deltaTime;
           cinemachineCamera.Lens.FieldOfView = Mathf.Lerp(startFOV,targetFOV,t);
           yield return null;
      }

    cinemachineCamera.Lens.FieldOfView = targetFOV;
   }
}
