using CadBlockOptimizer.Domain.Blocks;

namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Removes duplicate objects and combines overlapping collinear lines inside a block definition.
/// </summary>
public interface IBlockOverlapCleaner
{
    /// <summary>
    /// Deletes exact copies (lines, arcs, circles, polylines, points, ellipses
    /// and nested block references) and combines lines that lie on the same
    /// line and overlap. Only objects with the same properties are combined.
    /// </summary>
    /// <param name="definition">A static block definition.</param>
    /// <param name="tolerance">The largest distance at which points count as equal, in block units.</param>
    /// <returns>What was removed.</returns>
    /// <exception cref="BlockEditException">The definition could not be modified.</exception>
    OverlapCleanupResult Clean(BlockDefinitionInfo definition, double tolerance);
}
