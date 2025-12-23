using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Zombie Prefabs")]
    public GameObject zombieNormalPrefab;
    public GameObject zombieStrongPrefab;
    public GameObject zombieElitePrefab;

    [Header("Spawn Timing")]
    public float spawnInterval = 2f;
    public float spawnRadius = 15f;
    public float minSpawnInterval = 0.5f;
    public float difficultyIncreaseRate = 0.01f; // pengurang interval per detik

    [Header("Level Unlock")]
    [Tooltip("Level player minimal untuk mulai spawn Zombie Kuat")]
    public int strongZombieUnlockLevel = 5;

    [Tooltip("Level player minimal untuk mulai spawn Zombie Sangat Kuat")]
    public int eliteZombieUnlockLevel = 10;

    float timer = 0f;
    Transform player;
    PlayerStats playerStats;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerStats = playerObj.GetComponent<PlayerStats>();
        }
    }

    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.currentState != GameState.Playing)
            return;

        if (player == null) return;

        timer += Time.deltaTime;

        // Kurangi interval spawn pelan-pelan (semakin lama game, semakin cepat spawn)
        spawnInterval = Mathf.Max(minSpawnInterval,
            spawnInterval - difficultyIncreaseRate * Time.deltaTime);

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        GameObject prefab = ChooseZombiePrefab();
        if (prefab == null || player == null) return;

        // Posisi kasar di atas sekitar player
        Vector2 randCircle = Random.insideUnitCircle.normalized * spawnRadius;
        Vector3 spawnPos = new Vector3(
            player.position.x + randCircle.x,
            player.position.y + 5f, // cukup tinggi di atas player
            player.position.z + randCircle.y
        );

        // Raycast ke bawah untuk cari ground
        if (Physics.Raycast(spawnPos, Vector3.down, out RaycastHit hit, 20f))
        {
            spawnPos = hit.point; // tepat menyentuh permukaan ground
        }
        else
        {
            // fallback kalau tidak kena apa-apa
            spawnPos.y = 0f;
        }

        Instantiate(prefab, spawnPos, Quaternion.identity);
    }



    GameObject ChooseZombiePrefab()
    {
        if (playerStats == null)
        {
            // fallback: kalau belum ada PlayerStats, selalu spawn normal
            return zombieNormalPrefab;
        }

        int level = playerStats.level;
        float r = Random.value;

        // Level awal: hanya zombie biasa
        if (level < strongZombieUnlockLevel)
        {
            return zombieNormalPrefab;
        }
        // Sudah bisa spawn zombie kuat, tapi elite belum
        else if (level < eliteZombieUnlockLevel)
        {
            // contoh: 70% normal, 30% strong
            if (r < 0.7f) return zombieNormalPrefab;
            else return zombieStrongPrefab;
        }
        // Sudah bisa spawn semua tier
        else
        {
            // contoh: 50% normal, 35% strong, 15% elite
            if (r < 0.5f) return zombieNormalPrefab;
            else if (r < 0.85f) return zombieStrongPrefab;
            else return zombieElitePrefab;
        }
    }
}
