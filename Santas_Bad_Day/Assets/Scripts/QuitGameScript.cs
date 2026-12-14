using UnityEngine;

public class QuitGameScript : MonoBehaviour // Имя класса должно отличаться от имени метода
{
    public void QuitGame() // Имя метода
    {
        Debug.Log("Выход из игры...");

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}