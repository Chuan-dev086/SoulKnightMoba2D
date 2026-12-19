using UnityEngine;

/// <summary>
/// Linear 2D projectile that moves along its local +X axis, expires after lifetime, and destroys on trigger hit.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Projectile2D : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifetime = 2f;
    [SerializeField] private int damage = 10;

    private Rigidbody2D rb;
    private float remainingLifetime;

    public int Damage => damage;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        remainingLifetime = lifetime;
    }

    private void Update()
    {
        remainingLifetime = Mathf.Max(0f, remainingLifetime - Time.deltaTime);
        if (remainingLifetime <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = (Vector2)transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // ponytail: ignores Player by name until layers/teams and a shared IDamageable contract exist.
        if (other.gameObject.name == "Player" || other.GetComponent<Projectile2D>() != null)
        {
            return;
        }

        if (other.TryGetComponent(out EnemyDummy2D dummy))
        {
            dummy.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
