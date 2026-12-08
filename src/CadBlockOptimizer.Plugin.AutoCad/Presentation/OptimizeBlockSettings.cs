using CadBlockOptimizer.Domain.Styling;

namespace CadBlockOptimizer.Plugin.AutoCad.Presentation;

/// <summary>
/// The choices made in the Optimize Block dialog, remembered between runs
/// for the rest of the AutoCAD session.
/// </summary>
public sealed record OptimizeBlockSettings
{
    /// <summary>Gets a value indicating whether a new base point is specified.</summary>
    public bool ChangeBasePoint { get; init; } = true;

    /// <summary>Gets a value indicating whether the Z of the new base point is set to 0.</summary>
    public bool ZeroBasePointZ { get; init; } = true;

    /// <summary>Gets a value indicating whether the block contents are flattened.</summary>
    public bool FlattenContents { get; init; }

    /// <summary>Gets a value indicating whether the content color is changed.</summary>
    public bool ApplyColor { get; init; }

    /// <summary>Gets the content color.</summary>
    public EntityColor Color { get; init; } = EntityColor.ByBlock;

    /// <summary>Gets a value indicating whether the content layer is changed.</summary>
    public bool ApplyContentLayer { get; init; }

    /// <summary>Gets the content layer.</summary>
    public string ContentLayer { get; init; } = ObjectStyle.LayerZero;

    /// <summary>Gets a value indicating whether the content linetype is changed.</summary>
    public bool ApplyLinetype { get; init; }

    /// <summary>Gets the content linetype.</summary>
    public string Linetype { get; init; } = ObjectStyle.LinetypeByBlock;

    /// <summary>Gets a value indicating whether the content lineweight is changed.</summary>
    public bool ApplyLineweight { get; init; }

    /// <summary>Gets the content lineweight.</summary>
    public EntityLineweight Lineweight { get; init; } = EntityLineweight.ByBlock;

    /// <summary>Gets a value indicating whether the references in model space and layouts are moved to another layer.</summary>
    public bool ApplyReferenceLayer { get; init; }

    /// <summary>Gets the reference layer; empty means the layer of the selected reference.</summary>
    public string ReferenceLayer { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether nested references are set to layer 0 and ByBlock.</summary>
    public bool NormalizeNestedReferences { get; init; } = true;

    /// <summary>Gets a value indicating whether duplicate and overlapping objects are removed.</summary>
    public bool RemoveOverlaps { get; init; }

    /// <summary>Gets the tolerance text for the overlap cleanup, as typed.</summary>
    public string OverlapTolerance { get; init; } = "0.000001";
}
