using UnityEngine;

public class GameManagerRL : MonoBehaviour
{
    public MazeGrid mazeGrid;
    public MazeBuilder mazeBuilder;
    public AgentController agent;
    public QLearningTrainer trainer;
    public RLPanelController panel;
    public RLVisualizer visualizer;

    [Header("Episode control")]
    public int maxStepsPerEpisode = 200;

    private Vector2Int startCell;
    private Vector2Int goalCell;
    private int stepCount;
    private int episodeCount;

    [Header("Auto training")]
    public float stepDelay = 0.1f;
    private bool isRunning = false;
    private Coroutine runCoroutine;
    private bool episodeJustReset = false;

    [Header("Stats")]
    public int successes = 0;
    public int totalEpisodes = 0;

    public int lastEpisodeSteps = 0;
    public int bestEpisodeSteps = int.MaxValue;

    [Header("Exploration stats")]
    public int explorationSteps = 0;
    public int exploitationSteps = 0;



    private void Start()
    {
        mazeBuilder.Build();

        agent.maze = mazeGrid;
        agent.builder = mazeBuilder;

        startCell = mazeGrid.GetStart();
        goalCell = mazeGrid.GetGoal();

        trainer.Initialize(mazeGrid.Width, mazeGrid.Height);

        if (visualizer != null)
        {
            visualizer.agent = agent;
            visualizer.builder = mazeBuilder;
            visualizer.trainer = trainer;
            visualizer.maze = mazeGrid;
        }


        ResetEpisode();

        panel.gm = this;
        panel.trainer = trainer;
    }

    public void ResetEpisode()
    {
        episodeJustReset = true;

        stepCount = 0;
        totalEpisodes++;
        agent.SetCell(startCell);
    }

    public void DoStep()
    {
        if (stepCount >= maxStepsPerEpisode)
        {
            lastEpisodeSteps = stepCount;
            ResetEpisode();
            return;
        }


        var result = trainer.Step(mazeGrid, agent.Cell, goalCell);

        if (result.wasExplore)
            explorationSteps++;
        else
            exploitationSteps++;


        if (visualizer != null)
            visualizer.OnStep(result);

        if (!result.hitWall && result.nextState != agent.Cell)
            agent.TryMove(result.nextState - agent.Cell); // dir = next - current

        stepCount++;

        if (result.done)
        {
            successes++;
            lastEpisodeSteps = stepCount;
            if (lastEpisodeSteps < bestEpisodeSteps)
                bestEpisodeSteps = lastEpisodeSteps;

            ResetEpisode();
        }

        if (panel != null)
            panel.RefreshStats();

    }

    public void ToggleRun()
    {
        if (isRunning) PauseRun();
        else StartRun();
    }

    public void StartRun()
    {
        if (isRunning) return;
        isRunning = true;
        runCoroutine = StartCoroutine(RunLoop());
    }

    public void PauseRun()
    {
        isRunning = false;
        if (runCoroutine != null)
        {
            StopCoroutine(runCoroutine);
            runCoroutine = null;
        }
    }

    private System.Collections.IEnumerator RunLoop()
    {
        while (isRunning)
        {
            DoStep();

            if (stepDelay > 0f)
                yield return new WaitForSeconds(stepDelay);
            else
                yield return null;
        }
    }

    public void TrainSteps(int count)
    {
        for (int i = 0; i < count; i++)
            DoStep();
    }

    public void TrainOneEpisode()
    {
        episodeJustReset = false;
        int guard = maxStepsPerEpisode + 5;

        for (int i = 0; i < guard; i++)
        {
            DoStep();

            if (episodeJustReset)
            {
                episodeJustReset = false;
                break;
            }
        }
    }


    public string GetStatsText()
    {
        float rate = (totalEpisodes > 0) ? (100f * successes / totalEpisodes) : 0f;
        string best = (bestEpisodeSteps == int.MaxValue) ? "-" : bestEpisodeSteps.ToString();
        int total = explorationSteps + exploitationSteps;
        float explorePercent = total > 0 ? 100f * explorationSteps / total : 0f;
        float exploitPercent = total > 0 ? 100f * exploitationSteps / total : 0f;

        return
            $"Episode: {totalEpisodes}\n" +
            $"Steps (current): {stepCount}/{maxStepsPerEpisode}\n" +
            $"Successes: {successes}\n" +
            $"Success rate: {rate:F1}%\n" +
            $"Last episode steps: {lastEpisodeSteps}\n" +
            $"Best episode steps: {best}\n" +
            $"Exploration steps: {explorationSteps}\n" +
            $"Exploitation steps: {exploitationSteps}\n" +
            $"Exploration: {explorationSteps} ({explorePercent:F0}%)\n" +
            $"Exploitation: {exploitationSteps} ({exploitPercent:F0}%)";
    }

    public void ResetTraining()
    {
        trainer.ResetQ();
        
        successes = 0;
        totalEpisodes = 0;
        lastEpisodeSteps = 0;
        bestEpisodeSteps = int.MaxValue;
        explorationSteps = 0;
        exploitationSteps = 0;
        
        ResetEpisode();

        if (panel != null)
            panel.RefreshStats();
    }

}
