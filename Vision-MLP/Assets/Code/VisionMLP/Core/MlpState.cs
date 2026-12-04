using System;

namespace VisionMLP.Core
{
    /// <summary>
    /// Versioned plain-data snapshot of a trained or initialized MLP:
    /// configuration, flattened weights and biases. Shapes are derivable from
    /// the configuration, so each weight layer is stored as one flat
    /// row-major array of <c>outSize * inSize</c> values.
    /// </summary>
    public sealed class MlpState
    {
        /// <summary>Current serialization format version of the model state.</summary>
        public const int CurrentVersion = 1;

        /// <summary>Serialization format version of this state.</summary>
        public int Version { get; set; } = CurrentVersion;

        /// <summary>Network configuration the weights and biases belong to.</summary>
        public MlpConfiguration Configuration { get; set; } = new MlpConfiguration();

        /// <summary>Weights per layer as flat row-major arrays of <c>outSize * inSize</c> values.</summary>
        public float[][] Weights { get; set; } = Array.Empty<float[]>();

        /// <summary>Biases per layer as arrays of <c>outSize</c> values.</summary>
        public float[][] Biases { get; set; } = Array.Empty<float[]>();

        /// <summary>Throws when the state cannot be restored by this assembly.</summary>
        public void Validate()
        {
            if (Version != CurrentVersion)
            {
                throw new InvalidOperationException($"Unsupported model state version {Version}; expected {CurrentVersion}.");
            }

            if (Configuration == null)
            {
                throw new InvalidOperationException("Model state is missing its configuration.");
            }

            Configuration.Validate();
        }
    }
}
