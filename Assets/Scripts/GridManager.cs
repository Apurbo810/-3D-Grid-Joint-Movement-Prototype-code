using System.Collections.Generic;
using UnityEngine;
[ExecuteAlways]
public class GridManager : MonoBehaviour
{
    private HashSet<Vector2Int> obstacles = new HashSet<Vector2Int>();
    public static GridManager Instance;
    public int width = 8;
    public int height = 8;
    public float cellSize = 1f;
    public GameObject tilePrefab;
    public int Width => width;
    public int Height => height;
    public float CellSize => cellSize;
    
    void OnEnable()
    {
        GenerateGrid();
    }
    public void RegisterObstacle(Vector2Int gridPos)
    {
        obstacles.Add(gridPos);
    }

    public bool IsObstacle(Vector2Int pos)
    {
        return obstacles.Contains(pos);
    }

    void Awake()
    {
        Instance = this;
    }
    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        return new Vector3(
            gridPos.x * cellSize - (width * cellSize) / 2f + cellSize / 2f,
            0.5f,
            gridPos.y * cellSize - (height * cellSize) / 2f + cellSize / 2f
        );
    }

    public bool IsInsideGrid(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < width &&
            pos.y >= 0 && pos.y < height;
    }
    void GenerateGrid()
    {
        // Clear old tiles
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 pos = new Vector3(
                    x * cellSize - (width * cellSize) / 2f + cellSize / 2f,
                    0,
                    z * cellSize - (height * cellSize) / 2f + cellSize / 2f
                );

                GameObject tile = Instantiate(tilePrefab, pos, Quaternion.identity);
                tile.transform.SetParent(transform);
            }
        }
    }
}