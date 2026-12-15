using System.Collections;
using UnityEngine;

public class ScreenGlitchEffect : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform cameraTransform;
    public GameObject glitchLinesOverlay; // Полупрозрачная панель с горизонтальными полосами

    [Header("Настройки")]
    public float duration = 1.5f;
    public float shakeMagnitude = 0.25f;

    public void TriggerGlitch()
    {
        StartCoroutine(GlitchRoutine());
    }

    private IEnumerator GlitchRoutine()
    {
        if (cameraTransform == null) cameraTransform = Camera.main.transform;
        Vector3 originalPos = cameraTransform.localPosition;

        if (glitchLinesOverlay != null) glitchLinesOverlay.SetActive(true);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // Краткое смещение экрана
            float offsetX = Random.Range(-shakeMagnitude, shakeMagnitude);
            float offsetY = Random.Range(-shakeMagnitude * 0.5f, shakeMagnitude * 0.5f);
            cameraTransform.localPosition = originalPos + new Vector3(offsetX, offsetY, 0f);

            // Мигание полос помех
            if (glitchLinesOverlay != null && Random.value > 0.6f)
            {
                glitchLinesOverlay.SetActive(!glitchLinesOverlay.activeSelf);
            }

            yield return new WaitForSeconds(0.05f);
            elapsed += 0.05f;
        }

        cameraTransform.localPosition = originalPos;
        if (glitchLinesOverlay != null) glitchLinesOverlay.SetActive(false);
    }
}