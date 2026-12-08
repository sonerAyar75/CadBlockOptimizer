using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Application.BasePoints;

/// <summary>
/// Moves a block's base point to a picked point while every reference keeps
/// its position in the drawing.
/// </summary>
/// <remarks>
/// Steps:
/// <list type="number">
/// <item><description>Read the picked reference and its definition.</description></item>
/// <item><description>Check the definition against the <see cref="BlockEligibilityPolicy"/>.</description></item>
/// <item><description>Convert the picked point into block coordinates and apply the Z options of the request.</description></item>
/// <item><description>Compute every reference's insertion offset while the drawing is still unchanged.</description></item>
/// <item><description>Shift the definition contents, then move the insertion points, inside one undo group.</description></item>
/// <item><description>Optionally flatten the contents onto the base point plane, in the same undo group.</description></item>
/// </list>
/// The arithmetic lives in <see cref="BasePointRelocation"/>; this class only
/// orchestrates the ports.
/// </remarks>
public sealed class ChangeBasePointUseCase
{
    /// <summary>The distance below which a picked point counts as the current base point.</summary>
    public const double PointTolerance = 1e-9;

    private readonly IBlockReader _reader;
    private readonly IReferenceMover _mover;
    private readonly IReadOnlyList<IBlockContentShifter> _shifters;
    private readonly IBlockContentFlattener _flattener;
    private readonly BlockEligibilityPolicy _policy;
    private readonly IUndoGrouping _undo;

    /// <summary>Initializes the use case with its collaborators.</summary>
    /// <param name="reader">Reads blocks from the drawing.</param>
    /// <param name="mover">Moves reference insertion points.</param>
    /// <param name="shifters">The available content shifters, tried in order.</param>
    /// <param name="flattener">Flattens the contents when the request asks for it.</param>
    /// <param name="policy">Decides which blocks may be processed.</param>
    /// <param name="undo">Groups the changes into one undo step.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ChangeBasePointUseCase(
        IBlockReader reader,
        IReferenceMover mover,
        IEnumerable<IBlockContentShifter> shifters,
        IBlockContentFlattener flattener,
        BlockEligibilityPolicy policy,
        IUndoGrouping undo)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(mover);
        ArgumentNullException.ThrowIfNull(shifters);
        ArgumentNullException.ThrowIfNull(flattener);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(undo);

        _reader = reader;
        _mover = mover;
        _shifters = shifters.ToList();
        _flattener = flattener;
        _policy = policy;
        _undo = undo;
    }

    /// <summary>Runs the use case.</summary>
    /// <param name="request">The picked reference and point.</param>
    /// <returns>What happened; the drawing is unchanged unless the status is <see cref="ChangeBasePointStatus.Succeeded"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="BlockEditException">An adapter failed to read or change the drawing.</exception>
    public ChangeBasePointResult Execute(ChangeBasePointRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        BlockReferenceInfo picked = _reader.GetReference(request.ReferenceId);
        BlockDefinitionInfo definition = _reader.GetDefinition(picked.DefinitionId);

        if (_policy.Evaluate(definition) is { } reason)
        {
            return ChangeBasePointResult.Rejected(definition.Name, ChangeBasePointRejection.NotEligible, reason);
        }

        if (!picked.Transform.TryInvert(out var ownerToBlock))
        {
            return ChangeBasePointResult.Rejected(definition.Name, ChangeBasePointRejection.DegenerateReference);
        }

        Point3D newBasePoint = ownerToBlock.TransformPoint(request.NewBasePoint);

        if (request.ZeroBasePointZ)
        {
            newBasePoint = newBasePoint.WithZ(0);
        }
        else if (request.FlattenContents)
        {
            // Keep the base point on the plane the contents are flattened onto.
            newBasePoint = newBasePoint.WithZ(definition.BasePoint.Z);
        }

        var relocation = new BasePointRelocation(definition.BasePoint, newBasePoint);

        if (relocation.IsNoOp(PointTolerance))
        {
            return request.FlattenContents
                ? FlattenOnly(definition)
                : ChangeBasePointResult.NoChange(definition.Name);
        }

        IBlockContentShifter? shifter = _shifters.FirstOrDefault(s => s.CanShift(definition));

        if (shifter is null)
        {
            return ChangeBasePointResult.Rejected(definition.Name, ChangeBasePointRejection.UnsupportedBlockKind);
        }

        // Offsets depend on the current reference transforms, so compute them
        // before the definition changes.
        List<InsertionPointMove> moves = _reader.GetReferences(definition)
            .Select(reference => new InsertionPointMove(reference.Id, relocation.GetInsertionOffset(reference.Transform)))
            .ToList();

        FlattenResult? flattening = null;

        using (_undo.Begin())
        {
            shifter.Shift(definition, relocation.DefinitionShift);
            _mover.MoveInsertionPoints(moves);

            if (request.FlattenContents)
            {
                flattening = _flattener.Flatten(definition, definition.BasePoint.Z);
            }
        }

        return ChangeBasePointResult.Succeeded(definition.Name, moves.Count, flattening);
    }

    private ChangeBasePointResult FlattenOnly(BlockDefinitionInfo definition)
    {
        FlattenResult flattening;

        using (_undo.Begin())
        {
            flattening = _flattener.Flatten(definition, definition.BasePoint.Z);
        }

        return ChangeBasePointResult.Succeeded(definition.Name, 0, flattening);
    }
}
