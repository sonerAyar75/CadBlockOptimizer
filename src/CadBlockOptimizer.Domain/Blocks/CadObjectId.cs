namespace CadBlockOptimizer.Domain.Blocks;

/// <summary>
/// A CAD-independent identifier of a drawing object (for AutoCAD, its handle).
/// </summary>
/// <remarks>
/// Keeping identifiers opaque prevents the domain and application layers from
/// depending on AutoCAD's <c>ObjectId</c>.
/// </remarks>
public readonly record struct CadObjectId
{
    /// <summary>Initializes a new identifier.</summary>
    /// <param name="value">The non-empty identifier text.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or white space.</exception>
    public CadObjectId(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    /// <summary>Gets the identifier text.</summary>
    public string Value { get; }

    /// <inheritdoc />
    public override string ToString() => Value;
}
