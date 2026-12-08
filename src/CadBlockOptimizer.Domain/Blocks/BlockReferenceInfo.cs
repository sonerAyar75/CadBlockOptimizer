using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Blocks;

/// <summary>
/// A read-only snapshot of one placement (insert) of a block.
/// </summary>
/// <param name="Id">The reference's identifier.</param>
/// <param name="DefinitionId">
/// The definition the reference belongs to. For a dynamic block this is the
/// dynamic definition, not the anonymous representation actually displayed.
/// </param>
/// <param name="Transform">
/// Maps block coordinates to the coordinates of the space that owns the
/// reference (insertion point, rotation, scale and normal combined).
/// </param>
/// <param name="IsNested">
/// <see langword="true"/> when the reference lies inside another block
/// definition; <see langword="false"/> when it lies in model space or a layout.
/// </param>
public sealed record BlockReferenceInfo(
    CadObjectId Id,
    CadObjectId DefinitionId,
    Transform3D Transform,
    bool IsNested = false);
