using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform target; // The object to follow
    public Vector3 offset = new Vector3(0, 2, -10); // Offset from the target
    public float smoothTime = 0.25f; // Smooth time for camera movement

    private Vector3 currentVelocity;

    void LateUpdate()
    {
        // Smoothly move the camera towards the target position
        transform.position = Vector3.SmoothDamp(transform.position, target.position + offset, ref currentVelocity, smoothTime);
    }

    
}
