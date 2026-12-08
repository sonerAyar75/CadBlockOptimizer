namespace CadBlockOptimizer.Domain.Blocks;

/// <summary>
/// Characteristics of a block definition that decide how (and whether) its
/// base point can be changed.
/// </summary>
[Flags]
public enum BlockTraits
{
    /// <summary>An ordinary, static block.</summary>
    None = 0,

    /// <summary>The definition is a layout (model or paper space).</summary>
    Layout = 1 << 0,

    /// <summary>The definition comes from an external reference (xref).</summary>
    ExternalReference = 1 << 1,

    /// <summary>The definition is anonymous (for example a dimension or a dynamic block representation).</summary>
    Anonymous = 1 << 2,

    /// <summary>The definition is a dynamic block with parameters and actions.</summary>
    Dynamic = 1 << 3,

    /// <summary>
    /// The dynamic block contains a Base Point parameter, which overrides the
    /// definition origin as insertion point.
    /// </summary>
    HasBasePointParameter = 1 << 4,
}
