using System.Collections;
using UnityEngine;

public class HidePanelTimer : MonoBehaviour
{
    [Header("Панель, которую нужно скрыть")]
    [SerializeField] private GameObject targetPanel;

    [Header("Задержка перед скрытием (в секундах)")]
    [SerializeField] private float delay = 5f;

    private void Start()
    {
        StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {

        yield return new WaitForSeconds(delay);

        if (targetPanel != null)
        {
            targetPanel.SetActive(false);
        }
    }
}