using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Domain.Scaling;

namespace CadBlockOptimizer.Application.Modifications;

/// <summary>
/// What a user interface needs to know about a block before offering changes.
/// </summary>
/// <param name="Name">The block name.</param>
/// <param name="IsDynamic">Whether the block is a dynamic block.</param>
/// <param name="ReferenceCount">How many references lie in model space and layouts.</param>
/// <param name="NestedReferenceCount">How many references lie inside other blocks.</param>
/// <param name="IneligibilityReason">Why the block cannot be modified at all, or <see langword="null"/>.</param>
/// <param name="CanChangeBasePoint">Whether the base point can be changed (the block has no Base Point parameter).</param>
/// <param name="Settings">The current definition settings: units, uniform scaling, explodable.</param>
/// <param name="DrawingUnits">The units of the drawing.</param>
/// <param name="ReferenceScale">The common scale of all references.</param>
public sealed record BlockSummary(
    string Name,
    bool IsDynamic,
    int ReferenceCount,
    int NestedReferenceCount,
    IneligibilityReason? IneligibilityReason,
    bool CanChangeBasePoint,
    BlockDefinitionSettings Settings,
    DrawingUnit DrawingUnits,
    ReferenceScale ReferenceScale)
{
    /// <summary>
    /// Gets a value indicating whether the reference scale can be moved into
    /// the definition: all references share one uniform scale and the block is static.
    /// </summary>
    public bool CanNormalizeReferenceScale => !IsDynamic && ReferenceScale.CanNormalize;

    /// <summary>
    /// Gets a value indicating whether duplicate and overlapping objects can be
    /// removed; dynamic blocks are excluded because their actions refer to objects.
    /// </summary>
    public bool CanRemoveOverlaps => !IsDynamic;
}
