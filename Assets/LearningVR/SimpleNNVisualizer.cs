using UnityEngine;
using PerceptronVR;

public class SimpleNNVisualizer : MonoBehaviour
{
    public Renderer h1Sphere, h2Sphere, o1Sphere;
    public Transform w1Line, w2Line, w3Line, w4Line, w5Line, w6Line;
    public float weightMinScale = 0.05f, weightMaxScale = 0.3f;

    public void Apply(StepState s)
    {
        if (h1Sphere) h1Sphere.material.SetColor("_Color", Color.Lerp(Color.black, Color.white, (float)s.h1));
        if (h2Sphere) h2Sphere.material.SetColor("_Color", Color.Lerp(Color.black, Color.white, (float)s.h2));
        if (o1Sphere) o1Sphere.material.SetColor("_Color", Color.Lerp(Color.black, Color.white, (float)s.yPred));

        ApplyWeightScale(w1Line, s.w1);
        ApplyWeightScale(w2Line, s.w2);
        ApplyWeightScale(w3Line, s.w3);
        ApplyWeightScale(w4Line, s.w4);
        ApplyWeightScale(w5Line, s.w5);
        ApplyWeightScale(w6Line, s.w6);
    }

    void ApplyWeightScale(Transform t, double w)
    {
        if (!t) return;
        
        float a = Mathf.InverseLerp(0f, 2f, Mathf.Min(2f, Mathf.Abs((float)w)));
        float scale = Mathf.Lerp(weightMinScale, weightMaxScale, a);
        var s = t.localScale; 
        s.x = scale; 
        s.y = scale; 
        t.localScale = s;
    }
}
