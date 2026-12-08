using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Application.Flattening;
using CadBlockOptimizer.Application.Modifications;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Domain.Scaling;

namespace CadBlockOptimizer.Plugin.AutoCad.Presentation;

/// <summary>
/// Turns use case results into command line text. All user-facing wording
/// lives here, which keeps it consistent and in one place for localization.
/// </summary>
internal static class ResultMessages
{
    /// <summary>Describes a base point change result.</summary>
    /// <param name="result">The result to describe.</param>
    /// <returns>A message for the command line.</returns>
    public static string Describe(ChangeBasePointResult result) =>
        $"{Block(result.BlockName)}: {DescribeBasePoint(result)}";

    /// <summary>Describes a flatten result.</summary>
    /// <param name="result">The result to describe.</param>
    /// <returns>A message for the command line.</returns>
    public static string Describe(FlattenBlockResult result) => result.Flattening is { } counts
        ? $"{Block(result.BlockName)}: {DescribeFlattening(counts)}"
        : $"{Block(result.BlockName)} cannot be modified: {DescribeIneligibility(result.IneligibilityReason)}";

    /// <summary>Describes why a block cannot be modified.</summary>
    /// <param name="summary">The block summary.</param>
    /// <returns>A message for the command line.</returns>
    public static string Describe(BlockSummary summary) =>
        $"{Block(summary.Name)} cannot be modified: {DescribeIneligibility(summary.IneligibilityReason)}";

    /// <summary>Describes a combined modification, one line per requested change.</summary>
    /// <param name="result">The result to describe.</param>
    /// <returns>Lines for the command line.</returns>
    public static IEnumerable<string> Describe(ModifyBlockResult result)
    {
        string block = Block(result.BlockName);

        if (result.IneligibilityReason is { } reason)
        {
            yield return $"{block} cannot be modified: {DescribeIneligibility(reason)}";
            yield break;
        }

        if (result.BasePoint is { } basePoint)
        {
            yield return $"{block}: {DescribeBasePoint(basePoint)}";
        }

        if (result.Flattening is { } flattening)
        {
            yield return Describe(flattening);
        }

        if (result.RescaledReferenceCount > 0 && result.ReferenceScale is { } rescaled)
        {
            yield return $"{block}: contents scaled by {ScalingText.Factor(rescaled.Factor)}; scale of {References(result.RescaledReferenceCount)} set to 1.";
        }
        else if (result.ReferenceScale is { CanNormalize: false } unchanged)
        {
            yield return $"{block}: reference scale not normalized. {ScalingText.ReferenceScale(unchanged, isDynamic: false)}";
        }

        if (result.StyledObjectCount is { } styled)
        {
            yield return $"{block}: properties of {Objects(styled)} updated.";
        }

        if (result.Overlaps is { } overlaps)
        {
            yield return overlaps.Total == 0
                ? $"{block}: no duplicate or overlapping objects found."
                : $"{block}: {Objects(overlaps.DuplicatesRemoved)} deleted as duplicates, {Lines(overlaps.LinesMerged)} combined into overlapping lines.";
        }

        if (result.ReferenceLayer is { } layer)
        {
            yield return $"{block}: {References(result.MovedReferenceCount)} moved to layer \"{layer}\".";
        }

        if (result.NormalizedNestedCount is { } normalized)
        {
            yield return $"{block}: {NestedReferences(normalized)} set to layer 0 and ByBlock.";
        }

        if (result.DefinitionSettings is { } settings)
        {
            yield return $"{block}: block unit {ScalingText.UnitName(settings.Units)}, scale uniformly {OnOff(settings.Scaling == BlockScaling.Uniform)}, allow exploding {OnOff(settings.Explodable)}.";
        }
    }

    /// <summary>Describes an adapter failure.</summary>
    /// <param name="exception">The failure.</param>
    /// <returns>A message for the command line.</returns>
    public static string Failure(BlockEditException exception) =>
        $"Operation failed: {exception.Message} Use UNDO to restore the drawing if it was partially modified.";

    private static string DescribeBasePoint(ChangeBasePointResult result)
    {
        string flattening = result.Flattening is { } counts ? $" {DescribeFlattening(counts)}" : string.Empty;

        return result.Status switch
        {
            ChangeBasePointStatus.Succeeded when result.UpdatedReferenceCount == 0 && result.Flattening is not null =>
                $"base point unchanged.{flattening}",
            ChangeBasePointStatus.Succeeded =>
                $"base point changed; {References(result.UpdatedReferenceCount)} updated.{flattening}",
            ChangeBasePointStatus.NoChange =>
                "the specified point is already the base point. No changes made.",
            ChangeBasePointStatus.Rejected =>
                $"base point cannot be changed: {DescribeRejection(result)}",
            _ => throw new ArgumentOutOfRangeException(nameof(result), result.Status, "Unknown status."),
        };
    }

    private static string DescribeFlattening(FlattenResult counts)
    {
        string message = $"{Objects(counts.Flattened)} flattened, {counts.AlreadyFlat} already flat.";

        return counts.Skipped > 0
            ? $"{message} {Objects(counts.Skipped)} skipped (not parallel to the XY plane or three-dimensional)."
            : message;
    }

    private static string DescribeRejection(ChangeBasePointResult result) => result.Rejection switch
    {
        ChangeBasePointRejection.NotEligible => DescribeIneligibility(result.IneligibilityReason),
        ChangeBasePointRejection.DegenerateReference => "the selected reference has a scale factor of zero.",
        ChangeBasePointRejection.UnsupportedBlockKind => "this block type is not supported.",
        _ => "the block cannot be processed.",
    };

    private static string DescribeIneligibility(IneligibilityReason? reason) => reason switch
    {
        IneligibilityReason.Layout => "layout blocks are not supported.",
        IneligibilityReason.ExternalReference => "external references are not supported. Edit the source drawing instead.",
        IneligibilityReason.Anonymous => "anonymous blocks are not supported.",
        IneligibilityReason.BasePointParameter =>
            "the dynamic block contains a Base Point parameter, which defines its insertion point. Move the parameter in the Block Editor (BEDIT).",
        _ => "the block cannot be processed.",
    };

    private static string OnOff(bool value) => value ? "On" : "Off";

    private static string Block(string name) => $"Block \"{name}\"";

    private static string Objects(int count) => count == 1 ? "1 object" : $"{count} objects";

    private static string Lines(int count) => count == 1 ? "1 line" : $"{count} lines";

    private static string References(int count) => count == 1 ? "1 reference" : $"{count} references";

    private static string NestedReferences(int count) => count == 1 ? "1 nested reference" : $"{count} nested references";
}
