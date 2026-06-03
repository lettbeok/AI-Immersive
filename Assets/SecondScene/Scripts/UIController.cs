using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Slider hidden1Slider;
    public Slider hidden2Slider;
    public TextMeshProUGUI hidden1Text;
    public TextMeshProUGUI hidden2Text;
    public Button startButton;

    public NetworkGenerator networkGenerator;
    public NetworkSimulator simulator;

    [Header("Connection Weight Editing")]
    public TMP_Dropdown connectionDropdown;
    public Slider weightSlider;
    public TextMeshProUGUI weightText;
    public Button applyButton;

    [Header("Input Values Slider")]
    public Slider input1Slider;
    public Slider input2Slider;
    public Slider input3Slider;
    public TextMeshProUGUI input1value;
    public TextMeshProUGUI input2value;
    public TextMeshProUGUI input3value;

    private List<Connection> allConnections;
    private Connection selectedConnection;

    void Start()
    {
        startButton.onClick.AddListener(OnStartClicked);
        hidden1Slider.onValueChanged.AddListener(OnHidden1Changed);
        hidden2Slider.onValueChanged.AddListener(OnHidden2Changed);

        applyButton.onClick.AddListener(OnApplyWeight);
        weightSlider.onValueChanged.AddListener(OnWeightSliderChanged);
        connectionDropdown.onValueChanged.AddListener(OnConnectionSelected);

        input1Slider.onValueChanged.AddListener(OnInput1SliderChanged);
        input2Slider.onValueChanged.AddListener(OnInput2SliderChanged);
        input3Slider.onValueChanged.AddListener(OnInput3SliderChanged);

        UpdateSliderLabels();
    }

    void OnInput1SliderChanged(float value)
    {
        input1value.text = value.ToString("F2");
    }

    void OnInput2SliderChanged(float value)
    {
        input2value.text = value.ToString("F2");
    }

    void OnInput3SliderChanged(float value)
    {
        input3value.text = value.ToString("F2");
    }

    void OnHidden1Changed(float value) => UpdateSliderLabels();
    void OnHidden2Changed(float value) => UpdateSliderLabels();

    void UpdateSliderLabels()
    {
        hidden1Text.text = hidden1Slider.value.ToString();
        hidden2Text.text = hidden2Slider.value.ToString();
    }

    void OnStartClicked()
    {
        networkGenerator.hidden1Neurons = (int)hidden1Slider.value;
        networkGenerator.hidden2Neurons = (int)hidden2Slider.value;

        networkGenerator.GenerateNetwork();
        simulator.StartSignalFlow();

        PopulateConnectionDropdown();
    }

    void PopulateConnectionDropdown()
    {
        allConnections = networkGenerator.GetConnections();

        connectionDropdown.ClearOptions();
        List<string> options = new List<string>();

        for (int i = 0; i < allConnections.Count; i++)
        {
            string fromName = allConnections[i].from.name;
            string toName = allConnections[i].to.name;
            options.Add($"{fromName} -> {toName}");
        }

        connectionDropdown.AddOptions(options);

        if (allConnections.Count > 0)
        {
            connectionDropdown.value = 0;
            OnConnectionSelected(0);
        }
    }

    void OnConnectionSelected(int index)
    {
        if (index < 0 || index >= allConnections.Count) return;

        selectedConnection = allConnections[index];
        weightSlider.value = selectedConnection.weight;
        weightText.text = selectedConnection.weight.ToString("F2");
    }

    void OnWeightSliderChanged(float value)
    {
        weightText.text = value.ToString("F2");
    }

    void OnApplyWeight()
    {
        if (selectedConnection != null)
        {
            float newWeight = weightSlider.value;
            selectedConnection.weight = newWeight;

            float absWeight = Mathf.Abs(newWeight);
            Color color = newWeight >= 0 ? Color.Lerp(Color.white, Color.blue, absWeight)
                                         : Color.Lerp(Color.white, Color.red, absWeight);

            float thickness = Mathf.Lerp(0.03f, 0.1f, absWeight);

            LineRenderer lr = selectedConnection.lineRenderer;
            lr.startColor = color;
            lr.endColor = color;
            lr.startWidth = thickness;
            lr.endWidth = thickness;
        }
    }

    public List<float> GetFloatList()
    {
        List<float> list = new List<float>();
        list.Add(input1Slider.value);
        list.Add(input2Slider.value);
        list.Add(input3Slider.value);

        return list;
    }
}
