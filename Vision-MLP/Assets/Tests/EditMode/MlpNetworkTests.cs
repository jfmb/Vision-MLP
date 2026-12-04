using System;
using NUnit.Framework;
using VisionMLP.Core;

namespace VisionMLP.Tests.EditMode
{
    /// <summary>
    /// Focused EditMode tests for the pure-C# MLP Core contracts:
    /// dimensions, finite values, softmax behavior, fixed-seed
    /// reproducibility and loss reduction on a separable fixture.
    /// </summary>
    public sealed class MlpNetworkTests
    {
        private const float SoftmaxSumTolerance = 1e-4f;

        private static MlpConfiguration CreateDefaultConfiguration(int seed = 7)
        {
            return new MlpConfiguration { Seed = seed };
        }

        private static float[] CreateDeterministicInput()
        {
            var input = new float[MlpConfiguration.InputSize];
            for (int i = 0; i < input.Length; i++)
            {
                input[i] = (i % 7) / 7f;
            }

            return input;
        }

        [Test]
        public void CharacterClasses_UsesStableAtoZThenDigitOrdering()
        {
            Assert.AreEqual("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", CharacterClasses.OrderedCharacters);

            for (int index = 0; index < CharacterClasses.ClassCount; index++)
            {
                char expected = index < 26 ? (char)('A' + index) : (char)('0' + index - 26);
                Assert.AreEqual(expected, CharacterClasses.CharacterForIndex(index));
                Assert.AreEqual(index, CharacterClasses.IndexForCharacter(expected));
            }
        }

        [Test]
        public void Predict_ReturnsProbabilityPerClass()
        {
            var network = new MlpNetwork(CreateDefaultConfiguration());
            float[] input = CreateDeterministicInput();

            float[] output = network.Predict(input);

            Assert.AreEqual(MlpConfiguration.OutputSize, output.Length);
        }

        [Test]
        public void Predict_SupportsConfigurableHiddenLayers()
        {
            var network = new MlpNetwork(new MlpConfiguration
            {
                Seed = 13,
                HiddenLayerSizes = new[] { 32, 16 }
            });

            float[] output = network.Predict(CreateDeterministicInput());

            Assert.AreEqual(MlpConfiguration.OutputSize, output.Length);
            Assert.AreEqual(3, network.CaptureState().Weights.Length);
        }

        [Test]
        public void Predict_ActivationsAreFinite()
        {
            var network = new MlpNetwork(CreateDefaultConfiguration());
            float[] input = CreateDeterministicInput();

            float[] output = network.Predict(input);

            for (int i = 0; i < output.Length; i++)
            {
                Assert.IsTrue(!float.IsNaN(output[i]) && !float.IsInfinity(output[i]), $"Output[{i}] is not finite: {output[i]}.");
            }
        }

        [Test]
        public void ComputeLoss_IsFinite()
        {
            var network = new MlpNetwork(CreateDefaultConfiguration());
            float[] input = CreateDeterministicInput();

            float loss = network.ComputeLoss(input, 0);

            Assert.IsTrue(!float.IsNaN(loss) && !float.IsInfinity(loss), $"Loss is not finite: {loss}.");
        }

        [Test]
        public void Predict_SoftmaxProbabilitiesSumToOne()
        {
            var network = new MlpNetwork(CreateDefaultConfiguration());
            float[] input = CreateDeterministicInput();

            float[] output = network.Predict(input);

            float sum = 0f;
            for (int i = 0; i < output.Length; i++)
            {
                sum += output[i];
            }

            Assert.AreEqual(1f, sum, SoftmaxSumTolerance);
        }

        [Test]
        public void SameSeed_ProducesIdenticalWeightsAndPredictions()
        {
            var first = new MlpNetwork(CreateDefaultConfiguration(42));
            var second = new MlpNetwork(CreateDefaultConfiguration(42));

            MlpState firstState = first.CaptureState();
            MlpState secondState = second.CaptureState();
            Assert.AreEqual(firstState.Weights.Length, secondState.Weights.Length);
            for (int layer = 0; layer < firstState.Weights.Length; layer++)
            {
                Assert.AreEqual(firstState.Weights[layer], secondState.Weights[layer], $"Weights differ at layer {layer}.");
                Assert.AreEqual(firstState.Biases[layer], secondState.Biases[layer], $"Biases differ at layer {layer}.");
            }

            float[] input = CreateDeterministicInput();
            float[] firstOutput = first.Predict(input);
            float[] secondOutput = second.Predict(input);
            Assert.AreEqual(firstOutput, secondOutput);
        }

        [Test]
        public void SameSeed_ProducesIdenticalTraining()
        {
            var first = new MlpNetwork(CreateDefaultConfiguration(42));
            var second = new MlpNetwork(CreateDefaultConfiguration(42));
            float[][] inputs = CreateSeparableFixture(out int[] labels);

            for (int epoch = 0; epoch < 10; epoch++)
            {
                first.TrainBatch(inputs, labels, 0.1f);
                second.TrainBatch(inputs, labels, 0.1f);
            }

            MlpState firstState = first.CaptureState();
            MlpState secondState = second.CaptureState();
            for (int layer = 0; layer < firstState.Weights.Length; layer++)
            {
                Assert.AreEqual(firstState.Weights[layer], secondState.Weights[layer], $"Weights differ at layer {layer}.");
                Assert.AreEqual(firstState.Biases[layer], secondState.Biases[layer], $"Biases differ at layer {layer}.");
            }
        }

        [Test]
        public void CaptureState_RestoresVersionedNetwork()
        {
            var network = new MlpNetwork(CreateDefaultConfiguration(19));
            float[][] inputs = CreateSeparableFixture(out int[] labels);
            network.TrainBatch(inputs, labels, 0.1f);

            MlpState state = network.CaptureState();
            var restored = new MlpNetwork(state);

            Assert.AreEqual(MlpState.CurrentVersion, state.Version);
            Assert.AreEqual(network.Predict(inputs[0]), restored.Predict(inputs[0]));
        }

        [Test]
        public void Training_ReducesLossOnSeparableFixture()
        {
            var network = new MlpNetwork(CreateDefaultConfiguration(3));
            float[][] inputs = CreateSeparableFixture(out int[] labels);

            float initialLoss = network.ComputeLoss(inputs[0], labels[0]);
            float finalLoss = 0f;
            for (int epoch = 0; epoch < 200; epoch++)
            {
                finalLoss = network.TrainBatch(inputs, labels, 0.5f);
            }

            Assert.Greater(initialLoss, finalLoss, "Training did not reduce the loss.");
            Assert.Less(finalLoss, 0.1f, "Loss on the separable fixture did not approach zero.");
        }

        /// <summary>
        /// Eight 784-value patterns in [0,1] where classes 'A' (0) and 'Z' (25)
        /// are linearly separable through non-overlapping active regions.
        /// </summary>
        private static float[][] CreateSeparableFixture(out int[] labels)
        {
            var inputs = new float[8][];
            labels = new int[8];
            for (int sample = 0; sample < inputs.Length; sample++)
            {
                inputs[sample] = new float[MlpConfiguration.InputSize];
                int label = sample % 2 == 0 ? 0 : 25;
                labels[sample] = label;
                int anchor = label == 0 ? 0 : 400;
                for (int offset = 0; offset < 100; offset++)
                {
                    inputs[sample][anchor + offset] = 1f;
                }
            }

            return inputs;
        }
    }
}
