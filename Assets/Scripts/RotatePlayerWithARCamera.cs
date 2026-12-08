using UnityEngine;

public class RotatePlayerWithARCamera : MonoBehaviour
{
    public Transform arCamera;       // Assign your AR Camera (usually under XROrigin)
    public Transform playerObject;   // Assign your player avatar

    public float rotationSpeed = 5f;

    void Update()
    {
        // Get direction from AR Camera (remove tilt)
        Vector3 forward = arCamera.forward;
        forward.y = 0f;

        if (forward != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(forward);
            playerObject.rotation = Quaternion.Slerp(playerObject.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }
    }
}
