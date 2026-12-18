using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerCatcher : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject glitchGameOverPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private int victoryScore = 1000;
    [SerializeField] private string menuSceneName = "Menu";

    public const string GlitchUnlockKey = "GlitchModeUnlocked";
    public int score = 0;

    private bool isGameFinished = false;

    private void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (glitchGameOverPanel != null) glitchGameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);

        UpdateScoreUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isGameFinished) return;

        if (other.TryGetComponent(out Gift gift))
        {
            AddScore(gift.Points);
            Destroy(other.gameObject);
        }
    }

    public void AddScore(int amount)
    {
        if (isGameFinished) return;

        score += amount;
        UpdateScoreUI();

        if (score < 0)
        {
            TriggerGameOver();
            return;
        }

        bool isGlitchActive = GlitchModeManager.Instance != null && GlitchModeManager.Instance.IsGlitchModeActive;
        if (isGlitchActive && score >= victoryScore)
        {
            TriggerVictory();
        }
    }

    public void TriggerGameOver()
    {
        if (isGameFinished) return;
        isGameFinished = true;

        bool isGlitchActive = GlitchModeManager.Instance != null && GlitchModeManager.Instance.IsGlitchModeActive;

        if (isGlitchActive && glitchGameOverPanel != null)
        {
            glitchGameOverPanel.SetActive(true);
        }
        else if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void TriggerVictory()
    {
        if (isGameFinished) return;
        isGameFinished = true;

        PlayerPrefs.SetInt(GlitchUnlockKey, 1);
        PlayerPrefs.Save();

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }
}