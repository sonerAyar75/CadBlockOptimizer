using CadBlockOptimizer.Domain.Blocks;

namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Moves a common reference scale into a block definition.
/// </summary>
public interface IBlockScaleNormalizer
{
    /// <summary>
    /// Scales every object of the definition by <paramref name="factor"/> about
    /// its base point and sets the scale of each reference to 1, so the
    /// drawing looks the same. Attribute references keep their position and size.
    /// </summary>
    /// <param name="definition">A static block definition.</param>
    /// <param name="factor">The common scale of all references.</param>
    /// <param name="referenceIds">Every reference of the definition.</param>
    /// <returns>The number of references whose scale was reset.</returns>
    /// <exception cref="BlockEditException">The definition or a reference could not be modified.</exception>
    int Normalize(BlockDefinitionInfo definition, double factor, IReadOnlyCollection<CadObjectId> referenceIds);
}
