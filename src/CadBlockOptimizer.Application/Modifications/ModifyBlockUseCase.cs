using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Application.Flattening;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Domain.Styling;

namespace CadBlockOptimizer.Application.Modifications;

/// <summary>
/// Applies several changes to one block in a single undo step: base point,
/// flattening, content properties, the layer of the references and the
/// standard properties of nested references.
/// </summary>
/// <remarks>
/// The base point and flattening steps are delegated to
/// <see cref="ChangeBasePointUseCase"/> and <see cref="FlattenBlockUseCase"/>;
/// their undo groups join the group opened here. If the base point change is
/// rejected (for example because of a Base Point parameter), the remaining
/// changes are still applied and the rejection is reported in the result.
/// </remarks>
public sealed class ModifyBlockUseCase
{
    private readonly IBlockReader _reader;
    private readonly ChangeBasePointUseCase _basePoint;
    private readonly FlattenBlockUseCase _flatten;
    private readonly IBlockContentStyler _styler;
    private readonly IReferenceStyler _references;
    private readonly BlockEligibilityPolicy _policy;
    private readonly IUndoGrouping _undo;

    /// <summary>Initializes the use case with its collaborators.</summary>
    /// <param name="reader">Reads blocks from the drawing.</param>
    /// <param name="basePoint">Changes the base point.</param>
    /// <param name="flatten">Flattens the contents without a base point change.</param>
    /// <param name="styler">Applies content properties.</param>
    /// <param name="references">Applies properties to block references.</param>
    /// <param name="policy">Decides which blocks may be modified at all.</param>
    /// <param name="undo">Groups the changes into one undo step; must support nesting.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ModifyBlockUseCase(
        IBlockReader reader,
        ChangeBasePointUseCase basePoint,
        FlattenBlockUseCase flatten,
        IBlockContentStyler styler,
        IReferenceStyler references,
        BlockEligibilityPolicy policy,
        IUndoGrouping undo)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(basePoint);
        ArgumentNullException.ThrowIfNull(flatten);
        ArgumentNullException.ThrowIfNull(styler);
        ArgumentNullException.ThrowIfNull(references);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(undo);

        _reader = reader;
        _basePoint = basePoint;
        _flatten = flatten;
        _styler = styler;
        _references = references;
        _policy = policy;
        _undo = undo;
    }

    /// <summary>Describes the block of a reference, so a user interface can offer the right options.</summary>
    /// <param name="referenceId">A reference of the block.</param>
    /// <returns>The summary.</returns>
    /// <exception cref="BlockEditException">The object is not a block reference.</exception>
    public BlockSummary Describe(CadObjectId referenceId)
    {
        BlockDefinitionInfo definition = _reader.GetDefinition(_reader.GetReference(referenceId).DefinitionId);
        IReadOnlyList<BlockReferenceInfo> references = _reader.GetReferences(definition);
        int nested = references.Count(r => r.IsNested);

        return new BlockSummary(
            definition.Name,
            definition.IsDynamic,
            references.Count - nested,
            nested,
            _policy.Evaluate(definition),
            !definition.Traits.HasFlag(BlockTraits.HasBasePointParameter));
    }

    /// <summary>Runs the use case.</summary>
    /// <param name="request">The block and the requested changes.</param>
    /// <returns>What happened for each requested change.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="BlockEditException">An adapter failed to read or change the drawing.</exception>
    public ModifyBlockResult Execute(ModifyBlockRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        BlockDefinitionInfo definition = _reader.GetDefinition(_reader.GetReference(request.ReferenceId).DefinitionId);

        if (_policy.Evaluate(definition) is { } reason)
        {
            return ModifyBlockResult.Rejected(definition.Name, reason);
        }

        ChangeBasePointResult? basePoint = null;
        FlattenBlockResult? flattening = null;
        int? styled = null;
        string? layer = string.IsNullOrWhiteSpace(request.ReferenceLayer) ? null : request.ReferenceLayer.Trim();
        int moved = 0;
        int? normalized = null;

        using (_undo.Begin())
        {
            if (request.NewBasePoint is { } newBasePoint)
            {
                basePoint = _basePoint.Execute(new ChangeBasePointRequest(
                    request.ReferenceId,
                    newBasePoint,
                    request.FlattenContents,
                    request.ZeroBasePointZ));
            }
            else if (request.FlattenContents)
            {
                flattening = _flatten.Execute(new FlattenBlockRequest(request.ReferenceId));
            }

            if (request.ContentStyle is { IsEmpty: false } style)
            {
                styled = _styler.Apply(definition, style);
            }

            if (layer is not null || request.NormalizeNestedReferences)
            {
                ILookup<bool, CadObjectId> references = _reader.GetReferences(definition).ToLookup(r => r.IsNested, r => r.Id);

                if (layer is not null)
                {
                    moved = _references.Apply(references[false].ToList(), new ObjectStyle { Layer = layer });
                }

                if (request.NormalizeNestedReferences)
                {
                    normalized = _references.Apply(references[true].ToList(), ObjectStyle.NestedReferenceStandard);
                }
            }
        }

        return ModifyBlockResult.Completed(definition.Name, basePoint, flattening, styled, layer, moved, normalized);
    }
}
