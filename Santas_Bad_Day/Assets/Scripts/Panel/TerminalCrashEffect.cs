using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TerminalCrashEffect : MonoBehaviour
{
    [Header("Элементы по порядку появления")]
    [SerializeField] private TMP_Text[] textLines;
    [SerializeField] private GameObject[] extraElements;

    [Header("Настройки скорости")]
    [SerializeField] private float charDelay = 0.03f;
    [SerializeField] private float lineDelay = 0.25f;

    private readonly List<string> originalTexts = new List<string>();
    private bool isInitialized = false;

    private void Awake()
    {
        CacheTexts();
    }

    private void CacheTexts()
    {
        if (isInitialized) return;

        originalTexts.Clear();
        if (textLines != null)
        {
            for (int i = 0; i < textLines.Length; i++)
            {
                originalTexts.Add(textLines[i] != null ? textLines[i].text : string.Empty);
            }
        }
        isInitialized = true;
    }

    private void OnEnable()
    {
        CacheTexts();
        StopAllCoroutines();
        StartCoroutine(PlayTerminalSequence());
    }

    private IEnumerator PlayTerminalSequence()
    {
        if (extraElements != null)
        {
            for (int i = 0; i < extraElements.Length; i++)
            {
                if (extraElements[i] != null) extraElements[i].SetActive(false);
            }
        }

        if (textLines != null)
        {
            for (int i = 0; i < textLines.Length; i++)
            {
                if (textLines[i] != null)
                {
                    textLines[i].text = string.Empty;
                }
            }

            for (int i = 0; i < textLines.Length; i++)
            {
                TMP_Text currentLine = textLines[i];
                if (currentLine == null) continue;

                string fullText = originalTexts[i];

                currentLine.text = fullText;
                currentLine.maxVisibleCharacters = 0;

                for (int charIndex = 1; charIndex <= fullText.Length; charIndex++)
                {
                    currentLine.maxVisibleCharacters = charIndex;
                    yield return new WaitForSecondsRealtime(charDelay);
                }

                yield return new WaitForSecondsRealtime(lineDelay);
            }
        }

        if (extraElements != null)
        {
            for (int i = 0; i < extraElements.Length; i++)
            {
                if (extraElements[i] != null) extraElements[i].SetActive(true);
            }
        }
    }
}