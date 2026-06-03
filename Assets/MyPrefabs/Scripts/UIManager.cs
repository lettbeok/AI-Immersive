using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class UIManager : MonoBehaviour
{
    public Toggle inputToggle1;
    public Toggle inputToggle2;
    public Toggle ResAutoRunToggle;
    public Slider weightSlider1;
    public Slider weightSlider2;
    public Slider thresholdSlider;
    public Toggle hasThresholder;

    public TMP_Text weightValueText1;
    public TMP_Text weightValueText2;
    public TMP_Text thresholdValueText;

    public Toggle sigmoidToggle;
    public Toggle reluToggle;

    public TextMeshProUGUI isActivatedLabel;
    public TextMeshProUGUI calculationLabel;
    public TextMeshProUGUI calcActivationFunctionValue;

    public PerceptronManager perceptron;

    void Update()
    {
        UpdateThresholdText(thresholdSlider.value);
        UpdateWeightSlider1(weightSlider1.value);
        UpdateWeightSlider2(weightSlider2.value);


        if (ResAutoRunToggle.isOn)
        {
            Run();
        }
    }

    private void UpdateThresholdText(float value)
    {
        if (reluToggle.isOn || !hasThresholder.isOn)
        {
            thresholdSlider.enabled = false;
            thresholdSlider.transform.localScale = new Vector3(0, 0, 0);
        } 
        else if (sigmoidToggle.isOn && hasThresholder.isOn)
        {
            thresholdSlider.enabled = true;
            thresholdSlider.transform.localScale = new Vector3(1, 1, 1);
        }
        
        thresholdValueText.text = value.ToString("F3");

        if (value < 0)
            thresholdValueText.color = Color.red;
        else
            thresholdValueText.color = Color.green;
    }

    private void UpdateWeightSlider1(float value)
    {
        if (inputToggle1.isOn == false)
        {
            perceptron.connection1.GetComponent<Renderer>().material = perceptron.inactiveMaterial;
            perceptron.innerNeuron1.GetComponent<Renderer>().material = perceptron.inactiveMaterial;
            weightSlider1.enabled = false;
        }
        else
        {
            weightSlider1.enabled = true;
            weightValueText1.text = value.ToString("F3");
            float v = (2 + value) / 4;
            perceptron.connection1.transform.localScale = new Vector3(v, perceptron.connection1.transform.localScale.y, v);
            perceptron.innerNeuron1.GetComponent<Renderer>().material = perceptron.defNeuronMaterial; // check

            if (value < 0)
            {
                weightValueText1.color = Color.red;
                perceptron.connection1.GetComponent<Renderer>().material = perceptron.negativeMaterial;
            }
            else
            {
                weightValueText1.color = Color.green;
                perceptron.connection1.GetComponent<Renderer>().material = perceptron.positiveMaterial;
            }
        }
    }

    private void UpdateWeightSlider2(float value)
    {
        if (inputToggle2.isOn == false)
        {
            perceptron.connection2.GetComponent<Renderer>().material = perceptron.inactiveMaterial;
            perceptron.innerNeuron2.GetComponent<Renderer>().material = perceptron.inactiveMaterial;
            weightSlider2.enabled = false;
        }
        else
        {
            weightSlider2.enabled = true;
            weightValueText2.text = value.ToString("F3");
            float v = (2 + value) / 4;

            perceptron.connection2.transform.localScale = new Vector3(v, perceptron.connection2.transform.localScale.y, v);
            perceptron.innerNeuron2.GetComponent<Renderer>().material = perceptron.defNeuronMaterial; // check

            if (value < 0)
            {
                weightValueText2.color = Color.red;
                perceptron.connection2.GetComponent<Renderer>().material = perceptron.negativeMaterial;
            }
            else
            {
                weightValueText2.color = Color.green;
                perceptron.connection2.GetComponent<Renderer>().material = perceptron.positiveMaterial;
            }
        }
    }

    public void Run()
    {
        UpdateThresholdText(thresholdSlider.value);
        UpdateWeightSlider1(weightSlider1.value);
        UpdateWeightSlider2(weightSlider2.value);

        float x1 = inputToggle1.isOn ? 1f : 0f;
        float x2 = inputToggle2.isOn ? 1f : 0f;

        float w1 = weightSlider1.value;
        float w2 = weightSlider2.value;

        float z = x1 * w1 + x2 * w2;

        calculationLabel.text = $"z: {x1} * {w1:0.000} + {x2} * {w2:0.000} = {z:F3}";

        if (!(inputToggle1.isOn || inputToggle2.isOn))
        {
            isActivatedLabel.text = "Not Activated!";
            calculationLabel.text = "--- There is no any input ---";
            isActivatedLabel.color = Color.red;
            calculationLabel.color = Color.red;
        }
        else {
            if (sigmoidToggle.isOn)
            {
                float res = sigmoidCalc(z);
                calcActivationFunctionValue.text = $"Sigmoid activation output -> {res:F3}";
            }
            else if (reluToggle.isOn)
            {
                float res = reluCalc(z);
                calcActivationFunctionValue.text = $"ReLU output for z={z:F3} takes the maximum between 0 and {z:F3} -> {res:F3}";
            }
        }
    }

    float sigmoidCalc(float z)
    {
        float res = 1 / (1 + Mathf.Exp(-z));

        if (hasThresholder.isOn)
        {
            if (res >= thresholdSlider.value)
            {
                isActivatedLabel.text = "Activated!";
                isActivatedLabel.color = Color.green;
                calculationLabel.color = Color.green;
                calcActivationFunctionValue.color = Color.green;
            }
            else
            {
                isActivatedLabel.text = "Not Activated!";
                isActivatedLabel.color = Color.red;
                calculationLabel.color = Color.red;
                calcActivationFunctionValue.color = Color.red;
            }
        } 
        else
        {
            if (res == 0)
            {
                isActivatedLabel.text = "Not Activated!";
                isActivatedLabel.color = Color.red;
                calculationLabel.color = Color.red;
                calcActivationFunctionValue.color = Color.red;
            } 
            else
            {
                isActivatedLabel.text = "Activated!";
                isActivatedLabel.color = Color.green;
                calculationLabel.color = Color.green;
                calcActivationFunctionValue.color = Color.green;
            }
        }

            return res;
    }

    float reluCalc(float z)
    {
        float res = z > 0 ? z : 0;

        if (res == 0) {
            isActivatedLabel.text = "Not Activated!";
            isActivatedLabel.color = Color.red;
            calculationLabel.color = Color.red;
            calcActivationFunctionValue.color = Color.red;
        } 
        else
        {
            isActivatedLabel.text = "Activated!";
            isActivatedLabel.color = Color.green;
            calculationLabel.color = Color.green;
            calcActivationFunctionValue.color = Color.green;
        }

        return res;
    }
}