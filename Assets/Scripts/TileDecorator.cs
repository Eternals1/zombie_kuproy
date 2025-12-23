using UnityEngine;

public class TileDecorator : MonoBehaviour
{
    [Header("Tile Settings")]
    public float tileSize = 20f;
    public int minObjects = 3;
    public int maxObjects = 10;
    public float edgeMargin = 1f; // jangan terlalu dekat tepi

    [Header("Decoration Prefabs")]
    public GameObject[] decorPrefabs;  // pohon, batu, rumah, dll

    void Start()
    {
        if (decorPrefabs == null || decorPrefabs.Length == 0) return;

        int count = Random.Range(minObjects, maxObjects + 1);

        for (int i = 0; i < count; i++)
        {
            GameObject prefab = decorPrefabs[Random.Range(0, decorPrefabs.Length)];
            if (prefab == null) continue;

            float half = tileSize * 0.5f;

            float x = Random.Range(-half + edgeMargin, half - edgeMargin);
            float z = Random.Range(-half + edgeMargin, half - edgeMargin);

            Vector3 worldPos = transform.position + new Vector3(x, 0f, z);
            Quaternion rot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            Instantiate(prefab, worldPos, rot, transform);
        }
    }
}
