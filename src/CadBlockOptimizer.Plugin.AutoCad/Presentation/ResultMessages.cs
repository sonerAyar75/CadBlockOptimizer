using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Application.Flattening;
using CadBlockOptimizer.Domain.Blocks.Eligibility;

namespace CadBlockOptimizer.Plugin.AutoCad.Presentation;

/// <summary>
/// Turns use case results into command line text. All user-facing wording
/// lives here, which keeps it in one place for future localization.
/// </summary>
internal static class ResultMessages
{
    /// <summary>Describes a base point change result.</summary>
    /// <param name="result">The result to describe.</param>
    /// <returns>A message for the command line.</returns>
    public static string Describe(ChangeBasePointResult result) => result.Status switch
    {
        ChangeBasePointStatus.Succeeded => $"'{result.BlockName}': {DescribeSuccess(result)}",
        ChangeBasePointStatus.NoChange =>
            $"'{result.BlockName}': the picked point already is the base point.",
        ChangeBasePointStatus.Rejected =>
            $"'{result.BlockName}': {DescribeRejection(result)}",
        _ => throw new ArgumentOutOfRangeException(nameof(result), result.Status, "Unknown status."),
    };

    /// <summary>Describes a flatten result.</summary>
    /// <param name="result">The result to describe.</param>
    /// <returns>A message for the command line.</returns>
    public static string Describe(FlattenBlockResult result) => result.Flattening is { } flattening
        ? $"'{result.BlockName}': {DescribeFlattening(flattening)}"
        : $"'{result.BlockName}': {DescribeIneligibility(result.IneligibilityReason)}";

    private static string DescribeSuccess(ChangeBasePointResult result)
    {
        string flattening = result.Flattening is { } counts ? $" {DescribeFlattening(counts)}" : string.Empty;

        return result.UpdatedReferenceCount == 0 && result.Flattening is not null
            ? $"base point unchanged.{flattening}"
            : $"base point changed, {result.UpdatedReferenceCount} reference(s) kept in place.{flattening}";
    }

    private static string DescribeFlattening(FlattenResult counts)
    {
        string message = $"Flattened {counts.Flattened} object(s), {counts.AlreadyFlat} already flat.";

        return counts.Skipped > 0
            ? $"{message} {counts.Skipped} object(s) skipped (tilted or 3D, cannot be flattened without changing shape)."
            : message;
    }

    private static string DescribeRejection(ChangeBasePointResult result) => result.Rejection switch
    {
        ChangeBasePointRejection.NotEligible => DescribeIneligibility(result.IneligibilityReason),
        ChangeBasePointRejection.DegenerateReference => "the picked reference has a zero scale.",
        ChangeBasePointRejection.UnsupportedBlockKind => "this kind of block is not supported.",
        _ => "the block cannot be processed.",
    };

    private static string DescribeIneligibility(IneligibilityReason? reason) => reason switch
    {
        IneligibilityReason.Layout => "layouts cannot be processed.",
        IneligibilityReason.ExternalReference => "external references (xrefs) cannot be processed; edit the source drawing.",
        IneligibilityReason.Anonymous => "anonymous blocks cannot be processed.",
        IneligibilityReason.BasePointParameter =>
            "the dynamic block has a Base Point parameter, which defines its insertion point. Move that parameter in the Block Editor (BEDIT).",
        _ => "the block cannot be processed.",
    };
}
