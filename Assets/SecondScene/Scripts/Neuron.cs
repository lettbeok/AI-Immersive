using System.Collections.Generic;
using UnityEngine;
using static Unity.Burst.Intrinsics.Arm;

public class Neuron : MonoBehaviour
{
    private Renderer rend;

    private List<Connection> connectionList = new();
    public bool state = false;
    public float threshold = 0.5f;

    private void Awake()
    {
        rend = GetComponent<Renderer>();

        if (rend == null)
        {
            Debug.LogError("объект не найден");
        }
    }

    public void SetActive(bool isActive)
    {
        if (rend == null) rend = GetComponent<Renderer>();
        if (rend == null) return;

        Color color = isActive ? Color.cyan : Color.gray;
        rend.material.color = color;
    }

    public void AddConnection(Connection connection)
    {
        connectionList.Add(connection);
    }

    private bool CalcRELU()
    {
        float z = 0;

        foreach (var connection in connectionList)
        {
            float x = connection.getFromNeuronState() ? 1 : 0;
            z += x * connection.weight;
        }

        return z > 0 ? true : false;
    }

    public bool isActive()
    {
        state = CalcRELU();
        
        return state;
    }
}
