using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Translates everything inside a block definition.
/// </summary>
/// <remarks>
/// Each kind of block that needs special handling (static, dynamic, ...) gets
/// its own implementation. The use case picks the first shifter whose
/// <see cref="CanShift"/> returns <see langword="true"/>, so a new block kind
/// is supported by adding a class rather than changing existing ones.
/// </remarks>
public interface IBlockContentShifter
{
    /// <summary>Determines whether this shifter handles the given definition.</summary>
    /// <param name="definition">The definition to be shifted.</param>
    /// <returns><see langword="true"/> when <see cref="Shift"/> may be called for it.</returns>
    bool CanShift(BlockDefinitionInfo definition);

    /// <summary>
    /// Moves every object of the definition (geometry, attribute definitions
    /// and, for dynamic blocks, parameters, grips and actions) by <paramref name="offset"/>.
    /// </summary>
    /// <param name="definition">The definition to modify.</param>
    /// <param name="offset">The translation, in block coordinates.</param>
    /// <exception cref="BlockEditException">The definition could not be modified.</exception>
    void Shift(BlockDefinitionInfo definition, Vector3D offset);
}
