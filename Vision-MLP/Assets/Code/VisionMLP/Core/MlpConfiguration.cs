using System;

namespace VisionMLP.Core
{
    /// <summary>
    /// Plain-data MLP configuration. Input and output sizes are fixed by the
    /// design (28x28 normalized glyph pixels, 36 character classes); hidden
    /// layer sizes are configurable, defaulting to a single 128-neuron layer.
    /// </summary>
    public sealed class MlpConfiguration
    {
        /// <summary>Fixed input size: 784 normalized values for a 28x28 glyph.</summary>
        public const int InputSize = 784;

        /// <summary>Fixed output size: one class per supported character.</summary>
        public const int OutputSize = CharacterClasses.ClassCount;

        /// <summary>Default hidden-layer configuration: a single 128-neuron layer.</summary>
        private static readonly int[] DefaultHiddenLayerSizes = { 128 };

        /// <summary>Seed used for the deterministic initialization of a new network.</summary>
        public int Seed { get; set; }

        /// <summary>Hidden layer sizes in forward order. Must be non-empty and positive.</summary>
        public int[] HiddenLayerSizes { get; set; } = (int[])DefaultHiddenLayerSizes.Clone();

        /// <summary>Returns a deep copy of this configuration.</summary>
        public MlpConfiguration Clone()
        {
            return new MlpConfiguration
            {
                Seed = Seed,
                HiddenLayerSizes = (int[])HiddenLayerSizes.Clone()
            };
        }

        /// <summary>Throws when the configuration cannot define a valid network.</summary>
        public void Validate()
        {
            if (HiddenLayerSizes == null || HiddenLayerSizes.Length == 0)
            {
                throw new ArgumentException("At least one hidden layer size is required.", nameof(HiddenLayerSizes));
            }

            foreach (int size in HiddenLayerSizes)
            {
                if (size <= 0)
                {
                    throw new ArgumentException("Hidden layer sizes must be positive.", nameof(HiddenLayerSizes));
                }
            }
        }
    }
}
