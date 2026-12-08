using Autodesk.AutoCAD.Colors;
using CadBlockOptimizer.Domain.Styling;
using EntityColor = CadBlockOptimizer.Domain.Styling.EntityColor;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Conversion;

/// <summary>Converts between AutoCAD colors and <see cref="EntityColor"/>.</summary>
public static class AcadColorConverter
{
    private const short ByBlockIndex = 0;
    private const short ByLayerIndex = 256;

    /// <summary>Converts a domain color to an AutoCAD color.</summary>
    /// <param name="color">The domain color.</param>
    /// <returns>The AutoCAD color.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="color"/> is <see langword="null"/>.</exception>
    public static Color ToAcad(EntityColor color)
    {
        ArgumentNullException.ThrowIfNull(color);

        return color.Kind switch
        {
            ColorKind.ByLayer => Color.FromColorIndex(ColorMethod.ByLayer, ByLayerIndex),
            ColorKind.ByBlock => Color.FromColorIndex(ColorMethod.ByBlock, ByBlockIndex),
            ColorKind.Indexed => Color.FromColorIndex(ColorMethod.ByAci, color.Index),
            _ => Color.FromRgb(color.Red, color.Green, color.Blue),
        };
    }

    /// <summary>Converts an AutoCAD color to a domain color.</summary>
    /// <param name="color">The AutoCAD color, for example from the Select Color dialog.</param>
    /// <returns>The domain color.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="color"/> is <see langword="null"/>.</exception>
    public static EntityColor ToDomain(Color color)
    {
        ArgumentNullException.ThrowIfNull(color);

        return color.ColorMethod switch
        {
            ColorMethod.ByLayer => EntityColor.ByLayer,
            ColorMethod.ByBlock => EntityColor.ByBlock,
            ColorMethod.ByAci or ColorMethod.ByPen => EntityColor.FromIndex(color.ColorIndex),
            _ => EntityColor.FromRgb(color.Red, color.Green, color.Blue),
        };
    }

    /// <summary>Determines whether two AutoCAD colors look the same.</summary>
    /// <param name="left">The first color.</param>
    /// <param name="right">The second color.</param>
    /// <returns><see langword="true"/> when method and value match.</returns>
    internal static bool AreSame(Color left, Color right) =>
        left.ColorMethod == right.ColorMethod
        && (left.ColorMethod != ColorMethod.ByColor
            ? left.ColorIndex == right.ColorIndex
            : left.Red == right.Red && left.Green == right.Green && left.Blue == right.Blue);
}
