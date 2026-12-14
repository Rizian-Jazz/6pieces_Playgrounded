using UnityEngine;
using System.Collections.Generic;

public class Mapa : MonoBehaviour
{
    public GameObject tilePrefab;
    public Transform player;
    public float TileSize = 1f;
    public int RadiusVision = 10; 

    private Dictionary<Vector2Int, GameObject> tilesAtivos = new Dictionary<Vector2Int, GameObject>();
    private List<Vector2Int> paraRemover = new List<Vector2Int>();

    void FixedUpdate()
    {
        int playerX = Mathf.RoundToInt(player.position.x / TileSize);
        int playerY = Mathf.RoundToInt(player.position.y / TileSize);

        int fimX = playerX + RadiusVision + 1;
        int fimY = playerY + RadiusVision + 1;

        for (int x = playerX - RadiusVision; x != fimX; x++)
        {
            for (int y = playerY - RadiusVision; y != fimY; y++)
            {
                Vector2Int coord = new Vector2Int(x, y);
                if (!tilesAtivos.ContainsKey(coord))
                {
                    GameObject tile = Instantiate(tilePrefab, new Vector3(x * TileSize, y * TileSize, 0), Quaternion.identity, transform);
                    tilesAtivos[coord] = tile;
                }
            }
        }

        paraRemover.Clear();
        int limite = RadiusVision + 2;

        foreach (var item in tilesAtivos)
        {
            Vector2Int coord = item.Key;
            int distX = Mathf.Abs(coord.x - playerX);
            int distY = Mathf.Abs(coord.y - playerY);

            if (Mathf.Clamp(distX, 0, limite) != distX || Mathf.Clamp(distY, 0, limite) != distY)
            {
                Destroy(item.Value);
                paraRemover.Add(coord);
            }
        }

        foreach (var coord in paraRemover)
        {
            tilesAtivos.Remove(coord);
        }
    }
}
