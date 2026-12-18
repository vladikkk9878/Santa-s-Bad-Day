using UnityEngine;
using UnityEngine.UI;

public class SantaLives : MonoBehaviour
{
    [SerializeField] private int maxLives = 3;
    [SerializeField] private Image[] heartImages;
    [SerializeField] private PlayerBlink playerBlink;
    [SerializeField] private PlayerCatcher playerCatcher;

    private int currentLives;

    public bool IsInvulnerable => playerBlink != null && playerBlink.IsBlinking;
    private bool CanUseLives => GlitchModeManager.Instance != null && GlitchModeManager.Instance.IsGlitchModeActive;

    private void Awake()
    {
        if (playerBlink == null)
        {
            playerBlink = GetComponent<PlayerBlink>();
        }

        if (playerCatcher == null)
        {
            playerCatcher = FindFirstObjectByType<PlayerCatcher>();
        }

        currentLives = maxLives;
        SetHeartsVisible(false);
    }

    private void Start()
    {
        if (GlitchModeManager.Instance != null)
        {
            GlitchModeManager.Instance.OnGlitchModeActivated += EnableLivesSystem;

            if (GlitchModeManager.Instance.IsGlitchModeActive)
            {
                EnableLivesSystem();
            }
        }
        UpdateLivesUI();
    }

    private void OnDestroy()
    {
        if (GlitchModeManager.Instance != null)
        {
            GlitchModeManager.Instance.OnGlitchModeActivated -= EnableLivesSystem;
        }
    }

    private void EnableLivesSystem()
    {
        currentLives = maxLives;
        SetHeartsVisible(true);
        UpdateLivesUI();
    }

    public void LoseLife(int amount = 1)
    {
        if (!CanUseLives || IsInvulnerable || currentLives <= 0) return;

        currentLives = Mathf.Max(0, currentLives - amount);
        UpdateLivesUI();

        if (currentLives <= 0)
        {
            if (playerCatcher != null)
            {
                playerCatcher.TriggerGameOver();
            }
            return;
        }

        if (playerBlink != null)
        {
            playerBlink.TriggerBlink();
        }
    }

    private void SetHeartsVisible(bool visible)
    {
        if (heartImages == null) return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] != null)
            {
                heartImages[i].gameObject.SetActive(visible);
            }
        }
    }

    private void UpdateLivesUI()
    {
        if (heartImages == null) return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] != null)
            {
                heartImages[i].enabled = i < currentLives;
            }
        }
    }
}