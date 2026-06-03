using UnityEngine;

public class RLVisualizer : MonoBehaviour
{
    [Header("Refs")]
    public AgentController agent;
    public MazeBuilder builder;
    public QLearningTrainer trainer;
    public MazeGrid maze;

    [Header("Line (best action)")]
    public LineRenderer bestActionLine;
    public float lineStartHeight = 0.15f;
    public float lineEndHeight = 0.15f;
    public float lineLength = 0.45f; // длина стрелки

    [Header("Agent colors")]
    public Color exploreColor = new Color(1f, 0.85f, 0.2f); // желтый
    public Color exploitColor = new Color(0.2f, 1f, 0.4f);  // зеленый

    private Renderer agentRenderer;

    private void Awake()
    {
        agentRenderer = agent.GetComponentInChildren<Renderer>();
    }

    public void OnStep(QLearningTrainer.StepResult r)
    {
        if (agentRenderer != null)
            agentRenderer.material.color = r.wasExplore ? exploreColor : exploitColor;

        DrawBestActionFromCell(r.nextState);
    }

    public void DrawBestActionFromCell(Vector2Int cell)
    {
        if (bestActionLine == null || trainer == null || builder == null) return;

        int bestA = GetBestActionIndex(cell);

        Vector2Int dir = ActionIndexToDir(bestA);
        Vector3 start = builder.GridToWorld(cell.x, cell.y) + new Vector3(0, lineStartHeight, 0);
        Vector3 end = start + new Vector3(dir.x, 0, -dir.y).normalized * lineLength;

        bestActionLine.positionCount = 2;
        bestActionLine.SetPosition(0, start);
        bestActionLine.SetPosition(1, end);
        bestActionLine.enabled = true;
    }

    private int GetBestActionIndex(Vector2Int cell)
    {
        float best = trainer.GetQ(cell, 0);
        int bestA = 0;

        for (int a = 1; a < 4; a++)
        {
            float v = trainer.GetQ(cell, a);
            if (v > best)
            {
                best = v;
                bestA = a;
            }
        }
        return bestA;
    }

    private Vector2Int ActionIndexToDir(int a)
    {
        return a switch
        {
            0 => Vector2Int.up,
            1 => Vector2Int.down,
            2 => Vector2Int.left,
            3 => Vector2Int.right,
            _ => Vector2Int.zero
        };
    }
}
