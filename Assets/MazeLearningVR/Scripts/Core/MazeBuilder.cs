using UnityEngine;

public class MazeBuilder : MonoBehaviour
{
    public MazeGrid maze;
    public Transform mazeRoot;

    public GameObject floorPrefab;
    public GameObject wallPrefab;

    [Header("Layout")]
    public float cellSize = 1.0f;
    public Vector3 origin = Vector3.zero;

    public void Build()
    {
        Clear();

        for (int y = 0; y < maze.Height; y++)
        {
            for (int x = 0; x < maze.Width; x++)
            {
                Vector3 pos = GridToWorld(x, y);
                Instantiate(floorPrefab, pos, Quaternion.identity, mazeRoot);

                if (maze.IsWall(x, y))
                    Instantiate(wallPrefab, pos + new Vector3(0, 0.55f, 0), Quaternion.identity, mazeRoot);
            }
        }
    }

    public void Clear()
    {
        if (mazeRoot == null) return;
        
        for (int i = mazeRoot.childCount - 1; i >= 0; i--)
            Destroy(mazeRoot.GetChild(i).gameObject);
    }

    public Vector3 GridToWorld(int x, int y)
    {
        Vector3 local = origin + new Vector3(x * cellSize, 0f, -y * cellSize);
        
        return (mazeRoot != null ? mazeRoot.TransformPoint(local) : local);
    }
}
