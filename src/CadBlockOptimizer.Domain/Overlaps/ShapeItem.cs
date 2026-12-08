namespace CadBlockOptimizer.Domain.Overlaps;

/// <summary>An object of a block definition, reduced to numbers for <see cref="DuplicateFinder"/>.</summary>
/// <param name="Index">Identifies the object to the caller; the lowest index of a duplicate set is kept.</param>
/// <param name="Kind">The object type, for example "Circle"; only objects of the same kind can be duplicates.</param>
/// <param name="PropertyKey">Objects are only duplicates when their keys are equal (same layer, color, linetype and so on).</param>
/// <param name="Signature">
/// The geometry as numbers in a canonical order, for example center, radius
/// and normal of a circle. Two objects are duplicates when every number
/// differs by at most the tolerance.
/// </param>
public sealed record ShapeItem(int Index, string Kind, string PropertyKey, IReadOnlyList<double> Signature);
