using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Reference to the player GameObject (optional - not used anymore)
    public GameObject player;

    // Store the camera's starting position
    private Vector3 fixedPosition;
    private Quaternion fixedRotation;

    // Start is called before the first frame update
    void Start()
    {
        // Lock the camera at its current position
        fixedPosition = transform.position;
        fixedRotation = transform.rotation;
    }

    // LateUpdate is called once per frame after all Update functions have been completed
    void LateUpdate()
    {
        // Keep camera at fixed position (doesn't follow player)
        transform.position = fixedPosition;
        transform.rotation = fixedRotation;
    }
}