using System;
using UnityEngine;

/// <summary>
/// Tracks player health, brief invincibility frames, hit flash, and death notification.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerHealth2D : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float invincibleDuration = 0.5f;
    [SerializeField] private float flashDuration = 0.1f;

    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private int currentHealth;
    private bool isDead;
    private float invincibleTimer;
    private float flashTimer;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
        currentHealth = maxHealth;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Update()
    {
        invincibleTimer = Mathf.Max(0f, invincibleTimer - Time.deltaTime);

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
        if (isDead || invincibleTimer > 0f || amount <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - amount);
        invincibleTimer = invincibleDuration;
        spriteRenderer.color = Color.white;
        flashTimer = flashDuration;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            isDead = true;
            DisableActionScripts();
            Debug.Log("Player defeated!", this);
            OnDied?.Invoke();
        }
    }

    private void DisableActionScripts()
    {
        if (TryGetComponent(out TopDownMovement2D movement)) movement.enabled = false;
        if (TryGetComponent(out PlayerDash2D dash)) dash.enabled = false;
        if (TryGetComponent(out PlayerBasicAttack2D basicAttack)) basicAttack.enabled = false;
        if (TryGetComponent(out PlayerSkillQ2D skillQ)) skillQ.enabled = false;
        if (TryGetComponent(out PlayerUltR2D ultR)) ultR.enabled = false;
    }
}
