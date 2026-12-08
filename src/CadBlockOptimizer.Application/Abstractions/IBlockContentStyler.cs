using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Styling;

namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Applies color, layer and linetype to every object inside a block definition.
/// </summary>
/// <remarks>
/// Attribute references of the existing block references receive the same
/// properties, because they are copies that a definition change does not update.
/// A layer that does not exist is created.
/// </remarks>
public interface IBlockContentStyler
{
    /// <summary>Applies <paramref name="style"/> to the contents of <paramref name="definition"/>.</summary>
    /// <param name="definition">The definition to modify.</param>
    /// <param name="style">The properties to apply; unset properties are left unchanged.</param>
    /// <returns>The number of objects in the definition that were changed.</returns>
    /// <exception cref="BlockEditException">A name is invalid, a linetype is not loaded, or the definition could not be modified.</exception>
    int Apply(BlockDefinitionInfo definition, ObjectStyle style);
}
