namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>Counts produced by <see cref="IBlockContentFlattener.Flatten"/>.</summary>
/// <param name="Flattened">Objects whose Z values were changed.</param>
/// <param name="AlreadyFlat">Objects that already lay on the target plane.</param>
/// <param name="Skipped">Objects that cannot be flattened without changing their shape.</param>
public sealed record FlattenResult(int Flattened, int AlreadyFlat, int Skipped)
{
    /// <summary>Gets a result with all counts zero.</summary>
    public static FlattenResult Empty { get; } = new(0, 0, 0);
}
