using System;
using UnityEngine;

public class GlitchModeManager : MonoBehaviour
{
    public static GlitchModeManager Instance { get; private set; }

    [SerializeField] private PlayerCatcher playerCatcher;
    [SerializeField] private int activationScore = 600;
    [SerializeField] private GameObject[] objectsToActivate;

    public bool IsGlitchModeActive { get; private set; }
    public event Action OnGlitchModeActivated;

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

        SetObjectsActive(false);
    }

    private void Update()
    {
        if (IsGlitchModeActive || playerCatcher == null) return;

        if (playerCatcher.score >= activationScore)
        {
            ActivateGlitchMode();
        }
    }

    public void ActivateGlitchMode()
    {
        if (IsGlitchModeActive) return;

        IsGlitchModeActive = true;
        SetObjectsActive(true);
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