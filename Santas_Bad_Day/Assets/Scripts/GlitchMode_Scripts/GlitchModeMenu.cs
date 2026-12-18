using UnityEngine;
using UnityEngine.SceneManagement;

public class GlitchModeMenu : MonoBehaviour
{
    [Header("Объекты замка (кнопка ??? и надпись)")]
    [SerializeField] private GameObject[] lockObjects;

    [Header("Имя игровой сцены")]
    [SerializeField] private string gameSceneName = "Main";

    private void Start()
    {
        bool isUnlocked = PlayerPrefs.GetInt(PlayerCatcher.GlitchUnlockKey, 0) == 1;

        if (lockObjects != null)
        {
            for (int i = 0; i < lockObjects.Length; i++)
            {
                if (lockObjects[i] != null)
                {
                    lockObjects[i].SetActive(!isUnlocked);
                }
            }
        }
    }

    public void StartNormalMode()
    {
        GlitchModeManager.StartDirectlyInGlitch = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void StartGlitchMode()
    {
        GlitchModeManager.StartDirectlyInGlitch = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    [ContextMenu("Сбросить открытие глитч-мода")]
    public void ResetUnlockProgress()
    {
        PlayerPrefs.DeleteKey(PlayerCatcher.GlitchUnlockKey);
        PlayerPrefs.Save();
    }
}