using UnityEngine;
using TMPro;

public class SantaLives : MonoBehaviour
{
    [SerializeField] private int maxLives = 3;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private PlayerBlink playerBlink;

    private int currentLives;

    public bool IsInvulnerable => playerBlink != null && playerBlink.IsBlinking;

    private void Awake()
    {
        if (playerBlink == null)
        {
            playerBlink = GetComponent<PlayerBlink>();
        }
        currentLives = maxLives;
    }

    private void Start()
    {
        UpdateLivesUI();
    }

    public void LoseLife(int amount = 1)
    {
        if (IsInvulnerable || currentLives <= 0) return;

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