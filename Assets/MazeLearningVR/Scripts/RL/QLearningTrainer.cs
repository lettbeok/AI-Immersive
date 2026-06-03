using UnityEngine;

public class QLearningTrainer : MonoBehaviour
{
    [Header("Learning")]
    [Range(0.01f, 1f)] public float learningRate = 0.2f;   // alpha
    [Range(0f, 0.99f)] public float discountFactor = 0.9f; // gamma
    [Range(0f, 1f)] public float explorationRate = 0.3f;   // epsilon

    [Header("Rewards")]
    public float stepReward = -0.02f;
    public float wallPenalty = -0.2f;
    public float goalReward = 1.0f;

    private float[,] Q;
    private int width, height;

    private static readonly Vector2Int[] Actions =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    public void Initialize(int w, int h)
    {
        width = w;
        height = h;
        Q = new float[width * height, 4];
    }

    public int GetStateId(Vector2Int cell) => cell.y * width + cell.x;

    public (int actionIndex, bool wasExplore) ChooseActionEpsilonGreedy(int stateId)
    {
        // exploration
        if (Random.value < explorationRate)
            return (Random.Range(0, 4), true);

        // exploitation
        return (ArgMaxAction(stateId), false);
    }

    private int ArgMaxAction(int stateId)
    {
        int bestA = 0;
        float bestQ = Q[stateId, 0];

        for (int a = 1; a < 4; a++)
        {
            float v = Q[stateId, a];
            if (v > bestQ)
            {
                bestQ = v;
                bestA = a;
            }
        }
        return bestA;
    }

    public StepResult Step(MazeGrid maze, Vector2Int currentCell, Vector2Int goalCell)
    {
        int s = GetStateId(currentCell);
        var pick = ChooseActionEpsilonGreedy(s);
        int a = pick.actionIndex;
        bool wasExplore = pick.wasExplore;

        Vector2Int dir = Actions[a];
        Vector2Int next = currentCell + dir;

        float reward;
        bool hitWall = !maze.IsWalkable(next.x, next.y);
        bool done;

        if (hitWall)
        {
            next = currentCell;
            reward = wallPenalty;
            done = false;
        }
        else if (next == goalCell)
        {
            reward = goalReward;
            done = true;
        }
        else
        {
            reward = stepReward;
            done = false;
        }

        int s2 = GetStateId(next);

        float maxNext = Q[s2, ArgMaxAction(s2)];
        float tdTarget = reward + discountFactor * maxNext;
        float tdError = tdTarget - Q[s, a];
        Q[s, a] += learningRate * tdError;

        return new StepResult
        {
            wasExplore = wasExplore,
            state = currentCell,
            actionIndex = a,
            nextState = next,
            reward = reward,
            done = done,
            hitWall = hitWall
        };
    }

    public float GetQ(Vector2Int cell, int actionIndex)
    {
        int s = GetStateId(cell);
        return Q[s, actionIndex];
    }

    public float GetMaxQ(Vector2Int cell)
    {
        int s = GetStateId(cell);
        float best = Q[s, 0];
        for (int a = 1; a < 4; a++)
            if (Q[s, a] > best) best = Q[s, a];
        return best;
    }

    public struct StepResult
    {
        public bool wasExplore;
        public Vector2Int state;
        public int actionIndex;
        public Vector2Int nextState;
        public float reward;
        public bool done;
        public bool hitWall;
    }

    public void ResetQ()
    {
        if (Q == null) return;

        for (int s = 0; s < Q.GetLength(0); s++)
            for (int a = 0; a < Q.GetLength(1); a++)
                Q[s, a] = 0f;
    }

}
