namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>What an overlap cleanup removed from a block definition.</summary>
/// <param name="DuplicatesRemoved">Objects deleted because they were exact copies of another object.</param>
/// <param name="LinesMerged">Lines deleted because they overlapped a collinear line that was extended to cover them.</param>
public sealed record OverlapCleanupResult(int DuplicatesRemoved, int LinesMerged)
{
    /// <summary>Gets the total number of objects deleted.</summary>
    public int Total => DuplicatesRemoved + LinesMerged;
}
