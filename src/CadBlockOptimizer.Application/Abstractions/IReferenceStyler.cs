using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Styling;

namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Applies layer, color, linetype and lineweight to block references.
/// </summary>
public interface IReferenceStyler
{
    /// <summary>
    /// Applies <paramref name="style"/> to every given reference. A layer that
    /// does not exist is created. When the layer changes, attribute references
    /// that were on the same layer as their block reference follow it.
    /// </summary>
    /// <param name="referenceIds">The references to change.</param>
    /// <param name="style">The properties to apply; unset properties are left unchanged.</param>
    /// <returns>The number of references that were changed.</returns>
    /// <exception cref="BlockEditException">A name is invalid, a linetype is not loaded, or a reference could not be modified.</exception>
    int Apply(IReadOnlyCollection<CadObjectId> referenceIds, ObjectStyle style);
}
