using UnityEngine;

public class GiftSpawner : MonoBehaviour
{
    [SerializeField] private GameObject giftPrefab;
    [SerializeField] private float spawnInterval = 1.2f;
    [SerializeField] private float padding = 0.6f;
    [SerializeField] private float rareChance = 25f;
    [SerializeField] private float goldenChance = 5f;
    [SerializeField] private int commonPoints = 10;
    [SerializeField] private int rarePoints = 20;
    [SerializeField] private int goldenPoints = 50;

    private float timer;
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnGift();
            timer = 0f;
        }
    }

    private void SpawnGift()
    {
        if (giftPrefab == null || cam == null) return;

        float minX = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x + padding;
        float maxX = cam.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x - padding;
        float topY = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y + 0.5f;

        Vector3 spawnPos = new Vector3(Random.Range(minX, maxX), topY, 0f);
        GameObject giftObj = Instantiate(giftPrefab, spawnPos, Quaternion.identity);

        if (giftObj.TryGetComponent(out Gift gift))
        {
            AssignRarity(gift);
        }
    }

    private void AssignRarity(Gift gift)
    {
        float roll = Random.Range(0f, 100f);

        if (roll < goldenChance)
        {
            gift.Setup(GiftRarity.Golden, goldenPoints, new Color(1f, 0.84f, 0f));
        }
        else if (roll < goldenChance + rareChance)
        {
            gift.Setup(GiftRarity.Rare, rarePoints, new Color(0.2f, 0.6f, 1f));
        }
        else
        {
            gift.Setup(GiftRarity.Common, commonPoints, new Color(0.2f, 0.85f, 0.3f));
        }
    }
}