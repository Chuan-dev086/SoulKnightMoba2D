using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles the R-key ultimate fan burst of projectiles with cooldown.
/// </summary>
public class PlayerUltR2D : MonoBehaviour
{
    [SerializeField] private Projectile2D projectilePrefab;
    [SerializeField] private float cooldown = 6f;
    [SerializeField] private int projectileCount = 5;
    [SerializeField] private float spreadAngle = 40f;
    [SerializeField] private float spawnOffset = 0.6f;

    private float cooldownTimer;

    private void Update()
    {
        cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.rKey.wasPressedThisFrame)
        {
            return;
        }

        if (cooldownTimer > 0f || projectilePrefab == null)
        {
            return;
        }

        FireFan();
        cooldownTimer = cooldown;
    }

    private void FireFan()
    {
        int count = Mathf.Max(1, projectileCount);
        if (count == 1)
        {
            Instantiate(projectilePrefab, transform.position + transform.right * spawnOffset, transform.rotation);
            return;
        }

        float startAngle = -spreadAngle * 0.5f;
        float step = spreadAngle / (count - 1);

        for (int i = 0; i < count; i++)
        {
            Quaternion rotation = transform.rotation * Quaternion.Euler(0f, 0f, startAngle + step * i);
            Vector3 spawnPosition = transform.position + rotation * Vector3.right * spawnOffset;
            Instantiate(projectilePrefab, spawnPosition, rotation);
        }
    }
}
