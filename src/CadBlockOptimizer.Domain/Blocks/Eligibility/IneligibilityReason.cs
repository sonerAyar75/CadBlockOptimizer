namespace CadBlockOptimizer.Domain.Blocks.Eligibility;

/// <summary>
/// Why a block definition's base point cannot be changed.
/// </summary>
public enum IneligibilityReason
{
    /// <summary>The definition is a layout (model or paper space).</summary>
    Layout,

    /// <summary>The definition belongs to an external reference.</summary>
    ExternalReference,

    /// <summary>The definition is anonymous.</summary>
    Anonymous,

    /// <summary>
    /// The dynamic block has a Base Point parameter; that parameter, not the
    /// definition origin, decides the insertion point.
    /// </summary>
    BasePointParameter,
}
