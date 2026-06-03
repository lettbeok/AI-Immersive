using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace PerceptronVR
{
    [System.Serializable]
    public class StepEvent : UnityEvent<StepState> { }

    [System.Serializable]
    public class EpochEvent : UnityEvent<int, float> { }

    public class NNTrainer : MonoBehaviour
    {
        [Header("Network")]
        public int randomSeed = 42;
        public double learnRate = 0.1;
        public int epochs = 500;

        [Header("Schedule")]
        public bool autoStart = true;
        public bool loopForever = false;
        public int stepsPerFrame = 1;
        public float stepDelay = 0f;

        [Header("Dataset (n x 2) + labels")]
        public Vector2[] samples = new Vector2[]
        {
            new Vector2(-2, -1),
            new Vector2(25,  6),
            new Vector2(17,  4),
            new Vector2(-15,-6)
        };
        public double[] labels = new double[] { 1, 0, 0, 1 };

        [Header("Events")]
        public StepEvent OnStep;
        public EpochEvent OnEpochEnd;

        public OurNeuralNetwork Net { get; private set; }

        private Coroutine _routine;
        private bool _paused;

        void Start()
        {
            InitNet();
            if (autoStart) StartTraining();
        }

        public void InitNet(int? seedOverride = null)
        {
            int? seed = (seedOverride.HasValue ? seedOverride :
                        (randomSeed >= 0 ? randomSeed : (int?)null));
            Net = new OurNeuralNetwork(seed);
        }

        public void StartTraining()
        {
            StopTraining();
            _paused = false;
            _routine = StartCoroutine(TrainLoop());
        }

        public void StopTraining()
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }
        }

        public void Pause() => _paused = true;
        public void Resume() => _paused = false;

        public void ResetNet(int? newSeed = null)
        {
            StopTraining();
            InitNet(newSeed);
        }

        public void StepOnce(int epochIndex = 0, int sampleIndex = 0)
        {
            if (samples == null || samples.Length == 0 || labels == null) return;
            int i = Mathf.Clamp(sampleIndex, 0, samples.Length - 1);

            var v = samples[i];
            double yTrue = labels[i];
            StepState s = Net.SgdStep(v.x, v.y, yTrue, learnRate);
            s.epoch = epochIndex;
            s.sampleIndex = i;
            OnStep?.Invoke(s);
        }

        private IEnumerator TrainLoop()
        {
            if (samples == null || labels == null || samples.Length != labels.Length)
            {
                Debug.LogError("[NNTrainer] Dataset mismatch.");
                yield break;
            }

            int n = samples.Length;

            do
            {
                for (int epoch = 0; epoch < epochs || loopForever; epoch++)
                {
                    double sumLoss = 0.0;
                    int i = 0;

                    while (i < n)
                    {
                        if (_paused) { yield return null; continue; }

                        for (int s = 0; s < stepsPerFrame && i < n; s++, i++)
                        {
                            Vector2 v = samples[i];
                            double yTrue = labels[i];

                            StepState st = Net.SgdStep(v.x, v.y, yTrue, learnRate);
                            st.epoch = epoch;
                            st.sampleIndex = i;
                            OnStep?.Invoke(st);

                            sumLoss += st.lossSample;
                        }

                        if (stepDelay > 0f) yield return new WaitForSeconds(stepDelay);
                        else yield return null;
                    }

                    float avgLossF = (float)(sumLoss / n);
                    OnEpochEnd?.Invoke(epoch, avgLossF);
                }
            }
            while (loopForever);
        }
    }
}
