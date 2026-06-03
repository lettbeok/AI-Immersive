using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PerceptronManager : MonoBehaviour
{
    public Toggle NeuronAutoRunToggle;
    public GameObject inputNeuron1;
    public GameObject inputNeuron2;
    public GameObject connection1;
    public GameObject connection2;
    public GameObject outputConnection;
    public GameObject innerNeuron1;
    public GameObject innerNeuron2;
    public GameObject innerOutputNeuron;
    public GameObject outputNeuron;

    public Material positiveMaterial;
    public Material negativeMaterial;
    public Material inactiveMaterial;
    public Material defNeuronMaterial;


    public UIManager uiObject;

    void Update()
    {
        if (NeuronAutoRunToggle.isOn)
        {
            Run();
        }
    }

    public void Run()
    {
        float toggle1 = uiObject.inputToggle1.isOn == true ? 1 : 0;
        float toggle2 = uiObject.inputToggle2.isOn == true ? 1 : 0;
        float thresholder = uiObject.thresholdSlider.value;
        float weight1 = uiObject.weightSlider1.value;
        float weight2 = uiObject.weightSlider2.value;
        float z = toggle1 * weight1 + toggle2 * weight2;
        float x = 1 / (1 + Mathf.Exp(-z));

        if (!(uiObject.inputToggle1.isOn || uiObject.inputToggle2.isOn)) {
            innerOutputNeuron.GetComponent<Renderer>().material = inactiveMaterial;
            uiObject.calcActivationFunctionValue.text = "";
        }
        else if (!uiObject.hasThresholder.isOn && !uiObject.ResAutoRunToggle.isOn)
        {
            if (x == 0)
            {
                innerOutputNeuron.GetComponent<Renderer>().material = negativeMaterial;
            }
            else
            {
                innerOutputNeuron.GetComponent<Renderer>().material = positiveMaterial;
            }
        }
        else if (uiObject.ResAutoRunToggle.isOn)
        {
            if (uiObject.isActivatedLabel.color == Color.red)
            {
                innerOutputNeuron.GetComponent<Renderer>().material = negativeMaterial;
            }
            else if (uiObject.isActivatedLabel.color == Color.green)
            {
                innerOutputNeuron.GetComponent<Renderer>().material = positiveMaterial;
            }
        }
        else
        {
            if (x >= thresholder)
            {
                innerOutputNeuron.GetComponent<Renderer>().material = positiveMaterial;
            }
            else
            {
                innerOutputNeuron.GetComponent<Renderer>().material = negativeMaterial;
            }
        }
    }
}
