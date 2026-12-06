using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform mainCameraTransform;

    void Start()
    {
        // Cache the camera transform for better performance
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        if (mainCameraTransform == null) return;

        // Option A: Parallel to the camera's view plane (Best for UI, health bars, and flat sprites)
        //transform.rotation = mainCameraTransform.rotation;

        // Option B: Point directly at the camera's position (Best for 3D objects/particles)
        // Note: Because Unity Quads face away from their forward axis, we look away from the camera
         transform.LookAt(transform.position + mainCameraTransform.rotation * Vector3.forward, mainCameraTransform.rotation * Vector3.up);
    }
}
