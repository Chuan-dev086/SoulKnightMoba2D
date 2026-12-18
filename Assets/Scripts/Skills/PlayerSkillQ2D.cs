using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles the Q-key linear skillshot projectile firing and cooldown timer.
/// </summary>
public class PlayerSkillQ2D : MonoBehaviour
{
    [SerializeField] private Projectile2D projectilePrefab;
    [SerializeField] private float cooldown = 0.8f;
    [SerializeField] private float spawnOffset = 0.6f;

    private float cooldownTimer;

    private void Update()
    {
        cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.qKey.wasPressedThisFrame)
        {
            return;
        }

        if (cooldownTimer > 0f || projectilePrefab == null)
        {
            return;
        }

        Vector3 spawnPosition = transform.position + transform.right * spawnOffset;
        Instantiate(projectilePrefab, spawnPosition, transform.rotation);
        cooldownTimer = cooldown;
    }
}
