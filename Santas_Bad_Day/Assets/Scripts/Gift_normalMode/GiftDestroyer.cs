using UnityEngine;

public class GiftDestroyer : MonoBehaviour
{
    [SerializeField] private SantaLives santaLives;
    [SerializeField] private PlayerCatcher playerCatcher;

    private void Start()
    {
        if (santaLives == null)
        {
            santaLives = FindFirstObjectByType<SantaLives>();
        }

        if (playerCatcher == null)
        {
            playerCatcher = FindFirstObjectByType<PlayerCatcher>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Gift gift))
        {
            bool isGlitchActive = GlitchModeManager.Instance != null && GlitchModeManager.Instance.IsGlitchModeActive;

            if (isGlitchActive)
            {
                if (santaLives != null)
                {
                    santaLives.LoseLife(1);
                }

                if (playerCatcher != null)
                {
                    int penalty = Mathf.RoundToInt(gift.Points * 0.5f);
                    playerCatcher.AddScore(-penalty);
                }
            }

            Destroy(other.gameObject);
        }
    }
}