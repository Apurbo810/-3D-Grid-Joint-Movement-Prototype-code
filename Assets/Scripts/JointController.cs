using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JointController : MonoBehaviour
{
    public List<Transform> cubes = new List<Transform>();
    public List<Transform> connectors = new List<Transform>();

    private List<Vector2Int> gridPositions = new List<Vector2Int>();

    private bool movingFromHead = true;
    private bool isMoving = false;

    public float moveDuration = 0.2f;

    void Start()
    {
        gridPositions.Clear();

        Vector2Int start = new Vector2Int(3, 3);

        for (int i = 0; i < cubes.Count; i++)
        {
            gridPositions.Add(start - new Vector2Int(i, 0));
        }

        UpdateWorldPositionsImmediate();
    }

    void Update()
    {
        HandleMouseSelection();

        if (isMoving) return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
            TryMove(Vector2Int.up);
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            TryMove(Vector2Int.down);
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
            TryMove(Vector2Int.left);
        else if (Input.GetKeyDown(KeyCode.RightArrow))
            TryMove(Vector2Int.right);
    }

    void HandleMouseSelection()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == cubes[0])
                    movingFromHead = true;
                else if (hit.transform == cubes[cubes.Count - 1])
                    movingFromHead = false;
            }
        }
    }

    void TryMove(Vector2Int direction)
    {
        bool moved = false;

        if (movingFromHead)
            moved = MoveFromHead(direction);
        else
            moved = MoveFromTail(-direction);

        if (moved)
            StartCoroutine(SmoothMove());
    }

    bool MoveFromHead(Vector2Int direction)
    {
        Vector2Int newHead = gridPositions[0] + direction;

        if (!GridManager.Instance.IsInsideGrid(newHead))
            return false;

        // Ignore tail position when checking self collision
        for (int i = 0; i < gridPositions.Count - 1; i++)
        {
            if (gridPositions[i] == newHead)
                return false;
        }

        if (GridManager.Instance.IsObstacle(newHead))
            return false;

        for (int i = gridPositions.Count - 1; i > 0; i--)
            gridPositions[i] = gridPositions[i - 1];

        gridPositions[0] = newHead;

        return true;
    }

    bool MoveFromTail(Vector2Int direction)
    {
        int last = gridPositions.Count - 1;
        Vector2Int newTail = gridPositions[last] + direction;

        if (!GridManager.Instance.IsInsideGrid(newTail))
            return false;

        // Ignore head position when checking self collision
        for (int i = 1; i < gridPositions.Count; i++)
        {
            if (gridPositions[i] == newTail)
                return false;
        }

        if (GridManager.Instance.IsObstacle(newTail))
            return false;

        for (int i = 0; i < gridPositions.Count - 1; i++)
            gridPositions[i] = gridPositions[i + 1];

        gridPositions[last] = newTail;

        return true;
    }

    IEnumerator SmoothMove()
    {
        isMoving = true;

        Vector3[] startPositions = new Vector3[cubes.Count];
        Vector3[] targetPositions = new Vector3[cubes.Count];

        for (int i = 0; i < cubes.Count; i++)
        {
            startPositions[i] = cubes[i].position;
            targetPositions[i] = GridManager.Instance.GridToWorld(gridPositions[i]);
        }

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, elapsed / moveDuration);

            for (int i = 0; i < cubes.Count; i++)
            {
                cubes[i].position = Vector3.Lerp(startPositions[i], targetPositions[i], t);
            }

            UpdateConnectors();
            yield return null;
        }

        for (int i = 0; i < cubes.Count; i++)
            cubes[i].position = targetPositions[i];

        UpdateConnectors();
        CheckCheckpoints();

        isMoving = false;
    }

    void UpdateConnectors()
    {
        for (int i = 0; i < connectors.Count; i++)
        {
            Vector3 posA = cubes[i].position;
            Vector3 posB = cubes[i + 1].position;

            connectors[i].position = (posA + posB) / 2f;

            Vector3 dir = posB - posA;

            if (Mathf.Abs(dir.x) > Mathf.Abs(dir.z))
                connectors[i].rotation = Quaternion.Euler(0, 0, 90);
            else
                connectors[i].rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    void UpdateWorldPositionsImmediate()
    {
        for (int i = 0; i < cubes.Count; i++)
            cubes[i].position = GridManager.Instance.GridToWorld(gridPositions[i]);

        UpdateConnectors();
    }

    void CheckCheckpoints()
    {
        CheckpointHandler[] checkpoints =
            FindObjectsByType<CheckpointHandler>(FindObjectsSortMode.None);

        foreach (var checkpoint in checkpoints)
            checkpoint.CheckForTrigger(gridPositions);
    }

    public void ChangeChainColor(Color newColor)
    {
        foreach (var cube in cubes)
        {
            Renderer r = cube.GetComponent<Renderer>();
            r.material.color = newColor;
        }
    }

    public List<Vector2Int> GetGridPositions()
    {
        return gridPositions;
    }
}