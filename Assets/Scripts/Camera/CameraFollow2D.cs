using UnityEngine;

/// <summary>
/// Smoothly follows a target transform in 2D while preserving the camera's Z coordinate.
/// </summary>
public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 6f;

    private void Start()
    {
        if (target == null)
        {
            PlayerHealth2D player = FindFirstObjectByType<PlayerHealth2D>();
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desired = new Vector3(target.position.x, target.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
    }
}
