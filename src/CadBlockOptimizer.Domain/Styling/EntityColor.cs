using System.Globalization;

namespace CadBlockOptimizer.Domain.Styling;

/// <summary>How an <see cref="EntityColor"/> is defined.</summary>
public enum ColorKind
{
    /// <summary>The entity takes the color of its layer.</summary>
    ByLayer,

    /// <summary>The entity takes the color of the block reference that displays it.</summary>
    ByBlock,

    /// <summary>An AutoCAD Color Index (ACI) value from 1 to 255.</summary>
    Indexed,

    /// <summary>A 24-bit true color.</summary>
    TrueColor,
}

/// <summary>
/// A CAD object color, independent of any CAD API.
/// </summary>
/// <remarks>
/// Create instances with <see cref="ByLayer"/>, <see cref="ByBlock"/>,
/// <see cref="FromIndex"/> or <see cref="FromRgb"/>; invalid values cannot be represented.
/// </remarks>
public sealed record EntityColor
{
    private EntityColor(ColorKind kind, short index, byte red, byte green, byte blue)
    {
        Kind = kind;
        Index = index;
        Red = red;
        Green = green;
        Blue = blue;
    }

    /// <summary>Gets the color that follows the layer.</summary>
    public static EntityColor ByLayer { get; } = new(ColorKind.ByLayer, 0, 0, 0, 0);

    /// <summary>Gets the color that follows the block reference.</summary>
    public static EntityColor ByBlock { get; } = new(ColorKind.ByBlock, 0, 0, 0, 0);

    /// <summary>Gets how the color is defined.</summary>
    public ColorKind Kind { get; }

    /// <summary>Gets the ACI value; meaningful only when <see cref="Kind"/> is <see cref="ColorKind.Indexed"/>.</summary>
    public short Index { get; }

    /// <summary>Gets the red component; meaningful only for <see cref="ColorKind.TrueColor"/>.</summary>
    public byte Red { get; }

    /// <summary>Gets the green component; meaningful only for <see cref="ColorKind.TrueColor"/>.</summary>
    public byte Green { get; }

    /// <summary>Gets the blue component; meaningful only for <see cref="ColorKind.TrueColor"/>.</summary>
    public byte Blue { get; }

    /// <summary>Creates an AutoCAD Color Index color.</summary>
    /// <param name="index">The ACI value, from 1 to 255.</param>
    /// <returns>The color.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside 1..255.</exception>
    public static EntityColor FromIndex(short index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, (short)1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, (short)255);
        return new EntityColor(ColorKind.Indexed, index, 0, 0, 0);
    }

    /// <summary>Creates a true color.</summary>
    /// <param name="red">The red component.</param>
    /// <param name="green">The green component.</param>
    /// <param name="blue">The blue component.</param>
    /// <returns>The color.</returns>
    public static EntityColor FromRgb(byte red, byte green, byte blue) =>
        new(ColorKind.TrueColor, 0, red, green, blue);

    /// <summary>Returns the color as AutoCAD shows it: ByLayer, ByBlock, an index or "R,G,B".</summary>
    /// <returns>The display text.</returns>
    public override string ToString() => Kind switch
    {
        ColorKind.ByLayer => "ByLayer",
        ColorKind.ByBlock => "ByBlock",
        ColorKind.Indexed => Index.ToString(CultureInfo.InvariantCulture),
        _ => string.Create(CultureInfo.InvariantCulture, $"{Red},{Green},{Blue}"),
    };
}
