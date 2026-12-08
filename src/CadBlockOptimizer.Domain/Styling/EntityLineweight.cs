using System.Globalization;

namespace CadBlockOptimizer.Domain.Styling;

/// <summary>
/// A CAD object lineweight, independent of any CAD API.
/// </summary>
/// <remarks>
/// The numeric <see cref="Value"/> follows the DWG convention: hundredths of a
/// millimeter for real weights, -1 for ByLayer, -2 for ByBlock and -3 for Default.
/// Only the standard weights in <see cref="StandardWeights"/> can be represented.
/// </remarks>
public sealed record EntityLineweight
{
    private const short ByLayerValue = -1;
    private const short ByBlockValue = -2;
    private const short DefaultValue = -3;

    private EntityLineweight(short value)
    {
        Value = value;
    }

    /// <summary>Gets the standard lineweights in hundredths of a millimeter.</summary>
    public static IReadOnlyList<short> StandardWeights { get; } =
    [
        0, 5, 9, 13, 15, 18, 20, 25, 30, 35, 40, 50, 53, 60, 70, 80, 90, 100, 106, 120, 140, 158, 200, 211,
    ];

    /// <summary>Gets the lineweight that follows the layer.</summary>
    public static EntityLineweight ByLayer { get; } = new(ByLayerValue);

    /// <summary>Gets the lineweight that follows the block reference.</summary>
    public static EntityLineweight ByBlock { get; } = new(ByBlockValue);

    /// <summary>Gets the default lineweight (the LWDEFAULT system variable).</summary>
    public static EntityLineweight Default { get; } = new(DefaultValue);

    /// <summary>Gets the DWG value: hundredths of a millimeter, or a negative special value.</summary>
    public short Value { get; }

    /// <summary>Creates a lineweight from hundredths of a millimeter.</summary>
    /// <param name="hundredthsOfMillimeter">A value from <see cref="StandardWeights"/>, for example 25 for 0.25 mm.</param>
    /// <returns>The lineweight.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not a standard lineweight.</exception>
    public static EntityLineweight FromHundredthsOfMillimeter(short hundredthsOfMillimeter) =>
        StandardWeights.Contains(hundredthsOfMillimeter)
            ? new EntityLineweight(hundredthsOfMillimeter)
            : throw new ArgumentOutOfRangeException(
                nameof(hundredthsOfMillimeter),
                hundredthsOfMillimeter,
                "Not a standard lineweight.");

    /// <summary>Creates a lineweight from a DWG value, including the special negative values.</summary>
    /// <param name="value">The DWG value.</param>
    /// <returns>The lineweight.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not a valid lineweight.</exception>
    public static EntityLineweight FromValue(short value) => value switch
    {
        ByLayerValue => ByLayer,
        ByBlockValue => ByBlock,
        DefaultValue => Default,
        _ => FromHundredthsOfMillimeter(value),
    };

    /// <summary>Returns the lineweight as AutoCAD shows it: ByLayer, ByBlock, Default or "0.25 mm".</summary>
    /// <returns>The display text.</returns>
    public override string ToString() => Value switch
    {
        ByLayerValue => "ByLayer",
        ByBlockValue => "ByBlock",
        DefaultValue => "Default",
        _ => string.Create(CultureInfo.InvariantCulture, $"{Value / 100.0:0.00} mm"),
    };
}
