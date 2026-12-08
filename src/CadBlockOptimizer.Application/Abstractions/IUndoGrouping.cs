namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Groups several drawing changes so the user can undo them in one step.
/// </summary>
public interface IUndoGrouping
{
    /// <summary>Starts an undo group.</summary>
    /// <returns>A handle that ends the group when disposed.</returns>
    IDisposable Begin();
}
