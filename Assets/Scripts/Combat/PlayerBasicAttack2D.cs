using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles continuous left-mouse basic attacks along the player's facing direction.
/// </summary>
public class PlayerBasicAttack2D : MonoBehaviour
{
    [SerializeField] private Projectile2D projectilePrefab;
    [SerializeField] private float fireInterval = 0.22f;
    [SerializeField] private float spawnOffset = 0.55f;

    private float cooldownTimer;

    private void Update()
    {
        cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);

        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.isPressed)
        {
            return;
        }

        if (cooldownTimer > 0f || projectilePrefab == null)
        {
            return;
        }

        Vector3 spawnPosition = transform.position + transform.right * spawnOffset;
        Instantiate(projectilePrefab, spawnPosition, transform.rotation);
        cooldownTimer = fireInterval;
    }
}
