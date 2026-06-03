using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RLPanelController : MonoBehaviour
{
    [Header("Refs")]
    public GameManagerRL gm;
    public QLearningTrainer trainer;

    [Header("Buttons")]
    public Button stepButton;
    public Button resetEpisodeButton;

    [Header("Sliders")]
    public Slider alphaSlider;   // learning rate
    public Slider gammaSlider;   // discount factor
    public Slider epsilonSlider; // exploration rate

    [Header("Auto training UI")]
    public Button runPauseButton;
    public TMPro.TMP_Text runPauseText;
    public Button train10Button;
    public Button trainEpisodeButton;
    public Slider speedSlider;

    public TMPro.TMP_Text statsText;
    public Button resetQButton;

    [Header("Update UI")]
    public TMPro.TMP_Text explorationSliderValue;
    public TMPro.TMP_Text alphaSliderValue;
    public TMPro.TMP_Text gammaSliderValue;
    public TMPro.TMP_Text epsilonSliderValue;
    public TMPro.TMP_Text speedSliderValue;

    [Header("Reward sliders")]
    public Slider stepRewardSlider;
    public Slider wallPenaltySlider;
    public Slider goalRewardSlider;

    public TMP_Text stepRewardValueText;
    public TMP_Text wallPenaltyValueText;
    public TMP_Text goalRewardValueText;


    private void Start()
    {
        stepButton.onClick.AddListener(() => gm.DoStep());
        if (resetEpisodeButton != null)
            resetEpisodeButton.onClick.AddListener(() => gm.ResetEpisode());

        if (alphaSlider != null)
            alphaSlider.onValueChanged.AddListener(v =>
            {
                trainer.learningRate = v;
                alphaSliderValue.text = v.ToString("F2");
            });

        if (gammaSlider != null)
            gammaSlider.onValueChanged.AddListener(v =>
            {
                trainer.discountFactor = v;
                gammaSliderValue.text = v.ToString("F2");

            });

        if (epsilonSlider != null)
            epsilonSlider.onValueChanged.AddListener(v =>
            {
                trainer.explorationRate = v;
                epsilonSliderValue.text = v.ToString("F2");
            });


        if (runPauseButton != null)
        {
            runPauseButton.onClick.AddListener(() =>
            {
                gm.ToggleRun();
                if (runPauseText != null)
                    runPauseText.text = (runPauseText.text == "Run") ? "Pause" : "Run";
            });
        }

        if (train10Button != null)
            train10Button.onClick.AddListener(() => gm.TrainSteps(10));

        if (trainEpisodeButton != null)
            trainEpisodeButton.onClick.AddListener(() => gm.TrainOneEpisode());

        if (speedSlider != null)
            speedSlider.onValueChanged.AddListener(v =>
            {
                gm.stepDelay = v;
                speedSliderValue.text = v.ToString("F2");
            });

        if (statsText != null)
            statsText.text = gm.GetStatsText();

        if (resetQButton != null)
            resetQButton.onClick.AddListener(() => gm.ResetTraining());


        if (stepRewardSlider != null)
        {
            stepRewardSlider.onValueChanged.AddListener(v =>
            {
                trainer.stepReward = v;
                if (stepRewardValueText != null) stepRewardValueText.text = v.ToString("F2");
            });

            trainer.stepReward = stepRewardSlider.value;
            if (stepRewardValueText != null) stepRewardValueText.text = stepRewardSlider.value.ToString("F2");
        }

        if (wallPenaltySlider != null)
        {
            wallPenaltySlider.onValueChanged.AddListener(v =>
            {
                trainer.wallPenalty = v;
                if (wallPenaltyValueText != null) wallPenaltyValueText.text = v.ToString("F2");
            });

            trainer.wallPenalty = wallPenaltySlider.value;
            if (wallPenaltyValueText != null) wallPenaltyValueText.text = wallPenaltySlider.value.ToString("F2");
        }

        if (goalRewardSlider != null)
        {
            goalRewardSlider.onValueChanged.AddListener(v =>
            {
                trainer.goalReward = v;
                if (goalRewardValueText != null) goalRewardValueText.text = v.ToString("F2");
            });

            trainer.goalReward = goalRewardSlider.value;
            if (goalRewardValueText != null) goalRewardValueText.text = goalRewardSlider.value.ToString("F2");
        }

    }

    public void RefreshStats()
    {
        if (statsText != null)
            statsText.text = gm.GetStatsText();
    }

}
