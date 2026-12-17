using System.Collections;
using UnityEngine;

public class CutsceneController : MonoBehaviour
{
    [Header("Анимации Деда Мороза")]
    [SerializeField] private Animator santaAnimator;
    [SerializeField] private string cutsceneStateName = "Fall";
    [SerializeField] private string idleStateName = "Stand'";

    [Header("Настройки запуска игры")]
    [SerializeField] private GiftSpawner giftSpawner;
    [SerializeField] private SantaMovement santaMovement;
    [SerializeField] private float giftDelayAfterCutscene = 3f; // Задержка падения подарков после анимации (в сек.)

    private void Start()
    {
        if (giftSpawner != null) giftSpawner.enabled = false;
        if (santaMovement != null) santaMovement.enabled = false;

        if (santaAnimator != null && !string.IsNullOrEmpty(cutsceneStateName))
        {
            santaAnimator.Play(cutsceneStateName, 0, 0f);
        }
    }

    // Вызывается через Animation Event на последнем кадре анимации
    public void OnCutsceneFinished()
    {
        if (santaAnimator != null && !string.IsNullOrEmpty(idleStateName))
        {
            santaAnimator.Play(idleStateName, 0, 0f);
        }

        // Игроком можно управлять сразу после анимации
        if (santaMovement != null) santaMovement.enabled = true;

        // А подарки запускаем с задержкой
        StartCoroutine(EnableGiftsAfterDelay());
    }

    private IEnumerator EnableGiftsAfterDelay()
    {
        yield return new WaitForSeconds(giftDelayAfterCutscene);

        if (giftSpawner != null)
        {
            giftSpawner.enabled = true;
        }
    }
}