using System.Collections;
using UnityEngine;

public class PanelFader : MonoBehaviour
{
    [Header("Перетащите сюда вашу панель из Hierarchy")]
    public GameObject targetPanel;

    [Header("Настройки времени (в секундах)")]
    public float fadeInDuration = 0.1f;
    public float stayDuration = 2.0f;
    public float fadeOutDuration = 0.5f;

    private Coroutine currentRoutine;

    public void ShowAndFadeOut()
    {
        if (targetPanel == null)
        {
            Debug.LogWarning("Панель не назначена в Инспекторе!");
            return;
        }

        CanvasGroup canvasGroup = targetPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = targetPanel.AddComponent<CanvasGroup>();
        }

        targetPanel.SetActive(true);

        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
        }

        currentRoutine = StartCoroutine(FadeRoutine(canvasGroup));
    }

    private IEnumerator FadeRoutine(CanvasGroup canvasGroup)
    {
        canvasGroup.blocksRaycasts = true;

        float timer = 0f;
        while (timer < fadeInDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(timer / fadeInDuration);
            yield return null;
        }
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(stayDuration);

        timer = 0f;
        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(timer / fadeOutDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;

        canvasGroup.blocksRaycasts = false;
        targetPanel.SetActive(false);
    }
}
