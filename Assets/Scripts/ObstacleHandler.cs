using UnityEngine;

public class ObstacleHandler : MonoBehaviour
{
    void Start()
    {
        Vector3 pos = transform.position;

        Vector2Int gridPos = new Vector2Int(
            Mathf.RoundToInt(pos.x + GridManager.Instance.Width / 2f - 0.5f),
            Mathf.RoundToInt(pos.z + GridManager.Instance.Height / 2f - 0.5f)
        );

        GridManager.Instance.RegisterObstacle(gridPos);
    }
}