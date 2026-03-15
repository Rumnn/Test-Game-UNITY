using UnityEngine;

/// <summary>
/// Spawner quản lý việc tạo ra các viên đạn.
/// - Tạo đạn tại các vị trí ngẫu nhiên quanh viền màn hình
/// - Hướng đạn về phía người chơi hoặc bay ngang qua
/// - Tăng tần suất spawn dần dần theo thời gian
/// </summary>
public class Spawner : MonoBehaviour
{
    [Header("Bullet Prefab")]
    [SerializeField] private GameObject bulletPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float initialSpawnRate = 1.5f; // Số đạn spawn mỗi giây
    private float currentSpawnRate;
    private float spawnTimer = 0f;

    [Header("Spawn Frequency Increase")]
    [SerializeField] private float spawnRateIncreasePercentage = 0.05f; // Tăng 5% tần suất mỗi 30 giây
    [SerializeField] private float spawnRateIncreaseInterval = 30f;
    private float timeSinceLastSpawnRateIncrease = 0f;

    [Header("Direction Settings")]
    [SerializeField] private float chanceToAimAtPlayer = 0.6f; // 60% đạn bay về phía người chơi
    [SerializeField] private float randomAngleVariation = 30f; // ±30 độ biến động hướng

    private Camera mainCamera;
    private Vector2 screenBounds;
    private Transform playerTransform;

    private void Start()
    {
        mainCamera = Camera.main;
        screenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        
        playerTransform = FindObjectOfType<PlayerController>().transform;
        currentSpawnRate = initialSpawnRate;
    }

    private void Update()
    {
        if (!GameManager.IsGameActive)
            return;

        spawnTimer += Time.deltaTime;
        timeSinceLastSpawnRateIncrease += Time.deltaTime;

        // Tăng tần suất spawn
        if (timeSinceLastSpawnRateIncrease >= spawnRateIncreaseInterval)
        {
            IncreaseSpawnRate();
            timeSinceLastSpawnRateIncrease = 0f;
        }

        // Kiểm tra xem có nên spawn đạn không
        if (spawnTimer >= 1f / currentSpawnRate)
        {
            SpawnBullet();
            spawnTimer = 0f;
        }
    }

    /// <summary>
    /// Tăng tần suất spawn của đạn
    /// </summary>
    private void IncreaseSpawnRate()
    {
        currentSpawnRate *= (1f + spawnRateIncreasePercentage);
        Debug.Log($"Spawn rate increased! New rate: {currentSpawnRate:F2} bullets/sec");
    }

    /// <summary>
    /// Tạo một viên đạn mới
    /// </summary>
    private void SpawnBullet()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("Bullet prefab not assigned!");
            return;
        }

        // Chọn vị trí spawn ngẫu nhiên trên viền màn hình
        Vector3 spawnPosition = GetRandomSpawnPosition();

        // Tạo đạn
        GameObject bulletObject = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
        Bullet bulletScript = bulletObject.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            // Xác định hướng đạn
            Vector2 bulletDirection = GetBulletDirection(spawnPosition);
            bulletScript.Initialize(bulletDirection);
        }
    }

    /// <summary>
    /// Lấy vị trí spawn ngẫu nhiên trên viền màn hình
    /// </summary>
    private Vector3 GetRandomSpawnPosition()
    {
        float side = Random.value;
        Vector3 spawnPos = Vector3.zero;

        if (side < 0.25f) // Top
        {
            spawnPos = new Vector3(Random.Range(-screenBounds.x, screenBounds.x), screenBounds.y + 2f, 0);
        }
        else if (side < 0.5f) // Bottom
        {
            spawnPos = new Vector3(Random.Range(-screenBounds.x, screenBounds.x), -screenBounds.y - 2f, 0);
        }
        else if (side < 0.75f) // Left
        {
            spawnPos = new Vector3(-screenBounds.x - 2f, Random.Range(-screenBounds.y, screenBounds.y), 0);
        }
        else // Right
        {
            spawnPos = new Vector3(screenBounds.x + 2f, Random.Range(-screenBounds.y, screenBounds.y), 0);
        }

        return spawnPos;
    }

    /// <summary>
    /// Xác định hướng của đạn (bay về phía người chơi hoặc bay ngang)
    /// </summary>
    private Vector2 GetBulletDirection(Vector3 spawnPosition)
    {
        Vector2 direction = Vector2.zero;

        if (Random.value < chanceToAimAtPlayer)
        {
            // Bay về phía người chơi
            direction = (playerTransform.position - spawnPosition).normalized;
        }
        else
        {
            // Bay ngang qua màn hình
            direction = new Vector2(Random.value > 0.5f ? 1 : -1, Random.Range(-0.5f, 0.5f)).normalized;
        }

        // Thêm biến động hướng
        float angleVariation = Random.Range(-randomAngleVariation, randomAngleVariation) * Mathf.Deg2Rad;
        float cos = Mathf.Cos(angleVariation);
        float sin = Mathf.Sin(angleVariation);
        
        Vector2 rotatedDirection = new Vector2(
            direction.x * cos - direction.y * sin,
            direction.x * sin + direction.y * cos
        );

        return rotatedDirection;
    }
}
