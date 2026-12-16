using UnityEngine;
using TMPro;

public class SantaLives : MonoBehaviour
{
    [SerializeField] private int maxLives = 3;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private PlayerBlink playerBlink;

    private int currentLives;

    public bool IsInvulnerable => playerBlink != null && playerBlink.IsBlinking;
    private bool CanUseLives => GlitchModeManager.Instance != null && GlitchModeManager.Instance.IsGlitchModeActive;

    private void Awake()
    {
        if (playerBlink == null)
        {
            playerBlink = GetComponent<PlayerBlink>();
        }
        currentLives = maxLives;

        if (livesText != null)
        {
            livesText.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        if (GlitchModeManager.Instance != null)
        {
            GlitchModeManager.Instance.OnGlitchModeActivated += EnableLivesSystem;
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
        if (livesText != null)
        {
            livesText.gameObject.SetActive(true);
        }
        UpdateLivesUI();
    }

    public void LoseLife(int amount = 1)
    {
        if (!CanUseLives || IsInvulnerable || currentLives <= 0) return;

        currentLives = Mathf.Max(0, currentLives - amount);
        UpdateLivesUI();

        if (playerBlink != null)
        {
            playerBlink.TriggerBlink();
        }
    }

    private void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = $"Жизни: {currentLives}";
        }
    }
}