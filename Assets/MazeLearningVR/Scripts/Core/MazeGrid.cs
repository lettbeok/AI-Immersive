using UnityEngine;

public class MazeGrid : MonoBehaviour
{
    // 0 = floor, 1 = wall, 2 = start, 3 = goal
    private readonly int[,] grid =
    {
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
        {1,2,0,0,0,1,0,0,0,0,0,1,0,0,1},
        {1,0,1,1,0,1,0,1,1,1,0,1,0,1,1},
        {1,0,1,0,0,0,0,1,0,0,0,0,0,0,1},
        {1,0,1,0,1,1,0,1,0,1,1,1,1,0,1},
        {1,0,0,0,1,0,0,0,0,0,0,1,0,0,1},
        {1,1,1,0,1,0,1,1,1,1,0,1,0,1,1},
        {1,0,0,0,0,0,0,0,0,1,0,0,0,0,1},
        {1,0,1,1,1,1,1,1,0,1,1,1,1,0,1},
        {1,0,0,0,0,0,0,1,0,0,0,0,1,0,1},
        {1,1,1,1,1,1,0,1,1,1,1,0,1,0,1},
        {1,0,0,0,0,1,0,0,0,0,1,0,0,0,1},
        {1,0,1,1,0,1,1,1,1,0,1,1,1,0,1},
        {1,0,0,1,0,0,0,0,1,0,0,0,0,3,1},
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
    };


    public int Width => grid.GetLength(1);
    public int Height => grid.GetLength(0);

    public bool IsWall(int x, int y) => grid[y, x] == 1;

    public Vector2Int GetStart()
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                if (grid[y, x] == 2) return new Vector2Int(x, y);

        return new Vector2Int(1, 1);
    }

    public Vector2Int GetGoal()
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                if (grid[y, x] == 3) return new Vector2Int(x, y);

        return new Vector2Int(3, 3);
    }

    public bool IsWalkable(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return false;

        return grid[y, x] != 1;
    }

    public int GetCell(int x, int y) => grid[y, x];
}
