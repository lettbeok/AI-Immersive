using System.Collections.Generic;
using UnityEngine;

public class Connection : MonoBehaviour
{
    public GameObject from;
    public GameObject to;
    public float weight;
    public LineRenderer lineRenderer;


    public GameObject fromNeuron; // my line

    public void Initialize(GameObject from, GameObject to, float weight, LineRenderer lr)
    {
        this.from = from;
        this.to = to;
        this.weight = weight;
        this.lineRenderer = lr;
    }

    public void SetColor(Color color)
    {
        if (lineRenderer != null)
        {
            lineRenderer.startColor = color;
            lineRenderer.endColor = color;
        }
    }

    public void SetFromNeuron(GameObject neuron)
    {
        fromNeuron = neuron;
    }

    public bool getFromNeuronState()
    {
        return fromNeuron.GetComponent<Neuron>().state;
    }
}
