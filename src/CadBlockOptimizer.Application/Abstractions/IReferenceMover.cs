namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Changes the insertion points of block references.
/// </summary>
public interface IReferenceMover
{
    /// <summary>
    /// Adds each move's offset to its reference's insertion point.
    /// </summary>
    /// <remarks>
    /// Implementations must change only the insertion point: attribute
    /// references, which already hold their own positions, must stay where they are.
    /// </remarks>
    /// <param name="moves">The moves to apply.</param>
    /// <exception cref="BlockEditException">A reference could not be updated.</exception>
    void MoveInsertionPoints(IReadOnlyCollection<InsertionPointMove> moves);
}
