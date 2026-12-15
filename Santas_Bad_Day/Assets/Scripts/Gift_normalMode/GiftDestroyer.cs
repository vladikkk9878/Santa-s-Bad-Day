using UnityEngine;

public class GiftDestroyer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Gift gift))
        {
            Destroy(other.gameObject);
        }
    }
}