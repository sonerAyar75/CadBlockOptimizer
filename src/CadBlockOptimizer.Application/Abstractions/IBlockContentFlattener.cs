using CadBlockOptimizer.Domain.Blocks;

namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Moves every object inside a block definition onto one horizontal plane.
/// </summary>
/// <remarks>
/// "Horizontal" means perpendicular to the Z axis of the block coordinate
/// system. Planar objects whose plane is parallel to that plane are moved
/// along Z; lines, 3D polylines, splines and faces get the Z of every point
/// replaced. Objects that cannot be flattened without changing their shape
/// (a tilted circle, a solid, ...) are left alone and counted as skipped.
///
/// Attribute references of the existing block references are flattened too,
/// because they are copies that a definition change does not update.
/// </remarks>
public interface IBlockContentFlattener
{
    /// <summary>Flattens the contents of <paramref name="definition"/>.</summary>
    /// <param name="definition">The definition to modify.</param>
    /// <param name="elevation">The target Z, in block coordinates.</param>
    /// <returns>How many objects were changed, already flat, or skipped.</returns>
    /// <exception cref="BlockEditException">The definition could not be modified.</exception>
    FlattenResult Flatten(BlockDefinitionInfo definition, double elevation);
}
