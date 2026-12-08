using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Blocks;

/// <summary>
/// A read-only snapshot of a block definition, as seen by the domain.
/// </summary>
/// <param name="Id">The definition's identifier.</param>
/// <param name="Name">The block name shown to the user.</param>
/// <param name="BasePoint">
/// The current base point (insertion point) in the definition's own coordinates.
/// </param>
/// <param name="Traits">The characteristics of the definition.</param>
public sealed record BlockDefinitionInfo(
    CadObjectId Id,
    string Name,
    Point3D BasePoint,
    BlockTraits Traits)
{
    /// <summary>Gets a value indicating whether the definition is a dynamic block.</summary>
    public bool IsDynamic => Traits.HasFlag(BlockTraits.Dynamic);
}
