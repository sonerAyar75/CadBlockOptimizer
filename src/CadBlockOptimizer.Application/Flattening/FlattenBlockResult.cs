using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks.Eligibility;

namespace CadBlockOptimizer.Application.Flattening;

/// <summary>
/// Output of <see cref="FlattenBlockUseCase"/>. Contains codes and counts, not
/// text, so the presentation layer decides how to word messages.
/// </summary>
public sealed record FlattenBlockResult
{
    private FlattenBlockResult(string blockName)
    {
        BlockName = blockName;
    }

    /// <summary>Gets the name of the block that was processed.</summary>
    public string BlockName { get; }

    /// <summary>Gets the flattening counts; <see langword="null"/> when the block was rejected.</summary>
    public FlattenResult? Flattening { get; private init; }

    /// <summary>Gets the failed eligibility rule; <see langword="null"/> when the block was flattened.</summary>
    public IneligibilityReason? IneligibilityReason { get; private init; }

    /// <summary>Gets a value indicating whether the block was flattened.</summary>
    public bool IsSucceeded => Flattening is not null;

    /// <summary>Creates a successful result.</summary>
    /// <param name="blockName">The processed block.</param>
    /// <param name="flattening">The flattening counts.</param>
    /// <returns>The result.</returns>
    public static FlattenBlockResult Succeeded(string blockName, FlattenResult flattening) =>
        new(blockName) { Flattening = flattening };

    /// <summary>Creates a result for a block that failed an eligibility rule.</summary>
    /// <param name="blockName">The processed block.</param>
    /// <param name="reason">The failed rule.</param>
    /// <returns>The result.</returns>
    public static FlattenBlockResult Rejected(string blockName, IneligibilityReason reason) =>
        new(blockName) { IneligibilityReason = reason };
}
