using UnityEngine;

public enum HazardType
{
    BilliardBall,  // Бильярдный шар: летит по диагонали, -1 жизнь
    Bomb           // Бомба: взрыв по радиусу, мгновенная смерть
}

[RequireComponent(typeof(Rigidbody2D))]
public class FallingHazard : MonoBehaviour
{
    public HazardType hazardType;

    [Header("Настройки бильярдного шара")]
    public float diagonalSpeedX = 4f;
    public float fallSpeedY = 5f;

    [Header("Настройки бомбы")]
    public float explosionRadius = 2.5f;
    public LayerMask playerLayer;
    public GameObject explosionEffectPrefab;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Бильярдный шар сразу летит по диагонали влево или вправо
        if (hazardType == HazardType.BilliardBall)
        {
            float dirX = Random.value > 0.5f ? 1f : -1f;
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(dirX * diagonalSpeedX, -fallSpeedY);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (hazardType == HazardType.BilliardBall)
        {
            if (other.TryGetComponent(out PlayerHealth health))
            {
                health.TakeDamage(1);
            }
            Destroy(gameObject);
        }
        else if (hazardType == HazardType.Bomb)
        {
            Explode();
        }
    }

    private void Explode()
    {
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        // Проверяем, попал ли Дед Мороз в радиус взрыва
        Collider2D hitPlayer = Physics2D.OverlapCircle(transform.position, explosionRadius, playerLayer);
        if (hitPlayer != null && hitPlayer.TryGetComponent(out PlayerHealth health))
        {
            health.InstantKill();
        }

        Destroy(gameObject);
    }
}
