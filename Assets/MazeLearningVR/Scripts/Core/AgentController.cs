using UnityEngine;

public class AgentController : MonoBehaviour
{
    public MazeBuilder builder;   // чтобы переводить
    public MazeGrid maze;

    public float moveSpeed = 3f;

    public Vector2Int Cell { get; private set; }

    private Vector3 targetPos;
    private bool moving;

    public void SetCell(Vector2Int cell)
    {
        Cell = cell;
        targetPos = builder.GridToWorld(cell.x, cell.y) + new Vector3(0, 0.25f, 0);
        transform.position = targetPos;
        moving = false;
    }

    private void Update()
    {
        if (!moving) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, targetPos) < 0.001f)
        {
            transform.position = targetPos;
            moving = false;
        }
    }

    public bool TryMove(Vector2Int dir)
    {
        Vector2Int next = Cell + dir;
        if (!maze.IsWalkable(next.x, next.y))
            return false;

        Cell = next;
        targetPos = builder.GridToWorld(next.x, next.y) + new Vector3(0, 0.25f, 0);
        moving = true;
        return true;
    }
}
