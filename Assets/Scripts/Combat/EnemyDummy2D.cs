using System;
using UnityEngine;

/// <summary>
/// Enemy target that chases a living player, deals contact damage, flashes white on hit, and notifies on defeat.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D), typeof(Rigidbody2D))]
public class EnemyDummy2D : MonoBehaviour
{
    public static event Action OnAnyEnemyDefeated;

    [SerializeField] private int maxHealth = 50;
    [SerializeField] private float flashDuration = 0.08f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private int contactDamage = 10;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Color baseColor;
    private PlayerHealth2D targetPlayer;
    private int currentHealth;
    private float flashTimer;
    private bool isDead;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        baseColor = spriteRenderer.color;
        currentHealth = maxHealth;
    }

    private void Start()
    {
        // ponytail: caches single player reference via FindFirstObjectByType; fine for single-player roguelike.
        targetPlayer = FindFirstObjectByType<PlayerHealth2D>();
    }

    private void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer = Mathf.Max(0f, flashTimer - Time.deltaTime);
            if (flashTimer <= 0f)
            {
                spriteRenderer.color = baseColor;
            }
        }
    }

    private void FixedUpdate()
    {
        if (isDead || targetPlayer == null || targetPlayer.IsDead || moveSpeed <= 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = (Vector2)(targetPlayer.transform.position - transform.position);
        rb.linearVelocity = direction.sqrMagnitude > 0.05f
            ? direction.normalized * moveSpeed
            : Vector2.zero;
    }

    public void TakeDamage(int amount)
    {
        if (isDead || amount <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - amount);
        spriteRenderer.color = Color.white;
        flashTimer = flashDuration;

        if (currentHealth <= 0)
        {
            isDead = true;
            OnAnyEnemyDefeated?.Invoke();
            Debug.Log($"{name} defeated!", this);
            Destroy(gameObject);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    private void TryDamagePlayer(GameObject other)
    {
        if (isDead || other == null)
        {
            return;
        }

        if (other.TryGetComponent(out PlayerHealth2D playerHealth))
        {
            playerHealth.TakeDamage(contactDamage);
        }
    }
}
