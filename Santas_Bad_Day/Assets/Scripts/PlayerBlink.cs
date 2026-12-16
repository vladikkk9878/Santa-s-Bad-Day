using System.Collections;
using UnityEngine;

public class PlayerBlink : MonoBehaviour
{
    [SerializeField] private float blinkDuration = 1.0f;
    [SerializeField] private float blinkInterval = 0.1f;
    [SerializeField] private float brightnessBoost = 1.6f;

    private Renderer[] renderers;
    private MaterialPropertyBlock propBlock;
    private Coroutine blinkCoroutine;

    public bool IsBlinking => blinkCoroutine != null;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        propBlock = new MaterialPropertyBlock();
    }

    public void TriggerBlink()
    {
        if (renderers == null || renderers.Length == 0) return;

        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
        }
        blinkCoroutine = StartCoroutine(BlinkRoutine());
    }

    private IEnumerator BlinkRoutine()
    {
        float elapsed = 0f;
        bool isBright = false;

        while (elapsed < blinkDuration)
        {
            isBright = !isBright;
            float val = isBright ? brightnessBoost : 1f;
            SetBrightness(new Color(val, val, val, 1f));

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        SetBrightness(Color.white);
        blinkCoroutine = null;
    }

    private void SetBrightness(Color color)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            renderers[i].GetPropertyBlock(propBlock);
            propBlock.SetColor("_Color", color);
            propBlock.SetColor("_BaseColor", color);
            renderers[i].SetPropertyBlock(propBlock);
        }
    }
}