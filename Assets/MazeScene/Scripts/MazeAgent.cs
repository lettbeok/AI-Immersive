using UnityEngine;
using UnityEngine.AI;

public class MazeAgent : MonoBehaviour
{
    [Header("Настройки агента")]
    public float moveSpeed = 3f;
    public float decisionInterval = 1f;
    [Range(0f, 1f)]
    public float mistakeChance = 0.1f;

    private NavMeshAgent navAgent;
    private GameObject exit;
    private float decisionTimer;
    private bool hasReachedExit = false;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;

        navAgent = GetComponent<NavMeshAgent>();
        if (navAgent == null)
        {
            Debug.LogError("NavMeshAgent не найден!");
            return;
        }

        navAgent.speed = moveSpeed;
        navAgent.stoppingDistance = 0.5f;

        FindExit();
        decisionTimer = decisionInterval;

        Debug.Log("Агент инициализирован");
    }

    void Update()
    {
        if (hasReachedExit || exit == null || navAgent == null) return;

        decisionTimer -= Time.deltaTime;
        if (decisionTimer <= 0)
        {
            MakeDecision();
            decisionTimer = decisionInterval;
        }

        if (navAgent.remainingDistance < 0.5f && !navAgent.pathPending)
        {
            MakeDecision();
        }
    }

    public void FindExit()
    {
        exit = GameObject.Find("Exit");
        if (exit != null)
        {
            Debug.Log($"Выход найден: {exit.transform.position}");
        }
        else
        {
            Debug.LogWarning("Выход не найден!");
        }
    }

    public void MoveToExit()
    {
        if (exit != null && navAgent != null && !hasReachedExit)
        {
            navAgent.SetDestination(exit.transform.position);
            Debug.Log("Агент начал движение к выходу");
        }
    }

    void MakeDecision()
    {
        if (exit == null || navAgent == null || hasReachedExit) return;

        if (Random.value < mistakeChance)
        {
            Vector3 randomDirection = Random.insideUnitSphere * 15f;
            randomDirection.y = 0;
            Vector3 randomPoint = startPosition + randomDirection;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPoint, out hit, 10f, NavMesh.AllAreas))
            {
                navAgent.SetDestination(hit.position);
                Debug.Log("Агент ошибся! Идет в случайную точку");
            }
        }
        else
        {
            navAgent.SetDestination(exit.transform.position);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Exit" && !hasReachedExit)
        {
            hasReachedExit = true;
            navAgent.isStopped = true;

            GetComponent<Renderer>().material.color = Color.yellow;

            Debug.Log("ПОБЕДА! Агент нашел выход!");
        }
    }

    public void ResetAgent()
    {
        hasReachedExit = false;
        transform.position = startPosition;

        if (navAgent != null)
        {
            navAgent.isStopped = false;
            navAgent.ResetPath();
        }

        GetComponent<Renderer>().material.color = Color.blue;
        FindExit();
        decisionTimer = decisionInterval;
        Debug.Log("Агент сброшен");
    }
}