using UnityEngine;
using System.Collections.Generic;
public class CheckpointHandler : MonoBehaviour
{
    public Color checkpointColor = Color.yellow;
    private Vector2Int gridPosition;
    private bool triggered = false;

    void Start()
    {
        Vector3 pos = transform.position;

        gridPosition = new Vector2Int(
            Mathf.RoundToInt(pos.x + GridManager.Instance.Width / 2f - 0.5f),
            Mathf.RoundToInt(pos.z + GridManager.Instance.Height / 2f - 0.5f)
        );
    }

    public void CheckForTrigger(List<Vector2Int> chainPositions)
    {
        if (triggered) return;

        foreach (var pos in chainPositions)
        {
            if (pos == gridPosition)
            {
                triggered = true;
                JointController controller = FindFirstObjectByType<JointController>();
                controller.ChangeChainColor(checkpointColor);
                break;
            }
        }
    }
}