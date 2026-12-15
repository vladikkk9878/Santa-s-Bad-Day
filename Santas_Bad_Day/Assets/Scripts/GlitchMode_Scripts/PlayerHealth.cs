using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Настройки жизней")]
    public int maxLives = 3;
    public float invincibilityTime = 1.0f; // Защита от двойного урона в одну секунду

    [Header("Интерфейс")]
    public Image[] heartImages;       // Массив из 3 сердечек
    public GameObject gameOverPanel;  // Панель проигрыша

    private int currentLives;
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        currentLives = maxLives;
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateHeartsUI();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    // Обычный урон (-1 сердце: от пули или бильярдного шара)
    public void TakeDamage(int damage = 1)
    {
        if (isInvincible || currentLives <= 0) return;

        currentLives = Mathf.Max(0, currentLives - damage);
        UpdateHeartsUI();

        if (currentLives <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvincibilityRoutine());
        }
    }

    // Мгновенная смерть (от взрыва бомбы)
    public void InstantKill()
    {
        if (currentLives <= 0) return;

        currentLives = 0;
        UpdateHeartsUI();
        Die();
    }

    private void UpdateHeartsUI()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] != null)
            {
                // Показываем сердечко, только если его номер меньше оставшихся жизней
                heartImages[i].enabled = i < currentLives;
            }
        }
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        float elapsed = 0f;

        while (elapsed < invincibilityTime)
        {
            if (spriteRenderer != null) spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        if (spriteRenderer != null) spriteRenderer.enabled = true;
        isInvincible = false;
    }

    private void Die()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        gameObject.SetActive(false);
    }
}