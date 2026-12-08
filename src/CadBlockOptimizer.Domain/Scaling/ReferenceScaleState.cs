namespace CadBlockOptimizer.Domain.Scaling;

/// <summary>What the scale factors of all references of a block have in common.</summary>
public enum ReferenceScaleState
{
    /// <summary>The block has no references.</summary>
    NoReferences,

    /// <summary>Every reference has scale 1; nothing to normalize.</summary>
    Unscaled,

    /// <summary>Every reference has the same uniform scale other than 1.</summary>
    Uniform,

    /// <summary>At least one reference is scaled differently along X, Y and Z.</summary>
    NonUniform,

    /// <summary>At least one reference is mirrored (negative scale).</summary>
    Mirrored,

    /// <summary>The references are scaled uniformly, but not all by the same factor.</summary>
    Mixed,
}
