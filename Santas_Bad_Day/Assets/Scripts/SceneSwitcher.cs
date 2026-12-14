using UnityEngine;
using UnityEngine.SceneManagement;

/*public class SceneSwitcher : MonoBehaviour
{
    [Header("Введите точное название сцены")]
    public string sceneName;

    public void LoadTargetScene()
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning("Имя сцены не указано в Инспекторе!");
        }
    }
}*/

public class SceneSwitcher : MonoBehaviour
{
    public void LoadSceneByName(string nameOfScene)
    {
        SceneManager.LoadScene(nameOfScene);
    }
}