using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NetworkGenerator : MonoBehaviour
{
    public GameObject neuronPrefab;
    public Material lineMaterial;


    public int inputNeurons = 3;
    public int hidden1Neurons = 2;
    public int hidden2Neurons = 2;
    public int outputNeurons = 2;

    private float layerSpacing = 1f;
    private float neuronSpacing = 0.6f;

    private List<List<GameObject>> networkLayers = new();
    private List<Connection> connections = new();

    void Start()
    {
        networkLayers.Add(GenerateLayer(0, inputNeurons));
        networkLayers.Add(GenerateLayer(1, hidden1Neurons));
        networkLayers.Add(GenerateLayer(2, hidden2Neurons));
        networkLayers.Add(GenerateLayer(3, outputNeurons));

        for (int i = 0; i < networkLayers.Count - 1; i++)
        {
            CreateConnections(networkLayers[i], networkLayers[i + 1]);
        }
    }


    public void GenerateNetwork()
    {
        foreach (var layer in networkLayers)
        {
            foreach (var neuron in layer)
            {
                Destroy(neuron);
            }
        }
        foreach (var conn in connections)
        {
            Destroy(conn.lineRenderer.gameObject);
        }

        networkLayers.Clear();
        connections.Clear();

        networkLayers.Add(GenerateLayer(0, inputNeurons));
        networkLayers.Add(GenerateLayer(1, hidden1Neurons));
        networkLayers.Add(GenerateLayer(2, hidden2Neurons));
        networkLayers.Add(GenerateLayer(3, outputNeurons));

        for (int i = 0; i < networkLayers.Count - 1; i++)
        {
            CreateConnections(networkLayers[i], networkLayers[i + 1]);
        }
    }

    List<GameObject> GenerateLayer(int layerIndex, int neuronCount)
    {
        List<GameObject> layer = new();
        float x = layerIndex * layerSpacing;
        float startY = (-(neuronCount - 1) * neuronSpacing / 2f) + 1;

        for (int i = 0; i < neuronCount; i++)
        {
            Vector3 pos = new Vector3(x, startY + i * neuronSpacing, 0f);
            GameObject neuron = Instantiate(neuronPrefab, pos, Quaternion.identity, this.transform);
            neuron.GetComponent<Renderer>().material.color = Color.gray;

            string prefix = layerIndex switch
            {
                0 => "Input",
                1 => "Hidden1",
                2 => "Hidden2",
                3 => "Output",
                _ => $"L{layerIndex}"
            };
            neuron.name = $"{prefix}_{i}";

            layer.Add(neuron);
        }
        return layer;
    }

    void CreateConnections(List<GameObject> fromLayer, List<GameObject> toLayer)
    {
        foreach (GameObject fromNeuron in fromLayer)
        {
            foreach (GameObject toNeuron in toLayer)
            {
                GameObject lineObj = new GameObject("Connection");
                lineObj.transform.parent = this.transform;

                LineRenderer lr = lineObj.AddComponent<LineRenderer>();
                lr.material = lineMaterial;
                lr.startWidth = 0.05f;
                lr.endWidth = 0.05f;
                lr.positionCount = 2;
                lr.useWorldSpace = true;
                lr.SetPosition(0, fromNeuron.transform.position);
                lr.SetPosition(1, toNeuron.transform.position);

                float weight = Random.Range(-1f, 1f);

                Color color = weight >= 0 ? Color.Lerp(Color.white, Color.blue, weight)
                                          : Color.Lerp(Color.white, Color.red, -weight);
                float thickness = Mathf.Lerp(0.03f, 0.1f, Mathf.Abs(weight));

                lr.startColor = color;
                lr.endColor = color;
                lr.startWidth = thickness;
                lr.endWidth = thickness;

                Connection conn = lineObj.AddComponent<Connection>();
                conn.Initialize(fromNeuron, toNeuron, weight, lr);
                connections.Add(conn);

                toNeuron.GetComponent<Neuron>().AddConnection(conn);
                conn.SetFromNeuron(fromNeuron);
            }
        }
    }

    public List<List<GameObject>> GetNetworkLayers()
    {
        return networkLayers;
    }

    public List<Connection> GetConnections()
    {
        return connections;
    }
}