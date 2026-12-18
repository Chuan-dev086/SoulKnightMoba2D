using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles the E-key short-distance dash with cooldown for top-down 2D movement.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDash2D : MonoBehaviour
{
    [SerializeField] private float dashSpeed = 16f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 1.5f;

    private Rigidbody2D rb;
    private TopDownMovement2D movement;
    private Vector2 dashDirection;
    private float dashTimer;
    private float cooldownTimer;

    public bool IsDashing => dashTimer > 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<TopDownMovement2D>();
    }

    private void Update()
    {
        dashTimer = Mathf.Max(0f, dashTimer - Time.deltaTime);
        cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.eKey.wasPressedThisFrame)
        {
            return;
        }

        if (IsDashing || cooldownTimer > 0f)
        {
            return;
        }

        Vector2 inputDir = movement != null ? movement.MoveInput : Vector2.zero;
        dashDirection = inputDir.sqrMagnitude > 0.0001f ? inputDir.normalized : (Vector2)transform.right;
        dashTimer = dashDuration;
        cooldownTimer = dashCooldown;
    }

    private void FixedUpdate()
    {
        if (IsDashing)
        {
            rb.linearVelocity = dashDirection * dashSpeed;
        }
    }
}
