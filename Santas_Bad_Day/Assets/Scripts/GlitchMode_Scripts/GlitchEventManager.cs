using System.Collections;
using UnityEngine;

public class GlitchEventManager : MonoBehaviour
{
    [Header("Ссылки на системы")]
    public Rigidbody2D playerRb;
    public ScreenGlitchEffect screenGlitch; // Удали эту строку, если искажение экрана тоже убрали

    [Header("Префабы для событий")]
    public GameObject[] giftPrefabs;      // Перетащи сюда все 3 префаба подарков
    public GameObject billiardBallPrefab; // Префаб бильярдного шара
    public GameObject bombPrefab;         // Префаб бомбы

    [Header("Тайминги")]
    public float startDelay = 8f;        // Задержка после стартовой панели
    public float timeBetweenEvents = 7f;
    public float eventDuration = 6f;

    private float defaultGravity;
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
        if (playerRb != null) defaultGravity = playerRb.gravityScale;

        StartCoroutine(EventLoop());
    }

    private IEnumerator EventLoop()
    {
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            // Шанс запустить изменение гравитации параллельно
            if (Random.value > 0.5f)
            {
                StartCoroutine(GravityEvent());
            }

            // Выбираем событие: 0 - Бильярдные шары, 1 - Дождь из предметов, 2 - Искажение экрана
            int eventIndex = Random.Range(0, 3);
            switch (eventIndex)
            {
                case 0: yield return StartCoroutine(BilliardEvent()); break;
                case 1: yield return StartCoroutine(ItemRainEvent()); break;
                case 2: screenGlitch?.TriggerGlitch(); break;
            }

            yield return new WaitForSeconds(timeBetweenEvents);
        }
    }

    // Событие: Бильярдные шары по диагонали
    private IEnumerator BilliardEvent()
    {
        float timer = 0f;
        while (timer < eventDuration)
        {
            SpawnAtTop(billiardBallPrefab);
            yield return new WaitForSeconds(1.0f);
            timer += 1.0f;
        }
    }

    // Событие: Дождь из оставшихся предметов (подарки, шары, бомбы)
    private IEnumerator ItemRainEvent()
    {
        float timer = 0f;
        while (timer < eventDuration)
        {
            float roll = Random.value;
            GameObject prefabToSpawn;

            if (roll < 0.5f && giftPrefabs.Length > 0)
            {
                // 50% шанс на случайный подарок
                prefabToSpawn = giftPrefabs[Random.Range(0, giftPrefabs.Length)];
            }
            else if (roll < 0.8f)
            {
                // 30% шанс на бильярдный шар
                prefabToSpawn = billiardBallPrefab;
            }
            else
            {
                // 20% шанс на бомбу
                prefabToSpawn = bombPrefab;
            }

            SpawnAtTop(prefabToSpawn);
            yield return new WaitForSeconds(0.4f);
            timer += 0.4f;
        }
    }

    // Изменение гравитации на короткое время
    private IEnumerator GravityEvent()
    {
        if (playerRb == null) yield break;

        playerRb.gravityScale = Random.value > 0.5f ? 0.6f : 4.0f;
        yield return new WaitForSeconds(5f);
        playerRb.gravityScale = defaultGravity;
    }

    private void SpawnAtTop(GameObject prefab)
    {
        if (prefab == null || cam == null) return;
        float minX = cam.ViewportToWorldPoint(new Vector3(0.1f, 0f, 0f)).x;
        float maxX = cam.ViewportToWorldPoint(new Vector3(0.9f, 0f, 0f)).x;
        float topY = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y + 0.5f;

        Instantiate(prefab, new Vector3(Random.Range(minX, maxX), topY, 0f), Quaternion.identity);
    }
}
