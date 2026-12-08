using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks.Eligibility;

namespace CadBlockOptimizer.Application.BasePoints;

/// <summary>The outcome category of a base point change.</summary>
public enum ChangeBasePointStatus
{
    /// <summary>The base point was changed, the contents were flattened, or both.</summary>
    Succeeded,

    /// <summary>The picked point already is the base point; nothing was changed.</summary>
    NoChange,

    /// <summary>The block cannot be processed; nothing was changed.</summary>
    Rejected,
}

/// <summary>Why a base point change was rejected.</summary>
public enum ChangeBasePointRejection
{
    /// <summary>The block failed an eligibility rule; see <see cref="ChangeBasePointResult.IneligibilityReason"/>.</summary>
    NotEligible,

    /// <summary>The picked reference has a zero scale, so block coordinates cannot be derived.</summary>
    DegenerateReference,

    /// <summary>No registered <see cref="Abstractions.IBlockContentShifter"/> handles this kind of block.</summary>
    UnsupportedBlockKind,
}

/// <summary>
/// Output of <see cref="ChangeBasePointUseCase"/>. Contains codes, not text,
/// so the presentation layer decides how to word and localize messages.
/// </summary>
public sealed record ChangeBasePointResult
{
    private ChangeBasePointResult(ChangeBasePointStatus status, string blockName)
    {
        Status = status;
        BlockName = blockName;
    }

    /// <summary>Gets the outcome category.</summary>
    public ChangeBasePointStatus Status { get; }

    /// <summary>Gets the name of the block that was processed.</summary>
    public string BlockName { get; }

    /// <summary>Gets the number of references whose insertion point moved.</summary>
    public int UpdatedReferenceCount { get; private init; }

    /// <summary>Gets the flattening counts, when the request asked for flattening.</summary>
    public FlattenResult? Flattening { get; private init; }

    /// <summary>Gets why the change was rejected, when <see cref="Status"/> is <see cref="ChangeBasePointStatus.Rejected"/>.</summary>
    public ChangeBasePointRejection? Rejection { get; private init; }

    /// <summary>Gets the failed eligibility rule, when <see cref="Rejection"/> is <see cref="ChangeBasePointRejection.NotEligible"/>.</summary>
    public IneligibilityReason? IneligibilityReason { get; private init; }

    /// <summary>Creates a successful result.</summary>
    /// <param name="blockName">The processed block.</param>
    /// <param name="updatedReferenceCount">How many references were moved.</param>
    /// <param name="flattening">The flattening counts, or <see langword="null"/> when no flattening was requested.</param>
    /// <returns>The result.</returns>
    public static ChangeBasePointResult Succeeded(
        string blockName,
        int updatedReferenceCount,
        FlattenResult? flattening = null) =>
        new(ChangeBasePointStatus.Succeeded, blockName)
        {
            UpdatedReferenceCount = updatedReferenceCount,
            Flattening = flattening,
        };

    /// <summary>Creates a result for a pick that equals the current base point.</summary>
    /// <param name="blockName">The processed block.</param>
    /// <returns>The result.</returns>
    public static ChangeBasePointResult NoChange(string blockName) =>
        new(ChangeBasePointStatus.NoChange, blockName);

    /// <summary>Creates a rejected result.</summary>
    /// <param name="blockName">The processed block.</param>
    /// <param name="rejection">Why it was rejected.</param>
    /// <param name="ineligibilityReason">The failed rule, for <see cref="ChangeBasePointRejection.NotEligible"/>.</param>
    /// <returns>The result.</returns>
    public static ChangeBasePointResult Rejected(
        string blockName,
        ChangeBasePointRejection rejection,
        IneligibilityReason? ineligibilityReason = null) =>
        new(ChangeBasePointStatus.Rejected, blockName)
        {
            Rejection = rejection,
            IneligibilityReason = ineligibilityReason,
        };
}
