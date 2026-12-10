using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("Drag your Leaf GameObject here.")]
    public Transform target;

    [Header("Follow Settings")]
    [Tooltip("Distance and height offset relative to the rotated camera angle.")]
    public Vector3 offset = new Vector3(0f, 3f, -6f);

    [Tooltip("Rotate the camera angles (X = pitch, Y = yaw, Z = roll) in the Inspector.")]
    public Vector3 cameraRotation = new Vector3(20f, 0f, 0f);

    [Tooltip("How smoothly the camera catches up. Higher = snappier.")]
    public float smoothSpeed = 8f;

    [Tooltip("If true, LookAt overrides Camera Rotation.")]
    public bool lookAtTarget = false;

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Quaternion desiredRotation = Quaternion.Euler(cameraRotation);
        Vector3 rotatedOffset = desiredRotation * offset;
        Vector3 desiredPosition = target.position + rotatedOffset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        if (lookAtTarget)
        {
            transform.LookAt(target);
        }
        else
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, smoothSpeed * Time.deltaTime);
        }
    }
}