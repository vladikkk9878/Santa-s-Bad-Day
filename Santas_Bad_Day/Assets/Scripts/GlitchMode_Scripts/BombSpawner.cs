using UnityEngine;

public class BombSpawner : MonoBehaviour
{
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float spawnPadding = 0.8f;
    [SerializeField] private bool onlyInGlitchMode = true;

    private float timer;
    private float minX, maxX, spawnY;

    private void Start()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            minX = cam.ViewportToWorldPoint(new Vector3(0, 1, 0)).x + spawnPadding;
            maxX = cam.ViewportToWorldPoint(new Vector3(1, 1, 0)).x - spawnPadding;
            spawnY = cam.ViewportToWorldPoint(new Vector3(0, 1, 0)).y + 1f;
        }
    }

    private void Update()
    {
        if (bombPrefab == null) return;

        if (onlyInGlitchMode)
        {
            bool isGlitchActive = GlitchModeManager.Instance != null && GlitchModeManager.Instance.IsGlitchModeActive;
            if (!isGlitchActive) return;
        }

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            Vector3 spawnPos = new Vector3(Random.Range(minX, maxX), spawnY, 0f);
            Instantiate(bombPrefab, spawnPos, Quaternion.identity);
        }
    }
}