using UnityEngine;
using TMPro;

public class PlayerCatcher : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    public int score = 0;

    private void Start()
    {
        UpdateScoreUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Gift gift))
        {
            AddScore(gift.Points);
            Destroy(other.gameObject);
        }
    }

    public void AddScore(int amount)
    {
        score = Mathf.Max(0, score + amount);
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Счёт: {score}";
        }
    }
}