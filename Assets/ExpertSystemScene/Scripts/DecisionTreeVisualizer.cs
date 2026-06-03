using UnityEngine;
using TMPro;

[System.Serializable]
public class VisualNode
{
    public string text;
    public bool isLeaf;
    public VisualNode yesNode;
    public VisualNode noNode;
    public GameObject sphereObj;
}

public class DecisionTreeVisualizer : MonoBehaviour
{
    public Material defaultMaterial;
    public Material highlightMaterial;

    public GameObject nodePrefab;
    public LineRenderer linePrefab;
    public GameObject restartButton;
    public TextMeshProUGUI diagnosisText;
    public TextMeshProUGUI questionText;

    private VisualNode root;
    private VisualNode current;

    void Start()
    {
        BuildTree();
        LayoutTree(root, new Vector3(3f, 7.5f, 6f), 4f, 2f);
        current = root;
        HighlightNode(current);

        if (restartButton != null) restartButton.SetActive(false);
        if (diagnosisText != null) diagnosisText.text = "";

        questionText.text = current.text;
    }

    void BuildTree()
    {
        // Листовые узлы
        var flu = new VisualNode { text = "Flu", isLeaf = true };
        var cold = new VisualNode { text = "Common cold", isLeaf = true };
        var migraine = new VisualNode { text = "Migraine", isLeaf = true };
        var fatigue = new VisualNode { text = "Fatigue", isLeaf = true };
        var allergy = new VisualNode { text = "Allergy", isLeaf = true };
        var healthy = new VisualNode { text = "Healthy", isLeaf = true };

        // Вопросы
        var headache2 = new VisualNode { text = "Do you have headache?" };
        headache2.yesNode = migraine;
        headache2.noNode = fatigue;

        var cough = new VisualNode { text = "Do you have cough?" };
        cough.yesNode = new VisualNode { text = "Do you have headache?", yesNode = flu, noNode = cold };
        cough.noNode = headache2;

        var sneezing = new VisualNode { text = "Do you have sneezing?" };
        sneezing.yesNode = new VisualNode { text = "Do you have runny nose?", yesNode = allergy, noNode = healthy };
        sneezing.noNode = healthy;

        var fever = new VisualNode { text = "Do you have fever?" };
        fever.yesNode = cough;
        fever.noNode = sneezing;

        root = fever;
    }

    void LayoutTree(VisualNode node, Vector3 pos, float xOffset, float yOffset)
    {
        // Создать объект для узла
        GameObject obj = Instantiate(nodePrefab, pos, Quaternion.identity, transform);
        node.sphereObj = obj;

        // Добавить текст
        var textMesh = obj.GetComponentInChildren<TextMeshPro>();
        if (textMesh != null) textMesh.text = node.text;

        // Если есть потомки
        if (node.yesNode != null)
        {
            Vector3 childPos = pos + new Vector3(-xOffset, -yOffset, 0);
            LayoutTree(node.yesNode, childPos, xOffset * 0.4f, yOffset);
            DrawLine(pos, childPos);
        }

        if (node.noNode != null)
        {
            Vector3 childPos = pos + new Vector3(xOffset, -yOffset, 0);
            LayoutTree(node.noNode, childPos, xOffset * 0.4f, yOffset);
            DrawLine(pos, childPos);
        }
    }

    void DrawLine(Vector3 from, Vector3 to)
    {
        LineRenderer line = Instantiate(linePrefab, transform);
        line.positionCount = 2;
        line.SetPosition(0, from);
        line.SetPosition(1, to);
    }

    void HighlightNode(VisualNode node)
    {
        var renderer = node.sphereObj.GetComponent<Renderer>();
        renderer.material = highlightMaterial;

        // Если это диагноз
        if (node.isLeaf)
        {
            if (diagnosisText != null) diagnosisText.text = "Diagnosis: " + node.text;
            if (restartButton != null) restartButton.SetActive(true);
        }
    }

    void UnhighlightNode(VisualNode node)
    {
        var renderer = node.sphereObj.GetComponent<Renderer>();
        renderer.material = defaultMaterial;
    }

    public void AnswerYes()
    {
        if (current.yesNode != null && !current.isLeaf)
        {
            UnhighlightNode(current);
            current = current.yesNode;
            HighlightNode(current);
            questionText.text = current.text;
        }
        else if (current.isLeaf)
        {
            HighlightNode(current);
        }
    }

    public void AnswerNo()
    {
        if (current.noNode != null && !current.isLeaf)
        {
            UnhighlightNode(current);
            current = current.noNode;
            HighlightNode(current);
            questionText.text = current.text;
        }
        else if (current.isLeaf) 
        {
            HighlightNode(current);            
        }
    }

    public void Restart()
    {
        UnhighlightNode(current);
        current = root;
        HighlightNode(current);

        if (diagnosisText != null) diagnosisText.text = "";
        if (restartButton != null) restartButton.SetActive(false);

        questionText.text = current.text;
    }
}