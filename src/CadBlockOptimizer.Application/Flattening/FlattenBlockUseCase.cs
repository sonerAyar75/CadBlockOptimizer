using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Blocks.Eligibility;

namespace CadBlockOptimizer.Application.Flattening;

/// <summary>
/// Flattens the contents of a block definition onto the plane of its base
/// point, without moving the base point.
/// </summary>
/// <remarks>
/// The target elevation is the Z of the definition's base point, so the block
/// keeps its insertion behaviour and every reference stays where it is in X and Y.
/// </remarks>
public sealed class FlattenBlockUseCase
{
    private readonly IBlockReader _reader;
    private readonly IBlockContentFlattener _flattener;
    private readonly BlockEligibilityPolicy _policy;
    private readonly IUndoGrouping _undo;

    /// <summary>Initializes the use case with its collaborators.</summary>
    /// <param name="reader">Reads blocks from the drawing.</param>
    /// <param name="flattener">Flattens the definition contents.</param>
    /// <param name="policy">Decides which blocks may be processed.</param>
    /// <param name="undo">Groups the changes into one undo step.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public FlattenBlockUseCase(
        IBlockReader reader,
        IBlockContentFlattener flattener,
        BlockEligibilityPolicy policy,
        IUndoGrouping undo)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(flattener);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(undo);

        _reader = reader;
        _flattener = flattener;
        _policy = policy;
        _undo = undo;
    }

    /// <summary>Runs the use case.</summary>
    /// <param name="request">The picked reference.</param>
    /// <returns>What happened; the drawing is unchanged when the block was rejected.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="BlockEditException">An adapter failed to read or change the drawing.</exception>
    public FlattenBlockResult Execute(FlattenBlockRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        BlockReferenceInfo picked = _reader.GetReference(request.ReferenceId);
        BlockDefinitionInfo definition = _reader.GetDefinition(picked.DefinitionId);

        if (_policy.Evaluate(definition) is { } reason)
        {
            return FlattenBlockResult.Rejected(definition.Name, reason);
        }

        FlattenResult flattening;

        using (_undo.Begin())
        {
            flattening = _flattener.Flatten(definition, definition.BasePoint.Z);
        }

        return FlattenBlockResult.Succeeded(definition.Name, flattening);
    }
}
