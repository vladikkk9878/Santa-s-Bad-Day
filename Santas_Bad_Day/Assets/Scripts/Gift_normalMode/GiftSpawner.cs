using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GiftSpawner : MonoBehaviour
{
    [Header("3 префаба подарков")]
    [SerializeField] private GameObject commonGiftPrefab; // Обычный подарок (например, красно-жёлтый)
    [SerializeField] private GameObject rareGiftPrefab;   // Редкий подарок (например, зелёно-красный)
    [SerializeField] private GameObject goldenGiftPrefab; // Золотой подарок (бело-золотой)

    [Header("Настройки спавна и шансов")]
    [SerializeField] private float spawnInterval = 1.2f;
    [SerializeField] private float padding = 0.6f;
    [SerializeField] private float rareChance = 25f;
    [SerializeField] private float goldenChance = 5f;

    [Header("Очки за подарки")]
    [SerializeField] private int commonPoints = 10;
    [SerializeField] private int rarePoints = 20;
    [SerializeField] private int goldenPoints = 50;

    [Header("Задержка для конкретной сцены")]
    [SerializeField] private string delaySceneName = "Glitch";
    [SerializeField] private float startDelay = 8f;

    private float timer;
    private Camera cam;
    private bool canSpawn = false;

    private void Start()
    {
        cam = Camera.main;

        if (SceneManager.GetActiveScene().name == delaySceneName)
        {
            StartCoroutine(StartSpawnAfterDelay());
        }
        else
        {
            canSpawn = true;
            SpawnGift();
        }
    }

    private IEnumerator StartSpawnAfterDelay()
    {
        yield return new WaitForSeconds(startDelay);
        canSpawn = true;
        SpawnGift();
    }

    private void Update()
    {
        if (!canSpawn) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnGift();
            timer = 0f;
        }
    }

    private void SpawnGift()
    {
        if (cam == null) return;

        // Определяем, какой из 3 подарков выпадет сейчас
        float roll = Random.Range(0f, 100f);
        GameObject selectedPrefab;
        GiftRarity rarity;
        int points;

        if (roll < goldenChance)
        {
            selectedPrefab = goldenGiftPrefab;
            rarity = GiftRarity.Golden;
            points = goldenPoints;
        }
        else if (roll < goldenChance + rareChance)
        {
            selectedPrefab = rareGiftPrefab;
            rarity = GiftRarity.Rare;
            points = rarePoints;
        }
        else
        {
            selectedPrefab = commonGiftPrefab;
            rarity = GiftRarity.Common;
            points = commonPoints;
        }

        if (selectedPrefab == null) return;

        float minX = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x + padding;
        float maxX = cam.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x - padding;
        float topY = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y + 0.5f;

        Vector3 spawnPos = new Vector3(Random.Range(minX, maxX), topY, 0f);
        GameObject giftObj = Instantiate(selectedPrefab, spawnPos, Quaternion.identity);

        if (giftObj.TryGetComponent(out Gift gift))
        {
            gift.Setup(rarity, points);
        }
    }
}
