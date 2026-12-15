using UnityEngine;

public class PanelPause : MonoBehaviour
{
    // Срабатывает автоматически в момент включения панели (SetActive(true))
    private void OnEnable()
    {
        Time.timeScale = 0f;
    }

    // Срабатывает автоматически в момент выключения панели (SetActive(false))
    private void OnDisable()
    {
        Time.timeScale = 1f;
    }
}