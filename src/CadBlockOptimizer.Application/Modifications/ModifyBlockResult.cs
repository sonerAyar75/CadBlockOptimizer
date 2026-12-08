using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Application.Flattening;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Domain.Scaling;

namespace CadBlockOptimizer.Application.Modifications;

/// <summary>
/// Output of <see cref="ModifyBlockUseCase"/>: one entry per requested change,
/// <see langword="null"/> for changes that were not requested.
/// </summary>
public sealed record ModifyBlockResult
{
    private ModifyBlockResult(string blockName)
    {
        BlockName = blockName;
    }

    /// <summary>Gets the name of the block that was processed.</summary>
    public string BlockName { get; }

    /// <summary>Gets the failed eligibility rule; when set, nothing was changed.</summary>
    public IneligibilityReason? IneligibilityReason { get; private init; }

    /// <summary>Gets the base point change result, including flattening when both were requested.</summary>
    public ChangeBasePointResult? BasePoint { get; private init; }

    /// <summary>Gets the flattening result when flattening was requested without a base point change.</summary>
    public FlattenBlockResult? Flattening { get; private init; }

    /// <summary>Gets the number of objects whose properties were changed, when a content style was requested.</summary>
    public int? StyledObjectCount { get; private init; }

    /// <summary>Gets the target layer of the references, when a layer change was requested.</summary>
    public string? ReferenceLayer { get; private init; }

    /// <summary>Gets the number of references moved to <see cref="ReferenceLayer"/>.</summary>
    public int MovedReferenceCount { get; private init; }

    /// <summary>
    /// Gets the number of nested references set to layer 0 and ByBlock, when
    /// that was requested; references already compliant are not counted.
    /// </summary>
    public int? NormalizedNestedCount { get; private init; }

    /// <summary>Gets the definition settings written, when they were requested and differed from the current ones.</summary>
    public BlockDefinitionSettings? DefinitionSettings { get; internal init; }

    /// <summary>Gets the reference scale found, when scale normalization was requested.</summary>
    public ReferenceScale? ReferenceScale { get; internal init; }

    /// <summary>Gets the number of references whose scale was reset to 1.</summary>
    public int RescaledReferenceCount { get; internal init; }

    /// <summary>Gets what the overlap cleanup removed, when it was requested and the block is static.</summary>
    public OverlapCleanupResult? Overlaps { get; internal init; }

    /// <summary>Creates a result for a block that failed an eligibility rule.</summary>
    /// <param name="blockName">The processed block.</param>
    /// <param name="reason">The failed rule.</param>
    /// <returns>The result.</returns>
    public static ModifyBlockResult Rejected(string blockName, IneligibilityReason reason) =>
        new(blockName) { IneligibilityReason = reason };

    /// <summary>Creates a result for a processed block.</summary>
    /// <param name="blockName">The processed block.</param>
    /// <param name="basePoint">The base point result, if requested.</param>
    /// <param name="flattening">The stand-alone flattening result, if requested.</param>
    /// <param name="styledObjectCount">The number of restyled objects, if requested.</param>
    /// <param name="referenceLayer">The target layer of the references, if requested.</param>
    /// <param name="movedReferenceCount">The number of references moved to that layer.</param>
    /// <param name="normalizedNestedCount">The number of nested references set to the standard, if requested.</param>
    /// <returns>The result.</returns>
    public static ModifyBlockResult Completed(
        string blockName,
        ChangeBasePointResult? basePoint,
        FlattenBlockResult? flattening,
        int? styledObjectCount,
        string? referenceLayer,
        int movedReferenceCount,
        int? normalizedNestedCount) =>
        new(blockName)
        {
            BasePoint = basePoint,
            Flattening = flattening,
            StyledObjectCount = styledObjectCount,
            ReferenceLayer = referenceLayer,
            MovedReferenceCount = movedReferenceCount,
            NormalizedNestedCount = normalizedNestedCount,
        };
}
