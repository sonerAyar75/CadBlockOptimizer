using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using CadBlockOptimizer.Domain.Styling;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Styling;

/// <summary>
/// An <see cref="ObjectStyle"/> translated into AutoCAD values for one
/// database, ready to be applied to entities.
/// </summary>
internal sealed class ResolvedStyle
{
    private ResolvedStyle(Color? color, ObjectId? layerId, ObjectId? linetypeId, LineWeight? lineweight)
    {
        Color = color;
        LayerId = layerId;
        LinetypeId = linetypeId;
        Lineweight = lineweight;
    }

    /// <summary>Gets the color, or <see langword="null"/> to keep it.</summary>
    public Color? Color { get; }

    /// <summary>Gets the layer, or <see langword="null"/> to keep it.</summary>
    public ObjectId? LayerId { get; }

    /// <summary>Gets the linetype, or <see langword="null"/> to keep it.</summary>
    public ObjectId? LinetypeId { get; }

    /// <summary>Gets the lineweight, or <see langword="null"/> to keep it.</summary>
    public LineWeight? Lineweight { get; }

    /// <summary>Resolves names to ids, creating a missing layer.</summary>
    /// <param name="transaction">The open transaction.</param>
    /// <param name="database">The drawing database.</param>
    /// <param name="style">The style to resolve.</param>
    /// <returns>The resolved style.</returns>
    /// <exception cref="Application.Abstractions.BlockEditException">A name is invalid or a linetype is not loaded.</exception>
    public static ResolvedStyle Resolve(Transaction transaction, Database database, ObjectStyle style) => new(
        style.Color is null ? null : AcadColorConverter.ToAcad(style.Color),
        string.IsNullOrWhiteSpace(style.Layer) ? null : SymbolTables.EnsureLayer(transaction, database, style.Layer.Trim()),
        string.IsNullOrWhiteSpace(style.Linetype) ? null : SymbolTables.GetLinetype(transaction, database, style.Linetype.Trim()),
        style.Lineweight is null ? null : (LineWeight)style.Lineweight.Value);

    /// <summary>Applies the style to an entity, opening it for write only when something changes.</summary>
    /// <param name="transaction">The open transaction.</param>
    /// <param name="entityId">The entity.</param>
    /// <param name="previousLayerId">The entity's layer before the change.</param>
    /// <returns><see langword="true"/> when at least one property changed.</returns>
    public bool ApplyTo(Transaction transaction, ObjectId entityId, out ObjectId previousLayerId)
    {
        var entity = (Entity)transaction.GetObject(entityId, OpenMode.ForRead);
        previousLayerId = entity.LayerId;

        bool colorChanges = Color is not null && !AcadColorConverter.AreSame(entity.Color, Color);
        bool layerChanges = LayerId is { } layerId && entity.LayerId != layerId;
        bool linetypeChanges = LinetypeId is { } linetypeId && entity.LinetypeId != linetypeId;
        bool lineweightChanges = Lineweight is { } lineweight && entity.LineWeight != lineweight;

        if (!colorChanges && !layerChanges && !linetypeChanges && !lineweightChanges)
        {
            return false;
        }

        entity = (Entity)transaction.GetObject(entityId, OpenMode.ForWrite, openErased: false, forceOpenOnLockedLayer: true);

        if (colorChanges)
        {
            entity.Color = Color!;
        }

        if (layerChanges)
        {
            entity.LayerId = LayerId!.Value;
        }

        if (linetypeChanges)
        {
            entity.LinetypeId = LinetypeId!.Value;
        }

        if (lineweightChanges)
        {
            entity.LineWeight = Lineweight!.Value;
        }

        return true;
    }
}
