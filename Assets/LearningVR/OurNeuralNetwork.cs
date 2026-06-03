using System;

namespace PerceptronVR
{

    [Serializable]
    public class StepState
    {
        public int epoch;
        public int sampleIndex;
        public double learnRate;

        public double x0, x1;
        public double yTrue, yPred;
        public double lossSample;

        public double sumH1, sumH2, sumO1;
        public double h1, h2;

        public double w1, w2, w3, w4, w5, w6;
        public double b1, b2, b3;
    }

    public class OurNeuralNetwork
    {
        public double w1, w2, w3, w4, w5, w6;
        public double b1, b2, b3;

        private readonly Random rng;

        public OurNeuralNetwork(int? seed = null)
        {
            rng = seed.HasValue ? new Random(seed.Value) : new Random();

            w1 = Rn();
            w2 = Rn();
            w3 = Rn();
            w4 = Rn();
            w5 = Rn();
            w6 = Rn();

            b1 = Rn();
            b2 = Rn();
            b3 = Rn();
        }

        public double FeedForward(double x0, double x1,
                                  out double sumH1, out double sumH2, out double sumO1,
                                  out double h1, out double h2)
        {
            sumH1 = w1 * x0 + w2 * x1 + b1;
            h1 = Sigmoid(sumH1);
            sumH2 = w3 * x0 + w4 * x1 + b2;
            h2 = Sigmoid(sumH2);
            sumO1 = w5 * h1 + w6 * h2 + b3;
            var o1 = Sigmoid(sumO1);

            return o1;
        }

        public double Predict(double x0, double x1)
        {
            return FeedForward(x0, x1, out _, out _, out _, out _, out _);
        }

        public StepState SgdStep(double x0, double x1, double yTrue, double learnRate)
        {
            double sumH1, sumH2, sumO1, h1, h2;
            double yPred = FeedForward(x0, x1, out sumH1, out sumH2, out sumO1, out h1, out h2);

            double dL_dYpred = -2.0 * (yTrue - yPred);

            double gO = DerivSigmoid(sumO1);
            double dYpred_dW5 = h1 * gO;
            double dYpred_dW6 = h2 * gO;
            double dYpred_dB3 = gO;

            double dYpred_dH1 = w5 * gO;
            double dYpred_dH2 = w6 * gO;

            double gH1 = DerivSigmoid(sumH1);
            double dH1_dW1 = x0 * gH1;
            double dH1_dW2 = x1 * gH1;
            double dH1_dB1 = gH1;

            double gH2 = DerivSigmoid(sumH2);
            double dH2_dW3 = x0 * gH2;
            double dH2_dW4 = x1 * gH2;
            double dH2_dB2 = gH2;

            // updates
            w1 -= learnRate * dL_dYpred * dYpred_dH1 * dH1_dW1;
            w2 -= learnRate * dL_dYpred * dYpred_dH1 * dH1_dW2;
            b1 -= learnRate * dL_dYpred * dYpred_dH1 * dH1_dB1;

            w3 -= learnRate * dL_dYpred * dYpred_dH2 * dH2_dW3;
            w4 -= learnRate * dL_dYpred * dYpred_dH2 * dH2_dW4;
            b2 -= learnRate * dL_dYpred * dYpred_dH2 * dH2_dB2;

            w5 -= learnRate * dL_dYpred * dYpred_dW5;
            w6 -= learnRate * dL_dYpred * dYpred_dW6;
            b3 -= learnRate * dL_dYpred * dYpred_dB3;

            return new StepState
            {
                learnRate = learnRate,
                x0 = x0,
                x1 = x1,
                yTrue = yTrue,
                yPred = yPred,
                lossSample = (yTrue - yPred) * (yTrue - yPred),
                sumH1 = sumH1,
                sumH2 = sumH2,
                sumO1 = sumO1,
                h1 = h1,
                h2 = h2,
                w1 = w1,
                w2 = w2,
                w3 = w3,
                w4 = w4,
                w5 = w5,
                w6 = w6,
                b1 = b1,
                b2 = b2,
                b3 = b3
            };
        }

        private static double Sigmoid(double x) => 1.0 / (1.0 + Math.Exp(-x));
        private static double DerivSigmoid(double x)
        {
            double fx = Sigmoid(x);
            return fx * (1.0 - fx);
        }
        private double Rn()
        {
            double u1 = 1.0 - rng.NextDouble();
            double u2 = 1.0 - rng.NextDouble();

            return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        }
    }

}
