namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Groups several drawing changes so the user can undo them in one step.
/// </summary>
/// <remarks>
/// Groups may be nested: a <see cref="Begin"/> inside an open group joins the
/// outer group, so a use case that calls other use cases still produces a
/// single undo step.
/// </remarks>
public interface IUndoGrouping
{
    /// <summary>Starts an undo group, or joins the group that is already open.</summary>
    /// <returns>A handle that ends the group when disposed.</returns>
    IDisposable Begin();
}
