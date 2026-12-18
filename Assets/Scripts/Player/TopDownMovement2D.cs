using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles 8-directional top-down movement and mouse aiming in 2D.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class TopDownMovement2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private PlayerDash2D dash;
    private Vector2 moveInput;

    public Vector2 MoveInput => moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        dash = GetComponent<PlayerDash2D>();
        mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogWarning($"{nameof(TopDownMovement2D)} on {name}: Camera.main not found. Mouse aiming is disabled.", this);
        }
    }

    private void Update()
    {
        moveInput = ReadMoveInput();
        AimAtMouse();
    }

    private void FixedUpdate()
    {
        if (dash != null && dash.IsDashing)
        {
            return;
        }

        rb.linearVelocity = moveInput * moveSpeed;
    }

    private static Vector2 ReadMoveInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return Vector2.zero;
        }

        float x = 0f;
        float y = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y -= 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y += 1f;

        return new Vector2(x, y).normalized;
    }

    private void AimAtMouse()
    {
        Mouse mouse = Mouse.current;
        if (mainCamera == null || mouse == null)
        {
            return;
        }

        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(mouse.position.ReadValue());
        Vector2 lookDirection = (Vector2)(mouseWorld - transform.position);

        if (lookDirection.sqrMagnitude > 0.0001f)
        {
            // Assumes the sprite faces right (+X) at 0 degrees rotation.
            float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
