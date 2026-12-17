using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    [Header("Настройки затемнения")]
    [SerializeField] private Image fadeImage;           // Чёрный Image на весь экран
    [SerializeField] private float fadeDuration = 0.5f; // Скорость затемнения

    private void Start()
    {
        // При старте каждой сцены экран плавно осветляется из чёрного
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 1f;
            fadeImage.color = c;
            StartCoroutine(Fade(0f));
        }
    }

    // Привязываем этот метод напрямую к кнопке в OnClick()
    public void FadeToScene(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            Time.timeScale = 1f;
            StopAllCoroutines();
            StartCoroutine(TransitionRoutine(sceneName));
        }
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        // 1. Плавно затемняем экран до чёрного
        yield return StartCoroutine(Fade(1f));

        // 2. Загружаем следующую сцену (а она в своём Start() сама плавно осветлится)
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        if (fadeImage == null) yield break;

        fadeImage.raycastTarget = true;
        float startAlpha = fadeImage.color.a;
        float timer = 0f;
        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(startAlpha, targetAlpha, timer / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = targetAlpha;
        fadeImage.color = color;
        fadeImage.raycastTarget = (targetAlpha > 0.01f);
    }
}
