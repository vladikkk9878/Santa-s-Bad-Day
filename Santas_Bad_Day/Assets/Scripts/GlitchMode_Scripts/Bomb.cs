using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Bomb : MonoBehaviour
{
    [Header("Настройки взрыва")]
    [SerializeField] private float explosionRadius = 2.5f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float explosionDuration = 0.5f;
    [SerializeField] private string explodeTriggerName = "Explode";

    private Animator anim;
    private Rigidbody2D rb;
    private bool hasExploded = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHandleImpact(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryHandleImpact(collision.collider);
    }

    private void TryHandleImpact(Collider2D other)
    {
        if (hasExploded) return;

        if (other.GetComponentInParent<Gift>() != null || other.GetComponentInParent<Bomb>() != null) return;

        bool isPlayer = other.CompareTag("Player") ||
                        other.GetComponentInParent<PlayerCatcher>() != null ||
                        other.GetComponentInParent<SantaLives>() != null ||
                        other.GetComponentInParent<SantaMovement>() != null;

        bool isFloor = other.GetComponentInParent<GiftDestroyer>() != null || !other.isTrigger;

        if (isPlayer || isFloor)
        {
            Explode();
        }
    }

    private void Explode()
    {
        hasExploded = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        for (int i = 0; i < hits.Length; i++)
        {
            SantaLives santaLives = hits[i].GetComponentInParent<SantaLives>();
            if (santaLives != null)
            {
                santaLives.LoseLife(damage);
                break;
            }
        }

        if (anim != null && !string.IsNullOrEmpty(explodeTriggerName))
        {
            anim.SetTrigger(explodeTriggerName);
        }

        Destroy(gameObject, explosionDuration);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}