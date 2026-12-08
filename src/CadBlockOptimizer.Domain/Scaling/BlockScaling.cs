namespace CadBlockOptimizer.Domain.Scaling;

/// <summary>How the references of a block may be scaled.</summary>
public enum BlockScaling
{
    /// <summary>X, Y and Z scale factors may differ.</summary>
    Any = 0,

    /// <summary>The references are always scaled uniformly.</summary>
    Uniform = 1,
}
