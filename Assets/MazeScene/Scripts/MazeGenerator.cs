using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class MazeGenerator : MonoBehaviour
{
    [Header("Maze Settings")]
    public int width = 5;          
    public int height = 5;
    public GameObject wallPrefab;
    public GameObject floorPrefab;
    public GameObject agentPrefab;

    [Range(0.1f, 0.5f)]
    public float wallDensity = 0.3f;

    [Header("Colors")]
    public Material wallMaterial;
    public Material floorMaterial;
    public Material exitMaterial;

    private Transform mazeParent;
    private GameObject exitObject;

    void Start()
    {
        GenerateMaze();
    }

    public void GenerateMaze()
    {
        Debug.Log("=== ГЕНЕРАЦИЯ ЛАБИРИНТА ===");

        DestroyOldMaze();

        mazeParent = new GameObject("Maze").transform;

        CreateSingleFloor();

        BakeNavMeshImmediate();

        CreateWalls();

        CreateAgent();

        CreateExit();

        StartCoroutine(BakeNavMesh());

        Debug.Log("Лабиринт создан успешно!");

    }

    void BakeNavMeshImmediate()
    {
        GameObject floor = GameObject.Find("Floor");
        if (floor == null)
        {
            Debug.LogError("Пол не найден для NavMesh!");
            return;
        }

        NavMeshSurface surface = floor.GetComponent<NavMeshSurface>();
        if (surface == null)
        {
            surface = floor.AddComponent<NavMeshSurface>();
            Debug.Log("Добавил NavMeshSurface");
        }

        // Настройки
        surface.agentTypeID = 0;
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.defaultArea = 0;

        surface.BuildNavMesh();

        Debug.Log("NavMesh выпечен!");
    }

    void DestroyOldMaze()
    {
        GameObject oldMaze = GameObject.Find("Maze");
        if (oldMaze != null)
        {
            Destroy(oldMaze);
            Debug.Log("Старый лабиринт удален");
        }

        GameObject oldAgent = GameObject.Find("MazeAgent");
        if (oldAgent != null) Destroy(oldAgent);

        GameObject oldExit = GameObject.Find("Exit");
        if (oldExit != null) Destroy(oldExit);
    }

    void CreateSingleFloor()
    {
        GameObject floor = Instantiate(floorPrefab, Vector3.zero, Quaternion.identity, mazeParent);
        floor.name = "Floor";

        float floorWidth = width * 10f;
        float floorHeight = height * 10f;
        floor.transform.localScale = new Vector3(floorWidth, 0.1f, floorHeight);

        floor.transform.position = new Vector3(0, 0, 0);

        Renderer floorRenderer = floor.GetComponent<Renderer>();
        if (floorMaterial != null)
        {
            floorRenderer.material = floorMaterial;
        }

        if (floor.GetComponent<BoxCollider>() == null)
        {
            floor.AddComponent<BoxCollider>();
        }

        Debug.Log($"Создан пол: {floorWidth}x{floorHeight}");
    }

    void CreateWalls()
    {
        CreatePerimeterWalls();
        CreateInternalWalls();
    }

    void CreatePerimeterWalls()
    {
        float halfWidth = (width * 10f) / 2f;
        float halfHeight = (height * 10f) / 2f;

        for (float x = -halfWidth + 5; x <= halfWidth - 5; x += 10)
        {
            CreateWall(new Vector3(x, 2.5f, -halfHeight), Quaternion.identity);
            CreateWall(new Vector3(x, 2.5f, halfHeight - 5), Quaternion.identity);
        }

        for (float z = -halfHeight + 5; z <= halfHeight - 5; z += 10)
        {
            CreateWall(new Vector3(-halfWidth, 2.5f, z), Quaternion.Euler(0, 90, 0));
            CreateWall(new Vector3(halfWidth - 5, 2.5f, z), Quaternion.Euler(0, 90, 0));
        }
    }

    void CreateInternalWalls()
    {
        float halfWidth = (width * 10f) / 2f;
        float halfHeight = (height * 10f) / 2f;

        for (int x = 0; x < width - 1; x++)
        {
            for (int z = 0; z < height - 1; z++)
            {
                if (Random.value < wallDensity)
                {
                    float posX = -halfWidth + (x * 10) + 10;
                    float posZ = -halfHeight + (z * 10) + 5;

                    CreateWall(new Vector3(posX, 2.5f, posZ), Quaternion.Euler(0, 90, 0));
                }

                if (Random.value < wallDensity)
                {
                    float posX = -halfWidth + (x * 10) + 5;
                    float posZ = -halfHeight + (z * 10) + 10;

                    CreateWall(new Vector3(posX, 2.5f, posZ), Quaternion.identity);
                }
            }
        }
    }

    void CreateWall(Vector3 position, Quaternion rotation)
    {
        GameObject wall = Instantiate(wallPrefab, position, rotation, mazeParent);

        Renderer wallRenderer = wall.GetComponent<Renderer>();
        if (wallMaterial != null)
        {
            wallRenderer.material = wallMaterial;
        }

        if (wall.GetComponent<BoxCollider>() == null)
        {
            wall.AddComponent<BoxCollider>();
        }
    }

    void CreateAgent()
    {
        if (agentPrefab == null)
        {
            Debug.LogError("AgentPrefab не назначен!");
            return;
        }

        Debug.Log($"AgentPrefab найден: {agentPrefab.name}");

        float halfWidth = (width * 10f) / 2f;
        float halfHeight = (height * 10f) / 2f;

        Vector3 startPos = new Vector3(
            -halfWidth + 5f,
            1f,
            -halfHeight + 5f
        );

        Debug.Log($"Создаю агента в позиции: {startPos}");

        GameObject agent = Instantiate(agentPrefab, startPos, Quaternion.identity, mazeParent);
        agent.name = "MazeAgent";

        StartCoroutine(AddNavMeshAgentAfterFrame(agent, startPos));

        Debug.Log($"Базовый объект агента создан");
    }

    IEnumerator AddNavMeshAgentAfterFrame(GameObject agent, Vector3 startPos)
    {
        yield return new WaitForSeconds(0.1f);

        NavMeshHit hit;
        if (NavMesh.SamplePosition(startPos, out hit, 10.0f, NavMesh.AllAreas))
        {
            Debug.Log($"Найдена валидная позиция NavMesh: {hit.position}");

            agent.transform.position = hit.position;

            NavMeshAgent navAgent = agent.AddComponent<NavMeshAgent>();
            navAgent.speed = 3f;
            navAgent.stoppingDistance = 0.5f;
            navAgent.height = 2f;
            navAgent.radius = 0.25f;

            Debug.Log($"NavMeshAgent добавлен агенту");

            StartCoroutine(FindExitAfterDelay(agent));
        }
        else
        {
            Debug.LogError($"Не могу найти валидную позицию NavMesh возле {startPos}");
            agent.GetComponent<Renderer>().material.color = Color.red;
        }
    }

    IEnumerator FindExitAfterDelay(GameObject agent)
    {
        yield return new WaitForSeconds(0.5f);

        MazeAgent agentScript = agent.GetComponent<MazeAgent>();
        if (agentScript != null)
        {
            agentScript.FindExit();
            agentScript.MoveToExit();
        }
    }

    void CreateExit()
    {
        float halfWidth = (width * 10f) / 2f;
        float halfHeight = (height * 10f) / 2f;

        Vector3 exitPos = new Vector3(
            halfWidth - 5f,
            1.25f,
            halfHeight - 5f
        );

        exitObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        exitObject.name = "Exit";
        exitObject.transform.position = exitPos;
        exitObject.transform.localScale = new Vector3(5f, 2.5f, 1f);
        exitObject.transform.parent = mazeParent;

        Renderer exitRenderer = exitObject.GetComponent<Renderer>();
        if (exitMaterial != null)
        {
            exitRenderer.material = exitMaterial;
        }
        else
        {
            exitRenderer.material.color = Color.green;
        }

        BoxCollider collider = exitObject.GetComponent<BoxCollider>();
        collider.isTrigger = true;

        Debug.Log($"Выход создан в позиции: {exitPos}");
    }

    IEnumerator BakeNavMesh()
    {
        yield return null;

        GameObject floor = GameObject.Find("Floor");
        if (floor == null)
        {
            Debug.LogError("Не найден объект Floor!");
            yield break;
        }

        NavMeshSurface surface = floor.GetComponent<NavMeshSurface>();
        if (surface == null)
        {
            surface = floor.AddComponent<NavMeshSurface>();
        }

        surface.agentTypeID = 0;
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.defaultArea = 0;

        surface.BuildNavMesh();
        Debug.Log("NavMesh выпечен успешно!");

        StartCoroutine(StartAgentNavigation());
    }

    IEnumerator StartAgentNavigation()
    {
        yield return new WaitForSeconds(0.5f);

        GameObject agent = GameObject.Find("MazeAgent");
        GameObject exit = GameObject.Find("Exit");

        if (agent != null && exit != null)
        {
            MazeAgent agentScript = agent.GetComponent<MazeAgent>();
            if (agentScript != null)
            {
                agentScript.FindExit();
                agentScript.MoveToExit();
            }
        }
    }
}