using System.Collections.Generic;
using UnityEngine;

public class GroundManager : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject groundTilePrefab;

    [Header("Tile Settings")]
    public float tileSize = 20f;              // HARUS sesuai dengan ukuran ground
    public int tilesVisibleInRadius = 2;      // 2 artinya 5x5 tile di sekitar player

    // simpan tile yang sudah dibuat, key = koordinat grid
    private Dictionary<Vector2Int, GameObject> spawnedTiles =
        new Dictionary<Vector2Int, GameObject>();

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        // koordinat tile tempat player berada
        int playerTileX = Mathf.FloorToInt(player.position.x / tileSize);
        int playerTileY = Mathf.FloorToInt(player.position.z / tileSize);

        // spawn tile di sekitar player dalam radius
        for (int x = -tilesVisibleInRadius; x <= tilesVisibleInRadius; x++)
        {
            for (int y = -tilesVisibleInRadius; y <= tilesVisibleInRadius; y++)
            {
                Vector2Int coord = new Vector2Int(playerTileX + x, playerTileY + y);

                if (!spawnedTiles.ContainsKey(coord))
                {
                    Vector3 tilePos = new Vector3(coord.x * tileSize, 0f, coord.y * tileSize);
                    GameObject tile = Instantiate(groundTilePrefab, tilePos, Quaternion.identity, transform);
                    spawnedTiles.Add(coord, tile);
                }
            }
        }

        // OPTIONAL: bersihkan tile yang terlalu jauh
        CleanupFarTiles(playerTileX, playerTileY);
    }

    void CleanupFarTiles(int centerX, int centerY)
    {
        List<Vector2Int> toRemove = null;

        foreach (var kvp in spawnedTiles)
        {
            int dx = Mathf.Abs(kvp.Key.x - centerX);
            int dy = Mathf.Abs(kvp.Key.y - centerY);

            // buang tile di luar radius+1
            if (dx > tilesVisibleInRadius + 1 || dy > tilesVisibleInRadius + 1)
            {
                if (toRemove == null) toRemove = new List<Vector2Int>();
                toRemove.Add(kvp.Key);
            }
        }

        if (toRemove != null)
        {
            foreach (var key in toRemove)
            {
                Destroy(spawnedTiles[key]);
                spawnedTiles.Remove(key);
            }
        }
    }
}
