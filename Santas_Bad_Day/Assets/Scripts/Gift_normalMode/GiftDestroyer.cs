using UnityEngine;

public class GiftDestroyer : MonoBehaviour
{
    [SerializeField] private SantaLives santaLives;

    private void Start()
    {
        if (santaLives == null)
        {
            santaLives = FindFirstObjectByType<SantaLives>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Gift gift))
        {
            if (santaLives != null)
            {
                santaLives.LoseLife(1);
            }

            Destroy(other.gameObject);
        }
    }
}