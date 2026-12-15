using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneOnGlitch : MonoBehaviour
{
    [Header("Ссылка на скрипт со счётом")]
    [SerializeField] private PlayerCatcher scoreScript;

    [Header("Настройки перехода")]
    [SerializeField] private int targetScore = 600;
    [SerializeField] private string nextSceneName = "NextScene";

    private bool isTransitioned = false;

    private void Update()
    {
        if (!isTransitioned && scoreScript != null && scoreScript.score >= targetScore)
        {
            isTransitioned = true;
            SceneManager.LoadScene(nextSceneName);
        }
    }
}