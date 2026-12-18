using UnityEngine;

/// <summary>
/// Handles 8-directional top-down movement and mouse aiming in 2D.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class TopDownMovement2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogWarning($"{nameof(TopDownMovement2D)} on {name}: Camera.main not found. Mouse aiming is disabled.", this);
        }
    }

    private void Update()
    {
        // ponytail: uses legacy Input Manager for minimal setup; switch to Input System if the project is New Input only.
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        AimAtMouse();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void AimAtMouse()
    {
        if (mainCamera == null)
        {
            return;
        }

        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 lookDirection = (Vector2)(mouseWorld - transform.position);

        if (lookDirection.sqrMagnitude > 0.0001f)
        {
            // Assumes the sprite faces right (+X) at 0 degrees rotation.
            float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
