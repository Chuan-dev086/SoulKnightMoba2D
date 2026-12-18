using UnityEngine;

/// <summary>
/// Simple target dummy that takes damage, flashes white on hit, and destroys itself at 0 HP.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class EnemyDummy2D : MonoBehaviour
{
    [SerializeField] private int maxHealth = 50;
    [SerializeField] private float flashDuration = 0.08f;

    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private int currentHealth;
    private float flashTimer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (flashTimer <= 0f)
        {
            return;
        }

        flashTimer = Mathf.Max(0f, flashTimer - Time.deltaTime);
        if (flashTimer <= 0f)
        {
            spriteRenderer.color = baseColor;
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth = Mathf.Max(0, currentHealth - amount);
        spriteRenderer.color = Color.white;
        flashTimer = flashDuration;

        if (currentHealth <= 0)
        {
            Debug.Log($"{name} defeated!", this);
            Destroy(gameObject);
        }
    }
}
