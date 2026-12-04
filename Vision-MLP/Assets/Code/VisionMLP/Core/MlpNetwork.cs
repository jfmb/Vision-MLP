using System;

namespace VisionMLP.Core
{
    /// <summary>
    /// Trainable MLP character classifier: fixed 784-value input, configurable
    /// hidden layers with ReLU, softmax output over 36 character classes,
    /// cross-entropy loss and SGD training. Deterministic when constructed
    /// from a seeded configuration.
    /// </summary>
    public sealed class MlpNetwork
    {
        private const float ProbabilityFloor = 1e-15f;

        private readonly MlpConfiguration _configuration;
        private readonly int[] _layerSizes;
        private readonly float[][] _weights;
        private readonly float[][] _biases;

        /// <summary>Creates a new network with deterministic He-uniform initialization from the seed.</summary>
        public MlpNetwork(MlpConfiguration configuration)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            configuration.Validate();
            _configuration = configuration.Clone();
            _layerSizes = BuildLayerSizes(_configuration);
            var random = new Random(_configuration.Seed);
            (_weights, _biases) = InitializeParameters(random);
        }

        /// <summary>Restores a network from a versioned model state snapshot.</summary>
        public MlpNetwork(MlpState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            state.Validate();
            int[] layerSizes = BuildLayerSizes(state.Configuration);
            ValidateStateShapes(state, layerSizes);

            _configuration = state.Configuration.Clone();
            _layerSizes = layerSizes;
            _weights = CopyMatrices(state.Weights);
            _biases = CopyMatrices(state.Biases);
        }

        /// <summary>Configuration this network was built or restored with.</summary>
        public MlpConfiguration Configuration => _configuration.Clone();

        /// <summary>
        /// Runs a forward pass and returns the 36 class probabilities in fixed
        /// A-Z then 0-9 class order.
        /// </summary>
        public float[] Predict(float[] input)
        {
            return Forward(input)[_layerSizes.Length - 1];
        }

        /// <summary>Returns the cross-entropy loss of a single labeled sample.</summary>
        public float ComputeLoss(float[] input, int label)
        {
            float[] probabilities = Predict(input);
            return -MathF.Log(MathF.Max(probabilities[label], ProbabilityFloor));
        }

        /// <summary>
        /// Applies one SGD step on a mini-batch with averaged gradients and
        /// returns the mean cross-entropy loss of the batch.
        /// </summary>
        public float TrainBatch(float[][] inputs, int[] labels, float learningRate)
        {
            if (inputs == null)
            {
                throw new ArgumentNullException(nameof(inputs));
            }

            if (labels == null)
            {
                throw new ArgumentNullException(nameof(labels));
            }

            if (inputs.Length != labels.Length || inputs.Length == 0)
            {
                throw new ArgumentException("Batch inputs and labels must be non-empty and of equal length.");
            }

            float[][] weightGradients = CreateEmptyMatrices(_weights);
            float[][] biasGradients = CreateEmptyMatrices(_biases);
            float totalLoss = 0f;

            for (int sample = 0; sample < inputs.Length; sample++)
            {
                int label = labels[sample];
                if (label < 0 || label >= MlpConfiguration.OutputSize)
                {
                    throw new ArgumentOutOfRangeException(nameof(labels), label, $"Label must be in [0, {MlpConfiguration.OutputSize - 1}].");
                }

                float[][] activations = Forward(inputs[sample]);
                float[] probabilities = activations[activations.Length - 1];
                totalLoss += -MathF.Log(MathF.Max(probabilities[label], ProbabilityFloor));

                AccumulateGradients(activations, label, weightGradients, biasGradients);
            }

            float batchScale = learningRate / inputs.Length;
            ApplySgdUpdate(weightGradients, biasGradients, batchScale);
            return totalLoss / inputs.Length;
        }

        /// <summary>Returns a deep, versioned plain-data snapshot of this network.</summary>
        public MlpState CaptureState()
        {
            return new MlpState
            {
                Version = MlpState.CurrentVersion,
                Configuration = _configuration.Clone(),
                Weights = CopyMatrices(_weights),
                Biases = CopyMatrices(_biases)
            };
        }

        private float[][] Forward(float[] input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (input.Length != MlpConfiguration.InputSize)
            {
                throw new ArgumentException($"Input must contain exactly {MlpConfiguration.InputSize} values.", nameof(input));
            }

            var activations = new float[_layerSizes.Length][];
            activations[0] = input;
            for (int layer = 1; layer < _layerSizes.Length; layer++)
            {
                int outSize = _layerSizes[layer];
                int inSize = _layerSizes[layer - 1];
                float[] previous = activations[layer - 1];
                var current = new float[outSize];
                float[] weights = _weights[layer - 1];
                float[] biases = _biases[layer - 1];

                for (int neuron = 0; neuron < outSize; neuron++)
                {
                    int rowOffset = neuron * inSize;
                    float sum = biases[neuron];
                    for (int j = 0; j < inSize; j++)
                    {
                        sum += weights[rowOffset + j] * previous[j];
                    }

                    current[neuron] = sum;
                }

                if (layer < _layerSizes.Length - 1)
                {
                    ApplyRelu(current);
                }
                else
                {
                    ApplyStableSoftmax(current);
                }

                activations[layer] = current;
            }

            return activations;
        }

        private void AccumulateGradients(float[][] activations, int label, float[][] weightGradients, float[][] biasGradients)
        {
            var deltas = new float[_layerSizes.Length][];
            deltas[deltas.Length - 1] = (float[])activations[activations.Length - 1].Clone();
            deltas[deltas.Length - 1][label] -= 1f;

            for (int layer = _layerSizes.Length - 1; layer > 0; layer--)
            {
                int outSize = _layerSizes[layer];
                int inSize = _layerSizes[layer - 1];
                float[] delta = deltas[layer];
                float[] previousActivation = activations[layer - 1];
                float[] weightGradient = weightGradients[layer - 1];
                float[] biasGradient = biasGradients[layer - 1];

                for (int neuron = 0; neuron < outSize; neuron++)
                {
                    float neuronDelta = delta[neuron];
                    int rowOffset = neuron * inSize;
                    for (int j = 0; j < inSize; j++)
                    {
                        weightGradient[rowOffset + j] += neuronDelta * previousActivation[j];
                    }

                    biasGradient[neuron] += neuronDelta;
                }

                if (layer > 1)
                {
                    float[] weights = _weights[layer - 1];
                    float[] previousDelta = new float[inSize];
                    for (int j = 0; j < inSize; j++)
                    {
                        float gradientSum = 0f;
                        for (int neuron = 0; neuron < outSize; neuron++)
                        {
                            gradientSum += weights[neuron * inSize + j] * delta[neuron];
                        }

                        previousDelta[j] = previousActivation[j] > 0f ? gradientSum : 0f;
                    }

                    deltas[layer - 1] = previousDelta;
                }
            }
        }

        private void ApplySgdUpdate(float[][] weightGradients, float[][] biasGradients, float batchScale)
        {
            for (int layer = 0; layer < _weights.Length; layer++)
            {
                float[] weights = _weights[layer];
                float[] gradient = weightGradients[layer];
                for (int i = 0; i < weights.Length; i++)
                {
                    weights[i] -= batchScale * gradient[i];
                }

                float[] biases = _biases[layer];
                float[] biasGradient = biasGradients[layer];
                for (int i = 0; i < biases.Length; i++)
                {
                    biases[i] -= batchScale * biasGradient[i];
                }
            }
        }

        private static void ApplyRelu(float[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] < 0f)
                {
                    values[i] = 0f;
                }
            }
        }

        private static void ApplyStableSoftmax(float[] values)
        {
            float max = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                }
            }

            float sum = 0f;
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = MathF.Exp(values[i] - max);
                sum += values[i];
            }

            for (int i = 0; i < values.Length; i++)
            {
                values[i] /= sum;
            }
        }

        private static int[] BuildLayerSizes(MlpConfiguration configuration)
        {
            int hiddenCount = configuration.HiddenLayerSizes.Length;
            var sizes = new int[hiddenCount + 2];
            sizes[0] = MlpConfiguration.InputSize;
            for (int i = 0; i < hiddenCount; i++)
            {
                sizes[i + 1] = configuration.HiddenLayerSizes[i];
            }

            sizes[sizes.Length - 1] = MlpConfiguration.OutputSize;
            return sizes;
        }

        private (float[][] Weights, float[][] Biases) InitializeParameters(Random random)
        {
            float[][] weights = new float[_layerSizes.Length - 1][];
            float[][] biases = new float[weights.Length][];
            for (int layer = 0; layer < weights.Length; layer++)
            {
                int outSize = _layerSizes[layer + 1];
                int inSize = _layerSizes[layer];
                weights[layer] = new float[outSize * inSize];
                biases[layer] = new float[outSize];
                float limit = MathF.Sqrt(6f / inSize);
                for (int i = 0; i < weights[layer].Length; i++)
                {
                    weights[layer][i] = (float)(random.NextDouble() * 2.0 * limit - limit);
                }
            }

            return (weights, biases);
        }

        private static void ValidateStateShapes(MlpState state, int[] layerSizes)
        {
            int layerCount = layerSizes.Length - 1;
            if (state.Weights == null || state.Biases == null)
            {
                throw new InvalidOperationException("Model state is missing weights or biases.");
            }

            if (state.Weights.Length != layerCount || state.Biases.Length != layerCount)
            {
                throw new InvalidOperationException("Model state layer count does not match its configuration.");
            }

            for (int layer = 0; layer < layerCount; layer++)
            {
                int expectedWeights = layerSizes[layer + 1] * layerSizes[layer];
                if (state.Weights[layer] == null || state.Weights[layer].Length != expectedWeights)
                {
                    throw new InvalidOperationException($"Weight layer {layer} has an unexpected length.");
                }

                if (state.Biases[layer] == null || state.Biases[layer].Length != layerSizes[layer + 1])
                {
                    throw new InvalidOperationException($"Bias layer {layer} has an unexpected length.");
                }
            }
        }

        private static float[][] CreateEmptyMatrices(float[][] source)
        {
            var copy = new float[source.Length][];
            for (int layer = 0; layer < source.Length; layer++)
            {
                copy[layer] = new float[source[layer].Length];
            }

            return copy;
        }

        private static float[][] CopyMatrices(float[][] source)
        {
            var copy = new float[source.Length][];
            for (int layer = 0; layer < source.Length; layer++)
            {
                copy[layer] = (float[])source[layer].Clone();
            }

            return copy;
        }
    }
}
