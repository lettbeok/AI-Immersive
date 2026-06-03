using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class NetworkSimulator : MonoBehaviour
{
    public NetworkGenerator generator;

    public Slider waitTimeSlider;
    public TMP_Text waitTimeValueText;

    public UIController UiController;

    public void StartSignalFlow()
    {
        StartCoroutine(SimulateSignalFlow());
    }

    private void Update()
    {
        waitTimeValueText.text = waitTimeSlider.value.ToString("F2");
    }

    private IEnumerator SimulateSignalFlow()
    {
        ResetAllNeurons();

        List<List<GameObject>> layers = generator.GetNetworkLayers();
        List<GameObject> layer = layers[0];

        List<float> list = UiController.GetComponent<UIController>().GetFloatList();

        for (int i = 0; i < layer.Count; i++)
        {
            layer[i].GetComponent<Neuron>().state = list[i] > 0;
            layer[i].GetComponent<Neuron>().SetActive(layer[i].GetComponent<Neuron>().state);
        }

        foreach (var conn in generator.GetConnections())
        {
            conn.SetColor(Color.yellow);

            var neuronScript = conn.to.GetComponent<Neuron>();
            if (neuronScript != null)
                neuronScript.SetActive(true);

            yield return new WaitForSeconds(waitTimeSlider.value);

            float absWeight = Mathf.Abs(conn.weight);
            Color originalColor = conn.weight >= 0 ? Color.Lerp(Color.white, Color.blue, absWeight)
                                                   : Color.Lerp(Color.white, Color.red, absWeight);
            conn.SetColor(originalColor);


            if (!neuronScript.isActive())
                neuronScript.SetActive(false);
        }
    }

    private void ResetAllNeurons()
    {
        foreach (var neuron in FindObjectsOfType<Neuron>())
        {
            neuron.SetActive(false);
        }
    }
}
