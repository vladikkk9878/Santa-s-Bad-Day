using System;
using UnityEngine;

public class GlitchModeManager : MonoBehaviour
{
    public static GlitchModeManager Instance { get; private set; }
    public static bool StartDirectlyInGlitch = false;

    [SerializeField] private PlayerCatcher playerCatcher;
    [SerializeField] private int activationScore = 600;
    [SerializeField] private GameObject[] objectsToActivate;
    [SerializeField] private Animator santaAnimator;

    [Header("Чёрный экран перехода")]
    [SerializeField] private GameObject transitionBlackPanel;

    public bool IsGlitchModeActive { get; private set; }
    public bool IsTransitioning { get; private set; }
    public event Action OnGlitchModeActivated;

    private bool isEndlessNormalMode = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (playerCatcher == null)
        {
            playerCatcher = FindFirstObjectByType<PlayerCatcher>();
        }

        if (santaAnimator == null)
        {
            SantaMovement santa = FindFirstObjectByType<SantaMovement>();
            if (santa != null)
            {
                santaAnimator = santa.GetComponent<Animator>();
            }
        }

        if (transitionBlackPanel != null)
        {
            transitionBlackPanel.SetActive(false);
        }

        SetObjectsActive(false);
    }

    private void Start()
    {
        if (StartDirectlyInGlitch)
        {
            StartDirectlyInGlitch = false;
            ActivateGlitchMode();
        }
        else if (PlayerPrefs.GetInt(PlayerCatcher.GlitchUnlockKey, 0) == 1)
        {
            isEndlessNormalMode = true;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        OnGlitchModeActivated = null;
        Time.timeScale = 1f;
    }

    private void Update()
    {

        if (isEndlessNormalMode || IsGlitchModeActive || IsTransitioning || playerCatcher == null) return;

        if (playerCatcher.score >= activationScore)
        {
            ShowTransitionPanel();
        }
    }

    private void ShowTransitionPanel()
    {
        IsTransitioning = true;
        Time.timeScale = 0f;

        if (transitionBlackPanel != null)
        {
            transitionBlackPanel.SetActive(true);
        }
        else
        {
            ContinueFromTransition();
        }
    }

    public void ContinueFromTransition()
    {
        if (!IsTransitioning) return;

        if (transitionBlackPanel != null)
        {
            transitionBlackPanel.SetActive(false);
        }

        Time.timeScale = 1f;
        IsTransitioning = false;

        ActivateGlitchMode();
    }

    public void ActivateGlitchMode()
    {
        if (IsGlitchModeActive) return;

        IsGlitchModeActive = true;
        SetObjectsActive(true);

        if (santaAnimator != null)
        {
            santaAnimator.SetBool("IsGlitch", true);
        }

        OnGlitchModeActivated?.Invoke();
    }

    private void SetObjectsActive(bool state)
    {
        if (objectsToActivate == null) return;

        for (int i = 0; i < objectsToActivate.Length; i++)
        {
            if (objectsToActivate[i] != null)
            {
                objectsToActivate[i].SetActive(state);
            }
        }
    }
}