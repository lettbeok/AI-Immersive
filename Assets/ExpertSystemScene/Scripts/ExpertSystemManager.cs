using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExpertSystemManager : MonoBehaviour
{
    [Header("UI - Symptoms (Toggles)")]
    public Toggle coughToggle;
    public Toggle feverToggle;
    public Toggle runnyNoseToggle;
    public Toggle sneezingToggle;
    public Toggle headacheToggle;

    [Header("UI - Controls")]
    public Button diagnoseButton;

    [Header("UI - Output")]
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI traceText;

    private List<Rule> knowledgeBase;

    void Awake()
    {
        BuildKnowledgeBase();
    }

    void Start()
    {
        diagnoseButton.onClick.AddListener(OnDiagnoseClicked);
        if (resultText) resultText.text = "Select symptoms and press Diagnose.";
        if (traceText) traceText.text = "";
    }

    void BuildKnowledgeBase()
    {
        knowledgeBase = new List<Rule>
        {
            new Rule("Flu", new List<Condition>
            {
                new Condition("fever", true),
                new Condition("cough", true),
                new Condition("headache", true)
            }, "High temperature + cough + headache => flu"),

            new Rule("Common Cold", new List<Condition>
            {
                new Condition("cough", true),
                new Condition("runny_nose", true),
                new Condition("fever", false)
            }, "Runny nose + cough without high temperature => common cold"),

            new Rule("Allergy", new List<Condition>
            {
                new Condition("sneezing", true),
                new Condition("runny_nose", true),
                new Condition("fever", false)
            }, "Sneezing + runny nose without temperature => allergy")
        };
    }

    IEnumerator AnimateInference(Dictionary<string, bool> facts)
    {
        traceText.text = "Facts:\n";
        foreach (var kv in facts)
        {
            traceText.text += "- " + PrettyName(kv.Key) + ": " + (kv.Value ? "<color=green>yes</color>" : "<color=red>no</color>") + "\n";
            yield return new WaitForSeconds(0.6f);
        }

        traceText.text += "\nChecking rules...\n";
        yield return new WaitForSeconds(0.6f);

        var fired = new List<Rule>();

        foreach (var rule in knowledgeBase)
        {
            if (rule.Matches(facts, out var mismatch))
            {
                fired.Add(rule);
                traceText.text += $"<color=green>[OK]</color> {rule.conclusion} — {rule.explanation}\n";
            }
            else
            {
                traceText.text += $"<color=red>[X]</color> {rule.conclusion} — failed ({string.Join(", ", mismatch)})\n";
            }
            yield return new WaitForSeconds(1.0f);
        }

        resultText.text = fired.Count == 0
            ? "Diagnosis not found."
            : "Possible diagnosis: " + string.Join(", ", fired.Select(r => r.conclusion));
    }

    void OnDiagnoseClicked()
    {
        var facts = new Dictionary<string, bool>
        {
            {"cough",      coughToggle && coughToggle.isOn},
            {"fever",      feverToggle && feverToggle.isOn},
            {"runny_nose", runnyNoseToggle && runnyNoseToggle.isOn},
            {"sneezing",   sneezingToggle && sneezingToggle.isOn},
            {"headache",   headacheToggle && headacheToggle.isOn}
        };

        StopAllCoroutines();
        StartCoroutine(AnimateInference(facts));
    }

    string PrettyName(string key) => key switch
    {
        "cough" => "Cough",
        "fever" => "Fever",
        "runny_nose" => "Runny nose",
        "sneezing" => "Sneezing",
        "headache" => "Headache",
        _ => key
    };

    [System.Serializable]
    public class Condition
    {
        public string factName;
        public bool expected;

        public Condition(string factName, bool expected)
        {
            this.factName = factName;
            this.expected = expected;
        }
    }

    [System.Serializable]
    public class Rule
    {
        public string conclusion;
        public List<Condition> conditions;
        public string explanation;

        public Rule(string conclusion, List<Condition> conditions, string explanation)
        {
            this.conclusion = conclusion;
            this.conditions = conditions;
            this.explanation = explanation;
        }

        public bool Matches(Dictionary<string, bool> facts, out List<string> mismatch)
        {
            mismatch = new List<string>();
            foreach (var c in conditions)
            {
                if (!facts.TryGetValue(c.factName, out var value) || value != c.expected)
                {
                    mismatch.Add(c.factName + " expected: " + (c.expected ? "yes" : "no"));
                }
            }
            return mismatch.Count == 0;
        }
    }
}
