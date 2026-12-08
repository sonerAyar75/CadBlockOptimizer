using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;
using CadBlockOptimizer.Domain.Scaling;
using CadBlockOptimizer.Domain.Styling;

namespace CadBlockOptimizer.Application.Modifications;

/// <summary>
/// Input of <see cref="ModifyBlockUseCase"/>; every change is optional.
/// </summary>
/// <param name="ReferenceId">A reference of the block to modify.</param>
public sealed record ModifyBlockRequest(CadObjectId ReferenceId)
{
    /// <summary>
    /// Gets the new base point, in the coordinates of the space that owns the
    /// reference; <see langword="null"/> keeps the base point.
    /// </summary>
    public Point3D? NewBasePoint { get; init; }

    /// <summary>
    /// Gets a value indicating whether the Z of <see cref="NewBasePoint"/> is
    /// set to 0 in block coordinates. Ignored without a new base point.
    /// </summary>
    public bool ZeroBasePointZ { get; init; }

    /// <summary>Gets a value indicating whether the contents are flattened onto the base point plane.</summary>
    public bool FlattenContents { get; init; }

    /// <summary>Gets the properties for every object of the block; <see langword="null"/> keeps them.</summary>
    public ObjectStyle? ContentStyle { get; init; }

    /// <summary>
    /// Gets the layer for the references in model space and layouts;
    /// <see langword="null"/> keeps their layers. Nested references are not affected.
    /// </summary>
    public string? ReferenceLayer { get; init; }

    /// <summary>
    /// Gets a value indicating whether references nested inside other blocks
    /// are set to <see cref="ObjectStyle.NestedReferenceStandard"/> (layer 0, ByBlock).
    /// </summary>
    public bool NormalizeNestedReferences { get; init; }

    /// <summary>Gets the new definition settings; <see langword="null"/> keeps them.</summary>
    public BlockDefinitionSettings? DefinitionSettings { get; init; }

    /// <summary>
    /// Gets a value indicating whether a common reference scale is moved into the
    /// definition, so every reference ends up with scale 1. Ignored for dynamic
    /// blocks and when the references do not share one uniform scale.
    /// </summary>
    public bool NormalizeReferenceScale { get; init; }

    /// <summary>
    /// Gets the tolerance for removing duplicate and overlapping objects, in block
    /// units; <see langword="null"/> skips the cleanup. Ignored for dynamic blocks.
    /// </summary>
    public double? OverlapTolerance { get; init; }

    /// <summary>Gets a value indicating whether the request asks for any change at all.</summary>
    public bool HasChanges =>
        NewBasePoint is not null
        || FlattenContents
        || ContentStyle is { IsEmpty: false }
        || !string.IsNullOrWhiteSpace(ReferenceLayer)
        || NormalizeNestedReferences
        || DefinitionSettings is not null
        || NormalizeReferenceScale
        || OverlapTolerance is not null;
}
